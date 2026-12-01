using System.Text.RegularExpressions;
using System.Xml.Linq;
using FluentAssertions;
using QuestPDF.Fluent;
using Wombat.Application.Features.Reporting;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T405 (flow 20, Spec-2 § 6, Spec-3 § 9; contracts § 0.8): the portfolio's and the summary's frame, rendered from
/// <see cref="PortfolioDataFixture" /> and read back from the PDF's text layer. The title page's parts in reading order;
/// no running header on page 1 and one from page 2; the footer's words with a base URL, with none (T22) and with a long one
/// (cdN9); the metadata's title (T21) and language; the same bytes twice.
/// </summary>
[Collection(QuestPdfRenderingCollection.Name)]
public sealed partial class PdfFrameTests
{
    static PdfFrameTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    [Fact]
    public async Task TheTitlePage_PrintsItsParts_InReadingOrder()
    {
        var page = Flat(PdfTextLayer.Pages(await RenderAsync(PortfolioDataFixture.Empty))[0]);

        InOrder(page,
            "Kgosi Kgari Teaching Hospital",
            "PORTFOLIO",
            "Lerato Molefe",
            "Paediatric EPA Curriculum (11.1) · Paediatrics / Paediatrics",
            "Lerato Molefe completed the programme on 29 November 2026, in training year 4.",
            "Record as on 2026-11-29",
            "Programme dates 2023-01-15 to 2026-11-29 · Completed · training year 4",
            "Activities in this file Encounters from 2023-01-15 to 2026-11-29",
            "Not limited by the period STARs, committee decisions and Multi-Source Feedback",
            "EPAs and entrustment scale College of Paediatricians of South Africa (CPSA) · CPSA Paediatric Entrustment Scale v11.1",
            "Issued by Kgosi Kgari Teaching Hospital",
            "Contents",
            "1 Statements of Awarded Responsibility (STARs) ·",
            "2 Committee decisions ·",
            "3 Progress per EPA ·",
            "4 Activities ·",
            "5 Multi-Source Feedback ·",
            "6 Audit trail ·",
            "Checking this file",
            "Anyone holding this file can check that Wombat produced it, without an account: compute the file’s SHA-256 on your computer and enter it at https://wombat.rcl.co.za/portfolio/verify.",
            "A match shows the file is unchanged since Wombat produced it; it does not show that anything in it is still current.",
            "Windows: certutil -hashfile ‹file› SHA256, or in PowerShell Get-FileHash ‹file›",
            "macOS: shasum -a 256 ‹file› · Linux: sha256sum ‹file›",
            "Every copy of this file checks the same way. A later export may be a different file, and checks on its own.",
            "Wombat’s Verify page names people by their user ids, not by name; Kgosi Kgari Teaching Hospital can say whose they are.",
            "Page 1 of 2 · Check this file at https://wombat.rcl.co.za/portfolio/verify with its SHA-256",
            "Wombat");
    }

    [Fact]
    public async Task TheSummary_SaysItsKind_AndItsRequest()
    {
        var data = PortfolioDataFixture.Empty with
        {
            Frame = PortfolioDataFixture.Frame with
            {
                DataExportRequest = PortfolioDataFixture.SummaryRequest,
                FromDate = null,
                ToDate = null,
                Programme = new PortfolioProgramme(PortfolioProgrammeState.Active, null)
            }
        };
        var pdf = await RenderAsync(data);
        var page = Flat(PdfTextLayer.Pages(pdf)[0]);

        InOrder(page,
            "PORTFOLIO · DATA EXPORT",
            "On 29 November 2026, Lerato Molefe is in training year 4 of the programme, which started on 15 January 2023.",
            "Part of Lerato Molefe’s data export: the Export request made 2026-11-29 08:43 SAST. It is the data-export summary of the whole record, with no period, beside data-export.json in the same download.",
            "Programme dates From 2023-01-15 · Running · training year 4",
            "Activities in this file Every activity on record",
            "Anyone holding this file can check that Wombat produced this data-export summary, without an account:");
        PdfAssert.Title(pdf).Should().Be("Lerato Molefe · Portfolio · data export · Kgosi Kgari Teaching Hospital");
        Flat(PdfTextLayer.Pages(pdf)[1]).Should().StartWith(
            "Lerato Molefe · Portfolio · data export · Kgosi Kgari Teaching Hospital Every activity on record");
        PdfAssert.NoGuid(PdfTextLayer.Pages(pdf));
    }

