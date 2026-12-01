using Wombat.Domain.Activities.Workflow;

namespace Wombat.Web.Components.Shared.Activities;

/// <summary>
/// What a draft says about the move that files it (T348; C2): "Not submitted yet. It is in nobody's inbox until you submit
/// it." for a type whose author submits it to someone, "Not logged yet. Nothing happens to it until you log it." for a
/// type whose author's move finishes it (the teaching log). The one source for Log an activity's help line and Draft saved
/// result, the activity page's status card and result, and the draft lines of My activities and Needs you, so they
/// cannot disagree.
/// </summary>
/// <param name="MoveKey">The author's move out of the initial state (<c>ActivityTypeShapes.AuthorMove</c>): "submit", "log".</param>
/// <param name="NobodyActsNext">Whether nobody acts on it once that move is made (<see cref="FilingWords.NobodyActsNext" />).</param>
public sealed record DraftWords(string MoveKey, bool NobodyActsNext)
{
    /// <summary>The words for a type whose move is not known: Submit, to someone (the words before T348).</summary>
    public static readonly DraftWords Submit = new("submit", false);

    /// <summary>The words for a move by its key, or <see cref="Submit" /> when there is none.</summary>
    public static DraftWords For(string? moveKey, bool nobodyActsNext)
        => string.IsNullOrWhiteSpace(moveKey) ? Submit : new DraftWords(moveKey, nobodyActsNext);

    /// <summary>The move as an instruction: "submit it", "log it", "sign it off", "record the discussion".</summary>
    public string Imperative => WorkflowTransition.ImperativeFor(MoveKey) ?? "submit it";

    /// <summary>"Not submitted yet.", "Not logged yet."</summary>
    public string NotYet => $"Not {Participle} yet.";

    /// <summary>"It has not been submitted.", "It has not been logged." (the Draft saved result's title).</summary>
    public string HasNotBeen => $"It has not been {Participle}.";

    /// <summary>"It is in nobody's inbox until you submit it.", "Nothing happens to it until you log it."</summary>
    public string UntilYou => $"{Lead} until you {Imperative}.";

    /// <summary>"It is in nobody's inbox until Sipho Ndlovu submits it.", for a draft someone else holds.</summary>
    public string Until(string name) => $"{Lead} until {name} {ThirdPerson}.";

    private string Lead => NobodyActsNext ? "Nothing happens to it" : "It is in nobody's inbox";

    // The move's words: the verb, then "it" and a particle, or "the" and an object (WorkflowTransition.ImperativeFor).
    private string[] Words => Imperative.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    /// <summary>"submitted", "logged", "signed off", "recorded" (the object dropped: "Not recorded yet.").</summary>
    public string Participle
    {
        get
        {
            var words = Words;
            var particle = words.Length == 3 && words[1] == "it" ? " " + words[2] : string.Empty;
            return PastParticiple(words[0]) + particle;
        }
    }

    // "submits it", "logs it", "signs it off", "records the discussion".
    private string ThirdPerson
    {
        get
        {
            var words = Words;
            return string.Join(" ", words.Skip(1).Prepend(ThirdPersonOf(words[0])));
        }
    }

    // The verbs whose last consonant doubles, as FilingWords' -ing form keeps them.
    private static readonly HashSet<string> DoublesItsLastConsonant = new(StringComparer.Ordinal)
    {
        "submit", "log", "cancel", "refer", "prefer", "defer", "confer", "transfer", "admit", "commit", "permit", "omit",
        "emit", "regret", "stop", "drop", "plan", "flag", "tag", "ship", "equip"
    };

    // The irregular verbs a builder is likely to name a move by; the DSL declares no words for a move, only its key, so
    // the participle is formed here. A verb outside this table and irregular takes the regular -ed: the limit DESIGN.md
    // states for the -ing form too.
    private static readonly Dictionary<string, string> Irregular = new(StringComparer.Ordinal)
    {
        ["send"] = "sent", ["write"] = "written", ["set"] = "set", ["put"] = "put", ["make"] = "made", ["take"] = "taken",
        ["give"] = "given", ["do"] = "done", ["hold"] = "held", ["bring"] = "brought", ["keep"] = "kept", ["read"] = "read",
        ["get"] = "got", ["run"] = "run", ["begin"] = "begun", ["see"] = "seen", ["hand"] = "handed", ["file"] = "filed",
        ["lodge"] = "lodged", ["have"] = "had", ["say"] = "said", ["pay"] = "paid", ["lay"] = "laid", ["shut"] = "shut",
        ["upload"] = "uploaded", ["undertake"] = "undertaken", ["rewrite"] = "rewritten", ["resend"] = "resent",
        ["reset"] = "reset", ["choose"] = "chosen", ["show"] = "shown", ["tell"] = "told", ["find"] = "found"
    };

    private static string PastParticiple(string verb)
        => verb switch
        {
            _ when Irregular.TryGetValue(verb, out var irregular) => irregular,
            _ when DoublesItsLastConsonant.Contains(verb) => verb + verb[^1] + "ed",
            _ when verb.EndsWith('e') => verb + "d",
            _ when verb.Length > 1 && verb.EndsWith('y') && !"aeiou".Contains(verb[^2]) => verb[..^1] + "ied",
            _ => verb + "ed"
        };

    private static string ThirdPersonOf(string verb)
        => verb switch
        {
            _ when verb.EndsWith("ss", StringComparison.Ordinal) || verb.EndsWith("sh", StringComparison.Ordinal) ||
                   verb.EndsWith("ch", StringComparison.Ordinal) || verb.EndsWith('x') || verb.EndsWith('z') ||
                   verb.EndsWith('o') => verb + "es",
            _ when verb.Length > 1 && verb.EndsWith('y') && !"aeiou".Contains(verb[^2]) => verb[..^1] + "ies",
            _ when verb == "have" => "has",
            _ => verb + "s"
        };
}
