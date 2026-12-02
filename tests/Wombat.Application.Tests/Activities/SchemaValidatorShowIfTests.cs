using FluentAssertions;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities.Schema;
using Wombat.Infrastructure.Activities;

namespace Wombat.Application.Tests.Activities;

/// <summary>
/// T421, the server's path: <c>SchemaValidator</c> requires a field exactly when its <c>show_if</c> shows it, for every
/// operator, on a set, an unset, a numeric and a non-numeric value. The same table as <c>ShowIfTests</c> (Domain) and
/// <c>ActivityFormShowIfTests</c> (the form's path), so the page and the server cannot disagree.
/// </summary>
public sealed class SchemaValidatorShowIfTests
{
    private readonly SchemaValidator _validator = new();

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
    public void AConditionedRequiredField_IsRequiredExactlyWhenItShows(string @operator, string? value, string data, bool shows)
    {
        foreach (var onSection in new[] { false, true })
        {
            var schema = FormSchemaParser.Parse(Schema(@operator, value, onSection));

            var errors = _validator.Validate(schema, data, SchemaValidationMode.Submit);

            errors.Any(error => error.FieldKey == "details" && error.Rule == "required")
                .Should().Be(shows, $"'{@operator}' on {data}, on the {(onSection ? "section" : "field")}");
        }
    }

    private static string Schema(string @operator, string? value, bool onSection)
    {
        var condition = value is null
            ? $$"""{ "field": "kind", "operator": "{{@operator}}" }"""
            : $$"""{ "field": "kind", "operator": "{{@operator}}", "value": "{{value}}" }""";
        return $$"""
            {
              "version": 1,
              "sections": [
                { "key": "head", "title": "Head", "fields": [ { "key": "kind", "type": "text", "label": "Kind" } ] },
                {
                  "key": "body", "title": "Body"{{(onSection ? $", \"show_if\": {condition}" : "")}},
                  "fields": [
                    { "key": "details", "type": "longtext", "label": "Details", "required": true{{(onSection ? "" : $", \"show_if\": {condition}")}} }
                  ]
                }
              ]
            }
            """;
    }
}
