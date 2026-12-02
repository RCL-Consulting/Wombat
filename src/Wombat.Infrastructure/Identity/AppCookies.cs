using Microsoft.AspNetCore.Identity;

namespace Wombat.Infrastructure.Identity;

/// <summary>
/// The name of the app's own sign-in cookie (T287), with the <c>__Host-</c> prefix, as the external cookie has carried
/// since T156 (<see cref="ExternalSignInCookie" />).
/// </summary>
/// <remarks>
/// <para>
/// A <c>__Host-</c> cookie is taken by a browser only from this host, over a secure connection, with <c>Path=/</c> and no
/// <c>Domain</c>. So another <c>rcl.co.za</c> subdomain, which can set a cookie for the parent domain that every subdomain
/// receives, cannot plant a sign-in in a Wombat visitor's browser under this name.
/// </para>
/// <para>
/// The prefix requires the <c>Secure</c> attribute, so it is issued Secure always. Behind Caddy every request is HTTPS
/// (forwarded headers). Chrome treats <c>http://localhost</c> as a secure origin, so development and the scenario replays,
/// which use Chrome on localhost, keep working over plain HTTP, as they do for the external cookie (confirmed in Chrome in
/// the T286 review). Safari refuses a Secure cookie over <c>http://localhost</c>, and plain HTTP by a machine name or an IP
/// address fails in every browser: sign-in there needs HTTPS. A test client over plain HTTP that is not a browser does not send a Secure
/// cookie back, so the hosting tests browse over <c>https://localhost</c>.
/// </para>
/// <para>
/// Renaming it signed every user out once, when T287 was deployed: the old cookie is no longer read. Nothing was live.
/// </para>
/// <para>
/// <b>The antiforgery cookie takes the prefix outside Development only</b> (<see cref="Antiforgery" />, T410; adopted on
/// recommendation 2026-12-02). A <c>__Host-</c> cookie must be Secure, and ASP.NET Core's antiforgery throws on any
/// request that is not HTTPS when its cookie's <c>SecurePolicy</c> is <c>Always</c> (<c>DefaultAntiforgery.CheckSSLConfig</c>,
/// met in T287's integration run). Development and the scenario replays run over <c>http://localhost:5080</c>, so there it
/// keeps the framework's own name and policy (<c>.AspNetCore.Antiforgery.‹hash›</c>, <c>SameAsRequest</c>); every other
/// environment, production behind Caddy and the hosting tests over <c>https://localhost</c>, issues it as
/// <see cref="Antiforgery" />, Secure always, <c>Path=/</c>, no <c>Domain</c> (<c>Program.cs</c>). Until T410 it kept its
/// name everywhere; a planted antiforgery cookie buys at most a sign-in CSRF, since a signed-in user's token is bound to
/// their identity. Renaming it voids every form open in a browser when it is deployed: the old cookie is no longer read,
/// so a form posted from a page loaded before the deploy is refused once, and the page loaded again works.
/// </para>
/// </remarks>
public static class AppCookies
{
    /// <summary>The sign-in cookie: Identity's application scheme, with the <c>__Host-</c> prefix.</summary>
    public static readonly string SignIn = "__Host-" + IdentityConstants.ApplicationScheme;

    /// <summary>The antiforgery cookie outside Development, with the <c>__Host-</c> prefix (T410).</summary>
    public const string Antiforgery = "__Host-Antiforgery";
}
