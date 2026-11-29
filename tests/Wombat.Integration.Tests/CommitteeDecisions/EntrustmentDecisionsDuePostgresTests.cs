using System.Globalization;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Application.Features.EntrustmentDecisions;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Integration.Tests.CommitteeDecisions;

/// <summary>
/// T131 slice 6 on a real PostgreSQL server, migrated and seeded with the v11.1 catalogue: the decisions-due query reads
/// the trainee's cadence, the STARs and the agenda lines through Npgsql, and says where each decision stands.
/// </summary>
/// <remarks>
/// The handler tests run on EF InMemory, which translates nothing: not the preferred-profile predicate
/// (<see cref="TraineeScopeResolver" />), the join from a STAR to the sitting that issued it, nor a line's projection
/// through its review, panel and STAR. The schema helpers follow <c>CommitteeEvidenceSnapshotPostgresTests</c>: a schema
/// of the test's own, registered before it is created and dropped in a <c>finally</c>, with <see cref="DisposeAsync" />
/// as a backstop.
/// </remarks>
public sealed class EntrustmentDecisionsDuePostgresTests : IAsyncLifetime
{
    private const string TraineeUserId = "trainee-t131-6";
    private const string ChairUserId = "chair-t131-6";
    private const string MemberUserId = "member-t131-6";

