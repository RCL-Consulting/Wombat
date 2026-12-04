using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.DataRights;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.Activities;
using Wombat.Domain.Audit;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Curricula;
using Wombat.Domain.MultiSourceFeedback;
using Wombat.Domain.Reporting;
using Wombat.Infrastructure.Persistence;
using System.Security.Claims;

namespace Wombat.Infrastructure.DataRights;

internal sealed class AccessReportBuilder : IAccessReportBuilder
{
    /// <summary>
    /// <c>data-export.json</c>'s version, as <c>DataRights/data-export.schema.json</c> states it. A change to the JSON's
    /// shape or meaning bumps it, the schema and its reference (<c>data-export-schema.md</c>) in the same commit;
    /// <c>DataExportSchemaTests</c> fails when they disagree.
    /// </summary>
    internal const int CurrentSchemaVersion = 5;

    /// <summary>South Africa's offset from UTC, all year (as <see cref="ProgrammeCalendar" />): the zip's name (Q3).</summary>
    private static readonly TimeSpan SouthAfricanOffset = TimeSpan.FromHours(2);

    private readonly ApplicationDbContext _dbContext;
    private readonly IPortfolioPdfService _pdfService;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<AccessReportBuilder> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <param name="timeProvider">
    /// The download's moment, read once (T405): the JSON's <c>generatedOn</c>, the summary's "Record as on" day on the South
    /// African calendar (A1), the zip's name on the South African clock (Q3) and the summary's record. Defaults to the
    /// system clock; a test pins it.
    /// </param>
    /// <param name="logger">Where a summary that could not be made is reported (brief § 5, Q8); never with a name.</param>
    public AccessReportBuilder(
        ApplicationDbContext dbContext,
        IPortfolioPdfService pdfService,
        TimeProvider? timeProvider = null,
        ILogger<AccessReportBuilder>? logger = null)
    {
        _dbContext = dbContext;
        _pdfService = pdfService;
        _timeProvider = timeProvider ?? TimeProvider.System;
        _logger = logger ?? NullLogger<AccessReportBuilder>.Instance;
    }

    public async Task<AccessExportResult> BuildAsync(
        string userId,
        DataExportRequestRef request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var now = _timeProvider.GetUtcNow().UtcDateTime;

        // Version 2 (T130): a curriculum-progress entry became one semester's tally rather than a lifetime one,
        // so the same item now appears once per semester and each entry says which semester it is.
        // Version 3 (T405): a portfolio export entry says which document it was (Portfolio, StarCertificate or
        // DataExportSummary), since every kind Wombat produces is recorded in the one table.
        // Version 4 (T277): the audit section is every entry the person made, the archived ones too, each saying whether
        // it was archived; before, it was the newest 500 live entries, cut without saying so.
        // Version 5 (T139 review): the person's trainee profiles, each with its programme dates and its recorded leave.
        var report = new AccessReport { SchemaVersion = CurrentSchemaVersion, GeneratedOn = now };

        // Profile
        var user = await _dbContext.Users
            .Include(u => u.SpecialityScopes)
            .Include(u => u.SubSpecialityScopes)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is not null)
        {
            report.Profile = new ProfileSection
            {
                UserId = user.Id,
                Email = user.Email,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                InstitutionId = user.InstitutionId,
                ActingRole = user.ActingRole,
                SpecialityIds = user.SpecialityScopes.Select(s => s.SpecialityId).ToArray(),
                SubSpecialityIds = user.SubSpecialityScopes.Select(s => s.SubSpecialityId).ToArray()
            };
        }

