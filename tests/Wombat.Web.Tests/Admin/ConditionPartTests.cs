using AngleSharp.Dom;
using Bunit;
using FluentAssertions;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;
using Wombat.Web.Tests.Accessibility;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// Flow 21, lane A (T420; Q3, Q4, Q12, T1–T5 with A5; R3-A01–A18, R2-A06): the Shown part on a field's and a section's
/// editor. Each board state built, its words, its ids and where the focus goes.
/// </summary>
public sealed class ConditionPartTests : TestContext
{
    /// <summary>Supervising consultant's owner, the sixth field of the one section: <c>row-0-5</c>.</summary>
    private const string Owner = "row-0-5";

    /// <summary>KGK's form with 1.27's four Audience options (Q14).</summary>
    internal static readonly string Kgk = BuilderKit.KgkSchema.Replace(
        "\"options\": [\"Interns\", \"Registrars\"]",
        "\"options\": [\"Interns\", \"Medical students\", \"Nursing staff\", \"Registrars\"]");

    public ConditionPartTests() => BuilderKit.SignIn(this, WombatRoles.InstitutionalAdmin);

    private IRenderedComponent<ActivityTypeEdit> Open(string schema, string field = "Supervising consultant", ActivityTypeEditorDto? editor = null)
    {
        var cut = BuilderKit.Render(this, new BuilderSender(editor ?? BuilderKit.Kgk(draftSchema: schema)));
        BuilderKit.Named(cut, $"Edit field {field}").Click();
        return cut;
    }

    private static string WithCondition(string schema, string fieldLabel, string condition)
        => schema.Replace($"\"label\": \"{fieldLabel}\"", $"\"label\": \"{fieldLabel}\", \"show_if\": {condition}");

    /// <summary>The preview's "Hidden now by its condition: …" lines (T3).</summary>
    internal static IReadOnlyList<string> HiddenLines(IRenderedFragment cut)
        => cut.FindAll(".builder-two-col > div:last-child p.muted.text-sm")
            .Select(line => line.TextContent.Trim())
            .Where(text => text.StartsWith("Hidden now", StringComparison.Ordinal))
            .ToList();

    private static IElement Shown(IRenderedFragment cut) => cut.Find($"#shown-{Owner}");

    [Fact]
    public void R3A01_TheEditorEndsWithShown_OnAlways_ThenTheSectionSentence()
    {
        var cut = Open(Kgk);

        var shown = Shown(cut);
        shown.QuerySelector("legend")!.TextContent.Should().Be("Shown");
        var inner = shown.QuerySelector("fieldset.choice-group legend")!;
        inner.TextContent.Should().Be("Show this field");
        inner.ClassList.Should().Contain("visually-hidden");
        cut.Find($"#shown-{Owner}-always").HasAttribute("checked").Should().BeTrue();
        cut.Find($"#shown-{Owner}-read").TextContent.Should().Be("Shown always.");
        shown.GetAttribute("aria-describedby").Should().Be($"shown-{Owner}-read");
        cut.FindAll("fieldset.condition-row").Should().BeEmpty();

        // T1: Shown last but the Section part, after Who fills in this field and Required.
        var editor = cut.Find(".field-editor-inplace");
        var legends = editor.QuerySelectorAll(":scope > fieldset > legend").Select(legend => legend.TextContent.Trim()).ToList();
        legends.Should().Equal("Shown", "Section");
        cut.Find($"#move-{Owner}").TextContent.Should().Contain(
            "This form has one section, so Supervising consultant cannot move. Add a section to move it.");
        IdReferences.Broken(cut).Should().BeEmpty();
    }

