using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Domain.Epas;
using Wombat.Domain.MultiSourceFeedback;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Reporting;
using Wombat.Tests.Shared;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// The story's record, as the round 3 boards draw it (T405, flow 20, lane A; round-2-ask's FIXTURES): the people, the
/// v11.1 EPAs and scale, and helpers that store STARs, reviews and appeals through the domain, with the boards' ids and
/// moments, in an in-memory database. Sections 1, 2 and 5 are read from it by the portfolio's own loader.
/// </summary>
internal static class RecordSectionsStory
{
    public static readonly DateOnly D = new(2026, 11, 29);

    public const string Zulu = "u-zulu";
    public const string Naidoo = "u-naidoo";
    public const string Botha = "u-botha";
    public const string VanRensburg = "u-vanrensburg";
    public const string Mokoena = "u-mokoena";
    public const string Smit = "u-smit";
    public const string Molefe = "u-molefe";
    public const string Dlamini = "u-dlamini";
    public const string DuPlessis = "u-duplessis";
    public const string Mahlangu = "u-mahlangu";

    public const int ScaleId = 5;
    public const string ScaleName = "CPSA Paediatric Entrustment Scale v11.1";
    public const string PanelName = "Paed Annual Review Panel";

    /// <summary>The v11.1 titles, PAED-001 to PAED-015 (EPA id = its number).</summary>
    public static readonly string[] Titles =
    [
        "Providing paediatric emergency care to children",
        "Managing common paediatric presentations",
        "Providing intensive care to children",
        "Managing common neonatal conditions",
        "Providing neonatal care in intensive and high-care settings",
        "Managing long-term health conditions (LTHCs) in children",
        "Maintaining and promoting the health and well-being of children",
        "Evaluating and managing neurodevelopmental and behavioural presentations in children",
        "Providing care for an adolescent patient",
        "Leading and operating within a clinical team",
        "Managing population health challenges",
        "Communicating with and counselling patients, caregivers and healthcare teams",
        "Managing child protection, legal and ethical aspects of children at risk",
        "Providing palliative and end-of-life care",
        "Teaching and applying evidence-based care responsibly and ethically in clinical decision-making and research",
    ];

    /// <summary>The ladder, lowest first (label, level id = 50 + order), with the descriptions the boards' keys print.</summary>
    public static readonly (string Label, string Description)[] Ladder =
    [
        ("1", "Observation only."),
        ("2", "Direct supervision."),
        ("3a", "Indirect supervision, reviewed routinely."),
        ("3b", "Indirect supervision, reviewed on the trainee’s initiative. Supervisor available on request; the trainee decides what needs discussion and shows reliable help-seeking. Full management of the activity, supervisor informed rather than consulted."),
        ("4", "Unsupervised practice. The trainee carries the responsibility for the activity."),
        ("5", "Supervises others. The trainee carries the responsibility and can supervise juniors in the activity."),
    ];

    /// <summary>A database holding the people, the EPAs and the scale.</summary>
    public static ApplicationDbContext Db()
    {
        var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

        foreach (var (id, first, last) in new[]
                 {
                     (Zulu, "Thandi", "Zulu"), (Naidoo, "David", "Naidoo"), (Botha, "Sarah", "Botha"),
                     (VanRensburg, "John", "van Rensburg"), (Mokoena, "Refilwe", "Mokoena"), (Smit, "Pieter", "Smit"),
                     (Molefe, "Lerato", "Molefe"), (Dlamini, "Anele", "Dlamini"), (DuPlessis, "Pieter", "du Plessis"),
                     (Mahlangu, "Nomsa", "Mahlangu"),
                 })
        {
            db.Set<WombatIdentityUser>().Add(new WombatIdentityUser { Id = id, FirstName = first, LastName = last });
        }

        db.Set<EntrustmentScale>().Add(new EntrustmentScale { Id = ScaleId, Name = ScaleName });
        for (var order = 1; order <= Ladder.Length; order++)
        {
            db.Set<EntrustmentLevel>().Add(new EntrustmentLevel
            {
                Id = LevelId(Ladder[order - 1].Label),
                ScaleId = ScaleId,
                Order = order,
                Label = Ladder[order - 1].Label,
                Description = Ladder[order - 1].Description
            });
        }

        for (var n = 1; n <= Titles.Length; n++)
        {
            db.Set<Epa>().Add(new Epa { Id = n, SubSpecialityId = 1, Code = $"PAED-{n:000}", Title = Titles[n - 1], IsActive = true });
        }

        db.SaveChanges();
        return db;
    }

