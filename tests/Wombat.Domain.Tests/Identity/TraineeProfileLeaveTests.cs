using System.Reflection;
using Wombat.Domain.Identity;

namespace Wombat.Domain.Tests.Identity;

/// <summary>
/// T139: leave is recorded on the profile, and every change to it, or to the programme start, writes the expected completion
/// by the rule (<see cref="ProgrammeLength" />). Refusals change nothing.
/// </summary>
public sealed class TraineeProfileLeaveTests
{
    private static readonly DateOnly Start = new(2026, 1, 15);

    private static TraineeProfile Running() => new()
    {
        Id = 1,
        UserId = "trainee-1",
        CurriculumId = 1,
        ProgrammeStartDate = Start,
        ExpectedCompletionDate = TraineeProfile.ExpectedFor(Start),
        IsActive = true
    };

    /// <summary>The id the database would give: the domain finds leave to remove by it.</summary>
    private static void GiveId(TraineeLeave leave, int id)
        => typeof(TraineeLeave).GetProperty(nameof(TraineeLeave.Id))!.SetValue(leave, id, BindingFlags.Instance | BindingFlags.NonPublic, null, null, null);

    [Fact]
    public void RecordLeave_PushesOutTheCompletion_ByItsDays()
    {
        var profile = Running();

        var leave = profile.RecordLeave(new DateOnly(2027, 3, 1), new DateOnly(2027, 6, 30), TraineeLeaveKind.Maternity);

        Assert.Equal(122, leave.Days);
        Assert.Equal(new DateOnly(2030, 1, 14).AddDays(122), profile.ExpectedCompletionDate);
        Assert.Single(profile.Leave);
    }

    [Fact]
    public void SeveralLeaves_EachPushOutTheCompletion()
    {
        var profile = Running();

        profile.RecordLeave(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.LongSick);
        profile.RecordLeave(new DateOnly(2028, 1, 31), new DateOnly(2028, 2, 29), TraineeLeaveKind.Maternity);

        Assert.Equal(new DateOnly(2030, 1, 14).AddDays(31 + 30), profile.ExpectedCompletionDate);
    }

    [Fact]
    public void RecordLeave_ThatOverlaps_IsRefused_AndChangesNothing()
    {
        var profile = Running();
        profile.RecordLeave(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.LongSick);
        var before = profile.ExpectedCompletionDate;

        var refusal = Assert.Throws<TraineeProfileRefusedException>(
            () => profile.RecordLeave(new DateOnly(2027, 3, 31), new DateOnly(2027, 4, 30), TraineeLeaveKind.Maternity));

        Assert.Equal("Leave from 2027-03-31 to 2027-04-30 overlaps the long sick leave from 2027-03-01 to 2027-03-31.", refusal.Message);
        Assert.Single(profile.Leave);
        Assert.Equal(before, profile.ExpectedCompletionDate);
    }

    [Fact]
    public void RecordLeave_OutsideTheProgramme_OrBackwards_IsRefused()
    {
        var profile = Running();

        Assert.Throws<TraineeProfileRefusedException>(
            () => profile.RecordLeave(new DateOnly(2026, 1, 14), new DateOnly(2026, 1, 20), TraineeLeaveKind.Maternity));
        Assert.Throws<TraineeProfileRefusedException>(
            () => profile.RecordLeave(new DateOnly(2030, 1, 15), new DateOnly(2030, 2, 1), TraineeLeaveKind.Maternity));
        Assert.Throws<TraineeProfileRefusedException>(
            () => profile.RecordLeave(new DateOnly(2027, 2, 1), new DateOnly(2027, 1, 31), TraineeLeaveKind.Maternity));
        Assert.Empty(profile.Leave);
        Assert.Equal(new DateOnly(2030, 1, 14), profile.ExpectedCompletionDate);
    }

    [Fact]
    public void RecordLeave_OfAKindNotDefined_IsRefused()
    {
        var refusal = Assert.Throws<TraineeProfileRefusedException>(
            () => Running().RecordLeave(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), (TraineeLeaveKind)9));

        Assert.Equal("Choose the kind of leave.", refusal.Message);
    }

    [Fact]
    public void LeaveOnAnEndedProgramme_IsRefused()
    {
        var profile = Running();
        var leave = profile.RecordLeave(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.LongSick);
        GiveId(leave, 7);
        profile.Deactivate(new DateOnly(2027, 6, 1), new DateOnly(2027, 6, 1));

        Assert.Throws<TraineeProfileRefusedException>(
            () => profile.RecordLeave(new DateOnly(2027, 4, 1), new DateOnly(2027, 4, 30), TraineeLeaveKind.LongSick));
        Assert.Throws<TraineeProfileRefusedException>(() => profile.RemoveLeave(7));
        Assert.Single(profile.Leave);
    }

    [Fact]
    public void RemoveLeave_BringsTheCompletionBack()
    {
        var profile = Running();
        var leave = profile.RecordLeave(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.LongSick);
        GiveId(leave, 7);

        profile.RemoveLeave(7);

        Assert.Empty(profile.Leave);
        Assert.Equal(new DateOnly(2030, 1, 14), profile.ExpectedCompletionDate);
    }

    [Fact]
    public void RemoveLeave_ThatALaterLeaveNeeds_IsRefused()
    {
        // March 2027's 31 days push the end to 2030-02-14; leave from 2030-02-01 started inside training only because of it.
        var profile = Running();
        var march = profile.RecordLeave(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.LongSick);
        var late = profile.RecordLeave(new DateOnly(2030, 2, 1), new DateOnly(2030, 2, 10), TraineeLeaveKind.Maternity);
        GiveId(march, 7);
        GiveId(late, 8);

        var refusal = Assert.Throws<TraineeProfileRefusedException>(() => profile.RemoveLeave(7));

        Assert.Equal("Leave from 2030-02-01 starts after training ends on 2030-01-14, so it interrupts nothing.", refusal.Message);
        Assert.Equal(2, profile.Leave.Count);
        profile.RemoveLeave(8);
        profile.RemoveLeave(7);
        Assert.Equal(new DateOnly(2030, 1, 14), profile.ExpectedCompletionDate);
    }

    [Fact]
    public void RemoveLeave_ThatIsNotThisProfiles_IsRefused()
    {
        Assert.Throws<TraineeProfileRefusedException>(() => Running().RemoveLeave(99));
    }

    [Fact]
    public void ChangeProgrammeStart_MovesTheCompletion_WithTheLeaveKept()
    {
        var profile = Running();
        profile.RecordLeave(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.LongSick);

        profile.ChangeProgrammeStart(new DateOnly(2026, 2, 1));

        Assert.Equal(new DateOnly(2026, 2, 1), profile.ProgrammeStartDate);
        Assert.Equal(new DateOnly(2030, 1, 31).AddDays(31), profile.ExpectedCompletionDate);
    }

    [Fact]
    public void ChangeProgrammeStart_AfterRecordedLeave_IsRefused_AndChangesNothing()
    {
        var profile = Running();
        profile.RecordLeave(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), TraineeLeaveKind.LongSick);
        var before = profile.ExpectedCompletionDate;

        var refusal = Assert.Throws<TraineeProfileRefusedException>(() => profile.ChangeProgrammeStart(new DateOnly(2026, 4, 1)));

        Assert.Equal("Leave cannot start before the programme start date (2026-04-01).", refusal.Message);
        Assert.Equal(Start, profile.ProgrammeStartDate);
        Assert.Equal(before, profile.ExpectedCompletionDate);
    }
}
