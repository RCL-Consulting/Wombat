using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Wombat.Domain.Activities.Schema;

/// <summary>
/// The one evaluator of <c>show_if</c> (T421): the operators' names, whether a condition holds on an activity's data, and
/// which fields it reads. <c>SchemaValidator</c> (what the server requires), the form (what the page shows),
/// <c>ActivityService</c> (whether a mover could hide a field) and <c>RatedEvidence</c> (whether a field is guaranteed)
/// all ask here, so the page and the server cannot disagree on what is visible.
/// </summary>
/// <remarks>
/// Every method switches on the condition's shape, so a group (<c>all_of</c>/<c>any_of</c>, flow 21) is one more case
/// in each, not another evaluator.
/// </remarks>
public static class ShowIf
{
    private static readonly (VisibilityOperator Operator, string Name)[] Names =
    [
        (VisibilityOperator.EqualTo, "equals"),
        (VisibilityOperator.NotEqualTo, "not_equals"),
        (VisibilityOperator.IsSet, "is_set"),
        (VisibilityOperator.IsNotSet, "is_not_set"),
        (VisibilityOperator.GreaterThan, "greater_than"),
        (VisibilityOperator.LessThan, "less_than")
    ];

    /// <summary>The operators' JSON names, in the order a list offers them.</summary>
    public static IReadOnlyList<string> OperatorNames { get; } = Names.Select(entry => entry.Name).ToArray();

    /// <summary>The operator's JSON name, as the schema stores it.</summary>
    public static string OperatorName(VisibilityOperator @operator)
        => Names.Single(entry => entry.Operator == @operator).Name;

    /// <summary>The operator a JSON name stands for; false for any name outside the set (no aliases).</summary>
    public static bool TryParseOperator(string? name, out VisibilityOperator @operator)
    {
        foreach (var entry in Names)
        {
            if (string.Equals(entry.Name, name?.Trim(), StringComparison.Ordinal))
            {
                @operator = entry.Operator;
                return true;
            }
        }

        @operator = default;
        return false;
    }

    /// <summary>
    /// A condition from its three parts as written, for the element <paramref name="ownerKey" /> (a section's or a field's
    /// key, for the words). Refuses an operator outside the set, a comparison with no value, a set-test with one, and a
    /// numeric comparison whose value is not a number, with a <see cref="SchemaParseException" /> of kind
    /// <see cref="RefusalKind.InvalidShowIf" /> that its caller places at the element.
    /// </summary>
    public static VisibilityCondition Create(string ownerKey, string field, string operatorName, string? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(field);

        if (!TryParseOperator(operatorName, out var @operator))
        {
            throw Refused(
                $"The condition on '{ownerKey}' uses the operator '{operatorName}', which Wombat does not know. " +
                $"Use one of: {string.Join(", ", OperatorNames)}.",
                operatorName);
        }

        var name = OperatorName(@operator);
        switch (@operator)
        {
            case VisibilityOperator.IsSet or VisibilityOperator.IsNotSet when value is not null:
                throw Refused($"The condition on '{ownerKey}' uses '{name}', which takes no value; remove the value '{value}'.", null);
            case VisibilityOperator.EqualTo or VisibilityOperator.NotEqualTo when value is null:
                throw Refused($"The condition on '{ownerKey}' uses '{name}', which needs a value to compare '{field}' with.", null);
            case VisibilityOperator.GreaterThan or VisibilityOperator.LessThan when !TryReadNumber(value, out _):
                throw Refused(
                    $"The condition on '{ownerKey}' uses '{name}', which needs a number to compare '{field}' with" +
                    (value is null ? "." : $"; '{value}' is not one."),
                    null);
        }

        return new VisibilityCondition(field.Trim(), @operator, value);
    }

    /// <summary>Whether the element shows, on the stored data (an object keyed by field key). No condition: shown.</summary>
    public static bool Holds(VisibilityCondition? condition, JsonElement data)
        => Holds(condition, key => data.ValueKind == JsonValueKind.Object && data.TryGetProperty(key, out var value)
            ? Observed.Of(value)
            : Observed.Unset);

    /// <summary>Whether the element shows, on the form's working data. No condition: shown.</summary>
    public static bool Holds(VisibilityCondition? condition, JsonObject data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return Holds(condition, key => data.TryGetPropertyValue(key, out var node) && node is not null
            ? Observed.Of(JsonSerializer.SerializeToElement(node))
            : Observed.Unset);
    }

