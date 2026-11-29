using System.Text.RegularExpressions;
using FluentAssertions;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Domain.DataRights;
using Wombat.Domain.MultiSourceFeedback;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Email;

/// <summary>
/// T403 (flow 19, lane D): the one-off mails, each built by its own template from its board's values, against the boards.
/// The invitation (R3-I01–I03, X01), the admission (D01, D02), the three MSF mails (M01–M05), the graduation (S01), the
/// revocation (S02), the data-rights notices (R01–R05) and the reset (P01). A board whose values are all real is rendered
/// to its <c>round-3/mail-markup/R3-‹id›.html</c> exactly (whitespace between tags aside), and its text twin to the board's
/// twin (R3's, or the standing R2 twin, Spec § 1); every shape passes <see cref="MailAssert" />'s shell checks.
/// </summary>
public sealed class OneOffEmailsTests
{
    private const string Base = "https://wombat.rcl.co.za";
    private const string RegisterToken = "PLACEHOLDER-TOKEN-xxxxxxxxxxxxxxxxxxxxxxxxx";
    private static readonly string MsfToken = "PLACEHOLDER-TOKEN-" + new string('x', 41);
    private static readonly string RegisterUrl = Base + "/account/register/start?token=" + RegisterToken;
    private static readonly string RespondUrl = Base + "/msf/respond?token=" + MsfToken;
    private const string LongAddress =
        "m2-long-address-for-wrapping-checks-at-narrow-widths@paediatric-teaching-hospital-department-of-child-health.example.test";

    private static readonly DateOnly Day = new(2026, 11, 12);
    private static readonly DateOnly LastDay = new(2026, 11, 26);

    private const string Kgk = "Kgosi Kgari Teaching Hospital";
    private const string TraineeScope = "Trainee in Paediatrics / Paediatrics at " + Kgk;
    private const string TraineeAt = "Trainee at " + Kgk;
    private static readonly MsfRequester PieterSmit = new("Pieter Smit", Kgk);

    /// <summary>Every board whose values are all real: its markup and its twin are matched exactly.</summary>
    public static TheoryData<string> ExactBoards()
        => ["I01", "I02", "I03", "X01", "D01", "D02", "M01", "M03", "M04", "M05", "S01", "S02", "R01", "R02", "R03", "R04", "R05"];

    /// <summary>The boards with a text twin: R3's own, or the standing R2 twin (Spec § 1).</summary>
    public static TheoryData<string, string> Twins() => new()
    {
        { "I01", "R2-I01-txt" }, { "I02", "R2-I02-txt" }, { "I03", "R2-I03-txt" },
        { "D01", "R2-D01-txt" }, { "D02", "R2-D02-txt" },
        { "M01", "R3-M01-txt" }, { "M03", "R3-M03-txt" }, { "M04", "R3-M04-txt" }, { "M05", "R2-M05-txt" },
        { "S01", "R2-S01-txt" }, { "S02", "R2-S02-txt" },
        { "R01", "R2-R01-txt" }, { "R02", "R2-R02-txt" }, { "R03", "R2-R03-txt" }, { "R04", "R2-R04-txt" }, { "R05", "R3-R05-txt" }
    };

    public static TheoryData<string> AllShapes()
    {
        var data = new TheoryData<string>();
        foreach (var board in new[] { "I01", "I02", "I03", "X01", "D01", "D02", "M01", "M02", "M03", "M04", "M05", "S01", "S02", "R01", "R02", "R03", "R04", "R05", "P01" })
        {
            data.Add(board);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(ExactBoards))]
    public void TheHtml_IsTheBoardsMarkup(string board)
    {
        var expected = File.ReadAllText(Design("round-3", "mail-markup", $"R3-{board}.html"));

        Normalise(StyleAndBody(Mail(board).HtmlBody)).Should().Be(Normalise(expected), $"the template draws R3-{board}'s markup");
    }

    [Theory]
    [MemberData(nameof(Twins))]
    public void TheTextTwin_IsTheBoardsTwin(string board, string twin)
    {
        var round = twin.StartsWith("R2", StringComparison.Ordinal) ? "round-2" : "round-3";

        Mail(board).TextBody.TrimEnd('\n').Should().Be(BoardTwin(round, $"{twin}.dc.html"), $"the twin is {twin} (S11, N5)");
    }

