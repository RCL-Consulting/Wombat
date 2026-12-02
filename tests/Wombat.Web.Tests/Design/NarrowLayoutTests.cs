using System.Text;
using System.Text.RegularExpressions;
using FluentAssertions;

namespace Wombat.Web.Tests.Design;

/// <summary>
/// T226: the layout at narrow widths. The shell has a side gutter at phone width, an auto-fit grid never asks for more
/// than its container, a grid of inputs stacks its buttons where it is narrow, and every table is a styled
/// <c>clinic-table</c>.
/// </summary>
/// <remarks>
/// bUnit lays nothing out, so these pin the rules that produce the layout. The widths the rules give were measured in
/// Chrome against a static copy of each page (DESIGN.md § Layout grid and § Table system; the numbers are in app.css
/// beside the rules), and are checked in a browser.
/// </remarks>
public sealed partial class NarrowLayoutTests
{
    [Fact]
    public void TheShell_HasASideGutter_AtPhoneWidth()
    {
        // Under 641px the only horizontal padding the page had was none: the page header and the cards on
        // /msf/campaigns/{id} ran from x=0 to x=390 at 390px. ClinicAssist's comes from Bootstrap's px-4, which Wombat does
        // not load (T042 removed the class, and with it the only gutter below the desktop rule).
        var rules = Parse(File.ReadAllText(WebFile("Components", "Layout", "MainLayout.razor.css")));

        var gutter = rules.Should().ContainSingle(rule => rule.AtRule == string.Empty && Selectors(rule).Contains("article"),
            "the article's gutter is set outside any media query, so it holds at every width").Which;
        Selectors(gutter).Should().Contain(".account-row", "the signed-in name and Sign out keep the same gutter as the page");
        gutter.Declarations.Should().Contain(["padding-left: var(--space-md)", "padding-right: var(--space-md)"]);

        // The desktop rule still widens it, so it must come later: the two are equally specific.
        var desktop = rules.Should().ContainSingle(rule => rule.AtRule == "@media (min-width: 641px)" && Selectors(rule).Contains("article")).Which;
        desktop.Declarations.Should().Contain(declaration => declaration.StartsWith("padding-left:", StringComparison.Ordinal));
        desktop.Index.Should().BeGreaterThan(gutter.Index);
    }

    // ---- the flow 01 boards at 390px (T335; the review of the t335 branch) ----

    [Fact]
    public void AtPhoneWidth_APagesHeading_Is1375Rem()
    {
        // Every 390px board sets the page's h1 at 1.375rem; 1.5rem from 641px.
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(rules, string.Empty, "h1").Declarations.Should().Contain("font-size: 1.5rem");
        var phone = Rule(rules, "@media (max-width: 640.98px)", "h1");
        phone.Declarations.Should().Contain("font-size: 1.375rem");
        phone.Index.Should().BeGreaterThan(Rule(rules, string.Empty, "h1").Index, "equally specific, so the phone's comes later");
    }

    [Fact]
    public void ThePage_BeginsUnderTheBar_16PxAtPhoneWidth_24PxFrom641_WithTheTrail16PxAboveTheHeader()
    {
        // Every board's content column is padded from the bar (16px at 390, 24px at 1280). The heading's browser top margin
        // had been the only space above a page; with it gone (.header-container h1), the article pads itself, the trail
        // stands at its top and 16px above the header, and the signed-out card keeps its 80px under the bar.
        var layout = Parse(File.ReadAllText(WebFile("Components", "Layout", "MainLayout.razor.css")));
        var app = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(layout, string.Empty, "main > article").Declarations.Should().Contain("padding-top: var(--space-md)");
        Rule(layout, "@media (min-width: 641px)", "main > article").Declarations.Should().Contain("padding-top: var(--space-lg)");
        Rule(app, string.Empty, ".breadcrumbs").Declarations.Should().Contain("margin: 0 0 var(--space-md)");
        Rule(app, string.Empty, ".system-card-page").Declarations.Should().Contain("padding-top: calc(var(--space-2xl) + var(--space-sm))",
            "56px and the article's 24px: 80px under the bar (R2-*-Out)");
        Rule(app, "@media (max-width: 640.98px)", ".system-card-page").Declarations.Should().Contain("padding-top: 0",
            "the article's 16px alone");
    }

