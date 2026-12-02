using FluentAssertions;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T406: the activities section tagged. Its instrument's heading an H3, each card's an H4 and the card's form sections H5,
/// though the card's heading is set as an h3; the "(continued)" repeats artifacts; no fault the reader can see across the
/// pages the cards run onto.
/// </summary>
public sealed partial class ActivitiesSectionTests
{
    [Fact]
    public async Task TheSection_IsTagged_InstrumentCardAndFormSection()
    {
        var onOther = Cbd(18, "completed", Declared(2026, 11, 20), level: 2);
        onOther.ActivityTypeId = CbdTypeId + 100;
        onOther.ActivityType = new Wombat.Domain.Activities.ActivityType { Id = CbdTypeId + 100, Key = "cbd_other", Name = "Case-Based Discussion (Other)" };
        var activities = Enumerable.Range(1, 12)
            .Select(i => Cbd(30 + i, i % 3 == 0 ? "requested" : "completed", Declared(2026, 11, i), level: i % 3 == 0 ? null : 5))
            .Append(onOther)
            .Append(Msf(22, epaId: 10))
            .ToList();
        var pdf = await PdfAssert.SameBytes(() => PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty with
        {
            Activities = SectionAsync(activities).GetAwaiter().GetResult()
        }));

        PdfTextLayer.Pages(pdf).Should().HaveCountGreaterThan(3, "guard: the cards run over several pages");
        PdfTextLayer.PdfUaFaults(pdf).Should().BeEmpty();
        var headings = PdfTextLayer.Structure(pdf).Where(node => node.Type is "H3" or "H4" or "H5").ToList();
        headings.Count(node => node.Type == "H3").Should().Be(4, "three instruments, and the audit trail's end box");
        headings.Count(node => node.Type == "H4").Should().Be(13, "one per card; the MSF record is a line, not a card");
        headings.Should().Contain(node => node.Type == "H5", "the cards' form sections");
        headings.Should().NotContain(node => node.Alt != null && node.Alt.Contains("(continued)", StringComparison.Ordinal));
    }
}
