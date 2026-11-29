using System.Text.RegularExpressions;
using FluentAssertions;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Email;

/// <summary>
/// T403 (flow 19, lane C): the reminders' and the jobs' mails by their boards, R3-N01 to N05, G01 to G03 and S03 to S05.
/// Each board whose values are all real is rebuilt from them, and its HTML equals <c>round-3/mail-markup/R3-‹id›.html</c>
/// after whitespace between tags is removed, and its text twin equals the board's twin; a board drawn with bracketed
/// values (N02, N05, G02, G03) is rendered with the story's values and checked sentence by sentence.
/// </summary>
public sealed partial class ReminderEmailsTests
{
    private const string Base = "https://wombat.rcl.co.za";

    // ─── exact: the markup and the twin ──────────────────────────────────────

    public static TheoryData<string> ExactBoards() => ["N01", "N03", "N04", "G01", "S03", "S04", "S05"];

    [Theory]
    [MemberData(nameof(ExactBoards))]
    public void TheHtml_IsTheBoardsMarkup(string board)
    {
        var expected = File.ReadAllText(Design("round-3", "mail-markup", $"R3-{board}.html"));

        Normalise(StyleAndBody(Mail(board).HtmlBody)).Should().Be(Normalise(expected), $"R3-{board}'s markup");
    }

    [Theory]
    [MemberData(nameof(ExactBoards))]
    public void TheTextTwin_IsTheBoardsTwin(string board)
    {
        // R3-S05 has no twin of its own: R2-S05-txt stands (Spec § 1).
        var twin = board == "S05" ? BoardTwin("round-2", "R2-S05-txt.dc.html") : BoardTwin("round-3", $"R3-{board}-txt.dc.html");

        Mail(board).TextBody.TrimEnd('\n').Should().Be(twin);
    }

    [Theory]
    [MemberData(nameof(ExactBoards))]
    public void TheSubjectAndPreheader_AreTheBoards(string board)
    {
        var mail = Mail(board);

        mail.Subject.Should().Be(BoardLine(board, "Subject: "));
        MailAssert.Preheader(mail.HtmlBody).Should().Be(BoardLine(board, "Preheader: "));
    }

    public static TheoryData<string> AllShapes() => ["N01", "N02", "N03", "N04", "N05", "G01", "G02", "G03", "S03", "S04", "S05"];

    [Theory]
    [MemberData(nameof(AllShapes))]
    public void EachShape_PassesTheSharedChecks(string board)
    {
        var mail = Mail(board);

        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
        MailAssert.LinksAbsolute(mail, Base);
    }

    // ─── the nudge (R3-N01, N02) ─────────────────────────────────────────────

    [Fact]
    public void N02_ListsTen_OldestFirst_ThenHowManyMore()
    {
        var mail = Mail("N02");

        mail.Subject.Should().Be("12 requests wait for you");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("The oldest has waited 8 days. They are in your Activity inbox.");
        var text = mail.TextBody;
        text.Should().StartWith(
            "Requests waiting for you\n\nHi Thandi,\n\nThese requests name you and have waited more than 5 days, oldest first:\n\n" +
            "  - Mini-CEX (Paediatrics) · PAED-004 · 2026-11-09: from Nomsa Mahlangu, waiting 8 days\n" +
            "    https://wombat.rcl.co.za/activities/21\n");
        text.Split('\n').Count(line => line.StartsWith("  - ", StringComparison.Ordinal)).Should().Be(10);
        text.Should().Contain("\n\nand 2 more in your Activity inbox.\nhttps://wombat.rcl.co.za/activities/inbox\n\nOpen your Activity inbox:\n");
    }

