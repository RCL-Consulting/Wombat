using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Accounts;

namespace Wombat.Infrastructure.Identity;

/// <summary>
/// The account half of the self-service reset (T340), on Identity: the account an address names, and the reset token
/// issued by <see cref="PasswordResetTokenProvider" />, checked and spent.
/// </summary>
internal sealed class PasswordResetAccounts : IPasswordResetAccounts
{
    private readonly UserManager<WombatIdentityUser> _userManager;
    private readonly IOptions<PasswordResetTokenProviderOptions> _tokenOptions;
    private readonly ILogger<PasswordResetAccounts> _logger;

    public PasswordResetAccounts(
        UserManager<WombatIdentityUser> userManager,
        IOptions<PasswordResetTokenProviderOptions> tokenOptions,
        ILogger<PasswordResetAccounts> logger)
    {
        _userManager = userManager;
        _tokenOptions = tokenOptions;
        _logger = logger;
    }

    public TimeSpan LinkLifetime => _tokenOptions.Value.TokenLifespan;

    public async Task<PasswordResetAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(email);
        var user = await _userManager.FindByEmailAsync(email.Trim());
        return user is null ? null : await AccountOfAsync(user);
    }

    public async Task<string> IssueTokenAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("The user could not be found.");
        return await _userManager.GeneratePasswordResetTokenAsync(user);
    }

    public async Task<PasswordResetAccount?> FindByLinkAsync(string userId, string token, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null
            || !await _userManager.VerifyUserTokenAsync(
                user, _userManager.Options.Tokens.PasswordResetTokenProvider, UserManager<WombatIdentityUser>.ResetPasswordTokenPurpose, token))
        {
            return null;
        }

        return await AccountOfAsync(user);
    }

    public async Task<PasswordResetResult> ResetAsync(
        string userId,
        string token,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return PasswordResetResult.LinkRefused;
        }

        // The account may still be reset, read after the token is found good and just before the write (T340 review): a
        // deactivation, or a move to institutional sign-in, made within the link's hour refuses it even where that change
        // left the security stamp as it was. Identity's reset below checks the token again.
        if (!await _userManager.VerifyUserTokenAsync(
                user, _userManager.Options.Tokens.PasswordResetTokenProvider, UserManager<WombatIdentityUser>.ResetPasswordTokenPurpose, token)
            || !PasswordResetLink.CanReset(await AccountOfAsync(user)))
        {
            return PasswordResetResult.LinkRefused;
        }

        // Checks the token, the password's rules and the account's concurrency stamp, then sets the hash and a new security
        // stamp in one write: a second post of the same link, or one racing it, finds the stamp changed and is refused.
        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
        if (!result.Succeeded)
        {
            var codes = result.Errors.Select(error => error.Code).Where(code => !string.IsNullOrEmpty(code)).Distinct().ToList();
            return codes.Any(IsLinkRefusal) || codes.Count == 0
                ? PasswordResetResult.LinkRefused
                : PasswordResetResult.PasswordRefused(codes);
        }

        // The link proves the mailbox, as the password would have: a failed-password lockout ends with the reset, so a
        // stranger's five guesses do not keep the owner out for its last minutes. A deactivation is never lifted here; such
        // an account is refused before this.
        try
        {
            if (!UserDeactivation.IsDeactivated(user.LockoutEnd) && user.LockoutEnd is not null)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
            }

            if (user.AccessFailedCount > 0)
            {
                await _userManager.ResetAccessFailedCountAsync(user);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // The password is reset by now, so the answer must say so; the lockout lifts by itself.
            _logger.LogError(exception, "A password was reset by link, but its failed-password lockout could not be cleared.");
        }

        return PasswordResetResult.Reset;
    }

    /// <summary>
    /// Identity's refusals that are the link's, not the password's: a token it does not accept, and a change to the
    /// account since it was read (a second post of the same link racing this one).
    /// </summary>
    private static bool IsLinkRefusal(string code)
        => code is nameof(IdentityErrorDescriber.InvalidToken) or nameof(IdentityErrorDescriber.ConcurrencyFailure);

    private async Task<PasswordResetAccount> AccountOfAsync(WombatIdentityUser user)
        => new(
            user.Id,
            user.Email ?? string.Empty,
            user.FirstName,
            user.LastName,
            user.InstitutionId,
            user.AllowLocalPassword,
            await _userManager.HasPasswordAsync(user),
            UserDeactivation.IsDeactivated(user.LockoutEnd));
}
