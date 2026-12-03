using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Activities.Schema;
using Wombat.Infrastructure.Activities;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;
using Wombat.Web.Components.Shared.Activities;

namespace Wombat.Web.Tests.Activities;

public sealed class BuilderPreviewParityTests : TestContext
{
    public BuilderPreviewParityTests()
    {
        this.AddTestAuthorization().SetAuthorized("trainee@test");
        Services.AddSingleton<IActivityReferenceDataService, StubActivityReferenceDataService>();
    }

    [Fact]
    public void ActivityForm_And_ActivityDetail_RenderTheSameSchemaShape()
    {
        const string schemaJson = """
            {
              "version": 1,
              "sections": [
                {
                  "key": "greeting",
                  "title": "Greeting",
                  "fields": [
                    { "key": "message", "type": "text", "label": "Your message", "required": true }
                  ]
                }
              ]
            }
            """;

        const string dataJson = """{ "message": "Hello" }""";

        var builderPreview = RenderComponent<ActivityForm>(parameters => parameters
            .Add(component => component.SchemaJson, schemaJson)
            .Add(component => component.DataJson, dataJson)
            .Add(component => component.ReadOnly, true));

        var runtimeDetail = RenderComponent<ActivityDetail>(parameters => parameters
            .Add(component => component.SchemaJson, schemaJson)
            .Add(component => component.DataJson, dataJson));

        builderPreview.Markup.Should().Contain("Greeting");
        builderPreview.Markup.Should().Contain("Your message");
        runtimeDetail.Markup.Should().Contain("Greeting");
        runtimeDetail.Markup.Should().Contain("Your message");

        // T342 (flow 03): the builder's live preview is the same renderer, writable, so it draws the section as the author
        // will file it: a card named by its heading, the field's control with its required mark. A reader who may write
        // nothing (the detail page) gets the same section read out.
        var writablePreview = RenderComponent<ActivityForm>(parameters => parameters
            .Add(component => component.SchemaJson, schemaJson)
            .Add(component => component.DataJson, dataJson));

        writablePreview.Find("section.form-section h2").TextContent.Trim().Should().Be("Greeting");
        writablePreview.Find("#message-in").GetAttribute("aria-required").Should().Be("true");
        writablePreview.Find("label[for=message-in]").TextContent.Should().Contain("Your message");
        runtimeDetail.Find("section.form-section h2").TextContent.Trim().Should().Be("Greeting");
        runtimeDetail.Find("#message-in dd").TextContent.Trim().Should().Be("Hello");
    }

    /// <summary>
    /// Flow 21 (T420, lane A; T3, Q17, build note Tests): a group, an "is not" on a blank field and a condition naming a field
    /// in a hidden section hide and show alike in the builder's preview (ActivityForm), its hidden line, and the server's
    /// SchemaValidator, which requires only what is shown.
    /// </summary>
    [Theory]
    [InlineData("{}", "outcome,note", "detail,later")]
    [InlineData("""{ "audience": "Registrars" }""", "detail,outcome,note", "later")]
    // T425: Note's value, in the hidden Extra, decides nothing, so Later (shown when Note is set) is hidden with it.
    [InlineData("""{ "audience": "Interns", "complication": "none", "note": "kept" }""", "audience", "detail,outcome,note,later")]
    public void AGroup_AnIsNotOnABlank_AndAHiddenSectionsField_AgreeInPreviewLineAndServer(string data, string shown, string hidden)
    {
        const string schemaJson = """
            {
              "version": 1,
              "sections": [
                { "key": "main", "title": "Main", "fields": [
                  { "key": "audience", "type": "choice", "label": "Audience", "options": ["Interns", "Registrars"] },
                  { "key": "complication", "type": "choice", "label": "Complication", "options": ["none", "minor"] },
                  { "key": "detail", "type": "text", "label": "Detail", "required": true,
                    "show_if": { "any_of": [ { "field": "audience", "operator": "equals", "value": "Registrars" }, { "field": "complication", "operator": "equals", "value": "minor" } ] } },
                  { "key": "outcome", "type": "text", "label": "Outcome", "required": true,
                    "show_if": { "field": "complication", "operator": "not_equals", "value": "none" } } ] },
                { "key": "extra", "title": "Extra", "show_if": { "field": "complication", "operator": "not_equals", "value": "none" },
                  "fields": [ { "key": "note", "type": "text", "label": "Note", "required": true } ] },
                { "key": "end", "title": "End", "fields": [
                  { "key": "later", "type": "text", "label": "Later", "required": true,
                    "show_if": { "field": "note", "operator": "is_set" } } ] }
              ]
            }
            """;
        var shownKeys = shown.Split(',');
        var hiddenKeys = hidden.Split(',');

        var preview = RenderComponent<ActivityForm>(parameters => parameters
            .Add(component => component.SchemaJson, schemaJson)
            .Add(component => component.DataJson, data));
        foreach (var key in shownKeys)
        {
            preview.FindAll($"#{key}-in").Should().ContainSingle($"the preview shows {key} on {data}");
        }

        foreach (var key in hiddenKeys)
        {
            preview.FindAll($"#{key}-in").Should().BeEmpty($"the preview hides {key} on {data}");
        }

        var builder = BuilderSchemaModel.Parse(schemaJson);
        var line = PreviewHidden.Labels(builder, data);
        line.Should().NotContain(new[] { "Audience", "Outcome", "Note", "Detail", "Later" }.Where(label => shownKeys.Contains(label.ToLowerInvariant())));
        if (hiddenKeys.Contains("later"))
        {
            line.Should().Contain("Later", "the line settles visibility as the form and the save do (T425)");
        }
        if (hiddenKeys.Contains("note"))
        {
            line.Should().Contain("Extra", "a hidden section is named by its title");
        }

        var errors = new SchemaValidator().Validate(FormSchemaParser.Parse(schemaJson), data, SchemaValidationMode.Submit);
        errors.Select(error => error.FieldKey).Where(key => key is not null).Should().BeEquivalentTo(
            shownKeys.Where(key => key is "detail" or "outcome" or "note" or "later"),
            "the server requires exactly the required fields the preview shows");
    }

    [Fact]
    public void ShownFields_LeavesOutAFieldHiddenThroughAChain_AsTheLineNamesIt()
    {
        // T424 with T425: the person line follows ShownFields, which reads the same settled data as the hidden line. Room
        // (a person) shows when Venue is set; Venue shows for the ward. On the clinic, Venue still holds "Ward 3", but it is
        // hidden, so it reads as blank, and Room is neither drawn nor given its note.
        const string schemaJson = """
            {
              "version": 1,
              "sections": [
                { "key": "main", "title": "Main", "fields": [
                  { "key": "kind", "type": "text", "label": "Kind" },
                  { "key": "venue", "type": "text", "label": "Venue",
                    "show_if": { "field": "kind", "operator": "equals", "value": "ward" } },
                  { "key": "room", "type": "user", "label": "Room consultant",
                    "show_if": { "field": "venue", "operator": "is_set" } } ] }
              ]
            }
            """;
        var builder = BuilderSchemaModel.Parse(schemaJson);
        const string data = """{ "kind": "clinic", "venue": "Ward 3" }""";

        PreviewHidden.ShownFields(builder, data).Select(field => field.Key).Should().Equal("kind");
        PreviewHidden.Labels(builder, data).Should().Equal("Venue", "Room consultant");
        PreviewHidden.ShownFields(builder, """{ "kind": "ward", "venue": "Ward 3" }""").Select(field => field.Key)
            .Should().Equal("kind", "venue", "room");
    }
}
