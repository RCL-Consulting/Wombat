using System.Text;
using System.Text.RegularExpressions;

namespace Wombat.Application.Common.Email.Templates;

/// <summary>
/// The shell every mail is rendered in (T403, flow 19, Spec § 8–10): <see cref="Render" /> turns an
/// <see cref="EmailDocument" /> into the HTML and its text twin. Every template renders through it.
/// </summary>
internal static partial class EmailTemplateBase
{
    // ─── The shell (T403) ─────────────────────────────────────────────────────────

    /// <summary>The last line of every mail (Q3: a no-reply sender, no Reply-To).</summary>
    internal const string RepliesNotRead = "Replies to this address are not read.";

    /// <summary>The written-out link under a button (Spec § 8).</summary>
    internal const string ButtonFallback = "If the button does not open, copy this link into your browser:";

    /// <summary>The copy box's lead, for a link that works once (the pick, from round 1's C).</summary>
    internal const string CopyBoxLead = "Or copy your link into your browser:";

    /// <summary>The opt-out's label, linked to My data rights (N2, K10).</summary>
    internal const string OptOutLinkLabel = "My data rights";

    /// <summary>What the opt-out sentence says after "On My data rights" (N2, K10, K24): curly quotes, as the boards draw them.</summary>
    internal const string OptOutRest =
        ", under Reminder emails, tick “Stop the regular reminder emails” and press Save. That also stops the " +
        "other regular reminder emails.";

    /// <summary>How many "&amp;zwnj;&amp;nbsp;" pairs pad the preheader, so a client shows nothing of the body after it (N1).</summary>
    internal const int PreheaderPadPairs = 60;

    /// <summary>Q4: the body stack on every text element; named, never loaded.</summary>
    internal const string BodyFont =
        "font-family:'Source Sans 3','Segoe UI',system-ui,-apple-system,Roboto,Helvetica,Arial,sans-serif";

    private const string WordmarkFont = "font-family:Fraunces,Georgia,'Times New Roman',serif";
    private const string MonoFont = "font-family:Consolas,'Courier New',monospace";

    private const string Presentation = "role=\"presentation\" cellpadding=\"0\" cellspacing=\"0\" border=\"0\"";
    private const string FullWidth = Presentation + " width=\"100%\" style=\"width:100%;border-collapse:collapse\"";

    private static readonly string Paragraph =
        $"<p class=\"w-t\" style=\"margin:0 0 16px 0;{BodyFont};font-size:16px;line-height:1.5;color:{EmailPalette.Text};word-break:break-word\">";

    private static readonly string FactLine =
        $"<p class=\"w-t\" style=\"margin:0 0 4px 0;{BodyFont};font-size:16px;line-height:1.5;color:{EmailPalette.Text};word-break:break-word\">";

    private static readonly string MutedLine =
        $"<p class=\"w-m\" style=\"margin:0 0 8px 0;{BodyFont};font-size:14px;line-height:1.5;color:{EmailPalette.Muted};word-break:break-word\">";

    private static readonly string ListItem =
        $"<li class=\"w-t\" style=\"margin:0 0 8px 0;{BodyFont};font-size:16px;line-height:1.5;color:{EmailPalette.Text};word-break:break-word\">";

    private static readonly string Hairline =
        $"<table {FullWidth}><tr><td style=\"border-top:1px solid {EmailPalette.Hairline};height:1px;line-height:1px;font-size:1px;mso-line-height-rule:exactly\">&nbsp;</td></tr></table>";

    /// <summary>
    /// One &lt;style&gt;: the ground and the link colour, the 480 px query (16 px sides, the button full width) and
    /// Outlook.com's seven dark-mode overrides (Spec § 9, dsS3), each repeating a colour already inline. No a:hover (dsN1).
    /// </summary>
    internal static readonly string Style =
        $"body{{margin:0;background-color:{EmailPalette.Ground}}}a{{color:{EmailPalette.Link}}}" +
        "@media (max-width:480px){.w-pad{padding-left:16px !important;padding-right:16px !important}" +
        ".w-btn-t{width:100% !important}.w-btn-a{display:block !important;text-align:center !important}}" +
        $"[data-ogsb] .w-bg{{background-color:{EmailPalette.Ground} !important}}" +
        $"[data-ogsc] .w-t{{color:{EmailPalette.Text} !important}}" +
        $"[data-ogsc] .w-m{{color:{EmailPalette.Muted} !important}}" +
        $"[data-ogsc] .w-a{{color:{EmailPalette.Link} !important}}" +
        $"[data-ogsc] .w-wm{{color:{EmailPalette.Wordmark} !important}}" +
        $"[data-ogsb] .w-btn{{background-color:{EmailPalette.Button} !important}}" +
        $"[data-ogsc] .w-btn-a{{color:{EmailPalette.Ground} !important}}";

