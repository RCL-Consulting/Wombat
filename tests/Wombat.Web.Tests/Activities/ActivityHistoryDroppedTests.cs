using Bunit;
using FluentAssertions;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Web.Components.Shared.Activities;

namespace Wombat.Web.Tests.Activities;

/// <summary>
/// T425 review: a history row whose save dropped a hidden field's value says so in its line, "Removed when hidden:
/// ‹labels›", under the row as a note is, in the table and in the narrow list; a row that dropped nothing has no line.
/// </summary>
public sealed class ActivityHistoryDroppedTests : TestContext
{
    private static readonly DateTime At = new(2026, 12, 3, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ARowThatDroppedValues_NamesTheFields_UnderItsNote()
    {
        var log = new ActivityTransitionDto(
            3, "draft", "logged", "log", "Draft", "Logged", "Log", "trainee-1", At, "Taught twice.", "{}", null, null, null)
        {
            DroppedJson = """{"supervisor_user_id":"u1","supervisor_note":"n"}""",
            DroppedLabels = ["Supervising consultant", "Supervisor's note"]
        };

        var cut = RenderComponent<ActivityHistory>(parameters => parameters.Add(history => history.Transitions, [log]));

        cut.Find("tbody tr").ClassList.Should().Contain("has-note");
        var line = cut.Find("td.history-note").TextContent;
        line.Should().Contain("Taught twice.").And.Contain("Removed when hidden: Supervising consultant and Supervisor's note");
        cut.Find(".history-list").TextContent.Should().Contain("Removed when hidden: Supervising consultant and Supervisor's note");
        cut.Markup.Should().NotContain("u1", "the page names the fields, never the values");
    }

    [Fact]
    public void ADraftSavesRow_ReadsSavedAsADraft_InItsState_WithItsLine()
    {
        var save = new ActivityTransitionDto(
            4, "draft", "draft", Wombat.Domain.Activities.Workflow.Workflow.DraftSaveTransitionKey, "Draft", "Draft",
            "Saved as a draft", "trainee-1", At, null, "{}", null, null, null)
        {
            DroppedJson = """{"supervisor_user_id":"u1"}""",
            DroppedLabels = ["Supervising consultant"]
        };

        var cut = RenderComponent<ActivityHistory>(parameters => parameters.Add(history => history.Transitions, [save]));

        cut.Find("tbody tr").QuerySelectorAll("td").Select(cell => cell.TextContent.Trim()).Take(2)
            .Should().Equal("Saved as a draft", "Draft");
        cut.Find("td.history-note").TextContent.Should().Be("Removed when hidden: Supervising consultant");
    }

    [Fact]
    public void ARowThatDroppedNothing_HasNoLine()
    {
        var log = new ActivityTransitionDto(
            3, "draft", "logged", "log", "Draft", "Logged", "Log", "trainee-1", At, null, "{}", null, null, null);

        var cut = RenderComponent<ActivityHistory>(parameters => parameters.Add(history => history.Transitions, [log]));

        cut.FindAll("td.history-note").Should().BeEmpty();
        cut.Markup.Should().NotContain("Removed when hidden");
    }
}
