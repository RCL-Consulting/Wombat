using System.Text.RegularExpressions;
using FluentAssertions;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Email;

/// <summary>
/// T320, D58 (flow 19 R3-A01 to A05, X02; Spec § 11–13; T10 with K5, K19): an activity's move mail, rebuilt from each board's
/// own values. Each board's HTML equals <c>round-3/mail-markup/R3-‹id›.html</c> after whitespace between tags is removed
/// (A05's bracketed values put back), and its text twin equals the board's twin (A03 and A04: the standing R2 twins).
/// </summary>
public sealed class ActivityMovedEmailTests
{
    private const string Base = "https://wombat.rcl.co.za";
    private const string Note = "The history was thin and the plan left out safety-netting.";

    private static readonly DateTime At0505 = new(2026, 11, 12, 3, 5, 0, DateTimeKind.Utc);

    public static TheoryData<string> Boards() => ["A01", "A02", "A03", "A04", "A05", "X02"];

    [Theory]
    [MemberData(nameof(Boards))]
    public void TheHtml_IsTheBoardsMarkup(string board)
    {
        var html = StyleAndBody(Mail(board).HtmlBody);
        if (board == "A05")
        {
            html = Bracketed(html);
        }

        var expected = File.ReadAllText(Design("round-3", "mail-markup", $"R3-{board}.html"));
        Normalise(html).Should().Be(Normalise(expected), $"the move mail draws R3-{board}");
    }

    [Theory]
    [InlineData("A01", "round-3", "R3-A01-txt.dc.html")]
    [InlineData("A02", "round-3", "R3-A02-txt.dc.html")]
    [InlineData("A03", "round-2", "R2-A03-txt.dc.html")]
    [InlineData("A04", "round-2", "R2-A04-txt.dc.html")]
    [InlineData("A05", "round-3", "R3-A05-txt.dc.html")]
    public void TheTextTwin_IsTheBoardsTwin(string board, string round, string twin)
    {
        var text = Mail(board).TextBody;
        if (board == "A05")
        {
            text = Bracketed(text);
        }

        text.TrimEnd('\n').Should().Be(BoardTwin(round, twin), "the twin is the board's text twin (S11, N5)");
    }

    [Theory]
    [InlineData("A01", "Anele Dlamini asks you: Mini-CEX (Paediatrics) · PAED-001", "Requested. It is in your Activity inbox: Complete or Decline.")]
    [InlineData("A02", "Your Mini-CEX (Paediatrics) · PAED-001 moved to Completed", "David Naidoo chose Complete. Read it on its page.")]
    [InlineData("A03", "Your Mini-CEX (Paediatrics) · PAED-002 moved to Declined", "Fatima Khumalo chose Decline. Read it on its page.")]
    [InlineData("A04", "Your Reflective Exercise (Paediatrics) · PAED-001 moved to Draft", "Sarah Botha chose Return. Read it on its page.")]
    [InlineData("A05", "Anele Dlamini asks you: Mini-CEX · PAED-001", "Requested. It is in your Activity inbox: Accept, Decline or Cancel.")]
    public void TheSubjectAndPreheader_AreSpecSection11s(string board, string subject, string preheader)
    {
        var mail = Mail(board);

        mail.Subject.Should().Be(subject);
        MailAssert.Preheader(mail.HtmlBody).Should().Be(preheader);
    }

    [Theory]
    [MemberData(nameof(Boards))]
    public void EachMail_PassesTheSharedChecks_AndHoldsNoNote(string board)
    {
        var mail = Mail(board);

        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
        MailAssert.LinksAbsolute(mail, Base);
        MailAssert.HoldsNone(mail, Note);
        mail.DeliveryKey.Should().BeNull("a move mail is a one-off notice, sent once per move");
    }

    [Fact]
    public void TheTags_SayWhichMailItIs()
    {
        Mail("A01").Tags.Should().Equal("activity", "activity-request");
        Mail("A02").Tags.Should().Equal("activity", "activity-moved");
    }

    [Fact]
    public void OneMove_IsSingular()
    {
        // K19: "Your move on it: ‹X›." (the generic accept leaves the subject one move, Cancel).
        var moved = ActivityMovedEmail.BuildMoved("r@test", A02Content() with { ReaderMoves = ["Cancel"] }, Url(1));
        var request = ActivityMovedEmail.BuildRequest("r@test", A01Content() with { ReaderMoves = ["Complete"] }, ActivityRequestKind.Submitted, Url(1));

        moved.TextBody.Should().Contain("\nYour move on it: Cancel.\n").And.NotContain("moves on it");
        request.TextBody.Should().Contain("\nYour move on it: Complete.\n");
        MailAssert.Preheader(request.HtmlBody).Should().Be("Requested. It is in your Activity inbox: Complete.");
    }