    [Fact]
    public void R3A02_OnlyWhen_DrawsOneRow_FieldFocused_AudienceBringsIsAndItsOptions()
    {
        var cut = Open(Kgk);

        cut.Find($"#shown-{Owner}-only").Change(true);

        var row = cut.Find("fieldset.condition-row");
        row.QuerySelector("legend")!.TextContent.Should().Be("Condition 1");
        BuilderKit.FocusedIds(this).Last().Should().Be($"cond-{Owner}-1-field");
        var field = cut.Find($"#cond-{Owner}-1-field");
        field.QuerySelectorAll("option").Select(option => option.TextContent).Should().Equal(
            "Choose a field", "Topic (topic)", "EPA (epa_id)", "Date delivered (delivered_on)", "Audience (audience)",
            "Learning objectives (objectives)");
        field.QuerySelector("optgroup")!.GetAttribute("label").Should().Be("Teaching session");
        cut.FindAll($"#cond-{Owner}-1-remove").Should().BeEmpty("one row offers no Remove: Always is how a condition goes");
        cut.Find($"#cond-{Owner}-1-test").QuerySelector("option[selected]")!.TextContent.Should().Be("is",
            "the render sweep: an empty row's Test shows the first it offers, never a blank select (R3-A14)");
        cut.Find($"#cond-{Owner}-1-test").GetAttribute("value").Should().Be("equals");

        field.Change("audience");
        cut.Find($"#cond-{Owner}-1-test").QuerySelectorAll("option").Select(option => option.TextContent)
            .Should().Equal("is", "is not", "is filled in", "is not filled in");
        cut.Find($"#cond-{Owner}-1-test").QuerySelector("option[selected]")!.TextContent.Should().Be("is");
        cut.Find($"#cond-{Owner}-1-value").QuerySelectorAll("option").Select(option => option.TextContent)
            .Should().Equal("Choose a value", "Interns", "Medical students", "Nursing staff", "Registrars");

        cut.Find($"#cond-{Owner}-1-value").Change("Registrars");

        cut.Find($"#shown-{Owner}-read").TextContent.Should().Be("Shown when Audience is Registrars.");
        HiddenLines(cut).Should().ContainSingle().Which.Should().Be("Hidden now by its condition: Supervising consultant.");
        cut.FindAll("#supervisor_user_id-in, [id^=supervisor_user_id]").Should().BeEmpty("the preview obeys the rule on its own values");
        IdReferences.Broken(cut).Should().BeEmpty();
        AccessibleNames.Unnamed(cut).Should().BeEmpty();
    }

    [Fact]
    public void R2A06_DoneReadsTheRuleOnTheClosedRow()
    {
        var cut = Open(WithCondition(Kgk, "Supervising consultant", """{ "field": "audience", "operator": "equals", "value": "Registrars" }"""));

        BuilderKit.Named(cut, "Done with field Supervising consultant").Click();

        cut.Find($"#{Owner}").QuerySelectorAll("p.field-row-meta").Select(meta => meta.TextContent.Trim())
            .Should().Contain("Shown when Audience is Registrars.");
        cut.Find("#row-0-0").QuerySelectorAll("p.field-row-meta").Should().ContainSingle("Always reads nothing on its row");
    }

