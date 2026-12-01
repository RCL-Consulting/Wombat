using System.Text;
using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.EntrustmentDecisions;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Curricula;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T405 (flow 20, boards R3-C01–C07, X07c; Spec-3 § 9 "The certificate"): a STAR's certificate in each state, rendered with
/// the boards' own values and read back from the PDF's text layer (<see cref="PdfTextLayer" />), words and order compared.
/// The square status box with its state on the day (cdS7, dsS2, dsS3 b), Q17's line on an Active one, the statement in
/// that state's tense (csN9, csS15), the fields (csN3, cdN12), the evidence in the review's words (T26), the checking line
/// only when not in force (T18, A9), a second page past about twelve evidence lines (dsN8); no GUID, the embedded faces
/// and the same bytes twice. The read (T310: the issuing panel's institution) runs against an in-memory database.
/// </summary>
[Collection(QuestPdfRenderingCollection.Name)]
public sealed partial class EntrustmentCertificateTextLayerTests
{
    private const string BaseUrl = "https://wombat.rcl.co.za";

    private const string Footer = "Page 1 of 1 · Check this file at https://wombat.rcl.co.za/portfolio/verify with its SHA-256 Wombat";

    private const string CheckingLine =
        "To check that Wombat produced this certificate, enter its SHA-256 at https://wombat.rcl.co.za/portfolio/verify, without an account.";

    private const string Catalogue =
        "College of Paediatricians of South Africa (CPSA) · Paediatric EPA Curriculum (11.1) · CPSA Paediatric Entrustment Scale v11.1";

    private const string Level4 = "Unsupervised practice. The trainee carries the responsibility for the activity.";

    private const string Level5 = "Supervises others. The trainee carries the responsibility and can supervise juniors in the activity.";

    private static readonly DateOnly D = new(2026, 11, 29);

    static EntrustmentCertificateTextLayerTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    // ─── The boards' values ─────────────────────────────────────────────────────

    /// <summary>R3-C01: STAR #1, Active, no expiry.</summary>
    private static CertificateData Star1 => new(
        DecisionId: 1,
        TraineeName: "Lerato Molefe",
        EpaCode: "PAED-001",
        EpaTitle: "Providing paediatric emergency care to children",
        LevelLabel: "5",
        LevelDescription: Level5,
        CollegeName: "College of Paediatricians of South Africa (CPSA)",
        CurriculumName: "Paediatric EPA Curriculum (11.1)",
        ScaleName: "CPSA Paediatric Entrustment Scale v11.1",
        IssuedOn: D,
        ExpiresOn: null,
        Status: EntrustmentDecisionStatus.Active,
        Rationale: "Leads resuscitation and emergency care without prompting; ready for unsupervised practice.",
        InstitutionName: "Kgosi Kgari Teaching Hospital",
        PanelName: "Paed Annual Review Panel",
        CommitteeReviewId: 1,
        ChairName: "Thandi Zulu",
        RatifiedOnUtc: Utc(5, 33),
        RatifiedByName: "Thandi Zulu",
        Successor: null,
        RevokedOnUtc: null,
        RevokedByName: null,
        RevocationReason: null,
        Evidence:
        [
            "Mini-CEX (Paediatrics) #12 · Completed · EPA PAED-001 · rated 5 · encounter 2026-11-17 · last changed 2026-11-29 06:06 SAST",
            "Case-Based Discussion (Paediatrics) #13 · Completed · EPA PAED-001 · rated 5 · encounter 2026-11-18 · last changed 2026-11-29 06:06 SAST"
        ]);

    /// <summary>R3-C02: STAR #2, Active until 2026-12-19.</summary>
    private static CertificateData Star2 => Star1 with
    {
        DecisionId = 2,
        EpaCode = "PAED-010",
        EpaTitle = "Leading and operating within a clinical team",
        LevelLabel = "4",
        LevelDescription = Level4,
        ExpiresOn = new DateOnly(2026, 12, 19),
        Rationale = "Leads the ward round safely; one observation so far, to be confirmed at her final review.",
        Evidence =
        [
            "Direct Observation (Paediatrics) #17 · Completed · EPA PAED-010 · rated 5 · encounter 2026-11-25 · last changed 2026-11-29 06:06 SAST",
            "Multi-Source Feedback (Paediatrics) #22 · Recorded · EPA PAED-010 · no rating recorded · encounter 2026-11-29 · last changed 2026-11-29 07:17 SAST"
        ]
    };

