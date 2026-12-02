using QuestPDF.Infrastructure;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// Every Wombat PDF's metadata (T405, flow 20, T21, Q4; T078): its title, Author "Wombat", the language en-ZA, and fixed
/// dates, so the same data gives the same bytes; and its settings, which claim PDF/UA-1 (T406). The claim makes QuestPDF
/// write a tagged PDF (a structure tree, marked content, <c>/MarkInfo</c>, <c>DisplayDocTitle</c>, and
/// <c>pdfuaid:part</c> 1 in its XMP) with a fresh id each render, which <see cref="PdfIdentifier" /> replaces with one
/// derived from the content (Q4), so the bytes stay the same. The claim is checked: every kind of document passes
/// veraPDF's PDF/UA-1 profile (all 106 machine-checkable rules, veraPDF 1.30.4, QuestPDF 2026.9.2; <c>VeraPdfTests</c>,
/// T415); the Matterhorn Protocol's human checks (whether alternative text and reading order make sense) are the
/// tagging rules in DESIGN.md § "Tagging", not a tool's.
/// </summary>
internal static class PdfMetadata
{
    /// <summary>The fixed creation and modification moment (F-5-3, T078): provenance is the content hash, not a clock.</summary>
    public static readonly DateTime DeterministicTimestamp = new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public const string Language = "en-ZA";

    /// <summary>The settings every Wombat PDF is rendered with: PDF/UA-1 (T406), the rest QuestPDF's defaults.</summary>
    public static DocumentSettings Settings => new() { PDFUA_Conformance = PDFUA_Conformance.PDFUA_1 };

    public static DocumentMetadata For(string title, string subject) => new()
    {
        Title = title,
        Author = "Wombat",
        Subject = subject,
        Creator = "Wombat",
        Producer = "Wombat",
        Language = Language,
        CreationDate = DeterministicTimestamp,
        ModifiedDate = DeterministicTimestamp
    };
}
