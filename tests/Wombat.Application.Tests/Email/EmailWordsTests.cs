using FluentAssertions;
using Wombat.Application.Common.Email;
using Wombat.Domain.Curricula;

namespace Wombat.Application.Tests.Email;

/// <summary>
/// T403 (Q5, K19): the words every mail prints a day, a time, a count or a name with. A day is ISO and South African, a
/// time "HH:mm SAST", and the two never disagree about which day an instant falls on.
/// </summary>
public sealed class EmailWordsTests
{
    [Fact]
    public void Day_IsIso() => EmailWords.Day(new DateOnly(2026, 11, 2)).Should().Be("2026-11-02");

    [Fact]
    public void Time_IsTheSouthAfricanClock() =>
        EmailWords.Time(new DateTime(2026, 11, 12, 3, 5, 0, DateTimeKind.Utc)).Should().Be("05:05 SAST");

    [Fact]
    public void DayAtTime_At0305Utc_Is0505SameDay() =>
        EmailWords.DayAtTime(new DateTime(2026, 11, 12, 3, 5, 0, DateTimeKind.Utc)).Should().Be("2026-11-12 at 05:05 SAST");

    [Fact]
    public void DayAtTime_At2230Utc_IsTheNextSouthAfricanDay()
    {
        var instant = new DateTime(2026, 11, 12, 22, 30, 0, DateTimeKind.Utc);

        EmailWords.DayAtTime(instant).Should().Be("2026-11-13 at 00:30 SAST");
        EmailWords.Day(ProgrammeCalendar.DateOf(instant)).Should().Be("2026-11-13", "the day is ProgrammeCalendar's");
    }

    [Fact]
    public void DayAtTime_ReadsAnUnspecifiedKindAsUtc() =>
        EmailWords.DayAtTime(new DateTime(2026, 11, 12, 22, 30, 0, DateTimeKind.Unspecified)).Should().Be("2026-11-13 at 00:30 SAST");

    [Theory]
    [InlineData(1, "1 STAR")]
    [InlineData(2, "2 STARs")]
    [InlineData(13, "13 STARs")]
    public void Count_TakesTheSingularAtOne(int n, string expected) => EmailWords.Count(n, "STAR", "STARs").Should().Be(expected);

    [Theory]
    [InlineData(1, "1 day")]
    [InlineData(2, "2 days")]
    [InlineData(8, "8 days")]
    public void Days_NeverSays1Days(int n, string expected) => EmailWords.Days(n).Should().Be(expected);

    [Fact]
    public void OrList_AtOneTwoAndThree()
    {
        EmailWords.OrList(["Complete"]).Should().Be("Complete");
        EmailWords.OrList(["Complete", "Decline"]).Should().Be("Complete or Decline");
        EmailWords.OrList(["Accept", "Decline", "Cancel"]).Should().Be("Accept, Decline or Cancel");
        EmailWords.OrList([]).Should().BeEmpty();
    }

    [Fact]
    public void Epa_IsTheCodeADashAndTheTitle()
    {
        EmailWords.Epa("PAED-001", "Providing paediatric emergency care to children")
            .Should().Be("PAED-001 — Providing paediatric emergency care to children");
        EmailWords.Epa("PAED-001", " ").Should().Be("PAED-001");
    }

    [Fact]
    public void Name_IsFirstAndLast_Trimmed()
    {
        EmailWords.Name(" Lerato ", "Molefe ").Should().Be("Lerato Molefe");
        EmailWords.Name("Lerato", null).Should().Be("Lerato");
        EmailWords.Name(null, null).Should().BeEmpty();
    }
}
