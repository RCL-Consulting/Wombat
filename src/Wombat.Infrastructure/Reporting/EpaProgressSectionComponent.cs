using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Wombat.Application.Common.Email;
using Wombat.Application.Features.Curricula.Quota;
using Wombat.Application.Features.Epas;
using Wombat.Domain.Curricula;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// "Progress per EPA" (T169): for each EPA of the trainee's curriculum, the target and the count in every period the
/// export covers, and the rated observations the entrustment trajectory draws for it. The figures are the progress
/// page's, and so are its distinctions: a closed period is met or short, a period still running is a count so far with
/// what is still to do by when, and a period the trainee was not held to says why: the programme started or ended
/// part-way through it (D14, D49), or it is outside the programme.
/// </summary>
/// <remarks>
/// <para>
/// One row per EPA, with the figures as labelled lines in the right-hand cell. [T166]'s entrustment standing and
/// [T168]'s MSF coverage are each one more line in <see cref="ComposeDetails" />.
/// </para>
/// <para>
/// T405 (flow 20, lane B; R3-P03 to P06, D02, D03, U03): read and printed against <see cref="PortfolioEpaProgress.AsOf" />,
/// the export's last day, never the day the file was made (Q21, cdS2); the paragraph is the section's lead; days in the
/// lines are ISO as My progress prints them, long dates only in the paragraph; each row is kept whole with its code
/// (P05); the table ends with one key per scale for the levels it prints (Q23).
/// </para>
/// </remarks>
internal static class EpaProgressSectionComponent
{
    public const int Number = 3;
    public const string Name = "progress";
    public const string Heading = "Progress per EPA";
    public const string ContentsTitle = "Progress per EPA";

    /// <summary>The contents line's count. § 0's stub: the EPAs listed and the day they are read on (lane B completes it).</summary>
    public static string ContentsCount(PortfolioEpaProgress progress, PortfolioFrameData frame)
    {
        if (!frame.HasProgramme)
        {
            return "The trainee has no training programme, so no targets apply.";
        }

        var count = progress.Rows.Count;
        var epas = count == 1 ? "1 EPA" : $"{count.ToString(System.Globalization.CultureInfo.InvariantCulture)} EPAs";
        return $"{epas}, as on {Wombat.Application.Common.Email.EmailWords.Day(progress.AsOf)}";
    }

    public static void Compose(IContainer container, PortfolioEpaProgress progress, PortfolioFrameData frame)
    {
        ArgumentNullException.ThrowIfNull(progress);
        _ = frame;
        container.SectionHeading(Name, $"{Number} · {Heading}", Introduction(progress), content => content.Column(column =>
        {
            if (progress.Rows.Count == 0)
            {
                return;
            }

            column.Item().SemanticTable().Table(table =>
            {
                Columns(table);

                table.Header(header =>
                {
                    header.Cell().TableHeaderCell().Text("EPA");
                    header.Cell().TableHeaderCell().Text("Targets and evidence");
                });

                foreach (var row in progress.Rows)
                {
                    // The row kept whole, its code and title with its targets (Spec-2 § 6; T405 sweep).
                    table.KeptRow(2, Columns, cells =>
                    {
                        cells.Cell().TableCell().Column(epa =>
                        {
                            epa.Item().Text(RowHeading(row)).Style(PdfType.Label);
                            epa.Item().Text(row.EpaTitle).Style(PdfType.SmallMuted);
                        });

                        cells.Cell().TableCell().Element(cell => ComposeDetails(cell, row, progress));
                    });
                }
            });

            foreach (var (scale, labels) in progress.Keys())
            {
                column.Item().LevelKey(scale, labels);
            }
        }));
    }

    /// <summary>The EPA column's width (R3-P04's colgroup, a print-only column as dsN3's).</summary>
    private const float EpaColumn = 128;

    private static void Columns(TableDescriptor table)
        => table.ColumnsDefinition(columns =>
        {
            columns.ConstantColumn(EpaColumn);
            columns.RelativeColumn();      // Targets and evidence
        });

    /// <summary>
    /// The row's EPA code, and "(no longer in use)" after it for an item whose EPA is paused now: one an ended programme's
    /// record still holds, since it was in force on the last day (T312, T255), as the progress page heads it.
    /// </summary>
    internal static string RowHeading(PortfolioEpaProgressRow row)
        => row.Item is { EpaInForce: false } ? $"{row.EpaCode} {EpaOptionLabel.NoLongerInUse}" : row.EpaCode;

