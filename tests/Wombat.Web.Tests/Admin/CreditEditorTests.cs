using System.Text.Json.Nodes;
using AngleSharp.Dom;
using Bunit;
using FluentAssertions;
using Wombat.Application.Features.Activities.Commands.SaveActivityTypeDraft;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Credit;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// Flow 21 (T420, lane B; Q1, Q11, Q12, T13, S6, N12): the credit editor as R2-E01, E02, E07, E11, E11b and R3-E03 to E06,
/// E08 to E10 draw it. A card a rule with its editor in place, one open at a time; Add a credit rule unavailable without
/// the form's EPA field setting; the kept cards written back unchanged; Edit as JSON the one source while open; refusals
/// placed "Credit, rule ‹n›:"; a reader's and the wording-only mode's read alone.
/// </summary>
public sealed class CreditEditorTests : TestContext
{
    /// <summary>A Mini-CEX-like form: the EPA field setting, a Scale field with its scale, one without, and a Choice field.</summary>
    private const string Schema = """
        {
          "version": 1,
          "evidence_epa_field": "epa_id",
          "rated_level_field": "overall_level",
          "sections": [
            {
              "key": "encounter",
              "title": "Encounter",
              "fields": [
                { "key": "epa_id", "type": "epa", "label": "EPA", "required": true },
                { "key": "audience", "type": "choice", "label": "Audience", "options": ["Interns", "Registrars"] },
                { "key": "overall_level", "type": "scale", "label": "Supervision required for this encounter", "scale_key": "seed:cpsa:scale:v11.1" },
                { "key": "self_level", "type": "scale", "label": "Self-rating" }
              ]
            }
          ]
        }
        """;

    private const string MiniCexRule = """{ "curriculum_item_match": { "epa_field": "epa_id" }, "amount": 1, "minimum_level_field": "overall_level" }""";

    private const string MiniCexSentence =
        "Counts 1 towards the curriculum item for the EPA in EPA, at the level Supervision required for this encounter records.";

    public CreditEditorTests() => BuilderKit.SignIn(this, WombatRoles.InstitutionalAdmin);

    // ---- R2-E01, R2-E02: credits nothing; Add offered or unavailable ----

    [Fact]
    public void CreditsNothing_WithAddACreditRuleOffered_AndEditAsJsonClosed_R2E01()
    {
        var cut = Open(Credit());

        var panel = cut.Find("#panel-credit");
        panel.QuerySelectorAll(".credit-readout > .credit-readout > p").Select(Text).Should().Equal(
            "Credits nothing.",
            "An activity of this type counts towards no curriculum item, and its encounter date may not be after today.");
        var add = cut.Find("#cr-add");
        add.TextContent.Trim().Should().Be("Add a credit rule");
        add.HasAttribute("aria-disabled").Should().BeFalse();
        add.QuerySelector("svg").Should().NotBeNull("Icon plus");
        cut.Find("#cr-json-toggle").GetAttribute("aria-expanded").Should().Be("false", "Q1: closed as the tab opens");
        cut.FindAll("#cr-json").Should().BeEmpty();
    }

    [Fact]
    public void WithNoEpaFieldSetting_AddIsUnavailable_ItsReasonBesideIt_AndNeverRefused_R2E02()
    {
        var cut = Open(Credit(), schema: Schema.Replace("\"evidence_epa_field\": \"epa_id\",", string.Empty));

        var add = cut.Find("#cr-add");
        add.GetAttribute("aria-disabled").Should().Be("true");
        add.HasAttribute("disabled").Should().BeFalse("unavailable, not disabled: it stays in the tab order");
        add.GetAttribute("aria-describedby").Should().Be("addr-why");
        cut.Find("#addr-why").TextContent.Should().Be("Choose the form's EPA field on the Form tab to add a credit rule.");

        add.Click();

        cut.FindAll("#panel-credit section.detail-card").Should().BeEmpty("pressed while unavailable, nothing happens (S3)");
        cut.FindAll("#refusal-summary").Should().BeEmpty();
    }

