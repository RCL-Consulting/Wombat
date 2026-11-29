using System.Text.RegularExpressions;
using FluentAssertions;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Email;

/// <summary>
/// T403 (flow 19, Spec § 8–10, build-contracts § 0): the shell renders a document into the boards' markup and text twin.
/// Four boards are rebuilt from their own values, a bracketed value (‹id›) passed as it is: R3-N02 (a list closed by a
/// paragraph, the opt-out), R3-I01 (the copy box, an address, the ask line), R3-A01 (facts) and R3-G02 (headed lists,
/// closing links, no action). Each one's HTML equals <c>round-3/mail-markup/R3-‹id›.html</c> after whitespace between tags
/// is removed, and its text twin equals the board's <c>-txt</c> twin in <c>round-3/boards-text.md</c>.
/// </summary>
public sealed partial class EmailShellTests
{
    private const string Base = "https://wombat.rcl.co.za";
    private const string Inbox = Base + "/activities/inbox";
    private const string DataRights = Base + "/account/data-rights";
    private const string Token = "PLACEHOLDER-TOKEN-xxxxxxxxxxxxxxxxxxxxxxxxx";

    public static TheoryData<string> Boards() => ["N02", "I01", "A01", "G02"];

    [Theory]
    [MemberData(nameof(Boards))]
    public void TheHtml_IsTheBoardsMarkup(string board)
    {
        var rendered = Render(board).Html;
        var expected = File.ReadAllText(Design("round-3", "mail-markup", $"R3-{board}.html"));

        Normalise(StyleAndBody(rendered)).Should().Be(Normalise(expected), $"the shell draws R3-{board}'s markup (Spec § 8)");
    }

    [Theory]
    [MemberData(nameof(Boards))]
    public void TheTextTwin_IsTheBoardsTwin(string board)
    {
        var text = Render(board).Text;

        // R3-I01 has no twin of its own: R2-I01-txt stands (Spec § 1).
        var twin = board == "I01" ? BoardTwin("round-2", "R2-I01-txt.dc.html") : BoardTwin("round-3", $"R3-{board}-txt.dc.html");
        text.TrimEnd('\n').Should().Be(twin, "the twin is the board's text twin (S11, N5)");
    }

    [Theory]
    [MemberData(nameof(Boards))]
    public void EachRender_PassesTheSharedShellChecks(string board)
    {
        var mail = Message(board);

        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
        MailAssert.LinksAbsolute(mail, Base);
        MailAssert.Preheader(mail.HtmlBody).Should().Be(Document(board).Preheader);
    }

    [Fact]
    public void ThePreheader_IsPaddedWith60Pairs_AndIsFirstInTheBody()
    {
        var html = Render("N02").Html;
        var body = html[(html.IndexOf("<body", StringComparison.Ordinal))..];

        body.Should().StartWith("<body style=\"margin:0;background-color:#FFFFFF\"><div style=\"display:none;");
        Regex.Matches(html, "&zwnj;&nbsp;").Should().HaveCount(60);
        html.Should().Contain("inbox." + string.Concat(Enumerable.Repeat("&zwnj;&nbsp;", 60)) + "</div>");
    }

    [Fact]
    public void ALongAddress_BreaksAnywhere_AndALongName_BreaksAtAWord()
    {
        var address = new string('a', 100) + "@" + new string('b', 15) + ".test";
        var name = string.Join(' ', Enumerable.Repeat("Mahlangu-Dlamini", 6))[..100];
        address.Should().HaveLength(121);
        name.Should().HaveLength(100);

        var html = EmailTemplateBase.Render(Document("I01") with
        {
            Body = [EmailParagraph.Of(name, " invited you.")],
            Footer = new EmailFooter(EmailParagraph.Of("You got this email because it went to ", new EmailAddress(address), "."), null, null)
        }).Html;

        html.Should().Contain($"<span style=\"word-break:break-all\">{address}</span>", "an address breaks anywhere (X01)");
        html.Should().Contain($"word-break:break-word\">{name} invited you.</p>", "a name breaks at a word, or within one only when it must");
    }

    [Fact]
    public void EveryDayAndTime_IsKeptOnOneLine_WhereverItIsPrinted()
    {
        var html = EmailTemplateBase.Render(Document("A01") with
        {
            Preheader = "Due 2026-11-26.",
            Body =
            [
                EmailParagraph.Of("At 11:00 SAST on 2026-11-12, and ", new EmailNoWrap("waiting 8 days"), "."),
                new EmailFacts([new EmailFact("Feedback window", "2026-11-12 to 2026-11-26")]),
                new EmailList("Reviews from 2026-12-14", null, [new EmailListItem("Item · 2026-11-09", Base + "/activities/1", "Last filed 2026-11-12")], null)
            ]
        }).Html;

        html.Should().Contain("Due <span style=\"white-space:nowrap\">2026-11-26</span>.");
        html.Should().Contain("At <span style=\"white-space:nowrap\">11:00 SAST</span> on <span style=\"white-space:nowrap\">2026-11-12</span>, and <span style=\"white-space:nowrap\">waiting 8 days</span>.");
        html.Should().Contain("<span style=\"white-space:nowrap\">2026-11-12</span> to <span style=\"white-space:nowrap\">2026-11-26</span></p>");
        html.Should().Contain("Reviews from <span style=\"white-space:nowrap\">2026-12-14</span></h2>");
        html.Should().Contain("Item · <span style=\"white-space:nowrap\">2026-11-09</span></a><br>Last filed <span style=\"white-space:nowrap\">2026-11-12</span></li>");
    }

