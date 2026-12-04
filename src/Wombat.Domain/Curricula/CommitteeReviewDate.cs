namespace Wombat.Domain.Curricula;

/// <summary>
/// The day an institution's clinical competency committee holds its semester-1 review, every year; its semester-2 review
/// falls six months later (T438; the College's answer to the follow-up's question 1, 2026-12-04: "Each university will set
/// their own review date for the CCC but it would always be 6 monthly").
/// </summary>
/// <remarks>
/// <para>
/// <b>It moves the sitting, never the semester</b> (T438, Proposed: the operator's reading). The semesters stay the fixed
/// calendar halves of <see cref="AcademicPeriod" /> (D13, D40: January to June, July to December, which the College
/// confirmed for semester 2), so credit, targets and every bucket are the same for every registrar in the country. What
/// an institution sets is when its committee sits for each semester, and that is what the College's six full months of
/// training are counted to (T430, T432: a registrar is first assessed at the "next review date").
/// </para>
/// <para>
/// <b>April to September</b> (T438, Proposed): a semester-1 review is held within three months either side of semester 1's
/// end, so its semester-2 review falls within three months either side of semester 2's (October to March). A review in
/// January would sit for a semester two weeks old. The range also keeps 29 February out of the stored month and day.
/// </para>
/// <para>
/// <b>None set</b> (<c>Institution.ReviewDate</c> null) is the calendar before T438 exactly: each semester's review is read
/// as falling when the semester ends, so a window's six months are judged by the end of its last day and it is missed the
/// day after (<see cref="ReviewOn" /> returns null and the caller keeps its own rule).
/// </para>
/// </remarks>
public readonly record struct CommitteeReviewDate
{
    /// <summary>The earliest month a semester-1 review may be held in: April.</summary>
    public const int FirstMonth = 4;

    /// <summary>The latest month a semester-1 review may be held in: September.</summary>
    public const int LastMonth = 9;

    /// <summary>How many months after the semester-1 review the semester-2 review falls: the College's "6 monthly".</summary>
    public const int MonthsBetweenReviews = 6;

    public CommitteeReviewDate(int month, int day)
    {
        if (!IsValid(month, day))
        {
            throw new ArgumentOutOfRangeException(
                nameof(month), $"{month}/{day}", "A semester-1 review falls on a day from April to September.");
        }

        Month = month;
        Day = day;
    }

    /// <summary>The semester-1 review's month, <see cref="FirstMonth" /> to <see cref="LastMonth" />.</summary>
    public int Month { get; }

    /// <summary>The semester-1 review's day of <see cref="Month" />.</summary>
    public int Day { get; }

    /// <summary>Whether <paramref name="month" /> and <paramref name="day" /> name a day a semester-1 review may fall on.</summary>
    public static bool IsValid(int month, int day)
        => month is >= FirstMonth and <= LastMonth && day >= 1 && day <= DateTime.DaysInMonth(2001, month);

    /// <summary>The stored pair as a review date, or null when none is set (both null) or the pair is not one.</summary>
    public static CommitteeReviewDate? From(int? month, int? day)
        => month is { } m && day is { } d && IsValid(m, d) ? new CommitteeReviewDate(m, d) : null;

    /// <summary>The semester-1 review in <paramref name="year" />.</summary>
    public DateOnly SemesterOneOn(int year) => new(year, Month, Day);

    /// <summary>
    /// The semester-2 review of academic year <paramref name="year" />: six months after its semester-1 review, on the same
    /// day, or the month's last day where that day does not occur (31 August's falls on the last day of February). It may
    /// fall in the next calendar year. Total: the last representable year's that would fall past it is the last day.
    /// </summary>
    public DateOnly SemesterTwoOn(int year)
        => year == DateOnly.MaxValue.Year && Month + MonthsBetweenReviews > 12
            ? DateOnly.MaxValue
            : SemesterOneOn(year).AddMonths(MonthsBetweenReviews);

    /// <summary>The review that sits for <paramref name="period" />.</summary>
    public DateOnly For(AcademicPeriod period) => period.Semester == 1 ? SemesterOneOn(period.Year) : SemesterTwoOn(period.Year);

    /// <summary>
    /// The review that sits for a window's last semester, the sitting that decides the window, when the institution has set
    /// one; null when it has not, and the caller keeps the semester's own end (T438).
    /// </summary>
    public static DateOnly? ReviewOn(CommitteeReviewDate? reviewDate, AcademicPeriod lastSemester)
        => reviewDate?.For(lastSemester);

    /// <summary>"15 May" (the year's own month name, invariant).</summary>
    public string SemesterOneLabel => SemesterOneOn(2001).ToString("d MMMM", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>"15 November", or "28 February" for a 31 August review (in a common year).</summary>
    public string SemesterTwoLabel => SemesterTwoOn(2001).ToString("d MMMM", System.Globalization.CultureInfo.InvariantCulture);
}
