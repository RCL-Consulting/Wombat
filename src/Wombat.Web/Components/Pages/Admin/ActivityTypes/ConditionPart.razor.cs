using Microsoft.AspNetCore.Components;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Activities.Schema;
using Wombat.Web.Components.Shared;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>A kept rule's line and the lines under it (R3-A11): "any of these holds:" over its conditions.</summary>
public sealed record KeptNode(string Text, IReadOnlyList<KeptNode> Children);

/// <summary>An option of one of the part's selects: its stored value and its words.</summary>
public sealed record ConditionOption(string Value, string Text);

/// <summary>A section's fields in the Field select's optgroup (A07: by section, so like labels read apart).</summary>
public sealed record ConditionOptionGroup(string Title, IReadOnlyList<ConditionOption> Options);

/// <summary>Which control a row's Value is.</summary>
public enum ValueKind
{
    /// <summary>The test takes no value: "No value: this test needs none."</summary>
    None,

    /// <summary>No field chosen yet: a disabled select.</summary>
    Waiting,

    Select,
    Number,
    Date,
    Text
}

/// <summary>Lane A's Shown part (flow 21, T420): its state, its words, and its presses.</summary>
public partial class ConditionPart
{
    [Parameter, EditorRequired] public BuilderSchemaModel Schema { get; set; } = default!;

    [Parameter, EditorRequired] public BuilderSectionModel Section { get; set; } = default!;

    /// <summary>The field whose condition this is; null for the section's own.</summary>
    [Parameter] public BuilderFieldModel? Field { get; set; }

    /// <summary>Whether the caller may change the condition: <c>editor.CanWrite</c>, never the page's CanWrite (S10).</summary>
    [Parameter] public bool Writer { get; set; }

    /// <summary>The EPAs an EPA condition's Value offers (the preview's, N7).</summary>
    [Parameter] public IReadOnlyList<ActivityCatalogueOption>? EpaOptions { get; set; }

    [Parameter] public BuilderRefusal? Refusal { get; set; }

    /// <summary>Raised after every change to the condition model, so the page re-renders and its unsaved state follows.</summary>
    [Parameter] public EventCallback Changed { get; set; }

    /// <summary>Asks the page to move the focus to an id once it has rendered.</summary>
    [Parameter] public EventCallback<string> FocusRequested { get; set; }

    private BuilderConditionModel Condition => Field?.Condition ?? Section.Condition;

    /// <summary>The row's DOM id the ids are built on (<see cref="BuilderIds.SectionOwner" />, <see cref="BuilderIds.FieldOwner" />).</summary>
    private string Owner
    {
        get
        {
            var s = Schema.Sections.IndexOf(Section);
            return Field is null ? BuilderIds.SectionOwner(s) : BuilderIds.FieldOwner(s, Section.Fields.IndexOf(Field));
        }
    }

    private string OwnerKey => (Field?.Key ?? Section.Key).Trim();

    private string OwnerName => Field is null ? BuilderRefusal.Name(Section) : BuilderRefusal.Name(Field);

    private string RadioName => $"{BuilderIds.Shown(Owner)}-show";

    private string AlwaysId => $"{BuilderIds.Shown(Owner)}-always";

    private string OnlyWhenId => $"{BuilderIds.Shown(Owner)}-only";

    private string JoinName => $"{BuilderIds.Shown(Owner)}-join";

    private string JoinAllId => $"{JoinName}-all";

    private string JoinAnyId => $"{JoinName}-any";

    private string AddId => $"{BuilderIds.Shown(Owner)}-add";

    private string KeptToggleId => $"{BuilderIds.KeptRule(Owner)}-edit";

    private string ReplaceId => $"{BuilderIds.KeptRule(Owner)}-replace";

    private string PutBackId => $"{BuilderIds.KeptRule(Owner)}-putback";

    private bool JoinIsAll => Condition.Join == VisibilityJoin.AllOf;

    private ConditionFields Fields => ConditionFields.Of(Schema, EpaOptions);

    /// <summary>S17: the kept block on a kept rule, else the read line; each exists whenever it is named.</summary>
    private string ShownDescribedBy
        => Condition.OnlyWhen && Condition.IsKept ? BuilderIds.KeptRule(Owner) : BuilderIds.ShownRead(Owner);

    /// <summary>What Always keeps (S20): the rows that name a field, or the kept rule's conditions.</summary>
    private int KeptCount
        => Condition.IsKept
            ? BuilderConditionWords.KeptRule(Condition) is { } rule ? ShowIf.Leaves(rule).Count() : 1
            : Condition.FilledRows;

    private string EditorRead => BuilderConditionWords.EditorRead(Condition, Fields, OwnerKey);

    private bool NeverAllHold
    {
        get
        {
            var fields = Fields;
            return Condition.CanNeverAllHold(key => fields.Find(key)?.Type);
        }
    }

