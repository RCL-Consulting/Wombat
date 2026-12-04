using System.Globalization;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Activities;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.ListActivityTypes;
using Wombat.Domain.Activities;
using Wombat.Domain.Curricula;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Activities;

/// <summary>
/// D62 (T146): a type that declares credit is filed only about a registrar whose programme lies inside its scope, at
/// create and at the filing of a draft, and the type menu offers exactly what the write path admits. Before it, a
/// General Medicine ACAT (unkeyed, so unrestricted by the tool lists, D21) filed about a paediatric registrar credited the
/// paediatric curriculum, because credit reads the subject's curriculum whatever the type's scope.
/// </summary>
public sealed class CreditingTypeScopeTests
{
    private const string PaediatricTrainee = "paed-trainee";
    private const string MedicineTrainee = "gm-trainee";
    private const string AssessorId = "assessor-1";

    private const int InstitutionId = 10;
    private const int OtherInstitutionId = 11;

    private const int PaediatricsId = 7;
    private const int PaediatricsSubId = 70;
    private const int MedicineId = 8;
    private const int MedicineSubId = 80;

    private const int PaediatricCurriculumId = 3000;
    private const int MedicineCurriculumId = 3100;
    private const int EpaId = 5000;

    // The types, by id.
    private const int MedicineAcat = 1;
    private const int PaediatricMiniCex = 2;
    private const int OtherInstitutionsAcat = 3;
    private const int OwnInstitutionsAcat = 4;
    private const int MedicineUnratedAcat = 5;

    private static readonly DateOnly ProgrammeStart = new(2026, 1, 12);

    [Fact]
    public async Task AGeneralMedicineAcat_FiledAboutAPaediatricRegistrar_IsRefusedAtCreate_InWordsCarryingNoIds()
    {
        var options = await SeededAsync();

        var attempt = () => CreateAsync(options, MedicineAcat, PaediatricTrainee, AcatData());

        var refusal = (await attempt.Should().ThrowAsync<InvalidOperationException>()).Which;
        refusal.Message.Should().Be(ActivityTypeCreditScope.OutsideScope("ACAT", ActivityScope.Speciality));
        refusal.Message.Should().Contain("'ACAT'").And.Contain("another discipline");
        refusal.Message.Should().NotMatchRegex(@"\d", "the words name the type, never a speciality or curriculum id");
        refusal.Message.Should().NotContain(PaediatricTrainee);

        await using var db = new ApplicationDbContext(options);
        (await db.Activities.CountAsync()).Should().Be(0, "the refusal comes before anything is built");
    }

    [Fact]
    public async Task TheSameAcat_FiledAboutAGeneralMedicineRegistrar_IsCreated()
    {
        var options = await SeededAsync();

        var created = await CreateAsync(options, MedicineAcat, MedicineTrainee, AcatData());

        created.CurrentState.Should().Be("requested", "the ACAT is born requested: the create is its filing");
    }

    [Fact]
    public async Task AnotherInstitutionsCreditingType_IsRefused_AndTheRegistrarsOwnInstitutionsIsCreated()
    {
        var options = await SeededAsync();

        var attempt = () => CreateAsync(options, OtherInstitutionsAcat, MedicineTrainee, AcatData());
        var refusal = (await attempt.Should().ThrowAsync<InvalidOperationException>()).Which;
        refusal.Message.Should().Contain("another institution").And.NotMatchRegex(@"\d");

        (await CreateAsync(options, OwnInstitutionsAcat, MedicineTrainee, AcatData()))
            .CurrentState.Should().Be("requested");
    }

    [Fact]
    public async Task ATypeThatCreditsNothing_IsFiledOutsideItsScope_AsBefore()
    {
        // D62 binds only what a type may CREDIT. An unrated General Medicine type credits no curriculum, so a paediatric
        // registrar filing it is unchanged (the menu offers it by the caller's claims).
        var options = await SeededAsync();

        (await CreateAsync(options, MedicineUnratedAcat, PaediatricTrainee, AcatData()))
            .CurrentState.Should().Be("requested");
    }