    /// <summary>
    /// Renders <paramref name="document" /> (T403, Spec § 8): the HTML in the shell's parts and order, and the text twin by
    /// its rules (S11, N5). Every value is HTML-encoded; every ISO day and "HH:mm SAST" time is kept in one unbreakable span.
    /// </summary>
    internal static EmailBodies Render(EmailDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentException.ThrowIfNullOrWhiteSpace(document.Subject);
        ArgumentException.ThrowIfNullOrWhiteSpace(document.Preheader);
        ArgumentException.ThrowIfNullOrWhiteSpace(document.Heading);
        ArgumentNullException.ThrowIfNull(document.Body);
        ArgumentNullException.ThrowIfNull(document.AfterAction);
        ArgumentNullException.ThrowIfNull(document.Footer);
        ArgumentNullException.ThrowIfNull(document.Footer.Why);

        return new EmailBodies(RenderHtml(document), RenderText(document));
    }

    // ─── The HTML ────────────────────────────────────────────────────────────────

    private static string RenderHtml(EmailDocument document)
    {
        var html = new StringBuilder();
        html.Append("<!doctype html>\n<html lang=\"en\" dir=\"ltr\">\n<head>\n<meta charset=\"utf-8\">\n")
            .Append("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">\n")
            .Append("<title>").Append(Encode(document.Subject)).Append("</title>\n")
            .Append("<meta name=\"color-scheme\" content=\"light\">\n")
            .Append("<meta name=\"supported-color-schemes\" content=\"light\">\n")
            .Append("<meta name=\"format-detection\" content=\"telephone=no, date=no, address=no, email=no\">\n")
            .Append("<style>\n").Append(Style).Append("\n</style>\n</head>\n")
            .Append("<body style=\"margin:0;background-color:").Append(EmailPalette.Ground).Append("\">");

        // The preheader, first in the body and hidden (N1).
        html.Append("<div style=\"display:none;max-height:0;overflow:hidden;font-size:1px;line-height:1px;color:")
            .Append(EmailPalette.Ground).Append(";opacity:0\">")
            .Append(Text(document.Preheader));
        for (var pair = 0; pair < PreheaderPadPairs; pair++)
        {
            html.Append("&zwnj;&nbsp;");
        }

        html.Append("</div>");

        // The outer table, the Outlook ghost table of 600, and the frame (S1).
        html.Append("<table ").Append(Presentation)
            .Append(" class=\"w-bg\" lang=\"en\" dir=\"ltr\" width=\"100%\" bgcolor=\"").Append(EmailPalette.Ground)
            .Append("\" style=\"width:100%;background-color:").Append(EmailPalette.Ground).Append(";border-collapse:collapse\">")
            .Append("<tr><td align=\"center\" style=\"padding:0\">")
            .Append("<!--[if mso]><table ").Append(Presentation).Append(" width=\"600\" align=\"center\"><tr><td><![endif]-->")
            .Append("<table ").Append(Presentation).Append(" width=\"600\" style=\"width:100%;max-width:600px;border-collapse:collapse\">");

        // The header: the wordmark as text, then the hairline (Q1, Q2).
        html.Append("<tr><td class=\"w-pad\" style=\"padding:24px 24px 16px 24px\"><span class=\"w-wm\" style=\"")
            .Append(WordmarkFont).Append(";font-size:24px;line-height:1;font-weight:600;color:").Append(EmailPalette.Wordmark)
            .Append("\">Wombat</span></td></tr>")
            .Append("<tr><td class=\"w-pad\" style=\"padding:0 24px 24px 24px\">").Append(Hairline).Append("</td></tr>");

        // The content: the h1, the greeting, the body, the action, what follows it.
        html.Append("<tr><td class=\"w-pad\" style=\"padding:0 24px\">")
            .Append("<h1 class=\"w-t\" style=\"margin:0;").Append(BodyFont)
            .Append(";font-size:24px;line-height:1.25;font-weight:600;color:").Append(EmailPalette.Text)
            .Append(";word-break:break-word\">").Append(Text(document.Heading)).Append("</h1>")
            .Append(Spacer(16));

        if (!string.IsNullOrWhiteSpace(document.Greeting))
        {
            html.Append(Paragraph).Append(Text(document.Greeting)).Append("</p>");
        }

        foreach (var block in document.Body)
        {
            AppendBlock(html, block);
        }

        if (document.Action is { } action)
        {
            AppendAction(html, action);
        }

        foreach (var block in document.AfterAction)
        {
            AppendBlock(html, block);
        }

        html.Append("</td></tr>");

        // The footer: 24 px above its hairline (the content's last 16 px margin and this cell's 8 px).
        html.Append("<tr><td class=\"w-pad\" style=\"padding:8px 24px 32px 24px\">").Append(Hairline).Append(Spacer(16));
        foreach (var line in FooterLines(document.Footer))
        {
            html.Append(MutedLine).Append(Runs(line.Runs)).Append("</p>");
        }

        html.Append("</td></tr></table><!--[if mso]></td></tr></table><![endif]--></td></tr></table>")
            .Append("</body>\n</html>\n");
        return html.ToString();
    }

    private static void AppendBlock(StringBuilder html, EmailBlock block)
    {
        switch (block)
        {
            case EmailParagraph paragraph:
                html.Append(Paragraph).Append(Runs(paragraph.Runs)).Append("</p>");
                break;

            case EmailFacts facts:
                if (facts.Lines.Count == 0)
                {
                    throw new ArgumentException("A facts block has at least one line; leave it out otherwise.", nameof(block));
                }

                foreach (var fact in facts.Lines)
                {
                    html.Append(FactLine).Append("<span class=\"w-m\" style=\"color:").Append(EmailPalette.Muted).Append("\">")
                        .Append(Text(fact.Label)).Append(":</span> ").Append(Text(fact.Value)).Append("</p>");
                }

                html.Append(Spacer(16));
                break;

            case EmailList list:
                AppendList(html, list);
                break;

            case EmailClosingLink closing:
                html.Append("<table ").Append(FullWidth).Append("><tr><td class=\"w-t\" style=\"padding:12px 0;").Append(BodyFont)
                    .Append(";font-size:16px;line-height:20px;color:").Append(EmailPalette.Text).Append("\">")
                    .Append(Text(closing.Lead))
                    .Append("<a class=\"w-a\" href=\"").Append(Attribute(closing.Url)).Append("\" style=\"color:").Append(EmailPalette.Link)
                    .Append(";text-decoration:underline;font-size:16px;line-height:20px\">").Append(Text(closing.Label))
                    .Append("</a>").Append(Text(closing.Tail)).Append("</td></tr></table>")
                    .Append(Spacer(8));
                break;

            default:
                throw new ArgumentException($"The shell does not render a {block?.GetType().Name ?? "null"} block.", nameof(block));
        }
    }

    private static void AppendList(StringBuilder html, EmailList list)
    {
        if (list.Items.Count == 0)
        {
            throw new ArgumentException("A list has at least one item; an empty list is left out.", nameof(list));
        }

        if (!string.IsNullOrWhiteSpace(list.Heading))
        {
            html.Append("<h2 class=\"w-t\" style=\"margin:8px 0 4px 0;").Append(BodyFont)
                .Append(";font-size:18px;line-height:1.3;font-weight:600;color:").Append(EmailPalette.Text).Append("\">")
                .Append(Text(list.Heading)).Append("</h2>");
        }

        if (!string.IsNullOrWhiteSpace(list.Rule))
        {
            html.Append(MutedLine).Append(Text(list.Rule)).Append("</p>");
        }

        html.Append("<ul style=\"margin:0 0 16px 0;padding:0 0 0 24px\">");
        foreach (var item in list.Items)
        {
            html.Append(ListItem);
            if (item.Url is { } url)
            {
                html.Append(Link(item.Name, url));
                if (!string.IsNullOrWhiteSpace(item.Detail))
                {
                    html.Append("<br>").Append(Text(item.Detail));
                }
            }
            else
            {
                html.Append(Text(ItemLine(item)));
            }

            html.Append("</li>");
        }

        html.Append("</ul>");

        if (list.After is { } after)
        {
            if (after is EmailList)
            {
                throw new ArgumentException("A list closes with a paragraph or a closing link, not another list.", nameof(list));
            }

            AppendBlock(html, after);
        }
    }

    private static void AppendAction(StringBuilder html, EmailAction action)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(action.Label);
        ArgumentException.ThrowIfNullOrWhiteSpace(action.Url);

        // The 44 px cell (12 + 20 + 12), the whole of it the link; no VML (Spec § 8).
        html.Append("<table ").Append(Presentation).Append(" class=\"w-btn-t\" style=\"border-collapse:separate\">")
            .Append("<tr><td class=\"w-btn\" align=\"center\" bgcolor=\"").Append(EmailPalette.Button)
            .Append("\" style=\"background-color:").Append(EmailPalette.Button).Append(";border-radius:6px;padding:12px 24px\">")
            .Append("<a class=\"w-btn-a\" href=\"").Append(Attribute(action.Url))
            .Append("\" style=\"display:block;margin:-12px -24px;padding:12px 24px;").Append(BodyFont)
            .Append(";font-size:16px;font-weight:600;line-height:20px;color:").Append(EmailPalette.Ground)
            .Append(";text-decoration:none;border-radius:6px\">").Append(Text(action.Label)).Append("</a></td></tr></table>");

        if (action.OneTime)
        {
            html.Append("<p class=\"w-t\" style=\"margin:12px 0 4px 0;").Append(BodyFont)
                .Append(";font-size:14px;line-height:1.5;color:").Append(EmailPalette.Text).Append("\">")
                .Append(Encode(CopyBoxLead)).Append("</p>")
                .Append("<table ").Append(Presentation).Append(" class=\"w-bg\" width=\"100%\" bgcolor=\"").Append(EmailPalette.Ground)
                .Append("\" style=\"width:100%;background-color:").Append(EmailPalette.Ground).Append(";border:1px solid ")
                .Append(EmailPalette.CopyBoxEdge).Append(";border-radius:6px;border-collapse:separate\">")
                .Append("<tr><td style=\"padding:10px 12px;").Append(MonoFont)
                .Append(";font-size:14px;line-height:1.5;word-break:break-all\">")
                .Append("<a class=\"w-a\" href=\"").Append(Attribute(action.Url)).Append("\" style=\"").Append(MonoFont)
                .Append(";color:").Append(EmailPalette.Link).Append(";text-decoration:underline;word-break:break-all\">")
                .Append(Encode(action.Url)).Append("</a></td></tr></table>")
                .Append(Spacer(16));
        }
        else
        {
            html.Append("<p class=\"w-m\" style=\"margin:12px 0 16px 0;").Append(BodyFont)
                .Append(";font-size:14px;line-height:1.5;color:").Append(EmailPalette.Muted).Append("\">")
                .Append(Encode(ButtonFallback)).Append(' ')
                .Append("<a class=\"w-a\" href=\"").Append(Attribute(action.Url)).Append("\" style=\"color:").Append(EmailPalette.Link)
                .Append(";text-decoration:underline;word-break:break-all\">").Append(Encode(action.Url)).Append("</a></p>");
        }
    }

