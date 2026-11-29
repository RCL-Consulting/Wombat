using System.Globalization;
using Wombat.Application.Features.Programme.Filing;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>A registrar with nothing filed in 30 days (T403, flow 19, § 16 DATA).</summary>
/// <param name="ProfileId">Their active profile, which their page on Programme trainees is keyed by.</param>
/// <param name="Name">"First Last".</param>
/// <param name="LastFiledOn">Their last filing's South African day; null when they have never filed.</param>
public sealed record DigestRegistrar(int ProfileId, string Name, DateOnly? LastFiledOn);

/// <summary>A feedback campaign closed and waiting for its report to be released (T403, K26).</summary>
/// <param name="CampaignId">The campaign, whose report page is linked.</param>
/// <param name="RegistrarName">Whom it is about.</param>
/// <param name="QuestionnaireName">Its questionnaire's name, "Default MSF".</param>
public sealed record DigestCampaign(int CampaignId, string RegistrarName, string QuestionnaireName, DateOnly OpensOn, DateOnly ClosesOn);

/// <summary>A committee review still to sit in the digest's eight days (T403, K26, C3).</summary>
/// <param name="ReviewId">The review, whose committee page is linked.</param>
/// <param name="RegistrarName">Whose review it is.</param>
/// <param name="Kind">Its kind in running text (<c>CommitteeDecisionWording.ReviewInSentence</c>): "formative check-in".</param>
/// <param name="ScheduledOn">The day it sits.</param>
public sealed record DigestReview(int ReviewId, string RegistrarName, string Kind, DateOnly ScheduledOn);

/// <summary>One coordinator's week at their institution, as the job read it (T403, flow 19, § 16 DATA).</summary>
/// <param name="FirstName">The coordinator's first name, for the greeting.</param>
/// <param name="InstitutionName">Their institution.</param>
/// <param name="ReadAtUtc">The run's moment: "As read on ‹day› at ‹HH:mm› SAST".</param>
/// <param name="NothingFiled">Ordered as Programme trainees orders its Nothing filed view (K12 b).</param>
/// <param name="Campaigns">In the order to list them.</param>
/// <param name="Reviews">In the order to list them.</param>
/// <param name="FiledSince">The first day of the 30: "nothing filed since ‹day›".</param>
/// <param name="WeekFrom">The run's South African day (T325).</param>
/// <param name="WeekTo">Seven days after it: the eight days the reviews are read for.</param>
public sealed record CoordinatorDigestContent(
    string FirstName,
    string InstitutionName,
    DateTime ReadAtUtc,
    IReadOnlyList<DigestRegistrar> NothingFiled,
    IReadOnlyList<DigestCampaign> Campaigns,
    IReadOnlyList<DigestReview> Reviews,
    DateOnly FiledSince,
    DateOnly WeekFrom,
    DateOnly WeekTo);

/// <summary>
/// The weekly coordinator digest (<c>WeeklyCoordinatorDigestJob</c>): R3-G01 (nothing to do), G02 (three lists), G03 (a
/// long first list), T403 flow 19.
/// </summary>
/// <remarks>
/// <para>
/// An empty list is left out, and the empty digest is still sent, saying what was read (T16). The lead counts the lists in
/// words, "one list needs", "two lists need", "three lists need" (K12 a, round 3 check C9), and the preheader joins the
/// non-empty lists' parts by " · " in list order, each with its singular (<c>build-contracts.md</c> § 6 rows 1–2).
/// </para>
/// <para>
/// Each list closes with its one action, a 16 px link in a 44 px cell (dsS4). The first list shows at most ten, then
/// "and ‹n› more on Programme trainees." (R3-G03). The shell's closing link holds a label alone, so that sentence is drawn
/// as a paragraph with its link inline, the words and the twin as the board's; its cell is not 44 px (the lane's report
/// names it for § 0's shell). A registrar's possessive takes the boards' ’ ("Anele Dlamini’s Default MSF").
/// </para>
/// </remarks>
public static class CoordinatorDigestEmail
{
    /// <summary>
    /// The window the digest's first list reads, "30 days": the job's own (<see cref="FilingMoments.WindowDays" />), so the
    /// mail cannot name a different window from the one the roster was read with (T403, build review N4).
    /// </summary>
    private static string Window => EmailWords.Days(FilingMoments.WindowDays);

    /// <summary>How many registrars the first list shows before "and ‹n› more" (R3-G03).</summary>
    public const int MaxListed = 10;

    /// <summary>The job's default cron, "0 8 * * 1" in UTC, on the South African clock (K24 a).</summary>
    private const string WeeklyAt = "Mondays at 10:00 SAST";

