using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Application.Features.EntrustmentDecisions;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Curricula;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Features.CommitteeDecisions;

/// <summary>
/// T320's committee half (D58; T403 lane B, Q17, Q19): a ratification mails the trainee once, naming every STAR it issued
/// in EPA-code order, uncapped; a lodged appeal mails the first member of the appeal body who may sit, the Chair before an
/// External member, and with nobody seated mails nobody and logs it; a resolved appeal mails the trainee once. Each is sent
/// after the save: a refused command mails nobody, a deactivated reader is skipped and the command stands, and a sender that
/// throws never fails it. No mail carries the rationale, a condition, a staged decision's reasoning or the appeal's reason.
/// </summary>
public sealed class CommitteeOutcomeMailTests
{
    private const int Institution = 1;
    private const int PanelId = 20;
    private const string Trainee = "trainee-1";
    private const string Chair = "chair-1";
    private const string Member = "member-1";
    private const string External = "external-1";
    private const string Base = "https://wombat.test";

    private const string DecisionRationale = "Mini-CEX evidence thin in term two; an observed DOPS outstanding.";
    private const string DecisionConditions = "Two observed DOPS before the next sitting.";
    private const string UndecidedNote = "PAED-099 waits for its supervisor's sign-off.";
    private const string StagedRationale = "Observed independently across four settings.";
    private const string AppealReason = "The Mini-CEX waited on the assessor for six weeks.";
    private const string RemitRationale = "The appeal body read the late Mini-CEX as in-period evidence.";
    private const string RemitConditions = "One further DOPS by June.";

    private static readonly (string UserId, string Name)[] People =
    [
        (Chair, "Thandi Zulu"),
        (Member, "Sarah Botha"),
        (External, "John van Rensburg"),
        (Trainee, "Nomsa Mahlangu"),
    ];

    // ─── Ratify ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Ratify_MailsTheTraineeOnce_NamingEveryStar_InEpaCodeOrder_Uncapped()
    {
        await using var db = await SeededDbAsync(epaCount: 13);
        var reviewId = await DecidedReviewAsync(db, CommitteeDecisionCategory.SatisfactoryProgress, stage: StagedEpasInReverse(13));
        var notices = Notices(Directory(db));

        await Ratify(db, notices).Handle(new RatifyCommitteeDecisionCommand(reviewId, ChairPrincipal()), CancellationToken.None);

        var mail = notices.Sender.Sent.Should().ContainSingle().Subject;
        mail.To.Should().Be($"{Trainee}@test");
        mail.Subject.Should().Be("Your annual progression review is ratified: 13 STARs issued");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("Satisfactory Progress. 13 STARs issued, each on My authorisations.");
        mail.TextBody.Should().Contain(
            "Thandi Zulu, the chair, ratified your 2026 S2 annual progression review on " +
            $"{EmailWords.Day(ProgrammeCalendar.DateOf(DateTime.UtcNow))}. Its outcome is Satisfactory Progress, and it issued 13 STARs:");
        StarLines(mail).Should().Equal(
            Enumerable.Range(1, 13).Select(n => $"PAED-{n:000} — EPA {n}: level {(n % 2 == 0 ? "4" : "5")}"),
            "every STAR, uncapped, in EPA-code order whatever order they were staged in (Q19, K27)");
        mail.TextBody.Should().Contain($"Read your review:\n{Base}/committee/my-reviews/{reviewId}\n");
        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
        MailAssert.LinksAbsolute(mail, Base);
        MailAssert.HoldsNone(mail, DecisionRationale, DecisionConditions, UndecidedNote, StagedRationale);
    }

    [Fact]
    public async Task Ratify_AStarWithAnExpiry_SaysItsLastDay()
    {
        await using var db = await SeededDbAsync(epaCount: 2);
        var reviewId = await DecidedReviewAsync(
            db, CommitteeDecisionCategory.SatisfactoryProgress, stage: [(2, 5, new DateOnly(2027, 12, 2)), (1, 6, null)]);
        var notices = Notices(Directory(db));

        await Ratify(db, notices).Handle(new RatifyCommitteeDecisionCommand(reviewId, ChairPrincipal()), CancellationToken.None);

        var mail = notices.Sender.Sent.Single();
        StarLines(mail).Should().Equal("PAED-001 — EPA 1: level 5", "PAED-002 — EPA 2: level 4, expires 2027-12-02");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("Satisfactory Progress. PAED-001 at 5, PAED-002 at 4.");
    }