    [Fact]
    public void AtPhoneWidth_HomesHeaderAction_IsItsOwnRow_BelowTheHeadersRule()
    {
        // R2-Phone-Folded draws the rule under "Home" and its subtitle, and Log an activity below it, the page's width. Until
        // the review the rule ran under the header, and the action sat above it.
        const string phone = "@media (max-width: 640.98px)";
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(rules, phone, ".header-container:has(> .actions-cell > .home-action)").Declarations
            .Should().Contain(["border-bottom: 0", "padding-bottom: 0"], "the header itself draws no rule under the action");
        Rule(rules, phone, ".header-container:has(> .actions-cell > .home-action) > :first-child").Declarations
            .Should().Contain(["border-bottom: 2px solid var(--secondary-color)", "padding-bottom: 0.75rem", "width: 100%"],
                "the heading block draws the rule, and its whole row pushes the action onto the next");
        Rule(rules, phone, ".header-container > .actions-cell:has(> .home-action)").Declarations.Should().Contain("width: 100%");
        Rule(rules, phone, ".home-action").Declarations.Should().Contain("min-height: 2.75rem", "a 44px target");
    }

    [Fact]
    public void AtPhoneWidth_TheActivityFormsControlsAre44Px_OneCardDeep_AndItsActionBarStacks()
    {
        // T342, flow 03 (Spec § 3): below 641px every control of the form is 44px, a section card pads 16px, and the bar
        // stacks with the move on top. Scoped to the form and its bar (the round-2 review, T7), not every page's controls.
        const string phone = "@media (max-width: 640.98px)";
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(rules, phone, ".activity-form .form-control").Declarations.Should().Contain("min-height: 2.75rem", "a 44px target");
        Rule(rules, phone, ".activity-form .form-select").Declarations.Should().Contain("min-height: 2.75rem");
        Rule(rules, phone, ".form-actions--moves .btn").Declarations.Should().Contain("min-height: 2.75rem");
        Rule(rules, phone, ".form-actions--moves").Declarations.Should().Contain(["flex-direction: column", "align-items: stretch"]);
        Rule(rules, phone, ".activity-form .detail-card").Declarations.Should().Contain("padding: var(--space-md)");
        Rule(rules, string.Empty, ".instrument-link").Declarations.Should().Contain("min-height: 2.75rem",
            "a type's link is a 44px target at every width");
    }

    [Fact]
    public void AtPhoneWidth_AMultiChoiceRowIs44Px_ItsLabelFillingTheRow()
    {
        // T342, the build review's A8: flow 02's Remember-me rows, scoped to the activity form's checkbox grid.
        const string phone = "@media (max-width: 640.98px)";
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(rules, phone, ".activity-form .check-grid .form-check").Declarations.Should().Contain("min-height: 2.75rem");
        Rule(rules, phone, ".activity-form .check-grid .form-check label").Declarations.Should().Contain(
            ["min-height: 2.75rem", "display: inline-flex", "flex: 1"]);
    }

    [Fact]
    public void ThePhoneHistory_DrawsItsOwnDisclosureMarker_TurningDownWhenOpen()
    {
        // T342, the build review's A7: the flex summary drops the native triangle, so its chevron turns while open.
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(rules, string.Empty, ".history-details[open] .history-details-marker").Declarations.Should().Contain("transform: rotate(90deg)");
        Rule(rules, string.Empty, ".history-details-marker").Declarations.Should().Contain("transition: transform var(--motion-fast) ease");
    }

