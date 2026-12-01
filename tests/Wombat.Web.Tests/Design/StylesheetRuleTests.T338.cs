using System.Text.RegularExpressions;
using FluentAssertions;

namespace Wombat.Web.Tests.Design;

/// <summary>
/// T338: the shell's and the stylesheet's leftovers the design system's re-sync to flow 01 found. T360: Programme
/// trainees' Last filed keeps a date whole.
/// </summary>
public sealed partial class StylesheetRuleTests
{
    private const string T338Phone = "@media (max-width: 640.98px)";

    [Fact]
    public void TheBrandMark_Is28pxInThePhoneBar_And32pxInTheSignedOutBar()
    {
        // The 28px rule was unscoped, so at phone width the signed-out bar's mark shrank too, where DESIGN.md keeps 32px.
        var layout = Stylesheet.Load(Stylesheet.WebFile("Components", "Layout", "MainLayout.razor.css"));

        layout.Computed(".brand-mark").Should().Contain(new Dictionary<string, string> { ["height"] = "32px", ["width"] = "32px" });
        layout.RulesFor(".brand-mark", T338Phone).Should().BeEmpty("no phone rule reaches the signed-out bar's mark");
        layout.RulesFor(".sidebar .brand-mark", T338Phone).Should().ContainSingle()
            .Which.Declarations.Select(declaration => $"{declaration.Property}: {declaration.Value}")
            .Should().Equal("height: 28px", "width: 28px");
    }

    [Fact]
    public void BareCode_IsInTheSystemsMonoFace()
    {
        // About twenty bare <code> elements rendered in the browser's monospace.
        Stylesheet.AppCss().Computed("code").Should().Contain(new Dictionary<string, string>
        {
            ["font-family"] = "var(--font-mono)",
            ["font-size"] = "0.875em",
        });
    }

    [Fact]
    public void NoSharedComponent_CarriesAStaticInlineStyle()
    {
        // DashboardCard's link carried style="text-decoration:none;color:inherit;". A style with a value the data decides
        // (a bar's width, a skeleton's size) is the one inline style a component may write: no class can hold it.
        var shared = Stylesheet.WebFile("Components", "Shared");
        var found = Directory.EnumerateFiles(shared, "*.razor", SearchOption.AllDirectories)
            .SelectMany(path => InlineStyle().Matches(File.ReadAllText(path))
                .Where(match => !match.Groups["value"].Value.Contains('@'))
                .Select(match => $"{Path.GetRelativePath(shared, path)}: {match.Value}"))
            .ToList();

        found.Should().BeEmpty("a component's look is a class in app.css (DESIGN.md § Non-negotiables)");
    }

    [Fact]
    public void AnUnselectedTab_HasNoEdgeToFailContrast()
    {
        // T338 item 5: the unselected tab was edged in --border-color, below 3:1. It has no edge now: only a transparent
        // underline that the selected tab colours (ContrastTests holds the selected one's).
        var tab = Stylesheet.AppCss().Computed(".tab-bar-tab");

        tab["border"].Should().Be("0");
        tab["border-bottom"].Should().Be("3px solid transparent");
    }

    [Fact]
    public void TheNowrapUtility_KeepsADateWhole()
    {
        // T360: Programme trainees' Last filed broke an ISO date at its hyphen ("2026-10-" over "05") at 1280px; the date
        // sits in span.nowrap (ProgrammeTraineesPageTests holds the markup).
        Stylesheet.AppCss().Computed(".nowrap")["white-space"].Should().Be("nowrap");
    }

    [GeneratedRegex(@"style=""(?<value>[^""]*)""")]
    private static partial Regex InlineStyle();
}
