using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Scheduling;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Scheduling.Jobs;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Scheduling;

/// <summary>
/// <see cref="EntrustmentDecisionExpiryJob" />: the South African "today" (T366, G5), and the notices (T403, flow 19, Q10,
/// Q20, T389, T274): one per run, the highest stage passed and not yet sent, never the same stage twice; a deactivated
/// account skipped and its stage left unrecorded; a failed send logged and the next trainee still mailed.
/// </summary>
/// <remarks>
/// T366, G5: the job reads "today" on the South African calendar, as My authorisations does (S3, T325), so a run after
/// South African midnight, before 02:00 SAST, expires a STAR whose expiry date was yesterday there, and the states row's
/// Run now holds at any hour.
/// </remarks>
public sealed class EntrustmentDecisionExpiryJobTests
{
    private static readonly DateOnly ExpiresOn = new(2026, 11, 2);

    private const string Trainee = "trainee-1";

    /// <summary>A run at 03:30 UTC, the cron's moment, on <paramref name="day" />.</summary>
    private static DateTime RunOn(DateOnly day) => day.ToDateTime(new TimeOnly(3, 30), DateTimeKind.Utc);

    [Fact]
    public async Task ARunAfterSouthAfricanMidnight_ExpiresAStarWhoseExpiryDateWasYesterdayThere()
    {
        var (provider, _) = BuildServices();
        await SeedAsync(provider, (Trainee, ExpiresOn));

        // 22:30 UTC on 2026-11-02 is 00:30 SAST on 2026-11-03.
        await RunAsync(provider, new DateTime(2026, 11, 2, 22, 30, 0, DateTimeKind.Utc));

        (await StarAsync(provider)).Status.Should().Be(EntrustmentDecisionStatus.Expired);
    }

    [Fact]
    public async Task ARunBeforeSouthAfricanMidnight_LeavesItInForce_OnItsLastDay()
    {
        var (provider, _) = BuildServices();
        await SeedAsync(provider, (Trainee, ExpiresOn));

        // 21:30 UTC on 2026-11-02 is 23:30 SAST, still its expiry date.
        await RunAsync(provider, new DateTime(2026, 11, 2, 21, 30, 0, DateTimeKind.Utc));

        (await StarAsync(provider)).Status.Should().Be(EntrustmentDecisionStatus.Active);
    }

    // ---- Q20: the stages ------------------------------------------------------------------------------------------

    /// <summary>
    /// Q20 (R3-S03, S04, S05): with 19 days left the 30-day notice; daily runs send nothing more until 7 days are left,
    /// then the 7-day notice, then nothing until it expires, then the expired notice once. Never the same stage twice.
    /// </summary>
    [Fact]
    public async Task DailyRuns_SendThe30DayThenThe7DayNotice_ThenTheExpiredOne_EachOnce()
    {
        var expiresOn = new DateOnly(2026, 12, 2);
        var (provider, sender) = BuildServices();
        await SeedAsync(provider, (Trainee, expiresOn));

        for (var day = new DateOnly(2026, 11, 13); day <= new DateOnly(2026, 12, 4); day = day.AddDays(1))
        {
            await RunAsync(provider, RunOn(day));
        }

        sender.Sent.Select(mail => mail.Subject).Should().Equal(
            "Your PAED-010 STAR expires on 2026-12-02",
            "Your PAED-010 STAR expires on 2026-12-02",
            "Your PAED-010 STAR has expired");
        MailAssert.Preheader(sender.Sent[0].HtmlBody).Should().Be("19 days from today. Then it is no longer in force.");
        MailAssert.Preheader(sender.Sent[1].HtmlBody).Should().Be("7 days from today. Then it is no longer in force.");
        MailAssert.Preheader(sender.Sent[2].HtmlBody).Should().Be("Its last day was 2026-12-02.");
        (await StarAsync(provider)).ExpiryNoticeSent.Should().Be(ExpiryNotice.SevenDays);
    }

    /// <summary>Q20: a STAR issued with 5 days left gets the 7-day notice alone, and the 30-day one never.</summary>
    [Fact]
    public async Task AStarWithFiveDaysLeft_GetsOnlyThe7DayNotice()
    {
        var (provider, sender) = BuildServices();
        await SeedAsync(provider, (Trainee, new DateOnly(2026, 11, 30)));

        await RunAsync(provider, RunOn(new DateOnly(2026, 11, 25)));
        await RunAsync(provider, RunOn(new DateOnly(2026, 11, 26)));

        var mail = sender.Sent.Should().ContainSingle().Which;
        mail.TextBody.Should().Contain(
            "Your STAR for PAED-010 at level 4 expires on 2026-11-30, 5 days from today. After that day it is no longer in force.");
        (await StarAsync(provider)).ExpiryNoticeSent.Should().Be(ExpiryNotice.SevenDays);
    }

