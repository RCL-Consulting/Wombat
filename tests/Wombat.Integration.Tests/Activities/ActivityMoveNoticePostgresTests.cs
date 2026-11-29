using System.Security.Claims;
using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Curricula;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Persistence;
using Wombat.Integration.Tests.TestSupport;
using Wombat.Tests.Shared;

namespace Wombat.Integration.Tests.Activities;

/// <summary>
/// T320, D58 on a real PostgreSQL server, with both credit holds (<see cref="EpaCreditLock" />,
/// <see cref="TraineeCreditLock" />) taking their transaction: a move's mail is handed over only once the move has
/// committed. The recording sender reads the activity on a second connection when it is handed the mail, and so sees only
/// what was committed; a mail sent inside the holds' transaction would find the activity still in the state it left. A move
/// <see cref="NomineeGate" /> refuses mails nobody and leaves nothing written.
/// </summary>
/// <remarks>On the seeded v11.1 catalogue, in a migrated schema of its own (<c>it_&lt;guid&gt;</c>).</remarks>
public sealed class ActivityMoveNoticePostgresTests : IAsyncLifetime
{
    private const string TraineeId = "t403-trainee";
    private const string AssessorId = "t403-assessor";
    private const string NotAnAssessorId = "t403-registrar";

    private static readonly DateTimeOffset Now = new(2026, 11, 12, 3, 5, 0, TimeSpan.Zero);

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task EachMoveMail_FindsTheMoveCommitted_OnASecondConnection()
    {
        try
        {
            var (schema, typeId, epaId) = await ArrangeAsync();
            var sender = new RecordingSender(schema);

            var id = await CreateDraftAsync(schema, sender, typeId, epaId, AssessorId);
            sender.Sent.Should().BeEmpty("a draft-born create awaits nobody");

            await MoveAsync(schema, sender, id, "submit", TraineeId);
            await MoveAsync(schema, sender, id, "complete", AssessorId,
                """{ "overall_level": 3, "strengths": "Clear.", "improvements": "Earlier escalation.", "plan": "Repeat." }""");

            sender.Sent.Select(sent => (sent.Message.To, sent.CommittedState)).Should().Equal(
                [($"{AssessorId}@mail.test", "requested"), ($"{TraineeId}@mail.test", "completed")],
                "each mail is handed over after the move's save and both holds have committed");
            sender.Sent[0].Message.Subject.Should().Be("Anele Dlamini asks you: Mini-CEX (Paediatrics) · PAED-001");
            sender.Sent[1].Message.Subject.Should().Be("Your Mini-CEX (Paediatrics) · PAED-001 moved to Completed");
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    [Fact]
    public async Task AMoveTheNomineeGateRefuses_MailsNobody_AndLeavesNothingWritten()
    {
        try
        {
            var (schema, typeId, epaId) = await ArrangeAsync();
            var sender = new RecordingSender(schema);
            var id = await CreateDraftAsync(schema, sender, typeId, epaId, assessor: null);

            await using (var db = NewContext(schema))
            {
                var submit = () => Service(db, sender).TransitionAsync(new TransitionActivityInput(
                    id, "submit", TraineeId, Principal(TraineeId), $$"""{ "assessor_user_id": "{{NotAnAssessorId}}" }""", null));
                await submit.Should().ThrowAsync<InvalidOperationException>();

                // As the audit pipeline's catch would: the refused move left nothing for it to commit.
                (await db.SaveChangesAsync()).Should().Be(0);
            }

            sender.Sent.Should().BeEmpty();
            await using (var verify = NewContext(schema))
            {
                var stored = await verify.Activities.AsNoTracking().Include(entity => entity.Transitions).SingleAsync(entity => entity.Id == id);
                stored.CurrentState.Should().Be("draft");
                stored.DataJson.Should().NotContain(NotAnAssessorId);
                stored.Transitions.Should().ContainSingle("only the create's row");
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    private async Task<(string Schema, int TypeId, int EpaId)> ArrangeAsync()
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

        await using (var db = NewContext(schema))
        {
            var institutionId = await db.Institutions.Where(entity => entity.ShortCode == "DEMO").Select(entity => entity.Id).SingleAsync();
            var curriculumId = await db.Curricula
                .Where(entity => entity.Name == "Paediatric EPA Curriculum")
                .Select(entity => entity.Id)
                .SingleAsync();
            var epaId = await db.CurriculumItems
                .Where(item => item.CurriculumId == curriculumId && item.Epa.Code == "PAED-001")
                .Select(item => item.EpaId)
                .SingleAsync();
            var typeId = await db.ActivityTypes.Where(type => type.Key == "mini_cex_cpsa").Select(type => type.Id).SingleAsync();

            Name(NomineeSeed.AddUser(db, TraineeId, institutionId, WombatRoles.Trainee), "Anele", "Dlamini");
            Name(NomineeSeed.AddUser(db, AssessorId, institutionId, WombatRoles.Assessor), "David", "Naidoo");
            Name(NomineeSeed.AddUser(db, NotAnAssessorId, institutionId, WombatRoles.Trainee), "Sipho", "Ndlovu");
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

            return (schema, typeId, epaId);
        }
    }

    private static void Name(Wombat.Infrastructure.Identity.WombatIdentityUser user, string first, string last)
    {
        user.FirstName = first;
        user.LastName = last;
    }

    private static async Task<int> CreateDraftAsync(string schema, RecordingSender sender, int typeId, int epaId, string? assessor)
    {
        var data = $$"""
            {
              "epa_id": {{epaId}},
              {{(assessor is null ? string.Empty : $"\"assessor_user_id\": \"{assessor}\",")}}
              "observed_on": "2026-11-02",
              "setting": "ward",
              "presenting_problem": "Bronchiolitis",
              "complexity": "moderate"
            }
            """;

        await using var db = NewContext(schema);
        return (await Service(db, sender).CreateDraftAsync(
            new CreateActivityInput(typeId, TraineeId, TraineeId, data, Principal(TraineeId)))).Id;
    }

    private static async Task MoveAsync(string schema, RecordingSender sender, int id, string move, string actor, string? patch = null)
    {
        await using var db = NewContext(schema);
        await Service(db, sender).TransitionAsync(new TransitionActivityInput(id, move, actor, Principal(actor), patch, null));
    }

    private static ActivityService Service(ApplicationDbContext db, RecordingSender sender)
    {
        var directory = new FakeUserDirectory()
            .With(new UserIdentityDetails(TraineeId, $"{TraineeId}@mail.test", "Anele", "Dlamini", null, [], [], [WombatRoles.Trainee]))
            .With(new UserIdentityDetails(AssessorId, $"{AssessorId}@mail.test", "David", "Naidoo", null, [], [], [WombatRoles.Assessor]));
        var notices = new AccountNotices(
            directory, sender, Options.Create(new WombatOptions { BaseUrl = "https://wombat.test" }), NullLogger<AccountNotices>.Instance);

        return new ActivityService(
            db,
            new SchemaValidator(),
            new WorkflowEvaluator(),
            new CreditApplier(db),
            new FieldPermissionEvaluator(),
            new FixedClock(Now),
            new EpaCreditLock(db),
            new TraineeCreditLock(db),
            notices);
    }

    private static ClaimsPrincipal Principal(string userId)
        => new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId)], "test"));

    private static ApplicationDbContext NewContext(string schema)
        => new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(TestDatabase.SchemaConnectionString(schema))
            .Options);

    private sealed record SentMail(EmailMessage Message, string? CommittedState);

    /// <summary>Records each mail with the linked activity's state as a second connection reads it at that moment.</summary>
    private sealed class RecordingSender(string schema) : IEmailSender
    {
        public List<SentMail> Sent { get; } = [];

        public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            var id = int.Parse(Regex.Match(message.TextBody, @"/activities/(\d+)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);

            await using var db = NewContext(schema);
            var state = await db.Activities.AsNoTracking()
                .Where(activity => activity.Id == id)
                .Select(activity => activity.CurrentState)
                .SingleOrDefaultAsync(cancellationToken);

            Sent.Add(new SentMail(message, state));
        }
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
