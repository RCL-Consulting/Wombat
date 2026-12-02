using System.Text.Json;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Identity;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

internal sealed class BuilderSchemaModel
{
    public List<BuilderSectionModel> Sections { get; } = [];

    /// <summary>
    /// The root pointer at the field recording when the encounter happened (T119), and the one at the
    /// field carrying the entrustment rating (T126).
    /// </summary>
    /// <remarks>
    /// Carried through the builder round-trip, for the same reason <see cref="BuilderSectionModel.EditableBy" />
    /// is. T119 and T126 both added a root property and neither extended this model, so
    /// <c>ToJson</c> called the two-argument <c>FormSchema</c> constructor and every draft an operator
    /// saved from the Form tab silently erased both (T133). The loss was invisible: the JSON parsed,
    /// the builder rendered, the publish succeeded, and the type quietly stopped dating its activities
    /// by the encounter and stopped saying which ladder it rated on.
    /// </remarks>
    public string? ObservationDateField { get; set; }

    /// <inheritdoc cref="ObservationDateField" />
    public string? RatedLevelField { get; set; }

    /// <summary>
    /// The root pointer at the <c>epa</c> field naming the EPA this activity is evidence for (T137).
    /// </summary>
    /// <remarks>
    /// Carried through the round-trip from the day it existed, which T119 and T126 were not (T133). Losing it on a save
    /// would be worse than losing either of those: a type whose credit reads an EPA field refuses to save without it,
    /// so the Form tab would make the type unsaveable rather than merely quieter.
    /// </remarks>
    public string? EvidenceEpaField { get; set; }

    public static BuilderSchemaModel Parse(string schemaJson)
    {
        var schema = FormSchemaParser.Parse(schemaJson);
        var model = new BuilderSchemaModel
        {
            ObservationDateField = schema.ObservationDateField,
            RatedLevelField = schema.RatedLevelField,
            EvidenceEpaField = schema.EvidenceEpaField
        };

        foreach (var section in schema.Sections)
        {
            model.Sections.Add(new BuilderSectionModel
            {
                Key = section.Key,
                Title = section.Title,
                ShowIfField = section.ShowIf?.Field,
                ShowIfOperator = section.ShowIf is { } sectionCondition ? ShowIf.OperatorName(sectionCondition.Operator) : null,
                ShowIfValue = section.ShowIf?.Value,
                EditableBy = RuleText(section.EditableBy),
                Fields = section.Fields.Select(field => new BuilderFieldModel
                {
                    Key = field.Key,
                    Type = field.Type,
                    Label = field.Label,
                    HelpText = field.HelpText,
                    Required = field.Required,
                    OptionsText = FormatOptions(field.Options),
                    CatalogueKey = field.CatalogueKey,
                    ScaleKey = field.ScaleKey,
                    NomineeRole = field.NomineeRole,
                    Min = field.Validation?.Min?.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    Max = field.Validation?.Max?.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    Regex = field.Validation?.Regex,
                    MinLength = field.Validation?.MinLength?.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    MaxLength = field.Validation?.MaxLength?.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    ShowIfField = field.ShowIf?.Field,
                    ShowIfOperator = field.ShowIf is { } fieldCondition ? ShowIf.OperatorName(fieldCondition.Operator) : null,
                    ShowIfValue = field.ShowIf?.Value,
                    EditableBy = RuleText(field.EditableBy)
                }).ToList()
            });
        }

        return model;
    }

    public string ToJson()
    {
        var sections = BuildSections();

        // A pointer whose target no longer exists is DROPPED rather than emitted, and only then.
        // FormSchemaParser refuses an orphaned pointer, ActivityType.SaveDraft runs it, and the Form
        // tab is the only schema-authoring path there is -- so emitting one after the admin deleted
        // its field would make the type permanently unsaveable through the only door. Dropping it is
        // not the silent loss this task fixes: that dropped EVERY pointer on EVERY save. This drops
        // one whose field is gone, and GetPublishWarnings says so. (T133)
        var schema = new FormSchema(
            1,
            sections,
            PointerIfStillValid(sections, ObservationDateField, FieldType.Date),
            PointerIfStillValid(sections, RatedLevelField, FieldType.Scale),
            PointerIfStillValid(sections, EvidenceEpaField, FieldType.Epa));

        return FormSchemaParser.Serialize(schema);
    }

