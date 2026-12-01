using FluentAssertions;
using Wombat.Infrastructure.Reporting;

namespace Wombat.Infrastructure.Tests.Reporting;

/// <summary>
/// T405 (flow 20, cdS5): the one order every PDF list is sorted with is case-insensitive ordinal, then ordinal: fixed on
/// every host and culture, "a" beside "A" and still in a fixed order.
/// </summary>
public sealed class ReportOrderTests
{
    [Fact]
    public void Text_FoldsCase_ThenBreaksTheTieByOrdinal()
    {
        new[] { "beta", "Alpha", "alpha", "Beta", "ALPHA", "Ärzte", "zeta" }
            .Order(ReportOrder.Text)
            .Should().Equal("ALPHA", "Alpha", "alpha", "Beta", "beta", "zeta", "Ärzte");
    }

    [Fact]
    public void Text_IsTheSame_UnderAnyCulture()
    {
        var items = new[] { "Œuvre", "oeuvre", "Ö", "O", "o", "Z" };
        var invariant = items.Order(ReportOrder.Text).ToArray();
        var previous = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("sv-SE");
            items.Order(ReportOrder.Text).Should().Equal(invariant);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void Text_HandlesNull_AsFirst()
        => ReportOrder.Text.Compare(null, "a").Should().BeNegative();
}
