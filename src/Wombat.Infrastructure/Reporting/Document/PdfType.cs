using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// The type ladder of Spec-2 § 7 (T405, flow 20, T24), one <see cref="TextStyle" /> per row: size and leading in pt, weight,
/// colour (<see cref="PdfPalette" />). Leading is written as QuestPDF's factor, leading ÷ size. Italic is not embedded
/// (dsN1), so no style is italic.
/// </summary>
internal static class PdfType
{
    // Any document that draws with these styles has its faces: the registration is the styles' own precondition, so a
    // section rendered on its own (a test) cannot fall back to a host font.
    static PdfType() => PdfFonts.EnsureRegistered();

    private static TextStyle Face(string family, float size, float leading, string colour)
        => TextStyle.Default.FontFamily(family).FontSize(size).LineHeight(leading / size).FontColor(colour);

    private static TextStyle Sans(float size, float leading, string colour = PdfPalette.Text) => Face(PdfFonts.Body, size, leading, colour);

    /// <summary>Body, facts, certificate fields, contents: 10 / 14.</summary>
    public static TextStyle Body { get; } = Sans(10, 14);

    /// <summary>Table text, card fields, keys, evidence: 9 / 12.</summary>
    public static TextStyle Small { get; } = Sans(9, 12);

    /// <summary>Leads, keys' text, the running header, the checking line: 9 / 12 muted.</summary>
    public static TextStyle SmallMuted { get; } = Sans(9, 12, PdfPalette.Muted);

    /// <summary>A label or a code in a table, a header cell: 9 / 12 SemiBold.</summary>
    public static TextStyle Label { get; } = Sans(9, 12).SemiBold();

    /// <summary>The footer: 9 / 11 muted (Q14).</summary>
    public static TextStyle Footer { get; } = Sans(9, 11, PdfPalette.Muted);

    /// <summary>The footer's address: 9 / 11 in the text colour (Q14).</summary>
    public static TextStyle FooterAddress { get; } = Sans(9, 11);

    /// <summary>The commands: Source Code Pro Regular 9 / 12 (M6).</summary>
    public static TextStyle Mono { get; } = Face(PdfFonts.Mono, 9, 12, PdfPalette.Text);

    /// <summary>The title page's issuer: 14 / 18 SemiBold primary.</summary>
    public static TextStyle Issuer { get; } = Sans(14, 18, PdfPalette.Primary).SemiBold();

    /// <summary>The eyebrow: 9 / 12 SemiBold muted, 0.08 em; upper-cased in code (dsS6).</summary>
    public static TextStyle Eyebrow { get; } = Sans(9, 12, PdfPalette.Muted).SemiBold().LetterSpacing(0.08f);

    /// <summary>The name, h1: 26 / 31 Bold primary.</summary>
    public static TextStyle TitleName { get; } = Sans(26, 31, PdfPalette.Primary).Bold();

    /// <summary>The programme line: 11 / 15.</summary>
    public static TextStyle ProgrammeLine { get; } = Sans(11, 15);

    /// <summary>The programme sentence: 12 / 16.</summary>
    public static TextStyle ProgrammeSentence { get; } = Sans(12, 16);

    /// <summary>h2: 14 / 18 Bold primary.</summary>
    public static TextStyle H2 { get; } = Sans(14, 18, PdfPalette.Primary).Bold();

    /// <summary>h3: 11 / 14 Bold.</summary>
    public static TextStyle H3 { get; } = Sans(11, 14).Bold();

    /// <summary>h4: 10 / 14 Bold.</summary>
    public static TextStyle H4 { get; } = Sans(10, 14).Bold();

    /// <summary>The certificate's title: 20 / 24 Bold primary.</summary>
    public static TextStyle CertTitle { get; } = Sans(20, 24, PdfPalette.Primary).Bold();

    /// <summary>The certificate's "STAR #n": 10 / 14 muted.</summary>
    public static TextStyle CertStar { get; } = Sans(10, 14, PdfPalette.Muted);

    /// <summary>The status word, Bold, in the state's colour: 14 / 18 (dsS3 b).</summary>
    public static TextStyle StatusWord(string colour) => Sans(14, 18, colour).Bold();

    /// <summary>The rest of the status line, "· no longer in force", Regular in the state's colour (dsS3 b).</summary>
    public static TextStyle StatusWordRest(string colour) => Sans(14, 18, colour);

    /// <summary>The certificate's statement: 11 / 15.</summary>
    public static TextStyle Statement { get; } = Sans(11, 15);

    /// <summary>"Wombat" beside the mark: Fraunces SemiBold 9 / 10 primary.</summary>
    public static TextStyle Wordmark { get; } = Face(PdfFonts.Display, 9, 10, PdfPalette.Primary).SemiBold();
}
