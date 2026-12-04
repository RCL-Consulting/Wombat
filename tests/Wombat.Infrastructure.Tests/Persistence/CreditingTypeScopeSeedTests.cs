using System.Globalization;
using System.Security.Claims;
using FluentAssertions;
using FluentAssertions.Execution;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Activities;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.ListActivityTypes;
using Wombat.Domain.Activities;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Infrastructure.Tests.Persistence;

/// <summary>
/// D62 (T146) over the seeded catalogue: after a boot, a registrar on the v11.1 Paediatrics curriculum may be filed
/// every CPSA type and no General Medicine type that credits, and a registrar on the demo IM Core curriculum the reverse;
/// a type that credits nothing is unaffected either way. The seeded types are all speciality-scoped, so this is the
/// discipline half; the institution half is in <c>CreditingTypeScopeTests</c>.
/// </summary>
public sealed class CreditingTypeScopeSeedTests
{
    private const string PaediatricTrainee = "paed-trainee";
    private const string MedicineTrainee = "gm-trainee";

    [Fact]
    public async Task APaediatricRegistrar_IsAdmittedEveryCpsaType_AndNoGeneralMedicineTypeThatCredits()
    {
        var database = await BootedWithTwoRegistrarsAsync();
        var admitted = await AdmittedKeysAsync(database, PaediatricTrainee);

        using var scope = new AssertionScope();
        foreach (var entry in ActivityTypeSeedCatalogue.For(ActivityTypeSeedSource.PaediatricCollege))
        {
            admitted.Should().Contain(entry.Key, "the CPSA types are the Paediatrics speciality's");
        }

        var generic = await CreditingByKeyAsync(database, ActivityTypeSeedSource.Generic);
        generic.Where(pair => pair.Value).Select(pair => pair.Key)
            .Should().Contain(["mini_cex", "dops", "cbd", "acat"], "guard: the generic WBA tools credit");
        foreach (var (key, credits) in generic)
        {
            admitted.Contains(key).Should().Be(!credits,
                "{0} is General Medicine's: refused when it credits, admitted when it credits nothing", key);
        }
    }

    [Fact]
    public async Task AGeneralMedicineRegistrar_IsAdmittedEveryGenericType_AndNoCpsaTypeThatCredits()
    {
        var database = await BootedWithTwoRegistrarsAsync();
        var admitted = await AdmittedKeysAsync(database, MedicineTrainee);

        using var scope = new AssertionScope();
        foreach (var entry in ActivityTypeSeedCatalogue.For(ActivityTypeSeedSource.Generic))
        {
            admitted.Should().Contain(entry.Key, "the generic types are the demo General Medicine speciality's");
        }

        var cpsa = await CreditingByKeyAsync(database, ActivityTypeSeedSource.PaediatricCollege);
        cpsa.Should().Contain(pair => !pair.Value, "guard: some CPSA types credit nothing (D6, D7)");
        foreach (var (key, credits) in cpsa)
        {
            admitted.Contains(key).Should().Be(!credits, "{0} is Paediatrics': admitted only when it credits nothing", key);
        }
    }

