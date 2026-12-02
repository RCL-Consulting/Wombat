extern alias WombatWeb;

using System.Diagnostics;
using System.Net;
using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Audit;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;
using WombatWeb::Wombat.Web.Security;
using Wombat.Integration.Tests.MultiSourceFeedback;

namespace Wombat.Integration.Tests.Hosting;

/// <summary>
/// T340 end to end, through the whole web host on a PostgreSQL schema of its own: asking for a link on the
/// forgotten-password page, the mail, the link's start path, choosing the new password, and signing in with it. The same
/// answer, and the same time, for an address with an account and one without; a link that works once and for an hour; the
/// page's limits; and the outcome shown once.
/// </summary>
public sealed class PasswordResetFlowTests : IClassFixture<MsfRespondPageFlowTests.WebHost>
{
    private const string ForgotPath = "/account/forgot-password";
    private const string ForgotSubmit = "/account/forgot-password/submit";
    private const string PagePath = "/account/reset-password";
    private const string StartPath = "/account/reset-password/start";
    private const string SubmitPath = "/account/reset-password/submit";
    private const string SignInCookie = "__Host-Identity.Application";
    private const string NewPassword = "Reset-by-Link-2026!";

    private static readonly Uri Origin = new("https://localhost");

    private static int _nextSubnet;

    private readonly MsfRespondPageFlowTests.WebHost _host;

    public PasswordResetFlowTests(MsfRespondPageFlowTests.WebHost host)
    {
        _host = host;
    }

