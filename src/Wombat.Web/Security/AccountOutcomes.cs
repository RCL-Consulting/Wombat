using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Wombat.Web.Security;

/// <summary>
/// The one-time cookie that carries what an account endpoint did to the page it redirects to (T341): sign in, My account,
/// change password and link your institutional sign-in, and since T340 forgotten password and reset password. The
/// endpoint writes it and redirects to the page's plain address; <c>App.razor</c> takes it, once, as it renders that page,
/// and <c>Routes</c> cascades it to the page (<see cref="AccountOutcomeNotice" />).
/// </summary>
/// <remarks>
/// <para>
/// Until T341 each outcome was a code in the page's address (<c>/account/profile?status=sign-in-removed&amp;provider=…</c>,
/// <c>/account/login?error=LockedSignedOut</c>, <c>?error=RemoveWrongPassword</c>), and the page acted on it: a crafted link
/// showed a fixed notice that was false, or opened My account's Remove dialog with its password focused. Now the address
/// carries nothing a page acts on; only <c>returnUrl</c>, which is where to go next, not what happened, stays in it.
/// </para>
/// <para>
/// <b>One cookie for the four pages</b>, not one each: every endpoint redirects to exactly one page, so one outcome is
/// pending at a time, and a later redirect's replaces an earlier one's. The outcome names its page
/// (<see cref="AccountOutcome.Page" />), and is given only to a request for that page, so a sign-in's notice is never shown
/// on My account. Its path is <c>/account</c>, which covers all four and nothing outside them.
/// </para>
/// <para>
/// As <c>ActingRoleSwitchResults</c> and <c>RegisterCookie</c>: HttpOnly, SameSite=Lax, Secure as the request's scheme (so
/// the http replay works), and protected with Data Protection, so it cannot be written by hand; it holds its own end,
/// <see cref="Lifetime" /> after it was written, judged by the app's <see cref="TimeProvider" /> as the register cookie's
/// is. An outcome for My account or change password is bound to the account it was written for, so a person
/// signing in on the same browser is never told someone else's. Taken once: any page that reads it deletes it, so a reload
/// shows the plain page. A forged, lapsed, someone else's or another page's value reads as none.
/// </para>
/// <para>
/// No nonce is remembered, unlike the switch's word: a cookie read is deleted, and the value is HttpOnly, so sending it
/// again needs the cookie itself. A circuit resumed from My account's descriptor (<c>Blazor.resumeCircuit()</c>) draws
/// the page as it was, its result included, as the address's code did.
/// </para>
/// </remarks>
public sealed class AccountOutcomes
{
    /// <summary>The cookie's name.</summary>
    public const string CookieName = "wombat_account_outcome";

    /// <summary>The cookie's path: the four pages are all beneath it.</summary>
    public const string CookiePath = "/account";

    /// <summary>How long the outcome waits for its page: the redirect is followed at once, so this is generous.</summary>
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(2);

    private const string Purpose = "Wombat.Web.Security.AccountOutcomes.v1";

    private readonly IDataProtector _protector;
    private readonly TimeProvider _time;

    public AccountOutcomes(IDataProtectionProvider dataProtection, TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(dataProtection);
        ArgumentNullException.ThrowIfNull(time);

        // Not a time-limited protector: its clock is the system's, and the end is the payload's own, judged by _time, so a
        // test can pin it (RegisterCookie's rule).
        _protector = dataProtection.CreateProtector(Purpose);
        _time = time;
    }

    /// <summary>
    /// Leaves <paramref name="outcome" /> for its page and redirects there, coming back to <paramref name="returnUrl" />
    /// when the page takes one (sign in, link).
    /// </summary>
    public IResult Redirect(HttpContext context, AccountOutcome outcome, string? returnUrl = null)
    {
        Issue(context, outcome);
        return Results.LocalRedirect(Address(outcome.Page, returnUrl));
    }

    /// <summary>
    /// Leaves <paramref name="outcome" /> for its page. An outcome for a page only a signed-in person reaches (My account,
    /// change password) is bound to this request's signed-in user.
    /// </summary>
    public void Issue(HttpContext context, AccountOutcome outcome)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(outcome);

