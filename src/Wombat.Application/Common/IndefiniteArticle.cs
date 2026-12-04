namespace Wombat.Application.Common;

/// <summary>
/// "a" or "an" before a name, by how it is said: the one rule the emails (build review pages N4) and the activity page
/// (T440) share. A word goes by its first letter ("an audit", "a Mini-CEX", "a case-based discussion"). An initialism,
/// its first word in capitals ("ACAT", "MSF", "DOPS"), or a single letter before a hyphen ("X-ray"), goes by the letter's
/// name: "an ACAT", "an MSF", "an OSCE", "an x-ray review", but "a DOPS", "a KGK". A word such as "Unit" or "Hour" that
/// its first letter misleads is not caught; no seeded type is one.
/// </summary>
public static class IndefiniteArticle
{
    private const string VowelLetters = "AEIOU";

    /// <summary>The letters whose names start with a vowel sound: "an F", "an M", "an X".</summary>
    private const string VowelNamedLetters = "AEFHILMNORSX";

    /// <summary>"a" or "an", without the name.</summary>
    public static string For(string? name)
    {
        var trimmed = (name ?? string.Empty).TrimStart();
        if (trimmed.Length == 0)
        {
            return "a";
        }

        var firstWord = new string(trimmed.TakeWhile(char.IsLetter).ToArray());
        var byLetterName = (firstWord.Length >= 2 && firstWord.All(char.IsUpper))
            || (firstWord.Length == 1 && trimmed.Length > 1 && trimmed[1] == '-');
        var first = char.ToUpperInvariant(trimmed[0]);
        var vowelSound = (byLetterName ? VowelNamedLetters : VowelLetters).Contains(first, StringComparison.Ordinal);
        return vowelSound ? "an" : "a";
    }

    /// <summary>The name after its article: "an ACAT", "a reflective exercise".</summary>
    public static string With(string name) => $"{For(name)} {name}";
}
