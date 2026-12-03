using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Curricula;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Curricula;
using Wombat.Domain.Epas;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Activities;

namespace Wombat.Application.Tests.Features.Curricula;

/// <summary>
/// T131 slice 2: a curriculum item's entrustment-decision cells (Annexure B's cadence, and whether it is decided as
/// opportunity allows). Every admin path that writes, reads, re-saves or clones an item must carry both. Which committee
/// decides is no cell of the item: one committee decides every EPA (T431).
/// </summary>
/// <remarks>
/// A cadence of <see cref="QuotaPeriod.AcademicYear" /> is the enum's zero value, so a path that defaulted it would make
/// every EPA due each year, silently.
/// </remarks>
public sealed class CurriculumItemDecisionTests
{
    private const int CollegeId = 1;
    private const int CurriculumId = 3000;
    private const int NationalItemId = 7000;
    private const int LocalItemId = 7001;
    private const int NationalEpaId = 5000;
    private const int LocalEpaId = 5001;
    private const int SpareEpaId = 5002;
    private const int InstitutionId = 40;

    // ---- Write, edit, re-save ----

    [Fact]
    public async Task AddCurriculumItem_StoresTheCadenceAndTheFlag()
    {
        var databaseName = Guid.NewGuid().ToString();
        await using (var dbContext = CreateDbContext(databaseName))
        {
            await SeedAsync(dbContext);

            var result = await new AddCurriculumItemCommandHandler(dbContext, new CurriculumLock(dbContext), new EntrustmentScaleLock(dbContext)).Handle(
                AddCommand(SpareEpaId, QuotaPeriod.Semester, false, TestPrincipals.Administrator()),
                CancellationToken.None);

            var dto = result.Items.Single(item => item.EpaId == SpareEpaId);
            dto.DecisionCadence.Should().Be(QuotaPeriod.Semester);
        }

        // A fresh context: the DTO is built from the tracked entity and would echo the value even if nothing was stored.
        var stored = await ReadItemAsync(databaseName, item => item.EpaId == SpareEpaId);
        stored.DecisionCadence.Should().Be(QuotaPeriod.Semester);
        stored.DecisionIsOpportunistic.Should().BeFalse();
    }

    [Fact]
    public async Task AddCurriculumItem_WithNoCadence_StoresNull_NotTheZeroValue()
    {
        var databaseName = Guid.NewGuid().ToString();
        await using (var dbContext = CreateDbContext(databaseName))
        {
            await SeedAsync(dbContext);

            await new AddCurriculumItemCommandHandler(dbContext, new CurriculumLock(dbContext), new EntrustmentScaleLock(dbContext)).Handle(
                AddCommand(SpareEpaId, null, false, TestPrincipals.Administrator()),
                CancellationToken.None);
        }

        var stored = await ReadItemAsync(databaseName, item => item.EpaId == SpareEpaId);
        stored.DecisionCadence.Should().BeNull("no published cadence is not 'each academic year'");
    }

    [Fact]
    public async Task UpdateCurriculumItem_ChangesEachCell()
    {
        // The national item starts decided each semester, not as opportunity allows, so every assertion is a real change.
        var databaseName = Guid.NewGuid().ToString();
        await using (var dbContext = CreateDbContext(databaseName))
        {
            await SeedAsync(dbContext);

            var result = await new UpdateCurriculumItemCommandHandler(dbContext, new EntrustmentScaleLock(dbContext)).Handle(
                UpdateCommand(NationalItemId, NationalEpaId, QuotaPeriod.AcademicYear, true, TestPrincipals.Administrator()),
                CancellationToken.None);

            var dto = result.Items.Single(item => item.Id == NationalItemId);
            (dto.DecisionCadence, dto.DecisionIsOpportunistic).Should().Be((QuotaPeriod.AcademicYear, true));
        }

        var stored = await ReadItemAsync(databaseName, item => item.Id == NationalItemId);
        stored.DecisionCadence.Should().Be(QuotaPeriod.AcademicYear);
        stored.DecisionIsOpportunistic.Should().BeTrue();
    }

