using System.Buffers.Text;
using System.Text;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;

namespace Wombat.Application.Features.Accounts;

/// <summary>
/// The reset link's code, the link itself, and who may be sent one (T340, flow 02's option B).
/// </summary>
/// <remarks>
/// <para>
/// <b>The code</b> is the account's id and Identity's reset token, one URL-safe value: base64url of "‹id›\n‹token›". The
/// token alone names the account inside its protected payload, but <c>ResetPasswordAsync</c> wants the account first, so
/// the id travels with it. It is no secret beyond the token's: the link goes only to the account's own address.
/// </para>
/// <para>
/// <b>Who may be sent one</b> (<see cref="CanReset" />): an account that signs in with a Wombat password it has, and is
/// not deactivated (an administrator's lock, or an erasure). An account that signs in only through its institution has no
/// password here to reset; its institution resets that one. Every other address gets the same answer and no mail, so the
/// page never says which addresses have accounts (T287). An Administrator may reset by email too: neither T340 nor
/// DESIGN.md says otherwise, and the link proves the mailbox, as an invitation does.
/// </para>
/// </remarks>
public static class PasswordResetLink
{
    /// <summary>
    /// How long a link works, from when its mail was sent: the reset token provider's lifespan (Infrastructure's
    /// <c>PasswordResetTokenProvider</c>), which the mail states. Identity's default is a day; an hour is long enough for a
    /// mail to arrive and short enough that a link left in a mailbox stops working the same morning.
    /// </summary>
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(60);

    /// <summary>The longest code a link carries: an id and a token are a few hundred characters; anything longer is no code.</summary>
    public const int LongestCode = 1024;

    private const char Separator = '\n';

    /// <summary>Whether <paramref name="account" /> may be sent a reset link: a Wombat password it has, and not deactivated.</summary>
    public static bool CanReset(PasswordResetAccount? account)
        => account is { AllowsLocalPassword: true, HasPassword: true, IsDeactivated: false };

    /// <summary>The code for <paramref name="userId" />'s <paramref name="token" />.</summary>
    public static string Code(string userId, string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        if (userId.Contains(Separator, StringComparison.Ordinal))
        {
            throw new ArgumentException("An account id has no line break.", nameof(userId));
        }

        return Base64Url.EncodeToString(Encoding.UTF8.GetBytes(userId + Separator + token));
    }

    /// <summary>The account id and token <paramref name="code" /> carries; null for anything that is not a code.</summary>
    public static (string UserId, string Token)? Read(string? code)
    {
        if (string.IsNullOrWhiteSpace(code) || code.Length > LongestCode)
        {
            return null;
        }

        try
        {
            var text = Encoding.UTF8.GetString(Base64Url.DecodeFromChars(code));
            var at = text.IndexOf(Separator, StringComparison.Ordinal);
            if (at <= 0 || at == text.Length - 1)
            {
                return null;
            }

            return (text[..at], text[(at + 1)..]);
        }
        catch (FormatException)
        {
            return null;
        }
    }

    /// <summary>The mail's link: the start path with the code, under the configured base URL.</summary>
    public static string Url(string? baseUrl, string code) => MailRoutes.Absolute(baseUrl, MailRoutes.PasswordReset(code));

    /// <summary>
    /// <paramref name="email" /> with its local part hidden beyond its first character: "r•••@kgk.wombat.local". Enough for
    /// a person to see whose account a reset link is for, not enough to read an address off the page (T340 review).
    /// </summary>
    public static string Mask(string email)
    {
        ArgumentNullException.ThrowIfNull(email);
        var at = email.LastIndexOf('@');
        if (at <= 0)
        {
            return "•••";
        }

        return email[0] + "•••" + email[at..];
    }

    /// <summary>The lifetime in whole minutes, as the mail and the page say it.</summary>
    public static int Minutes(TimeSpan lifetime) => Math.Max(1, (int)Math.Ceiling(lifetime.TotalMinutes));
}
