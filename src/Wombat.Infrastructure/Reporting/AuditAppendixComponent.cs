using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Wombat.Application.Common.Email;
using Wombat.Domain.Curricula;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// Section 6, the audit trail (T405, flow 20, lane B; R3-P10, P11, D05, U04, X04): every recorded move of the file's
/// activities, in the order made, and who made it by name (Q2), its time on the South African clock (Q3); then the end of
/// the document.
/// </summary>
/// <remarks>
/// <para>
/// <b>The end box is the table's last row</b> (cdS8, § 0's spike, D1). QuestPDF has no keep-with-next, and
/// <c>EnsureSpace</c> on a row does not move it (the end box landed alone on a page in 23 of 81 trail lengths). So the
/// table's last row is one cell spanning every column, kept whole, holding the trail's last four rows (a nested table of
/// the same columns and cells) and then the end box: it moves to a fresh page as one block, the outer header repeating
/// above it and the section's "(continued)" heading too. The end box is never alone on its page (0 of 81).
/// </para>
/// <para>
/// "This file has ‹n› pages." (T15) is the document's own page count, <c>TotalPages</c>, so it is right however the layout
/// falls.
/// </para>
/// </remarks>
internal static class AuditAppendixComponent
{
    public const int Number = 6;
    public const string Name = "audit";
    public const string Heading = "Audit trail";
    public const string ContentsTitle = "Audit trail";

    /// <summary>The section's lead (R3-P10).</summary>
    public const string Lead = "Every move on the activities in this file, in the order made, and who made it.";

    /// <summary>The empty line: a file with no activity has no move (T19; no board draws it).</summary>
    public const string NoMoves = "No activity is in this file, so no move is listed.";

    /// <summary>The end box's last line (R3-P11, M3).</summary>
    public const string LaterExport = "A later export may be a different file, and checks on its own.";

    /// <summary>How many of the trail's last rows move with the end box (cdS8).</summary>
    internal const int RowsKeptWithTheEnd = 4;

    // The trail's columns (R3-P10's colgroup, print-only widths as dsN3's): Activity takes what is left. Two are wider than
    // the board's, measured: at 18 pt "100" broke inside the number, and at 48 pt "Requested" broke inside the word in
    // From, so # holds four digits (27 pt) and From is as wide as To (54 pt).
    private const float NumberColumn = 27;
    private const float FromColumn = 54;
    private const float ToColumn = 54;
    private const float ActionColumn = 46;
    private const float ByColumn = 80;
    private const float WhenColumn = 96;

    /// <summary>The contents line's count: "22 moves on the 8 activities, and who made each" (R3-X01, X03).</summary>
    public static string ContentsCount(AuditSectionData data, PortfolioFrameData frame)
    {
        _ = frame;
        var moves = data.Entries.Count;
        var activities = data.Entries.Select(entry => entry.ActivityId).Distinct().Count();
        return moves == 0
            ? "none"
            : $"{EmailWords.Count(moves, "move", "moves")} on the {EmailWords.Count(activities, "activity", "activities")}, and who made each";
    }

    public static void Compose(IContainer container, AuditSectionData data, PortfolioFrameData frame)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(frame);
        var entries = data.Entries;

        if (entries.Count == 0)
        {
            // The line and the end box, small and so sure to fit on a page, move together (ShowEntire, which moves its
            // content whole; PreventPageBreak would report an empty render and leave the line behind).
            container.SectionHeading(Name, $"{Number} · {Heading}", null, content => content.ShowEntire().Column(column =>
            {
                column.Item().Text(NoMoves).Style(PdfType.Body);
                column.Item().Element(box => EndBox(box, frame));
            }));
            return;
        }

        var kept = Math.Min(RowsKeptWithTheEnd, entries.Count);
        var before = entries.Take(entries.Count - kept).ToList();
        var last = entries.Skip(entries.Count - kept).ToList();

