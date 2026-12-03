using FluentAssertions;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Credit;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// Flow 21 (T420, build-contracts § 0.2, § 0.6, § 0.8; S19, S35): each new refusal kind, as the Domain finds it, in the
/// summary under its prefix ("Form, field ‹label›:", "Workflow, state ‹label›:", "Credit, rule ‹n›:"), its words at its
/// control and on its row (one set of words), and its line going to that control.
/// </summary>
public sealed class BuilderRefusalFlow21Tests
{
    private const string Schema = """
        {
          "version": 1,
          "sections": [
            {
              "key": "session", "title": "Teaching session",
              "fields": [
                { "key": "audience", "type": "choice", "label": "Audience", "options": ["registrars", "interns"] },
                { "key": "consultant", "type": "user", "label": "Supervising consultant" },
                { "key": "level", "type": "choice", "label": "Supervision required for this encounter", "options": ["1", "2"] }
              ]
            }
          ]
        }
        """;

    private const string Workflow = """
        { "version": 1, "initial_state": "draft",
          "states": [ { "key": "draft", "label": "Draft" }, { "key": "logged", "label": "Logged", "terminal": true }, { "key": "cancelled", "label": "Cancelled", "terminal": true } ],
          "transitions": [
            { "key": "log", "from": "draft", "to": "logged", "actor": "subject" },
            { "key": "cancel", "from": "draft", "to": "cancelled", "actor": "subject" } ] }
        """;

    private static (BuilderRefusal Refusal, BuilderSchemaModel Model) Refuse(Action<ActivityType> save, string schema = Schema)
    {
        var type = new ActivityType { Key = "kgk_teaching_log", Name = "KGK Teaching Session Log", OwnerUserId = "owner" };
        var exception = Assert.Throws<ActivityTypeDraftRefusedException>(() => save(type));
        var model = BuilderSchemaModel.Parse(schema);
        var refusal = new BuilderRefusal(ActivityTypeEditWords.NothingWasSaved);
        refusal.AddPlaces(exception.Places, model, Workflow, null);
        return (refusal, model);
    }

    private static void Save(ActivityType type, string schema = Schema, string workflow = Workflow, string credit = """{ "counts_for": [] }""")
        => type.SaveDraft(schema, workflow, credit, "[]", "owner");

    [Fact]
    public void RefusalOne_AConditionNamingNoField_IsAtItsFieldSelect()
    {
        var schema = Schema.Replace(
            "\"label\": \"Supervising consultant\" }",
            "\"label\": \"Supervising consultant\", \"show_if\": { \"field\": \"role\", \"operator\": \"is_set\" } }");
        var (refusal, model) = Refuse(type => Save(type, schema), schema);

        var line = refusal.Lines.Should().ContainSingle().Subject;
        line.Text.Should().Be("Form, field Supervising consultant: Its condition names 'role', which is not a field of this form.");
        line.GoTo.InputId.Should().Be("cond-row-0-1-1-field");
        line.GoTo.Field.Should().BeSameAs(model.Sections[0].Fields[1]);
        line.GoTo.ConditionNumber.Should().Be(1);
        const string words = "Its condition names 'role', which is not a field of this form. Choose another field, or remove the condition.";
        refusal.WordsAt("cond-row-0-1-1-field").Should().Be(words);
        refusal.RowWords("row-0-1").Should().Be(words);
        refusal.Fields[model.Sections[0].Fields[1]].Should().Be(words);
    }

    [Fact]
    public void RefusalTwo_ATestTheTypeDoesNotTake_IsAtItsTestSelect()
    {
        var schema = Schema.Replace(
            "\"label\": \"Supervising consultant\" }",
            "\"label\": \"Supervising consultant\", \"show_if\": { \"field\": \"audience\", \"operator\": \"greater_than\", \"value\": \"3\" } }");
        var (refusal, _) = Refuse(type => Save(type, schema), schema);

        refusal.Lines.Single().GoTo.InputId.Should().Be("cond-row-0-1-1-test");
        refusal.WordsAt("cond-row-0-1-1-test").Should().Be("Audience is a Choice field, so it cannot be more or less than a number. Choose another test.");
    }

    [Fact]
    public void AnEmptyGroupOnASection_IsAtItsShownPart_UnderTheSectionsPrefix()
    {
        var schema = Schema.Replace("\"title\": \"Teaching session\",", "\"title\": \"Teaching session\", \"show_if\": { \"all_of\": [] },");
        var (refusal, model) = Refuse(type => Save(type, schema), Schema);

        var line = refusal.Lines.Single();
        line.Text.Should().Be("Form, section Teaching session: Its condition has an empty group. Remove the group, or put a condition in it.");
        line.GoTo.Section.Should().BeSameAs(model.Sections[0]);
        line.GoTo.InputId.Should().Be("shown-sec-0");
    }

