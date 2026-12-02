using System.Text.Json;
using System.Text.Json.Nodes;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Domain.Tests.Activities;

/// <summary>
/// T421: <c>show_if</c> has one evaluator and a closed set of operators. Each operator on a set, an unset, a numeric and
/// a non-numeric value, read from the stored data (the server's <see cref="JsonElement" />) and from the form's working
/// data (<see cref="JsonObject" />), which must agree; and the parser refuses anything outside the set, at its place.
/// </summary>
public sealed class ShowIfTests
{
    /// <summary>The operator, its value, the data, and whether the conditioned element shows. Shared in spirit with the
    /// server's (<c>SchemaValidatorShowIfTests</c>) and the form's (<c>ActivityFormShowIfTests</c>) copies.</summary>
    public static TheoryData<string, string?, string, bool> Cases => new()
    {
        { "equals", "advanced", """{ "kind": "advanced" }""", true },
        { "equals", "advanced", """{ "kind": "basic" }""", false },
        { "equals", "advanced", "{}", false },
        { "equals", "b", """{ "kind": ["a", "b"] }""", true },
        { "equals", "true", """{ "kind": true }""", true },
        { "equals", "7", """{ "kind": 7.0 }""", true },
        { "equals", "1", """{ "kind": "01" }""", false },
        { "equals", "1", """{ "kind": "1.0" }""", false },
        { "equals", "1", """{ "kind": 1.0 }""", true },
        { "greater_than", "1", """{ "kind": "1,5" }""", false },
        { "less_than", "2", """{ "kind": "1,000" }""", false },
        { "greater_than", "-1", """{ "kind": "-0.5" }""", true },
        { "not_equals", "none", """{ "kind": "none" }""", false },
        { "not_equals", "none", """{ "kind": "bleeding" }""", true },
        { "not_equals", "none", "{}", true },
        { "is_set", null, """{ "kind": "x" }""", true },
        { "is_set", null, "{}", false },
        { "is_set", null, """{ "kind": "  " }""", false },
        { "is_set", null, """{ "kind": null }""", false },
        { "is_set", null, """{ "kind": [] }""", false },
        { "is_set", null, """{ "kind": 0 }""", true },
        { "is_not_set", null, """{ "kind": "x" }""", false },
        { "is_not_set", null, "{}", true },
        { "greater_than", "7", """{ "kind": 9 }""", true },
        { "greater_than", "7", """{ "kind": 7 }""", false },
        { "greater_than", "7", """{ "kind": "9" }""", true },
        { "greater_than", "7", """{ "kind": "nine" }""", false },
        { "greater_than", "7", "{}", false },
        { "less_than", "7", """{ "kind": 3.5 }""", true },
        { "less_than", "7", """{ "kind": 9 }""", false },
        { "less_than", "7", """{ "kind": "nine" }""", false },
        { "less_than", "7", "{}", false }
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void TheStoredDataAndTheFormsData_AgreeOnEveryOperator(string @operator, string? value, string data, bool shows)
    {
        var condition = ShowIf.Create("details", "kind", @operator, value);

        using var stored = JsonDocument.Parse(data);
        Assert.Equal(shows, ShowIf.Holds(condition, stored.RootElement));
        Assert.Equal(shows, ShowIf.Holds(condition, JsonNode.Parse(data)!.AsObject()));
    }

    [Fact]
    public void NoCondition_Shows()
    {
        using var stored = JsonDocument.Parse("{}");
        Assert.True(ShowIf.Holds(null, stored.RootElement));
        Assert.True(ShowIf.Holds(null, new JsonObject()));
        Assert.Empty(ShowIf.FieldsRead(null));
    }

    [Fact]
    public void TheOperatorNames_AreTheClosedSet_AndRoundTrip()
    {
        Assert.Equal(["equals", "not_equals", "is_set", "is_not_set", "greater_than", "less_than"], ShowIf.OperatorNames);
        foreach (var @operator in Enum.GetValues<VisibilityOperator>())
        {
            Assert.True(ShowIf.TryParseOperator(ShowIf.OperatorName(@operator), out var parsed));
            Assert.Equal(@operator, parsed);
        }
    }

    [Fact]
    public void FieldsRead_NamesTheConditionsField()
        => Assert.Equal(["kind"], ShowIf.FieldsRead(ShowIf.Create("details", "kind", "is_set", null)));

    [Theory]
    [InlineData("eq")]
    [InlineData("==")]
    [InlineData("exists")]
    [InlineData("truthy")]
    [InlineData("not equals")]
    [InlineData("Equals")]
    public void AnUnknownOperatorOnAField_IsRefusedAtParse_AtTheField(string @operator)
    {
        var exception = Assert.Throws<SchemaParseException>(() => FormSchemaParser.Parse(Schema(fieldCondition: Condition(@operator, "x"))));

        var place = Assert.Single(exception.Places);
        Assert.Equal(RefusalKind.InvalidShowIf, place.Kind);
        Assert.Equal(RefusalTab.Form, place.Tab);
        Assert.Equal("s", place.SectionKey);
        Assert.Equal(["details"], place.FieldKeys);
        Assert.Equal(@operator, place.UnknownOperator);
        Assert.Equal(
            $"The condition on 'details' uses the operator '{@operator}', which Wombat does not know. " +
            "Use one of: equals, not_equals, is_set, is_not_set, greater_than, less_than.",
            place.Sentence);
    }

    [Fact]
    public void AnUnknownOperatorOnASection_IsRefusedAtTheSection()
    {
        var exception = Assert.Throws<SchemaParseException>(() => FormSchemaParser.Parse(Schema(sectionCondition: Condition("missing", null))));

        var place = Assert.Single(exception.Places);
        Assert.Equal(RefusalKind.InvalidShowIf, place.Kind);
        Assert.Equal("s", place.SectionKey);
        Assert.Empty(place.FieldKeys);
        Assert.Equal("missing", place.UnknownOperator);
    }

    [Theory]
    [InlineData("equals", null, "needs a value")]
    [InlineData("not_equals", null, "needs a value")]
    [InlineData("is_set", "yes", "takes no value")]
    [InlineData("is_not_set", "yes", "takes no value")]
    [InlineData("greater_than", "seven", "needs a number")]
    [InlineData("less_than", null, "needs a number")]
    [InlineData("greater_than", "1,5", "needs a number")]
    public void AValueTheOperatorCannotTake_IsRefusedAtTheField(string @operator, string? value, string words)
    {
        var exception = Assert.Throws<SchemaParseException>(() => FormSchemaParser.Parse(Schema(fieldCondition: Condition(@operator, value))));

        var place = Assert.Single(exception.Places);
        Assert.Equal(RefusalKind.InvalidShowIf, place.Kind);
        Assert.Equal(["details"], place.FieldKeys);
        Assert.Null(place.UnknownOperator);
        Assert.Contains(words, place.Sentence);
    }

    [Theory]
    [InlineData("equals", "yes")]
    [InlineData("not_equals", "none")]
    [InlineData("is_set", null)]
    [InlineData("is_not_set", null)]
    [InlineData("greater_than", "7")]
    [InlineData("less_than", "2.5")]
    public void EveryOperator_SerializesUnderItsCanonicalName_AsAFixedPoint(string @operator, string? value)
    {
        var json = Schema(fieldCondition: Condition(@operator, value));

        var once = FormSchemaParser.Serialize(FormSchemaParser.Parse(json));
        var twice = FormSchemaParser.Serialize(FormSchemaParser.Parse(once));

        Assert.Equal(once, twice);
        Assert.Contains($"\"operator\":\"{@operator}\"", once);
        Assert.Equal(@operator, ShowIf.OperatorName(((VisibilityCondition)FormSchemaParser.Parse(once).Sections[0].Fields[1].ShowIf!).Operator));
    }

    [Fact]
    public void AConditionsValue_IsReadExactly_SoATrailingSpaceRoundTrips()
    {
        // N6 (flow 21): an option stored as "Other " must be matched as "Other "; the field and operator are trimmed.
        var json = Schema(fieldCondition: """{ "field": " kind ", "operator": " equals ", "value": "Other " }""");

        var condition = (VisibilityCondition)FormSchemaParser.Parse(json).Sections[0].Fields[1].ShowIf!;
        Assert.Equal("kind", condition.Field);
        Assert.Equal("Other ", condition.Value);

        var once = FormSchemaParser.Serialize(FormSchemaParser.Parse(json));
        Assert.Contains("\"value\":\"Other \"", once);
        Assert.Equal(once, FormSchemaParser.Serialize(FormSchemaParser.Parse(once)));

        Assert.True(ShowIf.Holds(condition, JsonDocument.Parse("""{ "kind": "Other " }""").RootElement));
        Assert.False(ShowIf.Holds(condition, JsonDocument.Parse("""{ "kind": "Other" }""").RootElement));
    }

    [Fact]
    public void AWhitespaceOnlyValue_IsNoValue_SoAComparisonIsRefused()
    {
        var json = Schema(fieldCondition: """{ "field": "kind", "operator": "equals", "value": "   " }""");

        var refusal = Assert.ThrowsAny<SchemaParseException>(() => FormSchemaParser.Parse(json));
        Assert.Contains("needs a value", refusal.Message);
    }

    private static string Condition(string @operator, string? value)
        => value is null
            ? $$"""{ "field": "kind", "operator": "{{@operator}}" }"""
            : $$"""{ "field": "kind", "operator": "{{@operator}}", "value": "{{value}}" }""";

    private static string Schema(string? sectionCondition = null, string? fieldCondition = null)
        => $$"""
            {
              "version": 1,
              "sections": [
                {
                  "key": "s", "title": "Section"{{(sectionCondition is null ? "" : $", \"show_if\": {sectionCondition}")}},
                  "fields": [
                    { "key": "kind", "type": "text", "label": "Kind" },
                    { "key": "details", "type": "text", "label": "Details"{{(fieldCondition is null ? "" : $", \"show_if\": {fieldCondition}")}} }
                  ]
                }
              ]
            }
            """;
}
