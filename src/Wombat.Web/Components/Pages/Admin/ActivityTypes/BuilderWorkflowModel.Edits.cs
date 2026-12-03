using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// Lane C's edits of the workflow model (flow 21, T420, Q7, Q8): the one editor open (N12), Add state and Add move (T19),
/// a state key renamed in the start and every From and To (T9), Final clearing and restoring a state's rule (A2, S5), the
/// "Fill with" chips (Q7, T6), and the ids each state's and move's editor takes (<see cref="BuilderIds" />), so the
/// refusals the page places (<see cref="BuilderRefusal" />) land on what the editor renders.
/// </summary>
/// <remarks>
/// What the editor shows between two changes (the open editor, the chip's "It replaced", Final's line) is held here, by
/// the item's reference, since the page reads the model afresh from the JSON after a save or after Edit as JSON closes:
/// either one closes every editor, as the boards draw (R3-D07, R3-D13).
/// </remarks>
public sealed partial class BuilderWorkflowModel
{
    /// <summary>The state or move whose editor is open in place, or null (one at a time, N12).</summary>
    public object? OpenItem { get; set; }

    /// <summary>A move whose Who a chip replaced, and the text it replaced (T6), until the next change.</summary>
    public BuilderMoveModel? ReplacedOn { get; private set; }

    public string? ReplacedText { get; private set; }

    /// <summary>The state whose rule ticking Final just removed (A2), until the next change.</summary>
    public BuilderStateModel? FinalClearedOn { get; private set; }

    /// <summary>Clears what is said only until the next change (T6's "It replaced", A2's line under Final).</summary>
    public void Touch()
    {
        ReplacedOn = null;
        ReplacedText = null;
        FinalClearedOn = null;
    }

    /// <summary>T19: a new state, "New state" keyed <c>state_‹n›</c> (the next free number), not final, its editor open.</summary>
    public BuilderStateModel AddState()
    {
        Touch();
        var state = new BuilderStateModel
        {
            Key = NextKey("state", States.Select(existing => existing.Key)),
            Label = WorkflowEditorWords.NewStateLabel
        };
        States.Add(state);
        _deletedLabels.Remove(state.Key);
        OpenItem = state;
        return state;
    }

    /// <summary>T19: a new move keyed <c>move_‹n›</c>, leaving no state and going nowhere yet, its Who the usual, open.</summary>
    public BuilderMoveModel AddMove()
    {
        Touch();
        var move = new BuilderMoveModel { Key = NextKey("move", Moves.Select(existing => existing.Key)) };
        Moves.Add(move);
        OpenItem = move;
        return move;
    }

    /// <summary>
    /// Q8: Delete asks nothing; a state a move still names is refused at the save, at the move (refusal 4, placed by the page
    /// before sending: <see cref="NamedStateProblems" />), so nothing here rewrites a move. The state's label is kept, so the
    /// refusal names it as the author knew it (T427).
    /// </summary>
    public void Delete(object item)
    {
        Touch();
        if (item is BuilderStateModel state)
        {
            States.Remove(state);

            // The key its references hold: its key, or the one a blank or taken key left them under (T427 review).
            var referenced = _lastKeys.TryGetValue(state, out var last) ? last : state.Key.Trim();
            _lastKeys.Remove(state);
            if (referenced.Length > 0)
            {
                _deletedLabels[referenced] = NameOf(state);
            }
        }
        else if (item is BuilderMoveModel move)
        {
            Moves.Remove(move);
        }

        if (ReferenceEquals(OpenItem, item))
        {
            OpenItem = null;
        }
    }