    // ---- R3-E03, E04, E05: the card, its editor, Add ----

    [Fact]
    public void ARule_IsACard_RuleN_ItsSentence_EditAndDeleteNamedForIt_R3E03()
    {
        var cut = Open(Credit(MiniCexRule));

        var card = cut.Find("#panel-credit section.detail-card");
        card.GetAttribute("aria-labelledby").Should().Be("rc1");
        card.QuerySelector("h3#rc1")!.TextContent.Should().Be("Rule 1");
        card.QuerySelector("p")!.TextContent.Should().Be(MiniCexSentence);
        var edit = cut.Find("#ed-re-1");
        edit.TextContent.Trim().Should().Be("Edit");
        edit.GetAttribute("aria-label").Should().Be("Edit credit rule 1");
        edit.GetAttribute("aria-expanded").Should().Be("false");
        cut.Find("#del-re-1").GetAttribute("aria-label").Should().Be("Delete credit rule 1");
        cut.FindAll("#re-1").Should().BeEmpty("the editor is closed");
    }

    [Fact]
    public void Edit_OpensTheEditorInPlace_CountsFocused_MatchesThroughARead_LevelFromTheScaleFields_R3E04()
    {
        var cut = Open(Credit(MiniCexRule));

        cut.Find("#ed-re-1").Click();

        var done = cut.Find("#ed-re-1");
        done.TextContent.Trim().Should().Be("Done");
        done.GetAttribute("aria-label").Should().Be("Done with credit rule 1");
        done.GetAttribute("aria-expanded").Should().Be("true");
        done.GetAttribute("aria-controls").Should().Be("re-1");

        var editor = cut.Find("#re-1");
        editor.ClassList.Should().Contain("field-editor-inplace");
        editor.GetAttribute("role").Should().Be("group");
        editor.GetAttribute("aria-labelledby").Should().Be("h4-re-1");
        cut.Find("#h4-re-1").TextContent.Should().Be("Rule 1");
        editor.QuerySelector("p.muted")!.TextContent.Should().Be("* marks a field you must fill in.");

        var counts = cut.Find("#re-1-counts");
        counts.GetAttribute("value").Should().Be("1");
        counts.GetAttribute("aria-required").Should().Be("true");
        counts.GetAttribute("aria-describedby").Should().Be("re-1-counts-help");
        cut.Find("#re-1-counts-help").TextContent.Should().Be("A whole number, from 1.");

        editor.QuerySelector("dl.detail-list dt")!.TextContent.Should().Be("Matches through");
        editor.QuerySelector("dl.detail-list dd")!.TextContent.Should().Be("EPA (epa_id), the form's EPA field setting");
        editor.QuerySelectorAll("select").Should().ContainSingle("Matches through is never a choice (Q11)");

        var level = cut.Find("#re-1-level");
        level.QuerySelectorAll("option").Select(Text).Should().Equal(
            "No level",
            "Supervision required for this encounter (overall_level)",
            "Self-rating (self_level), no scale");
        level.QuerySelector("option[selected]")!.GetAttribute("value").Should().Be("overall_level");
        cut.Find("#re-1-level-help").TextContent.Should().Be(
            "Wombat compares this rating with the curriculum item's own required level for the registrar's stage. It is not a threshold you set.");

        BuilderKit.FocusedIds(this).Should().EndWith("re-1-counts");
    }

    [Fact]
    public void OneEditorIsOpenAtATime_N12()
    {
        var cut = Open(Credit(MiniCexRule, MiniCexRule));

        cut.Find("#ed-re-1").Click();
        cut.Find("#ed-re-2").Click();

        cut.FindAll("#re-1").Should().BeEmpty();
        cut.Find("#re-2").Should().NotBeNull();
        cut.Find("#ed-re-1").GetAttribute("aria-expanded").Should().Be("false");
    }