    [Theory]
    [MemberData(nameof(AllShapes))]
    public void EveryShape_PassesTheShellChecks_AndLinksOnTheBaseUrl(string board)
    {
        var mail = Mail(board);

        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
        if (board != "P01")
        {
            MailAssert.LinksAbsolute(mail, Base);
        }
    }

    [Theory]
    [MemberData(nameof(ExactBoards))]
    public void EveryExactShape_HasTheBoardsSubjectAndPreheader(string board)
    {
        var mail = Mail(board);
        var (subject, preheader) = InboxRow(board == "X01" ? "R3-X01" : $"R3-{board}");

        mail.Subject.Should().Be(subject);
        MailAssert.Preheader(mail.HtmlBody).Should().Be(preheader);
    }

    /// <summary>R3-P01's button and copy box carry no href (dsS5: T340's route does not exist): the rest is the markup.</summary>
    /// <summary>
    /// Build review pages N6: an account with no name is greeted by no line at all, never "Dear ,"; the rest of the mail
    /// stands.
    /// </summary>
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void AGraduateWithNoName_IsGreetedByNoLine(string name)
    {
        var mail = GraduationEmail.Build("molefe@kgk.wombat.local", name, "Paediatric EPA Curriculum", Day, Base + "/portfolio/progress");

        mail.TextBody.Should().NotContain("Dear").And.Contain("Congratulations on completing your training programme");
        mail.HtmlBody.Should().NotContain("Dear");
        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
        EmailWords.Greeting("Hi", null).Should().BeNull();
        EmailWords.Greeting("Hi", " Thandi ").Should().Be("Hi Thandi,");
    }

    [Fact]
    public void TheReset_IsTheBoardsMarkup_ButTheRouteItLeavesToT340()
    {
        var expected = File.ReadAllText(Design("round-3", "mail-markup", "R3-P01.html"));

        Normalise(WithoutHrefs(StyleAndBody(Mail("P01").HtmlBody))).Should().Be(Normalise(WithoutHrefs(expected)));
        Mail("P01").TextBody.TrimEnd('\n').Should().Be(BoardTwin("round-2", "R2-P01-txt.dc.html"));
    }

    // ─── the invitation (Q14, T1, T6, T7) ────────────────────────────────────

    [Fact]
    public void TheInvitation_NamesNobody_WhenNoInviterIsGiven()
    {
        var mail = Mail("I02");

        mail.TextBody.Should().Contain("You are invited to Wombat as College admin at College of Paediatricians of South Africa.")
            .And.Contain("You got this email because kruger@cmsa.wombat.local was invited to Wombat.")
            .And.NotContain("Questions about this invitation");
    }

    [Fact]
    public void TheResend_SaysTheLinkIsNew_AndStillNamesTheInviter()
    {
        var mail = Mail("I03");

        mail.Subject.Should().Be("Your new Wombat invitation link: " + TraineeAt);
        mail.TextBody.Should().Contain("This is a new link. It replaces the link in the earlier email, which no longer works.")
            .And.Contain("Questions about this invitation: ask Nolwazi Mbatha.");
        mail.DeliveryKey.Should().Be("invitation-key");
        mail.Tags.Should().Equal("invitation");
    }

    // ─── the MSF mails (K15, K15 c, K18, T7, T13) ────────────────────────────

    [Fact]
    public void TheLearnersRequest_AsksAboutTheTeaching_AndPoolsTheAnswers()
    {
        var mail = Mail("M02");

        mail.Subject.Should().Be("Feedback request: Pieter du Plessis (Learner feedback (interim questionnaire), 2026-11-12 to 2026-11-26)");
        mail.TextBody.Should().Contain(
                "Pieter Smit at Kgosi Kgari Teaching Hospital asks for your feedback on the teaching of Pieter du Plessis, a trainee who has taught you.")
            .And.Contain("together with the other learners’ feedback.")
            .And.Contain("Questionnaire: Learner feedback (interim questionnaire)");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("Pieter Smit asks for your feedback on Pieter du Plessis by 2026-11-26.");
    }

    [Fact]
    public void ACreatorWithNoInstitution_IsNamedWithoutAnAt()
    {
        var mail = MsfInvitationEmail.Build(MsfContent() with { Requester = new MsfRequester("Pieter Smit", null) });

        mail.TextBody.Should().Contain("Pieter Smit asks for your multi-source feedback on Lerato Molefe, a trainee you have worked with.")
            .And.Contain("Questions about this request: ask Pieter Smit.")
            .And.NotContain(" at Kgosi");
    }

