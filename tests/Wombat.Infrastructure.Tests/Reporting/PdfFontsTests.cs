using System.Security.Cryptography;
using System.Text;
using FluentAssertions;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T405 (flow 20, M6, Q5, cdS13; contracts § 0.8; W-011): every PDF draws only the five faces, each a file shipped beside
/// the application with its OFL text (never compiled into it), with host fonts off; Lato (QuestPDF's own default) is gone. Adobe's files are pinned to the release's bytes, unchanged,
/// as the site's are (<c>Design/TypographyTests</c>); the Fraunces instance to the bytes
/// <c>design/tools/fraunces_pdf_instance.py</c> cuts from the site's variable font.
/// </summary>
[Collection(QuestPdfRenderingCollection.Name)]
public sealed class PdfFontsTests
{
    /// <summary>Each shipped file's SHA-256 (build-s0-notes.md records each one's source).</summary>
    public static TheoryData<string, string> Files => new()
    {
        { "SourceSans3-Regular.ttf", "4644c81b86ec9caaa76b634889968ed3c4f4f52f054855933acc7c2b21e53b0f" },
        { "SourceSans3-Semibold.ttf", "a3f4f8dcf343a8f24dc61951de93f3ba1558b15cd250ba24af8a40e957081b7d" },
        { "SourceSans3-Bold.ttf", "9214b9d95e4231c609802815c2646c98174e2102d0d37f88978a7f8e71006e6a" },
        { "SourceCodePro-Regular.ttf", "74bd80d3e42a08517cd7e1108ba3d86f2da29ac0f3065be95e0357956ab9db37" },
        { "Fraunces-SemiBold-opsz9.ttf", "4700b011456c772a0c400c9192843d58b3161c95119435abc07253b6b0f969c2" },
    };

    static PdfFontsTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
    }

    [Theory]
    [MemberData(nameof(Files))]
    public void EachFace_ShipsBesideTheApplication_AsItsPinnedBytes(string file, string sha256)
    {
        var path = Path.Combine(PdfFonts.FontDirectory, file);
        File.Exists(path).Should().BeTrue("{0} is copied to Reporting/Fonts in the output", file);
        Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path))).Should().Be(sha256, "the file is the one its source gives, unchanged");
    }

    [Theory]
    [MemberData(nameof(Files))]
    public void NoFace_IsCompiledIntoTheAssembly(string file, string sha256)
    {
        _ = sha256;
        typeof(PdfFonts).Assembly.GetManifestResourceNames()
            .Should().NotContain(name => name.EndsWith(file, StringComparison.Ordinal), "W-011: a face ships beside the application, never in it");
    }

    [Theory]
    [InlineData("OFL-SourceSans3.txt", "with Reserved Font Name 'Source'")]
    [InlineData("OFL-SourceCodePro.txt", "with Reserved Font Name 'Source'")]
    [InlineData("OFL-Fraunces.txt", "The Fraunces Project Authors")]
    public void EachFace_TravelsWithItsLicence(string file, string holder)
    {
        var text = File.ReadAllText(Path.Combine(PdfFonts.FontDirectory, file), Encoding.UTF8);
        text.Should().Contain(holder).And.Contain("SIL Open Font License, Version 1.1");
    }

    [Fact]
    public void EveryFace_NamesALicenceThatShipsBesideIt()
    {
        foreach (var (file, _, licence) in PdfFonts.Faces)
        {
            File.Exists(Path.Combine(PdfFonts.FontDirectory, file)).Should().BeTrue();
            File.Exists(Path.Combine(PdfFonts.FontDirectory, licence)).Should().BeTrue("{0} ships with its licence", file);
        }
    }

    /// <summary>The modified Fraunces instance stays under the OFL, and its notice says so (OFL § 4–5).</summary>
    [Fact]
    public void TheModifiedFraunces_SaysItIsAModifiedVersion_UnderTheOfl()
    {
        var notice = File.ReadAllText(Path.Combine(PdfFonts.FontDirectory, "NOTICE-Fraunces-SemiBold-opsz9.txt"), Encoding.UTF8);
        notice.Should().Contain("Modified Version").And.Contain("remains under the SIL Open Font License 1.1").And.Contain("OFL-Fraunces.txt");
    }

    /// <summary>A face missing from the directory stops startup with a message naming the file and where it was looked for.</summary>
    [Fact]
    public void AMissingFace_FailsClearly_NamingTheFileAndTheDirectory()
    {
        var empty = Path.Combine(Path.GetTempPath(), "wombat-no-fonts-" + Guid.NewGuid().ToString("N"));

        var act = () => PdfFonts.PathOf("SourceSans3-Regular.ttf", empty);

        act.Should().Throw<FileNotFoundException>()
            .WithMessage("*SourceSans3-Regular.ttf is missing from " + empty + "*dotnet publish*");
    }

    [Fact]
    public void TheMark_IsEmbedded_AsWombatsOwn()
        => PdfFonts.MarkSvg.Should().Contain("<svg").And.Contain("aria-label=\"Wombat\"");

    [Fact]
    public void Registering_TurnsHostFontsOff_AndIsIdempotent()
    {
        PdfFonts.EnsureRegistered();
        PdfFonts.EnsureRegistered();

        QuestPDF.Settings.UseEnvironmentFonts.Should().BeFalse("no face is read from the host");
    }

    [Fact]
    public async Task EveryGlyph_IsDrawnFromTheEmbeddedFaces_LatoNone()
    {
        var pdf = await PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty);

        var faces = PdfAssert.FontsAre(pdf);
        faces.Should().Contain(["SourceSans3-Regular", "SourceSans3-Semibold", "SourceSans3-Bold", "SourceCodePro-Regular", "Fraunces-9ptSemiBold"],
            "the title page draws the body in three weights, the commands in mono and the wordmark in Fraunces");
        Encoding.Latin1.GetString(pdf).Should().NotContain("Lato");
    }

    /// <summary>
    /// The Fraunces instance's WONK glyphs (h m n s &amp; ñ) are reached from the cmap, not an always-on substitution, so the
    /// wordmark reads back as "Wombat" (an unmapped "m" read as "Wo+bat").
    /// </summary>
    [Fact]
    public async Task TheWordmark_ReadsBackAsWombat()
    {
        var pages = PdfTextLayer.Pages(await PdfFrameTests.RenderAsync(PortfolioDataFixture.Empty));

        pages.Should().OnlyContain(page => page.TrimEnd().EndsWith("Wombat", StringComparison.Ordinal));
        string.Concat(pages).Should().NotContain("\0").And.NotContain("�");
    }
}
