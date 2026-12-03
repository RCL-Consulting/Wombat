using Wombat.Domain.Activities.Workflow;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// A refusal the page finds before it sends anything (flow 21, T420): the control it is at, the summary's prefix for its
/// place ("Workflow, move Cancel:"), and its words, which the summary prints after the prefix and the control shows under
/// it, as <see cref="BuilderRefusal.AddEditableBy" /> lines are. <see cref="GoTo" /> says where the line goes when the
/// control alone does not (an editor to open first).
/// </summary>
public sealed record BuilderPageProblem(string InputId, string PlaceName, string Message)
{
    public BuilderGoTo? GoTo { get; init; }

    /// <summary>
    /// The summary's words after the prefix, where they differ from the control's (S6: "Counts must be a whole number
    /// from 1." in the summary, "Write a whole number from 1." at Counts); null prints <see cref="Message" /> in both.
    /// </summary>
    public string? SummaryMessage { get; init; }

    /// <summary>The row the words also stand in (a move's container, T427), or null for the control alone.</summary>
    public string? RowId { get; init; }
}

/// <summary>
/// The workflow as the builder edits it (flow 21, T420, F3, Q8): the start, the states and the moves, over the JSON. Written
/// back only through <see cref="WorkflowParser.Serialize(Workflow, bool)" />, so the page's canonical compare
/// (<c>HasUnsavedEdits</c>) is unchanged; lane C's editor changes it (<c>BuilderWorkflowModel.Edits.cs</c>).
/// </summary>
/// <remarks>
/// Kept as written: a Who the words cannot say stays its text, and is written back as it reads. A Who that does not parse
/// makes <see cref="TryToJson" /> null, and the page refuses it before sending (<see cref="ProblemsBeforeSend" />), as
/// T418's <c>EditableByProblem</c> does for a section's or a field's.
/// </remarks>
public sealed partial class BuilderWorkflowModel
{
    /// <summary>A move's Who left blank: the usual, <c>subject|creator</c> (NEW: the DSL requires an actor on a move).</summary>
    public const string UsualMover = "subject|creator";

    public int Version { get; set; } = 1;

    /// <summary>The state a new activity starts in, by key.</summary>
    public string StartKey { get; set; } = string.Empty;

    public List<BuilderStateModel> States { get; } = [];

    public List<BuilderMoveModel> Moves { get; } = [];

    /// <summary>The model of <paramref name="workflowJson" />; throws the parser's refusal when it does not parse.</summary>
    public static BuilderWorkflowModel Parse(string workflowJson)
    {
        var workflow = WorkflowParser.Parse(workflowJson);
        var model = new BuilderWorkflowModel { Version = workflow.Version, StartKey = workflow.InitialState };

        foreach (var state in workflow.States)
        {
            model.States.Add(new BuilderStateModel
            {
                Key = state.Key,
                Label = state.Label,
                Final = state.Terminal,
                WhoText = state.EditableBy is null ? null : ActorRuleParser.Serialize(state.EditableBy)
            });
        }

        foreach (var move in workflow.Transitions)
        {
            model.Moves.Add(new BuilderMoveModel
            {
                Key = move.Key,
                From = move.From.ToList(),
                To = move.To,
                WhoText = ActorRuleParser.Serialize(move.Actor),
                NoteRequired = move.RequiresNote,
                FieldsRequired = move.RequiresFields.ToList(),
                Checks = move.Validation
            });
        }

        return model;
    }

    /// <summary>The model of <paramref name="workflowJson" />, or null when it does not parse (the JSON is then the source).</summary>
    public static BuilderWorkflowModel? TryParse(string? workflowJson)
    {
        if (string.IsNullOrWhiteSpace(workflowJson))
        {
            return null;
        }

        try
        {
            return Parse(workflowJson);
        }
        catch (Exception exception) when (exception is WorkflowParseException or ArgumentException)
        {
            return null;
        }
    }

    /// <summary>
    /// The workflow as JSON, through <see cref="WorkflowParser.Serialize(Workflow, bool)" /> (laid out for the page with
    /// <paramref name="indented" />); null while a Who does not parse. A blank key, From or To is written as it is, for the
    /// save's refusal to place (S8).
    /// </summary>
    public string? TryToJson(bool indented = false)
    {
        var states = new List<WorkflowState>();
        foreach (var state in States)
        {
            if (!TryRule(state.WhoText, out var rule))
            {
                return null;
            }

            states.Add(new WorkflowState(state.Key.Trim(), state.Label.Trim(), state.Final, rule));
        }

        var moves = new List<WorkflowTransition>();
        foreach (var move in Moves)
        {
            if (!TryRule(string.IsNullOrWhiteSpace(move.WhoText) ? UsualMover : move.WhoText, out var actor))
            {
                return null;
            }

            moves.Add(new WorkflowTransition(
                move.Key.Trim(),
                move.From.Select(state => state.Trim()).Where(state => state.Length > 0).ToList(),
                move.To?.Trim() ?? string.Empty,
                actor!,
                move.NoteRequired,
                move.FieldsRequired.Select(field => field.Trim()).Where(field => field.Length > 0).ToList(),
                move.Checks));
        }

        return WorkflowParser.Serialize(new Workflow(Version, StartKey.Trim(), states, moves), indented);
    }