    [Fact]
    public void ACreatorWhoCannotBeNamed_IsACoordinator_AndNoOneIsAsked()
    {
        foreach (var mail in new[]
                 {
                     MsfInvitationEmail.Build(MsfContent() with { Requester = MsfRequester.Unnamed }),
                     MsfInvitationEmail.Build(MsfContent() with { Requester = null })
                 })
        {
            mail.TextBody.Should().Contain("A coordinator asks for your multi-source feedback on Lerato Molefe, a trainee you have worked with.")
                .And.Contain("You got this email because a coordinator added this address to a feedback request about Lerato Molefe. If you did not expect it, ignore it: no answer is recorded unless you respond.")
                .And.NotContain("Questions about this request");
            MailAssert.Preheader(mail.HtmlBody).Should().Be("A coordinator asks for your feedback on Lerato Molefe by 2026-11-26.");
        }

        var reminder = MsfExpiryReminderEmail.Build(MsfContent() with { Requester = MsfRequester.Unnamed, EarlierLinkWorks = true });
        reminder.TextBody.Should().StartWith("Your feedback on Lerato Molefe is due\n\nA coordinator asked for your feedback on Lerato Molefe,")
            .And.NotContain("Questions about this request");
    }

    [Fact]
    public void TheReminder_SaysTheEarlierLinkWorks_OnlyWhenItIsKept()
    {
        const string sentence = "Use this link. If you have already started with the link in an earlier email, that one also works until 2026-11-26.";

        Mail("M04").TextBody.Should().Contain(sentence);
        MsfExpiryReminderEmail.Build(MsfContent() with { Requester = PieterSmit, EarlierLinkWorks = false })
            .TextBody.Should().NotContain(sentence).And.NotContain("Both links");
    }

    [Fact]
    public void TheMsfMails_KeepTheirKeysAndTags()
    {
        Mail("M01").DeliveryKey.Should().Be("msf-key");
        Mail("M01").Tags.Should().Equal("msf-invite", "campaign:1");
        Mail("M03").DeliveryKey.Should().Be("msf-key");
        Mail("M04").DeliveryKey.Should().Be("msf-key");
        Mail("M04").Tags.Should().Equal("nudge", "msf-expiry", "campaign:1");
        Mail("M05").Tags.Should().Equal("msf", "released");
    }

    [Fact]
    public void TheRelease_WithNoReleaser_EndsAtTheDay()
        => MsfReportReleasedEmail.Build("molefe@kgk.wombat.local", "Default MSF", MsfTemplateKind.Msf, Day, null, Base + "/msf/my-reports/1")
            .TextBody.Should().Contain("Your multi-source feedback report, Default MSF, was released to you on 2026-11-12.\n");

    // ─── the revocation and the graduation ───────────────────────────────────

    [Fact]
    public void TheRevocation_WithNoReviser_NamesNobody_AndNeverTheReason()
    {
        var mail = EntrustmentDecisionRevokedEmail.Build(
            "dlamini@kgk.wombat.local", "PAED-002", "Managing common paediatric presentations", "3b", Day, null,
            Base + "/portfolio/authorisations");

        mail.TextBody.Should().Contain("One of your STARs was revoked on 2026-11-12. It is no longer in force.");
        MailAssert.Preheader(mail.HtmlBody).Should().Be("It was revoked on 2026-11-12. It is no longer in force.");
        mail.Tags.Should().Equal("entrustment", "revoked");
    }

    // ─── data rights (T18, K13, K16) ─────────────────────────────────────────

