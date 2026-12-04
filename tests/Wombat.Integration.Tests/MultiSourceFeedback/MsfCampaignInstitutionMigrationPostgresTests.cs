using System.Globalization;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;
using Wombat.Application.Common.Persistence;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Integration.Tests.MultiSourceFeedback;

/// <summary>
/// T153 on a real PostgreSQL server: every MSF campaign carries the institution that runs it, stamped from where its
/// trainee trained when it was raised (D63).
/// </summary>
/// <remarks>
/// <para>
/// Until T153 a campaign carried no institution, and who ran it was read off its trainee's preferred profile today, so a
/// campaign moved with a trainee who changed institution. The migration stamps each stored campaign from the profile in
/// force on the day it was created, failing that the preferred profile, and makes the column required and a foreign key.
/// A campaign whose trainee holds no profile at all cannot be placed: the migration stops and names it (T182's rule).
/// </para>
/// <para>
/// The unit suites run on EF InMemory, which never runs a migration. The schema helpers follow
/// <c>DecisionPanelInstitutionMigrationPostgresTests</c>: each test runs on a schema of its own, dropped in a
/// <c>finally</c>, with <see cref="DisposeAsync" /> as a backstop. The predecessor is found from the assembly, so a
/// migration added later does not strand this test.
/// </para>
/// </remarks>
public sealed class MsfCampaignInstitutionMigrationPostgresTests : IAsyncLifetime
{
    private const string T153MigrationSuffix = "_T153_MsfCampaignInstitution";

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task Migration_StampsEachCampaign_WhereItsTraineeTrainedWhenItWasRaised_AndMakesItRequired()
    {
        try
        {
            var (schema, t153) = await ArrangePreT153DatabaseAsync();
            int firstHospital, secondHospital, raisedAtFirst, raisedAtSecond, beforeAnyProgramme, graduate, graduatesHospital;
            int lateEveningUtc, unendedHospital, besideAnUnendedProfile;
            await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
            {
                var curriculumId = await InsertCurriculumAsync(connection);
                firstHospital = await InsertInstitutionAsync(connection, "T153-FIRST");
                secondHospital = await InsertInstitutionAsync(connection, "T153-SECOND");
                graduatesHospital = await InsertInstitutionAsync(connection, "T153-GRAD");
                unendedHospital = await InsertInstitutionAsync(connection, "T153-UNENDED");
                var templateId = await InsertTemplateAsync(connection);

                // Thabo trained at the first hospital until 30 June 2026, then moved to the second.
                await InsertProfileAsync(connection, "moved", firstHospital, curriculumId,
                    new DateOnly(2025, 1, 1), deactivatedOn: new DateOnly(2026, 6, 30), isActive: false);
                await InsertProfileAsync(connection, "moved", secondHospital, curriculumId,
                    new DateOnly(2026, 7, 1), deactivatedOn: null, isActive: true);

                // Lerato graduated at her hospital; her campaign was raised while she trained there.
                await InsertProfileAsync(connection, "graduate", graduatesHospital, curriculumId,
                    new DateOnly(2022, 1, 1), deactivatedOn: null, isActive: false, completedOn: new DateOnly(2025, 12, 31));

                raisedAtFirst = await InsertCampaignAsync(connection, templateId, "moved", "2026-03-01 08:00:00+00");
                raisedAtSecond = await InsertCampaignAsync(connection, templateId, "moved", "2026-09-01 08:00:00+00");

                // Before either programme: no profile was in force, so the preferred one (the active one) stamps it.
                beforeAnyProgramme = await InsertCampaignAsync(connection, templateId, "moved", "2024-06-01 08:00:00+00");
                graduate = await InsertCampaignAsync(connection, templateId, "graduate", "2025-06-01 08:00:00+00");

                // 30 June at 23:30 UTC is already 1 July in South Africa, the first day of Thabo's second programme.
                lateEveningUtc = await InsertCampaignAsync(connection, templateId, "moved", "2026-06-30 23:30:00+00");

                // Sipho's newer profile is inactive with no recorded end: it was in force on no day, so it does not win
                // over the profile that was, though its id is higher and its start earlier.
                await InsertProfileAsync(connection, "unended", graduatesHospital, curriculumId,
                    new DateOnly(2025, 1, 1), deactivatedOn: new DateOnly(2026, 12, 31), isActive: false);
                await InsertProfileAsync(connection, "unended", unendedHospital, curriculumId,
                    new DateOnly(2024, 1, 1), deactivatedOn: null, isActive: false);
                besideAnUnendedProfile = await InsertCampaignAsync(connection, templateId, "unended", "2026-03-01 08:00:00+00");
            }

            await using (var db = NewContext(schema))
            {
                await db.Database.MigrateAsync();
                (await db.Database.GetAppliedMigrationsAsync()).Should().Contain(t153);

                var stamped = await db.MsfCampaigns.AsNoTracking().ToDictionaryAsync(campaign => campaign.Id, campaign => campaign.InstitutionId);
                stamped[raisedAtFirst].Should().Be(firstHospital, "raised while the trainee trained at the first hospital");
                stamped[raisedAtSecond].Should().Be(secondHospital, "raised after the trainee moved");
                stamped[beforeAnyProgramme].Should().Be(secondHospital, "no profile was in force, so the preferred one");
                stamped[graduate].Should().Be(graduatesHospital, "an ended profile in force on the day still places it");
                stamped[lateEveningUtc].Should().Be(secondHospital, "the day is judged on the South African calendar");
                stamped[besideAnUnendedProfile].Should().Be(graduatesHospital,
                    "an inactive profile with no recorded end was in force on no day");
            }

            await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
            {
                var templateId = await InsertTemplateAsync(connection);

                var unstamped = async () => await InsertCampaignAsync(connection, templateId, "moved", "2026-10-01 08:00:00+00");
                (await unstamped.Should().ThrowAsync<PostgresException>()).Which.SqlState
                    .Should().Be(PostgresErrorCodes.NotNullViolation);

                var nowhere = async () => await InsertCampaignAsync(
                    connection, templateId, "moved", "2026-10-01 08:00:00+00", institutionId: secondHospital + 1000);
                (await nowhere.Should().ThrowAsync<PostgresException>()).Which.SqlState
                    .Should().BeOneOf(PostgresErrors.ForeignKeyViolationStates);

                var deleteTheHospital = async () => await ExecuteAsync(
                    connection, """DELETE FROM "Institutions" WHERE "Id" = $1""", graduatesHospital);
                (await deleteTheHospital.Should().ThrowAsync<PostgresException>()).Which.SqlState
                    .Should().BeOneOf(PostgresErrors.ForeignKeyViolationStates, "a campaign's institution cannot vanish under it");
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    [Fact]
    public async Task Migration_WithACampaignAboutSomeoneWithNoProfile_StopsAndNamesIt_RatherThanGuess()
    {
        try
        {
            var (schema, t153) = await ArrangePreT153DatabaseAsync();
            int orphan;
            await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
            {
                var curriculumId = await InsertCurriculumAsync(connection);
                var hospital = await InsertInstitutionAsync(connection, "T153-ONLY");
                var templateId = await InsertTemplateAsync(connection);
                await InsertProfileAsync(connection, "admitted", hospital, curriculumId,
                    new DateOnly(2025, 1, 1), deactivatedOn: null, isActive: true);

                await InsertCampaignAsync(connection, templateId, "admitted", "2026-03-01 08:00:00+00");
                orphan = await InsertCampaignAsync(connection, templateId, "nobody-admitted", "2026-03-01 08:00:00+00");
            }

            await using (var db = NewContext(schema))
            {
                var migrate = () => db.Database.MigrateAsync();

                var refusal = (await migrate.Should().ThrowAsync<PostgresException>()).Which;
                refusal.MessageText.Should().Contain("T153").And.Contain(orphan.ToString(CultureInfo.InvariantCulture));
            }

            await using (var db = NewContext(schema))
            {
                (await db.Database.GetAppliedMigrationsAsync()).Should().NotContain(t153);
            }

            await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
            {
                (await ScalarAsync<long>(connection,
                        """SELECT COUNT(*) FROM information_schema.columns WHERE table_schema = current_schema() AND table_name = 'MsfCampaigns' AND column_name = 'InstitutionId'"""))
                    .Should().Be(0, "the migration ran in one transaction, so nothing of it stayed");
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    [Fact]
    public async Task Down_DropsTheColumn_AndUpStampsAgain()
    {
        try
        {
            var (schema, t153) = await ArrangePreT153DatabaseAsync();
            string predecessor;
            int hospital, campaign;
            await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
            {
                var curriculumId = await InsertCurriculumAsync(connection);
                hospital = await InsertInstitutionAsync(connection, "T153-DOWN");
                var templateId = await InsertTemplateAsync(connection);
                await InsertProfileAsync(connection, "admitted", hospital, curriculumId,
                    new DateOnly(2025, 1, 1), deactivatedOn: null, isActive: true);
                campaign = await InsertCampaignAsync(connection, templateId, "admitted", "2026-03-01 08:00:00+00");
            }

            await using (var db = NewContext(schema))
            {
                var migrations = db.Database.GetMigrations().ToList();
                predecessor = migrations[migrations.IndexOf(t153) - 1];
                await db.Database.MigrateAsync();
                await db.GetService<IMigrator>().MigrateAsync(predecessor);
            }

            await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
            {
                (await ScalarAsync<long>(connection,
                        """SELECT COUNT(*) FROM information_schema.columns WHERE table_schema = current_schema() AND table_name = 'MsfCampaigns' AND column_name = 'InstitutionId'"""))
                    .Should().Be(0);
            }

            await using (var db = NewContext(schema))
            {
                await db.Database.MigrateAsync();
                (await db.MsfCampaigns.AsNoTracking().SingleAsync(entity => entity.Id == campaign)).InstitutionId.Should().Be(hospital);
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    private async Task<(string Schema, string T153)> ArrangePreT153DatabaseAsync()
    {
        var schema = await _schemas.CreateAsync();

        await using var db = NewContext(schema);
        var migrations = db.Database.GetMigrations().ToList();
        var index = migrations.FindIndex(migration => migration.EndsWith(T153MigrationSuffix, StringComparison.Ordinal));
        index.Should().BePositive("guard: the T153 migration is in the assembly, after at least one other");
        await db.GetService<IMigrator>().MigrateAsync(migrations[index - 1]);

        (await db.Database.GetPendingMigrationsAsync()).First().Should().Be(migrations[index]);
        return (schema, migrations[index]);
    }

    private static async Task<int> InsertCurriculumAsync(NpgsqlConnection connection)
    {
        var collegeId = await InsertAsync(connection,
            """INSERT INTO "Colleges" ("Name", "ShortCode", "CreatedOn", "IsActive") VALUES ('CPSA', 'CPSA', TIMESTAMPTZ '2026-06-19 00:00:00+00', TRUE) RETURNING "Id" """);
        var specialityId = await InsertAsync(connection,
            """INSERT INTO "Specialities" ("CollegeId", "Name", "IsActive") VALUES ($1, 'Paediatrics', TRUE) RETURNING "Id" """,
            collegeId);
        var subSpecialityId = await InsertAsync(connection,
            """INSERT INTO "SubSpecialities" ("SpecialityId", "Name", "IsActive") VALUES ($1, 'General Paediatrics', TRUE) RETURNING "Id" """,
            specialityId);
        return await InsertAsync(connection,
            """INSERT INTO "Curricula" ("SubSpecialityId", "Name", "Version", "EffectiveFrom", "IsActive") VALUES ($1, 'General Paediatrics', '11.1', DATE '2022-01-01', TRUE) RETURNING "Id" """,
            subSpecialityId);
    }

    private static Task<int> InsertInstitutionAsync(NpgsqlConnection connection, string shortCode)
        => InsertAsync(connection,
            """INSERT INTO "Institutions" ("Name", "ShortCode", "IsActive", "CreatedOn") VALUES ($1, $1, TRUE, TIMESTAMPTZ '2026-06-19 00:00:00+00') RETURNING "Id" """,
            shortCode);

    private static Task<int> InsertTemplateAsync(NpgsqlConnection connection)
        => InsertAsync(connection,
            """INSERT INTO "MsfTemplates" ("Name", "IsActive", "AllowPatientResponses", "Kind") VALUES ('T153 MSF', TRUE, FALSE, 0) RETURNING "Id" """);

    private static Task<int> InsertProfileAsync(
        NpgsqlConnection connection,
        string userId,
        int institutionId,
        int curriculumId,
        DateOnly start,
        DateOnly? deactivatedOn,
        bool isActive,
        DateOnly? completedOn = null)
        => InsertAsync(connection,
            """INSERT INTO "TraineeProfiles" ("UserId", "InstitutionId", "CurriculumId", "ProgrammeStartDate", "ExpectedCompletionDate", "IsActive", "DeactivatedOn", "CompletedOn") VALUES ($1, $2, $3, $4, $5, $6, $7, $8) RETURNING "Id" """,
            userId, institutionId, curriculumId, start, start.AddYears(4).AddDays(-1), isActive,
            (object?)deactivatedOn ?? DBNull.Value, (object?)completedOn ?? DBNull.Value);

    /// <summary>A campaign written as SQL; with no institution on a schema before T153, or after it to test the column.</summary>
    private static Task<int> InsertCampaignAsync(
        NpgsqlConnection connection, int templateId, string subjectUserId, string createdOn, int? institutionId = null)
        => institutionId is int stamped
            ? InsertAsync(connection,
                """
                INSERT INTO "MsfCampaigns"
                    ("SubjectUserId", "TemplateId", "CreatedByUserId", "CreatedOn", "OpensOn", "ClosesOn", "State",
                     "MinimumResponses", "MinimumRespondentCategories", "MinimumCategoryResponses", "InstitutionId")
                VALUES ($1, $2, 'coordinator-1', $3::timestamptz, $3::date, $3::date + 14, 0, 0, 0, 0, $4)
                RETURNING "Id"
                """,
                subjectUserId, templateId, createdOn, stamped)
            : InsertAsync(connection,
                """
                INSERT INTO "MsfCampaigns"
                    ("SubjectUserId", "TemplateId", "CreatedByUserId", "CreatedOn", "OpensOn", "ClosesOn", "State",
                     "MinimumResponses", "MinimumRespondentCategories", "MinimumCategoryResponses")
                VALUES ($1, $2, 'coordinator-1', $3::timestamptz, $3::date, $3::date + 14, 0, 0, 0, 0)
                RETURNING "Id"
                """,
                subjectUserId, templateId, createdOn);

    private static async Task<int> InsertAsync(NpgsqlConnection connection, string sql, params object[] values)
    {
        await using var command = Command(connection, sql, values);
        return Convert.ToInt32(await command.ExecuteScalarAsync(), CultureInfo.InvariantCulture);
    }

    private static async Task<int> ExecuteAsync(NpgsqlConnection connection, string sql, params object[] values)
    {
        await using var command = Command(connection, sql, values);
        return await command.ExecuteNonQueryAsync();
    }

    private static async Task<T> ScalarAsync<T>(NpgsqlConnection connection, string sql)
    {
        await using var command = Command(connection, sql, []);
        var value = await command.ExecuteScalarAsync();
        return (T)Convert.ChangeType(value!, typeof(T), CultureInfo.InvariantCulture);
    }

    /// <summary>Positional parameters ($1, $2, …), so no value is ever spliced into SQL text.</summary>
    private static NpgsqlCommand Command(NpgsqlConnection connection, string sql, object[] values)
    {
        var command = new NpgsqlCommand(sql, connection);
        foreach (var value in values)
        {
            command.Parameters.Add(value is DBNull
                ? new NpgsqlParameter { Value = value, NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Date }
                : new NpgsqlParameter { Value = value });
        }

        return command;
    }

    private ApplicationDbContext NewContext(string schema)
        => new(new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(TestDatabase.SchemaConnectionString(schema)).Options);
}
