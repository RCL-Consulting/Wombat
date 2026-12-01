namespace Wombat.Application.Common.Interfaces;

/// <summary>
/// The account half of a self-service password reset by emailed link (T340): finding the account an address names, and
/// Identity's own reset token, issued, checked and spent. Infrastructure answers it with <c>UserManager</c> and the
/// reset's own token provider, whose lifespan is <see cref="LinkLifetime" />.
/// </summary>
/// <remarks>
/// The token is Identity's (<c>GeneratePasswordResetTokenAsync</c>, <c>ResetPasswordAsync</c>): a Data Protection payload
/// naming the account, its security stamp and when it was made. A reset changes the stamp, so a token works once, and
/// every session of the account ends at the stamp validator's next look. Wombat stores no token.
/// </remarks>
public interface IPasswordResetAccounts
{
    /// <summary>How long a reset link works, from when its mail was sent: the token provider's lifespan, which the mail says.</summary>
    TimeSpan LinkLifetime { get; }

    /// <summary>
    /// The account whose email is <paramref name="email" />, compared trimmed and whatever its case, as sign-in finds it;
    /// null when none holds it.
    /// </summary>
    Task<PasswordResetAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>A reset token for the account <paramref name="userId" />, good for <see cref="LinkLifetime" />.</summary>
    Task<string> IssueTokenAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The account <paramref name="userId" /> names, when <paramref name="token" /> is a reset token Identity still accepts
    /// for it: issued for it, within its lifespan, and with the account's security stamp unchanged since. Null otherwise.
    /// </summary>
    Task<PasswordResetAccount?> FindByLinkAsync(string userId, string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets <paramref name="newPassword" /> on the account with <paramref name="token" />, which changes its security stamp,
    /// and clears a failed-password lockout (never a deactivation): the link proves the mailbox, as the password would
    /// have. A token Identity refuses, an account that may no longer be reset (deactivated, or moved to its institution's
    /// sign-in, judged after the token and just before the write), or a change made to the account since it was read, is
    /// <see cref="PasswordResetResult.LinkRefused" />; a password Identity's rules refuse carries their codes.
    /// </summary>
    Task<PasswordResetResult> ResetAsync(
        string userId,
        string token,
        string newPassword,
        CancellationToken cancellationToken = default);
}

/// <summary>An account as the reset reads it (T340).</summary>
/// <param name="AllowsLocalPassword">The account may sign in with a Wombat password (<c>AllowLocalPassword</c>).</param>
/// <param name="HasPassword">It has one: an account its institution's sign-in provisioned has none.</param>
/// <param name="IsDeactivated">
/// Locked indefinitely: an administrator's lock, or an erasure (<c>UserDeactivation</c>). A failed-password lockout,
/// which lifts itself, is not this.
/// </param>
public sealed record PasswordResetAccount(
    string UserId,
    string Email,
    string FirstName,
    string LastName,
    int? InstitutionId,
    bool AllowsLocalPassword,
    bool HasPassword,
    bool IsDeactivated);

/// <summary>What a reset did (T340).</summary>
/// <param name="Kind">Reset, the link refused, or the password refused.</param>
/// <param name="Codes">For a refused password, Identity's error codes (a rule's, <c>PasswordTooShort</c>); else empty.</param>
public sealed record PasswordResetResult(PasswordResetResultKind Kind, IReadOnlyList<string> Codes)
{
    public static PasswordResetResult Reset { get; } = new(PasswordResetResultKind.Reset, []);

    public static PasswordResetResult LinkRefused { get; } = new(PasswordResetResultKind.LinkRefused, []);

    public static PasswordResetResult PasswordRefused(IReadOnlyList<string> codes) => new(PasswordResetResultKind.PasswordRefused, codes);
}

/// <summary>The three ends of a reset (T340).</summary>
public enum PasswordResetResultKind
{
    /// <summary>The password is set, and the security stamp changed with it.</summary>
    Reset,

    /// <summary>The link no longer works: expired, used already, or the account changed since it was sent.</summary>
    LinkRefused,

    /// <summary>The new password breaks a rule. Nothing changed, and the link still works.</summary>
    PasswordRefused
}