    [Fact]
    public async Task NoProgramme_HasNoIssuer_AndAsksTheSender()
    {
        var data = PortfolioDataFixture.Empty with
        {
            Frame = PortfolioDataFixture.Frame with
            {
                InstitutionName = null,
                ProgrammeName = null,
                Programme = new PortfolioProgramme(PortfolioProgrammeState.None, null),
                ProgrammeStartDate = null
            }
        };
        var page = Flat(PdfTextLayer.Pages(await RenderAsync(data))[0]);

        page.Should().StartWith("PORTFOLIO Lerato Molefe No training programme is on record for Lerato Molefe.");
        page.Should().Contain("Programme None on record");
        page.Should().NotContain("Unknown Institution").And.NotContain("Unknown Programme").And.NotContain("Issued by");
        page.Should().Contain("Wombat’s Verify page names people by their user ids, not by name. Ask the person who sent you this file whose they are.");
    }

    [Fact]
    public async Task TheRunningHeader_IsOnEveryPageButTheFirst()
    {
        var pages = PdfTextLayer.Pages(await RenderAsync(PortfolioDataFixture.Empty)).Select(Flat).ToList();

        pages.Should().HaveCountGreaterThan(1);
        pages[0].Should().NotContain("Lerato Molefe · Portfolio · Kgosi Kgari Teaching Hospital");
        foreach (var page in pages.Skip(1))
        {
            page.Should().StartWith("Lerato Molefe · Portfolio · Kgosi Kgari Teaching Hospital Activities 2023-01-15 to 2026-11-29");
        }
    }

    [Fact]
    public async Task TheFooter_NamesVerify_OnEveryPage()
    {
        var pages = PdfTextLayer.Pages(await RenderAsync(PortfolioDataFixture.Empty)).Select(Flat).ToList();

        for (var i = 0; i < pages.Count; i++)
        {
            pages[i].Should().Contain($"Page {i + 1} of {pages.Count} · Check this file at https://wombat.rcl.co.za/portfolio/verify with its SHA-256 Wombat");
        }
    }

    [Fact]
    public async Task AnEmptyBaseUrl_NamesThePage_T22()
    {
        var data = PortfolioDataFixture.Empty with { Frame = PortfolioDataFixture.Frame with { BaseUrl = null } };
        var page = Flat(PdfTextLayer.Pages(await RenderAsync(data))[0]);

        page.Should().Contain("Page 1 of 2 · Check this file at Wombat’s Verify portfolio export page (/portfolio/verify) with its SHA-256");
        page.Should().Contain("enter it at Wombat’s Verify portfolio export page (/portfolio/verify).");
    }

