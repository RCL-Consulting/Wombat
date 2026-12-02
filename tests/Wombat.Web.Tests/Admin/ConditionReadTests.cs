using System.Text.Json.Nodes;
using FluentAssertions;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Activities.Schema;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// Flow 21, lane A (T420; Q3, Q4, Q17, Q20, S38, M10): a condition in words, the preview's hidden line, and the Form's
/// Publish lines (Q16, S1, S11, M2).
/// </summary>
public sealed class ConditionReadTests
{
    private const string Qi = """
        { "version": 1, "rated_level_field": "level", "sections": [
          { "key": "project", "title": "Project", "fields": [
            { "key": "complication", "type": "choice", "label": "Complication", "options": [{ "value": "none", "label": "None" }, { "value": "minor", "label": "Minor" }] },
            { "key": "level", "type": "scale", "label": "Supervision" } ] },
          { "key": "pdsa_1", "title": "PDSA cycle 1", "fields": [ { "key": "pdsa_1_act", "type": "longtext", "label": "Act" } ] },
          { "key": "pdsa_2", "title": "PDSA cycle 2", "fields": [ { "key": "pdsa_2_act", "type": "longtext", "label": "Act" } ] },
          { "key": "close", "title": "Close out", "fields": [ { "key": "reflection", "type": "longtext", "label": "Reflection" } ] } ] }
        """;

    private static ConditionFields Fields(string schema = Qi) => ConditionFields.Of(BuilderSchemaModel.Parse(schema));

    [Fact]
    public void Q17_AnIsNot_ReadsOrIsBlank_AndAChoiceReadsItsOptionLabel()
        => BuilderConditionWords.Leaf(new VisibilityCondition("complication", VisibilityOperator.NotEqualTo, "none"), Fields())
            .Should().Be("Complication is not None, or is blank");

    [Fact]
    public void Q20_ASharedLabel_ReadsItsSectionInBrackets_AnUnsharedOneDoesNot()
    {
        BuilderConditionWords.Leaf(new VisibilityCondition("pdsa_1_act", VisibilityOperator.IsSet, null), Fields())
            .Should().Be("Act (PDSA cycle 1) is filled in");
        BuilderConditionWords.Leaf(new VisibilityCondition("reflection", VisibilityOperator.IsNotSet, null), Fields())
            .Should().Be("Reflection is not filled in");
    }

    [Fact]
    public void ANumberTest_AndAFieldTheFormDoesNotHold_ReadAsWritten()
    {
        BuilderConditionWords.Leaf(new VisibilityCondition("level", VisibilityOperator.LessThan, "3"), Fields())
            .Should().Be("Supervision is less than 3");
        BuilderConditionWords.Leaf(new VisibilityCondition("audience", VisibilityOperator.EqualTo, "Registrars"), Fields())
            .Should().Be("audience is Registrars");
    }

    [Fact]
    public void AMultiChoice_ReadsIncludes()
    {
        const string schema = """{ "version": 1, "sections": [ { "key": "s", "title": "S", "fields": [ { "key": "m", "type": "multichoice", "label": "Settings", "options": [{ "value": "ward", "label": "Ward" }, { "value": "clinic", "label": "Clinic" }] } ] } ] }""";
        BuilderConditionWords.Leaf(new VisibilityCondition("m", VisibilityOperator.EqualTo, "ward"), Fields(schema)).Should().Be("Settings includes Ward");
        BuilderConditionWords.Leaf(new VisibilityCondition("m", VisibilityOperator.NotEqualTo, "ward"), Fields(schema))
            .Should().Be("Settings does not include Ward, or is blank");
    }

    [Fact]
    public void AGroup_ReadsItsJoin_EachConditionSeparatedBySemicolons()
    {
        var model = new BuilderConditionModel
        {
            OnlyWhen = true,
            Join = VisibilityJoin.AnyOf,
            Rows =
            [
                new BuilderConditionRow { Field = "complication", Test = "equals", Value = "minor" },
                new BuilderConditionRow { Field = "pdsa_1_act", Test = "is_set" }
            ]
        };

        BuilderConditionWords.RowRead(model, Fields(), "reflection").Should().Be("Shown when any of: Complication is Minor; Act (PDSA cycle 1) is filled in.");
        model.OnlyWhen = false;
        BuilderConditionWords.RowRead(model, Fields(), "reflection").Should().BeNull("Always reads nothing on the row");
        BuilderConditionWords.EditorRead(model, Fields(), "reflection").Should().Be("Shown always.");
    }

