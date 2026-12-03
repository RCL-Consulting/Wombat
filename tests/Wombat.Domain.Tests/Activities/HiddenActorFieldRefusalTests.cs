using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Domain.Tests.Activities;

/// <summary>
/// T425 review: a field a <c>field:</c> rule names decides who acts, so no condition may hide it (a save drops a hidden
/// field's value, and the activity would wait on nobody). <see cref="RefusalKind.ShowIfHidesActorField" />, at the field
/// when its own condition could hide it, at the section when the section's could; through
/// <see cref="ActorFieldRules.PublishProblems" /> and <see cref="ActivityType.SaveDraft" />.
/// </summary>
public sealed class HiddenActorFieldRefusalTests
{
    private const string Registrars = """{ "field": "audience", "operator": "equals", "value": "registrars" }""";

    private static string Schema(string? fieldCondition = null, string? sectionCondition = null)
        => $$"""
            {
              "version": 1,
              "sections": [
                { "key": "session", "title": "Teaching session", "fields": [
                  { "key": "audience", "type": "choice", "label": "Audience", "options": ["registrars", "interns"] } ] },
                {
                  "key": "supervision", "title": "Supervision"{{(sectionCondition is null ? "" : $", \"show_if\": {sectionCondition}")}},
                  "fields": [
                    { "key": "consultant", "type": "user", "label": "Supervising consultant"{{(fieldCondition is null ? "" : $", \"show_if\": {fieldCondition}")}} }
                  ]
                }
              ]
            }
            """;

    private static string Workflow(string actor = "field:consultant", string? stateEditableBy = null)
        => $$"""
            { "version": 1, "initial_state": "draft",
              "states": [
                { "key": "draft", "label": "Draft" },
                { "key": "with_consultant", "label": "With the consultant"{{(stateEditableBy is null ? "" : $", \"editable_by\": \"{stateEditableBy}\"")}} },
                { "key": "logged", "label": "Logged", "terminal": true } ],
              "transitions": [
                { "key": "ask", "from": "draft", "to": "with_consultant", "actor": "subject" },
                { "key": "sign", "from": "with_consultant", "to": "logged", "actor": "{{actor}}" } ] }
            """;

    private static IReadOnlyList<RefusalPlace> Problems(string schema, string workflow)
        => ActorFieldRules.PublishProblems(FormSchemaParser.Parse(schema), WorkflowParser.Parse(workflow));

    [Fact]
    public void AnActorFieldsOwnCondition_IsRefused_AtTheField()
    {
        var place = Assert.Single(Problems(Schema(fieldCondition: Registrars), Workflow()));

        Assert.Equal(RefusalKind.ShowIfHidesActorField, place.Kind);
        Assert.Equal(RefusalTab.Form, place.Tab);
        Assert.Equal(("supervision", "consultant"), (place.SectionKey, place.NamedField));
        Assert.Equal(["consultant"], place.FieldKeys);
        Assert.Null(place.ConditionNumber);
        Assert.Equal(
            "It decides who acts on the activity (a field: rule names it), so no condition may hide it: a hidden field's " +
            "value is removed when the activity is saved, and nobody could act. Choose Always.",
            place.Sentence);
    }

    [Fact]
    public void AnActorFieldsSectionCondition_IsRefused_AtTheSection_NamingTheField()
    {
        var place = Assert.Single(Problems(Schema(sectionCondition: Registrars), Workflow()));

        Assert.Equal(RefusalKind.ShowIfHidesActorField, place.Kind);
        Assert.Equal(("supervision", "consultant"), (place.SectionKey, place.NamedField));
        Assert.Empty(place.FieldKeys);
        Assert.Equal(
            "Its condition could hide Supervising consultant, which decides who acts on the activity (a field: rule names " +
            "it): a hidden field's value is removed when the activity is saved, and nobody could act. Choose Always, or move " +
            "Supervising consultant to a section that is always shown.",
            place.Sentence);
    }

    [Fact]
    public void AFieldNamedOnlyByAStatesEditableBy_IsAnActorFieldToo()
    {
        var place = Assert.Single(Problems(Schema(fieldCondition: Registrars), Workflow(actor: "subject", stateEditableBy: "field:consultant")));

        Assert.Equal(RefusalKind.ShowIfHidesActorField, place.Kind);
    }

    [Fact]
    public void AConditionedUserField_NoRuleNames_IsNotRefused()
        => Assert.Empty(Problems(Schema(fieldCondition: Registrars, sectionCondition: Registrars), Workflow(actor: "subject")));

    [Fact]
    public void AnUnconditionedActorField_IsNotRefused()
        => Assert.Empty(Problems(Schema(), Workflow()));

    [Fact]
    public void TheSave_RefusesIt()
    {
        var type = new ActivityType { Key = "t425", Name = "T425", OwnerUserId = "admin-1" };

        var refused = Assert.Throws<ActivityTypeDraftRefusedException>(() => type.SaveDraft(
            Schema(fieldCondition: Registrars), Workflow(), """{ "counts_for": [] }""", "[]", "admin-1"));

        Assert.Contains(refused.Places, place => place.Kind == RefusalKind.ShowIfHidesActorField);
    }
}
