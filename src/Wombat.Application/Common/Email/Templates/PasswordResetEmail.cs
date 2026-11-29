using System.Globalization;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// The password reset link (T403, flow 19, R3-P01, Q9): in the shell, and still sent by nothing. T340 builds its sender,
/// its page and the token's lifespan, which must be the <paramref name="expiryMinutes" /> the mail promises (K23):
/// Identity's default is a day.
/// </summary>
public static class PasswordResetEmail
{
    public const string Subject = "Reset your Wombat password";
    public const string Heading = "Choose a new password";

    /// <param name="resetUrl">T340's reset page with the token; a one-time link, its recipient's alone.</param>
    /// <param name="expiryMinutes">How long the link works, as T340's token lifespan sets it.</param>
    public static EmailMessage Build(string toEmail, string resetUrl, int expiryMinutes = 60)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toEmail);
        var minutes = expiryMinutes.ToString(CultureInfo.InvariantCulture);

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            Subject,
            $"The link works for {minutes} minutes, once.",
            Heading,
            null,
            [
                EmailParagraph.Of(
                    "Someone asked to reset the password of the Wombat account for ",
                    new EmailAddress(toEmail),
                    $". If it was you, choose a new one with the link below. It works once, for {minutes} minutes."),
                EmailParagraph.Of("If you did not ask, ignore this email: your password stays as it is.")
            ],
            new EmailAction(Heading, resetUrl, OneTime: true),
            [],
            new EmailFooter(EmailParagraph.Of("You got this email because a password reset was asked for this address."), null, null)));

        return new EmailMessage(
            To: toEmail,
            Subject: Subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["password-reset"]);
    }
}
