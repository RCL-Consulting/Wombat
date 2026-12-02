using Bunit;
using FluentAssertions;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// T421 and the T133 trap: the builder carries <c>show_if</c> as three strings, so a save must write the operator by its
/// canonical name and keep every condition it was handed; an operator outside the closed set is refused at the save, at
/// the section or field that holds it.
/// </summary>
public sealed class BuilderShowIfTests : TestContext
{
    private static readonly string ConditionedSchema = BuilderKit.KgkSchema
        .Replace(
            "\"title\": \"Teaching session\",",
            "\"title\": \"Teaching session\", \"show_if\": { \"field\": \"topic\", \"operator\": \"is_set\" },")
        .Replace(
            "\"label\": \"Learning objectives\", \"required\": true }",
            "\"label\": \"Learning objectives\", \"required\": true, \"show_if\": { \"field\": \"audience\", \"operator\": \"not_equals\", \"value\": \"Interns\" } }");

    public BuilderShowIfTests() => BuilderKit.SignIn(this, WombatRoles.InstitutionalAdmin);

    [Theory]
    [InlineData("equals", "yes")]
    [InlineData("not_equals", "none")]
    [InlineData("is_set", null)]
    [InlineData("is_not_set", null)]
    [InlineData("greater_than", "7")]
    [InlineData("less_than", "2.5")]
    public void EveryOperator_SurvivesTheBuilderRoundTrip_UnderItsCanonicalName(string @operator, string? value)
    {
        var condition = value is null
            ? $$"""{ "field": "topic", "operator": "{{@operator}}" }"""
            : $$"""{ "field": "topic", "operator": "{{@operator}}", "value": "{{value}}" }""";
        var schema = BuilderKit.KgkSchema
            .Replace("\"title\": \"Teaching session\",", $"\"title\": \"Teaching session\", \"show_if\": {condition},")
            .Replace("\"label\": \"Learning objectives\", \"required\": true }", $"\"label\": \"Learning objectives\", \"required\": true, \"show_if\": {condition} }}");

        var model = BuilderSchemaModel.Parse(schema);
        model.Sections[0].ShowIfOperator.Should().Be(@operator);

        var saved = FormSchemaParser.Parse(model.ToJson());
        var expected = new VisibilityCondition("topic", ShowIfOperator(@operator), value);
        saved.Sections[0].ShowIf.Should().Be(expected);
        saved.Sections[0].Fields.Single(field => field.Key == "objectives").ShowIf.Should().Be(expected);
    }

    [Fact]
    public void AnOperatorOutsideTheSet_RefusesTheBuildersJson_AtItsField()
    {
        var model = BuilderSchemaModel.Parse(ConditionedSchema);
        model.Sections[0].Fields.Single(field => field.Key == "objectives").ShowIfOperator = "neq";

        var exception = Assert.Throws<SchemaParseException>(() => model.ToJson());

        var place = Assert.Single(exception.Places);
        place.Kind.Should().Be(RefusalKind.InvalidShowIf);
        place.SectionKey.Should().Be("session");
        place.FieldKeys.Should().Equal("objectives");
        place.UnknownOperator.Should().Be("neq");
    }

    [Fact]
    public void ASaveThatTouchesNoCondition_KeepsBoth_Canonical()
    {
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: ConditionedSchema));
        var cut = BuilderKit.Render(this, sender);

        BuilderKit.Named(cut, "Edit field Topic").Click();
        cut.Find("#field-label").Change("Topic taught");
        BuilderKit.Button(cut, "Save draft").Click();

        var saved = FormSchemaParser.Parse(sender.Saves.Should().ContainSingle().Subject.DraftSchemaJson);
        saved.Sections[0].ShowIf.Should().Be(new VisibilityCondition("topic", VisibilityOperator.IsSet, null));
        saved.Sections[0].Fields.Single(field => field.Key == "objectives").ShowIf
            .Should().Be(new VisibilityCondition("audience", VisibilityOperator.NotEqualTo, "Interns"));
        sender.Saves.Single().DraftSchemaJson.Should().Contain("\"operator\":\"is_set\"").And.Contain("\"operator\":\"not_equals\"");
    }

    [Fact]
    public void TheSavesRefusalOfAStoredUnknownOperator_IsWordedAtTheFieldsRow()
    {
        // The refusal the server's parse gives a stored draft whose condition names an operator outside the set.
        var refusal = Assert.Throws<SchemaParseException>(() => FormSchemaParser.Parse(
            ConditionedSchema.Replace("\"operator\": \"not_equals\"", "\"operator\": \"neq\"")));
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: ConditionedSchema)) { SaveRefusal = refusal };
        var cut = BuilderKit.Render(this, sender);

        BuilderKit.Button(cut, "Save draft").Click();

        const string words =
            "Shown only when: 'neq' is not a condition Wombat knows. " +
            "Use one of: equals, not_equals, is_set, is_not_set, greater_than, less_than.";
        cut.Find("#refusal-summary li").TextContent.Trim().Should().Be($"Form, field Learning objectives: {words}");
        cut.FindAll(".field-row.is-refused .validation-message").Should().ContainSingle()
            .Which.TextContent.Should().Be(words);
    }

    [Fact]
    public void TheSavesRefusalOfASectionsCondition_IsWordedAtTheSectionsHead()
    {
        var refusal = Assert.Throws<SchemaParseException>(() => FormSchemaParser.Parse(
            ConditionedSchema.Replace("\"operator\": \"is_set\"", "\"operator\": \"exists\"")));
        var sender = new BuilderSender(BuilderKit.Kgk(draftSchema: ConditionedSchema)) { SaveRefusal = refusal };
        var cut = BuilderKit.Render(this, sender);

        BuilderKit.Button(cut, "Save draft").Click();

        cut.Find("#refusal-summary li").TextContent.Trim()
            .Should().StartWith("Form, section Teaching session: Shown only when: 'exists' is not a condition Wombat knows.");
        cut.Find(".outline-section-head.is-refused").TextContent.Should().Contain("'exists' is not a condition Wombat knows.");
    }

    private static VisibilityOperator ShowIfOperator(string name)
    {
        ShowIf.TryParseOperator(name, out var parsed).Should().BeTrue();
        return parsed;
    }
}
