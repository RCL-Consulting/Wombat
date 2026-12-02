using Bunit;
using FluentAssertions;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// Flow 21 (T420, Q1, T12; build-contracts § 0.4, § 0.6): Edit as JSON is a disclosure, closed as the tab opens; open, the
/// JSON is the one source and a save sends it; and the shared references every lane reads (BuilderFieldReferences, Q15).
/// </summary>
public sealed class BuilderEditAsJsonTests : TestContext
{
    public BuilderEditAsJsonTests() => BuilderKit.SignIn(this, WombatRoles.InstitutionalAdmin);

    [Theory]
    [InlineData("Workflow", "wf-json")]
    [InlineData("Credit", "cr-json")]
    public void EditAsJson_IsClosedAsTheTabOpens_AndOpensAsADisclosure(string tab, string id)
    {
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk()));
        BuilderKit.Tab(cut, tab);

        var toggle = cut.Find($"#{id}-toggle");
        toggle.TextContent.Should().Be("Edit as JSON");
        toggle.GetAttribute("aria-expanded").Should().Be("false");
        toggle.HasAttribute("aria-controls").Should().BeFalse("aria-controls only while the region exists");
        cut.FindAll($"#{id}").Should().BeEmpty();

        toggle.Click();

        cut.Find($"#{id}-toggle").TextContent.Should().Be("Close Edit as JSON");
        cut.Find($"#{id}-toggle").GetAttribute("aria-controls").Should().Be($"{id}-region");
        cut.Find($"#{id}-region #{id}").Should().NotBeNull();
    }

    /// <summary>The § 0 review: a stored payload the parser refuses has no model, so its JSON opens to be mended.</summary>
    [Theory]
    [InlineData("Workflow", "wf-json")]
    [InlineData("Credit", "cr-json")]
    public void AStoredPayloadThatDoesNotParse_OpensItsJson(string tab, string id)
    {
        var editor = BuilderKit.Kgk() with
        {
            DraftWorkflowJson = tab == "Workflow" ? "{ \"version\": 1, \"initial_state\": \"draft\"" : BuilderKit.Workflow,
            DraftCreditRulesJson = tab == "Credit" ? "{ \"counts_for\": [ {" : BuilderKit.Credit
        };
        var cut = BuilderKit.Render(this, new BuilderSender(editor));
        BuilderKit.Tab(cut, tab);

        cut.Find($"#{id}-toggle").GetAttribute("aria-expanded").Should().Be("true");
        cut.Find($"#{id}").Should().NotBeNull();
    }

    [Fact]
    public void AWorkflowTypedInTheJson_IsWhatTheSaveSends()
    {
        var sender = new BuilderSender(BuilderKit.Kgk());
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Tab(cut, "Workflow");
        cut.Find("#wf-json-toggle").Click();

        var typed = BuilderKit.Workflow.Replace("\"actor\": \"subject|creator\"", "\"actor\": \"subject\"");
        cut.Find("#wf-json").Change(typed);
        cut.Find("#wf-json-toggle").Click();
        BuilderKit.Button(cut, "Save draft").Click();

        WorkflowParser.Parse(sender.Saves.Should().ContainSingle().Subject.DraftWorkflowJson).Transitions[0].Actor
            .Should().BeOfType<SubjectUserActorRule>();
    }

    [Fact]
    public void TheReferencesToAField_AreNamedByTheirPlaces_Q15()
    {
        var schema = BuilderSchemaModel.Parse("""
            {
              "version": 1, "rated_level_field": "level",
              "sections": [
                { "key": "s", "title": "Session", "editable_by": "field:consultant",
                  "fields": [
                    { "key": "audience", "type": "choice", "label": "Audience", "options": ["a"] },
                    { "key": "consultant", "type": "user", "label": "Supervising consultant",
                      "show_if": { "field": "audience", "operator": "is_set" } },
                    { "key": "level", "type": "scale", "label": "Level" }
                  ] }
              ]
            }
            """);
        var workflow = BuilderWorkflowModel.Parse("""
            { "version": 1, "initial_state": "draft",
              "states": [ { "key": "draft", "label": "Draft", "editable_by": "field:consultant" }, { "key": "done", "label": "Done", "terminal": true } ],
              "transitions": [ { "key": "submit", "from": "draft", "to": "done", "actor": "field:consultant", "requires_fields": ["audience"] } ] }
            """);
        var credit = BuilderCreditModel.Parse("""{ "counts_for": [ { "curriculum_item_match": { "epa_field": "epa" }, "amount": 1, "minimum_level_field": "level" } ] }""");

        var references = BuilderFieldReferences.Naming(["audience", "consultant", "level"], schema, workflow, credit);

        references.Select(reference => (reference.FieldKey, reference.Kind, reference.PlaceWords)).Should().BeEquivalentTo(new[]
        {
            ("consultant", BuilderReferenceKind.SectionOrFieldWho, "who fills in section Session"),
            ("audience", BuilderReferenceKind.Condition, "the condition on Supervising consultant"),
            ("audience", BuilderReferenceKind.MoveFieldsRequired, "move Submit's Fields required"),
            ("consultant", BuilderReferenceKind.MoveWho, "who makes move Submit"),
            ("consultant", BuilderReferenceKind.StateWho, "who may write the form in state Draft"),
            ("level", BuilderReferenceKind.CreditLevelFrom, "credit rule 1's Level from"),
            ("level", BuilderReferenceKind.FormSetting, "the form's entrustment rating setting")
        });
        references.Where(reference => reference.Kind is BuilderReferenceKind.Condition or BuilderReferenceKind.SectionOrFieldWho)
            .Should().OnlyContain(reference => ReferenceEquals(reference.InSection, schema.Sections[0]));
    }
}
