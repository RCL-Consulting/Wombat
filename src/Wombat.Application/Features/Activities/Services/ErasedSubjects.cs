using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Activities;
using Wombat.Domain.DataRights;

namespace Wombat.Application.Features.Activities.Services;

/// <summary>
/// The one test of whether an activity is about a person whose data was erased (T276): its subject is a pseudonym an
/// erasure record names. Every queue and inbox leaves such an activity out, and no move or save is taken on it.
/// </summary>
/// <remarks>
/// <para>
/// An erasure withdraws each in-flight activity of the person by its author's own withdrawal. An activity whose workflow
/// offers its author none from where it stands (a QI project or research output awaiting review, a teaching session, a
/// declined reflective note) stays in that state for good, and no move on it is taken (<c>ActivityService</c>). Listed in
/// a queue, it would wait on a reviewer for ever, so it is listed in none.
/// </para>
/// <para>
/// Applied where the waiting reads are narrowed (<see cref="WaitingStates.Narrow" />, under Waiting for you, the Activity
/// inbox and Home, Needs you, Waiting for assessors and its reminders, the user page's requests and the assessor nudge),
/// and by the draft reminder job, which reads the table itself. A subquery, so it costs no read of its own.
/// </para>
/// </remarks>
public static class ErasedSubjects
{
    /// <summary>Every erased person's pseudonym, as a query to compose.</summary>
    public static IQueryable<string> Pseudonyms(IApplicationDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        return dbContext.Set<DataRightsErasureRecord>().Select(record => record.Pseudonym);
    }

    /// <summary><paramref name="activities" /> less those about an erased person.</summary>
    public static IQueryable<Activity> Exclude(IQueryable<Activity> activities, IQueryable<string> pseudonyms)
    {
        ArgumentNullException.ThrowIfNull(activities);
        ArgumentNullException.ThrowIfNull(pseudonyms);
        return activities.Where(activity => !pseudonyms.Contains(activity.SubjectUserId));
    }
}
