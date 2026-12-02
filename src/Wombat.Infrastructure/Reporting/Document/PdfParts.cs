using QuestPDF.Elements.Table;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// The document's primitives (T405, flow 20, Spec-2 § 6, f20r3.css's <c>.pdf-*</c> rules in pt): the section heading,
/// the table's cells, the card and its parts, the box, the field table and the level key. Every colour is
/// <see cref="PdfPalette" />'s and every size <see cref="PdfType" />'s and <see cref="PdfSpace" />'s.
/// </summary>
/// <remarks>
/// <b>Keeping whole</b> (build-plan B4): QuestPDF has no keep-with-next, and <c>ShowEntire</c> throws on content taller
/// than a page, so everything kept whole is <see cref="KeptWhole" />, <c>PreventPageBreak</c>: it moves to the next page
/// when it does not fit, and only a part taller than a page then splits (cdS9; measured by the spike).
/// </remarks>
internal static class PdfParts
{
    /// <summary>
    /// A section: its anchor for the contents' link and page number (<paramref name="name" />), its h2 and lead on its first
    /// page, and "‹heading› (continued)" atop every later page it runs onto (Spec-2 § 6); then its content.
    /// </summary>
    /// <param name="heading">The h2 as printed, number included: "1 · Statements of Awarded Responsibility".</param>
    /// <param name="lead">The lead under the h2, 9 / 12 muted, or null for none.</param>
    public static void SectionHeading(
        this IContainer container,
        string name,
        string heading,
        string? lead,
        Action<IContainer> content)
    {
        ArgumentNullException.ThrowIfNull(content);

        // The heading stays with its first content (T405 sweep): a section starts on a page only when its heading, its lead
        // and at least BodyOnFirstPage of its body fit there. Without this, a first block kept whole that cannot fit (a
        // card, a campaign, the trail's end) moves on and leaves the h2 alone at the page's foot, because the decoration
        // still draws its heading over the zero-height first item below. EnsureSpace compares the section's height on the
        // page with the bound: a heading and lead with nothing under them fall short of it, and the section moves whole. It
        // holds on the section's first page only, so a section that runs on is not held again.
        // Tagged (T406): the section is a Sect, its h2 an H2 on its first page; the "(continued)" repeat is an artifact, so a
        // screen reader meets the heading once.
        container.EnsureSpace(KeepWithFirstContent(heading, lead)).Section(name).SemanticSection().Decoration(decoration =>
        {
            decoration.Before().Column(head =>
            {
                head.Item().ShowOnce().PaddingBottom(PdfSpace.Xs).SemanticHeading2().Text(heading).Style(PdfType.H2);
                if (!string.IsNullOrWhiteSpace(lead))
                {
                    head.Item().ShowOnce().Text(lead).Style(PdfType.SmallMuted);
                }

                head.Item().SkipOnce().PaddingBottom(PdfSpace.Xs).SemanticIgnore().Text($"{heading} (continued)").Style(PdfType.H2);
            });
            // A zero-height first item, so a section whose body is empty still prints its heading: QuestPDF drops a
            // decoration whose content is an empty column, heading and all (measured, QuestPDF 2026.2.4).
            // The full width: a decoration draws its parts at its widest part's width (T405 sweep, section 4's cards).
            decoration.Content().PaddingTop(PdfSpace.Sm).ExtendHorizontal().Column(body =>
            {
                body.Item().Height(0);
                body.Item().Element(content);
            });
        });
    }

    /// <summary>How much of a section's body must fit under its heading on the section's first page: three 9 / 12 lines.</summary>
    internal const float BodyOnFirstPage = 36;

    /// <summary>
    /// The least height a section may take on its first page (<see cref="SectionHeading" />): an upper bound of its h2 and
    /// lead, the 6 pt above the body, and <see cref="BodyOnFirstPage" />. The bound over-counts lines (a lead at 90
    /// characters a line in the 509 pt column, where Source Sans 3 at 9 pt sets about 120; an h2 at 55, where 14 pt Bold sets
    /// about 70), so the heading is never under-counted and never stands alone; the cost is that a section starts on the
    /// next page when little more than three lines of it would fit.
    /// </summary>
    internal static float KeepWithFirstContent(string heading, string? lead)
    {
        const int HeadingCharactersPerLine = 55;
        const int LeadCharactersPerLine = 90;
        var headingLines = Math.Max(1, (heading.Length + HeadingCharactersPerLine - 1) / HeadingCharactersPerLine);
        var leadLines = string.IsNullOrWhiteSpace(lead) ? 0 : (lead.Length + LeadCharactersPerLine - 1) / LeadCharactersPerLine;
        return (headingLines * 18) + PdfSpace.Xs + (leadLines * 12) + PdfSpace.Sm + BodyOnFirstPage;
    }

    /// <summary>
    /// A table's header cell: SemiBold on the header band over a 1 pt text-colour rule; 3 / 4.5 pt padding. Tagged a TH
    /// (T406), so each body cell is read with its column's name.
    /// </summary>
    public static IContainer TableHeaderCell(this ITableCellContainer cell)
        => cell
            .SemanticHorizontalHeader()
            .Background(PdfPalette.HeaderBand)
            .BorderBottom(1)
            .BorderColor(PdfPalette.Text)
            .PaddingVertical(PdfSpace.Xs)
            .PaddingHorizontal(PdfSpace.Half)
            .DefaultTextStyle(PdfType.Label);

    /// <summary>A table's body cell: 9 / 12 over a 0.5 pt input-border rule (Q15); 3 / 4.5 pt padding; kept whole.</summary>
    public static IContainer TableCell(this IContainer container)
        => container
            .KeptWhole()
            .BorderBottom(0.5f)
            .BorderColor(PdfPalette.InputBorder)
            .PaddingVertical(PdfSpace.Xs)
            .PaddingHorizontal(PdfSpace.Half)
            .DefaultTextStyle(PdfType.Small);

