using FluentAssertions;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T405 (flow 20, lane A): the pairs R3-G02, G03 and G05 show for the sheets of sections 1, 2 and 5 (P02, P03, P10), each
/// at Spec-2 § 8's ratio in colour and in grey, the 0.75 pt hairline included (build-plan B6, whatever a G board shows).
/// </summary>
public sealed partial class PdfPaletteTests
{
    /// <summary>Spec-2 § 8's "Which pairs each R3-G board shows", for lane A's boards; "address" is the text colour (Q14).</summary>
    public static TheoryData<string, string, string, string, double, double> RecordSectionPairs()
    {
        var pairs = new Dictionary<string, (string Foreground, string Background, double Colour, double Grey)>
        {
            ["text"] = (PdfPalette.Text, PdfPalette.Surface, 12.63, 12.63),
            ["text on band"] = (PdfPalette.Text, PdfPalette.HeaderBand, 11.36, 11.39),
            ["muted"] = (PdfPalette.Muted, PdfPalette.Surface, 5.09, 5.10),
            ["primary"] = (PdfPalette.Primary, PdfPalette.Surface, 10.98, 11.20),
            ["address"] = (PdfPalette.Text, PdfPalette.Surface, 12.63, 12.63),
            ["input-border"] = (PdfPalette.InputBorder, PdfPalette.Surface, 3.80, 3.84),
            ["0.5 pt rule"] = (PdfPalette.InputBorder, PdfPalette.Surface, 3.80, 3.84),
            ["rule"] = (PdfPalette.InputBorder, PdfPalette.Surface, 3.80, 3.84),
            ["hairline"] = (PdfPalette.Hairline, PdfPalette.Surface, 1.30, 1.31),
        };
        var boards = new Dictionary<string, string[]>
        {
            ["R3-G02"] = ["text", "text on band", "muted", "primary", "address", "0.5 pt rule", "hairline"],
            ["R3-G03"] = ["text", "muted", "primary", "address", "input-border", "rule", "hairline"],
            ["R3-G05"] = ["text", "text on band", "muted", "primary", "address", "rule", "hairline"],
        };

        var data = new TheoryData<string, string, string, string, double, double>();
        foreach (var (board, names) in boards)
        {
            foreach (var name in names)
            {
                var (foreground, background, colour, grey) = pairs[name];
                data.Add(board, name, foreground, background, colour, grey);
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(RecordSectionPairs))]
    public void TheRecordSectionsBoards_EachPair_HoldsItsContrast(
        string board, string pair, string foreground, string background, double colour, double grey)
    {
        Math.Round(Contrast(foreground, background), 2).Should().Be(colour, "{0}'s {1} pair in colour", board, pair);
        Math.Round(Contrast(Grey(foreground), Grey(background)), 2).Should().Be(grey, "{0}'s {1} pair in grey", board, pair);
    }
}
