using System.Text;
using System.Text.RegularExpressions;
using FluentAssertions;
using QuestPDF.Fluent;
using Wombat.Infrastructure.Reporting;
using static Wombat.Infrastructure.Tests.Reporting.RecordSectionsStory;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T406: every Wombat PDF claims PDF/UA-1 and is tagged to match. The portfolio and the summary: no fault
/// <see cref="PdfTextLayer.PdfUaFaults" /> can see; the name is the one H1, each section a Sect under its H2, the contents a
/// TOC of links, the tables' header cells TH; the running header, the footer and the "(continued)" repeats artifacts. The id
/// QuestPDF makes afresh each render is replaced with one derived from the content, so the same data still gives the
/// same bytes (T078). veraPDF is the full check (the PDF baseline); this holds the part the build can break.
/// </summary>
[Collection(QuestPdfRenderingCollection.Name)]
public sealed partial class PdfUaTests
{
    static PdfUaTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    private static async Task<byte[]> MolefesWholeRecordAsync()
    {
        await using var db = Db();
        CommitteeSectionTests.MolefeReviews(db); // its STARs too
        var data = await LoadAsync(db, Molefe);
        return await PdfAssert.SameBytes(() => PdfFrameTests.RenderAsync(data with
        {
            Msf = new MsfSectionData([MsfSectionTests.MolefeCampaign()])
        }));
    }

    [Fact]
    public async Task DrMolefesPortfolio_ClaimsPdfUa1_AndHasNoFaultTheReaderCanSee()
    {
        var pdf = await MolefesWholeRecordAsync();

        PdfTextLayer.PdfUaFaults(pdf).Should().BeEmpty();
        Encoding.UTF8.GetString(pdf).Should().Contain("<pdfuaid:part>1</pdfuaid:part>");
    }

    [Fact]
    public async Task DrMolefesPortfolio_IsOutlinedByItsHeadings()
    {
        var structure = PdfTextLayer.Structure(await MolefesWholeRecordAsync());
        var headings = structure.Where(node => Regex.IsMatch(node.Type, "^H[1-6]$")).ToList();

        headings.Where(node => node.Type == "H1").Select(node => node.Alt).Should().Equal("Lerato Molefe");
        headings[0].Type.Should().Be("H1", "the name opens the outline");
        headings.Where(node => node.Type == "H2").Select(node => node.Alt).Should().Equal(
            "Contents",
            "Checking this file",
            "1 · Statements of Awarded Responsibility",
            "2 · Committee decisions",
            "3 · Progress per EPA",
            "4 · Activities",
            "5 · Multi-Source Feedback",
            "6 · Audit trail");
        headings.Should().NotContain(node => node.Alt != null && node.Alt.Contains("(continued)", StringComparison.Ordinal),
            "a heading repeated atop a later page is an artifact");
        structure.Count(node => node.Type == "Sect").Should().Be(6, "each section is a Sect");
    }

    [Fact]
    public async Task TheContents_IsATocOfLinks_EachSayingWhereItGoes()
    {
        var structure = PdfTextLayer.Structure(await PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty));

