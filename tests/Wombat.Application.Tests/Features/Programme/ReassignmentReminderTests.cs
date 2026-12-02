using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Wombat.Application.Features.Activities.Commands.ReassignActivity;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.Programme.Commands.SendActivityReminder;
using Wombat.Application.Tests.Scheduling;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Identity;
using static Wombat.Application.Tests.Features.Programme.ProgrammeWaitingFixture;

namespace Wombat.Application.Tests.Features.Programme;

/// <summary>
/// T359 (CUSTOMIZATION.md § Reassigning a waiting request): reminders follow the holder, so after a reassignment the new
/// assessor's row carries no reminder the former one got and may be reminded the same South African day; and only staff
/// whose role's scope reaches a request may reassign it, the reach of Waiting for assessors.
/// </summary>
public sealed class ReassignmentReminderTests
{
    [Fact]
    public async Task AfterAReassignment_TheRowForgetsTheFormerAssessorsReminder_AndTheNewOneMayBeRemindedToday()
    {
        await using var db = Seeded();
        var request = AddRequest(db, 1, Mahlangu, Zulu, Now.AddDays(-8));
        await db.SaveChangesAsync();
        var mail = new RecordingEmailSender();

        (await SendAsync(db, mail, Coordinator(), WombatRoles.Coordinator, request)).Outcome.Should().Be(ReminderOutcome.Sent);

        // Reassigned an hour later, as ActivityService.ReassignAsync records it.
        request.RecordReassignment(Smit, $$"""{ "assessor_user_id": "{{Khumalo}}" }""", null, Now.AddHours(1));
        await db.SaveChangesAsync();

        var row = (await WaitingAsync(db, Coordinator(), WombatRoles.Coordinator, now: Now.AddHours(2)))!.Items.Single();
        row.Holder!.UserId.Should().Be(Khumalo);
        row.LastReminder.Should().BeNull("Thandi Zulu's reminder was not about Fatima Khumalo's turn");
        row.RemindedToday.Should().BeFalse();
        row.WaitedDays.Should().Be(0, "the wait restarts from the reassignment");

        var second = await SendAsync(db, mail, Coordinator(), WombatRoles.Coordinator, request, now: Now.AddHours(2));
        second.Outcome.Should().Be(ReminderOutcome.Sent);
        second.AssessorName.Should().Be("Fatima Khumalo");
        (await db.ActivityReminders.AsNoTracking().Select(reminder => reminder.AssessorUserId).ToListAsync())
            .Should().BeEquivalentTo([Zulu, Khumalo]);

        var third = await SendAsync(db, mail, SpecialityAdmin(), WombatRoles.SpecialityAdmin, request, now: Now.AddHours(3));
        third.Outcome.Should().Be(ReminderOutcome.RemindedToday, "the same-day block still holds for the holder");
    }

    [Fact]
    public async Task OnlyStaffWhoseScopeReachesTheRequest_MayReassignIt()
    {
        await using var db = Seeded();
        AddRequest(db, 1, Mahlangu, Zulu, Now.AddDays(-8));
        AddRequest(db, 2, Mahlangu, Zulu, Now.AddDays(-8), institutionId: OtherHospital);
        await db.SaveChangesAsync();
        var service = new Mock<IActivityService>(MockBehavior.Strict);
        service.Setup(activities => activities.ReassignAsync(It.IsAny<ReassignActivityInput>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ReassignActivityResult(ReassignOutcome.Reassigned, null, "Thandi Zulu", "Fatima Khumalo"));
        var handler = new ReassignActivityCommandHandler(db, service.Object);

        Task<ReassignActivityResult> AsAsync(ClaimsPrincipal principal, string? role, int id)
            => handler.Handle(new ReassignActivityCommand(principal, role, id, Khumalo, null, "requested", Now), CancellationToken.None);

        (await AsAsync(CommitteeMember(), WombatRoles.CommitteeMember, 1)).Should().Be(ReassignActivityResult.NotFound,
            "a committee member sends no reminder and reassigns nothing");
        (await AsAsync(Coordinator(), WombatRoles.Coordinator, 2)).Should().Be(ReassignActivityResult.NotFound,
            "another hospital's request is out of reach");
        (await AsAsync(Coordinator(), WombatRoles.SpecialityAdmin, 1)).Should().Be(ReassignActivityResult.NotFound,
            "a role not held reaches nothing");
        service.VerifyNoOtherCalls();

        (await AsAsync(Coordinator(), WombatRoles.Coordinator, 1)).Outcome.Should().Be(ReassignOutcome.Reassigned);
        service.Verify(activities => activities.ReassignAsync(
            It.Is<ReassignActivityInput>(input => input.As == ReassignAs.Staff && input.ActivityId == 1 && input.NewNomineeUserId == Khumalo),
            It.IsAny<CancellationToken>()), Times.Once);

        // The author's own path (no role) is the service's to judge.
        await AsAsync(TestPrincipals.InRole(WombatRoles.Trainee, Mahlangu, Kgk), null, 1);
        service.Verify(activities => activities.ReassignAsync(
            It.Is<ReassignActivityInput>(input => input.As == ReassignAs.Author), It.IsAny<CancellationToken>()), Times.Once);
    }
}