    [Fact]
    public void SaveDraft_WritesTheConditionAsTheDomainReadsIt()
    {
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: Kgk));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();
        cut.Find($"#shown-{Owner}-only").Change(true);
        cut.Find($"#cond-{Owner}-1-field").Change("audience");
        cut.Find($"#cond-{Owner}-1-value").Change("Registrars");

        cut.Find("#builder-save").Click();

        var saved = FormSchemaParser.Parse(sender.Saves.Single().DraftSchemaJson);
        saved.Sections[0].Fields.Single(field => field.Key == "supervisor_user_id").ShowIf
            .Should().Be(new VisibilityCondition("audience", VisibilityOperator.EqualTo, "Registrars"));
    }

    [Fact]
    public void R3A04_ASecondRow_BringsTheJoin_NamesRemove_AndReadsAnyOf()
    {
        var cut = Open(WithCondition(Kgk, "Supervising consultant", """{ "field": "audience", "operator": "equals", "value": "Registrars" }"""));

        cut.Find($"#shown-{Owner}-add").Click();

        BuilderKit.FocusedIds(this).Last().Should().Be($"cond-{Owner}-2-field");
        cut.Find($"#shown-{Owner}-add").GetAttribute("aria-label").Should().Be("Add a condition to Supervising consultant");
        cut.Find($"#cond-{Owner}-2-field").Change("audience");
        cut.Find($"#cond-{Owner}-2-value").Change("Interns");
        cut.Find($"#cond-{Owner}-2-remove").GetAttribute("aria-label").Should().Be("Remove condition 2 of Supervising consultant");
        cut.Find($"#shown-{Owner}-join-all").HasAttribute("checked").Should().BeTrue("the join opens on all of");

        cut.Find($"#shown-{Owner}-join-any").Change(true);

        cut.Find($"#shown-{Owner}-read").TextContent.Should().Be("Shown when any of: Audience is Registrars; Audience is Interns.");
        cut.FindAll(".alert-warning").Should().BeEmpty();
    }

    [Fact]
    public void R3A05_TwoIsRowsOnOneChoiceUnderAllOf_Warn_AsStandingText()
    {
        var cut = Open(WithCondition(Kgk, "Supervising consultant",
            """{ "all_of": [ { "field": "audience", "operator": "equals", "value": "Registrars" }, { "field": "audience", "operator": "equals", "value": "Interns" } ] }"""));

        var warning = cut.Find($"#shown-{Owner} .alert.alert-warning");
        warning.TextContent.Should().Be("These can never all hold, so Supervising consultant would never show.");
        warning.HasAttribute("role").Should().BeFalse("A12: standing text, read where it stands");
        cut.Find($"#shown-{Owner}-read").TextContent.Should().Be("Shown when all of: Audience is Registrars; Audience is Interns.");
    }

    /// <summary>
    /// The render sweep (T420): DESIGN.md § Alerts, "Never hand-write <c>&lt;div class="alert …"&gt;</c>". The builder's
    /// warnings and notices go through the <c>Alert</c> component, whose rendered markup a bUnit test cannot tell from a
    /// hand-written one, so the sources are read.
    /// </summary>
    [Fact]
    public void TheBuilder_WritesNoAlertByHand()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Wombat.sln")))
        {
            directory = directory.Parent;
        }

        var builder = Path.Combine(directory!.FullName, "src", "Wombat.Web", "Components", "Pages", "Admin", "ActivityTypes");
        Directory.EnumerateFiles(builder, "*.razor")
            .Where(file => File.ReadAllText(file).Contains("class=\"alert", StringComparison.Ordinal))
            .Select(Path.GetFileName)
            .Should().BeEmpty("an alert is the Alert component, so its role follows its kind or is named");
    }

    [Theory]
    [InlineData("choice", "equals", "a", "not_equals", "a", true)]
    [InlineData("choice", "equals", "a", "equals", "a", false)]
    [InlineData("text", "equals", "x", "equals", "y", true)]
    [InlineData("number", "equals", "3", "equals", "3.0", false)]
    [InlineData("number", "equals", "3", "equals", "4", true)]
    [InlineData("multichoice", "equals", "a", "equals", "b", false)]
    [InlineData("multichoice", "equals", "a", "not_equals", "a", false)]
    public void M11_TheWarning_HoldsForEveryTypeButMultiChoice(string type, string op1, string v1, string op2, string v2, bool warns)
    {
        var condition = new BuilderConditionModel
        {
            OnlyWhen = true,
            Join = VisibilityJoin.AllOf,
            Rows = [new BuilderConditionRow { Field = "f", Test = op1, Value = v1 }, new BuilderConditionRow { Field = "f", Test = op2, Value = v2 }]
        };
        var fieldType = type switch { "choice" => FieldType.Choice, "number" => FieldType.Number, "multichoice" => FieldType.MultiChoice, _ => FieldType.Text };

        condition.CanNeverAllHold(_ => fieldType).Should().Be(warns);
        condition.Join = VisibilityJoin.AnyOf;
        condition.CanNeverAllHold(_ => fieldType).Should().BeFalse("any of can always hold");
    }

    [Fact]
    public void R3A05b_Always_KeepsTheRowsUntilSave_AndOnlyWhenBringsThemBack()
    {
        var cut = Open(WithCondition(Kgk, "Supervising consultant",
            """{ "all_of": [ { "field": "audience", "operator": "equals", "value": "Registrars" }, { "field": "topic", "operator": "is_set" } ] }"""));

        cut.Find($"#shown-{Owner}-always").Change(true);

        cut.FindAll("fieldset.condition-row").Should().BeEmpty();
        Shown(cut).TextContent.Should().Contain("Your 2 conditions are kept until you save the draft: choose Only when… to bring them back.");
        cut.Find($"#shown-{Owner}-read").TextContent.Should().Be("Shown always.");
        HiddenLines(cut).Should().BeEmpty("on Always the preview hides nothing");

        cut.Find($"#shown-{Owner}-only").Change(true);

        cut.FindAll("fieldset.condition-row").Should().HaveCount(2);
        BuilderKit.FocusedIds(this).Last().Should().Be($"cond-{Owner}-1-field");
        cut.Find($"#shown-{Owner}-read").TextContent.Should().Be("Shown when all of: Audience is Registrars; Topic is filled in.");
    }

    [Fact]
    public void AlwaysAtSave_WritesNoCondition()
    {
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: WithCondition(Kgk, "Supervising consultant",
            """{ "field": "audience", "operator": "equals", "value": "Registrars" }""")));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();
        cut.Find($"#shown-{Owner}-always").Change(true);

        cut.Find("#builder-save").Click();

        FormSchemaParser.Parse(sender.Saves.Single().DraftSchemaJson).Sections[0].Fields[5].ShowIf.Should().BeNull();
    }

    [Fact]
    public void Remove_FocusesTheNextRow_ElseThePrevious_ElseOnlyWhen()
    {
        var cut = Open(WithCondition(Kgk, "Supervising consultant",
            """{ "any_of": [ { "field": "audience", "operator": "equals", "value": "Registrars" }, { "field": "topic", "operator": "is_set" }, { "field": "epa_id", "operator": "is_set" } ] }"""));

        cut.Find($"#cond-{Owner}-1-remove").Click();
        BuilderKit.FocusedIds(this).Last().Should().Be($"cond-{Owner}-1-field", "the next row is now row 1");
        cut.Find($"#cond-{Owner}-1-field").QuerySelector("option[selected]")!.TextContent.Should().Be("Topic (topic)");

        cut.Find($"#cond-{Owner}-2-remove").Click();
        BuilderKit.FocusedIds(this).Last().Should().Be($"cond-{Owner}-1-field", "no next row: the previous");
        cut.FindAll("fieldset.condition-row").Should().ContainSingle();
        cut.FindAll($"#shown-{Owner}-join-all").Should().BeEmpty("one row has no join");
    }

    [Fact]
    public void R3A07_ASectionsPicker_LeavesOutItsOwnFields_ByOptgroup_AndBracketsASharedLabel()
    {
        const string schema = """
            { "version": 1, "sections": [
              { "key": "pdsa_1", "title": "PDSA cycle 1", "fields": [ { "key": "pdsa_1_act", "type": "longtext", "label": "Act" } ] },
              { "key": "pdsa_2", "title": "PDSA cycle 2",
                "show_if": { "field": "pdsa_1_act", "operator": "is_set" },
                "fields": [ { "key": "pdsa_2_act", "type": "longtext", "label": "Act" } ] } ] }
            """;
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(draftSchema: schema)));
        BuilderKit.Named(cut, "Edit section PDSA cycle 2").Click();

        var shown = cut.Find("#shown-sec-1");
        shown.QuerySelector("fieldset.choice-group legend")!.TextContent.Should().Be("Show this section");
        var field = cut.Find("#cond-sec-1-1-field");
        field.QuerySelectorAll("optgroup").Select(group => group.GetAttribute("label")).Should().Equal("PDSA cycle 1");
        field.QuerySelectorAll("option").Select(option => option.TextContent).Should().Equal("Act (pdsa_1_act)");
        cut.Find("#cond-sec-1-1-test").QuerySelector("option[selected]")!.TextContent.Should().Be("is filled in");
        cut.Find("#shown-sec-1 .condition-row").TextContent.Should().Contain("No value: this test needs none.");
        cut.FindAll("#cond-sec-1-1-value").Should().BeEmpty();
        cut.Find("#shown-sec-1-read").TextContent.Should().Be("Shown when Act (PDSA cycle 1) is filled in.");
        HiddenLines(cut).Should().ContainSingle().Which.Should().Be("Hidden now by its condition: PDSA cycle 2.");
        cut.FindAll("#move-sec-1").Should().BeEmpty("a section has no Section part");
    }

    [Theory]
    [InlineData("number", "is|is not|is more than|is less than|is filled in|is not filled in", "input")]
    [InlineData("scale", "is|is not|is more than|is less than|is filled in|is not filled in", "input")]
    [InlineData("likert", "is|is not|is more than|is less than|is filled in|is not filled in", "input")]
    [InlineData("text", "is|is not|is filled in|is not filled in", "input")]
    [InlineData("date", "is|is not|is filled in|is not filled in", "input")]
    [InlineData("multichoice", "includes|does not include|is filled in|is not filled in", "select")]
    [InlineData("checkbox", "is|is not|is filled in|is not filled in", "select")]
    [InlineData("user", "is filled in|is not filled in", null)]
    [InlineData("file", "is filled in|is not filled in", null)]
    [InlineData("signature", "is filled in|is not filled in", null)]
    [InlineData("procedure_ref", "is filled in|is not filled in", null)]
    [InlineData("datetime", "is filled in|is not filled in", null)]
    public void R3A08_EachTypesTests_FromShowIf_AndItsValueInput(string type, string tests, string? valueTag)
    {
        var extra = type switch
        {
            "multichoice" => """, "options": ["a", "b"]""",
            "scale" => """, "scale_key": "seed:cpsa:scale:v11.1" """,
            "likert" => """, "options": ["1", "2", "3"]""",
            _ => string.Empty
        };
        var schema = Kgk.Replace(
            "{ \"key\": \"topic\", \"type\": \"text\", \"label\": \"Topic\", \"required\": true },",
            $$"""{ "key": "topic", "type": "text", "label": "Topic", "required": true }, { "key": "probe", "type": "{{type}}", "label": "Probe"{{extra}} },""");
        var cut = Open(schema);
        const string owner = "row-0-6";
        cut.Find($"#shown-{owner}-only").Change(true);

        cut.Find($"#cond-{owner}-1-field").Change("probe");

        cut.Find($"#cond-{owner}-1-test").QuerySelectorAll("option").Select(option => option.TextContent)
            .Should().Equal(tests.Split('|'));
        if (valueTag is null)
        {
            cut.FindAll($"#cond-{owner}-1-value").Should().BeEmpty();
            cut.Find($"#shown-{owner} .condition-row").TextContent.Should().Contain("No value: this test needs none.");
        }
        else
        {
            cut.Find($"#cond-{owner}-1-value").TagName.Should().BeEquivalentTo(valueTag);
        }
    }

    [Fact]
    public void ACheckbox_IsTickedOrUnticked_AndReadsSo()
    {
        var schema = Kgk.Replace(
            "{ \"key\": \"topic\", \"type\": \"text\", \"label\": \"Topic\", \"required\": true },",
            """{ "key": "topic", "type": "text", "label": "Topic", "required": true }, { "key": "consent", "type": "checkbox", "label": "Consent" },""");
        var cut = Open(schema);
        const string owner = "row-0-6";
        cut.Find($"#shown-{owner}-only").Change(true);
        cut.Find($"#cond-{owner}-1-field").Change("consent");

        cut.Find($"#cond-{owner}-1-value").QuerySelectorAll("option").Select(option => option.TextContent)
            .Should().Equal("Choose a value", "ticked", "unticked");
        cut.Find($"#cond-{owner}-1-value").Change("true");
        cut.Find($"#shown-{owner}-read").TextContent.Should().Be("Shown when Consent is ticked.");

        cut.Find($"#cond-{owner}-1-test").Change("not_equals");
        cut.Find($"#shown-{owner}-read").TextContent.Should().Be("Shown when Consent is unticked, or is blank.");
    }

    [Fact]
    public void AnEpaCondition_StoresTheId_ShowsThePreviewsLabel_AndReadsTheCode()
    {
        var editor = BuilderKit.Kgk(draftSchema: Kgk) with
        {
            PreviewEpaOptions = [new ActivityCatalogueOption("15", "PAED-015 — Recognising the sick child"), new ActivityCatalogueOption("1", "PAED-001 — Ward round")]
        };
        var sender = new BuilderSender(editor);
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();
        cut.Find($"#shown-{Owner}-only").Change(true);
        cut.Find($"#cond-{Owner}-1-field").Change("epa_id");

        cut.Find($"#cond-{Owner}-1-value").QuerySelectorAll("option").Select(option => option.TextContent)
            .Should().Equal("Choose a value", "PAED-015 — Recognising the sick child", "PAED-001 — Ward round");
        cut.Find($"#cond-{Owner}-1-value").Change("15");

        cut.Find($"#shown-{Owner}-read").TextContent.Should().Be("Shown when EPA is PAED-015.");
        cut.Find("#builder-save").Click();
        FormSchemaParser.Parse(sender.Saves.Single().DraftSchemaJson).Sections[0].Fields[5].ShowIf
            .Should().Be(new VisibilityCondition("epa_id", VisibilityOperator.EqualTo, "15"));
    }

    [Fact]
    public void R3A09_ATestThatTakesNoValue_DropsTheValue_AndTheFocusStays()
    {
        var cut = Open(WithCondition(Kgk, "Supervising consultant", """{ "field": "topic", "operator": "equals", "value": "Triage" }"""));
        var focusesBefore = BuilderKit.FocusedIds(this).Count;

        cut.Find($"#cond-{Owner}-1-test").Change("is_set");

        cut.FindAll($"#cond-{Owner}-1-value").Should().BeEmpty();
        cut.Find($"#shown-{Owner}-read").TextContent.Should().Be("Shown when Topic is filled in.");
        BuilderKit.FocusedIds(this).Should().HaveCount(focusesBefore, "the focus stays on Test");
    }

    [Fact]
    public void N6_ATextValue_IsKeptAsTyped_InTheRow()
    {
        var cut = Open(Kgk);
        cut.Find($"#shown-{Owner}-only").Change(true);
        cut.Find($"#cond-{Owner}-1-field").Change("topic");

        cut.Find($"#cond-{Owner}-1-value").Change(" Triage ");

        cut.Find($"#cond-{Owner}-1-value").GetAttribute("value").Should().Be(" Triage ");
    }

    [Fact]
    public void BeforeSending_AnEmptyRow_IsRefusedAtItsField_AndARowWithNoValueAtItsValue()
    {
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: Kgk));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();
        cut.Find($"#shown-{Owner}-only").Change(true);

        cut.Find("#builder-save").Click();

        sender.Saves.Should().BeEmpty();
        cut.Find(".refusal-summary-list").TextContent.Should().Contain(
            "Form, field Supervising consultant: Choose a field for this condition, or choose Always.");
        cut.Find($"#cond-{Owner}-1-field").GetAttribute("aria-invalid").Should().Be("true");
        cut.Find($"#cond-{Owner}-1-field").GetAttribute("aria-describedby").Should().Be($"cond-{Owner}-1-field-refusal");

        cut.Find($"#cond-{Owner}-1-field").Change("audience");
        cut.Find("#builder-save").Click();

        sender.Saves.Should().BeEmpty();
        cut.Find($"#cond-{Owner}-1-value-refusal").TextContent.Should().Be("Give this condition a value, or choose a test that needs none.");
    }

    [Fact]
    public void R3A16_ARefusedConditionsLine_OpensTheEditor_AtItsFieldSelect_KeepingTheMissingField()
    {
        var schema = WithCondition(Kgk, "Supervising consultant", """{ "field": "audience", "operator": "equals", "value": "Registrars" }""")
            .Replace("""{ "key": "audience", "type": "choice", "label": "Audience", "required": true, "options": ["Interns", "Medical students", "Nursing staff", "Registrars"] },""", string.Empty);
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: schema)) { SaveRefusal = DraftRefusal(schema) };
        var cut = BuilderKit.Render(this, sender);
        const string owner = "row-0-4";

        cut.Find("#builder-save").Click();
        cut.Find(".refusal-summary-list button, .refusal-summary-list a").Click();

        BuilderKit.FocusedIds(this).Last().Should().Be($"cond-{owner}-1-field");
        var field = cut.Find($"#cond-{owner}-1-field");
        field.GetAttribute("aria-invalid").Should().Be("true");
        field.QuerySelector("option[selected]")!.TextContent.Should().Be("audience (not in the form)");
        field.QuerySelector("optgroup")!.GetAttribute("label").Should().Be("Not in the form");
        cut.Find($"#cond-{owner}-1-field-refusal").TextContent.Should().Be(
            "Its condition names 'audience', which is not a field of this form. Choose another field, or remove the condition.");
        cut.Find($"#shown-{owner}-read").TextContent.Should().Be("Shown when audience is Registrars.");
    }

    [Fact]
    public void R3A17_ATestTheTypeDoesNotTake_IsKeptAsTheChosenRefusedValue()
    {
        var schema = WithCondition(Kgk, "Supervising consultant", """{ "field": "audience", "operator": "greater_than", "value": "3" }""");
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: schema)) { SaveRefusal = DraftRefusal(schema) };
        var cut = BuilderKit.Render(this, sender);

        cut.Find("#builder-save").Click();
        cut.Find(".refusal-summary-list button, .refusal-summary-list a").Click();

        BuilderKit.FocusedIds(this).Last().Should().Be($"cond-{Owner}-1-test");
        var test = cut.Find($"#cond-{Owner}-1-test");
        test.QuerySelectorAll("option").Select(option => option.TextContent).Should().Equal("is", "is not", "is filled in", "is not filled in", "is more than");
        test.QuerySelector("option[selected]")!.TextContent.Should().Be("is more than");
        cut.Find($"#cond-{Owner}-1-test-refusal").TextContent.Should().Be(
            "Audience is a Choice field, so it cannot be more or less than a number. Choose another test.");
    }

    // ---- the kept rule (Q12; R3-A11–A14) ----

    private const string ThreeLevels = """
        { "all_of": [
            { "field": "audience", "operator": "not_equals", "value": "Interns" },
            { "any_of": [
                { "field": "topic", "operator": "equals", "value": "Triage" },
                { "all_of": [ { "field": "objectives", "operator": "is_set" }, { "field": "delivered_on", "operator": "is_set" } ] } ] } ] }
        """;

    [Fact]
    public void R3A11_ARuleDeeperThanTheRows_IsReadAsANestedList_AndKept()
    {
        var cut = Open(WithCondition(Kgk, "Supervising consultant", ThreeLevels));

        Shown(cut).GetAttribute("aria-describedby").Should().Be($"kr-{Owner}");
        var kept = cut.Find($"#kr-{Owner}");
        kept.QuerySelectorAll("ul.kept-rule").Should().OnlyContain(list => list.GetAttribute("role") == "list");
        kept.QuerySelectorAll("ul.kept-rule li").Should().OnlyContain(item => item.GetAttribute("role") == "listitem");
        var items = kept.QuerySelectorAll("li").Select(item => item.ChildNodes.OfType<IText>().FirstOrDefault()?.Text.Trim()).ToList();
        items.Should().Equal(
            "Shown when all of these hold:", "Audience is not Interns, or is blank", "any of these holds:", "Topic is Triage",
            "all of these hold:", "Learning objectives is filled in", "Date delivered is filled in");
        kept.TextContent.Should().Contain("This rule is three levels deep, and this editor writes one. Wombat keeps it as written.");
        cut.Find($"#kr-{Owner}-edit").GetAttribute("aria-label").Should().Be("Edit this rule as JSON: Supervising consultant");
        cut.Find($"#kr-{Owner}-edit").GetAttribute("aria-expanded").Should().Be("false");
        cut.Find($"#kr-{Owner}-replace").GetAttribute("aria-label").Should().Be("Replace it: the rule on Supervising consultant");
        cut.Find($"#{Owner}").TextContent.Should().Contain("Shown by a rule kept as written: three levels deep.");
        IdReferences.Broken(cut).Should().BeEmpty();
    }

    [Fact]
    public void T133_AKeptRule_IsSavedBackUnchanged()
    {
        var schema = WithCondition(Kgk, "Supervising consultant", ThreeLevels);
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: schema));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();
        cut.Find($"#kr-{Owner}-edit").Click();
        cut.Find($"#kr-{Owner}-edit").Click();

        cut.Find("#builder-save").Click();

        FormSchemaParser.Parse(sender.Saves.Single().DraftSchemaJson).Sections[0].Fields[5].ShowIf
            .Should().Be(FormSchemaParser.ParseVisibilityRule(ThreeLevels, "supervisor_user_id"));
    }

    [Fact]
    public void R3A12_EditThisRuleAsJson_OpensItsBox_LaidOut_Focused()
    {
        var cut = Open(WithCondition(Kgk, "Supervising consultant", ThreeLevels));

        cut.Find($"#kr-{Owner}-edit").Click();

        var toggle = cut.Find($"#kr-{Owner}-edit");
        toggle.TextContent.Should().Be("Close the JSON");
        toggle.GetAttribute("aria-label").Should().Be("Close the JSON: Supervising consultant");
        toggle.GetAttribute("aria-expanded").Should().Be("true");
        toggle.GetAttribute("aria-controls").Should().Be($"kj-{Owner}");
        var box = cut.Find($"#kj-{Owner}-json");
        box.GetAttribute("value").Should().Contain("\n").And.Contain("\"all_of\"");
        box.GetAttribute("aria-describedby").Should().Be($"kj-{Owner}-json-help");
        cut.Find($"#kj-{Owner}-json-help").TextContent.Should().Be("Save draft reads it. Wombat keeps it as you write it here.");
        BuilderKit.FocusedIds(this).Last().Should().Be($"kj-{Owner}-json");
        IdReferences.Broken(cut).Should().BeEmpty();
    }

    [Fact]
    public void R3A13_ABoxThatDoesNotRead_IsRefusedAtTheBox_TheTextKept()
    {
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: WithCondition(Kgk, "Supervising consultant", ThreeLevels)));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();
        cut.Find($"#kr-{Owner}-edit").Click();
        const string broken = "{\n  \"all_of\": [\n    {\n      \"field\": \"audience\"\n      \"operator\": \"is_set\" } ] }";

        cut.Find($"#kj-{Owner}-json").Change(broken);
        cut.Find("#builder-save").Click();

        sender.Saves.Should().BeEmpty();
        var box = cut.Find($"#kj-{Owner}-json");
        box.GetAttribute("value").Should().Be(broken);
        box.GetAttribute("aria-invalid").Should().Be("true");
        box.GetAttribute("aria-describedby").Should().StartWith($"kj-{Owner}-json-refusal");
        cut.Find($"#kj-{Owner}-json-refusal").TextContent.Should().StartWith("The condition is not valid JSON. Check the brackets and commas");
    }

    [Fact]
    public void R3A14_ReplaceIt_GivesTheRows_AndPutBackRestoresTheKeptRule()
    {
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: WithCondition(Kgk, "Supervising consultant", ThreeLevels)));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();

        cut.Find($"#kr-{Owner}-replace").Click();

        BuilderKit.FocusedIds(this).Last().Should().Be($"cond-{Owner}-1-field");
        cut.FindAll("fieldset.condition-row").Should().ContainSingle();
        Shown(cut).TextContent.Should().Contain("The rule kept as written goes when you save the draft.");
        cut.Find($"#kr-{Owner}-putback").GetAttribute("aria-label").Should().Be("Put back the kept rule on Supervising consultant");

        cut.Find($"#kr-{Owner}-putback").Click();

        BuilderKit.FocusedIds(this).Last().Should().Be($"kr-{Owner}-edit");
        cut.FindAll("fieldset.condition-row").Should().BeEmpty();
        cut.FindAll($"#kr-{Owner}").Should().ContainSingle();

        cut.Find($"#kr-{Owner}-replace").Click();
        cut.Find($"#cond-{Owner}-1-field").Change("topic");
        cut.Find($"#cond-{Owner}-1-test").Change("is_set");
        cut.Find("#builder-save").Click();
        FormSchemaParser.Parse(sender.Saves.Single().DraftSchemaJson).Sections[0].Fields[5].ShowIf
            .Should().Be(new VisibilityCondition("topic", VisibilityOperator.IsSet, null));
    }

    // ---- readers and the wording-only mode (R3-A15, R3-A18; S10) ----

    [Fact]
    public void R3A15_AReader_ReadsTheConditionOnTheRowAndInView_NoPart()
    {
        var schema = WithCondition(Kgk, "Supervising consultant", """{ "field": "audience", "operator": "not_equals", "value": "Interns" }""");
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(hasDraft: false, publishedVersion: 1, publishedSchema: schema, draftSchema: schema, canWrite: false)));

        cut.Find($"#{Owner}").TextContent.Should().Contain("Shown when Audience is not Interns, or is blank.");
        BuilderKit.Named(cut, "View field Supervising consultant").Click();

        var view = cut.Find(".field-editor-inplace");
        view.QuerySelectorAll("fieldset").Should().BeEmpty("a reader gets no control");
        var terms = view.QuerySelectorAll("dt").Select(term => term.TextContent.Trim()).ToList();
        terms.Should().Contain("Shown");
        view.QuerySelectorAll("dd").Last().TextContent.Trim().Should().Be("When Audience is not Interns, or is blank");
        HiddenLines(cut).Should().BeEmpty(
            "Q17: 'is not' holds while Audience is blank, so the field shows and nothing is hidden");
    }

    [Fact]
    public void AReader_OfAFieldOnAlways_ReadsAlways()
    {
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(hasDraft: false, publishedVersion: 1, canWrite: false)));
        BuilderKit.Named(cut, "View field Topic").Click();

        cut.Find(".field-editor-inplace").QuerySelectorAll("dd").Last().TextContent.Trim().Should().Be("Always");
        cut.FindAll("[id^=move-]").Should().BeEmpty();
    }

    // ---- lane A's review ----

    [Fact]
    public void N6_ATextValueWithATrailingSpace_IsSavedExactly()
    {
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: Kgk));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();
        cut.Find($"#shown-{Owner}-only").Change(true);
        cut.Find($"#cond-{Owner}-1-field").Change("topic");
        cut.Find($"#cond-{Owner}-1-value").Change("Other ");

        cut.Find("#builder-save").Click();

        // The page sends the value as typed (ToRule no longer trims). The Domain's parser still trims a show_if value when
        // it reads one (FormSchemaParser's GetOptionalTrimmedString, T421), so the server stores "Other": noted for § 0.
        var sent = System.Text.Json.Nodes.JsonNode.Parse(sender.Saves.Single().DraftSchemaJson)!;
        sent["sections"]![0]!["fields"]![5]!["show_if"]!["value"]!.GetValue<string>().Should().Be("Other ");
    }

    [Fact]
    public void ASpaceAloneAsAValue_IsRefusedAtTheRowsValue_BeforeSending()
    {
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: Kgk));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();
        cut.Find($"#shown-{Owner}-only").Change(true);
        cut.Find($"#cond-{Owner}-1-field").Change("topic");
        cut.Find($"#cond-{Owner}-1-value").Change("  ");

        cut.Find("#builder-save").Click();

        sender.Saves.Should().BeEmpty();
        cut.Find($"#cond-{Owner}-1-value-refusal").TextContent.Should().Be("Give this condition a value, or choose a test that needs none.");
        cut.Find($"#cond-{Owner}-1-value").GetAttribute("aria-invalid").Should().Be("true");
    }

    [Fact]
    public void ANumberFieldsIs_TakesANumber_RefusedAtTheValue()
    {
        var schema = Kgk.Replace(
            "{ \"key\": \"topic\", \"type\": \"text\", \"label\": \"Topic\", \"required\": true },",
            """{ "key": "topic", "type": "text", "label": "Topic", "required": true }, { "key": "count", "type": "number", "label": "Attendees" },""");
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: schema));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();
        const string owner = "row-0-6";
        cut.Find($"#shown-{owner}-only").Change(true);
        cut.Find($"#cond-{owner}-1-field").Change("count");
        cut.Find($"#cond-{owner}-1-value").Change("twelve");

        cut.Find("#builder-save").Click();

        sender.Saves.Should().BeEmpty();
        cut.Find($"#cond-{owner}-1-value-refusal").TextContent.Should().Be("'twelve' is not a number. Write a number, or choose another test.");
    }

    [Fact]
    public void TheRowsRead_IsNotRepeatedWhileItsEditorIsOpen_ButAKeptRulesIs()
    {
        var cut = Open(WithCondition(Kgk, "Supervising consultant", """{ "field": "audience", "operator": "equals", "value": "Registrars" }"""));

        cut.Find($"#{Owner}").TextContent.Should().NotContain("Shown when");
        cut.Find($"#shown-{Owner}-read").TextContent.Should().Be("Shown when Audience is Registrars.");

    }

    [Fact]
    public void AKeptRulesRowRead_StandsWhileItsEditorIsOpen()
        => Open(WithCondition(Kgk, "Supervising consultant", ThreeLevels))
            .Find($"#{Owner}").TextContent.Should().Contain("Shown by a rule kept as written: three levels deep.");

    private static Exception DraftRefusal(string schema)
    {
        var type = new ActivityType { Key = "kgk_teaching_log", Name = "KGK Teaching Session Log", OwnerUserId = "owner" };
        try
        {
            type.SaveDraft(schema, BuilderKit.Workflow, BuilderKit.Credit, "[]", "owner");
        }
        catch (ActivityTypeDraftRefusedException exception)
        {
            return exception;
        }

        throw new InvalidOperationException("The draft was not refused.");
    }
}
