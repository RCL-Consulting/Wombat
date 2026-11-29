using System.Globalization;
using Wombat.Domain.MultiSourceFeedback;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// The reminder a respondent who has not answered is sent two days before their last day to respond: who asked, whom the
/// feedback is about, on which questionnaire, the last day, and a new link. (T132, T206; T403, flow 19, R3-M04)
/// </summary>
/// <remarks>
/// <para>
/// Worded as the invitation is (<see cref="MsfInvitationEmail" />, T202), from the same content and the same shared
/// parts, so the two cannot drift: the creator who asks (K15), the trainee's name, the questionnaire, the window, and one
/// deadline, <see cref="MsfInvitation.LastDayToRespond" />, which is also the date the page the link opens gives.
/// </para>
/// <para>
/// The link is freshly issued (T132: the original token cannot be recovered from its hash). The one the earlier email
/// carried keeps working until the last day to respond (T214) when the invitation keeps it as its previous link
/// (<see cref="MsfInvitation.ReplaceLink" />), and only then does the reminder say so (K15 c): a link whose mail was
/// dropped is not kept, and a reminder that promised it would be untrue.
/// </para>
/// </remarks>
public static class MsfExpiryReminderEmail
{
    public static EmailMessage Build(MsfInvitationEmailContent content)
    {
        ArgumentNullException.ThrowIfNull(content);

        var trainee = content.TraineeName;
        var lastDay = MsfInvitationEmail.LastDay(content);
        var requester = content.Requester ?? MsfRequester.Unnamed;

        // The subject names neither kind: a learner was never asked for multi-source feedback, and the subject is all a
        // mailbox shows (T164 review). The questionnaire's name, and the body, say which it is.
        var subject = $"Reminder: feedback on {trainee} ({content.TemplateName}) is due by {lastDay}";

        var afterAction = new List<EmailBlock>();
        if (content.EarlierLinkWorks)
        {
            afterAction.Add(EmailParagraph.Of(
                $"Use this link. If you have already started with the link in an earlier email, that one also works until {lastDay}. " +
                "Both links are yours alone, and between them take one response."));
        }

        afterAction.Add(EmailParagraph.Of(MsfInvitationEmail.Anonymity(trainee, content.Kind)));

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            subject,
            $"Your response has not been received. The last day is {lastDay}.",
            $"Your feedback on {trainee} is due",
            null,
            [
                EmailParagraph.Of(
                    $"{requester.Who} asked for your feedback on {trainee}, and your response has not been received yet. " +
                    $"The last day to respond is {lastDay}."),
                MsfInvitationEmail.Facts(content)
            ],
            new EmailAction("Give feedback", content.ResponseUrl, OneTime: true),
            afterAction,
            MsfInvitationEmail.Footer(requester, trainee)));

        return new EmailMessage(
            To: content.RespondentEmail,
            Subject: subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["nudge", "msf-expiry", $"campaign:{content.CampaignId.ToString(CultureInfo.InvariantCulture)}"],
            DeliveryKey: content.DeliveryKey);
    }
}
