using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Domain.Tests.Activities;

public sealed class ActivityApplyTransitionTests
{
    [Fact]
    public void ApplyTransition_DeclaredTransition_UpdatesStateAndRecordsEvent()
    {
        var activity = new Activity
        {
            CurrentState = "draft",
            DataJson = "{}"
        };

        activity.ApplyTransition(
            WorkflowParser.Parse(ActivityTestData.ValidWorkflowJson),
            "submit",
            "user-1",
            """{ "title": "Case" }""",
            "Sending for review");

        Assert.Equal("submitted", activity.CurrentState);
        Assert.Equal("""{"title":"Case"}""", activity.DataJson);
        Assert.Single(activity.Transitions);
        Assert.Equal("draft", activity.Transitions.Single().FromState);
        Assert.Equal("submitted", activity.Transitions.Single().ToState);
        Assert.Equal("user-1", activity.Transitions.Single().ActorUserId);
        Assert.Equal("Sending for review", activity.Transitions.Single().Note);
        Assert.Equal(activity.DataJson, activity.Transitions.Single().SnapshotJson);
    }

    [Fact]
    public void ApplyTransition_UndeclaredTransition_Throws()
    {
        var activity = new Activity
        {
            CurrentState = "draft",
            DataJson = "{}"
        };

        var exception = Assert.Throws<InvalidOperationException>(() =>
            activity.ApplyTransition(
                WorkflowParser.Parse(ActivityTestData.ValidWorkflowJson),
                "complete",
                "user-1",
                "{}",
                null));

        Assert.Contains("not declared", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RecordReassignment_KeepsTheState_WritesTheData_AndRecordsASelfRow()
    {
        var at = new DateTime(2026, 12, 2, 9, 30, 0, DateTimeKind.Utc);
        var activity = new Activity { CurrentState = "requested", DataJson = """{"assessor_user_id":"zulu"}""" };

        var row = activity.RecordReassignment("coordinator", """{ "assessor_user_id": "khumalo" }""", "  On leave.  ", at);

        Assert.Equal("requested", activity.CurrentState);
        Assert.Equal("""{"assessor_user_id":"khumalo"}""", activity.DataJson);
        Assert.Equal(at, activity.UpdatedOn);
        Assert.Same(row, Assert.Single(activity.Transitions));
        Assert.Equal(("requested", "requested"), (row.FromState, row.ToState));
        Assert.Equal(Workflow.ReassignTransitionKey, row.TransitionKey);
        Assert.Equal("coordinator", row.ActorUserId);
        Assert.Equal("On leave.", row.Note);
        Assert.Equal(at, row.OccurredOn);
        Assert.Equal(activity.DataJson, row.SnapshotJson);
        Assert.Null(row.CreditedItemCount);
    }

    [Fact]
    public void RecordReassignment_RefusesALocalMoment()
        => Assert.Throws<ArgumentException>(() => new Activity { CurrentState = "requested", DataJson = "{}" }
            .RecordReassignment("coordinator", "{}", null, new DateTime(2026, 12, 2, 9, 30, 0, DateTimeKind.Local)));
}
