using System.Text.Json;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// What the live preview leaves out now (flow 21, T420, lane A; T3): each section whose condition does not hold on the
/// preview's data, by title, then each field of a shown section whose condition does not hold, by label, in the form's
/// order. A field inside a hidden section goes with its section and is not named again.
/// </summary>
internal static class PreviewHidden
{
    public static IReadOnlyList<string> Labels(BuilderSchemaModel schema, string? dataJson)
    {
        JsonElement data;
        try
        {
            using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(dataJson) ? "{}" : dataJson);
            data = document.RootElement.Clone();
        }
        catch (JsonException)
        {
            return [];
        }

        // A field by the name a read gives it (Q20): its section in brackets where another field shares its label.
        var names = ConditionFields.Of(schema);
        var hidden = new List<string>();
        foreach (var section in schema.Sections)
        {
            if (!Holds(section.Condition, section.Key, data))
            {
                hidden.Add(BuilderRefusal.Name(section));
                continue;
            }

            hidden.AddRange(section.Fields
                .Where(field => !Holds(field.Condition, field.Key, data))
                .Select(field => string.IsNullOrWhiteSpace(field.Key) ? BuilderRefusal.Name(field) : names.NameOf(field.Key)));
        }

        return hidden;
    }

    /// <summary>Whether a condition holds; a rule the Domain refuses while typed (the save says why) hides nothing.</summary>
    private static bool Holds(BuilderConditionModel condition, string ownerKey, JsonElement data)
    {
        try
        {
            return ShowIf.Holds(condition.ToRule(string.IsNullOrWhiteSpace(ownerKey) ? "this" : ownerKey.Trim()), data);
        }
        catch (Exception exception) when (exception is SchemaParseException or ArgumentException)
        {
            return true;
        }
    }
}