    [Fact]
    public void AtPhoneWidth_TheReferenceIsOneColumn_AndTheErrorPanelPads16Px()
    {
        // R2-Error-Narrow: each label over its value, in a block padded 12px, in a panel padded 16px. Two columns left the
        // 32-character id a narrow track beside "Reference".
        const string phone = "@media (max-width: 640.98px)";
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(rules, string.Empty, ".reference-block").Declarations.Should().Contain("grid-template-columns: auto minmax(0, 1fr)",
            "guard: from 641px, label beside value");
        Rule(rules, phone, ".reference-block").Declarations
            .Should().Contain(["grid-template-columns: minmax(0, 1fr)", "padding: 0.75rem"]);
        Rule(rules, phone, ".reference-block dd + dt").Declarations.Should().Contain("margin-top: 0.375rem",
            "the two pairs apart, each label close over its value");
        Rule(rules, phone, ".system-panel").Declarations.Should().Contain("padding: var(--space-md)");
        Rule(rules, string.Empty, ".system-panel").Declarations.Should().Contain("padding: var(--space-lg)", "guard: 24px from 641px");
    }

    [Fact]
    public void EveryAutoFitGrid_AsksForNoMoreThanItsContainer()
    {
        // minmax(350px, 1fr) is 350px wide in a card with less room than that: the scale editor's Name input stuck out of
        // its card at 390px, and out of the one-third column of .details-grid at every width that has two columns.
        var grids = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")))
            .SelectMany(rule => rule.Declarations
                .Where(declaration => declaration.StartsWith("grid-template-columns:", StringComparison.Ordinal)
                    && declaration.Contains("repeat(auto-", StringComparison.Ordinal))
                .Select(declaration => (rule.Selector, Declaration: declaration)))
            .ToList();

        // Not .dashboard-grid since T335: its tracks are counted, not auto-fit (TheDashboardGrid_HasThreeTracksAt1280…).
        grids.Select(grid => grid.Selector).Should().Contain([".form-grid", ".form-grid--wide", ".search-grid", ".check-grid"],
            "guard: the scan finds the auto-fit grids, or it proves nothing");
        grids.Where(grid => !CappedTrack().IsMatch(grid.Declaration))
            .Select(grid => $"{grid.Selector} {{ {grid.Declaration} }}")
            .Should().BeEmpty("an auto-fit column asks for min(its width, 100%), so a narrow container is not overflowed");
    }

    [Fact]
    public void TheDashboardGrid_HasThreeTracksAt1280_TwoTo901_AndOneBelow()
    {
        // T335, flow 01 (the round-2 review, S22(b)). Auto-fit on 320px tracks needed 1,008px for three, and at 1280px the
        // content column is 974px (1280 less the 250px sidebar and the article's 32px and 24px sides), so Home had two
        // tracks there, and a card spanning three added a column the grid had no room for. The tracks are now counted: three
        // from 1100px, two to 901px, one at 900px and below, where a spanning card takes the one column.
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(rules, string.Empty, ".dashboard-grid").Declarations.Should().Contain("grid-template-columns: repeat(3, minmax(0, 1fr))");
        Rule(rules, "@media (max-width: 1099.98px)", ".dashboard-grid").Declarations
            .Should().Contain("grid-template-columns: repeat(2, minmax(0, 1fr))");
        Rule(rules, "@media (max-width: 900px)", ".dashboard-grid").Declarations.Should().Contain("grid-template-columns: minmax(0, 1fr)");
        Rule(rules, "@media (max-width: 900px)", ".dashboard-span-2, .dashboard-span-3").Declarations.Should().Contain("grid-column: auto");

        // A card spanning three takes the whole row at every width, so it never adds a track; a card's content cannot widen
        // its track.
        Rule(rules, string.Empty, ".dashboard-span-3").Declarations.Should().Contain("grid-column: 1 / -1");
        Rule(rules, string.Empty, ".dashboard-grid > *").Declarations.Should().Contain("min-width: 0");
    }

