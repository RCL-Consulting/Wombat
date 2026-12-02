namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// The workflow editor's own words (flow 21, T420, lane C): the States and Moves tables, the state's and the move's
/// editors, the "Fill with" chips, the derived diagram and the reader's "States, as saved" (boards R3-D01 to D22, R2-D19,
/// R3-G03; R3-0-spec-2's NEW rows). The refusals' words are § 0's (<see cref="ActivityTypeEditWords" />); a word no board
/// draws is listed in <c>build-lane-c-notes.md</c>.
/// </summary>
public static class WorkflowEditorWords
{
    // ---- the tab ----

    public const string StartLabel = "A new activity starts in";

    public const string ChooseAState = "Choose a state";

    /// <summary>A start or a To naming a state the workflow does not declare, kept chosen and refused (R3-D10).</summary>
    public static string NotAState(string key) => $"{key} (not a state)";

    public const string StatesHeading = "States";

    public const string StatesCaption = "States";

    public const string MovesHeading = "Moves";

    public const string MovesCaption = "Moves";

    public const string StateColumn = "State";

    public const string KindColumn = "Kind";

    public const string WhoMayWriteColumn = "Who may write the form in it";

    public const string FieldsRequiredColumn = "Fields required";

    public const string ActionsColumn = "Actions";

    public const string KindStart = "Where a new one starts";

    public const string KindFinal = "Final";

    public const string KindStartAndFinal = "Where a new one starts, Final";

    /// <summary>An empty cell (a state neither the start nor final; a move requiring no field).</summary>
    public const string None = "—";

    /// <summary>R3-D17: the Moves table with no move.</summary>
    public const string NoMoves = "No moves: an activity of this type is finished when it is filed.";

    public const string AddState = "Add state";

    public const string AddMove = "Add move";

    /// <summary>T19: Add state's label.</summary>
    public const string NewStateLabel = "New state";

    // The row actions' words ("Edit", "Done", "Delete" and their names, "Edit state Draft", "Done with move Log") are
    // written in the markup, so RowActionMarkupTests reads each name as built from its visible label and its row.

    // ---- who may write, who moves it ----

    /// <summary>T8, T20: the usual writers of a state, <c>subject|creator</c>.</summary>
    public const string UsualWriters = "The registrar, or whoever filed it (the usual).";

    public const string NobodyFinal = "Nobody: it is final.";

    public const string NobodyNoMoveLeaves = "Nobody: no move leaves it.";

    /// <summary>The usual mover, <c>subject|creator</c>, in words (ActorRuleWords' own).</summary>
    public const string UsualMoverWords = "The registrar, or whoever filed it";

    public const string RegistrarWords = "The registrar";

    public static string PersonNames(string label) => $"The person {label} names";

    // ---- a state's editor ----

    public static string StateHeading(string state) => $"State {state}";

    public const string KeyLabel = "Key";

    public const string LabelLabel = "Label";

    public const string StateKeyHelp = "Changing it changes it in every move that names it.";

    public const string FinalLabel = "Final";

    public const string FinalHelp =
        "The activity is finished when it arrives here, and its credit, if any, is given then. Nobody writes the form in a final state.";

    /// <summary>A2 (S5): ticking Final on a state that holds a rule, until the next change.</summary>
    public static string FinalCleared(string rule)
        => $"Final removes its rule, {rule}: nobody writes the form in a final state. Untick Final before you save to keep it.";

    public const string StateWhoLabel = "Who may write the form in this state";

    /// <summary>
    /// T418's grammar help with its last sentence replaced for a state (R3-0-spec-2: "the state help sentence replaces
    /// T418's last sentence for a state"; R3-D03, D08).
    /// </summary>
    public static readonly string StateWhoHelp = GrammarHelp + " Each section's and field's own rule still applies: a person must meet both.";

    // ---- a move's editor ----

    public static string MoveHeading(string move) => $"Move {move}";

    /// <summary>R3-D04: a move's name on the activity page is made from its key (T352 item 4: no label input).</summary>
    public static string MoveKeyHelp(string key, string label) => $"Its name on the activity page is made from its key: {key} reads '{label}'.";

    public const string FromLabel = "From";

    public const string FromHelp = "A final state is not offered: nothing moves on from it.";

