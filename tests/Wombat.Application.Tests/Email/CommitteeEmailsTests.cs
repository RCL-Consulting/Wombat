using System.Text.RegularExpressions;
using FluentAssertions;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Email;

/// <summary>
/// T403 (flow 19) with T320, lane B: the committee's three mails rebuilt from boards R3-C01 to C09 with the boards' own
/// values. Each HTML equals <c>round-3/mail-markup/R3-‹id›.html</c> after whitespace between tags is removed, each text twin
/// equals its board twin (R3's where round 3 drew one, else the standing R2 twin), and each passes the shared shell checks.
/// C07 and C08 are drawn with a bracketed day, which a <see cref="DateOnly" /> cannot carry: the expected markup takes the
/// test's day in its place, wrapped as the shell wraps every day.
/// </summary>
public sealed class CommitteeEmailsTests
{
    private const string Base = "https://wombat.rcl.co.za";
    private static readonly DateOnly Nov12 = new(2026, 11, 12);
    private static readonly DateOnly IllustrationDay = new(2026, 6, 30);

    public static TheoryData<string> Boards() => ["C01", "C02", "C03", "C04", "C05", "C06", "C07", "C08", "C09"];

    [Theory]
    [MemberData(nameof(Boards))]
    public void TheHtml_IsTheBoardsMarkup(string board)
    {
        var expected = File.ReadAllText(Design("round-3", "mail-markup", $"R3-{board}.html"))
            .Replace("‹YYYY-MM-DD›", "<span style=\"white-space:nowrap\">2026-06-30</span>", StringComparison.Ordinal);

        Normalise(StyleAndBody(Mail(board).HtmlBody)).Should().Be(Normalise(expected), $"the mail draws R3-{board}");
    }

    [Theory]
    [MemberData(nameof(Boards))]
    public void TheTextTwin_IsTheBoardsTwin(string board)
    {
        // Round 3 redrew the twins of C03, C06 to C09; R2-C01, C02, C04 and C05's twins stand (Spec § 1).
        var twin = board is "C01" or "C02" or "C04" or "C05"
            ? BoardTwin("round-2", $"R2-{board}-txt.dc.html")
            : BoardTwin("round-3", $"R3-{board}-txt.dc.html");

        Mail(board).TextBody.TrimEnd('\n').Should().Be(twin.Replace("‹YYYY-MM-DD›", "2026-06-30", StringComparison.Ordinal));
    }

    [Theory]
    [MemberData(nameof(Boards))]
    public void TheInboxRow_IsTheBoards(string board)
    {
        var mail = Mail(board);
        var (subject, preheader) = InboxRow(board);

        mail.Subject.Should().Be(subject, "Spec § 11");
        MailAssert.Preheader(mail.HtmlBody).Should().Be(preheader, "Spec § 11");
        mail.To.Should().Be(To(board));
    }

    [Theory]
    [MemberData(nameof(Boards))]
    public void EachMail_PassesTheSharedShellChecks(string board)
    {
        var mail = Mail(board);

        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
        MailAssert.LinksAbsolute(mail, Base);
        mail.Tags.Should().HaveCount(2).And.Contain("committee");
        mail.DeliveryKey.Should().BeNull();
    }

    // ─── shapes no board draws whole ─────────────────────────────────────────

    [Fact]
    public void OneStar_IsSingular_InTheSubjectAndTheLead()
    {
        var mail = Ratified(CommitteeReviewType.AnnualProgression, CommitteeDecisionCategory.SatisfactoryProgress,
            [new RatifiedStar("PAED-001", "Providing paediatric emergency care to children", "5", null)]);

        mail.Subject.Should().Be("Your annual progression review is ratified: 1 STAR issued");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("Satisfactory Progress. PAED-001 at 5.");
        mail.TextBody.Should().Contain("Its outcome is Satisfactory Progress, and it issued 1 STAR:");
    }