    private static readonly DateOnly Today = new(2026, 9, 24);

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task TheDecisionsDue_ReadTheCadenceTheStarsAndTheAgenda_OnPostgres()
    {
        try
        {
            var schema = await SeededSchemaAsync();
            int hostId, panelId, paed001, firstReviewId;

            await using (var db = NewContext(schema))
            {
                hostId = await db.Institutions.Where(entity => entity.ShortCode == "DEMO").Select(entity => entity.Id).SingleAsync();
                var curriculumId = await db.Curricula
                    .Where(entity => entity.Name == "Paediatric EPA Curriculum" && entity.Version == "11.1")
                    .Select(entity => entity.Id)
                    .SingleAsync();
                paed001 = await db.Epas.Where(epa => epa.Code == "PAED-001" && epa.OwningInstitutionId == null).Select(epa => epa.Id).SingleAsync();

                db.TraineeProfiles.Add(new TraineeProfile
                {
                    UserId = TraineeUserId,
                    InstitutionId = hostId,
                    CurriculumId = curriculumId,
                    ProgrammeStartDate = new DateOnly(2025, 1, 15),
                    ExpectedCompletionDate = new DateOnly(2029, 1, 14)
                });

                var panel = new DecisionPanel
                {
                    Name = "T131 slice 6 CCC",
                    Scope = DecisionPanelScope.Institution,
                    InstitutionId = hostId,
                    CreatedOn = DateTime.UtcNow,
                    Members =
                    [
                        new DecisionPanelMember { UserId = ChairUserId, Role = DecisionPanelMemberRole.Chair },
                        new DecisionPanelMember { UserId = MemberUserId, Role = DecisionPanelMemberRole.Member }
                    ]
                };
                db.DecisionPanels.Add(panel);
                await db.SaveChangesAsync();
                panelId = panel.Id;
            }

            // Semester 1: PAED-001 staged and ratified, every other line left unstaged and so not decided (T361, D53).
            firstReviewId = await ScheduleAsync(schema, panelId, hostId, 2026, 1);
            await using (var db = NewContext(schema))
            {
                await new StartCommitteeReviewCommandHandler(db, FakeUserDirectory.PanelMembersOf(db)).Handle(
                    new StartCommitteeReviewCommand(firstReviewId, Chair()), CancellationToken.None);
            }

            await using (var db = NewContext(schema))
            {
                var evidence = new CommitteeEvidence
                {
                    ReviewId = firstReviewId,
                    SourceType = CommitteeEvidenceSourceType.Activity,
                    ActivityId = 9001,
                    EpaId = paed001,
                    EpaCode = "PAED-001",
                    SourceLabel = "Mini-CEX #9001",
                    Summary = "State: completed.",
                    ObservedOn = new DateOnly(2026, 2, 10)
                };
                db.CommitteeEvidenceItems.Add(evidence);
                await db.SaveChangesAsync();

                var rung = await db.EntrustmentLevels
                    .Where(level => level.Scale.Name == "CPSA Paediatric Entrustment Scale v11.1" && level.Label == "3a")
                    .Select(level => level.Id)
                    .SingleAsync();
                await new StagePendingEntrustmentDecisionCommandHandler(db, FakeUserDirectory.PanelMembersOf(db)).Handle(
                    new StagePendingEntrustmentDecisionCommand(
                        firstReviewId, null, paed001, rung, new DateOnly(2026, 7, 2), null, "Target met.", [evidence.Id], Chair()),
                    CancellationToken.None);
            }

            // T361, D53: the other closing lines are left unstaged; ratify writes them Not decided.
            await using (var db = NewContext(schema))
            {
                await new RecordCommitteeDecisionCommandHandler(db, FakeUserDirectory.CommitteeMembersAt(hostId, ChairUserId, MemberUserId))
                    .Handle(
                        new RecordCommitteeDecisionCommand(
                            firstReviewId, CommitteeDecisionCategory.SatisfactoryProgress, "On track.", null,
                            null,
                            [ChairUserId, MemberUserId], Chair()),
                        CancellationToken.None);
            }

            await using (var db = NewContext(schema))
            {
                await new RatifyCommitteeDecisionCommandHandler(db, FakeUserDirectory.PanelMembersOf(db), TestNotices.None(FakeUserDirectory.PanelMembersOf(db))).Handle(
                    new RatifyCommitteeDecisionCommand(firstReviewId, Chair()), CancellationToken.None);
            }

            var semester1 = await DueAsync(schema, hostId, 2026, 1);

            // Semester 2: a review scheduled, not yet started. Its agenda holds the year's annual EPAs too, so from here
            // they read Scheduled in semester 1's view as well: their window is the year.
            var secondReviewId = await ScheduleAsync(schema, panelId, hostId, 2026, 2);
            var semester2 = await DueAsync(schema, hostId, 2026, 2);

            int starId;
            await using (var db = NewContext(schema))
            {
                starId = await db.EntrustmentDecisions.Where(star => star.TraineeUserId == TraineeUserId).Select(star => star.Id).SingleAsync();
            }

            var mine1 = semester1.Items.Where(item => item.TraineeUserId == TraineeUserId).ToArray();
            mine1.Should().HaveCount(15, "every v11.1 EPA has a cadence, and a semester-1 sitting's period holds each window");
            var decided = mine1.Single(item => item.EpaCode == "PAED-001");
            (decided.Status, decided.ReviewId, decided.EntrustmentDecisionId, decided.MayOpenReview)
                .Should().Be((EntrustmentDecisionDueStatus.Decided, firstReviewId, starId, true));
            mine1.Where(item => item.EpaCode is "PAED-002" or "PAED-004" or "PAED-005" or "PAED-010" or "PAED-012")
                .Should().OnlyContain(item => item.Status == EntrustmentDecisionDueStatus.NotDecided && item.ReviewId == firstReviewId,
                    "due at that sitting, and left unstaged (T361, E3)");
            mine1.Where(item => item.EpaCode is "PAED-003" or "PAED-006")
                .Should().OnlyContain(item => item.Status == EntrustmentDecisionDueStatus.DueByYearEnd);
            mine1.Where(item => item.EpaCode is "PAED-008" or "PAED-009" or "PAED-013")
                .Should().OnlyContain(item => item.Status == EntrustmentDecisionDueStatus.AsOpportunityAllows);
            decided.SchedulePanelId.Should().Be(panelId, "no neonatal panel: the general panel decides every EPA");

            var mine2 = semester2.Items.Where(item => item.TraineeUserId == TraineeUserId).ToArray();
            mine2.Should().HaveCount(15);
            var scheduled = mine2.Single(item => item.EpaCode == "PAED-001");
            (scheduled.Status, scheduled.ReviewId).Should().Be((EntrustmentDecisionDueStatus.Scheduled, secondReviewId));
            mine2.Where(item => item.EpaCode is "PAED-003" or "PAED-008")
                .Should().OnlyContain(item => item.Status == EntrustmentDecisionDueStatus.Scheduled && item.ReviewId == secondReviewId);
            var annualInSemester1 = (await DueAsync(schema, hostId, 2026, 1)).Items
                .Single(item => item.TraineeUserId == TraineeUserId && item.EpaCode == "PAED-003");
            annualInSemester1.Status.Should().Be(
                EntrustmentDecisionDueStatus.Scheduled, "an annual EPA's window is the year, which the new review decides");

            // T131 slice 6 review: the seat the open semester-2 review holds is read on Postgres by the scheduling
            // handler's predicate. T364, F1: a row schedules its own period, an annual EPA's in semester 1 included, so
            // the semester-2 review holds no seat for it there.
            (annualInSemester1.SchedulePeriodKey, annualInSemester1.HoldingReviewId)
                .Should().Be(("2026-1", (int?)null));
            var held = mine2.Single(item => item.EpaCode == "PAED-002");
            (held.HoldingReviewId, held.MayOpenHoldingReview, held.HoldingPanelName, held.ReviewPanelName)
                .Should().Be((secondReviewId, true, "T131 slice 6 CCC", "T131 slice 6 CCC"), "T259: the panel the review sits before");

            // T364, C2: the trainee line, read on Postgres: the seat held by the semester-2 review, its type and day.
            var line = semester2.Trainees.Single(trainee => trainee.UserId == TraineeUserId).SeatLines.Should().ContainSingle().Subject;
            line.Should().Be(new DecisionsDueSeatLineDto(
                panelId, "T131 slice 6 CCC", secondReviewId, "Annual progression", "T131 slice 6 CCC", new DateOnly(2026, 7, 2), true));
            semester2.Trainees.Single(trainee => trainee.UserId == TraineeUserId).CheckIns.Should().BeEmpty();

            // The STAR revoked: its window is to be decided again.
            await using (var db = NewContext(schema))
            {
                var star = await db.EntrustmentDecisions.SingleAsync(entity => entity.Id == starId);
                star.Revoke("Issued in error.", "admin-user", DateTime.UtcNow);
                await db.SaveChangesAsync();
            }

            var revoked = (await DueAsync(schema, hostId, 2026, 1)).Items
                .Single(item => item.TraineeUserId == TraineeUserId && item.EpaCode == "PAED-001");
            (revoked.Status, revoked.EntrustmentDecisionId).Should().Be((EntrustmentDecisionDueStatus.Revoked, starId));
            (revoked.SchedulePeriodKey, revoked.HoldingReviewId).Should().Be(
                ("2026-1", (int?)null), "the semester-1 review is ratified, so nothing holds that seat");
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    private async Task<int> ScheduleAsync(string schema, int panelId, int hostId, int year, int semester)
    {
        await using var db = NewContext(schema);
        var review = await new ScheduleCommitteeReviewCommandHandler(db, FakeUserDirectory.TraineesOf(db)).Handle(
            new ScheduleCommitteeReviewCommand(
                TraineeUserId, panelId, year, semester, new DateOnly(year, 1, 1), new DateOnly(year, 12, 31),
                new DateOnly(2026, 7, 2), Coordinator(hostId)),
            CancellationToken.None);
        return review.Id;
    }

    private async Task<EntrustmentDecisionsDueDto> DueAsync(string schema, int hostId, int year, int semester)
    {
        await using var db = NewContext(schema);
        var due = await new GetEntrustmentDecisionsDueQueryHandler(db, FakeUserDirectory.TraineesOf(db)).Handle(
            new GetEntrustmentDecisionsDueQuery(year, semester, null, Coordinator(hostId), Today),
            CancellationToken.None);
        return due ?? throw new InvalidOperationException("The query returned nothing.");
    }

    private static ClaimsPrincipal Chair()
        => new(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, ChairUserId),
                new Claim(ClaimTypes.Role, WombatRoles.CommitteeMember)
            ],
            "IntegrationTest",
            ClaimTypes.Name,
            ClaimTypes.Role));

    private static ClaimsPrincipal Coordinator(int institutionId)
        => new(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, "coordinator-t131-6"),
                new Claim(ClaimTypes.Role, WombatRoles.Coordinator),
                new Claim(WombatClaimTypes.InstitutionId, institutionId.ToString(CultureInfo.InvariantCulture))
            ],
            "IntegrationTest",
            ClaimTypes.Name,
            ClaimTypes.Role));

    // ---- schemas --------------------------------------------------------------------------------------------------------

    private async Task<string> SeededSchemaAsync()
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

        return schema;
    }

    private ApplicationDbContext NewContext(string schema)
        => new(new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(TestDatabase.SchemaConnectionString(schema)).Options);
}