    /// <summary>Q20: on its last two days the notice says "tomorrow" and "today", never "1 days" or "0 days".</summary>
    [Theory]
    [InlineData(1, "Tomorrow. Then it is no longer in force.",
        "Your STAR for PAED-010 at level 4 expires tomorrow, 2026-12-02. After that day it is no longer in force.")]
    [InlineData(0, "Today is its last day.",
        "Your STAR for PAED-010 at level 4 expires today, 2026-12-02. After today it is no longer in force.")]
    public async Task OnItsLastTwoDays_TheNoticeSaysTomorrowOrToday(int daysLeft, string preheader, string sentence)
    {
        var expiresOn = new DateOnly(2026, 12, 2);
        var (provider, sender) = BuildServices();
        await SeedAsync(provider, (Trainee, expiresOn));

        await RunAsync(provider, RunOn(expiresOn.AddDays(-daysLeft)));

        var mail = sender.Sent.Should().ContainSingle().Which;
        MailAssert.Preheader(mail.HtmlBody).Should().Be(preheader);
        mail.TextBody.Should().Contain(sentence).And.NotMatchRegex(@"\b[01] days");
    }

    /// <summary>Q20, R3-S03: 31 days left is outside the window; nothing is sent or recorded.</summary>
    [Fact]
    public async Task ThirtyOneDaysLeft_SendsNothing()
    {
        var (provider, sender) = BuildServices();
        await SeedAsync(provider, (Trainee, new DateOnly(2026, 12, 2)));

        await RunAsync(provider, RunOn(new DateOnly(2026, 11, 1)));

        sender.Sent.Should().BeEmpty();
        (await StarAsync(provider)).ExpiryNoticeSent.Should().Be(ExpiryNotice.None);
    }

    // ---- T389: who is skipped --------------------------------------------------------------------------------------

    /// <summary>
    /// T389: a deactivated account is skipped and its stage not recorded, so once reactivated it gets the notice while it
    /// is still due. A sign-in lockout of minutes is not a deactivation.
    /// </summary>
    [Fact]
    public async Task ADeactivatedTrainee_IsSkipped_AndTheStageIsNotRecorded()
    {
        var (provider, sender) = BuildServices();
        await SeedAsync(provider, ("trainee-locked", new DateOnly(2026, 12, 2)), ("trainee-mistyped", new DateOnly(2026, 12, 2)));
        await WithUserAsync(provider, "trainee-locked", user => user.LockoutEnd = UserDeactivation.IndefiniteLockoutEnd);
        await WithUserAsync(provider, "trainee-mistyped", user => user.LockoutEnd = DateTimeOffset.UtcNow.AddMinutes(15));

        var logger = await RunAsync(provider, RunOn(new DateOnly(2026, 11, 13)));

        sender.Recipients.Should().Equal(RecordingEmailSender.EmailOf("trainee-mistyped"));
        (await StarAsync(provider, "trainee-locked")).ExpiryNoticeSent.Should().Be(ExpiryNotice.None);
        logger.Entries.Single(entry => entry.Values.ContainsKey("SkippedCount")).Count("SkippedCount").Should().Be(1);

        await WithUserAsync(provider, "trainee-locked", user => user.LockoutEnd = null);
        await RunAsync(provider, RunOn(new DateOnly(2026, 11, 14)));

        sender.Recipients.Should().Equal(RecordingEmailSender.EmailOf("trainee-mistyped"), RecordingEmailSender.EmailOf("trainee-locked"));
        (await StarAsync(provider, "trainee-locked")).ExpiryNoticeSent.Should().Be(ExpiryNotice.ThirtyDays);
    }

    // ---- T274's mail half ------------------------------------------------------------------------------------------

    /// <summary>T274 (K21): one trainee's failed send is logged by id and counted, its stage left for the next run.</summary>
    [Fact]
    public async Task AFailedSend_IsLoggedAndCounted_AndTheNextTraineeIsStillMailed()
    {
        var failing = new FailingForEmailSender(RecordingEmailSender.EmailOf("trainee-failing"));
        var (provider, _) = BuildServices(failing);
        await SeedAsync(provider, ("trainee-failing", new DateOnly(2026, 12, 2)), ("trainee-fine", new DateOnly(2026, 12, 2)));

        var logger = await RunAsync(provider, RunOn(new DateOnly(2026, 11, 13)));

        failing.Attempts.Should().Be(2);
        failing.Recipients.Should().Equal(RecordingEmailSender.EmailOf("trainee-fine"));
        var error = logger.Entries.Should().ContainSingle(entry => entry.Level == LogLevel.Error).Which;
        error.Values["UserId"].Should().Be("trainee-failing");
        logger.Entries.Single(entry => entry.Values.ContainsKey("FailedCount")).Count("FailedCount").Should().Be(1);
        (await StarAsync(provider, "trainee-failing")).ExpiryNoticeSent.Should().Be(ExpiryNotice.None, "a failed stage is sent again");
        (await StarAsync(provider, "trainee-fine")).ExpiryNoticeSent.Should().Be(ExpiryNotice.ThirtyDays);
    }

    // ---- the mails and the description -----------------------------------------------------------------------------

