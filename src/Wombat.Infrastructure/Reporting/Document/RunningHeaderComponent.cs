using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Wombat.Application.Common.Email;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// The running header from page 2 (T405, flow 20, T4, Spec-2 § 6): the name at weight 600 in the text colour, then
/// "Portfolio" (or "Portfolio · data export") and the institution in muted; the activity period at the right, which never
/// wraps while the left part may. 9 / 12 over a 0.75 pt hairline, 12 pt above the body. Page 1 has none
/// (<c>Header().SkipOnce()</c>).
/// </summary>
internal static class RunningHeaderComponent
{
    public static void Compose(IContainer container, PortfolioFrameData frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        // A pagination artifact to the tags (T406): it repeats the title page on every page after it.
        container
            .SemanticIgnore()
            .PaddingBottom(PdfSpace.Md)
            .BorderBottom(0.75f)
            .BorderColor(PdfPalette.Hairline)
            .PaddingBottom(PdfSpace.Half)
            .Row(row =>
            {
                row.RelativeItem().Text(text =>
                {
                    text.DefaultTextStyle(PdfType.SmallMuted);
                    text.Span(frame.TraineeName).Style(PdfType.Label);
                    text.Span($" · {TitlePageComponent.DocumentName(frame)}");
                    if (frame.InstitutionName is { } institution)
                    {
                        text.Span($" · {institution}");
                    }
                });
                row.ConstantItem(PdfSpace.Md);
                row.AutoItem().Text(Period(frame)).Style(PdfType.SmallMuted);
            });
    }

    /// <summary>
    /// The header's right part: "Activities 2023-01-15 to 2026-11-29", one end alone ("Activities from …",
    /// "Activities up to …"), or "Every activity on record" for no period.
    /// </summary>
    internal static string Period(PortfolioFrameData frame) => (frame.FromDate, frame.ToDate) switch
    {
        ({ } from, { } to) => $"Activities {EmailWords.Day(from)} to {EmailWords.Day(to)}",
        ({ } from, null) => $"Activities from {EmailWords.Day(from)}",
        (null, { } to) => $"Activities up to {EmailWords.Day(to)}",
        _ => "Every activity on record"
    };
}
