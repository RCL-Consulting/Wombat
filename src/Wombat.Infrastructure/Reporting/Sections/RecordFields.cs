using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// The fields of a committee card and of an MSF campaign (f20r3.css's <c>.pdf-fields</c>; T405, flow 20, lane A): each row a
/// muted label in a 96 pt column, 9 pt from its value, 9 / 12 pt, rows 3 pt apart, 4.5 pt under what comes before.
/// </summary>
internal static class RecordFields
{
    public static void Compose(IContainer container, IReadOnlyCollection<(string Label, string Value)> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        container.PaddingTop(PdfSpace.Half).Column(column =>
        {
            column.Spacing(PdfSpace.Xs);
            foreach (var (label, value) in rows)
            {
                column.Item().Row(row =>
                {
                    row.ConstantItem(PdfSpace.ColumnLabel).Text(label).Style(PdfType.SmallMuted);
                    row.ConstantItem(9);
                    row.RelativeItem().Text(value).Style(PdfType.Small);
                });
            }
        });
    }
}
