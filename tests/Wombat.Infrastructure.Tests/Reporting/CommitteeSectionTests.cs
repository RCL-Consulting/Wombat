using FluentAssertions;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Infrastructure.Reporting;
using static Wombat.Infrastructure.Tests.Reporting.RecordSectionsStory;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T405 (flow 20, lane A): section 2, the committee's decisions (R3-P03, D02, U02, M01, M02, X05, X05b). Which reviews print
/// (Q22, cdS3), their order (T25, cdS5), the card and the appeal's three states (T9, T10, csS6, cdN8), who was present in
/// T25's order (csS17), the ratification by name (S9) and the STARs issued (S4). Read by the portfolio's own loader from the
/// story's record, rendered, and read back against the boards' text.
/// </summary>
[Collection(QuestPdfRenderingCollection.Name)]
public sealed class CommitteeSectionTests
{
    static CommitteeSectionTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    internal static void MolefeReviews(Wombat.Infrastructure.Persistence.ApplicationDbContext db)
    {
        MolefeStars(db);
        Ratified(
            db, 1, Molefe, CommitteeReviewType.AnnualProgression, CommitteeDecisionCategory.SatisfactoryProgress,
            "On track for completion; three EPAs entrusted, the rest to be decided at her final review.",
            Sast(7, 33), [Zulu, Naidoo, Botha, VanRensburg]);
        Ratified(
            db, 7, Molefe, CommitteeReviewType.PreGraduation, CommitteeDecisionCategory.Graduate,
            "Every EPA is entrusted at its exit level, and the panel recommends completion.",
            Sast(8, 2), [Zulu, Naidoo, Botha, VanRensburg], periodFrom: new DateOnly(2023, 1, 15));
    }

    [Fact]
    public async Task DrMolefesSection_PrintsR3P03_WordForWord()
    {
        await using var db = Db();
        MolefeReviews(db);
        var data = await LoadAsync(db, Molefe);

        var pdf = await RenderAsync(PortfolioDataFixture.Frame, committee: data.Committee);

        RecordSectionBoards.HasRun(
            RecordSectionBoards.Body(pdf, PortfolioDataFixture.Frame),
            RecordSectionBoards.Lines("R3-P03", "2 · Committee decisions", "3 · Progress per EPA"),
            "3 · Progress per EPA");
        CommitteeSectionComponent.ContentsCount(data.Committee, PortfolioDataFixture.Frame).Should().Be("2 reviews");
    }

    [Fact]
    public async Task DrDlaminisReview_PrintsR3D02_ItsPresentLineInT25sOrder()
    {
        await using var db = Db();
        Star(db, 4, Dlamini, 1, "4", 2);
        Star(db, 5, Dlamini, 2, "3b", 2);
        Ratified(
            db, 2, Dlamini, CommitteeReviewType.AnnualProgression, CommitteeDecisionCategory.SatisfactoryProgress,
            "Steady progress across the year; two EPAs entrusted at this sitting.", Sast(7, 35), [Zulu, Naidoo, Botha]);
        var data = await LoadAsync(db, Dlamini);
        var frame = PortfolioDataFixture.Frame with
        {
            TraineeName = "Anele Dlamini",
            DataExportRequest = PortfolioDataFixture.SummaryRequest,
            FromDate = null,
            ToDate = null
        };

        var pdf = await RenderAsync(frame, committee: data.Committee);

        // The user ids order Botha before Naidoo; T25 orders the members by display name: David Naidoo, Sarah Botha.
        string.CompareOrdinal(Botha, Naidoo).Should().BeNegative("guard: the ids' order is not the names'");
        RecordSectionBoards.HasRun(
            RecordSectionBoards.Body(pdf, frame),
            RecordSectionBoards.Lines("R3-D02", "2 · Committee decisions", "3 · Progress per EPA"),
            "3 · Progress per EPA");
    }

    [Fact]
    public async Task AReviewWithConditionsAndNoStar_PrintsR3U02()
    {
        await using var db = Db();
        Ratified(
            db, 3, DuPlessis, CommitteeReviewType.AnnualProgression, CommitteeDecisionCategory.SatisfactoryWithObservations,
            "Teaching logs are sound; no observed clinical assessment completed yet.", Sast(7, 35), [Zulu, Naidoo],
            conditions: "At least two Mini-CEX before the next sitting.");
        var data = await LoadAsync(db, DuPlessis);
        var frame = RecordSectionsStory.Frame("Pieter du Plessis");

        var pdf = await RenderAsync(frame, committee: data.Committee);

        RecordSectionBoards.HasRun(
            RecordSectionBoards.Body(pdf, frame),
            RecordSectionBoards.Lines("R3-U02", "2 · Committee decisions", "3 · Progress per EPA"),
            "3 · Progress per EPA");
    }

