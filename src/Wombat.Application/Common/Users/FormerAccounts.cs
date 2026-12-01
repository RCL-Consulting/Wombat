using Wombat.Application.Common.Interfaces;

namespace Wombat.Application.Common.Users;

/// <summary>
/// Which of the people a page names, among those it could not name, are gone (T352 review): no account by that id, or an
/// erased one (deactivated, its address cleared, as <c>ErasureExecutor</c> leaves it). An active account with no name on
/// record (one an institution's sign-in provisioned without names) is not gone: the page says so in other words.
/// </summary>
/// <remarks>
/// Asked only of the ids <see cref="UserDisplayNames.NameOrNull" /> cannot name, one by one: rare, and bounded by the rows
/// the page shows.
/// </remarks>
public static class FormerAccounts
{
    public static async Task<IReadOnlySet<string>> AmongUnnamedAsync(
        IUserAdministrationService users,
        UserDisplayNames names,
        IEnumerable<string> userIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(names);
        ArgumentNullException.ThrowIfNull(userIds);

        var former = new HashSet<string>(StringComparer.Ordinal);
        foreach (var userId in userIds.Where(id => !string.IsNullOrEmpty(id)).Distinct(StringComparer.Ordinal))
        {
            if (names.NameOrNull(userId) is not null)
            {
                continue;
            }

            var account = await users.GetByIdAsync(userId, cancellationToken);
            if (account is null || (account.IsDeactivated && string.IsNullOrEmpty(account.Email)))
            {
                former.Add(userId);
            }
        }

        return former;
    }
}