    [Fact]
    public async Task APaediatricType_FiledAboutAPaediatricRegistrar_IsCreated()
    {
        var options = await SeededAsync();

        (await CreateAsync(options, PaediatricMiniCex, PaediatricTrainee, MiniCexData()))
            .CurrentState.Should().Be("draft");
    }

    [Fact]
    public async Task ADraft_IsRefusedAtItsFiling_OnceTheRegistrarsProgrammeHasMovedOutsideTheTypesScope()
    {
        // Saved while the registrar trained in Paediatrics; the programme ended and they were admitted to General
        // Medicine (D61) before submitting. The filing is new work, as D55 reads it, so it is asked again.
        var options = await SeededAsync();
        var draft = await CreateAsync(options, PaediatricMiniCex, PaediatricTrainee, MiniCexData());

        await using (var db = new ApplicationDbContext(options))
        {
            var old = await db.Set<TraineeProfile>().SingleAsync(profile => profile.UserId == PaediatricTrainee);
            old.IsActive = false;
            db.Set<TraineeProfile>().Add(Profile(99, PaediatricTrainee, MedicineCurriculumId, InstitutionId));
            await db.SaveChangesAsync();
        }

        var submit = () => TransitionAsync(options, draft.Id, "submit", PaediatricTrainee);

        (await submit.Should().ThrowAsync<InvalidOperationException>())
            .Which.Message.Should().Be(ActivityTypeCreditScope.OutsideScope("Mini-CEX (Paediatrics)", ActivityScope.Speciality));

        await using var read = new ApplicationDbContext(options);
        (await read.Activities.SingleAsync()).CurrentState.Should().Be("draft", "the refusal comes before the move");
    }

    [Fact]
    public async Task ADraftWhoseRegistrarStillTrainsInsideTheScope_IsFiled()
    {
        var options = await SeededAsync();
        var draft = await CreateAsync(options, PaediatricMiniCex, PaediatricTrainee, MiniCexData());

        (await TransitionAsync(options, draft.Id, "submit", PaediatricTrainee)).CurrentState.Should().Be("requested");
    }

    /// <summary>
    /// The menu and the write path agree: for each registrar, with claims in both disciplines (the case the claims filter
    /// alone let through), a type is on the menu exactly when its create is not refused by D62.
    /// </summary>
    [Theory]
    [InlineData(PaediatricTrainee)]
    [InlineData(MedicineTrainee)]
    public async Task TheMenuOffersExactlyTheTypesTheCreateAdmits(string subject)
    {
        var options = await SeededAsync();

        await using var read = new ApplicationDbContext(options);
        var offered = (await new ListActivityTypesQueryHandler(read)
                .Handle(new ListActivityTypesQuery(BothDisciplines(subject), subject), CancellationToken.None))
            .Select(item => item.Id)
            .ToHashSet();

        foreach (var typeId in new[] { MedicineAcat, PaediatricMiniCex, OwnInstitutionsAcat, MedicineUnratedAcat })
        {
            var data = typeId == PaediatricMiniCex ? MiniCexData() : AcatData();
            var refusedByScope = false;
            try
            {
                await CreateAsync(options, typeId, subject, data);
            }
            catch (InvalidOperationException exception) when (exception.Message.Contains("cannot count towards", StringComparison.Ordinal))
            {
                refusedByScope = true;
            }

            offered.Contains(typeId).Should().Be(!refusedByScope, "type {0} for {1}: the menu and the create must agree", typeId, subject);
        }

        offered.Should().Contain(MedicineUnratedAcat, "a type that credits nothing is offered by the claims alone");
        if (subject == PaediatricTrainee)
        {
            offered.Should().NotContain(MedicineAcat).And.Contain(PaediatricMiniCex);
        }
        else
        {
            offered.Should().Contain(MedicineAcat).And.NotContain(PaediatricMiniCex);
        }
    }