    [Fact]
    public async Task UpdateCurriculumItem_ThatReSendsTheValuesItsDtoReturned_KeepsEveryCell()
    {
        // What CurriculumItemsEdit does: load, copy the DTO into the form, save unchanged. A DTO or command that dropped a
        // cell, or defaulted the cadence, would change an item nobody meant to change.
        var databaseName = Guid.NewGuid().ToString();
        await using (var dbContext = CreateDbContext(databaseName))
        {
            await SeedAsync(dbContext);
        }

        IReadOnlyList<CurriculumItemDto> loaded;
        await using (var dbContext = CreateDbContext(databaseName))
        {
            loaded = (await new GetCurriculumByIdQueryHandler(dbContext).Handle(
                new GetCurriculumByIdQuery(CurriculumId, TestPrincipals.Administrator()), CancellationToken.None))!.Items;
        }

        foreach (var item in loaded)
        {
            await using var dbContext = CreateDbContext(databaseName);
            await new UpdateCurriculumItemCommandHandler(dbContext, new EntrustmentScaleLock(dbContext)).Handle(
                new UpdateCurriculumItemCommand(
                    CurriculumId, item.Id, item.EpaId, item.RequiredCount, item.QuotaPeriod, item.MinimumLevelOrder,
                    item.WindowMonths, item.Weight, item.MinimumLevelByStageJson, item.PermittedToolKeys,
                    item.DecisionCadence, item.DecisionIsOpportunistic,
                    TestPrincipals.Administrator(), item.ScaleId),
                CancellationToken.None);
        }

        var national = await ReadItemAsync(databaseName, item => item.Id == NationalItemId);
        (national.DecisionCadence, national.DecisionIsOpportunistic).Should().Be((QuotaPeriod.Semester, false));

        var local = await ReadItemAsync(databaseName, item => item.Id == LocalItemId);
        (local.DecisionCadence, local.DecisionIsOpportunistic)
            .Should().Be(((QuotaPeriod?)null, false), "a null cadence survives a re-save as null");
    }

    /// <summary>
    /// National items stay read-only to institutions (T091), decision cells included: the College publishes when an EPA is
    /// decided.
    /// </summary>
    [Fact]
    public async Task AnInstitutionalAdmin_CannotChangeANationalItemsDecision()
    {
        var databaseName = Guid.NewGuid().ToString();
        await using (var dbContext = CreateDbContext(databaseName))
        {
            await SeedAsync(dbContext);
        }

        await using (var dbContext = CreateDbContext(databaseName))
        {
            var act = () => new UpdateCurriculumItemCommandHandler(dbContext, new EntrustmentScaleLock(dbContext)).Handle(
                UpdateCommand(NationalItemId, NationalEpaId, QuotaPeriod.AcademicYear, true, TestPrincipals.InstitutionalAdmin(InstitutionId)),
                CancellationToken.None);

            await act.Should().ThrowAsync<UnauthorizedAccessException>();
            await AssertNothingForTheAuditSaveToCommitAsync(dbContext);
        }

        var stored = await ReadItemAsync(databaseName, item => item.Id == NationalItemId);
        (stored.DecisionCadence, stored.DecisionIsOpportunistic).Should().Be((QuotaPeriod.Semester, false));
    }

    /// <summary>
    /// The item editor loads the curriculum through this query. Since T211 an InstitutionalAdmin opens a curriculum their
    /// institution has adopted or keeps items of its own on, with every national item marked as one they may not change,
    /// so the page offers them Edit and Remove, and so a decision, only on their own (<see cref="CurriculumAdminScopeTests" />).
    /// The institution with the local item adopted the curriculum; another institution, with neither an adoption nor an
    /// item, reads it as not found.
    /// </summary>
    [Fact]
    public async Task TheItemEditorsRead_OffersAnInstitutionalAdminOnlyTheirOwnItem_AndAnotherInstitutionNothing()
    {
        const int otherInstitutionId = InstitutionId + 1;
        await using var dbContext = CreateDbContext(Guid.NewGuid().ToString());
        await SeedAsync(dbContext);

        var own = await new GetCurriculumByIdQueryHandler(dbContext).Handle(
            new GetCurriculumByIdQuery(CurriculumId, TestPrincipals.InstitutionalAdmin(InstitutionId)), CancellationToken.None);

        own.Should().NotBeNull();
        own!.Items.ToDictionary(item => item.Id, item => item.CanEdit).Should().BeEquivalentTo(
            new Dictionary<int, bool> { [NationalItemId] = false, [LocalItemId] = true },
            "the national item's decision is the College's to set");

        var other = await new GetCurriculumByIdQueryHandler(dbContext).Handle(
            new GetCurriculumByIdQuery(CurriculumId, TestPrincipals.InstitutionalAdmin(otherInstitutionId)), CancellationToken.None);

        other.Should().BeNull();
    }

    [Fact]
    public async Task AnInstitutionalAdmin_CanSetADecisionOnTheirOwnLocalItem()
    {
        var databaseName = Guid.NewGuid().ToString();
        await using (var dbContext = CreateDbContext(databaseName))
        {
            await SeedAsync(dbContext);

            await new UpdateCurriculumItemCommandHandler(dbContext, new EntrustmentScaleLock(dbContext)).Handle(
                UpdateCommand(LocalItemId, LocalEpaId, QuotaPeriod.AcademicYear, true, TestPrincipals.InstitutionalAdmin(InstitutionId)),
                CancellationToken.None);
        }

        var stored = await ReadItemAsync(databaseName, item => item.Id == LocalItemId);
        (stored.DecisionCadence, stored.DecisionIsOpportunistic).Should().Be((QuotaPeriod.AcademicYear, true));
    }

