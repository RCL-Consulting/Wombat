using FluentAssertions;
using Microsoft.Extensions.Options;
using Wombat.Application.Audit;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Features.Accounts;

namespace Wombat.Application.Tests.Features.Accounts;

/// <summary>
/// T340: the self-service password reset's handlers. Asking sends a link only to an account that may be reset, and
/// answers every address alike; the link's code round-trips; a reset spends the link, and is refused, with nothing
/// changed, for a link that no longer works or an account that may no longer be reset. The audit row never holds the
/// address, the code or the password.
/// </summary>
public sealed class PasswordResetTests
{
    private const string Address = "duplessis@kgk.wombat.local";

    private readonly FakeAccounts _accounts = new();
    private readonly CapturingEmailSender _mail = new();
    private readonly RecordingAuditContext _audit = new();

    // ─── Asking ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task AnAccountWithAPassword_IsMailedTheLink_AtItsOwnAddress_WithTheLinksLifetime()
    {
        var account = _accounts.Add(Account());

        await Ask("  DUPLESSIS@kgk.wombat.local ");

        var mail = _mail.Messages.Should().ContainSingle().Subject;
        mail.To.Should().Be(Address, "the account's address as stored, never the one typed");
        mail.Subject.Should().Be("Reset your Wombat password");
        mail.TextBody.Should().Contain("It works once, for 60 minutes.");
        var code = mail.TextBody.Split("/account/reset-password/start?code=")[1].Split(['\r', '\n', ' ', ')', ']'])[0];
        PasswordResetLink.Read(Uri.UnescapeDataString(code)).Should().Be((account.UserId, "token-for-" + account.UserId));
        mail.HtmlBody.Should().Contain("https://wombat.example/account/reset-password/start?code=");

        _audit.Actor.Should().Be((account.UserId, "Pieter du Plessis"), "the row names the account, by its name");
        _audit.Institution.Should().Be(3);
    }

    [Fact]
    public async Task AnAdministrator_MayResetByEmailToo()
    {
        _accounts.Add(Account() with { InstitutionId = null });

        await Ask(Address);

        _mail.Messages.Should().ContainSingle("neither T340 nor DESIGN.md keeps an Administrator from it");
        _audit.Institution.Should().BeNull("an account with no institution is stamped with none");
    }

    [Theory]
    [InlineData("deactivated")]
    [InlineData("institutional")]
    [InlineData("no password")]
    public async Task AnAccountThatMayNotBeReset_IsSentNothing_AndTheAnswerIsTheSame(string why)
    {
        var account = Account();
        _accounts.Add(why switch
        {
            "deactivated" => account with { IsDeactivated = true },
            "institutional" => account with { AllowsLocalPassword = false },
            _ => account with { HasPassword = false }
        });

        await Ask(Address);

        _mail.Messages.Should().BeEmpty();
        _accounts.TokensIssued.Should().Be(0);
        _audit.Actor.Should().Be((account.UserId, "Pieter du Plessis"),
            "a request against the account is its administrators' to see, mailed or not");
    }

    [Fact]
    public async Task AnAddressNoAccountHolds_IsSentNothing_AndNamesNobody()
    {
        await Ask("nobody@example.test");

        _mail.Messages.Should().BeEmpty();
        _audit.Actor.Should().BeNull();
        _audit.Institution.Should().BeNull();
    }

