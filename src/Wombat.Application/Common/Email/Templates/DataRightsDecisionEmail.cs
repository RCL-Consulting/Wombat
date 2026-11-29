using Wombat.Application.Features.DataRights;
using Wombat.Domain.DataRights;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>What a data-rights notice tells (T387, Q5): which way the request went.</summary>
public enum DataRightsNoticeOutcome
{
    /// <summary>Approved: an Access or Export is completed with it, and can be downloaded; a Rectification is being corrected.</summary>
    Approved,

    /// <summary>Rejected: the answer, with the note, is on My data rights.</summary>
    Rejected,

    /// <summary>A Rectification completed: every correction recorded.</summary>
    Completed,

    /// <summary>An Erasure approved and carried out: no link, since the account is gone (F4).</summary>
    Erased
}

/// <summary>
/// Tells a requester that their data-rights request was decided, or completed (T319; T387, Q5, M3, F4; T403, flow 19,
/// R3-R01–R05, K06, T18, K13). Sent after the command's save through <c>AccountNotices</c>, so a refused decision mails
/// nobody and a failed send never fails it.
/// </summary>
/// <remarks>
/// The request's type, the day and the outcome, and a link to My data rights, where the answer is read: never the
/// decision note (mail is outside Wombat's access control) and never who decided (My data rights names nobody either).
/// The subject says the type and the outcome (T18), never "has been decided". Only an approved Access or Export says to
/// download (K13): an Objection, approved, has nothing to download. An erasure's confirmation carries no link: the account
/// is gone, and it is sent to the address read before the erasure ran (<c>AccountNotices.SendToAddressAsync</c>).
/// </remarks>
public static class DataRightsDecisionEmail
{
    public const string ErasedSubject = "Your personal data has been erased from Wombat";

    private const string ReadTheAnswer = "Read the answer on My data rights.";

    /// <param name="type">The request's type, said as the pages say it (DataRightsLabels.Type).</param>
    /// <param name="onDay">The South African day of the decision or the completion.</param>
    /// <param name="myDataRightsUrl">My data rights under the configured base URL; ignored for <see cref="DataRightsNoticeOutcome.Erased" />.</param>
    public static EmailMessage Build(
        string toEmail,
        DataRightsRequestType type,
        DataRightsNoticeOutcome outcome,
        DateOnly onDay,
        string myDataRightsUrl)
    {
        var subject = Subject(type, outcome);
        var erased = outcome == DataRightsNoticeOutcome.Erased;

        var why = erased
            ? "You got this email because your Erasure request was carried out. Wombat sends nothing more about this account."
            : "You got this email because you made a data rights request in Wombat.";

        var bodies = EmailTemplateBase.Render(new EmailDocument(
            subject,
            Preheader(type, outcome, onDay),
            erased ? "Your personal data has been erased" : subject,
            null,
            Lines(type, outcome, onDay).Select(line => (EmailBlock)EmailParagraph.Of(line)).ToList(),
            erased ? null : new EmailAction("Open My data rights", myDataRightsUrl, OneTime: false),
            [],
            new EmailFooter(EmailParagraph.Of(why), null, null)));

        return new EmailMessage(
            To: toEmail,
            Subject: subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["data-rights", outcome.ToString().ToLowerInvariant()]);
    }

    /// <summary>
    /// The subject by type and outcome (T18, K13): "Your Export request was approved", "Your Rectification request was
    /// rejected", "Your Rectification request is complete", "Your personal data has been erased from Wombat".
    /// </summary>
    public static string Subject(DataRightsRequestType type, DataRightsNoticeOutcome outcome)
    {
        var label = DataRightsLabels.Type(type);
        return outcome switch
        {
            DataRightsNoticeOutcome.Approved => $"Your {label} request was approved",
            DataRightsNoticeOutcome.Rejected => $"Your {label} request was rejected",
            DataRightsNoticeOutcome.Completed => $"Your {label} request is complete",
            _ => ErasedSubject
        };
    }

    /// <summary>The preheader (Spec § 11, K13).</summary>
    public static string Preheader(DataRightsRequestType type, DataRightsNoticeOutcome outcome, DateOnly onDay)
    {
        var day = EmailWords.Day(onDay);
        return outcome switch
        {
            DataRightsNoticeOutcome.Approved when type == DataRightsRequestType.Rectification =>
                $"Approved on {day}. It is being corrected.",
            DataRightsNoticeOutcome.Approved when Downloads(type) =>
                $"Approved on {day}. Download your data on My data rights.",
            DataRightsNoticeOutcome.Approved => $"Approved on {day}. {ReadTheAnswer}",
            DataRightsNoticeOutcome.Rejected => $"Rejected on {day}. {ReadTheAnswer}",
            DataRightsNoticeOutcome.Completed => $"Completed on {day}. Read what was corrected on My data rights.",
            _ => "Your account is closed. Your training records are kept under a name that identifies nobody."
        };
    }

    /// <summary>The notice's sentences, in order (T387; T403, K13).</summary>
    public static IReadOnlyList<string> Lines(DataRightsRequestType type, DataRightsNoticeOutcome outcome, DateOnly onDay)
    {
        var day = EmailWords.Day(onDay);
        var label = DataRightsLabels.Type(type);
        return outcome switch
        {
            DataRightsNoticeOutcome.Approved when type == DataRightsRequestType.Rectification =>
            [
                $"Your Rectification request was approved on {day}.",
                "It is being corrected. You will be emailed again when it is complete; read the answer on My data rights."
            ],
            DataRightsNoticeOutcome.Approved when Downloads(type) =>
            [
                $"Your {label} request was approved on {day}.",
                "Read the answer, and download your data, on My data rights."
            ],
            DataRightsNoticeOutcome.Approved =>
            [
                $"Your {label} request was approved on {day}.",
                ReadTheAnswer
            ],
            DataRightsNoticeOutcome.Rejected =>
            [
                $"Your {label} request was rejected on {day}.",
                ReadTheAnswer
            ],
            DataRightsNoticeOutcome.Completed =>
            [
                $"Your {label} request was completed on {day}.",
                "Read what was corrected on My data rights."
            ],
            _ =>
            [
                $"Your Erasure request was approved on {day}, and your personal data has been erased from Wombat.",
                "Your account is closed, and you can no longer sign in. Your training records are kept under a name that identifies nobody."
            ]
        };
    }

    /// <summary>Only an Access or an Export leaves something to download (K13).</summary>
    private static bool Downloads(DataRightsRequestType type)
        => type is DataRightsRequestType.Access or DataRightsRequestType.Export;
}
