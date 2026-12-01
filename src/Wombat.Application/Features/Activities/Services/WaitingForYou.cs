using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Users;
using Wombat.Application.Common.Options;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities;
using Wombat.Domain.Epas;

namespace Wombat.Application.Features.Activities.Services;

/// <summary>
/// What waits on the caller as someone else's assessor, reviewer or admin (T350, note 5; round 1, Q1, Q4, E5): the read
/// behind <c>ListWaitingForYouQuery</c>, which the Assessor's Home (<c>GetAssessorDashboardSummaryQuery</c>), the
/// activity page's way on and the other-role line make too. One read, so Home's "Waiting for you", the Activity inbox and
/// the way on list the same rows in the same order and words (T297).
/// </summary>
/// <remarks>
/// <para>
/// A row is an activity a move of which, one that leads on, the caller may make now by the arms of its actor rule that
/// are not the author's (<see cref="ActivityWaiting.LoadActionableAsync" />, <see cref="ActorArms.NotAuthor" />): a
/// <c>field:</c> arm naming them, a <c>role:</c> or a <c>scope:</c> arm they hold. Less the caller's own subject rows,
/// which moved in from the Assessor's dashboard (E5): an assessor who is also a trainee finds their own requests on My
/// activities, not here. Oldest first by the wait clock (<see cref="ActivityWaitClock" />), then id, so the one that has
/// waited longest leads, where the inbox used to list newest first.
/// </para>
/// <para>
/// <b>The one clock</b> (note 10; round 1, correction c; Spec § 7; T351). A row has waited since its newest move, or its
/// creation when it has none (<see cref="ActivityWaitClock" />): the clock the staff's Waiting for assessors and the
/// assessor nudge read too, and the instant the activity page's status card says "since"
/// (<see cref="ActivityHolderDto.Since" />). It counts whole days as the nudge counts them, rounded down. A save without
/// a move does not restart it: until T351 the clock was <c>UpdatedOn</c>, which a save bumps, so an assessor who saved
/// a field on a seven-day request sent it, no longer overdue, to the bottom of the list.
/// </para>
/// <para>
/// Overdue is <c>now − since ≥ AssessorDueDays × 24 h</c> (round 2, E1), "now" from the <see cref="TimeProvider" />,
/// so a whole-day count of 7 always carries it and the rule line's "7 days" is the same number.
/// </para>
/// <para>
/// Each row's name ("Type · EPA · date") is read by <see cref="ActivityRowDetails.ResolveAsync" />, the code My
/// activities names its rows by, with <c>sharesTheRest</c> false: E7's nominee suffix is the trainee's way to tell two
/// of her own requests apart, and on this list the nominee is the reader, so it would append their own name (note 5).
/// Two rows that read the same are told apart on the page instead (<c>ActivityRowNames.Waiting</c>, note 9).
/// </para>
/// </remarks>
public static class WaitingForYou
{
    /// <param name="take">
    /// How many of the oldest rows to return whole, or null for every one (T351, R4): Home takes five, the way on and the
    /// other-role line one. The count and the overdue count are of every row either way, so every candidate row is still
    /// read and judged by the act gate (which reads each row's pinned workflow and data, so it cannot be SQL's), and its
    /// clock read; only the rows returned are loaded with their transitions and named.
    /// </param>
    /// <param name="exceptActivityId">
    /// An activity to leave out before anything is counted: the way on's, the activity just moved (Spec § 7).
    /// </param>
    public static async Task<WaitingForYouDto> ReadAsync(
        IApplicationDbContext dbContext,
        IWorkflowEvaluator workflowEvaluator,
        IUserAdministrationService users,
        TimeProvider clock,
        DashboardThresholds thresholds,
        ClaimsPrincipal principal,
        CancellationToken cancellationToken,
        int? take = null,
        int? exceptActivityId = null)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        ArgumentNullException.ThrowIfNull(workflowEvaluator);
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(thresholds);
        ArgumentNullException.ThrowIfNull(principal);

        var callerUserId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        var dueDays = thresholds.AssessorDueDays;

        // Without the transitions (T351, R4): the act gate does not read them, and only the rows returned need them.
        var actionable = (await ActivityWaiting.LoadActionableAsync(
                dbContext.Set<Activity>(), dbContext, workflowEvaluator, principal, withTransitions: false, cancellationToken,
                ActorArms.NotAuthor))
            .Where(row => row.Activity.SubjectUserId != callerUserId && row.Activity.Id != exceptActivityId)
            .ToList();
        if (actionable.Count == 0)
        {
            return new WaitingForYouDto([], 0, 0, dueDays);
        }

        // The one clock (T351): since the newest move, in one read of a few columns for every row.
        var since = await ActivityWaitClock.ReadAsync(
            dbContext.Set<Activity>(), actionable.Select(row => row.Activity.Id).ToList(), cancellationToken);
        DateTime SinceOf(Activity activity) => since.TryGetValue(activity.Id, out var found) ? found : activity.CreatedOn;