    /// <summary>What the section reads, for which programme and on which day, before any figure.</summary>
    internal static string Introduction(PortfolioEpaProgress progress)
    {
        const string ratings = "Rated observations are those the trainee’s entrustment trajectory draws within this " +
                               "export’s dates: finished, and rated by a named assessor.";

        if (progress.Targets is null)
        {
            return $"The trainee has no training programme, so no targets apply. {ratings}";
        }

        var day = QuotaText.LongDate(progress.AsOf);
        var stage = progress.Targets.TraineeStage is { } year ? $" (training year {year})" : string.Empty;
        // D49: the end waives the period it falls in unless it falls in that period's last month. Said once, here, beside
        // the day, so a reader of a period line that says "the programme ended part-way through" knows the rule behind it.
        // The section is read as on the last day (PortfolioEpaProgress.ReadOn), so a period that began after it is not
        // listed at all, even with encounters credited in it; the second sentence says so rather than leaving a reader
        // to wonder where they went (T209 review).
        const string endRule = "A period the programme ended in before that period’s last month has no target. " +
                               "No period that began after the programme ended is listed: it is outside the programme.";
        var programme = progress.Programme switch
        {
            { State: PortfolioProgrammeState.Completed, EndedOn: { } completedOn } =>
                $"The trainee completed the programme on {QuotaText.LongDate(completedOn)}. Targets as on {day}{stage}. " +
                endRule,
            { State: PortfolioProgrammeState.Inactive, EndedOn: { } deactivatedOn } =>
                $"The trainee’s programme was ended without being completed, on {QuotaText.LongDate(deactivatedOn)}. " +
                $"Targets as on {day}{stage}. {endRule}",
            { State: PortfolioProgrammeState.Inactive } =>
                $"The trainee’s programme is inactive: it was ended without being completed, on a day Wombat does not " +
                $"record. Targets as on {day}{stage}, so periods after it ended are listed too.",
            _ => $"Targets as on the trainee’s progress page on {day}{stage}."
        };
        var reach = progress.FromDate is { } from
            ? $"back to the one containing {QuotaText.LongDate(from)}"
            : "back to the start of the programme";

        // The counts are the progress page's: every encounter credited in a whole period, whoever may read it. The
        // activity list below is cut on this export's dates and on the reader's scope, so the two can differ, and the
        // sentence says so rather than leaving a reader to find the gap. The counts are as they stand today, so a period
        // that has not ended is a count so far, not a result.
        return $"{programme} Each period’s count is every encounter credited in that whole semester or academic year, " +
               $"newest period first, {reach}, so it can include encounters this export does not list. A period that " +
               $"has not ended by {day} shows its count so far. {ratings}";
    }

    private static void ComposeDetails(IContainer container, PortfolioEpaProgressRow row, PortfolioEpaProgress progress)
    {
        container.Column(lines =>
        {
            foreach (var (label, text) in DetailLines(row, progress))
            {
                lines.Item().Text(span =>
                {
                    span.DefaultTextStyle(PdfType.Small);
                    span.Span($"{label}:").SemiBold();
                    span.Span($" {text}");
                });
            }
        });
    }

    /// <summary>
    /// A row's labelled lines, in print order: the target, one line per period (or a line saying the export's dates
    /// cover none), and the rated observations. A row with no target says why instead of the first two.
    /// </summary>
    internal static IReadOnlyList<(string Label, string Text)> DetailLines(
        PortfolioEpaProgressRow row, PortfolioEpaProgress progress)
    {
        var lines = new List<(string Label, string Text)>();

        if (row.Item is { } item)
        {
            lines.Add(("Target", TargetLine(item, progress.Targets?.TraineeStage)));
            if (row.Periods.Count == 0)
            {
                lines.Add(("Periods", "none within this export’s dates"));
            }

            lines.AddRange(row.Periods.Select(period =>
                (period.Name, PeriodLine(period, progress.Today, progress.Programme.IsActive))));
        }
        else
        {
            lines.Add(("Target", NoTargetLine(row.NoTarget)));
        }

        lines.Add(("Rated observations", RatingsLine(row.Ratings)));
        return lines;
    }

