using System.Text.Json;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>The builder's tabs, in their order (T398, flow 17, Q1).</summary>
public enum BuilderTab
{
    Details,
    Form,
    Workflow,
    Credit,
    Publish
}

/// <summary>
/// Where a refusal summary's line takes the person (T398, Q6, J1, S1): its tab, then the control at the place: a Details
/// input by id, a section's or a field's editor opened in place, or the tab's JSON editor. A line with none of them goes to
/// its tab alone.
/// </summary>
public sealed record BuilderGoTo(BuilderTab Tab)
{
    public string? DetailsInputId { get; init; }

    public BuilderSectionModel? Section { get; init; }

    public BuilderFieldModel? Field { get; init; }

    public bool Json { get; init; }

    /// <summary>
    /// The control the line lands on, when it is not a section's or a field's key (T418): a condition's Field or Test, a
    /// state's or a move's control, a rule's Counts or Level from, the start (flow 21, <see cref="BuilderIds" />).
    /// </summary>
    public string? InputId { get; init; }

    /// <summary>The workflow state at the place, by key as written (flow 21): its editor is opened first.</summary>
    public string? StateKey { get; init; }

    /// <summary>The move at the place, by key as written (flow 21): its editor is opened first.</summary>
    public string? MoveKey { get; init; }

    /// <summary>Which holder of a key two states or two moves share, from 1 (R3-D22's <c>me-log-2</c>).</summary>
    public int Holder { get; init; } = 1;

    /// <summary>A state's or a move's row with no key, from 1 (S8).</summary>
    public int? RowNumber { get; init; }

    /// <summary>The credit rule at the place, from 1 (T13): its card's editor is opened first.</summary>
    public int? RuleNumber { get; init; }

    /// <summary>The condition at the place, as <c>ShowIf.Leaves</c> numbers it; 0 for a kept rule's (its JSON box).</summary>
    public int? ConditionNumber { get; init; }
}

/// <summary>One line of the builder's refusal summary: its words, prefixed by the page from the place, and where it goes.</summary>
public sealed record BuilderSummaryLine(BuilderTab Tab, string Text, BuilderGoTo GoTo);

/// <summary>
/// A refused save or publish as the builder shows it (T398, Q6, J1–J3, S1–S4, S10): the summary's lines across the tabs,
/// each prefixed by its place ("Form:", "Workflow, move Cancel:"), the words at each place by its kind
/// (<c>build-contracts.md</c> § 3), and each tab's count. Built from the Domain's <see cref="RefusalPlace" />s and from the
/// page's own Details checks; the place is resolved against what the page holds now, so a line reaches the row typed.
/// </summary>
public sealed class BuilderRefusal
{
    private readonly List<BuilderSummaryLine> _lines = [];

    public BuilderRefusal(string title)
    {
        Title = title;
    }

    /// <summary>"Nothing was saved." or "Nothing was published.".</summary>
    public string Title { get; }

    public IReadOnlyList<BuilderSummaryLine> Lines => _lines;

    /// <summary>The words under a Details control, by the control's id.</summary>
    public Dictionary<string, string> Details { get; } = new(StringComparer.Ordinal);

    /// <summary>The words under a section's head.</summary>
    public Dictionary<BuilderSectionModel, string> Sections { get; } = new(ReferenceEqualityComparer.Instance);

    /// <summary>The words at a field's row, or under its key while its editor is open.</summary>
    public Dictionary<BuilderFieldModel, string> Fields { get; } = new(ReferenceEqualityComparer.Instance);

    /// <summary>The words under a section's or a field's "Who fills in" input, by its model (T418).</summary>
    public Dictionary<object, string> EditableBy { get; } = new(ReferenceEqualityComparer.Instance);

