using System.Globalization;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// A field a condition may name, as its words need it (flow 21, T420, lane A): its key, its label, its type, its options and
/// the title of the section that holds it.
/// </summary>
internal sealed record ConditionField(string Key, string Label, FieldType Type, IReadOnlyList<FieldOption> Options, string SectionTitle);

/// <summary>
/// The fields of a form, for a condition's words and pickers (flow 21, T420, lane A): built from the builder's model (the
/// page) or from a parsed schema (Publish), so the two read a condition alike.
/// </summary>
internal sealed class ConditionFields
{
    private readonly IReadOnlyList<ConditionField> _fields;
    private readonly IReadOnlyList<ActivityCatalogueOption> _epas;

    private ConditionFields(IReadOnlyList<ConditionField> fields, IReadOnlyList<ActivityCatalogueOption>? epas)
    {
        _fields = fields;
        _epas = epas ?? [];
    }

    public IReadOnlyList<ConditionField> All => _fields;

    public static ConditionFields Of(BuilderSchemaModel schema, IReadOnlyList<ActivityCatalogueOption>? epas = null)
        => new(
            schema.Sections
                .SelectMany(section => section.Fields.Select(field => new ConditionField(
                    field.Key.Trim(),
                    BuilderRefusal.Name(field),
                    field.Type,
                    field.Type == FieldType.User ? [] : BuilderSchemaModel.ParseOptions(field.OptionsText),
                    BuilderRefusal.Name(section))))
                .ToList(),
            epas);

    public static ConditionFields Of(FormSchema schema)
        => new(
            schema.Sections
                .SelectMany(section => section.Fields.Select(field => new ConditionField(
                    field.Key, string.IsNullOrWhiteSpace(field.Label) ? field.Key : field.Label.Trim(), field.Type, field.Options, section.Title.Trim())))
                .ToList(),
            null);

    /// <summary>The field <paramref name="key" /> names (the first, keys being unique once a type saves), or null.</summary>
    public ConditionField? Find(string? key)
        => key is null ? null : _fields.FirstOrDefault(field => string.Equals(field.Key, key.Trim(), StringComparison.Ordinal));

    /// <summary>
    /// The field as a read names it (Q20, as <c>FormSchema.FieldLabel</c> does): its label, with its section's title in
    /// brackets only when another field of the form has the same label; the key itself for a field the form does not hold.
    /// </summary>
    public string NameOf(string key)
    {
        if (Find(key) is not { } field)
        {
            return key;
        }

        var shared = _fields.Count(other => string.Equals(other.Label, field.Label, StringComparison.OrdinalIgnoreCase)) > 1;
        return shared ? $"{field.Label} ({field.SectionTitle})" : field.Label;
    }

    /// <summary>The EPAs an EPA condition's Value offers (the preview's).</summary>
    public IReadOnlyList<ActivityCatalogueOption> Epas => _epas;

    /// <summary>A stored value as a read says it: a choice's option label, an EPA's code, a checkbox's ticked; else as stored.</summary>
    public string ValueWords(ConditionField? field, string? value)
    {
        if (value is null)
        {
            return string.Empty;
        }

        switch (field?.Type)
        {
            case FieldType.Choice or FieldType.MultiChoice:
                return field.Options.FirstOrDefault(option => string.Equals(option.Value, value, StringComparison.Ordinal))?.Label ?? value;
            case FieldType.Epa:
                var epa = _epas.FirstOrDefault(option => string.Equals(option.Value, value, StringComparison.Ordinal));
                return epa is null ? value : BuilderConditionWords.EpaCode(epa.Label);
            default:
                return value;
        }
    }
}

/// <summary>
/// Lane A's words (flow 21, T420): the Shown part, a condition in words, the preview's hidden line, the Section part, and
/// the Form's Publish lines. The refusals' words are § 0's (<see cref="ActivityTypeEditWords" />).
/// </summary>
internal static class BuilderConditionWords
{
    // ---- the Shown part (Q3, Q4, T1, T2; R3-A01–A18) ----

    public const string Shown = "Shown";

    public const string ShowThisField = "Show this field";

    public const string ShowThisSection = "Show this section";

    public const string Always = "Always";

    public const string OnlyWhen = "Only when…";

    public const string ShownWhenLegend = "Shown when";

    public const string AllHold = "all of these hold";

    public const string AnyHold = "any of these hold";

    public const string FieldLabel = "Field";

