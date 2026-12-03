using System.Globalization;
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
        => Types(activities)
            .GroupBy(type => Fold(type.Name), StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .SelectMany(group => group)
            .Select(type => (type.Id, type.Scope, type.ScopeId))
            .ToList();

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
        var headings = Headings(Types(list), owners);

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

    private static Dictionary<int, string> Headings(
        IReadOnlyList<TypeRef> types,
        IReadOnlyDictionary<int, ActivityTypeOwnerWords> owners)
    {
        var headings = types.ToDictionary(type => type.Id, type => type.Name);

        // The owner alone, then the owner with the discipline: the first that tells every type sharing the name apart,
        // else the fuller one, unless it says the same of them all.
        var tieBreakers = new Func<TypeRef, string>[]
        {
            type => owners.TryGetValue(type.Id, out var owner) ? $", set by {owner.Owner}" : string.Empty,
            type => owners.TryGetValue(type.Id, out var owner)
                ? owner.Discipline is { } discipline ? $", set by {owner.Owner} for {discipline}" : $", set by {owner.Owner}"
                : string.Empty,
        };

        foreach (var group in Shared(types, headings))
        {
            var suffixes = tieBreakers
                .Select(tieBreaker => group.Select(tieBreaker).ToList())
                .FirstOrDefault(candidate => candidate.Distinct(StringComparer.Ordinal).Count() == group.Count)
                ?? group.Select(tieBreakers[^1]).ToList();
            if (suffixes.Distinct(StringComparer.Ordinal).Count() == 1)
            {
                continue;
            }

            for (var index = 0; index < group.Count; index++)
            {
                headings[group[index].Id] += suffixes[index];
            }
        }

        foreach (var group in Shared(types, headings))
        {
            for (var index = 0; index < group.Count; index++)
            {
                headings[group[index].Id] += string.Create(CultureInfo.InvariantCulture, $" ({index + 1} of {group.Count})");
            }
        }

        return headings;
    }

    /// <summary>The types whose headings are still alike, a group for each, each in id order.</summary>
    private static List<List<TypeRef>> Shared(IReadOnlyList<TypeRef> types, Dictionary<int, string> headings)
        => types
            .GroupBy(type => Fold(headings[type.Id]), StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => group.OrderBy(type => type.Id).ToList())
            .ToList();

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

    private static string Fold(string name) => name.Trim().ToUpperInvariant();
}
