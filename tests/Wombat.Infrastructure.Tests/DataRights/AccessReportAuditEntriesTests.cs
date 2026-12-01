using System.IO.Compression;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.Audit;
using Wombat.Infrastructure.DataRights;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Tests.Reporting;

namespace Wombat.Infrastructure.Tests.DataRights;

/// <summary>
/// T277: the access report lists every audit entry its subject made, the live log's and the archive's, each saying
/// whether it was archived, newest first with ties settled by id (T262). Until T277 it took the newest 500 live entries
/// without saying so. The same on PostgreSQL is <c>AuditEntryOrderPostgresTests</c>.
/// </summary>
public sealed class AccessReportAuditEntriesTests
{
    private const string Subject = "t262-subject";

    [Fact]
    public async Task EveryEntry_LiveAndArchived_IsListed_NewestFirst_TiesByIdDown()
    {
        await using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

        var tie = new DateTime(2026, 9, 20, 10, 0, 0, DateTimeKind.Utc);

        // Three newer entries with the lowest ids, then 500 on one timestamp, added lowest id first: 503 live, past the
        // 500 the report once stopped at. Then two the retention job archived, one older than everything and one inside
        // the tie, so the two tables' entries are listed in one order.
        db.AuditEntries.Add(Entry(1, tie.AddSeconds(3)));
        db.AuditEntries.Add(Entry(2, tie.AddSeconds(2)));
        db.AuditEntries.Add(Entry(3, tie.AddSeconds(1)));
        db.AuditEntries.AddRange(Enumerable.Range(4, 500).Select(n => Entry(n, tie)));
        db.AuditEntryArchives.Add(Archived(1_000, tie));
        db.AuditEntryArchives.Add(Archived(1_001, tie.AddYears(-3)));
        var othersArchived = Archived(1_002, tie);
        othersArchived.ActorUserId = "someone-else";
        db.AuditEntryArchives.Add(othersArchived);

        // Someone else's, newer than everything: not in the subject's report.
        var other = AuditEntry.Create(tie.AddMinutes(1), AuditCategory.Command, "Other", true, actorUserId: "someone-else");
        other.Id = new Guid("00000000-0000-0000-0000-999999999999");
        db.AuditEntries.Add(other);
        await db.SaveChangesAsync();

        var export = await new AccessReportBuilder(db, new NoPortfolio()).BuildAsync(Subject, PortfolioDataFixture.SummaryRequest, CancellationToken.None);

        using var zip = new ZipArchive(new MemoryStream(export.ZipBytes), ZipArchiveMode.Read);
        await using var json = zip.GetEntry("data-export.json")!.Open();
        using var document = await JsonDocument.ParseAsync(json);
        var entries = document.RootElement.GetProperty("auditEntries").EnumerateArray()
            .Select(entry => (Number: int.Parse(entry.GetProperty("id").GetString()![^12..]), Archived: entry.GetProperty("archived").GetBoolean()))
            .ToList();

        document.RootElement.GetProperty("schemaVersion").GetInt32().Should().Be(4);
        entries.Select(entry => entry.Number).Should().Equal(
            new[] { 1, 2, 3, 1_000 }.Concat(Enumerable.Range(4, 500).Reverse()).Append(1_001),
            "every entry the subject made, the three newer first, then the tie from its highest id down, the archived one " +
            "among it, and the archived older one last; none cut, and nobody else's");
        entries.Where(entry => entry.Archived).Select(entry => entry.Number).Should().BeEquivalentTo([1_000, 1_001]);
    }

    private static AuditEntryArchive Archived(int number, DateTime occurredAt)
    {
        var entry = Entry(number, occurredAt);
        return new AuditEntryArchive
        {
            Id = entry.Id,
            OccurredAt = entry.OccurredAt,
            ActorUserId = entry.ActorUserId,
            Category = entry.Category,
            Action = entry.Action,
            SummaryJson = entry.SummaryJson,
            Success = entry.Success,
            ArchivedAt = occurredAt.AddYears(2)
        };
    }

    /// <summary>An entry by the subject whose id is <paramref name="number" /> in its last group, so the ids sort as the numbers do.</summary>
    private static AuditEntry Entry(int number, DateTime occurredAt)
    {
        var entry = AuditEntry.Create(occurredAt, AuditCategory.Command, $"Cmd{number}", true, actorUserId: Subject);
        entry.Id = new Guid($"00000000-0000-0000-0000-{number:D12}");
        return entry;
    }

    /// <summary>The PDF is best-effort in the report, and not what this test reads.</summary>
    private sealed class NoPortfolio : IPortfolioPdfService
    {
        public Task<PortfolioExportResult> GenerateAsync(PortfolioExportRequest request, CancellationToken cancellationToken)
            => throw new NotSupportedException("The PDF is not part of this test.");
    }
}
