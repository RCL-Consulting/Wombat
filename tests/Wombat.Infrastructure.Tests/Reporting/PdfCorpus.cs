using System.Security.Cryptography;
using Wombat.Infrastructure.Reporting;
using static Wombat.Infrastructure.Tests.Reporting.RecordSectionsStory;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// Every kind of PDF Wombat makes, rendered through the production path (<see cref="QuestPdfRenderer" />): the portfolio
/// (the empty one, Dr Molefe's whole record, and one with a 600-move audit trail), the data-export summary (empty and
/// over Dr Molefe's record), and the certificate in each of its states. The opt-in checks run over it: the render under
/// forced garbage collection (<see cref="PdfUnderCollectionTests" />) and veraPDF (<see cref="VeraPdfTests" />). (T415)
/// </summary>
internal static class PdfCorpus
{
    public static IReadOnlyList<(string Name, Func<Task<byte[]>> Render)> Documents { get; } =
    [
        ("portfolio-empty", () => PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty)),
        ("portfolio-molefe", () => MolefeAsync(summary: false)),
        ("portfolio-trail-600", () => PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty with { Audit = new AuditSectionData(Trail(600)) })),
        ("summary-empty", () => PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty with
        {
            Frame = PortfolioDataFixture.Frame with { DataExportRequest = PortfolioDataFixture.SummaryRequest }
        })),
        ("summary-molefe", () => MolefeAsync(summary: true)),
        .. EntrustmentCertificateTextLayerTests.EveryCertificate,
    ];

    /// <summary>An audit trail of <paramref name="moves" /> moves over as many activities.</summary>
    public static List<AuditEntry> Trail(int moves)
        => Enumerable.Range(1, moves)
            .Select(i => new AuditEntry(
                "Mini-CEX (Paediatrics)", i, "Draft", "Requested", "Submit", "Lerato Molefe",
                new DateTime(2026, 11, 29, 4, 5, 0, DateTimeKind.Utc), i, "Lerato Molefe", IsCreate: false))
            .ToList();

    public static string Sha256(byte[] pdf) => Convert.ToHexStringLower(SHA256.HashData(pdf));

    private static async Task<byte[]> MolefeAsync(bool summary)
    {
        await using var db = Db();
        CommitteeSectionTests.MolefeReviews(db); // its STARs too
        var data = await LoadAsync(db, Molefe);
        data = data with { Msf = new MsfSectionData([MsfSectionTests.MolefeCampaign()]) };
        if (summary)
        {
            data = data with { Frame = data.Frame with { DataExportRequest = PortfolioDataFixture.SummaryRequest } };
        }

        return await PdfFrameTests.RenderAsync(data);
    }
}

/// <summary>A fact that runs only when the environment variable it names is set (to anything but empty); skipped otherwise.</summary>
internal sealed class FactWhenSetAttribute : FactAttribute
{
    public FactWhenSetAttribute(string variable)
    {
        Variable = variable;
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(variable)))
        {
            Skip = $"Opt-in: set {variable} to run it.";
        }
    }

    public string Variable { get; }
}