    /// <summary>
    /// The pointer when it still names a field of the right type in this draft, otherwise null.
    /// </summary>
    private static string? PointerIfStillValid(
        IReadOnlyList<FormSection> sections,
        string? pointer,
        FieldType requiredType)
    {
        if (string.IsNullOrWhiteSpace(pointer))
        {
            return null;
        }

        var target = sections
            .SelectMany(section => section.Fields)
            .FirstOrDefault(field => string.Equals(field.Key, pointer, StringComparison.Ordinal));

        return target?.Type == requiredType ? pointer : null;
    }

    private List<FormSection> BuildSections()
    {
        return Sections.Select(section => new FormSection(
                NormalizeKey(section.Key, "section"),
                section.Title.Trim(),
                BuildVisibility(section, null),
                section.Fields.Select(field => new FormField(
                    NormalizeKey(field.Key, "field"),
                    field.Type,
                    field.Label.Trim(),
                    NullIfWhiteSpace(field.HelpText),
                    field.Required,
                    // A User field's people come from the directory (T102); publish refuses inline options on one, so a
                    // field switched to User drops what it offered as a Choice rather than becoming unsaveable.
                    field.Type == FieldType.User ? [] : ParseOptions(field.OptionsText),
                    field.Type == FieldType.User ? null : NullIfWhiteSpace(field.CatalogueKey),
                    NullIfWhiteSpace(field.ScaleKey),
                    // Only a User field names a person, and the parser refuses a role anywhere else. Kept on the model,
                    // so switching a field away from User and back restores it, and emitted only while it is a User
                    // field, like PointerIfStillValid. (T102)
                    field.Type == FieldType.User ? NullIfWhiteSpace(field.NomineeRole) : null,
                    BuildValidation(field),
                    BuildVisibility(section, field),
                    ParseRule(field.EditableBy)))
                .ToList(),
                ParseRule(section.EditableBy)))
            .ToList();
    }

    /// <summary>A stored rule as the builder's input shows it: the grammar as <c>ActorRuleMatcher</c> reads it (T418).</summary>
    private static string? RuleText(ActorRule? rule) => rule is null ? null : ActorRuleParser.Serialize(rule);

    /// <summary>
    /// The rule an <c>editable_by</c> input holds, or null when it is blank (the default). A rule that does not parse throws
    /// <see cref="InvalidOperationException" />: the page refuses it in words before it sends (<see cref="EditableByProblem" />),
    /// so only a preview reaches this with one.
    /// </summary>
    private static ActorRule? ParseRule(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        try
        {
            return ActorRuleParser.Parse(text);
        }
        catch (WorkflowParseException exception)
        {
            throw new InvalidOperationException(exception.Message, exception);
        }
    }

    /// <summary>
    /// Why an <c>editable_by</c> input cannot be saved, in words, or null when it can (T418): it does not follow the grammar,
    /// names a role Wombat does not hold or a scope it does not know, or a <c>field:</c> part names no person field of this
    /// draft (which publish refuses too, <c>ActorFieldRules.EnsurePublishable</c>).
    /// </summary>
    public string? EditableByProblem(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        ActorRule rule;
        try
        {
            rule = ActorRuleParser.Parse(text);
        }
        catch (WorkflowParseException)
        {
            return ActivityTypeEditWords.EditableByGrammar;
        }

        var personFields = Sections.SelectMany(section => section.Fields)
            .Where(field => field.Type == FieldType.User)
            .Select(field => field.Key.Trim())
            .ToHashSet(StringComparer.Ordinal);

        // The role and scope names are ActorRuleNames', the one list the matcher and the save's check read too.
        if (ActorRuleNames.UnknownRole(rule) is { } role)
        {
            return ActivityTypeEditWords.EditableByNoSuchRole(role);
        }

        if (ActorRuleNames.UnknownScope(rule) is { } scope)
        {
            return ActivityTypeEditWords.EditableByNoSuchScope(scope);
        }

        return Wombat.Domain.Activities.ActorFieldRules.FieldNamesOf(rule).FirstOrDefault(name => !personFields.Contains(name)) is { } notAPerson
            ? ActivityTypeEditWords.EditableByNotAPersonField(notAPerson)
            : null;
    }

