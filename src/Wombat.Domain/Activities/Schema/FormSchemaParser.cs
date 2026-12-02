using System.Text.Json;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Identity;

namespace Wombat.Domain.Activities.Schema;

public static class FormSchemaParser
{
    public static FormSchema Parse(string schemaJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(schemaJson);

        try
        {
            using var document = JsonDocument.Parse(schemaJson);
            return ParseSchema(document.RootElement);
        }
        catch (JsonException exception)
        {
            // T398 (Q6, S11): at the line the reader stopped on, so the builder can say where.
            throw SchemaParseException.At(
                DslJson.Malformed(RefusalTab.Form, $"Schema JSON is malformed: {exception.Message}", exception));
        }
    }

    public static string Serialize(FormSchema schema) => Serialize(schema, indented: false);

    /// <summary>
    /// One <c>show_if</c> on its own (flow 21, T420): the builder's kept rule, edited as JSON (Q12, Q22), read as the
    /// schema reads it, for the section or field <paramref name="ownerKey" />. Refused, unplaced, as the schema's parse
    /// would refuse it there: malformed JSON (<see cref="RefusalKind.MalformedJson" />, its line), or any refusal of the rule.
    /// </summary>
    public static VisibilityRule ParseVisibilityRule(string ruleJson, string ownerKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleJson);
        ArgumentException.ThrowIfNullOrWhiteSpace(ownerKey);

