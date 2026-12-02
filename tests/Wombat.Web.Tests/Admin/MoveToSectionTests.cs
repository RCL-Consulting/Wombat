using System.Text.Json.Nodes;
using Bunit;
using FluentAssertions;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;
using Wombat.Web.Tests.Accessibility;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// Flow 21, lane A (T420; Q6, T7, S1, S2, S22, A10; R3-B01–B03): Move to section…, the field editor's Section part.
/// </summary>
public sealed class MoveToSectionTests : TestContext
{
    /// <summary>KGK's form after Add section (R3-B01): Section 2 holding the built "New field", Supervising consultant conditioned.</summary>
    private static readonly string TwoSections = WithSection2(ConditionPartTests.Kgk.Replace(
        "\"label\": \"Supervising consultant\" }",
        "\"label\": \"Supervising consultant\", \"show_if\": { \"field\": \"audience\", \"operator\": \"equals\", \"value\": \"Registrars\" } }"));

    private static string WithSection2(string schema)
    {
        var node = JsonNode.Parse(schema)!;
        node["sections"]!.AsArray().Add(JsonNode.Parse(
            """{ "key": "section_2", "title": "Section 2", "fields": [ { "key": "field_1", "type": "text", "label": "New field" } ] }"""));
        return node.ToJsonString();
    }

    public MoveToSectionTests() => BuilderKit.SignIn(this, WombatRoles.InstitutionalAdmin);

