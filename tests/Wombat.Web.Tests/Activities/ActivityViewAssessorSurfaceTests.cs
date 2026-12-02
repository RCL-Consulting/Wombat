using System.Security.Claims;
using System.Text.Json;
using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Features.Activities.Commands.TransitionActivity;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.GetActivityById;
using Wombat.Application.Features.Activities.Services;
using Wombat.Web.Components.Pages.Activities;
using Wombat.Web.Services;

namespace Wombat.Web.Tests.Activities;

/// <summary>
/// T070 step 7: the assessor's editable surface on the activity detail page.
/// </summary>
/// <remarks>
/// The symptom this task exists for is that an assessor had no way to enter a rating: the page was
/// read-only and the transition carried a literal <c>null</c> in the patch slot. The load-bearing
/// assertion here is <see cref="AssessorEdits_RideTheTransitionAsAPatchOfTheirOwnKeys" /> — the
/// captured <see cref="TransitionActivityCommand" /> must carry the assessor's values, and only
/// theirs, so <c>CreditApplier</c> grades what the assessor entered.
/// </remarks>
public sealed class ActivityViewAssessorSurfaceTests : TestContext
{
    private const string SchemaJson = """
        {
          "version": 1,
          "sections": [
            {
              "key": "request",
              "title": "Request",
              "fields": [
                { "key": "epa_id", "type": "text", "label": "EPA" }
              ]
            },
            {
              "key": "assessment",
              "title": "Entrustment",
              "fields": [
                { "key": "overall_level", "type": "number", "label": "Overall level" },
                { "key": "strengths", "type": "longtext", "label": "Strengths" }
              ]
            }
          ]
        }
        """;

    private const string WorkflowJson = """
        {
          "version": 1,
          "initial_state": "requested",
          "states": [
            { "key": "requested", "label": "Requested", "editable_by": "field:assessor_user_id" },
            { "key": "completed", "label": "Completed", "terminal": true }
          ],
          "transitions": [
            { "key": "complete", "from": "requested", "to": "completed", "actor": "field:assessor_user_id" }
          ]
        }
        """;

    private const string CreditRulesJson = """
        {
          "counts_for": [
            { "curriculum_item_match": { "epa_field": "epa_id" }, "amount": 1 }
          ]
        }
        """;

    // What the trainee filed: the request keys, and a rating the assessor has not entered yet.
    private const string StoredDataJson = """{"epa_id":"3","assessor_user_id":"assessor-1"}""";

