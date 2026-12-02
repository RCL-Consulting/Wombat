using FluentAssertions;

namespace Wombat.Web.Tests.Design;

/// <summary>
/// Flow 21 (T420, build-contracts § 0.10): the shared rules § 0 writes from round 3's f21r3.css, under one heading, with
/// no new token: the kept rule's nested list (S1), the diagram (S2), the workflow tables' 1150px stack (S3), the key under
/// a name (S4), the refused rows and cards (R1, with the forced-colours line for an open row), the condition row (R2).
/// </summary>
public sealed partial class StylesheetRuleTests
{
    private const string Stack1150 = "@media (max-width: 1150px)";
    private const string ForcedColours = "@media (forced-colors: active)";

    [Fact]
    public void Flow21_SharedPart_IsOneHeadedBlock_WithNoCanvasRule()
    {
        var text = File.ReadAllText(Stylesheet.WebFile("wwwroot", "app.css"));
        var start = text.IndexOf("/* Flow 21: shared (T420). § 0.", StringComparison.Ordinal);
        var end = text.IndexOf("/* end Flow 21: shared */", StringComparison.Ordinal);

        start.Should().BePositive();
        end.Should().BeGreaterThan(start);
        var block = Stylesheet.WithoutComments(text[start..end]);
        block.Should().NotContain(".cv-", "the canvas's rules never ship");
        System.Text.RegularExpressions.Regex.IsMatch(block, @"(^|[;{\s])--[\w-]+\s*:").Should().BeFalse("no new token is declared");
    }

    [Fact]
    public void AKeptRule_NestsWithAnIndentAndAHairline_S1()
    {
        var css = Stylesheet.AppCss();

        var nested = css.Computed(".kept-rule .kept-rule");
        nested["border-left"].Should().Be("1px solid var(--border-color)");
        nested["padding-left"].Should().Be("var(--space-md)");
        css.Computed(".kept-rule li + li")["margin-top"].Should().Be("var(--space-xs)");
    }

    [Fact]
    public void TheDiagram_IsNeverScaled_AndDrawnByToken_S2()
    {
        var css = Stylesheet.AppCss();

        css.Computed(".workflow-diagram svg")["max-width"].Should().Be("none");
        css.Computed(".workflow-diagram")["min-width"].Should().Be("0");
        css.Computed(".workflow-diagram .wd-box")["stroke"].Should().Be("var(--input-border)");
        css.Computed(".workflow-diagram .wd-box--final")["stroke"].Should().Be("var(--primary-color)");
        css.Computed(".workflow-diagram .wd-box--apart")["stroke-dasharray"].Should().Be("6 4");
        css.Computed(".workflow-diagram .wd-edge")["stroke"].Should().Be("var(--primary-color)");
        css.Computed(".workflow-diagram .wd-head")["fill"].Should().Be("var(--primary-color)");
        css.Computed(".workflow-diagram .wd-move")["paint-order"].Should().Be("stroke");
        css.Computed(".workflow-diagram .wd-tag")["fill"].Should().Be("var(--muted-text)");
        css.Computed(".workflow-diagram figcaption")["color"].Should().Be("var(--muted-text)");
        css.RulesFor(".workflow-diagram .wd-scroll").Should().BeEmpty("round 3 dropped the scroll box");
    }

    [Fact]
    public void TheWorkflowTables_StackFrom1150_LaidOutFixed_S3()
    {
        var css = Stylesheet.AppCss();

        css.ComputedIn(Stack1150, ".workflow-readout .clinic-table--stack-wide")["table-layout"].Should().Be("fixed");
        css.ComputedIn(Stack1150, ".workflow-readout .clinic-table--stack-wide tbody tr")["display"].Should().Be("grid");
        css.ComputedIn(Stack1150, ".workflow-readout .clinic-table--stack-wide .btn")["min-height"].Should().Be("2.75rem");
        css.ComputedIn(Stack1150, ".workflow-readout .clinic-table--stack-wide thead")["position"].Should().Be("absolute");
    }

