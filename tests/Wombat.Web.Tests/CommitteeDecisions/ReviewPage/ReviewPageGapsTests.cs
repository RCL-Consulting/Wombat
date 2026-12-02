using Bunit;
using FluentAssertions;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Web.Components.Pages.CommitteeDecisions.Review;

namespace Wombat.Web.Tests.CommitteeDecisions.ReviewPage;

/// <summary>
/// T363 (flow 07's round 3, built once its reads existed): a decided line's level and expiry; a chair's line naming the
/// STAR it decides again; a ratified pre-graduation review's summary of what it issued; and, when the chair cannot act,
/// who may start the review once one can.
/// </summary>
public sealed class ReviewPageGapsTests : ReviewPageTestBase
{
    [Fact]
    public void ADecidedLine_SaysItsStarsLevel_AndItsExpiryWhereItHasOne()
    {
        var agenda = Agenda(
        [
            Line(1, "Providing paediatric emergency care to children", CommitteeAgendaLineStatus.Decided,
                CommitteeAgendaLineState.Decided, starId: 1) with { DecidedLevelLabel = "5" },
            Line(10, "Leading and operating within a clinical team", CommitteeAgendaLineStatus.Decided,
                CommitteeAgendaLineState.Decided, starId: 2) with { DecidedLevelLabel = "4", DecidedExpiresOn = new DateOnly(2026, 10, 25) }
        ]);

        var cut = Render(Review(CommitteeReviewState.Ratified, agenda: agenda));

        Page(cut).Should().Contain("STAR #1. Level 5.").And.Contain("STAR #2. Level 4, expires 2026-10-25.");
    }

    [Fact]
    public void AStagedChairsLine_NamesTheStarItDecidesAgain()
    {
        var agenda = Agenda(
        [
            Line(10, "Leading and operating within a clinical team", CommitteeAgendaLineStatus.Staged, staged: true,
                evidence: 2, origin: CommitteeAgendaLineOrigin.Chair) with { EarlierStar = new CommitteeAgendaEarlierStarDto(2, "4") }
        ]);

        var cut = Render(Review(agenda: agenda), [Pending(10, "5", [21, 22])]);

        Page(cut).Should().Contain(
            "Added by the chair. STAR #2 decided it at 4 in this window; this decision, level 5 · issued 2026-10-05 · no " +
            "expiry, decides it again.");
    }

    [Fact]
    public void ARatifiedPreGraduationReview_SummarisesWhatItIssued_UnderItsDecision()
    {
        var lines = new[] { 2, 3, 4, 5, 6, 7, 8, 9, 11, 13, 14, 15 }
            .Select((epa, index) => Line(epa, $"EPA {epa}", CommitteeAgendaLineStatus.Decided, CommitteeAgendaLineState.Decided,
                starId: 6 + index))
            .Append(Line(10, "Leading and operating within a clinical team", CommitteeAgendaLineStatus.Decided,
                CommitteeAgendaLineState.Decided, starId: 18, origin: CommitteeAgendaLineOrigin.Chair) with { SupersedesStarId = 2 })
            .OrderBy(line => line.EpaCode, StringComparer.Ordinal)
            .ToArray();

        var cut = Render(Review(
            CommitteeReviewState.Ratified,
            agenda: Agenda(lines),
            decisions: [Decision(CommitteeDecisionCategory.Graduate, undecidedNote: null)],
            type: CommitteeReviewType.PreGraduation));

        Text(cut.Find("#decision-graduation")).Should().Be(
            "STAR #6 to #17 on PAED-002 to 009, 011, 013, 014 and 015; STAR #18 on PAED-010, which supersedes STAR #2.");
    }

    [Fact]
    public void AnAnnualReview_HasNoGraduationSummary()
    {
        var agenda = Agenda(
        [
            Line(1, "Providing paediatric emergency care to children", CommitteeAgendaLineStatus.Decided,
                CommitteeAgendaLineState.Decided, starId: 1)
        ]);

        var cut = Render(Review(CommitteeReviewState.Ratified, agenda: agenda));

        cut.FindAll("#decision-graduation").Should().BeEmpty();
    }

    [Fact]
    public void WhenTheChairCannotAct_AScheduledReviewSaysWhoMayStartItOnceOneCan()
    {
        SignInAs(Naidoo);
        var cut = Render(Review(CommitteeReviewState.Scheduled, callerChairs: false) with
        {
            ChairCannotAct = "The panel's chair, Thandi Zulu, cannot take the chair's actions now: only an active committee " +
                             "member at the panel's institution who is not a trainee can, and never the trainee under review. A " +
                             "panel administrator must seat a chair who can."
        });

        Text(cut.Find("#sitting-sentence")).Should().EndWith(
            "A panel administrator must seat a chair who can. Once one is, the chair, the coordinators of the panel's " +
            "institution, those of its members who are active committee members there, and an Administrator can start " +
            "this review.");
        Buttons(cut).Should().NotContain("Start review…");
    }

    [Fact]
    public void TheSummary_ListsIdsThatDoNotRunOn_OneByOne()
        => ReviewWords.GraduationSummary(
            [
                Line(1, "A", CommitteeAgendaLineStatus.Decided, CommitteeAgendaLineState.Decided, starId: 6),
                Line(2, "B", CommitteeAgendaLineStatus.Decided, CommitteeAgendaLineState.Decided, starId: 9),
                Line(4, "C", CommitteeAgendaLineStatus.Due)
            ])
            .Should().Be("STARs #6 and #9 on PAED-001 and 002.");
}
