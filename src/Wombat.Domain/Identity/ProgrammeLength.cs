using System.Globalization;

namespace Wombat.Domain.Identity;

/// <summary>
/// How long a programme runs, and so when a registrar is expected to complete it (T139): <b>48 months of training</b> from
/// the programme start, pushed out by every day of recorded leave. The College's answer (EPA-PROGRAMME § 3F, the follow-up's
/// question 3, 2026-12-04): "fixed 4 years. However when they go on maternity leave or long sick leave this time gets
/// added. For them to have a full 4 years training in months."
/// </summary>
/// <remarks>
/// <para>
/// The expected completion is the <b>last day</b> of training: the day before the start's date 48 months on, so a start on
/// 15 January 2023 completes on 14 January 2027, the date the runbook has always typed. Each day of leave adds a day, so a
/// registrar trains exactly as many days as one who took none. Days, not months: a month of leave in February and one in
/// March are both added in full, and neither needs a rule for where a part-month falls.
/// </para>
/// <para>
/// Until T139 the default was the start plus the curriculum's longest item window, <c>CurriculumItem.WindowMonths</c>,
/// which made a four-year registrar's completion one year away. That column is gone.
/// </para>
/// </remarks>
public static class ProgrammeLength
{
    /// <summary>The months of training a programme holds, leave aside: four years.</summary>
    public const int TrainingMonths = 48;

    /// <summary>
    /// The longest one leave may be: 730 days, two years (T139 review, Proposed). A sanity bound against a mistyped year,
    /// not a College rule: a leave of 2072 days moves a completion by more than the programme itself.
    /// </summary>
    public const int MaxLeaveDays = 730;

    /// <summary>The refusal of a leave longer than <see cref="MaxLeaveDays" />, in the words the command's validator gives.</summary>
    public static readonly string TooLong = $"A leave can be at most {MaxLeaveDays} days (two years). Check the dates.";

    /// <summary>The days from <paramref name="from" /> to <paramref name="to" />, both included.</summary>
    public static int LeaveDays(DateOnly from, DateOnly to) => to.DayNumber - from.DayNumber + 1;

    /// <summary>The last day of 48 months of training from <paramref name="programmeStart" />, before any leave.</summary>
    public static DateOnly TrainingEnd(DateOnly programmeStart) => programmeStart.AddMonths(TrainingMonths).AddDays(-1);

    /// <summary>
    /// The expected completion: <see cref="TrainingEnd" /> pushed out by every day of <paramref name="leave" />.
    /// </summary>
    public static DateOnly ExpectedCompletion(DateOnly programmeStart, IEnumerable<(DateOnly From, DateOnly To)> leave)
    {
        ArgumentNullException.ThrowIfNull(leave);
        return TrainingEnd(programmeStart).AddDays(leave.Sum(interval => LeaveDays(interval.From, interval.To)));
    }

    /// <summary>
    /// Why <paramref name="leave" /> cannot stand together with <paramref name="programmeStart" />, or null when it can. Each
    /// leave must start on or after the programme start and no later than the expected completion the leave before it
    /// leaves (training still owed when it starts), must not end before it starts, and must not share a day with another.
    /// </summary>
    /// <remarks>
    /// Walked in date order, so a leave cannot make room for itself: one that starts after the training it interrupts was
    /// already over is refused, however long it is. The one rule for recording leave, removing it (a later leave may have
    /// been inside the programme only because of the one removed) and changing the programme start.
    /// </remarks>
    public static string? Refusal(DateOnly programmeStart, IEnumerable<(DateOnly From, DateOnly To, TraineeLeaveKind Kind)> leave)
    {
        ArgumentNullException.ThrowIfNull(leave);

        var ordered = leave.OrderBy(interval => interval.From).ThenBy(interval => interval.To).ToList();
        var end = TrainingEnd(programmeStart);
        (DateOnly From, DateOnly To, TraineeLeaveKind Kind)? previous = null;

        foreach (var interval in ordered)
        {
            if (interval.To < interval.From)
            {
                return $"Leave cannot end before it starts ({Iso(interval.From)}).";
            }

            if (LeaveDays(interval.From, interval.To) > MaxLeaveDays)
            {
                return TooLong;
            }

            if (interval.From < programmeStart)
            {
                return $"Leave cannot start before the programme start date ({Iso(programmeStart)}).";
            }

            if (previous is { } before && interval.From <= before.To)
            {
                return $"Leave from {Iso(interval.From)} to {Iso(interval.To)} overlaps the {KindWords(before.Kind)} from " +
                       $"{Iso(before.From)} to {Iso(before.To)}.";
            }

            if (interval.From > end)
            {
                return $"Leave from {Iso(interval.From)} starts after training ends on {Iso(end)}, so it interrupts nothing.";
            }

            end = end.AddDays(LeaveDays(interval.From, interval.To));
            previous = interval;
        }

        return null;
    }

    /// <summary>The kind in the pages' words, lower case: "maternity leave", "long sick leave".</summary>
    public static string KindWords(TraineeLeaveKind kind) => kind switch
    {
        TraineeLeaveKind.Maternity => "maternity leave",
        TraineeLeaveKind.LongSick => "long sick leave",
        _ => "leave"
    };

    private static string Iso(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
