using FluentAssertions;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Users.Commands.SetUserLockout;
using Wombat.Application.Tests.Features.Users;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Identity;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Email;

/// <summary>
/// T411: a locked account is told why by email, since the sign-in page refuses it in a wrong password's words (T287,
/// T339). The wrong passwords' lock is mailed by the request that trips it (the hosting tests hold the four trip sites);
/// an administrator's lock by <see cref="SetUserLockoutCommand" />, once, to the address read before the lock.
/// </summary>
public sealed class AccountLockedEmailTests
{
    private const string Base = "https://wombat.test";
    private const int InstitutionA = 1;

    // 2026-11-12 03:05 UTC: 05:05 SAST.
    private static readonly DateTimeOffset Now = new(2026, 11, 12, 3, 5, 0, TimeSpan.Zero);

    [Fact]
    public void TheWrongPasswordsMail_SaysWhenWhyAndForHowLong_AndOffersTheReset()
    {
        var mail = AccountLockedEmail.AfterWrongPasswords(
            "duplessis@kgk.wombat.local", Now.UtcDateTime, 5, TimeSpan.FromMinutes(15), Base + MailRoutes.ForgotPassword);

        mail.To.Should().Be("duplessis@kgk.wombat.local");
        mail.Subject.Should().Be("Your Wombat account is locked for a few minutes");
        mail.TextBody.Should()
            .Contain("The Wombat account for duplessis@kgk.wombat.local was locked on 2026-11-12 at 05:05 SAST, after 5 wrong passwords in a row. Signing in works again after 15 minutes.")
            .And.Contain("If it was not you, someone has tried to guess your password: choose a new one now.")
            .And.Contain(Base + "/account/forgot-password");
        mail.Tags.Should().Equal("account", "locked");
        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
        MailAssert.LinksAbsolute(mail, Base);
    }

    [Fact]
    public void TheAdministratorsMail_SaysTheAccountIsLocked_WithNoReasonAndNoAction()
    {
        var mail = AccountLockedEmail.ByAdministrator("botha@kgk.wombat.local", new DateOnly(2026, 11, 12));

        mail.Subject.Should().Be("Your Wombat account is locked");
        mail.TextBody.Should()
            .Contain("An administrator locked the Wombat account for botha@kgk.wombat.local on 2026-11-12. You cannot sign in until an administrator unlocks it")
            .And.Contain("If you think this is a mistake, ask your Wombat administrator.");
        mail.HtmlBody.Should().NotContain("<a ", "nothing to press: the account cannot sign in");
        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
    }

    [Fact]
    public async Task AnAdministratorsLock_MailsTheAccountOnce_AtTheAddressItHad()
    {
        var users = new RecordingUserAdministrationService();
        users.Add(new UserIdentityDetails("u-1", "botha@kgk.wombat.local", "Johan", "Botha", InstitutionA, [], [], [WombatRoles.Assessor]));
        var notices = new TestNotices(users);
        var handler = new SetUserLockoutCommandHandler(users, new AccountLockNotices(notices.Notices, new FixedClock(Now)));

        await handler.Handle(new SetUserLockoutCommand("u-1", true, TestPrincipals.Administrator()), CancellationToken.None);

        users.LockoutCalls.Should().Equal(("u-1", true));
        var mail = notices.Sender.Sent.Should().ContainSingle().Subject;
        mail.To.Should().Be("botha@kgk.wombat.local");
        mail.Subject.Should().Be(AccountLockedEmail.AdministratorSubject);
    }

    [Fact]
    public async Task ALockOfAnAccountLockedAlready_OrAnUnlock_MailsNobody()
    {
        var users = new RecordingUserAdministrationService();
        users.Add(new UserIdentityDetails("u-1", "botha@kgk.wombat.local", "Johan", "Botha", InstitutionA, [], [], [WombatRoles.Assessor],
            IsLockedOut: true, IsDeactivated: true));
        var notices = new TestNotices(users);
        var handler = new SetUserLockoutCommandHandler(users, new AccountLockNotices(notices.Notices, new FixedClock(Now)));

        await handler.Handle(new SetUserLockoutCommand("u-1", true, TestPrincipals.Administrator()), CancellationToken.None);
        await handler.Handle(new SetUserLockoutCommand("u-1", false, TestPrincipals.Administrator()), CancellationToken.None);

        users.LockoutCalls.Should().HaveCount(2);
        notices.Sender.Sent.Should().BeEmpty("a second press sends nothing, and an unlock is not a lock");
    }

    [Fact]
    public async Task AFailedSend_DoesNotFailTheLock()
    {
        var users = new RecordingUserAdministrationService();
        users.Add(new UserIdentityDetails("u-1", "botha@kgk.wombat.local", "Johan", "Botha", InstitutionA, [], [], [WombatRoles.Assessor]));
        var notices = new TestNotices(users, failSendWith: new InvalidOperationException("SMTP down"));
        var handler = new SetUserLockoutCommandHandler(users, new AccountLockNotices(notices.Notices, new FixedClock(Now)));

        await handler.Handle(new SetUserLockoutCommand("u-1", true, TestPrincipals.Administrator()), CancellationToken.None);

        users.LockoutCalls.Should().Equal(("u-1", true));
        notices.Logger.Entries.Should().Contain(entry => entry.Message.Contains("account locked", StringComparison.Ordinal));
    }

    [Fact]
    public async Task TheWrongPasswordsLock_IsMailedToTheAccountsStoredAddress_WithIdentitysNumbers()
    {
        var users = new RecordingUserAdministrationService();
        users.Add(new UserIdentityDetails("u-1", "Botha@KGK.wombat.local", "Johan", "Botha", InstitutionA, [], [], [WombatRoles.Assessor]));
        var notices = new TestNotices(users);

        (await new AccountLockNotices(notices.Notices, new FixedClock(Now))
            .LockedAfterWrongPasswordsAsync("u-1", 5, TimeSpan.FromMinutes(15))).Should().BeTrue();

        var mail = notices.Sender.Sent.Should().ContainSingle().Subject;
        mail.To.Should().Be("Botha@KGK.wombat.local");
        mail.TextBody.Should().Contain("after 5 wrong passwords in a row").And.Contain(Base + "/account/forgot-password");
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