    [Fact]
    public void AKeptRule_ReadsItsLevelsOnTheRow()
    {
        var rule = """{ "all_of": [ { "field": "reflection", "operator": "is_set" }, { "any_of": [ { "field": "pdsa_1_act", "operator": "is_set" }, { "field": "pdsa_2_act", "operator": "is_set" } ] } ] }""";
        var model = BuilderConditionModel.From(FormSchemaParser.ParseVisibilityRule(rule, "x"));

        model.IsKept.Should().BeTrue();
        BuilderConditionWords.RowRead(model, Fields(), "x").Should().Be("Shown by a rule kept as written: two levels deep.");
    }

    [Fact]
    public void AnEpaValue_ReadsItsCode()
    {
        const string schema = """{ "version": 1, "sections": [ { "key": "s", "title": "S", "fields": [ { "key": "epa_id", "type": "epa", "label": "EPA" } ] } ] }""";
        var fields = ConditionFields.Of(BuilderSchemaModel.Parse(schema), [new ActivityCatalogueOption("15", "PAED-015 — Recognising the sick child")]);

        BuilderConditionWords.Leaf(new VisibilityCondition("epa_id", VisibilityOperator.EqualTo, "15"), fields).Should().Be("EPA is PAED-015");
    }

    // ---- the preview's hidden line (T3, A9, S38) ----

    [Fact]
    public void S38_TheHiddenLine_JoinsAAndB_SectionsByTitle_TheirFieldsNotRepeated()
    {
        var node = JsonNode.Parse(Qi)!;
        node["sections"]![1]!["fields"]![0]!["show_if"] = JsonNode.Parse("""{ "field": "complication", "operator": "is_set" }""");
        node["sections"]![2]!["show_if"] = JsonNode.Parse("""{ "field": "complication", "operator": "equals", "value": "minor" }""");
        node["sections"]![2]!["fields"]![0]!["show_if"] = JsonNode.Parse("""{ "field": "complication", "operator": "is_set" }""");
        node["sections"]![3]!["fields"]![0]!["show_if"] = JsonNode.Parse("""{ "field": "complication", "operator": "not_equals", "value": "none" }""");
        var schema = BuilderSchemaModel.Parse(node.ToJsonString());

        PreviewHidden.Labels(schema, "{}").Should().Equal("Act (PDSA cycle 1)", "PDSA cycle 2");
        BuilderConditionWords.HiddenNow(PreviewHidden.Labels(schema, "{}")).Should().Be("Hidden now by its condition: Act (PDSA cycle 1) and PDSA cycle 2.");
        PreviewHidden.Labels(schema, """{ "complication": "none" }""").Should().Equal("PDSA cycle 2", "Reflection");
        PreviewHidden.Labels(schema, """{ "complication": "minor" }""").Should().BeEmpty();
        BuilderConditionWords.HiddenNow(["A", "B", "C"]).Should().Be("Hidden now by its condition: A, B and C.");
    }

    // ---- Publish (Q16, S1, S11, M2; R3-B04, R3-G02) ----

    private const string Published = """
        { "version": 1, "sections": [
          { "key": "session", "title": "Teaching session", "fields": [
            { "key": "audience", "type": "choice", "label": "Audience", "options": ["Interns", "Registrars"] },
            { "key": "supervisor_user_id", "type": "user", "label": "Supervising consultant",
              "show_if": { "field": "audience", "operator": "equals", "value": "Registrars" } } ] },
          { "key": "section_2", "title": "Section 2", "fields": [ { "key": "field_1", "type": "text", "label": "New field" } ] } ] }
        """;

    private static string Draft(Action<JsonNode> change)
    {
        var node = JsonNode.Parse(Published)!;
        change(node);
        return node.ToJsonString();
    }

    private static IReadOnlyList<string> Warnings(string draft, string published = Published)
        => BuilderPublishWarnings.For(published, draft, null, string.Empty, null, string.Empty);

    private static void MoveConsultant(JsonNode node)
    {
        var field = node["sections"]![0]!["fields"]![1]!;
        node["sections"]![0]!["fields"]!.AsArray().Remove(field);
        node["sections"]![1]!["fields"]!.AsArray().Add(field);
    }

