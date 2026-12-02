using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Trainees;
using Wombat.Application.Features.Users.Queries.GetUserById;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Curricula;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Features.Trainees;

/// <summary>
/// D61 (T374): staff admit an existing account with no active trainee profile, a former trainee (D54) or staff starting a
/// programme. It gets the Trainee role and a new profile, keeping its other roles and any archived record. The
/// InstitutionalAdmin scope rules hold (T056): an admin of one institution cannot admit an account of another. Until T374
/// only a PendingTrainee could be admitted, so such an account had no way onto a programme.
/// </summary>
public sealed class ExistingAccountAdmissionTests
{
    private const int Kgk = 10;
    private const int Other = 11;
    private const int Paediatrics = 1;
    private const int GeneralPaediatrics = 1;
    private const int Neonatology = 2;
    private const int PaedCurriculum = 3000;
    private const int NeoCurriculum = 3001;

    private static readonly FixedClock Today = new(new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task AFormerTrainee_IsAdmittedToASecondProgramme_TakingItsScope_AndTheEndedProfileIsKept()
    {
        await using var db = Seeded();
        db.TraineeProfiles.Add(EndedProfile("duplessis"));
        await db.SaveChangesAsync();
        var users = Directory(DuPlessis());

        await Handler(db, users).Handle(Admit("duplessis", NeoCurriculum), CancellationToken.None);

        var profiles = await db.TraineeProfiles.OrderBy(profile => profile.Id).ToListAsync();
        profiles.Should().HaveCount(2);
        profiles[0].IsActive.Should().BeFalse("the archived record is kept as it was");
        profiles[0].CurriculumId.Should().Be(PaedCurriculum);
        profiles[1].IsActive.Should().BeTrue();
        profiles[1].CurriculumId.Should().Be(NeoCurriculum);

        // A role-less account is offered every adopted curriculum and takes the chosen one's scope (as M14).
        users.Verify(service => service.UpdateScopeAsync(
            "duplessis",
            Kgk,
            It.Is<IReadOnlyCollection<int>>(ids => ids.SequenceEqual(new[] { Paediatrics })),
            It.Is<IReadOnlyCollection<int>>(ids => ids.SequenceEqual(new[] { Neonatology })),
            It.IsAny<CancellationToken>()), Times.Once);
        users.Verify(service => service.PromotePendingTraineeAsync("duplessis", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task StaffWithOtherRoles_AreAdmitted_KeepingTheirScope_AndAreOfferedOnlyCurriculaInsideIt()
    {
        await using var db = Seeded();
        var users = Directory(Zulu());

        var candidate = await new GetAdmissionCandidateQueryHandler(db, users.Object, Today)
            .Handle(new GetAdmissionCandidateQuery("zulu", TestPrincipals.InstitutionalAdmin(Kgk)), CancellationToken.None);

        candidate.Should().NotBeNull();
        candidate!.IsExistingAccount.Should().BeTrue();
        candidate.HeldRoles.Should().Equal(WombatRoles.CommitteeMember, WombatRoles.Assessor);
        candidate.SetsScope.Should().BeFalse();
        candidate.Curricula.Select(curriculum => curriculum.Id).Should().Equal(PaedCurriculum);

        var outside = () => Handler(db, users).Handle(Admit("zulu", NeoCurriculum), CancellationToken.None);
        (await outside.Should().ThrowAsync<TraineeAdmissionRefusedException>())
            .Which.Reason.Should().Be(TraineeAdmissionRefusal.CurriculumNotOffered);

        await Handler(db, users).Handle(Admit("zulu", PaedCurriculum), CancellationToken.None);

        (await db.TraineeProfiles.SingleAsync()).CurriculumId.Should().Be(PaedCurriculum);
        users.Verify(service => service.UpdateScopeAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()), Times.Never,
            "the scope is the account's: a new one would change what its other roles reach");
        users.Verify(service => service.PromotePendingTraineeAsync("zulu", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AFormerTrainee_IsOfferedEveryAdoptedCurriculum_AsAnAccountWithNoRole()
    {
        await using var db = Seeded();
        db.TraineeProfiles.Add(EndedProfile("duplessis"));
        await db.SaveChangesAsync();

        var candidate = await new GetAdmissionCandidateQueryHandler(db, Directory(DuPlessis()).Object, Today)
            .Handle(new GetAdmissionCandidateQuery("duplessis", TestPrincipals.InstitutionalAdmin(Kgk)), CancellationToken.None);

        candidate!.IsExistingAccount.Should().BeTrue();
        candidate.HeldRoles.Should().BeEmpty();
        candidate.SetsScope.Should().BeTrue();
        candidate.HasInvitedScope.Should().BeFalse();
        candidate.Curricula.Select(curriculum => curriculum.Id).Should().BeEquivalentTo([PaedCurriculum, NeoCurriculum]);
    }

    [Fact]
    public async Task AnInstitutionalAdminOfAnotherInstitution_CannotAdmitTheAccount_AndCannotReadIt()
    {
        await using var db = Seeded();
        var users = Directory(DuPlessis());

        var act = () => Handler(db, users).Handle(
            new AdmitTraineeCommand("duplessis", NeoCurriculum, new DateOnly(2026, 12, 2), null, TestPrincipals.InstitutionalAdmin(Other)),
            CancellationToken.None);

        (await act.Should().ThrowAsync<TraineeAdmissionRefusedException>()).Which.Reason.Should().Be(TraineeAdmissionRefusal.NotPending);
        db.TraineeProfiles.Should().BeEmpty();
        (await new GetAdmissionCandidateQueryHandler(db, users.Object, Today)
            .Handle(new GetAdmissionCandidateQuery("duplessis", TestPrincipals.InstitutionalAdmin(Other)), CancellationToken.None))
            .Should().BeNull();
    }

    [Fact]
    public async Task AnAccountWithARunningProgramme_IsToldItIsAdmitted_AndIsNotACandidate()
    {
        await using var db = Seeded();
        var profile = EndedProfile("duplessis");
        profile.IsActive = true;
        db.TraineeProfiles.Add(profile);
        await db.SaveChangesAsync();
        var users = Directory(DuPlessis());

        var act = () => Handler(db, users).Handle(Admit("duplessis", NeoCurriculum), CancellationToken.None);

        (await act.Should().ThrowAsync<TraineeAdmissionRefusedException>()).Which.Reason.Should().Be(TraineeAdmissionRefusal.AlreadyAdmitted);
        (await new GetAdmissionCandidateQueryHandler(db, users.Object, Today)
            .Handle(new GetAdmissionCandidateQuery("duplessis", TestPrincipals.InstitutionalAdmin(Kgk)), CancellationToken.None))
            .Should().BeNull();
    }

    [Fact]
    public async Task TheCallersOwnAccount_AndForAnInstitutionalAdminAnAdministrators_AreNotAdmitted()
    {
        await using var db = Seeded();
        var self = new UserIdentityDetails("inst-admin-user", "mbatha@kgk", "Nolwazi", "Mbatha", Kgk, [], [], [WombatRoles.InstitutionalAdmin]);
        var administrator = new UserIdentityDetails("root", "root@kgk", "Root", "Admin", Kgk, [], [], [WombatRoles.Administrator]);
        var users = Directory(self, administrator);

        foreach (var userId in new[] { "inst-admin-user", "root" })
        {
            var act = () => Handler(db, users).Handle(Admit(userId, NeoCurriculum), CancellationToken.None);
            (await act.Should().ThrowAsync<TraineeAdmissionRefusedException>()).Which.Reason.Should().Be(TraineeAdmissionRefusal.NotPending);
        }

        db.TraineeProfiles.Should().BeEmpty();
    }

    /// <summary>
    /// Review MUST (T276): an erasure (which deactivates the account and takes every role) that commits between the
    /// checks and the role swap is caught by reading the account again under the erasure hold, before anything is
    /// staged. Since D61 the swap no longer needs PendingTrainee, so it would not fail on its own.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AnAccountErasedBetweenTheChecksAndTheSwap_IsRefused_AndNothingIsSaved(bool wasWaiting)
    {
        await using var db = Seeded();
        var before = wasWaiting ? DuPlessis() with { Roles = [WombatRoles.PendingTrainee] } : DuPlessis();
        var erased = DuPlessis() with { Roles = [], IsDeactivated = true };
        var users = new Mock<IUserAdministrationService>().RunsTransactions();
        users.SetupSequence(service => service.GetByIdAsync("duplessis", It.IsAny<CancellationToken>()))
            .ReturnsAsync(before)
            .ReturnsAsync(erased);

        var act = () => Handler(db, users).Handle(Admit("duplessis", PaedCurriculum), CancellationToken.None);

        (await act.Should().ThrowAsync<TraineeAdmissionRefusedException>()).Which.Reason.Should().Be(TraineeAdmissionRefusal.Deactivated);
        db.TraineeProfiles.Should().BeEmpty();
        db.ChangeTracker.HasChanges().Should().BeFalse();
        users.Verify(service => service.PromotePendingTraineeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        users.Verify(service => service.UpdateScopeAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>Review SHOULD: the own-account and Administrator guards hold for a waiting registrar too.</summary>
    [Fact]
    public async Task AWaitingRegistrar_WhoIsTheCaller_OrHoldsAdministrator_IsNotAdmittedByAnInstitutionalAdmin()
    {
        await using var db = Seeded();
        var self = new UserIdentityDetails("inst-admin-user", "me@kgk", "Nolwazi", "Mbatha", Kgk, [Paediatrics], [GeneralPaediatrics],
            [WombatRoles.InstitutionalAdmin, WombatRoles.PendingTrainee]);
        var administrator = new UserIdentityDetails("root", "root@kgk", "Root", "Admin", Kgk, [Paediatrics], [GeneralPaediatrics],
            [WombatRoles.Administrator, WombatRoles.PendingTrainee]);
        var users = Directory(self, administrator);

        foreach (var userId in new[] { "inst-admin-user", "root" })
        {
            var act = () => Handler(db, users).Handle(Admit(userId, PaedCurriculum), CancellationToken.None);
            (await act.Should().ThrowAsync<TraineeAdmissionRefusedException>()).Which.Reason.Should().Be(TraineeAdmissionRefusal.NotPending);
            (await new GetAdmissionCandidateQueryHandler(db, users.Object, Today)
                .Handle(new GetAdmissionCandidateQuery(userId, TestPrincipals.InstitutionalAdmin(Kgk)), CancellationToken.None))
                .Should().BeNull();
        }

        // An Administrator may admit the waiting Administrator account.
        await Handler(db, users).Handle(
            new AdmitTraineeCommand("root", PaedCurriculum, new DateOnly(2026, 12, 2), null, TestPrincipals.Administrator()),
            CancellationToken.None);
        db.TraineeProfiles.Should().ContainSingle(profile => profile.UserId == "root");
    }

    [Fact]
    public async Task AnAccountThatHoldsTrainee_WithoutAProfile_IsNotAdmissible()
    {
        await using var db = Seeded();
        var users = Directory(DuPlessis() with { Roles = [WombatRoles.Trainee] });

        var act = () => Handler(db, users).Handle(Admit("duplessis", NeoCurriculum), CancellationToken.None);

        (await act.Should().ThrowAsync<TraineeAdmissionRefusedException>()).Which.Reason.Should().Be(TraineeAdmissionRefusal.NotPending);
    }

    [Theory]
    [InlineData("duplessis", true)]
    [InlineData("zulu", true)]
    [InlineData("molefe-pending", false)]
    [InlineData("dlamini-trainee", false)]
    [InlineData("locked", false)]
    public async Task TheUserPage_OffersAdmitToAProgramme_OnlyForAnAccountTheAdmissionWouldTake(string userId, bool offered)
    {
        await using var db = Seeded();
        var users = Directory(
            DuPlessis(),
            Zulu(),
            new UserIdentityDetails("molefe-pending", "m@kgk", "Lerato", "Molefe", Kgk, [Paediatrics], [GeneralPaediatrics], [WombatRoles.PendingTrainee]),
            new UserIdentityDetails("dlamini-trainee", "d@kgk", "Anele", "Dlamini", Kgk, [Paediatrics], [GeneralPaediatrics], [WombatRoles.Trainee]),
            DuPlessis() with { UserId = "locked", IsDeactivated = true });
        users.Setup(service => service.GetSignInMethodsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AccountSignInMethods(true, [], true));

        var detail = await new GetUserByIdQueryHandler(users.Object, db)
            .Handle(new GetUserByIdQuery(userId, TestPrincipals.InstitutionalAdmin(Kgk)), CancellationToken.None);

        detail!.MayAdmitToProgramme.Should().Be(offered);
    }

    // ── Fixtures ─────────────────────────────────────────────────────────────────

    private static AdmitTraineeCommandHandler Handler(ApplicationDbContext db, Mock<IUserAdministrationService> users)
        => new(db, users.Object, new TestNotices(users.Object).Notices, Today);

    private static AdmitTraineeCommand Admit(string userId, int curriculumId)
        => new(userId, curriculumId, new DateOnly(2026, 12, 2), null, TestPrincipals.InstitutionalAdmin(Kgk));

    /// <summary>A former trainee (D54): no role, the old programme's scope.</summary>
    private static UserIdentityDetails DuPlessis() => new(
        "duplessis", "duplessis@kgk.wombat.local", "Pieter", "du Plessis", Kgk, [Paediatrics], [GeneralPaediatrics], []);

    /// <summary>Staff with roles scoped to the Paediatrics sub-speciality.</summary>
    private static UserIdentityDetails Zulu() => new(
        "zulu", "zulu@kgk.wombat.local", "Thandi", "Zulu", Kgk, [Paediatrics], [GeneralPaediatrics],
        [WombatRoles.CommitteeMember, WombatRoles.Assessor]);

    private static TraineeProfile EndedProfile(string userId) => new()
    {
        UserId = userId,
        InstitutionId = Kgk,
        CurriculumId = PaedCurriculum,
        ProgrammeStartDate = new DateOnly(2025, 1, 15),
        AdmittedOn = new DateOnly(2025, 1, 15),
        ExpectedCompletionDate = new DateOnly(2029, 1, 14),
        IsActive = false
    };

    private static Mock<IUserAdministrationService> Directory(params UserIdentityDetails[] users)
    {
        var directory = new Mock<IUserAdministrationService>().RunsTransactions();
        foreach (var user in users)
        {
            directory.Setup(service => service.GetByIdAsync(user.UserId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        }

        return directory;
    }

    private static ApplicationDbContext Seeded()
    {
        var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

        db.Set<Institution>().AddRange(
            new Institution { Id = Kgk, Name = "Kgosi Kgari Teaching Hospital", ShortCode = "KGK", IsActive = true, CreatedOn = DateTime.UtcNow },
            new Institution { Id = Other, Name = "Other Hospital", ShortCode = "OTH", IsActive = true, CreatedOn = DateTime.UtcNow });
        db.Set<Speciality>().Add(new Speciality { Id = Paediatrics, CollegeId = 1, Name = "Paediatrics", IsActive = true });
        db.Set<SubSpeciality>().AddRange(
            new SubSpeciality { Id = GeneralPaediatrics, SpecialityId = Paediatrics, Name = "Paediatrics", IsActive = true },
            new SubSpeciality { Id = Neonatology, SpecialityId = Paediatrics, Name = "Neonatology", IsActive = true });
        db.Set<Curriculum>().AddRange(
            new Curriculum
            {
                Id = PaedCurriculum, SubSpecialityId = GeneralPaediatrics, Name = "Paediatric EPA Curriculum", Version = "11.1",
                Items = [new CurriculumItem { Id = 4000, WindowMonths = 12, RequiredCount = 1, MinimumLevelOrder = 3, EpaId = 5000 }]
            },
            new Curriculum { Id = NeoCurriculum, SubSpecialityId = Neonatology, Name = "Neonatal Curriculum", Version = "1.0" });
        db.Set<InstitutionCurriculumAdoption>().AddRange(
            new InstitutionCurriculumAdoption
            {
                Id = 1, InstitutionId = Kgk, CurriculumId = PaedCurriculum, SubSpecialityId = GeneralPaediatrics, AdoptedOn = new DateOnly(2026, 1, 1), IsActive = true
            },
            new InstitutionCurriculumAdoption
            {
                Id = 2, InstitutionId = Kgk, CurriculumId = NeoCurriculum, SubSpecialityId = Neonatology, AdoptedOn = new DateOnly(2026, 1, 1), IsActive = true
            });
        db.SaveChanges();
        return db;
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
