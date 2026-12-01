using QuestPDF.Infrastructure;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// Every Wombat PDF's metadata (T405, flow 20, T21, Q4; T078): its title, Author "Wombat", the language en-ZA, and fixed
/// dates, so the same data gives the same bytes. No PDF/UA conformance is claimed (Q4: later, with a content-derived id).
/// </summary>
internal static class PdfMetadata
{
    /// <summary>The fixed creation and modification moment (F-5-3, T078): provenance is the content hash, not a clock.</summary>
    public static readonly DateTime DeterministicTimestamp = new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public const string Language = "en-ZA";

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
