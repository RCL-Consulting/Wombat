namespace Wombat.Web.Security;

/// <summary>
/// What an account endpoint did, for the one page it sends the browser to (T341): the page, the codes, and for My
/// account's Remove the provider's key and a lock's wait. It travels in <see cref="AccountOutcomes" />' one-time cookie,
/// never in the address, and the page turns each code into its own fixed words (T285).
/// </summary>
/// <param name="Page">The page it is for: <see cref="SignInOutcome.PagePath" />, <see cref="ProfileOutcome.PagePath" />,
/// <see cref="ChangePasswordOutcome.PagePath" /> or <see cref="LinkExternalOutcome.PagePath" />.</param>
/// <param name="Codes">The codes, in the order the endpoint sent them; change password's may be several.</param>
/// <param name="Provider">The institutional sign-in a Remove's result is about, by its provider's key.</param>
/// <param name="LockedMinutes">How long a lock the account already had has left, in whole minutes.</param>
/// <param name="Address">
/// The address the forgotten-password page was given, for its "Check your email" answer to name (T340). The visitor's own
/// typing, said back to them; never read from an account, so it says nothing about whether one holds it.
/// </param>
public sealed record AccountOutcome(
    string Page,
    IReadOnlyList<string> Codes,
    string? Provider = null,
    int? LockedMinutes = null,
    string? Address = null)
{
    /// <summary>The first code; null when there is none.</summary>
    public string? Code => Codes is { Count: > 0 } ? Codes[0] : null;

    /// <summary>The sign-in page's refusal or notice.</summary>
    public static AccountOutcome SignIn(string code) => new(SignInOutcome.PagePath, [code]);

    /// <summary>My account's result: a status (<see cref="ProfileOutcome.IsStatus" />) or a refusal.</summary>
    public static AccountOutcome Profile(string code, string? provider = null, TimeSpan? lockedFor = null)
        => new(ProfileOutcome.PagePath, [code], provider, lockedFor is { } wait ? ChangePasswordOutcome.Minutes(wait) : null);

    /// <summary>
    /// Change password's refusal, with <paramref name="codes" />; <see cref="ChangePasswordOutcome.Failed" /> when there
    /// are none.
    /// </summary>
    public static AccountOutcome ChangePassword(IEnumerable<string> codes, TimeSpan? lockedFor = null)
    {
        var distinct = codes.Where(code => !string.IsNullOrWhiteSpace(code)).Distinct(StringComparer.Ordinal).ToList();
        if (distinct.Count == 0)
        {
            distinct.Add(ChangePasswordOutcome.Failed);
        }

        return new(ChangePasswordOutcome.PagePath, distinct, LockedMinutes: lockedFor is { } wait ? ChangePasswordOutcome.Minutes(wait) : null);
    }

    /// <summary>The forgotten-password page's answer or refusal (T340), with the address it was given for "Check your email".</summary>
    public static AccountOutcome ForgotPassword(string code, string? address = null)
        => new(PasswordResetOutcome.ForgotPagePath, [code], Address: address);

    /// <summary>The reset page's refusal (T340): its codes, <see cref="PasswordResetOutcome.Failed" /> when there are none.</summary>
    public static AccountOutcome ResetPassword(IEnumerable<string> codes)
    {
        var distinct = codes.Where(code => !string.IsNullOrWhiteSpace(code)).Distinct(StringComparer.Ordinal).ToList();
        if (distinct.Count == 0)
        {
            distinct.Add(PasswordResetOutcome.Failed);
        }

        return new(PasswordResetOutcome.PagePath, distinct);
    }

    /// <summary>The link page's refusal.</summary>
    public static AccountOutcome LinkExternal(string code) => new(LinkExternalOutcome.PagePath, [code]);

    /// <summary>
    /// The lock's wait, held to <paramref name="lockout" />, the lockout Identity is configured with: that lockout when
    /// the outcome names none (<see cref="ChangePasswordOutcome.LockedFor(int?, TimeSpan)" />).
    /// </summary>
    public TimeSpan LockedFor(TimeSpan lockout) => ChangePasswordOutcome.LockedFor(LockedMinutes, lockout);
}

/// <summary>
/// The outcome <c>App</c> took from the request, as <c>Routes</c> cascades it: given once, to the page it is for
/// (T341). One per render of Routes, so one for a page's prerender and one for its circuit, each of which draws it.
/// </summary>
/// <remarks>
/// Taken once: a page the circuit navigates to later, the same page included, is given nothing, so the result belongs to
/// the load the endpoint's redirect made, as the address's code did when the circuit navigated away from it.
/// </remarks>
public sealed class AccountOutcomeNotice
{
    private AccountOutcome? _outcome;

    public AccountOutcomeNotice(AccountOutcome? outcome)
    {
        _outcome = outcome;
    }

    /// <summary>The outcome, when it is for <paramref name="page" /> and has not been given yet; null otherwise.</summary>
    public AccountOutcome? Take(string page)
    {
        var outcome = _outcome;
        if (outcome is null || !string.Equals(outcome.Page, page, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        _outcome = null;
        return outcome;
    }
}
