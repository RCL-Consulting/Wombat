using System.Text.Json;
using System.Text.Json.Nodes;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Domain.Tests.Activities;

/// <summary>
/// Flow 21 (T420, build-contracts § 0.1): <c>show_if</c> groups. <c>all_of</c> and <c>any_of</c> hold on the stored and the
/// working data alike; the fields read, the depth, the leaves' numbers, a group of one, renaming and value equality; the
/// parser reads and writes a group and refuses a mixed node, an empty group and a rule deeper than three, at its place.
/// </summary>
public sealed class ShowIfGroupTests
{
    private static readonly VisibilityCondition AudienceRegistrars = new("audience", VisibilityOperator.EqualTo, "registrars");
    private static readonly VisibilityCondition AudienceInterns = new("audience", VisibilityOperator.EqualTo, "interns");
    private static readonly VisibilityCondition TopicSet = new("topic", VisibilityOperator.IsSet, null);

    public static TheoryData<string, bool, bool> GroupCases => new()
    {
        // data, all_of(registrars, topic set), any_of(registrars, interns)
        { """{ "audience": "registrars", "topic": "x" }""", true, true },
        { """{ "audience": "registrars" }""", false, true },
        { """{ "audience": "interns", "topic": "x" }""", false, true },
        { """{ "audience": "consultants", "topic": "x" }""", false, false },
        { "{}", false, false }
    };

    [Theory]
    [MemberData(nameof(GroupCases))]
    public void AllOfAndAnyOf_HoldAlike_OnTheStoredAndTheWorkingData(string data, bool allOf, bool anyOf)
    {
        var all = new VisibilityGroup(VisibilityJoin.AllOf, [AudienceRegistrars, TopicSet]);
        var any = new VisibilityGroup(VisibilityJoin.AnyOf, [AudienceRegistrars, AudienceInterns]);

        using var stored = JsonDocument.Parse(data);
        Assert.Equal(allOf, ShowIf.Holds(all, stored.RootElement));
        Assert.Equal(allOf, ShowIf.Holds(all, JsonNode.Parse(data)!.AsObject()));
        Assert.Equal(anyOf, ShowIf.Holds(any, stored.RootElement));
        Assert.Equal(anyOf, ShowIf.Holds(any, JsonNode.Parse(data)!.AsObject()));
    }

    [Fact]
    public void AThreeLevelRule_HoldsAsItsGroupsSay()
    {
        // any_of(registrars, all_of(topic set, any_of(interns, notes set)))
        var rule = new VisibilityGroup(VisibilityJoin.AnyOf,
        [
            AudienceRegistrars,
            new VisibilityGroup(VisibilityJoin.AllOf,
            [
                TopicSet,
                new VisibilityGroup(VisibilityJoin.AnyOf, [AudienceInterns, new VisibilityCondition("notes", VisibilityOperator.IsSet, null)])
            ])
        ]);

        using var internsWithTopic = JsonDocument.Parse("""{ "audience": "interns", "topic": "x" }""");
        using var consultantsWithTopic = JsonDocument.Parse("""{ "audience": "consultants", "topic": "x" }""");
        using var consultantsWithNotes = JsonDocument.Parse("""{ "audience": "consultants", "topic": "x", "notes": "n" }""");

        Assert.True(ShowIf.Holds(rule, internsWithTopic.RootElement));
        Assert.False(ShowIf.Holds(rule, consultantsWithTopic.RootElement));
        Assert.True(ShowIf.Holds(rule, consultantsWithNotes.RootElement));
        Assert.Equal(4, ShowIf.Depth(rule));
        Assert.Equal(3, ShowIf.GroupLevels(rule));
        Assert.Equal(["audience", "topic", "notes"], ShowIf.FieldsRead(rule));
        Assert.All(ShowIf.Leaves(rule), leaf => Assert.Equal(0, leaf.Number));
    }