    [Fact]
    public void TheNudge_InTheSingular_AndAtOneDay()
    {
        var mail = AssessorPendingNudgeEmail.Build(
            "a@test", "Fatima", [new PendingRequestItem(1, "DOPS (Paediatrics)", null, null, "Nomsa Mahlangu", 1)], 1, Base);

        mail.Subject.Should().Be("1 request waits for you: DOPS (Paediatrics) from Nomsa Mahlangu");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("Waiting 1 day. It is in your Activity inbox.");
        mail.TextBody.Should().Contain("This request names you and has waited more than 1 day:")
            .And.Contain("  - DOPS (Paediatrics): from Nomsa Mahlangu, waiting 1 day\n")
            .And.Contain("while a request that names you has waited more than 1 day.")
            .And.NotContain("1 days");
    }

    [Theory]
    [InlineData("Mini-CEX (Paediatrics)", "PAED-002", true, "Mini-CEX (Paediatrics) · PAED-002 · 2026-11-09")]
    [InlineData("DOPS (Paediatrics)", null, false, "DOPS (Paediatrics)")]
    [InlineData("Case-Based Discussion (Paediatrics)", "PAED-003", false, "Case-Based Discussion (Paediatrics) · PAED-003")]
    [InlineData("Clinical Case Analysis (Paediatrics)", null, true, "Clinical Case Analysis (Paediatrics) · 2026-11-09")]
    public void AnItemsName_IsM2s(string type, string? epa, bool declared, string expected)
        => AssessorPendingNudgeEmail.ItemName(type, epa, declared ? new DateOnly(2026, 11, 9) : null).Should().Be(expected);

    // ─── the reminder (R3-N03) ───────────────────────────────────────────────

    [Fact]
    public void TheReminderSubject_NamesTheSender()
        => AssessorPendingNudgeEmail.ReminderSubject("Pieter Smit", "Mini-CEX (Paediatrics)", "Nomsa Mahlangu")
            .Should().Be("Pieter Smit sent you a reminder: Mini-CEX (Paediatrics) from Nomsa Mahlangu");

    [Fact]
    public void AReminderFromASpecialityAdmin_NamesTheRoleLabel_AndAWaitUnderADay()
    {
        var mail = AssessorPendingNudgeEmail.BuildReminder(
            "zulu@test",
            new AssessorReminderContent(
                "Thandi", "Refilwe Mokoena", "Speciality admin", "Kgosi Kgari Teaching Hospital",
                new PendingRequestItem(21, "Mini-CEX (Paediatrics)", null, null, "Nomsa Mahlangu", 0), "Requested"),
            Base);

        mail.TextBody.Should().Contain(
            "Refilwe Mokoena, Speciality admin at Kgosi Kgari Teaching Hospital, sent you a reminder about a request that waits " +
            "for you: Mini-CEX (Paediatrics), from Nomsa Mahlangu, waiting less than a day.");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("It has waited less than a day for you.");
        mail.TextBody.Should().NotContain("My data rights", "a reminder is one-off: no opt-out");
    }

    // ─── the draft reminder (R3-N04, N05) ────────────────────────────────────

    [Fact]
    public void N05_ListsEachDraftByM2_AndSaysSubmitEachOrCancel()
    {
        var mail = Mail("N05");

        mail.Subject.Should().Be("5 drafts wait for you to submit or cancel them");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("Unchanged for 14 days or more. They are in My activities.");
        mail.TextBody.Split('\n').Where(line => line.StartsWith("  - ", StringComparison.Ordinal)).Should().Equal(
            "  - Mini-CEX (Paediatrics) · PAED-002 · 2026-11-09: draft for 15 days",
            "  - DOPS (Paediatrics): draft for 16 days",
            "  - Case-Based Discussion (Paediatrics) · PAED-003: draft for 17 days",
            "  - Clinical Case Analysis (Paediatrics) · 2026-11-01: draft for 18 days",
            "  - Direct Observation (Paediatrics) · PAED-005 · 2026-10-30: draft for 1 day");
        mail.TextBody.Should().Contain("These drafts have not changed for 14 days or more:")
            .And.Contain("Submit each, or cancel it if you no longer need it.")
            .And.NotContain("discard").And.NotContain("1 days");
    }

    // ─── the digest (R3-G02, G03) ────────────────────────────────────────────

