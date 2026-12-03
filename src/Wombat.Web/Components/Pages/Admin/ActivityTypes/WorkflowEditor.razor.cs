using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities.Workflow;
using Wombat.Web.Components.Shared;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// The Workflow tab's body (flow 21, T420, lane C; Q1, Q2, Q7, Q8, Q19; boards R3-D01 to D22, R2-D19, R3-G03): the States
/// and Moves tables with their editors in place, the start select, the derived diagram, and Edit as JSON. A writer's
/// (<c>editor.CanWrite</c>, never the page's, S10): a reader and the wording-only mode get the read alone, "States, as
/// saved" and "Moves, as saved" (T20). Every edit changes <see cref="Model" /> and raises <see cref="Changed" />, and the
/// page writes the JSON from the model (F3); nothing here writes JSON text.
/// </summary>
public partial class WorkflowEditor
{
    [Parameter, EditorRequired] public ActivityTypeEditorDto Editor { get; set; } = default!;

    /// <summary>The workflow as the page holds it; null while its JSON does not parse (the JSON is then the source).</summary>
    [Parameter] public BuilderWorkflowModel? Model { get; set; }

    /// <summary>The workflow's JSON as the page holds it (laid out).</summary>
    [Parameter] public string Json { get; set; } = string.Empty;

    [Parameter] public EventCallback<string> JsonChanged { get; set; }

    /// <summary>Whether Edit as JSON is open: then the JSON is the one source and the tables a read (Q1).</summary>
    [Parameter] public bool JsonOpen { get; set; }

    [Parameter] public EventCallback<bool> JsonOpenChanged { get; set; }

    /// <summary>The form as the page holds it: Fields required's fields by label, the chips' person fields.</summary>
    [Parameter] public BuilderSchemaModel Schema { get; set; } = default!;

    /// <summary>The saved draft's read: a reader's whole view (T20).</summary>
    [Parameter] public ActivityTypeWorkflowReadDto? Read { get; set; }

    [Parameter] public BuilderRefusal? Refusal { get; set; }

    /// <summary>Whether the caller may change the workflow: <c>editor.CanWrite</c> (S10).</summary>
    [Parameter] public bool Writer { get; set; }

    /// <summary>Raised after every change to <see cref="Model" />; the page writes the JSON from it.</summary>
    [Parameter] public EventCallback Changed { get; set; }

    [Parameter] public EventCallback<string> FocusRequested { get; set; }

    /// <summary>R3-D14: Close refused while the JSON does not read as a workflow; the words under the box until it changes.</summary>
    private string? _closeRefusal;

    /// <summary>Add state's and Add move's ids: where the focus goes after a Delete (NEW: no board draws it).</summary>
    private const string AddStateId = "wf-add-state";

    private const string AddMoveId = "wf-add-move";

    private bool IsOpen(object item) => Model is not null && ReferenceEquals(Model.OpenItem, item);

    /// <summary>The tables are editable: a writer, the model the source (Edit as JSON closed).</summary>
    private bool Editable => Writer && Model is not null && !JsonOpen;

    // ---- the states line, the start, the tables' words ----

    /// <summary>The states on one line, as the read: "Draft, where a new one starts · Logged, final · Cancelled".</summary>
    private static string StatesLine(BuilderWorkflowModel model)
        => string.Join(" · ", model.States.Select(state =>
        {
            var words = BuilderWorkflowModel.NameOf(state);
            if (IsStart(model, state))
            {
                words += ", where a new one starts";
            }

            return state.Final ? words + ", final" : words;
        }));

    private static bool IsStart(BuilderWorkflowModel model, BuilderStateModel state)
        => state.Key.Trim().Length > 0 && string.Equals(state.Key.Trim(), model.StartKey.Trim(), StringComparison.Ordinal);