    [Fact]
    public void FieldsRead_IsEveryLeafsField_OnceEach_InOrder()
        => Assert.Equal(
            ["audience", "topic"],
            ShowIf.FieldsRead(new VisibilityGroup(VisibilityJoin.AnyOf, [AudienceRegistrars, TopicSet, AudienceInterns])));

    [Fact]
    public void Depth_CountsLevels()
    {
        Assert.Equal(0, ShowIf.Depth(null));
        Assert.Equal(1, ShowIf.Depth(TopicSet));
        Assert.Equal(2, ShowIf.Depth(new VisibilityGroup(VisibilityJoin.AllOf, [TopicSet, AudienceInterns])));
        Assert.Equal(1, ShowIf.GroupLevels(new VisibilityGroup(VisibilityJoin.AllOf, [TopicSet, AudienceInterns])));
        Assert.Equal(0, ShowIf.GroupLevels(TopicSet));
    }

    [Fact]
    public void Leaves_NumberARowsWorthFromOne()
    {
        Assert.Equal([(TopicSet, 1)], ShowIf.Leaves(TopicSet));
        Assert.Equal(
            [(AudienceRegistrars, 1), (TopicSet, 2)],
            ShowIf.Leaves(new VisibilityGroup(VisibilityJoin.AllOf, [AudienceRegistrars, TopicSet])));
        Assert.Empty(ShowIf.Leaves(null));
    }

    [Fact]
    public void AGroupOfOne_IsItsRule_AndAGroupOfNone_IsRefused()
    {
        Assert.Same(TopicSet, ShowIf.Group(VisibilityJoin.AnyOf, [TopicSet]));
        Assert.IsType<VisibilityGroup>(ShowIf.Group(VisibilityJoin.AnyOf, [TopicSet, AudienceInterns]));
        Assert.Throws<ArgumentException>(() => ShowIf.Group(VisibilityJoin.AllOf, []));
    }

    [Fact]
    public void RenameFields_KeepsTheShape_AndMapsEachLeaf()
    {
        var rule = new VisibilityGroup(VisibilityJoin.AnyOf, [AudienceRegistrars, new VisibilityGroup(VisibilityJoin.AllOf, [TopicSet, AudienceInterns])]);

        var renamed = ShowIf.RenameFields(rule, key => $"pdsa_2_{key}");

        Assert.Equal(
            new VisibilityGroup(VisibilityJoin.AnyOf,
            [
                AudienceRegistrars with { Field = "pdsa_2_audience" },
                new VisibilityGroup(VisibilityJoin.AllOf, [TopicSet with { Field = "pdsa_2_topic" }, AudienceInterns with { Field = "pdsa_2_audience" }])
            ]),
            renamed);
    }

    [Fact]
    public void AGroup_IsEqualByValue_ItsListIncluded()
    {
        var one = new VisibilityGroup(VisibilityJoin.AllOf, new List<VisibilityRule> { AudienceRegistrars, TopicSet });
        var two = new VisibilityGroup(VisibilityJoin.AllOf, new VisibilityRule[] { AudienceRegistrars with { }, TopicSet with { } });

        Assert.Equal(one, two);
        Assert.Equal(one.GetHashCode(), two.GetHashCode());
        Assert.Equal<VisibilityRule>(one, two);
        Assert.NotEqual(one, two with { Join = VisibilityJoin.AnyOf });
        Assert.NotEqual(one, new VisibilityGroup(VisibilityJoin.AllOf, [TopicSet, AudienceRegistrars]));

        // A section holding it compares by value too: what SystemManagedWording asks.
        Assert.Equal(new FormSection("s", "S", one, [], null), new FormSection("s", "S", two, [], null));
    }

