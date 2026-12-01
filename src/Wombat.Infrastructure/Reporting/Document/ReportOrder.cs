namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// The one order every list in a Wombat PDF is sorted with (T405, flow 20, cdS5): case-insensitive ordinal, then ordinal,
/// so "a" and "A" sit together and still have a fixed order. In memory, never the database's or the culture's collation,
/// which differ between hosts and would change the bytes. Ties beyond the text are broken by id, by the caller.
/// </summary>
internal sealed class ReportOrder : IComparer<string>
{
    /// <summary>The comparer.</summary>
    public static IComparer<string> Text { get; } = new ReportOrder();

    private ReportOrder()
    {
    }

    public int Compare(string? x, string? y)
    {
        var folded = StringComparer.OrdinalIgnoreCase.Compare(x, y);
        return folded != 0 ? folded : StringComparer.Ordinal.Compare(x, y);
    }
}