    /// <summary>T403 (R3-S03, S05): the shell, the twins, the links absolute; the tags kept; the reason never.</summary>
    [Fact]
    public async Task TheNotices_AreTheBoardsMails()
    {
        var (provider, sender) = BuildServices(baseUrl: "https://wombat.rcl.co.za");
        await SeedAsync(provider, (Trainee, new DateOnly(2026, 12, 2)));

        await RunAsync(provider, RunOn(new DateOnly(2026, 11, 13)));
        await RunAsync(provider, RunOn(new DateOnly(2026, 12, 3)));

        sender.Sent.Should().HaveCount(2);
        var (expiring, expired) = (sender.Sent[0], sender.Sent[1]);
        expiring.Tags.Should().Equal("entrustment", "expiring");
        expired.Tags.Should().Equal("entrustment", "expired");
        foreach (var mail in sender.Sent)
        {
            MailAssert.Shell(mail);
            MailAssert.TwinsAgree(mail);
            MailAssert.LinksAbsolute(mail, "https://wombat.rcl.co.za");
            MailAssert.HoldsNone(mail, "Leads the team.");
            mail.TextBody.Should().Contain("EPA: PAED-010 — Leading a team\nLevel: 4\n")
                .And.Contain("Open My authorisations:\nhttps://wombat.rcl.co.za/portfolio/authorisations");
        }

        expiring.TextBody.Should().Contain(
            "You got this email because a STAR issued to you expires within 30 days. Wombat sends this notice at 30 days and at 7 days before.");
        expired.TextBody.Should().StartWith(
            "A STAR has expired\n\nYour STAR for PAED-010 at level 4 has expired: its last day was 2026-12-02. It is no longer in force.\n\n" +
            "My authorisations lists it under No longer in force.\n\n");
    }

    [Fact]
    public void TheDescription_SaysWhichNoticesItSends()
        => new EntrustmentDecisionExpiryJob(new ServiceCollection().BuildServiceProvider().GetRequiredService<IServiceScopeFactory>())
            .Description.Should().Be(
                "Expires STARs past their last day, and mails each trainee a notice at 30 days and at 7 days before, and once when it expires.");

    // ---- helpers ---------------------------------------------------------------------------------------------------

    private static (ServiceProvider Provider, RecordingEmailSender Sender) BuildServices(IEmailSender? sender = null, string? baseUrl = null)
    {
        var recording = new RecordingEmailSender();
        var dbName = Guid.NewGuid().ToString();
        var services = new ServiceCollection();
        services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(dbName));
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddSingleton(sender ?? recording);
        if (baseUrl is not null)
        {
            services.AddSingleton(Options.Create(new WombatOptions { BaseUrl = baseUrl }));
        }

        return (services.BuildServiceProvider(), recording);
    }

    /// <summary>The EPA, its level, and one STAR per trainee, each trainee an account with an address.</summary>
    private static async Task SeedAsync(ServiceProvider provider, params (string TraineeId, DateOnly ExpiresOn)[] stars)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Set<Epa>().Add(new Epa { Id = 10, SubSpecialityId = 9, Code = "PAED-010", Title = "Leading a team", IsActive = true });
        db.Set<EntrustmentLevel>().Add(new EntrustmentLevel { Id = 4, ScaleId = 1, Order = 4, Label = "4" });
        var line = new CommitteeEvidence
        {
            Id = 501, ReviewId = 1, SourceType = CommitteeEvidenceSourceType.Activity, ActivityId = 101, EpaId = 10,
            EpaCode = "PAED-010", SourceLabel = "Mini-CEX #101", Summary = "State: completed.", ObservedOn = new DateOnly(2026, 9, 1)
        };
        foreach (var (traineeId, expiresOn) in stars)
        {
            NomineeSeed.AddUser(db, traineeId, 1, WombatRoles.Trainee);
            db.Set<EntrustmentDecision>().Add(EntrustmentDecision.Issue(
                traineeId, 10, 4, new DateOnly(2026, 10, 13), expiresOn, 1, "chair-1", "Leads the team.",
                [EntrustmentEvidenceLink.FromSnapshot(line)]));
        }

        await db.SaveChangesAsync();
    }

    private static async Task WithUserAsync(ServiceProvider provider, string userId, Action<WombatIdentityUser> change)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        change(await db.Users.SingleAsync(user => user.Id == userId));
        await db.SaveChangesAsync();
    }

    private static async Task<CapturingLogger> RunAsync(ServiceProvider provider, DateTime utcNow)
    {
        var logger = new CapturingLogger();
        await new EntrustmentDecisionExpiryJob(provider.GetRequiredService<IServiceScopeFactory>())
            .ExecuteAsync(new ScheduledJobContext(utcNow, logger), CancellationToken.None);
        return logger;
    }

    private static async Task<EntrustmentDecision> StarAsync(ServiceProvider provider, string traineeId = Trainee)
    {
        using var read = provider.CreateScope();
        return await read.ServiceProvider.GetRequiredService<ApplicationDbContext>()
            .Set<EntrustmentDecision>().AsNoTracking().SingleAsync(decision => decision.TraineeUserId == traineeId);
    }
}