    [Fact]
    public void G02_ThreeLists_InTheBoardsWords()
    {
        var mail = Mail("G02");

        mail.Subject.Should().Be("Weekly digest: Kgosi Kgari Teaching Hospital, 2026-12-14");
        MailAssert.Preheader(mail.HtmlBody).Should().Be(
            "2 registrars with nothing filed in 30 days · 1 MSF report to release · 1 committee review from 2026-12-14");
        mail.TextBody.Should().Be(
            "Your week at Kgosi Kgari Teaching Hospital\n\n" +
            "Hi Pieter,\n\n" +
            "As read on 2026-12-14 at 10:00 SAST, three lists need a Coordinator at Kgosi Kgari Teaching Hospital.\n\n" +
            "Nothing filed in 30 days (2)\n" +
            "Current registrars with nothing filed since 2026-11-14. A registrar admitted less than 30 days ago is not listed.\n" +
            "  - Anele Dlamini: Last filed 2026-11-12\n    https://wombat.rcl.co.za/programme/trainees/3\n" +
            "  - Nomsa Mahlangu: Last filed 2026-11-12\n    https://wombat.rcl.co.za/programme/trainees/5\n\n" +
            "Open Programme trainees:\nhttps://wombat.rcl.co.za/programme/trainees?filed=true\n\n" +
            "MSF reports to review and release (1)\n" +
            "Campaigns at Kgosi Kgari Teaching Hospital that have closed and wait for their report to be released.\n" +
            "  - Anele Dlamini’s Default MSF: 2026-11-16 to 2026-11-30\n    https://wombat.rcl.co.za/msf/reports/2\n\n" +
            "Open MSF campaigns:\nhttps://wombat.rcl.co.za/msf/campaigns\n\n" +
            "Committee reviews from 2026-12-14 to 2026-12-21 (1)\n" +
            "Reviews still to sit at Kgosi Kgari Teaching Hospital in these eight days.\n" +
            "  - Anele Dlamini’s formative check-in: 2026-12-17\n    https://wombat.rcl.co.za/committee/reviews/7\n\n" +
            "Open Committee reviews:\nhttps://wombat.rcl.co.za/committee/reviews\n\n" +
            "--\n" +
            "You get this digest on Mondays at 10:00 SAST because you are a Coordinator at Kgosi Kgari Teaching Hospital.\n\n" +
            "On My data rights, under Reminder emails, tick “Stop the regular reminder emails” and press Save. That also stops the other regular reminder emails.\n" +
            "https://wombat.rcl.co.za/account/data-rights\n\n" +
            "Replies to this address are not read.\n");
    }

    [Fact]
    public void G03_ShowsTenRegistrars_ThenHowManyMoreOnProgrammeTrainees()
    {
        var mail = Mail("G03");

        MailAssert.Preheader(mail.HtmlBody).Should().Be(
            "40 registrars with nothing filed in 30 days · 1 MSF report to release · 1 committee review from 2026-12-14");
        mail.TextBody.Should().Contain("Nothing filed in 30 days (40)\n")
            .And.Contain("  - Registrar 01: Nothing filed since admission\n")
            .And.Contain("\n\nand 30 more on Programme trainees.\nhttps://wombat.rcl.co.za/programme/trainees?filed=true\n\nMSF reports")
            .And.NotContain("Open Programme trainees");
        mail.HtmlBody.Should().Contain(
            "font-size:16px;line-height:20px;color:#333333\">and <a class=\"w-a\" href=\"https://wombat.rcl.co.za/programme/trainees?filed=true\" " +
            "style=\"color:#0B5CAB;text-decoration:underline;font-size:16px;line-height:20px\">30 more on Programme trainees</a>.</td>",
            "the board draws \"and n more\" in the closing link's 44 px cell, the link its words alone");
    }

