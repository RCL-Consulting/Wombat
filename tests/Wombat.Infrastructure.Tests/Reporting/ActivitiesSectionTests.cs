using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.Epas;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Epas;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T405 (flow 20, lane B): section 4, the activities, rendered from fixtures with the boards' own values and read back from
/// the PDF's text layer. R3-P06's card in Spec-3 § 9's words and order; T12's four forms; the MSF line pointing to section
/// 5's page (R3-P09); the closing key per scale (T6, Q23); the empty lines (T19); a card taller than a page (cdS9, X09);
/// same bytes twice, no GUID.
/// </summary>
[Collection(QuestPdfRenderingCollection.Name)]
public sealed partial class ActivitiesSectionTests
{
    private const int CbdTypeId = 11;
    private const int MsfTypeId = 13;
    private const int ScaleId = 42;
    private const int OtherScaleId = 43;

    static ActivitiesSectionTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    /// <summary>R3-P06's section 4: its lead, the instrument, card #16 field by field, and the key of the levels it prints.</summary>
    [Fact]
    public async Task TheSection_ReadsAsR3P06_InOrder()
    {
        var data = await SectionAsync([Cbd(16, "completed", Declared(2026, 11, 24), level: 6)]);
        var text = await TextAsync(data);

        InOrder(text,
            "4 · Activities",
            "Every activity with an encounter from 2023-01-15 to 2026-11-29, by instrument, each in its state on 2026-11-29.",
            "Case-Based Discussion (Paediatrics) · 1",
            "#16 · Completed · encounter 2026-11-24",
            "Request",
            "EPA: PAED-012 · Communicating with and counselling patients, caregivers and healthcare teams",
            "Assessor: Fatima Khumalo",
            "Date observed: 2026-11-24",
            "Case discussed: A transfusion refused on religious grounds",
            "Focus of discussion: Ethics and consent",
            "Entrustment",
            "Supervision required for this case: 5",
            "Feedback",
            "What was done well: Well-structured, safe and clearly explained to the family.",
            "Areas for development: Summarise the plan aloud before acting on it.",
            "Agreed plan: Repeat this under observation within the month.",
            "Levels (CPSA Paediatric Entrustment Scale v11.1)",
            "5 Supervises others. The trainee carries the responsibility and can supervise juniors in the activity.",
            "5 · Multi-Source Feedback");
        text.Should().NotContain("4 Unsupervised practice", "the key lists only the levels the cards print (csS2)");
    }

    /// <summary>T12 (b), cdS11: "encounter ‹date›" only when the date was declared, else the built not-recorded form.</summary>
    [Fact]
    public async Task TheCardsHeading_SaysEncounter_OnlyWhenTheDateWasDeclared()
    {
        var undated = Cbd(17, "completed", Declared(2026, 11, 25), level: 6);
        undated.ObservedOnSource = ObservationDateSource.CreatedOn;
        var text = await TextAsync(await SectionAsync([Cbd(16, "completed", Declared(2026, 11, 24), level: 6), undated]));

        text.Should().Contain("#16 · Completed · encounter 2026-11-24");
        text.Should().Contain("#17 · Completed · encounter not recorded (created 2026-11-25)");
    }

    /// <summary>T12 (a), csS4: an empty form section says the state while unfinished, and only "Nothing recorded." once finished.</summary>
    [Fact]
    public async Task AnEmptyFormSection_SaysTheState_UntilTheActivityIsFinished()
    {
        var requested = Cbd(9, "requested", Declared(2026, 11, 24), level: null, feedback: false);
        var completed = Cbd(10, "completed", Declared(2026, 11, 23), level: null, feedback: false);
        var data = await SectionAsync([requested, completed]);

        ActivitiesSectionComponent.NothingRecorded(requested, data).Should().Be("Nothing recorded: the activity is Requested.");
        ActivitiesSectionComponent.NothingRecorded(completed, data).Should().Be("Nothing recorded.");

        var text = await TextAsync(data);
        InOrder(text,
            "#9 · Requested · encounter 2026-11-24",
            "Entrustment", "Nothing recorded: the activity is Requested.",
            "Feedback", "Nothing recorded: the activity is Requested.",
            "#10 · Completed · encounter 2026-11-23",
            "Entrustment", "Nothing recorded.",
            "Feedback", "Nothing recorded.");
        text.Should().NotContain("Nothing recorded yet");
    }

