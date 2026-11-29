namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// Tells a registrar that their programme was marked complete (T080), and where their record is now (T379, flow 13, Q12,
/// T311 item 4). Until T379 it said "Your committee has ratified your final entrustment decisions", which Wombat does not
/// require before a completion (Q13: the last ratified decision gates nothing), and named no page. In the flow 19 shell
/// since T403 (R3-S01), and sent through <c>AccountNotices</c> (Q13).
/// </summary>
public static class GraduationEmail
{
    public const string Heading = "Your programme is complete";

    /// <summary>
    /// What the graduate keeps (T379): the record, read-only, and what they can still do with it. Words, not a promise of a
    /// certificate: My authorisations has one only for a STAR that was issued.
    /// </summary>
    public const string RecordKept =
        "Your record of the programme stays in Wombat, read-only. Sign in to read it on My progress, to export your " +
        "portfolio, and to download the certificate of any STAR issued to you.";

    /// <summary>The link's words, the page's title (Q23).</summary>
    public const string OpenMyProgress = "Open My progress";

    /// <param name="progressUrl">My progress under the configured base URL.</param>
    public static EmailMessage Build(string toEmail, string traineeName, string programmeName, DateOnly completedOn, string progressUrl)
    {
        var subject = $"Congratulations on completing {programmeName}";

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            subject,
            "Your record stays in Wombat, read-only.",
            Heading,
            EmailWords.Greeting("Dear", traineeName),
            [
                EmailParagraph.Of($"Congratulations on completing your training programme, {programmeName}, as of {EmailWords.Day(completedOn)}."),
                EmailParagraph.Of(RecordKept)
            ],
            new EmailAction(OpenMyProgress, progressUrl, OneTime: false),
            [EmailParagraph.Of("We wish you every success in the next stage of your career.")],
            new EmailFooter(EmailParagraph.Of("You got this email because your programme in Wombat was marked complete."), null, null)));

        return new EmailMessage(
            To: toEmail,
            Subject: subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["graduation"]);
    }
}
