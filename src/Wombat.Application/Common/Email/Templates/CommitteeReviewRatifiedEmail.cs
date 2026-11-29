using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>One STAR a ratification issued, as its mail names it: the EPA, the level's label and the last day, if any.</summary>
/// <param name="EpaCode">"PAED-010".</param>
/// <param name="EpaTitle">"Leading and operating within a clinical team".</param>
/// <param name="LevelLabel">The rung as the College prints it ("4", "3b"), never its order.</param>
/// <param name="ExpiresOn">The STAR's last day, or null when it does not expire.</param>
public sealed record RatifiedStar(string EpaCode, string EpaTitle, string LevelLabel, DateOnly? ExpiresOn);

/// <summary>
/// Tells a trainee that their committee review was ratified: who ratified it and when, its outcome, and every STAR it
/// issued (T320, D58; T403, R3-C01, C02, C06, C07).
/// </summary>
/// <remarks>
/// <para>
/// The STAR list is never capped and is in EPA-code order, whatever order the chair staged them in (Q19, K27): a
/// pre-graduation review issues thirteen (R3-C06), and "Each STAR is on My authorisations." names where they are, so the
/// lines are text, not links (the mail has one action).
/// </para>
/// <para>
/// No rationale, condition or staged decision's reasoning is written (T101, D58): mail is outside Wombat's access control.
/// "You can lodge an appeal there." is printed by shape, only when no STAR was issued (A5), never read from the review.
/// </para>
/// </remarks>
public static class CommitteeReviewRatifiedEmail
{
    /// <summary>The ratified review's mail.</summary>
    /// <param name="chairName">The ratifying chair as the directory names them; null or blank when there is no name.</param>
    /// <param name="periodLabel">The review's period: "2026 S2".</param>
    /// <param name="category">
    /// The ratified decision's progression category; null on an entrustment-only review, which records none, and whose mail
    /// then says no outcome in its sentence (R3-C07).
    /// </param>
    /// <param name="ratifiedOn">The South African day of the ratification (the instant the handler stamps).</param>
    /// <param name="stars">The STARs it issued, in any order.</param>
    /// <param name="reviewUrl">The trainee's own review page, absolute (<see cref="MailRoutes.MyReview" />).</param>
    public static EmailMessage Build(
        string toEmail,
        string? chairName,
        string periodLabel,
        CommitteeReviewType reviewType,
        bool isFormative,
        CommitteeDecisionCategory? category,
        DateOnly ratifiedOn,
        IReadOnlyList<RatifiedStar> stars,
        string reviewUrl)
    {
        ArgumentNullException.ThrowIfNull(stars);

        var kind = CommitteeDecisionWording.ReviewInSentence(reviewType, isFormative);
        // In a sentence the category reads "Deferred": "Its outcome is Outcome Deferred" doubles the word (R3 Steps,
        // 4.32; T403's replay). The pages keep the CPSA's "Outcome Deferred".
        var outcome = category == CommitteeDecisionCategory.OutcomeDeferred
            ? "Deferred"
            : CommitteeDecisionWording.OutcomeLabel(category);
        var ordered = stars.OrderBy(star => star.EpaCode, StringComparer.Ordinal).ToArray();
        var issued = ordered.Length == 0 ? "no STAR" : EmailWords.Count(ordered.Length, "STAR", "STARs");

        var subject = $"Your {kind} is ratified: {issued} issued";

        // Q19's rule: each STAR "‹code› at ‹level›" while at most three, else the count (R3-C06); the no-STAR shape points
        // to the appeal (R3-C02).
        var preheader = ordered.Length switch
        {
            0 => $"{outcome}. You can lodge an appeal on its page.",
            <= 3 => $"{outcome}. {string.Join(", ", ordered.Select(star => $"{star.EpaCode} at {star.LevelLabel}"))}.",
            _ => $"{outcome}. {issued} issued, each on My authorisations."
        };

        var who = string.IsNullOrWhiteSpace(chairName) ? "The chair" : $"{chairName.Trim()}, the chair,";
        var ratified = $"{who} ratified your {periodLabel} {kind} on {EmailWords.Day(ratifiedOn)}";

        // An entrustment-only review records no category, so it has no "Its outcome is" (R3-C07).
        var lead = category is null
            ? $"{ratified}, and it issued {issued}"
            : $"{ratified}. Its outcome is {outcome}, and it issued {issued}";
        lead += ordered.Length == 0 ? "." : ":";

        var body = new List<EmailBlock> { EmailParagraph.Of(lead) };
        if (ordered.Length > 0)
        {
            body.Add(new EmailList(null, null, ordered.Select(Item).ToArray(), null));
        }

        body.Add(EmailParagraph.Of(ordered.Length == 0
            ? "Read the decision on your review’s page. You can lodge an appeal there."
            : "Read the decision on your review’s page. Each STAR is on My authorisations."));

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            subject,
            preheader,
            "Your review is ratified",
            null,
            body,
            new EmailAction("Read your review", reviewUrl, OneTime: false),
            [],
            new EmailFooter(EmailParagraph.Of("You got this email because a committee review of yours was ratified."), null, null)));

        return new EmailMessage(
            To: toEmail,
            Subject: subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["committee", "review-ratified"]);
    }

    /// <summary>"PAED-010 — Leading …: level 4, expires 2026-12-02".</summary>
    private static EmailListItem Item(RatifiedStar star)
        => new(
            EmailWords.Epa(star.EpaCode, star.EpaTitle),
            null,
            star.ExpiresOn is { } expires
                ? $"level {star.LevelLabel}, expires {EmailWords.Day(expires)}"
                : $"level {star.LevelLabel}");
}