    public const string TestLabel = "Test";

    public const string ValueLabel = "Value";

    public const string Remove = "Remove";

    public const string AddCondition = "Add a condition";

    public const string ChooseAField = "Choose a field";

    public const string ChooseAValue = "Choose a value";

    /// <summary>R3-A16: the group a field the form no longer holds is kept under, chosen and refused.</summary>
    public const string NotInTheForm = "Not in the form";

    public static string NotInTheFormOption(string key) => $"{key} (not in the form)";

    public const string NoValue = "No value: this test needs none.";

    /// <summary>A Checkbox condition's Value (the § 0 review): ticked is <c>true</c>, unticked <c>false</c>.</summary>
    public const string Ticked = "ticked";

    public const string Unticked = "unticked";

    public static string ConditionLegend(int number) => string.Create(CultureInfo.InvariantCulture, $"Condition {number}");

    public static string RemoveName(int number, string owner) => string.Create(CultureInfo.InvariantCulture, $"Remove condition {number} of {owner}");

    public static string AddName(string owner) => $"Add a condition to {owner}";

    public const string ShownAlways = "Shown always.";

    /// <summary>S20, A5 (R3-A05b): Always on a part holding conditions keeps them until Save draft.</summary>
    public static string KeptUntilSave(int count) => count == 1
        ? "Your condition is kept until you save the draft: choose Only when… to bring it back."
        : string.Create(CultureInfo.InvariantCulture, $"Your {count} conditions are kept until you save the draft: choose Only when… to bring them back.");

    /// <summary>A12, M11 (R3-A05): rows under all of that cannot all hold.</summary>
    public static string NeverAllHold(string owner) => $"These can never all hold, so {owner} would never show.";

    // ---- the kept rule (Q12; R3-A11–A14) ----

    public static string KeptRowRead(int levels) => $"Shown by a rule kept as written: {LevelWords(levels)} deep.";

    public static string KeptSentence(int levels) => $"This rule is {LevelWords(levels)} deep, and this editor writes one. Wombat keeps it as written.";

    public const string EditThisRuleAsJson = "Edit this rule as JSON";

    public const string CloseTheJson = "Close the JSON";

    public const string ReplaceIt = "Replace it";

    public const string PutBack = "Put back the kept rule";

    public static string EditThisRuleAsJsonName(string owner) => $"Edit this rule as JSON: {owner}";

    public static string CloseTheJsonName(string owner) => $"Close the JSON: {owner}";

    public static string ReplaceItName(string owner) => $"Replace it: the rule on {owner}";

    public static string PutBackName(string owner) => $"Put back the kept rule on {owner}";

    public const string RuleAsJsonLabel = "This rule as JSON";

    public const string RuleAsJsonHelp = "Save draft reads it. Wombat keeps it as you write it here.";

    public const string KeptGoes = "The rule kept as written goes when you save the draft.";

    public const string AllOfTheseHold = "all of these hold:";

    public const string AnyOfTheseHolds = "any of these holds:";

    public static string KeptLead(VisibilityJoin join) => $"Shown when {(join == VisibilityJoin.AllOf ? AllOfTheseHold : "any of these hold:")}";

    // ---- a reader's View (R3-A15, R3-A18) ----

    public const string ReaderAlways = "Always";

    // ---- the preview (T3, A9, A12) ----

    public static string HiddenNow(IReadOnlyList<string> labels)
        => $"Hidden now by its condition: {ActivityTypeEditWords.JoinAnd(labels)}.";

    // ---- the Section part: Move to section… (Q6, S1, A10; R3-B01–B03) ----

    public const string SectionLegend = "Section";

    public const string MoveToLabel = "Move to";

    public const string ChooseASection = "Choose a section";

    public const string MoveHelp =
        "It goes to the end of that section. Its key, label and rules stay as they are, and so does every condition, move " +
        "and setting that names it. A field with no rule of its own takes its new section's rule and condition.";

    public const string Move = "Move";

    public static string MoveTo(string section) => $"Move to {section}";

    public const string ChooseASectionReason = "Choose a section to move it to.";

    public static string OneSection(string field) => $"This form has one section, so {field} cannot move. Add a section to move it.";

    public static string OnlyFieldIn(string field, string section)
        => $"{field} is the only field in {section}, and a section needs at least one. Add another field to {section} first.";