    /// <summary>
    /// T9: a state's key changed renames it in the start and in every move's From and To that named the old key. Nothing
    /// filed changes (N5): activities keep their version, which keeps the old key.
    /// </summary>
    public void RenameState(BuilderStateModel state, string newKey)
    {
        Touch();
        // The key the state's references hold: its key, or the one it had when a blank or a taken key left them behind.
        var oldKey = _lastKeys.TryGetValue(state, out var last) ? last : state.Key.Trim();
        state.Key = newKey;
        var renamed = newKey.Trim();

        // A key cleared keeps its references, remembering it, so the next key typed renames them (the review: a blank
        // key would have cascaded "" into the start and every From and To, and lost them).
        if (renamed.Length == 0)
        {
            if (oldKey.Length > 0)
            {
                _lastKeys[state] = oldKey;
            }

            return;
        }

        // A key another state already holds is refused at the save (A3), never merged: the references stay under the old
        // key, remembered, so a later key moves them on.
        if (States.Any(other => !ReferenceEquals(other, state) && string.Equals(other.Key.Trim(), renamed, StringComparison.Ordinal)))
        {
            if (oldKey.Length > 0)
            {
                _lastKeys[state] = oldKey;
            }

            return;
        }

        _lastKeys.Remove(state);
        _deletedLabels.Remove(renamed);
        if (oldKey.Length == 0 || string.Equals(oldKey, renamed, StringComparison.Ordinal))
        {
            return;
        }

        if (string.Equals(StartKey.Trim(), oldKey, StringComparison.Ordinal))
        {
            StartKey = renamed;
        }

        foreach (var move in Moves)
        {
            for (var i = 0; i < move.From.Count; i++)
            {
                if (string.Equals(move.From[i].Trim(), oldKey, StringComparison.Ordinal))
                {
                    move.From[i] = renamed;
                }
            }

            if (string.Equals(move.To?.Trim(), oldKey, StringComparison.Ordinal))
            {
                move.To = renamed;
            }
        }
    }

    /// <summary>A state's last key before it was cleared, so typing a new one renames its references (T9).</summary>
    private readonly Dictionary<BuilderStateModel, string> _lastKeys = new(ReferenceEqualityComparer.Instance);

    /// <summary>
    /// A2 (S5): ticking Final on a state that holds a rule removes the rule (nobody writes the form in a final state) and
    /// says so until the next change; unticking it before Save draft restores the rule.
    /// </summary>
    public void SetFinal(BuilderStateModel state, bool final)
    {
        Touch();
        state.Final = final;
        if (final)
        {
            if (!string.IsNullOrWhiteSpace(state.WhoText))
            {
                state.WhoClearedByFinal = state.WhoText;
                state.WhoText = null;
                FinalClearedOn = state;
            }
        }
        else if (state.WhoClearedByFinal is { } kept)
        {
            state.WhoText = kept;
            state.WhoClearedByFinal = null;
        }
    }

    /// <summary>
    /// T6: a chip fills a move's Who with <paramref name="rule" />, replacing its text; what it replaced is said until the
    /// next change.
    /// </summary>
    public void Fill(BuilderMoveModel move, string rule)
    {
        var before = move.WhoText?.Trim();
        Touch();
        move.WhoText = rule;
        if (!string.IsNullOrEmpty(before) && !string.Equals(before, rule, StringComparison.Ordinal))
        {
            ReplacedOn = move;
            ReplacedText = before;
        }
    }

    /// <summary>Ticks or unticks <paramref name="stateKey" /> in a move's From.</summary>
    public void SetFrom(BuilderMoveModel move, string stateKey, bool ticked)
    {
        Touch();
        move.From.RemoveAll(key => string.Equals(key.Trim(), stateKey, StringComparison.Ordinal));
        if (ticked)
        {
            move.From.Add(stateKey);
            var order = States.Select(state => state.Key.Trim()).ToList();
            move.From.Sort((a, b) => Order(order, a).CompareTo(Order(order, b)));
        }
    }

    /// <summary>Ticks or unticks <paramref name="fieldKey" /> in a move's Fields required, in the form's order.</summary>
    public void SetRequired(BuilderMoveModel move, string fieldKey, bool ticked, IReadOnlyList<string> formOrder)
    {
        Touch();
        move.FieldsRequired.RemoveAll(key => string.Equals(key.Trim(), fieldKey, StringComparison.Ordinal));
        if (ticked)
        {
            move.FieldsRequired.Add(fieldKey);
            move.FieldsRequired.Sort((a, b) => Order(formOrder, a).CompareTo(Order(formOrder, b)));
        }
    }

    // ---- the ids the editor renders, and where a refusal's line lands ----

