using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Wombat.Application.Common.Email;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// Every page's footer (T405, flow 20, Spec-2 § 6, Q7, Q14): "Page n of m · Check this file at ‹base URL›/portfolio/verify
/// with its SHA-256", 9 / 11 muted with the address in the text colour, and the mark and "Wombat" at the right, 9 pt under
/// the body and over a 0.75 pt hairline. The portfolio, the summary and the certificate share it.
/// </summary>
internal static class PdfFooterComponent
{
    /// <summary>The Verify page's path, joined onto <c>Wombat:BaseUrl</c>.</summary>
    public const string VerifyPath = "/portfolio/verify";

    /// <summary>What the footer names when no base URL is configured (T22); drift-check faults that configuration.</summary>
    public const string NoBaseUrl = "Wombat’s Verify portfolio export page (/portfolio/verify)";

    /// <summary>The Verify page's address: absolute on <paramref name="baseUrl" />, or T22's words when it is empty.</summary>
    public static string VerifyAddress(string? baseUrl)
        => string.IsNullOrWhiteSpace(baseUrl) ? NoBaseUrl : MailRoutes.Absolute(baseUrl, VerifyPath);

    /// <param name="artifact">
    /// True: a pagination artifact to the tags (T406), so a screen reader does not meet it on every page; the portfolio's
    /// and the summary's, whose title page's checking box and end box say where to check the file. False: tagged, read at
    /// the page's end; the certificate's, whose body names the Verify page only when the STAR is no longer in force (A9).
    /// The mark and "Wombat" are an artifact either way.
    /// </param>
    public static void Compose(IContainer container, string? baseUrl, bool artifact)
    {
        var address = VerifyAddress(baseUrl);
        container
            .Element(footer => artifact ? footer.SemanticIgnore() : footer)
            .PaddingTop(9)
            .BorderTop(0.75f)
            .BorderColor(PdfPalette.Hairline)
            .PaddingTop(PdfSpace.Half)
            .Row(row =>
            {
                row.RelativeItem().AlignMiddle().Text(text =>
                {
                    text.DefaultTextStyle(PdfType.Footer);
                    text.Span("Page ");
                    text.CurrentPageNumber();
                    text.Span(" of ");
                    text.TotalPages();
                    text.Span(" · Check this file at ");
                    // One span: the text engine's line breaking (Unicode line-break rules) wraps a long address after a
                    // "/" and never inside the host, whose dots do not break (cdN9); the words around it break at spaces.
                    text.Span(address).Style(PdfType.FooterAddress);

                    text.Span(" with its SHA-256");
                });
                row.ConstantItem(PdfSpace.Md);
                row.AutoItem().AlignMiddle().SemanticIgnore().Row(brand =>
                {
                    brand.AutoItem().AlignMiddle().Width(10).Height(10).Svg(PdfFonts.MarkSvg);
                    brand.ConstantItem(PdfSpace.Xs);
                    brand.AutoItem().AlignMiddle().Text("Wombat").Style(PdfType.Wordmark);
                });
            });
    }
}
