using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Scheduling;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Scheduling.Jobs;
using Wombat.Integration.Tests.TestSupport;
using Wombat.Tests.Shared;

namespace Wombat.Integration.Tests.Scheduling;

/// <summary>
/// T403 (Q10, Q20) on a real PostgreSQL server: two runs of <see cref="EntrustmentDecisionExpiryJob" /> a week apart send
/// a STAR's 30-day notice, then its 7-day notice, and record each stage as it is sent; a third run the next day sends
/// nothing. The job's in-memory stage filter and its save, through Npgsql.
/// </summary>
/// <remarks>
/// Isolated as <c>ExpiryNoticePostgresTests</c> is: a migrated schema of its own (<c>it_&lt;guid&gt;</c>), dropped in a
/// finally and again on dispose. The demo catalogue (<see cref="DataSeeder" />) gives the STAR its EPA and level.
/// </remarks>
public sealed class EntrustmentDecisionExpiryPostgresTests : IAsyncLifetime
{
    private const string TraineeUserId = "trainee-t403-expiry";

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task TwoRunsAWeekApart_SendThe30DayThenThe7DayNotice_AndRecordEach()
    {
        try
        {
            var schema = await _schemas.CreateAsync();
            var emailSender = new RecordingEmailSender();
            var services = new ServiceCollection();
            services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(TestDatabase.SchemaConnectionString(schema)));
            services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
            services.AddSingleton<IEmailSender>(emailSender);
            await using var root = services.BuildServiceProvider();

            await using (var migrate = root.CreateAsyncScope())
            {
                var db = migrate.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                await db.Database.MigrateAsync();
                await new DataSeeder(db).SeedAsync();
            }

            // 12 days left at the first run: the 30-day stage; 5 days left at the second: the 7-day stage.
            var firstRun = new DateOnly(2026, 11, 13);
            var expiresOn = firstRun.AddDays(12);
            int starId;
            await using (var arrange = root.CreateAsyncScope())
            {
                starId = await SeedStarAsync(arrange.ServiceProvider.GetRequiredService<ApplicationDbContext>(), expiresOn);
            }

            await RunAsync(root, firstRun);
            emailSender.Sent.Should().ContainSingle().Which.Subject.Should().Be($"Your {Code(root)} STAR expires on {expiresOn:yyyy-MM-dd}");
            MailAssert.Preheader(emailSender.Sent[0].HtmlBody).Should().Be("12 days from today. Then it is no longer in force.");
            (await StageAsync(root, starId)).Should().Be(ExpiryNotice.ThirtyDays);

            await RunAsync(root, firstRun.AddDays(7));
            emailSender.Sent.Should().HaveCount(2);
            MailAssert.Preheader(emailSender.Sent[1].HtmlBody).Should().Be("5 days from today. Then it is no longer in force.");
            (await StageAsync(root, starId)).Should().Be(ExpiryNotice.SevenDays);

            await RunAsync(root, firstRun.AddDays(8));
            emailSender.Sent.Should().HaveCount(2, "the 7-day stage is sent once");
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    private static string Code(IServiceProvider root)
    {
        using var scope = root.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return db.EntrustmentDecisions.Where(star => star.TraineeUserId == TraineeUserId).Select(star => star.Epa.Code).Single();
    }

    private static async Task RunAsync(IServiceProvider root, DateOnly day)
        => await new EntrustmentDecisionExpiryJob(root.GetRequiredService<IServiceScopeFactory>())
            .ExecuteAsync(
                new ScheduledJobContext(day.ToDateTime(new TimeOnly(3, 30), DateTimeKind.Utc), NullLogger.Instance),
                CancellationToken.None);

    private static async Task<ExpiryNotice> StageAsync(IServiceProvider root, int starId)
    {
        await using var scope = root.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return (await db.EntrustmentDecisions.AsNoTracking().SingleAsync(star => star.Id == starId)).ExpiryNoticeSent;
    }

    /// <summary>A trainee with an address and one STAR on the demo EPA, issued by a ratified review.</summary>
    private static async Task<int> SeedStarAsync(ApplicationDbContext db, DateOnly expiresOn)
    {
        var institutionId = await db.Institutions.Where(entity => entity.ShortCode == "DEMO").Select(entity => entity.Id).SingleAsync();
        var epaId = await db.Epas.OrderBy(epa => epa.Id).Select(epa => epa.Id).FirstAsync();
        var levelId = await db.EntrustmentLevels.OrderBy(level => level.Id).Select(level => level.Id).FirstAsync();
        NomineeSeed.AddUser(db, TraineeUserId, institutionId, WombatRoles.Trainee);

        var panel = new DecisionPanel
        {
            Name = "T403 expiry CCC",
            Scope = DecisionPanelScope.Institution,
            InstitutionId = institutionId,
            CreatedOn = DateTime.UtcNow,
            Members = [new DecisionPanelMember { UserId = "chair-1", Role = DecisionPanelMemberRole.Chair }]
        };
        db.DecisionPanels.Add(panel);
        await db.SaveChangesAsync();

        var review = new CommitteeReview
        {
            AcademicYear = 2026,
            Semester = 2,
            PanelId = panel.Id,
            TraineeUserId = TraineeUserId,
            ReviewPeriodFrom = new DateOnly(2026, 1, 1),
            ReviewPeriodTo = new DateOnly(2026, 12, 31),
            ScheduledOn = new DateOnly(2026, 11, 1)
        };
        db.CommitteeReviews.Add(review);
        db.Entry(review).Property(entity => entity.State).CurrentValue = CommitteeReviewState.Ratified;
        await db.SaveChangesAsync();

        var star = EntrustmentDecision.Issue(
            TraineeUserId, epaId, levelId, new DateOnly(2026, 11, 1), expiresOn, review.Id, "chair-1", "Consistent.", StarEvidence.One());
        db.EntrustmentDecisions.Add(star);
        await db.SaveChangesAsync();
        return star.Id;
    }

    private sealed class RecordingEmailSender : IEmailSender
    {
        public List<EmailMessage> Sent { get; } = [];

        public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            Sent.Add(message);
            return Task.CompletedTask;
        }
    }
}