    [Theory]
    [InlineData(ActivityScope.Global, null, true)]
    [InlineData(ActivityScope.Institution, InstitutionId, true)]
    [InlineData(ActivityScope.Institution, OtherInstitutionId, false)]
    [InlineData(ActivityScope.Speciality, PaediatricsId, true)]
    [InlineData(ActivityScope.Speciality, MedicineId, false)]
    [InlineData(ActivityScope.SubSpeciality, PaediatricsSubId, true)]
    [InlineData(ActivityScope.SubSpeciality, MedicineSubId, false)]
    [InlineData(ActivityScope.Institution, null, false)]
    public void ThePredicate_ComparesEachScopeWithItsLevelOfTheProgramme(ActivityScope scope, int? scopeId, bool admits)
    {
        var programme = new TraineeScope(InstitutionId, PaediatricsId, PaediatricsSubId);

        ActivityTypeCreditScope.Admits(scope, scopeId, declaresCredit: true, programme).Should().Be(admits);
        ActivityTypeCreditScope.Admits(scope, scopeId, declaresCredit: false, programme).Should().BeTrue("credits nothing");
        ActivityTypeCreditScope.Admits(scope, scopeId, declaresCredit: true, programme: null).Should().BeTrue("no profile");
    }

    [Fact]
    public void AProgrammeWhoseDisciplineDidNotResolve_MatchesNoDisciplineScope()
    {
        var programme = new TraineeScope(InstitutionId, SpecialityId: null, SubSpecialityId: null);

        ActivityTypeCreditScope.Admits(ActivityScope.Speciality, PaediatricsId, declaresCredit: true, programme).Should().BeFalse();
        ActivityTypeCreditScope.Admits(ActivityScope.Institution, InstitutionId, declaresCredit: true, programme).Should().BeTrue();
    }

    // ---- helpers -------------------------------------------------------------------------------------------------

    private static string AcatData() => $$"""
        { "epa_id": {{EpaId}}, "assessor_user_id": "{{AssessorId}}", "observed_on": "2026-03-10", "acute_presentation": "Sepsis" }
        """;

    private static string MiniCexData() => $$"""
        { "epa_id": {{EpaId}}, "assessor_user_id": "{{AssessorId}}", "observed_on": "2026-03-10", "setting": "ward",
          "presenting_problem": "Bronchiolitis", "complexity": "low" }
        """;

    private static ClaimsPrincipal BothDisciplines(string userId) => new(new ClaimsIdentity(
    [
        new Claim(ClaimTypes.NameIdentifier, userId),
        new Claim(ClaimTypes.Role, WombatRoles.Trainee),
        new Claim(WombatClaimTypes.InstitutionId, InstitutionId.ToString(CultureInfo.InvariantCulture)),
        new Claim(WombatClaimTypes.SpecialityId, PaediatricsId.ToString(CultureInfo.InvariantCulture)),
        new Claim(WombatClaimTypes.SpecialityId, MedicineId.ToString(CultureInfo.InvariantCulture))
    ], "test"));

    private static async Task<ActivityDto> CreateAsync(
        DbContextOptions<ApplicationDbContext> options, int typeId, string subject, string dataJson)
    {
        await using var db = new ApplicationDbContext(options);
        return await Service(db).CreateDraftAsync(new CreateActivityInput(typeId, subject, subject, dataJson, Principal(subject)));
    }

    private static async Task<ActivityDto> TransitionAsync(
        DbContextOptions<ApplicationDbContext> options, int activityId, string transitionKey, string actorUserId)
    {
        await using var db = new ApplicationDbContext(options);
        return await Service(db).TransitionAsync(new TransitionActivityInput(
            activityId, transitionKey, actorUserId, Principal(actorUserId), null, null));
    }

    private static async Task<DbContextOptions<ApplicationDbContext>> SeededAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var db = new ApplicationDbContext(options);

        NomineeSeed.AddUser(db, PaediatricTrainee, InstitutionId, WombatRoles.Trainee);
        NomineeSeed.AddUser(db, MedicineTrainee, InstitutionId, WombatRoles.Trainee);
        NomineeSeed.AddUser(db, AssessorId, InstitutionId, WombatRoles.Assessor);

