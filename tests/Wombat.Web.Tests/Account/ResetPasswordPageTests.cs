using Bunit;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Wombat.Application.Features.Accounts;
using Wombat.Web.Components.Pages.Account;
using Wombat.Web.Security;
using Wombat.Web.Services;
using Wombat.Web.Tests.Accessibility;

namespace Wombat.Web.Tests.Account;

/// <summary>
/// Choose a new password, from the emailed link (T340, flow 02's option B, Forgot-B boards 3 and 3'): the form when the
/// link held in the reset cookie still works, the "Reset link expired" card when it does not or there is none, and a
/// refusal in the card above the action row, as Change password's. The integration suite's
/// <c>Hosting/PasswordResetFlowTests</c> runs the link, the post and the reset end to end.
/// </summary>
public sealed class ResetPasswordPageTests : TestContext
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 7, 30, 0, TimeSpan.Zero);

    private static readonly string Code = PasswordResetLink.Code("user-duplessis", "token");

    private readonly CheckSender _sender = new();
    private readonly PasswordResetCookie _cookie = new(new EphemeralDataProtectionProvider(), new FixedClock(Now));

    public ResetPasswordPageTests()
    {
        Services.AddSingleton<IScopedSender>(_sender);
        Services.AddSingleton<ILogger<ResetPassword>>(NullLogger<ResetPassword>.Instance);
        Services.AddSingleton(_cookie);
        Services.AddSingleton(Options.Create(new IdentityOptions
        {
            Password = new PasswordOptions
            {
                RequireDigit = true,
                RequireLowercase = true,
                RequireUppercase = true,
                RequireNonAlphanumeric = true,
                RequiredLength = 12,
                RequiredUniqueChars = 4
            }
        }));
    }

    [Fact]
    public void AWorkingLink_ShowsTheForm_WithTheSixRules_AndNoCodeInIt()
    {
        var (cut, _) = Render(Held());

        cut.Find("h1").TextContent.Trim().Should().Be("Choose a new password");
        var whose = cut.Find("h1 + p");
        Collapse(whose.TextContent).Should().Be("This link sets the password of the Wombat account d•••@kgk.wombat.local.",
            "a link planted in this browser shows an account that is not the visitor's (login CSRF, T340 review)");
        whose.QuerySelector(".account-email")!.TextContent.Should().Be("d•••@kgk.wombat.local");
        var form = cut.Find("form");
        form.GetAttribute("action").Should().Be("/account/reset-password/submit");
        form.GetAttribute("method").Should().Be("post");
        form.QuerySelector("input[type=hidden][name=Link]")!.GetAttribute("value").Should().Be(PasswordResetCookie.Fingerprint(Code));
        cut.Markup.Should().NotContain(Code, "the code is the cookie's, never the page's");

        var password = cut.Find($"#{ResetPassword.NewId}");
        password.GetAttribute("name").Should().Be("NewPassword");
        password.GetAttribute("autocomplete").Should().Be("new-password");
        password.GetAttribute("aria-describedby").Should().Be(ResetPassword.RulesId);
        password.HasAttribute("autofocus").Should().BeTrue();
        cut.FindAll($"#{ResetPassword.RulesId} li").Should().HaveCount(6);
        cut.Find($"#{ResetPassword.ConfirmId}").GetAttribute("name").Should().Be("ConfirmPassword");
        cut.Find(".form-actions button[type=submit].btn-primary").TextContent.Trim().Should().Be("Set password");
        cut.FindAll(".alert").Should().BeEmpty();
        cut.FindAll("[aria-invalid]").Should().BeEmpty();
        IdReferences.Broken(cut).Should().BeEmpty();
        _sender.Checked.Should().Equal(Code);
    }

    [Fact]
    public void NoCookie_IsTheExpiredCard()
    {
        var (cut, _) = Render(cookie: null);

        ExpiredCardShown(cut);
        _sender.Checked.Should().BeEmpty("nothing to ask about");
    }

    [Fact]
    public void ALinkThatNoLongerWorks_IsTheExpiredCard_AndTheCookieGoes()
    {
        _sender.Works = false;

        var (cut, context) = Render(Held());

        ExpiredCardShown(cut);
        context.Response.Headers.SetCookie.ToString().Should().StartWith(PasswordResetCookie.CookieName + "=;");
    }

    [Fact]
    public void AForgedCookie_IsTheExpiredCard()
    {
        var (cut, _) = Render("forged-value");

        ExpiredCardShown(cut);
    }

    [Fact]
    public void ABrokenRule_IsSaidAboveTheActions_AndMarksNewPassword()
    {
        var (cut, _) = Render(Held(), ["PasswordTooShort", "PasswordRequiresUpper"]);

        var refusal = cut.Find($"#{ResetPassword.RefusalId}.alert-danger");
        refusal.QuerySelector("strong")!.TextContent.Trim().Should().Be("Your password was not reset.");
        refusal.QuerySelectorAll("li").Select(item => item.TextContent.Trim())
            .Should().Equal("At least 12 characters.", "An upper-case letter.");
        refusal.HasAttribute("autofocus").Should().BeTrue();

        var password = cut.Find($"#{ResetPassword.NewId}");
        password.GetAttribute("aria-invalid").Should().Be("true");
        password.GetAttribute("aria-describedby").Should().Be($"{ResetPassword.NewMessageId} {ResetPassword.RefusalId}");
        password.HasAttribute("autofocus").Should().BeFalse("the refusal takes the focus");
        cut.Find($"#{ResetPassword.NewMessageId}").TextContent.Trim().Should().Be("The new password does not meet the rules below.");
        IdReferences.Broken(cut).Should().BeEmpty();
    }

    [Fact]
    public void AConfirmationThatDiffers_MarksConfirm()
    {
        var (cut, _) = Render(Held(), [PasswordResetOutcome.ConfirmationMismatch]);

        var confirm = cut.Find($"#{ResetPassword.ConfirmId}");
        confirm.GetAttribute("aria-invalid").Should().Be("true");
        cut.Find($"#{ResetPassword.ConfirmMessageId}").TextContent.Trim().Should().Be("The password confirmation does not match.");
        Collapse(cut.Find($"#{ResetPassword.RefusalId}").TextContent)
            .Should().Be("Your password was not reset. The password confirmation does not match.");
    }

    [Fact]
    public void AnotherLinkOpened_SaysNothingWasReset()
        => Collapse(Render(Held(), [PasswordResetOutcome.OtherLink]).Cut.Find($"#{ResetPassword.RefusalId}").TextContent)
            .Should().Be(PasswordResetOutcome.OtherLinkMessage);

    private static void ExpiredCardShown(IRenderedComponent<ResetPassword> cut)
    {
        cut.Find("h1").TextContent.Trim().Should().Be("Reset link expired");
        cut.FindAll("p").Select(p => p.TextContent.Trim()).Should().Equal(
            "This link has expired or has already been used.",
            "Ask for a new link, and use it within the time its email gives.");
        var ask = cut.Find(".form-actions a.btn.btn-primary");
        ask.TextContent.Trim().Should().Be("Ask for a new link");
        ask.GetAttribute("href").Should().Be("/account/forgot-password");
        cut.Find("a.account-link").GetAttribute("href").Should().Be("/account/login");
        cut.FindAll("form").Should().BeEmpty();
    }

    private string Held()
    {
        var context = new DefaultHttpContext();
        _cookie.Open(context, Code);
        var written = context.Response.Headers.SetCookie.ToString();
        var prefix = PasswordResetCookie.CookieName + "=";
        return written[(written.IndexOf(prefix, StringComparison.Ordinal) + prefix.Length)..].Split(';')[0];
    }

    private (IRenderedComponent<ResetPassword> Cut, HttpContext Context) Render(string? cookie, IReadOnlyList<string>? codes = null)
    {
        var context = new DefaultHttpContext();
        if (cookie is not null)
        {
            context.Request.Headers.Cookie = $"{PasswordResetCookie.CookieName}={cookie}";
        }

        SetRendererInfo(new RendererInfo("Static", isInteractive: false));
        var notice = new AccountOutcomeNotice(codes is null ? null : AccountOutcome.ResetPassword(codes));
        var cut = RenderComponent<ResetPassword>(parameters => parameters
            .AddCascadingValue<HttpContext>(context)
            .AddCascadingValue(notice));
        return (cut, context);
    }

    private static string Collapse(string text) => System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ").Trim();

    private sealed class CheckSender : IScopedSender
    {
        public bool Works { get; set; } = true;

        public List<string> Checked { get; } = [];

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            if (request is CheckPasswordResetLinkQuery check)
            {
                Checked.Add(check.Code);
                return Task.FromResult((TResponse)(object?)(Works ? "d•••@kgk.wombat.local" : null)!);
            }

            throw new InvalidOperationException($"Not expected: {request.GetType().Name}");
        }

        public Task Send(IRequest request, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException($"Not expected: {request.GetType().Name}");
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
