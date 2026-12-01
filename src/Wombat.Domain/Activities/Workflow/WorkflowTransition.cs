using System.Globalization;

namespace Wombat.Domain.Activities.Workflow;

public sealed record WorkflowTransition(
    string Key,
    IReadOnlyList<string> From,
    string To,
    ActorRule Actor,
    bool RequiresNote,
    IReadOnlyList<string> RequiresFields,
    TransitionValidation Validation)
{
    /// <summary>
    /// The name a person sees for a move: its key split into words at '_' and '-', in sentence case, so <c>sign_off</c> is
    /// "Sign off" and <c>record_discussion</c> "Record discussion". A key that is nothing but separators is named as it is.
    /// </summary>
    /// <remarks>
    /// The DSL declares no label for a transition, so its button on the activity's page is named from the key, and a
    /// refusal of the move names it by the same text (T189), and so does the activity's history once it is made
    /// (<see cref="Workflow.TransitionLabel" />, T220). This is the one implementation of all three. Sentence case, as
    /// every other label in the product is (T350, round 1 E1): the first word capitalised and every later word in lower
    /// case, but a word the key writes with a capital that is not merely its first letter is kept as written, as title
    /// case kept it: an acronym ("MSF"), a mixed-case word ("PDFs") and a lone capital ("A" in <c>return_to_A</c>, "Return
    /// to A"; T352, R6). Runs of separators are one gap, so no label has a double space. Invariant culture, so the name
    /// does not depend on the server's locale.
    /// </remarks>
    public static string LabelFor(string transitionKey)
    {
        var words = transitionKey.Split(['-', '_', ' '], StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
        {
            return transitionKey;
        }

        var sentence = string.Join(" ", words.Select(word => KeptAsWritten(word) ? word : word.ToLowerInvariant()));
        return char.ToUpperInvariant(sentence[0]) + sentence[1..];
    }

    // A word the sentence case keeps as written (T350; T352, R6): a lone capital, a capital after the word's first letter
    // ("PDFs", "MSF"), or every letter a capital ("A1").
    private static bool KeptAsWritten(string word)
        => (word.Length == 1 && char.IsUpper(word[0])) ||
           word.Skip(1).Any(char.IsUpper) ||
           (word.Any(char.IsLetter) && word.All(character => !char.IsLetter(character) || char.IsUpper(character)));

    /// <summary>
    /// A move as an instruction about the activity, in lower case, for running text: "complete it", "decline it", "return
    /// it", "record the discussion", "sign it off". The page joins them: "Complete it, or decline it with a note …"
    /// (T342). Null for a key that is nothing but separators.
    /// </summary>
    /// <remarks>
    /// Built from the key's words, as <see cref="LabelFor" /> is, since the DSL declares no words for a move. A one-word
    /// key is a verb and takes "it". A longer key is a verb and what it acts on: "it" goes between a verb and its particle
    /// (<c>sign_off</c>: "sign it off"), and any other object is the activity's own, "the discussion"
    /// (<c>record_discussion</c>), so no phrase reads "record discussion it". Invariant culture, as the label.
    /// </remarks>
    public static string? ImperativeFor(string transitionKey)
    {
        ArgumentNullException.ThrowIfNull(transitionKey);

        var words = transitionKey
            .Split(['-', '_', ' '], StringSplitOptions.RemoveEmptyEntries)
            .Select(word => word.ToLower(CultureInfo.InvariantCulture))
            .ToList();

        return words.Count switch
        {
            0 => null,
            1 => $"{words[0]} it",
            _ when words.Count == 2 && Particles.Contains(words[1]) => $"{words[0]} it {words[1]}",
            _ => $"{words[0]} the {string.Join(" ", words.Skip(1))}"
        };
    }

    // The particles a two-word move key ends in, where "it" goes before them: "sign it off", "hand it back".
    private static readonly HashSet<string> Particles =
        new(["off", "on", "up", "back", "out", "down", "in", "over", "away"], StringComparer.Ordinal);
}