    [Fact]
    public void AGridOfInputs_AnswersToItsOwnWidth_AndStacksItsButtons_WhereItIsNarrow()
    {
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        // The container is the grid's own table container: at 1000px the scale editor's card shares its row, at 900px it
        // has the row to itself, so the viewport's width does not say how much room the grid has.
        Rule(rules, string.Empty, ".table-container:has(> .clinic-table--inputs)").Declarations
            .Should().Contain("container: inputs-grid / inline-size");

        // 44rem: the narrowest table in which, with its buttons on one line, each input still has the buttons' own 12rem
        // (measured: Label 201px in a 705px table). At 36rem one line left Label 131px at 1280px, and a 15px scrollbar
        // was enough to stack the buttons there again (T226 review).
        const string narrow = "@container inputs-grid (width < 44rem)";
        var stacked = Rule(rules, narrow, ".clinic-table--inputs .col-actions");
        stacked.Declarations.Should().Contain("width: 1%",
            "the buttons' column is as narrow as its widest button, rather than claim 12rem before the inputs grow");
        var padded = Rule(rules, narrow, ".clinic-table--inputs th, .clinic-table--inputs td");
        padded.Declarations.Should().Contain(["padding-left: var(--space-xs)", "padding-right: var(--space-xs)"],
            "the inputs' own padding spaces them; the cells' 8px sides were what left the table 11px wider than its card at 641px");

        // Everywhere else the buttons keep one line, and the narrow rules override equally specific ones, so come later.
        Rule(rules, string.Empty, ".clinic-table .col-actions").Declarations.Should().Contain("width: 12rem");
        stacked.Index.Should().BeGreaterThan(Rule(rules, string.Empty, ".clinic-table .col-actions").Index);
        padded.Index.Should().BeGreaterThan(Rule(rules, string.Empty, ".clinic-table--compact th, .clinic-table--compact td").Index);
    }

    [Fact]
    public void SystemHealthsLines_AnswerToTheirListsWidth_AndNoStatusDotIsLeft()
    {
        // T400 (flow 18, R1, S2): the health list is a container, so its lines take the narrow layout (the name and badge on
        // one row over the sentences) from its own width, under 30rem, which from 1100 to 1112px it is (three tracks, the
        // card spanning two), not from the viewport's. S5: the status dots are gone with Home's three.
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(rules, string.Empty, ".health-list").Declarations.Should().Contain("container: health / inline-size");
        var wide = Rule(rules, string.Empty, ".health-line");
        wide.Declarations.Should().Contain("grid-template-columns: 10rem minmax(0, 1fr)");
        var narrow = Rule(rules, "@container health (width < 30rem)", ".health-line");
        narrow.Declarations.Should().Contain("grid-template-columns: minmax(0, 1fr)");
        narrow.Index.Should().BeGreaterThan(wide.Index, "the two selectors are equally specific, so the narrow rule comes later");
        Rule(rules, "@container health (width < 30rem)", ".health-line-name").Declarations.Should().Contain("flex-direction: row");
        Rule(rules, string.Empty, ".health-line-text").Declarations.Should().Contain(["min-width: 0", "overflow-wrap: anywhere"]);

        rules.SelectMany(Selectors).Should().NotContain(selector => selector.Contains(".status-dot", StringComparison.Ordinal));
    }

    [Fact]
    public void TheBuilder_AnswersToItsOwnCardsWidth_NotTheViewports()
    {
        // T266. The builder's two columns need 320px + 400px + the gap, 46.5rem, of the room its card gives them. They
        // collapsed at a viewport of 900px, but the sidebar, the gutter and the card's padding take 372px of the viewport,
        // so from 901px to 1115px the columns were wider than the card, and the page scrolled sideways (158px at 901px,
        // 59px at 1000px; measured in Chrome on a static copy, app.css has the numbers).
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(rules, string.Empty, ".form-container:has(> .builder-two-col)").Declarations
            .Should().Contain("container: builder / inline-size");
        var two = Rule(rules, string.Empty, ".builder-two-col");
        two.Declarations.Should().Contain("grid-template-columns: minmax(320px, 1fr) minmax(400px, 1.4fr)");

        // The threshold is the two columns' own minimum: 320 + 400 + the 24px gap = 744px = 46.5rem.
        var one = Rule(rules, "@container builder (width < 46.5rem)", ".builder-two-col");
        one.Declarations.Should().Contain("grid-template-columns: minmax(0, 1fr)");
        one.Index.Should().BeGreaterThan(two.Index, "the two selectors are equally specific, so the narrow rule comes later");
        Rule(rules, string.Empty, ".builder-two-col > *").Declarations.Should().Contain("min-width: 0",
            "a column's content keeps to its track rather than widen it");

        rules.Where(rule => rule.AtRule.StartsWith("@media", StringComparison.Ordinal) && Selectors(rule).Contains(".builder-two-col"))
            .Should().BeEmpty("the viewport does not say how wide the builder's card is");
    }

