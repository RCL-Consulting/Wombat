using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Features.Trainees;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Curricula;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Application.Tests.Features.Trainees;

/// <summary>
/// T080 / F-5-4 — marking a trainee complete records the completion date, deactivates the profile,
/// removes the Trainee role (no Alumnus role exists) and emails the graduate; scope-guarded.
/// </summary>
public sealed class CompleteTraineeProfileCommandHandlerTests
{
    private const int InstitutionA = 1;
    private const int InstitutionB = 2;

    /// <summary>Noon UTC on 10 January 2030: 10 January in South Africa too.</summary>
    private static readonly DateTimeOffset Now = new(2030, 1, 10, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Handle_RecordsCompletion_RemovesRole_AndEmails()
    {
        await using var db = SeededDb();
        var users = new Mock<IUserAdministrationService>();
        users.Setup(s => s.GetByIdAsync("trainee-1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserIdentityDetails("trainee-1", "molefe@kgk", "Lerato", "Molefe", InstitutionA, [], [], [WombatRoles.Trainee]));
        var email = new Mock<IEmailSender>();

        var handler = Handler(db, users, email);

        await handler.Handle(
            new CompleteTraineeProfileCommand(1, new DateOnly(2029, 12, 15), TestPrincipals.Administrator()),
            CancellationToken.None);

        var profile = await db.Set<TraineeProfile>().SingleAsync(p => p.Id == 1);
        profile.CompletedOn.Should().Be(new DateOnly(2029, 12, 15));
        profile.IsActive.Should().BeFalse();
        users.Verify(s => s.RemoveRoleAsync("trainee-1", WombatRoles.Trainee, It.IsAny<CancellationToken>()), Times.Once);
        email.Verify(s => s.SendAsync(It.Is<EmailMessage>(m => m.To == "molefe@kgk" && m.Tags != null && m.Tags.Contains("graduation")), It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// T403 (Q13): the graduation mail goes through <c>AccountNotices</c>: after the end is saved, in R3-S01's words, with
    /// its link to My progress on the base URL.
    /// </summary>
    [Fact]
    public async Task TheGraduationMail_IsSentAfterTheSave_InTheBoardsWords()
    {
        await using var db = SeededDb();
        var users = Graduate(deactivated: false);
        var email = new Mock<IEmailSender>();
        EmailMessage? sent = null;
        var savedWhenSent = false;
        email.Setup(s => s.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()))
            .Callback<EmailMessage, CancellationToken>((message, _) =>
            {
                sent = message;
                savedWhenSent = db.Set<TraineeProfile>().AsNoTracking().Single(p => p.Id == 1).CompletedOn is not null;
            })
            .Returns(Task.CompletedTask);

        await Handler(db, users, email).Handle(
            new CompleteTraineeProfileCommand(1, new DateOnly(2029, 12, 15), TestPrincipals.Administrator()), CancellationToken.None);

        savedWhenSent.Should().BeTrue("the mail goes once the end is saved (T201)");
        sent!.Subject.Should().Be("Congratulations on completing FCPaed(SA) Part 1");
        sent.TextBody.Should().StartWith("Your programme is complete\n\nDear Lerato Molefe,\n\n")
            .And.Contain("as of 2029-12-15.")
            .And.Contain("Open My progress:\nhttps://wombat.test/portfolio/progress\n");
        Wombat.Tests.Shared.MailAssert.Shell(sent);
    }

    /// <summary>T403 (Q13): a deactivated graduate is skipped, and the completion stands.</summary>
    [Fact]
    public async Task ADeactivatedGraduate_IsNotMailed_AndTheCompletionStands()
    {
        await using var db = SeededDb();
        var users = Graduate(deactivated: true);
        var email = new Mock<IEmailSender>();

        await Handler(db, users, email).Handle(
            new CompleteTraineeProfileCommand(1, new DateOnly(2029, 12, 15), TestPrincipals.Administrator()), CancellationToken.None);

        email.Verify(s => s.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()), Times.Never);
        (await db.Set<TraineeProfile>().AsNoTracking().SingleAsync(p => p.Id == 1)).CompletedOn.Should().Be(new DateOnly(2029, 12, 15));
    }

    /// <summary>T403 (Q13): a send that throws is logged and never surfaces as a failed completion.</summary>
    [Fact]
    public async Task ASendThatThrows_DoesNotFailTheCompletion()
    {
        await using var db = SeededDb();
        var users = Graduate(deactivated: false);
        var email = new Mock<IEmailSender>();
        email.Setup(s => s.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("The mail queue is closed."));

        var result = await Handler(db, users, email).Handle(
            new CompleteTraineeProfileCommand(1, new DateOnly(2029, 12, 15), TestPrincipals.Administrator()), CancellationToken.None);

        result.Should().NotBeNull();
        (await db.Set<TraineeProfile>().AsNoTracking().SingleAsync(p => p.Id == 1)).IsActive.Should().BeFalse();
        users.Verify(s => s.RemoveRoleAsync("trainee-1", WombatRoles.Trainee, It.IsAny<CancellationToken>()), Times.Once);
    }

    private static Mock<IUserAdministrationService> Graduate(bool deactivated)
    {
        var users = new Mock<IUserAdministrationService>();
        users.Setup(s => s.GetByIdAsync("trainee-1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserIdentityDetails(
                "trainee-1", "molefe@kgk", "Lerato", "Molefe", InstitutionA, [], [], [WombatRoles.Trainee], IsDeactivated: deactivated));
        return users;
    }

    [Fact]
    public async Task Handle_RejectsOutOfInstitution_AndDoesNotMutate()
    {
        await using var db = SeededDb();
        var users = new Mock<IUserAdministrationService>();
        var email = new Mock<IEmailSender>();
        var handler = Handler(db, users, email);

        var act = () => handler.Handle(
            new CompleteTraineeProfileCommand(1, new DateOnly(2029, 12, 15), TestPrincipals.InstitutionalAdmin(InstitutionB)),
            CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        (await db.Set<TraineeProfile>().SingleAsync(p => p.Id == 1)).IsActive.Should().BeTrue();
        users.Verify(s => s.RemoveRoleAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        email.Verify(s => s.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RefusesADayAfterToday_AndLeavesNothingToCommit_NorRemovesTheRole_NorEmails()
    {
        // T209 review: the profile ends now, and D49 reads the day. A graduation day still to come would be an end that has
        // not happened. Refused before anything changes; the audit pipeline's save after the throw commits nothing.
        await using var db = SeededDb();
        var users = new Mock<IUserAdministrationService>();
        var email = new Mock<IEmailSender>();

        var act = () => Handler(db, users, email).Handle(
            new CompleteTraineeProfileCommand(1, new DateOnly(2030, 1, 11), TestPrincipals.Administrator()),
            CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("The last day cannot be after today (2030-01-10).");
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        var profile = await db.Set<TraineeProfile>().SingleAsync(p => p.Id == 1);
        profile.IsActive.Should().BeTrue();
        profile.CompletedOn.Should().BeNull();
        users.Verify(s => s.RemoveRoleAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        email.Verify(s => s.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RefusesATraineeWhoAdministersTheirInstitution_TheirOwnProfileIncluded_BeforeAnythingIsRead()
    {
        // T290: until now a registrar who also held InstitutionalAdmin could mark their own programme complete, which took
        // their own Trainee role away and with it every trainee-first refusal.
        await using var db = SeededDb();
        var users = new Mock<IUserAdministrationService>();
        var email = new Mock<IEmailSender>();
        var self = TestPrincipals.InRoles([WombatRoles.Trainee, WombatRoles.InstitutionalAdmin], "trainee-1", InstitutionA);

        var complete = () => Handler(db, users, email).Handle(
            new CompleteTraineeProfileCommand(1, new DateOnly(2029, 12, 15), self), CancellationToken.None);
        var withdraw = () => new DeactivateTraineeProfileCommandHandler(db, users.Object, new CreditApplier(db), new TraineeCreditLock(db), new FixedClock(Now))
            .Handle(new DeactivateTraineeProfileCommand(1, new DateOnly(2029, 12, 15), self), CancellationToken.None);
        var read = () => new GetTraineeProfileByIdQueryHandler(db, users.Object)
            .Handle(new GetTraineeProfileByIdQuery(1, self), CancellationToken.None);
        var list = () => new ListTraineesForSpecialityQueryHandler(db, users.Object)
            .Handle(new ListTraineesForSpecialityQuery(null, self), CancellationToken.None);

        foreach (var act in new Func<Task>[] { complete, withdraw, read, list })
        {
            (await act.Should().ThrowAsync<UnauthorizedAccessException>()).Which.Message
                .Should().Be(TraineeAdministrationRules.TraineeAdministersNoTrainee);
        }

        db.ChangeTracker.Clear();
        (await db.Set<TraineeProfile>().SingleAsync(p => p.Id == 1)).IsActive.Should().BeTrue();
        users.VerifyNoOtherCalls();
        email.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task AWithdrawal_TakesTheTraineeRoleAway_AsACompletionDoes()
    {
        // T290, the operator's decision: a withdrawn registrar files nothing more, since nothing after their last day could
        // credit (T281), and reads their own record through the trainee_record claim (T252).
        await using var db = SeededDb();
        var users = new Mock<IUserAdministrationService>();

        await new DeactivateTraineeProfileCommandHandler(db, users.Object, new CreditApplier(db), new TraineeCreditLock(db), new FixedClock(Now))
            .Handle(new DeactivateTraineeProfileCommand(1, new DateOnly(2029, 12, 15), TestPrincipals.Administrator()), CancellationToken.None);

        (await db.Set<TraineeProfile>().SingleAsync(p => p.Id == 1)).IsActive.Should().BeFalse();
        users.Verify(s => s.RemoveRoleAsync("trainee-1", WombatRoles.Trainee, It.IsAny<CancellationToken>()), Times.Once);
    }

    private static CompleteTraineeProfileCommandHandler Handler(
        ApplicationDbContext db, Mock<IUserAdministrationService> users, Mock<IEmailSender> email)
        => new(db, users.Object, Notices(users.Object, email.Object), new CreditApplier(db), new TraineeCreditLock(db), new FixedClock(Now));

    /// <summary>The graduation mail's sender (T403, Q13): <c>AccountNotices</c> over the test's mail sender.</summary>
    internal static AccountNotices Notices(IUserAdministrationService users, IEmailSender email)
        => new(users, email, Options.Create(new WombatOptions { BaseUrl = "https://wombat.test" }), NullLogger<AccountNotices>.Instance);

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private static ApplicationDbContext SeededDb()
    {
        var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

        db.Set<Institution>().Add(new Institution { Id = InstitutionA, Name = "KGK", ShortCode = "KGK", IsActive = true, CreatedOn = DateTime.UtcNow });
        db.Set<Speciality>().Add(new Speciality { Id = 1, CollegeId = InstitutionA, Name = "Paediatrics", IsActive = true });
        db.Set<SubSpeciality>().Add(new SubSpeciality { Id = 1, SpecialityId = 1, Name = "General Paediatrics", IsActive = true });
        db.Set<Curriculum>().Add(new Curriculum { Id = 1, SubSpecialityId = 1, Name = "FCPaed(SA) Part 1", Version = "2026.1" });
        db.Set<TraineeProfile>().Add(new TraineeProfile
        {
            Id = 1,
            UserId = "trainee-1",
            InstitutionId = InstitutionA,
            CurriculumId = 1,
            ProgrammeStartDate = new DateOnly(2023, 1, 15),
            ExpectedCompletionDate = new DateOnly(2029, 12, 31),
            IsActive = true
        });
        db.SaveChanges();
        return db;
    }
}