    [Fact]
    public async Task TheSeededAcat_FiledAboutAPaediatricRegistrar_IsRefusedAtCreate()
    {
        var database = await BootedWithTwoRegistrarsAsync();

        await using var db = database.NewContext();
        var acat = await db.ActivityTypes.AsNoTracking().SingleAsync(type => type.Key == "acat");
        var service = new ActivityService(
            db, new SchemaValidator(), new WorkflowEvaluator(), new CreditApplier(db), new FieldPermissionEvaluator());

        var attempt = () => service.CreateDraftAsync(new CreateActivityInput(
            acat.Id,
            PaediatricTrainee,
            PaediatricTrainee,
            """{ "observed_on": "2026-03-10", "acute_presentation": "Sepsis" }""",
            new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, PaediatricTrainee)], "test"))));

        (await attempt.Should().ThrowAsync<InvalidOperationException>())
            .Which.Message.Should().Be(ActivityTypeCreditScope.OutsideScope("ACAT", ActivityScope.Speciality));
        (await db.Activities.CountAsync()).Should().Be(0);
    }

    /// <summary>
    /// The menu over the seeded catalogue, for a paediatric registrar whose claims carry both seeded specialities: every
    /// person-filed CPSA type, and of General Medicine's only those that credit nothing.
    /// </summary>
    [Fact]
    public async Task TheMenu_ForAPaediatricRegistrarWithBothDisciplinesClaims_OffersNoGeneralMedicineTypeThatCredits()
    {
        var database = await BootedWithTwoRegistrarsAsync();

        await using var db = database.NewContext();
        var specialityIds = await db.ActivityTypes.AsNoTracking()
            .Where(type => type.ScopeId != null)
            .Select(type => type.ScopeId!.Value)
            .Distinct()
            .ToListAsync();
        specialityIds.Should().HaveCount(2, "guard: the seeded types sit in two specialities");

        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, PaediatricTrainee) };
        claims.AddRange(specialityIds.Select(id =>
            new Claim(WombatClaimTypes.SpecialityId, id.ToString(CultureInfo.InvariantCulture))));

        var offered = (await new ListActivityTypesQueryHandler(db).Handle(
                new ListActivityTypesQuery(new ClaimsPrincipal(new ClaimsIdentity(claims, "test")), PaediatricTrainee),
                CancellationToken.None))
            .Select(item => item.Key)
            .ToList();

        offered.Should().Contain(ActivityTypeSeedCatalogue.For(ActivityTypeSeedSource.PaediatricCollege)
            .Where(entry => !entry.SystemManaged)
            .Select(entry => entry.Key));

        var generic = await CreditingByKeyAsync(database, ActivityTypeSeedSource.Generic);
        offered.Should().NotContain(generic.Where(pair => pair.Value).Select(pair => pair.Key));
        offered.Should().Contain(generic.Where(pair => !pair.Value).Select(pair => pair.Key));
    }

    // ---- helpers -------------------------------------------------------------------------------------------------

    /// <summary>The keys of the seeded types D62 admits for this registrar, asked as the menu and the create ask.</summary>
    private static async Task<HashSet<string>> AdmittedKeysAsync(SeedDatabase database, string subject)
    {
        await using var db = database.NewContext();
        var programme = await ActivityTypeCreditScope.ProgrammeOfAsync(db, subject, CancellationToken.None);
        programme.Should().NotBeNull("guard: the registrar has a profile");
        programme!.SpecialityId.Should().NotBeNull("guard: the curriculum's discipline resolves");

        var types = await db.ActivityTypes.AsNoTracking().ToListAsync();
        return types
            .Where(type => ActivityTypeCreditScope.Admits(
                type.Scope, type.ScopeId, EncounterDatePolicy.CanCredit(type.CreditRulesJson), programme))
            .Select(type => type.Key)
            .ToHashSet(StringComparer.Ordinal);
    }

    private static async Task<Dictionary<string, bool>> CreditingByKeyAsync(SeedDatabase database, ActivityTypeSeedSource source)
    {
        var keys = ActivityTypeSeedCatalogue.For(source).Select(entry => entry.Key).ToHashSet(StringComparer.Ordinal);

        await using var db = database.NewContext();
        return (await db.ActivityTypes.AsNoTracking().ToListAsync())
            .Where(type => keys.Contains(type.Key))
            .ToDictionary(type => type.Key, type => EncounterDatePolicy.CanCredit(type.CreditRulesJson), StringComparer.Ordinal);
    }

    private static async Task<SeedDatabase> BootedWithTwoRegistrarsAsync()
    {
        var database = new SeedDatabase();
        await using (var boot = database.NewContext())
        {
            await new DataSeeder(boot).SeedAsync();
            await new PaediatricCatalogueSeeder(boot).SeedAsync();
        }

        await using var db = database.NewContext();
        var institutionId = (await db.Institutions.SingleAsync(entity => entity.SeedKey == DataSeeder.InstitutionSeedKey)).Id;
        var medicine = await db.Curricula.SingleAsync(entity => entity.SeedKey == DataSeeder.CurriculumSeedKey);
        var paediatrics = await db.Curricula.SingleAsync(entity =>
            entity.SeedKey != null && entity.SeedKey.StartsWith(PaediatricCatalogueSeeder.CurriculumSeedKeyPrefix));

        var start = new DateOnly(2026, 1, 12);
        db.Set<TraineeProfile>().AddRange(
            new TraineeProfile
            {
                UserId = PaediatricTrainee, InstitutionId = institutionId, CurriculumId = paediatrics.Id,
                ProgrammeStartDate = start, ExpectedCompletionDate = start.AddYears(4), IsActive = true
            },
            new TraineeProfile
            {
                UserId = MedicineTrainee, InstitutionId = institutionId, CurriculumId = medicine.Id,
                ProgrammeStartDate = start, ExpectedCompletionDate = start.AddYears(4), IsActive = true
            });
        await db.SaveChangesAsync();

        return database;
    }

    private sealed class SeedDatabase
    {
        private readonly InMemoryDatabaseRoot _root = new();
        private readonly string _name = Guid.NewGuid().ToString();

        public ApplicationDbContext NewContext()
            => new(new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(_name, _root)
                .Options);
    }
}
