using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Wombat.Application.Common;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Trainees;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Curricula;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Application.Tests.Features.Trainees;

/// <summary>
/// T139: leave is recorded and removed by whoever administers trainee profiles (an Administrator, or an InstitutionalAdmin of
/// the profile's institution, never one who also holds Trainee), on a running programme, and each change writes the expected
/// completion: 48 months of training from the start, plus every day of leave.
/// </summary>
public sealed class TraineeLeaveCommandTests : IAsyncLifetime
{
    private const int Kgk = 10;
    private const int Other = 20;
    private static readonly DateOnly Start = new(2026, 1, 15);

    private ApplicationDbContext _db = null!;
    private int _profileId;

    public async Task InitializeAsync()
    {
        _db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

        _db.Institutions.AddRange(
            new Institution { Id = Kgk, Name = "KGK", ShortCode = "KGK", IsActive = true, CreatedOn = DateTime.UtcNow },
            new Institution { Id = Other, Name = "Other", ShortCode = "OTH", IsActive = true, CreatedOn = DateTime.UtcNow });
        _db.Specialities.Add(new Speciality { Id = 1, CollegeId = 1, Name = "Paediatrics", IsActive = true });
        _db.SubSpecialities.Add(new SubSpeciality { Id = 1, SpecialityId = 1, Name = "Paediatrics", IsActive = true });
        _db.Curricula.Add(new Curriculum { Id = 1, SubSpecialityId = 1, Name = "Paediatric EPA Curriculum", Version = "11.1", IsActive = true });
        var profile = new TraineeProfile
        {
            UserId = "mahlangu",
            InstitutionId = Kgk,
            CurriculumId = 1,
            ProgrammeStartDate = Start,
            ExpectedCompletionDate = TraineeProfile.ExpectedFor(Start),
            IsActive = true
        };
        _db.TraineeProfiles.Add(profile);
        await _db.SaveChangesAsync();
        _profileId = profile.Id;
        _db.ChangeTracker.Clear();
    }

    public Task DisposeAsync()
    {
        _db.Dispose();
        return Task.CompletedTask;
    }

    private Task<TraineeLeaveResult> RecordAsync(DateOnly from, DateOnly to, TraineeLeaveKind kind, System.Security.Claims.ClaimsPrincipal? caller = null)
        => new RecordTraineeLeaveCommandHandler(_db, new TraineeCreditLock(_db)).Handle(
            new RecordTraineeLeaveCommand(_profileId, from, to, kind, caller ?? TestPrincipals.InstitutionalAdmin(Kgk)),
            CancellationToken.None);

    private async Task<TraineeProfile> StoredAsync()
    {
        _db.ChangeTracker.Clear();
        return await _db.TraineeProfiles.Include(entity => entity.Leave).SingleAsync(entity => entity.Id == _profileId);
    }