    [Fact]
    public async Task ARemittedAppeal_PrintsTheThreeParts_AndWhichDecisionStands_R3M01()
    {
        await using var db = Db();
        MahlanguReview(db, CommitteeAppealOutcome.Remitted);
        var data = await LoadAsync(db, Mahlangu);
        var frame = RecordSectionsStory.Frame("Nomsa Mahlangu");

        var pdf = await RenderAsync(frame, committee: data.Committee);

        RecordSectionBoards.HasRun(
            RecordSectionBoards.Body(pdf, frame),
            RecordSectionBoards.Lines("R3-M01", "2 · Committee decisions"),
            "3 · Progress per EPA");
    }

    [Fact]
    public async Task AnAppealNotYetDecided_SaysSoOnTheRecordDay_R3M02()
    {
        await using var db = Db();
        MahlanguReview(db, outcome: null);
        var data = await LoadAsync(db, Mahlangu);
        var frame = RecordSectionsStory.Frame("Nomsa Mahlangu");

        var pdf = await RenderAsync(frame, committee: data.Committee);

        RecordSectionBoards.HasRun(
            RecordSectionBoards.Body(pdf, frame),
            RecordSectionBoards.Lines("R3-M02", "2 · Committee decisions"),
            "3 · Progress per EPA");
    }

    /// <summary>
    /// R3-X05b: a review closed after a dismissed appeal prints the committee's decision and the appeal, ending "Dismissed:
    /// the decision stands."; no standing-decision line and no appeal body's decision, as nothing replaced it.
    /// </summary>
    [Fact]
    public async Task ADismissedAppeal_PrintsTwoParts_EndingDismissed_R3X05b()
    {
        await using var db = Db();
        MahlanguReview(db, CommitteeAppealOutcome.Dismissed);
        var data = await LoadAsync(db, Mahlangu);
        var frame = RecordSectionsStory.Frame("Nomsa Mahlangu");

        var body = RecordSectionBoards.Body(await RenderAsync(frame, committee: data.Committee), frame);

        body.Should().Contain(RecordSectionBoards.Squeeze(
            "Annual progression review · review #4 Status Closed Panel Paed Annual Review Panel Review period 2026-01-01 to 2026-12-31 " +
            "Scheduled 2026-11-29 The committee’s decision Decision Inadequate Progress — Additional Training"));
        body.Should().Contain(RecordSectionBoards.Squeeze(
            "I ask for reconsideration. Dismissed: the decision stands. 3 · Progress per EPA"));
        body.Should().NotContain("Standingdecision").And.NotContain("Theappealbody’sdecision");
    }

    /// <summary>
    /// Q22 (cdS3): section 2 prints a summative review that is ratified, under appeal, or closed after an appeal, and
    /// nothing else: not a formative check-in (closing it stamps it ratified, but it decides nothing), not a review decided
    /// and not yet ratified.
    /// </summary>
    [Fact]
    public async Task OnlyRatifiedAppealedOrClosedAfterAppealSummativeReviews_ArePrinted()
    {
        await using var db = Db();
        Ratified(db, 10, Molefe, CommitteeReviewType.AnnualProgression, CommitteeDecisionCategory.SatisfactoryProgress, "Ratified.", Sast(7, 0), [Zulu, Naidoo]);

        var underAppeal = Ratified(db, 11, Molefe, CommitteeReviewType.AnnualProgression, CommitteeDecisionCategory.SatisfactoryProgress, "Appealed.", Sast(7, 1), [Zulu, Naidoo]);
        underAppeal.LodgeAppeal("Reason.", Molefe, Sast(7, 5));

        var closedAfterAppeal = Ratified(db, 12, Molefe, CommitteeReviewType.AnnualProgression, CommitteeDecisionCategory.SatisfactoryProgress, "Closed.", Sast(7, 2), [Zulu, Naidoo]);
        closedAfterAppeal.LodgeAppeal("Reason.", Molefe, Sast(7, 6));
        closedAfterAppeal.ResolveAppeal(CommitteeAppealOutcome.Dismissed, Zulu, Sast(7, 7));

        var checkIn = Scheduled(db, 13, Molefe, CommitteeReviewType.AnnualProgression, formative: true);
        checkIn.Start([], Zulu, Sast(6, 0));
        checkIn.Close(Zulu, Sast(6, 5));

        var decided = Scheduled(db, 14, Molefe, CommitteeReviewType.AnnualProgression);
        decided.Start([], Zulu, Sast(6, 0));
        decided.RecordDecision(CommitteeDecisionCategory.SatisfactoryProgress, "Not ratified.", null, Zulu, Sast(6, 1), Members(Zulu, Naidoo), [], []);
        db.SaveChanges();

        checkIn.State.Should().Be(CommitteeReviewState.Final, "guard: a closed check-in is Final");
        checkIn.RatifiedOn.Should().NotBeNull("guard: closing stamps it ratified");

        var data = await LoadAsync(db, Molefe);

        data.Committee.Reviews.Select(review => review.Id).Should().Equal(12, 11, 10);
        CommitteeSectionComponent.ContentsCount(data.Committee, PortfolioDataFixture.Frame).Should().Be("3 reviews");
    }

