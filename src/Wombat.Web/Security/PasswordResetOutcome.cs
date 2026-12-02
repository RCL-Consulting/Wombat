using Microsoft.AspNetCore.Identity;

namespace Wombat.Web.Security;

/// <summary>
/// The self-service password reset's paths, codes and words (T340, flow 02's option B, `Forgot-B`): the forgotten-password
/// page that asks for a link, the start path the mail's link opens, the page that chooses the new password, and the
/// endpoints their forms post to.
/// </summary>
/// <remarks>
/// <para>
/// <b>Asking</b> (<see cref="ForgotPagePath" />): the form posts the address to <see cref="ForgotSubmitPath" />, which
/// answers every address alike, an account's or not, deactivated or not, institutional or not: <see cref="Sent" /> in the
/// one-time cookie (<see cref="AccountOutcomes" />), with the address typed, and a redirect to the page, which says
/// "Check your email" once. Every such answer takes at least <see cref="AnswerFloor" />, so a stopwatch cannot tell them
/// apart either. Only the throttle's refusal (<see cref="TooManyRequests" />) and a blank field differ, and neither
/// depends on any account.
/// </para>
/// <para>
/// <b>The link</b> opens <see cref="StartPath" />, which keeps the code in the reset cookie (<see cref="PasswordResetCookie" />)
/// and answers 303 to <see cref="PagePath" /> with no query, as the register link does (T373, S2; T315): the code leaves
/// the address bar by a redirect. A link that no longer works is not kept, and the page says so.
/// </para>
/// <para>
/// <b>Choosing</b>: the page's form posts to <see cref="SubmitPath" />, which reads the code from the cookie. A refusal it
/// can put right comes back as codes in the one-time cookie, the code kept; a link that stopped working deletes the
/// cookie, and the page says the link has expired or been used; a reset deletes it, signs this browser out, and sends it
/// to the sign-in page with <see cref="SignInOutcome.PasswordReset" />.
/// </para>
/// </remarks>
public static class PasswordResetOutcome
{
    /// <summary>The forgotten-password page, where a link is asked for.</summary>
    public const string ForgotPagePath = "/account/forgot-password";

    /// <summary>Where the forgotten-password page's form posts.</summary>
    public const string ForgotSubmitPath = "/account/forgot-password/submit";

    /// <summary>The page that chooses the new password.</summary>
    public const string PagePath = "/account/reset-password";

    /// <summary>What the mail's link opens (<c>MailRoutes.PasswordResetStart</c>, held equal by a test).</summary>
    public const string StartPath = "/account/reset-password/start";

    /// <summary>Where the reset page's form posts.</summary>
    public const string SubmitPath = "/account/reset-password/submit";

    /// <summary>The endpoints' log category: a fault is logged, and the page says the reset could not be completed.</summary>
    public const string LogCategory = "Wombat.Web.Account.PasswordReset";

    /// <summary>
    /// The least time the forgotten-password page's answer takes, whatever the address: longer than looking an account up,
    /// issuing a token and queueing a mail take, so the answer for an account and for none arrive alike.
    /// </summary>
    public static readonly TimeSpan AnswerFloor = TimeSpan.FromMilliseconds(500);

    /// <summary>The request was taken: "Check your email", for every address.</summary>
    public const string Sent = "Sent";

    /// <summary>The address was left blank.</summary>
    public const string EmailMissing = "EmailMissing";

    /// <summary>The client has asked for too many links (<see cref="PasswordResetThrottle" />).</summary>
    public const string TooManyRequests = "TooManyRequests";

    /// <summary>A password field was left blank.</summary>
    public const string FieldsMissing = "FieldsMissing";

    /// <summary>The new password and its confirmation differ.</summary>
    public const string ConfirmationMismatch = "ConfirmationMismatch";

    /// <summary>
    /// The form was drawn for another link than the one the cookie holds now: this browser opened a second link since. Nothing
    /// is reset.
    /// </summary>
    public const string OtherLink = "OtherLink";

    /// <summary>A fault, or a code the page does not know.</summary>
    public const string Failed = "Failed";

    /// <summary>What the form says it does.</summary>
    public const string ForgotIntro =
        "Enter the email you sign in with. If it has a Wombat password, we will email it a link to choose a new one.";

    /// <summary>
    /// What "Check your email" says, the same for every address, before the address typed: whether one has an account is
    /// never said (T287).
    /// </summary>
    public const string SentLead = "If an account with a Wombat password uses ";

