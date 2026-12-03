using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Wombat.Domain.Activities.Schema;

/// <summary>
/// The one evaluator of <c>show_if</c> (T421): the operators' names, whether a condition holds on an activity's data, and
/// which fields it reads. <c>SchemaValidator</c> (what the server requires), the form (what the page shows),
/// <c>ActivityService</c> (whether a mover could hide a field) and <c>RatedEvidence</c> (whether a field is guaranteed)
/// all ask here, so the page and the server cannot disagree on what is visible. Which fields a form hides is
/// <see cref="HiddenFields(FormSchema, JsonObject)" />, settled so that a hidden field's value decides nothing, and every
/// save stores <see cref="WithoutHidden(FormSchema, string)" /> (T425): a hidden field's value is dropped.
/// </summary>
/// <remarks>
/// Every method switches on the rule's shape: a <see cref="VisibilityCondition" /> (a leaf) or a
/// <see cref="VisibilityGroup" /> (<c>all_of</c> / <c>any_of</c>, flow 21, T420), so a group is one more case in each, not
/// another evaluator. <see cref="Depth" /> is the one count of levels: the parser's bound, the read's and the builder's
/// cut-off.
/// </remarks>
public static class ShowIf
{
    /// <summary>
    /// The deepest rule the grammar holds, in <see cref="Depth" />'s count (flow 21, A4): three levels of groups around
    /// their conditions, as R3-A11 keeps one ("three levels deep"), is a depth of 4. The builder's rows write 2 (a
    /// condition, or one group of them); anything deeper it keeps as written.
    /// </summary>
    public const int MaxDepth = MaxGroupLevels + 1;

    /// <summary>The levels of groups a rule may nest, as a person counts them: "more than three levels deep" (A4).</summary>
    public const int MaxGroupLevels = 3;

    /// <summary>How many levels of groups a rule nests, as its words count them: a condition 0, a group of conditions 1.</summary>
    public static int GroupLevels(VisibilityRule? rule) => Math.Max(0, Depth(rule) - 1);

    private static readonly (VisibilityJoin Join, string Name)[] JoinNames =
    [
        (VisibilityJoin.AllOf, "all_of"),
        (VisibilityJoin.AnyOf, "any_of")
    ];

    /// <summary>The join's JSON name, <c>all_of</c> or <c>any_of</c>.</summary>
    public static string JoinName(VisibilityJoin join) => JoinNames.Single(entry => entry.Join == join).Name;

    /// <summary>The join a JSON name stands for; false for any other name.</summary>
    public static bool TryParseJoin(string? name, out VisibilityJoin join)
    {
        foreach (var entry in JoinNames)
        {
            if (string.Equals(entry.Name, name, StringComparison.Ordinal))
            {
                join = entry.Join;
                return true;
            }
        }

        join = default;
        return false;
    }

    /// <summary>
    /// How many levels a rule has: none 0, a condition 1, a group one more than its deepest rule. The parser refuses more
    /// than <see cref="MaxDepth" />; the builder edits a rule of 2 or less as rows (a condition, or one group of them).
    /// </summary>
    public static int Depth(VisibilityRule? rule) => rule switch
    {
        null => 0,
        VisibilityCondition => 1,
        VisibilityGroup group => 1 + group.Rules.Select(Depth).DefaultIfEmpty(0).Max(),
        _ => throw Unknown(rule)
    };

    /// <summary>
    /// A group of <paramref name="rules" /> joined by <paramref name="join" />; a group of one is its one rule (A4: the
    /// parser and the builder both write it bare). Throws on none: the callers refuse an empty group first.
    /// </summary>
    public static VisibilityRule Group(VisibilityJoin join, IReadOnlyList<VisibilityRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        return rules.Count switch
        {
            0 => throw new ArgumentException("A group holds at least one rule.", nameof(rules)),
            1 => rules[0],
            _ => new VisibilityGroup(join, rules.ToArray())
        };
    }

