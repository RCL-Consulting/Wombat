using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Common.Options;
using Wombat.Web.Security;

namespace Wombat.Web.Tests.Hosting;

/// <summary>
/// Forgotten password as a browser receives it (T340, flow 02's option B, Forgot-B boards 1 and 2; until T340 T339's
/// option A, words with no field): the form that asks for a link, and "Check your email" once the post is taken, the same
/// for every address. What the endpoint did comes in the one-time cookie (T341), once. The integration suite's
/// <c>Hosting/PasswordResetFlowTests</c> runs the post, the mail and the reset end to end.
/// </summary>
public sealed class ForgotPasswordPageTests
{
    private const string Path = "/account/forgot-password";

    [Fact]
    public void ThisIsTheHostsAnonymousPage()
        => AppTestHost.AnonymousPage.Should().Be(Path, "guard: the tests below read the page the host names");

    [Fact]
    public async Task ThePage_AsksForTheEmail_WithOneSendButton_AndTheWayBack()
    {
        await using var host = await AppTestHost.StartAsync();

        var (_, _, document) = await host.LoadAsync(Path);

        document.Title.Should().Be("Reset your password · Wombat");
        var card = document.QuerySelector(".account-form-container")!;
        card.QuerySelector("h1")!.TextContent.Trim().Should().Be("Reset your password");
        card.QuerySelector("h1 + p")!.TextContent.Trim().Should().Be(
            "Enter the email you sign in with. If it has a Wombat password, we will email it a link to choose a new one.");

        var form = card.QuerySelector("form")!;
        form.GetAttribute("action").Should().Be("/account/forgot-password/submit");
        form.GetAttribute("method").Should().Be("post");
        form.QuerySelector("input[name=__RequestVerificationToken]").Should().NotBeNull();
        var email = form.QuerySelector("input#forgot-email")!;
        email.GetAttribute("type").Should().Be("email");
        email.GetAttribute("name").Should().Be("Email");
        email.GetAttribute("autocomplete").Should().Be("username");
        email.HasAttribute("required").Should().BeTrue();
        email.HasAttribute("autofocus").Should().BeTrue("the one field takes the focus");
        email.HasAttribute("aria-invalid").Should().BeFalse();
        card.QuerySelector("label[for=forgot-email]")!.TextContent.Trim().Should().Be("Email");
        form.QuerySelectorAll("input:not([type=hidden])").Should().ContainSingle();

        var send = form.QuerySelector(".form-actions button[type=submit].btn.btn-primary")!;
        send.TextContent.Trim().Should().Be("Send reset link");
        send.QuerySelector("svg use")!.GetAttribute("href").Should().Be("/icons/mail.svg#i");

        card.QuerySelector(".alert").Should().BeNull("nothing is refused or reported on a first visit");
        var back = card.QuerySelector("a.account-link")!;
        back.TextContent.Trim().Should().Be("Back to sign in");
        back.GetAttribute("href").Should().Be("/account/login");
        card.QuerySelector(".account-note").Should().BeNull("no institution signs anyone in on this host");
        card.QuerySelectorAll("[style]").Should().BeEmpty();
    }

    [Fact]
    public async Task OnceTaken_ThePageSaysCheckYourEmail_NamingTheAddressTyped_TheSameForEveryAddress()
    {
        await using var host = await AppTestHost.StartAsync();

        var (response, _, document) = await host.LoadWithOutcomeAsync(
            Path, AccountOutcome.ForgotPassword(PasswordResetOutcome.Sent, "someone@kgk.wombat.local"));

        document.Title.Should().Be("Check your email · Wombat");
        var card = document.QuerySelector(".account-form-container")!;
        card.QuerySelector("h1")!.TextContent.Trim().Should().Be("Check your email");
        var sent = card.QuerySelector(".alert.alert-info")!;
        sent.GetAttribute("role").Should().Be("status");
        var paragraphs = sent.QuerySelectorAll("p").Select(p => Collapse(p.TextContent)).ToList();
        paragraphs.Should().Equal(
            "If an account with a Wombat password uses someone@kgk.wombat.local, it will receive a link in the next few " +
            "minutes. The link works once, for 60 minutes.",
            "No email within a few minutes? Check the address, or ask your Wombat administrator to set a new password for you.");
        sent.QuerySelector("p + p strong")!.TextContent.Should().StartWith("No email",
            "the way round a held-back link is in the answer and bold, not a muted note (T340 review)");
        sent.QuerySelector(".account-email")!.TextContent.Should().Be("someone@kgk.wombat.local");
        card.QuerySelector(".account-note").Should().BeNull();
        card.QuerySelector("form").Should().BeNull("nothing more to type");
        var back = card.QuerySelector(".form-actions a.btn.btn-outline")!;
        back.TextContent.Trim().Should().Be("Back to sign in");
        back.GetAttribute("href").Should().Be("/account/login");

        response.Headers.GetValues("Set-Cookie").Should().Contain(cookie => cookie.StartsWith(AccountOutcomes.CookieName + "=;", StringComparison.Ordinal),
            "taken once: a reload shows the form");
    }

    [Fact]
    public async Task TheClientsLimit_IsARefusalAboveTheForm_Focused()
    {
        await using var host = await AppTestHost.StartAsync();

        var (_, _, document) = await host.LoadWithOutcomeAsync(Path, AccountOutcome.ForgotPassword(PasswordResetOutcome.TooManyRequests));

        document.Title.Should().Be("Error: Reset your password · Wombat");
        var refusal = document.QuerySelector(".alert.alert-danger#forgot-error")!;
        refusal.TextContent.Trim().Should().Be(
            "Too many reset links have been asked for from this network. Wait a few minutes and try again.");
        refusal.HasAttribute("autofocus").Should().BeTrue();
        var email = document.QuerySelector("input#forgot-email")!;
        email.HasAttribute("autofocus").Should().BeFalse("the refusal takes the focus");
        email.GetAttribute("aria-describedby").Should().Be("forgot-error");
    }

    [Fact]
    public async Task ABlankAddress_IsSaidUnderTheField()
    {
        await using var host = await AppTestHost.StartAsync();

        var (_, _, document) = await host.LoadWithOutcomeAsync(Path, AccountOutcome.ForgotPassword(PasswordResetOutcome.EmailMissing));

        var email = document.QuerySelector("input#forgot-email")!;
        email.GetAttribute("aria-invalid").Should().Be("true");
        email.GetAttribute("aria-describedby").Should().Be("forgot-email-message");
        document.QuerySelector("#forgot-email-message.validation-message")!.TextContent.Trim().Should().Be("Enter your email.");
        document.QuerySelector(".alert").Should().BeNull();
    }

    [Fact]
    public async Task WhereAnInstitutionSignsPeopleIn_ThePageSaysItsPasswordIsTheInstitutions()
    {
        await using var host = await AppTestHost.StartAsync(services => services.Configure<SsoOptions>(options =>
            options.Providers = [new SsoProviderOptions { Key = "kgk", DisplayName = "Kgosi Kgari Teaching Hospital", InstitutionId = 1 }]));

        var (_, _, document) = await host.LoadAsync(Path);

        Collapse(document.QuerySelector(".account-note")!.TextContent).Should().Be(
            "If your institution signs you in, use its button on the sign-in page. Your institution resets that password, not Wombat.");
    }

    private static string Collapse(string text) => System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ").Trim();
}