    [Fact]
    public void Done_ClosesTheEditor_ItsEditFocused()
    {
        var cut = Open(Credit(MiniCexRule));
        cut.Find("#ed-re-1").Click();

        cut.Find("#ed-re-1").Click();

        cut.FindAll("#re-1").Should().BeEmpty();
        BuilderKit.FocusedIds(this).Should().EndWith("ed-re-1");
    }

    [Fact]
    public void Add_WritesRuleOne_CountsOneNoLevel_ItsSentenceFollowsTheLevel_AndSaveDraftSendsIt_R3E05()
    {
        var sender = new BuilderSender(Editor(Credit()));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Tab(cut, "Credit");

        cut.Find("#cr-add").Click();

        cut.Find("#h4-re-1").TextContent.Should().Be("Rule 1");
        cut.Find("#re-1-counts").GetAttribute("value").Should().Be("1");
        cut.Find("#re-1-level option[selected]").TextContent.Should().Be("No level");
        BuilderKit.FocusedIds(this).Should().EndWith("re-1-counts");
        Sentence(cut, 1).Should().Be("Counts 1 towards the curriculum item for the EPA in EPA.");

        cut.Find("#re-1-level").Change("overall_level");

        Sentence(cut, 1).Should().Be(MiniCexSentence, "the sentence follows on change");

        BuilderKit.Button(cut, "Save draft").Click();
        SameJson(sender.Saves.Should().ContainSingle().Subject.DraftCreditRulesJson, Credit(MiniCexRule)).Should().BeTrue();
    }

    [Fact]
    public void AnUnboundScaleField_SaysItHasNoScale_S6()
    {
        var cut = Open(Credit(MiniCexRule));
        cut.Find("#ed-re-1").Click();

        cut.Find("#re-1-level").Change("self_level");

        cut.Find("#re-1-level-noscale").TextContent.Should().Be(
            "Self-rating has no entrustment scale, so Wombat cannot check its rating against the item's scale.");
        cut.Find("#re-1-level").GetAttribute("aria-describedby").Should().Be("re-1-level-help re-1-level-noscale");
    }

    [Fact]
    public void Delete_AsksNothing_TheFocusToTheNextCardsEdit_ElseAdd()
    {
        var sender = new BuilderSender(Editor(Credit(MiniCexRule, MiniCexRule.Replace("\"amount\": 1", "\"amount\": 2"))));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Tab(cut, "Credit");

        cut.Find("#del-re-1").Click();

        cut.FindAll("#panel-credit section.detail-card").Should().ContainSingle();
        Sentence(cut, 1).Should().StartWith("Counts 2 ", "rule 2 is now rule 1");
        BuilderKit.FocusedIds(this).Should().EndWith("ed-re-1");

        cut.Find("#del-re-1").Click();

        BuilderKit.FocusedIds(this).Should().EndWith("cr-add");
        cut.Find("#panel-credit").TextContent.Should().Contain("Credits nothing.");
        BuilderKit.Button(cut, "Save draft").Click();
        SameJson(sender.Saves.Single().DraftCreditRulesJson, Credit()).Should().BeTrue();
    }

    [Fact]
    public void Done_OnAnUntouchedRule_ChangesNothing_AnEditWritesTheFormsSetting_R3E09sMend()
    {
        var other = Credit(MiniCexRule.Replace("\"epa_field\": \"epa_id\"", "\"epa_field\": \"audience\""));
        var sender = new BuilderSender(Editor(other));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Tab(cut, "Credit");

        cut.Find("#ed-re-1").Click();
        cut.Find("#ed-re-1").Click();
        BuilderKit.Button(cut, "Save draft").Click();

        SameJson(sender.Saves.Single().DraftCreditRulesJson, other).Should().BeTrue("Done alone writes the rule back as it was");

        cut.Find("#ed-re-1").Click();
        cut.Find("#re-1-level").Change("overall_level");
        BuilderKit.Button(cut, "Save draft").Click();

        CreditRulesParser.Parse(sender.Saves[1].DraftCreditRulesJson).CountsFor[0].CurriculumItemMatchRule.EpaField
            .Should().Be("epa_id", "an edited rule matches through the form's EPA field setting (Q11, R3-E04)");
    }

