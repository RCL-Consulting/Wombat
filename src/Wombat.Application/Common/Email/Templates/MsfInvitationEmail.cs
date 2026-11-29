using System.Globalization;
using Wombat.Domain.MultiSourceFeedback;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// The invitation a respondent is sent when an MSF campaign opens, or a new link for it (T202, T251; T403, flow 19,
/// R3-M01–M03, K08): who asks, whom the feedback is about, on which questionnaire, over which window, and the respondent's
/// own link.
/// </summary>
/// <remarks>
/// <para>
/// Until T202 the invitation named only the template ("MSF request: Annual MSF"), so two campaigns on one template, for
/// two trainees or for one trainee in two semesters, sent invitations that could not be told apart, and none said whom
/// the respondent was being asked to rate.
/// </para>
/// <para>
/// Naming the trainee is what MSF requires, not a leak of it. Its anonymity runs the other way: the RESPONDENT is hidden
/// from the trainee (T021: "ten respondents rate one trainee ... individual respondents must not be de-anonymisable").
/// A respondent cannot rate someone they have not been told about. What the email says about anonymity is only what
/// the product guarantees whatever a campaign's thresholds are set to: the trainee never sees a name or an address,
/// sees nothing before a coordinator releases it, and sees it grouped by respondent role.
/// </para>
/// <para>
/// It names one deadline: <see cref="MsfInvitation.LastDayToRespond" />, the date the page the link opens gives too
/// (T205). The invitation's own expiry is written a week after the window closes (<c>AddMsfInvitationCommandHandler</c>),
/// but the auto-close job closes the campaign the day after the window does, and a closed campaign takes no response.
/// Printing the expiry told a respondent the link worked for a week it does not (T202 review).
/// </para>
/// <para>
/// Who asks is the campaign's creator (<see cref="MsfRequester" />, T403, K15), never who pressed Open or Resend: the
/// open, the resend and the reminder read it alike (<c>MsfCampaignRequester.ReadAsync</c>).
/// </para>
/// </remarks>
public static class MsfInvitationEmail
{
    public static EmailMessage Build(MsfInvitationEmailContent content)
    {
        ArgumentNullException.ThrowIfNull(content);

        var trainee = content.TraineeName;
        var lastDay = LastDay(content);
        var requester = content.Requester ?? MsfRequester.Unnamed;

        var subject = content.IsResend
            ? $"New feedback link: {trainee} ({content.TemplateName}), due by {lastDay}"
            : $"Feedback request: {trainee} ({content.TemplateName}, {Window(content)})";

        var preheader = content.IsResend
            ? $"A new link for your feedback on {trainee}. The last day is {lastDay}."
            : $"{requester.Who} asks for your feedback on {trainee} by {lastDay}.";

        var body = new List<EmailBlock>
        {
            EmailParagraph.Of($"{requester.WhoAndWhere} asks for your {Request(content.Kind, trainee)}."),
            EmailParagraph.Of($"The link below is yours alone and takes one response. The last day to respond is {lastDay}.")
        };

        if (content.IsResend)
        {
            // T7, R3-M03: the earlier link may have been retired with the store (MsfInvitation.ReplaceLink).
            body.Add(EmailParagraph.Of("This is a new link to the same request. Use this one: an earlier link may no longer work."));
        }

        body.Add(Facts(content));

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            subject,
            preheader,
            Heading(trainee),
            null,
            body,
            new EmailAction("Give feedback", content.ResponseUrl, OneTime: true),
            [EmailParagraph.Of(Anonymity(trainee, content.Kind))],
            Footer(requester, trainee)));

        return new EmailMessage(
            To: content.RespondentEmail,
            Subject: subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["msf-invite", $"campaign:{content.CampaignId.ToString(CultureInfo.InvariantCulture)}"],
            DeliveryKey: content.DeliveryKey);
    }

    /// <summary>The h1 (T5): "Give feedback on Lerato Molefe".</summary>
    internal static string Heading(string trainee) => $"Give feedback on {trainee}";

    /// <summary>The feedback window, as the invitation and the reminder both give it.</summary>
    internal static string Window(MsfInvitationEmailContent content)
        => $"{EmailWords.Day(content.OpensOn)} to {EmailWords.Day(content.ClosesOn)}";

    /// <summary>
    /// The one deadline, <see cref="MsfInvitation.LastDayToRespond" />, as the invitation, the reminder and the page all
    /// give it.
    /// </summary>
    internal static string LastDay(MsfInvitationEmailContent content)
        => EmailWords.Day(MsfInvitation.LastDayToRespond(content.ClosesOn, content.ExpiresOn));

    /// <summary>The questionnaire and the window, as facts lines (the pick, round 1's C).</summary>
    internal static EmailFacts Facts(MsfInvitationEmailContent content)
        => new([new EmailFact("Questionnaire", content.TemplateName), new EmailFact("Feedback window", Window(content))]);

    /// <summary>
    /// What the respondent is asked to give, about <paramref name="trainee" />. A learner is asked about the trainee's
    /// teaching, not for multi-source feedback on a colleague (T164).
    /// </summary>
    internal static string Request(MsfTemplateKind kind, string trainee)
        => kind == MsfTemplateKind.LearnerFeedback
            ? $"feedback on the teaching of {trainee}, a trainee who has taught you"
            : $"multi-source feedback on {trainee}, a trainee you have worked with";

    /// <summary>
    /// What the invitation and the reminder both promise about anonymity. A learner's answers are shown together with the
    /// other learners', not grouped by role (T164).
    /// </summary>
    internal static string Anonymity(string trainee, MsfTemplateKind kind)
        => $"Your name and email address are never shown to {trainee}. They see the feedback only after the campaign " +
           "has closed and a coordinator has reviewed and released it, " +
           (kind == MsfTemplateKind.LearnerFeedback ? "together with the other learners’ feedback." : "grouped by respondent role.");

    /// <summary>
    /// The footer every MSF request carries (T403, T2, K15, K18): who added the address, and whom to ask; "a coordinator"
    /// and no ask line when the creator cannot be named.
    /// </summary>
    internal static EmailFooter Footer(MsfRequester requester, string trainee)
        => new(
            EmailParagraph.Of(
                $"You got this email because {requester.WhoInSentence} added this address to a feedback request about {trainee}. " +
                "If you did not expect it, ignore it: no answer is recorded unless you respond."),
            requester.Name is null ? null : EmailParagraph.Of($"Questions about this request: ask {requester.WhoAndWhere}."),
            null);
}