    /// <summary>R3-C03: STAR #2, superseded by #18 at review #7.</summary>
    private static CertificateData Star2Superseded => Star2 with
    {
        Status = EntrustmentDecisionStatus.Superseded,
        Successor = new CertificateSuccessor(18, D, "PAED-010", "5", 7)
    };

    /// <summary>R3-C05: STAR #2, expired (Illustration).</summary>
    private static CertificateData Star2Expired => Star2 with { Status = EntrustmentDecisionStatus.Expired };

    /// <summary>R3-C04: STAR #5, Anele Dlamini, revoked by Refilwe Mokoena.</summary>
    private static CertificateData Star5Revoked => Star1 with
    {
        DecisionId = 5,
        TraineeName = "Anele Dlamini",
        EpaCode = "PAED-002",
        EpaTitle = "Managing common paediatric presentations",
        LevelLabel = "3b",
        LevelDescription = "Indirect supervision, reviewed on the trainee’s initiative. Supervisor available on request; the trainee decides what needs discussion and shows reliable help-seeking. Full management of the activity, supervisor informed rather than consulted.",
        Status = EntrustmentDecisionStatus.Revoked,
        Rationale = "Manages common presentations with decisions checked by the senior on call.",
        CommitteeReviewId = 2,
        RatifiedOnUtc = Utc(5, 35),
        RevokedOnUtc = Utc(5, 39),
        RevokedByName = "Refilwe Mokoena",
        RevocationReason = "Staged on evidence about PAED-001, not PAED-002; to be decided again.",
        Evidence =
        [
            "Mini-CEX (Paediatrics) #1 · Completed · EPA PAED-001 · rated 4 · encounter 2026-11-19 · last changed 2026-11-29 05:54 SAST",
            "Clinical Case Analysis (Paediatrics) #19 · Completed · EPA PAED-001 · rated 4 · encounter 2026-11-23 · last changed 2026-11-29 06:07 SAST"
        ]
    };

    /// <summary>R3-C07: STAR #17, PAED-015, the longest title; its evidence a campaign.</summary>
    private static CertificateData Star17 => Star1 with
    {
        DecisionId = 17,
        EpaCode = "PAED-015",
        EpaTitle = "Teaching and applying evidence-based care responsibly and ethically in clinical decision-making and research",
        LevelLabel = "4",
        LevelDescription = Level4,
        Rationale = "Entrusted at the exit level on the programme evidence; ready for unsupervised practice.",
        CommitteeReviewId = 7,
        RatifiedOnUtc = Utc(6, 2),
        Evidence = ["Default MSF #1 · Released · 8 responses · closed 2026-11-29 · evidence recorded for PAED-010 and PAED-012, one activity each"]
    };

    // ─── Each state, the sheet's words in order ──────────────────────────────────

    [Fact]
    public async Task C01_Active_NoExpiry()
    {
        var page = await SinglePageAsync(Star1);

        InOrder(page,
            "Kgosi Kgari Teaching Hospital",
            "Statement of Awarded Responsibility",
            "STAR #1",
            "Active",
            "In force from 2026-11-29, with no expiry, as issued.",
            "Later changes are not shown here; check the file to see its status now.",
            "What this statement says",
            "As issued on 2026-11-29, Kgosi Kgari Teaching Hospital certifies that Lerato Molefe is entrusted with PAED-001, Providing paediatric emergency care to children, at level 5, with no expiry.",
            "Trainee", "Lerato Molefe",
            "EPA", "PAED-001 · Providing paediatric emergency care to children",
            "Level", "5", Level5,
            "EPAs and entrustment scale", Catalogue,
            "Issued", "2026-11-29",
            "Expires", "No expiry",
            "Issued by", "Kgosi Kgari Teaching Hospital · Paed Annual Review Panel · committee review #1",
            "Ratified", "2026-11-29 at 07:33 SAST by Thandi Zulu (chair)",
            "Rationale", "Leads resuscitation and emergency care without prompting; ready for unsupervised practice.",
            "Evidence",
            "Mini-CEX (Paediatrics) #12 · Completed · EPA PAED-001 · rated 5 · encounter 2026-11-17 · last changed 2026-11-29 06:06 SAST",
            "Case-Based Discussion (Paediatrics) #13 · Completed · EPA PAED-001 · rated 5 · encounter 2026-11-18 · last changed 2026-11-29 06:06 SAST",
            Footer);
        page.Should().NotContain("To check that", "an Active certificate has no checking line (T18)");
        page.Should().NotContain("Decision #").And.NotContain("This certifies").And.NotContain("Chair signature");
    }