    [Fact]
    public void TheStarList_IsInEpaCodeOrder_WhateverOrderItIsGiven_AndFourOrMoreAreCounted()
    {
        var mail = Ratified(CommitteeReviewType.AnnualProgression, CommitteeDecisionCategory.SatisfactoryProgress,
        [
            new RatifiedStar("PAED-012", "C", "5", null),
            new RatifiedStar("PAED-001", "A", "5", null),
            new RatifiedStar("PAED-010", "B", "4", new DateOnly(2026, 12, 2)),
            new RatifiedStar("PAED-002", "D", "3b", null),
        ]);

        Items(mail.TextBody).Should().Equal(
            "PAED-001 — A: level 5", "PAED-002 — D: level 3b", "PAED-010 — B: level 4, expires 2026-12-02", "PAED-012 — C: level 5");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("Satisfactory Progress. 4 STARs issued, each on My authorisations.");
    }

    [Fact]
    public void AnEntrustmentOnlyReview_WithNoStar_HasNoOutcomeSentence_AndPointsToTheAppeal()
    {
        var mail = Ratified(CommitteeReviewType.EntrustmentOnly, null, []);

        mail.Subject.Should().Be("Your entrustment-only review is ratified: no STAR issued");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("Entrustment decisions only. You can lodge an appeal on its page.");
        mail.TextBody.Should().Contain(
            "Thandi Zulu, the chair, ratified your 2026 S1 entrustment-only review on 2026-11-12, and it issued no STAR.\n\n" +
            "Read the decision on your review’s page. You can lodge an appeal there.");
        mail.TextBody.Should().NotContain("Its outcome is");
    }

    [Fact]
    public void ADeferredOutcome_ReadsDeferred_NotOutcomeDeferred()
    {
        var mail = Ratified(CommitteeReviewType.AnnualProgression, CommitteeDecisionCategory.OutcomeDeferred, []);

        mail.TextBody.Should().Contain("Its outcome is Deferred, and it issued no STAR.");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("Deferred. You can lodge an appeal on its page.");
        mail.TextBody.Should().NotContain("Outcome Deferred");
    }

    [Fact]
    public void WithNoNameOnRecord_TheChairIsNamedByTheSeat()
    {
        var mail = CommitteeReviewRatifiedEmail.Build(
            "molefe@kgk.wombat.local", " ", "2026 S2", CommitteeReviewType.AnnualProgression, false,
            CommitteeDecisionCategory.SatisfactoryProgress, Nov12, [], $"{Base}/committee/my-reviews/1");

        mail.TextBody.Should().Contain("The chair ratified your 2026 S2 annual progression review on 2026-11-12.");
    }

    [Fact]
    public void ALodgedAppeal_NamesEveryOtherMemberOfTheBody_AndNamesNobodyWithNoName()
    {
        var two = Lodged(readerChairs: true, ["John van Rensburg", "Ayesha Patel"]);
        two.TextBody.Should().Contain(
            "You chair the appeal body of the Paed Annual Review Panel, with John van Rensburg (external) and Ayesha Patel (external).");

        var unnamed = AppealLodgedEmail.Build(
            "zulu@kgk.wombat.local", null, "2026 S2", CommitteeReviewType.AnnualProgression, false,
            CommitteeDecisionCategory.InadequateProgressAdditionalTraining, Nov12, "Paed Annual Review Panel", true, [""],
            $"{Base}/committee/reviews/4");
        unnamed.Subject.Should().Be("Appeal lodged: a trainee’s annual progression review");
        unnamed.TextBody.Should().Contain("A trainee lodged an appeal on 2026-11-12 against the decision of the 2026 S2");
        unnamed.TextBody.Should().Contain("You chair the appeal body of the Paed Annual Review Panel. Read the appeal");
    }

    [Fact]
    public void AnEntrustmentOnlyDismissal_SaysTheCommitteesDecisionStands()
    {
        // Spec § 13, Q19 (no board draws it).
        var mail = AppealResolvedEmail.Build(
            "dlamini@kgk.wombat.local", "Thandi Zulu", IllustrationDay, CommitteeAppealOutcome.Dismissed, "2026 S1",
            CommitteeReviewType.EntrustmentOnly, false, null, null, $"{Base}/committee/my-reviews/9");

        mail.Subject.Should().Be("Your appeal is dismissed: the committee’s decision stands");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("The appeal body kept the decision. It is final.");
        mail.TextBody.Should().Contain(
            "Thandi Zulu resolved your appeal on 2026-06-30: Dismissed. The committee’s decision stands, and it is final.");
        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
    }

