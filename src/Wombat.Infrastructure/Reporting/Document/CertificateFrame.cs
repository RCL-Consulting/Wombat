using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// The certificate's page (T405, flow 20, Spec-2 § 6): A4 with 45 pt margins top and bottom and 50 pt at the sides, no
/// running header, and the portfolio's footer ("Page 1 of 1 · Check this file at …"). Lane C composes the certificate's
/// body into it; a body longer than a page runs on under the same footer (dsN8).
/// </summary>
internal static class CertificateFrame
{
    public static void Compose(IDocumentContainer document, string? baseUrl, Action<IContainer> body)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(body);
        document.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.MarginVertical(PdfSpace.CertificateMarginVertical);
            page.MarginHorizontal(PdfSpace.CertificateMarginHorizontal);
            page.PageColor(PdfPalette.Surface);
            page.DefaultTextStyle(PdfType.Body);
            page.Content().Element(body);
            page.Footer().Element(footer => PdfFooterComponent.Compose(footer, baseUrl, artifact: false));
        });
    }
}