    private static string Kind(BuilderWorkflowModel model, BuilderStateModel state) => (IsStart(model, state), state.Final) switch
    {
        (true, true) => WorkflowEditorWords.KindStartAndFinal,
        (true, false) => WorkflowEditorWords.KindStart,
        (false, true) => WorkflowEditorWords.KindFinal,
        _ => WorkflowEditorWords.None
    };

    /// <summary>Whether the start names a declared state; else its option reads "‹key› (not a state)", chosen and refused.</summary>
    private static bool StartDeclared(BuilderWorkflowModel model)
        => model.StartKey.Trim().Length == 0 || model.States.Any(state => IsStart(model, state));

    private static string MoveName(BuilderMoveModel move)
        => move.Key.Trim().Length == 0 ? move.Key.Trim() : WorkflowTransition.LabelFor(move.Key.Trim());

    private string StateLabel(string key)
        => Model!.States.FirstOrDefault(state => string.Equals(state.Key.Trim(), key.Trim(), StringComparison.Ordinal)) is { } state
            ? BuilderWorkflowModel.NameOf(state)
            : WorkflowEditorWords.NotAState(key.Trim());

    private bool Declared(string key) => Model!.States.Any(state => string.Equals(state.Key.Trim(), key.Trim(), StringComparison.Ordinal));

    private string FromWords(BuilderMoveModel move)
        => move.From.Count == 0 ? WorkflowEditorWords.None : ActivityTypeReadWords.From(move.From.Select(StateLabel).ToList());

    private string ToWords(BuilderMoveModel move)
        => string.IsNullOrWhiteSpace(move.To) ? WorkflowEditorWords.None : StateLabel(move.To);

    private static string ChecksWords(BuilderMoveModel move) => ActorRuleWords.Validation(move.Checks);

    private string RequiredWords(BuilderMoveModel move)
        => move.FieldsRequired.Count == 0
            ? WorkflowEditorWords.None
            : ActivityTypeEditWords.JoinAnd(move.FieldsRequired.Select(key => FieldLabel(key) ?? WorkflowEditorWords.NotInForm(key.Trim())).ToList());

    private string? FieldLabel(string key)
        => Schema.Sections.SelectMany(section => section.Fields).FirstOrDefault(field => string.Equals(field.Key.Trim(), key.Trim(), StringComparison.Ordinal)) is { } field
            ? (string.IsNullOrWhiteSpace(field.Label) ? field.Key.Trim() : field.Label.Trim())
            : null;

    // ---- who ----

    private (string Words, bool Worded) StateWho(BuilderStateModel state) => Model!.WhoMayWrite(state, Schema);

    private (string Words, bool Worded) MoveWho(BuilderMoveModel move) => BuilderWorkflowModel.MoverWords(move, Schema);

    /// <summary>
    /// A Who input's read (T418's form): the usual when blank, "Reads: …" when worded, the unworded line when not, nothing
    /// while the page would refuse it; a move's adds what a chip replaced (T6).
    /// </summary>
    private string? WhoRead(string? text, string whenBlank, BuilderMoveModel? move)
    {
        string? read;
        if (BuilderSchemaModel.ActorRuleProblem(text, null) is not null)
        {
            read = null;
        }
        else if (string.IsNullOrWhiteSpace(text))
        {
            read = whenBlank;
        }
        else
        {
            var (words, worded) = BuilderWorkflowModel.RuleWords(text, Schema);
            read = worded ? ActivityTypeEditWords.EditableByReads(words) : ActivityTypeEditWords.EditableByUnworded;
        }

        if (move is not null && ReferenceEquals(Model!.ReplacedOn, move) && Model.ReplacedText is { } replaced)
        {
            var line = WorkflowEditorWords.Replaced(replaced);
            return read is null ? line : $"{read} {line}";
        }

        return read;
    }

    // ---- refusals at their places (BuilderRefusal's words, BuilderIds' ids) ----

    private string? WordsAt(string id) => Refusal?.WordsAt(id);

    /// <summary>The refusal whose words the Who inputs last showed, and the Who inputs changed since it arrived (T426).</summary>
    private BuilderRefusal? _whoRefusalSeen;