    /// <summary>
    /// Who an <c>editable_by</c> input lets fill in its section or field, in words (<see cref="ActorRuleWords" />), with
    /// <paramref name="whenBlank" /> for an empty input; null when the input cannot be read (its refusal says why) or
    /// cannot be put in words (the input itself is then the read).
    /// </summary>
    public string? EditableByWords(string? text, string whenBlank)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return whenBlank;
        }

        if (EditableByProblem(text) is not null)
        {
            return null;
        }

        var labels = Sections.SelectMany(section => section.Fields)
            .GroupBy(field => field.Key.Trim(), StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First().Label.Trim(), StringComparer.Ordinal);
        var (words, worded) = ActorRuleWords.Describe(
            ActorRuleParser.Parse(text),
            key => labels.TryGetValue(key, out var label) && label.Length > 0 ? label : null);
        return worded ? words : null;
    }



    /// <summary>
    /// A default key no field in the schema uses yet (T102). Publish refuses a key declared twice, so the builder must
    /// not propose one: numbering per section gave every new section's first field the same key.
    /// </summary>
    public string NextFieldKey()
        => NextKey("field", Sections.SelectMany(section => section.Fields).Select(field => field.Key));

    /// <inheritdoc cref="NextFieldKey" />
    public string NextSectionKey()
        => NextKey("section", Sections.Select(section => section.Key));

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

    /// <summary>
    /// What publishing <paramref name="draftSchemaJson" /> over <paramref name="publishedSchemaJson" /> changes for the form,
    /// in words (T398, flow 17, N1, T324): every field, type, role and setting by its label, never by its key or its enum.
    /// </summary>
    /// <remarks>
    /// A field present in both is named by the draft's label, where the two differ; a field the draft dropped by the
    /// published one's (R3-0-spec-2's GetPublishWarnings row). A setting is named by the label of the field it points at,
    /// looked up the same way. A role is a person with its article, "an Assessor" (T24).
    /// </remarks>
    public static IReadOnlyList<string> GetPublishWarnings(string? publishedSchemaJson, string draftSchemaJson)
    {
        if (string.IsNullOrWhiteSpace(publishedSchemaJson))
        {
            return [];
        }

        var published = FormSchemaParser.Parse(publishedSchemaJson);
        var draft = FormSchemaParser.Parse(draftSchemaJson);
        var warnings = new List<string>();

        foreach (var publishedSection in published.Sections)
        {
            var draftSection = draft.Sections.SingleOrDefault(section => section.Key == publishedSection.Key);
            if (draftSection is null)
            {
                warnings.Add($"Section '{publishedSection.Title}' will be removed.");
                continue;
            }

            foreach (var publishedField in publishedSection.Fields)
            {
                var draftField = draftSection.Fields.SingleOrDefault(field => field.Key == publishedField.Key);
                if (draftField is null)
                {
                    warnings.Add($"Field '{publishedField.Label}' will be removed.");
                    continue;
                }

                var label = draftField.Label;
                if (draftField.Type != publishedField.Type)
                {
                    // No quotes round a type (N1): "changes type from Long text to Text".
                    warnings.Add(
                        $"Field '{label}' changes type from {ActivityTypeEditWords.FieldTypeLabel(publishedField.Type)} " +
                        $"to {ActivityTypeEditWords.FieldTypeLabel(draftField.Type)}.");
                }

                if (!publishedField.Required && draftField.Required)
                {
                    warnings.Add($"Field '{label}' becomes required.");
                }

                // Compared as the requirement each declares: an absent role IS Assessor, so spelling the default out
                // changes nothing and is not warned about.
                if (publishedField.Type == FieldType.User &&
                    draftField.Type == FieldType.User &&
                    !string.Equals(
                        publishedField.NomineeRole ?? WombatRoles.Assessor,
                        draftField.NomineeRole ?? WombatRoles.Assessor,
                        StringComparison.Ordinal))
                {
                    warnings.Add(
                        $"Field '{label}' will name {ActivityTypeEditWords.RoleWithArticle(draftField.NomineeRole ?? WombatRoles.Assessor)} " +
                        $"instead of {ActivityTypeEditWords.RoleWithArticle(publishedField.NomineeRole ?? WombatRoles.Assessor)}. " +
                        "Activities already filed keep the person they named.");
                }
            }
        }

        // The root pointers, which this diff never mentioned. They are the settings whose loss is
        // silent by construction -- nothing on the form changes, nothing refuses, and the feature just
        // stops. An operator who deletes a pointed-at field sees the field removal warned above and
        // had no way to know the pointer went with it. (T133)
        string LabelOf(string key) => LabelIn(draft, key) ?? LabelIn(published, key) ?? key;
        AddPointerWarning(warnings, "encounter date", published.ObservationDateField, draft.ObservationDateField, LabelOf);
        AddPointerWarning(warnings, "entrustment rating", published.RatedLevelField, draft.RatedLevelField, LabelOf);
        AddPointerWarning(warnings, "EPA", published.EvidenceEpaField, draft.EvidenceEpaField, LabelOf);

        return warnings;
    }

    /// <summary>
    /// The labels of the published fields the draft removes, in the published order (T398, R3-E04's pinned line: "with
    /// Audience as they filed it"). A removed section's fields count as removed.
    /// </summary>
    public static IReadOnlyList<string> RemovedFieldLabels(string? publishedSchemaJson, string draftSchemaJson)
    {
        if (string.IsNullOrWhiteSpace(publishedSchemaJson))
        {
            return [];
        }

        var published = FormSchemaParser.Parse(publishedSchemaJson);
        var draft = FormSchemaParser.Parse(draftSchemaJson);
        return published.Sections
            .SelectMany(section => section.Fields.Select(field => (section.Key, Field: field)))
            .Where(pair => draft.Sections.SingleOrDefault(section => section.Key == pair.Key)?.Fields
                .Any(field => field.Key == pair.Field.Key) != true)
            .Select(pair => pair.Field.Label)
            .ToList();
    }

    private static string? LabelIn(FormSchema schema, string key)
        => schema.Sections.SelectMany(section => section.Fields)
            .FirstOrDefault(field => string.Equals(field.Key, key, StringComparison.Ordinal))?.Label;

    /// <summary>
    /// The section's (or, with <paramref name="field" />, the field's) <c>show_if</c>, through the Domain's one reading of it
    /// (T421): the operator is written by its canonical name, and one outside the set, or a value the operator cannot take,
    /// refuses the save at the section or field that holds it, as the server's parse would.
    /// </summary>
    private static VisibilityCondition? BuildVisibility(BuilderSectionModel section, BuilderFieldModel? field)
    {
        var (conditionField, @operator, value) = field is null
            ? (section.ShowIfField, section.ShowIfOperator, section.ShowIfValue)
            : (field.ShowIfField, field.ShowIfOperator, field.ShowIfValue);
        if (string.IsNullOrWhiteSpace(conditionField) || string.IsNullOrWhiteSpace(@operator))
        {
            return null;
        }

        var sectionKey = section.Key.Trim();
        var fieldKey = field?.Key.Trim();
        try
        {
            return ShowIf.Create(fieldKey ?? sectionKey, conditionField, @operator, NullIfWhiteSpace(value));
        }
        catch (SchemaParseException exception)
        {
            throw new SchemaParseException(
                exception.Message,
                [exception.Places[0] with { SectionKey = sectionKey, FieldKeys = fieldKey is null ? [] : [fieldKey] }]);
        }
    }

    private static FieldValidation? BuildValidation(BuilderFieldModel field)
    {
        var hasValue =
            !string.IsNullOrWhiteSpace(field.Min) ||
            !string.IsNullOrWhiteSpace(field.Max) ||
            !string.IsNullOrWhiteSpace(field.Regex) ||
            !string.IsNullOrWhiteSpace(field.MinLength) ||
            !string.IsNullOrWhiteSpace(field.MaxLength);

        if (!hasValue)
        {
            return null;
        }

        return new FieldValidation(
            ParseDecimal(field.Min),
            ParseDecimal(field.Max),
            NullIfWhiteSpace(field.Regex),
            ParseInt(field.MinLength),
            ParseInt(field.MaxLength));
    }

    /// <summary>
    /// The Options box's text for <paramref name="options" />: one per line, a labelled option as <c>value | Label</c>.
    /// </summary>
    /// <remarks>
    /// The inverse of <see cref="ParseOptions" />, so opening a type and saving it keeps every value and every label.
    /// Joining only the values would publish a labelled seed unlabelled on its first operator save, and the form would
    /// show keys again. It is exact because <see cref="FormSchemaParser" /> refuses the only two things a line could
    /// not carry: a line break anywhere, and a <see cref="FieldOption.LabelSeparator" /> in a value.
    /// </remarks>
    internal static string FormatOptions(IReadOnlyList<FieldOption> options)
        => string.Join(
            Environment.NewLine,
            options.Select(option => option.IsLabelled
                ? $"{option.Value} {FieldOption.LabelSeparator} {option.Label}"
                : option.Value));

    /// <summary>
    /// The options the Options box declares, one per line. A line holding <c>|</c> is its value before the first bar
    /// and its label after; any other line is a bare value, its own label.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A comma is text, never a separator, in a value as in a label (T191): "Notes, letters and charts" is one option.
    /// Splitting on commas, as the box once did, would split a bare value that holds one on every save.
    /// </para>
    /// <para>
    /// A value given twice is passed on, not dropped: <see cref="FormSchemaParser" /> refuses it by name, in the live
    /// preview and at save. Keeping the first line and saying nothing would lose what the operator typed.
    /// </para>
    /// </remarks>
    internal static IReadOnlyList<FieldOption> ParseOptions(string? optionsText)
    {
        if (string.IsNullOrWhiteSpace(optionsText))
        {
            return [];
        }

        return optionsText
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .SelectMany(ParseOptionLine)
            .ToArray();
    }

    private static IEnumerable<FieldOption> ParseOptionLine(string line)
    {
        var separator = line.IndexOf(FieldOption.LabelSeparator);
        if (separator < 0)
        {
            return [FieldOption.Unlabelled(line)];
        }

        var value = line[..separator].Trim();
        var label = line[(separator + 1)..].Trim();
        if (value.Length == 0)
        {
            return [];
        }

        return [label.Length == 0 ? FieldOption.Unlabelled(value) : new FieldOption(value, label)];
    }

    internal static string BuildDisplayFieldsJson(BuilderSchemaModel schema)
    {
        var keys = schema.Sections
            .SelectMany(section => section.Fields)
            .Take(3)
            .Select(field => field.Key)
            .Where(key => !string.IsNullOrWhiteSpace(key))
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        return JsonSerializer.Serialize(keys);
    }

    private static void AddPointerWarning(
        List<string> warnings, string what, string? published, string? draft, Func<string, string> labelOf)
    {
        if (string.Equals(published, draft, StringComparison.Ordinal))
        {
            return;
        }

        if (published is not null && draft is null)
        {
            warnings.Add($"This form will stop recording which field carries the {what}.");
            return;
        }

        if (published is null)
        {
            warnings.Add($"Field '{labelOf(draft!)}' will become the {what} for this form.");
            return;
        }

        warnings.Add($"The {what} moves from field '{labelOf(published)}' to '{labelOf(draft!)}'.");
    }

    private static string NormalizeKey(string? value, string subject)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"{subject} key is required.");
        }

        return value.Trim();
    }

    private static string? NullIfWhiteSpace(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static decimal? ParseDecimal(string? value)
        => decimal.TryParse(value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : null;

    private static int? ParseInt(string? value)
        => int.TryParse(value, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : null;
}

internal sealed class BuilderSectionModel
{
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? ShowIfField { get; set; }
    public string? ShowIfOperator { get; set; }
    public string? ShowIfValue { get; set; }
    public List<BuilderFieldModel> Fields { get; set; } = [];

    /// <summary>
    /// Who may fill in the section (<c>editable_by</c>, T070), as written in the actor grammar (<c>subject</c>,
    /// <c>creator</c>, <c>role:</c>, <c>scope:</c>, <c>field:</c>, joined by <c>|</c> and <c>+</c>); blank for the default,
    /// <c>subject|creator</c>. Edited in the section's editor since T418; before that it was only carried through.
    /// </summary>
    public string? EditableBy { get; set; }
}

internal sealed class BuilderFieldModel
{
    public string Key { get; set; } = string.Empty;
    public FieldType Type { get; set; } = FieldType.Text;
    public string Label { get; set; } = string.Empty;
    public string? HelpText { get; set; }
    public bool Required { get; set; }
    public string? OptionsText { get; set; }
    public string? CatalogueKey { get; set; }
    public string? ScaleKey { get; set; }

    /// <summary>
    /// A User field's <c>role</c> (T102): the role its nominee must hold. Null means Assessor.
    /// </summary>
    public string? NomineeRole { get; set; }

    public string? Min { get; set; }
    public string? Max { get; set; }
    public string? Regex { get; set; }
    public string? MinLength { get; set; }
    public string? MaxLength { get; set; }
    public string? ShowIfField { get; set; }
    public string? ShowIfOperator { get; set; }
    public string? ShowIfValue { get; set; }

    /// <summary>
    /// Who may fill in the field, as <see cref="BuilderSectionModel.EditableBy" /> is written; blank falls back to its
    /// section's rule (T418).
    /// </summary>
    public string? EditableBy { get; set; }
}
