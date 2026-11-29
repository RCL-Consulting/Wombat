using System.Globalization;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// One request the nudge lists (T403, flow 19, T3, M2): the activity, its type, its EPA code when one is set, its encounter
/// date when its author declared one, whose request it is and how long it has waited.
/// </summary>
/// <param name="ActivityId">The activity, linked to its page.</param>
/// <param name="TypeName">The activity type's name, "Mini-CEX (Paediatrics)".</param>
/// <param name="EpaCode">The EPA's code, only when <c>EpaId</c> is set.</param>
/// <param name="DeclaredOn">The encounter date, only when <c>ObservedOnSource</c> is <c>Declared</c>.</param>
/// <param name="SubjectName">Whose request it is, "First Last".</param>
/// <param name="DaysWaiting">Its wait in whole days, rounded down.</param>
public sealed record PendingRequestItem(
    int ActivityId,
    string TypeName,
    string? EpaCode,
    DateOnly? DeclaredOn,
    string SubjectName,
    int DaysWaiting);

/// <summary>
/// What a staff member's reminder about one waiting request says (T358, flow 06; T403, flow 19, R3-N03, M1).
/// </summary>
/// <param name="FirstName">The assessor's first name, for the greeting.</param>
/// <param name="SenderName">Who sent the reminder, "Pieter Smit".</param>
/// <param name="SenderRoleLabel">The role it was sent as, by its label (M1): "Coordinator", "Speciality admin".</param>
/// <param name="InstitutionName">The sender's institution.</param>
/// <param name="Item">The request.</param>
/// <param name="StateLabel">Its state, by the pinned workflow's label: "Requested".</param>
public sealed record AssessorReminderContent(
    string FirstName,
    string SenderName,
    string SenderRoleLabel,
    string InstitutionName,
    PendingRequestItem Item,
    string StateLabel);

/// <summary>
/// The nightly nudge's mail (<c>AssessorPendingNudgeJob</c>), listing the requests that have waited on one assessor, and a
/// staff member's reminder about one of them (<see cref="BuildReminder" />): R3-N01, N02 and N03 (T403, flow 19).
/// </summary>
/// <remarks>
/// <para>
/// Only the tags tell the two apart in the mail log (<c>nudge</c>, <c>assessor-pending</c>; <c>reminder</c>,
/// <c>assessor-reminder</c>). A request's wait is whole days rounded down, as the waiting lists count it, and under a day
/// reads "waiting less than a day", never "waiting 0 days" (<see cref="WaitingPhrase" />).
/// </para>
/// <para>
/// Each item is linked to its activity and named by M2's rule (<see cref="ItemName" />). At most ten are listed, oldest
/// first, then "and ‹n› more in your Activity inbox." (T4). The days in the body and the footer are the job's setting,
/// <c>DashboardThresholds.AssessorNudgeDays</c> (K10), and the clock is the job's default cron, 09:00 UTC (K24 a).
/// </para>
/// </remarks>
public static class AssessorPendingNudgeEmail
{
    /// <summary>How many requests the nudge lists before "and ‹n› more" (T403, T4).</summary>
    public const int MaxListed = 10;

    /// <summary>The job's default cron, "0 9 * * *" in UTC, on the South African clock (K24 a).</summary>
    private const string DailyAt = "11:00 SAST";

    /// <summary>
    /// The nudge: "1 request waits for you: ‹type› from ‹name›" or "‹n› requests wait for you", the requests oldest first
    /// as <paramref name="requests" /> lists them (R3-N01, N02).
    /// </summary>
    /// <param name="nudgeDays"><c>DashboardThresholds.AssessorNudgeDays</c> (K10).</param>
    /// <param name="baseUrl"><c>Wombat:BaseUrl</c>; every link is absolute on it (T17).</param>
    public static EmailMessage Build(
        string toEmail,
        string firstName,
        IReadOnlyList<PendingRequestItem> requests,
        int nudgeDays,
        string? baseUrl)
    {
        ArgumentNullException.ThrowIfNull(requests);
        if (requests.Count == 0)
        {
            throw new ArgumentException("The nudge lists at least one request.", nameof(requests));
        }

        var one = requests.Count == 1;
        var first = requests[0];
        var inbox = MailRoutes.Absolute(baseUrl, MailRoutes.ActivityInbox);
        var oldest = requests.Max(request => request.DaysWaiting);

        var subject = one
            ? $"1 request waits for you: {first.TypeName} from {first.SubjectName}"
            : $"{Number(requests.Count)} requests wait for you";
        var preheader = one
            ? $"{Capitalised(WaitingPhrase(first.DaysWaiting))}. It is in your Activity inbox."
            : $"The oldest has waited {Waited(oldest)}. They are in your Activity inbox.";
        var lead = one
            ? $"This request names you and has waited {MoreThan(nudgeDays)}:"
            : $"These requests name you and have waited {MoreThan(nudgeDays)}, oldest first:";

        var listed = requests.Take(MaxListed)
            .Select(request => new EmailListItem(
                ItemName(request.TypeName, request.EpaCode, request.DeclaredOn),
                MailRoutes.Absolute(baseUrl, MailRoutes.Activity(request.ActivityId)),
                $"from {request.SubjectName}, {WaitingPhrase(request.DaysWaiting)}"))
            .ToList();
        var more = requests.Count - listed.Count;
        EmailBlock? after = more > 0
            ? EmailParagraph.Of($"and {Number(more)} more in your ", new EmailLink("Activity inbox", inbox), ".")
            : null;

        var document = new EmailDocument(
            subject,
            preheader,
            "Requests waiting for you",
            EmailWords.Greeting("Hi", firstName),
            [EmailParagraph.Of(lead), new EmailList(null, null, listed, after)],
            new EmailAction("Open your Activity inbox", inbox, OneTime: false),
            [],
            new EmailFooter(
                EmailParagraph.Of($"You get this email each day at {DailyAt} while a request that names you has waited {MoreThan(nudgeDays)}."),
                null,
                MailRoutes.Absolute(baseUrl, MailRoutes.DataRights)));

        return Message(toEmail, document, ["nudge", "assessor-pending"]);
    }