    [Fact]
    public void AKeyUnderAStatesName_BreaksOnlyWhereItWouldOverflow_S4()
        => Stylesheet.AppCss().Computed(".workflow-readout th[scope=\"row\"] .person-cell span")["overflow-wrap"]
            .Should().Be("break-word");

    [Fact]
    public void ARefusedRowAndCard_CarryTheDangerStripe_AnOpenRowsHeaderTheSecondary_R1()
    {
        var css = Stylesheet.AppCss();

        css.Computed(".workflow-readout .clinic-table tbody tr.is-refused > :first-child")["box-shadow"].Should().Be("inset 4px 0 0 var(--danger-color)");
        css.Computed(".workflow-readout .clinic-table tbody tr.is-editing > th:first-child")["box-shadow"].Should().Be("inset 4px 0 0 var(--secondary-color)");
        css.Computed(".workflow-readout .clinic-table tbody tr.is-editing.is-refused > :first-child")["box-shadow"].Should().Be("inset 4px 0 0 var(--danger-color)");
        css.Computed(".detail-card.is-refused")["box-shadow"].Should().Be("inset 4px 0 0 var(--danger-color), var(--shadow-raised)");
        css.ComputedIn(Stack1150, ".workflow-readout .clinic-table--stack-wide tbody tr.is-refused")["box-shadow"]
            .Should().Be("inset 4px 0 0 var(--danger-color)");
        css.ComputedIn(Stack1150, ".workflow-readout .clinic-table--stack-wide tbody tr.is-editing:not(.is-refused)")["box-shadow"]
            .Should().Be("inset 4px 0 0 var(--secondary-color)");
    }

    [Fact]
    public void InForcedColours_TheStripesAreBorders_AnOpenRowsHighlight()
    {
        var css = Stylesheet.AppCss();

        css.ComputedIn(ForcedColours, ".workflow-readout .clinic-table tbody tr.is-refused > :first-child")["border-left"].Should().Be("4px solid CanvasText");
        css.ComputedIn(ForcedColours, ".workflow-readout .clinic-table tbody tr.is-editing > th:first-child")["border-left"].Should().Be("4px solid Highlight");
        css.ComputedIn(ForcedColours, ".workflow-readout .clinic-table tbody tr.is-editing.is-refused > :first-child")["border-left"].Should().Be("4px solid CanvasText");
        css.ComputedIn(ForcedColours, ".detail-card.is-refused")["border-left"].Should().Be("4px solid CanvasText");
    }

    /// <summary>
    /// The § 0 review: the table stripes are the builder's alone, so an open line elsewhere (the review sitting's
    /// AgendaTable, tr.is-editing with a th row header) is drawn as before, on the desktop and stacked.
    /// </summary>
    [Fact]
    public void TheRowStripes_AreScopedToTheWorkflowTables_NoOtherPageChanges()
    {
        var rules = Stylesheet.Parse(File.ReadAllText(Stylesheet.WebFile("wwwroot", "app.css")));

        rules.SelectMany(rule => Stylesheet.SplitOutsideQuotes(rule.Selector, ','))
            .Select(selector => selector.Trim())
            .Where(selector => selector.Contains("tr.is-refused", StringComparison.Ordinal)
                || selector.Contains("tr.is-editing > th", StringComparison.Ordinal)
                || selector.Contains("tr.is-editing.is-refused", StringComparison.Ordinal))
            .Should().NotBeEmpty()
            .And.OnlyContain(selector => selector.StartsWith(".workflow-readout ", StringComparison.Ordinal));
    }

    [Fact]
    public void AConditionRow_IsABareFieldset_WithAHairlineBetween_R2()
    {
        var css = Stylesheet.AppCss();

        css.Computed(".condition-row")["border"].Should().Be("0");
        css.Computed(".condition-row + .condition-row")["border-top"].Should().Be("1px solid var(--border-color)");
        css.Computed(".condition-row > legend")["color"].Should().Be("var(--muted-text)");
    }