    [Fact]
    public async Task C02_Active_WithAnExpiry()
    {
        var page = await SinglePageAsync(Star2);

        InOrder(page,
            "STAR #2",
            "Active",
            "In force from 2026-11-29 until 2026-12-19, its last day, as issued.",
            "Later changes are not shown here; check the file to see its status now.",
            "As issued on 2026-11-29, Kgosi Kgari Teaching Hospital certifies that Lerato Molefe is entrusted with PAED-010, Leading and operating within a clinical team, at level 4, until 2026-12-19, its last day.",
            "Level", "4", Level4,
            "Expires", "2026-12-19",
            "Issued by",
            "Multi-Source Feedback (Paediatrics) #22 · Recorded · EPA PAED-010 · no rating recorded · encounter 2026-11-29 · last changed 2026-11-29 07:17 SAST",
            Footer);
        page.Should().NotContain("To check that");
    }

    [Fact]
    public async Task C03_Superseded()
    {
        var page = await SinglePageAsync(Star2Superseded);

        InOrder(page,
            "STAR #2",
            "Superseded · no longer in force",
            "Superseded by STAR #18, issued 2026-11-29: PAED-010 at level 5, at committee review #7.",
            "This statement no longer authorises anything.",
            "What this statement says",
            "This statement recorded that Lerato Molefe was entrusted with PAED-010, Leading and operating within a clinical team, at level 4 from 2026-11-29 until 2026-12-19, its last day. It was superseded and no longer authorises anything.",
            "Expires", "Would have expired 2026-12-19",
            "Ratified", "2026-11-29 at 07:33 SAST by Thandi Zulu (chair)",
            "Evidence",
            CheckingLine,
            Footer);
    }

    [Fact]
    public async Task C04_Revoked()
    {
        var page = await SinglePageAsync(Star5Revoked);

        InOrder(page,
            "STAR #5",
            "Revoked · no longer in force",
            "Revoked on 2026-11-29 at 07:39 SAST by Refilwe Mokoena.",
            "Reason: Staged on evidence about PAED-001, not PAED-002; to be decided again.",
            "This statement no longer authorises anything.",
            "This statement recorded the committee’s decision to entrust Anele Dlamini with PAED-002, Managing common paediatric presentations, at level 3b from 2026-11-29, with no expiry; it was revoked on 2026-11-29 and no longer authorises anything.",
            "Trainee", "Anele Dlamini",
            "Expires", "No expiry",
            "Issued by", "Kgosi Kgari Teaching Hospital · Paed Annual Review Panel · committee review #2",
            "Ratified", "2026-11-29 at 07:35 SAST by Thandi Zulu (chair)",
            "Clinical Case Analysis (Paediatrics) #19 · Completed · EPA PAED-001 · rated 4 · encounter 2026-11-23 · last changed 2026-11-29 06:07 SAST",
            CheckingLine,
            Footer);
    }

    [Fact]
    public async Task C05_Expired()
    {
        var page = await SinglePageAsync(Star2Expired);

        InOrder(page,
            "Expired · no longer in force",
            "Its expiry date, 2026-12-19, passed.",
            "This statement no longer authorises anything.",
            "This statement recorded that Lerato Molefe was entrusted with PAED-010, Leading and operating within a clinical team, at level 4 from 2026-11-29 until 2026-12-19, its last day. It expired and no longer authorises anything.",
            "Expires", "2026-12-19",
            CheckingLine,
            Footer);
        page.Should().NotContain("Would have expired", "an expired STAR did expire (cdN12)");
    }