    // ---- Validators ----

    [Fact]
    public void Validators_RefuseACadenceTheEnumDoesNotDeclare()
    {
        var add = AddCommand(SpareEpaId, (QuotaPeriod)99, false, TestPrincipals.Administrator());
        var update = UpdateCommand(NationalItemId, NationalEpaId, (QuotaPeriod)99, false, TestPrincipals.Administrator());

        new AddCurriculumItemCommandValidator().Validate(add).Errors
            .Should().ContainSingle().Which.PropertyName.Should().Be(nameof(AddCurriculumItemCommand.DecisionCadence));
        new UpdateCurriculumItemCommandValidator().Validate(update).Errors
            .Should().ContainSingle().Which.PropertyName.Should().Be(nameof(UpdateCurriculumItemCommand.DecisionCadence));
    }

    [Fact]
    public void Validators_RefuseAnOpportunisticDecisionWithNoCadence()
    {
        var add = AddCommand(SpareEpaId, null, true, TestPrincipals.Administrator());
        var update = UpdateCommand(NationalItemId, NationalEpaId, null, true, TestPrincipals.Administrator());

        new AddCurriculumItemCommandValidator().Validate(add).Errors.Should().ContainSingle()
            .Which.ErrorMessage.Should().Be("An EPA can be decided as opportunity allows only if it has a decision cadence.");
        new UpdateCurriculumItemCommandValidator().Validate(update).Errors.Should().ContainSingle()
            .Which.PropertyName.Should().Be(nameof(UpdateCurriculumItemCommand.DecisionIsOpportunistic));
    }

    /// <summary>The control for the refusals above: each declared cadence, and none.</summary>
    [Theory]
    [InlineData(null, false)]
    [InlineData(QuotaPeriod.Semester, false)]
    [InlineData(QuotaPeriod.AcademicYear, true)]
    public void Validators_AcceptEveryDeclaredCombination(QuotaPeriod? cadence, bool opportunistic)
    {
        new AddCurriculumItemCommandValidator().Validate(AddCommand(SpareEpaId, cadence, opportunistic, TestPrincipals.Administrator()))
            .IsValid.Should().BeTrue();
        new UpdateCurriculumItemCommandValidator().Validate(UpdateCommand(NationalItemId, NationalEpaId, cadence, opportunistic, TestPrincipals.Administrator()))
            .IsValid.Should().BeTrue();
    }

    // ---- Reads and clone ----

    [Fact]
    public async Task BothCurriculumReads_CarryEachItemsDecision()
    {
        await using var dbContext = CreateDbContext(Guid.NewGuid().ToString());
        await SeedAsync(dbContext);

        var list = await new GetCurriculaListQueryHandler(dbContext).Handle(
            new GetCurriculaListQuery(TestPrincipals.Administrator()), CancellationToken.None);
        var byId = await new GetCurriculumByIdQueryHandler(dbContext).Handle(
            new GetCurriculumByIdQuery(CurriculumId, TestPrincipals.Administrator()), CancellationToken.None);

        foreach (var items in new[] { list.Single().Items, byId!.Items })
        {
            var national = items.Single(item => item.Id == NationalItemId);
            (national.DecisionCadence, national.DecisionIsOpportunistic).Should().Be((QuotaPeriod.Semester, false));

            var local = items.Single(item => item.Id == LocalItemId);
            local.DecisionCadence.Should().BeNull("the projection must not fill in the zero value");
        }
    }

    [Fact]
    public async Task CloneCurriculumAsNewVersion_KeepsEachNationalItemsDecision()
    {
        var databaseName = Guid.NewGuid().ToString();
        int cloneId;
        await using (var dbContext = CreateDbContext(databaseName))
        {
            await SeedAsync(dbContext);

            var clone = await new CloneCurriculumAsNewVersionCommandHandler(dbContext).Handle(
                new CloneCurriculumAsNewVersionCommand(CurriculumId, "11.2", new DateOnly(2027, 1, 1), null, TestPrincipals.Administrator()),
                CancellationToken.None);
            cloneId = clone.Id;
        }

        var cloned = await ReadItemAsync(databaseName, item => item.CurriculumId == cloneId);
        (cloned.EpaId, cloned.DecisionCadence, cloned.DecisionIsOpportunistic)
            .Should().Be((NationalEpaId, QuotaPeriod.Semester, false));
    }

