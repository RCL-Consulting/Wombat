using FluentAssertions;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T406: the audit trail tagged: a table whose seven column heads are TH, its rows kept whole each a TD across the columns
/// holding the row's cells, the end box's heading an H3; no fault the reader can see over a trail of several pages.
/// </summary>
public sealed partial class AuditAppendixTests
{
    [Fact]
    public async Task TheTrail_IsTagged_AndHasNoFault()
    {
        var entries = Enumerable.Range(1, 120)
            .Select(i => Entry(i, "Mini-CEX (Paediatrics)", i % 2 == 0 ? "Draft" : null, "Requested", "Submit", "Lerato Molefe", Utc(4, 5), i))
            .ToList();
        var pdf = await PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty with { Audit = new AuditSectionData(entries) });

        PdfTextLayer.Pages(pdf).Should().HaveCountGreaterThan(3, "guard: the trail runs over several pages");
        PdfTextLayer.PdfUaFaults(pdf).Should().BeEmpty();
        var structure = PdfTextLayer.Structure(pdf);
        structure.Count(node => node.Type == "TH").Should().BeGreaterThanOrEqualTo(7, "the trail's column heads");
        structure.Should().Contain(node => node.Type == "H3" && node.Alt == "End of the portfolio");
    }

    /// <summary>
    /// QuestPDF 2026.2.4's tagged writer corrupted a file when a garbage collection ran mid-render; a 600-move trail
    /// allocates enough to collect on its own, and came out unreadable on every render. QuestPDF 2026.9.2 renders it whole
    /// with nothing keeping collections out (T415; under forced collection, <see cref="PdfUnderCollectionTests" />).
    /// </summary>
    [Fact]
    public async Task ALongTrail_RendersWhole_AndTheSameEveryTime()
    {
        var entries = Enumerable.Range(1, 600)
            .Select(i => Entry(i, "Mini-CEX (Paediatrics)", "Draft", "Requested", "Submit", "Lerato Molefe", Utc(4, 5), i))
            .ToList();

        var pdf = await PdfAssert.SameBytes(
            () => PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty with { Audit = new AuditSectionData(entries) }));

        PdfTextLayer.Pages(pdf)[^1].Should().Contain("End of the portfolio");
        PdfTextLayer.PdfUaFaults(pdf).Should().BeEmpty();
    }
}