    /// <summary>
    /// R3-P09, Q7: a campaign's evidence record is one line, "evidence for ‹EPA›", pointing to the page section 5 begins on;
    /// its fields print nowhere in section 4, and its level is not keyed.
    /// </summary>
    [Fact]
    public async Task AnMsfRecord_IsOneLine_PointingToSectionFivesPage()
    {
        var data = await SectionAsync([Cbd(16, "completed", Declared(2026, 11, 24), level: 6), Msf(22, epaId: 10)]);
        var pages = await PagesAsync(data);
        var text = string.Join(" ", pages);
        var msfPage = pages.FindIndex(page => page.Contains("5 · Multi-Source Feedback", StringComparison.Ordinal)) + 1;

        msfPage.Should().BeGreaterThan(0, "guard: section 5 prints");
        text.Should().Contain("Multi-Source Feedback (Paediatrics) · 1");
        text.Should().Contain(
            $"#22 · Recorded · encounter 2026-11-29 · evidence for PAED-010 · the campaign’s report is in section 5, page {msfPage}");
        text.Should().NotContain("MSF campaign:").And.NotContain("Questionnaires returned");
        text.Should().NotContain("4 Unsupervised practice", "the record's own level is not printed, so not keyed");
    }

    /// <summary>Q23: two scales, two keys, each titled by its scale, each with the levels its cards print.</summary>
    [Fact]
    public async Task TwoScales_PrintTwoKeys_EachTitledByItsScale()
    {
        var onOther = Cbd(18, "completed", Declared(2026, 11, 20), level: 2);
        onOther.ActivityTypeId = CbdTypeId + 100;
        onOther.ActivityType = new ActivityType { Id = CbdTypeId + 100, Key = "cbd_other", Name = "Case-Based Discussion (Other)" };
        var data = await SectionAsync([Cbd(16, "completed", Declared(2026, 11, 24), level: 5), onOther]);

        ActivitiesSectionComponent.PrintedLevels(data)
            .Select(key => (key.Scale.Name, string.Join(",", key.Labels.Order(StringComparer.Ordinal))))
            .Should().Equal(("CPSA Paediatric Entrustment Scale v11.1", "4"), ("Other Scale", "Two"));

        var text = await TextAsync(data);
        InOrder(text,
            "Levels (CPSA Paediatric Entrustment Scale v11.1)", "4 Unsupervised practice.",
            "Levels (Other Scale)", "Two The second rung.");
    }

    /// <summary>T19, csS14: an empty section prints its heading and its line, never vanishing, and no lead.</summary>
    [Theory]
    [InlineData(true, "No activity has an encounter in this period.")]
    [InlineData(false, "No activity is on record.")]
    public async Task AnEmptySection_PrintsItsLine(bool withPeriod, string line)
    {
        var frame = withPeriod
            ? PortfolioDataFixture.Frame
            : PortfolioDataFixture.Frame with { FromDate = null, ToDate = null };
        var text = Flat(PdfTextLayer.Pages(await PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty with { Frame = frame })));