        // Trainee profiles (T139 review): every programme of the person's, running or ended, with its dates and the leave
        // recorded on it (dated maternity and long sick leave). Oldest start first.
        var traineeProfiles = await _dbContext.Set<Wombat.Domain.Identity.TraineeProfile>()
            .AsNoTracking()
            .Include(p => p.Leave)
            .Where(p => p.UserId == userId)
            .OrderBy(p => p.ProgrammeStartDate)
            .ThenBy(p => p.Id)
            .ToListAsync(cancellationToken);
        report.TraineeProfiles = traineeProfiles
            .Select(p => new TraineeProfileSection
            {
                Id = p.Id,
                InstitutionId = p.InstitutionId,
                CurriculumId = p.CurriculumId,
                ProgrammeStartDate = p.ProgrammeStartDate,
                ExpectedCompletionDate = p.ExpectedCompletionDate,
                IsActive = p.IsActive,
                CompletedOn = p.CompletedOn,
                DeactivatedOn = p.DeactivatedOn,
                Leave = p.Leave
                    .OrderBy(l => l.FromDate)
                    .Select(l => new TraineeLeaveSection { FromDate = l.FromDate, ToDate = l.ToDate, Kind = l.Kind.ToString(), Days = l.Days })
                    .ToList()
            })
            .ToList();

        // Activities
        report.Activities = await _dbContext.Set<Activity>()
            .Where(a => a.SubjectUserId == userId || a.CreatedByUserId == userId)
            .Select(a => new ActivitySection
            {
                Id = a.Id,
                ActivityTypeId = a.ActivityTypeId,
                SubjectUserId = a.SubjectUserId,
                CreatedByUserId = a.CreatedByUserId,
                CurrentState = a.CurrentState,
                DataJson = a.DataJson,
                CreatedOn = a.CreatedOn,
                UpdatedOn = a.UpdatedOn
            })
            .ToListAsync(cancellationToken);

        // Committee reviews
        report.CommitteeReviews = await _dbContext.Set<CommitteeReview>()
            .Where(r => r.TraineeUserId == userId)
            .Include(r => r.Decisions)
            .Select(r => new CommitteeReviewSection
            {
                Id = r.Id,
                TraineeUserId = r.TraineeUserId,
                PanelId = r.PanelId,
                State = r.State.ToString(),
                ReviewPeriodFrom = r.ReviewPeriodFrom,
                ReviewPeriodTo = r.ReviewPeriodTo,
                ScheduledOn = r.ScheduledOn,
                DecisionCount = r.Decisions.Count
            })
            .ToListAsync(cancellationToken);

        // MSF campaigns (subject only — the user's feedback about them)
        report.MsfCampaigns = await _dbContext.Set<MsfCampaign>()
            .Where(c => c.SubjectUserId == userId)
            .Select(c => new MsfCampaignSection
            {
                Id = c.Id,
                TemplateId = c.TemplateId,
                // Which questionnaire it was: multi-source feedback or learner feedback, one aggregate for both (T164).
                Kind = c.Template.Kind.ToString(),
                State = c.State.ToString(),
                OpensOn = c.OpensOn,
                ClosesOn = c.ClosesOn
            })
            .ToListAsync(cancellationToken);

        // Curriculum progress
        report.CurriculumProgress = await _dbContext.Set<CurriculumItemProgress>()
            .Where(p => p.TraineeUserId == userId)
            .Select(p => new CurriculumProgressSection
            {
                CurriculumItemId = p.CurriculumItemId,
                AcademicYear = p.AcademicYear,
                Semester = p.Semester,
                CountsSoFar = p.CountsSoFar,
                MinimumLevelReachedCount = p.MinimumLevelReachedCount,
                LastObservedOn = p.LastObservedOn,
                LastObservedOnDeclared = p.LastObservedOnDeclared,
                LastUpdated = p.LastUpdated
            })
            .ToListAsync(cancellationToken);

        // Audit entries where the person is the actor: every one, the live log's and the archive's (T277). A subject
        // access answer is complete; until T277 it was the newest 500 live entries, cut without saying so, and an entry
        // the retention job had moved to the archive was in none. Newest first, ties settled by id (T262), the two
        // tables' entries in one order. An id is in one table or the other: the retention job moves, never copies.
        var liveEntries = await _dbContext.Set<AuditEntry>()
            .Where(e => e.ActorUserId == userId)
            .Select(e => new AuditEntrySection
            {
                Id = e.Id,
                OccurredAt = e.OccurredAt,
                Category = e.Category.ToString(),
                Action = e.Action,
                SubjectType = e.SubjectType,
                SubjectId = e.SubjectId,
                Success = e.Success,
                Archived = false
            })
            .ToListAsync(cancellationToken);