    /// <summary>
    /// cdN9: a long base URL wraps the footer's left part to two lines, only before "Check" or after a "/". Read from the
    /// SVG render, whose text elements carry each line's baseline (one element per span per line).
    /// </summary>
    [Fact]
    public void ALongBaseUrl_WrapsOnlyBeforeCheck_OrAfterASlash()
    {
        const string longUrl = "https://wombat-training-portal.very-long-subdomain.example-health-department.gov.za/apps/wombat/production";
        var data = PortfolioDataFixture.Empty with { Frame = PortfolioDataFixture.Frame with { BaseUrl = longUrl } };
        var texts = XDocument.Parse(PortfolioPdfService.ComposeDocument(data).GenerateSvg().First())
            .Descendants(Svg + "text")
            .ToList();
        var footer = texts.First(text => Span(text).StartsWith("Page ", StringComparison.Ordinal)).Attribute("transform")!.Value;
        var lines = texts
            .Where(text => text.Attribute("transform")!.Value == footer)
            .GroupBy(text => FirstNumber(text.Attribute("y")!.Value))
            .OrderBy(line => line.Key)
            .Select(line => string.Concat(line.OrderBy(text => FirstNumber(text.Attribute("x")!.Value)).Select(Span)))
            .ToList();

        Whitespace().Replace(string.Concat(lines), string.Empty).Should().Be(
            Whitespace().Replace($"Page 1 of 2 · Check this file at {longUrl}/portfolio/verify with its SHA-256", string.Empty));
        lines.Should().HaveCountGreaterThan(1, "guard: the address is long enough to wrap");
        for (var i = 0; i < lines.Count - 1; i++)
        {
            (lines[i].EndsWith('/') || lines[i + 1].StartsWith("Check", StringComparison.Ordinal)).Should().BeTrue(
                "the footer breaks only before \"Check\" or after a \"/\"; it broke between \"{0}\" and \"{1}\"", lines[i], lines[i + 1]);
        }
    }

    [Fact]
    public async Task TheMetadata_IsTitledAndEnZa_AndTheBytesRepeat()
    {
        var pdf = await PdfAssert.SameBytes(() => RenderAsync(PortfolioDataFixture.Empty));

        PdfAssert.Title(pdf).Should().Be("Lerato Molefe · Portfolio · Kgosi Kgari Teaching Hospital");
        PdfAssert.Lang(pdf).Should().Be("en-ZA");
        PdfAssert.FontsAre(pdf);
        PdfAssert.NoGuid(PdfTextLayer.Pages(pdf));
    }

    /// <summary>dsS1: "Checking this file" that cannot fit under the contents moves, whole, to the top of page 2.</summary>
    [Fact]
    public async Task ACheckingBoxThatCannotFit_MovesWhole_ToPageTwo()
    {
        var name = string.Concat(Enumerable.Repeat("Abcdefghij", 10)) + " " + string.Concat(Enumerable.Repeat("Klmnopqrst", 10));
        var data = PortfolioDataFixture.Empty with { Frame = PortfolioDataFixture.Frame with { TraineeName = name } };
        var pages = PdfTextLayer.Pages(await RenderAsync(data)).Select(Flat).ToList();

        pages[0].Should().NotContain("Checking this file");
        pages[1].Should().Contain("Checking this file");
        pages[1].IndexOf("Checking this file", StringComparison.Ordinal).Should().BeLessThan(
            pages[1].IndexOf("1 · Statements of Awarded Responsibility", StringComparison.Ordinal), "section 1 begins under the box");
    }

    internal static Task<byte[]> RenderAsync(PortfolioData data)
        => QuestPdfRenderer.GeneratePdfAsync(PortfolioPdfService.ComposeDocument(data), CancellationToken.None);

    /// <summary>A page's text as one line, its blocks joined by a space.</summary>
    internal static string Flat(string page) => Whitespace().Replace(page, " ").Trim();

    /// <summary>
    /// Each part follows the one before it. Spaces are ignored: the text layer joins a line's spans with a space ("SHA256 ,"),
    /// so the words and their order are what is compared.
    /// </summary>
    private static void InOrder(string text, params string[] parts)
    {
        text = Whitespace().Replace(text, string.Empty);
        var at = 0;
        foreach (var raw in parts)
        {
            var part = Whitespace().Replace(raw, string.Empty);
            var found = text.IndexOf(part, at, StringComparison.Ordinal);
            found.Should().BeGreaterThanOrEqualTo(0, "\"{0}\" follows what came before it; the page read: {1}", raw, text);
            at = found + part.Length;
        }
    }

    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

    /// <summary>A span's text without the SVG writer's indentation (its own spaces kept).</summary>
    private static string Span(XElement text) => text.Value.Trim('\n', '\r', '\t');

    private static double FirstNumber(string list)
        => double.Parse(list.Split(',')[0].Trim(), System.Globalization.CultureInfo.InvariantCulture);

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