    /// <summary>The § 0 review: a Checkbox compared with anything but true or false, at the condition's Value.</summary>
    [Fact]
    public void ACheckboxComparedWithAWord_IsAtItsValue()
    {
        var schema = Schema
            .Replace("{ \"key\": \"level\"", "{ \"key\": \"agreed\", \"type\": \"checkbox\", \"label\": \"Agreed\" }, { \"key\": \"level\"")
            .Replace("\"label\": \"Supervising consultant\" }",
                "\"label\": \"Supervising consultant\", \"show_if\": { \"field\": \"agreed\", \"operator\": \"equals\", \"value\": \"yes\" } }");
        var (refusal, _) = Refuse(type => Save(type, schema), schema);

        refusal.Lines.Single().GoTo.InputId.Should().Be("cond-row-0-1-1-value");
        refusal.WordsAt("cond-row-0-1-1-value").Should().Be("Agreed is a Checkbox: choose ticked or unticked.");
        ActivityTypeEditWords.CheckboxTest(ticked: true).Should().Be("is ticked");
    }

    [Fact]
    public void RefusalThree_FieldsRequiredNamingNoField_IsAtItsCheckbox()
    {
        var (refusal, _) = Refuse(type => Save(type, workflow: Workflow.Replace("\"actor\": \"subject\" },", "\"actor\": \"subject\", \"requires_fields\": [\"objectives\"] },")));

        var line = refusal.Lines.Single();
        line.Text.Should().Be("Workflow, move Log: Fields required names 'objectives', which is not a field of this form.");
        line.GoTo.Should().Match<BuilderGoTo>(goTo => goTo.MoveKey == "log" && goTo.InputId == "me-log-req-objectives" && goTo.Json);
        const string words = "Log requires 'objectives', which is not a field of this form. Untick it, or add the field back.";
        refusal.WordsAt("me-log-req-objectives").Should().Be(words);
        refusal.RowWords("me-log").Should().Be(words);
    }

    [Fact]
    public void RefusalFour_AMoveToAnUndeclaredState_IsAtItsTo()
    {
        var workflow = Workflow.Replace(", { \"key\": \"cancelled\", \"label\": \"Cancelled\", \"terminal\": true }", string.Empty);
        var type = new ActivityType { Key = "k", Name = "K", OwnerUserId = "owner" };
        var exception = Assert.Throws<ActivityTypeDraftRefusedException>(() => Save(type, workflow: workflow));
        var refusal = new BuilderRefusal(ActivityTypeEditWords.NothingWasSaved);
        refusal.AddPlaces(exception.Places, BuilderSchemaModel.Parse(Schema), workflow, null);

        var line = refusal.Lines.Single();
        // T427: the builder's words in the summary too (no saved read here names the state, so its key stands for it).
        line.Text.Should().Be("Workflow, move Cancel: Cancel moves to 'cancelled', which is not a state of this workflow. Add the state, or change where Cancel goes.");
        line.GoTo.InputId.Should().Be("me-cancel-to");
        refusal.WordsAt("me-cancel-to").Should().Be("Cancel moves to 'cancelled', which is not a state of this workflow. Add the state, or change where Cancel goes.");
    }

    [Fact]
    public void RefusalFive_AnUnreachableState_IsInItsRow_TheLineToItsEdit()
    {
        const string workflow = """
            { "version": 1, "initial_state": "draft",
              "states": [ { "key": "draft", "label": "Draft" }, { "key": "logged", "label": "Logged", "terminal": true }, { "key": "cancelled", "label": "Cancelled", "terminal": true } ],
              "transitions": [ { "key": "log", "from": "draft", "to": "logged", "actor": "subject" } ] }
            """;
        var type = new ActivityType { Key = "k", Name = "K", OwnerUserId = "owner" };
        var exception = Assert.Throws<ActivityTypeDraftRefusedException>(() => Save(type, workflow: workflow));
        var refusal = new BuilderRefusal(ActivityTypeEditWords.NothingWasSaved);
        refusal.AddPlaces(exception.Places, BuilderSchemaModel.Parse(Schema), workflow, null);

        var line = refusal.Lines.Single();
        line.Text.Should().Be("Workflow, state Cancelled: Workflow contains unreachable states: cancelled.");
        line.GoTo.Should().Match<BuilderGoTo>(goTo => goTo.StateKey == "cancelled" && goTo.InputId == "ed-se-cancelled");
        refusal.RowWords("se-cancelled").Should().Be("No move reaches Cancelled from Draft, where a new one starts. Add a move to it, or delete it.");
    }

