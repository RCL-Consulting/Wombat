using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;
using WorkflowModel = Wombat.Domain.Activities.Workflow.Workflow;

namespace Wombat.Domain.Tests.Activities;

/// <summary>
/// T418, review: the save refuses a section's or a field's <c>editable_by</c> naming a role Wombat does not hold or a
/// scope the matcher does not resolve, as the builder's page does, so a command sent directly gets the same refusal.
/// </summary>
public sealed class ActorRuleNamesTests
{
    private static readonly WorkflowModel Flow = WorkflowParser.Parse("""
        {
          "version": 1,
          "initial_state": "draft",
          "states": [ { "key": "draft", "label": "Draft" }, { "key": "done", "label": "Done", "terminal": true } ],
          "transitions": [ { "key": "submit", "from": "draft", "to": "done", "actor": "subject" } ]
        }
        """);

    private static FormSchema Schema(string? sectionRule, string? fieldRule)
        => FormSchemaParser.Parse($$"""
            {
              "version": 1,
              "sections": [
                {
                  "key": "s", "title": "Section"{{(sectionRule is null ? "" : $", \"editable_by\": \"{sectionRule}\"")}},
                  "fields": [
                    { "key": "notes", "type": "text", "label": "Notes"{{(fieldRule is null ? "" : $", \"editable_by\": \"{fieldRule}\"")}} }
                  ]
                }
              ]
            }
            """);

    [Theory]
    [InlineData("role:Assessor|role:Coordinator")]
    [InlineData("subject|creator")]
    [InlineData("role:SpecialityAdmin+scope:speciality")]
    [InlineData("role:InstitutionalAdmin+scope:institution")]
    [InlineData("role:Assessor+scope:sub_speciality")]
    [InlineData("scope:global")]
    public void KnownRolesAndScopes_AreNotRefused(string rule)
    {
        Assert.Empty(ActorFieldRules.PublishProblems(Schema(rule, rule), Flow));
    }

    [Fact]
    public void AnUnknownRoleOnASection_IsRefusedAtTheSection()
    {
        var place = Assert.Single(ActorFieldRules.PublishProblems(Schema("role:Registrar", null), Flow));

        Assert.Equal(RefusalKind.UnknownActorName, place.Kind);
        Assert.Equal(RefusalTab.Form, place.Tab);
        Assert.Equal("s", place.SectionKey);
        Assert.Empty(place.FieldKeys);
        Assert.Equal("Registrar", place.UnknownRole);
        Assert.Equal("Section 's' editable_by names the role 'Registrar', which Wombat does not hold.", place.Sentence);
    }

    [Fact]
    public void AnUnknownScopeOnAField_IsRefusedAtTheField()
    {
        var place = Assert.Single(ActorFieldRules.PublishProblems(Schema(null, "role:Assessor+scope:ward"), Flow));

        Assert.Equal(RefusalKind.UnknownActorName, place.Kind);
        Assert.Equal(["notes"], place.FieldKeys);
        Assert.Equal("ward", place.UnknownScope);
        Assert.Null(place.UnknownRole);
    }

    [Fact]
    public void TheScopes_AreTheOnesTheMatcherNames()
        => Assert.Equal(["global", "institution", "speciality", "subspeciality", "sub_speciality"], ActorRuleNames.Scopes);
}
