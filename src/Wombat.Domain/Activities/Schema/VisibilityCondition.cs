namespace Wombat.Domain.Activities.Schema;

/// <summary>
/// A section's or a field's <c>show_if</c>: shown only while <see cref="Field" />'s value meets <see cref="Operator" />
/// (against <see cref="Value" />, for the operators that compare). Whether it holds is <see cref="ShowIf" />'s call, the
/// one evaluator every reader goes through (T421).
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
    string? Value);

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