    public static EmailMessage Build(string toEmail, CoordinatorDigestContent content, string? baseUrl)
    {
        ArgumentNullException.ThrowIfNull(content);

        var institution = content.InstitutionName;
        var readAt = EmailWords.DayAtTime(content.ReadAtUtc);
        var weekFrom = EmailWords.Day(content.WeekFrom);
        var weekTo = EmailWords.Day(content.WeekTo);

        var lists = new List<EmailBlock>();
        var parts = new List<string>();

        if (content.NothingFiled.Count > 0)
        {
            var count = content.NothingFiled.Count;
            var filed = MailRoutes.Absolute(baseUrl, MailRoutes.ProgrammeTraineesNothingFiled);
            var more = count - Math.Min(count, MaxListed);
            lists.Add(new EmailList(
                $"Nothing filed in {Window} ({Number(count)})",
                $"Current registrars with nothing filed since {EmailWords.Day(content.FiledSince)}. A registrar admitted less " +
                $"than {Window} ago is not listed.",
                content.NothingFiled.Take(MaxListed)
                    .Select(registrar => new EmailListItem(
                        registrar.Name,
                        MailRoutes.Absolute(baseUrl, MailRoutes.ProgrammeTrainee(registrar.ProfileId)),
                        registrar.LastFiledOn is { } last ? $"Last filed {EmailWords.Day(last)}" : "Nothing filed since admission"))
                    .ToList(),
                more > 0
                    // R3-G03: "and ‹n› more" stands in the closing link's 44 px cell, the link its words alone (T403, the render sweep).
                    ? new EmailClosingLink($"{Number(more)} more on Programme trainees", filed) { Lead = "and ", Tail = "." }
                    : new EmailClosingLink("Open Programme trainees", filed)));
            parts.Add(count == 1
                ? $"1 registrar with nothing filed in {Window}"
                : $"{Number(count)} registrars with nothing filed in {Window}");
        }

        if (content.Campaigns.Count > 0)
        {
            var count = content.Campaigns.Count;
            lists.Add(new EmailList(
                $"MSF reports to review and release ({Number(count)})",
                $"Campaigns at {institution} that have closed and wait for their report to be released.",
                content.Campaigns
                    .Select(campaign => new EmailListItem(
                        $"{campaign.RegistrarName}’s {campaign.QuestionnaireName}",
                        MailRoutes.Absolute(baseUrl, MailRoutes.MsfReport(campaign.CampaignId)),
                        $"{EmailWords.Day(campaign.OpensOn)} to {EmailWords.Day(campaign.ClosesOn)}"))
                    .ToList(),
                new EmailClosingLink("Open MSF campaigns", MailRoutes.Absolute(baseUrl, MailRoutes.MsfCampaigns))));
            parts.Add(count == 1 ? "1 MSF report to release" : $"{Number(count)} MSF reports to release");
        }

        if (content.Reviews.Count > 0)
        {
            var count = content.Reviews.Count;
            lists.Add(new EmailList(
                $"Committee reviews from {weekFrom} to {weekTo} ({Number(count)})",
                $"Reviews still to sit at {institution} in these eight days.",
                content.Reviews
                    .Select(review => new EmailListItem(
                        $"{review.RegistrarName}’s {review.Kind}",
                        MailRoutes.Absolute(baseUrl, MailRoutes.Review(review.ReviewId)),
                        EmailWords.Day(review.ScheduledOn)))
                    .ToList(),
                new EmailClosingLink("Open Committee reviews", MailRoutes.Absolute(baseUrl, MailRoutes.CommitteeReviews))));
            parts.Add(count == 1 ? $"1 committee review from {weekFrom}" : $"{Number(count)} committee reviews from {weekFrom}");
        }

        var body = new List<EmailBlock>();
        string preheader;
        if (lists.Count == 0)
        {
            preheader = "Nothing needs a Coordinator this week.";
            body.Add(EmailParagraph.Of(
                $"As read on {readAt}, nothing needs a Coordinator at {institution}: no registrar has gone {Window} without " +
                $"filing, no MSF report waits to be released, and no committee review is scheduled from {weekFrom} to {weekTo}."));
        }
        else
        {
            preheader = string.Join(" · ", parts);
            var need = lists.Count switch
            {
                1 => "one list needs",
                2 => "two lists need",
                _ => "three lists need"
            };
            body.Add(EmailParagraph.Of($"As read on {readAt}, {need} a Coordinator at {institution}."));
            body.AddRange(lists);
        }

        var document = new EmailDocument(
            $"Weekly digest: {institution}, {EmailWords.Day(content.WeekFrom)}",
            preheader,
            $"Your week at {institution}",
            EmailWords.Greeting("Hi", content.FirstName),
            body,
            null,
            [],
            new EmailFooter(
                EmailParagraph.Of($"You get this digest on {WeeklyAt} because you are a Coordinator at {institution}."),
                null,
                MailRoutes.Absolute(baseUrl, MailRoutes.DataRights)));

        var bodies = EmailTemplateBase.Render(document);
        return new EmailMessage(
            To: toEmail,
            Subject: document.Subject,
            HtmlBody: bodies.Html,
            TextBody: bodies.Text,
            Tags: ["digest", "coordinator-weekly"]);
    }

    private static string Number(int n) => n.ToString(CultureInfo.InvariantCulture);
}