    [Fact]
    public void AnItemWithNoLink_IsItsNameAndDetailOnOneLine()
    {
        var rendered = EmailTemplateBase.Render(Document("A01") with
        {
            Body = [new EmailList(null, null, [new EmailListItem("PAED-001 — Providing paediatric emergency care to children", null, "level 5")], null)]
        });

        rendered.Html.Should().Contain("word-break:break-word\">PAED-001 — Providing paediatric emergency care to children: level 5</li>");
        rendered.Text.Should().Contain("\n  - PAED-001 — Providing paediatric emergency care to children: level 5\n");
    }

    [Fact]
    public void EveryValue_IsEncoded()
    {
        var rendered = EmailTemplateBase.Render(Document("A01") with
        {
            Subject = "<b>Fish & \"chips\"</b>",
            Body = [EmailParagraph.Of("<script>alert(1)</script> & O'Brien")]
        });

        rendered.Html.Should().Contain("<title>&lt;b&gt;Fish &amp; &quot;chips&quot;&lt;/b&gt;</title>")
            .And.Contain("&lt;script&gt;alert(1)&lt;/script&gt; &amp; O'Brien")
            .And.NotContain("<script>");
        rendered.Text.Should().Contain("<script>alert(1)</script> & O'Brien", "the text twin is plain text");
    }

    [Fact]
    public void AnEmptyList_IsRefused()
    {
        var empty = Document("A01") with { Body = [new EmailList("Nothing", null, [], null)] };

        FluentActions.Invoking(() => EmailTemplateBase.Render(empty)).Should().Throw<ArgumentException>();
    }

    [Fact]
    public void WithoutStyle_TheColoursAndWordsStay()
    {
        // R3-I01 prints all eight: the button and the copy box with the rest.
        var mail = Message("I01");
        var stripped = MailAssert.WithoutStyle(mail.HtmlBody);

        stripped.Should().NotContain("<style>");
        foreach (var literal in EmailPalette.All)
        {
            stripped.Should().Contain(literal, "every colour is inline as well as in <style> (X03, X04)");
        }
    }

    // ─── the boards' documents ───────────────────────────────────────────────

    private static EmailBodies Render(string board) => EmailTemplateBase.Render(Document(board));

    private static EmailMessage Message(string board)
    {
        var document = Document(board);
        var bodies = EmailTemplateBase.Render(document);
        return new EmailMessage("reader@example.test", document.Subject, bodies.Html, bodies.Text);
    }

    private static EmailDocument Document(string board) => board switch
    {
        "N02" => N02(),
        "I01" => I01(),
        "A01" => A01(),
        "G02" => G02(),
        _ => throw new ArgumentOutOfRangeException(nameof(board), board, null)
    };

    private static EmailDocument N02()
    {
        var items = new List<EmailListItem>
        {
            new("Mini-CEX (Paediatrics) · PAED-004 · 2026-11-09", Base + "/activities/21", "from Nomsa Mahlangu, waiting 8 days")
        };
        for (var index = 0; index < 9; index++)
        {
            items.Add(new("‹Activity type› · ‹PAED-0nn› · ‹YYYY-MM-DD›", Base + "/activities/‹id›",
                $"from {(index % 2 == 0 ? "Anele Dlamini" : "Nomsa Mahlangu")}, waiting ‹n› days"));
        }

        return new EmailDocument(
            "12 requests wait for you",
            "The oldest has waited 8 days. They are in your Activity inbox.",
            "Requests waiting for you",
            "Hi Thandi,",
            [
                EmailParagraph.Of("These requests name you and have waited more than 5 days, oldest first:"),
                new EmailList(null, null, items, EmailParagraph.Of("and 2 more in your ", new EmailLink("Activity inbox", Inbox), "."))
            ],
            new EmailAction("Open your Activity inbox", Inbox, OneTime: false),
            [],
            new EmailFooter(
                EmailParagraph.Of("You get this email each day at 11:00 SAST while a request that names you has waited more than 5 days."),
                null,
                DataRights));
    }

