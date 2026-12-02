using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Activities.Commands.ReassignActivity;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Identity;
using Wombat.Tests.Shared;

namespace Wombat.Infrastructure.Tests.Activities;

/// <summary>
/// T359 and T412 (CUSTOMIZATION.md § Reassigning a waiting request), driven through the real <see cref="ActivityService" />
/// on the CPSA Mini-CEX seed: staff hand a requested Mini-CEX to another assessor, the new person passes the nominee gate
/// or the reassignment is refused in its words, the history records it, the three people are mailed after the save, and
/// the author may name someone else only while the person named can no longer be named.
/// </summary>
public sealed partial class ActivityMoveNoticeTests
{
    private static ClaimsPrincipal Staff()
        => new(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, Coordinator),
                new Claim(ClaimTypes.Role, WombatRoles.Coordinator),
                new Claim(WombatClaimTypes.InstitutionId, InstitutionId.ToString(System.Globalization.CultureInfo.InvariantCulture))
            ],
            "test"));

    private static async Task<ReassignActivityResult> ReassignAsync(
        Fixture fixture, int id, ReassignAs @as, ClaimsPrincipal principal, string to, string? note = null, DateTime? expectedUpdatedOn = null)
    {
        var stored = await fixture.StoredAsync(id);
        await using var db = fixture.Db();
        return await fixture.Service(db).ReassignAsync(new ReassignActivityInput(
            id, @as, to, note, stored.CurrentState, expectedUpdatedOn ?? stored.UpdatedOn, principal));
    }

    [Fact]
    public async Task Staff_ReassignARequestedMiniCex_TheHistoryRecordsIt_AndTheThreePeopleAreMailed()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.RequestedAsync();

        var result = await ReassignAsync(fixture, id, ReassignAs.Staff, Staff(), OtherAssessor, "David Naidoo is on leave.");

        result.Should().Be(new ReassignActivityResult(ReassignOutcome.Reassigned, null, "David Naidoo", "Fatima Khumalo"));

        await using (var db = fixture.Db())
        {
            var stored = await db.Activities.AsNoTracking().Include(activity => activity.Transitions).SingleAsync(activity => activity.Id == id);
            stored.CurrentState.Should().Be("requested");
            stored.DataJson.Should().Contain($"\"assessor_user_id\":\"{OtherAssessor}\"");
            var row = stored.Transitions.OrderBy(transition => transition.Id).Last();
            row.TransitionKey.Should().Be(Workflow.ReassignTransitionKey);
            (row.FromState, row.ToState).Should().Be(("requested", "requested"));
            row.ActorUserId.Should().Be(Coordinator);
            row.Note.Should().Be("David Naidoo is on leave.");
            row.OccurredOn.Should().Be(Now.UtcDateTime, "the wait restarts from the reassignment");
            row.CreditedItemCount.Should().BeNull();
        }

        fixture.Sent.Select(mail => mail.Message.To).Should().Equal(
            $"{OtherAssessor}@mail.test", $"{Assessor}@mail.test", $"{Trainee}@mail.test");
        fixture.Sent.Should().OnlyContain(mail => mail.StoredState == null || mail.StoredState == "requested");

        var toNew = fixture.Sent[0].Message;
        toNew.Subject.Should().Be("Pieter Smit asks you: Mini-CEX (Paediatrics) · PAED-001");
        toNew.TextBody.Should().Contain(
            "Pieter Smit reassigned a Mini-CEX (Paediatrics) to you on 2026-11-12 at 05:05 SAST. It is Requested, in your Activity inbox.")
            .And.Contain("Your moves on it: Complete or Decline.");

        var toFormer = fixture.Sent[1].Message;
        toFormer.Subject.Should().Be("Mini-CEX (Paediatrics) · PAED-001 is no longer with you");
        toFormer.TextBody.Should().Contain(
            "Pieter Smit reassigned Anele Dlamini's Mini-CEX (Paediatrics) to someone else on 2026-11-12 at 05:05 SAST.");
        toFormer.TextBody.Should().NotContain("/activities/", "the request is no longer theirs to open");

        var toSubject = fixture.Sent[2].Message;
        toSubject.Subject.Should().Be("Your Mini-CEX (Paediatrics) · PAED-001 is now with Fatima Khumalo");
        toSubject.TextBody.Should().Contain("https://wombat.test/activities/" + id);

        fixture.Sent.Should().OnlyContain(mail => !mail.Message.TextBody.Contains("on leave", StringComparison.Ordinal),
            "the note is free text, and no mail carries it");
        foreach (var mail in fixture.Sent)
        {
            MailAssert.Shell(mail.Message);
        }
    }

    [Fact]
    public async Task AReassignmentToSomeoneTheNomineeGateRefuses_IsRefusedInItsWords_AndChangesNothing()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.RequestedAsync();
        var before = await fixture.StoredAsync(id);

        var result = await ReassignAsync(fixture, id, ReassignAs.Staff, Staff(), NotAnAssessor);

        result.Outcome.Should().Be(ReassignOutcome.Refused);
        result.Refusal.Should().Be("Assessor: Sipho Ndlovu cannot be named as an assessor. Choose someone else.");
        var after = await fixture.StoredAsync(id);
        after.DataJson.Should().Be(before.DataJson);
        after.UpdatedOn.Should().Be(before.UpdatedOn);
        fixture.Sent.Should().BeEmpty();
    }

    [Fact]
    public async Task AReassignmentToThePersonAlreadyNamed_IsRefused()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.RequestedAsync();

        var result = await ReassignAsync(fixture, id, ReassignAs.Staff, Staff(), Assessor);

        result.Outcome.Should().Be(ReassignOutcome.Refused);
        result.Refusal.Should().Be("David Naidoo is already named on this request. Choose someone else.");
    }

    [Fact]
    public async Task AReassignmentReadBeforeASave_IsMovedMeanwhile()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.RequestedAsync();
        var stored = await fixture.StoredAsync(id);

        var result = await ReassignAsync(
            fixture, id, ReassignAs.Staff, Staff(), OtherAssessor, expectedUpdatedOn: stored.UpdatedOn.AddMinutes(-1));

        result.Should().Be(ReassignActivityResult.MovedMeanwhile);
        (await fixture.StoredAsync(id)).DataJson.Should().Contain(Assessor + "\"");
    }

    [Fact]
    public async Task TheAssessorThemself_AndADraft_CannotBeReassigned()
    {
        var fixture = await Fixture.CreateAsync();
        var requested = await fixture.RequestedAsync();
        var draft = await fixture.DraftAsync(CpsaMiniCex, CpsaRequest());

        (await ReassignAsync(fixture, requested, ReassignAs.Staff, Principal(Assessor, WombatRoles.Assessor), OtherAssessor))
            .Should().Be(ReassignActivityResult.NotFound, "the assessor declines; they never hand it on");
        (await ReassignAsync(fixture, draft, ReassignAs.Staff, Staff(), OtherAssessor))
            .Should().Be(ReassignActivityResult.NotFound, "a draft is its author's, not waiting on anyone");
    }

    [Fact]
    public async Task TheStaffPicker_OffersWhoMayBeNamed_LessThePersonNamed()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.RequestedAsync();

        await using var db = fixture.Db();
        var options = await fixture.Service(db).GetReassignOptionsAsync(id, ReassignAs.Staff, Staff());

        options.Should().NotBeNull();
        options!.FieldLabel.Should().Be("Assessor");
        options.CurrentName.Should().Be("David Naidoo");
        options.CurrentCanBeNamed.Should().BeTrue();
        options.State.Should().Be("requested");
        options.Options.Select(option => option.Value).Should().Contain(OtherAssessor)
            .And.NotContain([Assessor, NotAnAssessor, Trainee]);
    }

    // ---- T412: the author, while the person named can no longer be named ----

    [Fact]
    public async Task TheAuthor_MayNotReassign_WhileTheAssessorCanStillBeNamed()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.RequestedAsync();

        await using (var db = fixture.Db())
        {
            (await fixture.Service(db).GetReassignOptionsAsync(id, ReassignAs.Author, Principal(Trainee))).Should().BeNull();
        }

        var result = await ReassignAsync(fixture, id, ReassignAs.Author, Principal(Trainee), OtherAssessor);
        result.Outcome.Should().Be(ReassignOutcome.Refused);
        result.Refusal.Should().Be(ActivityService.AuthorMayNotReassign);
        fixture.Sent.Should().BeEmpty();
    }

    [Fact]
    public async Task TheAuthor_NamesAnotherAssessor_OnceTheirsIsDeactivated()
    {
        var fixture = await Fixture.CreateAsync(deactivated: Assessor);
        var id = await fixture.RequestedAsync();
        await using (var db = fixture.Db())
        {
            var assessor = await db.Set<WombatIdentityUser>().SingleAsync(user => user.Id == Assessor);
            assessor.LockoutEnd = UserDeactivation.IndefiniteLockoutEnd;
            await db.SaveChangesAsync();
        }

        await using (var db = fixture.Db())
        {
            var options = await fixture.Service(db).GetReassignOptionsAsync(id, ReassignAs.Author, Principal(Trainee));
            options.Should().NotBeNull();
            options!.CurrentCanBeNamed.Should().BeFalse();
            options.Options.Select(option => option.Value).Should().Contain(OtherAssessor);
        }

        var result = await ReassignAsync(fixture, id, ReassignAs.Author, Principal(Trainee), OtherAssessor);

        result.Outcome.Should().Be(ReassignOutcome.Reassigned);
        var stored = await fixture.StoredAsync(id);
        stored.DataJson.Should().Contain($"\"assessor_user_id\":\"{OtherAssessor}\"");
        fixture.Sent.Select(mail => mail.Message.To).Should().Equal(
            [$"{OtherAssessor}@mail.test"],
            "the deactivated assessor is skipped by the notice, and the author made the change");
        fixture.Sent[0].Message.TextBody.Should().Contain("Anele Dlamini reassigned a Mini-CEX (Paediatrics) to you");
    }
}
