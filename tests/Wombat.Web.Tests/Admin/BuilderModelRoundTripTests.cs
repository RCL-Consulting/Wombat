using System.Text.Json.Nodes;
using FluentAssertions;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Credit;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;
using Wombat.Web.Tests.Design;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// Flow 21 (T420, F3, build-contracts § 0.4, § 0.9): the T133 test for the builder's three models. Every seed's schema,
/// workflow and credit rules through its model and back are canonically equal to the parser's own Serialize(Parse(…)); a
/// group of conditions round-trips as rows; a three-level rule is kept as written, and so is a credit rule the editor
/// cannot show; a Who that does not parse makes the workflow unwritable.
/// </summary>
public sealed class BuilderModelRoundTripTests
{
    public static TheoryData<string> Seeds
    {
        get
        {
            var data = new TheoryData<string>();
            foreach (var directory in Directory.EnumerateDirectories(SeedsRoot()))
            {
                data.Add(Path.GetFileName(directory));
            }

            return data;
        }
    }

    private static string SeedsRoot() => Stylesheet.SolutionFile("src", "Wombat.Infrastructure", "Activities", "Seeds");

    private static string Seed(string key, string file) => File.ReadAllText(Path.Combine(SeedsRoot(), key, file));

    private static bool Same(string left, string right) => JsonNode.DeepEquals(JsonNode.Parse(left), JsonNode.Parse(right));