    /// <summary>A reader's words: "When Complication is not None, or is blank", or "Always".</summary>
    private string ReaderWords
        => Condition.OnlyWhen && !Condition.IsKept && BuilderConditionWords.RuleOf(Condition, OwnerKey) is { } rule
            ? $"When {BuilderConditionWords.Body(rule, Fields)}"
            : BuilderConditionWords.ReaderAlways;

    /// <summary>A reader's kept rule, as nested lists led by "When …".</summary>
    private KeptNode? ReaderKept
        => Condition.OnlyWhen && Condition.IsKept && BuilderConditionWords.KeptRule(Condition) is { } rule ? Tree(rule, Fields, "When ") : null;

    /// <summary>A writer's kept rule, led by "Shown when …".</summary>
    private KeptNode? WriterKept
        => BuilderConditionWords.KeptRule(Condition) is { } rule ? Tree(rule, Fields, "Shown when ") : null;

    private static KeptNode Tree(VisibilityRule rule, ConditionFields fields, string lead) => rule switch
    {
        VisibilityGroup group => new KeptNode(
            lead + (group.Join == VisibilityJoin.AllOf ? BuilderConditionWords.AllOfTheseHold : "any of these hold:"),
            group.Rules.Select(child => Inner(child, fields)).ToList()),
        VisibilityCondition leaf => new KeptNode(BuilderConditionWords.Leaf(leaf, fields), []),
        _ => new KeptNode(string.Empty, [])
    };

    private static KeptNode Inner(VisibilityRule rule, ConditionFields fields) => rule switch
    {
        VisibilityGroup group => new KeptNode(
            group.Join == VisibilityJoin.AllOf ? BuilderConditionWords.AllOfTheseHold : BuilderConditionWords.AnyOfTheseHolds,
            group.Rules.Select(child => Inner(child, fields)).ToList()),
        VisibilityCondition leaf => new KeptNode(BuilderConditionWords.Leaf(leaf, fields), []),
        _ => new KeptNode(string.Empty, [])
    };

    /// <summary>
    /// The Field select's groups (T4): every section's fields by label, the key in brackets, leaving out the field itself, and
    /// for a section's condition every field of its own (it would be hidden with it).
    /// </summary>
    private IReadOnlyList<ConditionOptionGroup> Choosable
        => Schema.Sections
            .Where(section => Field is not null || !ReferenceEquals(section, Section))
            .Select(section => new ConditionOptionGroup(
                BuilderRefusal.Name(section),
                section.Fields
                    .Where(candidate => !ReferenceEquals(candidate, Field))
                    .Select(candidate => new ConditionOption(candidate.Key.Trim(), $"{BuilderRefusal.Name(candidate)} ({candidate.Key.Trim()})"))
                    .ToList()))
            .Where(group => group.Options.Count > 0)
            .ToList();

    /// <summary>One row's ids, words at its controls, its tests and its value's control.</summary>
    private sealed record RowView(
        string FieldId,
        string TestId,
        string ValueId,
        bool FieldKnown,
        string? FieldWords,
        string? TestWords,
        string? ValueWords,
        IReadOnlyList<ConditionOption> Tests,
        ValueKind Input,
        IReadOnlyList<ConditionOption> Values);

    private RowView ViewOf(BuilderConditionRow row, int number)
    {
        var fields = Fields;
        var target = fields.Find(row.Field);
        var type = row.Field is null ? (FieldType?)null : target?.Type ?? FieldType.Text;
        var tests = BuilderConditionWords.TestOrder(type)
            .Select(test => new ConditionOption(ShowIf.OperatorName(test), BuilderConditionWords.TestWords(test, type)))
            .ToList();
        var known = ShowIf.TryParseOperator(row.Test, out var chosen);
        if (row.Test is not null && tests.All(option => option.Value != row.Test))
        {
            // R3-A17: a test the field's type does not take is kept only as the chosen, refused value.
            tests.Add(new ConditionOption(row.Test, known ? BuilderConditionWords.TestWords(chosen, type) : row.Test));
        }

        var takesNoValue = known && chosen is VisibilityOperator.IsSet or VisibilityOperator.IsNotSet;
        var input = row.Field is null ? ValueKind.Waiting
            : takesNoValue ? ValueKind.None
            : type switch
            {
                FieldType.Choice or FieldType.MultiChoice or FieldType.Epa or FieldType.Checkbox => ValueKind.Select,
                FieldType.Number or FieldType.Scale or FieldType.Likert or FieldType.Rating => ValueKind.Number,
                FieldType.Date => ValueKind.Date,
                _ => ValueKind.Text
            };

        var values = input == ValueKind.Select ? ValuesOf(target!, fields) : [];
        if (input == ValueKind.Select && row.Value is not null && values.All(option => option.Value != row.Value))
        {
            values = [.. values, new ConditionOption(row.Value, row.Value)];
        }

        var fieldId = BuilderIds.ConditionField(Owner, number);
        var testId = BuilderIds.ConditionTest(Owner, number);
        var valueId = BuilderIds.ConditionValue(Owner, number);
        return new RowView(
            fieldId, testId, valueId, target is not null,
            Refusal?.WordsAt(fieldId), Refusal?.WordsAt(testId), Refusal?.WordsAt(valueId),
            tests, input, values);
    }

