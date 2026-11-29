using System.Globalization;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Infrastructure.Persistence;
using Wombat.Integration.Tests.TestSupport;
using Wombat.Tests.Shared;

namespace Wombat.Integration.Tests.EntrustmentDecisions;

/// <summary>
/// T403 (Q10, Q20; build-contracts § 0) on a real PostgreSQL server: the <c>T403_ExpiryNoticeStage</c> migration, reached
/// through <c>MigrateAsync</c> so a migration EF does not discover (a missing Designer file) fails here, replaces the
/// last reminder's day with the stage. <c>ExpiryNoticeSent</c> is an integer, not null, default 0;
/// <c>LastExpiryReminderSentOn</c> is gone; a STAR stored before any notice reads <see cref="ExpiryNotice.None" />, and a
/// stage written is read back.
/// </summary>
/// <remarks>
/// Isolated as <c>EmailOutcomePostgresTests</c> is: a migrated schema of its own (<c>it_&lt;guid&gt;</c>), registered
/// before it is created and dropped in a finally and again on dispose. The demo catalogue (<see cref="DataSeeder" />) gives
/// the STAR its EPA and level.
/// </remarks>
public sealed class ExpiryNoticePostgresTests : IAsyncLifetime
{
    private const string TraineeUserId = "trainee-t403";

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task TheMigratedColumn_IsAnIntegerStage_TheOldDayIsGone_AndAStageIsKept()
    {
        try
        {
            var schema = await _schemas.CreateAsync();
            await using (var db = NewContext(schema))
            {
                await db.Database.MigrateAsync();
                (await db.Database.GetAppliedMigrationsAsync()).Should()
                    .Contain(id => id.EndsWith("_T403_ExpiryNoticeStage", StringComparison.Ordinal));
            }

            await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
            {
                (await ScalarAsync<string>(connection,
                        """SELECT data_type || '|' || is_nullable || '|' || column_default FROM information_schema.columns WHERE table_schema = current_schema() AND table_name = 'EntrustmentDecisions' AND column_name = 'ExpiryNoticeSent'"""))
                    .Should().Be("integer|NO|0", "the stage is an integer, not null, default 0");
                (await ScalarAsync<long>(connection,
                        """SELECT COUNT(*) FROM information_schema.columns WHERE table_schema = current_schema() AND table_name = 'EntrustmentDecisions' AND column_name = 'LastExpiryReminderSentOn'"""))
                    .Should().Be(0, "the last reminder's day is dropped");
            }

            await using (var db = NewContext(schema))
            {
                await new DataSeeder(db).SeedAsync();
            }

            int noticedId;
            int silentId;
            await using (var db = NewContext(schema))
            {
                (noticedId, silentId) = await SeedTwoStarsAsync(db);
            }

            await using (var db = NewContext(schema))
            {
                var stars = await db.EntrustmentDecisions.ToDictionaryAsync(star => star.Id);
                stars[noticedId].ExpiryNoticeSent.Should().Be(ExpiryNotice.None, "a STAR stored before any notice has none");
                stars[silentId].ExpiryNoticeSent.Should().Be(ExpiryNotice.None);

                stars[noticedId].RecordExpiryNotice(ExpiryNotice.ThirtyDays);
                await db.SaveChangesAsync();
            }

            await using (var db = NewContext(schema))
            {
                (await db.EntrustmentDecisions.AsNoTracking().SingleAsync(star => star.Id == noticedId))
                    .ExpiryNoticeSent.Should().Be(ExpiryNotice.ThirtyDays);

                var noticed = await db.EntrustmentDecisions.SingleAsync(star => star.Id == noticedId);
                noticed.RecordExpiryNotice(ExpiryNotice.SevenDays);
                await db.SaveChangesAsync();
            }

            await using (var db = NewContext(schema))
            {
                (await db.EntrustmentDecisions.AsNoTracking().SingleAsync(star => star.Id == noticedId))
                    .ExpiryNoticeSent.Should().Be(ExpiryNotice.SevenDays);
                (await db.EntrustmentDecisions.AsNoTracking().SingleAsync(star => star.Id == silentId))
                    .ExpiryNoticeSent.Should().Be(ExpiryNotice.None, "one STAR's stage is not another's");

                // The stage is stored as its number, so a query on it translates.
                (await db.EntrustmentDecisions.CountAsync(star => star.ExpiryNoticeSent > ExpiryNotice.ThirtyDays)).Should().Be(1);
            }

            await using (var connection = await TestDatabase.OpenSchemaConnectionAsync(schema))
            {
                (await ScalarAsync<int>(connection,
                        $"""SELECT "ExpiryNoticeSent" FROM "EntrustmentDecisions" WHERE "Id" = {noticedId.ToString(CultureInfo.InvariantCulture)}"""))
                    .Should().Be(2, "SevenDays is stored as 2");
            }
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>Two STARs at the demo institution on the demo EPA, one expiring in 19 days and one in 5.</summary>
    private static async Task<(int Noticed, int Silent)> SeedTwoStarsAsync(ApplicationDbContext db)
    {
        var institutionId = await db.Institutions.Where(entity => entity.ShortCode == "DEMO").Select(entity => entity.Id).SingleAsync();
        var epaId = await db.Epas.OrderBy(epa => epa.Id).Select(epa => epa.Id).FirstAsync();
        var levelId = await db.EntrustmentLevels.OrderBy(level => level.Id).Select(level => level.Id).FirstAsync();

        var panel = new DecisionPanel
        {
            Name = "T403 CCC",
            Scope = DecisionPanelScope.Institution,
            InstitutionId = institutionId,
            CreatedOn = DateTime.UtcNow,
            Members = [new DecisionPanelMember { UserId = "chair-1", Role = DecisionPanelMemberRole.Chair }]
        };
        db.DecisionPanels.Add(panel);
        await db.SaveChangesAsync();

        var review = new CommitteeReview
        {
            AcademicYear = 2026,
            Semester = 2,
            PanelId = panel.Id,
            TraineeUserId = TraineeUserId,
            ReviewPeriodFrom = new DateOnly(2026, 1, 1),
            ReviewPeriodTo = new DateOnly(2026, 12, 31),
            ScheduledOn = new DateOnly(2026, 11, 12)
        };
        db.CommitteeReviews.Add(review);
        db.Entry(review).Property(entity => entity.State).CurrentValue = CommitteeReviewState.Ratified;
        await db.SaveChangesAsync();

        var issuedOn = new DateOnly(2026, 11, 12);
        var noticed = EntrustmentDecision.Issue(
            TraineeUserId, epaId, levelId, issuedOn, issuedOn.AddDays(19), review.Id, "chair-1", "Consistent.", StarEvidence.One());
        var silent = EntrustmentDecision.Issue(
            TraineeUserId, epaId, levelId, issuedOn, issuedOn.AddDays(5), review.Id, "chair-1", "Consistent.", StarEvidence.One());
        db.EntrustmentDecisions.AddRange(noticed, silent);
        await db.SaveChangesAsync();
        return (noticed.Id, silent.Id);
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
