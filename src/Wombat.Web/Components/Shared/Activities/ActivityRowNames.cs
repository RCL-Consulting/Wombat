using Wombat.Application.Features.Activities.Dtos;

namespace Wombat.Web.Components.Shared.Activities;

/// <summary>
/// An activity link's accessible name on a list (T239; T342, flow 03; T350, flow 04): the words the link shows, and,
/// where two links on one list would read the same, what tells them apart, then a number in list order
/// (<see cref="RowNames.Distinct{TItem, TKey}" />).
/// </summary>
/// <remarks>
/// Until T352 it also named a row by "type for subject, EPA, encounter date" with an ", updated … SAST" tie-breaker, for
/// the inbox's table; the inbox moved to <see cref="AssessorRowNames" /> in T350 and left that naming with no caller.
/// </remarks>
public static class ActivityRowNames
{
    /// <summary>
    /// Each activity link's accessible name on My activities and in Needs you (T342, flow 03; T280, A16), by activity id:
    /// the words the link shows, its name and, after a visually hidden ", ", its second line ("Mini-CEX (Paediatrics) ·
    /// PAED-003 · 2026-09-25, to David Naidoo"; <see cref="ActivityListWords" />). The name already carries the nominee
    /// where two share the rest (E7), so a name two links still share is rare: two drafts saved with neither EPA nor date.
    /// Those add their state, then are numbered in list order (<see cref="RowNames.Distinct{TItem, TKey}" />), and only
    /// those need an <c>aria-label</c>: every other link's own words are its name. One activity listed twice on a page
    /// (in Needs you and in All activities) is one id, one name.
    /// </summary>
    public static IReadOnlyDictionary<int, string> Links(IEnumerable<ActivitySummaryDto> activities)
        => RowNames.Distinct(
            activities.DistinctBy(activity => activity.Id),
            activity => activity.Id,
            LinkWords,
            activity => $", {activity.CurrentStateLabel}");

    /// <summary>
    /// Each link's accessible name on a waiting list (<c>WaitingList</c>: the Assessor's Home, the Activity inbox and the
    /// way on), by activity id (T350, note 9; C11): the words the link shows, its name and ", from &lt;registrar&gt;"
    /// (<see cref="WaitingLinkWords" />). Two that read the same (two requests from one registrar, on one EPA and date) add
    /// their state, then ", waiting since 2026-09-30 08:12 SAST", then are numbered in list order, "(1 of 2)"; only those
    /// need an <c>aria-label</c>. The tie-breakers are on the link, where the list's words are, not on an Open button.
    /// </summary>
    public static IReadOnlyDictionary<int, string> Waiting(IEnumerable<ActivitySummaryDto> activities)
        => RowNames.Distinct(
            activities.DistinctBy(activity => activity.Id),
            activity => activity.Id,
            WaitingLinkWords,
            activity => $", {activity.CurrentStateLabel}",
            activity => $", waiting since {ActivityMoments.When(activity.WaitingSince ?? activity.UpdatedOn)}");

    /// <summary>
    /// What a waiting row's link reads when nothing else on its list shares it: its name, then ", from &lt;registrar&gt;"
    /// (<see cref="ActivityListWords.FromLine" />), "Mini-CEX (Paediatrics) · PAED-001 · 2026-09-20, from Anele Dlamini".
    /// </summary>
    public static string WaitingLinkWords(ActivitySummaryDto activity)
    {
        ArgumentNullException.ThrowIfNull(activity);
        var name = ActivityListWords.NameOf(activity);
        return ActivityListWords.FromLine(activity) is { } line ? $"{name}, {line}" : name;
    }

    /// <summary>What a link reads when nothing else on its list shares it: its name, then ", " and its second line.</summary>
    public static string LinkWords(ActivitySummaryDto activity)
    {
        ArgumentNullException.ThrowIfNull(activity);
        var name = ActivityListWords.NameOf(activity);
        return ActivityListWords.NomineeLine(activity) is { } line ? $"{name}, {line}" : name;
    }
}
