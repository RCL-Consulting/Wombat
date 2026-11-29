using System.Globalization;
using System.Text.RegularExpressions;
using FluentAssertions;
using Wombat.Application.Common.Email;
using Wombat.Web.Tests.Design;

namespace Wombat.Web.Tests.Email;

/// <summary>
/// T403 (flow 19, Spec § 9): each of a mail's eight colours is the literal value of its design-system token, read from
/// <c>app.css</c>'s <c>:root</c> as <c>ContrastTests</c> reads it, and the pairs a mail prints meet the ratios Spec § 9
/// states. A mail has no stylesheet, so the shell writes the literal; this is what keeps it the token's.
/// </summary>
public sealed partial class EmailPaletteTokensTests
{
    public static TheoryData<string, string> EveryLiteralAndItsToken() => new()
    {
        { EmailPalette.Text, "--text-color" },
        { EmailPalette.Muted, "--muted-text" },
        { EmailPalette.Link, "--link-color" },
        { EmailPalette.Ground, "--on-fill" },
        { EmailPalette.Ground, "--surface-color" },
        { EmailPalette.Button, "--secondary-color" },
        { EmailPalette.Wordmark, "--primary-color" },
        { EmailPalette.CopyBoxEdge, "--input-border" },
        { EmailPalette.Hairline, "--border-color" },
    };

    [Theory]
    [MemberData(nameof(EveryLiteralAndItsToken))]
    public void EachLiteral_IsItsTokensValue(string literal, string token)
        => Hex(Token(token)).Should().Be(literal, $"{literal} is {token} in app.css's :root");

    [Fact]
    public void TheTokensMap_NamesEveryLiteralOnce()
    {
        EmailPalette.All.Should().HaveCount(8).And.OnlyHaveUniqueItems();
        EmailPalette.Tokens.Keys.Should().BeEquivalentTo(EmailPalette.All);
        foreach (var (literal, token) in EmailPalette.Tokens)
        {
            Hex(Token(token)).Should().Be(literal);
        }
    }

    [Theory]
    [InlineData("--text-color", "--surface-color", 12.63)]
    [InlineData("--muted-text", "--surface-color", 5.09)]
    [InlineData("--link-color", "--surface-color", 6.70)]
    [InlineData("--on-fill", "--secondary-color", 4.86)]
    [InlineData("--secondary-color", "--surface-color", 4.86)]
    [InlineData("--primary-color", "--surface-color", 10.98)]
    [InlineData("--input-border", "--surface-color", 3.80)]
    public void ThePairsOfSpec9_AreAtTheirRatios(string foreground, string background, double ratio)
        => Math.Round(Ratio(Token(foreground), Token(background)), 2).Should().Be(ratio);

    private static (int R, int G, int B) Token(string name)
    {
        var root = Stylesheet.AppCss().Root();
        root.Should().ContainKey(name);
        var value = Regex.Replace(root[name], @"/\*.*?\*/", string.Empty).Trim();
        var reference = Regex.Match(value, @"^var\((--[\w-]+)\)$");
        if (reference.Success)
        {
            return Token(reference.Groups[1].Value);
        }

        var rgb = RgbFunction().Match(value);
        rgb.Success.Should().BeTrue($"{name} is an opaque rgb() colour ({value})");
        return (Channel(rgb, 1), Channel(rgb, 2), Channel(rgb, 3));
    }

    private static int Channel(Match match, int group) => int.Parse(match.Groups[group].Value, CultureInfo.InvariantCulture);

    private static string Hex((int R, int G, int B) colour) => $"#{colour.R:X2}{colour.G:X2}{colour.B:X2}";

    private static double Ratio((int R, int G, int B) one, (int R, int G, int B) other)
    {
        var (a, b) = (Luminance(one), Luminance(other));
        return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
    }

    private static double Luminance((int R, int G, int B) colour)
        => (0.2126 * Linear(colour.R)) + (0.7152 * Linear(colour.G)) + (0.0722 * Linear(colour.B));

    private static double Linear(int channel)
    {
        var c = channel / 255.0;
        return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
    }

    [GeneratedRegex(@"^rgb\((\d+)[ ,]+(\d+)[ ,]+(\d+)\)$")]
    private static partial Regex RgbFunction();
}
