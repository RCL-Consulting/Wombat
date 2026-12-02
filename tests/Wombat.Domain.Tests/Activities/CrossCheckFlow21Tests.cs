using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Credit;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Domain.Tests.Activities;

/// <summary>
/// Flow 21 (T420, F2, build-contracts § 0.2): the cross-checks of what the builder's editors write, whatever wrote it. In
/// <see cref="ActorFieldRules.PublishProblems" /> (a condition naming no field, a test its field's type does not take, a
/// condition reading itself, a cycle, Fields required naming no field, a move's or a state's unknown role or scope) and
/// <see cref="EvidenceEpa.CreditProblems" /> (Level from naming no field or no Scale field, an amount below 1, an item
/// field naming no field), each its own kind at its own place; and every one through <see cref="ActivityType.SaveDraft" />.
/// </summary>
public sealed class CrossCheckFlow21Tests
{
    private static string Schema(string? audienceCondition = null, string? consultantCondition = null, string? sectionCondition = null)
        => $$"""
            {
              "version": 1,
              "sections": [
                {
                  "key": "session", "title": "Teaching session"{{(sectionCondition is null ? "" : $", \"show_if\": {sectionCondition}")}},
                  "fields": [
                    { "key": "audience", "type": "choice", "label": "Audience", "options": ["registrars", "interns"]{{(audienceCondition is null ? "" : $", \"show_if\": {audienceCondition}")}} },
                    { "key": "consultant", "type": "user", "label": "Supervising consultant"{{(consultantCondition is null ? "" : $", \"show_if\": {consultantCondition}")}} },
                    { "key": "level", "type": "scale", "label": "Level" },
                    { "key": "objectives", "type": "longtext", "label": "Learning objectives" }
                  ]
                }
              ]
            }
            """;

    private const string Workflow = """
        { "version": 1, "initial_state": "draft",
          "states": [ { "key": "draft", "label": "Draft" }, { "key": "logged", "label": "Logged", "terminal": true } ],
          "transitions": [ { "key": "log", "from": "draft", "to": "logged", "actor": "subject", "requires_fields": ["objectives"] } ] }
        """;

    private static IReadOnlyList<RefusalPlace> FormProblems(string schema, string workflow = Workflow)
        => ActorFieldRules.PublishProblems(FormSchemaParser.Parse(schema), WorkflowParser.Parse(workflow));

    [Fact]
    public void ASeedLikeType_HasNoProblem()
        => Assert.Empty(FormProblems(Schema(consultantCondition: """{"field":"audience","operator":"equals","value":"registrars"}""")));

    [Fact]
    public void AConditionNamingNoField_IsRefusalOne_AtItsCondition()
    {
        var place = Assert.Single(FormProblems(Schema(consultantCondition:
            """{"any_of":[{"field":"audience","operator":"equals","value":"registrars"},{"field":"role","operator":"is_set"}]}""")));

        Assert.Equal(RefusalKind.ShowIfNamesNoField, place.Kind);
        Assert.Equal(RefusalTab.Form, place.Tab);
        Assert.Equal(("session", "role", 2), (place.SectionKey, place.NamedField, place.ConditionNumber));
        Assert.Equal(["consultant"], place.FieldKeys);
        Assert.Equal("Its condition names 'role', which is not a field of this form.", place.Sentence);
    }

    [Fact]
    public void ATestTheFieldsTypeDoesNotTake_IsRefusalTwo()
    {
        var place = Assert.Single(FormProblems(Schema(consultantCondition: """{"field":"audience","operator":"greater_than","value":"3"}""")));

        Assert.Equal(RefusalKind.ShowIfTestNotForType, place.Kind);
        Assert.Equal("greater_than", place.UnknownOperator);
        Assert.Equal(1, place.ConditionNumber);
        Assert.Equal(
            "Its condition asks whether Audience is more than 3, but Audience is a Choice field. 'Is more than' and 'is less than' compare numbers.",
            place.Sentence);
    }

    [Fact]
    public void AnIsOnAUserField_IsRefused_AsOnlyFilledInOrNot()
    {
        var place = Assert.Single(FormProblems(Schema(audienceCondition: """{"field":"consultant","operator":"equals","value":"x"}""")));

        Assert.Equal(RefusalKind.ShowIfTestNotForType, place.Kind);
        Assert.Contains("Supervising consultant is a User field", place.Sentence, StringComparison.Ordinal);
    }

