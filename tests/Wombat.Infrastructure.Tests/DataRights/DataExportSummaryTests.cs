using System.IO.Compression;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Wombat.Application.Features.DataRights;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.Curricula;
using Wombat.Domain.DataRights;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Domain.Reporting;
using Wombat.Infrastructure.DataRights;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Reporting;
using Wombat.Infrastructure.Tests.Reporting;

namespace Wombat.Infrastructure.Tests.DataRights;

/// <summary>
/// T405 (flow 20), lane D: the data-export download's builder. The summary is told which request it belongs to and prints
/// its own type (cdS4, R3-D01); the zip is named on the South African clock (Q3); the download's moment is read once; a
/// summary that cannot be made is logged, never dropped silently, and the JSON still goes (brief § 5, Q8); the result
/// carries the summary's SHA-256 for its record (Q8); the JSON says each recorded document's kind.
/// </summary>
[Collection(QuestPdfRenderingCollection.Name)]
public sealed partial class DataExportSummaryTests
{
    private const string Subject = "t405-subject";

    /// <summary>06:44:46 UTC, 08:44:46 SAST: Dr Dlamini's download at A.1.5 (R3-V03).</summary>
    private static readonly DateTimeOffset Downloaded = new(2026, 11, 29, 6, 44, 46, TimeSpan.Zero);

    private static readonly DataExportRequestRef ExportRequest = new(
        new Guid("01a2260b-d271-7f6c-bf65-c3fac7e704e8"),
        DataRightsRequestType.Export,
        new DateTime(2026, 11, 29, 6, 43, 0, DateTimeKind.Utc));

    static DataExportSummaryTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    [Fact]
    public async Task TheZip_IsNamedOnTheSouthAfricanClock()
    {
        await using var db = Db();
        var export = await new AccessReportBuilder(db, new Capturing(), new FixedClock(Downloaded))
            .BuildAsync(Subject, ExportRequest, CancellationToken.None);

        export.FileName.Should().Be("data-export-20261129-084446.zip", "R3-V03: the name is South African, not UTC's 064446");
        export.ProducedOnUtc.Should().Be(Downloaded.UtcDateTime);
    }

    /// <summary>22:30 UTC is already tomorrow in South Africa: the zip's name and the summary's record day both say so.</summary>
    [Fact]
    public async Task At2230Utc_TheNameAndTheRecordDay_AreTomorrows()
    {
        await using var db = Db();
        var pdf = new Capturing();
        var export = await new AccessReportBuilder(db, pdf, new FixedClock(new DateTimeOffset(2026, 11, 29, 22, 30, 0, TimeSpan.Zero)))
            .BuildAsync(Subject, ExportRequest, CancellationToken.None);

        export.FileName.Should().Be("data-export-20261130-003000.zip");
        pdf.Request!.RecordDay.Should().Be(new DateOnly(2026, 11, 30));
    }

    /// <summary>cdS4: the request reaches the summary whole, and the summary covers the whole record as its subject.</summary>
    [Fact]
    public async Task TheRequest_ReachesTheSummary()
    {
        await using var db = Db();
        var pdf = new Capturing();
        var export = await new AccessReportBuilder(db, pdf, new FixedClock(Downloaded))
            .BuildAsync(Subject, ExportRequest, CancellationToken.None);

        pdf.Request!.DataExportRequest.Should().Be(ExportRequest);
        pdf.Request.TraineeUserId.Should().Be(Subject);
        pdf.Request.FromDate.Should().BeNull();
        pdf.Request.ToDate.Should().BeNull();
        pdf.Request.Principal.FindFirst(ClaimTypes.NameIdentifier)!.Value.Should().Be(Subject);
        export.SummaryContentHash.Should().Be(Capturing.Hash);
        Entries(export).Should().Equal("data-export.json", "portfolio-summary.pdf");
    }