        var userId = IsSignedInPage(outcome.Page) ? context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value : null;
        var payload = JsonSerializer.Serialize(new Payload(
            outcome.Page, outcome.Codes, outcome.Provider, outcome.LockedMinutes, userId, _time.GetUtcNow() + Lifetime,
            outcome.Address));
        var value = _protector.Protect(payload);

        context.Response.Cookies.Append(CookieName, value, Options(context, Lifetime));
    }

    /// <summary>
    /// The outcome left for this request's page, taken: the cookie is deleted whatever it held. Null when there is none, or
    /// it is forged, lapsed, for another page, or for another account.
    /// </summary>
    public AccountOutcome? Take(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (!context.Request.Cookies.TryGetValue(CookieName, out var value) || string.IsNullOrEmpty(value))
        {
            return null;
        }

        Forget(context);

        var payload = Read(value);
        if (payload is null
            || string.IsNullOrEmpty(payload.Page)
            || payload.Codes is not { Count: > 0 }
            || !string.Equals(payload.Page, context.Request.Path.Value, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        if (IsSignedInPage(payload.Page)
            && (payload.UserId is null
                || !string.Equals(payload.UserId, context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value, StringComparison.Ordinal)))
        {
            return null;
        }

        return new AccountOutcome(payload.Page, payload.Codes, payload.Provider, payload.LockedMinutes, payload.Address);
    }

    /// <summary>
    /// What a cookie value holds, without taking it or judging which page or account it is for: for tests and diagnosis.
    /// Null when it is forged, lapsed or unreadable.
    /// </summary>
    public AccountOutcome? Peek(string? value)
    {
        return Read(value) is { Page: { Length: > 0 } page } payload
            ? new AccountOutcome(page, payload.Codes ?? [], payload.Provider, payload.LockedMinutes, payload.Address)
            : null;
    }

    /// <summary>The payload <paramref name="value" /> protects, while it lasts; null when forged, lapsed or unreadable.</summary>
    private Payload? Read(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        try
        {
            var payload = JsonSerializer.Deserialize<Payload>(_protector.Unprotect(value));
            return payload is not null && payload.Until > _time.GetUtcNow() ? payload : null;
        }
        catch (Exception exception) when (exception is CryptographicException or JsonException or FormatException)
        {
            return null;
        }
    }

    /// <summary>Deletes the cookie, if the response can still say so.</summary>
    public static void Forget(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (!context.Response.HasStarted && context.Request.Cookies.ContainsKey(CookieName))
        {
            context.Response.Cookies.Delete(CookieName, Options(context, maxAge: null));
        }
    }

    /// <summary>
    /// The page's plain address: <paramref name="page" />, with <c>returnUrl</c> for the two pages that take one. The link
    /// page always carries one, "/" when none was given, as it always has.
    /// </summary>
    public static string Address(string page, string? returnUrl)
    {
        ArgumentException.ThrowIfNullOrEmpty(page);

        if (string.Equals(page, LinkExternalOutcome.PagePath, StringComparison.Ordinal))
        {
            return LinkExternalOutcome.PageUrl(returnUrl);
        }

        return string.Equals(page, SignInOutcome.PagePath, StringComparison.Ordinal)
            ? SignInOutcome.PageUrl(returnUrl)
            : page;
    }

    private static bool IsSignedInPage(string page)
        => string.Equals(page, ProfileOutcome.PagePath, StringComparison.OrdinalIgnoreCase)
           || string.Equals(page, ChangePasswordOutcome.PagePath, StringComparison.OrdinalIgnoreCase);

    private static CookieOptions Options(HttpContext context, TimeSpan? maxAge) => new()
    {
        HttpOnly = true,
        SameSite = SameSiteMode.Lax,
        Secure = context.Request.IsHttps,
        Path = CookiePath,
        IsEssential = true,
        MaxAge = maxAge
    };

    private sealed record Payload(
        string Page,
        IReadOnlyList<string> Codes,
        string? Provider,
        int? LockedMinutes,
        string? UserId,
        DateTimeOffset Until,
        string? Address = null);
}

/// <summary>What the account outcomes need registered, for <c>Program.cs</c> and for every host that renders <c>App</c>.</summary>
public static class AccountOutcomesServiceCollectionExtensions
{
    public static IServiceCollection AddAccountOutcomes(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<AccountOutcomes>();
        return services;
    }
}