    public static int LevelId(string label) => 50 + Array.FindIndex(Ladder, level => level.Label == label) + 1;

    /// <summary>Stores STAR #<paramref name="id" /> on PAED-<paramref name="epa" />, issued on D unless said.</summary>
    public static EntrustmentDecision Star(
        ApplicationDbContext db,
        int id,
        string trainee,
        int epa,
        string level,
        int review,
        DateOnly? issuedOn = null,
        DateOnly? expiresOn = null)
    {
        var star = EntrustmentDecision.Issue(
            trainee, epa, LevelId(level), issuedOn ?? D, expiresOn, review, Zulu, "Entrusted on the programme evidence.",
            StarEvidence.One());
        typeof(EntrustmentDecision).GetProperty(nameof(EntrustmentDecision.Id))!.SetValue(star, id);
        db.Set<EntrustmentDecision>().Add(star);
        return star;
    }

    /// <summary>Dr Molefe's sixteen STARs (R3-P02): fifteen in force, #2 superseded by #18.</summary>
    public static void MolefeStars(ApplicationDbContext db)
    {
        Star(db, 1, Molefe, 1, "5", 1);
        var two = Star(db, 2, Molefe, 10, "4", 1, expiresOn: new DateOnly(2026, 12, 19));
        Star(db, 3, Molefe, 12, "5", 1);
        foreach (var (id, epa, level) in new[]
                 {
                     (6, 2, "5"), (7, 3, "5"), (8, 4, "5"), (9, 5, "5"), (10, 6, "5"), (11, 7, "5"), (12, 8, "4"), (13, 9, "4"),
                     (14, 11, "4"), (15, 13, "4"), (16, 14, "4"), (17, 15, "4"),
                 })
        {
            Star(db, id, Molefe, epa, level, 7);
        }

        var eighteen = Star(db, 18, Molefe, 10, "5", 7);
        two.SupersedeBy(eighteen);
        db.SaveChanges();
    }

    /// <summary>The four members of the panel, chair first.</summary>
    public static DecisionPanelMember[] Members(params string[] who)
        => who.Select(id => new DecisionPanelMember
        {
            UserId = id,
            Role = id == Zulu ? DecisionPanelMemberRole.Chair
                : id == VanRensburg ? DecisionPanelMemberRole.External
                : DecisionPanelMemberRole.Member
        }).ToArray();

    /// <summary>
    /// Stores review #<paramref name="id" />, ratified at <paramref name="ratifiedUtc" /> by Thandi Zulu (chair) with
    /// <paramref name="present" /> sitting, scheduled on D for 2026.
    /// </summary>
    public static CommitteeReview Ratified(
        ApplicationDbContext db,
        int id,
        string trainee,
        CommitteeReviewType type,
        CommitteeDecisionCategory category,
        string rationale,
        DateTime ratifiedUtc,
        string[] present,
        string? conditions = null,
        DateOnly? periodFrom = null)
    {
        var review = Scheduled(db, id, trainee, type, periodFrom);
        review.Start([], Zulu, ratifiedUtc.AddMinutes(-20));
        review.RecordDecision(category, rationale, conditions, Zulu, ratifiedUtc.AddMinutes(-1), Members(present), [], []);
        review.Ratify(Zulu, ratifiedUtc);
        db.SaveChanges();
        return review;
    }

