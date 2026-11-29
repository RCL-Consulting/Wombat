namespace Wombat.Application.Common.Email;

/// <summary>
/// The eight colours a mail may print (T403, flow 19, Spec § 9), each the literal value of a design-system token. A mail
/// has no stylesheet to resolve a token from, so the shell writes the literal; <c>EmailPaletteTokensTests</c> holds each
/// equal to its token in <c>app.css</c>'s <c>:root</c>. The shell (<see cref="Templates.EmailTemplateBase.Render" />)
/// reads these; no template writes a colour.
/// </summary>
public static class EmailPalette
{
    /// <summary>Body text and headings (<c>--text-color</c>).</summary>
    public const string Text = "#333333";

    /// <summary>The footer, a list's rule, a fact's label (<c>--muted-text</c>).</summary>
    public const string Muted = "#686F77";

    /// <summary>Every link (<c>--link-color</c>).</summary>
    public const string Link = "#0B5CAB";

    /// <summary>The ground, and the button's label (<c>--on-fill</c>, <c>--surface-color</c>).</summary>
    public const string Ground = "#FFFFFF";

    /// <summary>The action's button (<c>--secondary-color</c>).</summary>
    public const string Button = "#2D6CDF";

    /// <summary>The "Wombat" wordmark (<c>--primary-color</c>).</summary>
    public const string Wordmark = "#2C3E50";

    /// <summary>The one-time link's copy box edge (<c>--input-border</c>).</summary>
    public const string CopyBoxEdge = "#7B848D";

    /// <summary>The hairlines under the header and above the footer (<c>--border-color</c>).</summary>
    public const string Hairline = "#DEE2E6";

    /// <summary>
    /// Each literal and the token it is (the first token where two share it: <see cref="Ground" /> is <c>--on-fill</c> as
    /// the button's label and <c>--surface-color</c> as the ground, both #FFFFFF).
    /// </summary>
    public static IReadOnlyDictionary<string, string> Tokens { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [Text] = "--text-color",
        [Muted] = "--muted-text",
        [Link] = "--link-color",
        [Ground] = "--on-fill",
        [Button] = "--secondary-color",
        [Wordmark] = "--primary-color",
        [CopyBoxEdge] = "--input-border",
        [Hairline] = "--border-color"
    };

    /// <summary>The eight literals, in the order Spec § 9 lists them.</summary>
    public static IReadOnlyList<string> All { get; } = [Text, Muted, Link, Ground, Button, Wordmark, CopyBoxEdge, Hairline];
}
