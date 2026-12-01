using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Options;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Scheduling;
using Wombat.Domain.Activities;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Scheduling;
using Wombat.Infrastructure.Scheduling.Jobs;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Scheduling;

/// <summary>
/// <see cref="AssessorPendingNudgeJob" />: whom it writes to about activities waiting on them, and what it says it skipped.
/// </summary>
/// <remarks>
/// <para>
/// T102: the job reads the workflow of the version each activity is PINNED to, as the inbox does, never the type's live
/// one. The nominee gate judged the pinned version's <c>field:</c> rules when the activity was filed, so the pinned
/// version's field is the one holding a vetted person. A republish that moves the assessor rule to another field must
/// not redirect the reminder for activities already in flight: the other field may be empty, or name someone the gate
/// never judged as the actor.
/// </para>
/// <para>
/// T151, D50: it does not write to a deactivated account or to a user who opted out of digest emails, and it does write
/// to a nominee who has since lost the Assessor role or moved institution, because T102 lets them complete what was
/// handed to them. Every run logs one line counting whom it nudged and whom it skipped, by reason. Each test below has a
/// nominee who IS written to beside the one who is not, so "nothing was sent" can never pass for the wrong reason.
/// </para>
/// </remarks>
public sealed class AssessorPendingNudgeJobTests
{
    private const int ActivityTypeId = 1;
    private const int InstitutionId = 10;

    private const string TraineeId = "trainee-1";
    private const string PinnedAssessorId = "assessor-v1";
    private const string LiveVersionAssessorId = "assessor-v2";

    /// <summary>The nominee every T151 test nudges beside the one it skips: active, an Assessor, at the activity's institution.</summary>
    private const string ActiveAssessorId = "assessor-active";

    [Fact]
    public async Task AnActivityPinnedToV1_IsNudgedThroughV1sAssessorField_EvenThoughTheLiveVersionNamesAnotherField()
    {
        // Both fields are filled with different people, so reading the live version would not merely skip the nudge;
        // it would email the wrong person. That is the failure this pins.
        var (provider, emailSender) = BuildServices();
        await SeedAsync(provider, (SchemaVersion: 1, DaysAgo: 10));

        await RunAsync(provider);

        var sent = emailSender.Sent;
        sent.Should().ContainSingle();
        sent[0].To.Should().Be(EmailOf(PinnedAssessorId));
        sent[0].TextBody.Should().Contain("Mini-CEX").And.Contain("Thandi Trainee");
        sent.Should().NotContain(message => message.To == EmailOf(LiveVersionAssessorId));
    }

    [Fact]
    public async Task ActivitiesPinnedToDifferentVersions_AreEachNudgedThroughTheirOwnVersionsField()
    {
        // The control: the job reads the version per activity. Reading the live workflow for both would send both to the
        // v2 assessor; reading the first version for both would send both to the v1 assessor. Either way one person
        // would get two items and the other none.
        var (provider, emailSender) = BuildServices();
        await SeedAsync(provider, (SchemaVersion: 1, DaysAgo: 10), (SchemaVersion: 2, DaysAgo: 8));

        await RunAsync(provider);

        var sent = emailSender.Sent;
        sent.Select(message => message.To).Should().BeEquivalentTo([EmailOf(PinnedAssessorId), EmailOf(LiveVersionAssessorId)]);
        sent.Single(message => message.To == EmailOf(PinnedAssessorId)).TextBody.Should().Contain("waiting 10 days").And.NotContain("waiting 8 days");
        sent.Single(message => message.To == EmailOf(LiveVersionAssessorId)).TextBody.Should().Contain("waiting 8 days").And.NotContain("waiting 10 days");
    }

    // ---- T151, D50: whom the nudge writes to ------------------------------------------------------------------