    /// <summary>
    /// A state's editor container (<see cref="BuilderIds.State" />): by its key, a second holder of a key numbered (R3-D22),
    /// a blank key by its row (S8), so the ids agree with <see cref="BuilderRefusal" />'s.
    /// </summary>
    public string ContainerOf(BuilderStateModel state)
    {
        var index = States.IndexOf(state);
        var key = state.Key.Trim();
        return key.Length == 0
            ? BuilderIds.StateRow(index + 1)
            : BuilderIds.State(key, States.Take(index + 1).Count(other => string.Equals(other.Key.Trim(), key, StringComparison.Ordinal)));
    }

    /// <summary>A move's editor container (<see cref="BuilderIds.Move" />), as <see cref="ContainerOf(BuilderStateModel)" />.</summary>
    public string ContainerOf(BuilderMoveModel move)
    {
        var index = Moves.IndexOf(move);
        var key = move.Key.Trim();
        return key.Length == 0
            ? BuilderIds.MoveRow(index + 1)
            : BuilderIds.Move(key, Moves.Take(index + 1).Count(other => string.Equals(other.Key.Trim(), key, StringComparison.Ordinal)));
    }

    /// <summary>
    /// The control a refusal's line goes to while the editor is the source, or null when the editor does not render it
    /// (the line then opens Edit as JSON): the start select, or a control inside a state's or a move's editor, found by
    /// the longest container its id begins with (so <c>me-log-2-key</c> is the second Log's, not the first's).
    /// </summary>
    public string? TargetOf(BuilderGoTo goTo)
    {
        if (goTo.InputId is not { } inputId)
        {
            return null;
        }

        if (string.Equals(inputId, BuilderIds.Start, StringComparison.Ordinal))
        {
            return inputId;
        }

        if (ItemAt(inputId) is not { } item)
        {
            return null;
        }

        // A final state has no Who input (T8): a rule refused on one is the JSON's to show.
        return item is BuilderStateModel { Final: true } state && inputId == BuilderIds.StatePart(ContainerOf(state), "who")
            ? null
            : inputId;
    }

    /// <summary>
    /// Opens the editor holding <paramref name="goTo" />'s control (N12: the one open), but not for a line that names a
    /// row's Edit (R3-D11: the unreachable state's line goes to "Edit state Cancelled", its editor closed).
    /// </summary>
    public void OpenAt(BuilderGoTo goTo)
    {
        if (goTo.InputId is not { } inputId || ItemAt(inputId) is not { } item)
        {
            return;
        }

        if (!inputId.StartsWith("ed-", StringComparison.Ordinal))
        {
            OpenItem = item;
        }
    }

    /// <summary>The state or move whose container <paramref name="inputId" /> belongs to, or null.</summary>
    public object? ItemAt(string inputId)
    {
        var id = inputId.StartsWith("ed-", StringComparison.Ordinal) ? inputId[3..] : inputId;
        object? best = null;
        var bestLength = -1;
        foreach (var state in States)
        {
            Consider(state, ContainerOf(state));
        }

        foreach (var move in Moves)
        {
            Consider(move, ContainerOf(move));
        }

        return best;

        void Consider(object item, string container)
        {
            if ((id == container || id.StartsWith(container + "-", StringComparison.Ordinal)) && container.Length > bestLength)
            {
                best = item;
                bestLength = container.Length;
            }
        }
    }

    /// <summary>
    /// What the editor refuses before sending, beyond the model's own (<see cref="ProblemsBeforeSend" />): a state's or a
    /// move's key holding anything but letters, digits and <c>_</c> (NEW, build-s0-notes § 7.7: a key names its row's ids,
    /// so <c>log-2</c> or a key with a space would name another row's controls).
    /// </summary>
    public IReadOnlyList<BuilderPageProblem> KeyProblems()
    {
        var problems = new List<BuilderPageProblem>();
        foreach (var state in States.Where(state => !IsPlainKey(state.Key)))
        {
            var input = BuilderIds.StatePart(ContainerOf(state), "key");
            problems.Add(new BuilderPageProblem(input, ActivityTypeEditWords.StatePrefix(NameOf(state)), WorkflowEditorWords.KeyNotPlain)
            {
                GoTo = new BuilderGoTo(BuilderTab.Workflow) { StateKey = state.Key.Trim(), InputId = input }
            });
        }

        foreach (var move in Moves.Where(move => !IsPlainKey(move.Key)))
        {
            var input = BuilderIds.MovePart(ContainerOf(move), "key");
            problems.Add(new BuilderPageProblem(
                input, ActivityTypeEditWords.WorkflowMovePrefix(WorkflowTransition.LabelFor(move.Key.Trim())), WorkflowEditorWords.KeyNotPlain)
            {
                GoTo = new BuilderGoTo(BuilderTab.Workflow) { MoveKey = move.Key.Trim(), InputId = input }
            });
        }

        return problems;
    }

