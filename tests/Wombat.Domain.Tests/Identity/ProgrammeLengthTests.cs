using Wombat.Domain.Identity;

namespace Wombat.Domain.Tests.Identity;

/// <summary>
/// T139: a programme is 48 months of training, pushed out by every day of recorded leave (the College's answer, EPA-PROGRAMME
/// § 3F, the follow-up's question 3). The expected completion is the last day of training.
/// </summary>
public sealed class ProgrammeLengthTests
{
    // ── The date arithmetic ─────────────────────────────────────────────────────

    [Theory]
    [InlineData("2023-01-15", "2027-01-14")]   // the runbook's Molefe: J−3y to J+1y−1d
    [InlineData("2026-01-01", "2029-12-31")]   // a first-of-year start ends on New Year's Eve
    [InlineData("2026-01-31", "2030-01-30")]   // a month-end start keeps its day
    [InlineData("2026-02-28", "2030-02-27")]   // the last day of a February with no 29th
    [InlineData("2028-02-29", "2032-02-28")]   // a leap day lands on the leap day four years on, less one
    [InlineData("2096-02-29", "2100-02-27")]   // 2100 is no leap year: the start's date four years on is 28 February
    [InlineData("2026-08-31", "2030-08-30")]
    [InlineData("2026-12-31", "2030-12-30")]
    public void TheTrainingEnd_IsTheDayBeforeTheStartsDate48MonthsOn(string start, string end)
    {
        Assert.Equal(DateOnly.Parse(end), ProgrammeLength.TrainingEnd(DateOnly.Parse(start)));
        Assert.Equal(DateOnly.Parse(end), ProgrammeLength.ExpectedCompletion(DateOnly.Parse(start), []));
        Assert.Equal(DateOnly.Parse(end), TraineeProfile.ExpectedFor(DateOnly.Parse(start)));
    }