    /// <summary>
    /// T25 (round 2's S3, cdS5): newest first by scheduled day, then by ratification moment, then by id, so two reviews on
    /// one day, and two at one moment, fall the same way on every render.
    /// </summary>
    [Fact]
    public void Reviews_AreOrderedByScheduledDay_ThenRatification_ThenId()
    {
        static CommitteeReviewView Review(int id, DateOnly scheduled, DateTime? ratified)
            => new(id, "Annual progression review", CommitteeReviewState.Ratified, PanelName, D, D, scheduled, ratified, null, null, [], null, null);

        var earlier = new DateOnly(2026, 6, 30);
        var ordered = CommitteeReviewView.PrintOrder(
        [
            Review(1, D, Sast(7, 33)),
            Review(3, earlier, Sast(9, 0)),
            Review(7, D, Sast(8, 2)),
            Review(5, D, Sast(7, 33)),
        ]);

        ordered.Select(review => review.Id).Should().Equal(7, 5, 1, 3);
    }

    /// <summary>
    /// csS17 (T25; T370's order): the chair, then the members by display name, then the external members by display name;
    /// a tie by user id. Never the user ids' order.
    /// </summary>
    [Fact]
    public void Present_IsTheChair_ThenMembersByName_ThenExternal()
    {
        var names = new Dictionary<string, string>
        {
            [Zulu] = "Thandi Zulu", [Naidoo] = "David Naidoo", [Botha] = "Sarah Botha", [VanRensburg] = "John van Rensburg",
            ["u-a"] = "Anna Botha", ["u-b"] = "Anna Botha",
        };
        var attendees = new[] { (VanRensburg, DecisionPanelMemberRole.External), ("u-b", DecisionPanelMemberRole.Member),
                (Botha, DecisionPanelMemberRole.Member), (Zulu, DecisionPanelMemberRole.Chair), (Naidoo, DecisionPanelMemberRole.Member),
                ("u-a", DecisionPanelMemberRole.External) }
            .Select(pair => new CommitteeDecisionAttendee { UserId = pair.Item1, Role = pair.Item2 });

        CommitteeSectionComponent.PresentLine(attendees, names).Should().Be(
            "Thandi Zulu (chair), Anna Botha, David Naidoo, Sarah Botha, Anna Botha (external), John van Rensburg (external)");
    }

    [Fact]
    public async Task ARecordWithNoRatifiedReview_PrintsTheSectionWithItsLine()
    {
        var body = RecordSectionBoards.Body(await RenderAsync(PortfolioDataFixture.Frame), PortfolioDataFixture.Frame);

        body.Should().Contain(RecordSectionBoards.Squeeze(
            "2 · Committee decisions Each ratified review of this record, newest first, with its status on 2026-11-29 and any " +
            "appeal against it. No committee review of this record has been ratified. 3 · Progress per EPA"));
    }

    [Fact]
    public async Task TheSection_IsTheSameBytesTwice_AndPrintsNoGuid()
    {
        await using var db = Db();
        MahlanguReview(db, CommitteeAppealOutcome.Remitted);
        var data = await LoadAsync(db, Mahlangu);

        var pdf = await PdfAssert.SameBytes(() => RenderAsync(PortfolioDataFixture.Frame, committee: data.Committee));
        PdfAssert.NoGuid(PdfTextLayer.Pages(pdf));
    }
}
