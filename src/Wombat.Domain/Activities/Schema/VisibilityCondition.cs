namespace Wombat.Domain.Activities.Schema;

/// <summary>
/// A section's or a field's <c>show_if</c> (flow 21, T420): a <see cref="VisibilityCondition" /> (a leaf) or a
/// <see cref="VisibilityGroup" /> of rules joined by <c>all_of</c> or <c>any_of</c>, at most <see cref="ShowIf.MaxDepth" />
/// levels deep. Whether it holds is <see cref="ShowIf" />'s call, the one evaluator every reader goes through (T421).
/// </summary>
/// <remarks>
/// Compared by value, a group's list included (<see cref="VisibilityGroup.Equals(VisibilityGroup?)" />): a wording-only
/// save compares sections and fields as records (<c>SystemManagedWording</c>), so a list compared by reference would refuse
/// every save of a type holding a group.
/// </remarks>
public abstract record VisibilityRule;

/// <summary>
/// One condition: shown only while <see cref="Field" />'s value meets <see cref="Operator" /> (against <see cref="Value" />,
/// for the operators that compare).
/// </summary>
/// <param name="Field">The key of the field the condition reads.</param>
/// <param name="Operator">One of the closed set; the parser refuses any other name.</param>
/// <param name="Value">
/// What the field is compared with: required by <see cref="VisibilityOperator.EqualTo" />,
/// <see cref="VisibilityOperator.NotEqualTo" /> and the two numeric operators (a number for those), refused by
/// <see cref="VisibilityOperator.IsSet" /> and <see cref="VisibilityOperator.IsNotSet" />.
/// </param>
public sealed record VisibilityCondition(
    string Field,
    VisibilityOperator Operator,
    string? Value) : VisibilityRule;

/// <summary>
/// A group of rules (flow 21, T420): shown while all of them hold (<see cref="VisibilityJoin.AllOf" />) or any of them
/// (<see cref="VisibilityJoin.AnyOf" />). Never empty and never of one: the parser refuses an empty group and reads a group
/// of one as its child (<see cref="ShowIf.Group" />), as the builder writes it.
/// </summary>
public sealed record VisibilityGroup(VisibilityJoin Join, IReadOnlyList<VisibilityRule> Rules) : VisibilityRule
{
    /// <summary>The same join and the same rules in the same order, each compared by value.</summary>
    public bool Equals(VisibilityGroup? other)
        => other is not null && Join == other.Join && Rules.SequenceEqual(other.Rules);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Join);
        foreach (var rule in Rules)
        {
            hash.Add(rule);
        }

        return hash.ToHashCode();
    }
}

/// <summary>How a <see cref="VisibilityGroup" /> joins its rules; JSON names <c>all_of</c> and <c>any_of</c> (<see cref="ShowIf.JoinName" />).</summary>
public enum VisibilityJoin
{
    /// <summary><c>all_of</c>: every rule holds.</summary>
    AllOf,

    /// <summary><c>any_of</c>: at least one rule holds.</summary>
    AnyOf
}

/// <summary>The <c>show_if</c> operators, a closed set (T421). Their JSON names are <see cref="ShowIf.OperatorName" />'s.</summary>
public enum VisibilityOperator
{
    /// <summary><c>equals</c>: the value is the given one (a multi-choice: it is among those chosen).</summary>
    EqualTo,

    /// <summary><c>not_equals</c>: the value is not the given one, or there is none.</summary>
    NotEqualTo,

    /// <summary><c>is_set</c>: the field holds a value (not blank, not an empty choice).</summary>
    IsSet,

    /// <summary><c>is_not_set</c>: the field holds no value.</summary>
    IsNotSet,

    /// <summary><c>greater_than</c>: the value, read as a number, is greater; hidden when it is not a number.</summary>
    GreaterThan,

    /// <summary><c>less_than</c>: the value, read as a number, is less; hidden when it is not a number.</summary>
    LessThan
}

/// <summary>
/// One field as visibility sees it (T425): its key, its section's <c>show_if</c> and its own. What
/// <see cref="ShowIf.HiddenFields(IReadOnlyList{VisibilityElement}, Func{string, System.Text.Json.Nodes.JsonNode})" />
/// settles, from a parsed schema or from the builder's model.
/// </summary>
public sealed record VisibilityElement(string Key, VisibilityRule? SectionRule, VisibilityRule? FieldRule);

/// <summary>
/// What a save stores, <paramref name="DataJson" />, and what it removed because the form hid it (T425):
/// <paramref name="DroppedJson" />, an object of each dropped key and its value before the drop, or null when nothing was.
/// </summary>
public sealed record HiddenDrop(string DataJson, string? DroppedJson)
{
    /// <summary>The dropped keys, in the order the data held them; none when nothing was dropped.</summary>
    public IReadOnlyList<string> DroppedKeys => DroppedJson is null
        ? []
        : System.Text.Json.Nodes.JsonNode.Parse(DroppedJson)!.AsObject().Select(property => property.Key).ToList();
}
