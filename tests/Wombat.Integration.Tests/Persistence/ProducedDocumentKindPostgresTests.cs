using System.Globalization;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;
using Wombat.Domain.Reporting;
using Wombat.Infrastructure.Persistence;
using Wombat.Integration.Tests.TestSupport;

namespace Wombat.Integration.Tests.Persistence;

/// <summary>
/// T405 (flow 20, Q8, cdS14; build-contracts § 0.7) on a real PostgreSQL server: the <c>T405_ProducedDocumentKind</c>
/// migration, reached through the migrator so a migration EF does not discover (a missing Designer file) fails here. A row
/// recorded before it is a portfolio (Kind 1, never 0); the three new columns are nullable; the (ContentHash, Kind) index
/// exists; a certificate's and a summary's rows are written and read back.
/// </summary>
/// <remarks>
/// Isolated as <c>ExpiryNoticePostgresTests</c> is: a migrated schema of its own (<c>it_&lt;guid&gt;</c>), dropped in a
/// finally and again on dispose.
/// </remarks>
public sealed class ProducedDocumentKindPostgresTests : IAsyncLifetime
{
    private const string PreviousMigration = "20261128142210_T403_ExpiryNoticeStage";

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task ARowRecordedBefore_IsAPortfolio_AndEveryKindIsKept()
    {
        try
        {
            var schema = await _schemas.CreateAsync();
            await using (var db = NewContext(schema))
            {
                await db.GetService<IMigrator>().MigrateAsync(PreviousMigration);
            }

            await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
            {
                await ExecuteAsync(connection,
                    """INSERT INTO "PortfolioExports" ("TraineeUserId", "ExportedByUserId", "ExportedOn", "ContentHash", "FileName") VALUES ('trainee-t405', 'trainee-t405', '2026-11-29T06:00:00Z', 'aaaa', 'portfolio-aaaa.pdf')""");
            }

            await using (var db = NewContext(schema))
            {
                await db.Database.MigrateAsync();
                (await db.Database.GetAppliedMigrationsAsync()).Should()
                    .Contain(id => id.EndsWith("_T405_ProducedDocumentKind", StringComparison.Ordinal));
            }

            await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
            {
                (await ScalarAsync<int>(connection, """SELECT "Kind" FROM "PortfolioExports" WHERE "ContentHash" = 'aaaa'"""))
                    .Should().Be(1, "a row recorded before T405 is a portfolio export");
                foreach (var column in new[] { "EntrustmentDecisionId", "DataRightsRequestId", "ArchiveFileName" })
                {
                    (await ScalarAsync<string>(connection,
                            $"""SELECT is_nullable FROM information_schema.columns WHERE table_schema = current_schema() AND table_name = 'PortfolioExports' AND column_name = '{column}'"""))
                        .Should().Be("YES", $"{column} holds a value for one kind only");
                }

                (await ScalarAsync<long>(connection,
                        """SELECT COUNT(*) FROM pg_indexes WHERE schemaname = current_schema() AND tablename = 'PortfolioExports' AND indexname = 'IX_PortfolioExports_ContentHash_Kind'"""))
                    .Should().Be(1);
            }

            var request = Guid.NewGuid();
            await using (var db = NewContext(schema))
            {
                db.Set<PortfolioExport>().AddRange(
                    new PortfolioExport
                    {
                        TraineeUserId = "trainee-t405", ExportedByUserId = "trainee-t405",
                        ExportedOn = new DateTime(2026, 11, 29, 6, 5, 0, DateTimeKind.Utc), ContentHash = "bbbb",
                        FileName = "star-certificate-PAED-010-2-bbbbbbbb.pdf", Kind = ProducedDocumentKind.StarCertificate,
                        EntrustmentDecisionId = 2
                    },
                    new PortfolioExport
                    {
                        TraineeUserId = "trainee-t405", ExportedByUserId = "trainee-t405",
                        ExportedOn = new DateTime(2026, 11, 29, 6, 43, 0, DateTimeKind.Utc), ContentHash = "cccc",
                        FileName = "portfolio-summary.pdf", Kind = ProducedDocumentKind.DataExportSummary,
                        DataRightsRequestId = request, ArchiveFileName = "data-export-trainee-t405-20261129.zip"
                    });
                await db.SaveChangesAsync();
            }

            await using (var db = NewContext(schema))
            {
                var rows = await db.Set<PortfolioExport>().AsNoTracking().ToDictionaryAsync(row => row.ContentHash);
                rows["aaaa"].Kind.Should().Be(ProducedDocumentKind.Portfolio);
                rows["aaaa"].EntrustmentDecisionId.Should().BeNull();
                rows["bbbb"].Kind.Should().Be(ProducedDocumentKind.StarCertificate);
                rows["bbbb"].EntrustmentDecisionId.Should().Be(2);
                rows["cccc"].Kind.Should().Be(ProducedDocumentKind.DataExportSummary);
                rows["cccc"].DataRightsRequestId.Should().Be(request);
                rows["cccc"].ArchiveFileName.Should().Be("data-export-trainee-t405-20261129.zip");
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    private static async Task ExecuteAsync(NpgsqlConnection connection, string sql)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<T> ScalarAsync<T>(NpgsqlConnection connection, string sql)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        var value = await command.ExecuteScalarAsync();
        return (T)Convert.ChangeType(value!, typeof(T), CultureInfo.InvariantCulture);
    }

    private static ApplicationDbContext NewContext(string schema)
        => new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(TestDatabase.SchemaConnectionString(schema))
            .Options);
}