    /// <remarks>
    /// The live check is the grammar's and the role and scope names' only: a rule it accepts that the save still refuses (a
    /// <c>field:</c> part naming no person field, <c>ActorFieldRules</c>) is the save's to report, at the box as before.
    /// </remarks>
    private readonly HashSet<string> _whoChangedSince = new(StringComparer.Ordinal);

    protected override void OnParametersSet()
    {
        if (!ReferenceEquals(Refusal, _whoRefusalSeen))
        {
            _whoRefusalSeen = Refusal;
            _whoChangedSince.Clear();
        }
    }

    /// <summary>
    /// A Who input's refusal (T426): a rule the actor grammar refuses, or naming a role or scope Wombat does not know, is
    /// marked at the box as typed, in the words Save draft would give (<see cref="BuilderSchemaModel.ActorRuleProblem" />,
    /// the one parse, <c>ActorRuleParser</c>, whose rules <c>ActorRuleMatcher</c> reads); otherwise the save's words at the
    /// box, until the box changes, so a good rule clears it.
    /// </summary>
    private string? WhoWords(string id, string? text)
        => BuilderSchemaModel.ActorRuleProblem(text, null) ?? (_whoChangedSince.Contains(id) ? null : WordsAt(id));

    private string? RowWords(string container) => Refusal?.RowWords(container);

    private static string RowRefusalId(string container) => FieldRefusal.Id($"{container}-row");

    private static string? Invalid(string? words) => words is null ? null : "true";

    // ---- the Fields required checkboxes by section, and the refused or missing keys kept ticked ----

    private IEnumerable<(string Title, IReadOnlyList<(string Key, string Label)> Fields)> FormFields()
        => Schema.Sections
            .Select(section => (
                Title: BuilderRefusal.Name(section),
                Fields: (IReadOnlyList<(string Key, string Label)>)section.Fields
                    .Where(field => field.Key.Trim().Length > 0)
                    .Select(field => (field.Key.Trim(), BuilderRefusal.Name(field)))
                    .ToList()))
            .Where(section => section.Fields.Count > 0);

    private IReadOnlyList<string> MissingRequired(BuilderMoveModel move)
        => move.FieldsRequired.Select(key => key.Trim()).Where(key => key.Length > 0 && FieldLabel(key) is null).Distinct(StringComparer.Ordinal).ToList();

    private IReadOnlyList<string> FormOrder()
        => Schema.Sections.SelectMany(section => section.Fields).Select(field => field.Key.Trim()).ToList();

    private static bool Requires(BuilderMoveModel move, string key)
        => move.FieldsRequired.Any(required => string.Equals(required.Trim(), key, StringComparison.Ordinal));

    private static bool Leaves(BuilderMoveModel move, string key)
        => move.From.Any(from => string.Equals(from.Trim(), key, StringComparison.Ordinal));

    /// <summary>
    /// The From checkboxes: every state not final (T14), and any state ticked that is final ("Draft (final)", R3-D21) or
    /// not declared ("x (not a state)"), so a refused tick stays to be unticked.
    /// </summary>
    private IReadOnlyList<(string Key, string Label)> FromChoices(BuilderMoveModel move)
    {
        var choices = new List<(string Key, string Label)>();
        foreach (var state in Model!.States)
        {
            var key = state.Key.Trim();
            if (key.Length == 0 || choices.Any(choice => choice.Key == key))
            {
                continue;
            }

            if (!state.Final)
            {
                choices.Add((key, BuilderWorkflowModel.NameOf(state)));
            }
            else if (Leaves(move, key))
            {
                choices.Add((key, WorkflowEditorWords.FinalTicked(BuilderWorkflowModel.NameOf(state))));
            }
        }

        foreach (var key in move.From.Select(from => from.Trim()).Where(key => key.Length > 0 && !Declared(key)).Distinct(StringComparer.Ordinal))
        {
            choices.Add((key, WorkflowEditorWords.NotAState(key)));
        }

        return choices;
    }

