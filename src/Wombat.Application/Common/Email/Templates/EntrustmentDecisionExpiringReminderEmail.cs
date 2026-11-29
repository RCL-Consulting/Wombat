using Wombat.Domain.EntrustmentDecisions;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// A STAR's expiry notice (<c>EntrustmentDecisionExpiryJob</c>): R3-S03 (the 30-day notice) and S04 (the 7-day notice),
/// T403 flow 19.
/// </summary>
/// <remarks>
/// One notice per run, the highest stage passed and not yet sent (Q20): the job decides which; the mail says the days left
/// as words, "19 days from today", and on the last two days "tomorrow" and "today", never "1 days" or "0 days".
/// </remarks>
public static class EntrustmentDecisionExpiringReminderEmail
{
    /// <param name="levelLabel">The authorised level's label (<c>AuthorisedLevel.Label</c>); blank leaves the level out.</param>
    /// <param name="today">The run's South African day, which the days left are counted from.</param>
    /// <param name="baseUrl"><c>Wombat:BaseUrl</c>; the link is absolute on it (T17).</param>
    public static EmailMessage Build(
        string toEmail,
        string epaCode,
        string epaTitle,
        string? levelLabel,
        DateOnly expiresOn,
        DateOnly today,
        string? baseUrl)
    {
        var daysLeft = expiresOn.DayNumber - today.DayNumber;
        var day = EmailWords.Day(expiresOn);
        var star = StarWords.Of(epaCode, levelLabel);

        var (preheader, sentence) = daysLeft switch
        {
            <= 0 => ("Today is its last day.", $"{star} expires today, {day}. After today it is no longer in force."),
            1 => ("Tomorrow. Then it is no longer in force.", $"{star} expires tomorrow, {day}. After that day it is no longer in force."),
            _ => ($"{EmailWords.Days(daysLeft)} from today. Then it is no longer in force.",
                $"{star} expires on {day}, {EmailWords.Days(daysLeft)} from today. After that day it is no longer in force.")
        };

        var document = new EmailDocument(
            $"Your {epaCode} STAR expires on {day}",
            preheader,
            "A STAR expires soon",
            null,
            [EmailParagraph.Of(sentence), StarWords.Facts(epaCode, epaTitle, levelLabel)],
            new EmailAction("Open My authorisations", MailRoutes.Absolute(baseUrl, MailRoutes.MyAuthorisations), OneTime: false),
            [],
            new EmailFooter(
                EmailParagraph.Of(
                    $"You got this email because a STAR issued to you expires within {EmailWords.Days(ExpiryNotices.ThirtyDayThreshold)}. " +
                    $"Wombat sends this notice at {EmailWords.Days(ExpiryNotices.ThirtyDayThreshold)} " +
                    $"and at {EmailWords.Days(ExpiryNotices.SevenDayThreshold)} before."),
                null,
                null));

        var bodies = EmailTemplateBase.Render(document);
        return new EmailMessage(
            To: toEmail,
            Subject: document.Subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["entrustment", "expiring"]);
    }
}

/// <summary>The words the two expiry notices share (T403, R3-S03 to S05).</summary>
internal static class StarWords
{
    /// <summary>"Your STAR for PAED-010 at level 4"; with no level, "Your STAR for PAED-010".</summary>
    public static string Of(string epaCode, string? levelLabel)
        => string.IsNullOrWhiteSpace(levelLabel) ? $"Your STAR for {epaCode}" : $"Your STAR for {epaCode} at level {levelLabel.Trim()}";

    /// <summary>"EPA: PAED-010 — Leading …" and "Level: 4" (the level only when there is one).</summary>
    public static EmailFacts Facts(string epaCode, string epaTitle, string? levelLabel)
    {
        var lines = new List<EmailFact> { new("EPA", EmailWords.Epa(epaCode, epaTitle)) };
        if (!string.IsNullOrWhiteSpace(levelLabel))
        {
            lines.Add(new EmailFact("Level", levelLabel.Trim()));
        }

        return new EmailFacts(lines);
    }
}
