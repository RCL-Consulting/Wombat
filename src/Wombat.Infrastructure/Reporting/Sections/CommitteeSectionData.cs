using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// Section 2's data (T405, flow 20, lane A): the reviews printed, newest first (T25), each read whole from the record: its
/// ratified decision and who took it, the STARs it issued, and any appeal and the appeal body's decision. People are named
/// (T142), never shown by id but where no name is held.
/// </summary>
/// <param name="Reviews">The reviews in print order (<see cref="CommitteeReviewView.PrintOrder" />).</param>
/// <param name="AttendeeNames">Every person the reviews record, by user id: attendees, ratifiers, appellants, resolvers.</param>
internal sealed record CommitteeSectionData(IReadOnlyList<CommitteeReviewView> Reviews, IReadOnlyDictionary<string, string> AttendeeNames);

/// <summary>One review as section 2's card prints it (R3-P03, M01, M02, X05, X05b).</summary>
/// <param name="TypeLine">"Pre-graduation review" (<see cref="CommitteeSectionComponent.TypeLine" />).</param>
/// <param name="RatifiedOnUtc">The ratification's moment (S9).</param>
/// <param name="RatifiedBy">Who ratified it, by name, with "(chair)" when they sat as chair: "Thandi Zulu (chair)".</param>
/// <param name="Decision">The decision the committee ratified (the appealed one, once an appeal is lodged).</param>
/// <param name="StarsIssued">The STARs this review issued, by number (S4).</param>
/// <param name="Appeal">The appeal against it, or null.</param>
/// <param name="AppealBodyDecision">The decision a remitted appeal put in its place, or null.</param>
/// <param name="SelfAssessment">
/// The registrar's self-assessment and learning plan the review's snapshot froze, as one line
/// (<see cref="CommitteeSectionComponent.SelfAssessmentLine" />, T170), or null when it froze none.
/// </param>
internal sealed record CommitteeReviewView(
    int Id,
    string TypeLine,
    CommitteeReviewState State,
    string PanelName,
    DateOnly ReviewPeriodFrom,
    DateOnly ReviewPeriodTo,
    DateOnly ScheduledOn,
    DateTime? RatifiedOnUtc,
    string? RatifiedBy,
    CommitteeDecisionView? Decision,
    IReadOnlyList<int> StarsIssued,
    CommitteeAppealView? Appeal,
    CommitteeDecisionView? AppealBodyDecision,
    string? SelfAssessment = null)
{
    /// <summary>
    /// T25's order (round 2's S3, cdS5): newest first by scheduled day, then by ratification moment, then by id, so two
    /// reviews on one day fall the same way on every render.
    /// </summary>
    public static IReadOnlyList<CommitteeReviewView> PrintOrder(IEnumerable<CommitteeReviewView> reviews)
        => reviews
            .OrderByDescending(review => review.ScheduledOn)
            .ThenByDescending(review => review.RatifiedOnUtc)
            .ThenByDescending(review => review.Id)
            .ToList();
}

/// <summary>A committee decision as a card prints it.</summary>
/// <param name="Category">Its progression category, or null on an entrustment-only review's decision.</param>
/// <param name="Present">Who sat for it, in T25's order (<see cref="CommitteeSectionComponent.PresentLine(IEnumerable{CommitteeDecisionAttendee}, IReadOnlyDictionary{string, string})" />), or null.</param>
internal sealed record CommitteeDecisionView(CommitteeDecisionCategory? Category, string Rationale, string? Conditions, string? Present);

/// <summary>An appeal as a card prints it (T9, T10).</summary>
/// <param name="LodgedBy">The appellant by name.</param>
/// <param name="Reason">The reason, as the registrar wrote it (csN12).</param>
/// <param name="Outcome">Dismissed or Remitted; null while the appeal body has not decided it.</param>
/// <param name="ResolvedBy">Who resolved it, by name, with "(chair)" when they sat as chair of the appeal body's decision.</param>
internal sealed record CommitteeAppealView(
    DateTime LodgedOnUtc,
    string LodgedBy,
    string Reason,
    CommitteeAppealOutcome? Outcome,
    DateTime? ResolvedOnUtc,
    string? ResolvedBy);