    /// <summary>What it says after the address, with the link's lifetime in whole minutes.</summary>
    public static string SentTail(int minutes)
        => $", it will receive a link in the next few minutes. The link works once, for {minutes} minutes.";

    /// <summary>The whole sentence, as a screen reader and a test read it.</summary>
    public static string SentMessage(string address, int minutes) => SentLead + address + SentTail(minutes);

    /// <summary>The next step when no mail comes.</summary>
    /// <remarks>
    /// Shown in the answer itself, not as a muted note: anyone may ask for links to any address, and past
    /// <see cref="PasswordResetThrottle.AddressTotalLimit" /> in an hour, from any networks together, no mail goes, while the
    /// page still says the same. So a stranger asking from enough networks can still hold back a person's links for an
    /// hour, and this line is the way round it (T340 review, T414; DESIGN.md).
    /// </remarks>
    public const string NoEmailNextStep =
        "No email within a few minutes? Check the address, or ask your Wombat administrator to set a new password for you.";

    /// <summary>What the forgotten-password page says for <see cref="EmailMissing" />.</summary>
    public const string EmailMissingMessage = "Enter your email.";

    /// <summary>What the forgotten-password page says for <see cref="TooManyRequests" />.</summary>
    public const string TooManyRequestsMessage =
        "Too many reset links have been asked for from this network. Wait a few minutes and try again.";

    /// <summary>What the forgotten-password page says for any other code.</summary>
    public const string ForgotGeneralRefusal = "The reset link could not be sent. Try again.";

    /// <summary>What that card says.</summary>
    public const string ExpiredMessage = "This link has expired or has already been used.";

    /// <summary>Its next step.</summary>
    public const string ExpiredNextStep = "Ask for a new link, and use it within the time its email gives.";

    /// <summary>What a refusal the person can put right begins with.</summary>
    public const string NotReset = "Your password was not reset.";

    /// <summary>What the page says for <see cref="ConfirmationMismatch" />, in the refusal and under Confirm new password.</summary>
    public const string ConfirmationMismatchMessage = "The password confirmation does not match.";

    /// <summary>What the page says for <see cref="FieldsMissing" />.</summary>
    public const string FieldsMissingMessage = "Enter a new password, and the new password again to confirm it.";

    /// <summary>What the page says for <see cref="OtherLink" />.</summary>
    public const string OtherLinkMessage =
        "Another reset link was opened in this browser after this page was shown, so nothing was reset. Choose the password again for the link opened last.";

    /// <summary>What the page says for <see cref="Failed" /> and any code it does not know.</summary>
    public const string ResetGeneralRefusal = "The password could not be reset. Try again.";

    /// <summary>The words for the forgotten-password page's refusal <paramref name="code" />; null for none, or for <see cref="Sent" />.</summary>
    public static string? DescribeForgot(string? code) => code switch
    {
        null or "" or Sent => null,
        EmailMissing => EmailMissingMessage,
        TooManyRequests => TooManyRequestsMessage,
        _ => ForgotGeneralRefusal
    };

    /// <summary>
    /// What the reset page shows for the codes it was sent back with: <see cref="NotReset" /> first when the person can
    /// put the refusal right here, each other reason once, and the rules broken, in the one order.
    /// </summary>
    public static PasswordRefusal Refusal(IEnumerable<string>? codes, PasswordOptions rules)
    {
        ArgumentNullException.ThrowIfNull(rules);

        var sent = (codes ?? []).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
        if (sent.Count == 0)
        {
            return PasswordRefusal.None;
        }

        var sentences = new List<string>();
        var puttable = false;
        foreach (var code in sent.Where(code => !PasswordRuleMessages.IsRule(code)))
        {
            var sentence = code switch
            {
                FieldsMissing => FieldsMissingMessage,
                ConfirmationMismatch => ConfirmationMismatchMessage,
                OtherLink => OtherLinkMessage,
                _ => ResetGeneralRefusal
            };

            puttable |= code is FieldsMissing or ConfirmationMismatch;
            if (!sentences.Contains(sentence, StringComparer.Ordinal))
            {
                sentences.Add(sentence);
            }
        }

        var broken = PasswordRuleMessages.Broken(sent, rules);
        return new PasswordRefusal(puttable || broken.Count > 0 ? NotReset : null, sentences, broken);
    }
}