    [Fact]
    public void AConditionReadingItsOwnField_IsRefused()
    {
        var place = Assert.Single(FormProblems(Schema(audienceCondition: """{"field":"audience","operator":"is_set"}""")));

        Assert.Equal(RefusalKind.ShowIfReadsItself, place.Kind);
        Assert.Equal(["audience"], place.FieldKeys);
        Assert.Equal("Its condition reads its own value. Choose another field.", place.Sentence);
    }

    /// <summary>The § 0 review: a section reading its own field reads one hidden with it, so it could never open.</summary>
    [Fact]
    public void ASectionsConditionReadingItsOwnField_IsRefused_AtTheSection()
    {
        var place = Assert.Single(FormProblems(Schema(sectionCondition: """{"field":"audience","operator":"is_set"}""")));

        Assert.Equal(RefusalKind.ShowIfReadsItself, place.Kind);
        Assert.Equal("session", place.SectionKey);
        Assert.Empty(place.FieldKeys);
        Assert.Equal(1, place.ConditionNumber);
        Assert.Equal(
            "Its condition reads Audience, a field of this section, which is hidden with it, so the section would never open. Choose a field of another section.",
            place.Sentence);
    }

    [Theory]
    [InlineData("equals", "true", false)]
    [InlineData("not_equals", "false", false)]
    [InlineData("is_set", null, false)]
    [InlineData("equals", "yes", true)]
    [InlineData("greater_than", "1", true)]
    public void ACheckboxCondition_IsTrueOrFalse(string @operator, string? value, bool refused)
    {
        var condition = value is null
            ? $$"""{"field":"agreed","operator":"{{@operator}}"}"""
            : $$"""{"field":"agreed","operator":"{{@operator}}","value":"{{value}}"}""";
        var schema = Schema(consultantCondition: condition).Replace(
            "{ \"key\": \"level\"", "{ \"key\": \"agreed\", \"type\": \"checkbox\", \"label\": \"Agreed\" }, { \"key\": \"level\"");

        var problems = FormProblems(schema);

        Assert.Equal(refused, problems.Any(place => place.Kind == RefusalKind.ShowIfTestNotForType));
    }

    [Fact]
    public void ACycle_IsRefusedOnce_AtItsFirstOwner()
    {
        var place = Assert.Single(FormProblems(Schema(
            audienceCondition: """{"field":"consultant","operator":"is_set"}""",
            consultantCondition: """{"field":"audience","operator":"equals","value":"registrars"}""")));

        Assert.Equal(RefusalKind.ShowIfCycle, place.Kind);
        Assert.Equal(["audience"], place.FieldKeys);
        Assert.Equal("consultant", place.NamedField);
        Assert.Equal(
            "Its condition reads Supervising consultant, and Supervising consultant's condition reads Audience. A condition cannot depend on itself: remove one of them.",
            place.Sentence);
    }

    [Fact]
    public void TheSameSentenceOnTwoOwners_IsTwoPlaces()
    {
        var problems = FormProblems(Schema(
            audienceCondition: """{"field":"audience","operator":"is_set"}""",
            consultantCondition: """{"field":"consultant","operator":"is_set"}"""));

        Assert.Equal(["audience", "consultant"], problems.Select(place => place.FieldKeys.Single()));
    }

    [Fact]
    public void FieldsRequiredNamingNoField_IsRefusalThree_AtTheMove()
    {
        var place = Assert.Single(FormProblems(Schema(), Workflow.Replace("\"objectives\"", "\"goals\"")));

        Assert.Equal(RefusalKind.RequiredFieldNamesNoField, place.Kind);
        Assert.Equal(RefusalTab.Workflow, place.Tab);
        Assert.Equal(("log", "goals"), (place.MoveKey, place.NamedField));
        Assert.Equal("Fields required names 'goals', which is not a field of this form.", place.Sentence);
    }