    [Fact]
    public void ARequestWithNoMoveOfTheReaders_LeavesTheMovesOut()
    {
        // build-contracts § 6 row 3.
        var mail = ActivityMovedEmail.BuildRequest("r@test", A01Content() with { ReaderMoves = [] }, ActivityRequestKind.Submitted, Url(1));

        MailAssert.Preheader(mail.HtmlBody).Should().Be("Requested. It is in your Activity inbox.");
        mail.TextBody.Should().NotContain("on it:");
    }

    [Fact]
    public void AnotherMoveThatNamesANominee_IsSaidAsTheMovesLabel()
    {
        // build-contracts § 6 row 4: a move whose key is not `submit` (none in the seeds).
        var mail = ActivityMovedEmail.BuildRequest(
            "r@test", A01Content() with { MoveLabel = "Send for review" }, ActivityRequestKind.Chose, Url(1));

        mail.TextBody.Should().Contain(
            "Anele Dlamini chose Send for review on 2026-11-12 at 05:05 SAST and named you. It is now Requested, in your Activity inbox.");
    }

    [Fact]
    public void NoEpa_LeavesItOutOfTheSubjectAndTheFacts()
    {
        var request = ActivityMovedEmail.BuildRequest("r@test", A01Content() with { EpaCode = null, EpaTitle = null }, ActivityRequestKind.Submitted, Url(1));
        var moved = ActivityMovedEmail.BuildMoved("r@test", A02Content() with { EpaCode = null, EpaTitle = null }, Url(1));

        request.Subject.Should().Be("Anele Dlamini asks you: Mini-CEX (Paediatrics)");
        moved.Subject.Should().Be("Your Mini-CEX (Paediatrics) moved to Completed");
        request.TextBody.Should().NotContain("EPA:").And.Contain("\nDate observed: 2026-11-02\n");
    }

    [Fact]
    public void NoStatedDate_LeavesTheDateOut_AndNeitherLeavesNoFacts()
    {
        var undated = ActivityMovedEmail.BuildMoved("r@test", A02Content() with { EncounterDate = null, EncounterDateLabel = null }, Url(1));
        var bare = ActivityMovedEmail.BuildMoved(
            "r@test", A02Content() with { EncounterDate = null, EncounterDateLabel = null, EpaCode = null, EpaTitle = null }, Url(1));

        undated.TextBody.Should().Contain("\nEPA: PAED-001 — Providing paediatric emergency care to children\n").And.NotContain("Date observed");
        bare.TextBody.Should().NotContain("EPA:").And.NotContain("Date observed");
        bare.HtmlBody.Should().NotContain("class=\"w-m\" style=\"color:#686F77\">", "no facts line is drawn");
        MailAssert.Shell(bare);
        MailAssert.TwinsAgree(bare);
    }

    [Fact]
    public void AMoveWithoutANote_SaysOnlyToReadItOnItsPage()
    {
        var mail = Mail("A02");

        mail.TextBody.Should().Contain("\nRead it on its page.\n").And.NotContain("left a note");
    }

    /// <summary>
    /// Build review pages N3: a mover the directory cannot name is "Someone", and the request's footer then asks nobody,
    /// as K15 leaves an unnamed coordinator out.
    /// </summary>
    [Fact]
    public void AnUnnamedMover_IsSomeone_AndTheFooterAsksNobody()
    {
        var mail = ActivityMovedEmail.BuildRequest("r@test", A01Content() with { ActorName = EmailWords.Unnamed }, ActivityRequestKind.Submitted, Url(1));

        mail.Subject.Should().Be("Someone asks you: Mini-CEX (Paediatrics) · PAED-001");
        mail.TextBody.Should().NotContain("Questions about it").And.Contain("You got this email because Someone named you on this request.");
        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
    }

    /// <summary>Build review pages N4: the article by how the type's name is said, an initialism by its letter's name.</summary>
    [Theory]
    [InlineData("ACAT (Paediatrics)", "an")]
    [InlineData("DOPS (Paediatrics)", "a")]
    [InlineData("Mini-CEX (Paediatrics)", "a")]
    [InlineData("Case-Based Discussion (Paediatrics)", "a")]
    [InlineData("MRI review", "an")]
    [InlineData("SBA", "an")]
    [InlineData("UKCAT practice", "a")]
    [InlineData("Observed procedure", "an")]
    [InlineData("Reflective Exercise (Paediatrics)", "a")]
    [InlineData("X-ray review", "an")]
    [InlineData("MSF", "an")]
    public void TheArticle_FollowsHowTheNameIsSaid(string typeName, string article)
        => ActivityMovedEmail.Article(typeName).Should().Be(article);

    // ─── the boards' values ──────────────────────────────────────────────────

