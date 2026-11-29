namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// A STAR has expired (<c>EntrustmentDecisionExpiryJob</c>, once, the run that marks it expired): R3-S05, T403 flow 19.
/// </summary>
public static class EntrustmentDecisionExpiredEmail
{
    /// <param name="levelLabel">The authorised level's label (<c>AuthorisedLevel.Label</c>); blank leaves the level out.</param>
    /// <param name="expiredOn">Its last day in force: its <c>ExpiresOn</c>.</param>
    /// <param name="baseUrl"><c>Wombat:BaseUrl</c>; the link is absolute on it (T17).</param>
    public static EmailMessage Build(
        string toEmail,
        string epaCode,
        string epaTitle,
        string? levelLabel,
        DateOnly expiredOn,
        string? baseUrl)
    {
        var day = EmailWords.Day(expiredOn);

        var document = new EmailDocument(
            $"Your {epaCode} STAR has expired",
            $"Its last day was {day}.",
            "A STAR has expired",
            null,
            [
                EmailParagraph.Of($"{StarWords.Of(epaCode, levelLabel)} has expired: its last day was {day}. It is no longer in force."),
                EmailParagraph.Of("My authorisations lists it under No longer in force."),
                StarWords.Facts(epaCode, epaTitle, levelLabel)
            ],
            new EmailAction("Open My authorisations", MailRoutes.Absolute(baseUrl, MailRoutes.MyAuthorisations), OneTime: false),
            [],
            new EmailFooter(EmailParagraph.Of("You got this email because a STAR issued to you has expired."), null, null));

        var bodies = EmailTemplateBase.Render(document);
        return new EmailMessage(
            To: toEmail,
            Subject: document.Subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["entrustment", "expired"]);
    }
}
