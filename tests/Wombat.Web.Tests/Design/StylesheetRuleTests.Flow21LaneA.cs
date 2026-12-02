using FluentAssertions;

namespace Wombat.Web.Tests.Design;

/// <summary>
/// Flow 21, lane A's review (T420): below 641px the Shown part's and the Section part's controls are 44px (DESIGN.md's
/// 44px rule): the condition rows' selects, inputs and buttons, the radios' labels, and the kept rule's buttons.
/// </summary>
public sealed partial class StylesheetRuleTests
{
    [Fact]
    public void TheShownAndSectionParts_Are44pxBelow641()
    {
        const string phone = "@media (max-width: 640.98px)";
        var css = Stylesheet.AppCss();

        foreach (var selector in new[] { ".shown-part .btn", ".shown-part .form-select", ".shown-part .form-control", ".section-part .btn", ".section-part .form-select" })
        {
            css.ComputedIn(phone, selector)["min-height"].Should().Be("2.75rem", selector);
        }

        var label = css.ComputedIn(phone, ".shown-part .form-check label");
        label["min-height"].Should().Be("2.75rem");
        label["display"].Should().Be("inline-flex");
        css.RulesFor(".shown-part .btn").Should().BeEmpty("only below 641px");
    }
}