        try
        {
            using var document = JsonDocument.Parse(ruleJson);
            var rule = ParseVisibilityRule(document.RootElement, "show_if", ownerKey);
            if (ShowIf.Depth(rule) > ShowIf.MaxDepth)
            {
                throw ShowIfRefused(RefusalKind.InvalidShowIf, ShowIfTooDeep);
            }

            return rule;
        }
        catch (JsonException exception)
        {
            throw SchemaParseException.Unplaced(
                DslJson.Malformed(RefusalTab.Form, $"The condition is malformed JSON: {exception.Message}", exception));
        }
    }

    /// <summary>One <c>show_if</c> as JSON, as <see cref="Serialize(FormSchema, bool)" /> writes it inside the schema.</summary>
    public static string SerializeVisibilityRule(VisibilityRule rule, bool indented = false)
    {
        ArgumentNullException.ThrowIfNull(rule);

        using var stream = new MemoryStream();
        using (var writer = DslJson.Writer(stream, indented))
        {
            WriteVisibilityRuleValue(writer, rule);
            writer.Flush();
        }

        return System.Text.Encoding.UTF8.GetString(stream.ToArray());
    }

    /// <summary>
    /// The schema as JSON: compact, as it is stored; or, with <paramref name="indented" />, laid out for the builder's page
    /// alone (T398, Q13, S11), one property a line in the same key order. Never store the indented text.
    /// </summary>
    public static string Serialize(FormSchema schema, bool indented)
    {
        ArgumentNullException.ThrowIfNull(schema);

        using var stream = new MemoryStream();
        using var writer = DslJson.Writer(stream, indented);
        writer.WriteStartObject();
        writer.WriteNumber("version", schema.Version);

        // MUST be emitted. ActivityType.SaveDraft round-trips Parse+Serialize, so a property with no
        // Serialize half is dropped at publish with no error: the JSON parses, the builder shows the
        // setting, the feature dies silently. CLAUDE.md names this trap; SeedRoundTripTests guards it.
        if (schema.ObservationDateField is not null)
        {
            writer.WriteString("observation_date_field", schema.ObservationDateField);
        }

        // Same rule, same trap. Position is load-bearing: Schema_CanonicalisationIsAFixedPoint compares
        // byte for byte, so this must stay between `observation_date_field` and `sections`. (T126)
        if (schema.RatedLevelField is not null)
        {
            writer.WriteString("rated_level_field", schema.RatedLevelField);
        }

        // Same rule, same trap, and the same position argument: after `rated_level_field`, before `sections`.
        // Without this half, every publish would drop the pointer and every activity created afterwards would
        // stamp no EPA, with nothing failing. (T137)
        if (schema.EvidenceEpaField is not null)
        {
            writer.WriteString("evidence_epa_field", schema.EvidenceEpaField);
        }

        writer.WritePropertyName("sections");
        writer.WriteStartArray();

        foreach (var section in schema.Sections)
        {
            writer.WriteStartObject();
            writer.WriteString("key", section.Key);
            writer.WriteString("title", section.Title);

            if (section.ShowIf is not null)
            {
                WriteVisibilityRule(writer, "show_if", section.ShowIf);
            }

            if (section.EditableBy is not null)
            {
                writer.WriteString("editable_by", SerializeActorRule(section.EditableBy));
            }

            writer.WritePropertyName("fields");
            writer.WriteStartArray();

            foreach (var field in section.Fields)
            {
                writer.WriteStartObject();
                writer.WriteString("key", field.Key);
                writer.WriteString("type", ToJsonValue(field.Type));
                writer.WriteString("label", field.Label);

                if (!string.IsNullOrWhiteSpace(field.HelpText))
                {
                    writer.WriteString("help_text", field.HelpText);
                }

                writer.WriteBoolean("required", field.Required);

                if (field.Options.Count > 0)
                {
                    writer.WritePropertyName("options");
                    writer.WriteStartArray();
                    foreach (var option in field.Options)
                    {
                        // Same rule, same trap: the label MUST be emitted, or every publish would drop it and the
                        // form would go back to showing the stored key (T191). An option whose label is its value is
                        // written as the bare string it was before labels existed, so a schema that labels nothing
                        // canonicalises byte for byte as it always did and the refresher republishes nothing for it.
                        if (option.IsLabelled)
                        {
                            writer.WriteStartObject();
                            writer.WriteString("value", option.Value);
                            writer.WriteString("label", option.Label);
                            writer.WriteEndObject();
                        }
                        else
                        {
                            writer.WriteStringValue(option.Value);
                        }
                    }

                    writer.WriteEndArray();
                }

                if (!string.IsNullOrWhiteSpace(field.CatalogueKey))
                {
                    writer.WriteString("catalogue", field.CatalogueKey);
                }

                if (!string.IsNullOrWhiteSpace(field.ScaleKey))
                {
                    writer.WriteString("scale_key", field.ScaleKey);
                }

                if (!string.IsNullOrWhiteSpace(field.NomineeRole))
                {
                    writer.WriteString("role", field.NomineeRole);
                }

                if (field.Validation is not null)
                {
                    writer.WritePropertyName("validation");
                    writer.WriteStartObject();

                    if (field.Validation.Min is not null)
                    {
                        writer.WriteNumber("min", field.Validation.Min.Value);
                    }

                    if (field.Validation.Max is not null)
                    {
                        writer.WriteNumber("max", field.Validation.Max.Value);
                    }

                    if (!string.IsNullOrWhiteSpace(field.Validation.Regex))
                    {
                        writer.WriteString("regex", field.Validation.Regex);
                    }

                    if (field.Validation.MinLength is not null)
                    {
                        writer.WriteNumber("min_length", field.Validation.MinLength.Value);
                    }

                    if (field.Validation.MaxLength is not null)
                    {
                        writer.WriteNumber("max_length", field.Validation.MaxLength.Value);
                    }

                    writer.WriteEndObject();
                }

                if (field.ShowIf is not null)
                {
                    WriteVisibilityRule(writer, "show_if", field.ShowIf);
                }

                if (field.EditableBy is not null)
                {
                    writer.WriteString("editable_by", SerializeActorRule(field.EditableBy));
                }

                writer.WriteEndObject();
            }

            writer.WriteEndArray();
            writer.WriteEndObject();
        }

        writer.WriteEndArray();
        writer.WriteEndObject();
        writer.Flush();
        return System.Text.Encoding.UTF8.GetString(stream.ToArray());
    }

    private static FormSchema ParseSchema(JsonElement root)
    {
        EnsureObject(root, "Schema root must be an object.");
        EnsureAllowedProperties(
            root,
            ["version", "sections", "observation_date_field", "rated_level_field", "evidence_epa_field"],
            "schema");

        var version = GetRequiredInt(root, "version");
        var sectionsElement = GetRequiredProperty(root, "sections");
        EnsureArray(sectionsElement, "Schema sections must be an array.");

        var sections = sectionsElement
            .EnumerateArray()
            .Select(ParseSection)
            .ToList();

        if (sections.Count == 0)
        {
            throw new SchemaParseException("Schema must contain at least one section.");
        }

        var observationDateField = GetOptionalTrimmedString(root, "observation_date_field");
        if (observationDateField is not null)
        {
            // Validated at parse time so a bad pointer is refused at publish rather than discovered on
            // the first completion. Refusing `datetime` rather than truncating it is deliberate: every
            // candidate field in the seed corpus is a `date`, and accepting both invites a timezone
            // argument this does not need. (T119)
            var target = sections
                .SelectMany(section => section.Fields)
                .FirstOrDefault(field => string.Equals(field.Key, observationDateField, StringComparison.Ordinal))
                ?? throw PointerRefusal(
                    $"observation_date_field '{observationDateField}' does not match any field in the schema.", observationDateField, sections);

            if (target.Type != FieldType.Date)
            {
                throw PointerRefusal(
                    $"observation_date_field '{observationDateField}' must point at a 'date' field, but it is '{target.Type}'.", observationDateField, sections);
            }
        }

        var ratedLevelField = GetOptionalTrimmedString(root, "rated_level_field");
        if (ratedLevelField is not null)
        {
            // Validated here for the same reason as the date pointer: a pointer at a field that does not
            // exist, or at a field carrying no ladder, is a defect that would otherwise surface as a
            // trajectory point that quietly never plots. (T126)
            var target = sections
                .SelectMany(section => section.Fields)
                .FirstOrDefault(field => string.Equals(field.Key, ratedLevelField, StringComparison.Ordinal))
                ?? throw PointerRefusal(
                    $"rated_level_field '{ratedLevelField}' does not match any field in the schema.", ratedLevelField, sections);

            if (target.Type != FieldType.Scale)
            {
                throw PointerRefusal(
                    $"rated_level_field '{ratedLevelField}' must point at a 'scale' field, but it is '{target.Type}'.", ratedLevelField, sections);
            }
        }

        var evidenceEpaField = GetOptionalTrimmedString(root, "evidence_epa_field");
        if (evidenceEpaField is not null)
        {
            // Validated here for the same reason as the other two pointers: a pointer at a missing field, or at a
            // field that holds no EPA id, would stamp nothing on every activity and fail nowhere. (T137)
            var target = sections
                .SelectMany(section => section.Fields)
                .FirstOrDefault(field => string.Equals(field.Key, evidenceEpaField, StringComparison.Ordinal))
                ?? throw PointerRefusal(
                    $"evidence_epa_field '{evidenceEpaField}' does not match any field in the schema.", evidenceEpaField, sections);

            if (target.Type != FieldType.Epa)
            {
                throw PointerRefusal(
                    $"evidence_epa_field '{evidenceEpaField}' must point at an 'epa' field, but it is '{target.Type}'.", evidenceEpaField, sections);
            }
        }

        return new FormSchema(version, sections, observationDateField, ratedLevelField, evidenceEpaField);
    }

    /// <summary>
    /// A form setting (the encounter date, rating or EPA field) that names a field it may not (T398, Q6): on the Form tab,
    /// naming the field as written, and at that field's row where the form has one.
    /// </summary>
    private static SchemaParseException PointerRefusal(string message, string pointer, IReadOnlyList<FormSection> sections)
    {
        var section = sections.FirstOrDefault(candidate =>
            candidate.Fields.Any(field => string.Equals(field.Key, pointer, StringComparison.Ordinal)));

        return SchemaParseException.At(new RefusalPlace(RefusalTab.Form, RefusalKind.Other, message)
        {
            NamedField = pointer,
            SectionKey = section?.Key,
            FieldKeys = section is null ? [] : [pointer]
        });
    }

    /// <remarks>
    /// A refusal inside a section whose key has been read is placed in that section (T398, Q6): the helpers below refuse
    /// with their message alone, and this is where it is known whose message it is. A field's refusal is placed at its
    /// field by <see cref="ParseField" /> first.
    /// </remarks>
    private static FormSection ParseSection(JsonElement element)
    {
        string? key = null;
        try
        {
            EnsureObject(element, "Section must be an object.");
            EnsureAllowedProperties(element, ["key", "title", "show_if", "editable_by", "fields"], "section");

            key = GetRequiredString(element, "key");
            var title = GetRequiredString(element, "title");
            var fieldsElement = GetRequiredProperty(element, "fields");
            EnsureArray(fieldsElement, $"Section '{key}' fields must be an array.");

            var sectionKey = key;
            var fields = fieldsElement
                .EnumerateArray()
                .Select(field => ParseField(field, sectionKey))
                .ToList();

            if (fields.Count == 0)
            {
                // T398 (Q6, R3-C20): worded at the section's head.
                throw SchemaParseException.At(new RefusalPlace(
                    RefusalTab.Form, RefusalKind.EmptySection, $"Section '{key}' must contain at least one field.")
                {
                    SectionKey = key
                });
            }

            return new FormSection(
                key,
                title,
                ParseOptionalVisibilityRule(element, "show_if", key),
                fields,
                ParseOptionalActorRule(element, "editable_by"));
        }
        catch (SchemaParseException exception) when (key is not null)
        {
            var sectionKey = key;
            throw exception.PlacedAt(place => place with { SectionKey = sectionKey });
        }
    }

    /// <remarks>A refusal of a field whose key has been read is placed at that field, in its section (T398, Q6).</remarks>
    private static FormField ParseField(JsonElement element, string sectionKey)
    {
        string? key = null;
        try
        {
            EnsureObject(element, "Field must be an object.");
            EnsureAllowedProperties(
                element,
                ["key", "type", "label", "help_text", "required", "options", "catalogue", "scale_key", "role", "validation", "show_if", "editable_by"],
                "field");

            key = GetRequiredString(element, "key");
            var type = ParseFieldType(GetRequiredString(element, "type"));

            return new FormField(
                key,
                type,
                GetRequiredString(element, "label"),
                GetOptionalTrimmedString(element, "help_text"),
                GetBooleanOrDefault(element, "required"),
                ParseOptions(element, key),
                GetOptionalTrimmedString(element, "catalogue"),
                GetOptionalTrimmedString(element, "scale_key"),
                ParseOptionalNomineeRole(element, key, type),
                ParseOptionalValidation(element, "validation"),
                ParseOptionalVisibilityRule(element, "show_if", key),
                ParseOptionalActorRule(element, "editable_by"));
        }
        catch (SchemaParseException exception) when (key is not null)
        {
            var fieldKey = key;
            throw exception.PlacedAt(place => place with { SectionKey = sectionKey, FieldKeys = [fieldKey] });
        }
    }

    /// <summary>
    /// Parses a <c>user</c> field's optional <c>role</c> (T102): the role its nominee must hold.
    /// </summary>
    /// <remarks>
    /// Normalised to the canonical role name, so <c>"assessor"</c> and <c>"Assessor"</c> are one setting and the
    /// directory query, which matches on the role's stored name, cannot miss on case. Refused on any other field
    /// type: no stored version carries it there, so refusing costs no pinned version its parse, and a role on a text
    /// field would read as a restriction nothing enforces.
    /// </remarks>
    private static string? ParseOptionalNomineeRole(JsonElement element, string fieldKey, FieldType type)
    {
        var value = GetOptionalTrimmedString(element, "role");
        if (value is null)
        {
            return null;
        }

        if (type != FieldType.User)
        {
            throw new SchemaParseException(
                $"Field '{fieldKey}' declares a role, but only a User field names a person; remove 'role' or make it a User field.");
        }

        // The roles by label (T398, N1, T324): "Committee member", never "CommitteeMember". The refusal names them by
        // label, so a label is accepted as well as the key, and stored as the key (the fix pass, code review S-1): an
        // author who types what the refusal lists is not refused again.
        return WombatRoles.Nominable.FirstOrDefault(role =>
                   string.Equals(role, value, StringComparison.OrdinalIgnoreCase)
                   || string.Equals(WombatRoleLabels.For(role), value, StringComparison.OrdinalIgnoreCase))
            ?? throw new SchemaParseException(
                $"Field '{fieldKey}' declares role '{value}', which is not a role a nominee can hold. " +
                $"Use one of: {string.Join(", ", WombatRoles.Nominable.Select(WombatRoleLabels.For))}.");
    }

    /// <summary>
    /// Parses an optional <c>editable_by</c> actor rule. The grammar lives in the Workflow
    /// namespace, so its parse failures arrive as <see cref="WorkflowParseException"/> and are
    /// re-thrown as <see cref="SchemaParseException"/> to keep schema errors on one exception type.
    /// </summary>
    private static ActorRule? ParseOptionalActorRule(JsonElement element, string propertyName)
    {
        var value = GetOptionalTrimmedString(element, propertyName);
        if (value is null)
        {
            return null;
        }

        try
        {
            return ActorRuleParser.Parse(value);
        }
        catch (WorkflowParseException exception)
        {
            throw new SchemaParseException($"Property '{propertyName}' is invalid: {exception.Message}");
        }
    }

    private static string SerializeActorRule(ActorRule actorRule)
    {
        try
        {
            return ActorRuleParser.Serialize(actorRule);
        }
        catch (WorkflowParseException exception)
        {
            throw new SchemaParseException($"Property 'editable_by' cannot be serialized: {exception.Message}");
        }
    }

    /// <summary>
    /// An optional <c>show_if</c> on the section or field <paramref name="ownerKey" />: a condition
    /// (<c>field</c>, <c>operator</c>, <c>value</c>; the operator one of <see cref="ShowIf.OperatorNames" />, never an alias,
    /// and a value only where it takes one, T421) or a group (<c>all_of</c> or <c>any_of</c>, an array of rules; flow 21,
    /// T420). A group of one is read as its rule (<see cref="ShowIf.Group" />). Refused, each still to be placed at its
    /// section or field: a node of both shapes or both joins, an empty group, and a rule deeper than
    /// <see cref="ShowIf.MaxDepth" />.
    /// </summary>
    private static VisibilityRule? ParseOptionalVisibilityRule(JsonElement element, string propertyName, string ownerKey)
    {
        if (!element.TryGetProperty(propertyName, out var ruleElement))
        {
            return null;
        }

        var rule = ParseVisibilityRule(ruleElement, propertyName, ownerKey);
        if (ShowIf.Depth(rule) > ShowIf.MaxDepth)
        {
            throw ShowIfRefused(RefusalKind.InvalidShowIf, ShowIfTooDeep);
        }

        return rule;
    }

    /// <summary>The depth refusal's sentence (flow 21, T420, NEW): its summary line and its words at the place.</summary>
    public const string ShowIfTooDeep = "Its condition is more than three levels deep. Wombat holds three at most.";

    /// <summary>The empty group's sentence (S14, A4).</summary>
    public const string ShowIfEmptyGroup = "Its condition has an empty group. Remove the group, or put a condition in it.";

    private static VisibilityRule ParseVisibilityRule(JsonElement element, string propertyName, string ownerKey)
    {
        EnsureObject(element, $"'{propertyName}' must be an object.");

        var joins = element.EnumerateObject()
            .Where(property => ShowIf.TryParseJoin(property.Name, out _))
            .ToList();
        if (joins.Count == 0)
        {
            EnsureAllowedProperties(element, ["field", "operator", "value"], propertyName);
            return ShowIf.Create(
                ownerKey,
                GetRequiredString(element, "field"),
                GetRequiredString(element, "operator"),
                GetOptionalExactString(element, "value"));
        }

        if (joins.Count > 1)
        {
            throw ShowIfRefused(
                RefusalKind.InvalidShowIf,
                $"The condition on '{ownerKey}' has both all_of and any_of in one group: a group joins its rules one way.");
        }

        if (element.EnumerateObject().Count() > 1)
        {
            throw ShowIfRefused(
                RefusalKind.InvalidShowIf,
                $"The condition on '{ownerKey}' is a condition and a group at once: write field, operator and value, or one " +
                "of all_of and any_of.");
        }

        var groupProperty = joins[0];
        ShowIf.TryParseJoin(groupProperty.Name, out var join);
        EnsureArray(groupProperty.Value, $"'{groupProperty.Name}' must be an array.");
        var rules = groupProperty.Value
            .EnumerateArray()
            .Select(child => ParseVisibilityRule(child, groupProperty.Name, ownerKey))
            .ToList();

        if (rules.Count == 0)
        {
            throw ShowIfRefused(RefusalKind.ShowIfEmptyGroup, ShowIfEmptyGroup);
        }

        return ShowIf.Group(join, rules);
    }

    /// <summary>A refusal of a <c>show_if</c>, still to be placed at its section or field, which keeps its kind.</summary>
    private static SchemaParseException ShowIfRefused(RefusalKind kind, string sentence)
        => SchemaParseException.Unplaced(new RefusalPlace(RefusalTab.Form, kind, sentence));

    private static FieldValidation? ParseOptionalValidation(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var validationElement))
        {
            return null;
        }

        EnsureObject(validationElement, $"'{propertyName}' must be an object.");
        EnsureAllowedProperties(validationElement, ["min", "max", "regex", "min_length", "max_length"], propertyName);

        return new FieldValidation(
            GetOptionalDecimal(validationElement, "min"),
            GetOptionalDecimal(validationElement, "max"),
            GetOptionalTrimmedString(validationElement, "regex"),
            GetOptionalInt(validationElement, "min_length"),
            GetOptionalInt(validationElement, "max_length"));
    }

    /// <summary>
    /// Parses a field's optional <c>options</c>: each a bare string, whose value is its label, or a
    /// <c>{ "value", "label" }</c> object naming the words the form shows for a stored key (T191).
    /// </summary>
    /// <remarks>
    /// <para>
    /// A value offered twice is refused. An activity stores the value, so two options sharing one are two choices a
    /// reader cannot tell apart once made, read back under whichever label comes first.
    /// </para>
    /// <para>
    /// The builder's Options box is how an operator edits a schema, one option per line and <c>value | Label</c>, so
    /// three more refusals keep it an exact round trip of every schema that parses: a line break in a value or a label,
    /// which the box would read as a second option, and a <see cref="FieldOption.LabelSeparator" /> in a value, which it
    /// would read as the start of a label. Without them, opening such a schema and saving it would change what its
    /// activities store, with nothing said. No builder save could ever write one, so no stored version loses its parse.
    /// </para>
    /// </remarks>
    private static IReadOnlyList<FieldOption> ParseOptions(JsonElement element, string fieldKey)
    {
        if (!element.TryGetProperty("options", out var arrayElement))
        {
            return [];
        }

        EnsureArray(arrayElement, $"Field '{fieldKey}' options must be an array.");

        var options = new List<FieldOption>();
        foreach (var item in arrayElement.EnumerateArray())
        {
            var option = item.ValueKind switch
            {
                JsonValueKind.String => FieldOption.Unlabelled(OptionText(item, fieldKey, "value")),
                JsonValueKind.Object => ParseLabelledOption(item, fieldKey),
                _ => throw new SchemaParseException(
                    $"Field '{fieldKey}' options must be strings or {{ \"value\", \"label\" }} objects.")
            };

            if (option.Value.IndexOf(FieldOption.LabelSeparator) >= 0)
            {
                throw new SchemaParseException(
                    $"Field '{fieldKey}' option '{option.Value}' holds a '{FieldOption.LabelSeparator}', which the builder " +
                    "reads as the start of a label. Leave it out of the value; a label may hold one.");
            }

            if (options.Any(existing => string.Equals(existing.Value, option.Value, StringComparison.Ordinal)))
            {
                throw new SchemaParseException(
                    $"Field '{fieldKey}' offers the value '{option.Value}' twice. Each option must store a value of its own.");
            }

            options.Add(option);
        }

        return options;
    }

    private static FieldOption ParseLabelledOption(JsonElement item, string fieldKey)
    {
        EnsureAllowedProperties(item, ["value", "label"], $"an option of field '{fieldKey}'");
        return new FieldOption(OptionText(item, fieldKey, "value"), OptionText(item, fieldKey, "label"));
    }

    /// <summary>
    /// An option's value or label, trimmed: a bare string when <paramref name="item" /> is one, otherwise its
    /// <paramref name="part" /> property. Every refusal names the field, since an option has no key of its own.
    /// </summary>
    private static string OptionText(JsonElement item, string fieldKey, string part)
    {
        JsonElement text;
        if (item.ValueKind == JsonValueKind.String)
        {
            text = item;
        }
        else if (!item.TryGetProperty(part, out text))
        {
            throw new SchemaParseException($"Field '{fieldKey}' has an option with no '{part}'.");
        }

        if (text.ValueKind != JsonValueKind.String)
        {
            throw new SchemaParseException($"Field '{fieldKey}' has an option whose '{part}' is not a string.");
        }

        var value = text.GetString()?.Trim();
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new SchemaParseException(item.ValueKind == JsonValueKind.String
                ? $"Field '{fieldKey}' options must not be empty."
                : $"Field '{fieldKey}' has an option whose '{part}' is empty.");
        }

        if (value.IndexOfAny(['\r', '\n']) >= 0)
        {
            throw new SchemaParseException(
                $"Field '{fieldKey}' has an option whose {part} runs over more than one line. Write it on one line.");
        }

        return value;
    }

    private static FieldType ParseFieldType(string value)
    {
        return value switch
        {
            "text" => FieldType.Text,
            "longtext" => FieldType.LongText,
            "number" => FieldType.Number,
            "date" => FieldType.Date,
            "datetime" => FieldType.DateTime,
            "choice" => FieldType.Choice,
            "multichoice" => FieldType.MultiChoice,
            "scale" => FieldType.Scale,
            "user" => FieldType.User,
            "epa" => FieldType.Epa,
            "file" => FieldType.File,
            "checkbox" => FieldType.Checkbox,
            "rating" => FieldType.Rating,
            "markdown" => FieldType.Markdown,
            "likert" => FieldType.Likert,
            "procedure_ref" => FieldType.ProcedureRef,
            "signature" => FieldType.Signature,
            _ => throw new SchemaParseException($"Unknown field type '{value}'.")
        };
    }

    private static string ToJsonValue(FieldType value)
    {
        return value switch
        {
            FieldType.Text => "text",
            FieldType.LongText => "longtext",
            FieldType.Number => "number",
            FieldType.Date => "date",
            FieldType.DateTime => "datetime",
            FieldType.Choice => "choice",
            FieldType.MultiChoice => "multichoice",
            FieldType.Scale => "scale",
            FieldType.User => "user",
            FieldType.Epa => "epa",
            FieldType.File => "file",
            FieldType.Checkbox => "checkbox",
            FieldType.Rating => "rating",
            FieldType.Markdown => "markdown",
            FieldType.Likert => "likert",
            FieldType.ProcedureRef => "procedure_ref",
            FieldType.Signature => "signature",
            _ => throw new SchemaParseException($"Unsupported field type '{value}'.")
        };
    }

    private static void WriteVisibilityRule(Utf8JsonWriter writer, string propertyName, VisibilityRule rule)
    {
        writer.WritePropertyName(propertyName);
        WriteVisibilityRuleValue(writer, rule);
    }

    /// <summary>A condition as <c>{field, operator, value}</c>, a group as <c>{"all_of": [...]}</c> or <c>{"any_of": [...]}</c>.</summary>
    private static void WriteVisibilityRuleValue(Utf8JsonWriter writer, VisibilityRule rule)
    {
        writer.WriteStartObject();
        switch (rule)
        {
            case VisibilityCondition condition:
                writer.WriteString("field", condition.Field);
                writer.WriteString("operator", ShowIf.OperatorName(condition.Operator));
                if (condition.Value is not null)
                {
                    writer.WriteString("value", condition.Value);
                }

                break;
            case VisibilityGroup group:
                writer.WritePropertyName(ShowIf.JoinName(group.Join));
                writer.WriteStartArray();
                foreach (var child in group.Rules)
                {
                    WriteVisibilityRuleValue(writer, child);
                }

                writer.WriteEndArray();
                break;
            default:
                throw new SchemaParseException($"Unsupported show_if shape '{rule.GetType().Name}'.");
        }

        writer.WriteEndObject();
    }

    private static void EnsureAllowedProperties(JsonElement element, IEnumerable<string> allowedProperties, string subject)
    {
        var allowed = allowedProperties.ToHashSet(StringComparer.Ordinal);

        foreach (var property in element.EnumerateObject())
        {
            if (!allowed.Contains(property.Name))
            {
                throw new SchemaParseException($"Unknown property '{property.Name}' in {subject}.");
            }
        }
    }

    private static JsonElement GetRequiredProperty(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            throw new SchemaParseException($"Required property '{propertyName}' is missing.");
        }

        return property;
    }

    private static string GetRequiredString(JsonElement element, string propertyName)
    {
        var property = GetRequiredProperty(element, propertyName);

        if (property.ValueKind != JsonValueKind.String)
        {
            throw new SchemaParseException($"Property '{propertyName}' must be a string.");
        }

        var value = property.GetString()?.Trim();
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new SchemaParseException($"Property '{propertyName}' must not be empty.");
        }

        return value;
    }

    private static string? GetOptionalTrimmedString(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return null;
        }

        if (property.ValueKind is JsonValueKind.Null)
        {
            return null;
        }

        if (property.ValueKind != JsonValueKind.String)
        {
            throw new SchemaParseException($"Property '{propertyName}' must be a string.");
        }

        var value = property.GetString()?.Trim();
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    /// <summary>
    /// A condition's value read exactly as written (flow 21, N6): an option stored as "Other " must match "Other ", so the
    /// value is never trimmed, unlike its <c>field</c> and <c>operator</c>. A value that is only whitespace is no value.
    /// </summary>
    private static string? GetOptionalExactString(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property) || property.ValueKind is JsonValueKind.Null)
        {
            return null;
        }

        if (property.ValueKind != JsonValueKind.String)
        {
            throw new SchemaParseException($"Property '{propertyName}' must be a string.");
        }

        var value = property.GetString();
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    private static bool GetBooleanOrDefault(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return false;
        }

        if (property.ValueKind != JsonValueKind.True && property.ValueKind != JsonValueKind.False)
        {
            throw new SchemaParseException($"Property '{propertyName}' must be a boolean.");
        }

        return property.GetBoolean();
    }

    private static int GetRequiredInt(JsonElement element, string propertyName)
    {
        var property = GetRequiredProperty(element, propertyName);

        if (property.ValueKind != JsonValueKind.Number || !property.TryGetInt32(out var value))
        {
            throw new SchemaParseException($"Property '{propertyName}' must be an integer.");
        }

        return value;
    }

    private static int? GetOptionalInt(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return null;
        }

        if (property.ValueKind != JsonValueKind.Number || !property.TryGetInt32(out var value))
        {
            throw new SchemaParseException($"Property '{propertyName}' must be an integer.");
        }

        return value;
    }

    private static decimal? GetOptionalDecimal(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return null;
        }

        if (property.ValueKind != JsonValueKind.Number || !property.TryGetDecimal(out var value))
        {
            throw new SchemaParseException($"Property '{propertyName}' must be numeric.");
        }

        return value;
    }

    private static void EnsureObject(JsonElement element, string message)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw new SchemaParseException(message);
        }
    }

    private static void EnsureArray(JsonElement element, string message)
    {
        if (element.ValueKind != JsonValueKind.Array)
        {
            throw new SchemaParseException(message);
        }
    }
}