    [Fact]
    public async Task ADeactivatedNominee_IsNotWrittenTo_AndIsCountedAsDeactivated()
    {
        // An administrator's lock: indefinite, as UserAdministrationService writes it.
        var (provider, emailSender) = BuildServices();
        await SeedNomineesAsync(provider, [ActiveAssessorId, "assessor-deactivated"], db =>
        {
            NomineeSeed.AddUser(db, ActiveAssessorId, InstitutionId, WombatRoles.Assessor);
            NomineeSeed.AddUser(db, "assessor-deactivated", InstitutionId, UserDeactivation.IndefiniteLockoutEnd, WombatRoles.Assessor);
        });

        var logger = await RunAsync(provider);

        emailSender.Recipients.Should().Equal(EmailOf(ActiveAssessorId));
        Summary(logger).Should().Be(new NudgeSummary(Nudged: 1, NudgedActivities: 1, Deactivated: 1));
    }

    [Fact]
    public async Task ANomineeLockedOutByFailedPasswords_IsStillNudged()
    {
        // Identity's brute-force lockout writes the same column minutes out and lifts itself. Treating it as a
        // deactivation would let anyone silence an assessor's reminder by typing five wrong passwords at their account.
        var (provider, emailSender) = BuildServices();
        await SeedNomineesAsync(provider, [ActiveAssessorId, "assessor-locked-out"], db =>
        {
            NomineeSeed.AddUser(db, ActiveAssessorId, InstitutionId, WombatRoles.Assessor);
            NomineeSeed.AddUser(db, "assessor-locked-out", InstitutionId, DateTimeOffset.UtcNow.AddMinutes(15), WombatRoles.Assessor);
        });

        var logger = await RunAsync(provider);

        emailSender.Recipients.Should().BeEquivalentTo([EmailOf(ActiveAssessorId), EmailOf("assessor-locked-out")]);
        Summary(logger).Should().Be(new NudgeSummary(Nudged: 2, NudgedActivities: 2));
    }

    [Fact]
    public async Task ANomineeWhoOptedOutOfDigestEmails_IsNotWrittenTo_AndIsCountedAsOptedOut()
    {
        // The nudge is a digest (D50), so the T026 objection flag covers it.
        var (provider, emailSender) = BuildServices();
        await SeedNomineesAsync(provider, [ActiveAssessorId, "assessor-opted-out"], db =>
        {
            NomineeSeed.AddUser(db, ActiveAssessorId, InstitutionId, WombatRoles.Assessor);
            NomineeSeed.AddUser(db, "assessor-opted-out", InstitutionId, WombatRoles.Assessor).OptOutOfDigestEmails = true;
        });

        var logger = await RunAsync(provider);

        emailSender.Recipients.Should().Equal(EmailOf(ActiveAssessorId));
        Summary(logger).Should().Be(new NudgeSummary(Nudged: 1, NudgedActivities: 1, OptedOut: 1));
    }

    [Fact]
    public async Task AnErasedNominee_IsCountedOnce_AsDeactivated()
    {
        // An erasure leaves an account deactivated, opted out and without an email all at once (ErasureExecutor).
        // It is one person skipped, so it is one count, under the reason that says the most.
        var (provider, emailSender) = BuildServices();
        await SeedNomineesAsync(provider, [ActiveAssessorId, "assessor-erased"], db =>
        {
            NomineeSeed.AddUser(db, ActiveAssessorId, InstitutionId, WombatRoles.Assessor);
            var erased = NomineeSeed.AddUser(db, "assessor-erased", institutionId: null, UserDeactivation.IndefiniteLockoutEnd);
            erased.Email = null;
            erased.NormalizedEmail = null;
            erased.FirstName = string.Empty;
            erased.LastName = string.Empty;
            erased.OptOutOfDigestEmails = true;
        });

        var logger = await RunAsync(provider);

        emailSender.Recipients.Should().Equal(EmailOf(ActiveAssessorId));
        Summary(logger).Should().Be(new NudgeSummary(Nudged: 1, NudgedActivities: 1, Deactivated: 1));
    }

