using FluentAssertions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Wombat.Application.Common.Email;
using Wombat.Application.Features.Accounts;
using Wombat.Web.Security;

namespace Wombat.Web.Tests.Security;

/// <summary>
/// T340: the reset cookie that holds a link's code (a <c>__Host-</c> cookie, protected, for half an hour from the link's
/// opening), the forgotten-password page's limits, and the mail's link to the start path.
/// </summary>
public sealed class PasswordResetCookieTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 7, 30, 0, TimeSpan.Zero);

    private static readonly string Code = PasswordResetLink.Code("user-1", "token");

    private readonly MovableClock _clock = new(Now);

    [Fact]
    public void TheMailsLink_OpensTheStartPath_WhichIsNotThePage()
    {
        MailRoutes.PasswordResetStart.Should().Be(PasswordResetOutcome.StartPath);
        PasswordResetOutcome.StartPath.Should().NotBe(PasswordResetOutcome.PagePath);
        PasswordResetLink.Url("https://wombat.example", Code)
            .Should().Be($"https://wombat.example/account/reset-password/start?code={Code}");
    }

    [Fact]
    public void TheCookie_IsAHostOnlySecureCookie_AndHoldsTheCodeProtected()
    {
        var cookie = new PasswordResetCookie(new EphemeralDataProtectionProvider(), _clock);
        var context = new DefaultHttpContext();

        cookie.Open(context, Code);

        var written = context.Response.Headers.SetCookie.ToString();
        written.Should().StartWith("__Host-wombat_password_reset=");
        var attributes = written.Split(';').Skip(1).Select(part => part.Trim().ToLowerInvariant()).ToList();
        attributes.Should().Contain(["secure", "path=/", "httponly", "samesite=lax", "max-age=1800"]);
        attributes.Should().NotContain(attribute => attribute.StartsWith("domain=", StringComparison.Ordinal));
        written.Should().NotContain(Code);

        cookie.Read(Returned(written)).Should().Be(Code);
    }

    [Fact]
    public void ACookiePastItsHalfHour_OrForged_ReadsAsNone()
    {
        var cookie = new PasswordResetCookie(new EphemeralDataProtectionProvider(), _clock);
        var context = new DefaultHttpContext();
        cookie.Open(context, Code);
        var written = context.Response.Headers.SetCookie.ToString();

        _clock.Now = Now + PasswordResetCookie.Lifetime;
        cookie.Read(Returned(written)).Should().BeNull();

        var forged = new DefaultHttpContext();
        forged.Request.Headers.Cookie = $"{PasswordResetCookie.CookieName}=forged";
        cookie.Read(forged).Should().BeNull();
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("not a code", false)]
    public void OnlyACode_IsHeld(string? code, bool held) => PasswordResetCookie.CanHold(code).Should().Be(held);

    [Fact]
    public void TheFormsBinding_IsTheCodesFingerprint_NotTheCode()
    {
        var fingerprint = PasswordResetCookie.Fingerprint(Code);

        fingerprint.Should().HaveLength(16).And.NotBe(Code);
        PasswordResetCookie.Fingerprints(Code, fingerprint).Should().BeTrue();
        PasswordResetCookie.Fingerprints(PasswordResetLink.Code("user-2", "token"), fingerprint).Should().BeFalse();
        PasswordResetCookie.Fingerprints(Code, null).Should().BeFalse();
    }

    [Fact]
    public void OneClient_MayAskFiveTimesIn15Minutes()
    {
        var throttle = new PasswordResetThrottle(_clock);
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("203.0.113.7");

        Enumerable.Range(0, PasswordResetThrottle.ClientLimit).Select(_ => throttle.RefuseClient(context)).Should().OnlyContain(wait => wait == null);
        throttle.RefuseClient(context).Should().Be(PasswordResetThrottle.ClientWindow);

        var other = new DefaultHttpContext();
        other.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("203.0.113.8");
        throttle.RefuseClient(other).Should().BeNull("another client counts its own");

        _clock.Now = Now + PasswordResetThrottle.ClientWindow;
        throttle.RefuseClient(context).Should().BeNull("a new window");
    }

    [Fact]
    public void OneAddress_IsSentThreeLinksAnHour_FromOneNetwork_WhateverItsCase()
    {
        var throttle = new PasswordResetThrottle(_clock);
        var network = From("203.0.113.7");

        throttle.AllowsAddress(network, "duplessis@kgk.test").Should().BeTrue();
        throttle.AllowsAddress(network, " DuPlessis@KGK.test ").Should().BeTrue();
        throttle.AllowsAddress(network, "duplessis@kgk.test").Should().BeTrue();
        throttle.AllowsAddress(network, "DUPLESSIS@kgk.test").Should().BeFalse("the fourth in the hour from this network");
        throttle.AllowsAddress(network, "someone-else@kgk.test").Should().BeTrue();

        _clock.Now = Now + PasswordResetThrottle.AddressWindow;
        throttle.AllowsAddress(network, "duplessis@kgk.test").Should().BeTrue();
    }

    /// <summary>T414: a stranger who spends an address's three links from their own network leaves the owner's network its own three.</summary>
    [Fact]
    public void AStrangersThreeLinks_DoNotStarveTheOwnersNetwork()
    {
        var throttle = new PasswordResetThrottle(_clock);
        var stranger = From("198.51.100.20");
        var owner = From("203.0.113.7");

        Enumerable.Range(0, PasswordResetThrottle.AddressLimit)
            .Select(_ => throttle.AllowsAddress(stranger, "duplessis@kgk.test")).Should().OnlyContain(allowed => allowed);
        throttle.AllowsAddress(stranger, "duplessis@kgk.test").Should().BeFalse("the stranger's network is past its three");

        throttle.AllowsAddress(owner, "duplessis@kgk.test").Should().BeTrue("the owner's own request still sends a link");
    }

    /// <summary>
    /// T414: however many networks ask, one address is sent at most <see cref="PasswordResetThrottle.AddressTotalLimit" />
    /// links an hour; a network past its own limit spends nothing of that total.
    /// </summary>
    [Fact]
    public void OneAddress_IsSentAtMostTheTotal_WhoeverAsks()
    {
        var throttle = new PasswordResetThrottle(_clock);
        var sent = 0;
        for (var network = 1; network <= 10; network++)
        {
            var client = From($"198.51.100.{network}");
            for (var attempt = 0; attempt < PasswordResetThrottle.AddressLimit + 1; attempt++)
            {
                if (throttle.AllowsAddress(client, "duplessis@kgk.test"))
                {
                    sent++;
                }
            }
        }

        sent.Should().Be(PasswordResetThrottle.AddressTotalLimit, "the total holds over every network");
        throttle.AllowsAddress(From("203.0.113.7"), "duplessis@kgk.test").Should().BeFalse("a fresh network finds the total spent");
        throttle.AllowsAddress(From("203.0.113.7"), "someone-else@kgk.test").Should().BeTrue();

        _clock.Now = Now + PasswordResetThrottle.AddressWindow;
        throttle.AllowsAddress(From("203.0.113.7"), "duplessis@kgk.test").Should().BeTrue("a new window");
    }

    [Fact]
    public void ANetworkPastItsOwnLimit_SpendsNothingOfTheTotal()
    {
        var throttle = new PasswordResetThrottle(_clock);
        var stranger = From("198.51.100.20");
        for (var attempt = 0; attempt < 50; attempt++)
        {
            throttle.AllowsAddress(stranger, "duplessis@kgk.test");
        }

        var others = Enumerable.Range(1, 10).Select(network => From($"203.0.113.{network}"))
            .Count(client => throttle.AllowsAddress(client, "duplessis@kgk.test"));
        others.Should().Be(PasswordResetThrottle.AddressTotalLimit - PasswordResetThrottle.AddressLimit);
    }

    private static DefaultHttpContext From(string address)
    {
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = System.Net.IPAddress.Parse(address);
        return context;
    }

    private static DefaultHttpContext Returned(string setCookie)
    {
        var prefix = PasswordResetCookie.CookieName + "=";
        var value = setCookie[prefix.Length..].Split(';')[0];
        var context = new DefaultHttpContext();
        context.Request.Headers.Cookie = prefix + value;
        return context;
    }

    private sealed class MovableClock(DateTimeOffset now) : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = now;

        public override DateTimeOffset GetUtcNow() => Now;
    }
}
