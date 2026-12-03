using System.Text.Json;
using System.Text.Json.Nodes;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// What the live preview leaves out now (flow 21, T420, lane A; T3): each section whose condition does not hold on the
/// preview's data, by title, then each field of a shown section whose condition does not hold, by label, in the form's
/// order. A field inside a hidden section goes with its section and is not named again. And what it draws (T424). Both
/// read the data as the filing page and the save settle it (T425): a hidden field's value decides nothing.
/// </summary>
internal static class PreviewHidden
{
    public static IReadOnlyList<string> Labels(BuilderSchemaModel schema, string? dataJson)
    {
        if (Settled(schema, dataJson) is not { } shown)
        {
            return [];
        }

        // A field by the name a read gives it (Q20): its section in brackets where another field shares its label.
        var names = ConditionFields.Of(schema);
        var hidden = new List<string>();
        foreach (var section in schema.Sections)
        {
            if (!ShowIf.Holds(RuleOf(section.Condition, section.Key), shown))
            {
                hidden.Add(BuilderRefusal.Name(section));
                continue;
            }

            hidden.AddRange(section.Fields
                .Where(field => !ShowIf.Holds(RuleOf(field.Condition, field.Key), shown))
                .Select(field => string.IsNullOrWhiteSpace(field.Key) ? BuilderRefusal.Name(field) : names.NameOf(field.Key)));
        }

        return hidden;
    }

    /// <summary>
    /// The fields the preview draws now (T424): each field of a shown section whose own condition holds, on the same
    /// settled data as <see cref="Labels" /> (T425), so a note about a field (the person line) is drawn only while the
    /// preview, like the filing page, shows that field, a field hidden through a chain included. Unreadable data hides
    /// nothing, as <see cref="Labels" /> names nothing.
    /// </summary>
    public static IReadOnlyList<BuilderFieldModel> ShownFields(BuilderSchemaModel schema, string? dataJson)
    {
        if (Settled(schema, dataJson) is not { } shown)
        {
            return [.. schema.Sections.SelectMany(section => section.Fields)];
        }

        return [.. schema.Sections
            .Where(section => ShowIf.Holds(RuleOf(section.Condition, section.Key), shown))
            .SelectMany(section => section.Fields.Where(field => ShowIf.Holds(RuleOf(field.Condition, field.Key), shown)))];
    }

    /// <summary>
    /// The preview's data without the values of the fields it hides, settled to a fixed point (<see cref="ShowIf.HiddenFields(IReadOnlyList{VisibilityElement}, Func{string, JsonNode})" />);
    /// null when the data does not read.
    /// </summary>
    private static JsonObject? Settled(BuilderSchemaModel schema, string? dataJson)
    {
        JsonObject data;
        try
        {
            data = JsonNode.Parse(string.IsNullOrWhiteSpace(dataJson) ? "{}" : dataJson) as JsonObject ?? [];
        }
        catch (JsonException)
        {
            return null;
        }

        var elements = schema.Sections
            .SelectMany(section => section.Fields.Select(field => new VisibilityElement(
                field.Key.Trim(), RuleOf(section.Condition, section.Key), RuleOf(field.Condition, field.Key))))
            .ToArray();
        return ShowIf.WithoutHidden(
            data, ShowIf.HiddenFields(elements, key => data.TryGetPropertyValue(key, out var node) ? node : null));
    }

    /// <summary>The rule a condition reads as; a rule the Domain refuses while typed (the save says why) hides nothing.</summary>
    private static VisibilityRule? RuleOf(BuilderConditionModel condition, string ownerKey)
    {
        try
        {
            return condition.ToRule(string.IsNullOrWhiteSpace(ownerKey) ? "this" : ownerKey.Trim());
        }
        catch (Exception exception) when (exception is SchemaParseException or ArgumentException)
        {
            return null;
        }
    }
}