    /// <summary>
    /// A reminder about one waiting request, sent by a member of staff (T358, flow 06; C4; T403 R3-N03): one-off, so it
    /// carries no opt-out, and it moves nothing.
    /// </summary>
    public static EmailMessage BuildReminder(string toEmail, AssessorReminderContent content, string? baseUrl)
    {
        ArgumentNullException.ThrowIfNull(content);
        var item = content.Item;

        var document = new EmailDocument(
            ReminderSubject(content.SenderName, item.TypeName, item.SubjectName),
            $"It has waited {Waited(item.DaysWaiting)} for you.",
            $"A reminder from {content.SenderName}",
            EmailWords.Greeting("Hi", content.FirstName),
            [
                EmailParagraph.Of(
                    $"{content.SenderName}, {content.SenderRoleLabel} at {content.InstitutionName}, sent you a reminder about a " +
                    $"request that waits for you: {ItemName(item.TypeName, item.EpaCode, item.DeclaredOn)}, from " +
                    $"{item.SubjectName}, {WaitingPhrase(item.DaysWaiting)}."),
                EmailParagraph.Of($"The reminder moves nothing: the request is still {content.StateLabel}.")
            ],
            new EmailAction("Open the request", MailRoutes.Absolute(baseUrl, MailRoutes.Activity(item.ActivityId)), OneTime: false),
            [],
            new EmailFooter(
                EmailParagraph.Of($"You got this email because {content.SenderName} sent you a reminder from Waiting for assessors."),
                // N3: with no name for the sender, no line asking them.
                content.SenderName == EmailWords.Unnamed ? null : EmailParagraph.Of($"Questions about it: ask {content.SenderName}."),
                null));

        return Message(toEmail, document, ["reminder", "assessor-reminder"]);
    }

    /// <summary>
    /// The reminder's subject (T403, T9): "Pieter Smit sent you a reminder: Mini-CEX (Paediatrics) from Nomsa Mahlangu".
    /// The reminder dialog quotes it (<c>ReminderWords.DialogMail</c>, K9), so the sender reads what the assessor will.
    /// </summary>
    public static string ReminderSubject(string senderName, string activityTypeName, string subjectName)
        => $"{senderName} sent you a reminder: {activityTypeName} from {subjectName}";

    /// <summary>
    /// An item's name (T403, M2): "‹type› · ‹EPA code› · ‹encounter date›", the EPA only when one is set, the date only when
    /// its author declared it; with neither, the type alone.
    /// </summary>
    public static string ItemName(string typeName, string? epaCode, DateOnly? declaredOn)
    {
        var parts = new List<string> { typeName };
        if (!string.IsNullOrWhiteSpace(epaCode))
        {
            parts.Add(epaCode.Trim());
        }

        if (declaredOn is { } day)
        {
            parts.Add(EmailWords.Day(day));
        }

        return string.Join(" · ", parts);
    }

    /// <summary>
    /// A request's wait as the mails say it (T358, review 3), whole days as the lists count them: "waiting less than a
    /// day", "waiting 1 day", "waiting 8 days".
    /// </summary>
    public static string WaitingPhrase(int days) => $"waiting {Waited(days)}";

    /// <summary>"less than a day", "1 day", "8 days": never "0 days" or "1 days" (K19).</summary>
    private static string Waited(int days) => days < 1 ? "less than a day" : EmailWords.Days(days);

    /// <summary>
    /// "more than 5 days" from the setting (K10); "more than 1 day" at one. A setting below one day (a test's) says no
    /// number ("some time") rather than "more than 0 days".
    /// </summary>
    private static string MoreThan(int days) => days < 1 ? "some time" : $"more than {EmailWords.Days(days)}";

    private static string Capitalised(string phrase) => char.ToUpperInvariant(phrase[0]) + phrase[1..];

    private static string Number(int n) => n.ToString(CultureInfo.InvariantCulture);

    private static EmailMessage Message(string toEmail, EmailDocument document, IReadOnlyList<string> tags)
    {
        var bodies = EmailTemplateBase.Render(document);
        return new EmailMessage(
            To: toEmail,
            Subject: document.Subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: [.. tags]);
    }
}