    private bool AnyStateOffered => Model!.States.Any(state => !state.Final && state.Key.Trim().Length > 0);

    private static string ChecksId(string container, string value) => $"{BuilderIds.MovePart(container, "checks")}-{value}";

    /// <summary>The three answers to "How much of the form it checks", in the boards' order (T105).</summary>
    private static readonly IReadOnlyList<TransitionValidationChoice> CheckChoices =
    [
        new("all", TransitionValidation.All),
        new("owned", TransitionValidation.Owned),
        new("draft", TransitionValidation.Draft)
    ];

    private static bool IsChecked(BuilderMoveModel move, TransitionValidationChoice choice) => move.Checks == choice.Validation;

    private static string ChoiceWords(TransitionValidationChoice choice) => ActorRuleWords.Validation(choice.Validation);

    /// <summary>One radio of "How much of the form it checks".</summary>
    private sealed record TransitionValidationChoice(string Value, TransitionValidation Validation);

    // ---- actions ----

    private async Task EditedAsync(string? focusId = null)
    {
        await Changed.InvokeAsync();
        if (focusId is not null)
        {
            await FocusRequested.InvokeAsync(focusId);
        }
    }

    /// <summary>
    /// Edit opens a row's editor (the one open, N12), Key focused; Done closes it, the focus back on its Edit. The ids are
    /// read at the press, since a key changed just before it (its change runs first) renames the row's ids.
    /// </summary>
    private Task ToggleAsync(object item)
    {
        var container = item is BuilderStateModel state ? Model!.ContainerOf(state) : Model!.ContainerOf((BuilderMoveModel)item);
        if (IsOpen(item))
        {
            Model.OpenItem = null;
            return FocusRequested.InvokeAsync(BuilderIds.StateEdit(container));
        }

        Model.OpenItem = item;
        var key = item is BuilderStateModel ? BuilderIds.StatePart(container, "key") : BuilderIds.MovePart(container, "key");
        return FocusRequested.InvokeAsync(key);
    }

    private Task DeleteAsync(object item, string addButton)
    {
        Model!.Delete(item);
        return EditedAsync(addButton);
    }

    private Task AddStateAsync()
    {
        var state = Model!.AddState();
        return EditedAsync(BuilderIds.StatePart(Model.ContainerOf(state), "key"));
    }

    private Task AddMoveAsync()
    {
        var move = Model!.AddMove();
        return EditedAsync(BuilderIds.MovePart(Model.ContainerOf(move), "key"));
    }

    private Task StartChangedAsync(ChangeEventArgs args)
    {
        Model!.Touch();
        Model.StartKey = args.Value?.ToString() ?? string.Empty;
        return EditedAsync();
    }

    private Task StateKeyChangedAsync(BuilderStateModel state, ChangeEventArgs args)
    {
        Model!.RenameState(state, args.Value?.ToString() ?? string.Empty);
        return EditedAsync();
    }

    private Task StateLabelChangedAsync(BuilderStateModel state, ChangeEventArgs args)
    {
        Model!.Touch();
        state.Label = args.Value?.ToString() ?? string.Empty;
        return EditedAsync();
    }

    private Task FinalChangedAsync(BuilderStateModel state, ChangeEventArgs args)
    {
        Model!.SetFinal(state, args.Value is true);
        return EditedAsync();
    }

    private Task StateWhoChangedAsync(BuilderStateModel state, string? text)
    {
        _whoChangedSince.Add(BuilderIds.StatePart(Model!.ContainerOf(state), "who"));
        Model.Touch();
        state.WhoText = string.IsNullOrWhiteSpace(text) ? null : text;
        state.WhoClearedByFinal = null;
        return EditedAsync();
    }

    private Task MoveKeyChangedAsync(BuilderMoveModel move, ChangeEventArgs args)
    {
        Model!.Touch();
        move.Key = args.Value?.ToString() ?? string.Empty;
        return EditedAsync();
    }