    /// <summary>
    /// One table row kept whole (Spec-2 § 6 "rows kept whole"): a cell spanning the table's <paramref name="columnCount" />
    /// columns, kept whole, holding the row as a one-row table of the same <paramref name="columns" />. QuestPDF keeps cells,
    /// not rows: its table draws a row when any cell of it partly fits, so a row whose cells are each kept whole still split
    /// when its shorter cells fit at a page's foot and its taller one moved on (T405 sweep, measured: Dr du Plessis's PAED-003
    /// code on page 2, its targets on page 3). The trail's last row (cdS8, build-s0 D1) is the same form.
    /// </summary>
    /// <remarks>
    /// Tagged (T406), the row is a TD spanning the table's columns that holds a one-row Table of the row's cells: QuestPDF
    /// tags the cells it lays out, and these are laid out as a table of their own. A screen reader announces the cells by
    /// column within the row, not under the outer table's TH; QuestPDF has no keep-a-row-whole that would let them be the
    /// outer table's own cells.
    /// </remarks>
    public static void KeptRow(
        this TableDescriptor table,
        uint columnCount,
        Action<TableDescriptor> columns,
        Action<TableDescriptor> cells)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(cells);
        table.Cell().ColumnSpan(columnCount).KeptWhole().SemanticTable().Table(row =>
        {
            columns(row);
            cells(row);
        });
    }

    /// <summary>Kept whole: moves to the next page when it does not fit, splitting only when taller than a page (B4).</summary>
    public static IContainer KeptWhole(this IContainer container) => container.PreventPageBreak();

    /// <summary>A card: 12 pt above it, a 1 pt input-border edge, radius 4 pt, padding 9 × 12 pt; kept whole.</summary>
    public static IContainer Card(this IContainer container)
        => container
            .PaddingTop(PdfSpace.Md)
            .KeptWhole()
            .Border(1)
            .BorderColor(PdfPalette.InputBorder)
            .CornerRadius(4)
            .PaddingVertical(PdfSpace.BoxPadVertical)
            .PaddingHorizontal(PdfSpace.BoxPadHorizontal)
            .DefaultTextStyle(PdfType.Small);

    /// <summary>A part of a card: 9 pt below the part before it, above a 0.5 pt input-border rule, 6 pt under the rule (Q15).</summary>
    public static IContainer CardPart(this IContainer container)
        => container
            .PaddingTop(9)
            .BorderTop(0.5f)
            .BorderColor(PdfPalette.InputBorder)
            .PaddingTop(PdfSpace.Sm);

    /// <summary>A box: a 1 pt input-border edge, radius 4 pt, padding 9 × 12 pt (the request box, "Checking this file").</summary>
    public static IContainer Box(this IContainer container)
        => container
            .Border(1)
            .BorderColor(PdfPalette.InputBorder)
            .CornerRadius(4)
            .PaddingVertical(PdfSpace.BoxPadVertical)
            .PaddingHorizontal(PdfSpace.BoxPadHorizontal);

    /// <summary>
    /// A field table (the certificate's, <c>.pdf-cf</c>): each row a muted label in a <paramref name="labelWidth" /> column
    /// and its value, 10 / 14, 4.5 pt above and below, over a 0.5 pt input-border rule (Q15). Tagged a Table whose labels
    /// are row headers (T406).
    /// </summary>
    public static void FieldTable(
        this IContainer container,
        float labelWidth,
        IEnumerable<(string Label, Action<IContainer> Value)> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        container.SemanticTable().Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(labelWidth);
                columns.RelativeColumn();
            });

            foreach (var (label, value) in rows)
            {
                table.Cell().SemanticHorizontalHeader().Element(FieldCell).PaddingRight(9).Text(label).Style(PdfType.Body.FontColor(PdfPalette.Muted));
                table.Cell().Element(FieldCell).DefaultTextStyle(PdfType.Body).Element(value);
            }
        });

        static IContainer FieldCell(IContainer cell)
            => cell.BorderBottom(0.5f).BorderColor(PdfPalette.InputBorder).PaddingVertical(PdfSpace.Half);
    }

    /// <summary>A field table whose values are plain text.</summary>
    public static void FieldTable(this IContainer container, float labelWidth, IEnumerable<(string Label, string Value)> rows)
        => container.FieldTable(labelWidth, rows.Select(row =>
            (row.Label, (Action<IContainer>)(cell => cell.Text(row.Value)))));

    /// <summary>
    /// A level key (Q23, T6), 4.5 pt under its table: "Levels (‹scale›)", then one row per level, highest first, its label
    /// SemiBold in the text colour in a 15 pt column and its description muted (Q14). With <paramref name="only" />, the
    /// levels the table printed; else every level of the scale.
    /// </summary>
    public static void LevelKey(this IContainer container, PortfolioLevelScale scale, IReadOnlyCollection<string>? only = null)
    {
        ArgumentNullException.ThrowIfNull(scale);
        var levels = scale.Levels
            .Where(level => only is null || only.Contains(level.Label))
            .Reverse()
            .ToList();

        container.PaddingTop(PdfSpace.Half).DefaultTextStyle(PdfType.SmallMuted).Column(column =>
        {
            column.Item().Text($"Levels ({scale.Name})");
            foreach (var (label, description) in levels)
            {
                column.Item().Row(row =>
                {
                    row.ConstantItem(PdfSpace.ColumnNumber).Text(label).Style(PdfType.Label);
                    row.ConstantItem(PdfSpace.Half);
                    row.RelativeItem().Text(description ?? string.Empty);
                });
            }
        });
    }
}
