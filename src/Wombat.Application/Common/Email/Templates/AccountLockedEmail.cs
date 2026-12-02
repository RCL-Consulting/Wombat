using System.Globalization;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// Tells a person that their account is locked, and why (T411), in the flow 19 shell: the sign-in page cannot. Since T287
/// and T339 a locked account is refused at sign-in in a wrong password's words ("Invalid email or password."), so the page
/// says nothing about which accounts exist or are locked; T287's recommendation was that the lock be explained by email to
/// the account's own address instead, which until T411 nothing sent.
/// </summary>
/// <remarks>
/// <para>
/// Two locks, two mails. <see cref="AfterWrongPasswords" />: the attempt that trips Identity's lockout (five wrong
/// passwords in a row, at sign-in, change password, the Remove dialog or the link page), sent once per lock by the request
/// that tripped it. <see cref="ByAdministrator" />: an administrator's lock on the user's page, sent once, when an account
/// that was not locked is locked; never for an erasure, which has its own confirmation.
/// </para>
/// <para>
/// Neither carries free text (<c>AccountNotices</c>' rule): no reason, no administrator's name, no address the attempts
/// came from. The words were written without a flow 19 board, and are the operator's to review.
/// </para>
/// </remarks>
public static class AccountLockedEmail
{
    public const string WrongPasswordsSubject = "Your Wombat account is locked for a few minutes";

    public const string WrongPasswordsHeading = "Your account is locked for a few minutes";

    public const string AdministratorSubject = "Your Wombat account is locked";

    public const string AdministratorHeading = "Your account is locked";

    /// <summary>The wrong-passwords mail's action, to the forgotten-password page.</summary>
    public const string ResetAction = "Reset your password";

    /// <param name="toEmail">The account's own address, as stored.</param>
    /// <param name="lockedAtUtc">When the lock tripped.</param>
    /// <param name="attempts">How many wrong passwords in a row trip it (Identity's <c>MaxFailedAccessAttempts</c>).</param>
    /// <param name="lockedFor">How long it lasts (Identity's <c>DefaultLockoutTimeSpan</c>).</param>
    /// <param name="forgotPasswordUrl">The forgotten-password page under the configured base URL.</param>
    public static EmailMessage AfterWrongPasswords(
        string toEmail,
        DateTime lockedAtUtc,
        int attempts,
        TimeSpan lockedFor,
        string forgotPasswordUrl)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toEmail);
        ArgumentException.ThrowIfNullOrWhiteSpace(forgotPasswordUrl);
        var minutes = EmailWords.Count((int)Math.Ceiling(lockedFor.TotalMinutes), "minute", "minutes");
        var tries = attempts.ToString(CultureInfo.InvariantCulture);

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            WrongPasswordsSubject,
            $"Signing in works again after {minutes}.",
            WrongPasswordsHeading,
            null,
            [
                EmailParagraph.Of(
                    "The Wombat account for ",
                    new EmailAddress(toEmail),
                    $" was locked on {EmailWords.DayAtTime(lockedAtUtc)}, after {tries} wrong passwords in a row. " +
                    $"Signing in works again after {minutes}."),
                EmailParagraph.Of(
                    "If it was you, wait, or choose a new password with a reset link. If it was not you, someone has tried " +
                    "to guess your password: choose a new one now.")
            ],
            new EmailAction(ResetAction, forgotPasswordUrl, OneTime: false),
            [],
            new EmailFooter(
                EmailParagraph.Of("You got this email because your Wombat account was locked after wrong passwords."),
                EmailParagraph.Of("Questions: ask your Wombat administrator."),
                null)));

        return new EmailMessage(
            To: toEmail,
            Subject: WrongPasswordsSubject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["account", "locked"]);
    }

    /// <param name="toEmail">The account's own address, read before the lock.</param>
    /// <param name="lockedOn">The day of the lock, on the South African calendar.</param>
    public static EmailMessage ByAdministrator(string toEmail, DateOnly lockedOn)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toEmail);

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            AdministratorSubject,
            "You cannot sign in until an administrator unlocks it.",
            AdministratorHeading,
            null,
            [
                EmailParagraph.Of(
                    "An administrator locked the Wombat account for ",
                    new EmailAddress(toEmail),
                    $" on {EmailWords.Day(lockedOn)}. You cannot sign in until an administrator unlocks it, and every " +
                    "session you had open has ended."),
                EmailParagraph.Of("Your records are kept as they are. If you think this is a mistake, ask your Wombat administrator.")
            ],
            null,
            [],
            new EmailFooter(
                EmailParagraph.Of("You got this email because an administrator locked your Wombat account."),
                EmailParagraph.Of("Questions: ask your Wombat administrator."),
                null)));

        return new EmailMessage(
            To: toEmail,
            Subject: AdministratorSubject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["account", "locked"]);
    }
}