    [Fact]
    public void G03_IsTheBoardsMarkup_WithItsBracketsPutBack()
    {
        // The render sweep (T403): G03's "and 30 more" in the closing-link cell; the board's bracketed values put back.
        var mail = CoordinatorDigestEmail.Build(
            "smit@kgk.wombat.local",
            Digest(registrars:
            [
                .. Enumerable.Range(1, 3).Select(index => new DigestRegistrar(100 + index, "‹Registrar›", null)),
                .. Enumerable.Range(4, 37).Select(index => new DigestRegistrar(100 + index, "‹Registrar›", new DateOnly(2026, 11, 1)))
            ]),
            Base);

        var html = StyleAndBody(mail.HtmlBody)
            .Replace("Last filed <span style=\"white-space:nowrap\">2026-11-01</span>", "Last filed ‹YYYY-MM-DD›", StringComparison.Ordinal);
        html = BoardIds().Replace(html, match => match.Groups[1].Value switch
        {
            "programme/trainees" => "/programme/trainees/‹ProfileId›",
            "msf/reports" => "/msf/reports/‹CampaignId›",
            _ => "/committee/reviews/‹ReviewId›"
        });

        // The board brackets the campaign's window too (an illustration value); the review's day is drawn.
        var expected = File.ReadAllText(Design("round-3", "mail-markup", "R3-G03.html"));
        var bracketedDays = new Regex("‹YYYY-MM-DD›").Matches(expected).Count;
        bracketedDays.Should().Be(9, "seven last filings and the campaign's two days");
        html = html
            .Replace("<span style=\"white-space:nowrap\">2026-11-16</span>", "‹YYYY-MM-DD›", StringComparison.Ordinal)
            .Replace("<span style=\"white-space:nowrap\">2026-11-30</span>", "‹YYYY-MM-DD›", StringComparison.Ordinal);

        Normalise(html).Should().Be(Normalise(expected), "R3-G03's markup");
    }

    [GeneratedRegex(@"/(programme/trainees|msf/reports|committee/reviews)/\d+")]
    private static partial Regex BoardIds();

    [Fact]
    public void TheDigest_WithOneOrTwoLists_CountsThemInWords_AndLeavesTheEmptyOnesOut()
    {
        var one = CoordinatorDigestEmail.Build("smit@test", Digest(reviews: [], campaigns: []), Base);
        one.TextBody.Should().Contain("As read on 2026-12-14 at 10:00 SAST, one list needs a Coordinator at Kgosi Kgari Teaching Hospital.")
            .And.NotContain("MSF reports").And.NotContain("Committee reviews from");
        MailAssert.Preheader(one.HtmlBody).Should().Be("2 registrars with nothing filed in 30 days");

        var two = CoordinatorDigestEmail.Build(
            "smit@test", Digest(registrars: [new DigestRegistrar(3, "Anele Dlamini", null)], reviews: []), Base);
        two.TextBody.Should().Contain("two lists need a Coordinator")
            .And.Contain("  - Anele Dlamini: Nothing filed since admission\n");
        MailAssert.Preheader(two.HtmlBody).Should().Be("1 registrar with nothing filed in 30 days · 1 MSF report to release");

        var reviewsOnly = CoordinatorDigestEmail.Build("smit@test", Digest(registrars: [], campaigns: []), Base);
        MailAssert.Preheader(reviewsOnly.HtmlBody).Should().Be("1 committee review from 2026-12-14");
    }

    // ─── the STAR notices (R3-S03 to S05) ────────────────────────────────────

    [Theory]
    [InlineData(1, "Tomorrow. Then it is no longer in force.", "expires tomorrow, 2026-12-02. After that day it is no longer in force.")]
    [InlineData(0, "Today is its last day.", "expires today, 2026-12-02. After today it is no longer in force.")]
    public void TheExpiringNotice_OnItsLastTwoDays(int daysLeft, string preheader, string tail)
    {
        var expiresOn = new DateOnly(2026, 12, 2);
        var mail = EntrustmentDecisionExpiringReminderEmail.Build(
            "molefe@test", "PAED-010", "Leading and operating within a clinical team", "4", expiresOn, expiresOn.AddDays(-daysLeft), Base);

        MailAssert.Preheader(mail.HtmlBody).Should().Be(preheader);
        mail.TextBody.Should().Contain($"Your STAR for PAED-010 at level 4 {tail}").And.NotMatchRegex(@"\b[01] days");
        mail.TextBody.Should().NotContain("twice");
    }