    [Theory]
    [InlineData(DataRightsRequestType.Access, DataRightsNoticeOutcome.Approved, "Your Access request was approved",
        "Approved on 2026-11-12. Download your data on My data rights.", "Read the answer, and download your data, on My data rights.")]
    [InlineData(DataRightsRequestType.Export, DataRightsNoticeOutcome.Approved, "Your Export request was approved",
        "Approved on 2026-11-12. Download your data on My data rights.", "Read the answer, and download your data, on My data rights.")]
    [InlineData(DataRightsRequestType.Objection, DataRightsNoticeOutcome.Approved, "Your Objection request was approved",
        "Approved on 2026-11-12. Read the answer on My data rights.", "Read the answer on My data rights.")]
    [InlineData(DataRightsRequestType.Rectification, DataRightsNoticeOutcome.Approved, "Your Rectification request was approved",
        "Approved on 2026-11-12. It is being corrected.", "It is being corrected. You will be emailed again when it is complete; read the answer on My data rights.")]
    [InlineData(DataRightsRequestType.Access, DataRightsNoticeOutcome.Rejected, "Your Access request was rejected",
        "Rejected on 2026-11-12. Read the answer on My data rights.", "Read the answer on My data rights.")]
    [InlineData(DataRightsRequestType.Export, DataRightsNoticeOutcome.Rejected, "Your Export request was rejected",
        "Rejected on 2026-11-12. Read the answer on My data rights.", "Read the answer on My data rights.")]
    [InlineData(DataRightsRequestType.Objection, DataRightsNoticeOutcome.Rejected, "Your Objection request was rejected",
        "Rejected on 2026-11-12. Read the answer on My data rights.", "Read the answer on My data rights.")]
    [InlineData(DataRightsRequestType.Erasure, DataRightsNoticeOutcome.Rejected, "Your Erasure request was rejected",
        "Rejected on 2026-11-12. Read the answer on My data rights.", "Read the answer on My data rights.")]
    [InlineData(DataRightsRequestType.Rectification, DataRightsNoticeOutcome.Completed, "Your Rectification request is complete",
        "Completed on 2026-11-12. Read what was corrected on My data rights.", "Read what was corrected on My data rights.")]
    [InlineData(DataRightsRequestType.Erasure, DataRightsNoticeOutcome.Erased, "Your personal data has been erased from Wombat",
        "Your account is closed. Your training records are kept under a name that identifies nobody.",
        "Your account is closed, and you can no longer sign in. Your training records are kept under a name that identifies nobody.")]
    public void EachDataRightsNotice_SaysItsTypeAndOutcome_AndDownloadOnlyForAccessAndExport(
        DataRightsRequestType type, DataRightsNoticeOutcome outcome, string subject, string preheader, string closing)
    {
        var mail = DataRightsDecisionEmail.Build("mahlangu@kgk.wombat.local", type, outcome, Day, Base + "/account/data-rights");

        mail.Subject.Should().Be(subject);
        MailAssert.Preheader(mail.HtmlBody).Should().Be(preheader);
        mail.TextBody.Should().Contain(closing).And.NotContain("has been decided");
        mail.TextBody.Contains("download", StringComparison.OrdinalIgnoreCase).Should().Be(
            outcome == DataRightsNoticeOutcome.Approved && type is DataRightsRequestType.Access or DataRightsRequestType.Export);
        mail.Tags.Should().Equal("data-rights", outcome.ToString().ToLowerInvariant());
        MailAssert.Shell(mail);
        MailAssert.TwinsAgree(mail);
    }

    // ─── no free text (T101, D58) ────────────────────────────────────────────

    [Fact]
    public void NoOneOffMail_HoldsTheFreeTextItsSenderHolds()
    {
        // What the senders hold and never pass: a revocation's reason, a data-rights decision note, the request's own text.
        foreach (var board in new[] { "S02", "R01", "R02", "R03", "R04", "R05", "M05", "S01", "D01" })
        {
            MailAssert.HoldsNone(Mail(board),
                "Assessed below the level on review of the logbook",
                "Declined: the record is accurate as it stands",
                "Please correct my surname, it is misspelt");
        }
    }

    // ─── the boards' values ──────────────────────────────────────────────────