    /// <summary>The field keys a condition reads: what a mover would have to write to change whether it holds.</summary>
    public static IReadOnlyList<string> FieldsRead(VisibilityCondition? condition) => condition switch
    {
        null => [],
        _ => [condition.Field]
    };

    /// <summary>Whether a condition could ever hide its element: any condition at all can.</summary>
    public static bool CanHide(VisibilityCondition? condition) => condition is not null;

    private static bool Holds(VisibilityCondition? condition, Func<string, Observed> read)
    {
        if (condition is null)
        {
            return true;
        }

        var observed = read(condition.Field);
        return condition.Operator switch
        {
            VisibilityOperator.EqualTo => observed.Matches(condition.Value),
            VisibilityOperator.NotEqualTo => !observed.Matches(condition.Value),
            VisibilityOperator.IsSet => observed.IsSet,
            VisibilityOperator.IsNotSet => !observed.IsSet,
            VisibilityOperator.GreaterThan => Compare(observed, condition.Value) is > 0,
            VisibilityOperator.LessThan => Compare(observed, condition.Value) is < 0,
            _ => throw new InvalidOperationException($"Unknown show_if operator {condition.Operator}.")
        };
    }

    /// <summary>The sign of value minus target, or null when either is not a number (the element is then hidden).</summary>
    private static int? Compare(Observed observed, string? target)
        => observed.Number is { } number && TryReadNumber(target, out var threshold) ? number.CompareTo(threshold) : null;

    private static bool TryReadNumber(string? text, out decimal number)
        // No thousands separator: "1,5" is not 15 and "1,000" is not a thousand (q21 review).
        => decimal.TryParse(
            text?.Trim(), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out number);

    private static SchemaParseException Refused(string sentence, string? unknownOperator)
        => SchemaParseException.Unplaced(
            new RefusalPlace(RefusalTab.Form, RefusalKind.InvalidShowIf, sentence) { UnknownOperator = unknownOperator });

    /// <summary>A field's value as a condition reads it: whether it is set, its text (or its items) and its number.</summary>
    /// <param name="StoredAsNumber">
    /// Whether the value is a JSON number (T417 stores a number field's value as one). Only then does <c>equals</c> compare
    /// numerically; a string compares as text, so a text field's "01" is not "1" (q21 review).
    /// </param>
    private readonly record struct Observed(bool IsSet, string Text, IReadOnlyList<string>? Items, decimal? Number, bool StoredAsNumber = false)
    {
        public static Observed Unset { get; } = new(false, string.Empty, null, null);

        public static Observed Of(JsonElement value)
        {
            switch (value.ValueKind)
            {
                case JsonValueKind.Null or JsonValueKind.Undefined:
                    return Unset;
                case JsonValueKind.String:
                {
                    var text = value.GetString() ?? string.Empty;
                    // T417: a number field stores a JSON number; a string reading as one (a client that sent text) is
                    // read in that type too, as FormDataTypes would rewrite it.
                    return new Observed(!string.IsNullOrWhiteSpace(text), text, null, TryReadNumber(text, out var parsed) ? parsed : null);
                }

                case JsonValueKind.Number:
                    return new Observed(true, value.GetRawText(), null, value.TryGetDecimal(out var number) ? number : null, StoredAsNumber: true);
                case JsonValueKind.True:
                    return new Observed(true, "true", null, null);
                case JsonValueKind.False:
                    return new Observed(true, "false", null, null);
                case JsonValueKind.Array:
                {
                    var items = value.EnumerateArray()
                        .Select(item => Of(item))
                        .Where(item => item.IsSet)
                        .Select(item => item.Text)
                        .ToArray();
                    return new Observed(items.Length > 0, string.Join(",", items), items, null);
                }

                default:
                    return new Observed(true, value.GetRawText(), null, null);
            }
        }

        /// <summary>
        /// Whether the value is <paramref name="target" />: the same text, the same number (a stored number only), or for a multi-choice one of
        /// the chosen. An unset value matches nothing.
        /// </summary>
        public bool Matches(string? target)
        {
            if (!IsSet || target is null)
            {
                return false;
            }

            if (Items is not null)
            {
                return Items.Contains(target, StringComparer.Ordinal);
            }

            return string.Equals(Text, target, StringComparison.Ordinal) ||
                   (StoredAsNumber && Number is { } number && TryReadNumber(target, out var other) && number == other);
        }
    }
}