    [Fact]
    public async Task C07_TheLongestTitle_AndACampaign()
    {
        var page = await SinglePageAsync(Star17);

        InOrder(page,
            "As issued on 2026-11-29, Kgosi Kgari Teaching Hospital certifies that Lerato Molefe is entrusted with PAED-015, Teaching and applying evidence-based care responsibly and ethically in clinical decision-making and research, at level 4, with no expiry.",
            "EPA", "PAED-015 · Teaching and applying evidence-based care responsibly and ethically in clinical decision-making and research",
            "Issued by", "Kgosi Kgari Teaching Hospital · Paed Annual Review Panel · committee review #7",
            "Ratified", "2026-11-29 at 08:02 SAST by Thandi Zulu (chair)",
            "Default MSF #1 · Released · 8 responses · closed 2026-11-29 · evidence recorded for PAED-010 and PAED-012, one activity each",
            Footer);
    }

    /// <summary>R3-X07c: a 100 + 100-character name wraps in the statement and in the Trainee field; one page still.</summary>
    [Fact]
    public async Task X07c_ALongName_WrapsAndStaysOnOnePage()
    {
        var name = string.Concat(Enumerable.Repeat("Abcdefghij", 10)) + " " + string.Concat(Enumerable.Repeat("Klmnopqrst", 10));
        var page = await SinglePageAsync(Star17 with { TraineeName = name });

        InOrder(page,
            "Active",
            $"As issued on 2026-11-29, Kgosi Kgari Teaching Hospital certifies that {name} is entrusted with PAED-015",
            "Trainee", name,
            "EPA", Footer);
    }

    /// <summary>csN9, csS15, M2: only an Active certificate certifies, or says anyone is entrusted.</summary>
    [Theory]
    [InlineData(EntrustmentDecisionStatus.Superseded)]
    [InlineData(EntrustmentDecisionStatus.Revoked)]
    [InlineData(EntrustmentDecisionStatus.Expired)]
    public async Task NoStateButActive_CertifiesOrSaysIsEntrustedWith(EntrustmentDecisionStatus status)
    {
        var data = status switch
        {
            EntrustmentDecisionStatus.Superseded => Star2Superseded,
            EntrustmentDecisionStatus.Revoked => Star5Revoked,
            _ => Star2Expired
        };

        var page = await SinglePageAsync(data);

        page.Should().NotContain("certifies").And.NotContain("is entrusted with").And.NotContain("Later changes are not shown");
        page.Should().Contain("no longer in force").And.Contain(CheckingLine);
    }

    /// <summary>dsN8: thirteen evidence lines run onto a second page under "Evidence (continued)", "Page 1 of 2".</summary>
    [Fact]
    public async Task ThirteenEvidenceLines_RunOntoASecondPage()
    {
        var lines = Enumerable.Range(1, 13)
            .Select(n => $"Mini-CEX (Paediatrics) #{n} · Completed · EPA PAED-001 · rated 5 · encounter 2026-11-{n:00} · last changed 2026-11-29 06:06 SAST")
            .ToArray();
        var pdf = await EntrustmentCertificatePdfService.RenderAsync(Star2Superseded with { Evidence = lines }, BaseUrl, CancellationToken.None);

        var pages = PdfTextLayer.Pages(pdf).Select(Flat).ToArray();
        pages.Should().HaveCount(2);
        pages[0].Should().Contain("Page 1 of 2").And.Contain("Mini-CEX (Paediatrics) #1 ").And.NotContain("Evidence (continued)");
        pages[1].Should().Contain("Evidence (continued)").And.Contain("Page 2 of 2").And.Contain("Mini-CEX (Paediatrics) #13 ");
        pages[1].Should().Contain(CheckingLine, "the checking line closes the last page");
        foreach (var n in Enumerable.Range(1, 13))
        {
            pages.Count(page => page.Contains($"Mini-CEX (Paediatrics) #{n} ·", StringComparison.Ordinal)).Should().Be(1, "line {0} prints once", n);
        }
    }

