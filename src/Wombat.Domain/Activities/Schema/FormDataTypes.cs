using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Wombat.Domain.Activities.Schema;

/// <summary>
/// The JSON type each field type is stored as, and the one place a value arriving as text is put into it (T417).
/// </summary>
/// <remarks>
/// <para>
/// <b>Stored types.</b> <see cref="FieldType.Number" />, <see cref="FieldType.Rating" />, <see cref="FieldType.Scale" />
/// and <see cref="FieldType.Likert" /> are JSON numbers; <see cref="FieldType.Epa" /> and
/// <see cref="FieldType.ProcedureRef" /> are JSON integers (an id); <see cref="FieldType.Checkbox" /> is a JSON boolean;
/// <see cref="FieldType.MultiChoice" /> is an array of strings; every other type is a JSON string (a date is
/// <c>yyyy-MM-dd</c>, a person is their user id).
/// </para>
/// <para>
/// <b>One rule for what is rewritten.</b> A string is rewritten into the number or boolean its field asks for when it
/// reads as one without loss (<c>"6"</c> becomes <c>6</c>, <c>" 7 "</c> becomes <c>7</c>, <c>"true"</c> becomes
/// <c>true</c>). Nothing is ever rewritten INTO a string, and nothing else is touched: a value that does not read as its
/// type, a number in a text, choice or person field, and a key the schema does not declare are left exactly as they
/// came, for <c>SchemaValidator</c> to refuse in words. So a person field holding a number (which no actor rule could
/// ever match) is refused, never quietly made to look like an id.
/// </para>
/// <para>
/// Every write path runs the data through <see cref="Normalize" /> before it validates or compares anything (the form
/// at create, the merged data of a move and of a save, both sides of the "unchanged" comparison a merge makes), and the
/// validator then requires the stored type. The form writes the stored type itself (<see cref="ToNode" />), so the
/// rewrite is for a client that sends text.
/// </para>
/// </remarks>
public static class FormDataTypes
{
    /// <summary>
    /// The data with every declared field's value in its stored type where it reads as one; otherwise unchanged. Data
    /// that is not a JSON object is returned as it came, for the caller's own refusal.
    /// </summary>
    public static string Normalize(FormSchema schema, string dataJson)
    {
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentNullException.ThrowIfNull(dataJson);

        JsonNode? root;
        try
        {
            root = JsonNode.Parse(dataJson);
        }
        catch (JsonException)
        {
            return dataJson;
        }

        if (root is not JsonObject data)
        {
            return dataJson;
        }

        var typeByKey = FieldTypesByKey(schema);
        foreach (var key in data.Select(property => property.Key).ToList())
        {
            if (typeByKey.TryGetValue(key, out var type) &&
                data[key] is JsonValue value &&
                value.GetValueKind() == JsonValueKind.String &&
                TryRetype(type, value.GetValue<string>(), out var typed))
            {
                data[key] = typed;
            }
        }

        return data.ToJsonString();
    }

    /// <summary>
    /// What the form stores for <paramref name="text" /> in a field of <paramref name="type" />: the stored type when the
    /// text reads as one, else the text itself (which the server then refuses). Not for a multi-choice field.
    /// </summary>
    public static JsonNode ToNode(FieldType type, string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return TryRetype(type, text, out var typed) ? typed : JsonValue.Create(text);
    }

    /// <summary>Whether a field of <paramref name="type" /> is stored as a JSON number.</summary>
    public static bool IsNumeric(FieldType type)
        => type is FieldType.Number or FieldType.Rating or FieldType.Scale or FieldType.Likert;

    /// <summary>Whether a field of <paramref name="type" /> is stored as a JSON integer naming a row.</summary>
    public static bool IsIdentifier(FieldType type)
        => type is FieldType.Epa or FieldType.ProcedureRef;

    private static bool TryRetype(FieldType type, string text, out JsonNode typed)
    {
        var trimmed = text.Trim();
        if (IsNumeric(type) &&
            decimal.TryParse(trimmed, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number))
        {
            // An integral value is written as an integer, so "6" and "6.0" are both stored as the 6 a scale offers.
            typed = number == decimal.Truncate(number) && number is >= long.MinValue and <= long.MaxValue
                ? JsonValue.Create((long)number)
                : JsonValue.Create(number);
            return true;
        }

        if (IsIdentifier(type) &&
            int.TryParse(trimmed, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var id))
        {
            typed = JsonValue.Create(id);
            return true;
        }

        if (type == FieldType.Checkbox && bool.TryParse(trimmed, out var flag))
        {
            typed = JsonValue.Create(flag);
            return true;
        }

        typed = null!;
        return false;
    }

    private static Dictionary<string, FieldType> FieldTypesByKey(FormSchema schema)
    {
        var types = new Dictionary<string, FieldType>(StringComparer.Ordinal);
        foreach (var field in schema.Sections.SelectMany(section => section.Fields))
        {
            types.TryAdd(field.Key, field.Type);
        }

        return types;
    }
}
