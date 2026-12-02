using System.Reflection;
using Bunit;
using FluentAssertions;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// Repeat this section… (flow 21, T420, lane D; Q10, Q15, A6, A7, M1, M9, N18, S21, S34, S-6; boards R3-C01–C07): N
/// ordinary sections in qi_project's shape, refused before anything is written, in DESIGN.md's form in a note panel.
/// </summary>
public sealed class BuilderRepeatTests : TestContext
{
    /// <summary>Step 1.27c's form: one section PDSA cycle (pdsa) of four required Long text fields.</summary>
    private const string PdsaSchema = """
        {
          "version": 1,
          "sections": [
            {
              "key": "pdsa",
              "title": "PDSA cycle",
              "fields": [
                { "key": "plan", "type": "longtext", "label": "Plan", "required": true },
                { "key": "do", "type": "longtext", "label": "Do", "required": true },
                { "key": "study", "type": "longtext", "label": "Study", "required": true },
                { "key": "act", "type": "longtext", "label": "Act", "required": true }
              ]
            }
          ]
        }
        """;

    public BuilderRepeatTests() => BuilderKit.SignIn(this, WombatRoles.InstitutionalAdmin);

    // ---- the model ----

    [Fact]
    public void ThreeTimes_WritesQiProjectsShape()
    {
        var schema = BuilderSchemaModel.Parse(PdsaSchema);

        schema.RepeatProblems(schema.Sections[0], 3, NoWorkflowRefs, NoCredit).Should().BeEmpty();
        schema.Repeat(schema.Sections[0], 3);

        var written = FormSchemaParser.Parse(schema.ToJson());
        var seed = FormSchemaParser.Parse(File.ReadAllText(SeedPath("qi_project", "schema.json")));
        var seedPdsa = seed.Sections.Where(section => section.Key.StartsWith("pdsa_", StringComparison.Ordinal)).ToList();

        FormSchemaParser.Serialize(new FormSchema(1, written.Sections.ToList()))
            .Should().Be(FormSchemaParser.Serialize(new FormSchema(1, seedPdsa)), "Repeat writes exactly qi_project's PDSA sections");
        schema.LastRepeat!.Words.Should().Be("Wrote 3 sections: PDSA cycle 1, PDSA cycle 2 and PDSA cycle 3. Nothing is saved until Save draft.");
        schema.LastRepeat.First.Should().BeSameAs(schema.Sections[0]);
    }

    [Fact]
    public void ACopy_CarriesEveryPropertyOfItsFields()
    {
        // The T133 trap: a property the copy forgets is lost on every repeat. Every settable property of the field model is
        // given a value here; the copy must hold each but those Repeat changes by design.
        var schema = new BuilderSchemaModel();
        var field = new BuilderFieldModel();
        foreach (var property in typeof(BuilderFieldModel).GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.CanWrite))
        {
            property.SetValue(field, property.PropertyType == typeof(string)
                ? $"value-of-{property.Name}"
                : property.PropertyType == typeof(bool) ? true
                : property.PropertyType == typeof(FieldType) ? FieldType.Scale
                : property.PropertyType == typeof(BuilderConditionModel) ? new BuilderConditionModel { OnlyWhen = true, Rows = [new BuilderConditionRow { Field = "elsewhere", Test = "is_set" }] }
                : throw new InvalidOperationException($"BuilderFieldModel.{property.Name} is new: teach Repeat (and this test) to copy it."));
        }

        field.Key = "plan";
        schema.Sections.Add(new BuilderSectionModel { Key = "pdsa", Title = "PDSA cycle", Fields = [field] });

        schema.Repeat(schema.Sections[0], 2);