    // ---- helpers ----

    private static AddCurriculumItemCommand AddCommand(
        int epaId, QuotaPeriod? cadence, bool opportunistic, System.Security.Claims.ClaimsPrincipal principal)
        => new(CurriculumId, epaId, 3, QuotaPeriod.Semester, 4, 12, null, null, null, cadence, opportunistic, principal);

    private static UpdateCurriculumItemCommand UpdateCommand(
        int itemId,
        int epaId,
        QuotaPeriod? cadence,
        bool opportunistic,
        System.Security.Claims.ClaimsPrincipal principal)
        => new(CurriculumId, itemId, epaId, 3, QuotaPeriod.Semester, 4, 12, null, null, null, cadence, opportunistic, principal);

    /// <summary>
    /// The audit trap (the audit pipeline saves the request's context from its catch): a refused command must leave
    /// nothing dirty, and a save made now must write nothing.
    /// </summary>
    private static async Task AssertNothingForTheAuditSaveToCommitAsync(ApplicationDbContext dbContext)
    {
        dbContext.ChangeTracker.Entries()
            .Where(entry => entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Should().BeEmpty("the audit pipeline's catch saves this context, so anything dirty here would be committed");

        (await dbContext.SaveChangesAsync()).Should().Be(0);
        dbContext.ChangeTracker.Clear();
    }

    private static async Task<CurriculumItem> ReadItemAsync(string databaseName, System.Linq.Expressions.Expression<Func<CurriculumItem, bool>> predicate)
    {
        await using var readContext = CreateDbContext(databaseName);
        return await readContext.Set<CurriculumItem>().AsNoTracking().SingleAsync(predicate);
    }

    private static ApplicationDbContext CreateDbContext(string databaseName)
        => new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options);

    private static async Task SeedAsync(ApplicationDbContext dbContext)
    {
        var college = new College { Id = CollegeId, Name = "CPSA", ShortCode = "CPSA" };
        var speciality = new Speciality { Id = 1, Name = "Paediatrics", CollegeId = CollegeId, College = college };
        var subSpeciality = new SubSpeciality { Id = 1, Name = "Paediatrics", SpecialityId = 1, Speciality = speciality };

        dbContext.Colleges.Add(college);
        dbContext.Specialities.Add(speciality);
        dbContext.SubSpecialities.Add(subSpeciality);
        dbContext.Institutions.Add(new Institution { Id = InstitutionId, Name = "Institution A", ShortCode = "IA", IsActive = true, CreatedOn = DateTime.UtcNow });

        dbContext.Epas.AddRange(
            new Epa { Id = NationalEpaId, Code = "PAED-004", Title = "Managing common neonatal conditions", SubSpecialityId = 1 },
            new Epa { Id = LocalEpaId, Code = "LOC-001", Title = "An institution-local EPA", SubSpecialityId = 1, OwningInstitutionId = InstitutionId },
            new Epa { Id = SpareEpaId, Code = "PAED-005", Title = "An EPA not yet on the curriculum", SubSpecialityId = 1 });

        var curriculum = new Curriculum
        {
            Id = CurriculumId,
            SubSpecialityId = 1,
            SubSpeciality = subSpeciality,
            Name = "Paediatric EPA Curriculum",
            Version = "11.1",
            EffectiveFrom = new DateOnly(2026, 1, 1),
            IsActive = true
        };

        // PAED-004 as Annexure B has it: decided each semester.
        curriculum.Items.Add(new CurriculumItem
        {
            Id = NationalItemId,
            EpaId = NationalEpaId,
            RequiredCount = 3,
            QuotaPeriod = QuotaPeriod.Semester,
            MinimumLevelOrder = 4,
            WindowMonths = 12,
            DecisionCadence = QuotaPeriod.Semester
        });

        // An institution-local addition with no published cadence.
        curriculum.Items.Add(new CurriculumItem
        {
            Id = LocalItemId,
            EpaId = LocalEpaId,
            OwningInstitutionId = InstitutionId,
            RequiredCount = 2,
            QuotaPeriod = QuotaPeriod.AcademicYear,
            MinimumLevelOrder = 4,
            WindowMonths = 12
        });

        dbContext.Curricula.Add(curriculum);

        // The institution adopted the curriculum: it keeps items of its own only on one it adopted (T223).
        dbContext.InstitutionCurriculumAdoptions.Add(new InstitutionCurriculumAdoption
        {
            Id = 1,
            InstitutionId = InstitutionId,
            CurriculumId = CurriculumId,
            SubSpecialityId = 1,
            AdoptedOn = new DateOnly(2026, 1, 1),
            IsActive = true
        });
        await dbContext.SaveChangesAsync();
    }
}
