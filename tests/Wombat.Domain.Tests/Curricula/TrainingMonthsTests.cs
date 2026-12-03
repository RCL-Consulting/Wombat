using Wombat.Domain.Curricula;

namespace Wombat.Domain.Tests.Curricula;

/// <summary>The College's six full months before a registrar is first assessed (T430), at the month edges.</summary>
public sealed class TrainingMonthsTests
{
    [Theory]
    // The scenario's January intake: 15 January to 14 July.
    [InlineData("2026-01-15", "2026-07-14")]
    [InlineData("2026-01-01", "2026-06-30")]
    // The College's example: an April start is complete by the end of September, so a December sitting is its first.
    [InlineData("2026-04-01", "2026-09-30")]
    // 31 January: July has a 31st, so the months end the day before it.
    [InlineData("2026-01-31", "2026-07-30")]
    // The sixth month has no such day: the months end on its last day, and no later start ends sooner.
    [InlineData("2026-08-28", "2027-02-27")]
    [InlineData("2026-08-29", "2027-02-28")]
    [InlineData("2026-08-30", "2027-02-28")]
    [InlineData("2026-08-31", "2027-02-28")]
    [InlineData("2026-09-01", "2027-02-28")]
    // A leap year's February.
    [InlineData("2027-08-29", "2028-02-28")]
    [InlineData("2027-08-30", "2028-02-29")]
    [InlineData("2027-08-31", "2028-02-29")]
    // 31 December into June, which has 30 days, and a year's turn.
    [InlineData("2025-12-31", "2026-06-30")]
    [InlineData("2026-07-01", "2026-12-31")]
    public void SixFullMonthsEndOn_IsTheLastDayOfTheSixthCalendarMonth(string start, string end)
        => Assert.Equal(DateOnly.Parse(end), TrainingMonths.SixFullMonthsEndOn(DateOnly.Parse(start)));

    [Theory]
    [InlineData("2026-07-13", false)]
    // The months' last day: that day's training is not yet done.
    [InlineData("2026-07-14", false)]
    [InlineData("2026-07-15", true)]
    [InlineData("2026-12-01", true)]
    [InlineData("2026-01-15", false)]
    public void SixFullMonthsBy_NeedsTheSittingAfterTheMonthsEnd(string sittingOn, bool complete)
        => Assert.Equal(complete, TrainingMonths.SixFullMonthsBy(new DateOnly(2026, 1, 15), DateOnly.Parse(sittingOn)));

    [Theory]
    // T432: semester 1 ends on 30 June. A 1 January start completes the months that day; a 15 January start does not.
    [InlineData("2026-01-01", "2026-06-30", true)]
    [InlineData("2026-01-02", "2026-06-30", false)]
    [InlineData("2026-01-15", "2026-06-30", false)]
    [InlineData("2026-01-15", "2026-07-14", true)]
    [InlineData("2026-01-15", "2026-12-31", true)]
    public void SixFullMonthsByEndOf_CountsThatDaysTraining(string start, string lastDay, bool complete)
        => Assert.Equal(complete, TrainingMonths.SixFullMonthsByEndOf(DateOnly.Parse(start), DateOnly.Parse(lastDay)));

    [Fact]
    public void SixFullMonthsEndOn_NeverEndsEarlierForALaterStart()
    {
        var start = new DateOnly(2024, 1, 1);
        var previous = TrainingMonths.SixFullMonthsEndOn(start);
        for (var day = start.AddDays(1); day < new DateOnly(2029, 1, 1); day = day.AddDays(1))
        {
            var end = TrainingMonths.SixFullMonthsEndOn(day);
            Assert.True(end >= previous, $"{day:yyyy-MM-dd} ends on {end:yyyy-MM-dd}, before {previous:yyyy-MM-dd}.");
            Assert.True(end >= day.AddMonths(6).AddDays(-1), $"{day:yyyy-MM-dd} ends short of six months.");
            previous = end;
        }
    }

    [Fact]
    public void LastDayOf_OneMonth_IsTheDayBeforeTheSameDayNextMonth()
    {
        Assert.Equal(new DateOnly(2026, 2, 14), TrainingMonths.LastDayOf(new DateOnly(2026, 1, 15), 1));
        Assert.Equal(new DateOnly(2026, 2, 28), TrainingMonths.LastDayOf(new DateOnly(2026, 1, 31), 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => TrainingMonths.LastDayOf(new DateOnly(2026, 1, 15), 0));
    }
}