        var copy = schema.Sections[1].Fields[0];
        foreach (var property in typeof(BuilderFieldModel).GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.CanWrite))
        {
            switch (property.Name)
            {
                case nameof(BuilderFieldModel.Key):
                    copy.Key.Should().Be("pdsa_2_plan");
                    break;
                case nameof(BuilderFieldModel.Required):
                    copy.Required.Should().BeFalse("the second copy is optional");
                    schema.Sections[0].Fields[0].Required.Should().BeTrue("the first keeps its Required");
                    break;
                case nameof(BuilderFieldModel.Condition):
                    copy.Condition.Rows.Single().Field.Should().Be("elsewhere");
                    copy.Condition.Should().NotBeSameAs(field.Condition);
                    break;
                default:
                    property.GetValue(copy).Should().Be(property.GetValue(field), $"Repeat carries {property.Name}");
                    break;
            }
        }
    }

    [Fact]
    public void AConditionInside_NamesThatCopysField_AndOneOutsideIsKept()
    {
        var schema = BuilderSchemaModel.Parse("""
            {
              "version": 1,
              "sections": [
                { "key": "intro", "title": "Intro", "fields": [ { "key": "kind", "type": "choice", "label": "Kind", "options": ["A", "B"] } ] },
                {
                  "key": "pdsa", "title": "PDSA cycle",
                  "fields": [
                    { "key": "plan", "type": "choice", "label": "Plan", "options": ["Yes", "No"] },
                    { "key": "why", "type": "text", "label": "Why", "show_if": { "field": "plan", "operator": "equals", "value": "No" } },
                    { "key": "who", "type": "user", "label": "Who", "editable_by": "subject|field:who" },
                    { "key": "deep", "type": "text", "label": "Deep",
                      "show_if": { "all_of": [ { "any_of": [ { "all_of": [ { "field": "plan", "operator": "is_set" }, { "field": "kind", "operator": "is_set" } ] }, { "field": "why", "operator": "is_set" } ] }, { "field": "kind", "operator": "equals", "value": "A" } ] } }
                  ]
                }
              ]
            }
            """);

        schema.Repeat(schema.Sections[1], 2);

        var second = schema.Sections[2];
        second.Fields[1].Condition.Rows.Single().Field.Should().Be("pdsa_2_plan");
        second.Fields[2].EditableBy.Should().Be("subject|field:pdsa_2_who");
        ShowIf.FieldsRead(FormSchemaParser.ParseVisibilityRule(second.Fields[3].Condition.KeptJson!, "x"))
            .Should().Equal("pdsa_2_plan", "kind", "pdsa_2_why");
        var written = FormSchemaParser.Parse(schema.ToJson());
        written.Sections.Should().HaveCount(3, "the schema parses: every renamed condition names a field of the form");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("11")]
    [InlineData("2.5")]
    [InlineData("-3")]
    [InlineData("three")]
    public void ANumberOutsideTwoToTen_IsNotAccepted(string? typed)
        => BuilderSchemaModel.RepeatTimes(typed).Should().BeNull();

    [Theory]
    [InlineData("2", 2)]
    [InlineData(" 10 ", 10)]
    public void ANumberFromTwoToTen_IsAccepted(string typed, int times)
        => BuilderSchemaModel.RepeatTimes(typed).Should().Be(times);

    [Fact]
    public void AFormSetting_InTheSection_IsRefused_InOneSentence()
    {
        var schema = BuilderSchemaModel.Parse(BuilderKit.KgkSchema);

        schema.RepeatProblems(schema.Sections[0], 2, NoWorkflowRefs, NoCredit).Should().Equal(
            "Repeat would copy Date delivered, the form's encounter date field, and EPA, the form's EPA field. A form setting names one field, so a copy cannot be one. Move them to another section first.");
    }

    [Fact]
    public void OneFormSetting_SaysMoveIt()
    {
        var schema = BuilderSchemaModel.Parse(BuilderKit.KgkSchema);
        schema.ObservationDateField = null;

        schema.RepeatProblems(schema.Sections[0], 2, NoWorkflowRefs, NoCredit).Should().Equal(
            "Repeat would copy EPA, the form's EPA field. A form setting names one field, so a copy cannot be one. Move it to another section first.");
    }

    [Fact]
    public void EveryOutsideReference_IsRefused_OneLineEach()
    {
        var schema = BuilderSchemaModel.Parse("""
            {
              "version": 1,
              "sections": [
                { "key": "pdsa", "title": "PDSA cycle", "fields": [
                  { "key": "plan", "type": "scale", "label": "Plan", "scale_key": "o_r" },
                  { "key": "lead", "type": "user", "label": "Lead" } ] },
                { "key": "close", "title": "Close out", "editable_by": "field:lead", "fields": [
                  { "key": "outcome", "type": "text", "label": "Outcome", "show_if": { "field": "plan", "operator": "is_set" } } ] }
              ]
            }
            """);
        var workflow = BuilderWorkflowModel.Parse("""
            {
              "version": 1,
              "initial_state": "draft",
              "states": [ { "key": "draft", "label": "Draft", "editable_by": "subject|field:lead" }, { "key": "done", "label": "Done", "terminal": true } ],
              "transitions": [ { "key": "submit", "from": "draft", "to": "done", "actor": "field:lead", "validation": "all", "requires_fields": ["plan"] } ]
            }
            """);
        var credit = BuilderCreditModel.Parse("""{ "counts_for": [ { "curriculum_item_match": { "epa_field": "epa" }, "amount": 1, "minimum_level_field": "plan" } ] }""");

        schema.RepeatProblems(schema.Sections[0], 3, workflow, credit).Should().BeEquivalentTo(
        [
            "Repeat would give Lead a new key in each copy, but who fills in section Close out names it. Change that first.",
            "Repeat would give Plan a new key in each copy, but the condition on Outcome names it. Change that first.",
            "Repeat would give Plan a new key in each copy, but move Submit's Fields required names it. Change that first.",
            "Repeat would give Lead a new key in each copy, but who makes move Submit names it. Change that first.",
            "Repeat would give Lead a new key in each copy, but who may write the form in state Draft names it. Change that first.",
            "Repeat would give Plan a new key in each copy, but credit rule 1's Level from names it. Change that first."
        ]);
    }

    [Fact]
    public void KeysAnotherSectionHolds_AreRefused()
    {
        var schema = BuilderSchemaModel.Parse("""
            {
              "version": 1,
              "sections": [
                { "key": "pdsa_1", "title": "PDSA cycle 1", "fields": [ { "key": "pdsa_2_plan", "type": "text", "label": "Plan" } ] },
                { "key": "pdsa_2", "title": "PDSA cycle 2", "fields": [ { "key": "x", "type": "text", "label": "X" } ] },
                { "key": "pdsa", "title": "Section 4", "fields": [ { "key": "plan", "type": "text", "label": "Plan" } ] }
              ]
            }
            """);

        schema.RepeatProblems(schema.Sections[2], 2, NoWorkflowRefs, NoCredit).Should().Equal(
            "Repeat would write pdsa_1 and pdsa_2, which this form already has. Change this section's key, or the number of times.",
            "Repeat would write pdsa_2_plan, which PDSA cycle 1 already holds. Change this section's key, or that field's.");
    }

    [Fact]
    public void AWorkflowOrCreditJsonThatDoesNotRead_RefusesRepeat()
    {
        // The lane D review, item 1: with no model there are no references to check, so Repeat would leave a move's Fields
        // required naming a field it rekeys.
        var schema = BuilderSchemaModel.Parse(PdsaSchema);

        schema.RepeatProblems(schema.Sections[0], 3, null, NoCredit).Should().Equal(BuilderRepeatWords.WorkflowUnread);
        schema.RepeatProblems(schema.Sections[0], 3, NoWorkflowRefs, null).Should().Equal(BuilderRepeatWords.CreditUnread);
        BuilderRepeatWords.WorkflowUnread.Should().EndWith("Fix the workflow JSON first.");
        BuilderRepeatWords.CreditUnread.Should().EndWith("Fix the credit rules JSON first.");
    }

    [Fact]
    public void OnThePage_AWorkflowJsonThatDoesNotRead_IsRefusedInThePanel()
    {
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: PdsaSchema) with { DraftWorkflowJson = "{ \"version\": 1, " });
        var cut = OpenPdsa(sender);
        cut.Find("#rp-sec-0-open").Click();
        cut.Find("#rp-sec-0-n").Change("3");
        cut.Find("#rp-sec-0 .btn-primary").Click();

        cut.Find("#rp-sec-0-n-refusal").TextContent.Trim().Should().Be(BuilderRepeatWords.WorkflowUnread);
        cut.FindAll(".outline-section h3").Select(h3 => h3.TextContent).Should().Equal("PDSA cycle");
    }

    // ---- the page ----

    [Fact]
    public void ASectionsEditor_EndsWithRepeat_ClosedAsItOpens()
    {
        var cut = OpenPdsa();

        var open = cut.Find("#rp-sec-0-open");
        open.TextContent.Should().Be("Repeat this section…");
        open.GetAttribute("aria-expanded").Should().Be("false");
        open.HasAttribute("aria-controls").Should().BeFalse("aria-controls only while the panel exists");
        cut.FindAll("#rp-sec-0").Should().BeEmpty();
    }

    [Fact]
    public void Opened_ItIsAFormInANotePanel_HowManyTimesFocused()
    {
        var cut = OpenPdsa();
        cut.Find("#rp-sec-0-open").Click();

        var panel = cut.Find("#rp-sec-0");
        panel.ClassList.Should().Contain(["detail-card", "note-panel", "note-panel--form"]);
        panel.QuerySelector("h5.note-panel-title")!.TextContent.Should().Be("Repeat PDSA cycle");
        cut.Find("#rp-sec-0-open").GetAttribute("aria-controls").Should().Be("rp-sec-0");
        var count = cut.Find("#rp-sec-0-n");
        count.GetAttribute("aria-required").Should().Be("true");
        count.GetAttribute("aria-describedby").Should().Be("rp-sec-0-n-help");
        cut.Find("#rp-sec-0-n-help").TextContent.Should().Be(BuilderRepeatWords.CountHelp);
        BuilderKit.FocusedIds(this).Should().EndWith("rp-sec-0-n");
        panel.QuerySelectorAll("ul li").Should().BeEmpty("the list waits for a number");
        panel.QuerySelector(".btn-primary")!.TextContent.Should().Be("Repeat");
        panel.QuerySelector(".btn-quiet")!.TextContent.Should().Be("Cancel");
        panel.TextContent.Should().Contain(BuilderRepeatWords.RequiredLine);
    }

    [Fact]
    public void ANumber_DrawsTheList_AndNamesTheButton()
    {
        var cut = OpenPdsa();
        cut.Find("#rp-sec-0-open").Click();
        cut.Find("#rp-sec-0-n").Change("3");

        var items = cut.FindAll("#rp-sec-0 ul li").Select(li => li.TextContent).ToList();
        items.Should().Equal(
            "PDSA cycle 1 (pdsa_1): Plan (pdsa_1_plan), Do (pdsa_1_do), Study (pdsa_1_study), Act (pdsa_1_act), required as now",
            "PDSA cycle 2 (pdsa_2): Plan (pdsa_2_plan), Do (pdsa_2_do), Study (pdsa_2_study), Act (pdsa_2_act), optional",
            "PDSA cycle 3 (pdsa_3): Plan (pdsa_3_plan), Do (pdsa_3_do), Study (pdsa_3_study), Act (pdsa_3_act), optional");
        cut.Find("#rp-sec-0").TextContent.Should().Contain("It will write these sections in place of PDSA cycle:");
        cut.Find("#rp-sec-0 .btn-primary").TextContent.Should().Be("Repeat 3 times");
    }

    [Fact]
    public void Repeat_WritesTheSections_SaysSoUnderTheFirst_AndFocusesItsHeading()
    {
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: PdsaSchema));
        var cut = OpenPdsa(sender);
        cut.Find("#rp-sec-0-open").Click();
        cut.Find("#rp-sec-0-n").Change("3");
        cut.Find("#rp-sec-0 .btn-primary").Click();

        cut.FindAll(".outline-section h3").Select(h3 => h3.TextContent).Should().Equal("PDSA cycle 1", "PDSA cycle 2", "PDSA cycle 3");
        var heading = cut.Find("#sec-0");
        heading.GetAttribute("aria-describedby").Should().Be("st-sec-0");
        heading.GetAttribute("tabindex").Should().Be("-1");
        var status = cut.Find("#st-sec-0");
        status.GetAttribute("role").Should().Be("status");
        status.TextContent.Should().Be("Wrote 3 sections: PDSA cycle 1, PDSA cycle 2 and PDSA cycle 3. Nothing is saved until Save draft.");
        cut.FindAll("#st-sec-1, #st-sec-2").Should().BeEmpty();
        cut.FindAll(".field-editor-inplace").Should().BeEmpty("the editor went with the section it repeated");
        cut.FindAll(".action-result .alert").Should().BeEmpty("said in place, not in the result region (T7)");
        BuilderKit.FocusedIds(this).Should().EndWith("sec-0");

        BuilderKit.Button(cut, "Save draft").Click();
        var saved = FormSchemaParser.Parse(sender.Saves.Single().DraftSchemaJson);
        saved.Sections.Select(section => section.Key).Should().Equal("pdsa_1", "pdsa_2", "pdsa_3");
        cut.FindAll("[role=status][id^=st-sec]").Should().BeEmpty("a save reads the form again");
    }

    [Fact]
    public void ANumberOutOfRange_IsRefusedUnderTheInput_TheButtonPlain()
    {
        var cut = OpenPdsa();
        cut.Find("#rp-sec-0-open").Click();
        cut.Find("#rp-sec-0-n").Change("11");
        cut.Find("#rp-sec-0 .btn-primary").TextContent.Should().Be("Repeat", "N18: never \"Repeat 11 times\"");
        cut.Find("#rp-sec-0 .btn-primary").Click();

        var count = cut.Find("#rp-sec-0-n");
        count.GetAttribute("aria-invalid").Should().Be("true");
        count.GetAttribute("aria-describedby").Should().Be("rp-sec-0-n-refusal rp-sec-0-n-help");
        cut.Find("#rp-sec-0-n-refusal").TextContent.Trim().Should().Be("Write a whole number from 2 to 10.");
        cut.FindAll(".outline-section h3").Should().ContainSingle("nothing is written");
        cut.FindAll("#refusal-summary").Should().BeEmpty("no summary: it is not a save");
        BuilderKit.TabNamed(cut, "Form").TextContent.Trim().Should().Be("Form", "no tab count");
        BuilderKit.FocusedIds(this).Should().EndWith("rp-sec-0-n");
    }

    [Fact]
    public void AnOutsideReference_IsRefusedBeforeWriting_TheNumberKept_TheListHidden()
    {
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: PdsaSchema) with
        {
            DraftWorkflowJson = """
                {
                  "version": 1,
                  "initial_state": "draft",
                  "states": [ { "key": "draft", "label": "Draft" }, { "key": "submitted", "label": "Submitted", "terminal": true } ],
                  "transitions": [ { "key": "submit", "from": "draft", "to": "submitted", "actor": "subject", "validation": "all", "requires_fields": ["plan"] } ]
                }
                """
        });
        var cut = OpenPdsa(sender);
        cut.Find("#rp-sec-0-open").Click();
        cut.Find("#rp-sec-0-n").Change("3");
        cut.Find("#rp-sec-0 .btn-primary").Click();

        cut.Find("#rp-sec-0-n-refusal").TextContent.Trim()
            .Should().Be("Repeat would give Plan a new key in each copy, but move Submit's Fields required names it. Change that first.");
        cut.Find("#rp-sec-0-n").GetAttribute("value").Should().Be("3");
        cut.FindAll("#rp-sec-0 ul li").Should().BeEmpty("the list is not drawn while refused");
        cut.Find("#rp-sec-0 .btn-primary").TextContent.Should().Be("Repeat 3 times", "S-6: the number is accepted, whatever else refuses");
        cut.FindAll(".outline-section h3").Select(h3 => h3.TextContent).Should().Equal("PDSA cycle");
    }

    [Fact]
    public void Cancel_ClosesThePanel_AndGivesTheFocusBack()
    {
        var cut = OpenPdsa();
        cut.Find("#rp-sec-0-open").Click();
        cut.Find("#rp-sec-0 .btn-quiet").Click();

        cut.FindAll("#rp-sec-0").Should().BeEmpty();
        cut.Find("#rp-sec-0-open").GetAttribute("aria-expanded").Should().Be("false");
        BuilderKit.FocusedIds(this).Should().EndWith("rp-sec-0-open");
    }

    [Fact]
    public void AReader_IsOfferedNoRepeat()
    {
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(draftSchema: PdsaSchema, publishedVersion: 1, publishedSchema: PdsaSchema, canWrite: false)));
        BuilderKit.Tab(cut, "Form");
        BuilderKit.Named(cut, "View section PDSA cycle").Click();

        cut.FindAll("[id^=rp-]").Should().BeEmpty();
        cut.Markup.Should().NotContain(BuilderRepeatWords.Open);
    }

    [Fact]
    public void TheWordingMode_IsOfferedNoRepeat()
    {
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(draftSchema: PdsaSchema, publishedVersion: 1, publishedSchema: PdsaSchema, canWrite: false) with
        {
            SystemManaged = true,
            CanEditWording = true,
            WrittenBy = "the MSF release"
        }));
        BuilderKit.Tab(cut, "Form");
        BuilderKit.Named(cut, "Edit section PDSA cycle").Click();

        cut.FindAll("#section-title").Should().ContainSingle("the wording mode's section editor is open");
        cut.Markup.Should().NotContain(BuilderRepeatWords.Open);
    }

    private static BuilderWorkflowModel NoWorkflowRefs => BuilderWorkflowModel.Parse(BuilderKit.Workflow);

    private static BuilderCreditModel NoCredit => BuilderCreditModel.Parse(BuilderKit.Credit);

    private IRenderedComponent<ActivityTypeEdit> OpenPdsa(BuilderSender? sender = null)
    {
        var cut = BuilderKit.Render(this, sender ?? new BuilderSender(BuilderKit.Kgk(draftSchema: PdsaSchema)));
        BuilderKit.Tab(cut, "Form");
        BuilderKit.Named(cut, "Edit section PDSA cycle").Click();
        return cut;
    }

    private static string SeedPath(string key, string file)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "src", "Wombat.Infrastructure", "Activities", "Seeds", key, file);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException($"The {key} seed's {file} was not found above {AppContext.BaseDirectory}.");
    }
}