    [Fact]
    public void TheRequestsAuditRow_HoldsNoAddress()
    {
        AuditPayloadSerializer.Serialize(new RequestPasswordResetCommand(Address)).Should().NotContain(Address).And.Contain("[REDACTED]");
        AuditPayloadSerializer.Serialize(new ResetPasswordWithLinkCommand("the-code", "The-Pa55word!"))
            .Should().NotContain("the-code").And.NotContain("The-Pa55word!");
        AuditPayloadSerializer.Serialize(new CheckPasswordResetLinkQuery("the-code")).Should().NotContain("the-code");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ABlankAddress_IsRefusedByTheValidator(string email)
        => new RequestPasswordResetCommandValidator().Validate(new RequestPasswordResetCommand(email)).IsValid.Should().BeFalse();

    // ─── The code ────────────────────────────────────────────────────────────

    [Fact]
    public void TheCode_RoundTrips_AndIsUrlSafe()
    {
        var token = "CfDJ8+abc/def==";
        var code = PasswordResetLink.Code("a1b2-c3", token);

        code.Should().MatchRegex("^[A-Za-z0-9_-]+$");
        PasswordResetLink.Read(code).Should().Be(("a1b2-c3", token));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not base64url!")]
    [InlineData("bm8tc2VwYXJhdG9y")] // "no-separator"
    public void AnythingElse_IsNoCode(string? code) => PasswordResetLink.Read(code).Should().BeNull();

    [Fact]
    public void AVeryLongValue_IsNoCode() => PasswordResetLink.Read(new string('a', PasswordResetLink.LongestCode + 1)).Should().BeNull();

    // ─── Resetting ───────────────────────────────────────────────────────────

    [Fact]
    public async Task AGoodLink_ResetsThePassword_AsTheAccount()
    {
        var account = _accounts.Add(Account());
        var code = PasswordResetLink.Code(account.UserId, "token-for-" + account.UserId);

        await Reset(code, "Reset-by-Link-2026!");

        _accounts.Resets.Should().Equal((account.UserId, "Reset-by-Link-2026!"));
        _audit.Actor.Should().Be((account.UserId, "Pieter du Plessis"));
        _audit.Institution.Should().Be(3);
    }

    [Fact]
    public async Task ALinkSpentOrExpired_IsRefused_AndNamesNobody()
    {
        var account = _accounts.Add(Account());
        _accounts.Refuse = true;

        var act = () => Reset(PasswordResetLink.Code(account.UserId, "spent"), "Reset-by-Link-2026!");

        (await act.Should().ThrowAsync<PasswordResetRefusedException>()).Which.LinkRefused.Should().BeTrue();
        _accounts.Resets.Should().BeEmpty();
        _audit.Actor.Should().BeNull("a token Identity refuses is a stranger's guess, put in nobody's log");
    }

    [Fact]
    public async Task NotACode_IsRefused()
    {
        var act = () => Reset("garbage", "Reset-by-Link-2026!");

        (await act.Should().ThrowAsync<PasswordResetRefusedException>()).Which.Message
            .Should().Be("The reset link has expired or has already been used.");
    }

    [Theory]
    [InlineData("deactivated")]
    [InlineData("institutional")]
    public async Task AnAccountChangedSinceTheMail_RefusesTheLink(string why)
    {
        var account = Account();
        _accounts.Add(why == "deactivated" ? account with { IsDeactivated = true } : account with { AllowsLocalPassword = false });

        var act = () => Reset(PasswordResetLink.Code(account.UserId, "token-for-" + account.UserId), "Reset-by-Link-2026!");

        (await act.Should().ThrowAsync<PasswordResetRefusedException>()).Which.LinkRefused.Should().BeTrue();
        _accounts.Resets.Should().BeEmpty();
    }

    [Fact]
    public async Task APasswordTheRulesRefuse_CarriesTheirCodes()
    {
        var account = _accounts.Add(Account());
        _accounts.RefusePassword = ["PasswordTooShort", "PasswordRequiresUpper"];

        var act = () => Reset(PasswordResetLink.Code(account.UserId, "token-for-" + account.UserId), "short1!");

        var refused = (await act.Should().ThrowAsync<PasswordResetRefusedException>()).Which;
        refused.LinkRefused.Should().BeFalse();
        refused.Codes.Should().Equal("PasswordTooShort", "PasswordRequiresUpper");
        refused.Message.Should().NotContain("short1!");
    }

    [Fact]
    public async Task TheCheck_SaysWhetherALinkStillWorks()
    {
        var account = _accounts.Add(Account());
        var handler = new CheckPasswordResetLinkQueryHandler(_accounts);
        var code = PasswordResetLink.Code(account.UserId, "token-for-" + account.UserId);

        (await handler.Handle(new CheckPasswordResetLinkQuery(code), CancellationToken.None))
            .Should().Be("d•••@kgk.wombat.local", "a working link names its account, masked");
        (await handler.Handle(new CheckPasswordResetLinkQuery("garbage"), CancellationToken.None)).Should().BeNull();
        _accounts.Refuse = true;
        (await handler.Handle(new CheckPasswordResetLinkQuery(code), CancellationToken.None)).Should().BeNull();
    }

    [Theory]
    [InlineData("ruth@kgk.wombat.local", "r•••@kgk.wombat.local")]
    [InlineData("a@b.test", "a•••@b.test")]
    [InlineData("first.last@sub.example.test", "f•••@sub.example.test")]
    [InlineData("no-at-sign", "•••")]
    public void TheAddress_IsMaskedBeyondItsFirstCharacter(string email, string masked)
        => PasswordResetLink.Mask(email).Should().Be(masked);

    // ─── helpers ─────────────────────────────────────────────────────────────

    private static PasswordResetAccount Account() => new(
        "user-duplessis", Address, "Pieter", "du Plessis", 3, AllowsLocalPassword: true, HasPassword: true, IsDeactivated: false);

    private Task Ask(string email)
        => new RequestPasswordResetCommandHandler(_accounts, _mail, _audit,
                Options.Create(new WombatOptions { BaseUrl = "https://wombat.example" }))
            .Handle(new RequestPasswordResetCommand(email), CancellationToken.None);

    private Task Reset(string code, string password)
        => new ResetPasswordWithLinkCommandHandler(_accounts, _audit)
            .Handle(new ResetPasswordWithLinkCommand(code, password), CancellationToken.None);

    private sealed class FakeAccounts : IPasswordResetAccounts
    {
        private readonly List<PasswordResetAccount> _accounts = [];

        public TimeSpan LinkLifetime => PasswordResetLink.Lifetime;

        public int TokensIssued { get; private set; }

        public bool Refuse { get; set; }

        public IReadOnlyList<string>? RefusePassword { get; set; }

        public List<(string UserId, string Password)> Resets { get; } = [];

        public PasswordResetAccount Add(PasswordResetAccount account)
        {
            _accounts.Add(account);
            return account;
        }

        public Task<PasswordResetAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
            => Task.FromResult(_accounts.FirstOrDefault(account => string.Equals(account.Email, email.Trim(), StringComparison.OrdinalIgnoreCase)));

        public Task<string> IssueTokenAsync(string userId, CancellationToken cancellationToken = default)
        {
            TokensIssued++;
            return Task.FromResult("token-for-" + userId);
        }

        public Task<PasswordResetAccount?> FindByLinkAsync(string userId, string token, CancellationToken cancellationToken = default)
            => Task.FromResult(Refuse || token != "token-for-" + userId ? null : _accounts.FirstOrDefault(account => account.UserId == userId));

        public Task<PasswordResetResult> ResetAsync(string userId, string token, string newPassword, CancellationToken cancellationToken = default)
        {
            if (RefusePassword is { } codes)
            {
                return Task.FromResult(PasswordResetResult.PasswordRefused(codes));
            }

            Resets.Add((userId, newPassword));
            return Task.FromResult(PasswordResetResult.Reset);
        }
    }

    private sealed class CapturingEmailSender : IEmailSender
    {
        public List<EmailMessage> Messages { get; } = [];

        public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            Messages.Add(message);
            return Task.CompletedTask;
        }
    }

    private sealed class RecordingAuditContext : IAuditContextProvider
    {
        public (string UserId, string Display)? Actor { get; private set; }

        public int? Institution { get; private set; }

        public string? UserId => Actor?.UserId;
        public string? UserDisplay => Actor?.Display;
        public string? IpAddress => "10.0.0.0/24";
        public string? UserAgent => null;
        public int? InstitutionId => Institution;

        public void DeclareInstitution(int institutionId) => Institution = institutionId;

        public void DeclareActor(string userId, string display) => Actor = (userId, display);
    }
}