    /// <summary>NEW (lane A's review): a destination left out because its condition reads the field.</summary>
    public static string NotOffered(string section, string field)
        => $"{section} is not offered: its condition reads {field}, so {field} would hide it and it would never open.";

    /// <summary>NEW (lane A's review): every other section's condition reads the field.</summary>
    public static string NowhereToMove(string field) => $"{field} cannot move: every other section's condition reads it.";

    public static string MovedTo(string section) => $"Moved to {section}, at its end.";

    // ---- what the page refuses before sending (NEW) ----

    public const string RowNeedsAField = "Choose a field for this condition, or remove it.";

    public const string OnlyRowNeedsAField = "Choose a field for this condition, or choose Always.";

    public const string RowNeedsAValue = "Give this condition a value, or choose a test that needs none.";

    public static string NotANumber(string value) => $"'{value}' is not a number. Write a number, or choose another test.";

    // ---- Publish (Q16, S1, S11, A11) ----

    public static string FieldMoves(string label, string from, string to) => $"Field '{label}' moves from '{from}' to '{to}'.";

    public static string FieldFollows(string label, string section, bool rule, bool condition)
        => $"Field '{label}' moves into '{section}', whose {(rule && condition ? "rule and condition" : rule ? "rule" : "condition")} it now follows.";

    public static string ShownOnlyWhen(bool section, string name, string read)
        => $"{(section ? "Section" : "Field")} '{name}' will be shown only when {read}.";

    public static string ShownAlwaysFromNow(bool section, string name)
        => $"{(section ? "Section" : "Field")} '{name}' will always be shown.";

    public static string RatingCanBeHidden(string label)
        => $"Field '{label}' is the form's rating field, and its condition can now hide it: an activity may be completed without it.";

    // ---- a condition in words (Q3, Q4, Q17, Q20, S38; T2) ----

    /// <summary>A test's words for a field of <paramref name="type" /> (T2; Multi-choice's includes; null type as Text).</summary>
    public static string TestWords(VisibilityOperator @operator, FieldType? type) => @operator switch
    {
        VisibilityOperator.EqualTo => type == FieldType.MultiChoice ? "includes" : "is",
        VisibilityOperator.NotEqualTo => type == FieldType.MultiChoice ? "does not include" : "is not",
        VisibilityOperator.IsSet => "is filled in",
        VisibilityOperator.IsNotSet => "is not filled in",
        VisibilityOperator.GreaterThan => "is more than",
        VisibilityOperator.LessThan => "is less than",
        _ => @operator.ToString()
    };

    /// <summary>The Test list's order (N4: the boards', not the unknown-operator sentence's).</summary>
    public static IReadOnlyList<VisibilityOperator> TestOrder(FieldType? type)
    {
        var allowed = type is { } known ? ShowIf.OperatorsFor(known) : ShowIf.OperatorsFor(FieldType.Text);
        VisibilityOperator[] order =
        [
            VisibilityOperator.EqualTo, VisibilityOperator.NotEqualTo, VisibilityOperator.GreaterThan, VisibilityOperator.LessThan,
            VisibilityOperator.IsSet, VisibilityOperator.IsNotSet
        ];
        return order.Where(allowed.Contains).ToList();
    }

    /// <summary>"Audience is Registrars", "Complication is not None, or is blank" (Q17), "Consent is ticked".</summary>
    public static string Leaf(VisibilityCondition leaf, ConditionFields fields)
    {
        var field = fields.Find(leaf.Field);
        var name = fields.NameOf(leaf.Field);
        if (field?.Type == FieldType.Checkbox && leaf.Operator is VisibilityOperator.EqualTo or VisibilityOperator.NotEqualTo)
        {
            var ticked = string.Equals(leaf.Value, "true", StringComparison.OrdinalIgnoreCase) == (leaf.Operator == VisibilityOperator.EqualTo);
            var words = $"{name} {ActivityTypeEditWords.CheckboxTest(ticked)}";
            return leaf.Operator == VisibilityOperator.NotEqualTo ? $"{words}, or is blank" : words;
        }

        var test = TestWords(leaf.Operator, field?.Type);
        var read = leaf.Operator is VisibilityOperator.IsSet or VisibilityOperator.IsNotSet
            ? $"{name} {test}"
            : $"{name} {test} {fields.ValueWords(field, leaf.Value)}";

        // Q17: "is not" holds while the field is blank (ShowIf on an unset value), so the read says so.
        return leaf.Operator == VisibilityOperator.NotEqualTo ? $"{read}, or is blank" : read;
    }