    /// <summary>"3 per semester (6 a year), minimum 3a in training year 2": the progress page's target line.</summary>
    internal static string TargetLine(TraineeCurriculumProgressDto item, int? trainingYear)
    {
        var perYear = item.IsPerSemester ? $" ({item.Target * 2} a year)" : string.Empty;
        var when = trainingYear is { } year ? $" in training year {year}" : string.Empty;
        return $"{QuotaText.TargetPhrase(item.QuotaPeriod, item.Target)}{perYear}, minimum {item.EffectiveMinimumLevelLabel}{when}";
    }

    /// <summary>Why a row with rated evidence has no target.</summary>
    internal static string NoTargetLine(PortfolioNoTargetReason? reason) => reason switch
    {
        PortfolioNoTargetReason.NoProgramme => "none: the trainee has no training programme",
        PortfolioNoTargetReason.EpaDeactivated => "none: this EPA has been deactivated, so it is no longer a target",
        _ => "none: this EPA is not in the trainee’s curriculum"
    };

    /// <summary>
    /// One period, in the progress page's words (<c>MyProgress</c>). A period that ended before
    /// <paramref name="today" /> is met or short (<c>PreviousLine</c>). One still running is a count so far and, while
    /// the programme is in progress, what is still to do by when: the College's last day, or in December, when the
    /// College's year is over but encounters still count (D40). A waived period says why: the programme started part-way
    /// through it (D14), or ended part-way through it, before its last month (D49). One before the programme started, or
    /// after it ended, says so. None of them is ever short.
    /// </summary>
    /// <param name="programmeActive">
    /// False for a completed or deactivated programme: the trainee owes nothing more, so a running period is its count
    /// so far and nothing else.
    /// </param>
    internal static string PeriodLine(QuotaWindowDto period, DateOnly today, bool programmeActive)
    {
        switch (period.Status)
        {
            case QuotaWindowStatus.NotStarted:
                return period.FirstCountedName is { } first
                    ? $"no target yet; targets start with {first}"
                    : "no target yet";

            case QuotaWindowStatus.ExemptPartialPeriod:
                return $"no target (started part-way through), {period.Count} recorded";

            case QuotaWindowStatus.ExemptProgrammeEnded:
                return $"no target (the programme ended part-way through), {period.Count} recorded";

            case QuotaWindowStatus.AfterProgrammeEnd:
                return $"no target (after the programme ended), {period.Count} recorded";

            default:
                var atMinimum = period.Count > 0
                    ? $"; {period.MinimumLevelReachedCount} at the minimum level when observed"
                    : string.Empty;
                return $"{period.Count} of {period.Target}{Standing(period, today, programmeActive)}{atMinimum}";
        }
    }

    private static string Standing(QuotaWindowDto period, DateOnly today, bool programmeActive)
    {
        // Closed once past its last counted day: 31 December when it ends in semester 2, a month after the College's own
        // last day, because December encounters count towards it (D40). The rule My progress reads too (T252).
        if (period.HasClosedBy(today))
        {
            return period.IsMet ? ", met" : $", {period.Shortfall} short";
        }

        if (period.IsMet)
        {
            return " so far, met";
        }

        if (!programmeActive)
        {
            return " so far";
        }

        return today > period.NominalEnd
            ? $" so far; {period.Shortfall} more, and encounters in December still count towards {period.Name}"
            // ISO in a line, as My progress prints it (R3-D02, D03; M4).
            : $" so far; {period.Shortfall} more by {EmailWords.Day(period.NominalEnd)}";
    }

    /// <summary>
    /// "4 from 2 assessors; latest 3a, encounter 2026-08-12", or "none in this export". The date is named as the
    /// encounter's, as the committee's evidence summary names it: an undated one reads "encounter not recorded (created
    /// 2026-08-12)" (<see cref="Wombat.Application.Features.Activities.Dtos.EncounterDate.Label" />, T197), which a bare
    /// "latest 3a, not recorded" would leave reading as though the rating were.
    /// </summary>
    internal static string RatingsLine(PortfolioEpaRatings ratings)
    {
        if (ratings.Observations == 0)
        {
            return "none in this export";
        }

        var assessors = ratings.DistinctAssessors == 1 ? "1 assessor" : $"{ratings.DistinctAssessors} assessors";
        // An off-ladder point was rated on a different scale from this EPA's, so its label is not a rung here (T123 D30).
        var scale = ratings.LatestOffLadder ? " (on a different scale)" : string.Empty;
        return $"{ratings.Observations} from {assessors}; " +
               $"latest {ratings.LatestLabel}{scale}, encounter {ratings.LatestObservedOn}";
    }
}