    [Fact]
    public void TheActivityTypesList_StacksFrom1150Px_InEveryOneOfCurriculasSevenRules()
    {
        // T398 (flow 17, round 3 C3; the replay's states pass 1): the list is in all seven selector lists of the 1150px stack,
        // Curricula's beside it. Its Published, Draft and Status hold one word each (.col-fit--wide, no wrap), so as a table
        // it needs 779px, 62px past its container at 1025px; it was in the 1024px stack until then.
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));
        const string stack = "@media (max-width: 1150px)";
        string[] parts =
        [
            "thead",
            "tbody tr",
            "tbody tr:last-child",
            "td",
            "tbody th",
            "th[scope=\"row\"]",
            "td[data-label]::before",
            ".btn"
        ];

        var stackRules = rules.Where(rule => rule.AtRule == stack
            && Selectors(rule).Any(selector => selector.StartsWith(".curricula-page .clinic-table--stack-wide", StringComparison.Ordinal)))
            .ToList();
        stackRules.Should().HaveCount(7, "guard: the 1150px stack is seven rules");

        foreach (var part in parts)
        {
            var curricula = $".curricula-page .clinic-table--stack-wide {part}";
            var rule = stackRules.Should().ContainSingle(candidate => Selectors(candidate).Contains(curricula), curricula).Which;
            Selectors(rule).Should().Contain($".activity-types-page .clinic-table--stack-wide {part}",
                $"the activity types list stacks as Curricula does: {part}");
        }

        rules.Where(rule => rule.AtRule != stack)
            .SelectMany(Selectors)
            .Should().NotContain(selector => selector.StartsWith(".activity-types-page .clinic-table--stack-wide", StringComparison.Ordinal),
                "the list stacks from 1150px, in the one shared block, and nowhere else");
    }

    [Fact]
    public void TheBuildersTabBar_IsOneRow_ByThePagesColumn_NotTheViewport()
    {
        // T398 (flow 17, C1, R1; the sweep's two fixes; the fix pass, pages review S3). The page is the size container the
        // bar asks: from 641px the sidebar takes 306px, so a viewport query left the writer's five tabs 335px for the 416px
        // their labels need, and the page scrolled sideways by 57px. Under a 34rem column the tabs take equal tracks; under
        // 46rem a count's word is visually hidden (clipped, never display:none, so "Form 2 problems" stays the tab's
        // name). A later edit that drops either sends the bar sideways again, silently.
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(rules, string.Empty, ".activity-type-page").Declarations.Should().Contain("container: builder-page / inline-size");
        var bar = Rule(rules, string.Empty, ".tab-bar");
        bar.Declarations.Should().Contain(["display: grid", "grid-auto-flow: column"], "one row at every width");
        Rule(rules, string.Empty, ".tab-bar-tab").Declarations.Should().Contain(["min-height: 2.75rem", "white-space: nowrap"]);

        var equal = Rule(rules, "@container builder-page (width < 34rem)", ".tab-bar");
        equal.Declarations.Should().Contain("grid-auto-columns: minmax(0, 1fr)");
        equal.Index.Should().BeGreaterThan(bar.Index, "the two selectors are equally specific, so the narrow rule comes later");

        var word = Rule(rules, "@container builder-page (width < 46rem)", ".tab-bar-tab .badge > span");
        word.Declarations.Should().Contain(["clip: rect(0, 0, 0, 0)", "position: absolute"]);
        word.Declarations.Should().NotContain(declaration => declaration.StartsWith("display", StringComparison.Ordinal),
            "the count's word stays in the tab's name");

        rules.Where(rule => rule.AtRule.StartsWith("@media", StringComparison.Ordinal)
                && Selectors(rule).Any(selector => selector.StartsWith(".tab-bar", StringComparison.Ordinal)
                    && !rule.AtRule.Contains("forced-colors", StringComparison.Ordinal)))
            .Should().BeEmpty("the viewport does not say how wide the builder's column is");
    }

    [Fact]
    public void TheOutline_ResetsItsHeadsAndEditorsMargins_SoTheirGapAloneSpacesThem()
    {
        // T398 (flow 17, S2; round 3 check, item 3; the fix pass, pages review S3).
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(rules, string.Empty, ".outline-section-head > *").Declarations.Should().Contain("margin: 0");
        Rule(rules, string.Empty, ".field-editor-inplace > *").Declarations.Should().Contain("margin: 0");
        Rule(rules, string.Empty, ".outline-section-head").Declarations.Should().Contain(["display: flex", "flex-direction: column"]);
        Rule(rules, string.Empty, ".field-editor-inplace").Declarations.Should().Contain(["display: flex", "flex-direction: column"]);
        rules.Should().Contain(rule => rule.AtRule.Length == 0 && rule.Selector == ".outline-section > .btn",
            "Add field's inset ships with S2");
    }

    [Fact]
    public void TheWorkflowTables_StackFrom1150Px_NotInTheCataloguesStack()
    {
        // T398's sweep put the moves in the catalogue's 1024px stack; flow 21 (T420, S3) moves the builder's workflow tables
        // to 1150px, where the writer's eight-column Moves first fit (Flow 21's shared part, StylesheetRuleTests.Flow21).
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        rules.Where(rule => rule.AtRule == "@media (max-width: 1024px)")
            .SelectMany(Selectors)
            .Should().NotContain(selector => selector.StartsWith(".workflow-readout", StringComparison.Ordinal));
        var stack = rules.Where(rule => rule.AtRule == "@media (max-width: 1150px)").SelectMany(Selectors).ToList();
        string[] parts =
        [
            "thead",
            "tbody tr",
            "tbody tr:last-child",
            "td",
            "tbody th",
            "th[scope=\"row\"]",
            "td[data-label]::before",
            ".btn"
        ];
        foreach (var part in parts)
        {
            stack.Should().Contain($".workflow-readout .clinic-table--stack-wide {part}", $"every stack part at 1150px: {part}");
        }
    }

    [Theory]
    [InlineData("@media (max-width: 1150px)", ".curricula-page", ".institutions-page")]
    [InlineData("@media (max-width: 1150px)", ".curricula-page", ".jobs-page")]
    [InlineData("@media (max-width: 1150px)", ".curricula-page", ".audit-page")]
    [InlineData("@media (max-width: 1024px)", ".epas-page", ".job-runs-page")]
    public void FlowEighteensLists_StackInEveryOneOfTheirStacksSevenRules(string stack, string anchor, string list)
    {
        // T400 (flow 18, C1, S8): Institutions, Scheduled jobs and the audit log join the 1150px stack, Run history the
        // 1024px one, as a readability choice (R3-0-spec-3 § 10): each class in all seven selector lists of its block, and
        // in no other stack, so a later edit that drops one part leaves a half-stacked table.
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));
        string[] parts =
        [
            "thead",
            "tbody tr",
            "tbody tr:last-child",
            "td",
            "tbody th",
            "th[scope=\"row\"]",
            "td[data-label]::before",
            ".btn"
        ];

        var stackRules = rules.Where(rule => rule.AtRule == stack
            && Selectors(rule).Any(selector => selector.StartsWith($"{anchor} .clinic-table--stack-wide", StringComparison.Ordinal)))
            .ToList();
        stackRules.Should().HaveCount(7, $"guard: the {stack} stack is seven rules");

        foreach (var part in parts)
        {
            var rule = stackRules.Should().ContainSingle(candidate => Selectors(candidate).Contains($"{anchor} .clinic-table--stack-wide {part}")).Which;
            Selectors(rule).Should().Contain($"{list} .clinic-table--stack-wide {part}", $"{list} stacks as {anchor} does: {part}");
        }

        rules.Where(rule => rule.AtRule != stack)
            .SelectMany(Selectors)
            .Should().NotContain(selector => selector.StartsWith($"{list} .clinic-table--stack-wide", StringComparison.Ordinal),
                "the list stacks in its one shared block and nowhere else");
    }

    [Fact]
    public void TheMinimaByTrainingYear_GiveTheirPickerWhatTheRowLeaves()
    {
        // T266. With a 10rem floor on the picker's column the rows ran past the Add form's content edge at 641px and
        // 360px, and out of its card at 320px. The picker still asks for up to 18rem, and gets it from 1000px.
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(rules, string.Empty, ".stage-minima").Declarations
            .Should().Contain("grid-template-columns: fit-content(12rem) minmax(0, 18rem) max-content");
    }

    [Fact]
    public void NoDetailsGrid_StretchesALoneCard_AndNoPageAsksForIt()
    {
        // T266. The grid's first column is its narrow third, so a lone card sat in it with the rest of the row empty: on
        // /msf/campaigns/{id} at 1000px, a 223px card with 447px of nothing beside it, and its table scrolled inside it.
        // Only where the page opts in (T266 review): unscoped, it also stretched a lone STAR and a lone trajectory chart,
        // and made My MSF reports' list jump to a third of the row when a report was selected.
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        var grid = Rule(rules, string.Empty, ".details-grid");
        grid.Declarations.Should().Contain("grid-template-columns: 1fr 2fr");
        rules.Where(rule => Selectors(rule).Any(selector => selector.StartsWith(".details-grid >", StringComparison.Ordinal)
                && selector.Contains(":only-child", StringComparison.Ordinal)))
            .Should().BeEmpty("a lone card on every details grid is not what every page wants");
        // T369 (flow 10): the campaign page, which asked for it, is a page column of cards now (.msf-page), not a grid,
        // and no page asks: the opt-in .details-grid--lone-spans went with it (build review D8).
        File.ReadAllText(WebFile("Components", "Pages", "MultiSourceFeedback", "CampaignEdit.razor"))
            .Should().NotContain("details-grid").And.Contain("""<div class="msf-page">""");
        rules.SelectMany(Selectors).Should().NotContain(selector => selector.Contains("details-grid--lone-spans", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(".details-list dd")]
    [InlineData(".detail-list dd")]
    public void ACardsValue_BreaksInsideItsCard(string selector)
    {
        // T323: at 1280px the data-rights request and the user page ran an email and a GUID past their card's edge, since
        // the 1fr value track was as wide as its longest unbreakable word. Every page that uses either list is covered.
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        Rule(rules, string.Empty, selector).Declarations.Should().Contain(["min-width: 0", "overflow-wrap: anywhere"]);
    }

    [Fact]
    public void EveryTable_IsAClinicTable_WhoseClassesAppCssDefines()
    {
        // The entrustment decisions list was class="data-table", which app.css does not define: it rendered unstyled, and
        // 133px wider than the screen at 390px.
        var css = File.ReadAllText(WebFile("wwwroot", "app.css"));
        var web = WebFile();
        var tables = Directory.EnumerateFiles(web, "*.razor", SearchOption.AllDirectories)
            .SelectMany(path => TableTag().Matches(File.ReadAllText(path))
                .Select(tag => (File: Path.GetRelativePath(web, path), Classes: ClassesOf(tag.Value))))
            .ToList();

        tables.Should().HaveCountGreaterThanOrEqualTo(15, "guard: the scan finds the pages' tables (16), or it proves nothing");

        // A data table that only a screen reader reads (the trajectory chart's) is not a list, and is not styled as one.
        tables.Where(table => !table.Classes.Contains("clinic-table") && !table.Classes.Contains("visually-hidden"))
            .Select(table => $"{table.File}: class=\"{string.Join(' ', table.Classes)}\"")
            .Should().BeEmpty("a table is a .clinic-table (DESIGN.md § Table system)");
        tables.SelectMany(table => table.Classes
                .Where(name => !Regex.IsMatch(css, $@"\.{Regex.Escape(name)}(?![\w-])"))
                .Select(name => $"{table.File}: .{name}"))
            .Should().BeEmpty("a class app.css does not define styles nothing");
    }

    [Fact]
    public void ANestedGroupsHiddenLegend_StaysOnePixel_SoNoPageScrollsSideways()
    {
        // T420's render sweep: the T188 rule gives a nested group's legend width 100%, and it outranks .visually-hidden.
        // An absolute legend's 100% is the page's width, so the builder's Shown part ("Show this field", hidden) ran
        // 1,265px from its left edge and the page scrolled sideways at every width. The override restores the 1px box.
        var rules = Parse(File.ReadAllText(WebFile("wwwroot", "app.css")));

        var nested = Rule(rules, string.Empty, "fieldset.form-group fieldset.form-group > legend");
        nested.Declarations.Should().Contain("width: 100%");
        var hidden = Rule(rules, string.Empty, "fieldset.form-group fieldset.form-group > legend.visually-hidden");
        hidden.Declarations.Should().Contain(["width: 1px", "margin: -1px", "float: none"]);
        hidden.Index.Should().BeGreaterThan(nested.Index);
    }

    // ---- helpers ----

    /// <summary>One rule of a stylesheet: the at-rule it sits in ("" at the top level), its selector and declarations.</summary>
    private sealed record CssRule(string AtRule, string Selector, IReadOnlyList<string> Declarations, int Index);

    /// <summary>Every rule, in order, comments removed, whitespace collapsed; a rule inside an at-rule names it.</summary>
    private static IReadOnlyList<CssRule> Parse(string css)
    {
        css = Comment().Replace(css, string.Empty);
        var rules = new List<CssRule>();
        var open = new Stack<(bool IsAtRule, string Prelude)>();
        var buffer = new StringBuilder();

        foreach (var character in css)
        {
            if (character == '{')
            {
                var prelude = Collapse(buffer.ToString());
                open.Push((prelude.StartsWith('@'), prelude));
                buffer.Clear();
            }
            else if (character == '}')
            {
                var (isAtRule, prelude) = open.Pop();
                if (!isAtRule)
                {
                    var atRule = open.Where(block => block.IsAtRule).Select(block => block.Prelude).FirstOrDefault() ?? string.Empty;
                    var declarations = buffer.ToString()
                        .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(Collapse)
                        .ToList();
                    rules.Add(new CssRule(atRule, prelude, declarations, rules.Count));
                }

                buffer.Clear();
            }
            else
            {
                buffer.Append(character);
            }
        }

        open.Should().BeEmpty("the stylesheet's braces balance");
        return rules;
    }

    private static CssRule Rule(IReadOnlyList<CssRule> rules, string atRule, string selector)
        => rules.Should().ContainSingle(rule => rule.AtRule == atRule && rule.Selector == selector,
            $"app.css defines {selector} once{(atRule.Length == 0 ? string.Empty : $" in {atRule}")}").Which;

    private static IReadOnlyList<string> Selectors(CssRule rule)
        => rule.Selector.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static IReadOnlyList<string> ClassesOf(string tag)
    {
        var match = ClassAttribute().Match(tag);
        return match.Success
            ? match.Groups["value"].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(name => !name.Contains('@')).ToList()
            : [];
    }

    private static string Collapse(string text) => Whitespace().Replace(text, " ").Trim();

    private static string WebFile(params string[] parts)
        => Path.Combine([SolutionRoot(), "src", "Wombat.Web", .. parts]);

    private static string SolutionRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && directory.GetFiles("Wombat.sln").Length == 0)
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Could not find Wombat.sln.");
    }

    /// <summary>An auto-fit or auto-fill track that asks for the lesser of its width and the whole container.</summary>
    [GeneratedRegex(@"^grid-template-columns: repeat\(auto-(fit|fill), minmax\(min\([0-9.]+(px|rem), 100%\), 1fr\)\)$")]
    private static partial Regex CappedTrack();

    /// <summary>An opening <c>&lt;table&gt;</c> tag, attributes and all.</summary>
    [GeneratedRegex(@"<table\b[^>]*>")]
    private static partial Regex TableTag();

    [GeneratedRegex(@"\sclass\s*=\s*""(?<value>[^""]*)""")]
    private static partial Regex ClassAttribute();

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex Comment();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