        db.Set<Speciality>().AddRange(
            new Speciality { Id = PaediatricsId, Name = "Paediatrics" },
            new Speciality { Id = MedicineId, Name = "General Medicine" });
        db.Set<SubSpeciality>().AddRange(
            new SubSpeciality { Id = PaediatricsSubId, SpecialityId = PaediatricsId, Name = "Paediatrics" },
            new SubSpeciality { Id = MedicineSubId, SpecialityId = MedicineId, Name = "General Internal Medicine" });
        db.Set<Curriculum>().AddRange(
            new Curriculum { Id = PaediatricCurriculumId, SubSpecialityId = PaediatricsSubId, Name = "Paediatric EPA Curriculum", Version = "11.1", EffectiveFrom = ProgrammeStart },
            new Curriculum { Id = MedicineCurriculumId, SubSpecialityId = MedicineSubId, Name = "IM Core", Version = "2026.1", EffectiveFrom = ProgrammeStart });
        db.Epas.Add(new Epa { Id = EpaId, Code = "EPA-1", Title = "An EPA" });
        db.CurriculumItems.AddRange(
            new CurriculumItem { Id = 4000, CurriculumId = PaediatricCurriculumId, EpaId = EpaId, RequiredCount = 3, MinimumLevelOrder = 3 },
            new CurriculumItem { Id = 4100, CurriculumId = MedicineCurriculumId, EpaId = EpaId, RequiredCount = 3, MinimumLevelOrder = 3 });
        db.Set<TraineeProfile>().AddRange(
            Profile(1, PaediatricTrainee, PaediatricCurriculumId, InstitutionId),
            Profile(2, MedicineTrainee, MedicineCurriculumId, InstitutionId));

        db.ActivityTypes.AddRange(
            TypeFromSeed(MedicineAcat, "acat", "ACAT", ActivityScope.Speciality, MedicineId),
            TypeFromSeed(PaediatricMiniCex, "mini_cex_cpsa", "Mini-CEX (Paediatrics)", ActivityScope.Speciality, PaediatricsId),
            TypeFromSeed(OtherInstitutionsAcat, "acat", "Another hospital's ACAT", ActivityScope.Institution, OtherInstitutionId),
            TypeFromSeed(OwnInstitutionsAcat, "acat", "Our ACAT", ActivityScope.Institution, InstitutionId),
            TypeFromSeed(MedicineUnratedAcat, "acat", "Unrated ACAT", ActivityScope.Speciality, MedicineId,
                creditRulesJson: """{ "counts_for": [] }"""));

        await db.SaveChangesAsync();
        return options;
    }

    private static TraineeProfile Profile(int id, string userId, int curriculumId, int institutionId) => new()
    {
        Id = id,
        UserId = userId,
        InstitutionId = institutionId,
        CurriculumId = curriculumId,
        ProgrammeStartDate = ProgrammeStart,
        ExpectedCompletionDate = ProgrammeStart.AddYears(4),
        IsActive = true
    };

    /// <summary>A published type built from a seed folder on disk, with no instrument key (D21: unrestricted).</summary>
    private static ActivityType TypeFromSeed(
        int id, string seedFolder, string name, ActivityScope scope, int scopeId, string? creditRulesJson = null)
    {
        string Read(string file) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Activities", "Seeds", seedFolder, file));

        var schemaJson = Read("schema.json");
        var workflowJson = Read("workflow.json");
        var creditJson = creditRulesJson ?? Read("credit.json");

        var type = new ActivityType
        {
            Id = id,
            Key = $"{seedFolder}_{id}",
            Name = name,
            Scope = scope,
            ScopeId = scopeId,
            Version = 1,
            IsActive = true,
            SchemaJson = schemaJson,
            WorkflowJson = workflowJson,
            CreditRulesJson = creditJson,
            DisplayFieldsJson = "[]",
            OwnerUserId = "system",
            CreatedOn = DateTime.UtcNow
        };
        type.Versions.Add(new ActivityTypeVersion
        {
            ActivityTypeId = id,
            Version = 1,
            SchemaJson = schemaJson,
            WorkflowJson = workflowJson,
            CreditRulesJson = creditJson,
            DisplayFieldsJson = "[]",
            PublishedByUserId = "system",
            PublishedOn = DateTime.UtcNow
        });
        return type;
    }

    private static ActivityService Service(ApplicationDbContext db)
        => new(db, new SchemaValidator(), new WorkflowEvaluator(), new CreditApplier(db), new FieldPermissionEvaluator());

    private static ClaimsPrincipal Principal(string userId)
        => new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId)], "test"));
}
