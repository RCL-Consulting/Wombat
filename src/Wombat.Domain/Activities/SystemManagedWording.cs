using Wombat.Domain.Activities.Credit;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Domain.Activities;

/// <summary>
/// What of a system-managed type a person may change in the builder: its words, and nothing else (T407, the operator's
/// "wording only" of 2026-12-02). The words are a field's label and help text, a section's title and an option's label.
/// Everything else stays as its release wrote it, and the next release that changes the type writes over the words
/// (<c>ActivityTypeSeedRefresher</c>). See CUSTOMIZATION.md § "A system-managed type's words".
/// </summary>
/// <remarks>
/// Judged canonical to canonical (CLAUDE.md: a stored <c>jsonb</c> is never byte-equal to what was written): each side is
/// parsed and re-serialised by its own parser, and a schema has its words replaced by fixed stand-ins first
/// (<see cref="WithoutWording" />), so two schemas that differ only in words serialise alike.
/// </remarks>
public static class SystemManagedWording
{
    /// <summary>The sentence a form whose sections or fields differ from the published version's is refused in.</summary>
    public const string FormShapeChanged =
        "Its sections and fields stay as its release wrote them, in the same order: only their words can change here.";

    /// <summary>The sentence a changed form setting (the encounter date, the rating, the EPA field) is refused in.</summary>
    public const string FormSettingsChanged = "Its form settings stay as its release wrote them.";

    /// <summary>The sentence a changed workflow is refused in.</summary>
    public const string WorkflowChanged = "Its workflow stays as its release wrote it.";

    /// <summary>The sentence changed credit rules are refused in.</summary>
    public const string CreditChanged = "Its credit rules stay as its release wrote them.";

    /// <summary>The sentence a changed field is refused in: anything of it but its label, help text and option labels.</summary>
    public static string FieldChanged(string fieldName)
        => $"{fieldName}: only its label, help text and option labels can change here.";

    /// <summary>The sentence a changed section is refused in: anything of it but its title.</summary>
    public static string SectionChanged(string sectionName)
        => $"{sectionName}: only its title can change here.";

    /// <summary>
    /// The schema with every word replaced by a fixed stand-in: a field's label by its key and its help text by none, a
    /// section's title by its key, an option's label by its value. What is left is what a person may not change.
    /// </summary>
    public static FormSchema WithoutWording(FormSchema schema)
    {
        ArgumentNullException.ThrowIfNull(schema);
        return schema with
        {
            Sections = schema.Sections
                .Select(section => section with
                {
                    Title = section.Key,
                    Fields = section.Fields.Select(WithoutWording).ToList()
                })
                .ToList()
        };
    }

    private static FormField WithoutWording(FormField field) => field with
    {
        Label = field.Key,
        HelpText = null,
        Options = field.Options.Select(option => FieldOption.Unlabelled(option.Value)).ToList()
    };

    /// <summary>Whether two schemas differ in nothing but their words.</summary>
    public static bool SameBeyondWording(FormSchema left, FormSchema right)
        => string.Equals(
            FormSchemaParser.Serialize(WithoutWording(left)),
            FormSchemaParser.Serialize(WithoutWording(right)),
            StringComparison.Ordinal);