    [Theory]
    [InlineData(FieldType.Number, 6)]
    [InlineData(FieldType.Scale, 6)]
    [InlineData(FieldType.Likert, 6)]
    [InlineData(FieldType.Rating, 6)]
    [InlineData(FieldType.Text, 4)]
    [InlineData(FieldType.LongText, 4)]
    [InlineData(FieldType.Date, 4)]
    [InlineData(FieldType.Choice, 4)]
    [InlineData(FieldType.MultiChoice, 4)]
    [InlineData(FieldType.Epa, 4)]
    [InlineData(FieldType.User, 2)]
    [InlineData(FieldType.ProcedureRef, 2)]
    [InlineData(FieldType.File, 2)]
    [InlineData(FieldType.Signature, 2)]
    [InlineData(FieldType.DateTime, 2)]
    [InlineData(FieldType.Checkbox, 4)]
    [InlineData(FieldType.Markdown, 2)]
    public void OperatorsFor_IsT2sListPerType(FieldType type, int count)
    {
        var operators = ShowIf.OperatorsFor(type);

        Assert.Equal(count, operators.Count);
        Assert.Contains(VisibilityOperator.IsSet, operators);
        Assert.Contains(VisibilityOperator.IsNotSet, operators);
        Assert.Equal(count == 6, operators.Contains(VisibilityOperator.GreaterThan));
        Assert.Equal(count >= 4, operators.Contains(VisibilityOperator.EqualTo));
    }

    /// <summary>The § 0 review: a checkbox stores false as well as true, so ticked and unticked are "is" true or false.</summary>
    [Theory]
    [InlineData("""{ "ok": true }""", "true", true)]
    [InlineData("""{ "ok": false }""", "true", false)]
    [InlineData("""{ "ok": false }""", "false", true)]
    [InlineData("{}", "false", false)]
    public void ACheckbox_IsTickedOrUnticked_ByIsTrueOrFalse(string data, string value, bool shows)
    {
        using var stored = JsonDocument.Parse(data);

        Assert.Equal(shows, ShowIf.Holds(ShowIf.Create("x", "ok", "equals", value), stored.RootElement));
        Assert.Equal(shows, ShowIf.Holds(ShowIf.Create("x", "ok", "equals", value), JsonNode.Parse(data)!.AsObject()));
    }

    // ---- the parser ----

    private const string ThreeLevels = """
        {"any_of":[{"field":"audience","operator":"equals","value":"registrars"},{"all_of":[{"field":"topic","operator":"is_set"},{"any_of":[{"field":"audience","operator":"equals","value":"interns"},{"field":"topic","operator":"not_equals","value":"none"}]}]}]}
        """;

    [Fact]
    public void AGroup_IsParsedAndWritten_AsAFixedPoint_OnASectionAndAField()
    {
        var json = Schema(sectionCondition: """{"all_of":[{"field":"audience","operator":"is_set"},{"field":"topic","operator":"is_set"}]}""", fieldCondition: ThreeLevels);

        var parsed = FormSchemaParser.Parse(json);
        var once = FormSchemaParser.Serialize(parsed);
        var twice = FormSchemaParser.Serialize(FormSchemaParser.Parse(once));

        Assert.Equal(once, twice);
        var again = FormSchemaParser.Parse(once);
        Assert.Equal(parsed.Sections[0].ShowIf, again.Sections[0].ShowIf);
        Assert.Equal(parsed.Sections[0].Fields.Select(field => field.ShowIf), again.Sections[0].Fields.Select(field => field.ShowIf));
        Assert.IsType<VisibilityGroup>(parsed.Sections[0].ShowIf);
        Assert.Equal(ShowIf.MaxDepth, ShowIf.Depth(parsed.Sections[0].Fields[2].ShowIf));
        Assert.Contains("\"any_of\":[{\"field\":\"audience\"", once);
    }

    [Fact]
    public void AGroupOfOne_IsReadAsItsCondition()
    {
        var parsed = FormSchemaParser.Parse(Schema(fieldCondition: """{"any_of":[{"field":"topic","operator":"is_set"}]}"""));

        Assert.Equal(new VisibilityCondition("topic", VisibilityOperator.IsSet, null), parsed.Sections[0].Fields[2].ShowIf);
    }