    private static string Runs(IReadOnlyList<EmailRun> runs)
    {
        ArgumentNullException.ThrowIfNull(runs);
        var html = new StringBuilder();
        foreach (var run in runs)
        {
            html.Append(run switch
            {
                EmailText text => Text(text.Text),
                EmailNoWrap noWrap => NoWrap(Encode(noWrap.Text)),
                EmailLink link => Link(link.Label, link.Url),
                EmailAddress address => $"<span style=\"word-break:break-all\">{Encode(address.Address)}</span>",
                _ => throw new ArgumentException($"The shell does not render a {run?.GetType().Name ?? "null"} run.", nameof(runs))
            });
        }

        return html.ToString();
    }

    private static string Link(string label, string url)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        return $"<a class=\"w-a\" href=\"{Attribute(url)}\" style=\"color:{EmailPalette.Link};text-decoration:underline\">{Text(label)}</a>";
    }

    private static string Spacer(int height)
        => $"<table {FullWidth}><tr><td style=\"height:{height}px;line-height:{height}px;font-size:{height}px;mso-line-height-rule:exactly\">&nbsp;</td></tr></table>";

    private static string NoWrap(string encoded) => $"<span style=\"white-space:nowrap\">{encoded}</span>";

    /// <summary>Plain text, encoded, with every ISO day and "HH:mm SAST" time in one unbreakable span (Q5).</summary>
    private static string Text(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var html = new StringBuilder();
        var at = 0;
        foreach (Match match in DayOrTime().Matches(value))
        {
            html.Append(Encode(value[at..match.Index])).Append(NoWrap(Encode(match.Value)));
            at = match.Index + match.Length;
        }

        return html.Append(Encode(value[at..])).ToString();
    }

    /// <summary>
    /// Text encoded for an element or a double-quoted attribute: &amp;, &lt;, &gt; and the double quote. Unlike
    /// <see cref="System.Net.WebUtility.HtmlEncode" />, it leaves a straight apostrophe and every non-ASCII letter as it is
    /// ("Anele Dlamini’s", "‹id›"), as the boards print them.
    /// </summary>
    private static string Encode(string value)
        => value.Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal)
            .Replace("\"", "&quot;", StringComparison.Ordinal);

    private static string Attribute(string value) => Encode(value);

    /// <summary>"2026-11-12 at 05:05 SAST", "2026-11-12" or "11:00 SAST", the longest first.</summary>
    [GeneratedRegex(@"\d{4}-\d{2}-\d{2} at \d{2}:\d{2} SAST|\d{4}-\d{2}-\d{2}|\d{2}:\d{2} SAST", RegexOptions.CultureInvariant)]
    private static partial Regex DayOrTime();

    // ─── The text twin ───────────────────────────────────────────────────────────

    private static string RenderText(EmailDocument document)
    {
        // Blocks are separated by one blank line; facts lines, and a list's heading, rule and items, by none (S11, N5).
        var chunks = new List<string> { document.Heading.Trim() };
        if (!string.IsNullOrWhiteSpace(document.Greeting))
        {
            chunks.Add(document.Greeting.Trim());
        }

        chunks.AddRange(document.Body.SelectMany(TextBlocks));
        if (document.Action is { } action)
        {
            chunks.Add($"{action.Label}:\n{action.Url}");
        }

        chunks.AddRange(document.AfterAction.SelectMany(TextBlocks));

        var footer = "--\n" + string.Join("\n\n", FooterLines(document.Footer).Select(TextParagraph));
        chunks.Add(footer);
        return string.Join("\n\n", chunks) + "\n";
    }

    private static IEnumerable<string> TextBlocks(EmailBlock block)
    {
        switch (block)
        {
            case EmailParagraph paragraph:
                yield return TextParagraph(paragraph);
                break;

            case EmailFacts facts:
                yield return string.Join("\n", facts.Lines.Select(fact => $"{fact.Label}: {fact.Value}"));
                break;

            case EmailList list:
                var lines = new List<string>();
                if (!string.IsNullOrWhiteSpace(list.Heading))
                {
                    lines.Add(list.Heading.Trim());
                }

                if (!string.IsNullOrWhiteSpace(list.Rule))
                {
                    lines.Add(list.Rule.Trim());
                }

                foreach (var item in list.Items)
                {
                    lines.Add($"  - {ItemLine(item)}");
                    if (item.Url is { } url)
                    {
                        lines.Add($"    {url}");
                    }
                }

                yield return string.Join("\n", lines);
                if (list.After is { } after)
                {
                    foreach (var chunk in TextBlocks(after))
                    {
                        yield return chunk;
                    }
                }

                break;

            case EmailClosingLink closing:
                yield return closing.IsSentence
                    ? $"{closing.Lead}{closing.Label}{closing.Tail}\n{closing.Url}"
                    : $"{closing.Label}:\n{closing.Url}";
                break;

            default:
                throw new ArgumentException($"The shell does not render a {block?.GetType().Name ?? "null"} block.", nameof(block));
        }
    }

    /// <summary>A paragraph's words, then each inline link's URL on its own line.</summary>
    private static string TextParagraph(EmailParagraph paragraph)
    {
        var words = new StringBuilder();
        var urls = new List<string>();
        foreach (var run in paragraph.Runs)
        {
            switch (run)
            {
                case EmailText text:
                    words.Append(text.Text);
                    break;
                case EmailNoWrap noWrap:
                    words.Append(noWrap.Text);
                    break;
                case EmailAddress address:
                    words.Append(address.Address);
                    break;
                case EmailLink link:
                    words.Append(link.Label);
                    urls.Add(link.Url);
                    break;
                default:
                    throw new ArgumentException($"The shell does not render a {run?.GetType().Name ?? "null"} run.", nameof(paragraph));
            }
        }

        return string.Join("\n", new[] { words.ToString() }.Concat(urls));
    }

    private static string ItemLine(EmailListItem item)
        => string.IsNullOrWhiteSpace(item.Detail) ? item.Name : $"{item.Name}: {item.Detail}";

    /// <summary>The footer's paragraphs in order: why, ask, the opt-out, and "Replies to this address are not read." last.</summary>
    private static IEnumerable<EmailParagraph> FooterLines(EmailFooter footer)
    {
        yield return footer.Why;
        if (footer.Ask is { } ask)
        {
            yield return ask;
        }

        if (!string.IsNullOrWhiteSpace(footer.OptOutUrl))
        {
            yield return EmailParagraph.Of("On ", new EmailLink(OptOutLinkLabel, footer.OptOutUrl), OptOutRest);
        }

        yield return EmailParagraph.Of(RepliesNotRead);
    }
}