    [Fact]
    public void RefusalTen_AMoveFromAFinalState_IsAtItsTickedFrom_OneLineAMove_T14()
    {
        var workflow = Workflow.Replace("{ \"key\": \"draft\", \"label\": \"Draft\" }", "{ \"key\": \"draft\", \"label\": \"Draft\", \"terminal\": true }");
        var type = new ActivityType { Key = "k", Name = "K", OwnerUserId = "owner" };
        var exception = Assert.Throws<ActivityTypeDraftRefusedException>(() => Save(type, workflow: workflow));
        var refusal = new BuilderRefusal(ActivityTypeEditWords.NothingWasSaved);
        refusal.AddPlaces(exception.Places, BuilderSchemaModel.Parse(Schema), workflow, null);

        refusal.Lines.Select(line => line.Text).Should().Equal(
            "Workflow, move Log: Log moves on from Draft, which is a final state. Nothing moves on from a final state.",
            "Workflow, move Cancel: Cancel moves on from Draft, which is a final state. Nothing moves on from a final state.");
        refusal.CountOn(BuilderTab.Workflow).Should().Be(2);
        refusal.WordsAt("me-log-from-draft").Should().Be("Draft is final, so Log cannot move on from it. Untick Draft, or make it not final.");
        refusal.RowWords("me-cancel").Should().Be("Draft is final, so Cancel cannot move on from it. Untick Draft, or make it not final.");
    }

    [Fact]
    public void A3_TwoMovesWithOneKey_AreBothRefused_TheLineToTheSecondsKey()
    {
        var workflow = Workflow.Replace("\"key\": \"cancel\"", "\"key\": \"log\"");
        var type = new ActivityType { Key = "k", Name = "K", OwnerUserId = "owner" };
        var exception = Assert.Throws<ActivityTypeDraftRefusedException>(() => Save(type, workflow: workflow));
        var refusal = new BuilderRefusal(ActivityTypeEditWords.NothingWasSaved);
        refusal.AddPlaces(exception.Places, BuilderSchemaModel.Parse(Schema), workflow, null);

        var line = refusal.Lines.Single(candidate => candidate.Text.Contains("is used by", StringComparison.Ordinal));
        line.Text.Should().Be("Workflow, move Log: Move key 'log' is used by 2 moves; give each move its own key.");
        line.GoTo.InputId.Should().Be("me-log-2-key");
        line.GoTo.Holder.Should().Be(2);
        const string words = "Key 'log' is also the key of another move. Give each move its own key.";
        refusal.WordsAt("me-log-key").Should().Be(words);
        refusal.WordsAt("me-log-2-key").Should().Be(words);
        refusal.RowWords("me-log").Should().Be(words);
        refusal.RowWords("me-log-2").Should().Be(words);
    }

    [Fact]
    public void S8_ABlankStateKey_IsByItsRow()
    {
        var workflow = Workflow.Replace("{ \"key\": \"cancelled\", \"label\": \"Cancelled\", \"terminal\": true }", "{ \"key\": \"\", \"label\": \"New state\" }")
            .Replace("\"to\": \"cancelled\"", "\"to\": \"logged\"");
        var type = new ActivityType { Key = "k", Name = "K", OwnerUserId = "owner" };
        var exception = Assert.Throws<ActivityTypeDraftRefusedException>(() => Save(type, workflow: workflow));
        var refusal = new BuilderRefusal(ActivityTypeEditWords.NothingWasSaved);
        refusal.AddPlaces(exception.Places, BuilderSchemaModel.Parse(Schema), workflow, null);

        var line = refusal.Lines.Single();
        line.Text.Should().Be("Workflow, state in row 3: It has no key.");
        line.GoTo.InputId.Should().Be("se-row-3-key");
        refusal.WordsAt("se-row-3-key").Should().Be("Give this state a key.");
    }

