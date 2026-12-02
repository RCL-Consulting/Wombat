using System.Security.Claims;
using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Activities.Commands.ReassignActivity;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Shared.Activities;
using Wombat.Web.Components.Shared.Programme;
using Wombat.Web.Services;
using Wombat.Web.Tests.TestSupport;

namespace Wombat.Web.Tests.Programme;

/// <summary>
/// Reassign… on a waiting row (T359; DESIGN.md § Button system, "A dialog with a field"): an outline trigger named for its
/// row; pressed, the picker is read and the dialog opens on it; a refusal stays in the dialog under the picker; an answer
/// closes the dialog and is handed to the host. And the activity history names a reassignment's two people.
/// </summary>
public sealed class ReassignActionTests : WombatTestContext
{
    private static readonly DateTime UpdatedOn = new(2026, 9, 26, 6, 10, 0, DateTimeKind.Utc);

    private readonly ScriptedSender _sender = new();

    public ReassignActionTests()
    {
        var auth = this.AddTestAuthorization();
        auth.SetAuthorized("smit@kgk.test");
        auth.SetRoles(WombatRoles.Coordinator);
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, "smit"));
        Services.AddSingleton<IScopedSender>(_sender);
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void TheTrigger_IsAnOutlineButton_NamedForItsRow_ThatOpensADialog()
    {
        var cut = Render();

        var button = cut.Find("button.reassign-action");
        button.ClassList.Should().Equal("btn", "btn-outline", "btn-sm", "reassign-action");
        button.TextContent.Should().Be("Reassign…");
        button.GetAttribute("aria-haspopup").Should().Be("dialog");
        button.GetAttribute("aria-label").Should().Be(
            "Reassign Mini-CEX (Paediatrics) · PAED-004 · 2026-10-01, from Nomsa Mahlangu, now with Thandi Zulu");
    }

    [Fact]
    public void Pressed_ThePickerIsRead_AndTheDialogOpensOnIt_KeepingItWithThePersonNamedAsItsSafeButton()
    {
        _sender.Options = Options();
        var cut = Render();

        cut.Find("button.reassign-action").Click();

        var query = _sender.Received.OfType<GetReassignOptionsQuery>().Single();
        (query.ActingRole, query.ActivityId).Should().Be((WombatRoles.Coordinator, 42));
        JSInterop.Invocations.Select(invocation => invocation.Identifier).Should().Contain("wombatDialog.showModal");
        var dialog = cut.Find("dialog");
        dialog.QuerySelector("h2")!.TextContent.Should().Be("Reassign this request from Thandi Zulu?");
        dialog.QuerySelector("p")!.TextContent.Should().Be(
            "Mini-CEX (Paediatrics) · PAED-004 · 2026-10-01 from Nomsa Mahlangu waits for Thandi Zulu. Whoever you choose has it " +
            "in their Activity inbox, and its wait starts again. Thandi Zulu and Nomsa Mahlangu are emailed too.");
        dialog.QuerySelectorAll("select#reassign-42-to option").Select(option => option.TextContent)
            .Should().Equal("Choose…", "Fatima Khumalo");
        dialog.QuerySelectorAll("button").Select(button => button.TextContent.Trim())
            .Should().Equal("Keep it with Thandi Zulu", "Reassign");
    }

    [Fact]
    public void ANoChoicePress_IsRefusedUnderThePicker_AndSendsNothing()
    {
        _sender.Options = Options();
        var cut = Render();
        cut.Find("button.reassign-action").Click();

        cut.Find("dialog button.btn-primary").Click();

        cut.Find("#reassign-42-to-err").TextContent.Should().Be("Choose who has it instead.");
        cut.Find("#reassign-42-to").GetAttribute("aria-describedby").Should().Be("reassign-42-to-err");
        _sender.Received.OfType<ReassignActivityCommand>().Should().BeEmpty();
    }

    [Fact]
    public void AGateRefusal_StaysInTheDialog_TheChoiceKept()
    {
        _sender.Options = Options();
        _sender.Answer = new ReassignActivityResult(
            ReassignOutcome.Refused, "Assessor: Sipho Ndlovu cannot be named as an assessor. Choose someone else.");
        var cut = Render();
        cut.Find("button.reassign-action").Click();
        cut.Find("#reassign-42-to").Change("khumalo");

        cut.Find("dialog button.btn-primary").Click();

        cut.WaitForAssertion(() => cut.Find("#reassign-42-to-err").TextContent.Should().Be(
            "Assessor: Sipho Ndlovu cannot be named as an assessor. Choose someone else."));
        var command = _sender.Received.OfType<ReassignActivityCommand>().Single();
        (command.ActingRole, command.NewNomineeUserId, command.ExpectedState, command.ExpectedUpdatedOn)
            .Should().Be((WombatRoles.Coordinator, "khumalo", "requested", UpdatedOn));
        _results.Should().BeEmpty("a refusal is the dialog's to show");
    }

    [Fact]
    public void AReassignment_ClosesTheDialog_AndIsHandedToTheHost()
    {
        _sender.Options = Options();
        _sender.Answer = new ReassignActivityResult(ReassignOutcome.Reassigned, null, "Thandi Zulu", "Fatima Khumalo");
        var cut = Render();
        cut.Find("button.reassign-action").Click();
        cut.Find("#reassign-42-to").Change("khumalo");

        cut.Find("dialog button.btn-primary").Click();

        cut.WaitForAssertion(() => _results.Should().ContainSingle());
        JSInterop.Invocations.Select(invocation => invocation.Identifier).Should().Contain("wombatDialog.close");
        ReassignWords.Detail(_results.Single()).Should().Be(
            "It is now with Fatima Khumalo, in their Activity inbox, and its wait starts again. Thandi Zulu is no longer named on it.");
    }

    [Fact]
    public void TheHistory_NamesAReassignmentsTwoPeople()
    {
        var reassign = new ActivityTransitionDto(
            7, "requested", "requested", "reassign", "Requested", "Requested", "Reassign", "smit", UpdatedOn, "On leave.", "{}",
            null, null, null)
        {
            ActorName = "Pieter Smit",
            ReassignedFromName = "Thandi Zulu",
            ReassignedToName = "Fatima Khumalo"
        };

        var cut = RenderComponent<ActivityHistory>(parameters => parameters.Add(history => history.Transitions, [reassign]));

        cut.FindAll("tbody tr").First().QuerySelectorAll("td").Select(cell => cell.TextContent.Trim()).Take(3)
            .Should().Equal("Reassign", "Thandi Zulu → Fatima Khumalo", "Pieter Smit");
        cut.Find(".history-note").TextContent.Should().Contain("On leave.");
    }

    // ---- T412: the activity page's Name another assessor ----

    [Fact]
    public void NameAnotherAssessor_SaysWhy_RefusesNoChoice_AndSendsTheAuthorsReassignment()
    {
        var options = new ReassignOptionsDto(
            42, "Assessor", "deleted_user_1", "Someone no longer in Wombat", false,
            [new ActivityCatalogueOption("khumalo", "Fatima Khumalo")], "requested", UpdatedOn);
        _sender.Answer = new ReassignActivityResult(ReassignOutcome.Reassigned, null, "Someone no longer in Wombat", "Fatima Khumalo");
        var cut = RenderComponent<RenominateCard>(parameters => parameters
            .Add(card => card.Options, options)
            .Add(card => card.OnResult, result => _results.Add(result)));

        cut.Find("h2").TextContent.Should().Be("Name another assessor");
        cut.Find("#renominate-body").TextContent.Should().Be(
            "Someone no longer in Wombat can no longer be named as assessor on this request. Choose someone else; they have it in their Activity inbox at once.");

        cut.Find("form").Submit();
        cut.Find("#renominate-to-err").TextContent.Should().Be("Choose who has it instead.");
        _sender.Received.Should().BeEmpty();

        cut.Find("#renominate-to").Change("khumalo");
        cut.Find("form").Submit();

        cut.WaitForAssertion(() => _results.Should().ContainSingle());
        var command = _sender.Received.OfType<ReassignActivityCommand>().Single();
        (command.ActingRole, command.ActivityId, command.NewNomineeUserId).Should().Be(((string?)null, 42, "khumalo"));
    }

    // ---- helpers ----

    private readonly List<ReassignActivityResult> _results = [];

    private IRenderedComponent<ReassignAction> Render()
        => RenderComponent<ReassignAction>(parameters => parameters
            .Add(action => action.Item, Row())
            .Add(action => action.ActingRole, WombatRoles.Coordinator)
            .Add(action => action.OnResult, result => _results.Add(result)));

    private static ActivitySummaryDto Row()
        => ActivityRows.Waiting(
                42, subjectName: "Nomsa Mahlangu", waitedDays: 8, overdue: true, since: UpdatedOn, epaCode: "PAED-004",
                observedOn: new DateOnly(2026, 10, 1)) with
            {
                Holder = new ActivityHolderDto(ActivityHolderKind.Person, "zulu", "Thandi Zulu", false, UpdatedOn),
                NomineeName = "Thandi Zulu",
                DisplayName = "Mini-CEX (Paediatrics) · PAED-004 · 2026-10-01"
            };

    private static ReassignOptionsDto Options()
        => new(42, "Assessor", "zulu", "Thandi Zulu", true, [new ActivityCatalogueOption("khumalo", "Fatima Khumalo")], "requested", UpdatedOn);

    private sealed class ScriptedSender : IScopedSender
    {
        public List<object> Received { get; } = [];

        public ReassignOptionsDto? Options { get; set; }

        public ReassignActivityResult Answer { get; set; } = ReassignActivityResult.NotFound;

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            Received.Add(request);
            object? answer = request switch
            {
                GetReassignOptionsQuery => Options,
                ReassignActivityCommand => Answer,
                _ => throw new NotSupportedException(request.GetType().Name)
            };
            return Task.FromResult((TResponse)answer!);
        }

        public Task Send(IRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }
}
