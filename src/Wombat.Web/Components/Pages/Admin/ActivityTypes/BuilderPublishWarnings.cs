using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Identity;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// What publishing the saved draft over the published version changes, in words (T398, flow 17, N1, T324; flow 21, T420,
/// build-contracts § 0.7): every field, type, role and setting by its label, never by its key or its enum. The lines in
/// order: the Form's (here, then lane A's <c>FormLines</c>), the Workflow's (lane C's <c>WorkflowLines</c>), the Credit's
/// (lane B's <c>CreditLines</c>); the page adds the built pinned line after them.
/// </summary>
/// <remarks>
/// M2 (flow 21): a field is matched by key across sections, so a field moved to another section is never "removed"; a
/// moved field's line is lane A's (Q16). A field present in both is named by the draft's label, where the two differ; a
/// field the draft dropped by the published one's. A setting is named by the label of the field it points at, looked up
/// the same way. A role is a person with its article, "an Assessor" (T24).
/// </remarks>
internal static partial class BuilderPublishWarnings
{
    public static IReadOnlyList<string> For(
        string? publishedSchema,
        string draftSchema,
        string? publishedWorkflow,
        string draftWorkflow,
        string? publishedCredit,
        string draftCredit)
    {
        if (string.IsNullOrWhiteSpace(publishedSchema))
        {
            return [];
        }

        var published = FormSchemaParser.Parse(publishedSchema);
        var draft = FormSchemaParser.Parse(draftSchema);
        var warnings = new List<string>();
        var draftFields = FieldsByKey(draft);
        // Matched by key, else by position when the key was renamed (lane A's SectionMap), so a renamed key is no removal.
        var sections = SectionMap(published, draft);

        foreach (var publishedSection in published.Sections)
        {
            var sectionRemoved = !sections.ContainsKey(publishedSection);
            if (sectionRemoved)
            {
                warnings.Add($"Section '{publishedSection.Title}' will be removed.");
            }

            foreach (var publishedField in publishedSection.Fields)
            {
                if (!draftFields.TryGetValue(publishedField.Key, out var draftField))
                {
                    // A removed section's line says its fields go; a field moved out of it first is compared below.
                    if (!sectionRemoved)
                    {
                        warnings.Add($"Field '{publishedField.Label}' will be removed.");
                    }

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

        warnings.AddRange(FormLines(published, draft));
        warnings.AddRange(WorkflowLines(publishedWorkflow, draftWorkflow, draft));
        warnings.AddRange(CreditLines(publishedCredit, draftCredit, draft));
        return warnings;
    }

    /// <summary>
    /// The labels of the published fields the draft removes, in the published order (T398, R3-E04's pinned line: "with
    /// Audience as they filed it"), matched by key across sections (M2): a field moved to another section is not removed.
    /// </summary>
    public static IReadOnlyList<string> RemovedFieldLabels(string? publishedSchema, string draftSchema)
    {
        if (string.IsNullOrWhiteSpace(publishedSchema))
        {
            return [];
        }

        var published = FormSchemaParser.Parse(publishedSchema);
        var draftFields = FieldsByKey(FormSchemaParser.Parse(draftSchema));
        return published.Sections
            .SelectMany(section => section.Fields)
            .Where(field => !draftFields.ContainsKey(field.Key))
            .Select(field => field.Label)
            .ToList();
    }

    /// <summary>A schema's fields by key, the first declaration's (keys are unique once a type saves).</summary>
    internal static IReadOnlyDictionary<string, FormField> FieldsByKey(FormSchema schema)
        => schema.Sections
            .SelectMany(section => section.Fields)
            .GroupBy(field => field.Key, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);

    internal static string? LabelIn(FormSchema schema, string key)
        => schema.Sections.SelectMany(section => section.Fields)
            .FirstOrDefault(field => string.Equals(field.Key, key, StringComparison.Ordinal))?.Label;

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
}
