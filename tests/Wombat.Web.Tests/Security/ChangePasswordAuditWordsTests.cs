using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Wombat.Infrastructure.Identity;
using Wombat.Web.Security;

namespace Wombat.Web.Tests.Security;

/// <summary>
/// T402: a refused password change's audit row stores the words the page shows, never the codes it was sent: until T402 it
/// read "The password was not changed (PasswordMismatch)."
/// </summary>
public sealed class ChangePasswordAuditWordsTests
{
    private static readonly PasswordOptions Rules = new()
    {
        RequiredLength = 12, RequiredUniqueChars = 4, RequireDigit = true, RequireLowercase = true, RequireUppercase = true,
        RequireNonAlphanumeric = true
    };

    private static readonly IdentityErrorDescriber Describer = new WombatIdentityErrorDescriber();

    [Theory]
    [InlineData("PasswordMismatch", "Your password was not changed. Incorrect password.")]
    [InlineData("ConfirmationMismatch", "Your password was not changed. The password confirmation does not match.")]
    [InlineData("TooManyAttempts", "Too many attempts from this network. Wait a few minutes and try again.")]
    [InlineData("Failed", "The password could not be changed. Try again.")]
    [InlineData("ConcurrencyFailure", "The password could not be changed. Try again.")]
    [InlineData("SessionEnded", "Your session has ended. Sign in again.")]
    public void ARefusal_IsStoredInThePagesWords(string code, string words)
        => ChangePasswordAudit.Words([code], Describer, Rules).Should().Be(words).And.NotContain(code);

    [Fact]
    public void BrokenRules_AreStoredAsThePageListsThem_InTheOneOrder()
        => ChangePasswordAudit.Words(["PasswordRequiresUpper", "PasswordTooShort", "PasswordRequiresDigit"], Describer, Rules)
            .Should().Be("Your password was not changed. The new password needs: At least 12 characters. A digit (0 to 9). An upper-case letter.");

    [Fact]
    public void ALockedAccount_IsStoredWithItsWait()
        => ChangePasswordAudit.Words(["AccountLocked"], Describer, Rules, TimeSpan.FromMinutes(7))
            .Should().Contain("7 minutes");
}
