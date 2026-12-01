using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Wombat.Application.Features.Accounts;

namespace Wombat.Infrastructure.Identity;

/// <summary>
/// The provider of Identity's password reset tokens (T340): Identity's own Data Protection token, under a name of its own
/// so its lifespan is the reset link's (<see cref="PasswordResetLink.Lifetime" />, an hour) and not the day every other
/// token Identity's default provider issues keeps.
/// </summary>
/// <remarks>
/// A token names the account, its security stamp and when it was made. It is checked against the stamp, so the reset that
/// changes the stamp spends it, and any other change of stamp (a change of password, a lock, a change of roles) ends it too.
/// The administrator's reset (<c>UserAdministrationService.ResetPasswordAsync</c>) issues and spends one in the same call.
/// </remarks>
public sealed class PasswordResetTokenProvider : DataProtectorTokenProvider<WombatIdentityUser>
{
    /// <summary>The provider's name, which <c>IdentityOptions.Tokens.PasswordResetTokenProvider</c> is set to.</summary>
    public const string ProviderName = "WombatPasswordReset";

    public PasswordResetTokenProvider(
        IDataProtectionProvider dataProtectionProvider,
        IOptions<PasswordResetTokenProviderOptions> options,
        ILogger<DataProtectorTokenProvider<WombatIdentityUser>> logger)
        : base(dataProtectionProvider, options, logger)
    {
    }
}

/// <summary>The reset token provider's options: its own name and the reset link's lifespan (T340).</summary>
public sealed class PasswordResetTokenProviderOptions : DataProtectionTokenProviderOptions
{
    public PasswordResetTokenProviderOptions()
    {
        Name = PasswordResetTokenProvider.ProviderName;
        TokenLifespan = PasswordResetLink.Lifetime;
    }
}