    /// <summary>A deleted state's label by its key (T427): what a refusal naming it calls it.</summary>
    private readonly Dictionary<string, string> _deletedLabels = new(StringComparer.Ordinal);

    /// <summary>
    /// T427: a move's From or To, or the start, naming a state the workflow no longer declares (most often one just
    /// deleted), refused before sending in the builder's words (refusal 4 and its twin, the start select's), at the
    /// control and in the move's row, the state by the label it had; never the parser's "references undeclared ‹…› state".
    /// </summary>
    public IReadOnlyList<BuilderPageProblem> NamedStateProblems()
    {
        // A state mid-rename (its key blank or taken) keeps its references under its last key (T9): those name a state that
        // is still here, so they are not refused as deleted; its own key's refusal is the one shown (T427 review).
        var declared = States.Select(state => state.Key.Trim()).Where(key => key.Length > 0).ToHashSet(StringComparer.Ordinal);
        declared.UnionWith(PendingKeys);
        var problems = new List<BuilderPageProblem>();
        var start = StartKey.Trim();
        if (start.Length > 0 && !declared.Contains(start))
        {
            problems.Add(new BuilderPageProblem(BuilderIds.Start, ActivityTypeEditWords.WorkflowPrefix, ActivityTypeEditWords.StartNotAState(GoneLabel(start)))
            {
                GoTo = new BuilderGoTo(BuilderTab.Workflow) { InputId = BuilderIds.Start }
            });
        }

        foreach (var move in Moves)
        {
            var container = ContainerOf(move);
            var name = WorkflowTransition.LabelFor(move.Key.Trim());
            var place = ActivityTypeEditWords.WorkflowMovePrefix(name);
            foreach (var from in move.From.Select(key => key.Trim()).Where(key => key.Length > 0 && !declared.Contains(key)).Distinct(StringComparer.Ordinal))
            {
                var input = BuilderIds.MoveFrom(container, from);
                problems.Add(new BuilderPageProblem(input, place, ActivityTypeEditWords.MoveFromNoState(name, GoneLabel(from)))
                {
                    RowId = container,
                    GoTo = new BuilderGoTo(BuilderTab.Workflow) { MoveKey = move.Key.Trim(), InputId = input }
                });
            }

            var to = move.To?.Trim() ?? string.Empty;
            if (to.Length > 0 && !declared.Contains(to))
            {
                var input = BuilderIds.MovePart(container, "to");
                problems.Add(new BuilderPageProblem(input, place, ActivityTypeEditWords.MoveToNoState(name, GoneLabel(to)))
                {
                    RowId = container,
                    GoTo = new BuilderGoTo(BuilderTab.Workflow) { MoveKey = move.Key.Trim(), InputId = input }
                });
            }
        }

        return problems;
    }

    /// <summary>The keys references still hold for a state whose own key is blank or taken (T9's <c>_lastKeys</c>).</summary>
    public IReadOnlySet<string> PendingKeys
        => _lastKeys.Where(pair => States.Contains(pair.Key)).Select(pair => pair.Value).ToHashSet(StringComparer.Ordinal);

    /// <summary>
    /// The save's places without the echoes of a state mid-rename (T427 review): a move's From or To, or the start, naming
    /// the key a state's references still hold while its own key is blank or taken. Its key's refusal says what to mend.
    /// </summary>
    public IReadOnlyList<RefusalPlace> WithoutPendingKeyEchoes(IReadOnlyList<RefusalPlace> places)
    {
        var pending = PendingKeys;
        return pending.Count == 0
            ? places
            : places.Where(place => !(place.Kind is RefusalKind.MoveToUndeclaredState or RefusalKind.MoveFromUndeclaredState or RefusalKind.StartStateUndeclared
                                      && place.StateKey is { } key && pending.Contains(key))).ToList();
    }

