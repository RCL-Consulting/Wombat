using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// Tells the appeal body that a trainee lodged an appeal against a ratified review (T320, D58; T403, Q17, R3-C03, C09).
/// </summary>
/// <remarks>
/// <para>
/// It goes to one person: the first member <c>PanelSeat.AppealBodyAt</c> returns, which is the Chair when the Chair may
/// sit, else the first External member who may (Q17). "You chair …" only for the Chair's seat, "You sit on …" otherwise;
/// the body's other members who may sit are named after "with", each "(external)": the body is the Chair and the External
/// members, so whoever else it holds is External (C11).
/// </para>
/// <para>
/// It names the appealed decision's outcome and never the appeal's reason (T101, D58), which the body reads on the
/// review's page.
/// </para>
/// </remarks>
public static class AppealLodgedEmail
{
    /// <summary>The lodged appeal's mail to one member of the appeal body.</summary>
    /// <param name="traineeName">The trainee who lodged it as the directory names them; null or blank when there is no name.</param>
    /// <param name="periodLabel">The review's period: "2026 S2".</param>
    /// <param name="appealedCategory">The appealed decision's category; null on an entrustment-only review.</param>
    /// <param name="lodgedOn">The South African day of the lodge (the instant the handler stamps).</param>
    /// <param name="panelName">"Paed Annual Review Panel".</param>
    /// <param name="readerChairs">Whether the reader holds the panel's Chair seat.</param>
    /// <param name="otherMemberNames">The appeal body's other members who may sit now, by name, in its order.</param>
    /// <param name="reviewUrl">The committee's page of the review, absolute (<see cref="MailRoutes.Review" />).</param>
    public static EmailMessage Build(
        string toEmail,
        string? traineeName,
        string periodLabel,
        CommitteeReviewType reviewType,
        bool isFormative,
        CommitteeDecisionCategory? appealedCategory,
        DateOnly lodgedOn,
        string panelName,
        bool readerChairs,
        IReadOnlyList<string> otherMemberNames,
        string reviewUrl)
    {
        ArgumentNullException.ThrowIfNull(otherMemberNames);

        var kind = CommitteeDecisionWording.ReviewInSentence(reviewType, isFormative);
        var named = !string.IsNullOrWhiteSpace(traineeName);
        var seat = readerChairs ? "chair" : "sit on";
        var body = $"the appeal body of the {panelName}";

        var subject = named ? $"Appeal lodged: {traineeName!.Trim()}’s {kind}" : $"Appeal lodged: a trainee’s {kind}";
        var preheader =
            $"You {seat} the appeal body. The review is {CommitteeDecisionWording.StateLabel(CommitteeReviewState.UnderAppeal)}.";

        var others = otherMemberNames
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => $"{name.Trim()} (external)")
            .ToArray();
        var with = others.Length == 0 ? string.Empty : $", with {AndList(others)}";

        var lodged =
            $"{(named ? traineeName!.Trim() : "A trainee")} lodged an appeal on {EmailWords.Day(lodgedOn)} against the decision " +
            $"of the {periodLabel} {kind}, {CommitteeDecisionWording.OutcomeLabel(appealedCategory)}.";

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            subject,
            preheader,
            "An appeal waits for the appeal body",
            null,
            [
                EmailParagraph.Of(lodged),
                EmailParagraph.Of($"You {seat} {body}{with}. Read the appeal on the review’s page."),
            ],
            new EmailAction("Open the review", reviewUrl, OneTime: false),
            [],
            new EmailFooter(EmailParagraph.Of($"You got this email because you {seat} {body}."), null, null)));

        return new EmailMessage(
            To: toEmail,
            Subject: subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["committee", "appeal-lodged"]);
    }

    /// <summary>"A", "A and B", "A, B and C".</summary>
    private static string AndList(IReadOnlyList<string> items)
        => items.Count == 1 ? items[0] : $"{string.Join(", ", items.Take(items.Count - 1))} and {items[^1]}";
}
