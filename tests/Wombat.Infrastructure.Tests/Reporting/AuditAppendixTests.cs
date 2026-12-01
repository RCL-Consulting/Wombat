using Stopwatch = System.Diagnostics.Stopwatch;
using System.Security.Claims;
using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.Activities;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Reporting;
using Xunit.Abstractions;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T405 (flow 20, lane B): section 6, the audit trail, and the end of the document. Each mover by name, the id where none is
/// held (Q2); times on the South African clock (Q3); the order by moment, then the move's id (cdS5); the end box as the
/// table's last row (cdS8, D1), never alone on its page, ending "This file has ‹n› pages." (T15); and a 200-activity
/// volume (R3-X03, X04) under a time bound.
/// </summary>
[Collection(QuestPdfRenderingCollection.Name)]
public sealed partial class AuditAppendixTests(ITestOutputHelper output)
{
    private const string Trainee = "trainee-molefe";

    static AuditAppendixTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    /// <summary>R3-P10, P11: the lead, the columns, a row in the board's words, then the end box in Spec-3 § 9's words.</summary>
    [Fact]
    public async Task TheTrail_AndItsEnd_ReadAsR3P10AndP11()
    {
        var entries = new List<AuditEntry>
        {
            Entry(12, "Mini-CEX (Paediatrics)", null, "Draft", "Create", "Lerato Molefe", Utc(4, 5), 1),
            Entry(12, "Mini-CEX (Paediatrics)", "Draft", "Requested", "Submit", "Lerato Molefe", Utc(4, 5), 2),
            Entry(12, "Mini-CEX (Paediatrics)", "Requested", "Completed", "Complete", "Thandi Zulu", Utc(4, 6), 3),
            Entry(22, "Multi-Source Feedback (Paediatrics)", null, "Draft", "Create", "Pieter Smit", Utc(5, 17), 4),
            Entry(22, "Multi-Source Feedback (Paediatrics)", "Draft", "Recorded", "Record", "Pieter Smit", Utc(5, 17), 5),
        };
        var pages = await PagesAsync(entries);
        var text = Flat(pages);

        ActivitiesSectionTests.InOrder(text,
            "6 · Audit trail",
            "Every move on the activities in this file, in the order made, and who made it.",
            "Activity # From To Action By When",
            "Mini-CEX (Paediatrics) 12 — Draft Create Lerato Molefe 2026-11-29 06:05 SAST",
            "Mini-CEX (Paediatrics) 12 Draft Requested Submit Lerato Molefe 2026-11-29 06:05 SAST",
            "Mini-CEX (Paediatrics) 12 Requested Completed Complete Thandi Zulu 2026-11-29 06:06 SAST",
            "Multi-Source Feedback (Paediatrics) 22 — Draft Create Pieter Smit 2026-11-29 07:17 SAST",
            "Multi-Source Feedback (Paediatrics) 22 Draft Recorded Record Pieter Smit 2026-11-29 07:17 SAST",
            "End of the portfolio",
            "This is the portfolio of Lerato Molefe, issued by Kgosi Kgari Teaching Hospital: the activities with encounters " +
            "from 2023-01-15 to 2026-11-29, and the whole record of STARs, committee decisions and Multi-Source Feedback. " +
            $"This file has {pages.Count} pages.",
            "Every copy of this file checks the same way at https://wombat.rcl.co.za/portfolio/verify.",
            "A later export may be a different file, and checks on its own.");
        PdfAssert.NoGuid(pages);
    }

    /// <summary>
    /// No cell breaks inside a word or a number (measured: the board's 18 pt # column broke "1234", its 48 pt From column
    /// "Requested"); the longest instrument names of the story stay on one line; When is one line.
    /// </summary>
    [Fact]
    public async Task NoCell_BreaksInsideAWord()
    {
        var at = Utc(4, 5);
        var entries = new List<AuditEntry>
        {
            new("Case-Based Discussion (Paediatrics)", 13, "Requested", "Completed", "Complete", "x", at, 1, "Mohammed Patel"),
            new("Clinical Case Analysis (Paediatrics)", 1234, "Draft", "Requested", "Submit", "x", at, 2, "Pieter du Plessis"),
            new("Multi-Source Feedback (Paediatrics)", 22, "Draft", "Recorded", "Record", "x", at, 3, "Pieter Smit"),
        };
        var lines = PdfTextLayer.Pages(await PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty with { Audit = new AuditSectionData(entries) }))
            .SelectMany(page => page.Split('\n'))
            .Select(line => line.Trim())
            .ToList();

