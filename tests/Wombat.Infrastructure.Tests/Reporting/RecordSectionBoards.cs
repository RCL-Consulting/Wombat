using System.Text.RegularExpressions;
using FluentAssertions;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// Lane A's board reader (T405, flow 20): a board's sheet text from <c>design/flows/20-pdfs/round-3/boards-text.md</c>, and
/// a rendered portfolio's text with its running headers, footers and "(continued)" headings taken out, so a section that
/// runs over a page break reads as one. Both are compared with every space removed: the text layer ends a line at each
/// span and at each wrap, and the board at each block, so the words and their order are what is compared.
/// </summary>
internal static partial class RecordSectionBoards
{
    /// <summary>The sheet lines of <paramref name="board" /> ("R3-P02"), in order, cell separators removed.</summary>
    public static IReadOnlyList<string> Sheet(string board)
    {
        var path = Path.Combine(PdfPaletteTests.SolutionRoot(), "design", "flows", "20-pdfs", "round-3", "boards-text.md");
        var lines = File.ReadAllLines(path);
        var heading = Array.IndexOf(lines, $"## {board}");
        heading.Should().BeGreaterThanOrEqualTo(0, "boards-text.md holds {0}", board);
        var sheet = Array.IndexOf(lines, "### Sheet", heading);
        var open = Array.IndexOf(lines, "```text", sheet);
        var close = Array.IndexOf(lines, "```", open + 1);
        return lines[(open + 1)..close].Select(line => line.Replace(" | ", " ", StringComparison.Ordinal)).ToList();
    }

    /// <summary>
    /// The sheet's lines from the one equal to <paramref name="first" /> up to, and without, the first that starts with
    /// <paramref name="stopAt" /> (or the footer).
    /// </summary>
    public static IReadOnlyList<string> Lines(string board, string first, string? stopAt = null)
    {
        var sheet = Sheet(board);
        var start = sheet.ToList().IndexOf(first);
        start.Should().BeGreaterThanOrEqualTo(0, "{0} has the line \"{1}\"", board, first);
        var end = start + 1;
        while (end < sheet.Count
               && !sheet[end].StartsWith("Page ", StringComparison.Ordinal)
               && (stopAt is null || !sheet[end].StartsWith(stopAt, StringComparison.Ordinal)))
        {
            end++;
        }

        return sheet.Skip(start).Take(end - start).ToList();
    }

    /// <summary>The document's text, every page joined, without its running headers, footers or "(continued)" headings.</summary>
    public static string Body(byte[] pdf, PortfolioFrameData frame)
    {
        var text = Squeeze(string.Concat(PdfTextLayer.Pages(pdf)));
        text = Footer().Replace(text, string.Empty);
        text = text.Replace(Squeeze(RunningHeaderLeft(frame)), string.Empty, StringComparison.Ordinal);
        text = Continued().Replace(text, string.Empty);
        return text;
    }

    /// <summary>
    /// Asserts that <paramref name="expected" />'s lines are, together, a run of <paramref name="body" />, nothing added
    /// and nothing left out between them, and that what follows the run starts with <paramref name="followedBy" />.
    /// </summary>
    public static void HasRun(string body, IEnumerable<string> expected, string followedBy)
    {
        var run = Squeeze(string.Concat(expected));
        var at = body.IndexOf(run, StringComparison.Ordinal);
        if (at < 0)
        {
            // Say where the two part, which is what a reader of the failure needs.
            var common = 0;
            var from = body.IndexOf(run[..Math.Min(20, run.Length)], StringComparison.Ordinal);
            if (from >= 0)
            {
                while (common < run.Length && from + common < body.Length && body[from + common] == run[common])
                {
                    common++;
                }
            }

            var expectedTail = run[common..Math.Min(run.Length, common + 120)];
            var actualTail = from < 0 ? body[..Math.Min(400, body.Length)] : body[(from + common)..Math.Min(body.Length, from + common + 120)];
            at.Should().BeGreaterThanOrEqualTo(0,
                "the board's text is printed as one run; it parts after {0} characters: board \"{1}\", PDF \"{2}\"",
                common, expectedTail, actualTail);
        }

        body[(at + run.Length)..].Should().StartWith(Squeeze(followedBy), "the run ends where the board's does");
    }

    /// <summary>The text with every whitespace character removed.</summary>
    public static string Squeeze(string text) => Whitespace().Replace(text, string.Empty);

    private static string RunningHeaderLeft(PortfolioFrameData frame)
    {
        var right = frame.IsSummary
            ? "Every activity on record"
            : frame.FromDate is { } from && frame.ToDate is { } to
                ? $"Activities {from:yyyy-MM-dd} to {to:yyyy-MM-dd}"
                : string.Empty;
        var kind = frame.IsSummary ? "Portfolio · data export" : "Portfolio";
        return $"{frame.TraineeName} · {kind} · {frame.InstitutionName}{right}";
    }

    [GeneratedRegex(@"Page\d+of\d+·Checkthisfileat.*?withitsSHA-256Wombat")]
    private static partial Regex Footer();

    [GeneratedRegex(@"\d·[^·()]+?\(continued\)")]
    private static partial Regex Continued();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
