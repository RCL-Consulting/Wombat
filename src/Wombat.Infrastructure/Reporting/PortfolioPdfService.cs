using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Activities.Queries;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.Curricula;
using Wombat.Application.Features.Epas;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Identity;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// The portfolio and the data-export summary (T405, flow 20): the frame (title page, running header, footer, metadata) and
/// the six sections in their order (T1). Each section's data is loaded by its own partial file
/// (<c>PortfolioPdfService.Stars.cs</c> and the rest) and composed by its own component, so each lane edits only its own
/// files (build-contracts § 0.4).
/// </summary>
/// <remarks>
/// Nothing here reads a clock: the record day is the request's (<see cref="PortfolioExportRequest.RecordDay" />, A1), so
/// the same data on the same day gives the same bytes (T078). Only the faces <see cref="PdfFonts" /> registers are drawn.
/// </remarks>
internal sealed partial class PortfolioPdfService : IPortfolioPdfService
{
    /// <summary>The fixed metadata moment (F-5-3, T078). <see cref="PdfMetadata.DeterministicTimestamp" />.</summary>
    internal static readonly DateTime DeterministicTimestamp = PdfMetadata.DeterministicTimestamp;

    private readonly IApplicationDbContext _dbContext;
    private readonly IMsfAggregationService _msfAggregationService;
    private readonly string? _baseUrl;

    /// <param name="options"><c>Wombat:BaseUrl</c>, for the footer's and the checking box's Verify address.</param>
    public PortfolioPdfService(
        IApplicationDbContext dbContext,
        IMsfAggregationService msfAggregationService,
        IOptions<WombatOptions>? options = null)
    {
        _dbContext = dbContext;
        _msfAggregationService = msfAggregationService;
        _baseUrl = options?.Value.BaseUrl;
    }

    public async Task<PortfolioExportResult> GenerateAsync(PortfolioExportRequest request, CancellationToken cancellationToken)
    {
        var data = await LoadPortfolioDataAsync(request, cancellationToken);

        // One render at a time in the process, or the fonts can lose their text layer. (T200)
        var pdfBytes = await QuestPdfRenderer.GeneratePdfAsync(ComposeDocument(data), cancellationToken);

        var hash = Convert.ToHexStringLower(SHA256.HashData(pdfBytes));

        var fileName = $"portfolio-{hash[..12]}.pdf";

        return new PortfolioExportResult(pdfBytes, fileName, hash);
    }