    public ActivityViewAssessorSurfaceTests()
    {
        var auth = this.AddTestAuthorization();
        auth.SetAuthorized("assessor@test");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, "assessor-1"));

        Services.AddSingleton<IActivityReferenceDataService, StubActivityReferenceDataService>();
        Services.AddScoped<ActivityNotices>();

        // The Cancel dialog opens through the browser (ConfirmDialog.ShowAsync).
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void BoundAssessor_GetsAnEditableSurface_WithTheTraineesRequestStillLocked()
    {
        var cut = RenderPage(new FakeSender(Detail(Assessor())));

        cut.Find("#overall_level-in").HasAttribute("disabled").Should().BeFalse();
        cut.Find("#strengths-in").HasAttribute("disabled").Should().BeFalse();
        cut.FindAll("select#epa_id-in, input#epa_id-in, #epa_id-in select").Should()
            .BeEmpty("the assessor must not be able to redirect which EPA gets credited: it is read out (T342)");
        cut.Find("#epa_id-in dt").TextContent.Trim().Should().Be("EPA");

        cut.Find("#discard-changes").Should().NotBeNull();
        cut.FindAll(".submit-check").Should().BeEmpty("the check line is the author's, on a draft (T342)");
    }

    [Fact]
    public void NonBoundUser_StaysFullyReadOnly_WithNoEditingAffordance()
    {
        // An empty writable set is what the server returns for a user the state's rule excludes.
        var cut = RenderPage(new FakeSender(Detail(NoOne())));

        cut.FindAll("input, textarea, select")
            .Where(element => !element.HasAttribute("disabled"))
            .Should().BeEmpty("a non-bound user's view of an activity is read-only");

        cut.FindAll("#discard-changes").Should().BeEmpty();
        cut.FindAll(".form-actions--moves").Should().BeEmpty("there is nothing this reader can do");
    }

    [Fact]
    public void AnActorWithNoWritableFields_CanStillAct_AndSendsNoPatch()
    {
        // The trainee looking at their own submitted WBA: the assessor owns every editable field in
        // `requested`, but `cancel` is still theirs. Read-only and actionable are independent.
        var sender = new FakeSender(Detail(NoOne(), availableActions: [new ActivityActionDto("cancel", false)]));
        var cut = RenderPage(sender);

        cut.FindAll("#discard-changes").Should().BeEmpty();

        // C11: Cancel is quiet and behind the ConfirmDialog; the dialog's confirm sends it.
        cut.FindAll("button").Single(button => button.TextContent.Trim().StartsWith("Cancel", StringComparison.Ordinal) &&
                                              button.ClassList.Contains("btn-quiet")).Click();
        sender.Transitions.Should().BeEmpty("the dialog asks first");
        cut.Find("dialog .btn-danger").Click();

        var command = sender.Transitions.Should().ContainSingle().Subject;
        command.TransitionKey.Should().Be("cancel");
        command.DataPatchJson.Should().BeNull("an actor who owns no field has nothing to patch");
    }

    [Fact]
    public void AssessorEdits_RideTheTransitionAsAPatchOfTheirOwnKeys()
    {
        var sender = new FakeSender(Detail(Assessor()), Detail(NoOne(), state: "completed"));
        var cut = RenderPage(sender);

        cut.Find("#overall_level-in").Input("5");
        cut.Find("#strengths-in").Input("Clear structured handover.");

        ClickAction(cut, "Complete");

        var command = sender.Transitions.Should().ContainSingle().Subject;
        command.TransitionKey.Should().Be("complete");
        command.ActorUserId.Should().Be("assessor-1");
        command.Note.Should().BeNull();

        command.DataPatchJson.Should().NotBeNull("the whole point of T070 is that the rating rides the transition");

        using var patch = JsonDocument.Parse(command.DataPatchJson!);
        // T417: the rating in its field's stored type, a number, not the text the input posted.
        patch.RootElement.GetProperty("overall_level").GetInt32().Should().Be(5);
        patch.RootElement.GetProperty("strengths").GetString().Should().Be("Clear structured handover.");

        // Only the assessor's own keys: a patch naming epa_id or assessor_user_id would be rejected
        // by MergeWritableKeys, and an untouched writable key is not worth sending.
        patch.RootElement.EnumerateObject().Select(property => property.Name)
            .Should().BeEquivalentTo(["overall_level", "strengths"]);
    }

    [Fact]
    public void AfterATransition_ThePageReloadsAndTheSurfaceFollowsTheNewState()
    {
        var sender = new FakeSender(Detail(Assessor()), Detail(NoOne(), state: "completed"));
        var cut = RenderPage(sender);

        cut.Find("#overall_level-in").Input("5");
        ClickAction(cut, "Complete");

        cut.WaitForState(() => cut.FindAll("#discard-changes").Count == 0);

        sender.LoadCount.Should().Be(2, "the writable set and the action list belong to the new state");
        // The new state by its label (T220).
        cut.Find(".activity-status .badge").TextContent.Trim().Should().Be("Completed");
        cut.Find(".action-result").TextContent.Should().Contain("It is now Completed.",
            "a move with no result sentence of its own says the state it reached (T342, Spec § 1)");
    }

    [Fact]
    public void ARejectedTransition_ShowsTheErrorAndKeepsWhatTheAssessorTyped()
    {
        var sender = new FakeSender(Detail(Assessor()))
        {
            TransitionFailure = new InvalidOperationException("Strengths: A value is required.")
        };
        var cut = RenderPage(sender);

        cut.Find("#overall_level-in").Input("5");
        ClickAction(cut, "Complete");

        cut.WaitForState(() => cut.Markup.Contains("A value is required"));

        cut.Find("#overall_level-in").GetAttribute("value").Should()
            .Be("5", "a rejected transition must not discard the assessor's work");
    }

    [Fact]
    public void Discard_RevertsTheFormToWhatIsStored()
    {
        var cut = RenderPage(new FakeSender(Detail(Assessor())));

        // A10: unavailable by aria-disabled, never natively disabled, so it stays reachable (T342).
        cut.Find("#discard-changes").GetAttribute("aria-disabled").Should().Be("true", "nothing has changed yet");

        cut.Find("#overall_level-in").Input("5");
        cut.Find("#discard-changes").HasAttribute("aria-disabled").Should().BeFalse();

        cut.Find("#discard-changes").Click();

        cut.Find("#overall_level-in").GetAttribute("value").Should().BeEmpty();
        cut.Find("#discard-changes").GetAttribute("aria-disabled").Should().Be("true");
    }

    [Fact]
    public void RetypingTheStoredValue_LeavesNothingToSubmit()
    {
        // Stored as the write path stores it (T417): the EPA and the rating as numbers.
        var sender = new FakeSender(Detail(Assessor(), dataJson: """{"epa_id":3,"assessor_user_id":"assessor-1","overall_level":4}"""));
        var cut = RenderPage(sender);

        cut.Find("#overall_level-in").Input("5");
        cut.Find("#overall_level-in").Input("4");

        cut.Find("#discard-changes").GetAttribute("aria-disabled").Should()
            .Be("true", "the diff the server would receive is empty");

        ClickAction(cut, "Complete");

        sender.Transitions.Should().ContainSingle().Which.DataPatchJson.Should().BeNull();
    }

    [Fact]
    public async Task ARequestForAnUnavailableAction_IsIgnoredByThePage()
    {
        // T107. ActivityWorkflowActions gives a disabled action no handler; the page must not be a second way in.
        var sender = new FakeSender(Detail(NoOne(), availableActions:
        [
            new ActivityActionDto("complete", false, "Needs Overall level, which you cannot fill in here."),
            new ActivityActionDto("decline", true)
        ]));
        var cut = RenderPage(sender);
        var actions = cut.FindComponent<Wombat.Web.Components.Shared.Activities.ActivityWorkflowActions>();

        await cut.InvokeAsync(() => actions.Instance.OnTransitionRequested.InvokeAsync(("complete", null)));
        await cut.InvokeAsync(() => actions.Instance.OnTransitionRequested.InvokeAsync(("not_listed", null)));

        sender.Transitions.Should().BeEmpty();
        cut.Markup.Should().Contain(
            Wombat.Web.Components.Pages.Activities.ActivityView.UnavailableActionMessage,
            "nothing is sent, but the actor is told rather than left pressing a button that does nothing");

        await cut.InvokeAsync(() => actions.Instance.OnTransitionRequested.InvokeAsync(("decline", "Not my patient.")));
        sender.Transitions.Should().ContainSingle().Which.TransitionKey.Should().Be("decline");
    }

    [Fact]
    public void WritableFields_WithOnlyUnavailableActions_StayReadOnly()
    {
        // Typing into a form no action can submit would be lost on navigation, as with no action at all.
        var cut = RenderPage(new FakeSender(Detail(Assessor(), availableActions:
        [
            new ActivityActionDto("complete", false, "Needs Countersignature, which you cannot fill in here.")
        ])));

        cut.FindAll("input, textarea, select")
            .Where(element => !element.HasAttribute("disabled"))
            .Should().BeEmpty();
        cut.FindAll("#discard-changes").Should().BeEmpty();
        cut.Markup.Should().Contain("Needs Countersignature, which you cannot fill in here.");
    }

    [Fact]
    public void TheHistoryCard_RendersTheTransitionNote_WhichNothingUsedToShow()
    {
        var transitions = new[]
        {
            new ActivityTransitionDto(1, "draft", "requested", "submit", "Draft", "Requested", "Submit", "trainee-1", new DateTime(2026, 9, 16, 8, 0, 0, DateTimeKind.Utc), null, "{}", null, null, null),
            new ActivityTransitionDto(2, "requested", "declined", "decline", "Requested", "Declined", "Decline", "assessor-1", new DateTime(2026, 9, 17, 9, 30, 0, DateTimeKind.Utc), "Wrong patient encounter.", "{}", null, null, null)
        };

        var cut = RenderPage(new FakeSender(Detail(NoOne(), transitions: transitions)));

        cut.Markup.Should().Contain("Wrong patient encounter.");
        // T220: the move and the states by their labels, each read from its own column, since "Declined" in the State
        // column would also satisfy a search of the markup for "Decline".
        var history = cut.Find("table.history-table");
        var headers = history.QuerySelectorAll("thead th").Select(cell => cell.TextContent.Trim()).ToList();
        var rows = MoveRows(history);
        rows.Select(row => row.QuerySelectorAll("td")[headers.IndexOf("Move")].TextContent.Trim())
            .Should().Equal("Submit", "Decline");
        rows.Select(row => row.QuerySelectorAll("td")[headers.IndexOf("From → to")].TextContent.Trim())
            .Should().Equal("Draft → Requested", "Requested → Declined");

        // A7, B13: the note is its own full-width row under its move, not a column.
        var note = history.QuerySelector("tbody td[colspan]")!;
        note.GetAttribute("colspan").Should().Be("5");
        note.TextContent.Trim().Should().Be("Note: Wrong patient encounter.");
        note.ParentElement!.PreviousElementSibling!.QuerySelector("td")!.TextContent.Trim().Should().Be("Decline");
    }

    /// <summary>
    /// T142. The Actor column printed each actor's user id. It shows the name the query resolved for each move.
    /// </summary>
    [Fact]
    public void TheHistoryCard_NamesEachActor_NotTheirUserId()
    {
        var transitions = new[]
        {
            new ActivityTransitionDto(1, "draft", "requested", "submit", "Draft", "Requested", "Submit", "trainee-1", new DateTime(2026, 9, 16, 8, 0, 0, DateTimeKind.Utc), null, "{}", null, null, null)
                { ActorName = "Thandi Nkosi" },
            new ActivityTransitionDto(2, "requested", "declined", "decline", "Requested", "Declined", "Decline", "assessor-1", new DateTime(2026, 9, 17, 9, 30, 0, DateTimeKind.Utc), "Wrong patient encounter.", "{}", null, null, null)
                { ActorName = "Dr Ruth Mokoena" }
        };

        var cut = RenderPage(new FakeSender(Detail(NoOne(), transitions: transitions)));

        var history = cut.Find("table.history-table");
        var actorColumn = history.QuerySelectorAll("thead th").Select(cell => cell.TextContent.Trim()).ToList().IndexOf("By");
        MoveRows(history)
            .Select(row => row.QuerySelectorAll("td")[actorColumn].TextContent.Trim())
            .Should().Equal("Thandi Nkosi", "Dr Ruth Mokoena");
        history.TextContent.Should().NotContain("assessor-1").And.NotContain("trainee-1");
    }

    [Fact]
    public void TheHistoryCard_HasAnEmptyState()
    {
        var cut = RenderPage(new FakeSender(Detail(NoOne())));

        cut.Markup.Should().Contain("No moves have been recorded yet.");
        cut.FindAll("table.history-table").Should().BeEmpty();
    }

    private IRenderedComponent<ActivityView> RenderPage(FakeSender sender)
    {
        Services.AddSingleton<IScopedSender>(sender);

        var cut = RenderComponent<ActivityView>(parameters => parameters.Add(page => page.ActivityId, 7));
        cut.WaitForState(() => cut.Markup.Contains("Who has it now"));

        return cut;
    }

    // The history's move rows, without the full-width note rows under them.
    private static List<AngleSharp.Dom.IElement> MoveRows(AngleSharp.Dom.IElement history)
        => history.QuerySelectorAll("tbody tr").Where(row => row.QuerySelector("td[colspan]") is null).ToList();

    private static void ClickAction(IRenderedComponent<ActivityView> cut, string label)
        => cut.FindAll("button")
            .First(button => string.Equals(button.TextContent.Trim(), label, StringComparison.Ordinal))
            .Click();

    private static IReadOnlyList<string> Assessor() => ["overall_level", "strengths"];

    private static IReadOnlyList<string> NoOne() => [];

    private static ActivityDetailDto Detail(
        IReadOnlyList<string> editableFieldKeys,
        string state = "requested",
        string dataJson = StoredDataJson,
        IReadOnlyList<ActivityTransitionDto>? transitions = null,
        IReadOnlyList<ActivityActionDto>? availableActions = null,
        string creditRulesJson = CreditRulesJson)
    {
        var activity = new ActivityDto(
            7,
            2,
            "mini_cex_cpsa",
            "Mini-CEX (CPSA)",
            "mini_cex",
            1,
            SchemaJson,
            WorkflowJson,
            "[]",
            creditRulesJson,
            "trainee-1",
            1,
            "trainee-1",
            state,
            // What the page is handed: the state by its label in WorkflowJson above (T220).
            state switch { "requested" => "Requested", "completed" => "Completed", _ => state },
            dataJson,
            null,
            null,
            new DateOnly(2026, 9, 16),
            true,
            new DateTime(2026, 9, 16, 8, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 9, 16, 8, 0, 0, DateTimeKind.Utc),
            transitions ?? []);

        var actions = availableActions
            ?? (string.Equals(state, "requested", StringComparison.Ordinal) && editableFieldKeys.Count > 0
                ? [new ActivityActionDto("complete", false)]
                : []);

        return new ActivityDetailDto(activity, editableFieldKeys, actions);
    }

    /// <summary>
    /// Answers the two requests the page makes. Each <c>GetActivityByIdQuery</c> takes the next
    /// supplied detail, so a test can model what the server returns once the transition has landed.
    /// </summary>
    private sealed class FakeSender : IScopedSender
    {
        private readonly ActivityDetailDto[] _details;

        public FakeSender(params ActivityDetailDto[] details)
        {
            _details = details;
        }

        public List<TransitionActivityCommand> Transitions { get; } = [];

        public Exception? TransitionFailure { get; set; }

        public int LoadCount { get; private set; }

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            switch (request)
            {
                case GetActivityByIdQuery:
                    var detail = _details[Math.Min(LoadCount, _details.Length - 1)];
                    LoadCount++;
                    return Task.FromResult((TResponse)(object)detail);

                case TransitionActivityCommand command:
                    Transitions.Add(command);
                    if (TransitionFailure is not null)
                    {
                        throw TransitionFailure;
                    }

                    return Task.FromResult((TResponse)(object)_details[^1].Activity);

                default:
                    throw new NotSupportedException($"Unhandled request: {request.GetType().Name}");
            }
        }

        public Task Send(IRequest request, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();
    }
}