    /// <summary>
    /// Flow 21 (S35: one set of words at the row and at its control): the words under a control, by its id
    /// (<see cref="BuilderIds" />): a condition's Field, Test or kept JSON; a state's or a move's control; the start; a
    /// rule's Counts or Level from. A component asks <see cref="WordsAt" /> for its control's.
    /// </summary>
    public Dictionary<string, string> AtInput { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// Flow 21: the words a refused row or card carries, by its container's id (<c>se-‹key›</c>, <c>me-‹key›</c>,
    /// <c>re-‹n›</c>, a Form owner's row id); the same words its control carries (S35). <see cref="RowWords" /> asks it.
    /// </summary>
    public Dictionary<string, string> Rows { get; } = new(StringComparer.Ordinal);

    /// <summary>The words under the control <paramref name="inputId" />, or null when it is not refused.</summary>
    public string? WordsAt(string inputId) => AtInput.TryGetValue(inputId, out var words) ? words : null;

    /// <summary>The words a row or card <paramref name="containerId" /> carries, or null when it is not refused.</summary>
    public string? RowWords(string containerId) => Rows.TryGetValue(containerId, out var words) ? words : null;

    /// <summary>Whether the workflow's JSON is refused, and the words under it, if any.</summary>
    public bool WorkflowRefused { get; private set; }

    public string? WorkflowWords { get; private set; }

    public bool CreditRefused { get; private set; }

    public string? CreditWords { get; private set; }

    /// <summary>A tab's count: its lines in the summary (S2: "a tab's badge counts its lines").</summary>
    public int CountOn(BuilderTab tab) => _lines.Count(line => line.Tab == tab);

    public bool IsEmpty => _lines.Count == 0;

    /// <summary>A Details refusal under its control (S10's four words, the key taken), and its line.</summary>
    public void AddDetails(string inputId, string message)
    {
        Append(Details, inputId, message);
        _lines.Add(new BuilderSummaryLine(
            BuilderTab.Details, $"{ActivityTypeEditWords.DetailsPrefix} {message}", new BuilderGoTo(BuilderTab.Details) { DetailsInputId = inputId }));
    }

    /// <summary>A Details refusal no control holds: its line alone.</summary>
    public void AddDetailsLine(string message)
        => _lines.Add(new BuilderSummaryLine(BuilderTab.Details, $"{ActivityTypeEditWords.DetailsPrefix} {message}", new BuilderGoTo(BuilderTab.Details)));

    /// <summary>A section the page refuses before sending (a blank key).</summary>
    public void AddSection(BuilderSectionModel section, string sectionName, string message)
    {
        Append(Sections, section, message);
        _lines.Add(new BuilderSummaryLine(
            BuilderTab.Form, $"{ActivityTypeEditWords.FormSectionPrefix(sectionName)} {message}", new BuilderGoTo(BuilderTab.Form) { Section = section }));
    }

    /// <summary>
    /// A section's or a field's "Who fills in" the page refuses before sending (T418): the words under the input, and a
    /// line that opens its editor on it. <paramref name="field" /> is null for the section's own rule.
    /// </summary>
    public void AddEditableBy(BuilderSectionModel section, BuilderFieldModel? field, string placeName, string inputId, string message)
    {
        Append(EditableBy, (object?)field ?? section, message);
        var prefix = field is null ? ActivityTypeEditWords.FormSectionPrefix(placeName) : ActivityTypeEditWords.FormFieldPrefix(placeName);
        _lines.Add(new BuilderSummaryLine(
            BuilderTab.Form,
            $"{prefix} {ActivityTypeEditWords.EditableByTerm}: {message}",
            new BuilderGoTo(BuilderTab.Form) { Section = section, Field = field, InputId = inputId }));
    }

    /// <summary>
    /// A problem a part of the page finds before sending (flow 21, <see cref="BuilderPageProblem" />): its words under its
    /// control, and a line "‹place› ‹words›" on <paramref name="tab" /> that goes to the control (or its own place).
    /// </summary>
    public void AddPageProblem(BuilderTab tab, BuilderPageProblem problem, string? rowId = null)
    {
        Append(AtInput, problem.InputId, problem.Message);
        if (rowId is not null)
        {
            Append(Rows, rowId, problem.Message);
        }

        _lines.Add(new BuilderSummaryLine(
            tab,
            $"{problem.PlaceName} {problem.SummaryMessage ?? problem.Message}",
            problem.GoTo ?? new BuilderGoTo(tab) { InputId = problem.InputId }));
    }

    /// <summary>A field the page refuses before sending (a blank key).</summary>
    public void AddField(BuilderSectionModel section, BuilderFieldModel field, string message)
    {
        Append(Fields, field, message);
        _lines.Add(new BuilderSummaryLine(
            BuilderTab.Form, $"{ActivityTypeEditWords.FormPrefix} {message}", new BuilderGoTo(BuilderTab.Form) { Section = section, Field = field }));
    }

    /// <summary>
    /// Every place of a refusal from the Domain (the three parsers, the two cross-checks, P2's aggregate), worded at its
    /// place by its kind; a kind with no words of its own is its summary line alone.
    /// </summary>
    public void AddPlaces(
        IEnumerable<RefusalPlace> places,
        BuilderSchemaModel schema,
        string workflowJson,
        ActivityTypeWorkflowReadDto? workflowRead)
    {
        _workflowStates = StatesOf(workflowJson);
        foreach (var place in places)
        {
            switch (place.Tab)
            {
                case RefusalTab.Details:
                    AddDetailsLine(place.Sentence);
                    break;
                case RefusalTab.Form:
                    AddFormPlace(place, schema);
                    break;
                case RefusalTab.Workflow:
                    AddWorkflowPlace(place, schema, workflowJson, workflowRead);
                    break;
                default:
                    AddCreditPlace(place, schema);
                    break;
            }
        }
    }

    private void AddFormPlace(RefusalPlace place, BuilderSchemaModel schema)
    {
        var tab = new BuilderGoTo(BuilderTab.Form);
        switch (place.Kind)
        {
            case RefusalKind.DuplicateFieldKey when place.FieldKeys.FirstOrDefault() is { } key:
            {
                var holders = FieldsWithKey(schema, key);
                foreach (var (_, holder) in holders)
                {
                    var others = holders.Where(other => !ReferenceEquals(other.Field, holder)).Select(other => Name(other.Field)).ToList();
                    Append(Fields, holder, ActivityTypeEditWords.DuplicateFieldKey(key, others));
                }

                // The line goes to the last holder: the field most likely just given the key (R3-C15-after: Audience).
                var last = holders.LastOrDefault();
                _lines.Add(new BuilderSummaryLine(
                    BuilderTab.Form,
                    $"{ActivityTypeEditWords.FormPrefix} {place.Sentence}",
                    last.Field is null ? tab : tab with { Section = last.Section, Field = last.Field }));
                return;
            }

            case RefusalKind.DuplicateSectionKey when place.SectionKey is { } key:
            {
                var holders = schema.Sections.Where(section => string.Equals(section.Key.Trim(), key, StringComparison.Ordinal)).ToList();
                foreach (var section in holders)
                {
                    var others = holders.Where(other => !ReferenceEquals(other, section)).Select(Name).ToList();
                    Append(Sections, section, ActivityTypeEditWords.DuplicateSectionKey(key, others));
                }

                var last = holders.LastOrDefault();
                _lines.Add(new BuilderSummaryLine(
                    BuilderTab.Form,
                    $"{(last is null ? ActivityTypeEditWords.FormPrefix : ActivityTypeEditWords.FormSectionPrefix(Name(last)))} {place.Sentence}",
                    last is null ? tab : tab with { Section = last }));
                return;
            }

            case RefusalKind.EmptySection when SectionWithKey(schema, place.SectionKey) is { } section:
                Append(Sections, section, ActivityTypeEditWords.EmptySection);
                _lines.Add(new BuilderSummaryLine(
                    BuilderTab.Form,
                    $"{ActivityTypeEditWords.FormSectionPrefix(Name(section))} {place.Sentence}",
                    tab with { Section = section }));
                return;

            // T418: the save's check of who fills it in, worded and placed as the page's own check is.
            case RefusalKind.UnknownActorName when SectionWithKey(schema, place.SectionKey) is { } ruled:
            {
                var ruledField = FieldsWithKey(schema, place.FieldKeys.FirstOrDefault()).FirstOrDefault().Field;
                var words = place.UnknownRole is { } role
                    ? ActivityTypeEditWords.EditableByNoSuchRole(role)
                    : ActivityTypeEditWords.EditableByNoSuchScope(place.UnknownScope ?? string.Empty);
                AddEditableBy(
                    ruled,
                    ruledField,
                    ruledField is null ? Name(ruled) : Name(ruledField),
                    ruledField is null ? "section-editable-by" : "field-editable-by",
                    words);
                return;
            }

            case RefusalKind.UserFieldHasOptions when FieldsWithKey(schema, place.FieldKeys.FirstOrDefault()).FirstOrDefault() is { Field: not null } holder:
                Append(Fields, holder.Field, ActivityTypeEditWords.UserFieldHasOptions);
                _lines.Add(new BuilderSummaryLine(
                    BuilderTab.Form,
                    $"{ActivityTypeEditWords.FormPrefix} {place.Sentence}",
                    tab with { Section = holder.Section, Field = holder.Field }));
                return;

            // T421, flow 21 (S14, F2, Q22): a show_if refused, by the parser or the cross-checks, worded at its condition's
            // control (a kept rule's at its JSON box) and on its row, the line going there.
            case RefusalKind.InvalidShowIf or RefusalKind.ShowIfEmptyGroup or RefusalKind.ShowIfNamesNoField
                or RefusalKind.ShowIfTestNotForType or RefusalKind.ShowIfReadsItself or RefusalKind.ShowIfCycle
                or RefusalKind.ShowIfHidesActorField
                when SectionWithKey(schema, place.SectionKey) is { } conditioned:
            {
                AddConditionPlace(place, schema, conditioned, ConditionWords(place, schema));
                return;
            }

            // R3-A13: a kept rule's JSON that does not read, at its box.
            case RefusalKind.MalformedJson when SectionWithKey(schema, place.SectionKey) is { } kept:
            {
                AddConditionPlace(place with { ConditionNumber = 0 }, schema, kept, ActivityTypeEditWords.ConditionMalformedJson(place.JsonLine));
                return;
            }
        }

        // Any other kind: its summary line alone, which still goes to its field or its section where it has one.
        var field = FieldsWithKey(schema, place.FieldKeys.FirstOrDefault()).FirstOrDefault();
        if (field.Field is not null)
        {
            _lines.Add(new BuilderSummaryLine(
                BuilderTab.Form, $"{ActivityTypeEditWords.FormPrefix} {place.Sentence}", tab with { Section = field.Section, Field = field.Field }));
            return;
        }

        if (SectionWithKey(schema, place.SectionKey) is { } placeSection)
        {
            _lines.Add(new BuilderSummaryLine(
                BuilderTab.Form,
                $"{ActivityTypeEditWords.FormSectionPrefix(Name(placeSection))} {place.Sentence}",
                tab with { Section = placeSection }));
            return;
        }

        _lines.Add(new BuilderSummaryLine(BuilderTab.Form, $"{ActivityTypeEditWords.FormPrefix} {place.Sentence}", tab));
    }

    /// <summary>
    /// A condition's refusal (flow 21): its words at the condition's Field (refusal 1, a cycle, itself), Test (refusal 2),
    /// or the kept rule's JSON box (a rule the rows do not hold, an empty group, the depth, Q22's unknown operator typed
    /// there); the same words on the owner's row (S35); the line under the owner's prefix, the editor opened on it.
    /// </summary>
    private void AddConditionPlace(RefusalPlace place, BuilderSchemaModel schema, BuilderSectionModel section, string words)
    {
        var s = schema.Sections.IndexOf(section);
        var field = FieldsWithKey(schema, place.FieldKeys.FirstOrDefault()).FirstOrDefault(pair => ReferenceEquals(pair.Section, section)).Field;
        var f = field is null ? -1 : section.Fields.IndexOf(field);
        var owner = field is null ? BuilderIds.SectionOwner(s) : BuilderIds.FieldOwner(s, f);
        var condition = field is null ? section.Condition : field.Condition;

        var number = place.ConditionNumber;
        var inputId = number is > 0 && !condition.IsKept
            ? place.Kind == RefusalKind.ShowIfTestNotForType
                ? FieldsWithKey(schema, place.NamedField).FirstOrDefault().Field?.Type == FieldType.Checkbox && place.UnknownOperator is "equals" or "not_equals"
                    ? BuilderIds.ConditionValue(owner, number.Value)
                    : BuilderIds.ConditionTest(owner, number.Value)
                : BuilderIds.ConditionField(owner, number.Value)
            : condition.IsKept || place.Kind is RefusalKind.MalformedJson
                ? BuilderIds.KeptJson(owner)
                : BuilderIds.Shown(owner);

        Append(AtInput, inputId, words);
        Append(Rows, owner, words);
        if (field is not null)
        {
            Append(Fields, field, words);
        }
        else
        {
            Append(Sections, section, words);
        }

        var prefix = field is null ? ActivityTypeEditWords.FormSectionPrefix(Name(section)) : ActivityTypeEditWords.FormFieldPrefix(Name(field));
        _lines.Add(new BuilderSummaryLine(
            BuilderTab.Form,
            $"{prefix} {(place.Kind == RefusalKind.MalformedJson ? words : place.Sentence)}",
            new BuilderGoTo(BuilderTab.Form) { Section = section, Field = field, InputId = inputId, ConditionNumber = number }));
    }

    /// <summary>A condition's refusal in the words at its place (R3-A16, A17; S14's and Q22's are their sentences).</summary>
    private static string ConditionWords(RefusalPlace place, BuilderSchemaModel schema)
    {
        switch (place.Kind)
        {
            case RefusalKind.ShowIfNamesNoField when place.NamedField is { } named:
                return ActivityTypeEditWords.ConditionNamesNoField(named);
            case RefusalKind.ShowIfTestNotForType when FieldsWithKey(schema, place.NamedField).FirstOrDefault().Field is { Type: FieldType.Checkbox } box
                && place.UnknownOperator is "equals" or "not_equals":
                return ActivityTypeEditWords.ConditionCheckboxValue(Name(box));
            case RefusalKind.ShowIfTestNotForType when FieldsWithKey(schema, place.NamedField).FirstOrDefault().Field is { } target:
                return place.UnknownOperator is "greater_than" or "less_than"
                    ? ActivityTypeEditWords.ConditionTestNotNumeric(Name(target), target.Type)
                    : ActivityTypeEditWords.ConditionTestOnlyFilledIn(Name(target), target.Type);
            default:
                return place.Sentence;
        }
    }

    private void AddWorkflowPlace(
        RefusalPlace place, BuilderSchemaModel schema, string workflowJson, ActivityTypeWorkflowReadDto? workflowRead)
    {
        var json = new BuilderGoTo(BuilderTab.Workflow) { Json = true };
        if (place.Kind == RefusalKind.MalformedJson)
        {
            var words = ActivityTypeEditWords.MalformedJson(workflow: true, place.JsonLine);
            WorkflowRefused = true;
            WorkflowWords = Joined(WorkflowWords, words);
            _lines.Add(new BuilderSummaryLine(BuilderTab.Workflow, $"{ActivityTypeEditWords.WorkflowPrefix} {words}", json));
            return;
        }

        var move = place.MoveKey is { } moveKey ? MoveLabel(workflowJson, moveKey, workflowRead) : null;
        var state = place.StateKey is { } stateKey ? StateLabel(stateKey, workflowRead) : null;
        var prefix = place switch
        {
            { RowNumber: { } row, Kind: RefusalKind.BlankStateKey } => ActivityTypeEditWords.WorkflowRowPrefix(state: true, row),
            { RowNumber: { } row } => ActivityTypeEditWords.WorkflowRowPrefix(state: false, row),
            _ when move is not null => ActivityTypeEditWords.WorkflowMovePrefix(move),
            _ when state is not null && place.Kind != RefusalKind.StartStateUndeclared => ActivityTypeEditWords.StatePrefix(state),
            _ => ActivityTypeEditWords.WorkflowPrefix
        };

        // Where the words stand and the line goes (S19's table; flow 21): the control, inside its row's editor.
        var moveContainer = place.MoveKey is { } k ? BuilderIds.Move(k, place.Kind == RefusalKind.DuplicateMoveKey ? HolderCount(workflowJson, "transitions", k) : 1) : null;
        var stateContainer = place.StateKey is { } sk ? BuilderIds.State(sk, place.Kind == RefusalKind.DuplicateStateKey ? HolderCount(workflowJson, "states", sk) : 1) : null;
        string? words2 = null;
        string? summary = null;
        string? inputId = null;
        string? rowId = moveContainer ?? stateContainer;
        var placed = false;
        switch (place.Kind)
        {
            case RefusalKind.MoveToUndeclaredState when move is not null && moveContainer is not null:
                // T427: the state by its label where one is known (the saved draft's), and the builder's words in the
                // summary too, never the parser's "references undeclared target state".
                words2 = ActivityTypeEditWords.MoveToNoState(move, state ?? place.StateKey!);
                summary = words2;
                inputId = BuilderIds.MovePart(moveContainer, "to");
                break;
            case RefusalKind.MoveFromUndeclaredState when move is not null && moveContainer is not null:
                words2 = ActivityTypeEditWords.MoveFromNoState(move, state ?? place.StateKey!);
                summary = words2;
                inputId = BuilderIds.MoveFrom(moveContainer, place.StateKey!);
                break;
            case RefusalKind.MoveFromFinalState when move is not null && moveContainer is not null:
                words2 = ActivityTypeEditWords.MoveFromFinal(move, state ?? place.StateKey!);
                inputId = BuilderIds.MoveFrom(moveContainer, place.StateKey!);
                break;
            case RefusalKind.MoveLeavesNoState when moveContainer is not null:
                words2 = ActivityTypeEditWords.TickAFromState;
                inputId = BuilderIds.MoveFromGroup(moveContainer);
                break;
            case RefusalKind.MoveGoesNowhere when moveContainer is not null:
                words2 = ActivityTypeEditWords.ChooseAToState;
                inputId = BuilderIds.MovePart(moveContainer, "to");
                break;
            case RefusalKind.RequiredFieldNamesNoField when move is not null && moveContainer is not null && place.NamedField is { } required:
                words2 = ActivityTypeEditWords.RequiresNoField(move, required);
                inputId = BuilderIds.MoveRequires(moveContainer, required);
                break;
            case RefusalKind.DuplicateMoveKey when moveContainer is not null:
                words2 = ActivityTypeEditWords.DuplicateWorkflowKey(state: false, place.MoveKey!);
                inputId = BuilderIds.MovePart(moveContainer, "key");
                for (var holder = 1; holder <= HolderCount(workflowJson, "transitions", place.MoveKey!); holder++)
                {
                    Append(Rows, BuilderIds.Move(place.MoveKey!, holder), words2);
                    Append(AtInput, BuilderIds.MovePart(BuilderIds.Move(place.MoveKey!, holder), "key"), words2);
                }

                placed = true;
                break;
            case RefusalKind.DuplicateStateKey when stateContainer is not null:
                words2 = ActivityTypeEditWords.DuplicateWorkflowKey(state: true, place.StateKey!);
                inputId = BuilderIds.StatePart(stateContainer, "key");
                for (var holder = 1; holder <= HolderCount(workflowJson, "states", place.StateKey!); holder++)
                {
                    Append(Rows, BuilderIds.State(place.StateKey!, holder), words2);
                    Append(AtInput, BuilderIds.StatePart(BuilderIds.State(place.StateKey!, holder), "key"), words2);
                }

                placed = true;
                break;
            case RefusalKind.BlankStateKey when place.RowNumber is { } stateRow:
                words2 = ActivityTypeEditWords.GiveAKey(state: true);
                rowId = BuilderIds.StateRow(stateRow);
                inputId = BuilderIds.StatePart(rowId, "key");
                break;
            case RefusalKind.BlankMoveKey when place.RowNumber is { } moveRow:
                words2 = ActivityTypeEditWords.GiveAKey(state: false);
                rowId = BuilderIds.MoveRow(moveRow);
                inputId = BuilderIds.MovePart(rowId, "key");
                break;
            case RefusalKind.UnreachableState when stateContainer is not null && state is not null:
                // R3-D11 (S23): the words in the row, the line to its Edit.
                words2 = ActivityTypeEditWords.Unreachable(state, StartLabel(workflowJson, workflowRead));
                inputId = BuilderIds.StateEdit(stateContainer);
                break;
            case RefusalKind.StartStateUndeclared when place.StateKey is { } start:
                // T427 review: the builder's words in the summary too, the state by its label where the saved draft has one.
                words2 = ActivityTypeEditWords.StartNotAState(StateLabel(start, workflowRead));
                summary = words2;
                inputId = BuilderIds.Start;
                rowId = null;
                break;
            case RefusalKind.UnknownActorName when moveContainer is not null || stateContainer is not null:
                words2 = place.UnknownRole is { } role
                    ? ActivityTypeEditWords.EditableByNoSuchRole(role)
                    : ActivityTypeEditWords.EditableByNoSuchScope(place.UnknownScope ?? string.Empty);
                inputId = moveContainer is not null ? BuilderIds.MovePart(moveContainer, "who") : BuilderIds.StatePart(stateContainer!, "who");
                break;
            case RefusalKind.FieldRuleNotUserField when move is not null && place.NamedField is { } named:
                words2 = ActivityTypeEditWords.FieldRuleNotUserField(move, named, LabelOf(schema, named));
                inputId = BuilderIds.MovePart(moveContainer!, "who");
                WorkflowRefused = true;
                WorkflowWords = Joined(WorkflowWords, words2);
                break;
            case RefusalKind.FieldRuleNamesNoField when move is not null && place.NamedField is { } named:
                words2 = ActivityTypeEditWords.FieldRuleNamesNoField(move, named);
                inputId = BuilderIds.MovePart(moveContainer!, "who");
                WorkflowRefused = true;
                WorkflowWords = Joined(WorkflowWords, words2);
                break;
        }

        if (words2 is null && stateContainer is not null && place.Kind is RefusalKind.FieldRuleNamesNoField or RefusalKind.FieldRuleNotUserField)
        {
            // A state's field: rule: its built sentence at its Who.
            words2 = place.Sentence;
            inputId = BuilderIds.StatePart(stateContainer, "who");
        }

        if (words2 is not null && inputId is not null && !placed)
        {
            Append(AtInput, inputId, words2);
        }

        if (words2 is not null && rowId is not null && !placed)
        {
            Append(Rows, rowId, words2);
        }

        _lines.Add(new BuilderSummaryLine(
            BuilderTab.Workflow,
            $"{prefix} {summary ?? place.Sentence}",
            json with
            {
                MoveKey = place.MoveKey,
                StateKey = place.Kind == RefusalKind.StartStateUndeclared ? null : place.StateKey,
                Holder = place.Kind is RefusalKind.DuplicateMoveKey or RefusalKind.DuplicateStateKey
                    ? HolderCount(workflowJson, place.Kind == RefusalKind.DuplicateMoveKey ? "transitions" : "states", place.MoveKey ?? place.StateKey!)
                    : 1,
                RowNumber = place.RowNumber,
                InputId = inputId
            }));
    }

    private void AddCreditPlace(RefusalPlace place, BuilderSchemaModel schema)
    {
        var json = new BuilderGoTo(BuilderTab.Credit) { Json = true };
        if (place.Kind == RefusalKind.MalformedJson)
        {
            var words = ActivityTypeEditWords.MalformedJson(workflow: false, place.JsonLine);
            CreditRefused = true;
            CreditWords = Joined(CreditWords, words);
            _lines.Add(new BuilderSummaryLine(BuilderTab.Credit, $"{ActivityTypeEditWords.CreditPrefix} {words}", json));
            return;
        }

        // T13: "Credit, rule ‹n›:"; a refusal at no rule keeps "Credit:".
        var prefix = place.DirectiveNumber is { } number ? ActivityTypeEditWords.RulePrefix(number) : ActivityTypeEditWords.CreditPrefix;
        string? atPlace = null;
        string? inputId = null;
        if (place.DirectiveNumber is { } rule)
        {
            var named = place.NamedField is { } key ? FieldsWithKey(schema, key).FirstOrDefault().Field : null;
            (atPlace, inputId) = place.Kind switch
            {
                RefusalKind.CreditLevelFieldNotScale when named is not null
                    => (ActivityTypeEditWords.LevelFromNotScale(Name(named), named.Type), BuilderIds.RuleLevel(rule)),
                RefusalKind.CreditLevelFieldNamesNoField or RefusalKind.CreditLevelFieldNotScale
                    => (ActivityTypeEditWords.LevelFromNoField(place.NamedField ?? string.Empty), BuilderIds.RuleLevel(rule)),
                RefusalKind.CreditAmountBelowOne => (ActivityTypeEditWords.CountsWholeNumber, BuilderIds.RuleCounts(rule)),
                RefusalKind.CreditItemFieldNamesNoField
                    => (ActivityTypeEditWords.ItemFieldNoField(rule, place.NamedField ?? string.Empty), BuilderIds.Rule(rule)),
                RefusalKind.CreditEpaFieldDisagrees when place is { NamedField: { } disagrees, ExpectedField: { } expected }
                    => (ActivityTypeEditWords.CreditEpaFieldDisagrees(rule, disagrees, expected), BuilderIds.RuleEdit(rule)),
                _ => ((string?)null, BuilderIds.RuleEdit(rule))
            };

            if (atPlace is not null)
            {
                Append(AtInput, inputId!, atPlace);
                Append(Rows, BuilderIds.Rule(rule), atPlace);
            }
        }

        _lines.Add(new BuilderSummaryLine(
            BuilderTab.Credit,
            $"{prefix} {place.Sentence}",
            json with { RuleNumber = place.DirectiveNumber, InputId = inputId }));

        if (place is { Kind: RefusalKind.CreditEpaFieldDisagrees, DirectiveNumber: { } disagreeing, NamedField: { } namedField, ExpectedField: { } expectedField })
        {
            CreditRefused = true;
            CreditWords = Joined(CreditWords, ActivityTypeEditWords.CreditEpaFieldDisagrees(disagreeing, namedField, expectedField));
        }
    }

    // The states as the refused JSON declares them, read as JSON only (it may not parse as a workflow), for their labels.
    private IReadOnlyList<(string Key, string Label)> _workflowStates = [];

    private string StateLabel(string stateKey, ActivityTypeWorkflowReadDto? workflowRead)
        => _workflowStates.FirstOrDefault(state => string.Equals(state.Key, stateKey, StringComparison.Ordinal)).Label is { Length: > 0 } label
            ? label
            : workflowRead?.States.FirstOrDefault(s => string.Equals(s.Key, stateKey, StringComparison.Ordinal))?.Label ?? stateKey;

    private string StartLabel(string workflowJson, ActivityTypeWorkflowReadDto? workflowRead)
    {
        try
        {
            using var document = JsonDocument.Parse(workflowJson);
            if (document.RootElement.ValueKind == JsonValueKind.Object &&
                document.RootElement.TryGetProperty("initial_state", out var start) &&
                start.ValueKind == JsonValueKind.String)
            {
                return StateLabel(start.GetString()!.Trim(), workflowRead);
            }
        }
        catch (JsonException)
        {
            // Not JSON: no start to name.
        }

        return workflowRead?.States.FirstOrDefault(state => state.IsInitial)?.Label ?? string.Empty;
    }

    private static IReadOnlyList<(string Key, string Label)> StatesOf(string workflowJson)
    {
        try
        {
            using var document = JsonDocument.Parse(workflowJson);
            if (document.RootElement.ValueKind == JsonValueKind.Object &&
                document.RootElement.TryGetProperty("states", out var states) &&
                states.ValueKind == JsonValueKind.Array)
            {
                return states.EnumerateArray()
                    .Where(state => state.ValueKind == JsonValueKind.Object)
                    .Select(state => (
                        Key: state.TryGetProperty("key", out var key) && key.ValueKind == JsonValueKind.String ? key.GetString()!.Trim() : string.Empty,
                        Label: state.TryGetProperty("label", out var label) && label.ValueKind == JsonValueKind.String ? label.GetString()!.Trim() : string.Empty))
                    .ToList();
            }
        }
        catch (JsonException)
        {
            // Not JSON: no states to name.
        }

        return [];
    }

    /// <summary>How many of the JSON's <paramref name="array" /> (states or transitions) hold <paramref name="key" />; at least 1.</summary>
    private static int HolderCount(string workflowJson, string array, string key)
    {
        try
        {
            using var document = JsonDocument.Parse(workflowJson);
            if (document.RootElement.ValueKind == JsonValueKind.Object &&
                document.RootElement.TryGetProperty(array, out var items) &&
                items.ValueKind == JsonValueKind.Array)
            {
                return Math.Max(1, items.EnumerateArray().Count(item =>
                    item.ValueKind == JsonValueKind.Object &&
                    item.TryGetProperty("key", out var itemKey) &&
                    itemKey.ValueKind == JsonValueKind.String &&
                    string.Equals(itemKey.GetString()?.Trim(), key, StringComparison.Ordinal)));
            }
        }
        catch (JsonException)
        {
            // Not JSON: one holder.
        }

        return 1;
    }

    /// <summary>
    /// A move by the name its button has, <see cref="WorkflowTransition.LabelFor" />: the DSL declares no label for a move,
    /// so the key in words is all there is ("cancel" reads "Cancel"; N1: the dead <c>label</c> branch is gone).
    /// </summary>
    internal static string MoveLabel(string workflowJson, string moveKey, ActivityTypeWorkflowReadDto? workflowRead)
        => moveKey.Length == 0 ? moveKey : WorkflowTransition.LabelFor(moveKey);

    private static List<(BuilderSectionModel Section, BuilderFieldModel Field)> FieldsWithKey(BuilderSchemaModel schema, string? key)
        => key is null
            ? []
            : schema.Sections
                .SelectMany(section => section.Fields.Select(field => (Section: section, Field: field)))
                .Where(pair => string.Equals(pair.Field.Key.Trim(), key, StringComparison.Ordinal))
                .ToList();

    private static BuilderSectionModel? SectionWithKey(BuilderSchemaModel schema, string? key)
        => key is null ? null : schema.Sections.FirstOrDefault(section => string.Equals(section.Key.Trim(), key, StringComparison.Ordinal));

    private static string? LabelOf(BuilderSchemaModel schema, string key)
        => FieldsWithKey(schema, key).Select(pair => pair.Field.Label.Trim()).FirstOrDefault(label => label.Length > 0);

    internal static string Name(BuilderSectionModel section)
        => string.IsNullOrWhiteSpace(section.Title) ? section.Key.Trim() : section.Title.Trim();

    internal static string Name(BuilderFieldModel field)
        => string.IsNullOrWhiteSpace(field.Label) ? field.Key.Trim() : field.Label.Trim();

    private static void Append<TKey>(Dictionary<TKey, string> words, TKey key, string message)
        where TKey : notnull
        => words[key] = words.TryGetValue(key, out var before) ? $"{before} {message}" : message;

    private static string Joined(string? before, string words) => before is null ? words : $"{before} {words}";
}