    /// <summary>A Choice's options by label storing the value; an EPA's by the preview's label storing its id; ticked, unticked.</summary>
    private static IReadOnlyList<ConditionOption> ValuesOf(ConditionField field, ConditionFields fields) => field.Type switch
    {
        FieldType.Epa => fields.Epas.Select(epa => new ConditionOption(epa.Value, epa.Label)).ToList(),
        FieldType.Checkbox =>
        [
            new ConditionOption(ShowIf.CheckboxValues[0], BuilderConditionWords.Ticked),
            new ConditionOption(ShowIf.CheckboxValues[1], BuilderConditionWords.Unticked)
        ],
        _ => field.Options.Select(option => new ConditionOption(option.Value, option.Label)).ToList()
    };

    private static string InputType(ValueKind kind) => kind == ValueKind.Date ? "date" : "text";

    /// <summary>
    /// The test the select shows: the row's, else, while its field is unchosen, the first it offers, as a field's choice
    /// would arrive (the render sweep, T420: an empty row's Test had no option selected and drew blank; R3-A14 draws "is").
    /// </summary>
    private static string ShownTest(BuilderConditionRow row, RowView view)
        => row.Test ?? view.Tests.FirstOrDefault()?.Value ?? string.Empty;

    private static string? Invalid(string? words) => words is null ? null : "input-validation-error";

    private static string? AriaInvalid(string? words) => words is null ? null : "true";

    private static string? DescribedBy(string inputId, string? words) => words is null ? null : FieldRefusal.Id(inputId);

    // ---- the presses: each changes the model, then the page re-renders and moves the focus where the boards put it ----

    private async Task ChooseAlwaysAsync()
    {
        Condition.ChooseAlways();
        await Changed.InvokeAsync();
    }

    private async Task ChooseOnlyWhenAsync()
    {
        var first = Condition.ChooseOnlyWhen();
        await Changed.InvokeAsync();
        if (first is not null)
        {
            await FocusRequested.InvokeAsync(BuilderIds.ConditionField(Owner, Condition.Rows.IndexOf(first) + 1));
        }
    }

    private async Task ChooseJoinAsync(bool all)
    {
        Condition.Join = all ? VisibilityJoin.AllOf : VisibilityJoin.AnyOf;
        await Changed.InvokeAsync();
    }

    private async Task AddRowAsync()
    {
        var row = Condition.AddRow();
        await Changed.InvokeAsync();
        await FocusRequested.InvokeAsync(BuilderIds.ConditionField(Owner, Condition.Rows.IndexOf(row) + 1));
    }

    private async Task RemoveRowAsync(BuilderConditionRow row)
    {
        var next = Condition.RemoveRow(row);
        await Changed.InvokeAsync();
        await FocusRequested.InvokeAsync(next is null ? OnlyWhenId : BuilderIds.ConditionField(Owner, Condition.Rows.IndexOf(next) + 1));
    }

    private async Task ChooseFieldAsync(BuilderConditionRow row, string? key)
    {
        var type = string.IsNullOrWhiteSpace(key) ? (FieldType?)null : Fields.Find(key)?.Type ?? FieldType.Text;
        BuilderConditionModel.ChooseField(row, key, type);
        await Changed.InvokeAsync();
    }

    private async Task ChooseTestAsync(BuilderConditionRow row, string? test)
    {
        BuilderConditionModel.ChooseTest(row, test);
        await Changed.InvokeAsync();
    }

    private async Task ChooseValueAsync(BuilderConditionRow row, string? value)
    {
        BuilderConditionModel.ChooseValue(row, value);
        await Changed.InvokeAsync();
    }

    private async Task ToggleKeptJsonAsync()
    {
        Condition.ToggleKeptJson();
        await Changed.InvokeAsync();
        await FocusRequested.InvokeAsync(Condition.KeptJsonOpen ? BuilderIds.KeptJson(Owner) : KeptToggleId);
    }

    private async Task KeptJsonChangedAsync(string? text)
    {
        // Kept exactly as typed (Q12): Save draft reads it, and a JSON that does not read is refused at the box (R3-A13).
        // A box emptied out is an empty object, which the parser refuses in words, never a blank it cannot read.
        Condition.KeptJson = string.IsNullOrWhiteSpace(text) ? "{}" : text;
        await Changed.InvokeAsync();
    }

    private async Task ReplaceAsync()
    {
        Condition.Replace();
        await Changed.InvokeAsync();
        await FocusRequested.InvokeAsync(BuilderIds.ConditionField(Owner, 1));
    }

    private async Task PutBackAsync()
    {
        Condition.PutBack();
        await Changed.InvokeAsync();
        await FocusRequested.InvokeAsync(KeptToggleId);
    }
}
