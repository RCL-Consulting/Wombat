namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// The only colours a Wombat PDF draws (T405, flow 20, Spec-2 § 8): ten of <c>app.css</c>'s <c>:root</c> tokens, as hex.
/// <c>PdfPaletteTests</c> holds each equal to its token and every pair the sheets print at its contrast, in colour and in
/// grey. Nothing else under <c>Reporting/</c> names a colour.
/// </summary>
internal static class PdfPalette
{
    /// <summary><c>--text-color</c>: body, tables, the footer's address, key labels.</summary>
    public const string Text = "#333333";

    /// <summary><c>--muted-text</c>: labels, leads, keys' text, the running header, the footer.</summary>
    public const string Muted = "#686F77";

    /// <summary><c>--primary-color</c>: the issuer, h1, h2, titles, "Wombat".</summary>
    public const string Primary = "#2C3E50";

    /// <summary><c>--success-color</c>: "Active".</summary>
    public const string Success = "#1A7340";

    /// <summary><c>--warning-color</c>: Superseded, Expired.</summary>
    public const string Warning = "#9A5400";

    /// <summary><c>--danger-color</c>: Revoked.</summary>
    public const string Danger = "#B8322A";

    /// <summary><c>--input-border</c>: the 0.5 pt row and part rules, the 1 pt box and card edges (Q15).</summary>
    public const string InputBorder = "#7B848D";

    /// <summary><c>--border-color</c>: the running header's and the footer's 0.75 pt hairlines only.</summary>
    public const string Hairline = "#DEE2E6";

    /// <summary><c>--header-bg</c>: a table's header row.</summary>
    public const string HeaderBand = "#F1F3F5";

    /// <summary><c>--surface-color</c>: the sheet.</summary>
    public const string Surface = "#FFFFFF";
}

/// <summary>
/// The document's spacing in pt (Spec-2 § 7): the <c>--space-*</c> tokens at 1 rem = 12 pt, and the print-only values
/// (dsN3), which are not tokens: the half steps, the box padding and the fixed columns.
/// </summary>
internal static class PdfSpace
{
    public const float Xs = 3;
    public const float Sm = 6;
    public const float Md = 12;
    public const float Lg = 18;
    public const float Xl = 24;
    public const float Xxl = 36;

    /// <summary>The print-only half steps.</summary>
    public const float Half = 4.5f;
    public const float Quarter = 1.5f;

    /// <summary>A box's and a card's padding: 9 pt top and bottom, 12 pt at the sides.</summary>
    public const float BoxPadVertical = 9;
    public const float BoxPadHorizontal = 12;

    /// <summary>The fixed columns: a contents or key number, a contents page number, a STAR column, a field label, a
    /// trail's When, a fact's label.</summary>
    public const float ColumnNumber = 15;
    public const float ColumnPage = 24;
    public const float ColumnStar = 33;
    public const float ColumnLabel = 96;
    public const float ColumnWhen = 128;
    public const float ColumnFact = 132;

    /// <summary>The portfolio's and the summary's margin, every side (cdN5).</summary>
    public const float PageMargin = 43;

    /// <summary>The certificate's margins: top and bottom, then the sides.</summary>
    public const float CertificateMarginVertical = 45;
    public const float CertificateMarginHorizontal = 50;
}