    // ---- Kept as written (Q12, S6; R3-E06, R2-E07) ----

    [Fact]
    public void AFixedLevel_IsKeptAsWritten_DeleteItsOnlyAction_R3E06()
    {
        var cut = Open(Credit(MiniCexRule, """{ "curriculum_item_match": { "epa_field": "epa_id" }, "amount": 1, "minimum_level_fixed": "3" }"""));

        var card = cut.Find("#re-2");
        card.TagName.Should().Be("SECTION", "a kept card has no editor: its own id is the place a refusal lands");
        card.GetAttribute("tabindex").Should().Be("-1");
        card.QuerySelectorAll("p").Select(Text).Should().Equal(
            "Counts 1 towards the curriculum item for the EPA in EPA, at the fixed level 3.",
            "Wombat keeps this rule as written. Change it under Edit as JSON.");
        cut.FindAll("#ed-re-2").Should().BeEmpty("no Edit on a kept card");
        cut.Find("#del-re-2").GetAttribute("aria-label").Should().Be("Delete credit rule 2");
    }

    [Theory]
    [InlineData(true, "Counts 1 towards EPA-001 Demo EPA, in IM Core.")]
    [InlineData(false, "Counts 1 towards curriculum item 41.")]
    public void ALiteralItem_IsNamedByTheEditorQuery_ElseByItsId_R2E07(bool named, string sentence)
    {
        var cut = Open(
            Credit("""{ "curriculum_item_match": { "curriculum_item_id": 41 }, "amount": 1 }"""),
            names: named ? new Dictionary<int, string> { [41] = "EPA-001 Demo EPA, in IM Core" } : null);

        Sentence(cut, 1).Should().Be(sentence);
        cut.FindAll("#ed-re-1").Should().BeEmpty("a literal item is kept as written");
    }

    [Theory]
    [InlineData("""{ "curriculum_item_match": { "curriculum_item_field": "audience" }, "amount": 1 }""",
        "Counts 1 towards the curriculum item in Audience.", null)]
    [InlineData("""{ "curriculum_item_match": { "epa_field": "epa_id" }, "amount": 1, "minimum_level_field": "overall_level", "minimum_level_fixed": "3" }""",
        "Counts 1 towards the curriculum item for the EPA in EPA, at the level Supervision required for this encounter records.",
        "Kept as written: minimum_level_fixed.")]
    public void TheOtherKeptCards_SayTheirSentence_AndWhatItDoesNotWord_S6(string rule, string sentence, string? kept)
    {
        var cut = Open(Credit(rule));

        var lines = cut.FindAll("#re-1 p").Select(Text).ToList();
        lines[0].Should().Be(sentence);
        if (kept is not null)
        {
            lines.Should().Contain(kept);
        }

        lines.Should().EndWith("Wombat keeps this rule as written. Change it under Edit as JSON.");
    }

    [Fact]
    public void KeptCards_AreWrittenBackUnchanged_ThroughASaveThatEditsAnotherRule_T133()
    {
        const string fixedLevel = """{ "curriculum_item_match": { "epa_field": "epa_id" }, "amount": 1, "minimum_level_fixed": "3" }""";
        const string both = """{ "curriculum_item_match": { "epa_field": "epa_id" }, "amount": 2, "minimum_level_field": "overall_level", "minimum_level_fixed": "4" }""";
        const string itemField = """{ "curriculum_item_match": { "curriculum_item_field": "audience" }, "amount": 1 }""";
        var sender = new BuilderSender(Editor(Credit(MiniCexRule, fixedLevel, both, itemField)));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Tab(cut, "Credit");

        cut.Find("#ed-re-1").Click();
        cut.Find("#re-1-counts").Change("3");
        BuilderKit.Button(cut, "Save draft").Click();

        SameJson(
                sender.Saves.Single().DraftCreditRulesJson,
                Credit(MiniCexRule.Replace("\"amount\": 1", "\"amount\": 3"), fixedLevel, both, itemField))
            .Should().BeTrue();
    }