    /// <summary>
    /// Flow 21, lane C (A1, M3): the figure is a size container; the top-to-bottom drawing shows by default and the
    /// left-to-right one from the card width its bucket names (WorkflowDiagramLayout.FitWidths), so a drawing is never
    /// scaled or scrolled and one image is read.
    /// </summary>
    [Fact]
    public void TheDiagram_ShowsLeftToRightOnlyWhereTheCardHoldsIt_LaneC()
    {
        var css = Stylesheet.AppCss();

        css.Computed(".workflow-diagram")["container-type"].Should().Be("inline-size");
        css.Computed(".workflow-diagram .wd-lr")["display"].Should().Be("none");
        foreach (var (width, bucket) in Wombat.Web.Components.Pages.Admin.ActivityTypes.WorkflowDiagramLayout.FitWidths.Select((width, i) => (width, i + 1)))
        {
            var query = $"@container (min-width: {width}px)";
            css.ComputedIn(query, $".workflow-diagram.wd-fit-{bucket} .wd-lr")["display"].Should().Be("block");
            css.ComputedIn(query, $".workflow-diagram.wd-fit-{bucket} .wd-tb")["display"].Should().Be("none");
        }
    }

    /// <summary>
    /// The render sweep (T420): under a 308px figure the narrow top-to-bottom drawing (wd-tb-1) shows in place of the one
    /// laid out for 308, so nothing is drawn past the card at 320 (WCAG's reflow width) or beside the sidebar at 641.
    /// </summary>
    [Fact]
    public void UnderA308PxFigure_TheNarrowDrawingShows()
    {
        var css = Stylesheet.AppCss();
        const string query = "@container (max-width: 307.98px)";

        css.Computed(".workflow-diagram .wd-tb-1")["display"].Should().Be("none");
        css.ComputedIn(query, ".workflow-diagram.wd-tb-narrow .wd-tb")["display"].Should().Be("none");
        css.ComputedIn(query, ".workflow-diagram.wd-tb-narrow .wd-tb-1")["display"].Should().Be("block");
    }

    /// <summary>
    /// The render sweep (T420): a stacked workflow row's key breaks anywhere, so a long one never widens the table past
    /// its container; unstacked it keeps S4's break-word, so the row-header column is not starved at 1280.
    /// </summary>
    [Fact]
    public void AStackedWorkflowRowsKey_BreaksAnywhere_UnstackedBreakWord()
    {
        var css = Stylesheet.AppCss();

        css.Computed(".workflow-readout th[scope=\"row\"] .person-cell span")["overflow-wrap"].Should().Be("break-word");
        css.ComputedIn("@media (max-width: 1150px)", ".workflow-readout .clinic-table--stack-wide th[scope=\"row\"] .person-cell span")["overflow-wrap"]
            .Should().Be("anywhere");
    }

    /// <summary>Lane C's review: in forced colours the diagram draws in system colours, the final box in Highlight.</summary>
    [Fact]
    public void TheDiagram_InForcedColours_DrawsInSystemColours_LaneC()
    {
        var css = Stylesheet.AppCss();

        css.ComputedIn(ForcedColours, ".workflow-diagram .wd-move")["fill"].Should().Be("CanvasText");
        css.ComputedIn(ForcedColours, ".workflow-diagram .wd-move")["stroke"].Should().Be("Canvas");
        css.ComputedIn(ForcedColours, ".workflow-diagram .wd-edge")["stroke"].Should().Be("CanvasText");
        css.ComputedIn(ForcedColours, ".workflow-diagram .wd-box")["stroke"].Should().Be("CanvasText");
        css.ComputedIn(ForcedColours, ".workflow-diagram .wd-head")["fill"].Should().Be("CanvasText");
        css.ComputedIn(ForcedColours, ".workflow-diagram .wd-box--final")["stroke"].Should().Be("Highlight");
    }
}
