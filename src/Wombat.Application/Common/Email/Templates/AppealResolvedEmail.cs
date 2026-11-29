using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// Tells a trainee that the appeal body resolved their appeal, and that the result is final (T320, D58; T403, Q19,
/// R3-C04, C05, C08).
/// </summary>
/// <remarks>
/// Remitted names what replaces what (<see cref="CommitteeDecisionWording.Replaces" />); Dismissed names the decision that
/// stands. An entrustment-only review records no category, so its remit names the review in the subject (R3-C08) and its
/// dismissal says "the committee’s decision" (Spec § 13, Q19). No rationale, condition or record of who was present is
/// written (T101, D58): the trainee reads them on the review's page.
/// </remarks>
public static class AppealResolvedEmail
{
    /// <summary>The resolved appeal's mail.</summary>
    /// <param name="resolverName">Who resolved it, as the directory names them; null or blank when there is no name.</param>
    /// <param name="resolvedOn">The South African day of the resolution (the instant the handler stamps).</param>
    /// <param name="periodLabel">The review's period: "2026 S1".</param>
    /// <param name="appealedCategory">The appealed decision's category; null on an entrustment-only review.</param>
    /// <param name="replacementCategory">A remit's replacement category; null on a dismissal, or on an entrustment-only review.</param>
    /// <param name="reviewUrl">The trainee's own review page, absolute (<see cref="MailRoutes.MyReview" />).</param>
    public static EmailMessage Build(
        string toEmail,
        string? resolverName,
        DateOnly resolvedOn,
        CommitteeAppealOutcome outcome,
        string periodLabel,
        CommitteeReviewType reviewType,
        bool isFormative,
        CommitteeDecisionCategory? appealedCategory,
        CommitteeDecisionCategory? replacementCategory,
        string reviewUrl)
    {
        var who = string.IsNullOrWhiteSpace(resolverName) ? "The appeal body" : resolverName.Trim();
        var resolved = $"{who} resolved your appeal on {EmailWords.Day(resolvedOn)}: {CommitteeDecisionWording.AppealOutcomeName(outcome)}.";

        string subject, preheader, result;
        if (outcome == CommitteeAppealOutcome.Remitted)
        {
            subject = replacementCategory is { } replacement
                ? $"Your appeal is remitted: {CommitteeDecisionWording.CategoryLabel(replacement)}"
                : $"Your appeal is remitted: {periodLabel} {CommitteeDecisionWording.ReviewInSentence(reviewType, isFormative)}";
            preheader = "The appeal body replaced the decision. It is final.";

            // The page's clause, with the boards' typographic apostrophe ("The appeal body’s decision replaces the
            // committee’s", R3-C08); the page keeps its own straight one (T403, Q19).
            result = $"{Typographic(CommitteeDecisionWording.Replaces(replacementCategory, appealedCategory))}, and it is final.";
        }
        else
        {
            subject = appealedCategory is { } kept
                ? $"Your appeal is dismissed: {CommitteeDecisionWording.CategoryLabel(kept)} stands"
                : "Your appeal is dismissed: the committee’s decision stands";
            preheader = "The appeal body kept the decision. It is final.";
            result = appealedCategory is { } stands
                ? $"The decision, {CommitteeDecisionWording.CategoryLabel(stands)}, stands, and it is final."
                : "The committee’s decision stands, and it is final.";
        }

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            subject,
            preheader,
            "Your appeal is resolved",
            null,
            [
                EmailParagraph.Of($"{resolved} {result}"),
                EmailParagraph.Of("Read the decision on your review’s page."),
            ],
            new EmailAction("Read your review", reviewUrl, OneTime: false),
            [],
            new EmailFooter(EmailParagraph.Of("You got this email because your appeal was resolved."), null, null)));

        return new EmailMessage(
            To: toEmail,
            Subject: subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["committee", "appeal-resolved"]);
    }

    private static string Typographic(string clause) => clause.Replace('\'', '’');
}