    // ---- Counts, and the stale JSON (build-s0-notes § 7.6) ----

    [Fact]
    public void ACountsThatIsNoWholeNumber_HoldsEditAsJson_AndIsRefusedBeforeSending_UnderCreditRuleN()
    {
        var sender = new BuilderSender(Editor(Credit(MiniCexRule)));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Tab(cut, "Credit");
        cut.Find("#ed-re-1").Click();

        cut.Find("#re-1-counts").Change("1.5");

        var toggle = cut.Find("#cr-json-toggle");
        toggle.GetAttribute("aria-disabled").Should().Be("true", "the JSON cannot hold the edit, so it would show the rules without it");
        toggle.GetAttribute("aria-describedby").Should().Be("cr-json-why");
        cut.Find("#cr-json-why").TextContent.Should().Be("Edit as JSON opens once every rule's Counts is a whole number.");
        toggle.Click();
        cut.FindAll("#cr-json").Should().BeEmpty();

        BuilderKit.Button(cut, "Save draft").Click();

        sender.Saves.Should().BeEmpty();
        cut.Find("#refusal-summary li").TextContent.Trim().Should().Be("Credit, rule 1: Counts must be a whole number from 1.");
        cut.Find("#refusal-summary a").Click();
        var counts = cut.Find("#re-1-counts");
        counts.GetAttribute("aria-invalid").Should().Be("true");
        counts.GetAttribute("aria-describedby").Should().Be("re-1-counts-refusal re-1-counts-help");
        cut.Find("#re-1-counts-refusal").TextContent.Should().Be("Write a whole number from 1.");
        cut.Find("#panel-credit section.detail-card").ClassList.Should().Contain("is-refused");
        BuilderKit.FocusedIds(this).Should().EndWith("re-1-counts");

        cut.Find("#re-1-counts").Change("2");
        cut.Find("#cr-json-toggle").HasAttribute("aria-disabled").Should().BeFalse();
    }

    // ---- Refusals placed (R3-E08, E09) ----

    [Fact]
    public void RefusalSeven_OpensRuleOnesEditor_LevelFromFocusedAndKept_TheCardRefused_R3E08()
    {
        var sender = new BuilderSender(Editor(Credit(MiniCexRule.Replace("overall_level", "audience"))))
        {
            SaveRefusal = new ActivityTypeDraftRefusedException(
            [
                new RefusalPlace(RefusalTab.Credit, RefusalKind.CreditLevelFieldNotScale,
                    "Rule 1 takes its level from Audience, which is a Choice field. A level comes from a Scale field.")
                {
                    DirectiveNumber = 1,
                    NamedField = "audience"
                }
            ])
        };
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Tab(cut, "Credit");

        BuilderKit.Button(cut, "Save draft").Click();
        cut.Find("#refusal-summary li").TextContent.Trim().Should().Be(
            "Credit, rule 1: Rule 1 takes its level from Audience, which is a Choice field. A level comes from a Scale field.");
        cut.Find("#refusal-summary a").Click();

        var level = cut.Find("#re-1-level");
        level.GetAttribute("aria-invalid").Should().Be("true");
        level.ClassList.Should().Contain("input-validation-error");
        level.GetAttribute("aria-describedby").Should().Be("re-1-level-refusal re-1-level-help");
        level.QuerySelector("option[selected]")!.TextContent.Should().Be("Audience (audience)", "kept chosen, and invalid");
        cut.Find("#re-1-level-refusal").TextContent.Should().Be("Audience is a Choice field. Choose a Scale field, or No level.");
        var card = cut.Find("#panel-credit section.detail-card");
        card.ClassList.Should().Contain("is-refused");
        card.QuerySelectorAll(":scope > p.validation-message").Should().BeEmpty("the words stand at Level from, once");
        BuilderKit.FocusedIds(this).Should().EndWith("re-1-level");
        BuilderKit.TabNamed(cut, "Credit").TextContent.Trim().Should().Be("Credit 1 problem");
    }

