using System.Net;
using AngleSharp.Html.Parser;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Wombat.Integration.Tests.MultiSourceFeedback;

namespace Wombat.Integration.Tests.Hosting;

/// <summary>
/// T287: the sign-in cookie, as the whole Web host issues it, carries the <c>__Host-</c> prefix and what it requires
/// (Secure, <c>Path=/</c>, no <c>Domain</c>), as the external cookie has since T156. Renaming it signed every user out once;
/// nothing was live. Since T410 the antiforgery cookie carries the prefix too, outside Development, which this host is not
/// ("IntegrationTest"); Development keeps the framework's name, since it is served over plain HTTP (<c>AppCookies</c>).
/// </summary>
public sealed class AppCookieFlowTests : IClassFixture<MsfRespondPageFlowTests.WebHost>
{
    private readonly MsfRespondPageFlowTests.WebHost _host;

    public AppCookieFlowTests(MsfRespondPageFlowTests.WebHost host)
    {
        _host = host;
    }

    [Fact]
    public async Task TheSignInCookie_IsAHostOnlySecureCookie()
    {
        var email = $"app-cookie-{Guid.NewGuid():N}@example.test";
        await _host.CreateAssessorAsync(email);
        using var browser = _host.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost")
        });
        browser.DefaultRequestHeaders.Add("X-Forwarded-For", $"10.239.{Random.Shared.Next(1, 250)}.7");

        using var page = await browser.GetAsync("/account/login");
        page.StatusCode.Should().Be(HttpStatusCode.OK);
        // T410: outside Development the antiforgery cookie is a __Host- cookie too, and the framework's name is not issued.
        ShouldBeHostOnly(SetCookies(page).Should().ContainSingle(cookie => cookie.StartsWith("__Host-Antiforgery=", StringComparison.Ordinal)).Which);
        SetCookies(page).Should().NotContain(cookie => cookie.StartsWith(".AspNetCore.Antiforgery", StringComparison.Ordinal));

        var form = new HtmlParser().ParseDocument(await page.Content.ReadAsStringAsync())
            .QuerySelector("form[action='/account/login/submit']")!;
        using var signIn = await browser.PostAsync("/account/login/submit", new FormUrlEncodedContent(
        [
            new("__RequestVerificationToken", form.QuerySelector("input[name=__RequestVerificationToken]")!.GetAttribute("value")!),
            new("Email", email),
            new("Password", MsfRespondPageFlowTests.WebHost.SignInPassword),
            new("ReturnUrl", string.Empty)
        ]));

        signIn.StatusCode.Should().Be(HttpStatusCode.Redirect);
        signIn.Headers.Location!.ToString().Should().NotContain("/account/login", "guard: signed in");
        ShouldBeHostOnly(SetCookies(signIn).Should().ContainSingle(cookie => cookie.StartsWith("__Host-Identity.Application=", StringComparison.Ordinal)).Which);
        SetCookies(signIn).Should().NotContain(cookie => cookie.StartsWith(".AspNetCore.Identity.Application", StringComparison.Ordinal));

        // The browser sends it back, over HTTPS, and is signed in.
        using var home = await browser.GetAsync("/account/profile");
        home.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private static void ShouldBeHostOnly(string setCookie)
    {
        var attributes = setCookie.Split(';').Skip(1).Select(part => part.Trim().ToLowerInvariant()).ToList();
        attributes.Should().Contain("secure", "a browser drops a __Host- cookie without it");
        attributes.Should().Contain("path=/");
        attributes.Should().NotContain(attribute => attribute.StartsWith("domain=", StringComparison.Ordinal));
        attributes.Should().Contain("httponly");
    }

    private static IReadOnlyList<string> SetCookies(HttpResponseMessage response)
        => response.Headers.TryGetValues("Set-Cookie", out var cookies) ? cookies.ToList() : [];
}
