using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Domain.Tests.Activities;

/// <summary>
/// Flow 21 (T420, build-contracts § 0.2, § 0.3): the workflow parser's checks across states and moves, each its own kind at
/// its own place, collected into one refusal; T14's move from a final state; one unreachable place a state (N3); and
/// <see cref="Workflow.WritersIn" />, the one reading of who may write the form in a state.
/// </summary>
public sealed class WorkflowParserCollectedRefusalTests
{
    private static string Workflow(string states, string moves, string initial = "draft")
        => $$"""{ "version": 1, "initial_state": "{{initial}}", "states": [ {{states}} ], "transitions": [ {{moves}} ] }""";

    private const string ThreeStates = """
        { "key": "draft", "label": "Draft" }, { "key": "logged", "label": "Logged", "terminal": true }, { "key": "cancelled", "label": "Cancelled", "terminal": true }
        """;

    private static RefusalPlace OnlyPlace(string json)
        => Assert.Single(Assert.Throws<WorkflowParseException>(() => WorkflowParser.Parse(json)).Places);

    [Fact]
    public void AMoveFromAFinalState_IsRefusedAtTheMove_T14()
    {
        var place = OnlyPlace(Workflow(ThreeStates, """
            { "key": "log", "from": "draft", "to": "logged", "actor": "subject" },
            { "key": "cancel", "from": "draft", "to": "cancelled", "actor": "subject" },
            { "key": "reopen", "from": "logged", "to": "draft", "actor": "subject" }
            """));

        Assert.Equal(RefusalKind.MoveFromFinalState, place.Kind);
        Assert.Equal(RefusalTab.Workflow, place.Tab);
        Assert.Equal("reopen", place.MoveKey);
        Assert.Equal("logged", place.StateKey);
        Assert.Equal("Reopen moves on from Logged, which is a final state. Nothing moves on from a final state.", place.Sentence);
    }

    [Fact]
    public void UndeclaredFromAndTo_ArePlacedAtTheMove_WithTheState()
    {
        var exception = Assert.Throws<WorkflowParseException>(() => WorkflowParser.Parse(Workflow(
            """{ "key": "draft", "label": "Draft" }, { "key": "logged", "label": "Logged", "terminal": true }""",
            """
            { "key": "log", "from": "draft", "to": "logged", "actor": "subject" },
            { "key": "cancel", "from": ["draft", "review"], "to": "cancelled", "actor": "subject" }
            """)));

        Assert.Collection(
            exception.Places,
            from =>
            {
                Assert.Equal(RefusalKind.MoveFromUndeclaredState, from.Kind);
                Assert.Equal(("cancel", "review"), (from.MoveKey, from.StateKey));
            },
            to =>
            {
                Assert.Equal(RefusalKind.MoveToUndeclaredState, to.Kind);
                Assert.Equal(("cancel", "cancelled"), (to.MoveKey, to.StateKey));
                Assert.Equal("Transition 'cancel' references undeclared target state 'cancelled'.", to.Sentence);
            });
    }

    [Fact]
    public void EachUnreachableState_IsItsOwnPlace_N3()
    {
        var exception = Assert.Throws<WorkflowParseException>(() => WorkflowParser.Parse(Workflow(
            ThreeStates + """, { "key": "parked", "label": "Parked" }""",
            """{ "key": "log", "from": "draft", "to": "logged", "actor": "subject" }""")));

        Assert.All(exception.Places, place => Assert.Equal(RefusalKind.UnreachableState, place.Kind));
        Assert.Equal(["cancelled", "parked"], exception.Places.Select(place => place.StateKey));
        Assert.Equal("Workflow contains unreachable states: cancelled.", exception.Places[0].Sentence);
        Assert.Equal(
            "Workflow contains unreachable states: cancelled. Workflow contains unreachable states: parked.",
            exception.Message);
    }