    /// <summary>
    /// Every way the draft's three payloads go beyond a change of words from <paramref name="published" />'s published
    /// version, as places of the builder's tabs; empty when they change words only, or nothing. A payload that does not
    /// parse is left to <see cref="ActivityType.SaveDraft(string, string, string, string, string, string?)" />, which
    /// refuses it in its own words: nothing about it is said here.
    /// </summary>
    /// <exception cref="InvalidOperationException">The type has no published version to hold the draft to.</exception>
    public static IReadOnlyList<RefusalPlace> Problems(
        ActivityType published,
        string draftSchemaJson,
        string draftWorkflowJson,
        string draftCreditRulesJson)
    {
        ArgumentNullException.ThrowIfNull(published);
        if (published.Version <= 0 || published.SchemaJson is null || published.WorkflowJson is null || published.CreditRulesJson is null)
        {
            throw new InvalidOperationException("A system-managed type has no published version for its words to be changed on.");
        }

        var places = new List<RefusalPlace>();

        if (TryParse(() => FormSchemaParser.Parse(draftSchemaJson)) is { } draftSchema)
        {
            places.AddRange(FormProblems(FormSchemaParser.Parse(published.SchemaJson), draftSchema));
        }

        if (TryParse(() => WorkflowParser.Parse(draftWorkflowJson)) is { } draftWorkflow &&
            !string.Equals(
                WorkflowParser.Serialize(draftWorkflow),
                WorkflowParser.Serialize(WorkflowParser.Parse(published.WorkflowJson)),
                StringComparison.Ordinal))
        {
            places.Add(new RefusalPlace(RefusalTab.Workflow, RefusalKind.Other, WorkflowChanged));
        }

        if (TryParse(() => CreditRulesParser.Parse(draftCreditRulesJson)) is { } draftCredit &&
            !string.Equals(
                CreditRulesParser.Serialize(draftCredit),
                CreditRulesParser.Serialize(CreditRulesParser.Parse(published.CreditRulesJson)),
                StringComparison.Ordinal))
        {
            places.Add(new RefusalPlace(RefusalTab.Credit, RefusalKind.Other, CreditChanged));
        }

        return places;
    }

    /// <summary>
    /// Where the draft's form goes beyond words: its shape (which sections and fields, by key, in which order) as one
    /// place; else each section and each field that differs, at its place; and its settings.
    /// </summary>
    private static List<RefusalPlace> FormProblems(FormSchema published, FormSchema draft)
    {
        var places = new List<RefusalPlace>();
        if (SameBeyondWording(published, draft))
        {
            return places;
        }

        static IEnumerable<(string Section, string? Field)> Shape(FormSchema schema) => schema.Sections
            .SelectMany(section => section.Fields.Select(field => (section.Key, (string?)field.Key)).Prepend((section.Key, null)));

        if (!Shape(published).SequenceEqual(Shape(draft)))
        {
            places.Add(new RefusalPlace(RefusalTab.Form, RefusalKind.Other, FormShapeChanged));
            return places;
        }

        var before = WithoutWording(published);
        var after = WithoutWording(draft);
        for (var s = 0; s < after.Sections.Count; s++)
        {
            var oldSection = before.Sections[s];
            var newSection = after.Sections[s];
            if (!SameAlone(oldSection with { Fields = [] }, newSection with { Fields = [] }))
            {
                places.Add(new RefusalPlace(RefusalTab.Form, RefusalKind.Other, SectionChanged(draft.Sections[s].Title))
                {
                    SectionKey = newSection.Key
                });
            }

            for (var f = 0; f < newSection.Fields.Count; f++)
            {
                // Each field judged alone, inside the published section, so only the field itself can differ.
                if (!SameAlone(oldSection with { Fields = [oldSection.Fields[f]] }, oldSection with { Fields = [newSection.Fields[f]] }))
                {
                    var key = newSection.Fields[f].Key;
                    places.Add(new RefusalPlace(RefusalTab.Form, RefusalKind.Other, FieldChanged(draft.FieldLabel(key)))
                    {
                        SectionKey = newSection.Key,
                        FieldKeys = [key]
                    });
                }
            }
        }

        if (before.Version != after.Version ||
            before.ObservationDateField != after.ObservationDateField ||
            before.RatedLevelField != after.RatedLevelField ||
            before.EvidenceEpaField != after.EvidenceEpaField ||
            places.Count == 0)
        {
            places.Add(new RefusalPlace(RefusalTab.Form, RefusalKind.Other, FormSettingsChanged));
        }

        return places;
    }

    /// <summary>Whether two sections serialise alike, each as the one section of a form.</summary>
    private static bool SameAlone(FormSection left, FormSection right)
        => string.Equals(
            FormSchemaParser.Serialize(new FormSchema(1, [left])),
            FormSchemaParser.Serialize(new FormSchema(1, [right])),
            StringComparison.Ordinal);

    private static T? TryParse<T>(Func<T> parse)
        where T : class
    {
        try
        {
            return parse();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return null;
        }
    }
}