    [Fact]
    public async Task AnIdNamingNoAccount_IsCountedAsUnknown()
    {
        // Before T151 this was a silent `continue`: the job could not say it had skipped anyone.
        var (provider, emailSender) = BuildServices();
        await SeedNomineesAsync(provider, [ActiveAssessorId, "no-such-user"], db =>
            NomineeSeed.AddUser(db, ActiveAssessorId, InstitutionId, WombatRoles.Assessor));

        var logger = await RunAsync(provider);

        emailSender.Recipients.Should().Equal(EmailOf(ActiveAssessorId));
        Summary(logger).Should().Be(new NudgeSummary(Nudged: 1, NudgedActivities: 1, UnknownUser: 1));
    }

    [Fact]
    public async Task ANomineeWithoutAnEmailAddress_IsCountedAsHavingNone()
    {
        var (provider, emailSender) = BuildServices();
        await SeedNomineesAsync(provider, [ActiveAssessorId, "assessor-no-email"], db =>
        {
            NomineeSeed.AddUser(db, ActiveAssessorId, InstitutionId, WombatRoles.Assessor);
            var noEmail = NomineeSeed.AddUser(db, "assessor-no-email", InstitutionId, WombatRoles.Assessor);
            noEmail.Email = null;
            noEmail.NormalizedEmail = null;
        });

        var logger = await RunAsync(provider);

        emailSender.Recipients.Should().Equal(EmailOf(ActiveAssessorId));
        Summary(logger).Should().Be(new NudgeSummary(Nudged: 1, NudgedActivities: 1, NoEmail: 1));
    }

    [Fact]
    public async Task ANomineeWhoHasSinceLostTheAssessorRoleAndMovedInstitution_IsStillNudged()
    {
        // D50: the nominee gate judged them eligible when the activity was handed to them, and T102 lets them complete
        // it afterwards. They are the one person able to act, so re-reading NomineeDirectory here would silence the
        // reminder for exactly the activity that is stuck.
        var (provider, emailSender) = BuildServices();
        await SeedNomineesAsync(provider, [ActiveAssessorId, "assessor-moved"], db =>
        {
            NomineeSeed.AddUser(db, ActiveAssessorId, InstitutionId, WombatRoles.Assessor);
            NomineeSeed.AddUser(db, "assessor-moved", institutionId: 99, WombatRoles.Trainee);
        });

        var logger = await RunAsync(provider);

        emailSender.Recipients.Should().BeEquivalentTo([EmailOf(ActiveAssessorId), EmailOf("assessor-moved")]);
        emailSender.Sent.Single(message => message.To == EmailOf("assessor-moved")).TextBody.Should().Contain("Thandi Trainee");
        Summary(logger).Should().Be(new NudgeSummary(Nudged: 2, NudgedActivities: 2));
    }

    [Fact]
    public async Task SkipsAreCountedPerNominee_NotPerActivity()
    {
        // Two activities each wait on the deactivated nominee and on the active one. One person skipped is one count,
        // and the active nominee gets one email listing both.
        var (provider, emailSender) = BuildServices();
        await SeedNomineesAsync(provider, [ActiveAssessorId, ActiveAssessorId, "assessor-deactivated", "assessor-deactivated"], db =>
        {
            NomineeSeed.AddUser(db, ActiveAssessorId, InstitutionId, WombatRoles.Assessor);
            NomineeSeed.AddUser(db, "assessor-deactivated", InstitutionId, UserDeactivation.IndefiniteLockoutEnd, WombatRoles.Assessor);
        });

        var logger = await RunAsync(provider);

        emailSender.Recipients.Should().Equal(EmailOf(ActiveAssessorId));
        Summary(logger).Should().Be(new NudgeSummary(Nudged: 1, NudgedActivities: 2, Deactivated: 1));
    }

    [Fact]
    public async Task ARunWithNothingPending_StillLogsItsOneLine()
    {
        // One line per run, whatever happened: a quiet day must read apart from a day on which every nominee was skipped.
        var (provider, emailSender) = BuildServices();
        await SeedNomineesAsync(provider, [], db => NomineeSeed.AddUser(db, ActiveAssessorId, InstitutionId, WombatRoles.Assessor));

        var logger = await RunAsync(provider);

        emailSender.Sent.Should().BeEmpty();
        Summary(logger).Should().Be(new NudgeSummary());
    }

