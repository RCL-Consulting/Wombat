using System.Globalization;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Integration.Tests.Programme;

/// <summary>
/// T139 on a real PostgreSQL server: <c>T139_FourYearsOfTrainingPlusLeave</c> drops <c>CurriculumItems.WindowMonths</c>,
/// adds <c>TraineeLeaves</c>, and writes every profile's expected completion by the rule, 48 months of training from its
/// start, its last day (<see cref="ProgrammeLength" />). The unit suites run on EF InMemory, which never runs a migration,
/// so the hand-written UPDATE is exercised here alone; its month arithmetic is Postgres's, held to DateOnly's.
/// </summary>
/// <remarks>Schema handling follows <c>ClinicalAuditOnPaed010MigrationPostgresTests</c>: a schema per test, dropped after.</remarks>
public sealed class FourYearsOfTrainingMigrationPostgresTests : IAsyncLifetime
{
    private const string T139Migration = "20261204065221_T139_FourYearsOfTrainingPlusLeave";

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    /// <summary>
    /// Profiles as the pre-T139 code left them: a completion typed four years on, one derived from a 12-month window, one
    /// typed wrong, and starts at a month end and on a leap day. Each is rewritten to the start's 48 months, ended or not.
    /// </summary>
    [Fact]
    public async Task Migration_RewritesEveryExpectedCompletion_ByTheRule_AndReplacesTheWindowWithLeave()
    {
        try
        {
            var schema = await _schemas.CreateAsync();
            await using (var db = NewContext(schema))
            {
                await db.GetService<IMigrator>().MigrateAsync(MigrationBeforeT139(db));
                (await db.Database.GetPendingMigrationsAsync()).First().Should().Be(T139Migration, "guard: the schema stops just before T139");
            }

            (DateOnly Start, DateOnly Stored, bool Active)[] rows =
            [
                (new DateOnly(2023, 1, 15), new DateOnly(2027, 1, 14), true),   // typed as the runbook types it
                (new DateOnly(2026, 1, 15), new DateOnly(2027, 1, 15), true),   // derived from a 12-month window
                (new DateOnly(2024, 1, 15), new DateOnly(2031, 6, 30), true),   // typed wrong
                (new DateOnly(2026, 1, 31), new DateOnly(2027, 1, 31), true),   // a month-end start
                (new DateOnly(2028, 2, 29), new DateOnly(2029, 2, 28), true),   // a leap-day start
                (new DateOnly(2096, 2, 29), new DateOnly(2097, 2, 28), true),   // a leap day whose fourth year has none
                (new DateOnly(2022, 1, 15), new DateOnly(2023, 1, 15), false)   // an ended programme
            ];

            var ids = new List<int>();
            await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
            {
                var institution = await InsertAsync(connection,
                    """INSERT INTO "Institutions" ("Name", "ShortCode", "CreatedOn", "IsActive") VALUES ('Hospital', 'HOSP', now(), TRUE) RETURNING "Id" """);
                var college = await InsertAsync(connection,
                    """INSERT INTO "Colleges" ("Name", "ShortCode", "CreatedOn", "IsActive") VALUES ('College', 'COL', now(), TRUE) RETURNING "Id" """);
                var speciality = await InsertAsync(connection,
                    """INSERT INTO "Specialities" ("CollegeId", "Name", "IsActive") VALUES ($1, 'Paediatrics', TRUE) RETURNING "Id" """, college);
                var subSpeciality = await InsertAsync(connection,
                    """INSERT INTO "SubSpecialities" ("SpecialityId", "Name", "IsActive") VALUES ($1, 'Paediatrics', TRUE) RETURNING "Id" """, speciality);
                var curriculum = await InsertAsync(connection,
                    """INSERT INTO "Curricula" ("SubSpecialityId", "Name", "Version", "EffectiveFrom", "IsActive") VALUES ($1, 'Curriculum', '1', DATE '2026-01-01', TRUE) RETURNING "Id" """,
                    subSpeciality);
                var epa = await InsertAsync(connection,
                    """INSERT INTO "Epas" ("SubSpecialityId", "OwningInstitutionId", "Code", "Title", "Category", "CreatedOn", "IsActive") VALUES ($1, NULL, 'PAED-001', 'PAED-001', 0, now(), TRUE) RETURNING "Id" """,
                    subSpeciality);
                await InsertAsync(connection,
                    """INSERT INTO "CurriculumItems" ("CurriculumId", "EpaId", "OwningInstitutionId", "RequiredCount", "QuotaPeriod", "MinimumLevelOrder", "WindowMonths") VALUES ($1, $2, NULL, 3, 1, 6, 12) RETURNING "Id" """,
                    curriculum, epa);

                for (var index = 0; index < rows.Length; index++)
                {
                    var (start, stored, active) = rows[index];
                    ids.Add(await InsertAsync(connection,
                        """
                        INSERT INTO "TraineeProfiles" ("UserId", "InstitutionId", "CurriculumId", "ProgrammeStartDate", "AdmittedOn", "ExpectedCompletionDate", "IsActive", "DeactivatedOn")
                        VALUES ($1, $2, $3, $4, $4, $5, $6, $7) RETURNING "Id"
                        """,
                        $"registrar-{index}", institution, curriculum, start, stored, active, active ? DBNull.Value : stored));
                }
            }

            await using (var db = NewContext(schema))
            {
                await db.Database.MigrateAsync();
                (await db.Database.GetAppliedMigrationsAsync()).Should().Contain(T139Migration);

                var stored = await db.TraineeProfiles.AsNoTracking().ToDictionaryAsync(profile => profile.Id, profile => profile.ExpectedCompletionDate);
                for (var index = 0; index < rows.Length; index++)
                {
                    stored[ids[index]].Should().Be(
                        ProgrammeLength.TrainingEnd(rows[index].Start),
                        $"row {index} (start {rows[index].Start:yyyy-MM-dd}) is rewritten by the rule, as DateOnly computes it");
                }

                stored[ids[0]].Should().Be(new DateOnly(2027, 1, 14));
                stored[ids[3]].Should().Be(new DateOnly(2030, 1, 30));
                stored[ids[4]].Should().Be(new DateOnly(2032, 2, 28));
                stored[ids[5]].Should().Be(new DateOnly(2100, 2, 27));
            }

            await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
            {
                (await ScalarAsync<long>(connection,
                        """SELECT count(*) FROM information_schema.columns WHERE table_schema = current_schema() AND table_name = 'CurriculumItems' AND column_name = 'WindowMonths'"""))
                    .Should().Be(0, "the window is gone: nothing reads a per-item programme length");
                (await ScalarAsync<long>(connection,
                        """SELECT count(*) FROM information_schema.tables WHERE table_schema = current_schema() AND table_name = 'TraineeLeaves'"""))
                    .Should().Be(1);
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>The table refuses what no row may hold: a kind the enum does not define, and an end before the start.</summary>
    [Fact]
    public async Task TraineeLeaves_RefusesAnUndefinedKind_AndAnEndBeforeTheStart_AndGoesWithItsProfile()
    {
        try
        {
            var schema = await _schemas.CreateAsync();
            int profileId;
            await using (var db = NewContext(schema))
            {
                await db.Database.MigrateAsync();
            }

            await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
            {
                var institution = await InsertAsync(connection,
                    """INSERT INTO "Institutions" ("Name", "ShortCode", "CreatedOn", "IsActive") VALUES ('Hospital', 'HOSP', now(), TRUE) RETURNING "Id" """);
                var college = await InsertAsync(connection,
                    """INSERT INTO "Colleges" ("Name", "ShortCode", "CreatedOn", "IsActive") VALUES ('College', 'COL', now(), TRUE) RETURNING "Id" """);
                var speciality = await InsertAsync(connection,
                    """INSERT INTO "Specialities" ("CollegeId", "Name", "IsActive") VALUES ($1, 'Paediatrics', TRUE) RETURNING "Id" """, college);
                var subSpeciality = await InsertAsync(connection,
                    """INSERT INTO "SubSpecialities" ("SpecialityId", "Name", "IsActive") VALUES ($1, 'Paediatrics', TRUE) RETURNING "Id" """, speciality);
                var curriculum = await InsertAsync(connection,
                    """INSERT INTO "Curricula" ("SubSpecialityId", "Name", "Version", "EffectiveFrom", "IsActive") VALUES ($1, 'Curriculum', '1', DATE '2026-01-01', TRUE) RETURNING "Id" """,
                    subSpeciality);
                profileId = await InsertAsync(connection,
                    """
                    INSERT INTO "TraineeProfiles" ("UserId", "InstitutionId", "CurriculumId", "ProgrammeStartDate", "AdmittedOn", "ExpectedCompletionDate", "IsActive")
                    VALUES ('registrar', $1, $2, DATE '2026-01-15', DATE '2026-01-15', DATE '2030-01-14', TRUE) RETURNING "Id"
                    """,
                    institution, curriculum);

                var badKind = () => InsertAsync(connection,
                    """INSERT INTO "TraineeLeaves" ("TraineeProfileId", "FromDate", "ToDate", "Kind") VALUES ($1, DATE '2027-03-01', DATE '2027-03-31', 2) RETURNING "Id" """,
                    profileId);
                (await badKind.Should().ThrowAsync<PostgresException>()).Which.ConstraintName.Should().Be("CK_TraineeLeaves_Kind");

                var backwards = () => InsertAsync(connection,
                    """INSERT INTO "TraineeLeaves" ("TraineeProfileId", "FromDate", "ToDate", "Kind") VALUES ($1, DATE '2027-03-31', DATE '2027-03-01', 0) RETURNING "Id" """,
                    profileId);
                (await backwards.Should().ThrowAsync<PostgresException>()).Which.ConstraintName.Should().Be("CK_TraineeLeaves_ToNotBeforeFrom");
            }

            // Recorded through the domain, read back with the profile, and gone with it.
            await using (var db = NewContext(schema))
            {
                var profile = await db.TraineeProfiles.Include(entity => entity.Leave).SingleAsync(entity => entity.Id == profileId);
                profile.RecordLeave(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.Maternity);
                await db.SaveChangesAsync();
            }

            await using (var db = NewContext(schema))
            {
                var profile = await db.TraineeProfiles.Include(entity => entity.Leave).SingleAsync(entity => entity.Id == profileId);
                profile.Leave.Should().ContainSingle().Which.Kind.Should().Be(TraineeLeaveKind.Maternity);
                profile.ExpectedCompletionDate.Should().Be(new DateOnly(2030, 2, 14));

                db.TraineeProfiles.Remove(profile);
                await db.SaveChangesAsync();
                (await db.Set<TraineeLeave>().CountAsync()).Should().Be(0);
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    private static string MigrationBeforeT139(ApplicationDbContext db)
    {
        var migrations = db.Database.GetMigrations().Order(StringComparer.Ordinal).ToList();
        var index = migrations.IndexOf(T139Migration);
        index.Should().BePositive("guard: T139 is in the assembly, and is not its first migration");
        return migrations[index - 1];
    }

    private static async Task<int> InsertAsync(NpgsqlConnection connection, string sql, params object[] values)
    {
        await using var command = Command(connection, sql, values);
        return Convert.ToInt32(await command.ExecuteScalarAsync(), CultureInfo.InvariantCulture);
    }

    private static async Task<T> ScalarAsync<T>(NpgsqlConnection connection, string sql)
    {
        await using var command = Command(connection, sql, []);
        return (T)(await command.ExecuteScalarAsync())!;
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

    private static ApplicationDbContext NewContext(string schema)
        => new(new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(TestDatabase.SchemaConnectionString(schema)).Options);
}