    [Fact]
    public void DuplicateKeys_AreOnePlaceAKey_A3()
    {
        var exception = Assert.Throws<WorkflowParseException>(() => WorkflowParser.Parse(Workflow(
            ThreeStates + """, { "key": "logged", "label": "Logged again", "terminal": true }""",
            """
            { "key": "log", "from": "draft", "to": "logged", "actor": "subject" },
            { "key": "log", "from": "draft", "to": "cancelled", "actor": "subject" }
            """)));

        var state = Assert.Single(exception.Places, place => place.Kind == RefusalKind.DuplicateStateKey);
        Assert.Equal("logged", state.StateKey);
        Assert.Equal("State key 'logged' is used by 2 states; give each state its own key.", state.Sentence);

        var move = Assert.Single(exception.Places, place => place.Kind == RefusalKind.DuplicateMoveKey);
        Assert.Equal("log", move.MoveKey);
        Assert.Equal("Move key 'log' is used by 2 moves; give each move its own key.", move.Sentence);
    }

    [Fact]
    public void BlankKeys_NoFromAndNoTo_AreFoundTogether_ByRowAndByMove_S8()
    {
        var exception = Assert.Throws<WorkflowParseException>(() => WorkflowParser.Parse(Workflow(
            """{ "key": "draft", "label": "Draft" }, { "key": " ", "label": "New state" }, { "key": "logged", "label": "Logged", "terminal": true }""",
            """
            { "key": "log", "from": "draft", "to": "logged", "actor": "subject" },
            { "key": "", "from": "draft", "to": "logged", "actor": "subject" },
            { "key": "move_3", "from": [], "to": "logged", "actor": "subject" },
            { "key": "move_4", "from": "draft", "actor": "subject" }
            """)));

        Assert.Contains(exception.Places, place => place is { Kind: RefusalKind.BlankStateKey, RowNumber: 2 } && place.Sentence == "It has no key.");
        Assert.Contains(exception.Places, place => place is { Kind: RefusalKind.BlankMoveKey, RowNumber: 2 });
        Assert.Contains(exception.Places, place => place is { Kind: RefusalKind.MoveLeavesNoState, MoveKey: "move_3" }
            && place.Sentence == "It leaves no state. Tick at least one state in From.");
        Assert.Contains(exception.Places, place => place is { Kind: RefusalKind.MoveGoesNowhere, MoveKey: "move_4" }
            && place.Sentence == "It goes to no state. Choose one in To.");
    }

    [Fact]
    public void AnUndeclaredStart_IsPlacedAtTheStart()
    {
        var place = OnlyPlace(Workflow(
            """{ "key": "draft", "label": "Draft" }, { "key": "logged", "label": "Logged", "terminal": true }""",
            """{ "key": "log", "from": "draft", "to": "logged", "actor": "subject" }""",
            initial: "requested"));

        Assert.Equal(RefusalKind.StartStateUndeclared, place.Kind);
        Assert.Equal("requested", place.StateKey);
        Assert.Equal("Initial state 'requested' is not declared.", place.Sentence);
    }

    [Fact]
    public void AnElementThatDoesNotParse_IsStillRefusedAlone_AtItsMove()
    {
        var place = OnlyPlace(Workflow(ThreeStates, """{ "key": "log", "from": "draft", "to": "logged", "actor": "subject", "validation": "most" }"""));

        Assert.Equal(RefusalKind.Other, place.Kind);
        Assert.Equal("log", place.MoveKey);
    }

    [Theory]
    [InlineData("draft", StateWriterKind.Usual)]
    [InlineData("review", StateWriterKind.Rule)]
    [InlineData("declined", StateWriterKind.NoMoveLeaves)]
    [InlineData("done", StateWriterKind.Final)]
    [InlineData("nowhere", StateWriterKind.Final)]
    public void WritersIn_IsFinal_NoMoveLeaves_TheRule_OrTheUsual(string state, StateWriterKind kind)
    {
        var workflow = WorkflowParser.Parse(Workflow(
            """
            { "key": "draft", "label": "Draft" }, { "key": "review", "label": "Review", "editable_by": "role:Assessor" },
            { "key": "declined", "label": "Declined" }, { "key": "done", "label": "Done", "terminal": true, "editable_by": "subject" }
            """,
            """
            { "key": "submit", "from": "draft", "to": "review", "actor": "subject" },
            { "key": "decline", "from": "review", "to": "declined", "actor": "role:Assessor" },
            { "key": "complete", "from": "review", "to": "done", "actor": "role:Assessor" }
            """));

        var writers = workflow.WritersIn(state);

        Assert.Equal(kind, writers.Kind);
        Assert.Equal(kind == StateWriterKind.Rule, writers.Rule is not null);
    }
}
