using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Wombat.Domain.Curricula;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Integration.Tests.Institutions;

/// <summary>
/// T438 on a real PostgreSQL server: the migration adds the institution's semester-1 review month and day, null on every
/// stored institution (the calendar before T438), and <c>CK_Institutions_SemesterOneReview</c> holds what
/// <see cref="CommitteeReviewDate.IsValid" /> holds: both or neither, April to September, a day the month has.
/// </summary>
/// <remarks>The unit suites run on EF InMemory, which runs no migration and enforces no check.</remarks>
public sealed class InstitutionReviewDatePostgresTests : IAsyncLifetime
{
    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task TheColumnsAreNullUntilSet_ADateRoundTrips_AndTheCheckRefusesWhatTheDomainRefuses()
    {
        try
        {
            var schema = await _schemas.CreateAsync();
            int institutionId;
            await using (var db = NewContext(schema))
            {
                await db.Database.MigrateAsync();
                var institution = new Institution { Name = "Kgosi Kgari", ShortCode = "KGK" };
                db.Institutions.Add(institution);
                await db.SaveChangesAsync();
                institutionId = institution.Id;
            }

            (await Catalog.ColumnTypeAsync(schema, "Institutions", "SemesterOneReviewMonth")).Should().Be("integer");
            (await Catalog.ColumnTypeAsync(schema, "Institutions", "SemesterOneReviewDay")).Should().Be("integer");

            await using (var db = NewContext(schema))
            {
                var stored = await db.Institutions.SingleAsync(entity => entity.Id == institutionId);
                stored.ReviewDate.Should().BeNull("an institution sets none until its administrator does");
                stored.SetReviewDate(new CommitteeReviewDate(8, 31));
                await db.SaveChangesAsync();
            }

            await using (var db = NewContext(schema))
            {
                (await db.Institutions.AsNoTracking().SingleAsync(entity => entity.Id == institutionId)).ReviewDate
                    .Should().Be(new CommitteeReviewDate(8, 31));
            }

            foreach (var (month, day) in new (int?, int?)[] { (3, 31), (10, 1), (6, 31), (5, 0), (5, null), (null, 15) })
            {
                var refused = () => ExecuteAsync(
                    schema,
                    """UPDATE "Institutions" SET "SemesterOneReviewMonth" = $1, "SemesterOneReviewDay" = $2 WHERE "Id" = $3""",
                    (object?)month ?? DBNull.Value, (object?)day ?? DBNull.Value, institutionId);
                (await refused.Should().ThrowAsync<PostgresException>($"{month}/{day}"))
                    .Which.ConstraintName.Should().Be("CK_Institutions_SemesterOneReview");
            }

            (await ExecuteAsync(
                    schema,
                    """UPDATE "Institutions" SET "SemesterOneReviewMonth" = NULL, "SemesterOneReviewDay" = NULL WHERE "Id" = $1""",
                    institutionId))
                .Should().Be(1, "none set is the calendar before T438");
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    private static ApplicationDbContext NewContext(string schema)
        => new(new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(TestDatabase.SchemaConnectionString(schema)).Options);

    /// <summary>Positional parameters ($1, $2, …), so no value is ever spliced into SQL text.</summary>
    private static async Task<int> ExecuteAsync(string schema, string sql, params object[] values)
    {
        await using var connection = await TestDatabase.OpenSchemaConnectionAsync(schema);
        await using var command = new NpgsqlCommand(sql, connection);
        foreach (var value in values)
        {
            command.Parameters.Add(new NpgsqlParameter { Value = value });
        }

        return await command.ExecuteNonQueryAsync();
    }
}