        var archivedEntries = await _dbContext.Set<AuditEntryArchive>()
            .Where(e => e.ActorUserId == userId)
            .Select(e => new AuditEntrySection
            {
                Id = e.Id,
                OccurredAt = e.OccurredAt,
                Category = e.Category.ToString(),
                Action = e.Action,
                SubjectType = e.SubjectType,
                SubjectId = e.SubjectId,
                Success = e.Success,
                Archived = true
            })
            .ToListAsync(cancellationToken);

        // Both tables are read whole into memory and merged here. A person's audit history is thousands of rows at most
        // today; one of hundreds of thousands would want the merge done in SQL (a UNION ALL ordered by the server) and the
        // JSON streamed, rather than this.
        // Guid's order is PostgreSQL's uuid order (both compare the value as its hex string reads), so this is the order
        // AuditEntryOrder.NewestFirst gives the live log.
        report.AuditEntries = liveEntries
            .Concat(archivedEntries)
            .OrderByDescending(e => e.OccurredAt)
            .ThenByDescending(e => e.Id)
            .ToList();

        // Portfolio exports
        report.PortfolioExports = await _dbContext.Set<PortfolioExport>()
            .Where(e => e.TraineeUserId == userId)
            .Select(e => new PortfolioExportSection
            {
                Id = e.Id,
                ExportedOn = e.ExportedOn,
                FileName = e.FileName,
                ContentHash = e.ContentHash,
                Kind = e.Kind.ToString()
            })
            .ToListAsync(cancellationToken);

        // Generate JSON
        var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(report, JsonOptions);

