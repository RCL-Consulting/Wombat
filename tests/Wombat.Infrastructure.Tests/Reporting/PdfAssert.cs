using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using FluentAssertions;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// What every PDF test asserts the same way (T405, flow 20, contracts § 0.8): two renders give one SHA-256, no page prints a
/// GUID, every font is one of the embedded faces, and the metadata's language and title. Reads the bytes QuestPDF writes
/// (plain objects, no object streams), with no third-party reader, as <see cref="PdfTextLayer" /> does.
/// </summary>
internal static partial class PdfAssert
{
    /// <summary>The PostScript names of the five embedded faces, as a subset's <c>/BaseFont</c> carries them after its tag.</summary>
    public static readonly IReadOnlyList<string> EmbeddedFaces =
    [
        "SourceSans3-Regular",
        "SourceSans3-Semibold",
        "SourceSans3-Bold",
        "SourceCodePro-Regular",
        "Fraunces-9ptSemiBold",
    ];

    /// <summary>Renders twice and asserts one SHA-256 (T078); returns the bytes.</summary>
    public static async Task<byte[]> SameBytes(Func<Task<byte[]>> render)
    {
        ArgumentNullException.ThrowIfNull(render);
        var first = await render();
        var second = await render();
        first.Should().NotBeEmpty();
        Convert.ToHexStringLower(SHA256.HashData(second)).Should().Be(
            Convert.ToHexStringLower(SHA256.HashData(first)), "the same data on the same day gives the same bytes (T078, A1)");
        return first;
    }

    /// <summary>No page's text holds a GUID (a GUID is never printed, build-plan § 5).</summary>
    public static void NoGuid(IEnumerable<string> pages)
    {
        foreach (var (page, index) in pages.Select((page, index) => (page, index)))
        {
            Guid().IsMatch(page).Should().BeFalse("page {0} prints no GUID; it read: {1}", index + 1, page);
        }
    }

    /// <summary>Every font the file uses is one of <paramref name="faces" /> (default: the five embedded faces).</summary>
    public static IReadOnlyList<string> FontsAre(byte[] pdf, IReadOnlyCollection<string>? faces = null)
    {
        faces ??= EmbeddedFaces.ToArray();
        var fonts = BaseFont().Matches(Encoding.Latin1.GetString(pdf))
            .Select(match => match.Groups[1].Value)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        fonts.Should().NotBeEmpty("guard: the fonts are read");
        foreach (var font in fonts)
        {
            var subset = Subset().Match(font);
            subset.Success.Should().BeTrue("{0} is an embedded subset (a six-letter tag, then the face)", font);
            faces.Should().Contain(subset.Groups[1].Value, "a font other than the embedded faces was drawn: {0}", font);
        }

        return fonts.Select(font => Subset().Match(font).Groups[1].Value).Distinct(StringComparer.Ordinal).ToArray();
    }

    /// <summary>The document catalogue's <c>/Lang</c>.</summary>
    public static string? Lang(byte[] pdf) => ReadString(pdf, "Lang");

    /// <summary>The document information's <c>/Title</c>.</summary>
    public static string? Title(byte[] pdf) => ReadString(pdf, "Title");

    private static string? ReadString(byte[] pdf, string key)
    {
        var text = Encoding.Latin1.GetString(pdf);
        var match = Regex.Match(text, $@"/{key}\s*(\((?<literal>[^)]*)\)|<(?<hex>[0-9A-Fa-f]+)>)");
        if (!match.Success)
        {
            return null;
        }

        if (match.Groups["literal"].Success)
        {
            return match.Groups["literal"].Value;
        }

        var hex = match.Groups["hex"].Value;
        var bytes = Enumerable.Range(0, hex.Length / 2)
            .Select(i => byte.Parse(hex.AsSpan(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture))
            .ToArray();
        return bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF
            ? Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2)
            : Encoding.Latin1.GetString(bytes);
    }

    [GeneratedRegex(@"[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}")]
    private static partial Regex Guid();

    [GeneratedRegex(@"/BaseFont\s*/([^\s/<>\[\]()]+)")]
    private static partial Regex BaseFont();

    [GeneratedRegex(@"^[A-Z]{6}\+(.+)$")]
    private static partial Regex Subset();
}
