using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.Epas;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Infrastructure.Tests.Activities;

public sealed class ActivityReferenceDataServiceTests
{
    [Fact]
    public async Task GetEpaOptions_ScopesToCallerSubSpeciality()
    {
        await using var db = CreateDb();
        // Two sub-specialities under one speciality; caller only scoped to sub-spec 1.
        db.Epas.Add(new Epa { Id = 1, SubSpecialityId = 1, Code = "PAED-002", Title = "Resus", IsActive = true });
        db.Epas.Add(new Epa { Id = 2, SubSpecialityId = 1, Code = "PAED-001", Title = "Admission", IsActive = true });
        db.Epas.Add(new Epa { Id = 3, SubSpecialityId = 2, Code = "OTHER-001", Title = "Out of scope", IsActive = true });
        db.Epas.Add(new Epa { Id = 4, SubSpecialityId = 1, Code = "PAED-099", Title = "Retired", IsActive = false });
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);
        var principal = Principal(subSpecialityIds: [1]);

        var options = await service.GetEpaOptionsAsync(principal);

        // Only active EPAs in sub-spec 1, ordered by code, labelled "Code — Title".
        options.Select(o => o.Value).Should().Equal("2", "1");
        options[0].Label.Should().Be("PAED-001 — Admission");
    }

    [Fact]
    public async Task GetEpaOptions_AStoredEpaThatIsNoLongerInForce_IsOfferedBack_LabelledNoLongerInUse()
    {
        // T196, D48. The pickers offer only EPAs in force, so a deactivated EPA reaches an activity's option list only as
        // the value it stores. It stays on the record (the stored-value rule), and says why nobody else is offered it.
        // An EPA in force that is merely outside the caller's scope is not labelled: it is in use.
        await using var db = CreateDb();
        db.Epas.Add(new Epa { Id = 1, SubSpecialityId = 1, Code = "PAED-001", Title = "Admission", IsActive = true });
        db.Epas.Add(new Epa { Id = 3, SubSpecialityId = 2, Code = "OTHER-001", Title = "Out of scope", IsActive = true });
        var retired = new Epa { Id = 4, SubSpecialityId = 1, Code = "PAED-099", Title = "Retired" };
        retired.Deactivate(new DateTime(2026, 5, 1, 8, 0, 0, DateTimeKind.Utc));
        db.Epas.Add(retired);
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);
        var principal = Principal(subSpecialityIds: [1]);

        var withRetired = await service.GetEpaOptionsAsync(principal, new EpaOptionScope(null, NarrowToCreditable: false, CurrentValue: "4"));

        withRetired.Select(option => (option.Value, option.Label)).Should().BeEquivalentTo(new[]
        {
            ("1", "PAED-001 — Admission"),
            ("4", "PAED-099 — Retired (no longer in use)")
        });

        var withOutOfScope = await service.GetEpaOptionsAsync(principal, new EpaOptionScope(null, NarrowToCreditable: false, CurrentValue: "3"));

        withOutOfScope.Single(option => option.Value == "3").Label.Should().Be("OTHER-001 — Out of scope");
    }

    [Fact]
    public async Task GetEpaOptions_AdministratorSeesAllActive()
    {
        await using var db = CreateDb();
        db.Epas.Add(new Epa { Id = 1, SubSpecialityId = 1, Code = "A-1", Title = "One", IsActive = true });
        db.Epas.Add(new Epa { Id = 2, SubSpecialityId = 2, Code = "A-2", Title = "Two", IsActive = true });
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);
        var admin = Principal(roles: [WombatRoles.Administrator]);

        var options = await service.GetEpaOptionsAsync(admin);

        options.Select(o => o.Value).Should().BeEquivalentTo(["1", "2"]);
    }

    /// <summary>
    /// T291 item 6 (the builder preview's EPA picker). An InstitutionalAdmin is offered the EPAs their catalogue pages read
    /// (<see cref="EpaReadScope" />, T392): the national EPAs of the disciplines the institution has actively adopted, and
    /// its own; never another institution's own EPA, nor a discipline it has not adopted. Until T291 this test pinned the
    /// whole national catalogue ("adoption-based narrowing arrives in phase 4"), and the preview listed the Demo
    /// institution's own EPA-001 to KGK's administrator, which the real form never offers.
    /// </summary>
    [Fact]
    public async Task GetEpaOptions_InstitutionalAdmin_IsOfferedTheAdoptedDisciplinesAndItsOwn_NeverAnotherInstitutionsOwn()
    {
        await using var db = CreateDb();
        db.Set<Speciality>().Add(new Speciality { Id = 1, CollegeId = 1, Name = "Paeds" });
        db.Set<Speciality>().Add(new Speciality { Id = 2, CollegeId = 1, Name = "Surgery" });
        db.Set<Speciality>().Add(new Speciality { Id = 3, CollegeId = 2, Name = "Other college" });
        db.Set<SubSpeciality>().Add(new SubSpeciality { Id = 10, SpecialityId = 1, Name = "Gen Paeds" });
        db.Set<SubSpeciality>().Add(new SubSpeciality { Id = 11, SpecialityId = 2, Name = "Gen Surg" });
        db.Set<SubSpeciality>().Add(new SubSpeciality { Id = 12, SpecialityId = 3, Name = "Other sub" });
        db.Epas.Add(new Epa { Id = 1, SubSpecialityId = 10, Code = "P-1", Title = "Paeds EPA", IsActive = true });
        db.Epas.Add(new Epa { Id = 2, SubSpecialityId = 11, Code = "S-1", Title = "Surg EPA, not adopted", IsActive = true });
        db.Epas.Add(new Epa { Id = 3, SubSpecialityId = 12, Code = "O-1", Title = "Other-college EPA", IsActive = true });
        db.Epas.Add(new Epa { Id = 4, SubSpecialityId = 10, Code = "KGK-001", Title = "Institution 1's own", IsActive = true, OwningInstitutionId = 1 });
        db.Epas.Add(new Epa { Id = 5, SubSpecialityId = 10, Code = "EPA-001", Title = "Institution 2's own", IsActive = true, OwningInstitutionId = 2 });
        db.Set<InstitutionCurriculumAdoption>().AddRange(
            new InstitutionCurriculumAdoption { Id = 1, InstitutionId = 1, CurriculumId = 100, SubSpecialityId = 10, IsActive = true },
            new InstitutionCurriculumAdoption { Id = 2, InstitutionId = 1, CurriculumId = 101, SubSpecialityId = 11, IsActive = false },
            new InstitutionCurriculumAdoption { Id = 3, InstitutionId = 2, CurriculumId = 100, SubSpecialityId = 10, IsActive = true },
            new InstitutionCurriculumAdoption { Id = 4, InstitutionId = 2, CurriculumId = 102, SubSpecialityId = 12, IsActive = true });
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);

        var institutionOne = await service.GetEpaOptionsAsync(Principal(institutionId: 1, roles: [WombatRoles.InstitutionalAdmin]));
        var institutionTwo = await service.GetEpaOptionsAsync(Principal(institutionId: 2, roles: [WombatRoles.InstitutionalAdmin]));

        institutionOne.Select(o => o.Value).Should().BeEquivalentTo(["1", "4"],
            "the adopted Paeds discipline's national EPA and its own; not Surgery (adoption inactive), not the other College, " +
            "not institution 2's own");
        institutionTwo.Select(o => o.Value).Should().BeEquivalentTo(["1", "3", "5"]);
    }

    /// <summary>
    /// T291 item 6: the sub-speciality claims arm (an assessor's form, on a field credit does not read) offers national EPAs
    /// and the caller's own institution's, never another institution's own EPA in the same discipline.
    /// </summary>
    [Fact]
    public async Task GetEpaOptions_BySubSpecialityClaims_LeavesOutAnotherInstitutionsOwnEpa()
    {
        await using var db = CreateDb();
        db.Epas.Add(new Epa { Id = 1, SubSpecialityId = 1, Code = "PAED-001", Title = "National", IsActive = true });
        db.Epas.Add(new Epa { Id = 2, SubSpecialityId = 1, Code = "KGK-001", Title = "Own", IsActive = true, OwningInstitutionId = 1 });
        db.Epas.Add(new Epa { Id = 3, SubSpecialityId = 1, Code = "DEMO-001", Title = "Another's own", IsActive = true, OwningInstitutionId = 2 });
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);

        var options = await service.GetEpaOptionsAsync(Principal(institutionId: 1, subSpecialityIds: [1], roles: [WombatRoles.Assessor]));

        options.Select(o => o.Value).Should().BeEquivalentTo(["1", "2"]);
    }

    /// <summary>
    /// T291 item 6: a CollegeAdmin, whom the builder admits since T300, is offered the College's national EPAs; until T291
    /// the claims arm offered a CollegeAdmin with no sub-speciality claim nothing at all.
    /// </summary>
    [Fact]
    public async Task GetEpaOptions_CollegeAdmin_IsOfferedTheCollegesNationalEpas()
    {
        await using var db = CreateDb();
        db.Set<Speciality>().Add(new Speciality { Id = 1, CollegeId = 1, Name = "Paeds" });
        db.Set<Speciality>().Add(new Speciality { Id = 3, CollegeId = 2, Name = "Other college" });
        db.Set<SubSpeciality>().Add(new SubSpeciality { Id = 10, SpecialityId = 1, Name = "Gen Paeds" });
        db.Set<SubSpeciality>().Add(new SubSpeciality { Id = 12, SpecialityId = 3, Name = "Other sub" });
        db.Epas.Add(new Epa { Id = 1, SubSpecialityId = 10, Code = "P-1", Title = "National", IsActive = true });
        db.Epas.Add(new Epa { Id = 2, SubSpecialityId = 10, Code = "KGK-001", Title = "An institution's own", IsActive = true, OwningInstitutionId = 1 });
        db.Epas.Add(new Epa { Id = 3, SubSpecialityId = 12, Code = "O-1", Title = "Other College", IsActive = true });
        await db.SaveChangesAsync();

        var collegeAdmin = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Role, WombatRoles.CollegeAdmin),
            new Claim(WombatClaimTypes.CollegeId, "1")
        ], "test"));

        var options = await new ActivityReferenceDataService(db).GetEpaOptionsAsync(collegeAdmin);

        options.Select(o => o.Value).Should().BeEquivalentTo(["1"]);
    }

    [Fact]
    public async Task GetNomineeOptions_ListsTheActivityInstitutionsEligiblePeople_NotTheCallers()
    {
        // T102: the picker is the nominee directory, keyed on the activity (its stamped institution and subject), with
        // no caller in the question. Everyone who fails one condition is a decoy.
        await using var db = CreateDb();
        NomineeSeed.AddUser(db, "u1", 1, WombatRoles.Assessor).FirstName = "Thandi";
        db.Users.Local.Single(user => user.Id == "u1").LastName = "Naidoo";
        db.Users.Local.Single(user => user.Id == "u1").Email = "naidoo@kgk";
        NomineeSeed.AddUser(db, "other-institution", 2, WombatRoles.Assessor);
        NomineeSeed.AddUser(db, "not-an-assessor", 1, WombatRoles.Coordinator);
        NomineeSeed.AddUser(db, "deactivated", 1, DateTimeOffset.MaxValue, WombatRoles.Assessor);
        NomineeSeed.AddUser(db, "briefly-locked", 1, DateTimeOffset.UtcNow.AddMinutes(15), WombatRoles.Assessor);
        NomineeSeed.AddUser(db, "subject", 1, WombatRoles.Assessor, WombatRoles.Trainee);
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);

        var options = await service.GetNomineeOptionsAsync(
            new NomineeOptionScope("subject", [WombatRoles.Assessor], ForExistingActivity: true, ActivityInstitutionId: 1, StoredValue: null));

        options.Select(option => option.Value).Should().BeEquivalentTo(["u1", "briefly-locked"],
            "a brute-force lockout lifts by itself; only a deactivation removes someone");
        options.Single(option => option.Value == "u1").Label.Should().Be("Thandi Naidoo (naidoo@kgk)");
    }

    [Fact]
    public async Task GetNomineeOptions_KeepsAStoredNomineeWhoHasFallenOffTheList_LabelledNeutrally()
    {
        await using var db = CreateDb();
        NomineeSeed.AddUser(db, "moved-away", 2, WombatRoles.Assessor);
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);

        var options = await service.GetNomineeOptionsAsync(
            new NomineeOptionScope("subject", [WombatRoles.Assessor], ForExistingActivity: true, ActivityInstitutionId: 1, StoredValue: "moved-away"));

        options.Should().ContainSingle();
        options[0].Value.Should().Be("moved-away");
        options[0].Label.Should().EndWith("(not on the current list)");
        // T342 (C4): by name alone, as the Spec draws it, not with the address the offered people carry.
        options[0].Label.Should().Be("First moved-away (not on the current list)");
    }

    [Fact]
    public async Task GetNomineeOptions_OnAnExistingActivityWithNoStampedInstitution_ListsNobody()
    {
        // The subject is resolvable to institution 1, where u1 is eligible, so an empty list can only mean the null
        // stamp was used as the null stamp, not quietly replaced by the subject's institution.
        await using var db = CreateDb();
        NomineeSeed.AddUser(db, "subject", 1, WombatRoles.Trainee);
        NomineeSeed.AddUser(db, "u1", 1, WombatRoles.Assessor);
        db.Set<TraineeProfile>().Add(ActiveProfile(id: 1, userId: "subject", institutionId: 1));
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);

        var options = await service.GetNomineeOptionsAsync(
            new NomineeOptionScope("subject", [WombatRoles.Assessor], ForExistingActivity: true, ActivityInstitutionId: null, StoredValue: null));

        options.Should().BeEmpty("the write path accepts nobody against a null stamp");

        // Sanity: the same subject on the create page does resolve to institution 1 and finds u1, so the fixture could
        // have produced a non-empty list.
        var onCreate = await service.GetNomineeOptionsAsync(
            new NomineeOptionScope("subject", [WombatRoles.Assessor], ForExistingActivity: false, ActivityInstitutionId: null, StoredValue: null));

        onCreate.Select(option => option.Value).Should().Equal("u1");
    }

    [Fact]
    public async Task GetNomineeOptions_OnAnExistingActivity_UsesTheStamp_NotWhereTheSubjectTrainsNow()
    {
        // The activity was stamped at institution 1; the trainee has since moved to 2. The write path judges an
        // existing activity's nominee against its stamp, so the picker must offer institution 1's people, not 2's.
        await using var db = CreateDb();
        NomineeSeed.AddUser(db, "subject", 2, WombatRoles.Trainee);
        NomineeSeed.AddUser(db, "at-stamped-institution", 1, WombatRoles.Assessor);
        NomineeSeed.AddUser(db, "at-current-institution", 2, WombatRoles.Assessor);
        db.Set<TraineeProfile>().Add(ActiveProfile(id: 1, userId: "subject", institutionId: 2));
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);

        var options = await service.GetNomineeOptionsAsync(
            new NomineeOptionScope("subject", [WombatRoles.Assessor], ForExistingActivity: true, ActivityInstitutionId: 1, StoredValue: null));

        options.Select(option => option.Value).Should().Equal("at-stamped-institution");
    }

    [Fact]
    public async Task GetNomineeOptions_OnTheCreatePage_ResolvesTheSubjectsInstitutionAsTheCreateWillStampIt()
    {
        await using var db = CreateDb();
        NomineeSeed.AddUser(db, "subject", 9, WombatRoles.Trainee);
        NomineeSeed.AddUser(db, "at-profile-institution", 1, WombatRoles.Assessor);
        NomineeSeed.AddUser(db, "at-identity-institution", 9, WombatRoles.Assessor);
        // The active profile wins over the Identity row, exactly as ActivityService stamps it.
        db.Set<TraineeProfile>().Add(new TraineeProfile
        {
            Id = 1,
            UserId = "subject",
            InstitutionId = 1,
            CurriculumId = 77,
            ProgrammeStartDate = new DateOnly(2026, 1, 1),
            ExpectedCompletionDate = new DateOnly(2029, 1, 1),
            IsActive = true
        });
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);

        var options = await service.GetNomineeOptionsAsync(
            new NomineeOptionScope("subject", [WombatRoles.Assessor], ForExistingActivity: false, ActivityInstitutionId: null, StoredValue: null));

        options.Select(option => option.Value).Should().Equal("at-profile-institution");
    }

    [Fact]
    public async Task GetNomineeOptions_RequiresEveryRole()
    {
        await using var db = CreateDb();
        NomineeSeed.AddUser(db, "both", 1, WombatRoles.Assessor, WombatRoles.CommitteeMember);
        NomineeSeed.AddUser(db, "assessor-only", 1, WombatRoles.Assessor);
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);

        var options = await service.GetNomineeOptionsAsync(new NomineeOptionScope(
            "subject", [WombatRoles.Assessor, WombatRoles.CommitteeMember], ForExistingActivity: true, ActivityInstitutionId: 1, StoredValue: null));

        options.Select(option => option.Value).Should().Equal("both");
    }

    [Fact]
    public async Task GetUserOption_ReturnsOnePersonsLabel_OrNullForAnUnknownId()
    {
        await using var db = CreateDb();
        NomineeSeed.AddUser(db, "u1", 1, WombatRoles.Assessor);
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);

        (await service.GetUserOptionAsync("u1"))!.Value.Should().Be("u1");
        (await service.GetUserOptionAsync("nobody")).Should().BeNull();
    }

    [Fact]
    public async Task GetScaleLevelOptions_ResolvesByIdAndOrdersByLevel()
    {
        await using var db = CreateDb();
        db.Set<EntrustmentScale>().Add(new EntrustmentScale { Id = 2, Name = "Paed General Entrustment Scale" });
        db.Set<EntrustmentLevel>().Add(new EntrustmentLevel { Id = 10, ScaleId = 2, Order = 2, Label = "Direct supervision" });
        db.Set<EntrustmentLevel>().Add(new EntrustmentLevel { Id = 11, ScaleId = 2, Order = 1, Label = "Observation only" });
        db.Set<EntrustmentLevel>().Add(new EntrustmentLevel { Id = 12, ScaleId = 99, Order = 1, Label = "Other scale" });
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);

        var byId = await service.GetEntrustmentScaleLevelOptionsAsync("2");
        byId.Select(o => o.Value).Should().Equal("1", "2");
        // T100: the Value stays the Order (the stored, compared datum); the Label is the rung alone.
        byId[0].Label.Should().Be("Observation only");

        var byName = await service.GetEntrustmentScaleLevelOptionsAsync("Paed General Entrustment Scale");
        byName.Should().HaveCount(2);

        (await service.GetEntrustmentScaleLevelOptionsAsync(null)).Should().BeEmpty();
        (await service.GetEntrustmentScaleLevelOptionsAsync("nonexistent")).Should().BeEmpty();
    }

    [Fact]
    public async Task GetScaleRungs_CarryEachRungsDescriptor_BesideItsOrderAndLabel()
    {
        // T342, B12: the rung row prints the College's descriptor, and "Rated 4" of a stored 5 is the Label of Order 5.
        await using var db = CreateDb();
        db.Set<EntrustmentScale>().Add(new EntrustmentScale { Id = 3, Name = "CPSA v11.1" });
        db.Set<EntrustmentLevel>().AddRange(
            new EntrustmentLevel { Id = 20, ScaleId = 3, Order = 5, Label = "4", Description = "  Supervision at a distance.  " },
            new EntrustmentLevel { Id = 21, ScaleId = 3, Order = 4, Label = "3b", Description = "Indirect supervision, on call." },
            new EntrustmentLevel { Id = 22, ScaleId = 3, Order = 6, Label = "5", Description = "   " },
            new EntrustmentLevel { Id = 23, ScaleId = 99, Order = 5, Label = "Other scale" });
        await db.SaveChangesAsync();

        var service = new ActivityReferenceDataService(db);

        var rungs = await service.GetEntrustmentScaleRungsAsync("CPSA v11.1");

        rungs.Should().Equal(
            new EntrustmentRung(4, "3b", "Indirect supervision, on call."),
            new EntrustmentRung(5, "4", "Supervision at a distance."),
            new EntrustmentRung(6, "5", null));
        rungs.Single(rung => rung.Order == 5).Label.Should().Be("4", "a stored 5 reads as the rung \"4\"");

        // The same ladder the level options read, in the same order.
        (await service.GetEntrustmentScaleLevelOptionsAsync("CPSA v11.1"))
            .Select(option => (option.Value, option.Label))
            .Should().Equal(rungs.Select(rung => (rung.Order.ToString(), rung.Label)));

        (await service.GetEntrustmentScaleRungsAsync(null)).Should().BeEmpty();
        (await service.GetEntrustmentScaleRungsAsync("nonexistent")).Should().BeEmpty();
    }

    private static TraineeProfile ActiveProfile(int id, string userId, int institutionId)
        => new()
        {
            Id = id,
            UserId = userId,
            InstitutionId = institutionId,
            CurriculumId = 77,
            ProgrammeStartDate = new DateOnly(2026, 1, 1),
            ExpectedCompletionDate = new DateOnly(2029, 1, 1),
            IsActive = true
        };

    private static ApplicationDbContext CreateDb()
        => new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static ClaimsPrincipal Principal(
        int? institutionId = null,
        IReadOnlyCollection<int>? subSpecialityIds = null,
        IReadOnlyCollection<string>? roles = null)
    {
        var claims = new List<Claim>();
        if (institutionId.HasValue)
        {
            claims.Add(new Claim(WombatClaimTypes.InstitutionId, institutionId.Value.ToString()));
        }
        foreach (var subId in subSpecialityIds ?? [])
        {
            claims.Add(new Claim(WombatClaimTypes.SubSpecialityId, subId.ToString()));
        }
        foreach (var role in roles ?? [])
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }
}