    [Fact]
    public async Task EveryState_NoGuid_TheEmbeddedFaces_TheSameBytes_AndItsTitle()
    {
        foreach (var data in new[] { Star1, Star2, Star2Superseded, Star5Revoked, Star2Expired, Star17 })
        {
            var pdf = await PdfAssert.SameBytes(() => EntrustmentCertificatePdfService.RenderAsync(data, BaseUrl, CancellationToken.None));

            var pages = PdfTextLayer.Pages(pdf);
            PdfAssert.NoGuid(pages);
            string.Concat(pages).Should().NotContain("\0").And.NotContain("�");
            PdfAssert.FontsAre(pdf);
            Encoding.Latin1.GetString(pdf).Should().NotContain("Lato");
            PdfAssert.Lang(pdf).Should().Be("en-ZA");
            PdfAssert.Title(pdf).Should().Be($"{data.TraineeName} · STAR #{data.DecisionId} · {data.EpaCode} at level {data.LevelLabel}",
                "the title names the STAR, never its status (T21)");
        }
    }

    /// <summary>
    /// Spec-2 § 8, G06–G11: each state's word and bar in its colour (the pairs are <see cref="PdfPaletteTests" />'s); the
    /// differing word first (dsS3 b), since in grey the three colours fall within 12 levels of each other.
    /// </summary>
    [Theory]
    [InlineData(EntrustmentDecisionStatus.Active, PdfPalette.Success, "Active", null)]
    [InlineData(EntrustmentDecisionStatus.Superseded, PdfPalette.Warning, "Superseded", "· no longer in force")]
    [InlineData(EntrustmentDecisionStatus.Revoked, PdfPalette.Danger, "Revoked", "· no longer in force")]
    [InlineData(EntrustmentDecisionStatus.Expired, PdfPalette.Warning, "Expired", "· no longer in force")]
    public void EachState_HasItsColour_AndItsWordFirst(EntrustmentDecisionStatus status, string colour, string word, string? after)
    {
        CertificateWords.Colour(status).Should().Be(colour);
        CertificateWords.WordLine(status).Should().Be((word, after));
    }

    /// <summary>T22: with no base URL configured, the checking line names the Verify page in words.</summary>
    [Fact]
    public async Task NoBaseUrl_NamesTheVerifyPageInWords()
    {
        var page = Flat(PdfTextLayer.Pages(await EntrustmentCertificatePdfService.RenderAsync(Star2Expired, null, CancellationToken.None)).Single());

        InOrder(page,
            "To check that Wombat produced this certificate, enter its SHA-256 at Wombat’s Verify portfolio export page (/portfolio/verify), without an account.");
    }

    // ─── The read ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Q1, T310: the issuer is the institution of the panel that issued the STAR, whichever programme the trainee is on
    /// now, and whichever of her profiles was written first.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TheIssuer_IsTheIssuingPanelsInstitution_NotTheTraineesProfile(bool panelInstitutionsProfileFirst)
    {
        var text = await FromDatabaseAsync(db =>
        {
            var profiles = new[] { Profile(id: 1, institutionId: 1), Profile(id: 2, institutionId: 2) };
            db.Set<TraineeProfile>().AddRange(panelInstitutionsProfileFirst ? profiles : profiles.Reverse());
        });

        InOrder(text,
            "Kgosi Kgari Teaching Hospital",
            "Statement of Awarded Responsibility",
            "As issued on 2026-11-29, Kgosi Kgari Teaching Hospital certifies",
            "Kgosi Kgari Teaching Hospital · Paed Annual Review Panel · committee review #7");
        text.Should().NotContain("Moved Elsewhere Hospital");
    }

    /// <summary>T310 the other way: the trainee's only programme is elsewhere; the panel's institution still issues it.</summary>
    [Fact]
    public async Task TheIssuer_IsThePanelsInstitution_WhenTheTraineeHasMovedAway()
    {
        var text = await FromDatabaseAsync(db => db.Set<TraineeProfile>().Add(Profile(id: 1, institutionId: 2)));

        text.Should().Contain("Kgosi Kgari Teaching Hospital certifies").And.NotContain("Moved Elsewhere Hospital");
    }

