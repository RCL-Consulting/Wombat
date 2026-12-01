using System.Data.Common;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.ListActivitiesBySubject;
using Wombat.Domain.Activities;
using Wombat.Domain.Curricula;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Integration.Tests.TestSupport;
using Wombat.Tests.Shared;

namespace Wombat.Integration.Tests.Activities;

/// <summary>
/// T343 on a real PostgreSQL server: My activities pages in SQL, and reads the data of the page's rows only. Each command
/// the list sends is recorded with the number of rows its reader returned; the commands that select <c>DataJson</c> may
/// return no more rows than the page holds. Until T343 the list read every row of the subject, with its data, and cut the
/// page in memory, because the E7 names were counted over the rows read. They are counted in SQL now, and still over the
/// subject's whole list: two activities that share a type, an EPA and a date on either side of a page break are both
/// named with their nominee.
/// </summary>
/// <remarks>On the seeded catalogue, in a migrated schema of its own.</remarks>
public sealed class MyActivitiesPagingPostgresTests : IAsyncLifetime
{
    private const string TraineeId = "t343-trainee";
    private const string AssessorId = "t343-assessor";
    private const string OtherAssessorId = "t343-assessor-2";
    private const int Rows = 25;
    private const int PageSize = 20;

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task EachPage_ReadsOnlyItsOwnRowsData_AndE7NamesAcrossThePageBreak()
    {
        try
        {
            var (schema, institutionId, paed001, ids) = await ArrangeAsync();
            var names = new FakeUserDirectory((AssessorId, "David Naidoo"), (OtherAssessorId, "Fatima Khumalo"));
            var trainee = Principal(institutionId);

            var reads = new ReadCounter();
            ActivityListPageDto first, second;
            await using (var db = NewContext(schema, reads))
            {
                first = await new ListActivitiesBySubjectQueryHandler(db, names)
                    .Handle(new ListActivitiesBySubjectQuery(TraineeId, trainee, Page: 1, PageSize: PageSize), CancellationToken.None);
            }

            DataRowsRead(reads).Should().BeLessThanOrEqualTo(PageSize, "only the page's rows are read with their data");

            reads = new ReadCounter();
            await using (var db = NewContext(schema, reads))
            {
                second = await new ListActivitiesBySubjectQueryHandler(db, names)
                    .Handle(new ListActivitiesBySubjectQuery(TraineeId, trainee, Page: 2, PageSize: PageSize), CancellationToken.None);
            }

            DataRowsRead(reads).Should().Be(Rows - PageSize, "page 2 holds the last five rows, and only they are read whole");

            first.TotalCount.Should().Be(Rows);
            second.TotalCount.Should().Be(Rows);
            (first.Page, second.Page).Should().Be((1, 2));
            first.Items.Concat(second.Items).Select(item => item.Id).Should().Equal(ids,
                "newest encounter first, then the most recently updated, across both pages");

            // The pair sharing a type, an EPA and a date straddles the page break, and E7 counts over the whole list.
            first.Items[^1].DisplayName.Should().EndWith(" · Fatima Khumalo");
            second.Items[0].DisplayName.Should().EndWith(" · David Naidoo");
            first.Items[0].DisplayName.Should().NotContain(" · David Naidoo", "a row sharing its key with none is named alone");

            // The EPA filter pages the same way: only the page's rows are read whole.
            reads = new ReadCounter();
            ActivityListPageDto onEpa;
            await using (var db = NewContext(schema, reads))
            {
                onEpa = await new ListActivitiesBySubjectQueryHandler(db, names)
                    .Handle(new ListActivitiesBySubjectQuery(TraineeId, trainee, Page: 1, PageSize: 3) { EpaId = paed001 },
                        CancellationToken.None);
            }

            onEpa.TotalCount.Should().Be(Rows, "every row is a completed Mini-CEX on PAED-001");
            onEpa.Items.Select(item => item.Id).Should().Equal(ids.Take(3));
            DataRowsRead(reads).Should().Be(3);
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>The rows returned by every command that selected an activity's data.</summary>
    private static int DataRowsRead(ReadCounter reads)
    {
        reads.Commands.Should().Contain(command => command.Sql.Contains("\"DataJson\"", StringComparison.Ordinal),
            "the page's rows are read with their data");
        return reads.Commands
            .Where(command => command.Sql.Contains("\"DataJson\"", StringComparison.Ordinal))
            .Sum(command => command.Rows);
    }

    private async Task<(string Schema, int InstitutionId, int Paed001, IReadOnlyList<int> NewestFirst)> ArrangeAsync()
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
            var paed001 = await db.CurriculumItems
                .Where(item => item.CurriculumId == curriculumId && item.Epa.Code == "PAED-001")
                .Select(item => item.EpaId)
                .SingleAsync();
            db.TraineeProfiles.Add(new TraineeProfile
            {
                UserId = TraineeId, InstitutionId = institutionId, CurriculumId = curriculumId,
                ProgrammeStartDate = new DateOnly(2023, 1, 15), ExpectedCompletionDate = new DateOnly(2027, 1, 14),
                IsActive = true
            });

            var typeId = AddType(db);
            var updated = new DateTime(2026, 10, 1, 6, 0, 0, DateTimeKind.Utc);

            // Newest encounter first: row i is observed i days before 1 October. Rows 19 and 20 (0-based) share one date,
            // so they share type, EPA and date and straddle the break between pages 1 and 2; row 19 was updated later and
            // so lists first.
            var activities = new List<Activity>();
            for (var i = 0; i < Rows; i++)
            {
                var day = i <= 19 ? i : i - 1;
                var nominee = i == 19 ? OtherAssessorId : AssessorId;
                activities.Add(Add(db, typeId, institutionId, paed001, new DateOnly(2026, 10, 1).AddDays(-day),
                    updated.AddMinutes(-i),
                    $$"""{ "assessor_user_id": "{{nominee}}", "presenting_problem": "Row {{i}}" }"""));
            }

            await db.SaveChangesAsync();
            return (schema, institutionId, paed001, activities.Select(activity => activity.Id).ToList());
        }
    }

