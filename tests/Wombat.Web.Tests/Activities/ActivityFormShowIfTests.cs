using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Features.Activities.Services;
using Wombat.Web.Components.Shared.Activities;

namespace Wombat.Web.Tests.Activities;

/// <summary>
/// T421, the form's path: <c>ActivityForm</c> shows a conditioned field or section exactly when the server's evaluator
/// would, for every operator, on a set, an unset, a numeric and a non-numeric value. The same table as
/// <c>ShowIfTests</c> (Domain) and <c>SchemaValidatorShowIfTests</c> (the server's path). A chain is read as the save
/// settles it (T425).
/// </summary>
public sealed class ActivityFormShowIfTests : TestContext
{
    public ActivityFormShowIfTests()
    {
        this.AddTestAuthorization().SetAuthorized("trainee@test");
        Services.AddSingleton<IActivityReferenceDataService, StubActivityReferenceDataService>();
    }

    public static TheoryData<string, string?, string, bool> Cases => new()
    {
        { "equals", "advanced", """{ "kind": "advanced" }""", true },
        { "equals", "advanced", """{ "kind": "basic" }""", false },
        { "equals", "advanced", "{}", false },
        { "not_equals", "none", """{ "kind": "none" }""", false },
        { "not_equals", "none", """{ "kind": "bleeding" }""", true },
        { "not_equals", "none", "{}", true },
        { "is_set", null, """{ "kind": "x" }""", true },
        { "is_set", null, "{}", false },
        { "is_not_set", null, """{ "kind": "x" }""", false },
        { "is_not_set", null, "{}", true },
        { "greater_than", "7", """{ "kind": 9 }""", true },
        { "greater_than", "7", """{ "kind": 7 }""", false },
        { "greater_than", "7", """{ "kind": "nine" }""", false },
        { "greater_than", "7", "{}", false },
        { "less_than", "7", """{ "kind": 3.5 }""", true },
        { "less_than", "7", """{ "kind": 9 }""", false },
        { "less_than", "7", """{ "kind": "nine" }""", false },
        { "less_than", "7", "{}", false }
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void AConditionedField_ShowsExactlyWhenTheServerWouldRequireIt(string @operator, string? value, string data, bool shows)
    {
        foreach (var onSection in new[] { false, true })
        {
            var cut = RenderComponent<ActivityForm>(parameters => parameters
                .Add(component => component.SchemaJson, Schema(@operator, value, onSection, kindType: "text"))
                .Add(component => component.DataJson, data));

            cut.Markup.Contains("Conditional notes").Should().Be(shows, $"'{@operator}' on {data}, on the {(onSection ? "section" : "field")}");
        }
    }

    [Fact]
    public void ANumberTypedIntoItsField_ShowsAGreaterThanCondition_AsItIsTyped()
    {
        var cut = RenderComponent<ActivityForm>(parameters => parameters
            .Add(component => component.SchemaJson, Schema("greater_than", "7", onSection: false, kindType: "number"))
            .Add(component => component.DataJson, "{}"));

        cut.Markup.Should().NotContain("Conditional notes");

        cut.Find("#kind-in").Input("9");
        cut.Markup.Should().Contain("Conditional notes");

        cut.Find("#kind-in").Input("3");
        cut.Markup.Should().NotContain("Conditional notes");
    }

    [Fact]
    public void AChain_AHiddenFieldsValue_DecidesNothing_AndIsKeptUntilTheSave()
    {
        // T425: Venue shows for the ward; Room when Venue is set; Taught alone when it is not. The page reads visibility as
        // the save will store the data (a hidden Venue reads as blank), and keeps what was typed in Venue until the save.
        const string schema = """
            {
              "version": 1,
              "sections": [
                {
                  "key": "head", "title": "Head",
                  "fields": [
                    { "key": "kind", "type": "text", "label": "Kind" },
                    { "key": "venue", "type": "text", "label": "Venue", "show_if": { "field": "kind", "operator": "equals", "value": "ward" } },
                    { "key": "room", "type": "text", "label": "Room number", "show_if": { "field": "venue", "operator": "is_set" } },
                    { "key": "alone", "type": "text", "label": "Taught alone", "show_if": { "field": "venue", "operator": "is_not_set" } }
                  ]
                }
              ]
            }
            """;
        string? sent = null;
        var cut = RenderComponent<ActivityForm>(parameters => parameters
            .Add(component => component.SchemaJson, schema)
            .Add(component => component.DataJson, """{ "kind": "ward", "venue": "Ward 3" }""")
            .Add(component => component.DataJsonChanged, (string json) => sent = json));

        cut.Markup.Should().Contain("Venue").And.Contain("Room number").And.NotContain("Taught alone");

        cut.Find("#kind-in").Input("clinic");

        cut.Markup.Should().NotContain("Venue").And.NotContain("Room number").And.Contain("Taught alone",
            "a hidden Venue reads as blank, though it still holds Ward 3");
        sent.Should().Contain("Ward 3", "the page keeps a typed value until the save, which drops it");

        cut.Find("#kind-in").Input("ward");

        cut.Find("#venue-in").GetAttribute("value").Should().Be("Ward 3");
        cut.Markup.Should().Contain("Room number").And.NotContain("Taught alone");
    }

    private static string Schema(string @operator, string? value, bool onSection, string kindType)
    {
        var condition = value is null
            ? $$"""{ "field": "kind", "operator": "{{@operator}}" }"""
            : $$"""{ "field": "kind", "operator": "{{@operator}}", "value": "{{value}}" }""";
        return $$"""
            {
              "version": 1,
              "sections": [
                { "key": "head", "title": "Head", "fields": [ { "key": "kind", "type": "{{kindType}}", "label": "Kind" } ] },
                {
                  "key": "body", "title": "Body"{{(onSection ? $", \"show_if\": {condition}" : "")}},
                  "fields": [
                    { "key": "details", "type": "longtext", "label": "Conditional notes", "required": true{{(onSection ? "" : $", \"show_if\": {condition}")}} }
                  ]
                }
              ]
            }
            """;
    }
}
