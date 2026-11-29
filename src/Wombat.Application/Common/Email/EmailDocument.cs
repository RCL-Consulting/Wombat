namespace Wombat.Application.Common.Email;

/// <summary>
/// A mail as its parts (T403, flow 19, Spec § 8): what a template builds and <see cref="Templates.EmailTemplateBase.Render" />
/// turns into the HTML and its text twin. Every value is plain text: the shell HTML-encodes each one, and keeps every ISO day
/// and "HH:mm SAST" time it finds in one unbreakable span (Q5), so a template never writes markup.
/// </summary>
/// <param name="Subject">The subject; also the HTML's &lt;title&gt;.</param>
/// <param name="Preheader">The inbox's preview line, first and hidden in the body (N1); never in the text twin.</param>
/// <param name="Heading">The one h1, never the subject repeated (T5).</param>
/// <param name="Greeting">"Hi Thandi," where the template takes a first name today (T15); else null.</param>
/// <param name="Body">The blocks above the action.</param>
/// <param name="Action">The one button, or null (the digest, the erasure).</param>
/// <param name="AfterAction">The blocks below the action (the MSF anonymity sentences, the graduation's last line).</param>
/// <param name="Footer">The why sentence, the ask line, the opt-out; "Replies to this address are not read." last.</param>
public sealed record EmailDocument(
    string Subject,
    string Preheader,
    string Heading,
    string? Greeting,
    IReadOnlyList<EmailBlock> Body,
    EmailAction? Action,
    IReadOnlyList<EmailBlock> AfterAction,
    EmailFooter Footer);

/// <summary>A rendered mail: its HTML and its text twin, which carry the same sentences and links.</summary>
public sealed record EmailBodies(string Html, string Text);

/// <summary>One block of a mail's body: a paragraph, facts lines, a list, or a list's closing link.</summary>
public abstract record EmailBlock;

/// <summary>A paragraph of running text.</summary>
public sealed record EmailParagraph(IReadOnlyList<EmailRun> Runs) : EmailBlock
{
    /// <summary>A paragraph of <paramref name="runs" />; a string is a run of text.</summary>
    public static EmailParagraph Of(params EmailRun[] runs) => new(runs);
}

/// <summary>
/// Facts lines (the pick's, from round 1's C): "EPA: PAED-001 — …", "Date observed: 2026-11-02", one line each with no
/// gap between them. The shell writes the colon after the label.
/// </summary>
public sealed record EmailFacts(IReadOnlyList<EmailFact> Lines) : EmailBlock;

/// <param name="Label">"EPA", "Date observed", without its colon.</param>
/// <param name="Value">The value as printed.</param>
public sealed record EmailFact(string Label, string Value);

/// <summary>
/// A list (S8, Spec § 6): an optional h2 and the muted rule under it, the items, then what closes it (a paragraph such as
/// "and 2 more in your Activity inbox.", or an <see cref="EmailClosingLink" />). An empty list is left out by its template;
/// the shell refuses one.
/// </summary>
public sealed record EmailList(string? Heading, string? Rule, IReadOnlyList<EmailListItem> Items, EmailBlock? After) : EmailBlock;

/// <summary>
/// One item. With a <paramref name="Url" />, the name is the link and the detail follows on its own line; without one, the
/// item is "‹Name›: ‹Detail›" (a STAR on the ratification). The text twin writes "  - ‹Name›: ‹Detail›" either way.
/// </summary>
public sealed record EmailListItem(string Name, string? Url, string? Detail);

/// <summary>
/// A list's action, the digest's "Open Programme trainees": a 16 px link in a cell padded 12px 0 (dsS4). With a
/// <see cref="Lead" /> or a <see cref="Tail" />, the cell holds a sentence whose link is the label alone, R3-G03's "and
/// [30 more on Programme trainees]." (T403, the render sweep), and the twin writes the sentence without the action's colon.
/// </summary>
public sealed record EmailClosingLink(string Label, string Url) : EmailBlock
{
    /// <summary>Plain text before the link, inside the cell ("and ").</summary>
    public string? Lead { get; init; }

    /// <summary>Plain text after the link, inside the cell (".").</summary>
    public string? Tail { get; init; }

    /// <summary>Whether the cell holds a sentence around the link rather than the link alone.</summary>
    internal bool IsSentence => !string.IsNullOrEmpty(Lead) || !string.IsNullOrEmpty(Tail);
}

/// <summary>A run of a paragraph.</summary>
public abstract record EmailRun
{
    public static implicit operator EmailRun(string text) => new EmailText(text);
}

/// <summary>Plain text.</summary>
public sealed record EmailText(string Text) : EmailRun;

/// <summary>Text kept on one line: one <c>white-space:nowrap</c> span. Every ISO day and "HH:mm SAST" time is kept so already.</summary>
public sealed record EmailNoWrap(string Text) : EmailRun;

/// <summary>An inline link, underlined; the text twin writes its URL on its own line after the paragraph.</summary>
public sealed record EmailLink(string Label, string Url) : EmailRun;

/// <summary>An email address in running text, which may break anywhere (X01).</summary>
public sealed record EmailAddress(string Address) : EmailRun;

/// <summary>
/// The one action: the button, then the link written out, or, for a link that works once (an invitation, an MSF request,
/// the reset), the copy box (the pick, from round 1's C).
/// </summary>
public sealed record EmailAction(string Label, string Url, bool OneTime);

/// <summary>
/// The footer: why the reader got this mail, whom to ask (null when nobody can be named), and for a periodic mail the
/// opt-out's address (My data rights). "Replies to this address are not read." is always last.
/// </summary>
public sealed record EmailFooter(EmailParagraph Why, EmailParagraph? Ask, string? OptOutUrl);