    /// <summary>
    /// What the page refuses before sending: each state's and move's Who that does not follow the grammar or names a role
    /// or scope Wombat does not know (<see cref="BuilderSchemaModel.ActorRuleProblem" />), at its Who input. A
    /// <c>field:</c> part naming no person field is the save's (<c>ActorFieldRules</c>).
    /// </summary>
    public IReadOnlyList<BuilderPageProblem> ProblemsBeforeSend()
    {
        var problems = new List<BuilderPageProblem>();
        foreach (var state in States)
        {
            if (BuilderSchemaModel.ActorRuleProblem(state.WhoText, null) is { } problem)
            {
                // Lane C's review: the container the editor renders (a blank key by its row, S8), so the line reaches it.
                var container = ContainerOf(state);
                problems.Add(new BuilderPageProblem(
                    BuilderIds.StatePart(container, "who"),
                    ActivityTypeEditWords.StatePrefix(NameOf(state)),
                    problem)
                {
                    GoTo = new BuilderGoTo(BuilderTab.Workflow) { StateKey = state.Key.Trim(), InputId = BuilderIds.StatePart(container, "who") }
                });
            }
        }

        foreach (var move in Moves)
        {
            if (BuilderSchemaModel.ActorRuleProblem(move.WhoText, null) is { } problem)
            {
                var container = ContainerOf(move);
                problems.Add(new BuilderPageProblem(
                    BuilderIds.MovePart(container, "who"),
                    ActivityTypeEditWords.WorkflowMovePrefix(WorkflowTransition.LabelFor(move.Key.Trim())),
                    problem)
                {
                    GoTo = new BuilderGoTo(BuilderTab.Workflow) { MoveKey = move.Key.Trim(), InputId = BuilderIds.MovePart(container, "who") }
                });
            }
        }

        return problems;
    }

    /// <summary>A state by its label, else its key.</summary>
    public static string NameOf(BuilderStateModel state)
        => string.IsNullOrWhiteSpace(state.Label) ? state.Key.Trim() : state.Label.Trim();

    /// <summary>Each item with its holder number among the items sharing its key (1, then 2, …: R3-D22's <c>me-log-2</c>).</summary>
    public static IEnumerable<(T Item, int Holder)> Holders<T>(IEnumerable<T> items, Func<T, string> key)
    {
        var seen = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var item in items)
        {
            var trimmed = key(item).Trim();
            seen[trimmed] = seen.TryGetValue(trimmed, out var count) ? count + 1 : 1;
            yield return (item, seen[trimmed]);
        }
    }

    private static bool TryRule(string? text, out ActorRule? rule)
    {
        rule = null;
        if (string.IsNullOrWhiteSpace(text))
        {
            return true;
        }

        try
        {
            rule = ActorRuleParser.Parse(text);
            return true;
        }
        catch (WorkflowParseException)
        {
            return false;
        }
    }
}

/// <summary>A state as the builder edits it (Q8).</summary>
public sealed class BuilderStateModel
{
    public string Key { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    /// <summary>Final (<c>terminal</c>): nobody writes the form in it and nothing moves on from it (T14).</summary>
    public bool Final { get; set; }

    /// <summary>"Who may write the form in this state" as typed (<c>editable_by</c>); blank for the usual.</summary>
    public string? WhoText { get; set; }

    /// <summary>The rule Final cleared (A2, S5), restored when Final is unticked before Save draft; null otherwise.</summary>
    public string? WhoClearedByFinal { get; set; }
}

/// <summary>A move as the builder edits it (Q8).</summary>
public sealed class BuilderMoveModel
{
    public string Key { get; set; } = string.Empty;

    /// <summary>The states it leaves, by key.</summary>
    public List<string> From { get; set; } = [];

    /// <summary>The state it goes to, by key; null or blank for none chosen (S8).</summary>
    public string? To { get; set; }

    /// <summary>"Who moves it" as typed (the move's <c>actor</c>); blank for the usual (<see cref="BuilderWorkflowModel.UsualMover" />).</summary>
    public string? WhoText { get; set; }

    public bool NoteRequired { get; set; }

    /// <summary>The fields it requires, by key (<c>requires_fields</c>).</summary>
    public List<string> FieldsRequired { get; set; } = [];

    /// <summary>How much of the form it checks (<c>validation</c>, T105).</summary>
    public TransitionValidation Checks { get; set; } = TransitionValidation.All;
}
