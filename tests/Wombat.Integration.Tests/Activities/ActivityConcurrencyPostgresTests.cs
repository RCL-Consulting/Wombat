using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Wombat.Application.Features.Activities;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Curricula;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Persistence;
using Wombat.Integration.Tests.TestSupport;
using Wombat.Tests.Shared;

namespace Wombat.Integration.Tests.Activities;

/// <summary>
/// T344 on a real PostgreSQL server: a draft save and a submit of the same activity, each in its own context, each reading
/// the draft before the other commits. The activity's xmin token refuses whichever saves second, in words
/// (<see cref="ActivityConcurrency.Changed" />), and nothing it would have written is stored. Before T344 a save that
/// read the draft before the submit committed wrote its whole DataJson over the submitted one, leaving a Requested row
/// whose data differed from its submit's snapshot.
/// </summary>
/// <remarks>
/// The other writer runs from a save interceptor on the first context, just before that context's own save: after its
/// reads, so the two have read the same row. On the seeded v11.1 catalogue, in a migrated schema of its own.
/// </remarks>
public sealed class ActivityConcurrencyPostgresTests : IAsyncLifetime
{
    private const string TraineeId = "t344-trainee";
    private const string AssessorId = "t344-assessor";

    private static readonly DateTimeOffset Now = new(2026, 11, 12, 3, 5, 0, TimeSpan.Zero);

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task ADraftSaveThatReadTheDraftBeforeASubmitCommitted_IsRefused_AndTheSubmitStands()
    {
        try
        {
            var (schema, id) = await ArrangeAsync();

            var interceptor = new BeforeFirstSave(() => SubmitAsync(schema, id));
            await using (var db = NewContext(schema, interceptor))
            {
                var save = () => Service(db).SaveDraftAsync(new SaveActivityDraftInput(
                    id, TraineeId, Principal(TraineeId), """{ "presenting_problem": "Croup" }"""));

                var refusal = (await save.Should().ThrowAsync<InvalidOperationException>()).Which;
                interceptor.Fired.Should().BeTrue("the submit committed between the save's read and its write");
                refusal.Message.Should().Be(ActivityConcurrency.Changed);
                refusal.InnerException.Should().BeOfType<DbUpdateConcurrencyException>(
                    "the refused save stays underneath, so the audit pipeline discards it and writes its row alone (T201)");
            }

            await using var verify = NewContext(schema);
            var stored = await verify.Activities.AsNoTracking().Include(entity => entity.Transitions).SingleAsync(entity => entity.Id == id);
            stored.CurrentState.Should().Be("requested");
            stored.DataJson.Should().Contain("Bronchiolitis").And.NotContain("Croup", "the losing save wrote nothing");
            stored.Transitions.OrderBy(transition => transition.Id).Last().SnapshotJson.Should().Contain("Bronchiolitis");
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    [Fact]
    public async Task ASubmitThatReadTheDraftBeforeADraftSaveCommitted_IsRefused_AndTheSaveStands()
    {
        try
        {
            var (schema, id) = await ArrangeAsync();

            var interceptor = new BeforeFirstSave(() => SaveDraftAsync(schema, id, "Croup"));
            await using (var db = NewContext(schema, interceptor))
            {
                var submit = () => Service(db).TransitionAsync(new TransitionActivityInput(
                    id, "submit", TraineeId, Principal(TraineeId), null, null));

                var refusal = (await submit.Should().ThrowAsync<InvalidOperationException>()).Which;
                interceptor.Fired.Should().BeTrue("the save committed between the submit's read and its write");
                refusal.Message.Should().Be(ActivityConcurrency.Changed);
                refusal.InnerException.Should().BeOfType<DbUpdateConcurrencyException>();
            }

            await using var verify = NewContext(schema);
            var stored = await verify.Activities.AsNoTracking().Include(entity => entity.Transitions).SingleAsync(entity => entity.Id == id);
            stored.CurrentState.Should().Be("draft", "the refused submit moved nothing");
            stored.DataJson.Should().Contain("Croup");
            stored.Transitions.Should().ContainSingle("only the create's row: the refused submit wrote no history");
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    [Fact]
    public async Task ADraftSaveAndASubmitInTurn_BothCommit()
    {
        try
        {
            var (schema, id) = await ArrangeAsync();

            await SaveDraftAsync(schema, id, "Croup");
            await SubmitAsync(schema, id);

            await using var verify = NewContext(schema);
            var stored = await verify.Activities.AsNoTracking().SingleAsync(entity => entity.Id == id);
            stored.CurrentState.Should().Be("requested", "the token refuses only a write that read a row since changed");
            stored.DataJson.Should().Contain("Croup");
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    private async Task<(string Schema, int ActivityId)> ArrangeAsync()
    {
        var schema = await _schemas.CreateAsync();
        await using (var db = NewContext(schema))
        {
            await db.Database.MigrateAsync();
        }

        await using (var db = NewContext(schema))
        {
            await new DataSeeder(db).SeedAsync();
        }

        await using (var db = NewContext(schema))
        {
            await new PaediatricCatalogueSeeder(db).SeedAsync();
        }

        int typeId;
        int epaId;
        await using (var db = NewContext(schema))
        {
            var institutionId = await db.Institutions.Where(entity => entity.ShortCode == "DEMO").Select(entity => entity.Id).SingleAsync();
            var curriculumId = await db.Curricula
                .Where(entity => entity.Name == "Paediatric EPA Curriculum")
                .Select(entity => entity.Id)
                .SingleAsync();
            epaId = await db.CurriculumItems
                .Where(item => item.CurriculumId == curriculumId && item.Epa.Code == "PAED-001")
                .Select(item => item.EpaId)
                .SingleAsync();
            typeId = await db.ActivityTypes.Where(type => type.Key == "mini_cex_cpsa").Select(type => type.Id).SingleAsync();

            NomineeSeed.AddUser(db, TraineeId, institutionId, WombatRoles.Trainee);
            NomineeSeed.AddUser(db, AssessorId, institutionId, WombatRoles.Assessor);
            db.TraineeProfiles.Add(new TraineeProfile
            {
                UserId = TraineeId,
                InstitutionId = institutionId,
                CurriculumId = curriculumId,
                ProgrammeStartDate = new DateOnly(2023, 1, 15),
                ExpectedCompletionDate = new DateOnly(2027, 1, 14),
                IsActive = true
            });
            await db.SaveChangesAsync();
        }

        var data = $$"""
            {
              "epa_id": {{epaId}},
              "assessor_user_id": "{{AssessorId}}",
              "observed_on": "2026-11-02",
              "setting": "ward",
              "presenting_problem": "Bronchiolitis",
              "complexity": "moderate"
            }
            """;

        await using (var db = NewContext(schema))
        {
            var created = await Service(db).CreateDraftAsync(
                new CreateActivityInput(typeId, TraineeId, TraineeId, data, Principal(TraineeId)));
            return (schema, created.Id);
        }
    }

    private static async Task SubmitAsync(string schema, int id)
    {
        await using var db = NewContext(schema);
        await Service(db).TransitionAsync(new TransitionActivityInput(id, "submit", TraineeId, Principal(TraineeId), null, null));
    }

    private static async Task SaveDraftAsync(string schema, int id, string presentingProblem)
    {
        await using var db = NewContext(schema);
        await Service(db).SaveDraftAsync(new SaveActivityDraftInput(
            id, TraineeId, Principal(TraineeId), $$"""{ "presenting_problem": "{{presentingProblem}}" }"""));
    }

    private static ActivityService Service(ApplicationDbContext db)
        => new(
            db,
            new SchemaValidator(),
            new WorkflowEvaluator(),
            new CreditApplier(db),
            new FieldPermissionEvaluator(),
            new FixedClock(Now),
            new EpaCreditLock(db),
            new TraineeCreditLock(db));

    private static ClaimsPrincipal Principal(string userId)
        => new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId)], "test"));

    private static ApplicationDbContext NewContext(string schema, IInterceptor? interceptor = null)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(TestDatabase.SchemaConnectionString(schema));
        if (interceptor is not null)
        {
            options.AddInterceptors(interceptor);
        }

        return new ApplicationDbContext(options.Options);
    }

    /// <summary>Runs the other writer once, just before the first save of the context it is added to.</summary>
    private sealed class BeforeFirstSave(Func<Task> write) : SaveChangesInterceptor
    {
        public bool Fired { get; private set; }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (!Fired)
            {
                Fired = true;
                await write();
            }

            return result;
        }
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
