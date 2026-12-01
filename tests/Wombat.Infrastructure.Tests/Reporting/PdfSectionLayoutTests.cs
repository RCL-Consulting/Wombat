using System.Text.RegularExpressions;
using System.Xml.Linq;
using FluentAssertions;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T405's render sweep: how a section sits on its pages. A section's heading never ends a page without its first content
/// (lanes A and B met it: the h2 and lead alone at a page's foot, the first card on the next page); a section that runs on,
/// or moves, starts its page where the first section does, 12 pt under the running header, with no section gap above it.
/// </summary>
[Collection(QuestPdfRenderingCollection.Name)]
public sealed partial class PdfSectionLayoutTests
{
    private const string Heading = "2 · Committee decisions";

    static PdfSectionLayoutTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    /// <summary>
    /// For every height of what comes before it, the page that prints the section's heading prints its first card too: a
    /// first block kept whole that cannot fit moves the heading and the lead with it.
    /// </summary>
    [Fact]
    public async Task ASectionsHeading_NeverEndsAPage_WithoutItsFirstContent()
    {
        var alone = new List<float>();
        for (var before = 300f; before <= 720f; before += 6)
        {
            var pages = PdfTextLayer.Pages(await RenderAsync(before)).Select(Flat).ToList();
            var first = pages.FindIndex(page => page.Replace($"{Heading} (continued)", string.Empty).Contains(Heading));
            first.Should().BeGreaterThanOrEqualTo(0, "guard: the section prints");
            if (!pages[first].Contains("First card"))
            {
                alone.Add(before);
            }
        }

        alone.Should().BeEmpty("the heading and its lead never stand alone at a page's foot (heights before the section: {0})",
            string.Join(", ", alone));
    }

    /// <summary>
    /// A section that runs onto later pages starts each of them 12 pt under the running header, as section 1 starts page 2:
    /// the 24 pt between sections is the column's spacing, drawn only between sections on one page, not a padding drawn
    /// again atop every page.
    /// </summary>
    [Fact]
    public void ASectionThatRunsOn_StartsItsLaterPages_WhereTheFirstSectionStarts()
    {
        var entries = Enumerable.Range(1, 120)
            .Select(i => new AuditEntry(
                "Mini-CEX (Paediatrics)", i, "Draft", "Requested", "Submit", "Lerato Molefe",
                new DateTime(2026, 11, 29, 4, 5, 0, DateTimeKind.Utc), i, "user-molefe", IsCreate: false))
            .ToList();
        var svgs = PortfolioPdfService.ComposeDocument(PortfolioDataFixture.Empty with { Audit = new AuditSectionData(entries) })
            .GenerateSvg()
            .ToList();

        var sectionOne = Where(svgs[1], "1 · Statements of Awarded Responsibility");
        svgs.Count.Should().BeGreaterThan(3, "guard: the trail runs onto later pages");
        for (var page = 2; page < svgs.Count; page++)
        {
            Where(svgs[page], "6 · Audit trail (continued)").Should().Be(sectionOne, "page {0} starts as page 2 does", page + 1);
        }
    }

    /// <summary>
    /// A table row is kept whole (Spec-2 § 6): for every height of what comes before it, a row whose short first cell fits at
    /// a page's foot and whose tall second cell does not moves on whole. Each cell kept whole on its own left the code on one
    /// page and its lines on the next (Dr du Plessis's PAED-003, T405 sweep).
    /// </summary>
    [Fact]
    public async Task ATableRow_NeverSplitsBetweenItsCells()
    {
        var split = new List<float>();
        for (var before = 500f; before <= 720f; before += 4)
        {
            var pages = PdfTextLayer.Pages(await RenderTableAsync(before)).Select(Flat).ToList();
            for (var row = 1; row <= 3; row++)
            {
                var code = pages.FindIndex(page => (page + " ").Contains($"CODE-{row} "));
                var lastLine = pages.FindIndex(page => (page + " ").Contains($"Line {row}.8 "));
                code.Should().BeGreaterThanOrEqualTo(0, "guard: row {0} prints", row);
                if (code != lastLine || code != pages.FindIndex(page => (page + " ").Contains($"Line {row}.1 ")))
                {
                    split.Add(before);
                }
            }
        }

        split.Should().BeEmpty("a row's cells stay on one page (heights before the table: {0})", string.Join(", ", split));
    }

    private static Task<byte[]> RenderTableAsync(float before)
    {
        PdfFonts.EnsureRegistered();
        static void Columns(TableDescriptor table) => table.ColumnsDefinition(columns =>
        {
            columns.ConstantColumn(128);
            columns.RelativeColumn();
        });

        var document = Document.Create(container => container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(PdfSpace.PageMargin);
            page.DefaultTextStyle(PdfType.Body);
            page.Content().Column(column =>
            {
                column.Item().Height(before).Text("Filler");
                column.Item().Table(table =>
                {
                    Columns(table);
                    for (var row = 1; row <= 3; row++)
                    {
                        var number = row;
                        table.KeptRow(2, Columns, cells =>
                        {
                            cells.Cell().TableCell().Text($"CODE-{number} ");
                            cells.Cell().TableCell().Column(lines =>
                            {
                                for (var line = 1; line <= 8; line++)
                                {
                                    lines.Item().Text($"Line {number}.{line} ");
                                }
                            });
                        });
                    }
                });
            });
        }));

        return QuestPdfRenderer.GeneratePdfAsync(document, CancellationToken.None);
    }

    private static string Where(string svg, string text)
        => XDocument.Parse(svg)
            .Descendants(XName.Get("text", "http://www.w3.org/2000/svg"))
            .First(element => element.Value.Trim().StartsWith(text, StringComparison.Ordinal))
            .Attribute("transform")!.Value;

    /// <summary>A page of <paramref name="before" /> pt of filler, then a section whose two cards are each kept whole.</summary>
    private static Task<byte[]> RenderAsync(float before)
    {
        PdfFonts.EnsureRegistered();
        var document = Document.Create(container => container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(PdfSpace.PageMargin);
            page.DefaultTextStyle(PdfType.Body);
            page.Content().Column(column =>
            {
                column.Spacing(PdfSpace.Xl);
                column.Item().Height(before).Text("Filler");
                column.Item().SectionHeading(
                    "committee",
                    Heading,
                    "Each ratified review of this record, newest first, with its status on 2026-11-29 and any appeal against it.",
                    content => content.Column(cards =>
                    {
                        cards.Item().Card().Height(190).Text("First card");
                        cards.Item().Card().Height(190).Text("Second card");
                    }));
            });
        }));

        return QuestPdfRenderer.GeneratePdfAsync(document, CancellationToken.None);
    }

    private static string Flat(string page) => Whitespace().Replace(page, " ").Trim();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