    [Fact]
    public void RefusalEight_LandsOnTheRulesEdit_TheWordsAtTheCard_ItsEditorClosed_R3E09()
    {
        const string sentence = "Credit rule 1 reads its EPA from field 'audience', but the form's EPA field is 'epa_id'. The EPA an activity is filed against and the EPA it credits must be the same field.";
        var sender = new BuilderSender(Editor(Credit(MiniCexRule.Replace("\"epa_field\": \"epa_id\"", "\"epa_field\": \"audience\""))))
        {
            SaveRefusal = new ActivityTypeDraftRefusedException(
                [new RefusalPlace(RefusalTab.Credit, RefusalKind.CreditEpaFieldDisagrees, sentence) { DirectiveNumber = 1, NamedField = "audience", ExpectedField = "epa_id" }])
        };
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Tab(cut, "Credit");

        BuilderKit.Button(cut, "Save draft").Click();
        cut.Find("#refusal-summary li").TextContent.Trim().Should().Be($"Credit, rule 1: {sentence}");
        cut.Find("#refusal-summary a").GetAttribute("href").Should().EndWith("#ed-re-1");
        cut.Find("#refusal-summary a").Click();

        var card = cut.Find("#panel-credit section.detail-card");
        card.ClassList.Should().Contain("is-refused");
        card.QuerySelector("p.validation-message")!.TextContent.Should().Be(
            "Rule 1 reads its EPA from 'audience', but this form's EPA field is 'epa_id'. Use 'epa_id'.");
        cut.FindAll("#re-1").Should().BeEmpty("R3-E09 draws its editor closed");
        cut.FindAll("#cr-json").Should().BeEmpty("the cards are the source");
        BuilderKit.FocusedIds(this).Should().EndWith("ed-re-1");
    }

    // ---- Edit as JSON (Q1, R3-E10) ----

    [Fact]
    public void EditAsJsonOpen_IsTheOneSource_TheCardsARead_R3E10()
    {
        var cut = Open(Credit(MiniCexRule));
        cut.Find("#ed-re-1").Click();

        cut.Find("#cr-json-toggle").Click();

        var readout = cut.Find("#panel-credit > .credit-readout");
        readout.QuerySelector("p")!.TextContent.Should().Be("You are editing the JSON below. Close it to edit the rules, which then read it.");
        Sentence(cut, 1).Should().Be(MiniCexSentence);
        cut.FindAll("#ed-re-1, #del-re-1, #cr-add, #re-1").Should().BeEmpty("the cards stay as a read without Edit, Delete or Add");
        cut.Find("#cr-json-toggle").TextContent.Should().Be("Close Edit as JSON");
        cut.Find("#cr-json-toggle").GetAttribute("aria-controls").Should().Be("cr-json-region");

        cut.Find("#cr-json").Change(Credit(MiniCexRule.Replace("\"amount\": 1", "\"amount\": 4")));
        cut.Find("#cr-json-toggle").Click();

        Sentence(cut, 1).Should().StartWith("Counts 4 ", "closing reads the rules from the JSON");
        cut.Find("#ed-re-1").Should().NotBeNull();
    }

    // ---- A reader, and the wording-only mode (R2-E11, R2-E11b) ----

    [Fact]
    public void AReader_GetsTheSentenceAlone_NoCardNoJson_R2E11()
    {
        var reader = Editor(Credit(MiniCexRule)) with
        {
            CanWrite = false,
            WritableScopes = [],
            CreditRead = new ActivityTypeCreditReadDto(false, [MiniCexSentence])
        };
        var cut = BuilderKit.Render(this, new BuilderSender(reader));
        BuilderKit.Tab(cut, "Credit");

        cut.FindAll("#panel-credit div.credit-readout > p").Select(Text).Should().Equal(MiniCexSentence);
        cut.FindAll("#panel-credit section.detail-card, #cr-add, #cr-json-toggle, #ed-re-1").Should().BeEmpty();
    }