    // ---- T283: what became of the nudges -------------------------------------------------------------------------

    [Fact]
    public async Task EachNudge_IsHandedOverKeyedForItsRun_AndTheRunCountsThoseNotDelivered()
    {
        var (provider, emailSender) = BuildServices();
        await SeedNomineesAsync(provider, [ActiveAssessorId, "assessor-unreachable"], db =>
        {
            NomineeSeed.AddUser(db, ActiveAssessorId, InstitutionId, WombatRoles.Assessor);
            NomineeSeed.AddUser(db, "assessor-unreachable", InstitutionId, WombatRoles.Assessor);
        });

        var logger = await RunAsync(provider);

        emailSender.Sent.ShouldAllCarryOneRunKey();
        Summary(logger).Should().Be(new NudgeSummary(Nudged: 2, NudgedActivities: 2));

        await JobMailReports.ReportAsync(provider, emailSender.Sent, EmailOf("assessor-unreachable"));

        logger.Entries.Should().HaveCount(2);
        logger.Entries[0].Values.Should().ContainKey("NudgedCount", "the job line comes first");
        var line = logger.DeliveryLine();
        line.Level.Should().Be(LogLevel.Warning);
        line.Values["JobName"].Should().Be(nameof(AssessorPendingNudgeJob));
        line.Count("SentCount").Should().Be(1);
        line.Count("NotDeliveredCount").Should().Be(1);
    }

    // ---- T358 (review 3, review 11): the one setting, and the days phrase -----------------------------------------

    /// <summary>
    /// Review 11: the nudge's days are <see cref="DashboardThresholds.AssessorNudgeDays" />, read for its cutoff and its
    /// description, where both wrote 5 by hand; the rule line on Waiting for assessors reads the same number.
    /// </summary>
    [Fact]
    public async Task TheCutoffAndTheDescription_ReadTheNudgeDaysSetting()
    {
        var (provider, emailSender) = BuildServices();
        await SeedAsync(provider, (SchemaVersion: 1, DaysAgo: 3));

        await RunAsync(provider);
        emailSender.Sent.Should().BeEmpty("by default the nudge waits 5 days, and this request has waited 3");

        await RunAsync(provider, new DashboardThresholds { AssessorNudgeDays = 2 });
        emailSender.Sent.Should().ContainSingle("at 2 days the request is past the cutoff");

        Job(provider).Description.Should().Be(
            "Nudges assessors about activities waiting for their assessment for more than 5 days.", "T400, T15: the Schedule column says when");
        Job(provider, new DashboardThresholds { AssessorNudgeDays = 2 }).Description.Should().Contain("for more than 2 days");
        new DashboardThresholds().AssessorNudgeDays.Should().Be(5);
    }

    /// <summary>
    /// T351 (R3): the nudge counts a wait from the newest move, as the inbox and Waiting for assessors do. An assessor's
    /// save on a request eight days old bumps <c>UpdatedOn</c> and moves nothing: the request is still nudged, "waiting 8
    /// days".
    /// </summary>
    [Fact]
    public async Task ASaveWithoutAMove_RestartsNoWait_TheRequestIsStillNudged()
    {
        var (provider, emailSender) = BuildServices();
        await SeedAsync(provider, (SchemaVersion: 1, DaysAgo: 8));
        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var activity = await db.Activities.SingleAsync();
            activity.UpdatedOn = DateTime.UtcNow.AddMinutes(-5);
            await db.SaveChangesAsync();
        }

        await RunAsync(provider);

