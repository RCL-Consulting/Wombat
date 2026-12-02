using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Application.Features.CommitteeDecisions;

/// <summary>
/// The one order a panel's people are listed in, wherever they are named (T370): the chair first, then the members by
/// display name, then the external members by display name, ties by user id. Case is folded first, then ordinal, as the
/// portfolio PDF's Present line orders them, so the review page, the decision's Present line, the panel pages and the PDF
/// agree on every database and every replay. A person with no name comes after the named ones of their role, by id.
/// </summary>
public static class PanelOrder
{
    /// <summary>The comparer for names: case folded, then ordinal.</summary>
    public static IComparer<string> Names { get; } = Comparer<string>.Create((x, y) =>
    {
        var folded = StringComparer.OrdinalIgnoreCase.Compare(x, y);
        return folded != 0 ? folded : StringComparer.Ordinal.Compare(x, y);
    });

    /// <summary>Orders <paramref name="people" /> by role, then name, then user id.</summary>
    public static IEnumerable<T> Sort<T>(
        IEnumerable<T> people,
        Func<T, DecisionPanelMemberRole> role,
        Func<T, string?> name,
        Func<T, string> userId)
    {
        ArgumentNullException.ThrowIfNull(people);
        return people
            .OrderBy(person => RankOf(role(person)))
            .ThenBy(person => name(person) is null)
            .ThenBy(person => name(person) ?? string.Empty, Names)
            .ThenBy(userId, StringComparer.Ordinal);
    }

    /// <summary>A review's panel members or a decision's attendees, named.</summary>
    public static CommitteePersonDto[] Sort(IEnumerable<CommitteePersonDto> people)
        => Sort(people, person => person.Role, person => person.Name, person => person.UserId).ToArray();

    private static int RankOf(DecisionPanelMemberRole role) => role switch
    {
        DecisionPanelMemberRole.Chair => 0,
        DecisionPanelMemberRole.Member => 1,
        _ => 2
    };
}
