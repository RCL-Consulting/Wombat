using FluentAssertions;
using Wombat.Application.Common.Email;
using Wombat.Web.Components.Shared;

namespace Wombat.Web.Tests.Email;

/// <summary>
/// T403 (flow 19, Q5): a mail's "2026-11-12 at 05:05 SAST" (<see cref="EmailWords.DayAtTime" />) and the pages'
/// "2026-11-12 05:05 SAST" (<see cref="SastTime.Minute(DateTime)" />) name the same day and clock for every instant,
/// across South African midnight and the year's end. Application cannot see Web's <c>SastTime</c>, so this holds them.
/// </summary>
public sealed class EmailTimeAgreesTests
{
    public static TheoryData<DateTime> Instants() =>
    [
        new DateTime(2026, 11, 12, 3, 5, 0, DateTimeKind.Utc),
        new DateTime(2026, 11, 12, 21, 59, 0, DateTimeKind.Utc),
        new DateTime(2026, 11, 12, 22, 0, 0, DateTimeKind.Utc),
        new DateTime(2026, 11, 12, 22, 30, 0, DateTimeKind.Utc),
        new DateTime(2026, 11, 12, 23, 59, 59, DateTimeKind.Utc),
        new DateTime(2026, 11, 13, 0, 0, 0, DateTimeKind.Utc),
        new DateTime(2026, 12, 31, 22, 0, 0, DateTimeKind.Utc),
        new DateTime(2026, 12, 31, 21, 59, 0, DateTimeKind.Utc),
        new DateTime(2027, 2, 28, 23, 0, 0, DateTimeKind.Utc),
        new DateTime(2028, 2, 28, 22, 15, 0, DateTimeKind.Utc),
        new DateTime(2026, 6, 21, 9, 0, 0, DateTimeKind.Utc),
        new DateTime(2026, 11, 12, 8, 0, 0, DateTimeKind.Unspecified),
    ];

    [Theory]
    [MemberData(nameof(Instants))]
    public void TheMailAndThePages_PrintTheSameDayAndClock(DateTime instant)
    {
        var page = SastTime.Minute(instant);
        var at = page.IndexOf(' ', StringComparison.Ordinal);

        EmailWords.DayAtTime(instant).Should().Be($"{page[..at]} at {page[(at + 1)..]}", "the mail says the page's day and clock");
        EmailWords.Time(instant).Should().Be(SastTime.Clock(instant) + " SAST");
    }
}