/// <summary>
/// Who asks for an MSF response: the campaign's creator (<c>MsfCampaign.CreatedByUserId</c>), by name, with their
/// institution (T403, K15). Read alike by the open, the resend and the reminder job (<c>MsfCampaignRequester.ReadAsync</c>).
/// </summary>
/// <param name="Name">"Pieter Smit"; null when the creator's name is blank or their account is missing or deactivated.</param>
/// <param name="InstitutionName">The creator's institution; null when they have none, and the mail then says no "at …".</param>
public sealed record MsfRequester(string? Name, string? InstitutionName)
{
    /// <summary>No creator to name: "A coordinator asks …", and no ask line (K15's fallback).</summary>
    public static MsfRequester Unnamed { get; } = new(null, null);

    /// <summary>"Pieter Smit", or "A coordinator".</summary>
    internal string Who => Name ?? "A coordinator";

    /// <summary>"Pieter Smit", or "a coordinator", inside a sentence.</summary>
    internal string WhoInSentence => Name ?? "a coordinator";

    /// <summary>"Pieter Smit at Kgosi Kgari Teaching Hospital", "Pieter Smit", or "A coordinator".</summary>
    internal string WhoAndWhere
        => Name is null
            ? Who
            : string.IsNullOrWhiteSpace(InstitutionName) ? Name : $"{Name} at {InstitutionName.Trim()}";
}

/// <summary>What one respondent's invitation, new link or reminder says. (T202; T403)</summary>
/// <param name="Kind">What the questionnaire collects (T164): a learner is asked about the trainee's teaching.</param>
/// <param name="DeliveryKey">
/// The invitation and the link the mail carries (<see cref="MsfInvitation.DeliveryKey" />), which the mail worker hands
/// back with the mail's outcome so the campaign page can say whether the link arrived. Never in the mail itself. (T251)
/// </param>
/// <param name="Requester">Who asks (K15); null reads as <see cref="MsfRequester.Unnamed" />.</param>
/// <param name="IsResend">A new link from the campaign page's Resend (R3-M03, T7); the invitation's words otherwise.</param>
/// <param name="EarlierLinkWorks">
/// The reminder's only: the invitation keeps the link it replaces (<see cref="MsfInvitation.ReplaceLink" />), so the
/// earlier email's link still works and the reminder says so (R3-M04, K15 c).
/// </param>
public sealed record MsfInvitationEmailContent(
    int CampaignId,
    string RespondentEmail,
    string TraineeName,
    string TemplateName,
    DateOnly OpensOn,
    DateOnly ClosesOn,
    DateOnly ExpiresOn,
    string ResponseUrl,
    MsfTemplateKind Kind = MsfTemplateKind.Msf,
    string? DeliveryKey = null,
    MsfRequester? Requester = null,
    bool IsResend = false,
    bool EarlierLinkWorks = false);
