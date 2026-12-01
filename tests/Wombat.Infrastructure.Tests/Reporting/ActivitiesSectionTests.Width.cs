using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using FluentAssertions;
using QuestPDF.Fluent;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

public sealed partial class ActivitiesSectionTests
{
    /// <summary>
    /// T405's render sweep: a card spans the column, 43 to 552 pt, however short its lines. The instrument's decoration draws
    /// its parts at its widest part's width, and a card of text alone measured only as wide as its longest line, so every
    /// card on a page shrank to the widest of them (measured: 389 pt of 509 on Dr Molefe's page 7).
    /// </summary>
    [Fact]
    public async Task ACard_SpansTheColumn_HoweverShortItsLines()
    {
        var data = PortfolioDataFixture.Empty with
        {
            Activities = await SectionAsync([Cbd(16, "completed", Declared(2026, 11, 24), level: 6)])
        };
        var svg = XDocument.Parse(PortfolioPdfService.ComposeDocument(data).GenerateSvg().ElementAt(1));

        // The card's rounded edge is its clip path (QuestPDF draws a radius as a clip).
        var edges = svg.Descendants(XName.Get("clipPath", "http://www.w3.org/2000/svg"))
            .SelectMany(clip => clip.Elements())
            .Select(shape => shape.Attribute("d")?.Value)
            .OfType<string>()
            .Where(path => path.Contains('C', StringComparison.Ordinal))
            .Select(path => Numbers().Matches(path).Select(m => double.Parse(m.Value, CultureInfo.InvariantCulture)).ToList())
            .Select(numbers => (Left: numbers.Where((_, i) => i % 2 == 0).Min(), Right: numbers.Where((_, i) => i % 2 == 0).Max()))
            .ToList();

        edges = edges.Where(edge => edge.Right - edge.Left > 100).ToList(); // not the mark's clips in the footer
        edges.Should().NotBeEmpty("guard: the card is drawn");
        edges.Should().OnlyContain(edge => edge.Left == PdfSpace.PageMargin && edge.Right == 595 - PdfSpace.PageMargin,
            "a card spans the column between the 43 pt margins");
    }

    [GeneratedRegex(@"-?\d+(\.\d+)?")]
    private static partial Regex Numbers();
}
