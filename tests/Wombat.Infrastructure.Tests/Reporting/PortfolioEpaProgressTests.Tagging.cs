using FluentAssertions;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>T406: the progress section tagged: its table's two column heads TH, no fault the reader can see.</summary>
public sealed partial class PortfolioEpaProgressTests
{
    [Fact]
    public async Task ThePdf_WithTheEpaSection_IsTagged_AndHasNoFault()
    {
        await using var db = SeededDb();
        var pdf = (await Service(db).GenerateAsync(Request(), CancellationToken.None)).PdfBytes;

        PdfTextLayer.PdfUaFaults(pdf).Should().BeEmpty();
        PdfTextLayer.Structure(pdf).Count(node => node.Type == "TH").Should().BeGreaterThanOrEqualTo(2, "EPA, Targets and evidence");
    }
}
