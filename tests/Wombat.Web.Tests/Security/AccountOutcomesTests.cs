using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Wombat.Web.Security;

namespace Wombat.Web.Tests.Security;

/// <summary>
/// T341: the one-time cookie that carries what an account endpoint did to the page it redirects to. Taken once, by the
/// page it is for, for the account it was written for, within its two minutes; anything else reads as no outcome.
/// </summary>
public sealed class AccountOutcomesTests
{
    private readonly EphemeralDataProtectionProvider _keys = new();
    private readonly MovableClock _time = new(new DateTimeOffset(2026, 12, 1, 8, 0, 0, TimeSpan.Zero));

    [Fact]
    public void AnOutcome_IsTakenByItsPage_Once_AndTheCookieIsDeleted()
    {
        var outcomes = NewOutcomes();
        var value = Issue(outcomes, AccountOutcome.Profile(ProfileOutcome.RemoveWrongPassword, "kgk"), userId: "thandi");

        var taking = Request(ProfileOutcome.PagePath, value, userId: "thandi");
        outcomes.Take(taking).Should().BeEquivalentTo(
            new AccountOutcome(ProfileOutcome.PagePath, [ProfileOutcome.RemoveWrongPassword], "kgk"));
        taking.Response.Headers.SetCookie.ToString().Should().StartWith(AccountOutcomes.CookieName + "=;",
            "taken once: the browser drops it, so a reload is the plain page");
    }

    [Fact]
    public void TheCookie_IsHttpOnly_Lax_OnTheAccountPaths_ForTwoMinutes_AndProtected()
    {
        var outcomes = NewOutcomes();
        var context = new DefaultHttpContext();

        outcomes.Issue(context, AccountOutcome.SignIn(SignInOutcome.LockedSignedOut));

        var cookie = context.Response.Headers.SetCookie.ToString();
        var attributes = cookie.Split(';', StringSplitOptions.TrimEntries).Skip(1).Select(part => part.ToLowerInvariant()).ToList();
        attributes.Should().Contain("httponly").And.Contain("samesite=lax").And.Contain("path=/account").And.Contain("max-age=120");
        attributes.Should().NotContain("secure", "the request was http, as the replay's is");
        cookie.Should().NotContain(SignInOutcome.LockedSignedOut, "the value is protected");
    }

    [Fact]
    public void AnOutcomeForAnotherPage_ReadsAsNone_AndIsStillDeleted()
    {
        var outcomes = NewOutcomes();
        var value = Issue(outcomes, AccountOutcome.SignIn(SignInOutcome.SignedOut));

        var elsewhere = Request("/account/register", value);
        outcomes.Take(elsewhere).Should().BeNull();
        elsewhere.Response.Headers.SetCookie.ToString().Should().StartWith(AccountOutcomes.CookieName + "=;");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("someone-else")]
    public void MyAccountsOutcome_IsBoundToTheAccountItWasWrittenFor(string? reader)
    {
        var outcomes = NewOutcomes();
        var value = Issue(outcomes, AccountOutcome.Profile(ProfileOutcome.Saved), userId: "thandi");

        outcomes.Take(Request(ProfileOutcome.PagePath, value, reader)).Should().BeNull(
            "a person signing in on the same browser is never told someone else's");
    }

    [Fact]
    public void ASignInPagesOutcome_IsForWhoeverIsSignedOut()
    {
        // Written while the session was still the request's (the lock's sign-out), read signed out.
        var outcomes = NewOutcomes();
        var value = Issue(outcomes, AccountOutcome.SignIn(SignInOutcome.LockedSignedOut), userId: "thandi");

        outcomes.Take(Request(SignInOutcome.PagePath, value, userId: null))!.Code.Should().Be(SignInOutcome.LockedSignedOut);
    }

    [Fact]
    public void AnOutcome_LapsesAfterTwoMinutes()
    {
        var outcomes = NewOutcomes();
        var value = Issue(outcomes, AccountOutcome.SignIn(SignInOutcome.SignedOut));

        _time.Advance(AccountOutcomes.Lifetime + TimeSpan.FromSeconds(1));

        outcomes.Take(Request(SignInOutcome.PagePath, value)).Should().BeNull();
    }

    [Theory]
    [InlineData("LockedSignedOut")]
    [InlineData("")]
    [InlineData("CfDJ8not-a-protected-value")]
    public void AValueWrittenByHand_ReadsAsNone(string value)
        => NewOutcomes().Take(Request(SignInOutcome.PagePath, value)).Should().BeNull();

    [Fact]
    public void AValueOfAnotherPurpose_ReadsAsNone()
    {
        var forged = _keys.CreateProtector("Wombat.Web.Security.RegisterCookie.v1")
            .Protect("{\"Page\":\"/account/login\",\"Codes\":[\"LockedSignedOut\"]}");

        NewOutcomes().Take(Request(SignInOutcome.PagePath, forged)).Should().BeNull();
    }

    [Fact]
    public void TheAddresses_CarryOnlyWhereToGoNext()
    {
        AccountOutcomes.Address(SignInOutcome.PagePath, "/progress").Should().Be("/account/login?returnUrl=%2Fprogress");
        AccountOutcomes.Address(SignInOutcome.PagePath, null).Should().Be("/account/login");
        AccountOutcomes.Address(LinkExternalOutcome.PagePath, null).Should().Be("/account/link-external?returnUrl=%2F");
        AccountOutcomes.Address(ProfileOutcome.PagePath, "/progress").Should().Be("/account/profile");
        AccountOutcomes.Address(ChangePasswordOutcome.PagePath, null).Should().Be("/account/change-password");
    }

    /// <summary>
    /// App hands the outcome to Routes as a parameter, which an interactive root writes into the page's descriptor as JSON
    /// (web defaults) and the circuit reads back: My account's circuit must get the outcome its prerender drew.
    /// </summary>
    [Fact]
    public void AnOutcome_SurvivesTheDescriptorsJson()
    {
        var outcome = AccountOutcome.Profile(ProfileOutcome.RemoveAccountLocked, "kgk", TimeSpan.FromMinutes(7));
        var options = new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web);

        var read = System.Text.Json.JsonSerializer.Deserialize<AccountOutcome>(
            System.Text.Json.JsonSerializer.Serialize(outcome, options), options);

        read.Should().BeEquivalentTo(outcome);
        read!.Code.Should().Be(ProfileOutcome.RemoveAccountLocked);
    }

    private AccountOutcomes NewOutcomes() => new(_keys, _time);

    private static string Issue(AccountOutcomes outcomes, AccountOutcome outcome, string? userId = null)
    {
        var context = new DefaultHttpContext { User = Principal(userId) };
        outcomes.Issue(context, outcome);
        var written = context.Response.Headers.SetCookie.ToString();
        var prefix = AccountOutcomes.CookieName + "=";
        return written[(written.IndexOf(prefix, StringComparison.Ordinal) + prefix.Length)..].Split(';')[0];
    }

    private static DefaultHttpContext Request(string path, string value, string? userId = null)
    {
        var context = new DefaultHttpContext { User = Principal(userId) };
        context.Request.Path = path;
        context.Request.Headers.Cookie = $"{AccountOutcomes.CookieName}={value}";
        return context;
    }

    private static ClaimsPrincipal Principal(string? userId)
        => userId is null
            ? new ClaimsPrincipal(new ClaimsIdentity())
            : new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId)], "Test"));

    private sealed class MovableClock(DateTimeOffset now) : TimeProvider
    {
        private DateTimeOffset _now = now;

        public override DateTimeOffset GetUtcNow() => _now;

        public void Advance(TimeSpan by) => _now += by;
    }
}