        // Generate PDF via portfolio service
        byte[]? pdfBytes = null;
        string? pdfHash = null;
        try
        {
            // T101 made the portfolio's CONTENTS obey the caller's read scope. The caller here is not
            // the operator running the export — it is the DATA SUBJECT. A subject access request must
            // return everything held about that person, so scoping the bundle to whoever clicked the
            // button would make the statutory answer incomplete. A principal carrying only the
            // subject's own id resolves, through WhereReadableBy, to exactly their own activities.
            var subjectPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, userId)],
                "data-subject-access-request"));

            var pdfResult = await _pdfService.GenerateAsync(
                new PortfolioExportRequest(
                    userId,
                    null,
                    null,
                    subjectPrincipal,
                    RecordDay: ProgrammeCalendar.DateOf(now),
                    DataExportRequest: request),
                cancellationToken);
            pdfBytes = pdfResult.PdfBytes;
            pdfHash = pdfResult.ContentHash;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // The summary is best-effort: the JSON is the authoritative machine-readable export, and the person still gets
            // it. But a zip without its summary is a fault to look at, never dropped silently (T405, brief § 5, Q8). The
            // line names the request and the exception's type only: an exception's message can carry a name.
            _logger.LogError(
                "The data-export summary for data-rights request {RequestId} could not be made ({ExceptionType}); the download holds data-export.json alone.",
                request.Id,
                exception.GetType().FullName);
        }

        // Bundle into ZIP
        using var memoryStream = new MemoryStream();
        using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
        {
            var jsonEntry = archive.CreateEntry(AccessExportResult.JsonFileName, CompressionLevel.Optimal);
            using (var jsonStream = jsonEntry.Open())
            {
                jsonStream.Write(jsonBytes);
            }

            if (pdfBytes is not null)
            {
                var pdfEntry = archive.CreateEntry(AccessExportResult.SummaryFileName, CompressionLevel.Optimal);
                using var pdfStream = pdfEntry.Open();
                pdfStream.Write(pdfBytes);
            }
        }

        var zipBytes = memoryStream.ToArray();
        return new AccessExportResult(zipBytes, ArchiveFileName(now), now, pdfHash);
    }

    /// <summary>
    /// The zip's name on the South African clock (T405, Q3): "data-export-20261129-084446.zip". 22:30 UTC is already the
    /// next day there, and the name says so.
    /// </summary>
    internal static string ArchiveFileName(DateTime utc)
    {
        var instant = utc.Kind == DateTimeKind.Utc ? utc : DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        return $"data-export-{(instant + SouthAfricanOffset).ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)}.zip";
    }

    // --- Internal DTOs for the JSON export ---

    private sealed class AccessReport
    {
        public int SchemaVersion { get; set; }
        public DateTime GeneratedOn { get; set; }
        public ProfileSection? Profile { get; set; }
        public List<TraineeProfileSection> TraineeProfiles { get; set; } = [];
        public List<ActivitySection> Activities { get; set; } = [];
        public List<CommitteeReviewSection> CommitteeReviews { get; set; } = [];
        public List<MsfCampaignSection> MsfCampaigns { get; set; } = [];
        public List<CurriculumProgressSection> CurriculumProgress { get; set; } = [];
        public List<AuditEntrySection> AuditEntries { get; set; } = [];
        public List<PortfolioExportSection> PortfolioExports { get; set; } = [];
    }

    private sealed class ProfileSection
    {
        public string UserId { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int? InstitutionId { get; set; }

        /// <summary>The acting role the person last chose, as stored with the account (T335); null until they first switch.</summary>
        public string? ActingRole { get; set; }

        public int[] SpecialityIds { get; set; } = [];
        public int[] SubSpecialityIds { get; set; } = [];
    }

    /// <summary>One programme of the person's (T139 review): its dates, and the leave that pushed its completion out.</summary>
    private sealed class TraineeProfileSection
    {
        public int Id { get; set; }
        public int InstitutionId { get; set; }
        public int CurriculumId { get; set; }
        public DateOnly ProgrammeStartDate { get; set; }
        public DateOnly ExpectedCompletionDate { get; set; }
        public bool IsActive { get; set; }
        public DateOnly? CompletedOn { get; set; }
        public DateOnly? DeactivatedOn { get; set; }
        public List<TraineeLeaveSection> Leave { get; set; } = [];
    }

    private sealed class TraineeLeaveSection
    {
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }

        /// <summary>Maternity or LongSick (<c>TraineeLeaveKind</c>).</summary>
        public string Kind { get; set; } = string.Empty;

        public int Days { get; set; }
    }

    private sealed class ActivitySection
    {
        public int Id { get; set; }
        public int ActivityTypeId { get; set; }
        public string SubjectUserId { get; set; } = string.Empty;
        public string CreatedByUserId { get; set; } = string.Empty;
        public string CurrentState { get; set; } = string.Empty;
        public string DataJson { get; set; } = "{}";
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    private sealed class CommitteeReviewSection
    {
        public int Id { get; set; }
        public string TraineeUserId { get; set; } = string.Empty;
        public int PanelId { get; set; }
        public string State { get; set; } = string.Empty;
        public DateOnly ReviewPeriodFrom { get; set; }
        public DateOnly ReviewPeriodTo { get; set; }
        public DateOnly ScheduledOn { get; set; }
        public int DecisionCount { get; set; }
    }

    private sealed class MsfCampaignSection
    {
        public int Id { get; set; }
        public int TemplateId { get; set; }
        public string Kind { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public DateOnly OpensOn { get; set; }
        public DateOnly ClosesOn { get; set; }
    }

    private sealed class CurriculumProgressSection
    {
        public int CurriculumItemId { get; set; }
        public int AcademicYear { get; set; }
        public int Semester { get; set; }
        public int CountsSoFar { get; set; }
        public int MinimumLevelReachedCount { get; set; }
        public DateOnly? LastObservedOn { get; set; }

        /// <summary>False when <see cref="LastObservedOn" /> is only the day a form was created, not a stated date (T219).</summary>
        public bool LastObservedOnDeclared { get; set; }

        public DateTime LastUpdated { get; set; }
    }

    private sealed class AuditEntrySection
    {
        public Guid Id { get; set; }
        public DateTime OccurredAt { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? SubjectType { get; set; }
        public Guid? SubjectId { get; set; }
        public bool Success { get; set; }

        /// <summary>True for an entry the retention job has moved from the live log to the archive (T277).</summary>
        public bool Archived { get; set; }
    }

    private sealed class PortfolioExportSection
    {
        public int Id { get; set; }
        public DateTime ExportedOn { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentHash { get; set; } = string.Empty;

        /// <summary>Which document: Portfolio, StarCertificate or DataExportSummary (T405).</summary>
        public string Kind { get; set; } = string.Empty;
    }
}