    [Theory]
    [MemberData(nameof(Seeds))]
    public void EverySeedsSchema_ThroughTheBuilder_IsCanonicallyUnchanged(string seed)
    {
        var raw = Seed(seed, "schema.json");

        Same(BuilderSchemaModel.Parse(raw).ToJson(), FormSchemaParser.Serialize(FormSchemaParser.Parse(raw))).Should().BeTrue(seed);
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void EverySeedsWorkflow_ThroughItsModel_IsCanonicallyUnchanged(string seed)
    {
        var raw = Seed(seed, "workflow.json");

        var json = BuilderWorkflowModel.Parse(raw).TryToJson();

        json.Should().NotBeNull();
        Same(json!, WorkflowParser.Serialize(WorkflowParser.Parse(raw))).Should().BeTrue(seed);
        Same(BuilderWorkflowModel.Parse(raw).TryToJson(indented: true)!, json!).Should().BeTrue("laid out for the page, the same JSON");
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void EverySeedsCreditRules_ThroughTheirModel_AreCanonicallyUnchanged(string seed)
    {
        var raw = Seed(seed, "credit.json");

        var json = BuilderCreditModel.Parse(raw).TryToJson();

        json.Should().NotBeNull();
        Same(json!, CreditRulesParser.Serialize(CreditRulesParser.Parse(raw))).Should().BeTrue(seed);
    }

    private const string GroupedSchema = """
        {
          "version": 1,
          "sections": [
            {
              "key": "session", "title": "Teaching session",
              "show_if": { "any_of": [ { "field": "audience", "operator": "equals", "value": "registrars" }, { "field": "topic", "operator": "is_set" } ] },
              "fields": [
                { "key": "audience", "type": "choice", "label": "Audience", "options": ["registrars", "interns"] },
                { "key": "topic", "type": "text", "label": "Topic" },
                { "key": "consultant", "type": "user", "label": "Supervising consultant",
                  "show_if": { "all_of": [ { "field": "audience", "operator": "equals", "value": "registrars" },
                                           { "any_of": [ { "field": "topic", "operator": "is_set" },
                                                         { "all_of": [ { "field": "audience", "operator": "not_equals", "value": "interns" }, { "field": "topic", "operator": "not_equals", "value": "none" } ] } ] } ] } }
              ]
            }
          ]
        }
        """;

    [Fact]
    public void AGroupOfConditions_IsRows_AndRoundTrips()
    {
        var model = BuilderSchemaModel.Parse(GroupedSchema);
        var condition = model.Sections[0].Condition;

        condition.OnlyWhen.Should().BeTrue();
        condition.Join.Should().Be(VisibilityJoin.AnyOf);
        condition.Rows.Select(row => (row.Field, row.Test, row.Value)).Should().Equal(
            ("audience", "equals", "registrars"),
            ("topic", "is_set", null));
        condition.KeptJson.Should().BeNull();

        FormSchemaParser.Parse(model.ToJson()).Sections[0].ShowIf
            .Should().Be(FormSchemaParser.Parse(GroupedSchema).Sections[0].ShowIf);
    }

    [Fact]
    public void AThreeLevelRule_IsKeptAsWritten_ThroughABuilderSave()
    {
        var model = BuilderSchemaModel.Parse(GroupedSchema);
        var kept = model.Sections[0].Fields[2].Condition;

        kept.IsKept.Should().BeTrue();
        kept.Rows.Should().BeEmpty();

        // An edit elsewhere, then the save: the kept rule is written back unchanged (the T133 trap).
        model.Sections[0].Fields[1].Label = "Topic taught";
        FormSchemaParser.Parse(model.ToJson()).Sections[0].Fields[2].ShowIf
            .Should().Be(FormSchemaParser.Parse(GroupedSchema).Sections[0].Fields[2].ShowIf);
    }

    [Fact]
    public void Always_KeepsTheRows_ButWritesNoCondition_A5()
    {
        var model = BuilderSchemaModel.Parse(GroupedSchema);
        model.Sections[0].Condition.OnlyWhen = false;

        FormSchemaParser.Parse(model.ToJson()).Sections[0].ShowIf.Should().BeNull();
        model.Sections[0].Condition.Rows.Should().HaveCount(2);
    }

    [Fact]
    public void ReplacingAKeptRule_WritesTheRows_AndAGroupOfOneIsItsCondition()
    {
        var model = BuilderSchemaModel.Parse(GroupedSchema);
        var condition = model.Sections[0].Fields[2].Condition;
        condition.KeptReplaced = true;
        condition.Rows.Add(new BuilderConditionRow { Field = "audience", Test = "equals", Value = "registrars" });

        FormSchemaParser.Parse(model.ToJson()).Sections[0].Fields[2].ShowIf
            .Should().Be(new VisibilityCondition("audience", VisibilityOperator.EqualTo, "registrars"));
    }

    [Fact]
    public void AKeptRulesJsonThatDoesNotRead_IsRefusedAtItsField()
    {
        var model = BuilderSchemaModel.Parse(GroupedSchema);
        model.Sections[0].Fields[2].Condition.KeptJson = "{\n  \"all_of\": [\n";

        var refusal = Assert.Throws<SchemaParseException>(() => model.ToJson());

        var place = Assert.Single(refusal.Places);
        place.Kind.Should().Be(RefusalKind.MalformedJson);
        place.SectionKey.Should().Be("session");
        place.FieldKeys.Should().Equal("consultant");
    }

    [Fact]
    public void AWhoThatDoesNotParse_MakesTheWorkflowUnwritable_AndIsAProblemBeforeSending()
    {
        var model = BuilderWorkflowModel.Parse(Seed("teaching_session", "workflow.json"));
        var move = model.Moves[0];
        move.WhoText = "the registrar";

        model.TryToJson().Should().BeNull();
        var problem = model.ProblemsBeforeSend().Should().ContainSingle().Subject;
        problem.InputId.Should().Be($"me-{move.Key}-who");
        problem.Message.Should().Be(ActivityTypeEditWords.EditableByGrammar);
        problem.PlaceName.Should().Be($"Workflow, move {WorkflowTransition.LabelFor(move.Key)}:");
    }

    [Fact]
    public void ABlankMoveWho_IsTheUsual()
    {
        var model = BuilderWorkflowModel.Parse(Seed("teaching_session", "workflow.json"));
        model.Moves[0].WhoText = " ";

        ActorRuleParser.Serialize(WorkflowParser.Parse(model.TryToJson()!).Transitions[0].Actor).Should().Be("subject|creator");
    }

    [Theory]
    [InlineData("""{ "curriculum_item_match": { "epa_field": "epa_id" }, "amount": 1, "minimum_level_fixed": "4" }""")]
    [InlineData("""{ "curriculum_item_match": { "curriculum_item_id": 42 }, "amount": 2 }""")]
    [InlineData("""{ "curriculum_item_match": { "curriculum_item_field": "item" }, "amount": 1 }""")]
    [InlineData("""{ "curriculum_item_match": { "epa_field": "epa_id" }, "amount": 1, "minimum_level_field": "level", "minimum_level_fixed": "3" }""")]
    public void ACreditRuleTheEditorCannotShow_IsKept_AndWrittenBackUnchanged(string directive)
    {
        var json = $$"""{ "counts_for": [ { "curriculum_item_match": { "epa_field": "epa_id" }, "amount": 1 }, {{directive}} ] }""";

        var model = BuilderCreditModel.Parse(json);
        model.Rules[0].IsKept.Should().BeFalse();
        model.Rules[1].IsKept.Should().BeTrue();

        model.Rules[0].AmountText = "2";
        var written = CreditRulesParser.Parse(model.TryToJson()!);
        written.CountsFor[0].Amount.Should().Be(2);
        written.CountsFor[1].Should().Be(CreditRulesParser.Parse(json).CountsFor[1]);
    }

    [Theory]
    [InlineData("two")]
    [InlineData("0")]
    [InlineData("")]
    public void ACountsThatIsNoWholeNumberFromOne_IsAProblemBeforeSending(string counts)
    {
        var model = BuilderCreditModel.Parse("""{ "counts_for": [ { "curriculum_item_match": { "epa_field": "epa_id" }, "amount": 1 } ] }""");
        model.Rules[0].AmountText = counts;

        var problem = model.ProblemsBeforeSend().Should().ContainSingle().Subject;
        problem.InputId.Should().Be("re-1-counts");
        problem.PlaceName.Should().Be("Credit, rule 1:");
        problem.Message.Should().Be("Write a whole number from 1.");
        problem.SummaryMessage.Should().Be("Counts must be a whole number from 1.");
    }
}
