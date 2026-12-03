using System.Text.Json.Nodes;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Domain.Tests.Activities;

/// <summary>
/// T425: which fields a form hides, settled so a hidden field's value decides nothing, and the data a save stores without
/// them (<see cref="ShowIf.HiddenFields(FormSchema, JsonObject)" />, <see cref="ShowIf.WithoutHidden(FormSchema, string)" />).
/// </summary>
public sealed class ShowIfHiddenFieldsTests
{
    [Fact]
    public void NothingHidden_ReturnsTheSameText()
    {
        var schema = Schema("""{ "key": "a", "type": "text", "label": "A" }""");
        const string data = """{"a":"x","undeclared":1}""";

        Assert.Same(data, ShowIf.WithoutHidden(schema, data));
    }

    [Fact]
    public void AHiddenFieldsValue_IsDropped_AndOnlyIts()
    {
        var schema = Schema(
            """{ "key": "audience", "type": "text", "label": "Audience" }""",
            """{ "key": "supervisor", "type": "user", "label": "Supervisor", "show_if": { "field": "audience", "operator": "equals", "value": "Registrars" } }""");

        Assert.Equal(["audience", "other"], Keys(ShowIf.WithoutHidden(schema, """{"audience":"Interns","supervisor":"u1","other":2}""")));
        Assert.Equal(["audience", "supervisor"], Keys(ShowIf.WithoutHidden(schema, """{"audience":"Registrars","supervisor":"u1"}""")));
    }

    [Fact]
    public void ASectionsCondition_HidesEveryFieldOfIt()
    {
        var schema = FormSchemaParser.Parse("""
            {
              "version": 1,
              "sections": [
                { "key": "s1", "title": "One", "fields": [ { "key": "audience", "type": "text", "label": "Audience" } ] },
                {
                  "key": "s2", "title": "Two",
                  "show_if": { "field": "audience", "operator": "equals", "value": "Registrars" },
                  "fields": [ { "key": "b", "type": "text", "label": "B" }, { "key": "c", "type": "text", "label": "C" } ]
                }
              ]
            }
            """);

        Assert.Equal(["audience"], Keys(ShowIf.WithoutHidden(schema, """{"audience":"Interns","b":"x","c":"y"}""")));
    }

    [Fact]
    public void AChain_AConditionReadsAHiddenField_AsBlank()
    {
        // supervisor shows for Registrars; note when supervisor is set; reason when it is not.
        var schema = ChainSchema();

        Assert.Equal(
            ["note", "supervisor"],
            ShowIf.HiddenFields(schema, Object("""{"audience":"Interns","supervisor":"u1","note":"n","reason":"r"}""")).Order());
        Assert.Equal(
            ["reason"],
            ShowIf.HiddenFields(schema, Object("""{"audience":"Registrars","supervisor":"u1","note":"n","reason":"r"}""")).Order());
    }

    [Fact]
    public void AChain_AFieldHiddenOnlyByAHiddenFieldsValue_ShowsAndKeepsItsValue()
    {
        // The raw value of supervisor ("u1") would hide reason; supervisor is itself hidden, so reason shows and is kept,
        // however the rounds reach it (the first round hides it, the second shows it again).
        var schema = ChainSchema();

        var shown = ShowIf.WithoutHidden(schema, Object("""{"audience":"Interns","supervisor":"u1","reason":"r"}"""));

        Assert.Equal(["audience", "reason"], shown.Select(property => property.Key));
        Assert.Equal("r", shown["reason"]!.GetValue<string>());
    }

    [Fact]
    public void ALongChain_SettlesWholly()
    {
        // a → b → c → d, each shown when the one before is set.
        var schema = Schema(
            """{ "key": "a", "type": "text", "label": "A" }""",
            """{ "key": "b", "type": "text", "label": "B", "show_if": { "field": "a", "operator": "is_set" } }""",
            """{ "key": "c", "type": "text", "label": "C", "show_if": { "field": "b", "operator": "is_set" } }""",
            """{ "key": "d", "type": "text", "label": "D", "show_if": { "field": "c", "operator": "is_set" } }""");

        Assert.Empty(Keys(ShowIf.WithoutHidden(schema, """{"b":"1","c":"2","d":"3"}""")));
        Assert.Equal(["a", "b", "c", "d"], Keys(ShowIf.WithoutHidden(schema, """{"a":"0","b":"1","c":"2","d":"3"}""")));
    }

    [Fact]
    public void ACircleThroughASectionsCondition_Ends_AndKeepsOnlyWhatShowsOnWhatItKeeps()
    {
        // The save's cycle check follows fields' own conditions: section s2 shows when x is not set, x (in s1) shows when y
        // (in s2) is not set. Rounds alternate; the settle-by-hiding fallback ends it.
        var schema = FormSchemaParser.Parse("""
            {
              "version": 1,
              "sections": [
                {
                  "key": "s1", "title": "One",
                  "fields": [ { "key": "x", "type": "text", "label": "X", "show_if": { "field": "y", "operator": "is_not_set" } } ]
                },
                {
                  "key": "s2", "title": "Two",
                  "show_if": { "field": "x", "operator": "is_not_set" },
                  "fields": [ { "key": "y", "type": "text", "label": "Y" } ]
                }
              ]
            }
            """);

        var kept = ShowIf.WithoutHidden(schema, Object("""{"x":"1","y":"2"}"""));
        var hidden = ShowIf.HiddenFields(schema, kept);

        Assert.Empty(kept); // it settles by hiding
        Assert.Empty(hidden);
    }

    [Fact]
    public void TheFormsData_IsNotChanged()
    {
        var schema = ChainSchema();
        var data = Object("""{"audience":"Interns","supervisor":"u1"}""");

        _ = ShowIf.WithoutHidden(schema, data);

        Assert.Equal(["audience", "supervisor"], data.Select(property => property.Key));
    }

    private static FormSchema ChainSchema() => Schema(
        """{ "key": "audience", "type": "text", "label": "Audience" }""",
        """{ "key": "supervisor", "type": "user", "label": "Supervisor", "show_if": { "field": "audience", "operator": "equals", "value": "Registrars" } }""",
        """{ "key": "note", "type": "text", "label": "Note", "show_if": { "field": "supervisor", "operator": "is_set" } }""",
        """{ "key": "reason", "type": "text", "label": "Reason", "show_if": { "field": "supervisor", "operator": "is_not_set" } }""");

    private static FormSchema Schema(params string[] fields)
        => FormSchemaParser.Parse($$"""
            { "version": 1, "sections": [ { "key": "s", "title": "S", "fields": [ {{string.Join(",", fields)}} ] } ] }
            """);

    private static JsonObject Object(string json) => JsonNode.Parse(json)!.AsObject();

    private static IReadOnlyList<string> Keys(string json) => Object(json).Select(property => property.Key).ToList();
}