    [Fact]
    public void NoMail_CarriesTheFreeTextItsSenderHolds()
    {
        // The STAR's rationale is held by the expiry job; nothing else these mails' senders hold is free text.
        foreach (var board in AllShapes())
        {
            MailAssert.HoldsNone(Mail(board), "Leads the team well.", "Needs more on the ward.");
        }
    }

    // ─── the boards' values ──────────────────────────────────────────────────

    private static EmailMessage Mail(string board) => board switch
    {
        "N01" => AssessorPendingNudgeEmail.Build(
            "khumalo@kgk.wombat.local", "Fatima",
            [new PendingRequestItem(27, "Mini-CEX (Paediatrics)", "PAED-002", new DateOnly(2026, 11, 10), "Nomsa Mahlangu", 6)], 5, Base),
        "N02" => AssessorPendingNudgeEmail.Build(
            "zulu@kgk.wombat.local", "Thandi",
            [
                new PendingRequestItem(21, "Mini-CEX (Paediatrics)", "PAED-004", new DateOnly(2026, 11, 9), "Nomsa Mahlangu", 8),
                .. Enumerable.Range(0, 11).Select(index => new PendingRequestItem(
                    100 + index, "DOPS (Paediatrics)", "PAED-005", new DateOnly(2026, 11, 10), index % 2 == 0 ? "Anele Dlamini" : "Nomsa Mahlangu", 7))
            ],
            5, Base),
        "N03" => AssessorPendingNudgeEmail.BuildReminder(
            "zulu@kgk.wombat.local",
            new AssessorReminderContent(
                "Thandi", "Pieter Smit", "Coordinator", "Kgosi Kgari Teaching Hospital",
                new PendingRequestItem(21, "Mini-CEX (Paediatrics)", "PAED-004", new DateOnly(2026, 11, 9), "Nomsa Mahlangu", 8), "Requested"),
            Base),
        "N04" => DraftNudgeEmail.Build(
            "mahlangu@kgk.wombat.local", "Nomsa",
            [new StaleDraftItem(26, "Mini-CEX (Paediatrics)", "PAED-002", new DateOnly(2026, 11, 9), 15)], Base),
        "N05" => DraftNudgeEmail.Build(
            "mahlangu@kgk.wombat.local", "Nomsa",
            [
                new StaleDraftItem(26, "Mini-CEX (Paediatrics)", "PAED-002", new DateOnly(2026, 11, 9), 15),
                new StaleDraftItem(30, "DOPS (Paediatrics)", null, null, 16),
                new StaleDraftItem(31, "Case-Based Discussion (Paediatrics)", "PAED-003", null, 17),
                new StaleDraftItem(32, "Clinical Case Analysis (Paediatrics)", null, new DateOnly(2026, 11, 1), 18),
                new StaleDraftItem(33, "Direct Observation (Paediatrics)", "PAED-005", new DateOnly(2026, 10, 30), 1)
            ],
            Base),
        "G01" => CoordinatorDigestEmail.Build(
            "smit@kgk.wombat.local",
            new CoordinatorDigestContent(
                "Pieter", "Kgosi Kgari Teaching Hospital", new DateTime(2026, 11, 12, 5, 37, 0, DateTimeKind.Utc), [], [], [],
                new DateOnly(2026, 10, 13), new DateOnly(2026, 11, 12), new DateOnly(2026, 11, 19)),
            Base),
        "G02" => CoordinatorDigestEmail.Build("smit@kgk.wombat.local", Digest(), Base),
        "G03" => CoordinatorDigestEmail.Build(
            "smit@kgk.wombat.local",
            Digest(registrars:
            [
                .. Enumerable.Range(1, 3).Select(index => new DigestRegistrar(100 + index, $"Registrar {index:00}", null)),
                .. Enumerable.Range(4, 37).Select(index => new DigestRegistrar(100 + index, $"Registrar {index:00}", new DateOnly(2026, 11, 1)))
            ]),
            Base),
        "S03" => EntrustmentDecisionExpiringReminderEmail.Build(
            "molefe@kgk.wombat.local", "PAED-010", "Leading and operating within a clinical team", "4",
            new DateOnly(2026, 12, 2), new DateOnly(2026, 11, 13), Base),
        "S04" => EntrustmentDecisionExpiringReminderEmail.Build(
            "molefe@kgk.wombat.local", "PAED-010", "Leading and operating within a clinical team", "4",
            new DateOnly(2026, 12, 2), new DateOnly(2026, 11, 25), Base),
        "S05" => EntrustmentDecisionExpiredEmail.Build(
            "molefe@kgk.wombat.local", "PAED-010", "Leading and operating within a clinical team", "4", new DateOnly(2026, 12, 2), Base),
        _ => throw new ArgumentOutOfRangeException(nameof(board), board, null)
    };

