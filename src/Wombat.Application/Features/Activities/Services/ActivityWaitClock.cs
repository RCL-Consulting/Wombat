using Microsoft.EntityFrameworkCore;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Application.Features.Activities.Services;

/// <summary>
/// Since when an activity has waited: the moment of its newest move (<see cref="ActivityTransition.OccurredOn" />), or its
/// <see cref="Activity.CreatedOn" /> when it has none (T351). The one clock the assessor's waiting list
/// (<see cref="WaitingForYou" />), the staff's Waiting for assessors (<c>WaitingForAssessorsReader</c>), the nightly
/// assessor nudge and the user page's waiting requests (<see cref="AwaitingNominees" />), and a reminder's "waited N days"
/// read, and the instant the activity page's status card says "since" (<see cref="Dtos.ActivityHolderDto.Since" />).
/// </summary>
/// <remarks>
/// Until T351 the clock was <see cref="Activity.UpdatedOn" />, which a save without a move bumps too: an assessor who
/// opened a request seven days old, filled a field and saved it turned "Waiting 7 days, Overdue" into "Waiting less than a
/// day" and sent it to the bottom of the oldest-first list, while the status card, which reads the newest move, still said
/// "since" the move. A save changes the data, not whose turn it is, so it does not restart the wait. <c>UpdatedOn</c>
/// remains what it says, the last write of any kind: a reminder's check that the row has not changed since the list was
/// read still compares it.
/// </remarks>
public static class ActivityWaitClock
{
    /// <summary>
    /// The activities in <paramref name="activities" /> that have waited since before <paramref name="cutoff" />, in SQL.
    /// </summary>
    public static IQueryable<Activity> WaitingSinceBefore(this IQueryable<Activity> activities, DateTime cutoff)
    {
        ArgumentNullException.ThrowIfNull(activities);
        return activities.Where(activity =>
            (activity.Transitions.Where(transition => transition.TransitionKey != Workflow.DraftSaveTransitionKey).Max(transition => (DateTime?)transition.OccurredOn) ?? activity.CreatedOn) < cutoff);
    }

    /// <summary>
    /// Since when each activity named has waited, by id, in one query of a few columns. An id with no row is left out.
    /// </summary>
    /// <param name="activities">
    /// Where to look: <c>Set&lt;Activity&gt;()</c>, passed by the reader so the read boundary's scan sees it read activities.
    /// </param>
    public static async Task<IReadOnlyDictionary<int, DateTime>> ReadAsync(
        IQueryable<Activity> activities,
        IReadOnlyCollection<int> activityIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(activities);
        ArgumentNullException.ThrowIfNull(activityIds);

        if (activityIds.Count == 0)
        {
            return new Dictionary<int, DateTime>();
        }

        var ids = activityIds.Distinct().ToArray();
        return await activities
            .AsNoTracking()
            .Where(activity => ids.Contains(activity.Id))
            .Select(activity => new
            {
                activity.Id,
                Since = activity.Transitions.Where(transition => transition.TransitionKey != Workflow.DraftSaveTransitionKey).Max(transition => (DateTime?)transition.OccurredOn) ?? activity.CreatedOn
            })
            .ToDictionaryAsync(row => row.Id, row => row.Since, cancellationToken);
    }

    /// <summary>
    /// Since when one activity loaded WITH its transitions has waited. Only for a row whose transitions are loaded: on one
    /// loaded without them it would read <see cref="Activity.CreatedOn" />.
    /// </summary>
    public static DateTime Of(Activity activity)
    {
        ArgumentNullException.ThrowIfNull(activity);
        return activity.Transitions.Where(transition => transition.TransitionKey != Workflow.DraftSaveTransitionKey).Max(transition => (DateTime?)transition.OccurredOn)
            ?? activity.CreatedOn;
    }
}
