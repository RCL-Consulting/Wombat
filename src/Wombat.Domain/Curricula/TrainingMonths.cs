namespace Wombat.Domain.Curricula;

/// <summary>
/// How many full calendar months of training a registrar has completed, counted from their programme start: the one
/// definition of the College's "six full months" before a registrar is first assessed at a committee sitting (T430; the
/// College's answer to § 3F question 4, 2026-12-03).
/// </summary>
/// <remarks>
/// <para>
/// <b>A month of training</b> runs from a day of the month to the day before the same day of the next month: a start on 15
/// January completes its first month at the end of 14 February, and six full months at the end of 14 July. A sitting held
/// on 15 July or later finds them complete; one held on 14 July does not, since that day's training is not yet done.
/// </para>
/// <para>
/// <b>The month's end</b>: where the start's day does not occur in the sixth month, the six months end on that month's last
/// day. A start on 31 August ends them on 28 February (29 in a leap year), as does a start on 29 or 30 August or on 1
/// September; a start on 31 January ends them on 30 July, since July has a 31st. So a later start never completes earlier.
/// <c>DateOnly.AddMonths</c> alone would clamp 31 August to 28 February and end the months a day sooner, on 27 February.
/// </para>
/// </remarks>
public static class TrainingMonths
{
    /// <summary>The full months of training the College requires before a registrar is first assessed at a sitting.</summary>
    public const int BeforeFirstAssessment = 6;

    /// <summary>The last day of the <paramref name="months" />th full month of training from <paramref name="start" />.</summary>
    public static DateOnly LastDayOf(DateOnly start, int months)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(months);

        var sameDay = start.AddMonths(months);

        // The start's day does not occur in that month, so AddMonths clamped it to the month's last day: the months end there.
        return sameDay.Day == start.Day ? sameDay.AddDays(-1) : sameDay;
    }

    /// <summary>The last day of the six full months before a registrar is first assessed (<see cref="BeforeFirstAssessment" />).</summary>
    public static DateOnly SixFullMonthsEndOn(DateOnly programmeStart)
        => LastDayOf(programmeStart, BeforeFirstAssessment);

    /// <summary>
    /// Whether a registrar who started on <paramref name="programmeStart" /> has completed six full months of training by a
    /// sitting held on <paramref name="sittingOn" />: the sitting falls after the months' last day.
    /// </summary>
    public static bool SixFullMonthsBy(DateOnly programmeStart, DateOnly sittingOn)
        => sittingOn > SixFullMonthsEndOn(programmeStart);

    /// <summary>
    /// Whether a registrar who started on <paramref name="programmeStart" /> has completed six full months of training by the
    /// end of <paramref name="lastDay" />: the day is the months' last day or later. A period ending on 30 June finds a
    /// start on 1 January complete, so a sitting for it held from 1 July plans its EPAs (T430), and a start on 15 January
    /// not (T432).
    /// </summary>
    public static bool SixFullMonthsByEndOf(DateOnly programmeStart, DateOnly lastDay)
        => lastDay >= SixFullMonthsEndOn(programmeStart);
}
