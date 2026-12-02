using Wombat.Application.Common.Email.Templates;
using Wombat.Domain.Curricula;

namespace Wombat.Application.Common.Email;

/// <summary>
/// The lockout mails (T411, <see cref="AccountLockedEmail" />): the one way a lock is told to the person it locks out, since
/// the sign-in page refuses a locked account in a wrong password's words (T287, T339). Each is sent after the lock is
/// saved, through <see cref="AccountNotices" />, so a failed send is logged and never fails or delays the lock (the mail
/// is queued, <c>QueuedEmailSender</c>).
/// </summary>
public sealed class AccountLockNotices
{
    private const string Kind = "account locked";

    private readonly AccountNotices _notices;
    private readonly TimeProvider _clock;

    public AccountLockNotices(AccountNotices notices, TimeProvider clock)
    {
        _notices = notices;
        _clock = clock;
    }

    /// <summary>
    /// The request whose wrong password just tripped the lockout tells the account's own address: call it only when the
    /// account was not locked before the check (each trip site reads <c>IsLockedOutAsync</c> first), so one lock sends one
    /// mail, and an account an administrator locked, which Identity answers as locked before any check, is sent none.
    /// </summary>
    /// <param name="attempts">Identity's <c>Lockout.MaxFailedAccessAttempts</c>.</param>
    /// <param name="lockedFor">Identity's <c>Lockout.DefaultLockoutTimeSpan</c>.</param>
    public Task<bool> LockedAfterWrongPasswordsAsync(string userId, int attempts, TimeSpan lockedFor)
        => _notices.SendAsync(userId, Kind, account => Task.FromResult(AccountLockedEmail.AfterWrongPasswords(
            account.Email,
            _clock.GetUtcNow().UtcDateTime,
            attempts,
            lockedFor,
            _notices.LinkTo(MailRoutes.ForgotPassword))));

    /// <summary>
    /// An administrator has just locked an account that was not locked: told at <paramref name="address" />, read before the
    /// lock, since <see cref="AccountNotices.SendAsync" /> skips a deactivated account, which this one now is.
    /// </summary>
    public Task<bool> LockedByAdministratorAsync(string? address, string userId)
        => _notices.SendToAddressAsync(address, userId, Kind, to => AccountLockedEmail.ByAdministrator(
            to,
            ProgrammeCalendar.DateOf(_clock.GetUtcNow().UtcDateTime)));
}