    [Fact]
    public void TheWordingOnlyMode_ReadsCreditsNothing_AsAReaderDoes_NoAddNoJson_R2E11b()
    {
        var msf = BuilderKit.Kgk(hasDraft: false, publishedVersion: 1, canWrite: false) with
        {
            Name = "Multi-Source Feedback (Paediatrics)",
            Key = "msf_cpsa",
            Scope = ActivityScope.Speciality,
            ScopeId = 5,
            SystemManaged = true,
            WrittenBy = "the MSF release",
            CanEditWording = true
        };
        BuilderKit.SignIn(this, WombatRoles.CollegeAdmin);
        var cut = BuilderKit.Render(this, new BuilderSender(msf));
        BuilderKit.Tab(cut, "Credit");

        cut.FindAll("#panel-credit div.credit-readout > p").Select(Text).Should().Equal(
            "Credits nothing.",
            "An activity of this type counts towards no curriculum item, and its encounter date may not be after today.");
        cut.FindAll("#cr-add, #cr-json-toggle, #panel-credit section.detail-card").Should().BeEmpty();
    }

    // ---- Publish (NEW lines) ----

    [Fact]
    public void Publish_SaysEachRuleAddedRemovedOrChanged_ByItsSentence()
    {
        var published = Credit(MiniCexRule, """{ "curriculum_item_match": { "epa_field": "epa_id" }, "amount": 1 }""");
        var draft = Credit(MiniCexRule.Replace("\"amount\": 1", "\"amount\": 2"));

        BuilderPublishWarnings.For(Schema, Schema, null, string.Empty, published, draft).Should().Equal(
            "Credit rule 1 changes from “Counts 1 towards the curriculum item for the EPA in EPA, at the level Supervision required for this encounter records” to “Counts 2 towards the curriculum item for the EPA in EPA, at the level Supervision required for this encounter records”.",
            "Credit rule 2 will be removed: Counts 1 towards the curriculum item for the EPA in EPA.");

        BuilderPublishWarnings.For(Schema, Schema, null, string.Empty, Credit(), Credit(MiniCexRule)).Should().Equal(
            $"Credit rule 1 will be added: {MiniCexSentence}");

        BuilderPublishWarnings.For(Schema, Schema, null, string.Empty, Credit(MiniCexRule), "{\n \"counts_for\": [" + MiniCexRule + "] }")
            .Should().BeEmpty("compared as parsed, never as text");
    }

    // ---- helpers ----

    private IRenderedComponent<ActivityTypeEdit> Open(string credit, string schema = Schema, IReadOnlyDictionary<int, string>? names = null)
    {
        var cut = BuilderKit.Render(this, new BuilderSender(Editor(credit, schema, names)));
        BuilderKit.Tab(cut, "Credit");
        return cut;
    }

    private static ActivityTypeEditorDto Editor(string credit, string schema = Schema, IReadOnlyDictionary<int, string>? names = null)
        => BuilderKit.Kgk(draftSchema: schema) with
        {
            DraftCreditRulesJson = credit,
            CurriculumItemNames = names ?? new Dictionary<int, string>()
        };

    private static string Credit(params string[] rules) => $$"""{ "counts_for": [{{string.Join(", ", rules)}}] }""";

    private static string Sentence(IRenderedFragment cut, int rule)
        => cut.Find($"#panel-credit section.detail-card:nth-of-type({rule}) > p").TextContent;

    private static bool SameJson(string left, string right) => JsonNode.DeepEquals(JsonNode.Parse(left), JsonNode.Parse(right));

    private static string Text(IElement element) => element.TextContent.Trim();
}