    /// <summary>
    /// T405's render sweep: a new version of the curriculum that takes effect on the issue day is in force that day too, but
    /// the STAR was given under the trainee's own programme, so "EPAs and entrustment scale" names hers (the replay's Act A
    /// publishes 11.2 effective on <c>D</c>, the day every STAR of the story is issued; the certificate printed 11.2).
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TheCurriculum_IsTheTraineesOwn_WhenANewVersionTakesEffectOnTheIssueDay(bool traineeHasAProfile)
    {
        var text = await FromDatabaseAsync(db =>
        {
            db.Set<Curriculum>().Add(new Curriculum
            {
                Id = 4, SubSpecialityId = 1, Name = "Paediatric EPA Curriculum", Version = "11.2", EffectiveFrom = D
            });
            db.Set<CurriculumItem>().Add(new CurriculumItem { Id = 4, CurriculumId = 4, EpaId = 10 });
            if (traineeHasAProfile)
            {
                db.Set<TraineeProfile>().Add(Profile(id: 1, institutionId: 1));
            }
        });

        // With no profile, the latest to take effect stands, as before.
        Whitespace().Replace(text, string.Empty).Should().Contain(
            traineeHasAProfile ? "PaediatricEPACurriculum(11.1)" : "PaediatricEPACurriculum(11.2)");
    }

    /// <summary>
    /// CR-2: with no curriculum in force on the issue day, the trainee's own that lists the EPA wins over the lowest id, as it
    /// does among those in force.
    /// </summary>
    [Fact]
    public async Task TheCurriculum_IsTheTraineesOwn_WhenNoneIsInForceOnTheIssueDay()
    {
        var text = await FromDatabaseAsync(db =>
        {
            db.Set<Curriculum>().Local.Single(c => c.Id == 1).EffectiveTo = D.AddDays(-1);
            db.Set<Curriculum>().Add(new Curriculum
            {
                Id = 4, SubSpecialityId = 1, Name = "Paediatric EPA Curriculum", Version = "11.0",
                EffectiveFrom = new DateOnly(2024, 1, 1), EffectiveTo = new DateOnly(2025, 12, 31)
            });
            db.Set<CurriculumItem>().Add(new CurriculumItem { Id = 4, CurriculumId = 4, EpaId = 10 });
            var profile = Profile(id: 1, institutionId: 1);
            profile.CurriculumId = 4;
            db.Set<TraineeProfile>().Add(profile);
        });

        Whitespace().Replace(text, string.Empty).Should().Contain("PaediatricEPACurriculum(11.0)")
            .And.NotContain("PaediatricEPACurriculum(11.1)");
    }

    /// <summary>The read: names, never ids; the College, curriculum and scale; the ratification; the evidence's order.</summary>
    [Fact]
    public async Task TheRead_NamesEveryone_AndPrintsTheCatalogueAndTheRatification()
    {
        var text = await FromDatabaseAsync(_ => { });

        InOrder(text,
            "STAR #",
            "Active",
            "Trainee", "Lerato Molefe",
            "EPAs and entrustment scale", Catalogue,
            "Ratified", "2026-11-29 at 08:02 SAST by Thandi Zulu (chair)",
            "Evidence",
            "Direct Observation (Paediatrics) #17 · Completed",
            "Default MSF #1 · Released");
        text.Should().NotContain("trainee-1").And.NotContain("chair-1");
    }

    /// <summary>cdS7: an Active STAR whose expiry has passed reads Expired on the day, before the job marks it.</summary>
    [Fact]
    public async Task AnActiveStarPastItsExpiry_ReadsExpired_BeforeTheJob()
    {
        var text = await FromDatabaseAsync(_ => { }, expiresOn: new DateOnly(2026, 12, 19), today: new DateOnly(2026, 12, 20));

        InOrder(text, "Expired · no longer in force", "Its expiry date, 2026-12-19, passed.");
        text.Should().NotContain("certifies");
    }

    /// <summary>The revoker by name, never by id (T324), and the day on the South African calendar (22:30 UTC is tomorrow).</summary>
    [Fact]
    public async Task ARevokedStar_NamesItsReviser_OnTheSouthAfricanClock()
    {
        var text = await FromDatabaseAsync(_ => { }, revokeAt: new DateTime(2026, 11, 29, 22, 30, 0, DateTimeKind.Utc));

        InOrder(text,
            "Revoked on 2026-11-30 at 00:30 SAST by Refilwe Mokoena.",
            "Reason: Staged on evidence about another EPA.",
            "it was revoked on 2026-11-30 and no longer authorises anything.");
        text.Should().NotContain("admin-7");
    }

