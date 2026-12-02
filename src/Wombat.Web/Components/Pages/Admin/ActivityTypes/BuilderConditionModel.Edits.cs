using Wombat.Domain.Activities.Schema;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// Lane A's edits to a condition (flow 21, T420; Q3, Q4, Q12, T5 as changed by A5): each a press or a select's change,
/// never a keystroke. Every edit changes the model alone; the page writes the schema from it at save
/// (<see cref="ToRule" />).
/// </summary>
public sealed partial class BuilderConditionModel
{
    /// <summary>Whether the kept rule's JSON box is open (R3-A12); closing keeps what was typed.</summary>
    public bool KeptJsonOpen { get; set; }

    /// <summary>The rows that name a field: what Always keeps and "Your ‹n› conditions are kept" counts (S20).</summary>
    public int FilledRows => Rows.Count(row => !string.IsNullOrWhiteSpace(row.Field));

    /// <summary>
    /// "Only when…": the rows Always kept come back as they were (A5); with none, one empty row is drawn (R3-A02). Returns the
    /// row whose Field takes the focus, or null for a kept rule, which has none.
    /// </summary>
    public BuilderConditionRow? ChooseOnlyWhen()
    {
        OnlyWhen = true;
        if (IsKept)
        {
            return null;
        }

        if (Rows.Count == 0)
        {
            Rows.Add(new BuilderConditionRow());
        }

        return Rows[0];
    }

    /// <summary>"Always": the rows are hidden and kept until Save draft (A5, S20); nothing else changes.</summary>
    public void ChooseAlways() => OnlyWhen = false;

    /// <summary>Add a condition: a new empty row at the end, whose Field takes the focus.</summary>
    public BuilderConditionRow AddRow()
    {
        var row = new BuilderConditionRow();
        Rows.Add(row);
        return row;
    }

    /// <summary>
    /// Remove: the row goes; the focus goes to the next row's Field, else the previous one's, else "Only when…" (null).
    /// </summary>
    public BuilderConditionRow? RemoveRow(BuilderConditionRow row)
    {
        var index = Rows.IndexOf(row);
        if (index < 0)
        {
            return null;
        }

        Rows.RemoveAt(index);
        if (Rows.Count == 0)
        {
            return null;
        }

        return index < Rows.Count ? Rows[index] : Rows[index - 1];
    }

    /// <summary>
    /// A row's Field chosen: its Test arrives on the first test the field's type takes ("is", or "is filled in" on a type that
    /// takes no value), and its Value is cleared, since a value of one field means nothing to another.
    /// </summary>
    public static void ChooseField(BuilderConditionRow row, string? key, FieldType? type)
    {
        row.Field = string.IsNullOrWhiteSpace(key) ? null : key;
        row.Value = null;
        row.Test = row.Field is null
            ? null
            : ShowIf.OperatorName(BuilderConditionWords.TestOrder(type)[0]);
    }

    /// <summary>A row's Test chosen: a test that takes no value clears it (R3-A09); a value already typed stays otherwise.</summary>
    public static void ChooseTest(BuilderConditionRow row, string? test)
    {
        row.Test = string.IsNullOrWhiteSpace(test) ? null : test;
        if (ShowIf.TryParseOperator(row.Test, out var @operator) && @operator is VisibilityOperator.IsSet or VisibilityOperator.IsNotSet)
        {
            row.Value = null;
        }
    }

    /// <summary>A row's Value, exactly as given (N6: a text value is compared exactly, so it is never trimmed here).</summary>
    public static void ChooseValue(BuilderConditionRow row, string? value) => row.Value = string.IsNullOrEmpty(value) ? null : value;

    /// <summary>"Replace it" (R3-A14): the one-level editor, Only when… and one empty row; the kept rule stays to put back.</summary>
    public BuilderConditionRow Replace()
    {
        KeptReplaced = true;
        KeptJsonOpen = false;
        OnlyWhen = true;
        Join = VisibilityJoin.AllOf;
        Rows = [new BuilderConditionRow()];
        return Rows[0];
    }

    /// <summary>"Put back the kept rule" (R3-A14): the kept rule stands again, as it was; the rows typed in its place go.</summary>
    public void PutBack()
    {
        KeptReplaced = false;
        OnlyWhen = true;
        Rows = [];
    }

    /// <summary>
    /// "Edit this rule as JSON" opens the box laid out by Wombat, one property a line (R3-A12), when what it holds still reads;
    /// "Close the JSON" closes it and keeps what was typed.
    /// </summary>
    public void ToggleKeptJson()
    {
        KeptJsonOpen = !KeptJsonOpen;
        if (KeptJsonOpen && BuilderConditionWords.KeptRule(this) is { } rule)
        {
            KeptJson = FormSchemaParser.SerializeVisibilityRule(rule, indented: true);
        }
    }

    /// <summary>
    /// Whether the rows, joined by all of, can never all hold (A12, M11): two "is" rows naming one field with different
    /// values, or "is X" beside "is not X" on one field. Never on Multi-choice, whose "includes" rows can all hold.
    /// </summary>
    public bool CanNeverAllHold(Func<string, FieldType?> typeOf)
    {
        if (!OnlyWhen || IsKept || Join != VisibilityJoin.AllOf)
        {
            return false;
        }

        var rows = Rows
            .Where(row => !string.IsNullOrWhiteSpace(row.Field) && row.Value is not null)
            .Select(row => (Row: row, Ok: ShowIf.TryParseOperator(row.Test, out var op), Op: op))
            .Where(entry => entry.Ok && entry.Op is VisibilityOperator.EqualTo or VisibilityOperator.NotEqualTo)
            .ToList();

        foreach (var group in rows.GroupBy(entry => entry.Row.Field!.Trim(), StringComparer.Ordinal))
        {
            var type = typeOf(group.Key);
            if (type is null or FieldType.MultiChoice)
            {
                continue;
            }

            var numeric = type is FieldType.Number or FieldType.Scale or FieldType.Likert or FieldType.Rating;
            var equals = group.Where(entry => entry.Op == VisibilityOperator.EqualTo).Select(entry => entry.Row.Value!).ToList();
            var notEquals = group.Where(entry => entry.Op == VisibilityOperator.NotEqualTo).Select(entry => entry.Row.Value!).ToList();
            if (equals.Distinct(ValueComparer(numeric)).Count() > 1 ||
                equals.Any(value => notEquals.Contains(value, ValueComparer(numeric))))
            {
                return true;
            }
        }

        return false;
    }

    private static IEqualityComparer<string> ValueComparer(bool numeric) => numeric ? NumericComparer.Instance : StringComparer.Ordinal;

    private sealed class NumericComparer : IEqualityComparer<string>
    {
        public static readonly NumericComparer Instance = new();

        public bool Equals(string? x, string? y)
            => Read(x) is { } a && Read(y) is { } b ? a == b : string.Equals(x, y, StringComparison.Ordinal);

        public int GetHashCode(string obj) => Read(obj)?.GetHashCode() ?? obj.GetHashCode(StringComparison.Ordinal);

        private static decimal? Read(string? text)
            => decimal.TryParse(text?.Trim(), System.Globalization.NumberStyles.AllowLeadingSign | System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture, out var number) ? number : null;
    }
}