    /// <summary>NEW (R3-D17's note: "its editor's From would list no state, and say so in its line").</summary>
    public const string FromNoneOffered = "Every state is final, so this move can leave none: nothing moves on from a final state.";

    /// <summary>R3-D21: a ticked From that is final, kept ticked and refused.</summary>
    public static string FinalTicked(string state) => $"{state} (final)";

    public const string ToLabel = "To";

    public const string MoveWhoLabel = "Who moves it";

    /// <summary>Q19 (S29): T418's grammar help ending at "… + for both."; the state's last sentence is untrue for a move.</summary>
    public static readonly string MoveWhoHelp = GrammarHelp;

    public const string FillWith = "Fill with";

    public static string FillAria(string words) => $"Fill Who moves it with: {words}";

    /// <summary>T6: what a chip replaced, until the next change.</summary>
    public static string Replaced(string text) => $"It replaced: {text}.";

    public const string ChecksLegend = "How much of the form it checks";

    public const string NoteLabel = "A note is required";

    public const string FieldsRequiredLegend = "Fields required";

    public const string FieldsRequiredHelp = "Each must be filled in before this move is made.";

    /// <summary>R3-D12: a required field the form no longer holds, kept ticked and refused.</summary>
    public static string NotInForm(string key) => $"{key} (not in the form)";

    /// <summary>NEW (build-s0-notes § 7.7): a key the editor's ids cannot hold.</summary>
    public const string KeyNotPlain = "Use only letters, digits and _ in a key.";

    // ---- the diagram ----

    public const string DiagramHeading = "Drawn from the tables";

    public const string DiagramCaption =
        "Drawn by Wombat from the states and moves above, and never saved. The tables are the same workflow in words.";

    public const string StartTag = "start";

    public const string FinalTag = "final";

    public const string ApartTag = "no move reaches it";

    /// <summary>S24: the SVG's own name, "Workflow: Draft to Logged or Cancelled"; procedure_log's "Logged to Logged".</summary>
    public static string DiagramName(string start, IReadOnlyList<string> ends)
        => ends.Count == 0 ? $"Workflow: {start}" : $"Workflow: {start} to {JoinOr(ends)}";

    // ---- Edit as JSON ----

    /// <summary>
    /// NEW (build-s0-notes § 7.6): Edit as JSON while a Who does not read as a rule; the JSON would not hold the edit.
    /// </summary>
    public const string JsonWaitsForWho = "Edit as JSON opens once every Who above reads as a rule: mend the one refused first.";

    // ---- the reader ----

    /// <summary>T20 (R2-D19): a reader's states table, above "Moves, as saved".</summary>
    public const string StatesAsSavedCaption = "States, as saved";

    // ---- Publish (T11) ----

    /// <summary>
    /// T11 (R3-G02): a state the draft removes. The board names the version ("stay on version 1"); the lane's Publish lines
    /// are not given it, and the pinned line under them names it (NEW form).
    /// </summary>
    public static string StateRemoved(string state)
        => $"State '{state}' will be removed. Activities already filed stay on their version, in the state they are in.";

    public static string MoveRemoved(string move) => $"Move '{move}' will be removed.";

    /// <summary>NEW: a move whose From, To, Who, checks, note or fields required the draft changes, saying which.</summary>
    public static string MoveChanged(string move, IReadOnlyList<string> what)
        => $"Move '{move}' will change {ActivityTypeEditWords.JoinAnd(what)}.";

    public const string ChangesFrom = "the states it leaves";

    public const string ChangesTo = "where it goes";

    public const string ChangesWho = "who moves it";

    public const string ChangesChecks = "how much of the form it checks";

    public const string ChangesNote = "whether it asks for a note";

    public const string ChangesFields = "the fields it requires";

    /// <summary>"A", "A or B", "A, B or C".</summary>
    public static string JoinOr(IReadOnlyList<string> items) => items.Count switch
    {
        0 => string.Empty,
        1 => items[0],
        _ => $"{string.Join(", ", items.Take(items.Count - 1))} or {items[^1]}"
    };

    /// <summary>T418's help without its last sentence ("The workflow's state can narrow it further.").</summary>
    private static string GrammarHelp
    {
        get
        {
            const string last = " The workflow's state can narrow it further.";
            var help = ActivityTypeEditWords.EditableByHelp;
            return help.EndsWith(last, StringComparison.Ordinal) ? help[..^last.Length] : help;
        }
    }
}
