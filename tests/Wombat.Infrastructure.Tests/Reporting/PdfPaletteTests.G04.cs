using FluentAssertions;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T405 lane B: R3-G04, the greyscale of an activity page (R3-P07). Every pair the sheet prints, at the board's ratios in
/// colour and in grey: text pairs at 4.5:1 or more, the card edge and the rules at 3:1 or more, the 0.75 pt header and
/// footer hairlines as Spec-2 § 8 lists them (build-plan B6).
/// </summary>
public sealed partial class PdfPaletteTests
{
    [Theory]
    [InlineData(PdfPalette.Text, 12.63, 12.63, 4.5)]          // body, card fields, the bold section and field labels
    [InlineData(PdfPalette.Muted, 5.09, 5.10, 4.5)]           // the running header, the footer
    [InlineData(PdfPalette.Primary, 10.98, 11.20, 4.5)]       // h2 and "Wombat"
    [InlineData(PdfPalette.InputBorder, 3.80, 3.84, 3.0)]     // the card edge and the evidence lines' rule (Q15)
    [InlineData(PdfPalette.Hairline, 1.30, 1.31, 1.0)]        // the running header's and the footer's hairlines only
    public void G04_EveryPairOnAnActivityPage_HoldsItsContrast(string foreground, double colour, double grey, double floor)
    {
        Math.Round(Contrast(foreground, PdfPalette.Surface), 2).Should().Be(colour);
        Math.Round(Contrast(Grey(foreground), Grey(PdfPalette.Surface)), 2).Should().Be(grey);
        Contrast(Grey(foreground), Grey(PdfPalette.Surface)).Should().BeGreaterThanOrEqualTo(floor);
    }
}