    private Task FromChangedAsync(BuilderMoveModel move, string key, ChangeEventArgs args)
    {
        Model!.SetFrom(move, key, args.Value is true);
        return EditedAsync();
    }

    private Task ToChangedAsync(BuilderMoveModel move, ChangeEventArgs args)
    {
        Model!.Touch();
        var value = args.Value?.ToString();
        move.To = string.IsNullOrWhiteSpace(value) ? null : value;
        return EditedAsync();
    }

    private Task MoveWhoChangedAsync(BuilderMoveModel move, string? text)
    {
        _whoChangedSince.Add(BuilderIds.MovePart(Model!.ContainerOf(move), "who"));
        Model.Touch();
        move.WhoText = string.IsNullOrWhiteSpace(text) ? null : text;
        return EditedAsync();
    }

    /// <summary>T6: a chip fills the input, replacing its text, says what it replaced, and moves the focus to the input.</summary>
    private Task FillAsync(BuilderMoveModel move, string rule)
    {
        Model!.Fill(move, rule);
        var who = BuilderIds.MovePart(Model.ContainerOf(move), "who");
        _whoChangedSince.Add(who);
        return EditedAsync(who);
    }

    private Task ChecksChangedAsync(BuilderMoveModel move, TransitionValidationChoice choice)
    {
        Model!.Touch();
        move.Checks = choice.Validation;
        return EditedAsync();
    }

    private Task NoteChangedAsync(BuilderMoveModel move, ChangeEventArgs args)
    {
        Model!.Touch();
        move.NoteRequired = args.Value is true;
        return EditedAsync();
    }

    private Task RequiredChangedAsync(BuilderMoveModel move, string key, ChangeEventArgs args)
    {
        Model!.SetRequired(move, key, args.Value is true, FormOrder());
        return EditedAsync();
    }

    // ---- Edit as JSON (Q1, T12; N12; build-s0-notes § 7.6) ----

    /// <summary>
    /// Whether Edit as JSON must wait: a Who does not read as a rule, so the model cannot write the JSON, and opening it
    /// would show (and make the source) the JSON without that edit.
    /// </summary>
    private bool JsonWaits => Writer && !JsonOpen && Model is not null && Model.TryToJson() is null;

    private Task JsonTextChangedAsync(string text)
    {
        _closeRefusal = null;
        return JsonChanged.InvokeAsync(text);
    }

    /// <summary>
    /// Opening closes any open editor (N12: one at a time). Closing reads the JSON (the page's); while it does not read as
    /// a workflow the region stays open, the words under the box and the focus in it (R3-D14).
    /// </summary>
    private async Task JsonOpenChangedAsync(bool open)
    {
        if (open)
        {
            if (Model is not null)
            {
                Model.OpenItem = null;
            }

            _closeRefusal = null;
            await JsonOpenChanged.InvokeAsync(true);
            await FocusRequested.InvokeAsync(BuilderIds.WorkflowJson);
            return;
        }

        if (WhyNotAWorkflow(Json) is { } words)
        {
            _closeRefusal = words;
            await FocusRequested.InvokeAsync(BuilderIds.WorkflowJson);
            return;
        }

        _closeRefusal = null;
        await JsonOpenChanged.InvokeAsync(false);
    }

    /// <summary>Null when <paramref name="json" /> reads as a workflow; else the words under the box.</summary>
    private static string? WhyNotAWorkflow(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
        }
        catch (JsonException exception)
        {
            return ActivityTypeEditWords.MalformedJson(workflow: true, exception.LineNumber is { } line ? line + 1 : null);
        }

        try
        {
            WorkflowParser.Parse(json);
            return null;
        }
        catch (WorkflowParseException exception)
        {
            return exception.Message;
        }
        catch (ArgumentException exception)
        {
            return exception.Message;
        }
    }

    private string? JsonRefusal => _closeRefusal ?? (Refusal?.WorkflowRefused == true ? Refusal.WorkflowWords : null);
}