        InOrder(text, "4 · Activities", line, "5 · Multi-Source Feedback");
        text.Should().NotContain("by instrument, each in its state on");
    }

    /// <summary>A2: the summary's lead, with no period.</summary>
    [Fact]
    public void TheSummarysLead_IsEveryActivityOnRecord()
    {
        var frame = PortfolioDataFixture.Frame with
        {
            DataExportRequest = PortfolioDataFixture.SummaryRequest, FromDate = null, ToDate = null
        };

        ActivitiesSectionComponent.Lead(frame).Should().Be("Every activity on record, by instrument, each in its state on 2026-11-29.");
        ActivitiesSectionComponent.Lead(frame with { FromDate = new DateOnly(2026, 11, 20) })
            .Should().Be("Every activity with an encounter from 2026-11-20, by instrument, each in its state on 2026-11-29.");
        ActivitiesSectionComponent.Lead(frame with { ToDate = new DateOnly(2026, 11, 29) })
            .Should().Be("Every activity with an encounter up to 2026-11-29, by instrument, each in its state on 2026-11-29.");
    }

    /// <summary>
    /// cdS9, R3-X09: a card taller than a page moves to a fresh page, then splits, its heading repeated with "(continued)";
    /// the instrument's heading repeats too.
    /// </summary>
    [Fact]
    public async Task ACardTallerThanAPage_MovesToAFreshPage_ThenSplits_ItsHeadingRepeated()
    {
        var tall = Cbd(13, "completed", Declared(2026, 11, 18), level: 6);
        tall.DataJson = tall.DataJson.Replace(
            "Well-structured, safe and clearly explained to the family.",
            string.Join(" ", Enumerable.Repeat("A long paragraph of feedback that keeps going.", 260)),
            StringComparison.Ordinal);
        var data = await SectionAsync([Cbd(16, "completed", Declared(2026, 11, 24), level: 6), tall]);
        var pages = await PagesAsync(data);

        var first = pages.FindIndex(page => page.Contains("#13 · Completed · encounter 2026-11-18", StringComparison.Ordinal));
        first.Should().BeGreaterThan(0);
        pages[first].Should().NotContain("#16 · Completed", "the tall card starts on a fresh page");
        pages[first].Should().Contain("Case-Based Discussion (Paediatrics) · 2 (continued)");
        pages[first + 1].Should().Contain("#13 · Completed · encounter 2026-11-18 (continued)");
        pages[first + 1].Should().Contain("Case-Based Discussion (Paediatrics) · 2 (continued)");
        ActivitiesSectionComponent.UpperBoundHeight("Case-Based Discussion (Paediatrics) · 2", tall, data)
            .Should().BeGreaterThan(ActivitiesSectionComponent.FitsOnAPage, "guard: the card is kept whole, not shown entire");
    }

    /// <summary>
    /// An instrument's heading moves with its first card: never alone at a page's foot, and never "(continued)" over a first
    /// heading (measured: a decoration counts the page its content moves from).
    /// </summary>
    [Fact]
    public async Task AnInstrumentsHeading_MovesWithItsFirstCard()
    {
        // Enough cards of one instrument to fill pages, then a second instrument whose first card falls at a page's foot
        // for some count of the first.
        for (var count = 2; count <= 9; count++)
        {
            var activities = Enumerable.Range(1, count)
                .Select(i => Cbd(100 + i, "completed", Declared(2026, 11, 1), level: 6))
                .Append(Msf(300, epaId: 10))
                .ToList();
            var pages = await PagesAsync(await SectionAsync(activities));

            foreach (var page in pages)
            {
                var lines = page.Split('\n');
                var heading = Array.FindIndex(lines, line => line.Trim() == "Multi-Source Feedback (Paediatrics) · 1");
                if (heading >= 0)
                {
                    page.Should().Contain("#300 · Recorded", "count {0}: the heading moves with its first line", count);
                }

                page.Should().NotContain("Multi-Source Feedback (Paediatrics) · 1 (continued)", "count {0}: one line never continues", count);
            }
        }
    }

    /// <summary>T078, A1: the same data on the same day gives the same bytes; no page prints a GUID.</summary>
    [Fact]
    public async Task TheSection_GivesTheSameBytesTwice_AndNoGuid()
    {
        var data = PortfolioDataFixture.Empty with
        {
            Activities = await SectionAsync([Cbd(16, "completed", Declared(2026, 11, 24), level: 6), Msf(22, epaId: 10)])
        };
        var pdf = await PdfAssert.SameBytes(() => PdfFrameTests.RenderAsync(data));

        PdfAssert.NoGuid(PdfTextLayer.Pages(pdf));
        PdfAssert.FontsAre(pdf);
    }

    // ─── Fixture ─────────────────────────────────────────────────────────────

    private static DateOnly Declared(int year, int month, int day) => new(year, month, day);

    private static Activity Cbd(int id, string state, DateOnly observedOn, int? level, bool feedback = true)
    {
        var fields = new List<string>
        {
            "\"epa_id\": 12",
            "\"assessor_user_id\": \"assessor-khumalo\"",
            $"\"observed_on\": \"{observedOn:yyyy-MM-dd}\"",
            "\"case_summary\": \"A transfusion refused on religious grounds\"",
            "\"focus\": \"ethics_and_consent\"",
        };
        if (level is { } order)
        {
            fields.Add($"\"overall_level\": {order}");
        }

        if (feedback)
        {
            fields.Add("\"strengths\": \"Well-structured, safe and clearly explained to the family.\"");
            fields.Add("\"improvements\": \"Summarise the plan aloud before acting on it.\"");
            fields.Add("\"plan\": \"Repeat this under observation within the month.\"");
        }

        return new Activity
        {
            Id = id,
            ActivityTypeId = CbdTypeId,
            ActivityType = new ActivityType { Id = CbdTypeId, Key = "cbd_cpsa", Name = "Case-Based Discussion (Paediatrics)" },
            SchemaVersion = 1,
            SubjectUserId = "trainee-molefe",
            CreatedByUserId = "trainee-molefe",
            CurrentState = state,
            DataJson = "{ " + string.Join(", ", fields) + " }",
            EpaId = 12,
            CreatedOn = new DateTime(2026, 11, 29, 4, 5, 0, DateTimeKind.Utc),
            UpdatedOn = new DateTime(2026, 11, 29, 4, 6, 0, DateTimeKind.Utc),
            ObservedOn = observedOn,
            ObservedOnSource = ObservationDateSource.Declared
        };
    }

    private static Activity Msf(int id, int epaId) => new()
    {
        Id = id,
        ActivityTypeId = MsfTypeId,
        ActivityType = new ActivityType { Id = MsfTypeId, Key = "msf_cpsa", Name = "Multi-Source Feedback (Paediatrics)" },
        SchemaVersion = 1,
        SubjectUserId = "trainee-molefe",
        CreatedByUserId = "coordinator-smit",
        CurrentState = "recorded",
        DataJson = $$"""{ "epa_id": {{epaId}}, "campaign_id": 1, "observed_on": "2026-11-29", "respondent_count": 8, "overall_level": 5 }""",
        EpaId = epaId,
        CreatedOn = new DateTime(2026, 11, 29, 5, 17, 0, DateTimeKind.Utc),
        UpdatedOn = new DateTime(2026, 11, 29, 5, 17, 0, DateTimeKind.Utc),
        ObservedOn = new DateOnly(2026, 11, 29),
        ObservedOnSource = ObservationDateSource.Declared
    };

    /// <summary>
    /// The section's data as the loader builds it: ordered and grouped, the seeded schemas and workflows pinned, the CPSA
    /// ladder's rungs with descriptions and a second scale, and the names the fields store.
    /// </summary>
    private static async Task<ActivitiesSectionData> SectionAsync(IReadOnlyList<Activity> activities)
    {
        await using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
        db.Set<EntrustmentScale>().Add(new EntrustmentScale { Id = ScaleId, Name = "CPSA Paediatric Entrustment Scale v11.1", SeedKey = "cpsa:scale:v11.1" });
        (string Label, string Description)[] rungs =
        [
            ("1", "Observation only."), ("2", "Direct supervision."), ("3a", "Indirect supervision, decisions checked."),
            ("3b", "Indirect supervision, reviewed on the trainee’s initiative."),
            ("4", "Unsupervised practice. The trainee carries the responsibility for the activity."),
            ("5", "Supervises others. The trainee carries the responsibility and can supervise juniors in the activity."),
        ];
        for (var order = 1; order <= rungs.Length; order++)
        {
            db.Set<EntrustmentLevel>().Add(new EntrustmentLevel
            {
                Id = 4200 + order, ScaleId = ScaleId, Order = order, Label = rungs[order - 1].Label, Description = rungs[order - 1].Description
            });
        }

        db.Set<EntrustmentScale>().Add(new EntrustmentScale { Id = OtherScaleId, Name = "Other Scale" });
        db.Set<EntrustmentLevel>().Add(new EntrustmentLevel { Id = 4301, ScaleId = OtherScaleId, Order = 1, Label = "One", Description = "The first rung." });
        db.Set<EntrustmentLevel>().Add(new EntrustmentLevel { Id = 4302, ScaleId = OtherScaleId, Order = 2, Label = "Two", Description = "The second rung." });
        await db.SaveChangesAsync();

        var cbdSchema = Seed("cbd_cpsa", "schema.json");
        var otherSchema = cbdSchema.Replace("seed:cpsa:scale:v11.1", "Other Scale", StringComparison.Ordinal);
        var versions = new Dictionary<(int ActivityTypeId, int Version), ActivityTypeVersion>
        {
            [(CbdTypeId, 1)] = new() { ActivityTypeId = CbdTypeId, Version = 1, SchemaJson = cbdSchema },
            [(CbdTypeId + 100, 1)] = new() { ActivityTypeId = CbdTypeId + 100, Version = 1, SchemaJson = otherSchema },
            [(MsfTypeId, 1)] = new() { ActivityTypeId = MsfTypeId, Version = 1, SchemaJson = Seed("msf_cpsa", "schema.json") },
        };
        var workflows = new Dictionary<(int ActivityTypeId, int Version), Workflow?>
        {
            [(CbdTypeId, 1)] = WorkflowParser.Parse(Seed("cbd_cpsa", "workflow.json")),
            [(CbdTypeId + 100, 1)] = WorkflowParser.Parse(Seed("cbd_cpsa", "workflow.json")),
            [(MsfTypeId, 1)] = WorkflowParser.Parse(Seed("msf_cpsa", "workflow.json")),
        };
        var rungLabels = await EntrustmentRungLabels.LoadForScaleKeysAsync(
            db, ["seed:cpsa:scale:v11.1", "Other Scale"], CancellationToken.None);
        var levels = await PortfolioLevels.LoadAsync(db, [ScaleId, OtherScaleId], subSpecialityId: null);

        var ordered = activities
            .OrderBy(activity => activity.ActivityType.Name, ReportOrder.Text)
            .ThenByDescending(activity => activity.ObservedOn)
            .ThenBy(activity => activity.Id)
            .ToList();
        var references = new PortfolioFieldReferences(
            new Dictionary<int, string>
            {
                [12] = PortfolioFieldReferences.EpaLabel("PAED-012", "Communicating with and counselling patients, caregivers and healthcare teams", inForce: true),
                [10] = PortfolioFieldReferences.EpaLabel("PAED-010", "Leading and operating within a clinical team", inForce: true),
            },
            new Dictionary<string, string>(StringComparer.Ordinal) { ["assessor-khumalo"] = "Fatima Khumalo" },
            new Dictionary<int, string> { [1] = "Default MSF (Campaign #1)" },
            new Dictionary<int, string> { [12] = "PAED-012", [10] = "PAED-010" });

        return new ActivitiesSectionData(
            ordered,
            ordered.GroupBy(activity => activity.ActivityType.Name).ToDictionary(group => group.Key, group => group.ToList()),
            [],
            versions,
            workflows,
            rungLabels,
            references,
            levels);
    }

    private static string Seed(string key, string file)
        => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Activities", "Seeds", key, file));

    private static async Task<List<string>> PagesAsync(ActivitiesSectionData activities)
        => PdfTextLayer.Pages(await PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty with { Activities = activities }))
            .Select(page => page.Replace("\r", string.Empty, StringComparison.Ordinal))
            .Select(page => Regex.Replace(page, "\n ", " "))
            .ToList();

    private static async Task<string> TextAsync(ActivitiesSectionData activities)
        => Flat(PdfTextLayer.Pages(await PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty with { Activities = activities })));

    private static string Flat(IEnumerable<string> pages) => Whitespace().Replace(string.Join(" ", pages), " ");

    /// <summary>Each part follows the one before it; spaces are ignored (the text layer splits a line at each span).</summary>
    internal static void InOrder(string text, params string[] parts)
    {
        text = Whitespace().Replace(text, string.Empty);
        var at = 0;
        foreach (var raw in parts)
        {
            var part = Whitespace().Replace(raw, string.Empty);
            var found = text.IndexOf(part, at, StringComparison.Ordinal);
            found.Should().BeGreaterThanOrEqualTo(0, "\"{0}\" follows what came before it; the text read: {1}", raw, text);
            at = found + part.Length;
        }
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