    [Fact]
    public async Task Recording_StoresTheLeave_AndPushesOutTheStoredCompletion()
    {
        var result = await RecordAsync(new DateOnly(2027, 3, 1), new DateOnly(2027, 6, 30), TraineeLeaveKind.Maternity);

        result.ExpectedCompletionDate.Should().Be(new DateOnly(2030, 5, 16), "2030-01-14 plus 122 days");
        result.Leave.Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            FromDate = new DateOnly(2027, 3, 1),
            ToDate = new DateOnly(2027, 6, 30),
            Kind = TraineeLeaveKind.Maternity,
            Days = 122
        });
        result.LeaveDays.Should().Be(122);

        var stored = await StoredAsync();
        stored.ExpectedCompletionDate.Should().Be(new DateOnly(2030, 5, 16));
        stored.Leave.Should().ContainSingle();
    }

    [Fact]
    public async Task TwoLeaves_ListInDateOrder_AndAddTogether()
    {
        await RecordAsync(new DateOnly(2028, 5, 1), new DateOnly(2028, 5, 31), TraineeLeaveKind.LongSick);
        var result = await RecordAsync(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.Maternity);

        result.Leave.Select(leave => leave.FromDate).Should().Equal(new DateOnly(2027, 3, 1), new DateOnly(2028, 5, 1));
        result.ExpectedCompletionDate.Should().Be(new DateOnly(2030, 1, 14).AddDays(62));
    }

    [Fact]
    public async Task Removing_TakesTheLeaveAway_AndBringsTheCompletionBack()
    {
        var recorded = await RecordAsync(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.LongSick);
        _db.ChangeTracker.Clear();

        var result = await new RemoveTraineeLeaveCommandHandler(_db, new TraineeCreditLock(_db)).Handle(
            new RemoveTraineeLeaveCommand(_profileId, recorded.Leave.Single().Id, TestPrincipals.Administrator()),
            CancellationToken.None);

        result.Leave.Should().BeEmpty();
        result.ExpectedCompletionDate.Should().Be(new DateOnly(2030, 1, 14));
        var stored = await StoredAsync();
        stored.Leave.Should().BeEmpty();
        stored.ExpectedCompletionDate.Should().Be(new DateOnly(2030, 1, 14));
        (await _db.Set<TraineeLeave>().CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task OverlappingLeave_IsRefused_AndNothingIsSaved()
    {
        await RecordAsync(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.LongSick);
        _db.ChangeTracker.Clear();

        var act = () => RecordAsync(new DateOnly(2027, 3, 15), new DateOnly(2027, 4, 15), TraineeLeaveKind.Maternity);

        (await act.Should().ThrowAsync<TraineeProfileRefusedException>()).WithMessage("*overlaps the long sick leave*");
        var stored = await StoredAsync();
        stored.Leave.Should().ContainSingle();
        stored.ExpectedCompletionDate.Should().Be(new DateOnly(2030, 1, 14).AddDays(31));
    }

    [Fact]
    public async Task LeaveBeforeTheStart_OrAfterTheTraining_IsRefused()
    {
        var before = () => RecordAsync(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), TraineeLeaveKind.Maternity);
        var after = () => RecordAsync(new DateOnly(2030, 1, 15), new DateOnly(2030, 3, 31), TraineeLeaveKind.Maternity);

        await before.Should().ThrowAsync<TraineeProfileRefusedException>();
        await after.Should().ThrowAsync<TraineeProfileRefusedException>();
        (await StoredAsync()).Leave.Should().BeEmpty();
    }

    [Fact]
    public async Task AnInstitutionalAdminOfAnotherInstitution_IsRefused()
    {
        var act = () => RecordAsync(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.Maternity, TestPrincipals.InstitutionalAdmin(Other));

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        (await StoredAsync()).Leave.Should().BeEmpty();
    }

    public static TheoryData<string> NotAdministrators => new()
    {
        WombatRoles.Trainee, WombatRoles.Coordinator, WombatRoles.CommitteeMember, WombatRoles.Assessor, WombatRoles.SpecialityAdmin
    };

    [Theory]
    [MemberData(nameof(NotAdministrators))]
    public async Task ACallerWhoDoesNotAdministerTrainees_IsRefused_BeforeAnythingIsRead(string role)
    {
        var act = () => RecordAsync(
            new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.Maternity,
            TestPrincipals.InRole(role, "someone", Kgk, specialityId: 1));

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task AnInstitutionalAdminWhoAlsoHoldsTrainee_IsRefused()
    {
        var act = () => RecordAsync(
            new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.Maternity,
            TestPrincipals.InRoles([WombatRoles.InstitutionalAdmin, WombatRoles.Trainee], "mahlangu", Kgk));

        (await act.Should().ThrowAsync<UnauthorizedAccessException>()).WithMessage(TraineeAdministrationRules.TraineeAdministersNoTrainee);
    }

    [Fact]
    public async Task AnEndedProgramme_IsArchived_AndRefusesLeave()
    {
        var profile = await _db.TraineeProfiles.SingleAsync();
        profile.Complete(new DateOnly(2026, 11, 30), new DateOnly(2026, 12, 4));
        await _db.SaveChangesAsync();
        _db.ChangeTracker.Clear();

        var act = () => RecordAsync(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), TraineeLeaveKind.Maternity, TestPrincipals.Administrator());

        (await act.Should().ThrowAsync<TraineeProfileRefusedException>()).WithMessage("This programme ended on 2026-11-30*");
    }

    [Fact]
    public async Task AnUnknownProfile_IsNotFound()
    {
        var act = () => new RecordTraineeLeaveCommandHandler(_db, new TraineeCreditLock(_db)).Handle(
            new RecordTraineeLeaveCommand(_profileId + 100, new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.Maternity, TestPrincipals.Administrator()),
            CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task RemovingLeaveOfAnotherProfile_IsRefused()
    {
        var act = () => new RemoveTraineeLeaveCommandHandler(_db, new TraineeCreditLock(_db)).Handle(
            new RemoveTraineeLeaveCommand(_profileId, 999, TestPrincipals.Administrator()),
            CancellationToken.None);

        await act.Should().ThrowAsync<TraineeProfileRefusedException>();
    }

    // ── The hold (T139 review) ──────────────────────────────────────────────────

    [Fact]
    public async Task Recording_HoldsTheProfileBeforeReadingIt_AndCommitsTheHoldAfterItsSave()
    {
        var events = new List<string>();

        await new RecordTraineeLeaveCommandHandler(_db, new RecordingMoveLock(_db, events)).Handle(
            new RecordTraineeLeaveCommand(_profileId, new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.Maternity, TestPrincipals.Administrator()),
            CancellationToken.None);

        events.Should().Equal($"hold move {_profileId} (anything read: False)", "commit (saved: True)");
    }

    [Fact]
    public async Task Removing_HoldsTheProfileBeforeReadingIt_AndCommitsTheHoldAfterItsSave()
    {
        var recorded = await RecordAsync(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.LongSick);
        _db.ChangeTracker.Clear();
        var events = new List<string>();

        await new RemoveTraineeLeaveCommandHandler(_db, new RecordingMoveLock(_db, events)).Handle(
            new RemoveTraineeLeaveCommand(_profileId, recorded.Leave.Single().Id, TestPrincipals.Administrator()),
            CancellationToken.None);

        events.Should().Equal($"hold move {_profileId} (anything read: False)", "commit (saved: True)");
    }

    [Fact]
    public async Task ARefusedLeave_NeverCommitsTheHold()
    {
        var events = new List<string>();

        var act = () => new RecordTraineeLeaveCommandHandler(_db, new RecordingMoveLock(_db, events)).Handle(
            new RecordTraineeLeaveCommand(_profileId, new DateOnly(2025, 3, 1), new DateOnly(2025, 3, 31), TraineeLeaveKind.Maternity, TestPrincipals.Administrator()),
            CancellationToken.None);

        await act.Should().ThrowAsync<TraineeProfileRefusedException>();
        events.Should().Equal($"hold move {_profileId} (anything read: False)");
    }

    [Fact]
    public async Task ACallerWhoDoesNotAdministerTrainees_TakesNoHold()
    {
        var events = new List<string>();

        var act = () => new RecordTraineeLeaveCommandHandler(_db, new RecordingMoveLock(_db, events)).Handle(
            new RecordTraineeLeaveCommand(_profileId, new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.Maternity, TestPrincipals.Trainee("mahlangu", Kgk)),
            CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        events.Should().BeEmpty();
    }

    /// <summary>Records when the move's hold is taken and committed, as <c>TraineeProfileMoveTests</c>' does.</summary>
    private sealed class RecordingMoveLock(ApplicationDbContext db, List<string> events) : ITraineeCreditLock
    {
        public Task<ICreditHold> HoldForMoveAsync(int traineeProfileId, CancellationToken cancellationToken)
        {
            events.Add($"hold move {traineeProfileId} (anything read: {db.ChangeTracker.Entries().Any()})");
            return Task.FromResult<ICreditHold>(new Hold(db, events));
        }

        public Task<ICreditHold> HoldForEndAsync(int traineeProfileId, CancellationToken cancellationToken)
            => throw new NotSupportedException("A leave never holds for an end.");

        public Task<ICreditHold> HoldForCreditAsync(IReadOnlyCollection<string> traineeUserIds, CancellationToken cancellationToken)
            => throw new NotSupportedException("A leave never holds for credit.");

        private sealed class Hold(ApplicationDbContext db, List<string> events) : ICreditHold
        {
            public Task CommitAsync(CancellationToken cancellationToken)
            {
                events.Add($"commit (saved: {!db.ChangeTracker.HasChanges()})");
                return Task.CompletedTask;
            }

            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        }
    }

    [Theory]
    [InlineData(1899, 12, 31, false)]
    [InlineData(1900, 1, 1, true)]
    [InlineData(2199, 12, 31, true)]
    [InlineData(2200, 1, 1, false)]
    public void TheValidator_KeepsTheDatesInRange(int year, int month, int day, bool valid)
    {
        var date = new DateOnly(year, month, day);
        var validator = new RecordTraineeLeaveCommandValidator();

        // A one-day leave on the date, so the two-year bound (T139 review) plays no part; each end judged on its own.
        validator.Validate(new RecordTraineeLeaveCommand(1, date, date, TraineeLeaveKind.Maternity, TestPrincipals.Administrator()))
            .Errors.Select(error => error.PropertyName).Should().BeEquivalentTo(valid ? [] : new[] { "FromDate", "ToDate" });
    }

    [Theory]
    [InlineData(730, true)]
    [InlineData(731, false)]
    public void TheValidator_BoundsALeaveAtTwoYears(int days, bool valid)
    {
        var from = new DateOnly(2027, 1, 1);
        var result = new RecordTraineeLeaveCommandValidator().Validate(
            new RecordTraineeLeaveCommand(1, from, from.AddDays(days - 1), TraineeLeaveKind.LongSick, TestPrincipals.Administrator()));

        result.IsValid.Should().Be(valid);
        if (!valid)
        {
            result.Errors.Should().ContainSingle().Which.ErrorMessage.Should().Be("A leave can be at most 730 days (two years). Check the dates.");
            result.Errors.Single().PropertyName.Should().Be(nameof(RecordTraineeLeaveCommand.ToDate));
        }
    }

    [Fact]
    public void TheValidator_RefusesAKindNotDefined_InThePagesWords()
    {
        var errors = new RecordTraineeLeaveCommandValidator()
            .Validate(new RecordTraineeLeaveCommand(1, new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 2), (TraineeLeaveKind)7, TestPrincipals.Administrator()))
            .Errors;

        errors.Select(error => error.ErrorMessage).Should().Equal("Choose the kind of leave.");
    }

    private Task<UpdateTraineeProfileResult> SaveStartAsync(DateOnly start)
    {
        var users = new Mock<IUserAdministrationService>();
        users.Setup(service => service.GetByIdAsync("mahlangu", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserIdentityDetails("mahlangu", "m@kgk", "Nomsa", "Mahlangu", Kgk, [1], [1], [WombatRoles.Trainee]));
        return new UpdateTraineeProfileCommandHandler(_db, users.Object, new CreditApplier(_db), new TraineeCreditLock(_db)).Handle(
            new UpdateTraineeProfileCommand(_profileId, 1, start, TestPrincipals.InstitutionalAdmin(Kgk)),
            CancellationToken.None);
    }

    [Fact]
    public async Task AChangedStart_MovesTheCompletion_WithTheLeaveKept()
    {
        await RecordAsync(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.LongSick);
        _db.ChangeTracker.Clear();

        var saved = await SaveStartAsync(new DateOnly(2026, 2, 1));

        saved.Profile.ExpectedCompletionDate.Should().Be(new DateOnly(2030, 1, 31).AddDays(31));
        (await StoredAsync()).ExpectedCompletionDate.Should().Be(new DateOnly(2030, 3, 3));
    }

    [Fact]
    public async Task AStartAfterRecordedLeave_IsRefused_AndNothingIsSaved()
    {
        await RecordAsync(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), TraineeLeaveKind.LongSick);
        _db.ChangeTracker.Clear();

        var act = () => SaveStartAsync(new DateOnly(2026, 4, 1));

        (await act.Should().ThrowAsync<TraineeProfileRefusedException>())
            .WithMessage("Leave cannot start before the programme start date (2026-04-01).");
        var stored = await StoredAsync();
        stored.ProgrammeStartDate.Should().Be(Start);
        stored.ExpectedCompletionDate.Should().Be(new DateOnly(2030, 1, 14).AddDays(31));
    }

    [Fact]
    public async Task TheProfilesRead_CarriesTheLeave_AndItsDays()
    {
        await RecordAsync(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.LongSick);
        var users = new Mock<IUserAdministrationService>();
        users.Setup(service => service.GetByIdAsync("mahlangu", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserIdentityDetails("mahlangu", "m@kgk", "Nomsa", "Mahlangu", Kgk, [1], [1], [WombatRoles.Trainee]));

        var dto = await new GetTraineeProfileByIdQueryHandler(_db, users.Object)
            .Handle(new GetTraineeProfileByIdQuery(_profileId, TestPrincipals.InstitutionalAdmin(Kgk)), CancellationToken.None);
        var listed = await new ListTraineesForSpecialityQueryHandler(_db, users.Object)
            .Handle(new ListTraineesForSpecialityQuery(null, TestPrincipals.InstitutionalAdmin(Kgk)), CancellationToken.None);

        dto!.ExpectedCompletionDate.Should().Be(new DateOnly(2030, 2, 14));
        dto.Leave.Should().ContainSingle().Which.Kind.Should().Be(TraineeLeaveKind.LongSick);
        dto.LeaveDays.Should().Be(31);
        listed.Single().LeaveDays.Should().Be(31);
        listed.Single().Leave.Should().BeEmpty("the list carries the days alone");
    }
}