    /// <summary>R3-G02's story, with real ids where the board draws brackets.</summary>
    private static CoordinatorDigestContent Digest(
        IReadOnlyList<DigestRegistrar>? registrars = null,
        IReadOnlyList<DigestCampaign>? campaigns = null,
        IReadOnlyList<DigestReview>? reviews = null)
        => new(
            "Pieter",
            "Kgosi Kgari Teaching Hospital",
            new DateTime(2026, 12, 14, 8, 0, 0, DateTimeKind.Utc),
            registrars ?? [new DigestRegistrar(3, "Anele Dlamini", new DateOnly(2026, 11, 12)), new DigestRegistrar(5, "Nomsa Mahlangu", new DateOnly(2026, 11, 12))],
            campaigns ?? [new DigestCampaign(2, "Anele Dlamini", "Default MSF", new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 30))],
            reviews ?? [new DigestReview(7, "Anele Dlamini", "formative check-in", new DateOnly(2026, 12, 17))],
            new DateOnly(2026, 11, 14),
            new DateOnly(2026, 12, 14),
            new DateOnly(2026, 12, 21));

    // ─── reading the boards (as EmailShellTests reads them) ──────────────────

    private static string StyleAndBody(string html)
    {
        var style = Regex.Match(html, "<style>.*?</style>", RegexOptions.Singleline).Value;
        var body = Regex.Match(html, "<body[^>]*>(.*)</body>", RegexOptions.Singleline).Groups[1].Value;
        return style + body;
    }

    private static string Normalise(string html)
        => Regex.Replace(html.Replace("\r", string.Empty, StringComparison.Ordinal), @">\s+<", "><")
            .Replace("<style>\n", "<style>", StringComparison.Ordinal)
            .Replace("\n</style>", "</style>", StringComparison.Ordinal)
            .Trim();

    private static string BoardTwin(string round, string file)
    {
        var lines = Board(round, file);
        var preheader = Array.FindIndex(lines, line => line.StartsWith("Preheader: ", StringComparison.Ordinal));
        return string.Join("\n", lines[(preheader + 1)..]).TrimEnd('\n');
    }

    private static string BoardLine(string board, string prefix)
        => Board("round-3", $"R3-{board}.dc.html").First(line => line.StartsWith(prefix, StringComparison.Ordinal))[prefix.Length..];

    private static string[] Board(string round, string file)
    {
        var lines = File.ReadAllLines(Design(round, "boards-text.md"));
        var start = Array.FindIndex(lines, line => line == $"######## BOARD {file}");
        start.Should().BeGreaterThanOrEqualTo(0, $"boards-text.md holds {file}");
        var end = Array.FindIndex(lines, start + 1, line => line.StartsWith("######## BOARD ", StringComparison.Ordinal));
        return lines[start..(end < 0 ? lines.Length : end)];
    }

    private static string Design(params string[] parts)
        => Path.Combine([SolutionRoot(), "design", "flows", "19-emails", .. parts]);

    private static string SolutionRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && directory.GetFiles("Wombat.sln").Length == 0)
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Could not find Wombat.sln from " + AppContext.BaseDirectory);
    }
}