    [Fact]
    public void AMovesAndAStatesUnknownRole_AreRefusedOnTheWorkflowTab()
    {
        var workflow = Workflow
            .Replace("\"actor\": \"subject\"", "\"actor\": \"role:Registrar\"")
            .Replace("{ \"key\": \"draft\", \"label\": \"Draft\" }", "{ \"key\": \"draft\", \"label\": \"Draft\", \"editable_by\": \"subject+scope:ward\" }");

        var problems = FormProblems(Schema(), workflow);

        var move = Assert.Single(problems, place => place.MoveKey == "log");
        Assert.Equal((RefusalKind.UnknownActorName, RefusalTab.Workflow, "Registrar"), (move.Kind, move.Tab, move.UnknownRole));
        Assert.Equal("Transition 'log' actor names the role 'Registrar', which Wombat does not hold.", move.Sentence);

        var state = Assert.Single(problems, place => place.StateKey == "draft");
        Assert.Equal((RefusalKind.UnknownActorName, RefusalTab.Workflow, "ward"), (state.Kind, state.Tab, state.UnknownScope));
    }

    // ---- Credit ----

    private static IReadOnlyList<RefusalPlace> CreditProblems(string directive)
        => EvidenceEpa.CreditProblems(FormSchemaParser.Parse(Schema()), CreditRulesParser.Parse($$"""{ "counts_for": [ {{directive}} ] }"""));

    [Fact]
    public void ALevelFromNoField_AndFromAFieldThatIsNoScale_AreRefusalSeven()
    {
        var missing = Assert.Single(CreditProblems("""{ "curriculum_item_match": { "curriculum_item_id": 4 }, "amount": 1, "minimum_level_field": "rating" }"""));
        Assert.Equal((RefusalKind.CreditLevelFieldNamesNoField, 1, "rating"), (missing.Kind, missing.DirectiveNumber, missing.NamedField));

        var choice = Assert.Single(CreditProblems("""{ "curriculum_item_match": { "curriculum_item_id": 4 }, "amount": 1, "minimum_level_field": "audience" }"""));
        Assert.Equal(RefusalKind.CreditLevelFieldNotScale, choice.Kind);
        Assert.Equal(RefusalTab.Credit, choice.Tab);
        Assert.Equal("Rule 1 takes its level from Audience, which is a Choice field. A level comes from a Scale field.", choice.Sentence);

        Assert.Empty(CreditProblems("""{ "curriculum_item_match": { "curriculum_item_id": 4 }, "amount": 1, "minimum_level_field": "level" }"""));
    }

    [Fact]
    public void AnAmountBelowOne_IsRefused_S6()
    {
        var place = Assert.Single(CreditProblems("""{ "curriculum_item_match": { "curriculum_item_id": 4 }, "amount": 0 }"""));

        Assert.Equal((RefusalKind.CreditAmountBelowOne, 1), (place.Kind, place.DirectiveNumber));
        Assert.Equal("Counts must be a whole number from 1.", place.Sentence);
    }

    [Fact]
    public void AnItemFieldNamingNoField_IsRefused()
    {
        var place = Assert.Single(CreditProblems("""{ "curriculum_item_match": { "curriculum_item_field": "item" }, "amount": 1 }"""));

        Assert.Equal((RefusalKind.CreditItemFieldNamesNoField, "item"), (place.Kind, place.NamedField));
    }

    [Fact]
    public void EveryF2Problem_RefusesASave_AtOnce_AcrossTheTabs()
    {
        var type = new ActivityType { Key = "kgk_teaching_log", Name = "KGK Teaching Session Log", OwnerUserId = "owner" };

        var refusal = Assert.Throws<ActivityTypeDraftRefusedException>(() => type.SaveDraft(
            Schema(consultantCondition: """{"field":"role","operator":"is_set"}"""),
            Workflow.Replace("\"objectives\"", "\"goals\""),
            """{ "counts_for": [ { "curriculum_item_match": { "curriculum_item_id": 4 }, "amount": 0 } ] }""",
            "[]",
            "owner"));

        Assert.Equal(
            [RefusalKind.ShowIfNamesNoField, RefusalKind.RequiredFieldNamesNoField, RefusalKind.CreditAmountBelowOne],
            refusal.Places.Select(place => place.Kind));
        Assert.Null(type.StagingSchemaJson);
    }
}
