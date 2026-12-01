using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Wombat.Application.Features.Accounts;

namespace Wombat.Web.Security;

/// <summary>
/// What the reset page holds for the browser that opened a reset link (T340): the link's code, in one Data Protection
/// cookie for <see cref="Lifetime" /> from when the link was opened, as the register cookie holds an invitation's token
/// (<see cref="RegisterCookie" />, T373, S1, S2; T315).
/// </summary>
/// <remarks>
/// <para>
/// The mail's link opens <see cref="PasswordResetOutcome.StartPath" />, which keeps the code here and answers 303 to the
/// page with no query, so the code leaves the address bar by a redirect, and no later address, and no Referer the page
/// sends, holds it. The form posts to <see cref="PasswordResetOutcome.SubmitPath" />, which reads it from here.
/// </para>
/// <para>
/// <b>A <c>__Host-</c> cookie</b>, as the sign-in cookie is (<c>AppCookies</c>, T287): taken by a browser only from this
/// host, over a secure connection, with <c>Path=/</c> and no <c>Domain</c>, so another <c>rcl.co.za</c> subdomain cannot
/// plant a link of its own choosing in a Wombat visitor's browser (an account of its own, whose password the visitor would
/// then set and sign in to). The prefix requires <c>Secure</c>, so it is issued Secure always. Behind Caddy every request
/// is HTTPS; Chrome treats <c>http://localhost</c> as a secure origin, so development and the scenario replays work over
/// plain HTTP, as the sign-in cookie does; Safari over <c>http://localhost</c>, or plain HTTP by any other name, does not.
/// The register cookie is path-scoped instead and Secure as the request's scheme; this one holds a credential for an
/// existing account, so it takes the prefix.
/// </para>
/// <para>
/// HttpOnly and SameSite=Lax: the link is followed from a mail, a cross-site navigation, whose redirect must carry it.
/// Protected, so it cannot be written by hand; it holds its own end, judged by the app's <see cref="TimeProvider" />. A
/// forged, lapsed or unreadable value reads as none. Deleted when the reset is made, and when the link turns out not to
/// work. Never a password. The token in it is good for its own hour, judged by Identity; this cookie's half hour only
/// bounds how long the page waits for a password once the link is opened.
/// </para>
/// </remarks>
public sealed class PasswordResetCookie
{
    /// <summary>The cookie's name, with the <c>__Host-</c> prefix.</summary>
    public const string CookieName = "__Host-wombat_password_reset";

    /// <summary>How long the page holds a link for, from when it was opened.</summary>
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(30);

    private const string Purpose = "Wombat.Web.Security.PasswordResetCookie.v1";

    private readonly IDataProtector _protector;
    private readonly TimeProvider _time;

    public PasswordResetCookie(IDataProtectionProvider dataProtection, TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(dataProtection);
        ArgumentNullException.ThrowIfNull(time);

        _protector = dataProtection.CreateProtector(Purpose);
        _time = time;
    }

    /// <summary>Whether <paramref name="code" /> is one the start path holds: a code the link format reads.</summary>
    public static bool CanHold(string? code) => PasswordResetLink.Read(code) is not null;

    /// <summary>
    /// The form's binding to the link it was drawn for: the first 16 hex characters of the code's SHA-256, as Register's
    /// (T373 fix pass, B1). The submit compares it with the cookie's code, so a form drawn for one link never resets the
    /// account of another link this browser opened since. It is not the code, and the code cannot be had from it.
    /// </summary>
    public static string Fingerprint(string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(code)))[..16];
    }

    /// <summary>Whether <paramref name="sent" />, the form's binding, is <paramref name="code" />'s; a form without one is not.</summary>
    public static bool Fingerprints(string code, string? sent)
        => !string.IsNullOrEmpty(sent)
           && CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(Fingerprint(code)), Encoding.ASCII.GetBytes(sent));

    /// <summary>Holds <paramref name="code" /> for <see cref="Lifetime" /> from now.</summary>
    public void Open(HttpContext context, string code)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        var state = new PasswordResetState(code, _time.GetUtcNow() + Lifetime);
        context.Response.Cookies.Append(CookieName, _protector.Protect(JsonSerializer.Serialize(state)), Options(Lifetime));
    }

    /// <summary>The code the cookie holds; null when there is none, or it is forged, lapsed or unreadable.</summary>
    public string? Read(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (!context.Request.Cookies.TryGetValue(CookieName, out var value) || string.IsNullOrEmpty(value))
        {
            return null;
        }

        try
        {
            var state = JsonSerializer.Deserialize<PasswordResetState>(_protector.Unprotect(value));
            return state is not null && state.Until > _time.GetUtcNow() && CanHold(state.Code) ? state.Code : null;
        }
        catch (Exception exception) when (exception is CryptographicException or JsonException or FormatException)
        {
            return null;
        }
    }

    /// <summary>Deletes the cookie, if the response can still say so.</summary>
    public static void Delete(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (!context.Response.HasStarted)
        {
            context.Response.Cookies.Delete(CookieName, Options(maxAge: null));
        }
    }

    private static CookieOptions Options(TimeSpan? maxAge) => new()
    {
        HttpOnly = true,
        SameSite = SameSiteMode.Lax,
        Secure = true,
        Path = "/",
        Domain = null,
        IsEssential = true,
        MaxAge = maxAge
    };

    /// <summary>What the cookie holds: the link's code, and when the cookie lapses.</summary>
    private sealed record PasswordResetState(string Code, DateTimeOffset Until);
}
