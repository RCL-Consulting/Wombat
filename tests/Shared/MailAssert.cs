using System.Net;
using System.Text.RegularExpressions;
using FluentAssertions;
using Wombat.Application.Common.Email;

namespace Wombat.Tests.Shared;

/// <summary>
/// What every mail's test asserts of the shell (T403, flow 19, build-contracts § 0): Spec § 8's fixed parts, the eight
/// colours only and each inline, nothing loaded; the text twin carrying the HTML's every sentence and link; the links
/// absolute; no free text anywhere. Linked into the four test projects that render a mail.
/// </summary>
internal static partial class MailAssert
{
    /// <summary>The sentences the HTML holds and the twin does not: the wordmark and the action's two leads.</summary>
    private static readonly string[] HtmlOnly =
    [
        "Wombat",
        "If the button does not open, copy this link into your browser:",
        "Or copy your link into your browser:"
    ];

    /// <summary>The HTML's fixed parts (Spec § 8), its colours (§ 9) and what it never holds (S3, S4).</summary>
    public static void Shell(EmailMessage mail)
    {
        ArgumentNullException.ThrowIfNull(mail);
        var html = mail.HtmlBody;

        html.Should().StartWith("<!doctype html>\n<html lang=\"en\" dir=\"ltr\">", "the shell's document opens so (Spec § 8)");
        html.Should().Contain("<meta charset=\"utf-8\">")
            .And.Contain("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
            .And.Contain("<meta name=\"color-scheme\" content=\"light\">")
            .And.Contain("<meta name=\"supported-color-schemes\" content=\"light\">")
            .And.Contain("<meta name=\"format-detection\" content=\"telephone=no, date=no, address=no, email=no\">");
        Decode(Match(html, "<title>(.*?)</title>")).Should().Be(mail.Subject, "the title is the subject");

        StyleBlocks().Matches(html).Should().HaveCount(1, "the shell has one <style>");
        var style = StyleBlocks().Match(html).Groups[1].Value;
        style.Should().Contain("body{margin:0;background-color:#FFFFFF}").And.Contain("a{color:#0B5CAB}")
            .And.Contain("@media (max-width:480px)")
            .And.Contain("[data-ogsb] .w-bg{").And.Contain("[data-ogsc] .w-t{").And.Contain("[data-ogsc] .w-m{")
            .And.Contain("[data-ogsc] .w-a{").And.Contain("[data-ogsc] .w-wm{").And.Contain("[data-ogsb] .w-btn{")
            .And.Contain("[data-ogsc] .w-btn-a{")
            .And.NotContain(":hover", "no a:hover (dsN1)");

        html.Should().Contain("<div style=\"display:none;max-height:0;overflow:hidden;font-size:1px;line-height:1px;color:#FFFFFF;opacity:0\">",
            "the preheader is first in the body and hidden (N1)");
        Regex.Matches(html, "&zwnj;&nbsp;").Should().HaveCount(60, "the preheader is padded with 60 pairs (N1)");
        html.Should().Contain("class=\"w-bg\" lang=\"en\" dir=\"ltr\" width=\"100%\" bgcolor=\"#FFFFFF\"", "the outer table (S1)")
            .And.Contain("<!--[if mso]>", "the Outlook ghost table (S1)")
            .And.Contain("width=\"600\" style=\"width:100%;max-width:600px;border-collapse:collapse\"", "the frame (S1)")
            .And.Contain(">Wombat</span>", "the wordmark is text (Q2)");

        foreach (Match colour in HexColour().Matches(html))
        {
            EmailPalette.All.Should().Contain(colour.Value.ToUpperInvariant(), "a mail prints only the eight literals (Spec § 9)");
        }

        foreach (Match element in ClassedElement().Matches(html))
        {
            var (tag, classes, styleAttribute) = (element.Groups["tag"].Value, element.Groups["class"].Value, element.Groups["style"].Value);
            foreach (var name in classes.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var property = name switch
                {
                    "w-t" or "w-m" or "w-a" or "w-wm" or "w-btn-a" => "color:",
                    "w-btn" or "w-bg" => "background-color:",
                    _ => null
                };
                if (property is not null)
                {
                    styleAttribute.Should().Contain(property, $"<{tag} class=\"{classes}\"> carries its colour inline (X03, X04)");
                }
            }
        }

        html.Should().NotContainAny(["<img", "<script", "@font-face", "<link", "href=\"#\""], "a mail loads nothing (S3, S4)");
        TableMargin().IsMatch(html).Should().BeFalse("no table carries a margin (S4)");

        Decode(Strip(LastParagraph(html))).Should().Be("Replies to this address are not read.", "the footer's last line (T2)");
        mail.TextBody.Should().Contain("\n--\n", "the text twin's footer opens with -- (N5)")
            .And.EndWith("Replies to this address are not read.\n")
            .And.NotContain("\r", "the twin's lines end in \\n")
            .And.NotContain("-- \n", "-- has no trailing space");
    }

    /// <summary>
    /// The text twin carries every sentence of the HTML in the same order, and every link as a URL on its own line (S11).
    /// The preheader, the wordmark and the action's two leads are the HTML's alone.
    /// </summary>
    public static void TwinsAgree(EmailMessage mail)
    {
        ArgumentNullException.ThrowIfNull(mail);
        var text = Collapse(mail.TextBody);
        var at = 0;
        foreach (var sentence in Sentences(mail.HtmlBody))
        {
            var found = text.IndexOf(sentence, at, StringComparison.Ordinal);
            found.Should().BeGreaterThanOrEqualTo(0, $"the text twin holds \"{sentence}\" after what came before it");
            at = found + sentence.Length;
        }

        var lines = mail.TextBody.Split('\n').Select(line => line.Trim()).ToHashSet(StringComparer.Ordinal);
        foreach (var href in Hrefs(mail.HtmlBody))
        {
            lines.Should().Contain(href, "every link is written out on its own line in the text twin");
        }
    }

    /// <summary>Every link in both bodies is absolute on <paramref name="baseUrl" /> (T17).</summary>
    public static void LinksAbsolute(EmailMessage mail, string baseUrl)
    {
        ArgumentNullException.ThrowIfNull(mail);
        var root = baseUrl.TrimEnd('/') + "/";
        foreach (var href in Hrefs(mail.HtmlBody))
        {
            href.Should().StartWith(root, "every link is absolute on the configured base URL");
        }

        foreach (var line in mail.TextBody.Split('\n').Select(line => line.Trim()).Where(line => line.Contains("://", StringComparison.Ordinal)))
        {
            line.Should().StartWith(root, "every URL in the text twin is absolute on the configured base URL");
        }
    }

    /// <summary>None of <paramref name="freeTexts" /> is in the subject, the preheader or either body (T101, D58).</summary>
    public static void HoldsNone(EmailMessage mail, params string[] freeTexts)
    {
        ArgumentNullException.ThrowIfNull(mail);
        var decoded = Decode(Strip(mail.HtmlBody));
        foreach (var freeText in freeTexts.Where(value => !string.IsNullOrWhiteSpace(value)))
        {
            mail.Subject.Should().NotContain(freeText, "a mail holds no free text");
            Preheader(mail.HtmlBody).Should().NotContain(freeText, "a mail holds no free text");
            mail.HtmlBody.Should().NotContain(freeText, "a mail holds no free text");
            decoded.Should().NotContain(freeText, "a mail holds no free text");
            mail.TextBody.Should().NotContain(freeText, "a mail holds no free text");
        }
    }

    /// <summary>The HTML with its &lt;style&gt; removed, as a client that strips it shows it (X03, X04).</summary>
    public static string WithoutStyle(string html) => StyleElements().Replace(html, string.Empty);

    /// <summary>The preheader's sentence, its padding and markup removed.</summary>
    public static string Preheader(string html)
    {
        var inner = Match(html, "<div style=\"display:none;[^\"]*\">(.*?)</div>");
        return Decode(Strip(inner.Replace("&zwnj;", string.Empty, StringComparison.Ordinal)
            .Replace("&nbsp;", string.Empty, StringComparison.Ordinal))).Trim();
    }

    /// <summary>The HTML's visible sentences, in order: each block's text split after a full stop, colon, or line break.</summary>
    private static IEnumerable<string> Sentences(string html)
    {
        var body = Match(html, "<body[^>]*>(.*)</body>");
        body = HiddenDiv().Replace(body, string.Empty);
        body = Comment().Replace(body, string.Empty);
        body = Regex.Replace(body, "<br>|</p>|</li>|</h1>|</h2>|</td>", "\n");
        foreach (var block in Decode(Strip(body)).Split('\n'))
        {
            foreach (var sentence in SentenceBreak().Split(Collapse(block)))
            {
                var trimmed = sentence.Trim();
                if (trimmed.Length > 0 && !HtmlOnly.Contains(trimmed, StringComparer.Ordinal))
                {
                    yield return trimmed;
                }
            }
        }
    }

    private static IEnumerable<string> Hrefs(string html)
        => HrefAttribute().Matches(html).Select(match => WebUtility.HtmlDecode(match.Groups[1].Value));

    private static string LastParagraph(string html) => PElement().Matches(html).Last().Groups[1].Value;

    private static string Match(string input, string pattern)
    {
        var match = Regex.Match(input, pattern, RegexOptions.Singleline);
        match.Success.Should().BeTrue($"the mail holds {pattern}");
        return match.Groups[1].Value;
    }

    private static string Strip(string html) => Regex.Replace(html, "<[^>]+>", string.Empty);

    private static string Decode(string html) => WebUtility.HtmlDecode(html).Replace(' ', ' ');

    private static string Collapse(string text) => Regex.Replace(text, @"\s+", " ").Trim();

    [GeneratedRegex("<style>(.*?)</style>", RegexOptions.Singleline)]
    private static partial Regex StyleBlocks();

    [GeneratedRegex(@"\s*<style>.*?</style>\s*", RegexOptions.Singleline)]
    private static partial Regex StyleElements();

    [GeneratedRegex("(?<!&)#[0-9A-Fa-f]{6}\\b|(?<!&)#[0-9A-Fa-f]{3}\\b")]
    private static partial Regex HexColour();

    [GeneratedRegex("<(?<tag>[a-z0-9]+)[^>]*?class=\"(?<class>[^\"]*)\"[^>]*?style=\"(?<style>[^\"]*)\"")]
    private static partial Regex ClassedElement();

    [GeneratedRegex("<table[^>]*style=\"[^\"]*margin")]
    private static partial Regex TableMargin();

    [GeneratedRegex("<div style=\"display:none;[^\"]*\">.*?</div>", RegexOptions.Singleline)]
    private static partial Regex HiddenDiv();

    [GeneratedRegex("<!--.*?-->", RegexOptions.Singleline)]
    private static partial Regex Comment();

    [GeneratedRegex(@"(?<=[.:])\s+")]
    private static partial Regex SentenceBreak();

    [GeneratedRegex("href=\"([^\"]*)\"")]
    private static partial Regex HrefAttribute();

    [GeneratedRegex("<p[^>]*>(.*?)</p>", RegexOptions.Singleline)]
    private static partial Regex PElement();
}