    [Fact]
    public async Task AResetByEmailedLink_WorksEndToEnd_AndEndsTheAccountsOtherSessions()
    {
        // The stamp checked on every request, so the session the reset ends is refused at once.
        await using var app = _host.Factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero)));

        var email = NewEmail();
        var account = await _host.CreateAssessorAsync(email);

        // Signed in elsewhere: the reset ends that session.
        var (elsewhere, _) = NewBrowser(app);
        using var otherSession = elsewhere;
        await SignInAsync(otherSession, email, MsfRespondPageFlowTests.WebHost.SignInPassword);
        (await SignedInAsync(otherSession)).Should().BeTrue("guard: the other session is signed in");

        var (browser, cookies) = NewBrowser(app);
        using (browser)
        {
            // Asked for with the address in another case and with spaces: the mail goes to the address as stored.
            using var ask = await AskAsync(browser, "  " + email.ToUpperInvariant() + " ");
            Answer(ask).Should().Be($"{ForgotPath} | Sent");

            var mail = MailsTo(email).Should().ContainSingle().Subject;
            mail.Subject.Should().Be("Reset your Wombat password");
            mail.TextBody.Should().Contain("It works once, for 60 minutes.");
            var link = LinkIn(mail);
            link.Should().StartWith(StartPath + "?code=");

            // The start path keeps the code in a __Host- cookie and sends the browser on with no query.
            using var start = await browser.GetAsync(link);
            start.StatusCode.Should().Be(HttpStatusCode.SeeOther);
            start.Headers.Location!.ToString().Should().Be(PagePath, "the code leaves the address bar by the redirect (T315)");
            start.Headers.CacheControl!.NoStore.Should().BeTrue();
            var held = SetCookies(start).Should().ContainSingle(cookie => cookie.StartsWith(PasswordResetCookie.CookieName + "=", StringComparison.Ordinal)).Subject;
            var attributes = held.Split(';').Skip(1).Select(part => part.Trim().ToLowerInvariant()).ToList();
            attributes.Should().Contain(["secure", "path=/", "httponly", "samesite=lax"]);
            attributes.Should().NotContain(attribute => attribute.StartsWith("domain=", StringComparison.Ordinal));
            held.Should().NotContain(link["/account/reset-password/start?code=".Length..], "the cookie is protected, never the code itself");

            var form = await LoadAsync(browser, PagePath);
            form.QuerySelector("h1")!.TextContent.Trim().Should().Be("Choose a new password");
            form.QuerySelector($"form[action='{SubmitPath}']").Should().NotBeNull();

            var stampBefore = await StampAsync(email);
            using var reset = await PostResetAsync(browser, form, NewPassword, NewPassword);
            Answer(reset).Should().Be("/account/login | PasswordReset");
            SetCookies(reset).Should().Contain(cookie => cookie.StartsWith(PasswordResetCookie.CookieName + "=;", StringComparison.Ordinal),
                "the link's cookie goes with the reset");
            (await StampAsync(email)).Should().NotBe(stampBefore, "a reset changes the security stamp");

            using var signInPage = await browser.GetAsync(reset.Headers.Location);
            var notice = Parse(await signInPage.Content.ReadAsStringAsync()).QuerySelector(".alert-info")!;
            notice.TextContent.Trim().Should().Be("Your password was reset. Sign in with your new password.");
            notice.GetAttribute("role").Should().Be("status");

            cookies.Container.GetCookies(Origin).Cast<Cookie>().Should().NotContain(cookie => cookie.Name == PasswordResetCookie.CookieName);
        }

        (await SignedInAsync(otherSession)).Should().BeFalse("the reset ends every other session of the account");

        var (fresh, _) = NewBrowser(app);
        using (fresh)
        {
            (await SignInAsync(fresh, email, MsfRespondPageFlowTests.WebHost.SignInPassword, expectSuccess: false))
                .Should().Be("/account/login | Refused", "the old password no longer signs in");
            await SignInAsync(fresh, email, NewPassword);
        }

        // Audited, the request and the reset, as the account, stamped with its institution: never the address, the code or
        // the password.
        var rows = await AuditRowsAsync(account.Id);
        var request = rows.Should().ContainSingle(row => row.Action == "RequestPasswordResetCommand").Subject;
        request.Success.Should().BeTrue();
        request.InstitutionId.Should().Be(account.InstitutionId);
        request.ActorDisplay.Should().Be("Signed Assessor");
        var changed = rows.Should().ContainSingle(row => row.Action == "ResetPasswordWithLinkCommand").Subject;
        changed.Success.Should().BeTrue();
        changed.InstitutionId.Should().Be(account.InstitutionId);
        foreach (var row in rows.Where(row => row.Action.Contains("PasswordReset", StringComparison.Ordinal)
                                              || row.Action.Contains("ResetPasswordWith", StringComparison.Ordinal)))
        {
            var text = row.SummaryJson + row.ErrorMessage + row.ActorDisplay;
            text.Should().NotContainEquivalentOf(email).And.NotContain(NewPassword).And.NotContain("code=");
        }
    }

    /// <summary>
    /// Every branch of the request is answered alike, words and time: an account mailed, an address no account holds, a
    /// deactivated account, an account that signs in only through its institution, an erased one (its address cleared, as
    /// <c>ErasureExecutor</c> leaves it), and an address past its own limit. The fault branches are
    /// <see cref="AFault_IsAnsweredAlike_NoSoonerThanTheFloor" />. Each answer takes at least the floor, far longer than
    /// any branch's own work, so a stopwatch learns nothing from any of them.
    /// </summary>
    [Fact]
    public async Task EveryBranch_GetsTheSameAnswer_NoSoonerThanTheFloor()
    {
        var known = NewEmail();
        await _host.CreateAssessorAsync(known);
        var unknown = NewEmail();
        var deactivated = NewEmail();
        var institutional = NewEmail();
        var erased = NewEmail();
        var throttled = NewEmail();
        await _host.CreateAssessorAsync(throttled);
        var lockedId = (await _host.CreateAssessorAsync(deactivated)).Id;
        var institutionalId = (await _host.CreateAssessorAsync(institutional)).Id;
        var erasedId = (await _host.CreateAssessorAsync(erased)).Id;
        await using (var scope = _host.Factory.Services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<IUserAdministrationService>().SetLockoutAsync(lockedId, locked: true);
            var users = scope.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>();
            var sso = (await users.FindByIdAsync(institutionalId))!;
            sso.AllowLocalPassword = false;
            (await users.UpdateAsync(sso)).Succeeded.Should().BeTrue();
            var gone = (await users.FindByIdAsync(erasedId))!;
            gone.UserName = $"erased-{Guid.NewGuid():N}";
            gone.NormalizedUserName = gone.UserName.ToUpperInvariant();
            gone.Email = null;
            gone.NormalizedEmail = null;
            gone.LockoutEnd = DateTimeOffset.MaxValue;
            (await users.UpdateAsync(gone)).Succeeded.Should().BeTrue();
        }

        // The throttled address's own links, each from a client of its own, up to its total over every network (T414); the
        // one timed below, from yet another client, is past it.
        for (var attempt = 1; attempt <= PasswordResetThrottle.AddressTotalLimit; attempt++)
        {
            var (spender, _) = NewBrowser(_host.Factory);
            using (spender)
            using (await AskAsync(spender, throttled))
            {
            }
        }

        var branches = new[]
        {
            ("known", known), ("unknown", unknown), ("deactivated", deactivated), ("institutional", institutional),
            ("erased", erased), ("past its limit", throttled)
        };
        var answers = new Dictionary<string, (string Answer, string Page, TimeSpan Took)>();
        foreach (var (name, address) in branches)
        {
            answers[name] = await TimedAskAsync(_host.Factory, address);
        }

        answers.Values.Select(answer => answer.Answer).Distinct().Should().ContainSingle()
            .Which.Should().Be($"{ForgotPath} | Sent", "the same redirect and the same outcome for every address (T287)");
        answers.Values.Select(answer => answer.Page).Distinct().Should().ContainSingle("the same page, word for word, but the address typed");
        answers["known"].Page.Should().Contain("Check your email");

        foreach (var (name, answer) in answers)
        {
            // 20 ms under the floor allows for the stopwatch and the timer's own resolution.
            answer.Took.Should().BeGreaterThanOrEqualTo(PasswordResetOutcome.AnswerFloor - TimeSpan.FromMilliseconds(20),
                $"the {name} address is answered no sooner than the floor");
        }

        MailsTo(known).Should().ContainSingle("the account is mailed");
        MailsTo(throttled).Should().HaveCount(PasswordResetThrottle.AddressTotalLimit, "past its total, nothing more is sent");
        foreach (var address in new[] { unknown, deactivated, institutional, erased })
        {
            MailsTo(address).Should().BeEmpty($"{address} is sent no link");
        }
    }

    /// <summary>A fault looking the account up, or queueing the mail, is logged and answered as every other request is.</summary>
    [Theory]
    [InlineData("lookup")]
    [InlineData("mail")]
    public async Task AFault_IsAnsweredAlike_NoSoonerThanTheFloor(string where)
    {
        await using var app = _host.Factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            if (where == "lookup")
            {
                services.AddScoped<IPasswordResetAccounts, ThrowingAccounts>();
            }
            else
            {
                services.AddSingleton<IEmailSender, ThrowingEmailSender>();
            }
        }));

        var email = NewEmail();
        await _host.CreateAssessorAsync(email);

        var (answer, page, took) = await TimedAskAsync(app, email);

        answer.Should().Be($"{ForgotPath} | Sent", "a fault could be an account's alone, so it is never shown");
        page.Should().Contain("Check your email");
        took.Should().BeGreaterThanOrEqualTo(PasswordResetOutcome.AnswerFloor - TimeSpan.FromMilliseconds(20));
        MailsTo(email).Should().BeEmpty();
    }

    /// <summary>
    /// Identity-backed (T340 review): a reset clears a failed-password lockout, the lock and the count, since the link
    /// proves the mailbox as the password would have.
    /// </summary>
    [Fact]
    public async Task AReset_ClearsAFailedPasswordLockout()
    {
        var email = NewEmail();
        var account = await _host.CreateAssessorAsync(email);
        await using (var scope = _host.Factory.Services.CreateAsyncScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>();
            var resets = scope.ServiceProvider.GetRequiredService<IPasswordResetAccounts>();

            var user = (await users.FindByIdAsync(account.Id))!;
            await users.AccessFailedAsync(user);
            await users.AccessFailedAsync(user);
            await users.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddMinutes(10));
            var token = await resets.IssueTokenAsync(account.Id);

            (await resets.ResetAsync(account.Id, token, NewPassword)).Kind.Should().Be(PasswordResetResultKind.Reset);
        }

        await using var fresh = _host.Factory.Services.CreateAsyncScope();
        var after = (await fresh.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>().FindByIdAsync(account.Id))!;
        after.LockoutEnd.Should().BeNull("the failed-password lockout ends with the reset");
        after.AccessFailedCount.Should().Be(0);
        (await PasswordIsAsync(email, NewPassword)).Should().BeTrue();
    }

    /// <summary>
    /// Identity-backed (T340 review): an account deactivated after its link was sent is refused at the reset, even where
    /// the deactivation left its security stamp as it was, so its token still verifies; and the deactivation stays.
    /// </summary>
    [Fact]
    public async Task AnAccountDeactivatedWithinTheHour_IsRefused_AndStaysDeactivated()
    {
        var email = NewEmail();
        var account = await _host.CreateAssessorAsync(email);
        await using (var scope = _host.Factory.Services.CreateAsyncScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>();
            var resets = scope.ServiceProvider.GetRequiredService<IPasswordResetAccounts>();
            var token = await resets.IssueTokenAsync(account.Id);

            // The lock alone, with no change of stamp: the token still verifies.
            var user = (await users.FindByIdAsync(account.Id))!;
            var stamp = user.SecurityStamp;
            (await users.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue)).Succeeded.Should().BeTrue();
            (await users.FindByIdAsync(account.Id))!.SecurityStamp.Should().Be(stamp, "guard: the stamp did not move");
            (await resets.FindByLinkAsync(account.Id, token)).Should().NotBeNull("guard: the token still verifies");

            (await resets.ResetAsync(account.Id, token, NewPassword)).Kind.Should().Be(PasswordResetResultKind.LinkRefused);
        }

        await using var fresh = _host.Factory.Services.CreateAsyncScope();
        var after = (await fresh.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>().FindByIdAsync(account.Id))!;
        after.LockoutEnd.Should().Be(DateTimeOffset.MaxValue, "a deactivation is never lifted by a reset");
        (await PasswordIsAsync(email, MsfRespondPageFlowTests.WebHost.SignInPassword)).Should().BeTrue("nothing was changed");
    }

    [Fact]
    public async Task ALink_WorksOnce()
    {
        var email = NewEmail();
        await _host.CreateAssessorAsync(email);
        var (browser, _) = NewBrowser(_host.Factory);
        using (browser)
        {
            using (await AskAsync(browser, email))
            {
            }

            var link = LinkIn(MailsTo(email).Single());
            using (await browser.GetAsync(link))
            {
            }

            var page = await LoadAsync(browser, PagePath);
            using (var reset = await PostResetAsync(browser, page, NewPassword, NewPassword))
            {
                Answer(reset).Should().Be("/account/login | PasswordReset", "guard: the first use resets");
            }

            // The same link again: refused, and the page says so.
            using (var again = await browser.GetAsync(link))
            {
                again.StatusCode.Should().Be(HttpStatusCode.SeeOther);
            }

            var card = Parse(await (await browser.GetAsync(PagePath)).Content.ReadAsStringAsync());
            card.QuerySelector("h1")!.TextContent.Trim().Should().Be("Reset link expired");
            card.QuerySelector($"form[action='{SubmitPath}']").Should().BeNull("no form for a spent link");
            card.QuerySelector($"a[href='{ForgotPath}']")!.TextContent.Trim().Should().Be("Ask for a new link");

            // The first form, posted again with the spent link held once more: refused, and nothing changes.
            using (await browser.GetAsync(link))
            {
            }

            var stamp = await StampAsync(email);
            using var replay = await PostResetAsync(browser, page, "Another-Pa55word!", "Another-Pa55word!");
            Answer(replay).Should().Be(PagePath, "a spent link is refused, and the page says so");
            (await StampAsync(email)).Should().Be(stamp);
            (await PasswordIsAsync(email, NewPassword)).Should().BeTrue();
        }
    }

    [Fact]
    public async Task AnExpiredLink_IsRefused()
    {
        // Tokens that have lapsed as soon as they are made: the provider's lifespan is the link's (PasswordResetTokenProvider).
        await using var app = _host.Factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.Configure<PasswordResetTokenProviderOptions>(options => options.TokenLifespan = TimeSpan.FromTicks(-1))));

        var email = NewEmail();
        await _host.CreateAssessorAsync(email);
        var (browser, _) = NewBrowser(app);
        using (browser)
        {
            using (await AskAsync(browser, email))
            {
            }

            using (await browser.GetAsync(LinkIn(MailsTo(email).Single())))
            {
            }

            using var page = await browser.GetAsync(PagePath);
            var card = Parse(await page.Content.ReadAsStringAsync());
            card.QuerySelector("h1")!.TextContent.Trim().Should().Be("Reset link expired");
            card.QuerySelectorAll("p").Select(p => p.TextContent.Trim()).Should().Contain("This link has expired or has already been used.");
            SetCookies(page).Should().Contain(cookie => cookie.StartsWith(PasswordResetCookie.CookieName + "=;", StringComparison.Ordinal),
                "a link that no longer works is not kept");
            (await PasswordIsAsync(email, MsfRespondPageFlowTests.WebHost.SignInPassword)).Should().BeTrue();
        }
    }

    [Fact]
    public async Task TheLinksLifetime_IsAnHour_FromItsOwnProvider()
    {
        await using var scope = _host.Factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<IPasswordResetAccounts>().LinkLifetime.Should().Be(TimeSpan.FromHours(1));
        scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<IdentityOptions>>().Value.Tokens.PasswordResetTokenProvider
            .Should().Be(PasswordResetTokenProvider.ProviderName, "the reset's tokens are the link's provider's, not the day-long default's");
    }

    [Fact]
    public async Task TheClient_IsLimited_AndOneAddressIsSentNoMoreThanItsLimit()
    {
        var email = NewEmail();
        await _host.CreateAssessorAsync(email);

        // One client: five requests, then refused, with the wait.
        var (browser, _) = NewBrowser(_host.Factory);
        using (browser)
        {
            var answers = new List<string>();
            string? retryAfter = null;
            for (var attempt = 1; attempt <= PasswordResetThrottle.ClientLimit + 1; attempt++)
            {
                using var ask = await AskAsync(browser, NewEmail());
                answers.Add(Answer(ask));
                retryAfter = ask.Headers.RetryAfter?.ToString();
            }

            answers.Take(PasswordResetThrottle.ClientLimit).Should().OnlyContain(answer => answer == $"{ForgotPath} | Sent");
            answers[^1].Should().Be($"{ForgotPath} | TooManyRequests");
            int.Parse(retryAfter!).Should().BeInRange(1, (int)PasswordResetThrottle.ClientWindow.TotalSeconds);

            using var page = await browser.GetAsync(ForgotPath);
            var shown = Parse(await page.Content.ReadAsStringAsync());
            shown.QuerySelector(".alert-danger")!.TextContent.Trim().Should().Be(PasswordResetOutcome.TooManyRequestsMessage);
            shown.QuerySelector($"form[action='{ForgotSubmit}']").Should().NotBeNull("the form is offered again");
        }

        // One address, from one client: three mails, then the same answer and none.
        var (stranger, _) = NewBrowser(_host.Factory);
        using (stranger)
        {
            for (var attempt = 1; attempt <= PasswordResetThrottle.AddressLimit + 1; attempt++)
            {
                using var ask = await AskAsync(stranger, email);
                Answer(ask).Should().Be($"{ForgotPath} | Sent", "an address past its limit is answered as every other");
            }
        }

        MailsTo(email).Should().HaveCount(PasswordResetThrottle.AddressLimit);

        // T414: the owner, asking from a network of their own, is still sent a link.
        var (owner, _) = NewBrowser(_host.Factory);
        using (owner)
        using (var ask = await AskAsync(owner, email))
        {
            Answer(ask).Should().Be($"{ForgotPath} | Sent");
        }

        MailsTo(email).Should().HaveCount(PasswordResetThrottle.AddressLimit + 1, "a stranger's three do not hold back the owner's");
    }

    [Fact]
    public async Task TheAnswer_IsShownOnce_AndACraftedAddressIsThePlainForm()
    {
        var (browser, _) = NewBrowser(_host.Factory);
        using (browser)
        {
            foreach (var query in new[] { "?status=Sent", "?error=TooManyRequests", "?code=Sent" })
            {
                var crafted = Parse(await (await browser.GetAsync(ForgotPath + query)).Content.ReadAsStringAsync());
                crafted.QuerySelector("h1")!.TextContent.Trim().Should().Be("Reset your password", query);
                crafted.QuerySelectorAll(".alert").Should().BeEmpty(query);
            }

            var address = NewEmail();
            using var ask = await AskAsync(browser, address);

            using (var shown = await browser.GetAsync(ask.Headers.Location))
            {
                var page = Parse(await shown.Content.ReadAsStringAsync());
                page.QuerySelector("h1")!.TextContent.Trim().Should().Be("Check your email");
                Normalise(page.QuerySelector(".alert-info p")!.TextContent).Should().Be(PasswordResetOutcome.SentMessage(address, 60));
                ask.Headers.Location!.ToString().Should().Be(ForgotPath, "nothing in the address");
            }

            var reloaded = Parse(await (await browser.GetAsync(ForgotPath)).Content.ReadAsStringAsync());
            reloaded.QuerySelector("h1")!.TextContent.Trim().Should().Be("Reset your password", "a reload shows the form");
            reloaded.QuerySelectorAll(".alert").Should().BeEmpty();

            // A blank address is said under the field, and counts nothing.
            var load = await LoadAsync(browser, ForgotPath);
            using var blank = await PostAskAsync(browser, load, "   ");
            Answer(blank).Should().Be($"{ForgotPath} | EmailMissing");
        }
    }

    [Fact]
    public async Task ARefusedPassword_ComesBackToThePage_AndTheLinkStillWorks()
    {
        var email = NewEmail();
        await _host.CreateAssessorAsync(email);
        var (browser, _) = NewBrowser(_host.Factory);
        using (browser)
        {
            using (await AskAsync(browser, email))
            {
            }

            using (await browser.GetAsync(LinkIn(MailsTo(email).Single())))
            {
            }

            var page = await LoadAsync(browser, PagePath);
            using (var mismatch = await PostResetAsync(browser, page, NewPassword, NewPassword + "x"))
            {
                Answer(mismatch).Should().Be($"{PagePath} | ConfirmationMismatch");
            }

            page = await LoadAsync(browser, PagePath);
            using (var shortOne = await PostResetAsync(browser, page, "short1A!", "short1A!"))
            {
                Answer(shortOne).Should().Be($"{PagePath} | PasswordTooShort");
                using var shown = await browser.GetAsync(shortOne.Headers.Location);
                var refusal = Parse(await shown.Content.ReadAsStringAsync()).QuerySelector("#reset-password-error.alert-danger")!;
                refusal.QuerySelector("strong")!.TextContent.Trim().Should().Be("Your password was not reset.");
                refusal.TextContent.Should().Contain("The new password needs:");
                refusal.QuerySelectorAll("li").Select(item => item.TextContent.Trim()).Should().Equal("At least 12 characters.");
            }

            (await PasswordIsAsync(email, MsfRespondPageFlowTests.WebHost.SignInPassword)).Should().BeTrue("nothing was changed");

            page = await LoadAsync(browser, PagePath);
            using var reset = await PostResetAsync(browser, page, NewPassword, NewPassword);
            Answer(reset).Should().Be("/account/login | PasswordReset", "the link still works after a refused password");
        }
    }

    // ─── helpers ─────────────────────────────────────────────────────────────

    /// <summary>One request from a browser of its own, timed from the post to its answer, and the page it leads to.</summary>
    private async Task<(string Answer, string Page, TimeSpan Took)> TimedAskAsync<TEntryPoint>(
        WebApplicationFactory<TEntryPoint> factory, string address)
        where TEntryPoint : class
    {
        var (browser, _) = NewBrowser(factory);
        using (browser)
        {
            var load = await LoadAsync(browser, ForgotPath);
            var watch = Stopwatch.StartNew();
            using var ask = await PostAskAsync(browser, load, address);
            watch.Stop();

            using var page = await browser.GetAsync(ask.Headers.Location);
            var shown = Parse(await page.Content.ReadAsStringAsync());
            var words = shown.QuerySelector("main")?.TextContent ?? shown.Body!.TextContent;
            return (Answer(ask), Normalise(words.Replace(address, "‹address›", StringComparison.Ordinal)), watch.Elapsed);
        }
    }

    private sealed class ThrowingAccounts : IPasswordResetAccounts
    {
        public TimeSpan LinkLifetime => TimeSpan.FromHours(1);

        public Task<PasswordResetAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("A fault the test put here: the database has gone.");

        public Task<string> IssueTokenAsync(string userId, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task<PasswordResetAccount?> FindByLinkAsync(string userId, string token, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task<PasswordResetResult> ResetAsync(
            string userId, string token, string newPassword, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();
    }

    private sealed class ThrowingEmailSender : IEmailSender
    {
        public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("A fault the test put here: the mail queue is full.");
    }


    /// <summary>
    /// Loads the forgotten-password page and posts its form. A previous answer not yet shown is taken by the first load
    /// ("Check your email", no form), so the page is loaded again for its form.
    /// </summary>
    private async Task<HttpResponseMessage> AskAsync(HttpClient browser, string email)
    {
        var page = await LoadAsync(browser, ForgotPath);
        if (page.QuerySelector($"form[action='{ForgotSubmit}']") is null)
        {
            page = await LoadAsync(browser, ForgotPath);
        }

        return await PostAskAsync(browser, page, email);
    }

    private static async Task<HttpResponseMessage> PostAskAsync(HttpClient browser, IHtmlDocument page, string email)
    {
        var form = page.QuerySelector($"form[action='{ForgotSubmit}']")!;
        return await browser.PostAsync(ForgotSubmit, new FormUrlEncodedContent(
        [
            new("__RequestVerificationToken", form.QuerySelector("input[name=__RequestVerificationToken]")!.GetAttribute("value")!),
            new("Email", email)
        ]));
    }

    private static async Task<HttpResponseMessage> PostResetAsync(HttpClient browser, IHtmlDocument page, string password, string confirmation)
    {
        var form = page.QuerySelector($"form[action='{SubmitPath}']")!;
        return await browser.PostAsync(SubmitPath, new FormUrlEncodedContent(
        [
            new("__RequestVerificationToken", form.QuerySelector("input[name=__RequestVerificationToken]")!.GetAttribute("value")!),
            new("Link", form.QuerySelector("input[name=Link]")!.GetAttribute("value")!),
            new("NewPassword", password),
            new("ConfirmPassword", confirmation)
        ]));
    }

    private static async Task<IHtmlDocument> LoadAsync(HttpClient browser, string path)
    {
        using var load = await browser.GetAsync(path);
        load.StatusCode.Should().Be(HttpStatusCode.OK, $"guard: {path} loads");
        return Parse(await load.Content.ReadAsStringAsync());
    }

    private async Task<string> SignInAsync(HttpClient browser, string email, string password, bool expectSuccess = true)
    {
        var form = (await LoadAsync(browser, "/account/login")).QuerySelector("form[action='/account/login/submit']")!;
        using var signIn = await browser.PostAsync("/account/login/submit", new FormUrlEncodedContent(
        [
            new("__RequestVerificationToken", form.QuerySelector("input[name=__RequestVerificationToken]")!.GetAttribute("value")!),
            new("Email", email),
            new("Password", password),
            new("ReturnUrl", string.Empty)
        ]));

        signIn.StatusCode.Should().Be(HttpStatusCode.Redirect);
        var answer = Answer(signIn);
        if (expectSuccess)
        {
            answer.Should().NotContain("/account/login", "guard: the sign-in succeeded");
        }

        return answer;
    }

    private static async Task<bool> SignedInAsync(HttpClient browser)
    {
        using var load = await browser.GetAsync("/account/profile");
        return load.StatusCode == HttpStatusCode.OK;
    }

    private string Answer(HttpResponseMessage response) => AccountAnswers.Of(_host.Factory.Services, response);

    private List<EmailMessage> MailsTo(string email)
        => _host.Factory.EmailSender.Messages
            .Where(message => string.Equals(message.To, email, StringComparison.OrdinalIgnoreCase))
            .ToList();

    /// <summary>The reset link a mail carries, as a path: the test host has no base URL.</summary>
    private static string LinkIn(EmailMessage mail)
    {
        var match = System.Text.RegularExpressions.Regex.Match(mail.TextBody, @"/account/reset-password/start\?code=[A-Za-z0-9_\-%]+");
        match.Success.Should().BeTrue("guard: the mail carries the link");
        return match.Value;
    }

    private async Task<List<AuditEntry>> AuditRowsAsync(string userId)
    {
        await using var scope = _host.Factory.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Set<AuditEntry>()
            .AsNoTracking()
            .Where(entry => entry.ActorUserId == userId)
            .ToListAsync();
    }

    private async Task<bool> PasswordIsAsync(string email, string password)
    {
        await using var scope = _host.Factory.Services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>();
        var user = await users.FindByEmailAsync(email);
        return await users.CheckPasswordAsync(user!, password);
    }

    private async Task<string?> StampAsync(string email)
    {
        await using var scope = _host.Factory.Services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>();
        return (await users.FindByEmailAsync(email))!.SecurityStamp;
    }

    private static (HttpClient Browser, CookieContainerHandler Cookies) NewBrowser<TEntryPoint>(WebApplicationFactory<TEntryPoint> factory)
        where TEntryPoint : class
    {
        var cookies = new CookieContainerHandler();
        var browser = factory.CreateDefaultClient(Origin, cookies);
        browser.DefaultRequestHeaders.Add("X-Forwarded-For", $"10.236.{Interlocked.Increment(ref _nextSubnet)}.7");
        return (browser, cookies);
    }

    private static IReadOnlyList<string> SetCookies(HttpResponseMessage response)
        => response.Headers.TryGetValues("Set-Cookie", out var cookies) ? cookies.ToList() : [];

    private static string NewEmail() => $"reset-{Guid.NewGuid():N}@example.test";

    private static string Normalise(string text) => System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ").Trim();

    private static IHtmlDocument Parse(string html) => new HtmlParser().ParseDocument(html);
}