    [Fact]
    public void Q16_AMovedField_IsNamedMoving_NeverRemoved()
    {
        var draft = Draft(MoveConsultant);

        Warnings(draft).Should().Equal("Field 'Supervising consultant' moves from 'Teaching session' to 'Section 2'.");
        BuilderPublishWarnings.RemovedFieldLabels(Published, draft).Should().BeEmpty();
    }

    [Fact]
    public void R3G02_AChangedCondition_IsReadByLabel_AfterTheMove()
    {
        var draft = Draft(node =>
        {
            MoveConsultant(node);
            node["sections"]![1]!["fields"]![1]!["show_if"] = JsonNode.Parse(
                """{ "any_of": [ { "field": "audience", "operator": "equals", "value": "Registrars" }, { "field": "audience", "operator": "equals", "value": "Interns" } ] }""");
        });

        Warnings(draft).Should().Equal(
            "Field 'Supervising consultant' moves from 'Teaching session' to 'Section 2'.",
            "Field 'Supervising consultant' will be shown only when any of: Audience is Registrars; Audience is Interns.");
    }

    [Fact]
    public void ARemovedCondition_AndASectionsNewOne_AreSaid()
    {
        var draft = Draft(node =>
        {
            node["sections"]![0]!["fields"]![1]!.AsObject().Remove("show_if");
            node["sections"]![1]!["show_if"] = JsonNode.Parse("""{ "field": "audience", "operator": "not_equals", "value": "Interns" }""");
        });

        Warnings(draft).Should().Equal(
            "Field 'Supervising consultant' will always be shown.",
            "Section 'Section 2' will be shown only when Audience is not Interns, or is blank.");
    }

    [Fact]
    public void S1_AFieldWithNoRuleOfItsOwn_MovingIntoAConditionedSection_IsToldItFollowsIt()
    {
        var draft = Draft(node =>
        {
            var field = node["sections"]![0]!["fields"]![0]!;
            node["sections"]![0]!["fields"]!.AsArray().Remove(field);
            node["sections"]![1]!["fields"]!.AsArray().Add(field);
            node["sections"]![1]!["show_if"] = JsonNode.Parse("""{ "field": "field_1", "operator": "is_set" }""");
            node["sections"]![1]!["editable_by"] = "role:Assessor";
        });

        Warnings(draft).Should().Contain(
            "Field 'Audience' moves from 'Teaching session' to 'Section 2'.",
            "Field 'Audience' moves into 'Section 2', whose rule and condition it now follows.");
    }

    [Fact]
    public void S11_TheRatingFieldNewlyConditioned_IsWarned()
    {
        const string published = """
            { "version": 1, "rated_level_field": "level", "sections": [ { "key": "s", "title": "Entrustment", "fields": [
              { "key": "complexity", "type": "choice", "label": "Case complexity", "options": ["low", "high"] },
              { "key": "level", "type": "scale", "label": "Supervision required for this encounter" } ] } ] }
            """;
        var draft = published.Replace(
            "\"label\": \"Supervision required for this encounter\" }",
            "\"label\": \"Supervision required for this encounter\", \"show_if\": { \"field\": \"complexity\", \"operator\": \"equals\", \"value\": \"high\" } }");

        Warnings(draft, published).Should().Contain(
            "Field 'Supervision required for this encounter' is the form's rating field, and its condition can now hide it: an activity may be completed without it.");
        Warnings(draft, draft).Should().BeEmpty("already conditioned when published");
    }

    [Fact]
    public void ASectionKeyRenamed_IsNoMoveOfItsFields()
    {
        var draft = Draft(node => node["sections"]![0]!["key"] = "teaching");

        Warnings(draft).Should().NotContain(line => line.Contains("moves from", StringComparison.Ordinal));
        Warnings(draft).Should().NotContain(line => line.StartsWith("Section ", StringComparison.Ordinal) && line.EndsWith("will be removed.", StringComparison.Ordinal),
            "a renamed key is matched by position, so the section is not removed");

        var movedToo = Draft(node =>
        {
            node["sections"]![0]!["key"] = "teaching";
            MoveConsultant(node);
        });
        Warnings(movedToo).Should().Contain("Field 'Supervising consultant' moves from 'Teaching session' to 'Section 2'.");
        Warnings(movedToo).Should().ContainSingle(line => line.Contains("moves from", StringComparison.Ordinal));
    }
}