    [Fact]
    public async Task Ratify_WithNoStar_SaysSo_AndPointsToTheAppeal()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await DecidedReviewAsync(db, CommitteeDecisionCategory.InadequateProgressAdditionalTraining, stage: []);
        var notices = Notices(Directory(db));

        await Ratify(db, notices).Handle(new RatifyCommitteeDecisionCommand(reviewId, ChairPrincipal()), CancellationToken.None);

        var mail = notices.Sender.Sent.Should().ContainSingle().Subject;
        mail.Subject.Should().Be("Your annual progression review is ratified: no STAR issued");
        MailAssert.Preheader(mail.HtmlBody).Should().Be(
            "Inadequate Progress — Additional Training. You can lodge an appeal on its page.");
        mail.TextBody.Should().Contain("Its outcome is Inadequate Progress — Additional Training, and it issued no STAR.");
        mail.TextBody.Should().Contain("Read the decision on your review’s page. You can lodge an appeal there.",
            "the appeal sentence by shape: the no-STAR shape only (A5)");
        MailAssert.HoldsNone(mail, DecisionRationale, DecisionConditions, UndecidedNote);
    }

    [Fact]
    public async Task Ratify_APreGraduationReview_IsTheGraduateShape()
    {
        await using var db = await SeededDbAsync(epaCount: 4);
        var reviewId = await DecidedReviewAsync(
            db, CommitteeDecisionCategory.Graduate, stage: StagedEpasInReverse(4), type: CommitteeReviewType.PreGraduation);
        var notices = Notices(Directory(db));

        await Ratify(db, notices).Handle(new RatifyCommitteeDecisionCommand(reviewId, ChairPrincipal()), CancellationToken.None);

        var mail = notices.Sender.Sent.Should().ContainSingle().Subject;
        mail.Subject.Should().Be("Your pre-graduation review is ratified: 4 STARs issued");
        MailAssert.Preheader(mail.HtmlBody).Should().Be(
            "Graduate (programme complete). 4 STARs issued, each on My authorisations.");
        mail.TextBody.Should().Contain("Its outcome is Graduate (programme complete), and it issued 4 STARs:");
        mail.TextBody.Should().Contain("Each STAR is on My authorisations.").And.NotContain("You can lodge an appeal there.");
    }

    [Fact]
    public async Task Ratify_AnEntrustmentOnlyReview_NamesNoOutcomeInItsSentence()
    {
        await using var db = await SeededDbAsync(epaCount: 2);
        var reviewId = await DecidedReviewAsync(db, null, stage: StagedEpasInReverse(2), type: CommitteeReviewType.EntrustmentOnly);
        var notices = Notices(Directory(db));

        await Ratify(db, notices).Handle(new RatifyCommitteeDecisionCommand(reviewId, ChairPrincipal()), CancellationToken.None);

        var mail = notices.Sender.Sent.Should().ContainSingle().Subject;
        mail.Subject.Should().Be("Your entrustment-only review is ratified: 2 STARs issued");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("Entrustment decisions only. PAED-001 at 5, PAED-002 at 4.");
        mail.TextBody.Should().Contain(", and it issued 2 STARs:").And.NotContain("Its outcome is");
    }

    [Fact]
    public async Task ARefusedRatify_MailsNobody_NotTheChair()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await DecidedReviewAsync(db, CommitteeDecisionCategory.SatisfactoryProgress, stage: []);
        var notices = Notices(Directory(db));

        var act = () => Ratify(db, notices).Handle(
            new RatifyCommitteeDecisionCommand(reviewId, Principal(Member, WombatRoles.CommitteeMember)), CancellationToken.None);

        await act.Should().ThrowAsync<Exception>();
        notices.Sender.Sent.Should().BeEmpty();
    }

    [Fact]
    public async Task ARefusedRatify_MailsNobody_NotYetDecided()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await StartedReviewAsync(db, CommitteeReviewType.AnnualProgression);
        var notices = Notices(Directory(db));

        var act = () => Ratify(db, notices).Handle(new RatifyCommitteeDecisionCommand(reviewId, ChairPrincipal()), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
        notices.Sender.Sent.Should().BeEmpty();
    }

    [Fact]
    public async Task Ratify_ToADeactivatedTrainee_SendsNothing_AndTheRatificationStands()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await DecidedReviewAsync(db, CommitteeDecisionCategory.SatisfactoryProgress, stage: []);
        var notices = Notices(Directory(db, traineeDeactivated: true));

        await Ratify(db, notices).Handle(new RatifyCommitteeDecisionCommand(reviewId, ChairPrincipal()), CancellationToken.None);

        notices.Sender.Sent.Should().BeEmpty();
        (await StateOfAsync(db, reviewId)).Should().Be(CommitteeReviewState.Ratified);
    }

    [Fact]
    public async Task Ratify_WhoseSendThrows_StillRatifies()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await DecidedReviewAsync(db, CommitteeDecisionCategory.SatisfactoryProgress, stage: StagedEpasInReverse(1));
        var notices = new TestNotices(Directory(db), new InvalidOperationException("SMTP down"));

        var ratified = await Ratify(db, notices).Handle(new RatifyCommitteeDecisionCommand(reviewId, ChairPrincipal()), CancellationToken.None);

        ratified.State.Should().Be(CommitteeReviewState.Ratified);
        (await db.Set<EntrustmentDecision>().CountAsync()).Should().Be(1);
        notices.Logger.Entries.Should().Contain(entry => entry.Level == LogLevel.Error && entry.Message.Contains(Trainee));
    }

    // ─── Lodge (Q17) ─────────────────────────────────────────────────────────

    [Fact]
    public async Task Lodge_MailsTheAppealBodysChairOnce_YouChair_WithTheExternalNamed()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await RatifiedReviewAsync(db);
        var notices = Notices(Directory(db));

        await Lodge(db, Directory(db), notices).Handle(
            new LodgeAppealCommand(reviewId, AppealReason, TraineePrincipal()), CancellationToken.None);

        var mail = notices.Sender.Sent.Should().ContainSingle().Subject;
        mail.To.Should().Be($"{Chair}@test");
        mail.Subject.Should().Be("Appeal lodged: Nomsa Mahlangu’s annual progression review");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("You chair the appeal body. The review is Under appeal.");
        mail.TextBody.Should().Contain(
            $"Nomsa Mahlangu lodged an appeal on {EmailWords.Day(ProgrammeCalendar.DateOf(DateTime.UtcNow))} against the decision " +
            "of the 2026 S2 annual progression review, Inadequate Progress — Additional Training.");
        mail.TextBody.Should().Contain(
            "You chair the appeal body of the Paed Annual Review Panel, with John van Rensburg (external). Read the appeal on " +
            "the review’s page.");
        mail.TextBody.Should().Contain($"Open the review:\n{Base}/committee/reviews/{reviewId}\n");
        mail.TextBody.Should().Contain("You got this email because you chair the appeal body of the Paed Annual Review Panel.");
        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
        MailAssert.LinksAbsolute(mail, Base);
        MailAssert.HoldsNone(mail, AppealReason, DecisionRationale, DecisionConditions, UndecidedNote);
    }

    [Theory]
    [InlineData("locked")]
    [InlineData("moved")]
    [InlineData("given Trainee")]
    public async Task Lodge_WithTheChairUnseated_MailsTheExternalMember_YouSitOn(string why)
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await RatifiedReviewAsync(db);
        var directory = Directory(db, chairUnseated: why);
        var notices = Notices(directory);

        await Lodge(db, directory, notices).Handle(
            new LodgeAppealCommand(reviewId, AppealReason, TraineePrincipal()), CancellationToken.None);

        var mail = notices.Sender.Sent.Should().ContainSingle().Subject;
        mail.To.Should().Be($"{External}@test");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("You sit on the appeal body. The review is Under appeal.");
        mail.TextBody.Should().Contain(
            "You sit on the appeal body of the Paed Annual Review Panel. Read the appeal on the review’s page.",
            "nobody else is seated, so no \"with\" clause (R3-C09)");
        mail.TextBody.Should().Contain("You got this email because you sit on the appeal body of the Paed Annual Review Panel.");
        MailAssert.HoldsNone(mail, AppealReason);
    }

    [Fact]
    public async Task Lodge_WithNobodySeatedOnTheAppealBody_MailsNobody_AndSaysSoInTheLog()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await RatifiedReviewAsync(db);
        var nobodySeated = new FakeUserDirectory(People).WithTrainees(Trainee);
        var notices = Notices(nobodySeated);
        var logger = new CapturingLogger<LodgeAppealCommandHandler>();

        var lodged = await new LodgeAppealCommandHandler(db, nobodySeated, notices.Notices, logger).Handle(
            new LodgeAppealCommand(reviewId, AppealReason, TraineePrincipal()), CancellationToken.None);

        lodged.State.Should().Be(CommitteeReviewState.UnderAppeal, "the lodge stands");
        notices.Sender.Sent.Should().BeEmpty();
        var line = logger.Entries.Should().ContainSingle().Subject;
        line.Level.Should().Be(LogLevel.Information);
        line.Message.Should().Contain($"committee review {reviewId}").And.NotContain(AppealReason);
    }

    [Fact]
    public async Task Lodge_WhoseSendThrows_StillLodges()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await RatifiedReviewAsync(db);
        var notices = new TestNotices(Directory(db), new InvalidOperationException("SMTP down"));

        var lodged = await Lodge(db, Directory(db), notices).Handle(
            new LodgeAppealCommand(reviewId, AppealReason, TraineePrincipal()), CancellationToken.None);

        lodged.State.Should().Be(CommitteeReviewState.UnderAppeal);
        notices.Logger.Entries.Should().Contain(entry => entry.Level == LogLevel.Error && entry.Message.Contains(Chair));
    }

    /// <summary>
    /// T403 (build review S2): the lodge's own after-save catch. The appeal body is read from the user store after the save
    /// (<c>PanelSeat.EligibleAsync</c>); a store that fails there is logged by the review's id, never the reason, and the
    /// committed appeal stands. The sender's own throw (above) is <c>AccountNotices</c>' to catch and never reaches this.
    /// </summary>
    [Fact]
    public async Task Lodge_WhoseAppealBodyReadThrows_StillLodges_MailsNobody_AndLogsTheReviewsId()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await RatifiedReviewAsync(db);
        var failing = Directory(db).FailingRoleLists();
        var notices = Notices(failing);
        var logger = new CapturingLogger<LodgeAppealCommandHandler>();

        var lodged = await new LodgeAppealCommandHandler(db, failing, notices.Notices, logger).Handle(
            new LodgeAppealCommand(reviewId, AppealReason, TraineePrincipal()), CancellationToken.None);

        lodged.State.Should().Be(CommitteeReviewState.UnderAppeal, "the lodge committed before the read");
        db.ChangeTracker.Clear();
        (await db.Set<CommitteeReview>().SingleAsync(review => review.Id == reviewId)).State
            .Should().Be(CommitteeReviewState.UnderAppeal, "the appeal is stored");
        notices.Sender.Sent.Should().BeEmpty();
        var line = logger.Entries.Should().ContainSingle().Subject;
        line.Level.Should().Be(LogLevel.Error);
        line.Message.Should().Contain($"committee review {reviewId}").And.NotContain(AppealReason);
    }

    [Fact]
    public async Task ARefusedLodge_MailsNobody()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await DecidedReviewAsync(db, CommitteeDecisionCategory.SatisfactoryProgress, stage: []);
        var notices = Notices(Directory(db));

        var act = () => Lodge(db, Directory(db), notices).Handle(
            new LodgeAppealCommand(reviewId, AppealReason, TraineePrincipal()), CancellationToken.None);

        await act.Should().ThrowAsync<Exception>("a decided review is not yet hers to appeal");
        notices.Sender.Sent.Should().BeEmpty();
    }

    // ─── Resolve ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Resolve_Remitted_MailsTheTraineeOnce_NamingWhatReplacesWhat()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await AppealedReviewAsync(db);
        var notices = Notices(Directory(db));

        await Resolve(db, notices).Handle(Remit(reviewId, CommitteeDecisionCategory.SatisfactoryWithObservations), CancellationToken.None);

        var mail = notices.Sender.Sent.Should().ContainSingle().Subject;
        mail.To.Should().Be($"{Trainee}@test");
        mail.Subject.Should().Be("Your appeal is remitted: Satisfactory with Observations");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("The appeal body replaced the decision. It is final.");
        mail.TextBody.Should().Contain(
            $"Thandi Zulu resolved your appeal on {EmailWords.Day(ProgrammeCalendar.DateOf(DateTime.UtcNow))}: Remitted. " +
            "Satisfactory with Observations replaces Inadequate Progress — Additional Training, and it is final.");
        mail.TextBody.Should().Contain($"Read your review:\n{Base}/committee/my-reviews/{reviewId}\n");
        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
        MailAssert.LinksAbsolute(mail, Base);
        MailAssert.HoldsNone(mail, RemitRationale, RemitConditions, AppealReason, DecisionRationale, DecisionConditions, UndecidedNote);
    }

    [Fact]
    public async Task Resolve_Dismissed_MailsTheTraineeOnce_NamingTheDecisionThatStands()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await AppealedReviewAsync(db);
        var notices = Notices(Directory(db));

        await Resolve(db, notices).Handle(Dismiss(reviewId), CancellationToken.None);

        var mail = notices.Sender.Sent.Should().ContainSingle().Subject;
        mail.Subject.Should().Be("Your appeal is dismissed: Inadequate Progress — Additional Training stands");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("The appeal body kept the decision. It is final.");
        mail.TextBody.Should().Contain(
            ": Dismissed. The decision, Inadequate Progress — Additional Training, stands, and it is final.");
        MailAssert.HoldsNone(mail, AppealReason, DecisionRationale, DecisionConditions);
    }

    [Fact]
    public async Task Resolve_OnAnEntrustmentOnlyReview_RemittedOrDismissed_NamesNoCategory()
    {
        await using var remitDb = await SeededDbAsync(epaCount: 1);
        var remitted = await AppealedReviewAsync(remitDb, CommitteeReviewType.EntrustmentOnly);
        var remitNotices = Notices(Directory(remitDb));
        await Resolve(remitDb, remitNotices).Handle(Remit(remitted, null), CancellationToken.None);

        var remit = remitNotices.Sender.Sent.Should().ContainSingle().Subject;
        remit.Subject.Should().Be("Your appeal is remitted: 2026 S2 entrustment-only review");
        remit.TextBody.Should().Contain(": Remitted. The appeal body’s decision replaces the committee’s, and it is final.");
        MailAssert.HoldsNone(remit, RemitRationale, RemitConditions, AppealReason);

        await using var dismissDb = await SeededDbAsync(epaCount: 1);
        var dismissed = await AppealedReviewAsync(dismissDb, CommitteeReviewType.EntrustmentOnly);
        var dismissNotices = Notices(Directory(dismissDb));
        await Resolve(dismissDb, dismissNotices).Handle(Dismiss(dismissed), CancellationToken.None);

        var dismissal = dismissNotices.Sender.Sent.Should().ContainSingle().Subject;
        dismissal.Subject.Should().Be("Your appeal is dismissed: the committee’s decision stands");
        dismissal.TextBody.Should().Contain(": Dismissed. The committee’s decision stands, and it is final.");
    }

    [Fact]
    public async Task ARefusedRemit_WithNoQuorumPresent_MailsNobody()
    {
        // 4.46: the replacement is a committee decision, held to a quorum; the chair alone is refused before anything changes.
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await AppealedReviewAsync(db);
        var notices = Notices(Directory(db));

        var act = () => Resolve(db, notices).Handle(
            Remit(reviewId, CommitteeDecisionCategory.SatisfactoryWithObservations, present: [Chair]), CancellationToken.None);

        await act.Should().ThrowAsync<CommitteeRefusedException>();
        notices.Sender.Sent.Should().BeEmpty();
        (await StateOfAsync(db, reviewId)).Should().Be(CommitteeReviewState.UnderAppeal);
    }

    [Fact]
    public async Task Resolve_ToADeactivatedTrainee_SendsNothing_AndTheResolutionStands()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await AppealedReviewAsync(db);
        var notices = Notices(Directory(db, traineeDeactivated: true));

        await Resolve(db, notices).Handle(Dismiss(reviewId), CancellationToken.None);

        notices.Sender.Sent.Should().BeEmpty();
        (await StateOfAsync(db, reviewId)).Should().Be(CommitteeReviewState.Final);
    }

    [Fact]
    public async Task Resolve_WhoseSendThrows_StillResolves()
    {
        await using var db = await SeededDbAsync(epaCount: 1);
        var reviewId = await AppealedReviewAsync(db);
        var notices = new TestNotices(Directory(db), new InvalidOperationException("SMTP down"));

        var resolved = await Resolve(db, notices).Handle(Dismiss(reviewId), CancellationToken.None);

        resolved.State.Should().Be(CommitteeReviewState.Final);
    }

    // ─── Fixture ─────────────────────────────────────────────────────────────

    private static RatifyCommitteeDecisionCommandHandler Ratify(ApplicationDbContext db, TestNotices notices)
        => new(db, Directory(db), notices.Notices);

    private static LodgeAppealCommandHandler Lodge(ApplicationDbContext db, IUserAdministrationService users, TestNotices notices)
        => new(db, users, notices.Notices, NullLogger<LodgeAppealCommandHandler>.Instance);

    private static ResolveAppealCommandHandler Resolve(ApplicationDbContext db, TestNotices notices)
        => new(db, Directory(db), notices.Notices);

    private static TestNotices Notices(IUserAdministrationService users) => new(users);

    private static ResolveAppealCommand Remit(
        int reviewId, CommitteeDecisionCategory? category, IReadOnlyList<string>? present = null)
        => new(reviewId, CommitteeAppealOutcome.Remitted, category, RemitRationale, RemitConditions,
            present ?? [Chair, External], ChairPrincipal());

    private static ResolveAppealCommand Dismiss(int reviewId)
        => new(reviewId, CommitteeAppealOutcome.Dismissed, null, null, null, null, ChairPrincipal());

    /// <summary>
    /// Everyone on the panel an active committee member at its institution, the trainee an account holding Trainee, each with
    /// an address, and everyone named. <paramref name="chairUnseated" /> takes the Chair off the appeal body as Q17's three
    /// cases do: locked (deactivated), moved to another institution, or given Trainee.
    /// </summary>
    private static FakeUserDirectory Directory(
        ApplicationDbContext db, bool traineeDeactivated = false, string? chairUnseated = null)
    {
        var directory = new FakeUserDirectory(People);
        foreach (var userId in new[] { Chair, Member, External })
        {
            var unseated = userId == Chair ? chairUnseated : null;
            directory.With(new UserIdentityDetails(
                userId, $"{userId}@test", userId, string.Empty, unseated == "moved" ? 99 : Institution, [], [],
                [WombatRoles.CommitteeMember], IsDeactivated: unseated == "locked"));
            if (unseated == "given Trainee")
            {
                directory.WithTrainees(userId);
            }
        }

        directory.With(new UserIdentityDetails(
            Trainee, $"{Trainee}@test", "Nomsa", "Mahlangu", Institution, [], [], [WombatRoles.Trainee],
            IsDeactivated: traineeDeactivated));
        return directory;
    }

    /// <summary>Each EPA from <paramref name="count" /> down to 1, staged in that order: odd EPAs at "5", even at "4".</summary>
    private static (int EpaId, int LevelId, DateOnly? ExpiresOn)[] StagedEpasInReverse(int count)
        => Enumerable.Range(1, count).Reverse().Select(n => (n, n % 2 == 0 ? 5 : 6, (DateOnly?)null)).ToArray();

    private static async Task<int> StartedReviewAsync(ApplicationDbContext db, CommitteeReviewType type)
    {
        var review = new CommitteeReview
        {
            AcademicYear = 2026,
            Semester = 2,
            PanelId = PanelId,
            TraineeUserId = Trainee,
            ReviewType = type,
            ReviewPeriodFrom = new DateOnly(2026, 7, 1),
            ReviewPeriodTo = new DateOnly(2026, 12, 31),
            ScheduledOn = new DateOnly(2026, 11, 12)
        };
        db.CommitteeReviews.Add(review);
        await db.SaveChangesAsync();

        await new StartCommitteeReviewCommandHandler(db, Directory(db)).Handle(
            new StartCommitteeReviewCommand(review.Id, ChairPrincipal()), CancellationToken.None);

        // The window held no activity, so the snapshot is written here: one line about each EPA, which a staged decision
        // names as the evidence it rests on (D38, T131).
        var epaIds = await db.Epas.Select(epa => epa.Id).ToListAsync();
        db.Set<CommitteeEvidence>().AddRange(epaIds.Select(epaId => new CommitteeEvidence
        {
            Id = 500 + epaId + (review.Id * 100),
            ReviewId = review.Id,
            SourceType = CommitteeEvidenceSourceType.Activity,
            ActivityId = 100 + epaId,
            EpaId = epaId,
            EpaCode = $"PAED-{epaId:000}",
            SourceLabel = $"Mini-CEX #{100 + epaId}",
            Summary = "State: completed.",
            ObservedOn = new DateOnly(2026, 9, 1)
        }));
        await db.SaveChangesAsync();
        return review.Id;
    }

    private static async Task<int> DecidedReviewAsync(
        ApplicationDbContext db,
        CommitteeDecisionCategory? category,
        IReadOnlyList<(int EpaId, int LevelId, DateOnly? ExpiresOn)> stage,
        CommitteeReviewType type = CommitteeReviewType.AnnualProgression)
    {
        var reviewId = await StartedReviewAsync(db, type);
        foreach (var (epaId, levelId, expiresOn) in stage)
        {
            await new StagePendingEntrustmentDecisionCommandHandler(db, Directory(db)).Handle(
                new StagePendingEntrustmentDecisionCommand(
                    reviewId, null, epaId, levelId, new DateOnly(2026, 11, 12), expiresOn, StagedRationale,
                    [500 + epaId + (reviewId * 100)], ChairPrincipal()),
                CancellationToken.None);
        }

        await new RecordCommitteeDecisionCommandHandler(db, Directory(db)).Handle(
            new RecordCommitteeDecisionCommand(
                reviewId, category, DecisionRationale, category is null ? null : DecisionConditions, UndecidedNote,
                [Chair, Member], ChairPrincipal()),
            CancellationToken.None);
        return reviewId;
    }

    private static async Task<int> RatifiedReviewAsync(
        ApplicationDbContext db, CommitteeReviewType type = CommitteeReviewType.AnnualProgression)
    {
        var reviewId = await DecidedReviewAsync(
            db,
            type == CommitteeReviewType.EntrustmentOnly ? null : CommitteeDecisionCategory.InadequateProgressAdditionalTraining,
            // An entrustment-only review's decision is what is staged at it, so it stages one (T361, E4).
            stage: type == CommitteeReviewType.EntrustmentOnly ? StagedEpasInReverse(1) : [],
            type);
        await new RatifyCommitteeDecisionCommandHandler(db, Directory(db), TestNotices.None(FakeUserDirectory.Empty)).Handle(
            new RatifyCommitteeDecisionCommand(reviewId, ChairPrincipal()), CancellationToken.None);
        return reviewId;
    }

    private static async Task<int> AppealedReviewAsync(
        ApplicationDbContext db, CommitteeReviewType type = CommitteeReviewType.AnnualProgression)
    {
        var reviewId = await RatifiedReviewAsync(db, type);
        await new LodgeAppealCommandHandler(
                db, FakeUserDirectory.Empty, TestNotices.None(FakeUserDirectory.Empty), NullLogger<LodgeAppealCommandHandler>.Instance)
            .Handle(new LodgeAppealCommand(reviewId, AppealReason, TraineePrincipal()), CancellationToken.None);
        return reviewId;
    }

    private static async Task<CommitteeReviewState> StateOfAsync(ApplicationDbContext db, int reviewId)
        => (await db.CommitteeReviews.AsNoTracking().SingleAsync(review => review.Id == reviewId)).State;

    /// <summary>The twin's STAR lines, "  - ‹EPA›: level ‹n›".</summary>
    private static string[] StarLines(EmailMessage mail)
        => mail.TextBody.Split('\n').Where(line => line.StartsWith("  - ", StringComparison.Ordinal)).Select(line => line[4..]).ToArray();

    private static async Task<ApplicationDbContext> SeededDbAsync(int epaCount)
    {
        var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

        db.Institutions.Add(new Institution
        {
            Id = Institution, Name = "Kgosi Kgari Teaching Hospital", ShortCode = "KGK", IsActive = true, CreatedOn = DateTime.UtcNow
        });
        db.Specialities.Add(new Speciality { Id = 5, CollegeId = 1, Name = "Paediatrics", IsActive = true });
        db.SubSpecialities.Add(new SubSpeciality { Id = 9, SpecialityId = 5, Name = "Paediatrics", IsActive = true });

        // The v11.1 ladder's labels: order 5 is "4" and order 6 is "5" (PaediatricCatalogueSeeder).
        db.EntrustmentScales.Add(new EntrustmentScale { Id = 1, Name = "CPSA v11.1" });
        db.EntrustmentLevels.AddRange(new[] { "1", "2", "3a", "3b", "4", "5" }.Select((label, index) => new EntrustmentLevel
        {
            Id = index + 1, ScaleId = 1, Order = index + 1, Label = label
        }));

        var epas = Enumerable.Range(1, epaCount)
            .Select(n => new Epa { Id = n, SubSpecialityId = 9, Code = $"PAED-{n:000}", Title = $"EPA {n}", IsActive = true })
            .ToArray();
        db.Epas.AddRange(epas);
        db.Curricula.Add(new Curriculum { Id = 40, SubSpecialityId = 9, Name = "Paediatric EPA Curriculum", Version = "11.1" });
        db.CurriculumItems.AddRange(epas.Select(epa => new CurriculumItem
        {
            Id = 40 + epa.Id, CurriculumId = 40, EpaId = epa.Id, RequiredCount = 1, MinimumLevelOrder = 3
        }));
        db.Set<TraineeProfile>().Add(new TraineeProfile
        {
            UserId = Trainee, InstitutionId = Institution, CurriculumId = 40, IsActive = true,
            ProgrammeStartDate = new DateOnly(2025, 1, 1), ExpectedCompletionDate = new DateOnly(2029, 1, 1)
        });
        db.DecisionPanels.Add(new DecisionPanel
        {
            Id = PanelId,
            Name = "Paed Annual Review Panel",
            Scope = DecisionPanelScope.Speciality,
            InstitutionId = Institution,
            SpecialityId = 5,
            CreatedOn = DateTime.UtcNow,
            Members =
            [
                new DecisionPanelMember { UserId = Chair, Role = DecisionPanelMemberRole.Chair },
                new DecisionPanelMember { UserId = Member, Role = DecisionPanelMemberRole.Member },
                new DecisionPanelMember { UserId = External, Role = DecisionPanelMemberRole.External }
            ]
        });
        await db.SaveChangesAsync();
        return db;
    }

    private static ClaimsPrincipal ChairPrincipal() => Principal(Chair, WombatRoles.CommitteeMember);

    private static ClaimsPrincipal TraineePrincipal() => Principal(Trainee, WombatRoles.Trainee);

    private static ClaimsPrincipal Principal(string userId, params string[] roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(WombatClaimTypes.SpecialityId, "5"),
            new(WombatClaimTypes.InstitutionId, Institution.ToString(System.Globalization.CultureInfo.InvariantCulture)),
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }

    private sealed class CapturingLogger<T> : ILogger<T>
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => NullLogger.Instance.BeginScope(state);

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => Entries.Add((logLevel, formatter(state, exception)));
    }
}
