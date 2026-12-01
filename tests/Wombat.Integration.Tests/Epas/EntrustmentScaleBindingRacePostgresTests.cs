using System.Globalization;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Npgsql;
using Wombat.Application.Features.Activities.Commands.PublishActivityTypeDraft;
using Wombat.Application.Features.Epas.Commands.DeleteEntrustmentScale;
using Wombat.Domain.Activities;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Integration.Tests.Epas;

/// <summary>
/// T271 on a real PostgreSQL server: a scale's delete and the publish of a draft that binds the scale, each in its own
/// request, racing. Each passes its check only if the other has not committed, and no constraint covers a jsonb
/// <c>scale_key</c>, so before T271 both could pass and leave a published version whose field binds no ladder. The two
/// are serialised on the scale's row (<see cref="EntrustmentScaleLock" />): whichever comes second waits for the first,
/// then checks against what it wrote, and is refused. The race ends with one refusal, in either order.
/// </summary>
/// <remarks>
/// The second request is started from a save interceptor on the first's context, after the first has taken its hold and
/// run its check, and the first saves only once the server reports the second waiting for a lock. In a migrated schema of
/// its own.
/// </remarks>
public sealed class EntrustmentScaleBindingRacePostgresTests : IAsyncLifetime
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(20);

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task ADeleteStartedWhileAPublishBindingTheScaleIsInFlight_WaitsForIt_AndIsRefused_AndThePublishStands()
    {
        try
        {
            var (schema, scaleId, typeId) = await ArrangeAsync();

            Task? delete = null;
            var waited = false;
            await PublishAsync(schema, typeId, beforeSave: async () =>
            {
                delete = DeleteAsync(schema, scaleId);
                waited = await WaitsForALockAsync(schema, "delete", delete);
            });

            waited.Should().BeTrue("the delete waits for the publish's hold on the scale");
            var refusal = (await FluentActions.Awaiting(() => delete!).Should().ThrowAsync<InvalidOperationException>()).Which;
            refusal.Message.Should().Contain("uses this entrustment scale, so it cannot be deleted",
                "the delete checks after the publish committed, and finds the new version binding the scale");

            await using var read = NewContext(schema);
            (await read.EntrustmentScales.AnyAsync(scale => scale.Id == scaleId)).Should().BeTrue();
            var type = await read.ActivityTypes.AsNoTracking().SingleAsync(entity => entity.Id == typeId);
            type.Version.Should().Be(2);
            // Read back through the parser: Postgres re-renders a stored jsonb, so its text is never the text written.
            Wombat.Domain.Activities.Schema.FormSchemaParser.Parse(type.SchemaJson!).Sections
                .SelectMany(section => section.Fields)
                .Single(field => field.Key == "overall_level").ScaleKey.Should().Be(scaleId.ToString(CultureInfo.InvariantCulture));
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    [Fact]
    public async Task APublishStartedWhileADeleteOfItsScaleIsInFlight_WaitsForIt_AndIsRefused_AndTheDeleteStands()
    {
        try
        {
            var (schema, scaleId, typeId) = await ArrangeAsync();

            Task? publish = null;
            var waited = false;
            await DeleteAsync(schema, scaleId, beforeSave: async () =>
            {
                publish = PublishAsync(schema, typeId);
                waited = await WaitsForALockAsync(schema, "publish", publish);
            });

            waited.Should().BeTrue("the publish waits for the delete's hold on the scale");
            var refusal = (await FluentActions.Awaiting(() => publish!).Should().ThrowAsync<InvalidOperationException>()).Which;
            refusal.Message.Should().Contain("is bound to an entrustment scale that does not exist",
                "the publish checks after the delete committed, and finds the scale gone");

            await using var read = NewContext(schema);
            (await read.EntrustmentScales.AnyAsync(scale => scale.Id == scaleId)).Should().BeFalse();
            var type = await read.ActivityTypes.AsNoTracking().SingleAsync(entity => entity.Id == typeId);
            type.Version.Should().Be(1, "nothing was published");
            type.HasDraft.Should().BeTrue("the draft waits to be given another scale");
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>A scale, and a type published at version 1 binding no scale, with a draft that binds the scale by id.</summary>
    private async Task<(string Schema, int ScaleId, int TypeId)> ArrangeAsync()
    {
        var schema = await _schemas.CreateAsync();
        await using (var db = NewContext(schema))
        {
            await db.Database.MigrateAsync();
        }

        await using (var db = NewContext(schema))
        {
            var scale = new EntrustmentScale
            {
                Name = "T271 ladder",
                Levels = [new EntrustmentLevel { Order = 1, Label = "Observe" }, new EntrustmentLevel { Order = 2, Label = "Independent" }]
            };
            db.EntrustmentScales.Add(scale);
            await db.SaveChangesAsync();

            var type = new ActivityType
            {
                Key = "t271_local_mini_cex",
                Name = "T271 Local Mini-CEX",
                Scope = ActivityScope.Global,
                OwnerUserId = "admin-1",
                CreatedOn = DateTime.UtcNow,
                IsActive = true
            };
            type.SaveDraft(UnratedSchema, Workflow, NoCredit, "[]", "admin-1");
            type.PublishDraft("admin-1");
            type.SaveDraft(RatedSchema(scale.Id.ToString(CultureInfo.InvariantCulture)), Workflow, NoCredit, "[]", "admin-1");
            db.ActivityTypes.Add(type);
            await db.SaveChangesAsync();

            return (schema, scale.Id, type.Id);
        }
    }

    private Task PublishAsync(string schema, int typeId, Func<Task>? beforeSave = null)
        => RunAsync(schema, "publish", beforeSave, db => new PublishActivityTypeDraftCommandHandler(
                db, FakeUserDirectory.Empty, new EntrustmentScaleLock(db))
            .Handle(new PublishActivityTypeDraftCommand(typeId, "admin-1", Administrator()), CancellationToken.None));

    private Task DeleteAsync(string schema, int scaleId, Func<Task>? beforeSave = null)
        => RunAsync(schema, "delete", beforeSave, db => new DeleteEntrustmentScaleCommandHandler(db, new EntrustmentScaleLock(db))
            .Handle(new DeleteEntrustmentScaleCommand(scaleId, Administrator()), CancellationToken.None));

    private async Task RunAsync(string schema, string connection, Func<Task>? beforeSave, Func<ApplicationDbContext, Task> handle)
    {
        // Yield first, so a request started from the other's interceptor runs alongside it rather than inside it.
        await Task.Yield();
        await using var db = NewContext(schema, ApplicationName(schema, connection), beforeSave);
        await handle(db);
    }

    /// <summary>
    /// Waits until the server reports the named connection waiting for a lock (true), or the request has finished without
    /// waiting (false), which is what each did before T271.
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
                new Claim(ClaimTypes.NameIdentifier, "admin-1"),
                new Claim(ClaimTypes.Role, WombatRoles.Administrator)
            ],
            "IntegrationTest",
            ClaimTypes.Name,
            ClaimTypes.Role));

    private const string Workflow =
        """{"version":1,"initial_state":"logged","states":[{"key":"logged","label":"Logged"}],"transitions":[]}""";

    private const string NoCredit = """{"counts_for":[]}""";

    private const string UnratedSchema =
        """{"version":1,"sections":[{"key":"main","title":"Main","fields":[{"key":"notes","type":"text","label":"Notes"}]}]}""";

    private static string RatedSchema(string scaleKey)
        => $$"""
            {"version":1,"rated_level_field":"overall_level","sections":[{"key":"assessment","title":"Assessment","fields":[
              {"key":"overall_level","type":"scale","label":"Overall","scale_key":"{{scaleKey}}"}
            ]}]}
            """;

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