        container.SectionHeading(Name, $"{Number} · {Heading}", Lead, content => content.SemanticTable().Table(table =>
        {
            Columns(table);

            table.Header(header =>
            {
                header.Cell().TableHeaderCell().Text("Activity");
                header.Cell().TableHeaderCell().AlignRight().Text("#");
                header.Cell().TableHeaderCell().Text("From");
                header.Cell().TableHeaderCell().Text("To");
                header.Cell().TableHeaderCell().Text("Action");
                header.Cell().TableHeaderCell().Text("By");
                header.Cell().TableHeaderCell().Text("When");
            });

            // Each row kept whole: an instrument's name on two lines never leaves its move's other cells behind (T405 sweep).
            foreach (var entry in before)
            {
                table.KeptRow(7, Columns, row => Row(row, entry));
            }

            // The last row: the trail's last rows and the end box, one block kept whole (cdS8, D1).
            table.Cell().ColumnSpan(7).KeptWhole().Column(end =>
            {
                end.Item().SemanticTable().Table(tail =>
                {
                    Columns(tail);
                    foreach (var entry in last)
                    {
                        Row(tail, entry);
                    }
                });
                end.Item().Element(box => EndBox(box, frame));
            });
        }));
    }

    /// <summary>"2026-11-29 06:05 SAST": the South African day and clock, as one unbreakable unit (Q3).</summary>
    internal static string When(DateTime utc)
        => $"{EmailWords.Day(ProgrammeCalendar.DateOf(utc))} {EmailWords.Time(utc)}"
            .Replace(' ', '\u00A0');

    /// <summary>The end box's first paragraph, up to its page count (T15, S15: no pronoun).</summary>
    internal static string EndSummary(PortfolioFrameData frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        var issuer = frame.InstitutionName is { } institution ? $", issued by {institution}" : string.Empty;
        var activities = (frame.FromDate, frame.ToDate) switch
        {
            ({ } from, { } to) => $"the activities with encounters from {EmailWords.Day(from)} to {EmailWords.Day(to)}",
            ({ } from, null) => $"the activities with encounters from {EmailWords.Day(from)}",
            (null, { } to) => $"the activities with encounters up to {EmailWords.Day(to)}",
            _ => "every activity on record"
        };
        var kind = frame.IsSummary ? "data-export summary" : "portfolio";
        return $"This is the {kind} of {frame.TraineeName}{issuer}: {activities}, and the whole record of STARs, committee " +
               "decisions and Multi-Source Feedback.";
    }

    /// <summary>The end box's heading: "End of the portfolio", or "End of the data-export summary".</summary>
    internal static string EndHeading(PortfolioFrameData frame)
        => frame.IsSummary ? "End of the data-export summary" : "End of the portfolio";

    private static void Columns(TableDescriptor table)
        => table.ColumnsDefinition(columns =>
        {
            columns.RelativeColumn();
            columns.ConstantColumn(NumberColumn);
            columns.ConstantColumn(FromColumn);
            columns.ConstantColumn(ToColumn);
            columns.ConstantColumn(ActionColumn);
            columns.ConstantColumn(ByColumn);
            columns.ConstantColumn(WhenColumn);
        });

    private static void Row(TableDescriptor table, AuditEntry entry)
    {
        table.Cell().TableCell().Text(entry.ActivityTypeName);
        table.Cell().TableCell().AlignRight().Text(entry.ActivityId.ToString(CultureInfo.InvariantCulture));
        table.Cell().TableCell().Text(entry.IsCreate ? "—" : entry.FromStateLabel);
        table.Cell().TableCell().Text(entry.ToStateLabel);
        table.Cell().TableCell().Text(entry.TransitionLabel);
        table.Cell().TableCell().Text(entry.By);
        table.Cell().TableCell().Text(When(entry.OccurredOn));
    }

    /// <summary>"End of the portfolio" (R3-P11, U04): 18 pt under the trail, a box; this file's own facts only.</summary>
    private static void EndBox(IContainer container, PortfolioFrameData frame)
        => container.PaddingTop(PdfSpace.Lg).Box().Column(box =>
        {
            box.Item().SemanticHeading3().Text(EndHeading(frame)).Style(PdfType.H3);
            box.Item().PaddingTop(PdfSpace.Sm).Text(text =>
            {
                text.DefaultTextStyle(PdfType.Body);
                text.Span($"{EndSummary(frame)} This file has ");
                text.TotalPages();
                text.Span(" pages.");
            });
            box.Item().PaddingTop(PdfSpace.Sm).Text(
                $"Every copy of this file checks the same way at {PdfFooterComponent.VerifyAddress(frame.BaseUrl)}.").Style(PdfType.Body);
            box.Item().PaddingTop(PdfSpace.Sm).Text(LaterExport).Style(PdfType.Body);
        });
}
