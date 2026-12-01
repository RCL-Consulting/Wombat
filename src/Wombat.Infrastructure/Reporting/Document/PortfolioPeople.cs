using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;
using Wombat.Infrastructure.Identity;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// The names a PDF prints people by (T405, flow 20; T142's rule: a person is named, not shown by id), in one read. Lanes A
/// (attendees, ratifiers, releasers, revokers) and B (movers) both call this; neither writes another name query.
/// </summary>
internal static class PortfolioPeople
{
    /// <summary>
    /// Each id's display name, "First Last". Every id asked for is in the map: one with no name on record (an erased
    /// mover's pseudonym, Spec-4 § 12, or an id no account holds) maps to itself, which is what the record holds.
    /// </summary>
    public static async Task<IReadOnlyDictionary<string, string>> LoadNamesAsync(
        IApplicationDbContext db,
        IEnumerable<string?> ids,
        CancellationToken cancellationToken = default)
    {
        var wanted = ids.OfType<string>().Where(id => id.Length > 0).Distinct(StringComparer.Ordinal).ToArray();
        var names = new Dictionary<string, string>(StringComparer.Ordinal);
        if (wanted.Length == 0)
        {
            return names;
        }

        var users = await db.Set<WombatIdentityUser>()
            .AsNoTracking()
            .Where(user => wanted.Contains(user.Id))
            .Select(user => new { user.Id, user.FirstName, user.LastName })
            .ToListAsync(cancellationToken);
        foreach (var user in users)
        {
            var name = $"{user.FirstName} {user.LastName}".Trim();
            if (name.Length > 0)
            {
                names[user.Id] = name;
            }
        }

        foreach (var id in wanted)
        {
            names.TryAdd(id, id);
        }

        return names;
    }
}