    /// <summary>
    /// The conditions of a rule with the number the builder shows each by ("Condition 2"): a bare condition is 1, a group of
    /// conditions' 1 to n in order; every condition of a rule deeper than the builder's rows (<see cref="Depth" /> above 2) is
    /// 0, placed at the kept rule's box.
    /// </summary>
    public static IEnumerable<(VisibilityCondition Leaf, int Number)> Leaves(VisibilityRule? rule)
    {
        var numbered = Depth(rule) <= 2;
        var number = 0;
        foreach (var leaf in LeavesOf(rule))
        {
            yield return (leaf, numbered ? ++number : 0);
        }
    }

    private static IEnumerable<VisibilityCondition> LeavesOf(VisibilityRule? rule)
    {
        switch (rule)
        {
            case null:
                yield break;
            case VisibilityCondition condition:
                yield return condition;
                yield break;
            case VisibilityGroup group:
                foreach (var child in group.Rules)
                {
                    foreach (var leaf in LeavesOf(child))
                    {
                        yield return leaf;
                    }
                }

                yield break;
            default:
                throw Unknown(rule);
        }
    }

    /// <summary>The same rule with each condition's field mapped by <paramref name="rename" /> (Repeat's renumbering).</summary>
    public static VisibilityRule RenameFields(VisibilityRule rule, Func<string, string> rename)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(rename);
        return rule switch
        {
            VisibilityCondition condition => condition with { Field = rename(condition.Field) },
            VisibilityGroup group => new VisibilityGroup(group.Join, group.Rules.Select(child => RenameFields(child, rename)).ToArray()),
            _ => throw Unknown(rule)
        };
    }

    /// <summary>
    /// The tests a condition may ask of a field of <paramref name="type" /> (T2, Q5), in the order a list offers them: all
    /// six on a number (Number, Scale, Likert, Rating); is, is not, filled in and not filled in on a value compared as text
    /// or a choice (Text, Long text, Date, Choice, Multi-choice, EPA) and on a Checkbox (is <c>true</c>, ticked, or
    /// <c>false</c>, unticked: <see cref="CheckboxValues" />); filled in or not on anything else (User, Procedure reference,
    /// File, Signature, DateTime, Markdown). The save refuses a test outside it
    /// (<see cref="RefusalKind.ShowIfTestNotForType" />), and the builder offers exactly it.
    /// </summary>
    public static IReadOnlyList<VisibilityOperator> OperatorsFor(FieldType type) => type switch
    {
        FieldType.Number or FieldType.Scale or FieldType.Likert or FieldType.Rating => AllOperators,
        FieldType.Text or FieldType.LongText or FieldType.Date or FieldType.Choice or FieldType.MultiChoice or FieldType.Epa
            => ValueOperators,
        // A checkbox stores a JSON boolean, false as well as true, so "is filled in" holds either way: ticked or unticked is
        // "is" true or false (the § 0 review). Its value must be one of the two (CheckboxValues).
        FieldType.Checkbox => ValueOperators,
        _ => SetOperators
    };

    /// <summary>The values an "is" or "is not" condition on a Checkbox may compare with: <c>true</c> (ticked), <c>false</c>.</summary>
    public static IReadOnlyList<string> CheckboxValues { get; } = ["true", "false"];

    private static readonly VisibilityOperator[] AllOperators =
    [
        VisibilityOperator.EqualTo, VisibilityOperator.NotEqualTo, VisibilityOperator.IsSet, VisibilityOperator.IsNotSet,
        VisibilityOperator.GreaterThan, VisibilityOperator.LessThan
    ];

    private static readonly VisibilityOperator[] ValueOperators =
        [VisibilityOperator.EqualTo, VisibilityOperator.NotEqualTo, VisibilityOperator.IsSet, VisibilityOperator.IsNotSet];

    private static readonly VisibilityOperator[] SetOperators = [VisibilityOperator.IsSet, VisibilityOperator.IsNotSet];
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

    /// <summary>
    /// Whether one rule holds on the data (an object keyed by field key), reading every value it finds. No rule: shown.
    /// Whether a form's element shows is this on the data <see cref="WithoutHidden(FormSchema, JsonObject)" /> leaves (T425).
    /// </summary>
    public static bool Holds(VisibilityRule? rule, JsonElement data)
        => Holds(rule, key => data.ValueKind == JsonValueKind.Object && data.TryGetProperty(key, out var value)
            ? Observed.Of(value)
            : Observed.Unset);

    /// <summary>Whether the element shows, on the form's working data. No rule: shown.</summary>
    public static bool Holds(VisibilityRule? rule, JsonObject data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return Holds(rule, key => data.TryGetPropertyValue(key, out var node) && node is not null
            ? Observed.Of(JsonSerializer.SerializeToElement(node))
            : Observed.Unset);
    }

    /// <summary>
    /// The data as the form shows it (T425): <paramref name="data" /> without the value of any field the form hides, its own
    /// condition or its section's not holding. Visibility is settled to a fixed point, so a condition reads a hidden field as
    /// blank whatever value it still carries (<see cref="HiddenFields(IReadOnlyList{VisibilityElement}, Func{string, JsonNode})" />).
    /// The save stores this, before validation and the gates; the form reads visibility from it while keeping every typed
    /// value until the save; the validator requires only what it shows.
    /// </summary>
    /// <returns>A new object; <paramref name="data" /> is not changed.</returns>
    public static JsonObject WithoutHidden(FormSchema schema, JsonObject data)
    {
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentNullException.ThrowIfNull(data);

        return WithoutHidden(data, HiddenFields(schema, data));
    }

    /// <summary>A copy of <paramref name="data" /> without the keys in <paramref name="hidden" />.</summary>
    public static JsonObject WithoutHidden(JsonObject data, IReadOnlySet<string> hidden)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(hidden);

        var shown = new JsonObject();
        foreach (var (key, value) in data)
        {
            if (!hidden.Contains(key))
            {
                shown[key] = value?.DeepClone();
            }
        }

        return shown;
    }

    /// <summary>
    /// <see cref="WithoutHidden(FormSchema, JsonObject)" /> on serialised data: the same text when nothing is hidden, else
    /// the data without the hidden values. Text that is not a JSON object is returned as it came, for the caller's refusal.
    /// </summary>
    public static string WithoutHidden(FormSchema schema, string dataJson) => DropHidden(schema, dataJson).DataJson;

    /// <summary>
    /// What a save stores and what it removed (T425): <see cref="WithoutHidden(FormSchema, string)" />, with the dropped
    /// keys and their values as they were before the drop, so no drop is silent. Both are written as every stored activity
    /// value is (<c>JsonUtilities.Normalize</c>). Nothing hidden: the same text, and no drop.
    /// </summary>
    public static HiddenDrop DropHidden(FormSchema schema, string dataJson)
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
            return new HiddenDrop(dataJson, null);
        }

        if (root is not JsonObject data)
        {
            return new HiddenDrop(dataJson, null);
        }

        var hidden = HiddenFields(schema, data);
        if (!data.Any(property => hidden.Contains(property.Key)))
        {
            return new HiddenDrop(dataJson, null);
        }

        var dropped = new JsonObject();
        foreach (var (key, value) in data.Where(property => hidden.Contains(property.Key)).ToList())
        {
            data.Remove(key);
            dropped[key] = value;
        }

        return new HiddenDrop(JsonUtilities.Normalize(data.ToJsonString()), JsonUtilities.Normalize(dropped.ToJsonString()));
    }

    /// <summary>
    /// The keys of the fields the form hides on <paramref name="data" />, settled as
    /// <see cref="WithoutHidden(FormSchema, JsonObject)" /> settles them.
    /// </summary>
    public static IReadOnlySet<string> HiddenFields(FormSchema schema, JsonObject data)
    {
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentNullException.ThrowIfNull(data);

        return HiddenFields(
            schema.Sections
                .SelectMany(section => section.Fields.Select(field => new VisibilityElement(field.Key, section.ShowIf, field.ShowIf)))
                .ToArray(),
            key => data.TryGetPropertyValue(key, out var node) ? node : null);
    }

    /// <summary>
    /// The keys of the <paramref name="elements" /> hidden on the data <paramref name="read" /> answers from, settled to a
    /// fixed point (T425): a field is hidden when its section's condition or its own does not hold on the data with every
    /// hidden field read as blank.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The chain.</b> A hidden field's value decides nothing. Each round reads the data with the previous round's hidden
    /// fields blanked and finds what that hides; it stops when a round finds the set it read with. The save refuses a field's
    /// condition that leads back to itself, so the reads form no circle and the rounds settle within the longest chain, on
    /// the one answer that judges each field by the fields before it: with "show the supervisor when the audience is
    /// Registrars" and "show the supervisor's note when the supervisor is set", choosing Medical students hides the
    /// supervisor and so the note, though the supervisor still holds a name on the page. A field hidden in one round shows
    /// again in the next, keeping its value, when the field that hid it is itself hidden.
    /// </para>
    /// <para>
    /// <b>A circle the save does not see.</b> The save's check follows fields' own conditions; a circle through a section's
    /// condition (the section reads a field whose condition reads one of the section's fields) can make the rounds
    /// alternate. After more rounds than there are fields it settles by hiding: from then the hidden set only grows, so it
    /// ends, and every field it leaves shown shows on the data it leaves.
    /// </para>
    /// <para>
    /// A key that more than one element declares (a schema built in code; the save refuses duplicates) is hidden only when
    /// every one of them is.
    /// </para>
    /// </remarks>
    public static IReadOnlySet<string> HiddenFields(IReadOnlyList<VisibilityElement> elements, Func<string, JsonNode?> read)
    {
        ArgumentNullException.ThrowIfNull(elements);
        ArgumentNullException.ThrowIfNull(read);

        var hidden = new HashSet<string>(StringComparer.Ordinal);
        if (!elements.Any(element => CanHide(element.SectionRule) || CanHide(element.FieldRule)))
        {
            return hidden;
        }

        for (var round = 0; round <= elements.Count + 1; round++)
        {
            var next = HiddenOn(elements, read, hidden);
            if (next.SetEquals(hidden))
            {
                return hidden;
            }

            hidden = next;
        }

        while (true)
        {
            var next = HiddenOn(elements, read, hidden);
            if (next.IsSubsetOf(hidden))
            {
                return hidden;
            }

            hidden.UnionWith(next);
        }
    }

    private static HashSet<string> HiddenOn(
        IReadOnlyList<VisibilityElement> elements,
        Func<string, JsonNode?> read,
        IReadOnlySet<string> blanked)
    {
        Observed Read(string key)
            => blanked.Contains(key) || read(key) is not { } node
                ? Observed.Unset
                : Observed.Of(JsonSerializer.SerializeToElement(node));

        var shown = new HashSet<string>(StringComparer.Ordinal);
        var hidden = new HashSet<string>(StringComparer.Ordinal);
        foreach (var element in elements)
        {
            if (Holds(element.SectionRule, Read) && Holds(element.FieldRule, Read))
            {
                shown.Add(element.Key);
            }
            else
            {
                hidden.Add(element.Key);
            }
        }

        hidden.ExceptWith(shown);
        return hidden;
    }

    /// <summary>
    /// The field keys a rule reads, each once, in the order its conditions name them: what a mover would have to write to
    /// change whether it holds.
    /// </summary>
    public static IReadOnlyList<string> FieldsRead(VisibilityRule? rule)
        => LeavesOf(rule).Select(leaf => leaf.Field).Distinct(StringComparer.Ordinal).ToArray();

    /// <summary>Whether a rule could ever hide its element: any rule at all can.</summary>
    public static bool CanHide(VisibilityRule? rule) => rule is not null;

    private static bool Holds(VisibilityRule? rule, Func<string, Observed> read) => rule switch
    {
        null => true,
        VisibilityCondition condition => Holds(condition, read),
        VisibilityGroup { Join: VisibilityJoin.AllOf } group => group.Rules.All(child => Holds(child, read)),
        VisibilityGroup group => group.Rules.Any(child => Holds(child, read)),
        _ => throw Unknown(rule)
    };

    private static InvalidOperationException Unknown(VisibilityRule rule)
        => new($"Unknown show_if shape {rule.GetType().Name}.");

    private static bool Holds(VisibilityCondition condition, Func<string, Observed> read)
    {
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