    /// <summary>A review scheduled on D, not yet started.</summary>
    public static CommitteeReview Scheduled(
        ApplicationDbContext db, int id, string trainee, CommitteeReviewType type, DateOnly? periodFrom = null, bool formative = false)
    {
        var panel = db.Set<DecisionPanel>().Local.FirstOrDefault() ?? new DecisionPanel
        {
            Id = 1,
            Name = PanelName,
            Scope = DecisionPanelScope.Institution,
            InstitutionId = 1,
            CreatedOn = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            Members = Members(Zulu, Naidoo, Botha, VanRensburg)
        };

        var review = new CommitteeReview
        {
            Id = id,
            AcademicYear = 2026,
            Semester = 2,
            Panel = panel,
            TraineeUserId = trainee,
            ReviewPeriodFrom = periodFrom ?? new DateOnly(2026, 1, 1),
            ReviewPeriodTo = new DateOnly(2026, 12, 31),
            ScheduledOn = D,
            ReviewType = type,
            IsFormative = formative
        };
        db.Set<CommitteeReview>().Add(review);
        return review;
    }

    /// <summary>A moment on D on the South African clock: <c>Sast(8, 2)</c> is 2026-11-29 08:02 SAST.</summary>
    public static DateTime Sast(int hour, int minute, int second = 0)
        => new DateTime(2026, 11, 29, hour - 2, minute, second, DateTimeKind.Utc);

    /// <summary>Dr Mahlangu's review #4 (R3-M01, M02): ratified 07:36 SAST; appealed 07:43; resolved as asked.</summary>
    public static CommitteeReview MahlanguReview(ApplicationDbContext db, CommitteeAppealOutcome? outcome)
    {
        var review = Ratified(
            db, 4, Mahlangu, CommitteeReviewType.AnnualProgression, CommitteeDecisionCategory.InadequateProgressAdditionalTraining,
            "One DOPS in the year and a Mini-CEX that stalled; a supervised support plan and re-review in six months.",
            Sast(7, 36), [Zulu, Botha, VanRensburg]);
        review.LodgeAppeal(
            "The single DOPS reflects the start of the year, and the Mini-CEX waited eight days on the assessor’s side before it was rated. I ask for reconsideration.",
            Mahlangu, Sast(7, 43, 26));
        switch (outcome)
        {
            case CommitteeAppealOutcome.Remitted:
                review.ResolveAppeal(
                    CommitteeAppealOutcome.Remitted, Zulu, Sast(7, 43, 57), CommitteeDecisionCategory.SatisfactoryWithObservations,
                    "The stalled Mini-CEX was the assessor’s delay; progress is adequate, with observed assessments to follow.",
                    "Two observed Mini-CEX and one DOPS before the next review.",
                    Members(Zulu, Botha));
                break;
            case CommitteeAppealOutcome.Dismissed:
                review.ResolveAppeal(CommitteeAppealOutcome.Dismissed, Zulu, Sast(7, 43, 57));
                break;
        }

        db.SaveChanges();
        return review;
    }

    /// <summary>The trainee's portfolio data, read by the portfolio's own loader on the record day D.</summary>
    public static Task<PortfolioData> LoadAsync(ApplicationDbContext db, string trainee, IMsfAggregationService? msf = null)
        => new PortfolioPdfService(db, msf ?? new MsfAggregationService()).LoadPortfolioDataAsync(
            new PortfolioExportRequest(
                trainee, null, null, new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, trainee)], "test")), D),
            CancellationToken.None);

    /// <summary>Renders the frame given with these sections; the other sections empty.</summary>
    public static Task<byte[]> RenderAsync(
        PortfolioFrameData frame,
        StarsSectionData? stars = null,
        CommitteeSectionData? committee = null,
        MsfSectionData? msf = null)
        => PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty with
        {
            Frame = frame,
            Stars = stars ?? PortfolioDataFixture.Empty.Stars,
            Committee = committee ?? PortfolioDataFixture.Empty.Committee,
            Msf = msf ?? PortfolioDataFixture.Empty.Msf
        });

    /// <summary>A frame for <paramref name="name" />: Dr Molefe's (R3-P01) with the name changed.</summary>
    public static PortfolioFrameData Frame(string name) => PortfolioDataFixture.Frame with { TraineeName = name };
}
