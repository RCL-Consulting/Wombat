using System.Text.Json;
using System.Text.Json.Nodes;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Domain.Tests.Activities;

/// <summary>
/// T417: each field type's stored JSON type, and the one rule for what text is rewritten into it.
/// </summary>
public sealed class FormDataTypesTests
{
    private const string EveryTypeSchema = """
        {
          "version": 1,
          "sections": [
            {
              "key": "all",
              "title": "All",
              "fields": [
                { "key": "text", "type": "text", "label": "Text" },
                { "key": "longtext", "type": "longtext", "label": "Long text" },
                { "key": "markdown", "type": "markdown", "label": "Markdown" },
                { "key": "number", "type": "number", "label": "Number" },
                { "key": "rating", "type": "rating", "label": "Rating" },
                { "key": "scale", "type": "scale", "label": "Scale", "options": ["1", "2", "3", "4", "5"] },
                { "key": "likert", "type": "likert", "label": "Likert", "options": ["1", "2", "3"] },
                { "key": "date", "type": "date", "label": "Date" },
                { "key": "datetime", "type": "datetime", "label": "Date and time" },
                { "key": "choice", "type": "choice", "label": "Choice", "options": ["1", "2"] },
                { "key": "multichoice", "type": "multichoice", "label": "Multi", "options": ["a", "b"] },
                { "key": "user", "type": "user", "label": "Person" },
                { "key": "epa", "type": "epa", "label": "EPA" },
                { "key": "procedure", "type": "procedure_ref", "label": "Procedure" },
                { "key": "file", "type": "file", "label": "File" },
                { "key": "checkbox", "type": "checkbox", "label": "Checkbox" },
                { "key": "signature", "type": "signature", "label": "Signature" }
              ]
            }
          ]
        }
        """;

    private static readonly FormSchema Schema = FormSchemaParser.Parse(EveryTypeSchema);

    [Theory]
    [InlineData("number", "\"6\"", "6")]
    [InlineData("number", "\" 6.5 \"", "6.5")]
    [InlineData("number", "\"6.0\"", "6")]
    [InlineData("number", "\"-2\"", "-2")]
    [InlineData("rating", "\"3\"", "3")]
    [InlineData("scale", "\"4\"", "4")]
    [InlineData("likert", "\"2\"", "2")]
    [InlineData("epa", "\"7\"", "7")]
    [InlineData("procedure", "\"12\"", "12")]
    [InlineData("checkbox", "\"true\"", "true")]
    [InlineData("checkbox", "\"False\"", "false")]
    public void TextThatReadsAsItsFieldsType_IsStoredAsThatType(string key, string sent, string stored)
    {
        var normalized = FormDataTypes.Normalize(Schema, $$"""{ "{{key}}": {{sent}} }""");

        Assert.Equal(stored, JsonNode.Parse(normalized)![key]!.ToJsonString());
    }

    [Theory]
    [InlineData("number", "\"six\"")]
    [InlineData("number", "\"1e3\"")]
    [InlineData("epa", "\"7.5\"")]
    [InlineData("epa", "\"PAED-001\"")]
    [InlineData("checkbox", "\"yes\"")]
    [InlineData("text", "\"6\"")]
    [InlineData("longtext", "\"6\"")]
    [InlineData("markdown", "\"true\"")]
    [InlineData("choice", "\"1\"")]
    [InlineData("date", "\"2026-03-10\"")]
    [InlineData("datetime", "\"2026-03-10T09:00:00Z\"")]
    [InlineData("user", "\"12\"")]
    [InlineData("file", "\"1\"")]
    [InlineData("signature", "\"1\"")]
    [InlineData("multichoice", "[\"a\"]")]
    [InlineData("user", "12")]
    [InlineData("choice", "1")]
    [InlineData("text", "true")]
    [InlineData("number", "6")]
    [InlineData("epa", "7")]
    [InlineData("checkbox", "false")]
    [InlineData("undeclared", "\"6\"")]
    public void AnythingElse_IsLeftExactlyAsItCame(string key, string sent)
    {
        var normalized = FormDataTypes.Normalize(Schema, $$"""{ "{{key}}": {{sent}} }""");

        Assert.Equal(JsonNode.Parse(sent)!.ToJsonString(), JsonNode.Parse(normalized)![key]!.ToJsonString());
    }

    [Theory]
    [InlineData("[ 1, 2 ]")]
    [InlineData("\"a string\"")]
    [InlineData("not json")]
    public void DataThatIsNotAnObject_IsReturnedAsItCame(string data)
        => Assert.Equal(data, FormDataTypes.Normalize(Schema, data));

    [Fact]
    public void Normalizing_IsIdempotent_AndKeepsEveryKey()
    {
        const string sent = """{ "number": "6", "text": "6", "epa": "7", "user": "assessor-1", "extra": 1 }""";

        var once = FormDataTypes.Normalize(Schema, sent);
        var twice = FormDataTypes.Normalize(Schema, once);

        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(once), JsonNode.Parse(twice)));
        Assert.Equal(
            ["number", "text", "epa", "user", "extra"],
            JsonNode.Parse(once)!.AsObject().Select(property => property.Key).ToArray());
    }

    [Theory]
    [InlineData(FieldType.Number, "6", JsonValueKind.Number)]
    [InlineData(FieldType.Scale, "4", JsonValueKind.Number)]
    [InlineData(FieldType.Epa, "7", JsonValueKind.Number)]
    [InlineData(FieldType.Checkbox, "true", JsonValueKind.True)]
    [InlineData(FieldType.Text, "6", JsonValueKind.String)]
    [InlineData(FieldType.User, "assessor-1", JsonValueKind.String)]
    [InlineData(FieldType.Choice, "1", JsonValueKind.String)]
    [InlineData(FieldType.Date, "2026-03-10", JsonValueKind.String)]
    [InlineData(FieldType.Number, "not a number", JsonValueKind.String)]
    public void TheFormWritesEachValueInItsFieldsStoredType(FieldType type, string text, JsonValueKind kind)
        => Assert.Equal(kind, FormDataTypes.ToNode(type, text).GetValueKind());
}