    private static int AddType(ApplicationDbContext db)
    {
        var workflowJson = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Activities", "Seeds", "mini_cex_cpsa", "workflow.json"));
        var publishedOn = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var type = new ActivityType
        {
            Key = "t343_mini_cex_cpsa",
            Name = "Mini-CEX (Paediatrics)",
            Scope = ActivityScope.Global,
            Version = 1,
            IsActive = true,
            SchemaJson = "{}",
            WorkflowJson = workflowJson,
            CreditRulesJson = """{ "counts_for": [] }""",
            OwnerUserId = "system",
            CreatedOn = publishedOn
        };
        type.Versions.Add(new ActivityTypeVersion
        {
            Version = 1,
            SchemaJson = "{}",
            WorkflowJson = workflowJson,
            CreditRulesJson = """{ "counts_for": [] }""",
            PublishedByUserId = "system",
            PublishedOn = publishedOn
        });
        db.ActivityTypes.Add(type);
        db.SaveChanges();
        return type.Id;
    }

    private static Activity Add(
        ApplicationDbContext db, int typeId, int institutionId, int epaId, DateOnly observedOn, DateTime updatedOn, string dataJson)
    {
        var activity = new Activity
        {
            ActivityTypeId = typeId,
            SchemaVersion = 1,
            SubjectUserId = TraineeId,
            CreatedByUserId = TraineeId,
            CurrentState = "completed",
            DataJson = dataJson,
            InstitutionId = institutionId,
            EpaId = epaId,
            CreatedOn = updatedOn.AddDays(-1),
            UpdatedOn = updatedOn,
            ObservedOn = observedOn,
            ObservedOnSource = ObservationDateSource.Declared
        };
        activity.Transitions.Add(new ActivityTransition
        {
            FromState = "requested", ToState = "completed", TransitionKey = "complete", ActorUserId = AssessorId,
            OccurredOn = updatedOn, SnapshotJson = "{}"
        });
        db.Activities.Add(activity);
        return activity;
    }

    private static ClaimsPrincipal Principal(int institutionId)
        => new(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, TraineeId),
            new Claim(WombatClaimTypes.InstitutionId, institutionId.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Role, WombatRoles.Trainee)
        ], "test"));

    private static ApplicationDbContext NewContext(string schema, IInterceptor? interceptor = null)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(TestDatabase.SchemaConnectionString(schema));
        if (interceptor is not null)
        {
            options.AddInterceptors(interceptor);
        }

        return new ApplicationDbContext(options.Options);
    }

    /// <summary>
    /// Each command's text, with the number of rows its reader returned before it was closed. EF counts every
    /// <c>Read()</c> (<see cref="DataReaderClosingEventData.ReadCount" />), the last one that found no row included, and the
    /// list reads each command to its end, so the rows are one fewer.
    /// </summary>
    private sealed class ReadCounter : DbCommandInterceptor
    {
        public List<(string Sql, int Rows)> Commands { get; } = [];

        public override InterceptionResult DataReaderClosing(
            DbCommand command, DataReaderClosingEventData eventData, InterceptionResult result)
        {
            Commands.Add((command.CommandText, Math.Max(0, eventData.ReadCount - 1)));
            return result;
        }

        public override ValueTask<InterceptionResult> DataReaderClosingAsync(
            DbCommand command, DataReaderClosingEventData eventData, InterceptionResult result)
        {
            Commands.Add((command.CommandText, Math.Max(0, eventData.ReadCount - 1)));
            return ValueTask.FromResult(result);
        }
    }
}
