using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Wombat.Application.Common.Persistence;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Domain.MultiSourceFeedback;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Integration.Tests.MultiSourceFeedback;

/// <summary>
/// T272 on a real PostgreSQL server: an MSF question's scale is a foreign key, ON DELETE RESTRICT. The database refuses
/// deleting a scale a question is answered on, and a questionnaire naming a scale that does not exist, or one deleted while
/// it was being saved, is refused in words with nothing stored. Until T272 nothing held the reference, so only the scale's
/// delete asking first kept a question from naming a scale that was gone.
/// </summary>
/// <remarks>In a migrated schema of its own.</remarks>
public sealed class MsfQuestionScalePostgresTests : IAsyncLifetime
{
    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task DeletingAScaleAQuestionIsAnsweredOn_IsRefusedByTheForeignKey()
    {
        try
        {
            var (schema, scaleId) = await ArrangeAsync();
            await using (var db = NewContext(schema))
            {
                await CreateAsync(db, scaleId);
            }

            await using (var db = NewContext(schema))
            {
                var delete = () => db.EntrustmentScales.Where(scale => scale.Id == scaleId).ExecuteDeleteAsync();

                var refusal = (await delete.Should().ThrowAsync<Exception>()).Which;
                PostgresErrors.IsForeignKeyViolation(refusal).Should().BeTrue("the question's key refuses the scale's removal");
                PostgresErrors.ConstraintName(refusal).Should().Be("FK_MsfQuestions_EntrustmentScales_ScaleId");
            }

            await using var read = NewContext(schema);
            (await read.EntrustmentScales.AnyAsync(scale => scale.Id == scaleId)).Should().BeTrue();
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    [Fact]
    public async Task AQuestionnaireNamingAScaleThatDoesNotExist_IsRefusedNamingTheQuestion_AndNothingIsStored()
    {
        try
        {
            var (schema, scaleId) = await ArrangeAsync();

            await using (var db = NewContext(schema))
            {
                var create = () => CreateAsync(db, scaleId + 1000);

                (await create.Should().ThrowAsync<MsfRefusedException>()).Which.Message
                    .Should().Be(CreateMsfTemplateCommandHandler.ScaleMissing(2));
                db.ChangeTracker.Entries().Should().BeEmpty("refused before anything was added (T201)");
            }

            await using var read = NewContext(schema);
            (await read.Set<MsfTemplate>().AnyAsync()).Should().BeFalse();
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    [Fact]
    public async Task AScaleDeletedWhileTheQuestionnaireIsSaved_IsRefusedInWords_WithTheDatabasesRefusalUnderneath()
    {
        try
        {
            var (schema, scaleId) = await ArrangeAsync();

            var deleteFirst = new BeforeFirstSave(async () =>
            {
                await using var other = NewContext(schema);
                await other.EntrustmentScales.Where(scale => scale.Id == scaleId).ExecuteDeleteAsync();
            });
            await using (var db = NewContext(schema, deleteFirst))
            {
                var create = () => CreateAsync(db, scaleId);

                var refusal = (await create.Should().ThrowAsync<MsfRefusedException>()).Which;
                refusal.Message.Should().Be(CreateMsfTemplateCommandHandler.ScaleGone);
                refusal.InnerException.Should().BeAssignableTo<DbUpdateException>(
                    "the refused save stays underneath, so the audit pipeline discards it (T201)");
            }

            await using var read = NewContext(schema);
            (await read.Set<MsfTemplate>().AnyAsync()).Should().BeFalse();
            (await read.Set<MsfQuestion>().AnyAsync()).Should().BeFalse();
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    private async Task<(string Schema, int ScaleId)> ArrangeAsync()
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
                Name = "T272 ladder",
                Levels = [new EntrustmentLevel { Order = 1, Label = "Low" }, new EntrustmentLevel { Order = 2, Label = "High" }]
            };
            db.EntrustmentScales.Add(scale);
            await db.SaveChangesAsync();
            return (schema, scale.Id);
        }
    }

    /// <summary>A questionnaire whose second question is answered on <paramref name="scaleId" />.</summary>
    private static Task<MsfTemplateDto> CreateAsync(ApplicationDbContext db, int scaleId)
        => new CreateMsfTemplateCommandHandler(db).Handle(
            new CreateMsfTemplateCommand(
                "T272 MSF",
                null,
                false,
                [
                    new CreateMsfTemplateQuestionItem("Overall", MsfQuestionType.Scale, null, true),
                    new CreateMsfTemplateQuestionItem("Handover", MsfQuestionType.Scale, scaleId, true)
                ],
                Administrator()),
            CancellationToken.None);

    private static ClaimsPrincipal Administrator()
        => new(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, "admin-1"),
                new Claim(ClaimTypes.Role, WombatRoles.Administrator)
            ],
            "IntegrationTest",
            ClaimTypes.Name,
            ClaimTypes.Role));

    private static ApplicationDbContext NewContext(string schema, IInterceptor? interceptor = null)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(TestDatabase.SchemaConnectionString(schema));
        if (interceptor is not null)
        {
            options.AddInterceptors(interceptor);
        }

        return new ApplicationDbContext(options.Options);
    }

    /// <summary>Runs the other write once, just before the first save of the context it is added to.</summary>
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