    /// <summary>A superseded STAR names its successor's number, day, EPA, level and review, read from the successor.</summary>
    [Fact]
    public async Task ASupersededStar_NamesItsSuccessor()
    {
        var text = await FromDatabaseAsync(_ => { }, expiresOn: new DateOnly(2026, 12, 19), supersede: true);

        InOrder(text, "Superseded · no longer in force");
        Whitespace().Replace(text, string.Empty).Should().MatchRegex(
            @"SupersededbySTAR#\d+,issued2026-11-30:PAED-010atlevel5,atcommitteereview#7\.");
        InOrder(text, "Would have expired 2026-12-19");
    }

    private static async Task<string> FromDatabaseAsync(
        Action<ApplicationDbContext> addProfiles,
        DateOnly? expiresOn = null,
        DateOnly? today = null,
        DateTime? revokeAt = null,
        bool supersede = false)
    {
        await using var db = new ApplicationDbContext(
            new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        db.Set<WombatIdentityUser>().Add(new WombatIdentityUser { Id = "trainee-1", FirstName = "Lerato", LastName = "Molefe" });
        db.Set<WombatIdentityUser>().Add(new WombatIdentityUser { Id = "chair-1", FirstName = "Thandi", LastName = "Zulu" });
        db.Set<WombatIdentityUser>().Add(new WombatIdentityUser { Id = "admin-7", FirstName = "Refilwe", LastName = "Mokoena" });
        db.Set<Institution>().Add(new Institution { Id = 1, Name = "Kgosi Kgari Teaching Hospital", ShortCode = "KGK" });
        db.Set<Institution>().Add(new Institution { Id = 2, Name = "Moved Elsewhere Hospital", ShortCode = "MEH" });
        db.Set<College>().Add(new College { Id = 1, Name = "College of Paediatricians of South Africa", ShortCode = "CPSA" });
        db.Set<Speciality>().Add(new Speciality { Id = 1, CollegeId = 1, Name = "Paediatrics" });
        db.Set<SubSpeciality>().Add(new SubSpeciality { Id = 1, SpecialityId = 1, Name = "Paediatrics" });
        db.Set<Curriculum>().Add(new Curriculum
        {
            Id = 1, SubSpecialityId = 1, Name = "Paediatric EPA Curriculum", Version = "11.1", EffectiveFrom = new DateOnly(2026, 1, 1)
        });
        db.Set<CurriculumItem>().Add(new CurriculumItem { Id = 1, CurriculumId = 1, EpaId = 10 });
        db.Set<EntrustmentScale>().Add(new EntrustmentScale { Id = 2, Name = "CPSA Paediatric Entrustment Scale v11.1" });
        db.Set<EntrustmentLevel>().Add(new EntrustmentLevel { Id = 8, ScaleId = 2, Order = 6, Label = "4", Description = Level4 });
        db.Set<EntrustmentLevel>().Add(new EntrustmentLevel { Id = 9, ScaleId = 2, Order = 7, Label = "5", Description = Level5 });
        db.Set<Epa>().Add(new Epa { Id = 10, SubSpecialityId = 1, Code = "PAED-010", Title = "Leading and operating within a clinical team", IsActive = true });
        db.Set<DecisionPanel>().Add(new DecisionPanel { Id = 1, Name = "Paed Annual Review Panel", InstitutionId = 1 });
        var review = new CommitteeReview { AcademicYear = 2026, Semester = 2, Id = 7, TraineeUserId = "trainee-1", PanelId = 1 };
        db.Set<CommitteeReview>().Add(review);
        addProfiles(db);
        await db.SaveChangesAsync();
        db.Entry(review).Property(r => r.RatifiedOn).CurrentValue = new DateTime(2026, 11, 29, 6, 2, 0, DateTimeKind.Utc);
        db.Entry(review).Property(r => r.RatifiedByUserId).CurrentValue = "chair-1";

        var decision = EntrustmentDecision.Issue(
            "trainee-1", epaId: 10, authorisedLevelId: 8, issuedOn: D, expiresOn: expiresOn,
            committeeReviewId: 7, chairUserId: "chair-1", rationale: "Leads the ward round safely.",
            evidenceLinks:
            [
                // The campaign first: the certificate's order is the source's kind, then the line's id, never insertion.
                EntrustmentEvidenceLink.FromSnapshot(new CommitteeEvidence
                {
                    Id = 2,
                    SourceType = CommitteeEvidenceSourceType.MsfCampaign,
                    MsfCampaignId = 1,
                    SourceLabel = "Default MSF #1",
                    Summary = "Released · 8 responses · closed 2026-11-29 · evidence recorded for PAED-010, one activity each"
                }),
                EntrustmentEvidenceLink.FromSnapshot(new CommitteeEvidence
                {
                    Id = 1,
                    SourceType = CommitteeEvidenceSourceType.Activity,
                    ActivityId = 17,
                    SourceLabel = "Direct Observation (Paediatrics) #17",
                    Summary = "Completed · EPA PAED-010 · rated 5 · encounter 2026-11-25 · last changed 2026-11-29 06:06 SAST"
                })
            ]);
        db.Set<EntrustmentDecision>().Add(decision);
        await db.SaveChangesAsync();

        if (revokeAt is { } at)
        {
            decision.Revoke("Staged on evidence about another EPA.", "admin-7", at);
        }

        if (supersede)
        {
            var successor = EntrustmentDecision.Issue(
                "trainee-1", epaId: 10, authorisedLevelId: 9, issuedOn: D.AddDays(1), expiresOn: null,
                committeeReviewId: 7, chairUserId: "chair-1", rationale: "Exit level.",
                evidenceLinks:
                [
                    EntrustmentEvidenceLink.FromSnapshot(new CommitteeEvidence
                    {
                        Id = 3,
                        SourceType = CommitteeEvidenceSourceType.Activity,
                        ActivityId = 17,
                        SourceLabel = "Direct Observation (Paediatrics) #17",
                        Summary = "Completed"
                    })
                ]);
            decision.SupersedeBy(successor);
            db.Set<EntrustmentDecision>().Add(successor);
        }

        await db.SaveChangesAsync();

        var result = await new EntrustmentCertificatePdfService(db).GenerateAsync(
            new EntrustmentCertificateRequest(decision.Id, today ?? D), CancellationToken.None);
        result.FileName.Should().MatchRegex($@"^star-certificate-PAED-010-{decision.Id}-[0-9a-f]{{8}}\.pdf$");
        return string.Join(" ", PdfTextLayer.Pages(result.PdfBytes).Select(Flat));
    }

    private static TraineeProfile Profile(int id, int institutionId) => new()
    {
        Id = id,
        UserId = "trainee-1",
        InstitutionId = institutionId,
        CurriculumId = 1,
        ProgrammeStartDate = new DateOnly(2023, 1, 15),
        ExpectedCompletionDate = new DateOnly(2027, 1, 15),
        IsActive = true
    };

    // ─── Helpers ─────────────────────────────────────────────────────────────────

    private static DateTime Utc(int hour, int minute) => new(2026, 11, 29, hour, minute, 0, DateTimeKind.Utc);

    private static async Task<string> SinglePageAsync(CertificateData data)
    {
        var pdf = await EntrustmentCertificatePdfService.RenderAsync(data, BaseUrl, CancellationToken.None);
        return Flat(PdfTextLayer.Pages(pdf).Should().ContainSingle("a certificate of this length is one page").Subject);
    }

    private static string Flat(string page) => Whitespace().Replace(page, " ").Trim();

    /// <summary>Each part follows the one before it, spaces ignored (the text layer splits a line at each span).</summary>
    private static void InOrder(string text, params string[] parts)
    {
        text = Whitespace().Replace(text, string.Empty);
        var at = 0;
        foreach (var raw in parts)
        {
            var part = Whitespace().Replace(raw, string.Empty);
            var found = text.IndexOf(part, at, StringComparison.Ordinal);
            found.Should().BeGreaterThanOrEqualTo(0, "\"{0}\" follows what came before it; the page read: {1}", raw, text);
            at = found + part.Length;
        }
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
