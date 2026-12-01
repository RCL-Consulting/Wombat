using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using FluentAssertions;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T405 (flow 20, Spec-2 § 8; build-plan B6): the PDF's ten colours are app.css's tokens, and every pair the sheets print
/// holds its contrast, in colour (WCAG relative luminance) and in grey (luma 0.299 / 0.587 / 0.114), the 0.75 pt hairline
/// included whatever a G board shows. Nothing under <c>Reporting/</c> names a colour of its own.
/// </summary>
public sealed partial class PdfPaletteTests
{
    public static TheoryData<string, string> Tokens => new()
    {
        { nameof(PdfPalette.Text), "--text-color" },
        { nameof(PdfPalette.Muted), "--muted-text" },
        { nameof(PdfPalette.Primary), "--primary-color" },
        { nameof(PdfPalette.Success), "--success-color" },
        { nameof(PdfPalette.Warning), "--warning-color" },
        { nameof(PdfPalette.Danger), "--danger-color" },
        { nameof(PdfPalette.InputBorder), "--input-border" },
        { nameof(PdfPalette.Hairline), "--border-color" },
        { nameof(PdfPalette.HeaderBand), "--header-bg" },
        { nameof(PdfPalette.Surface), "--surface-color" },
    };

    [Theory]
    [MemberData(nameof(Tokens))]
    public void EachColour_IsItsAppCssToken(string constant, string token)
    {
        var css = File.ReadAllText(Path.Combine(SolutionRoot(), "src", "Wombat.Web", "wwwroot", "app.css"));
        var match = Regex.Match(css, Regex.Escape(token) + @":\s*rgb\((\d+) (\d+) (\d+)\)");
        match.Success.Should().BeTrue("{0} is declared in app.css's :root as rgb(r g b)", token);
        var expected = string.Create(CultureInfo.InvariantCulture,
            $"#{int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture):X2}{int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture):X2}{int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture):X2}");

        Palette()[constant].Should().Be(expected, "PdfPalette.{0} is app.css's {1}", constant, token);
    }

    /// <summary>Spec-2 § 8's table: each pair's ratio in colour and in grey, to two places.</summary>
    [Theory]
    [InlineData(PdfPalette.Text, PdfPalette.Surface, 12.63, 12.63)]
    [InlineData(PdfPalette.Text, PdfPalette.HeaderBand, 11.36, 11.39)]
    [InlineData(PdfPalette.Muted, PdfPalette.Surface, 5.09, 5.10)]
    [InlineData(PdfPalette.Primary, PdfPalette.Surface, 10.98, 11.20)]
    [InlineData(PdfPalette.Success, PdfPalette.Surface, 5.88, 7.69)]
    [InlineData(PdfPalette.Warning, PdfPalette.Surface, 5.77, 6.39)]
    [InlineData(PdfPalette.Danger, PdfPalette.Surface, 5.95, 7.00)]
    [InlineData(PdfPalette.InputBorder, PdfPalette.Surface, 3.80, 3.84)]
    [InlineData(PdfPalette.Hairline, PdfPalette.Surface, 1.30, 1.31)]
    public void EveryPair_HoldsItsContrast_InColourAndInGrey(string foreground, string background, double colour, double grey)
    {
        Math.Round(Contrast(foreground, background), 2).Should().Be(colour);
        Math.Round(Contrast(Grey(foreground), Grey(background)), 2).Should().Be(grey);
    }

    /// <summary>
    /// In grey the three state colours fall within 12 levels of each other (build-plan B8: lumas 83, 95, 89; R3-G11), so
    /// only the words tell the states apart (dsS3); the edge is 130, the lines 51, the header band 243.
    /// </summary>
    [Fact]
    public void InGrey_TheStateColours_AreWithinTwelveLevels()
    {
        Luma(PdfPalette.Success).Should().Be(83);
        Luma(PdfPalette.Warning).Should().Be(95);
        Luma(PdfPalette.Danger).Should().Be(89);
        Luma(PdfPalette.InputBorder).Should().Be(130);
        Luma(PdfPalette.Text).Should().Be(51);
        Luma(PdfPalette.HeaderBand).Should().Be(243);
        new[] { 83, 95, 89 }.Max().Should().BeLessThanOrEqualTo(new[] { 83, 95, 89 }.Min() + 12);
    }

    /// <summary>No file under Reporting/ names a colour but PdfPalette: no QuestPDF <c>Colors.*</c>, no hex literal.</summary>
    [Fact]
    public void NothingUnderReporting_NamesAColour_ButThePalette()
    {
        var reporting = Path.Combine(SolutionRoot(), "src", "Wombat.Infrastructure", "Reporting");
        var offenders = Directory.EnumerateFiles(reporting, "*.cs", SearchOption.AllDirectories)
            .Where(file => !file.EndsWith("PdfPalette.cs", StringComparison.Ordinal))
            .SelectMany(file => File.ReadAllLines(file).Select((line, index) => (file, line, index)))
            .Where(entry => ColourLiteral().IsMatch(entry.line))
            .Select(entry => $"{Path.GetFileName(entry.file)}:{entry.index + 1}: {entry.line.Trim()}")
            .ToList();

        offenders.Should().BeEmpty("every colour goes through PdfPalette (T405, Spec-2 § 8)");
    }

    private static Dictionary<string, string> Palette()
        => typeof(PdfPalette).GetFields(BindingFlags.Public | BindingFlags.Static)
            .ToDictionary(field => field.Name, field => (string)field.GetRawConstantValue()!);

    private static int Luma(string hex)
    {
        var (r, g, b) = Rgb(hex);
        return (int)Math.Round(0.299 * r + 0.587 * g + 0.114 * b, MidpointRounding.AwayFromZero);
    }

    private static string Grey(string hex)
    {
        var y = Luma(hex);
        return string.Create(CultureInfo.InvariantCulture, $"#{y:X2}{y:X2}{y:X2}");
    }

    private static double Contrast(string a, string b)
    {
        var (la, lb) = (Luminance(a), Luminance(b));
        return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
    }

    private static double Luminance(string hex)
    {
        var (r, g, b) = Rgb(hex);
        return 0.2126 * Linear(r) + 0.7152 * Linear(g) + 0.0722 * Linear(b);

        static double Linear(int channel)
        {
            var c = channel / 255.0;
            return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }
    }

    private static (int R, int G, int B) Rgb(string hex)
        => (Convert.ToInt32(hex[1..3], 16), Convert.ToInt32(hex[3..5], 16), Convert.ToInt32(hex[5..7], 16));

    internal static string SolutionRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && directory.GetFiles("Wombat.sln").Length == 0)
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Could not find Wombat.sln from " + AppContext.BaseDirectory);
    }

    [GeneratedRegex(@"\bColors\.|""#[0-9A-Fa-f]{3,8}""")]
    private static partial Regex ColourLiteral();
}