        structure.Count(node => node.Type == "TOC").Should().Be(1);
        structure.Count(node => node.Type == "TOCI").Should().Be(6);
        structure.Where(node => node.Type == "Link").Select(node => node.Alt).Should().Equal(
            "Go to section 1, Statements of Awarded Responsibility (STARs)",
            "Go to section 2, Committee decisions",
            "Go to section 3, Progress per EPA",
            "Go to section 4, Activities",
            "Go to section 5, Multi-Source Feedback",
            "Go to section 6, Audit trail");
    }

    [Fact]
    public async Task EveryTable_NamesItsColumns_OrItsRows()
    {
        var structure = PdfTextLayer.Structure(await MolefesWholeRecordAsync());

        // The facts on the title page (rows), the STARs' two tables (7 and 6 columns), and on each certificate-like field
        // table its labels: every Table but a kept row's (a one-row table inside its row's cell) holds a TH.
        var tables = structure.Select((node, index) => (node, index)).Where(pair => pair.node.Type == "Table").ToList();
        var outer = tables.Where(pair => structure[pair.index - 1].Type != "TD").ToList();
        outer.Should().NotBeEmpty();
        foreach (var (table, index) in outer)
        {
            var inside = structure.Skip(index + 1).TakeWhile(node => node.Depth > table.Depth);
            inside.Should().Contain(node => node.Type == "TH", "a table at depth {0} names its columns or rows", table.Depth);
        }

        structure.Count(node => node.Type == "TH").Should().BeGreaterThanOrEqualTo(4 + 7 + 6, "the facts' rows and the STARs' columns");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TheEmptyPortfolio_AndTheSummary_HaveNoFault(bool summary)
    {
        var data = summary
            ? PortfolioDataFixture.Empty with
            {
                Frame = PortfolioDataFixture.Frame with { DataExportRequest = PortfolioDataFixture.SummaryRequest }
            }
            : PortfolioDataFixture.Empty;

        var pdf = await PdfAssert.SameBytes(() => PdfFrameTests.RenderAsync(data));

        PdfTextLayer.PdfUaFaults(pdf).Should().BeEmpty();
    }

    [Fact]
    public async Task TheId_IsDerivedFromTheContent_NotMadeAfresh()
    {
        var pdf = await PdfAssert.SameBytes(() => PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty));
        var other = await PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty with
        {
            Frame = PortfolioDataFixture.Frame with { TraineeName = "Anele Dlamini" }
        });

        var id = TrailerId(pdf);
        id.Should().NotBe(new string('0', 32));
        id[12].Should().Be('8', "an RFC 9562 version 8 (custom) UUID");
        TrailerId(other).Should().NotBe(id, "another file has another id");
        var uuid = $"uuid:{id[..8]}-{id[8..12]}-{id[12..16]}-{id[16..20]}-{id[20..]}".ToLowerInvariant();
        Regex.Matches(Encoding.Latin1.GetString(pdf), Regex.Escape(uuid)).Count
            .Should().Be(2, "the XMP's DocumentID and InstanceID carry the same id");
    }

    [Fact]
    public void TheReader_SeesTheFaults_ItIsThereToCatch()
    {
        // Guard: a page drawn without tags (an image with no alternative text, a link with none, a heading that skips a
        // level, a header that is not an artifact) is faulted, so an empty list above means something.
        const string Square = "<svg xmlns='http://www.w3.org/2000/svg' width='10' height='10'><rect width='10' height='10'/></svg>";
        var tagged = Document.Create(container => container.Page(page =>
        {
            page.Content().Column(column =>
            {
                column.Item().SemanticHeading1().Text("Title");
                column.Item().SemanticHeading3().Text("A skipped level");
                column.Item().Width(10).Svg(Square);
                column.Item().Hyperlink("https://example.org").Text("A link");
            });
        })).WithMetadata(PdfMetadata.For("T", "T")).WithSettings(PdfMetadata.Settings).GeneratePdf();
        var untagged = Document.Create(container => container.Page(page => page.Content().Text("Untagged")))
            .WithMetadata(PdfMetadata.For("T", "T")).GeneratePdf();

        PdfTextLayer.PdfUaFaults(tagged).Should().Contain(
        [
            "An H3 follows an H1: a level is skipped.",
            "page 1: 1 painting operators outside any marked content.",
            "A link on page 1 has no /StructParent.",
            "A link on page 1 has no /Contents.",
        ]);
        PdfTextLayer.PdfUaFaults(untagged).Should().Contain("The catalog has no /StructTreeRoot.");
    }

    [Fact]
    public void TheId_IsTheSame_WhetherTheWriterWroteItAsHexOrAsALiteral()
    {
        // Skia writes the trailer's id as whichever string form is shorter (about one render in seventy, a literal).
        byte[] id = [0x79, 0x38, 0x87, 0x46, 0x28, 0xC0, 0x3B, 0x6E, 0xBB, 0x62, 0x3D, 0x29, 0xDF, 0x5C, 0x78, 0x27];
        var hex = $"<{Convert.ToHexString(id)}>";
        var literal = "(" + string.Concat(id.Select(b => b switch
        {
            (byte)'(' or (byte)')' or (byte)'\\' => $"\\{(char)b}",
            >= 0x20 and < 0x7F => ((char)b).ToString(),
            _ => $"\\{Convert.ToString(b, 8).PadLeft(3, '0')}"
        })) + ")";
        var hexId = Convert.ToHexString(id);
        var uuid = $"{hexId[..8]}-{hexId[8..12]}-{hexId[12..16]}-{hexId[16..20]}-{hexId[20..]}".ToLowerInvariant();

        byte[] Pdf(string written) => Encoding.Latin1.GetBytes(
            "%PDF-1.7\n1 0 obj\n<</Type /Metadata /Length 120>>stream\n" +
            $"<xmpMM:DocumentID>uuid:{uuid}</xmpMM:DocumentID><xmpMM:InstanceID>uuid:{uuid}</xmpMM:InstanceID>" +
            "\nendstream\nendobj\nxref\n0 2\n0000000000 65535 f \n0000000009 00000 n \n" +
            $"trailer\n<</Size 2\n/ID [{written} {written}]>>\nstartxref\n200\n%%EOF\n");

        var fromHex = PdfIdentifier.MakeContentDerived(Pdf(hex));
        var fromLiteral = PdfIdentifier.MakeContentDerived(Pdf(literal));

        literal.Should().Contain("\\(").And.Contain("\\\\", "guard: the literal holds escapes");
        fromLiteral.Should().Equal(fromHex);
        Encoding.Latin1.GetString(fromHex).Should().NotContain(uuid).And.NotContain(hexId);
    }

    [Fact]
    public void AFileWithNoId_IsLeftAlone_AndAnIdWithNoXmpTwin_IsRefused()
    {
        // Untagged, QuestPDF writes no id, so there is nothing random to replace.
        var none = Encoding.Latin1.GetBytes("%PDF-1.7\nxref\n0 1\n0000000000 65535 f \ntrailer\n<</Size 1>>\n%%EOF\n");
        PdfIdentifier.MakeContentDerived(none).Should().Equal(none);

        // An id the XMP does not repeat is a writer this code does not know: refused, never shipped as it is.
        var lone = Encoding.Latin1.GetBytes(
            "%PDF-1.7\nxref\n0 1\n0000000000 65535 f \ntrailer\n<</Size 1 /ID [<00112233445566778899AABBCCDDEEFF> " +
            "<00112233445566778899AABBCCDDEEFF>]>>\n%%EOF\n");
        var act = () => PdfIdentifier.MakeContentDerived(lone);
        act.Should().Throw<InvalidDataException>().WithMessage("*0 times as a UUID*");
    }

    private static string TrailerId(byte[] pdf)
        => Regex.Match(Encoding.Latin1.GetString(pdf), @"/ID\s*\[\s*<([0-9A-F]{32})>").Groups[1].Value;
}
