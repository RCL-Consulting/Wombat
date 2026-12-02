using System.Globalization;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>Where a reference to a field sits (Q15's places).</summary>
public enum BuilderReferenceKind
{
    /// <summary>A section's or a field's condition.</summary>
    Condition,

    /// <summary>A move's Fields required.</summary>
    MoveFieldsRequired,

    /// <summary>A move's Who (a <c>field:</c> part).</summary>
    MoveWho,

    /// <summary>A state's Who (a <c>field:</c> part).</summary>
    StateWho,

    /// <summary>A section's or a field's Who (a <c>field:</c> part).</summary>
    SectionOrFieldWho,

    /// <summary>A credit rule's Level from.</summary>
    CreditLevelFrom,

    /// <summary>A form setting: the encounter date, the entrustment rating or the EPA field.</summary>
    FormSetting
}

/// <summary>
/// One reference to <see cref="FieldKey" />: where it is, and the words for that place, as Q15's refusal names it ("move
/// Submit's Fields required"). <see cref="InSection" /> is the section holding a condition or a Who that refers (null for the
/// workflow, the credit rules and the form settings), so Repeat can leave out the section it copies (NEW: build-s0-notes).
/// </summary>
public sealed record BuilderFieldReference(string FieldKey, BuilderReferenceKind Kind, string PlaceWords)
{
    public BuilderSectionModel? InSection { get; init; }
}

/// <summary>
/// Every place the builder's models refer to a field by key (flow 21, T420, Q15): conditions, a move's Fields required and
/// Who, a state's Who, a section's or a field's Who, a credit rule's Level from, and the form settings. Read from the models
/// as they stand on the page, never from the saved JSON. Lane D's Repeat reads it to refuse a rekey that would leave a
/// reference dangling; it never calls lane B's or lane C's edit code.
/// </summary>
internal static class BuilderFieldReferences
{
    public static IReadOnlyList<BuilderFieldReference> Naming(
        IReadOnlyCollection<string> fieldKeys,
        BuilderSchemaModel schema,
        BuilderWorkflowModel? workflow,
        BuilderCreditModel? credit)
    {
        ArgumentNullException.ThrowIfNull(fieldKeys);
        ArgumentNullException.ThrowIfNull(schema);

        var keys = fieldKeys.Select(key => key.Trim()).ToHashSet(StringComparer.Ordinal);
        var references = new List<BuilderFieldReference>();

        void Add(string key, BuilderReferenceKind kind, string words, BuilderSectionModel? inSection = null)
        {
            if (keys.Contains(key))
            {
                references.Add(new BuilderFieldReference(key, kind, words) { InSection = inSection });
            }
        }

        foreach (var section in schema.Sections)
        {
            var sectionName = BuilderRefusal.Name(section);
            foreach (var key in ConditionFields(section.Condition))
            {
                Add(key, BuilderReferenceKind.Condition, $"the condition on {sectionName}", section);
            }

            foreach (var key in RuleFields(section.EditableBy))
            {
                Add(key, BuilderReferenceKind.SectionOrFieldWho, $"who fills in section {sectionName}", section);
            }

            foreach (var field in section.Fields)
            {
                var fieldName = BuilderRefusal.Name(field);
                foreach (var key in ConditionFields(field.Condition))
                {
                    Add(key, BuilderReferenceKind.Condition, $"the condition on {fieldName}", section);
                }

                foreach (var key in RuleFields(field.EditableBy))
                {
                    Add(key, BuilderReferenceKind.SectionOrFieldWho, $"who fills in field {fieldName}", section);
                }
            }
        }

        if (workflow is not null)
        {
            foreach (var move in workflow.Moves)
            {
                var label = WorkflowTransition.LabelFor(move.Key.Trim());
                foreach (var key in move.FieldsRequired.Select(field => field.Trim()).Distinct(StringComparer.Ordinal))
                {
                    Add(key, BuilderReferenceKind.MoveFieldsRequired, $"move {label}'s Fields required");
                }

                foreach (var key in RuleFields(move.WhoText))
                {
                    Add(key, BuilderReferenceKind.MoveWho, $"who makes move {label}");
                }
            }

            foreach (var state in workflow.States)
            {
                foreach (var key in RuleFields(state.WhoText))
                {
                    Add(key, BuilderReferenceKind.StateWho, $"who may write the form in state {BuilderWorkflowModel.NameOf(state)}");
                }
            }
        }

        if (credit is not null)
        {
            for (var index = 0; index < credit.Rules.Count; index++)
            {
                var level = credit.Rules[index].Kept?.MinimumLevelField ?? credit.Rules[index].LevelField;
                if (!string.IsNullOrWhiteSpace(level))
                {
                    Add(level.Trim(), BuilderReferenceKind.CreditLevelFrom,
                        string.Create(CultureInfo.InvariantCulture, $"credit rule {index + 1}'s Level from"));
                }
            }
        }

        foreach (var (pointer, words) in new[]
                 {
                     (schema.ObservationDateField, "the form's encounter date setting"),
                     (schema.RatedLevelField, "the form's entrustment rating setting"),
                     (schema.EvidenceEpaField, "the form's EPA field setting")
                 })
        {
            if (!string.IsNullOrWhiteSpace(pointer))
            {
                Add(pointer.Trim(), BuilderReferenceKind.FormSetting, words);
            }
        }

        return references;
    }

    /// <summary>The fields a condition reads: its rows', or its kept rule's as its JSON reads (none when it does not read).</summary>
    public static IReadOnlyList<string> ConditionFields(BuilderConditionModel condition)
    {
        if (!condition.OnlyWhen)
        {
            return [];
        }

        if (condition.IsKept)
        {
            try
            {
                return ShowIf.FieldsRead(FormSchemaParser.ParseVisibilityRule(condition.KeptJson!, "kept"));
            }
            catch (SchemaParseException)
            {
                return [];
            }
        }

        return condition.Rows
            .Select(row => row.Field?.Trim())
            .Where(key => !string.IsNullOrEmpty(key))
            .Distinct(StringComparer.Ordinal)
            .ToList()!;
    }

    private static IEnumerable<string> RuleFields(string? ruleText)
    {
        if (string.IsNullOrWhiteSpace(ruleText))
        {
            return [];
        }

        try
        {
            return ActorFieldRules.FieldNamesOf(ActorRuleParser.Parse(ruleText));
        }
        catch (WorkflowParseException)
        {
            return [];
        }
    }
}
