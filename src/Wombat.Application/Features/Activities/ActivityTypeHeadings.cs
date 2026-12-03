using System.Globalization;

namespace Wombat.Application.Features.Activities;

/// <summary>
/// The one rule that names a group of activity types where two of them share a name (T423, T428): the portfolio PDF's
/// instrument headings and the committee's evidence snapshot both group by a type's id and print its name, and where
/// names collide in one file or one snapshot each says whose its type is.
/// </summary>
/// <remarks>
/// Names are compared trimmed and case folded, as the builder's name rule compares them. Where several types share a name,
/// each such heading adds its owner in the words the activity-type list's Set by uses
/// (<see cref="ActivityTypeAdminScope.OwnerWordsAsync" />): "Mini-CEX, set by CPSA", "…, set by the platform". Where the
/// owner does not tell them apart, each names the discipline too, "…, set by CPSA for Paediatrics / Neonatology"; any
/// still alike are numbered in id order, "(1 of 2)". Words that say the same of every heading sharing a name are not
/// added. A name no other type has prints plain.
/// <para>
/// A reserved name is one another kind of group already prints (the snapshot's College instruments, T428): a type whose
/// name is reserved adds its owner even when it is the only type with that name, so it does not read as the instrument.
/// The reserved heading itself is never changed, and a type is never numbered against it.
/// </para>
/// </remarks>
public static class ActivityTypeHeadings
{
    /// <summary>
    /// The ids of the types whose name another type among them shares, or a reserved name equals: whose owners to read.
    /// </summary>
    public static IReadOnlyList<int> SharingAName(
        IEnumerable<(int Id, string Name)> types,
        IEnumerable<string>? reservedNames = null)
    {
        var list = Distinct(types);
        var reserved = Reserved(reservedNames);
        return list
            .GroupBy(type => Fold(type.Name), StringComparer.Ordinal)
            .Where(group => group.Count() > 1 || reserved.Contains(group.Key))
            .SelectMany(group => group)
            .Select(type => type.Id)
            .ToList();
    }

    /// <summary>
    /// Each type's heading, by id. <paramref name="owners" /> need hold only the types <see cref="SharingAName" /> names;
    /// a type it does not hold adds no owner words.
    /// </summary>
    public static IReadOnlyDictionary<int, string> Name(
        IEnumerable<(int Id, string Name)> types,
        IReadOnlyDictionary<int, ActivityTypeOwnerWords> owners,
        IEnumerable<string>? reservedNames = null)
    {
        ArgumentNullException.ThrowIfNull(owners);
        var list = Distinct(types);
        var reserved = Reserved(reservedNames);
        var headings = list.ToDictionary(type => type.Id, type => type.Name);

        // The owner alone, then the owner with the discipline: the first that tells every type sharing the name apart,
        // else the fuller one, unless it says the same of them all.
        var tieBreakers = new Func<(int Id, string Name), string>[]
        {
            type => owners.TryGetValue(type.Id, out var owner) ? $", set by {owner.Owner}" : string.Empty,
            type => owners.TryGetValue(type.Id, out var owner)
                ? owner.Discipline is { } discipline ? $", set by {owner.Owner} for {discipline}" : $", set by {owner.Owner}"
                : string.Empty,
        };

        foreach (var (key, group) in Shared(list, headings))
        {
            var isReserved = reserved.Contains(key);
            if (group.Count < 2 && !isReserved)
            {
                continue;
            }

            var suffixes = tieBreakers
                .Select(tieBreaker => group.Select(tieBreaker).ToList())
                .FirstOrDefault(candidate =>
                    candidate.Distinct(StringComparer.Ordinal).Count() == group.Count &&
                    (!isReserved || candidate.All(suffix => suffix.Length > 0)))
                ?? group.Select(tieBreakers[^1]).ToList();
            if (!isReserved && suffixes.Distinct(StringComparer.Ordinal).Count() == 1)
            {
                continue;
            }

            for (var index = 0; index < group.Count; index++)
            {
                headings[group[index].Id] += suffixes[index];
            }
        }

        foreach (var (_, group) in Shared(list, headings))
        {
            if (group.Count < 2)
            {
                continue;
            }

            for (var index = 0; index < group.Count; index++)
            {
                headings[group[index].Id] += string.Create(CultureInfo.InvariantCulture, $" ({index + 1} of {group.Count})");
            }
        }

        return headings;
    }

    /// <summary>The types by their folded heading, each group in id order.</summary>
    private static List<(string Key, List<(int Id, string Name)> Types)> Shared(
        IReadOnlyList<(int Id, string Name)> types,
        Dictionary<int, string> headings)
        => types
            .GroupBy(type => Fold(headings[type.Id]), StringComparer.Ordinal)
            .Select(group => (group.Key, group.OrderBy(type => type.Id).ToList()))
            .ToList();

    /// <summary>Each type once, in id order.</summary>
    private static List<(int Id, string Name)> Distinct(IEnumerable<(int Id, string Name)> types)
    {
        ArgumentNullException.ThrowIfNull(types);
        return types
            .GroupBy(type => type.Id)
            .Select(group => group.First())
            .OrderBy(type => type.Id)
            .ToList();
    }

    private static HashSet<string> Reserved(IEnumerable<string>? names)
        => (names ?? []).Where(name => !string.IsNullOrWhiteSpace(name)).Select(Fold).ToHashSet(StringComparer.Ordinal);

    private static string Fold(string name) => name.Trim().ToUpperInvariant();
}
