using System.Globalization;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Npgsql;
using Wombat.Application.Features.Adoptions;
using Wombat.Application.Features.Curricula;
using Wombat.Application.Features.Epas;
using Wombat.Application.Features.Epas.Commands.CreateEntrustmentScale;
using Wombat.Application.Features.Epas.Commands.UpdateEntrustmentScale;
using Wombat.Domain.Curricula;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Persistence;
using Wombat.Integration.Tests.TestSupport;

namespace Wombat.Integration.Tests.Curricula;

/// <summary>
/// T396 on a real PostgreSQL server: a scale's rung guard (Q16: no reorder on a scale in use) and a curriculum version's
/// sub-speciality lock (Q19: none once it holds an item or an adoption) each read, then save. Before T396 nothing held the
/// scale or the version between the two, so a pin or an adoption committed in between went unseen. Each race is run in
/// both orders: the second request is started from a save interceptor on the first's context, after the first has taken
/// its hold and run its checks, and the first saves only once the server reports the second waiting for a lock.
/// </summary>
public sealed class CatalogueLockRacePostgresTests : IAsyncLifetime
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(20);

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task AReorderStartedWhileAPinIsInFlight_WaitsForIt_AndIsRefusedAsInUse_AndTheRungsStayPut()
    {
        try
        {
            var world = await ArrangeAsync();

            Task? reorder = null;
            var waited = false;
            await PinAsync(world, beforeSave: async () =>
            {
                reorder = ReorderAsync(world);
                waited = await WaitsForALockAsync(world.Schema, "reorder", reorder);
            });

            waited.Should().BeTrue("the reorder waits for the pin's hold on the scale");
            var refusal = (await FluentActions.Awaiting(() => reorder!).Should().ThrowAsync<EntrustmentScaleUpdateRefusedException>()).Which;
            refusal.Message.Should().Be(EntrustmentScaleRefusalWords.InUse, "the reorder reads after the pin committed, and finds the scale in use");

            await using var read = NewContext(world.Schema);
            (await read.EntrustmentLevels.Where(level => level.ScaleId == world.ScaleId).OrderBy(level => level.Order)
                    .Select(level => level.Label).ToListAsync())
                .Should().Equal(["Low", "Mid", "High"], "the refused reorder moved nothing");
            (await read.Set<CurriculumItem>().AnyAsync(item => item.ScaleId == world.ScaleId)).Should().BeTrue();
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    [Fact]
    public async Task APinStartedWhileAReorderIsInFlight_WaitsForIt_AndPinsTheReorderedScale()
    {
        try
        {
            var world = await ArrangeAsync();

            Task? pin = null;
            var waited = false;
            await ReorderAsync(world, beforeSave: async () =>
            {
                pin = PinAsync(world);
                waited = await WaitsForALockAsync(world.Schema, "pin", pin);
            });

            waited.Should().BeTrue("the pin waits for the reorder's hold on the scale, so it cannot commit between its check and its save");
            await pin!;

            await using var read = NewContext(world.Schema);
            (await read.EntrustmentLevels.Where(level => level.ScaleId == world.ScaleId).OrderBy(level => level.Order)
                    .Select(level => level.Label).ToListAsync())
                .Should().Equal(["High", "Mid", "Low"], "the reorder committed first, while nothing used the scale");
            (await read.Set<CurriculumItem>().AnyAsync(item => item.ScaleId == world.ScaleId)).Should().BeTrue();
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    [Fact]
    public async Task AMoveStartedWhileAnAdoptionIsInFlight_WaitsForIt_AndIsRefusedAsAdopted()
    {
        try
        {
            var world = await ArrangeAsync();

            Task? move = null;
            var waited = false;
            await AdoptAsync(world, beforeSave: async () =>
            {
                move = MoveAsync(world);
                waited = await WaitsForALockAsync(world.Schema, "move", move);
            });

            waited.Should().BeTrue("the move waits for the adoption's hold on the version");
            var refusal = (await FluentActions.Awaiting(() => move!).Should().ThrowAsync<CurriculumSubSpecialityFixedException>()).Which;
            refusal.Cause.Should().Be(CurriculumSubSpecialityFixedCause.Adopted);
            refusal.AdoptedBy.Should().Equal("T396 Adopter");

            await using var read = NewContext(world.Schema);
            (await read.Curricula.Where(curriculum => curriculum.Id == world.CurriculumId).Select(curriculum => curriculum.SubSpecialityId).SingleAsync())
                .Should().Be(world.SubSpecialityId, "the refused move changed nothing");
            (await read.InstitutionCurriculumAdoptions.SingleAsync(adoption => adoption.CurriculumId == world.CurriculumId))
                .SubSpecialityId.Should().Be(world.SubSpecialityId);
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    [Fact]
    public async Task AnAdoptionStartedWhileAMoveIsInFlight_WaitsForIt_AndCopiesTheNewSubSpeciality()
    {
        try
        {
            var world = await ArrangeAsync();

            Task? adopt = null;
            var waited = false;
            await MoveAsync(world, beforeSave: async () =>
            {
                adopt = AdoptAsync(world);
                waited = await WaitsForALockAsync(world.Schema, "adopt", adopt);
            });

            waited.Should().BeTrue("the adoption waits for the move's hold on the version, so it reads the version only once moved");
            await adopt!;

            await using var read = NewContext(world.Schema);
            (await read.Curricula.Where(curriculum => curriculum.Id == world.CurriculumId).Select(curriculum => curriculum.SubSpecialityId).SingleAsync())
                .Should().Be(world.OtherSubSpecialityId);
            (await read.InstitutionCurriculumAdoptions.SingleAsync(adoption => adoption.CurriculumId == world.CurriculumId))
                .SubSpecialityId.Should().Be(world.OtherSubSpecialityId, "an adoption's sub-speciality is always its curriculum's");
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    private sealed record World(
        string Schema,
        int ScaleId,
        int LowId,
        int MidId,
        int HighId,
        int CurriculumId,
        int SubSpecialityId,
        int OtherSubSpecialityId,
        int EpaId,
        int InstitutionId);

    /// <summary>
    /// The demo catalogue, and on it: a three-rung scale nothing uses, a second sub-speciality beside the demo one, an open
    /// curriculum version in the demo one with no item and no adoption, and an institution that has adopted nothing.
    /// </summary>
    private async Task<World> ArrangeAsync()
    {
        var schema = await _schemas.CreateAsync();
        await using (var db = NewContext(schema))
        {
            await db.Database.MigrateAsync();
        }

        await using (var db = NewContext(schema))
        {
            await new DataSeeder(db).SeedAsync();
        }

        EntrustmentScaleDto scale;
        await using (var db = NewContext(schema))
        {
            scale = await new CreateEntrustmentScaleCommandHandler(db).Handle(
                new CreateEntrustmentScaleCommand("T396 Ladder", null,
                    [new EntrustmentLevelInput(1, "Low", null), new EntrustmentLevelInput(2, "Mid", null), new EntrustmentLevelInput(3, "High", null)],
                    Administrator()),
                CancellationToken.None);
        }

        await using (var db = NewContext(schema))
        {
            var epa = await db.Epas.Where(entity => entity.OwningInstitutionId == null).OrderBy(entity => entity.Id).FirstAsync();
            var subSpeciality = await db.SubSpecialities.SingleAsync(entity => entity.Id == epa.SubSpecialityId);
            var other = new SubSpeciality { SpecialityId = subSpeciality.SpecialityId, Name = "T396 Other Discipline" };
            var institution = new Institution { Name = "T396 Adopter", ShortCode = "T396-A" };
            db.SubSpecialities.Add(other);
            db.Institutions.Add(institution);
            await db.SaveChangesAsync();

            var curriculum = new Curriculum
            {
                SubSpecialityId = subSpeciality.Id,
                Name = "T396 Curriculum",
                Version = "1",
                EffectiveFrom = new DateOnly(2026, 1, 1),
                IsActive = true
            };
            db.Curricula.Add(curriculum);
            await db.SaveChangesAsync();

            return new World(
                schema,
                scale.Id,
                scale.Levels.Single(level => level.Label == "Low").Id,
                scale.Levels.Single(level => level.Label == "Mid").Id,
                scale.Levels.Single(level => level.Label == "High").Id,
                curriculum.Id,
                subSpeciality.Id,
                other.Id,
                epa.Id,
                institution.Id);
        }
    }

    /// <summary>An item on the version, its minimum pinned to the scale's second rung.</summary>
    private Task PinAsync(World world, Func<Task>? beforeSave = null)
        => RunAsync(world.Schema, "pin", beforeSave, db => new AddCurriculumItemCommandHandler(db, new CurriculumLock(db), new EntrustmentScaleLock(db))
            .Handle(
                new AddCurriculumItemCommand(world.CurriculumId, world.EpaId, 1, QuotaPeriod.AcademicYear, 2, 12, null, null, null,
                    null, null, false, Administrator(), world.ScaleId),
                CancellationToken.None));

    /// <summary>Low and High change places.</summary>
    private Task ReorderAsync(World world, Func<Task>? beforeSave = null)
        => RunAsync(world.Schema, "reorder", beforeSave, db => new UpdateEntrustmentScaleCommandHandler(db, new EntrustmentScaleLock(db))
            .Handle(
                new UpdateEntrustmentScaleCommand(world.ScaleId, "T396 Ladder", null,
                    [new EntrustmentLevelUpdate(world.HighId, 1, "High", null), new EntrustmentLevelUpdate(world.MidId, 2, "Mid", null),
                     new EntrustmentLevelUpdate(world.LowId, 3, "Low", null)],
                    Administrator()),
                CancellationToken.None));

    private Task AdoptAsync(World world, Func<Task>? beforeSave = null)
        => RunAsync(world.Schema, "adopt", beforeSave, db => new AdoptCurriculumCommandHandler(db, new CurriculumLock(db))
            .Handle(new AdoptCurriculumCommand(world.InstitutionId, world.CurriculumId, null, Administrator()), CancellationToken.None));

    /// <summary>The version moved to the other sub-speciality, everything else as it is.</summary>
    private Task MoveAsync(World world, Func<Task>? beforeSave = null)
        => RunAsync(world.Schema, "move", beforeSave, db => new UpdateCurriculumCommandHandler(db, new CurriculumLock(db))
            .Handle(
                new UpdateCurriculumCommand(world.CurriculumId, world.OtherSubSpecialityId, "T396 Curriculum", "1",
                    new DateOnly(2026, 1, 1), null, true, Administrator()),
                CancellationToken.None));

    private static async Task RunAsync(string schema, string connection, Func<Task>? beforeSave, Func<ApplicationDbContext, Task> handle)
    {
        // Yield first, so a request started from the other's interceptor runs alongside it rather than inside it.
        await Task.Yield();
        await using var db = NewContext(schema, ApplicationName(schema, connection), beforeSave);
        await handle(db);
    }

    /// <summary>
    /// Waits until the server reports the named connection waiting for a lock (true), or the request has finished without
    /// waiting (false), which is what each did before T396.
    /// </summary>
    private static async Task<bool> WaitsForALockAsync(string schema, string connection, Task request)
    {
        await using var monitor = await TestDatabase.OpenAdminConnectionAsync();

        var deadline = DateTime.UtcNow + Patience;
        while (DateTime.UtcNow < deadline)
        {
            if (request.IsCompleted)
            {
                return false;
            }

            await using var command = new NpgsqlCommand(
                """SELECT count(*) FROM pg_stat_activity WHERE application_name = $1 AND wait_event_type = 'Lock'""", monitor);
            command.Parameters.Add(new NpgsqlParameter { Value = ApplicationName(schema, connection) });
            if (Convert.ToInt64(await command.ExecuteScalarAsync(), CultureInfo.InvariantCulture) > 0)
            {
                return true;
            }

            await Task.Delay(25);
        }

        throw new TimeoutException($"'{connection}' neither waited for a lock nor finished within {Patience}.");
    }

    private static string ApplicationName(string schema, string connection) => $"{schema[..20]}-{connection}";

    private static ApplicationDbContext NewContext(string schema, string? applicationName = null, Func<Task>? beforeSave = null)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(TestDatabase.SchemaConnectionString(schema, applicationName));
        if (beforeSave is not null)
        {
            options.AddInterceptors(new BeforeFirstSave(beforeSave));
        }

        return new ApplicationDbContext(options.Options);
    }

    private static ClaimsPrincipal Administrator()
        => new(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, "t396-admin"),
                new Claim(ClaimTypes.Role, WombatRoles.Administrator)
            ],
            "IntegrationTest",
            ClaimTypes.Name,
            ClaimTypes.Role));

    /// <summary>Runs the other request once, just before the first save of the context it is added to.</summary>
    private sealed class BeforeFirstSave(Func<Task> write) : SaveChangesInterceptor
    {
        private bool _fired;

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (!_fired)
            {
                _fired = true;
                await write();
            }

            return result;
        }
    }
}
