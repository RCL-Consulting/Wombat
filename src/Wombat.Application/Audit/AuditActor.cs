using System.Security.Claims;
using Wombat.Application.Common.Security;

namespace Wombat.Application.Audit;

/// <summary>
/// How an audit row names the person who acted (T286): by their name, "First Last", or else <see cref="NoName" />, and
/// never by an address. The row's actor id says which account it was.
/// </summary>
/// <remarks>
/// <para>
/// Until T286 a command's row and a sign-out named the actor by <see cref="ClaimTypes.Name" />, the account's address,
/// while their sign-in named them, so one person read as two in /admin/audit, and the Actor card called the address a
/// display name.
/// </para>
/// <para>
/// <b>The display-name claim is not trusted as a name.</b> Sign-in issues it from <c>WombatUserClaimsPrincipalFactory
/// .DisplayNameOf</c>, which falls back to the email and then the user name for an account with no name, so that the shell
/// names the person to themselves (T335). An audit row is read by others, and outlives an erasure, which pseudonymises the
/// account but not a row's free text. So a claim that is the principal's own email or user name, or that holds an
/// <c>@</c>, reads as <see cref="NoName" />. The claim itself keeps its fallback: the shell's name and the menu show it
/// only to the person it names. A name an SSO first sign-in took from an address (a provider that sends no name) holds an
/// <c>@</c>, and reads as <see cref="NoName" /> too.
/// </para>
/// </remarks>
public static class AuditActor
{
    /// <summary>What a row says for a person whose account has no name on record.</summary>
    public const string NoName = "A user with no name on record";

    /// <summary>
    /// "First Last", each part trimmed and a blank one left out; <see cref="NoName" /> when nothing is left, or when what is
    /// left is an address.
    /// </summary>
    public static string NameOf(string? firstName, string? lastName)
    {
        var name = string.Join(" ", new[] { firstName, lastName }
            .Where(part => !string.IsNullOrWhiteSpace(part))
            .Select(part => part!.Trim()));

        return name.Length == 0 || name.Contains('@', StringComparison.Ordinal) ? NoName : name;
    }

    /// <summary>
    /// The signed-in principal's name for a row: its display-name claim when that is a name, <see cref="NoName" /> when it
    /// is missing or is the account's address; null for no principal, or one that is not signed in.
    /// </summary>
    public static string? DisplayOf(ClaimsPrincipal? principal)
    {
        if (principal?.Identities.Any(identity => identity.IsAuthenticated) != true)
        {
            return null;
        }

        var name = principal.FindFirst(WombatClaimTypes.DisplayName)?.Value?.Trim();
        if (string.IsNullOrEmpty(name) || name.Contains('@', StringComparison.Ordinal))
        {
            return NoName;
        }

        var addresses = new[] { principal.FindFirst(ClaimTypes.Email)?.Value, principal.FindFirst(ClaimTypes.Name)?.Value };
        return addresses.Any(address => string.Equals(address?.Trim(), name, StringComparison.OrdinalIgnoreCase))
            ? NoName
            : name;
    }
}
