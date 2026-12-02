using Bunit;
using FluentAssertions;
using Wombat.Web.Components.Shared;

namespace Wombat.Web.Tests.Shared;

/// <summary>T385: text whose ISO dates never break at their hyphens, each a <c>.nowrap</c> span, the rest as given.</summary>
public sealed class WholeDatesTests : TestContext
{
    [Theory]
    [InlineData("Mini-CEX · PAED-003 · 2026-10-18", "Mini-CEX · PAED-003 · <span class=\"nowrap\">2026-10-18</span>")]
    [InlineData("Your programme started on 2023-01-15.", "Your programme started on <span class=\"nowrap\">2023-01-15</span>.")]
    [InlineData("2023-01-15 to 2026-10-26", "<span class=\"nowrap\">2023-01-15</span> to <span class=\"nowrap\">2026-10-26</span>")]
    [InlineData("Today, on the South African calendar.", "Today, on the South African calendar.")]
    [InlineData("PAED-2026-1", "PAED-2026-1")]
    public void EachIsoDate_IsANowrapSpan_TheRestAsGiven(string text, string markup)
    {
        var cut = RenderComponent<WholeDates>(parameters => parameters.Add(p => p.Text, text));

        cut.Markup.Should().Be(markup);
        cut.Nodes.Select(node => node.TextContent).Aggregate(string.Empty, string.Concat).Should().Be(text);
    }

    [Fact]
    public void NoText_RendersNothing()
    {
        RenderComponent<WholeDates>(parameters => parameters.Add(p => p.Text, (string?)null)).Markup.Should().BeEmpty();
    }
}
