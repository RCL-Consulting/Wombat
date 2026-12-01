using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.DataRights;
using Wombat.Application.Features.DataRights.Commands;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.DataRights;
using Wombat.Domain.Identity;
using Wombat.Domain.Reporting;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Application.Tests.DataRights;

/// <summary>
/// The data-export download (T387; T405, flow 20): who may download, and since T405 a command that passes the request to
/// the builder (cdS4) and records the summary it produced by its hash, so Verify answers for it (Q8).
/// </summary>
public sealed class DownloadAccessReportCommandHandlerTests
{
    private static readonly DateTime RequestedOn = new(2026, 11, 29, 6, 43, 0, DateTimeKind.Utc);
    private static readonly DateTime ProducedOn = new(2026, 11, 29, 6, 44, 46, DateTimeKind.Utc);
    private const string SummaryHash = "3f6c2a9d0b1e4f5a6c7d8e9f0a1b2c3d4e5f60718293a4b5c6d7e8f90a1b2c3d";

    private static ApplicationDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    private static ClaimsPrincipal UserPrincipal(string userId, params string[] roles)
    {
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, userId) };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }

    private static async Task<Guid> SeedCompletedAsync(
        ApplicationDbContext db,
        string ownerUserId,
        DataRightsRequestType type = DataRightsRequestType.Export)
    {
        var entity = DataRightsRequest.Create(ownerUserId, "Owner", type, "export please", RequestedOn);
        entity.Approve("admin-1", "ok", RequestedOn.AddMinutes(1));
        entity.Complete(RequestedOn.AddMinutes(1));
        db.Set<DataRightsRequest>().Add(entity);
        await db.SaveChangesAsync();
        return entity.Id;
    }

    /// <summary>A builder that records what it was asked for and answers with a fixed zip.</summary>
    private sealed class StubReportBuilder(string? summaryHash = SummaryHash) : IAccessReportBuilder
    {
        public List<(string UserId, DataExportRequestRef Request)> Calls { get; } = [];

        public Task<AccessExportResult> BuildAsync(string userId, DataExportRequestRef request, CancellationToken cancellationToken)
        {
            Calls.Add((userId, request));
            return Task.FromResult(new AccessExportResult([1, 2, 3, 4], "data-export-20261129-084446.zip", ProducedOn, summaryHash));
        }
    }

    [Fact]
    public async Task Download_AsOwnerOfCompletedExport_ReturnsReport()
    {
        await using var db = CreateDb();
        var id = await SeedCompletedAsync(db, "user-1");
        var handler = new DownloadAccessReportCommandHandler(db, new StubReportBuilder());

        var result = await handler.Handle(new DownloadAccessReportCommand(id, UserPrincipal("user-1")), CancellationToken.None);

        result.ZipBytes.Should().Equal(1, 2, 3, 4);
        result.FileName.Should().Be("data-export-20261129-084446.zip");
    }

    [Fact]
    public async Task Download_AsAdministrator_ReturnsReport()
    {
        await using var db = CreateDb();
        var id = await SeedCompletedAsync(db, "user-1");
        var handler = new DownloadAccessReportCommandHandler(db, new StubReportBuilder());

        var result = await handler.Handle(
            new DownloadAccessReportCommand(id, UserPrincipal("admin-1", WombatRoles.Administrator)),
            CancellationToken.None);

        result.ZipBytes.Should().HaveCount(4);
    }

    [Fact]
    public async Task Download_AsOtherUser_ThrowsUnauthorized_AndRecordsNothing()
    {
        await using var db = CreateDb();
        var id = await SeedCompletedAsync(db, "user-1");
        var builder = new StubReportBuilder();
        var handler = new DownloadAccessReportCommandHandler(db, builder);

        var act = () => handler.Handle(new DownloadAccessReportCommand(id, UserPrincipal("user-2")), CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        builder.Calls.Should().BeEmpty();
        (await db.Set<PortfolioExport>().CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Download_WhenNotCompleted_Throws()
    {
        await using var db = CreateDb();
        var entity = DataRightsRequest.Create("user-1", "Owner", DataRightsRequestType.Export, "export please", RequestedOn);
        db.Set<DataRightsRequest>().Add(entity); // still Submitted
        await db.SaveChangesAsync();
        var handler = new DownloadAccessReportCommandHandler(db, new StubReportBuilder());

        var act = () => handler.Handle(new DownloadAccessReportCommand(entity.Id, UserPrincipal("user-1")), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*completed*");
    }

    [Fact]
    public async Task Download_WhenRequestMissing_Throws()
    {
        await using var db = CreateDb();
        var handler = new DownloadAccessReportCommandHandler(db, new StubReportBuilder());

        var act = () => handler.Handle(new DownloadAccessReportCommand(Guid.NewGuid(), UserPrincipal("user-1")), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*not found*");
    }

    /// <summary>
    /// cdS4: the builder is handed the request itself, so the summary's box names its own type ("the Access request" or
    /// "the Export request") and when it was made, and the data subject is the requester, whoever downloads.
    /// </summary>
    [Theory]
    [InlineData(DataRightsRequestType.Access)]
    [InlineData(DataRightsRequestType.Export)]
    public async Task Download_PassesTheRequest_WithItsOwnType(DataRightsRequestType type)
    {
        await using var db = CreateDb();
        var id = await SeedCompletedAsync(db, "user-1", type);
        var builder = new StubReportBuilder();
        var handler = new DownloadAccessReportCommandHandler(db, builder);

        await handler.Handle(
            new DownloadAccessReportCommand(id, UserPrincipal("admin-1", WombatRoles.Administrator)),
            CancellationToken.None);

        builder.Calls.Should().ContainSingle()
            .Which.Should().Be(("user-1", new DataExportRequestRef(id, type, RequestedOn)));
    }

    /// <summary>
    /// Q8: each download records the summary it produced, by its SHA-256, kind DataExportSummary, with the request, the
    /// data subject, who downloaded it, the moment, the summary's name and the zip's.
    /// </summary>
    [Fact]
    public async Task Download_RecordsTheSummary_ByItsHash()
    {
        await using var db = CreateDb();
        var id = await SeedCompletedAsync(db, "user-1");
        var handler = new DownloadAccessReportCommandHandler(db, new StubReportBuilder());

        await handler.Handle(
            new DownloadAccessReportCommand(id, UserPrincipal("admin-1", WombatRoles.Administrator)),
            CancellationToken.None);

        var row = await db.Set<PortfolioExport>().SingleAsync();
        row.Kind.Should().Be(ProducedDocumentKind.DataExportSummary);
        row.ContentHash.Should().Be(SummaryHash);
        row.DataRightsRequestId.Should().Be(id);
        row.TraineeUserId.Should().Be("user-1", "the data subject is the requester");
        row.ExportedByUserId.Should().Be("admin-1", "the one who downloaded it");
        row.ExportedOn.Should().Be(ProducedOn);
        row.FileName.Should().Be("portfolio-summary.pdf");
        row.ArchiveFileName.Should().Be("data-export-20261129-084446.zip");
        row.FilterFromDate.Should().BeNull();
        row.FilterToDate.Should().BeNull();
        row.EntrustmentDecisionId.Should().BeNull();
    }

    [Fact]
    public async Task Download_TwiceRecordsTwoRows()
    {
        await using var db = CreateDb();
        var id = await SeedCompletedAsync(db, "user-1");
        var handler = new DownloadAccessReportCommandHandler(db, new StubReportBuilder());

        await handler.Handle(new DownloadAccessReportCommand(id, UserPrincipal("user-1")), CancellationToken.None);
        await handler.Handle(new DownloadAccessReportCommand(id, UserPrincipal("user-1")), CancellationToken.None);

        (await db.Set<PortfolioExport>().CountAsync(row => row.DataRightsRequestId == id)).Should().Be(2);
    }

    /// <summary>A zip whose summary could not be made holds data-export.json alone; there is nothing to verify, so no row.</summary>
    [Fact]
    public async Task Download_WithNoSummary_RecordsNothing()
    {
        await using var db = CreateDb();
        var id = await SeedCompletedAsync(db, "user-1");
        var handler = new DownloadAccessReportCommandHandler(db, new StubReportBuilder(summaryHash: null));

        var result = await handler.Handle(new DownloadAccessReportCommand(id, UserPrincipal("user-1")), CancellationToken.None);

        result.ZipBytes.Should().HaveCount(4, "the person still gets the JSON");
        (await db.Set<PortfolioExport>().CountAsync()).Should().Be(0);
    }
}