        var now = clock.GetUtcNow().UtcDateTime;
        var due = TimeSpan.FromDays(dueDays);
        var ordered = actionable
            .OrderBy(row => SinceOf(row.Activity))
            .ThenBy(row => row.Activity.Id)
            .ToList();
        var overdueCount = ordered.Count(row => now - SinceOf(row.Activity) >= due);
        var slice = take is int count ? ordered.Take(Math.Max(0, count)).ToList() : ordered;
        if (slice.Count == 0)
        {
            return new WaitingForYouDto([], ordered.Count, overdueCount, dueDays);
        }

        // The rows returned, with their transitions: the row's name reads the newest move, and the credit column the
        // latest evaluation (T108).
        var sliceIds = slice.Select(row => row.Activity.Id).ToList();
        var transitions = (await dbContext.Set<ActivityTransition>()
                .AsNoTracking()
                .Where(transition => sliceIds.Contains(transition.ActivityId))
                .ToListAsync(cancellationToken))
            .ToLookup(transition => transition.ActivityId);
        foreach (var row in slice)
        {
            row.Activity.Transitions = transitions[row.Activity.Id].ToList();
        }

        // T137, T231: the EPA each row is about, from the stamped column, with whether it is in force now, in one read.
        var epaIds = slice
            .Where(row => row.Activity.EpaId is not null)
            .Select(row => row.Activity.EpaId!.Value)
            .Distinct()
            .ToList();
        var epas = epaIds.Count == 0
            ? new Dictionary<int, (string Code, string Title, bool InForce)>()
            : (await dbContext.Set<Epa>()
                    .AsNoTracking()
                    .Where(epa => epaIds.Contains(epa.Id))
                    .Select(epa => new { epa.Id, epa.Code, epa.Title, epa.IsActive })
                    .ToListAsync(cancellationToken))
                .ToDictionary(epa => epa.Id, epa => (epa.Code, epa.Title, InForce: epa.IsActive));
        (string Code, string Title, bool InForce)? EpaOf(Activity activity)
            => activity.EpaId is int epaId && epas.TryGetValue(epaId, out var found) ? found : null;

        var facts = slice.Select(row => ActivityRowFacts.From(row.Activity, EpaOf(row.Activity)?.Code)).ToList();
        var forms = await PinnedForms.LoadAsync(
            dbContext, facts.Select(fact => (fact.ActivityTypeId, fact.SchemaVersion)), cancellationToken);
        // Whose each row is, by name, in the same lookup as the names the details read (T142's one lookup).
        var (details, names) = await ActivityRowDetails.ResolveAsync(
            facts,
            fact => forms[(fact.ActivityTypeId, fact.SchemaVersion)],
            _ => false,
            principal,
            users,
            cancellationToken,
            alsoNamed: slice.Select(row => row.Activity.SubjectUserId));

        var former = await FormerAccounts.AmongUnnamedAsync(
            users, names, slice.Select(row => row.Activity.SubjectUserId), cancellationToken);

        var items = slice
            .Select(row =>
            {
                var activity = row.Activity;
                var epa = EpaOf(activity);
                var waitingSince = SinceOf(activity);
                var waited = now - waitingSince;
                return new ActivitySummaryDto(
                    activity.Id,
                    activity.ActivityTypeId,
                    activity.ActivityType.Key,
                    activity.ActivityType.Name,
                    activity.SubjectUserId,
                    activity.CurrentState,
                    // In the words of the pinned workflow the act gate just read (T220).
                    PinnedWorkflows.StateLabel(row.Workflow, activity.CurrentState),
                    activity.CreatedOn,
                    activity.UpdatedOn,
                    activity.EpaId,
                    epa?.Code,
                    epa?.Title,
                    epa?.InForce,
                    activity.ObservedOn,
                    activity.ObservedOnSource == ObservationDateSource.Declared,
                    // The same rule as every list: the latest transition that evaluated credit (T108).
                    activity.Transitions
                        .Where(transition => transition.CreditedItemCount is not null)
                        .OrderByDescending(transition => transition.OccurredOn)
                        .ThenByDescending(transition => transition.Id)
                        .Select(transition => transition.CreditedItemCount)
                        .FirstOrDefault())
                {
                    SubjectName = names.NameOf(activity.SubjectUserId),
                    SubjectIsFormer = former.Contains(activity.SubjectUserId),
                    DisplayName = details[activity.Id].DisplayName,
                    IsOverdue = waited >= due,
                    WaitedDays = Math.Max(0, (int)waited.TotalDays),
                    WaitingSince = waitingSince
                };
            })
            .ToList();

        return new WaitingForYouDto(items, ordered.Count, overdueCount, dueDays);
    }
}