    [Fact]
    public void R3B01_ThePartListsTheOtherSections_AndMoveWaitsForOne()
    {
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(draftSchema: TwoSections)));
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();

        var part = cut.Find("#move-row-0-5");
        part.QuerySelector("legend")!.TextContent.Should().Be("Section");
        var select = cut.Find("#move-row-0-5-to");
        select.QuerySelectorAll("option").Select(option => option.TextContent).Should().Equal("Choose a section", "Section 2");
        cut.Find("#move-row-0-5-help").TextContent.Should().Be(
            "It goes to the end of that section. Its key, label and rules stay as they are, and so does every condition, move and " +
            "setting that names it. A field with no rule of its own takes its new section's rule and condition.");
        var move = cut.Find("#move-row-0-5-move");
        move.TextContent.Should().Be("Move");
        move.GetAttribute("aria-disabled").Should().Be("true");
        move.GetAttribute("aria-describedby").Should().Be("move-row-0-5-why");
        cut.Find("#move-row-0-5-why").TextContent.Should().Be("Choose a section to move it to.");

        select.Change("1");

        cut.Find("#move-row-0-5-move").TextContent.Should().Be("Move to Section 2");
        cut.Find("#move-row-0-5-move").HasAttribute("aria-disabled").Should().BeFalse();
        IdReferences.Broken(cut).Should().BeEmpty();
        AccessibleNames.Unnamed(cut).Should().BeEmpty();
    }

    [Fact]
    public void R3B02_TheFieldLandsAtTheEnd_ItsEditorOpen_TheFocusOnItsHeading_WhichNamesTheStatus()
    {
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: TwoSections));
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();
        cut.Find("#move-row-0-5-to").Change("1");

        cut.Find("#move-row-0-5-move").Click();

        var rows = cut.FindAll("section.outline-section").ElementAt(1).QuerySelectorAll("li.field-row .field-row-label").Select(label => label.TextContent).ToList();
        rows.Should().Equal("New field", "Supervising consultant");
        cut.Find("#row-1-1").ClassList.Should().Contain("is-editing");
        var heading = cut.Find("#h4-fe-1-1");
        heading.TextContent.Should().Be("Field Supervising consultant");
        heading.GetAttribute("aria-describedby").Should().Be("st-fe-row-1-1");
        var status = cut.Find("#st-fe-row-1-1");
        status.GetAttribute("role").Should().Be("status");
        status.TextContent.Should().Be("Moved to Section 2, at its end.");
        BuilderKit.FocusedIds(this).Last().Should().Be("h4-fe-1-1");
        cut.Find("#row-1-1").TextContent.Should().NotContain("Shown when", "the open editor reads the rule; the row does not repeat it");
        cut.Find("#shown-row-1-1-read").TextContent.Should().Be("Shown when Audience is Registrars.");
        cut.Find("#row-1-1-down").HasAttribute("disabled").Should().BeTrue("it is the last field of Section 2");
        cut.Find("#move-row-1-1-to").QuerySelectorAll("option").Select(option => option.TextContent)
            .Should().Equal("Choose a section", "Teaching session");
        IdReferences.Broken(cut).Should().BeEmpty();

        // T7: the line stands until the next change.
        cut.Find("#field-label").Change("Supervising consultant (optional)");
        cut.FindAll("#st-fe-row-1-1").Should().BeEmpty();

        cut.Find("#builder-save").Click();
        var saved = FormSchemaParser.Parse(sender.Saves.Single().DraftSchemaJson);
        saved.Sections[0].Fields.Select(field => field.Key).Should().NotContain("supervisor_user_id");
        var moved = saved.Sections[1].Fields[^1];
        moved.Key.Should().Be("supervisor_user_id", "keys are global: a move changes none");
        moved.ShowIf.Should().Be(new VisibilityCondition("audience", VisibilityOperator.EqualTo, "Registrars"));
        moved.Type.Should().Be(FieldType.User);
        saved.EvidenceEpaField.Should().Be("epa_id");
        saved.ObservationDateField.Should().Be("delivered_on");
    }

    [Fact]
    public void R3B03_OneSection_SaysSo_AndOffersNoSelect()
    {
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(draftSchema: ConditionPartTests.Kgk)));
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();

        cut.Find("#move-row-0-5").TextContent.Should().Contain(
            "This form has one section, so Supervising consultant cannot move. Add a section to move it.");
        cut.FindAll("#move-row-0-5 select, #move-row-0-5 button").Should().BeEmpty();
    }

    [Fact]
    public void A10_ASectionsOnlyField_CannotMove_AndSaysWhy()
    {
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(draftSchema: TwoSections)));
        BuilderKit.Named(cut, "Edit field New field").Click();

        cut.Find("#move-row-1-0").TextContent.Should().Contain(
            "New field is the only field in Section 2, and a section needs at least one. Add another field to Section 2 first.");
        cut.FindAll("#move-row-1-0 select, #move-row-1-0 button").Should().BeEmpty();
    }

    [Fact]
    public void TheModelsMove_RefusesASectionsOnlyField_AndItsOwnSection()
    {
        var schema = BuilderSchemaModel.Parse(TwoSections);
        var only = schema.Sections[1].Fields[0];

        BuilderSchemaMoves.Move(schema, schema.Sections[1], only, schema.Sections[0]).Should().BeFalse();
        BuilderSchemaMoves.Move(schema, schema.Sections[0], schema.Sections[0].Fields[0], schema.Sections[0]).Should().BeFalse();
        schema.Sections[1].Fields.Should().ContainSingle();
    }

    [Fact]
    public void ASectionWhoseConditionReadsTheField_IsNotOffered_AndTheHelpSaysWhy()
    {
        var node = JsonNode.Parse(TwoSections)!;
        node["sections"]!.AsArray().Add(JsonNode.Parse(
            """{ "key": "section_3", "title": "Follow-up", "show_if": { "field": "supervisor_user_id", "operator": "is_set" }, "fields": [ { "key": "field_2", "type": "text", "label": "Plan" } ] }"""));
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(draftSchema: node.ToJsonString())));
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();

        cut.Find("#move-row-0-5-to").QuerySelectorAll("option").Select(option => option.TextContent)
            .Should().Equal("Choose a section", "Section 2");
        cut.Find("#move-row-0-5-help").TextContent.Should().EndWith(
            "Follow-up is not offered: its condition reads Supervising consultant, so Supervising consultant would hide it and it would never open.");

        var schema = BuilderSchemaModel.Parse(node.ToJsonString());
        var field = schema.Sections[0].Fields[5];
        BuilderSchemaMoves.Move(schema, schema.Sections[0], field, schema.Sections[2]).Should().BeFalse();
        schema.Sections[0].Fields.Should().Contain(field);
    }

    [Fact]
    public void WhenEveryOtherSectionReadsTheField_ItCannotMove_AndSaysSo()
    {
        var node = JsonNode.Parse(TwoSections)!;
        node["sections"]![1]!["show_if"] = JsonNode.Parse("""{ "field": "supervisor_user_id", "operator": "is_set" }""");
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(draftSchema: node.ToJsonString())));
        BuilderKit.Named(cut, "Edit field Supervising consultant").Click();

        cut.Find("#move-row-0-5").TextContent.Should().Contain("Supervising consultant cannot move: every other section's condition reads it.");
        cut.FindAll("#move-row-0-5 select, #move-row-0-5 button").Should().BeEmpty();
    }
}
