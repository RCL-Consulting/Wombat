namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// Tells a trainee that a STAR of theirs was revoked: which, when and by whom, and where to read it. (T367, T319; T403,
/// flow 19, R3-S02)
/// </summary>
/// <remarks>
/// It carries no reason. Mail is outside Wombat's access control, and the reason is the most damaging thing written about
/// a trainee (T101 redacts it even from the audit log); she reads it on My authorisations and on the certificate.
/// </remarks>
public static class EntrustmentDecisionRevokedEmail
{
    public const string Heading = "A STAR was revoked";

    /// <param name="revokedBy">
    /// The reviser's name; null when the account has no name on record, and the mail then names nobody: "One of your STARs
    /// was revoked on …" (Spec § 18).
    /// </param>
    public static EmailMessage Build(
        string toEmail,
        string epaCode,
        string epaTitle,
        string levelLabel,
        DateOnly revokedOn,
        string? revokedBy,
        string authorisationsUrl)
    {
        var subject = $"Your {epaCode} STAR was revoked";
        var day = EmailWords.Day(revokedOn);
        var by = string.IsNullOrWhiteSpace(revokedBy) ? null : revokedBy.Trim();

        var preheader = by is null
            ? $"It was revoked on {day}. It is no longer in force."
            : $"{by} revoked it on {day}. It is no longer in force.";
        var revoked = by is null
            ? $"One of your STARs was revoked on {day}. It is no longer in force."
            : $"{by} revoked one of your STARs on {day}. It is no longer in force.";

        var facts = new List<EmailFact> { new("EPA", EmailWords.Epa(epaCode, epaTitle)) };
        if (!string.IsNullOrWhiteSpace(levelLabel))
        {
            facts.Add(new EmailFact("Level", levelLabel));
        }

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            subject,
            preheader,
            Heading,
            null,
            [
                EmailParagraph.Of(revoked),
                EmailParagraph.Of("My authorisations lists it under No longer in force, with the reason, and its certificate states it."),
                new EmailFacts(facts)
            ],
            new EmailAction("Open My authorisations", authorisationsUrl, OneTime: false),
            [],
            new EmailFooter(EmailParagraph.Of("You got this email because a STAR issued to you was revoked."), null, null)));

        return new EmailMessage(
            To: toEmail,
            Subject: subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["entrustment", "revoked"]);
    }
}