    private static EmailMessage Mail(string board) => board switch
    {
        "I01" => InvitationEmail.Build("molefe@kgk.wombat.local", TraineeScope, TraineeAt, "Nolwazi Mbatha", RegisterUrl, LastDay, "invitation-key"),
        "I02" => InvitationEmail.Build(
            "kruger@cmsa.wombat.local",
            "College admin at College of Paediatricians of South Africa",
            "College admin at College of Paediatricians of South Africa",
            null, RegisterUrl, LastDay, "invitation-key"),
        "I03" => InvitationEmail.Build("duplessis@kgk.wombat.local", TraineeScope, TraineeAt, "Nolwazi Mbatha", RegisterUrl, LastDay, "invitation-key", resend: true),
        "X01" => InvitationEmail.Build(LongAddress, TraineeScope, TraineeAt, "Nolwazi Mbatha", RegisterUrl, LastDay, "invitation-key"),
        "D01" => AdmissionEmail.Build("molefe@kgk.wombat.local", "Paediatric EPA Curriculum", "11.1", 4, new DateOnly(2023, 1, 15), Base + "/account/login"),
        "D02" => AdmissionEmail.Build("registrar@kgk.wombat.local", "Paediatric EPA Curriculum", "11.1", null, new DateOnly(2027, 1, 15), Base + "/account/login"),
        "M01" => MsfInvitationEmail.Build(MsfContent() with { Requester = PieterSmit }),
        "M02" => MsfInvitationEmail.Build(MsfContent() with
        {
            TraineeName = "Pieter du Plessis",
            TemplateName = "Learner feedback (interim questionnaire)",
            Kind = MsfTemplateKind.LearnerFeedback,
            Requester = PieterSmit
        }),
        "M03" => MsfInvitationEmail.Build(MsfContent() with { RespondentEmail = "lindiwe.khoza@kgk.wombat.local", Requester = PieterSmit, IsResend = true }),
        "M04" => MsfExpiryReminderEmail.Build(MsfContent() with { RespondentEmail = "lindiwe.khoza@kgk.wombat.local", Requester = PieterSmit, EarlierLinkWorks = true }),
        "M05" => MsfReportReleasedEmail.Build("molefe@kgk.wombat.local", "Default MSF", MsfTemplateKind.Msf, Day, "Pieter Smit", Base + "/msf/my-reports/1"),
        "S01" => GraduationEmail.Build("molefe@kgk.wombat.local", "Lerato Molefe", "Paediatric EPA Curriculum", Day, Base + "/portfolio/progress"),
        "S02" => EntrustmentDecisionRevokedEmail.Build(
            "dlamini@kgk.wombat.local", "PAED-002", "Managing common paediatric presentations", "3b", Day, "Refilwe Mokoena",
            Base + "/portfolio/authorisations"),
        "R01" => DataRights("dlamini@kgk.wombat.local", DataRightsRequestType.Export, DataRightsNoticeOutcome.Approved),
        "R02" => DataRights("mahlangu@kgk.wombat.local", DataRightsRequestType.Rectification, DataRightsNoticeOutcome.Rejected),
        "R03" => DataRights("mahlangu@kgk.wombat.local", DataRightsRequestType.Rectification, DataRightsNoticeOutcome.Approved),
        "R04" => DataRights("mahlangu@kgk.wombat.local", DataRightsRequestType.Rectification, DataRightsNoticeOutcome.Completed),
        "R05" => DataRights("ndlovu@kgk.wombat.local", DataRightsRequestType.Erasure, DataRightsNoticeOutcome.Erased),
        "P01" => PasswordResetEmail.Build("duplessis@kgk.wombat.local", "‹T340’s reset page›?token=" + RegisterToken),
        _ => throw new ArgumentOutOfRangeException(nameof(board), board, null)
    };

    private static EmailMessage DataRights(string to, DataRightsRequestType type, DataRightsNoticeOutcome outcome)
        => DataRightsDecisionEmail.Build(to, type, outcome, Day, Base + "/account/data-rights");

    private static MsfInvitationEmailContent MsfContent() => new(
        1,
        "kagiso.motsepe@kgk.wombat.local",
        "Lerato Molefe",
        "Default MSF",
        Day,
        LastDay,
        LastDay.AddDays(7),
        RespondUrl,
        MsfTemplateKind.Msf,
        "msf-key");

    // ─── reading the boards ──────────────────────────────────────────────────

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

    private static string WithoutHrefs(string html) => Regex.Replace(html, " href=\"[^\"]*\"", string.Empty);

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

    /// <summary>A board's inbox row: its Subject and Preheader lines.</summary>
    private static (string Subject, string Preheader) InboxRow(string board)
    {
        var lines = File.ReadAllLines(Design("round-3", "boards-text.md"));
        var start = Array.FindIndex(lines, line => line == $"######## BOARD {board}.dc.html");
        start.Should().BeGreaterThanOrEqualTo(0);
        var subject = lines.Skip(start).First(line => line.StartsWith("Subject: ", StringComparison.Ordinal))["Subject: ".Length..];
        var preheader = lines.Skip(start).First(line => line.StartsWith("Preheader: ", StringComparison.Ordinal))["Preheader: ".Length..];
        return (subject, preheader);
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
