using System.Globalization;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// One draft the reminder lists (T403, flow 19, T3, M2): the activity, its type, its EPA code when one is set, its
/// encounter date when its author declared one, and how long it has gone unchanged.
/// </summary>
/// <param name="ActivityId">The activity, linked to its page.</param>
/// <param name="TypeName">The activity type's name.</param>
/// <param name="EpaCode">The EPA's code, only when <c>EpaId</c> is set.</param>
/// <param name="DeclaredOn">The encounter date, only when <c>ObservedOnSource</c> is <c>Declared</c>.</param>
/// <param name="DaysOld">Whole days since it last changed.</param>
public sealed record StaleDraftItem(int ActivityId, string TypeName, string? EpaCode, DateOnly? DeclaredOn, int DaysOld);

/// <summary>
/// The draft reminder (<c>ActivityDraftNudgeJob</c>): R3-N04 (one draft) and N05 (several), T403 flow 19.
/// </summary>
/// <remarks>
/// A draft is submitted or cancelled, never "discarded" (K11): Cancel is the move a draft's page offers. The 14 days are
/// <see cref="ReminderCadence.DraftUntouchedDays" />, the job's cutoff too (K10); the clock is the job's default cron,
/// 07:00 UTC (K24 a). Each item is named by M2's rule (<see cref="AssessorPendingNudgeEmail.ItemName" />).
/// </remarks>
public static class DraftNudgeEmail
{
    /// <summary>The job's default cron, "0 7 * * *" in UTC, on the South African clock (K24 a).</summary>
    private const string DailyAt = "09:00 SAST";

    /// <param name="drafts">The drafts, oldest first.</param>
    /// <param name="baseUrl"><c>Wombat:BaseUrl</c>; every link is absolute on it (T17).</param>
    public static EmailMessage Build(string toEmail, string firstName, IReadOnlyList<StaleDraftItem> drafts, string? baseUrl)
    {
        ArgumentNullException.ThrowIfNull(drafts);
        if (drafts.Count == 0)
        {
            throw new ArgumentException("The reminder lists at least one draft.", nameof(drafts));
        }

        var one = drafts.Count == 1;
        var cutoff = EmailWords.Days(ReminderCadence.DraftUntouchedDays);

        var subject = one
            ? "1 draft waits for you to submit or cancel it"
            : $"{drafts.Count.ToString(CultureInfo.InvariantCulture)} drafts wait for you to submit or cancel them";
        var preheader = one
            ? $"Unchanged for {EmailWords.Days(drafts[0].DaysOld)}. It is in My activities."
            : $"Unchanged for {cutoff} or more. They are in My activities.";

        var items = drafts
            .Select(draft => new EmailListItem(
                AssessorPendingNudgeEmail.ItemName(draft.TypeName, draft.EpaCode, draft.DeclaredOn),
                MailRoutes.Absolute(baseUrl, MailRoutes.Activity(draft.ActivityId)),
                $"draft for {EmailWords.Days(draft.DaysOld)}"))
            .ToList();

        var document = new EmailDocument(
            subject,
            preheader,
            "Drafts waiting for you",
            EmailWords.Greeting("Hi", firstName),
            [
                EmailParagraph.Of(one
                    ? $"This draft has not changed for {cutoff} or more:"
                    : $"These drafts have not changed for {cutoff} or more:"),
                new EmailList(null, null, items, null),
                EmailParagraph.Of(one
                    ? "Submit it, or cancel it if you no longer need it."
                    : "Submit each, or cancel it if you no longer need it.")
            ],
            new EmailAction("Open My activities", MailRoutes.Absolute(baseUrl, MailRoutes.MyActivities), OneTime: false),
            [],
            new EmailFooter(
                EmailParagraph.Of($"You get this email each day at {DailyAt} while a draft of yours has not changed for {cutoff}."),
                null,
                MailRoutes.Absolute(baseUrl, MailRoutes.DataRights)));

        var bodies = EmailTemplateBase.Render(document);
        return new EmailMessage(
            To: toEmail,
            Subject: subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["nudge", "draft-reminder"]);
    }
}