    /// <summary>
    /// The portfolio as a document, before it is rendered. Internal so a test can render it as SVG, whose text elements
    /// are what a reader of the page reads (as <c>ActivitiesSectionEncounterDateTests</c> does, T161); the PDF's bytes
    /// carry the text only inside compressed font-encoded streams.
    /// </summary>
    internal static QuestPDF.Fluent.Document ComposeDocument(PortfolioData data)
    {
        PdfFonts.EnsureRegistered();
        var frame = data.Frame;

        return QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(PdfSpace.PageMargin);
                page.PageColor(PdfPalette.Surface);
                page.DefaultTextStyle(PdfType.Body);

                // No running header on the title page (T4).
                page.Header().SkipOnce().Element(header => RunningHeaderComponent.Compose(header, frame));
                page.Content().Element(content => ComposeContent(content, data));
                page.Footer().Element(footer => PdfFooterComponent.Compose(footer, frame.BaseUrl, artifact: true));
            });
        }).WithMetadata(PdfMetadata.For(
            TitlePageComponent.MetadataTitle(frame),
            frame.IsSummary ? "Data-export summary" : "Trainee portfolio"))
            .WithSettings(PdfMetadata.Settings);
    }

    /// <summary>The title page's contents, one line per section, each from its own component (T1's order).</summary>
    internal static IReadOnlyList<ContentsEntry> Contents(PortfolioData data) =>
    [
        new(EntrustmentSummaryComponent.Number, EntrustmentSummaryComponent.Name, EntrustmentSummaryComponent.ContentsTitle,
            EntrustmentSummaryComponent.ContentsCount(data.Stars, data.Frame)),
        new(CommitteeSectionComponent.Number, CommitteeSectionComponent.Name, CommitteeSectionComponent.ContentsTitle,
            CommitteeSectionComponent.ContentsCount(data.Committee, data.Frame)),
        new(EpaProgressSectionComponent.Number, EpaProgressSectionComponent.Name, EpaProgressSectionComponent.ContentsTitle,
            EpaProgressSectionComponent.ContentsCount(data.Progress, data.Frame)),
        new(ActivitiesSectionComponent.Number, ActivitiesSectionComponent.Name, ActivitiesSectionComponent.ContentsTitle,
            ActivitiesSectionComponent.ContentsCount(data.Activities, data.Frame)),
        new(MsfSectionComponent.Number, MsfSectionComponent.Name, MsfSectionComponent.ContentsTitle,
            MsfSectionComponent.ContentsCount(data.Msf, data.Frame)),
        new(AuditAppendixComponent.Number, AuditAppendixComponent.Name, AuditAppendixComponent.ContentsTitle,
            AuditAppendixComponent.ContentsCount(data.Audit, data.Frame)),
    ];

    /// <summary>The title page, then the six sections in their order (T1), 24 pt apart; every section prints (T19).</summary>
    private static void ComposeContent(IContainer container, PortfolioData data)
    {
        var frame = data.Frame;
        // The 24 pt between sections is the column's spacing, not a section's top padding: QuestPDF applies spacing only
        // between items on one page, where a padding is drawn again atop every page its section runs onto (and atop the page
        // a section moves to), 24 pt below the 12 pt the running header already leaves (T405 sweep).
        container.Column(column =>
        {
            column.Spacing(PdfSpace.Xl);
            column.Item().Element(title => TitlePageComponent.Compose(title, frame, Contents(data)));

            column.Item().Element(e => EntrustmentSummaryComponent.Compose(e, data.Stars, frame));
            column.Item().Element(e => CommitteeSectionComponent.Compose(e, data.Committee, frame));
            column.Item().Element(e => EpaProgressSectionComponent.Compose(e, data.Progress, frame));
            column.Item().Element(e => ActivitiesSectionComponent.Compose(e, data.Activities, frame));
            column.Item().Element(e => MsfSectionComponent.Compose(e, data.Msf, frame));
            column.Item().Element(e => AuditAppendixComponent.Compose(e, data.Audit, frame));
        });
    }

    // Internal so the tests can see WHICH profile headed the portfolio, which the rendered bytes do not show. (T113)
    internal async Task<PortfolioData> LoadPortfolioDataAsync(PortfolioExportRequest request, CancellationToken cancellationToken)
    {
        var traineeProfile = await LoadProfileAsync(request, cancellationToken);
        var read = await ReadActivitiesAsync(request, cancellationToken);

        var frame = await LoadFrameAsync(request, traineeProfile, cancellationToken);

        // T436: an ended programme's record reads as it left. The progress section's items carry the names its list
        // ended with (ProgrammeItems); every other place the file names one of those EPAs reads the same names.
        var epaNames = ProgrammeItems.EndedEpaNames(traineeProfile);
        var stars = await LoadStarsAsync(request, frame, epaNames, cancellationToken);
        var committee = await LoadCommitteeAsync(request, frame, cancellationToken);
        var progress = await LoadEpaProgressAsync(request, traineeProfile, cancellationToken);
        var activities = await LoadActivitiesAsync(request, read, epaNames, cancellationToken);
        var msf = await LoadMsfAsync(request, frame, epaNames, cancellationToken);
        var audit = await LoadAuditAsync(request, read, activities.Groups, cancellationToken);

        return new PortfolioData(frame, stars, committee, progress, activities, msf, audit);
    }

    /// <summary>
    /// The profile TraineeScopeResolver resolves, which is the one ExportPortfolio authorised the export against and the
    /// one each activity's scope stamp was read from. Unordered, this picked an arbitrary profile, so a trainee with two
    /// could get a PDF branded and headed by the institution that did NOT grant the access. (T101; one definition since
    /// T113.) With its curriculum and field for the title page; the College and the default scale are read by the frame.
    /// </summary>
    private Task<TraineeProfile?> LoadProfileAsync(PortfolioExportRequest request, CancellationToken cancellationToken)
        => TraineeScopeResolver.PreferredProfiles(_dbContext)
            .AsNoTracking()
            .Include(profile => profile.Curriculum)
                .ThenInclude(curriculum => curriculum.SubSpeciality)
                    .ThenInclude(sub => sub.Speciality)
            .Where(profile => profile.UserId == request.TraineeUserId)
            .FirstOrDefaultAsync(cancellationToken);

    /// <summary>
    /// The activities this file holds and what reads them: the query, the pinned schemas and workflows, the rung labels and
    /// which states finish each workflow. Shared by section 4 and the audit trail (section 6). In no order: each section
    /// orders its own lines in memory (cdS5).
    /// </summary>
    private async Task<PortfolioActivityRead> ReadActivitiesAsync(PortfolioExportRequest request, CancellationToken cancellationToken)
    {
        // WhereReadableBy makes the bundle exactly the union of the rows the caller could open one at a
        // time. Authorising the export from the trainee's CURRENT profile while selecting on subject
        // alone let the two disagree in both directions — see PortfolioExportRequest. (T101)
        var activitiesQuery = _dbContext.Set<Activity>()
            .AsNoTracking()
            .Include(activity => activity.ActivityType)
            .Include(activity => activity.Transitions)
            .Where(activity => activity.SubjectUserId == request.TraineeUserId)
            .WhereReadableBy(request.Principal);

        // A portfolio period is a clinical period, not a filing period, so the bundle is cut on the
        // ENCOUNTER date: an assessment of a March encounter belongs in a March-to-June portfolio even if
        // the paperwork landed in September. (T119, decision D2.)
        //
        // The bounds stay DateOnly against a DateOnly column rather than widening to UTC instants — it
        // keeps the index on ObservedOn usable, and TimeOnly.MaxValue was a day-boundary trap besides.
        if (request.FromDate.HasValue)
        {
            var fromDate = request.FromDate.Value;
            activitiesQuery = activitiesQuery.Where(activity => activity.ObservedOn >= fromDate);
        }

        if (request.ToDate.HasValue)
        {
            var toDate = request.ToDate.Value;
            activitiesQuery = activitiesQuery.Where(activity => activity.ObservedOn <= toDate);
        }

        var activities = await activitiesQuery.ToListAsync(cancellationToken);

        var schemaVersionIds = activities
            .Select(activity => new { activity.ActivityTypeId, activity.SchemaVersion })
            .Distinct()
            .ToList();

        var schemaVersions = new Dictionary<(int ActivityTypeId, int Version), ActivityTypeVersion>();
        if (schemaVersionIds.Count > 0)
        {
            var versions = await _dbContext.Set<ActivityTypeVersion>()
                .AsNoTracking()
                .Where(version => schemaVersionIds
                    .Select(id => id.ActivityTypeId)
                    .Contains(version.ActivityTypeId))
                .ToListAsync(cancellationToken);

            foreach (var version in versions)
            {
                schemaVersions[(version.ActivityTypeId, version.Version)] = version;
            }
        }

        // T100: a Scale field stores an ordinal. On the CPSA ladder ordinal 5 is rung "4", so a PDF
        // printing the raw number tells the reader the wrong rung. Resolve every ladder the loaded
        // schemas name, once, and hand the map to the composer (which has no database).
        var scaleKeys = new List<string?>();
        var parsedSchemas = new Dictionary<(int ActivityTypeId, int Version), FormSchema>();
        foreach (var version in schemaVersions.Values)
        {
            FormSchema schema;
            try
            {
                schema = FormSchemaParser.Parse(version.SchemaJson);
            }
            catch
            {
                continue;
            }

            parsedSchemas[(version.ActivityTypeId, version.Version)] = schema;
            scaleKeys.AddRange(schema.Sections
                .SelectMany(section => section.Fields)
                .Where(field => field.Type == FieldType.Scale)
                .Select(field => field.ScaleKey));
        }

        var rungLabels = await EntrustmentRungLabels.LoadForScaleKeysAsync(
            _dbContext, scaleKeys, cancellationToken);

        // Each activity's PINNED workflow: the version row the activity was filed against, never the type's live columns
        // (T416), as PinnedWorkflows resolves it. Parsed once per pin, and null where there is none or it no longer parses.
        var workflows = new Dictionary<(int ActivityTypeId, int Version), Workflow?>();
        foreach (var activity in activities)
        {
            var pin = (activity.ActivityTypeId, activity.SchemaVersion);
            if (!workflows.ContainsKey(pin))
            {
                workflows[pin] = PinnedWorkflows.TryParse(
                    schemaVersions.TryGetValue(pin, out var version) ? version.WorkflowJson : null);
            }
        }

        // T169: "complete" is a terminal state of the activity's pinned workflow (D44), the point where credit fires,
        // as the sampling report and the trajectory already read it. The literal "completed" printed a trainee's
        // discussed reflective exercises, recorded MSF rows and logged procedures as never finished.
        var finishedStatesByPin = workflows.ToDictionary(pair => pair.Key, pair => ActivityCompletion.FinishedStates(pair.Value));

        return new PortfolioActivityRead(activities, schemaVersions, parsedSchemas, rungLabels, workflows, finishedStatesByPin);
    }
}

/// <summary>The activities a file holds and what reads them (<see cref="PortfolioPdfService" />'s shared read).</summary>
internal sealed record PortfolioActivityRead(
    List<Activity> Activities,
    Dictionary<(int ActivityTypeId, int Version), ActivityTypeVersion> SchemaVersions,
    Dictionary<(int ActivityTypeId, int Version), FormSchema> ParsedSchemas,
    EntrustmentRungLookup RungLabels,
    Dictionary<(int ActivityTypeId, int Version), Workflow?> Workflows,
    Dictionary<(int ActivityTypeId, int Version), IReadOnlySet<string>> FinishedStatesByPin)
{
    /// <summary>Whether the activity is in a terminal state of its pinned workflow (T169, D44).</summary>
    public bool IsComplete(Activity activity)
        => FinishedStatesByPin[(activity.ActivityTypeId, activity.SchemaVersion)].Contains(activity.CurrentState);
}