        var mail = emailSender.Sent.Should().ContainSingle("the save restarts no wait").Subject;
        mail.TextBody.Should().Contain("waiting 8 days");
    }

    /// <summary>Review 3, K19: a wait of one day reads "waiting 1 day", never "waiting 1 days".</summary>
    [Fact]
    public async Task OneDaysWait_ReadsWaitingOneDay()
    {
        var (provider, emailSender) = BuildServices();
        await SeedAsync(provider, (SchemaVersion: 1, DaysAgo: 1));

        await RunAsync(provider, new DashboardThresholds { AssessorNudgeDays = 0 });

        var mail = emailSender.Sent.Single();
        mail.TextBody.Should().Contain("from Thandi Trainee, waiting 1 day").And.NotContain("1 days").And.NotContain("0 days");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("Waiting 1 day. It is in your Activity inbox.");
    }

    [Theory]
    [InlineData(0, "waiting less than a day")]
    [InlineData(1, "waiting 1 day")]
    [InlineData(8, "waiting 8 days")]
    public void TheDaysPhrase_IsWholeDays_AndUnderADayIsLessThanADay(int days, string expected)
        => AssessorPendingNudgeEmail.WaitingPhrase(days).Should().Be(expected);

    /// <summary>T403 (R3-N01): one request's subject names it and its registrar; the tags are kept (K22).</summary>
    [Fact]
    public async Task OneRequest_IsNamedInTheSubject_AndTheTagsAreKept()
    {
        var (provider, emailSender) = BuildServices();
        await SeedAsync(provider, (SchemaVersion: 1, DaysAgo: 6));

        await RunAsync(provider);

        var mail = emailSender.Sent.Single();
        mail.Subject.Should().Be("1 request waits for you: Mini-CEX from Thandi Trainee");
        mail.Tags.Should().Equal("nudge", "assessor-pending");
        mail.TextBody.Should().Contain("This request names you and has waited more than 5 days:");
        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
    }

    /// <summary>
    /// T403, M2: each item is "‹type› · ‹EPA code› · ‹encounter date›", the EPA only when one is set and the date only
    /// when its author declared it, linked to the activity; oldest first.
    /// </summary>
    [Fact]
    public async Task EachItem_ReadsItsEpaAndDeclaredDate_ByM2_OldestFirst()
    {
        var (provider, emailSender) = BuildServices();
        int withBoth, withEpaOnly, withNeither;
        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            AddActivityType(db);
            db.Set<Epa>().Add(new Epa { Id = 2, SubSpecialityId = 9, Code = "PAED-002", Title = "Ward care", IsActive = true });
            var both = AddPendingActivity(db, 1, 9, Nominee(PinnedAssessorId));
            both.EpaId = 2;
            both.ObservedOn = new DateOnly(2026, 11, 10);
            both.ObservedOnSource = ObservationDateSource.Declared;
            var epaOnly = AddPendingActivity(db, 1, 12, Nominee(PinnedAssessorId));
            epaOnly.EpaId = 2;
            epaOnly.ObservedOnSource = ObservationDateSource.CreatedOn;
            var neither = AddPendingActivity(db, 1, 7, Nominee(PinnedAssessorId));
            neither.ObservedOnSource = ObservationDateSource.CreatedOn;
            db.Users.AddRange(User(TraineeId, "Nomsa", "Mahlangu"), User(PinnedAssessorId, "Fatima", "Khumalo"));
            await db.SaveChangesAsync();
            (withBoth, withEpaOnly, withNeither) = (both.Id, epaOnly.Id, neither.Id);
        }

        await RunAsync(provider);

        var text = emailSender.Sent.Single().TextBody;
        text.Should().Contain(
            $"  - Mini-CEX · PAED-002: from Nomsa Mahlangu, waiting 12 days\n    /activities/{withEpaOnly}\n" +
            $"  - Mini-CEX · PAED-002 · 2026-11-10: from Nomsa Mahlangu, waiting 9 days\n    /activities/{withBoth}\n" +
            $"  - Mini-CEX: from Nomsa Mahlangu, waiting 7 days\n    /activities/{withNeither}\n",
            "oldest first, and the date only where it was declared");
        emailSender.Sent.Single().Subject.Should().Be("3 requests wait for you");
        MailAssert.Preheader(emailSender.Sent.Single().HtmlBody).Should().Be("The oldest has waited 12 days. They are in your Activity inbox.");
    }

    /// <summary>T403, T4: at most ten listed, then "and ‹n› more in your Activity inbox." with the inbox linked.</summary>
    [Fact]
    public async Task TwelveRequests_ListTen_ThenSayHowManyMore()
    {
        var (provider, emailSender) = BuildServices();
        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            AddActivityType(db);
            for (var index = 0; index < 12; index++)
            {
                AddPendingActivity(db, 1, 6 + index, Nominee(PinnedAssessorId));
            }

            db.Users.AddRange(User(TraineeId, "Nomsa", "Mahlangu"), User(PinnedAssessorId, "Thandi", "Zulu"));
            await db.SaveChangesAsync();
        }

        await RunAsync(provider);

        var mail = emailSender.Sent.Single();
        mail.Subject.Should().Be("12 requests wait for you");
        mail.TextBody.Split('\n').Count(line => line.StartsWith("  - ", StringComparison.Ordinal)).Should().Be(10);
        mail.TextBody.Should().Contain("These requests name you and have waited more than 5 days, oldest first:")
            .And.Contain("\n\nand 2 more in your Activity inbox.\n/activities/inbox\n");
        mail.HtmlBody.Should().Contain("and 2 more in your <a class=\"w-a\" href=\"/activities/inbox\"");
    }

    /// <summary>T403, K10: the body and the footer say the setting's days, not a hand-written 5.</summary>
    [Fact]
    public async Task TheMailsDays_AreTheNudgeDaysSetting()
    {
        var (provider, emailSender) = BuildServices();
        await SeedAsync(provider, (SchemaVersion: 1, DaysAgo: 3));

        await RunAsync(provider, new DashboardThresholds { AssessorNudgeDays = 2 });

        emailSender.Sent.Single().TextBody.Should()
            .Contain("This request names you and has waited more than 2 days:")
            .And.Contain("You get this email each day at 11:00 SAST while a request that names you has waited more than 2 days.")
            .And.NotContain("5 days");
    }

    /// <summary>T403, T17: with <c>Wombat:BaseUrl</c> set, every link is absolute on it.</summary>
    [Fact]
    public async Task EveryLink_IsAbsoluteOnTheBaseUrl()
    {
        var (provider, emailSender) = BuildServices(baseUrl: "https://wombat.rcl.co.za");
        await SeedAsync(provider, (SchemaVersion: 1, DaysAgo: 6));

        await RunAsync(provider);

        MailAssert.LinksAbsolute(emailSender.Sent.Single(), "https://wombat.rcl.co.za");
    }

    /// <summary>T274's mail half (K21): one nominee's failed send is logged by id and counted; the next is still nudged.</summary>
    [Fact]
    public async Task AFailedSend_IsLoggedAndCounted_AndTheNextNomineeIsStillNudged()
    {
        var failing = new FailingForEmailSender(EmailOf("assessor-failing"));
        var (provider, _) = BuildServices(sender: failing);
        await SeedNomineesAsync(provider, ["assessor-failing", ActiveAssessorId], db =>
        {
            NomineeSeed.AddUser(db, "assessor-failing", InstitutionId, WombatRoles.Assessor);
            NomineeSeed.AddUser(db, ActiveAssessorId, InstitutionId, WombatRoles.Assessor);
        });

        var logger = await RunAsync(provider);

        failing.Attempts.Should().Be(2);
        failing.Recipients.Should().Equal(EmailOf(ActiveAssessorId));
        var error = logger.Entries.Should().ContainSingle(entry => entry.Level == LogLevel.Error).Which;
        error.Values["UserId"].Should().Be("assessor-failing");
        error.Message.Should().NotContain("@");
        var line = logger.Entries.Single(entry => entry.Values.ContainsKey("NudgedCount"));
        line.Count("NudgedCount").Should().Be(1);
        line.Count("FailedCount").Should().Be(1);
    }

    private static string Nominee(string userId) => $$"""{ "assessor_user_id": "{{userId}}" }""";

    // ---- helpers ----------------------------------------------------------------------------------------------

    private static (ServiceProvider Provider, RecordingEmailSender EmailSender) BuildServices(
        IEmailSender? sender = null, string? baseUrl = null)
    {
        var emailSender = new RecordingEmailSender();
        var dbName = Guid.NewGuid().ToString();

        var services = new ServiceCollection();
        services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(dbName));
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IEmailSender>(_ => sender ?? emailSender);
        services.AddSingleton<ScheduledJobMailTally>();
        if (baseUrl is not null)
        {
            services.AddSingleton(Options.Create(new WombatOptions { BaseUrl = baseUrl }));
        }

        return (services.BuildServiceProvider(), emailSender);
    }

    private static AssessorPendingNudgeJob Job(ServiceProvider provider, DashboardThresholds? thresholds = null)
        => new(provider.GetRequiredService<IServiceScopeFactory>(), Options.Create(thresholds ?? new DashboardThresholds()));

    private static async Task<CapturingLogger> RunAsync(ServiceProvider provider, DashboardThresholds? thresholds = null)
    {
        var logger = new CapturingLogger();
        await Job(provider, thresholds)
            .ExecuteAsync(new ScheduledJobContext(DateTime.UtcNow, logger), CancellationToken.None);
        return logger;
    }

    private static string EmailOf(string userId) => $"{userId}@test.local";

    /// <summary>The run's one log line, read from its structured values rather than from the rendered text.</summary>
    private static NudgeSummary Summary(CapturingLogger logger)
    {
        var entry = logger.OneLine();
        return new NudgeSummary(
            Nudged: entry.Count("NudgedCount"),
            NudgedActivities: entry.Count("NudgedActivityCount"),
            UnknownUser: entry.Count("UnknownUserCount"),
            Deactivated: entry.Count("DeactivatedCount"),
            OptedOut: entry.Count("OptedOutCount"),
            NoEmail: entry.Count("NoEmailCount"));
    }

    private sealed record NudgeSummary(
        int Nudged = 0,
        int NudgedActivities = 0,
        int UnknownUser = 0,
        int Deactivated = 0,
        int OptedOut = 0,
        int NoEmail = 0);

    /// <summary>
    /// One activity per id in <paramref name="nomineeIds" />, each pinned to v1, waiting in <c>requested</c> on its
    /// <c>assessor_user_id</c>. The trainee is seeded; <paramref name="addUsers" /> seeds the nominees.
    /// </summary>
    private static async Task SeedNomineesAsync(
        ServiceProvider provider,
        IReadOnlyList<string> nomineeIds,
        Action<ApplicationDbContext> addUsers)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        AddActivityType(db);
        foreach (var nomineeId in nomineeIds)
        {
            AddPendingActivity(db, schemaVersion: 1, daysAgo: 10, $$"""{ "assessor_user_id": "{{nomineeId}}" }""");
        }

        var trainee = NomineeSeed.AddUser(db, TraineeId, InstitutionId, WombatRoles.Trainee);
        trainee.FirstName = "Thandi";
        trainee.LastName = "Trainee";
        addUsers(db);

        await db.SaveChangesAsync();
    }

    private static async Task SeedAsync(ServiceProvider provider, params (int SchemaVersion, int DaysAgo)[] activities)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        AddActivityType(db);
        foreach (var (schemaVersion, daysAgo) in activities)
        {
            AddPendingActivity(
                db,
                schemaVersion,
                daysAgo,
                $$"""{ "assessor_user_id": "{{PinnedAssessorId}}", "supervisor_user_id": "{{LiveVersionAssessorId}}" }""");
        }

        db.Users.AddRange(
            User(TraineeId, "Thandi", "Trainee"),
            User(PinnedAssessorId, "Pinned", "Assessor"),
            User(LiveVersionAssessorId, "Live", "Assessor"));

        await db.SaveChangesAsync();
    }

    private static void AddActivityType(ApplicationDbContext db)
    {
        var publishedOn = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var activityType = new ActivityType
        {
            Id = ActivityTypeId,
            Key = "mini_cex_republished",
            Name = "Mini-CEX",
            Scope = ActivityScope.Institution,
            ScopeId = InstitutionId,
            // v2 is live: the type row carries its payload, as a publish leaves it.
            Version = 2,
            SchemaJson = SchemaJson,
            WorkflowJson = WorkflowNaming("supervisor_user_id"),
            CreditRulesJson = """{ "counts_for": [] }""",
            DisplayFieldsJson = "[]",
            OwnerUserId = "admin-1",
            CreatedOn = publishedOn
        };

        activityType.Versions.Add(Version(1, WorkflowNaming("assessor_user_id"), publishedOn));
        activityType.Versions.Add(Version(2, WorkflowNaming("supervisor_user_id"), publishedOn.AddDays(30)));
        db.ActivityTypes.Add(activityType);
    }

    private static Activity AddPendingActivity(ApplicationDbContext db, int schemaVersion, int daysAgo, string dataJson)
    {
        var updatedOn = DateTime.UtcNow.AddDays(-daysAgo).AddHours(-1);
        var activity = new Activity
        {
            ActivityTypeId = ActivityTypeId,
            SchemaVersion = schemaVersion,
            SubjectUserId = TraineeId,
            CreatedByUserId = TraineeId,
            CurrentState = "requested",
            DataJson = dataJson,
            InstitutionId = InstitutionId,
            CreatedOn = updatedOn.AddHours(-1),
            UpdatedOn = updatedOn
        };
        // Its wait runs from this move (ActivityWaitClock, T351).
        activity.Transitions.Add(new ActivityTransition
        {
            FromState = "draft", ToState = "requested", TransitionKey = "submit", ActorUserId = TraineeId, OccurredOn = updatedOn
        });
        db.Activities.Add(activity);
        return activity;
    }

    private static ActivityTypeVersion Version(int version, string workflowJson, DateTime publishedOn)
        => new()
        {
            ActivityTypeId = ActivityTypeId,
            Version = version,
            SchemaJson = SchemaJson,
            WorkflowJson = workflowJson,
            CreditRulesJson = """{ "counts_for": [] }""",
            DisplayFieldsJson = "[]",
            PublishedByUserId = "admin-1",
            PublishedOn = publishedOn
        };

    private static WombatIdentityUser User(string id, string firstName, string lastName)
        => new()
        {
            Id = id,
            UserName = $"{id}@test.local",
            NormalizedUserName = $"{id}@TEST.LOCAL".ToUpperInvariant(),
            Email = $"{id}@test.local",
            NormalizedEmail = $"{id}@TEST.LOCAL".ToUpperInvariant(),
            FirstName = firstName,
            LastName = lastName
        };

    /// <summary>Both user fields exist in both versions; only which one the workflow's rules name differs.</summary>
    private const string SchemaJson = """
        {
          "version": 1,
          "sections": [
            {
              "key": "request",
              "title": "Request",
              "fields": [
                { "key": "assessor_user_id", "type": "user", "label": "Assessor" },
                { "key": "supervisor_user_id", "type": "user", "label": "Supervisor" }
              ]
            }
          ]
        }
        """;

    /// <summary>The CPSA shape: the named person completes or declines out of `requested`.</summary>
    private static string WorkflowNaming(string field) => $$"""
        {
          "version": 1,
          "initial_state": "draft",
          "states": [
            { "key": "draft", "label": "Draft" },
            { "key": "requested", "label": "Requested", "editable_by": "field:{{field}}" },
            { "key": "completed", "label": "Completed", "terminal": true },
            { "key": "declined", "label": "Declined" }
          ],
          "transitions": [
            { "key": "submit", "from": "draft", "to": "requested", "actor": "subject|creator" },
            { "key": "complete", "from": "requested", "to": "completed", "actor": "field:{{field}}" },
            { "key": "decline", "from": "requested", "to": "declined", "actor": "field:{{field}}", "requires_note": true }
          ]
        }
        """;
}