    [Fact]
    public void AMovesUnknownRole_IsAtItsWho()
    {
        var (refusal, _) = Refuse(type => Save(type, workflow: Workflow.Replace("\"key\": \"log\", \"from\": \"draft\", \"to\": \"logged\", \"actor\": \"subject\"", "\"key\": \"log\", \"from\": \"draft\", \"to\": \"logged\", \"actor\": \"role:Registrar\"")));

        var line = refusal.Lines.Single();
        line.Text.Should().Be("Workflow, move Log: Transition 'log' actor names the role 'Registrar', which Wombat does not hold.");
        line.GoTo.InputId.Should().Be("me-log-who");
        refusal.WordsAt("me-log-who").Should().Be("Wombat has no role called 'Registrar'.");
    }

    [Fact]
    public void RefusalSeven_ALevelFromAChoiceField_IsAtLevelFrom_UnderCreditRuleN_T13()
    {
        var (refusal, _) = Refuse(type => Save(type, credit: """{ "counts_for": [ { "curriculum_item_match": { "curriculum_item_id": 4 }, "amount": 1, "minimum_level_field": "level" } ] }"""));

        var line = refusal.Lines.Single();
        line.Text.Should().Be("Credit, rule 1: Rule 1 takes its level from Supervision required for this encounter, which is a Choice field. A level comes from a Scale field.");
        line.GoTo.Should().Match<BuilderGoTo>(goTo => goTo.RuleNumber == 1 && goTo.InputId == "re-1-level");
        refusal.WordsAt("re-1-level").Should().Be("Supervision required for this encounter is a Choice field. Choose a Scale field, or No level.");
        refusal.RowWords("re-1").Should().NotBeNull();
    }

    [Fact]
    public void S6_ACountsBelowOne_IsAtCounts()
    {
        var (refusal, _) = Refuse(type => Save(type, credit: """{ "counts_for": [ { "curriculum_item_match": { "curriculum_item_id": 4 }, "amount": 0 } ] }"""));

        refusal.Lines.Single().Text.Should().Be("Credit, rule 1: Counts must be a whole number from 1.");
        refusal.WordsAt("re-1-counts").Should().Be("Write a whole number from 1.");
    }

    [Fact]
    public void S6_ACountsTheModelRefusesBeforeSending_ReadsTheSummarysSentence_AndTheControlsWords()
    {
        var model = BuilderCreditModel.Parse("""{ "counts_for": [ { "curriculum_item_match": { "epa_field": "epa_id" }, "amount": 1 } ] }""");
        model.Rules[0].AmountText = "two";
        var refusal = new BuilderRefusal(ActivityTypeEditWords.NothingWasSaved);

        foreach (var problem in model.ProblemsBeforeSend())
        {
            refusal.AddPageProblem(BuilderTab.Credit, problem, BuilderIds.Rule(1));
        }

        refusal.Lines.Single().Text.Should().Be("Credit, rule 1: Counts must be a whole number from 1.");
        refusal.WordsAt("re-1-counts").Should().Be("Write a whole number from 1.");
        refusal.RowWords("re-1").Should().Be("Write a whole number from 1.");
    }

    [Fact]
    public void APageProblem_IsItsWordsAtItsControl_AndALine()
    {
        var refusal = new BuilderRefusal(ActivityTypeEditWords.NothingWasSaved);

        refusal.AddPageProblem(BuilderTab.Workflow, new BuilderPageProblem("me-log-who", "Workflow, move Log:", "Words."), "me-log");

        refusal.Lines.Single().Text.Should().Be("Workflow, move Log: Words.");
        refusal.Lines.Single().GoTo.InputId.Should().Be("me-log-who");
        refusal.WordsAt("me-log-who").Should().Be("Words.");
        refusal.RowWords("me-log").Should().Be("Words.");
    }

    [Fact]
    public void ThePrefixesAndTheSharedWords()
    {
        ActivityTypeEditWords.RulePrefix(2).Should().Be("Credit, rule 2:");
        ActivityTypeEditWords.StatePrefix("Cancelled").Should().Be("Workflow, state Cancelled:");
        ActivityTypeEditWords.WorkflowRowPrefix(state: false, 3).Should().Be("Workflow, move in row 3:");
        ActivityTypeEditWords.KeptAsWritten("minimum_level_fixed").Should().Be("Kept as written: minimum_level_fixed.");
        ActivityTypeEditWords.JoinAnd(["A"]).Should().Be("A");
        ActivityTypeEditWords.JoinAnd(["A", "B"]).Should().Be("A and B");
        ActivityTypeEditWords.JoinAnd(["A", "B", "C"]).Should().Be("A, B and C");
        ActivityTypeEditWords.ToolHelp.Should().NotContain("T179", "N19");
        ActivityTypeEditWords.ConditionTooDeep.Should().Be(FormSchemaParser.ShowIfTooDeep);
    }
}