    private static string Url(int id) => $"{Base}/activities/{id}";

    private static ActivityMoveEmailContent A01Content() => new(
        ActivityTypeName: "Mini-CEX (Paediatrics)",
        EpaCode: "PAED-001",
        EpaTitle: "Providing paediatric emergency care to children",
        EncounterDateLabel: "Date observed",
        EncounterDate: new DateOnly(2026, 11, 2),
        ActorName: "Anele Dlamini",
        OccurredOnUtc: At0505,
        MoveLabel: "Submit",
        FromStateLabel: "Draft",
        ToStateLabel: "Requested",
        RequiresNote: false,
        ReaderMoves: ["Complete", "Decline"]);

    private static ActivityMoveEmailContent A02Content() => A01Content() with
    {
        ActorName = "David Naidoo",
        OccurredOnUtc = At0505.AddMinutes(1),
        MoveLabel = "Complete",
        FromStateLabel = "Requested",
        ToStateLabel = "Completed",
        ReaderMoves = []
    };

    private static EmailMessage Mail(string board) => board switch
    {
        "A01" => ActivityMovedEmail.BuildRequest("naidoo@kgk.wombat.local", A01Content(), ActivityRequestKind.Submitted, Url(1)),
        "A02" => ActivityMovedEmail.BuildMoved("dlamini@kgk.wombat.local", A02Content(), Url(1)),
        "A03" => ActivityMovedEmail.BuildMoved("ndlovu@kgk.wombat.local", A02Content() with
        {
            EpaCode = "PAED-002",
            EpaTitle = "Managing common paediatric presentations",
            EncounterDate = new DateOnly(2026, 10, 23),
            ActorName = "Fatima Khumalo",
            OccurredOnUtc = At0505.AddMinutes(2),
            MoveLabel = "Decline",
            ToStateLabel = "Declined",
            RequiresNote = true
        }, Url(2)),
        "A04" => ActivityMovedEmail.BuildMoved("ndlovu@kgk.wombat.local", A02Content() with
        {
            ActivityTypeName = "Reflective Exercise (Paediatrics)",
            EncounterDateLabel = "Date of the case or incident",
            EncounterDate = new DateOnly(2026, 10, 23),
            ActorName = "Sarah Botha",
            OccurredOnUtc = At0505.AddMinutes(3),
            MoveLabel = "Return",
            FromStateLabel = "Awaiting discussion",
            ToStateLabel = "Draft",
            RequiresNote = true,
            ReaderMoves = ["Submit", "Cancel"]
        }, Url(4)),
        "A05" => ActivityMovedEmail.BuildRequest("naidoo@kgk.wombat.local", A01Content() with
        {
            ActivityTypeName = "Mini-CEX",
            MoveLabel = string.Empty,
            FromStateLabel = "Requested",
            ReaderMoves = ["Accept", "Decline", "Cancel"]
        }, ActivityRequestKind.Filed, Url(7)),
        "X02" => ActivityMovedEmail.BuildRequest("naidoo@kgk.wombat.local", A01Content() with
        {
            EpaCode = "PAED-012",
            EpaTitle = "Communicating with and counselling patients, caregivers and healthcare teams",
            ActorName = "FIRSTNAME" + new string('x', 91) + " LASTNAME" + new string('x', 92)
        }, ActivityRequestKind.Submitted, Url(1)),
        _ => throw new ArgumentOutOfRangeException(nameof(board), board, null)
    };

    /// <summary>R3-A05's bracketed values put back where A05's real ones were rendered.</summary>
    private static string Bracketed(string rendered)
        => rendered
            .Replace("<span style=\"white-space:nowrap\">2026-11-12 at 05:05 SAST</span>", "‹YYYY-MM-DD› at ‹hh:mm› SAST", StringComparison.Ordinal)
            .Replace("<span style=\"white-space:nowrap\">2026-11-02</span>", "‹YYYY-MM-DD›", StringComparison.Ordinal)
            .Replace("2026-11-12 at 05:05 SAST", "‹YYYY-MM-DD› at ‹hh:mm› SAST", StringComparison.Ordinal)
            .Replace("2026-11-02", "‹YYYY-MM-DD›", StringComparison.Ordinal)
            .Replace("PAED-001 — Providing paediatric emergency care to children", "‹PAED-0nn — title›", StringComparison.Ordinal)
            .Replace("PAED-001", "‹PAED-0nn›", StringComparison.Ordinal)
            .Replace("/activities/7", "/activities/‹id›", StringComparison.Ordinal);

    // ─── as EmailShellTests reads the boards ─────────────────────────────────

    /// <summary>The rendered HTML as <c>mail-markup/</c> holds it: the &lt;style&gt; element, then the body's inside.</summary>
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