    private string GoneLabel(string key) => _deletedLabels.TryGetValue(key, out var label) ? label : key;

    /// <summary>A key of ASCII letters, digits and <c>_</c>; a blank key is the save's (S8), not this check's.</summary>
    public static bool IsPlainKey(string key)
    {
        var trimmed = key.Trim();
        return trimmed.Length == 0 || trimmed.All(character => char.IsAsciiLetterOrDigit(character) || character == '_');
    }

    // ---- who may write, and who moves it, in words ----

    /// <summary>
    /// Who may write the form in <paramref name="state" />, in words, as <c>Workflow.WritersIn</c> answers it (T8, S9):
    /// final, no move leaves it, its rule, or the usual. <c>Worded</c> is false for a rule shown as written.
    /// </summary>
    public (string Words, bool Worded) WhoMayWrite(BuilderStateModel state, BuilderSchemaModel schema)
    {
        if (state.Final)
        {
            return (WorkflowEditorWords.NobodyFinal, true);
        }

        var key = state.Key.Trim();
        if (!Moves.Any(move => move.From.Any(from => string.Equals(from.Trim(), key, StringComparison.Ordinal))))
        {
            return (WorkflowEditorWords.NobodyNoMoveLeaves, true);
        }

        return string.IsNullOrWhiteSpace(state.WhoText)
            ? (WorkflowEditorWords.UsualWriters, true)
            : RuleWords(state.WhoText, schema);
    }

    /// <summary>Who moves it in words (the table's cell): blank is the usual mover.</summary>
    public static (string Words, bool Worded) MoverWords(BuilderMoveModel move, BuilderSchemaModel schema)
        => RuleWords(string.IsNullOrWhiteSpace(move.WhoText) ? UsualMover : move.WhoText, schema);

    /// <summary>
    /// A rule in words (<see cref="ActorRuleWords" />); a <c>field:</c> part names its field by label only when the field is
    /// a person (User) field, else the rule is not worded and shows as written (R3-D06: <c>field:topic</c> names nobody).
    /// </summary>
    public static (string Words, bool Worded) RuleWords(string text, BuilderSchemaModel schema)
    {
        ActorRule rule;
        try
        {
            rule = ActorRuleParser.Parse(text);
        }
        catch (WorkflowParseException)
        {
            return (text.Trim(), false);
        }

        var persons = schema.Sections.SelectMany(section => section.Fields)
            .Where(field => field.Type == FieldType.User)
            .GroupBy(field => field.Key.Trim(), StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First().Label.Trim(), StringComparer.Ordinal);
        return ActorRuleWords.Describe(rule, key => persons.TryGetValue(key, out var label) && label.Length > 0 ? label : null);
    }

    /// <summary>
    /// Q7: the "Fill with" chips for a move's Who: the usual, the registrar alone, and one a person field of the form, in
    /// its order, each its rule and its words.
    /// </summary>
    public static IReadOnlyList<(string Rule, string Words)> Chips(BuilderSchemaModel schema)
    {
        var chips = new List<(string Rule, string Words)>
        {
            (UsualMover, WorkflowEditorWords.UsualMoverWords),
            ("subject", WorkflowEditorWords.RegistrarWords)
        };
        foreach (var field in schema.Sections.SelectMany(section => section.Fields).Where(field => field.Type == FieldType.User))
        {
            var key = field.Key.Trim();
            if (key.Length == 0 || chips.Any(chip => chip.Rule == $"field:{key}"))
            {
                continue;
            }

            chips.Add(($"field:{key}", WorkflowEditorWords.PersonNames(string.IsNullOrWhiteSpace(field.Label) ? key : field.Label.Trim())));
        }

        return chips;
    }

    private static int Order(IReadOnlyList<string> order, string key)
    {
        var index = order.Select(item => item.Trim()).ToList().IndexOf(key.Trim());
        return index < 0 ? int.MaxValue : index;
    }

    private static string NextKey(string prefix, IEnumerable<string> taken)
    {
        var used = taken.Select(key => key.Trim()).ToHashSet(StringComparer.Ordinal);
        var number = 1;
        while (used.Contains($"{prefix}_{number}"))
        {
            number++;
        }

        return $"{prefix}_{number}";
    }
}
