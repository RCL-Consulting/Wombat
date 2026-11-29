using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Domain.MultiSourceFeedback;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// Tells a trainee that an MSF report about her was released: which questionnaire, when and by whom, and the report's own
/// page. (T369, round 1 Q8, F4; T403, flow 19, R3-M05, T13)
/// </summary>
/// <remarks>
/// It carries none of the feedback: no rating, no comment, no group, no count, and not the releasing clinician's narrative
/// or level. Mail is outside Wombat's access control (<see cref="AccountNotices" />), and the report is read on MSF reports,
/// beside the anonymity rules that govern it. Sent only while she is a current trainee: once her programme has ended she can
/// no longer open MSF reports, so there is nothing to send her to (F4).
/// </remarks>
public static class MsfReportReleasedEmail
{
    public const string Heading = "Your MSF report is released";

    /// <param name="releasedBy">
    /// The releaser's name; null when the account has no name on record, and the sentence then ends at the day (Spec § 18).
    /// </param>
    /// <param name="reportUrl">The released report, <c>/msf/my-reports/{campaignId}</c>, under the configured base URL (T13).</param>
    public static EmailMessage Build(
        string toEmail,
        string templateName,
        MsfTemplateKind kind,
        DateOnly releasedOn,
        string? releasedBy,
        string reportUrl)
    {
        var what = MsfEvidenceKinds.Describe(kind).ToLowerInvariant();
        var subject = $"Your MSF report is released: {templateName}";
        var by = string.IsNullOrWhiteSpace(releasedBy) ? string.Empty : $" by {releasedBy.Trim()}";
        const string readIt = "Read it on MSF reports. This email holds none of the feedback.";

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            subject,
            readIt,
            Heading,
            null,
            [
                EmailParagraph.Of($"Your {what} report, {templateName}, was released to you on {EmailWords.Day(releasedOn)}{by}."),
                EmailParagraph.Of(readIt)
            ],
            new EmailAction("Read your MSF report", reportUrl, OneTime: false),
            [],
            new EmailFooter(
                EmailParagraph.Of("You got this email because a feedback report about you was released in Wombat."),
                null,
                null)));

        return new EmailMessage(
            To: toEmail,
            Subject: subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["msf", "released"]);
    }
}