    // ─── the boards' values ──────────────────────────────────────────────────

    private static readonly RatifiedStar[] C01Stars =
    [
        new("PAED-012", "Communicating with and counselling patients, caregivers and healthcare teams", "5", null),
        new("PAED-001", "Providing paediatric emergency care to children", "5", null),
        new("PAED-010", "Leading and operating within a clinical team", "4", new DateOnly(2026, 12, 2)),
    ];

    // R3-C06's thirteen, given out of order: the mail orders them (Q19).
    private static readonly RatifiedStar[] C06Stars =
    [
        new("PAED-015", "Teaching and applying evidence-based care responsibly and ethically in clinical decision-making and research", "4", null),
        new("PAED-002", "Managing common paediatric presentations", "5", null),
        new("PAED-014", "Providing palliative and end-of-life care", "4", null),
        new("PAED-003", "Providing intensive care to children", "5", null),
        new("PAED-013", "Managing child protection, legal and ethical aspects of children at risk", "4", null),
        new("PAED-004", "Managing common neonatal conditions", "5", null),
        new("PAED-011", "Managing population health challenges", "4", null),
        new("PAED-005", "Providing neonatal care in intensive and high-care settings", "5", null),
        new("PAED-010", "Leading and operating within a clinical team", "5", null),
        new("PAED-006", "Managing long-term health conditions (LTHCs)", "5", null),
        new("PAED-009", "Providing care for an adolescent patient", "4", null),
        new("PAED-007", "Maintaining and promoting the health and well-being of children", "5", null),
        new("PAED-008", "Evaluating and managing neurodevelopmental and behavioural presentations in children", "4", null),
    ];

    private static EmailMessage Mail(string board) => board switch
    {
        "C01" => CommitteeReviewRatifiedEmail.Build(
            "molefe@kgk.wombat.local", "Thandi Zulu", "2026 S2", CommitteeReviewType.AnnualProgression, false,
            CommitteeDecisionCategory.SatisfactoryProgress, Nov12, C01Stars, $"{Base}/committee/my-reviews/1"),
        "C02" => CommitteeReviewRatifiedEmail.Build(
            "mahlangu@kgk.wombat.local", "Thandi Zulu", "2026 S2", CommitteeReviewType.AnnualProgression, false,
            CommitteeDecisionCategory.InadequateProgressAdditionalTraining, Nov12, [], $"{Base}/committee/my-reviews/4"),
        "C06" => CommitteeReviewRatifiedEmail.Build(
            "molefe@kgk.wombat.local", "Thandi Zulu", "2026 S2", CommitteeReviewType.PreGraduation, false,
            CommitteeDecisionCategory.Graduate, Nov12, C06Stars, $"{Base}/committee/my-reviews/7"),
        "C07" => CommitteeReviewRatifiedEmail.Build(
            "dlamini@kgk.wombat.local", "Thandi Zulu", "2026 S1", CommitteeReviewType.EntrustmentOnly, false, null,
            IllustrationDay,
            [
                new("PAED-005", "Providing neonatal care in intensive and high-care settings", "‹level›", null),
                new("PAED-004", "Managing common neonatal conditions", "‹level›", null),
            ],
            $"{Base}/committee/my-reviews/‹ReviewId›"),
        "C03" => Lodged(readerChairs: true, ["John van Rensburg"]),
        "C09" => AppealLodgedEmail.Build(
            "vanrensburg@sun.wombat.local", "Nomsa Mahlangu", "2026 S2", CommitteeReviewType.AnnualProgression, false,
            CommitteeDecisionCategory.InadequateProgressAdditionalTraining, Nov12, "Paed Annual Review Panel", false, [],
            $"{Base}/committee/reviews/4"),
        "C04" => AppealResolvedEmail.Build(
            "mahlangu@kgk.wombat.local", "Thandi Zulu", Nov12, CommitteeAppealOutcome.Remitted, "2026 S2",
            CommitteeReviewType.AnnualProgression, false, CommitteeDecisionCategory.InadequateProgressAdditionalTraining,
            CommitteeDecisionCategory.SatisfactoryWithObservations, $"{Base}/committee/my-reviews/4"),
        "C05" => AppealResolvedEmail.Build(
            "mahlangu@kgk.wombat.local", "Thandi Zulu", Nov12, CommitteeAppealOutcome.Dismissed, "2026 S2",
            CommitteeReviewType.AnnualProgression, false, CommitteeDecisionCategory.InadequateProgressAdditionalTraining,
            null, $"{Base}/committee/my-reviews/4"),
        "C08" => AppealResolvedEmail.Build(
            "dlamini@kgk.wombat.local", "Thandi Zulu", IllustrationDay, CommitteeAppealOutcome.Remitted, "2026 S1",
            CommitteeReviewType.EntrustmentOnly, false, null, null, $"{Base}/committee/my-reviews/‹ReviewId›"),
        _ => throw new ArgumentOutOfRangeException(nameof(board), board, null)
    };

