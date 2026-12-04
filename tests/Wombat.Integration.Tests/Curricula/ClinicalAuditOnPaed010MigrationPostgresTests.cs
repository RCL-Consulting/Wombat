using System.Globalization;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Npgsql;
using Wombat.Domain.Curricula;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Persistence.Migrations;

namespace Wombat.Integration.Tests.Curricula;

/// <summary>
/// T439 on a real PostgreSQL server: the one-off stamp that adds the clinical audit to the catalogue's PAED-010 item,
/// which the College added to EPA 10's instruments on 2026-12-04 (D45 revised).
/// </summary>
/// <remarks>
/// <para>
/// The unit suites run on EF InMemory, which never runs a migration, so the hand-written UPDATE in
/// <c>T439_ClinicalAuditOnPaed010</c> is exercised nowhere else. Stored lists are read back through
/// <see cref="CurriculumItem.ParsePermittedTools" />, never compared as text: Postgres re-renders <c>jsonb</c>.
/// </para>
/// <para>
/// The schema helpers follow <see cref="DemoCurriculumScalePinMigrationPostgresTests" />: each test runs on a schema of
/// its own, registered before it is created and dropped in a <c>finally</c>, with <see cref="DisposeAsync" /> as a
/// backstop.
/// </para>
/// </remarks>
public sealed class ClinicalAuditOnPaed010MigrationPostgresTests : IAsyncLifetime
{
    private const string T439Migration = "20261204062935_T439_ClinicalAuditOnPaed010";
    private const string Paed010List = """["direct_observation","msf"]""";

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    /// <summary>
    /// A database in production's shape: the catalogue's PAED-010 item holding Annexure A's list as T122 stamped it.
    /// The migration adds the audit to it, in ordinal order, and touches no decoy.
    /// </summary>
    [Fact]
    public async Task Migration_OnAPreT439Database_AddsTheAuditToTheCataloguesPaed010Item_Only()
    {
        try
        {
            var fixture = await ArrangePreT439DatabaseAsync(Paed010List);

            await using (var db = NewContext(fixture.Schema))
            {
                await db.Database.MigrateAsync();
                (await db.Database.GetAppliedMigrationsAsync()).Should().Contain(T439Migration);
            }

            var lists = await StoredListsAsync(fixture.Schema);
            lists[fixture.Target].Should().Equal(["clinical_audit", "direct_observation", "msf"]);
            (await StoredEqualsAsync(fixture.Schema, fixture.Target, CurriculumItem.NormalizePermittedToolsJson(["clinical_audit", "direct_observation", "msf"])))
                .Should().BeTrue("the stamp writes the normaliser's ordinal order, so a migrated database and a seeded one hold the same jsonb");

            foreach (var (decoy, id) in fixture.Decoys)
            {
                lists[id].Should().Equal(CurriculumItem.ParsePermittedTools(Paed010List), $"the migration must not touch {decoy}");
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>
    /// Run again, the statement matches nothing: the key is already there. Nor does it rewrite a list that already
    /// holds the audit in another order, since membership is tested on <c>jsonb</c>, never as text.
    /// </summary>
    [Fact]
    public async Task MigrationSql_IsIdempotent_AndLeavesAListThatAlreadyHoldsTheAuditAsItIs()
    {
        try
        {
            var fixture = await ArrangePreT439DatabaseAsync(Paed010List);

            await using (var db = NewContext(fixture.Schema))
            {
                await db.Database.MigrateAsync();
            }

            (await ExecuteAsync(fixture.Schema, T439Sql())).Should().Be(0, "a second run finds the key already present");

            await ExecuteAsync(fixture.Schema, """UPDATE "CurriculumItems" SET "PermittedToolsJson" = $1::jsonb WHERE "Id" = $2""",
                """["msf", "clinical_audit"]""", fixture.Target);
            (await ExecuteAsync(fixture.Schema, T439Sql())).Should().Be(0, "an administrator who already added the audit is left alone");
            (await StoredListsAsync(fixture.Schema))[fixture.Target].Should().Equal(["clinical_audit", "msf"]);
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>
    /// The stamp adds to the stored list rather than writing the catalogue's, so an administrator's own list keeps its
    /// keys; and it leaves a null alone, because null means any instrument (D21), which already permits the audit.
    /// </summary>
    [Theory]
    [InlineData("""["msf","cbd"]""", new[] { "cbd", "clinical_audit", "msf" })]
    [InlineData(null, new string[0])]
    public async Task Migration_AddsToAnAdministratorsList_AndLeavesAnyInstrumentAlone(string? storedJson, string[] expected)
    {
        try
        {
            var fixture = await ArrangePreT439DatabaseAsync(storedJson);

            await using (var db = NewContext(fixture.Schema))
            {
                await db.Database.MigrateAsync();
            }

            (await StoredListsAsync(fixture.Schema))[fixture.Target].Should().Equal(expected);
            if (storedJson is null)
            {
                (await StoredEqualsAsync(fixture.Schema, fixture.Target, null)).Should().BeTrue("an unrestricted item must not become a one-instrument list");
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>Down takes the audit back out of the same item and nothing else.</summary>
    [Fact]
    public async Task Down_TakesTheAuditBackOut_OfThatItemOnly()
    {
        try
        {
            var fixture = await ArrangePreT439DatabaseAsync(Paed010List);

            await using (var db = NewContext(fixture.Schema))
            {
                await db.Database.MigrateAsync();
            }

            await ExecuteAsync(fixture.Schema, T439_ClinicalAuditOnPaed010.BuildRemoveClinicalAudit());

            var lists = await StoredListsAsync(fixture.Schema);
            lists[fixture.Target].Should().Equal(["direct_observation", "msf"]);
            foreach (var (decoy, id) in fixture.Decoys)
            {
                lists[id].Should().Equal(["direct_observation", "msf"], $"Down must not touch {decoy}");
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>
    /// The catalogue's rows as T221 keyed them, migrated to just before T439, with the target item holding
    /// <paramref name="targetJson" /> and a decoy for each clause of the statement, each holding EPA 10's old list.
    /// </summary>
    private async Task<PreT439Fixture> ArrangePreT439DatabaseAsync(string? targetJson)
    {
        var schema = await _schemas.CreateAsync();

        await using (var db = NewContext(schema))
        {
            await db.GetService<IMigrator>().MigrateAsync(MigrationBeforeT439(db));
            (await db.Database.GetPendingMigrationsAsync()).First().Should().Be(T439Migration, "guard: the schema stops just before T439");
        }

        var decoys = new Dictionary<string, int>(StringComparer.Ordinal);
        int target;

        await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
        {
            var hospital = await InsertAsync(connection,
                """INSERT INTO "Institutions" ("Name", "ShortCode", "CreatedOn", "IsActive") VALUES ('Legacy Hospital', 'LEGACY', now(), TRUE) RETURNING "Id" """);
            var cpsa = await InsertAsync(connection,
                """INSERT INTO "Colleges" ("Name", "ShortCode", "CreatedOn", "IsActive", "SeedKey") VALUES ('CPSA', 'CPSA', now(), TRUE, 'cpsa') RETURNING "Id" """);
            var paediatrics = await InsertAsync(connection,
                """INSERT INTO "Specialities" ("CollegeId", "Name", "IsActive", "SeedKey") VALUES ($1, 'Paediatrics', TRUE, 'cpsa:paediatrics') RETURNING "Id" """,
                cpsa);
            var subSpeciality = await InsertAsync(connection,
                """INSERT INTO "SubSpecialities" ("SpecialityId", "Name", "IsActive", "SeedKey") VALUES ($1, 'Paediatrics', TRUE, 'cpsa:paediatrics:paediatrics') RETURNING "Id" """,
                paediatrics);

            var paed010 = await InsertEpaAsync(connection, subSpeciality, "PAED-010", T439_ClinicalAuditOnPaed010.EpaSeedKey);
            var paed009 = await InsertEpaAsync(connection, subSpeciality, "PAED-009", "cpsa:paediatrics:epa:PAED-009");

            var v111 = await InsertCurriculumAsync(connection, subSpeciality, "11.1", T439_ClinicalAuditOnPaed010.CurriculumSeedKey);
            var clone = await InsertCurriculumAsync(connection, subSpeciality, "11.2", null);

            target = await InsertCurriculumItemAsync(connection, v111, paed010, owningInstitutionId: null, targetJson);

            // Pins e."SeedKey": another EPA's national item in the same curriculum.
            decoys["PAED-009's item in v11.1"] = await InsertCurriculumItemAsync(connection, v111, paed009, owningInstitutionId: null, Paed010List);
            // Pins c."SeedKey": a clone at another version is its author's.
            decoys["PAED-010's item in a clone at 11.2"] = await InsertCurriculumItemAsync(connection, clone, paed010, owningInstitutionId: null, Paed010List);
            // No decoy pins ci."OwningInstitutionId": an institution's own item on PAED-010 in v11.1 cannot sit beside the
            // national target, which T223's EX_CurriculumItems_EpaOncePerInstitution refuses. The migration's condition stays,
            // as a guard on a database where the national item is gone. The institution row is kept for the other decoys'
            // shape. (Fixed 2026-12-04 on the Integration run.)
            _ = hospital;
        }

        return new PreT439Fixture(schema, target, decoys);
    }

    private static string MigrationBeforeT439(ApplicationDbContext db)
    {
        var migrations = db.Database.GetMigrations().Order(StringComparer.Ordinal).ToList();
        var index = migrations.IndexOf(T439Migration);
        index.Should().BePositive("guard: T439 is in the assembly, and is not its first migration");
        return migrations[index - 1];
    }

    /// <summary>The migration's statement, exactly as its <c>Up</c> hands it to <c>Sql()</c>.</summary>
    private static string T439Sql()
        => new T439_ClinicalAuditOnPaed010().UpOperations.OfType<SqlOperation>().Should().ContainSingle().Which.Sql;

    private async Task<Dictionary<int, IReadOnlyList<string>>> StoredListsAsync(string schema)
    {
        await using var connection = await TestDatabase.OpenSchemaConnectionAsync(schema);
        await using var command = Command(connection, """SELECT "Id", "PermittedToolsJson"::text FROM "CurriculumItems" """, []);
        await using var reader = await command.ExecuteReaderAsync();

        var results = new Dictionary<int, IReadOnlyList<string>>();
        while (await reader.ReadAsync())
        {
            results[reader.GetInt32(0)] = CurriculumItem.ParsePermittedTools(reader.IsDBNull(1) ? null : reader.GetString(1));
        }

        return results;
    }

    /// <summary>
    /// Whether the stored list is <paramref name="expectedJson" />, compared by Postgres as <c>jsonb</c> on both sides
    /// (canonical to canonical, and order-sensitive for an array), never as text. Null expects a null column.
    /// </summary>
    private async Task<bool> StoredEqualsAsync(string schema, int itemId, string? expectedJson)
    {
        await using var connection = await TestDatabase.OpenSchemaConnectionAsync(schema);
        await using var command = expectedJson is null
            ? Command(connection, """SELECT "PermittedToolsJson" IS NULL FROM "CurriculumItems" WHERE "Id" = $1""", [itemId])
            : Command(connection, """SELECT "PermittedToolsJson" = $2::jsonb FROM "CurriculumItems" WHERE "Id" = $1""", [itemId, expectedJson]);
        return (bool)(await command.ExecuteScalarAsync())!;
    }

    private static Task<int> InsertEpaAsync(NpgsqlConnection connection, int subSpecialityId, string code, string seedKey)
        => InsertAsync(connection,
            """INSERT INTO "Epas" ("SubSpecialityId", "OwningInstitutionId", "Code", "Title", "Category", "CreatedOn", "IsActive", "SeedKey") VALUES ($1, NULL, $2, $2, 0, now(), TRUE, $3) RETURNING "Id" """,
            subSpecialityId, code, seedKey);

    private static Task<int> InsertCurriculumAsync(NpgsqlConnection connection, int subSpecialityId, string version, string? seedKey)
        => InsertAsync(connection,
            """INSERT INTO "Curricula" ("SubSpecialityId", "Name", "Version", "EffectiveFrom", "IsActive", "SeedKey") VALUES ($1, 'Paediatric EPA Curriculum', $2, DATE '2026-01-01', TRUE, $3) RETURNING "Id" """,
            subSpecialityId, version, (object?)seedKey ?? DBNull.Value);

    private static Task<int> InsertCurriculumItemAsync(NpgsqlConnection connection, int curriculumId, int epaId, int? owningInstitutionId, string? toolsJson)
        => InsertAsync(connection,
            """INSERT INTO "CurriculumItems" ("CurriculumId", "EpaId", "OwningInstitutionId", "RequiredCount", "QuotaPeriod", "MinimumLevelOrder", "WindowMonths", "PermittedToolsJson") VALUES ($1, $2, $3, 3, 1, 6, 12, $4::jsonb) RETURNING "Id" """,
            curriculumId, epaId, (object?)owningInstitutionId ?? DBNull.Value, (object?)toolsJson ?? DBNull.Value);

    private static async Task<int> InsertAsync(NpgsqlConnection connection, string sql, params object[] values)
    {
        await using var command = Command(connection, sql, values);
        return Convert.ToInt32(await command.ExecuteScalarAsync(), CultureInfo.InvariantCulture);
    }

    private async Task<int> ExecuteAsync(string schema, string sql, params object[] values)
    {
        await using var connection = await TestDatabase.OpenSchemaConnectionAsync(schema);
        await using var command = Command(connection, sql, values);
        return await command.ExecuteNonQueryAsync();
    }

    /// <summary>Positional parameters ($1, $2, …), so no value is ever spliced into SQL text.</summary>
    private static NpgsqlCommand Command(NpgsqlConnection connection, string sql, object[] values)
    {
        var command = new NpgsqlCommand(sql, connection);
        foreach (var value in values)
        {
            command.Parameters.Add(new NpgsqlParameter { Value = value });
        }

        return command;
    }

    private ApplicationDbContext NewContext(string schema)
        => new(new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(TestDatabase.SchemaConnectionString(schema)).Options);

    private sealed record PreT439Fixture(string Schema, int Target, IReadOnlyDictionary<string, int> Decoys);
}