    /// <summary>A rule of one level as a sentence's body: "Audience is Registrars", "any of: A; B" (no lead, no stop).</summary>
    public static string Body(VisibilityRule rule, ConditionFields fields) => rule switch
    {
        VisibilityCondition leaf => Leaf(leaf, fields),
        VisibilityGroup group => $"{(group.Join == VisibilityJoin.AllOf ? "all of" : "any of")}: {string.Join("; ", group.Rules.Select(child => Body(child, fields)))}",
        _ => string.Empty
    };

    /// <summary>The read under a row's meta line and in the editor: "Shown when …." or the kept rule's line; null on Always.</summary>
    public static string? RowRead(BuilderConditionModel condition, ConditionFields fields, string ownerKey)
    {
        if (!condition.OnlyWhen)
        {
            return null;
        }

        if (condition.IsKept)
        {
            return KeptRowRead(KeptLevels(condition));
        }

        return RuleOf(condition, ownerKey) is { } rule ? $"Shown when {Body(rule, fields)}." : null;
    }

    /// <summary>The editor's read: as <see cref="RowRead" />, "Shown always." where there is none (S17).</summary>
    public static string EditorRead(BuilderConditionModel condition, ConditionFields fields, string ownerKey)
        => condition.OnlyWhen && !condition.IsKept && RuleOf(condition, ownerKey) is { } rule ? $"Shown when {Body(rule, fields)}." : ShownAlways;

    /// <summary>The rows as a rule, leaving out a row the Domain would refuse (its refusal says why at save); null for none.</summary>
    public static VisibilityRule? RuleOf(BuilderConditionModel condition, string ownerKey)
    {
        var leaves = condition.Rows
            .Where(row => !string.IsNullOrWhiteSpace(row.Field) && !string.IsNullOrWhiteSpace(row.Test))
            .Select(row => LeafOf(row, ownerKey))
            .OfType<VisibilityRule>()
            .ToList();
        return leaves.Count == 0 ? null : ShowIf.Group(condition.Join, leaves);
    }

    private static VisibilityCondition? LeafOf(BuilderConditionRow row, string ownerKey)
    {
        if (ShowIf.TryParseOperator(row.Test, out var @operator) &&
            @operator is VisibilityOperator.IsSet or VisibilityOperator.IsNotSet)
        {
            return new VisibilityCondition(row.Field!.Trim(), @operator, null);
        }

        try
        {
            return ShowIf.Create(string.IsNullOrWhiteSpace(ownerKey) ? "this" : ownerKey, row.Field!, row.Test!, string.IsNullOrEmpty(row.Value) ? null : row.Value);
        }
        catch (SchemaParseException)
        {
            // Not yet a condition (no value; a word under a number test): read as typed, so the line follows the select.
            return ShowIf.TryParseOperator(row.Test, out var known)
                ? new VisibilityCondition(row.Field!.Trim(), known, string.IsNullOrEmpty(row.Value) ? "…" : row.Value)
                : null;
        }
    }

    /// <summary>How many group levels a kept rule holds (its JSON as written, else 3, the most a kept rule may hold).</summary>
    public static int KeptLevels(BuilderConditionModel condition)
        => KeptRule(condition) is { } rule ? ShowIf.GroupLevels(rule) : ShowIf.MaxGroupLevels;

    /// <summary>The kept rule as its JSON reads, or null while the JSON does not parse.</summary>
    public static VisibilityRule? KeptRule(BuilderConditionModel condition)
    {
        if (string.IsNullOrWhiteSpace(condition.KeptJson))
        {
            return null;
        }

        try
        {
            return FormSchemaParser.ParseVisibilityRule(condition.KeptJson, "kept");
        }
        catch (SchemaParseException)
        {
            return null;
        }
    }

    /// <summary>"two levels", "three levels".</summary>
    public static string LevelWords(int levels) => levels switch
    {
        1 => "one level",
        2 => "two levels",
        3 => "three levels",
        _ => string.Create(CultureInfo.InvariantCulture, $"{levels} levels")
    };

    /// <summary>"PAED-015" from "PAED-015 — Resuscitating a child" (the preview's label, <c>EpaOptionLabel</c>).</summary>
    public static string EpaCode(string label)
    {
        var dash = label.IndexOf(" — ", StringComparison.Ordinal);
        return dash > 0 ? label[..dash] : label;
    }
}