    private static EmailMessage Lodged(bool readerChairs, IReadOnlyList<string> others)
        => AppealLodgedEmail.Build(
            "zulu@kgk.wombat.local", "Nomsa Mahlangu", "2026 S2", CommitteeReviewType.AnnualProgression, false,
            CommitteeDecisionCategory.InadequateProgressAdditionalTraining, Nov12, "Paed Annual Review Panel", readerChairs,
            others, $"{Base}/committee/reviews/4");

    private static EmailMessage Ratified(
        CommitteeReviewType type, CommitteeDecisionCategory? category, IReadOnlyList<RatifiedStar> stars)
        => CommitteeReviewRatifiedEmail.Build(
            "dlamini@kgk.wombat.local", "Thandi Zulu", type == CommitteeReviewType.EntrustmentOnly ? "2026 S1" : "2026 S2",
            type, false, category, Nov12, stars, $"{Base}/committee/my-reviews/9");

    private static string To(string board) => board switch
    {
        "C01" or "C06" => "molefe@kgk.wombat.local",
        "C02" or "C04" or "C05" => "mahlangu@kgk.wombat.local",
        "C03" => "zulu@kgk.wombat.local",
        "C09" => "vanrensburg@sun.wombat.local",
        _ => "dlamini@kgk.wombat.local",
    };

    /// <summary>The twin's list lines, as "  - ‹item›" writes them.</summary>
    private static string[] Items(string text)
        => text.Split('\n').Where(line => line.StartsWith("  - ", StringComparison.Ordinal)).Select(line => line[4..]).ToArray();

    // ─── reading the boards (as EmailShellTests reads them) ──────────────────

    private static (string Subject, string Preheader) InboxRow(string board)
    {
        var lines = File.ReadAllLines(Design("round-3", "boards-text.md"));
        var start = Array.FindIndex(lines, line => line == $"######## BOARD R3-{board}.dc.html");
        start.Should().BeGreaterThanOrEqualTo(0);
        string Field(string name) => lines.Skip(start).First(line => line.StartsWith(name, StringComparison.Ordinal))[name.Length..];
        return (Field("Subject: "), Field("Preheader: "));
    }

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
        var lines = File.ReadAllLines(Design(round, "boards-text.md"));
        var start = Array.FindIndex(lines, line => line == $"######## BOARD {file}");
        start.Should().BeGreaterThanOrEqualTo(0, $"boards-text.md holds {file}");
        var preheader = Array.FindIndex(lines, start, line => line.StartsWith("Preheader: ", StringComparison.Ordinal));
        var end = Array.FindIndex(lines, start + 1, line => line.StartsWith("######## BOARD ", StringComparison.Ordinal));
        end = end < 0 ? lines.Length : end;
        return string.Join("\n", lines[(preheader + 1)..end]).TrimEnd('\n');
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
