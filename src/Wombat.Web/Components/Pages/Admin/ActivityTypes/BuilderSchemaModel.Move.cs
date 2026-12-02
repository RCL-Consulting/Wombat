namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// Move to section… (flow 21, T420, lane A; Q6, A10): a field leaves its section for the end of another. Keys are global, so
/// nothing that names the field changes: its key, label, rules and condition, and every condition, move and setting naming
/// it, stay as they are. <see cref="BuilderSchemaModel" /> is not partial, so this is its own class beside it.
/// </summary>
internal static class BuilderSchemaMoves
{
    /// <summary>
    /// The sections <paramref name="field" /> may move to: every section but its own, in the form's order, leaving out a
    /// section whose own condition reads the field (it would then read a field hidden with it and never open, the save's
    /// <c>SectionReadsItsOwnField</c>; lane A's review).
    /// </summary>
    public static IReadOnlyList<BuilderSectionModel> Destinations(BuilderSchemaModel schema, BuilderSectionModel from, BuilderFieldModel field)
        => schema.Sections.Where(section => !ReferenceEquals(section, from) && !Reads(section, field)).ToList();

    /// <summary>The other sections left out of <see cref="Destinations" />, because their condition reads the field.</summary>
    public static IReadOnlyList<BuilderSectionModel> Withheld(BuilderSchemaModel schema, BuilderSectionModel from, BuilderFieldModel field)
        => schema.Sections.Where(section => !ReferenceEquals(section, from) && Reads(section, field)).ToList();

    /// <summary>Whether <paramref name="section" />'s own condition, as it stands now, reads <paramref name="field" />.</summary>
    public static bool Reads(BuilderSectionModel section, BuilderFieldModel field)
        => FieldsReadBy(section.Condition).Contains(field.Key.Trim(), StringComparer.Ordinal);

    /// <summary>The field keys a condition reads: its rows' fields, or its kept rule's; none on Always.</summary>
    public static IReadOnlyList<string> FieldsReadBy(BuilderConditionModel condition)
    {
        if (!condition.OnlyWhen)
        {
            return [];
        }

        if (condition.IsKept)
        {
            return BuilderConditionWords.KeptRule(condition) is { } rule ? Wombat.Domain.Activities.Schema.ShowIf.FieldsRead(rule) : [];
        }

        return condition.Rows
            .Where(row => !string.IsNullOrWhiteSpace(row.Field))
            .Select(row => row.Field!.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>Whether the field may move at all: the form holds another section, and its own keeps a field (S2, A10).</summary>
    public static bool CanMove(BuilderSchemaModel schema, BuilderSectionModel from)
        => schema.Sections.Count > 1 && from.Fields.Count > 1;

    /// <summary>
    /// Moves <paramref name="field" /> from <paramref name="from" /> to the end of <paramref name="to" />; false (and nothing
    /// changed) where it may not move there.
    /// </summary>
    public static bool Move(BuilderSchemaModel schema, BuilderSectionModel from, BuilderFieldModel field, BuilderSectionModel to)
    {
        if (ReferenceEquals(from, to) ||
            !CanMove(schema, from) ||
            Reads(to, field) ||
            !schema.Sections.Contains(to) ||
            !from.Fields.Remove(field))
        {
            return false;
        }

        to.Fields.Add(field);
        return true;
    }
}