    private static EmailDocument I01() => new(
        "Your Wombat invitation: Trainee at Kgosi Kgari Teaching Hospital",
        "Nolwazi Mbatha invited you to Wombat. Your link works until 2026-11-26.",
        "Register for Wombat",
        null,
        [
            EmailParagraph.Of("Nolwazi Mbatha invited you to Wombat as Trainee in Paediatrics / Paediatrics at Kgosi Kgari Teaching Hospital."),
            EmailParagraph.Of("Register with the link below. It is yours alone, and it works until 2026-11-26.")
        ],
        new EmailAction("Register for Wombat", Base + "/account/register/start?token=" + Token, OneTime: true),
        [],
        new EmailFooter(
            EmailParagraph.Of(
                "You got this email because Nolwazi Mbatha invited ",
                new EmailAddress("molefe@kgk.wombat.local"),
                " to Wombat. If you did not expect it, ignore it: nothing happens unless you register."),
            EmailParagraph.Of("Questions about this invitation: ask Nolwazi Mbatha."),
            null));

    private static EmailDocument A01() => new(
        "Anele Dlamini asks you: Mini-CEX (Paediatrics) · PAED-001",
        "Requested. It is in your Activity inbox: Complete or Decline.",
        "A request waits for you",
        null,
        [
            EmailParagraph.Of("Anele Dlamini submitted a Mini-CEX (Paediatrics) on 2026-11-12 at 05:05 SAST and named you. It is now Requested, in your Activity inbox."),
            EmailParagraph.Of("Your moves on it: Complete or Decline."),
            new EmailFacts(
            [
                new EmailFact("EPA", "PAED-001 — Providing paediatric emergency care to children"),
                new EmailFact("Date observed", "2026-11-02")
            ])
        ],
        new EmailAction("Open the Mini-CEX (Paediatrics)", Base + "/activities/1", OneTime: false),
        [],
        new EmailFooter(
            EmailParagraph.Of("You got this email because Anele Dlamini named you on this request."),
            EmailParagraph.Of("Questions about it: ask Anele Dlamini."),
            null));

    private static EmailDocument G02() => new(
        "Weekly digest: Kgosi Kgari Teaching Hospital, 2026-12-14",
        "2 registrars with nothing filed in 30 days · 1 MSF report to release · 1 committee review from 2026-12-14",
        "Your week at Kgosi Kgari Teaching Hospital",
        "Hi Pieter,",
        [
            EmailParagraph.Of("As read on 2026-12-14 at 10:00 SAST, three lists need a Coordinator at Kgosi Kgari Teaching Hospital."),
            new EmailList(
                "Nothing filed in 30 days (2)",
                "Current registrars with nothing filed since 2026-11-14. A registrar admitted less than 30 days ago is not listed.",
                [
                    new EmailListItem("Anele Dlamini", Base + "/programme/trainees/3", "Last filed 2026-11-12"),
                    new EmailListItem("Nomsa Mahlangu", Base + "/programme/trainees/5", "Last filed 2026-11-12")
                ],
                new EmailClosingLink("Open Programme trainees", Base + "/programme/trainees?filed=true")),
            new EmailList(
                "MSF reports to review and release (1)",
                "Campaigns at Kgosi Kgari Teaching Hospital that have closed and wait for their report to be released.",
                [new EmailListItem("Anele Dlamini’s Default MSF", Base + "/msf/reports/‹CampaignId›", "‹YYYY-MM-DD› to ‹YYYY-MM-DD›")],
                new EmailClosingLink("Open MSF campaigns", Base + "/msf/campaigns")),
            new EmailList(
                "Committee reviews from 2026-12-14 to 2026-12-21 (1)",
                "Reviews still to sit at Kgosi Kgari Teaching Hospital in these eight days.",
                [new EmailListItem("Anele Dlamini’s formative check-in", Base + "/committee/reviews/‹ReviewId›", "2026-12-17")],
                new EmailClosingLink("Open Committee reviews", Base + "/committee/reviews"))
        ],
        null,
        [],
        new EmailFooter(
            EmailParagraph.Of("You get this digest on Mondays at 10:00 SAST because you are a Coordinator at Kgosi Kgari Teaching Hospital."),
            null,
            DataRights));

    // ─── reading the boards ──────────────────────────────────────────────────

    /// <summary>The rendered HTML as <c>mail-markup/</c> holds it: the &lt;style&gt; element, then the body's inside.</summary>
    private static string StyleAndBody(string html)
    {
        var style = Regex.Match(html, "<style>.*?</style>", RegexOptions.Singleline).Value;
        var body = Regex.Match(html, "<body[^>]*>(.*)</body>", RegexOptions.Singleline).Groups[1].Value;
        return style + body;
    }

    /// <summary>Whitespace between tags and at the ends removed; a line break inside the style removed.</summary>
    private static string Normalise(string html)
        => Regex.Replace(html.Replace("\r", string.Empty, StringComparison.Ordinal), @">\s+<", "><")
            .Replace("<style>\n", "<style>", StringComparison.Ordinal)
            .Replace("\n</style>", "</style>", StringComparison.Ordinal)
            .Trim();

    /// <summary>A text-twin board's mail, as <c>boards-text.md</c> holds it: the lines after its inbox row's preheader.</summary>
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
