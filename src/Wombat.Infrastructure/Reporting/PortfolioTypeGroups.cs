using Wombat.Application.Features.Activities;
using Wombat.Domain.Activities;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// One instrument of section 4: one activity type, whatever versions its activities are pinned to, under the heading that
/// names it (T423).
/// </summary>
/// <param name="ActivityTypeId">The type's id: what the group is keyed by.</param>
/// <param name="Heading">The type's name, and where another group of the file shares it, whose it is (<see cref="PortfolioTypeGroups" />).</param>
/// <param name="Activities">The type's activities in print order: newest encounter first, then id (cdS5).</param>
internal sealed record PortfolioTypeGroup(int ActivityTypeId, string Heading, List<Activity> Activities);

/// <summary>
/// The portfolio's activities by type (T423, CR-3 of flow 20). Until T423 they were grouped by the type's name, so two
/// types sharing one (an institution's and the College's, which the builder's name rule, T18, cannot see across) printed
/// as one heading with their activities mixed. Now a group is a type, keyed by its id: a type's id survives every publish,
/// so activities pinned to different versions of one type stay in one group, and it is what each activity already carries
/// (no read of the key). The heading prints the name.
/// </summary>
/// <remarks>
/// The heading is <see cref="ActivityTypeHeadings" />'s, the rule the committee's evidence snapshot shares (T428).
/// Where two groups of the one file share a name (trimmed, case folded, as the name rule compares), each such heading
/// says whose its type is, in the words the activity-type list's Set by and the copy chooser use
/// (<see cref="ActivityTypeAdminScope.OwnerWordsAsync" />): "Mini-CEX, set by CPSA", "Mini-CEX, set by Kgosi Kgari
/// Teaching Hospital", "…, set by the platform". Where the owner does not tell them apart (one College's types for two
/// disciplines), each names the discipline too, "…, set by CPSA for Paediatrics / Neonatology"; any still alike are
/// numbered in id order, "(1 of 2)", as <c>RowNames</c> numbers a list's rows. Words that say the same of every heading
/// sharing a name are not added. A name no other group has prints plain, so a file whose names are unique prints exactly
/// as before.
/// </remarks>
internal static class PortfolioTypeGroups
{
    /// <summary>The types among these activities whose name another type among them shares: whose owners to read.</summary>
    public static IReadOnlyList<(int ActivityTypeId, ActivityScope Scope, int? ScopeId)> SharingAName(IEnumerable<Activity> activities)
    {
        var types = Types(activities);
        var sharing = ActivityTypeHeadings.SharingAName(types.Select(type => (type.Id, type.Name))).ToHashSet();
        return types
            .Where(type => sharing.Contains(type.Id))
            .Select(type => (type.Id, type.Scope, type.ScopeId))
            .ToList();
    }

    /// <summary>
    /// The groups in print order: by heading (<see cref="ReportOrder" />), then id; each group's activities newest
    /// encounter first, then id. <paramref name="owners" /> need hold only the types <see cref="SharingAName" /> names.
    /// </summary>
    public static IReadOnlyList<PortfolioTypeGroup> Build(
        IEnumerable<Activity> activities,
        IReadOnlyDictionary<int, ActivityTypeOwnerWords> owners)
    {
        ArgumentNullException.ThrowIfNull(owners);
        var list = activities.ToList();
        var headings = ActivityTypeHeadings.Name(Types(list).Select(type => (type.Id, type.Name)), owners);

        return list
            .GroupBy(activity => activity.ActivityTypeId)
            .Select(group => new PortfolioTypeGroup(
                group.Key,
                headings[group.Key],
                group.OrderByDescending(activity => activity.ObservedOn).ThenBy(activity => activity.Id).ToList()))
            .OrderBy(group => group.Heading, ReportOrder.Text)
            .ThenBy(group => group.ActivityTypeId)
            .ToList();
    }

    /// <summary>Each type once, in id order, as its activities carry it.</summary>
    private static List<TypeRef> Types(IEnumerable<Activity> activities)
        => activities
            .GroupBy(activity => activity.ActivityTypeId)
            .Select(group => group.First())
            .Select(activity => new TypeRef(
                activity.ActivityTypeId, activity.ActivityType.Name, activity.ActivityType.Scope, activity.ActivityType.ScopeId))
            .OrderBy(type => type.Id)
            .ToList();

    /// <summary>A type as its activities carry it, by the id they hold.</summary>
    private sealed record TypeRef(int Id, string Name, ActivityScope Scope, int? ScopeId);
}