    [Fact]
    public void LeaveDays_CountBothEnds()
    {
        Assert.Equal(1, ProgrammeLength.LeaveDays(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 1)));
        Assert.Equal(31, ProgrammeLength.LeaveDays(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31)));
        Assert.Equal(366, ProgrammeLength.LeaveDays(new DateOnly(2028, 1, 1), new DateOnly(2028, 12, 31)));
    }

    [Fact]
    public void LeaveSpanningMonthEnds_AddsEveryDay()
    {
        // 20 January to 10 April 2027: 12 + 28 + 31 + 10 = 81 days, across three month ends and a short February.
        var completion = ProgrammeLength.ExpectedCompletion(
            new DateOnly(2026, 1, 15),
            [(new DateOnly(2027, 1, 20), new DateOnly(2027, 4, 10))]);

        Assert.Equal(new DateOnly(2030, 1, 14).AddDays(81), completion);
        Assert.Equal(new DateOnly(2030, 4, 5), completion);
    }

    [Fact]
    public void LeaveAcrossALeapFebruary_CountsTheTwentyNinth()
    {
        var completion = ProgrammeLength.ExpectedCompletion(
            new DateOnly(2026, 1, 15),
            [(new DateOnly(2028, 2, 1), new DateOnly(2028, 3, 1))]);

        Assert.Equal(new DateOnly(2030, 1, 14).AddDays(30), completion);
    }

    [Fact]
    public void SeveralLeaves_AddTheirDaysTogether_InAnyOrder()
    {
        (DateOnly, DateOnly)[] leave =
        [
            (new DateOnly(2028, 6, 1), new DateOnly(2028, 6, 30)),    // 30 days
            (new DateOnly(2027, 3, 1), new DateOnly(2027, 8, 31)),    // 184 days
            (new DateOnly(2029, 12, 31), new DateOnly(2029, 12, 31))  // 1 day
        ];

        Assert.Equal(new DateOnly(2030, 1, 14).AddDays(215), ProgrammeLength.ExpectedCompletion(new DateOnly(2026, 1, 15), leave));
    }

    [Fact]
    public void AMonthEndStart_WithLeave_IsTheTrainingEndPlusTheDays()
    {
        var completion = ProgrammeLength.ExpectedCompletion(
            new DateOnly(2026, 1, 31),
            [(new DateOnly(2026, 2, 28), new DateOnly(2026, 3, 31))]);

        Assert.Equal(new DateOnly(2030, 1, 30).AddDays(32), completion);
        Assert.Equal(new DateOnly(2030, 3, 3), completion);
    }

    // ── What leave may stand with the programme ────────────────────────────────

    private static readonly DateOnly Start = new(2026, 1, 15);

    [Fact]
    public void Refusal_IsNull_ForLeaveInsideTheProgramme_ApartFromOtherLeave()
    {
        Assert.Null(ProgrammeLength.Refusal(Start,
        [
            (new DateOnly(2026, 1, 15), new DateOnly(2026, 1, 31), TraineeLeaveKind.LongSick),
            (new DateOnly(2026, 2, 1), new DateOnly(2026, 6, 30), TraineeLeaveKind.Maternity),
            (new DateOnly(2030, 1, 14), new DateOnly(2030, 3, 1), TraineeLeaveKind.LongSick)
        ]));
    }

    [Fact]
    public void Refusal_LeaveEndingBeforeItStarts()
    {
        Assert.Equal(
            "Leave cannot end before it starts (2027-03-01).",
            ProgrammeLength.Refusal(Start, [(new DateOnly(2027, 3, 1), new DateOnly(2027, 2, 28), TraineeLeaveKind.Maternity)]));
    }

    [Fact]
    public void Refusal_ALeaveLongerThanTwoYears()
    {
        var from = new DateOnly(2027, 1, 1);

        Assert.Null(ProgrammeLength.Refusal(Start, [(from, from.AddDays(729), TraineeLeaveKind.LongSick)]));
        Assert.Equal(
            "A leave can be at most 730 days (two years). Check the dates.",
            ProgrammeLength.Refusal(Start, [(from, from.AddDays(730), TraineeLeaveKind.LongSick)]));
    }

    [Fact]
    public void Refusal_LeaveStartingBeforeTheProgramme()
    {
        Assert.Equal(
            "Leave cannot start before the programme start date (2026-01-15).",
            ProgrammeLength.Refusal(Start, [(new DateOnly(2026, 1, 14), new DateOnly(2026, 2, 1), TraineeLeaveKind.Maternity)]));
    }

    [Fact]
    public void Refusal_LeaveSharingADay_NamesTheLeaveItOverlaps()
    {
        Assert.Equal(
            "Leave from 2027-06-30 to 2027-07-31 overlaps the maternity leave from 2027-03-01 to 2027-06-30.",
            ProgrammeLength.Refusal(Start,
            [
                (new DateOnly(2027, 6, 30), new DateOnly(2027, 7, 31), TraineeLeaveKind.LongSick),
                (new DateOnly(2027, 3, 1), new DateOnly(2027, 6, 30), TraineeLeaveKind.Maternity)
            ]));
    }

    [Fact]
    public void Refusal_LeaveInsideAnotherLeave_Overlaps()
    {
        Assert.NotNull(ProgrammeLength.Refusal(Start,
        [
            (new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31), TraineeLeaveKind.Maternity),
            (new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 2), TraineeLeaveKind.LongSick)
        ]));
    }

    [Fact]
    public void Refusal_LeaveAfterTheTrainingEnds_EvenALongOne_CannotMakeRoomForItself()
    {
        Assert.Equal(
            "Leave from 2030-01-15 starts after training ends on 2030-01-14, so it interrupts nothing.",
            ProgrammeLength.Refusal(Start, [(new DateOnly(2030, 1, 15), new DateOnly(2031, 1, 1), TraineeLeaveKind.LongSick)]));
    }

    [Fact]
    public void Refusal_EarlierLeave_PushesOutTheEnd_ALaterLeaveMayStartIn()
    {
        // 31 days in March 2027 push the end from 2030-01-14 to 2030-02-14, so leave from 2030-02-01 interrupts training.
        (DateOnly, DateOnly, TraineeLeaveKind) march = (new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), TraineeLeaveKind.LongSick);
        (DateOnly, DateOnly, TraineeLeaveKind) late = (new DateOnly(2030, 2, 1), new DateOnly(2030, 2, 10), TraineeLeaveKind.Maternity);

        Assert.Null(ProgrammeLength.Refusal(Start, [march, late]));
        Assert.NotNull(ProgrammeLength.Refusal(Start, [late]));
    }
}