    /// <summary>
    /// Brief § 5 ("a failed summary is dropped silently"), Q8: the failure is logged with the request's id and the
    /// exception's type, never its message (which can carry a name); the zip still holds the JSON; nothing is recorded.
    /// </summary>
    [Fact]
    public async Task AThrowingSummary_IsLogged_AndTheZipStillHoldsTheJson()
    {
        await using var db = Db();
        var logger = new ListLogger();
        var export = await new AccessReportBuilder(db, new Throwing(), new FixedClock(Downloaded), logger)
            .BuildAsync(Subject, ExportRequest, CancellationToken.None);

        Entries(export).Should().Equal("data-export.json");
        export.SummaryContentHash.Should().BeNull();

        var entry = logger.Entries.Should().ContainSingle().Subject;
        entry.Level.Should().Be(LogLevel.Error);
        entry.Message.Should().Contain(ExportRequest.Id.ToString()).And.Contain(typeof(InvalidOperationException).FullName!);
        entry.Message.Should().NotContain("Anele", "the exception's message, which named the subject, is not logged");
        entry.Exception.Should().BeNull("the exception object carries its message into the log");
    }

    [Fact]
    public async Task ACancelledDownload_IsNotSwallowed()
    {
        await using var db = Db();
        var act = () => new AccessReportBuilder(db, new Cancelled(), new FixedClock(Downloaded))
            .BuildAsync(Subject, ExportRequest, CancellationToken.None);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    /// <summary>Schema version 3 (now 4, T277): each recorded document says its kind, since all three kinds share the record.</summary>
    [Fact]
    public async Task TheJson_SaysEachRecordedDocumentsKind()
    {
        await using var db = Db();
        db.Set<PortfolioExport>().AddRange(
            new PortfolioExport { TraineeUserId = Subject, ExportedByUserId = Subject, ContentHash = "aa", FileName = "p.pdf" },
            new PortfolioExport
            {
                TraineeUserId = Subject, ExportedByUserId = Subject, ContentHash = "bb", FileName = "portfolio-summary.pdf",
                Kind = ProducedDocumentKind.DataExportSummary, DataRightsRequestId = ExportRequest.Id
            });
        await db.SaveChangesAsync();

        var export = await new AccessReportBuilder(db, new Capturing(), new FixedClock(Downloaded))
            .BuildAsync(Subject, ExportRequest, CancellationToken.None);

        using var document = Json(export);
        document.RootElement.GetProperty("schemaVersion").GetInt32().Should().Be(4);
        document.RootElement.GetProperty("generatedOn").GetDateTime().Should().Be(Downloaded.UtcDateTime);
        document.RootElement.GetProperty("portfolioExports").EnumerateArray()
            .Select(row => (row.GetProperty("contentHash").GetString(), row.GetProperty("kind").GetString()))
            .OrderBy(row => row.Item1)
            .Should().Equal(("aa", "Portfolio"), ("bb", "DataExportSummary"));
    }

    /// <summary>
    /// R3-D01 rendered through the builder and the real portfolio service: the summary's eyebrow, its request box naming
    /// the request's own type (cdS4: "Export request" is wrong for an Access request), "Record as on" the download's
    /// South African day, "Every activity on record"; no GUID on any page; the result's hash is the PDF's.
    /// </summary>
    [Theory]
    [InlineData(DataRightsRequestType.Export, "Export")]
    [InlineData(DataRightsRequestType.Access, "Access")]
    public async Task TheSummary_PrintsItsOwnRequest(DataRightsRequestType type, string word)
    {
        await using var db = Db();
        await SeedProgrammeAsync(db);
        var request = ExportRequest with { Type = type };

        var export = await new AccessReportBuilder(db, Portfolio(db), new FixedClock(Downloaded))
            .BuildAsync(Subject, request, CancellationToken.None);

        var pdf = Pdf(export);
        export.SummaryContentHash.Should().Be(Convert.ToHexStringLower(SHA256.HashData(pdf)));
        var pages = PdfTextLayer.Pages(pdf);
        PdfAssert.NoGuid(pages);
        InOrder(PdfFrameTests.Flat(pages[0]),
            "Kgosi Kgari Teaching Hospital",
            "PORTFOLIO · DATA EXPORT",
            "Anele Dlamini",
            "On 29 November 2026, Anele Dlamini is in training year 3 of the programme, which started on 15 January 2024.",
            $"Part of Anele Dlamini’s data export: the {word} request made 2026-11-29 08:43 SAST. It is the data-export summary of the whole record, with no period, beside data-export.json in the same download.",
            "Record as on 2026-11-29",
            "Programme dates From 2024-01-15 · Running · training year 3",
            "Activities in this file Every activity on record",
            "Not limited by the period STARs, committee decisions and Multi-Source Feedback",
            "Issued by Kgosi Kgari Teaching Hospital",
            "Contents",
            "Checking this file",
            "Anyone holding this file can check that Wombat produced this data-export summary, without an account:");
        string.Join(" ", pages).Should().NotContain(word == "Access" ? "Export request" : "Access request");
    }

    /// <summary>T078, A1: two downloads at the same moment give the same summary, byte for byte.</summary>
    [Fact]
    public async Task TwoDownloadsOnOneDay_GiveOneSummary()
    {
        await using var db = Db();
        await SeedProgrammeAsync(db);

        await PdfAssert.SameBytes(async () => Pdf(await new AccessReportBuilder(db, Portfolio(db), new FixedClock(Downloaded))
            .BuildAsync(Subject, ExportRequest, CancellationToken.None)));
    }

    private static ApplicationDbContext Db()
        => new(new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static PortfolioPdfService Portfolio(ApplicationDbContext db) => new(db, new MsfAggregationService());

    /// <summary>Dr Dlamini at Kgosi Kgari, running since 2024-01-15 (R3-D01), with no activities.</summary>
    private static async Task SeedProgrammeAsync(ApplicationDbContext db)
    {
        db.Set<WombatIdentityUser>().Add(new WombatIdentityUser { Id = Subject, FirstName = "Anele", LastName = "Dlamini" });
        db.Set<Institution>().Add(new Institution { Id = 1, Name = "Kgosi Kgari Teaching Hospital", ShortCode = "KGK" });
        db.Set<Speciality>().Add(new Speciality { Id = 1, CollegeId = 1, Name = "Paediatrics" });
        db.Set<SubSpeciality>().Add(new SubSpeciality { Id = 1, SpecialityId = 1, Name = "Paediatrics" });
        db.Set<Curriculum>().Add(new Curriculum { Id = 1, SubSpecialityId = 1, Name = "Paediatric EPA Curriculum", Version = "11.1" });
        db.Set<TraineeProfile>().Add(new TraineeProfile
        {
            Id = 1,
            UserId = Subject,
            InstitutionId = 1,
            CurriculumId = 1,
            ProgrammeStartDate = new DateOnly(2024, 1, 15),
            ExpectedCompletionDate = new DateOnly(2028, 1, 14),
            IsActive = true
        });
        await db.SaveChangesAsync();
    }

    private static IReadOnlyList<string> Entries(AccessExportResult export)
    {
        using var zip = new ZipArchive(new MemoryStream(export.ZipBytes), ZipArchiveMode.Read);
        return zip.Entries.Select(entry => entry.FullName).ToList();
    }

    private static JsonDocument Json(AccessExportResult export)
    {
        using var zip = new ZipArchive(new MemoryStream(export.ZipBytes), ZipArchiveMode.Read);
        using var stream = zip.GetEntry("data-export.json")!.Open();
        return JsonDocument.Parse(stream);
    }

    private static byte[] Pdf(AccessExportResult export)
    {
        using var zip = new ZipArchive(new MemoryStream(export.ZipBytes), ZipArchiveMode.Read);
        var entry = zip.GetEntry("portfolio-summary.pdf")
            ?? throw new InvalidOperationException("The download carried no summary: its render threw.");
        using var stream = entry.Open();
        using var bytes = new MemoryStream();
        stream.CopyTo(bytes);
        return bytes.ToArray();
    }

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

    private sealed class Capturing : IPortfolioPdfService
    {
        public const string Hash = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";

        public PortfolioExportRequest? Request { get; private set; }

        public Task<PortfolioExportResult> GenerateAsync(PortfolioExportRequest request, CancellationToken cancellationToken)
        {
            Request = request;
            return Task.FromResult(new PortfolioExportResult([0x25, 0x50, 0x44, 0x46], "portfolio.pdf", Hash));
        }
    }

    private sealed class Throwing : IPortfolioPdfService
    {
        public Task<PortfolioExportResult> GenerateAsync(PortfolioExportRequest request, CancellationToken cancellationToken)
            => throw new InvalidOperationException("Anele Dlamini's portfolio could not be composed.");
    }

    private sealed class Cancelled : IPortfolioPdfService
    {
        public Task<PortfolioExportResult> GenerateAsync(PortfolioExportRequest request, CancellationToken cancellationToken)
            => throw new OperationCanceledException();
    }

    private sealed class ListLogger : ILogger<AccessReportBuilder>
    {
        public List<(LogLevel Level, string Message, Exception? Exception)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => Entries.Add((logLevel, formatter(state, exception), exception));
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