        lines.Should().Contain(["Requested", "Completed", "1234", "Case-Based Discussion (Paediatrics)",
            "Clinical Case Analysis (Paediatrics)", "Multi-Source Feedback (Paediatrics)", "Pieter du Plessis"]);
        lines.Should().Contain(line => line.Replace('\u00A0', ' ') == "2026-11-29 06:05 SAST");
    }

    /// <summary>Q3: the stored UTC moment on the South African clock and day: 22:30 UTC is already tomorrow there.</summary>
    [Fact]
    public void When_IsTheSouthAfricanDayAndClock_InOneUnbreakableUnit()
    {
        var when = AuditAppendixComponent.When(new DateTime(2026, 11, 28, 22, 30, 0, DateTimeKind.Utc));

        when.Should().Be("2026-11-29\u00A000:30\u00A0SAST");
        when.Should().NotContain(" ", "no breakable space: the When cell never wraps (Q3)");
    }

    /// <summary>
    /// The loader: every mover by name (Q2), an id where no name is held (an erased mover's pseudonym, Spec-4 § 12), the create
    /// row with no From state, and the order by moment then the move's id (cdS5), whatever order the rows were stored in.
    /// </summary>
    [Fact]
    public async Task TheLoader_NamesEachMover_AndOrdersByMomentThenMove()
    {
        await using var db = Db();
        var type = SeedType(db, 31, "mini_cex_cpsa", "Mini-CEX (Paediatrics)");
        var at = Utc(4, 5);
        var first = Activity(db, 12, type);
        var second = Activity(db, 13, type);
        // Stored out of order: #13's moves first, with the larger ids, all in one minute.
        second.Transitions.Add(Move(103, "draft", "draft", "create", Trainee, at));
        first.Transitions.Add(Move(101, "draft", "draft", "create", Trainee, at));
        first.Transitions.Add(Move(102, "draft", "requested", "submit", Trainee, at));
        first.Transitions.Add(Move(104, "requested", "completed", "complete", "erased-7f3a9c", at.AddMinutes(1)));
        await db.SaveChangesAsync();

        var entries = (await LoadAsync(db)).Audit.Entries;

        entries.Select(entry => (entry.ActivityId, entry.MoveId, entry.By, entry.IsCreate)).Should().Equal(
            (12, 101, "Lerato Molefe", true),
            (12, 102, "Lerato Molefe", false),
            (13, 103, "Lerato Molefe", true),
            (12, 104, "erased-7f3a9c", false));
        entries[0].FromStateLabel.Should().Be("Draft", "the data keeps the stored state; only the print shows \"—\"");
    }

    /// <summary>
    /// cdS8, D1: the end box is the table's last row, with the trail's last four rows, so it is never alone on its page; for
    /// every trail length from 30 to 110 rows, the page holding "End of the portfolio" holds the trail's last rows too, and
    /// "This file has ‹n› pages." is the file's own count.
    /// </summary>
    [Fact]
    public async Task TheEndBox_IsNeverAloneOnItsPage_AndCountsThePages()
    {
        for (var length = 30; length <= 110; length++)
        {
            var entries = Enumerable.Range(1, length)
                .Select(i => Entry(i, "Mini-CEX (Paediatrics)", "Draft", "Requested", "Submit", "Lerato Molefe", Utc(4, 5), i))
                .ToList();
            var pages = await PagesAsync(entries);
            var last = pages[^1];

            last.Should().Contain("End of the portfolio", "length {0}: the end is on the last page", length);
            Regex.Matches(last, @"Mini-CEX \(Paediatrics\)").Count.Should().BeGreaterThanOrEqualTo(
                AuditAppendixComponent.RowsKeptWithTheEnd, "length {0}: the trail's last rows move with the end box", length);
            last.Should().Contain($"Mini-CEX (Paediatrics) {length} Draft Requested", "length {0}: the very last row", length);
            last.Should().Contain($"This file has {pages.Count} pages.", "length {0}", length);
        }
    }

    /// <summary>No move: the section's line, then the end box.</summary>
    [Fact]
    public async Task ATrailWithNoMove_PrintsItsLine_ThenTheEnd()
    {
        var text = Flat(await PagesAsync([]));

        ActivitiesSectionTests.InOrder(text, "6 · Audit trail", AuditAppendixComponent.NoMoves, "End of the portfolio");
        text.Should().NotContain(AuditAppendixComponent.Lead);
    }

    /// <summary>The summary's end box names its kind and no period; with no institution, no issuer.</summary>
    [Fact]
    public void TheEndBox_NamesTheSummary_AndOmitsAnIssuerItHasNot()
    {
        var summary = PortfolioDataFixture.Frame with
        {
            DataExportRequest = PortfolioDataFixture.SummaryRequest, FromDate = null, ToDate = null
        };

        AuditAppendixComponent.EndHeading(summary).Should().Be("End of the data-export summary");
        AuditAppendixComponent.EndSummary(summary).Should().Be(
            "This is the data-export summary of Lerato Molefe, issued by Kgosi Kgari Teaching Hospital: every activity on " +
            "record, and the whole record of STARs, committee decisions and Multi-Source Feedback.");
        AuditAppendixComponent.EndSummary(PortfolioDataFixture.Frame with { InstitutionName = null }).Should().StartWith(
            "This is the portfolio of Lerato Molefe: the activities with encounters from 2023-01-15 to 2026-11-29,");
    }

    /// <summary>
    /// R3-X03, X04: 200 activities and their 600 moves render, each card whole, the trail's header repeating, under a time
    /// bound measured on the development machine (about 3 s; the bound is 30 s), and the same bytes twice.
    /// </summary>
    [Fact]
    public async Task TwoHundredActivities_RenderUnderATimeBound()
    {
        await using var db = Db();
        var type = SeedType(db, 31, "mini_cex_cpsa", "Mini-CEX (Paediatrics)");
        var start = Utc(4, 0);
        var moveId = 1;
        for (var id = 1; id <= 200; id++)
        {
            var activity = Activity(db, id, type);
            activity.ObservedOn = new DateOnly(2026, 1, 1).AddDays(id);
            activity.DataJson = """
                { "epa_id": 1, "observed_on": "2026-02-01", "clinical_setting": "Ward",
                  "presenting_problem": "A toddler with a barking cough seen on the ward",
                  "strengths": "Clear history and a focused examination.", "plan": "Lead the next admission." }
                """;
            activity.Transitions.Add(Move(moveId++, "draft", "draft", "create", Trainee, start.AddMinutes(id)));
            activity.Transitions.Add(Move(moveId++, "draft", "requested", "submit", Trainee, start.AddMinutes(id)));
            activity.Transitions.Add(Move(moveId++, "requested", "completed", "complete", "assessor-zulu", start.AddMinutes(id + 1)));
        }

        await db.SaveChangesAsync();
        var service = new PortfolioPdfService(db, new MsfAggregationService());
        var request = new PortfolioExportRequest(Trainee, null, null, Subject(), new DateOnly(2026, 11, 29));

        var clock = Stopwatch.StartNew();
        var first = await service.GenerateAsync(request, CancellationToken.None);
        clock.Stop();
        output.WriteLine($"200 activities, 600 moves: {first.PdfBytes.Length} bytes in {clock.ElapsedMilliseconds} ms");
        var second = await service.GenerateAsync(request, CancellationToken.None);

        clock.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(30));
        second.ContentHash.Should().Be(first.ContentHash);
        var pages = PdfTextLayer.Pages(first.PdfBytes).Select(page => Whitespace().Replace(page, " ")).ToList();
        string.Join(" ", pages).Should().Contain("4 Activities · 200, in 1 instrument")
            .And.Contain("6 Audit trail · 600 moves on the 200 activities, and who made each");
        pages.Count(page => page.Contains("6 · Audit trail (continued)", StringComparison.Ordinal)).Should().BeGreaterThan(5);
        pages.Where(page => page.Contains("6 · Audit trail (continued)", StringComparison.Ordinal))
            .Should().OnlyContain(page => page.Contains("Activity # From To Action By When", StringComparison.Ordinal),
                "the header row repeats on every page the table reaches (R3-X04)");
    }

    // ─── Fixture ─────────────────────────────────────────────────────────────

    private static DateTime Utc(int hour, int minute) => new(2026, 11, 29, hour, minute, 0, DateTimeKind.Utc);

    private static AuditEntry Entry(
        int activityId, string type, string? from, string to, string action, string by, DateTime at, int moveId)
        => new(type, activityId, from ?? "Draft", to, action, by, at, moveId, by, IsCreate: from is null);

    private static async Task<List<string>> PagesAsync(List<AuditEntry> entries)
        => PdfTextLayer.Pages(await PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty with { Audit = new AuditSectionData(entries) }))
            .Select(page => Whitespace().Replace(page, " ").Trim())
            .ToList();

    private static string Flat(IEnumerable<string> pages) => Whitespace().Replace(string.Join(" ", pages), " ");

    private static ApplicationDbContext Db()
    {
        var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
        db.Set<WombatIdentityUser>().Add(new WombatIdentityUser { Id = Trainee, FirstName = "Lerato", LastName = "Molefe" });
        db.Set<WombatIdentityUser>().Add(new WombatIdentityUser { Id = "assessor-zulu", FirstName = "Thandi", LastName = "Zulu" });
        return db;
    }

    private static ActivityType SeedType(ApplicationDbContext db, int id, string key, string name)
    {
        string Seed(string file) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Activities", "Seeds", key, file));
        var type = new ActivityType
        {
            Id = id,
            Key = key,
            Name = name,
            Version = 1,
            SchemaJson = Seed("schema.json"),
            WorkflowJson = Seed("workflow.json"),
            OwnerUserId = "seed-system",
            CreatedOn = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
        type.Versions.Add(new ActivityTypeVersion
        {
            ActivityTypeId = id,
            Version = 1,
            SchemaJson = type.SchemaJson,
            WorkflowJson = type.WorkflowJson,
            CreditRulesJson = "{}",
            DisplayFieldsJson = "[]",
            PublishedByUserId = "seed-system",
            PublishedOn = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
        db.Set<ActivityType>().Add(type);
        return type;
    }

    private static Activity Activity(ApplicationDbContext db, int id, ActivityType type)
    {
        var activity = new Activity
        {
            Id = id,
            ActivityTypeId = type.Id,
            SchemaVersion = 1,
            SubjectUserId = Trainee,
            CreatedByUserId = Trainee,
            CurrentState = "completed",
            DataJson = "{}",
            CreatedOn = Utc(4, 0),
            UpdatedOn = Utc(4, 0),
            ObservedOn = new DateOnly(2026, 11, 20),
            ObservedOnSource = ObservationDateSource.Declared
        };
        db.Set<Activity>().Add(activity);
        return activity;
    }

    private static ActivityTransition Move(int id, string from, string to, string key, string actor, DateTime at)
        => new() { Id = id, FromState = from, ToState = to, TransitionKey = key, ActorUserId = actor, OccurredOn = at };

    private static Task<PortfolioData> LoadAsync(ApplicationDbContext db)
        => new PortfolioPdfService(db, new MsfAggregationService())
            .LoadPortfolioDataAsync(new PortfolioExportRequest(Trainee, null, null, Subject(), new DateOnly(2026, 11, 29)), CancellationToken.None);

    private static ClaimsPrincipal Subject()
        => new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, Trainee)], "test"));

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