    [Theory]
    [InlineData("""{"all_of":[]}""", RefusalKind.ShowIfEmptyGroup, "Its condition has an empty group. Remove the group, or put a condition in it.")]
    [InlineData("""{"any_of":[{"field":"topic","operator":"is_set"},{"all_of":[]}]}""", RefusalKind.ShowIfEmptyGroup, "Its condition has an empty group.")]
    [InlineData("""{"all_of":[{"field":"topic","operator":"is_set"}],"any_of":[{"field":"topic","operator":"is_set"}]}""", RefusalKind.InvalidShowIf, "both all_of and any_of")]
    [InlineData("""{"field":"topic","operator":"is_set","all_of":[{"field":"topic","operator":"is_set"}]}""", RefusalKind.InvalidShowIf, "a condition and a group at once")]
    [InlineData("""{"all_of":[{"any_of":[{"all_of":[{"any_of":[{"field":"topic","operator":"is_set"},{"field":"audience","operator":"is_set"}]},{"field":"notes","operator":"is_set"}]},{"field":"topic","operator":"is_set"}]},{"field":"audience","operator":"is_set"}]}""", RefusalKind.InvalidShowIf, "Its condition is more than three levels deep. Wombat holds three at most.")]
    public void ARefusedCondition_IsPlacedAtItsField_WithItsKind(string condition, RefusalKind kind, string words)
    {
        var exception = Assert.Throws<SchemaParseException>(() => FormSchemaParser.Parse(Schema(fieldCondition: condition)));

        var place = Assert.Single(exception.Places);
        Assert.Equal(kind, place.Kind);
        Assert.Equal(RefusalTab.Form, place.Tab);
        Assert.Equal("s", place.SectionKey);
        Assert.Equal(["details"], place.FieldKeys);
        Assert.Contains(words, place.Sentence, StringComparison.Ordinal);
    }

    [Fact]
    public void ASectionsRefusedCondition_IsPlacedAtTheSection()
    {
        var exception = Assert.Throws<SchemaParseException>(() => FormSchemaParser.Parse(Schema(sectionCondition: """{"any_of":[]}""")));

        var place = Assert.Single(exception.Places);
        Assert.Equal(RefusalKind.ShowIfEmptyGroup, place.Kind);
        Assert.Equal("s", place.SectionKey);
        Assert.Empty(place.FieldKeys);
    }

    [Fact]
    public void OneRule_ParsesAndSerializesOnItsOwn_AsInTheSchema()
    {
        var rule = FormSchemaParser.ParseVisibilityRule(ThreeLevels, "details");

        Assert.Equal(ThreeLevels.Trim(), FormSchemaParser.SerializeVisibilityRule(rule));
        Assert.Equal(rule, FormSchemaParser.ParseVisibilityRule(FormSchemaParser.SerializeVisibilityRule(rule, indented: true), "details"));

        var malformed = Assert.Throws<SchemaParseException>(() => FormSchemaParser.ParseVisibilityRule("{\n  \"all_of\": [\n", "details"));
        Assert.Equal(RefusalKind.MalformedJson, Assert.Single(malformed.Places).Kind);

        var unknown = Assert.Throws<SchemaParseException>(() => FormSchemaParser.ParseVisibilityRule("""{"field":"topic","operator":"between","value":"1"}""", "details"));
        Assert.Equal(
            "The condition on 'details' uses the operator 'between', which Wombat does not know. Use one of: equals, not_equals, is_set, is_not_set, greater_than, less_than.",
            unknown.Message);
    }

    private static string Schema(string? sectionCondition = null, string? fieldCondition = null)
        => $$"""
            {
              "version": 1,
              "sections": [
                {
                  "key": "s", "title": "Section"{{(sectionCondition is null ? "" : $", \"show_if\": {sectionCondition}")}},
                  "fields": [
                    { "key": "audience", "type": "choice", "label": "Audience", "options": ["registrars", "interns"] },
                    { "key": "topic", "type": "text", "label": "Topic" },
                    { "key": "details", "type": "text", "label": "Details"{{(fieldCondition is null ? "" : $", \"show_if\": {fieldCondition}")}} },
                    { "key": "notes", "type": "text", "label": "Notes" }
                  ]
                }
              ]
            }
            """;
}
