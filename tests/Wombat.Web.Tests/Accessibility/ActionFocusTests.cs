using System.Collections;
using System.Security.Claims;
using AngleSharp.Dom;
using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Features.Trainees;
using Wombat.Web.Components.Pages.Admin.Trainees;
using Microsoft.Extensions.Options;
using Wombat.Application.Common.Options;
using Wombat.Application.Features.Activities.Commands.DiscardActivityTypeDraft;
using Wombat.Application.Features.Activities.Commands.PublishActivityTypeDraft;
using Wombat.Application.Features.Activities.Commands.SaveActivityTypeDraft;
using Wombat.Application.Features.Activities.Commands.SaveActivityDraft;
using Wombat.Application.Features.Activities.Commands.TransitionActivity;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.GetActivityById;
using Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Accounts;
using Wombat.Application.Features.Adoptions;
using Wombat.Application.Features.Assessors;
using Wombat.Application.Features.Colleges;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Application.Features.Curricula;
using Wombat.Application.Features.DataRights;
using Wombat.Application.Features.DataRights.Commands;
using Wombat.Application.Features.DataRights.Queries;
using Wombat.Application.Features.Epas;
using Wombat.Application.Features.Epas.Commands.DeleteEntrustmentScale;
using Wombat.Application.Features.Epas.Commands.UpdateEntrustmentScale;
using Wombat.Application.Features.EntrustmentDecisions;
using Wombat.Application.Features.Institutions;
using Wombat.Application.Features.Institutions.Queries.GetCollegeTree;
using Wombat.Application.Features.Institutions.Queries.GetSpecialitiesList;
using Wombat.Application.Features.Institutions.Queries.GetSubSpecialitiesList;
using Wombat.Application.Features.Institutions.Commands.DeactivateInstitution;
using Wombat.Application.Features.Institutions.Commands.DeactivateSpeciality;
using Wombat.Application.Features.Institutions.Commands.DeactivateSubSpeciality;
using Wombat.Application.Features.Institutions.Commands.UpdateInstitution;
using Wombat.Application.Features.Institutions.Commands.UpdateSpeciality;
using Wombat.Application.Features.Institutions.Commands.UpdateSubSpeciality;
using Wombat.Application.Features.Institutions.Queries.GetInstitutionById;
using Wombat.Application.Features.Institutions.Queries.GetInstitutionsList;
using Wombat.Application.Features.Institutions.Queries.GetSpecialityById;
using Wombat.Application.Features.Institutions.Queries.GetSubSpecialitiesForSpeciality;
using Wombat.Application.Features.Invitations;
using Wombat.Domain.Invitations;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Application.Features.Reporting;
using Wombat.Application.Features.Scheduling;
using Wombat.Application.Features.Scheduling.Commands.DisableScheduledJob;
using Wombat.Application.Features.Scheduling.Commands.RunScheduledJobNow;
using Wombat.Application.Features.Scheduling.Queries.GetScheduledJobStatus;
using Wombat.Application.Scheduling;
using Wombat.Domain.Scheduling;
using Wombat.Application.Features.Sso;
using Wombat.Application.Features.Users;
using Wombat.Application.Features.Users.Commands.AddRoleToUser;
using Wombat.Application.Features.Users.Commands.RemoveRoleFromUser;
using Wombat.Application.Features.Users.Commands.ResetUserPassword;
using Wombat.Application.Features.Users.Commands.SetUserLockout;
using Wombat.Application.Features.Users.Queries.GetUserById;
using Wombat.Domain.Activities;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.DataRights;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.Account;
using Wombat.Web.Components.Pages.Activities;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;
using Wombat.Web.Components.Pages.Admin.Assessors;
using Wombat.Web.Components.Pages.Admin.Colleges;
using Wombat.Web.Components.Pages.Admin.CurriculumProgress;
using Wombat.Web.Components.Pages.Admin.Curricula;
using Wombat.Web.Components.Pages.Admin.DataRights;
using Wombat.Web.Components.Pages.Admin.EntrustmentScales;
using Wombat.Web.Components.Pages.Admin.Epas;
using Wombat.Web.Components.Pages.Admin.Institutions;
using Wombat.Web.Components.Pages.Admin.Invitations;
using Wombat.Web.Components.Pages.Admin.Jobs;
using Wombat.Web.Components.Pages.Admin.Sso;
using Wombat.Web.Components.Pages.Admin.Users;
using Wombat.Web.Components.Pages.CommitteeDecisions;
using Wombat.Web.Components.Pages.Portfolio;
using Wombat.Web.Components.Pages.Profile;
using Wombat.Web.Components.Shared;
using Wombat.Web.Services;
using Wombat.Web.Tests.Activities;
using RebuildCommand = Wombat.Application.Features.Activities.Commands.RebuildCurriculumProgress.RebuildCurriculumProgressCommand;
using RebuildResult = Wombat.Application.Features.Activities.Commands.RebuildCurriculumProgress.RebuildCurriculumProgressResult;

namespace Wombat.Web.Tests.Accessibility;

/// <summary>
/// T234: a button keeps the keyboard focus while its own action runs, and once the action is done its result takes the
/// focus. A refusal leaves the focus where it was.
/// </summary>
/// <remarks>
/// <para>
/// Until T234 page after page disabled its own button while its action ran, so a keyboard user who pressed Save found
/// the focus on the page body: a browser drops the focus of a button it disables. Where the button survived, it came
/// back enabled with the focus nowhere; where the action took it away (a cleared choice, a rebuilt form, a row gone), the
/// focus stayed lost. A status that arrives on its own is often not read either. Now the pressed button stays enabled,
/// a second press sends nothing (the in-flight flag, T202), and a done action moves the focus to its result region
/// (<see cref="ActionResult" />, DESIGN.md § Button system).
/// </para>
/// <para>
/// Each page is a scenario: how to render it, which button is pressed and how, and which request the test holds open
/// until it releases or refuses it. That request is the window a second press falls into.
/// </para>
/// </remarks>
public sealed class ActionFocusTests : TestContext
{
    /// <summary>What <see cref="ElementReference" />.FocusAsync calls.</summary>
    private const string FocusIdentifier = "Blazor._internal.domWrapper.focus";

    private const string Refusal = "Refused for the test.";

    private static readonly DateTime Created = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private readonly TestAuthorizationContext _auth;

    // How many focus calls a scenario's own setup made; FocusCalls() counts only those after (IgnoreFocusSoFar).
    private int _focusCallsBefore;

    public ActionFocusTests()
    {
        _auth = this.AddTestAuthorization();
        SignIn(WombatRoles.Administrator);

        // Dialogs and downloads call into the browser; neither is what these tests are about.
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    public static TheoryData<string> AllScenarios()
    {
        var data = new TheoryData<string>();
        foreach (var name in Scenarios.Keys)
        {
            data.Add(name);
        }

        return data;
    }

    public static TheoryData<string> ScenariosThatStay()
    {
        var data = new TheoryData<string>();
        foreach (var (name, scenario) in Scenarios)
        {
            if (scenario.LeavesFor is null)
            {
                data.Add(name);
            }
        }

        return data;
    }

    public static TheoryData<string> ScenariosThatLeave()
    {
        var data = new TheoryData<string>();
        foreach (var (name, scenario) in Scenarios)
        {
            if (scenario.LeavesFor is not null)
            {
                data.Add(name);
            }
        }

        return data;
    }

    public static TheoryData<string> RefusableScenarios()
    {
        var data = new TheoryData<string>();
        foreach (var (name, scenario) in Scenarios)
        {
            if (scenario.CanBeRefused)
            {
                data.Add(name);
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(AllScenarios))]
    public void WhileTheActionRuns_ItsButtonStaysEnabled_AndASecondPressSendsNothing(string name)
    {
        var scenario = Scenarios[name];
        var hold = new Hold();
        var cut = scenario.Render(this, hold);
        scenario.Button(cut).HasAttribute("aria-disabled").Should().BeFalse("nothing is running yet");

        scenario.Press(cut);
        cut.WaitForAssertion(() => hold.Count.Should().Be(1));

        scenario.Button(cut).HasAttribute("disabled").Should().BeFalse(
            "the button has the focus, and a browser drops the focus of a button it disables, to the page (T234)");
        scenario.Button(cut).GetAttribute("aria-disabled").Should().Be("true",
            "a screen reader is told that a second press does nothing; a changed label on the focused button is often " +
            "not read (T234 review)");

        scenario.Press(cut);
        hold.Count.Should().Be(1, "a press while the action runs must send nothing");

        hold.Release();
        if (scenario.LeavesFor is { } destination)
        {
            cut.WaitForAssertion(() => Services.GetRequiredService<NavigationManager>().Uri.Should().EndWith(destination));
        }
        else
        {
            cut.WaitForAssertion(() => FocusCalls().Should().NotBeEmpty());
        }

        hold.Count.Should().Be(1);
    }

    [Theory]
    [MemberData(nameof(ScenariosThatStay))]
    public void OnceTheActionIsDone_ItsResultTakesTheFocus(string name)
    {
        var scenario = Scenarios[name];
        var hold = new Hold();
        var cut = scenario.Render(this, hold);

        scenario.Press(cut);
        cut.WaitForAssertion(() => hold.Count.Should().Be(1));
        FocusCalls().Should().BeEmpty("nothing has answered yet");

        hold.Release();

        // bUnit on .NET 10 leaves an element's blazor:elementReference empty in the markup, so the focused reference is
        // matched to the region's own. The region is found once the result is drawn: the committee review draws it beside
        // the control the result answers, so it is in the page only then (T361, round 3 item 15).
        IRenderedComponent<ActionResult>? region = null;
        cut.WaitForAssertion(() =>
        {
            region = cut.FindComponent<ActionResult>();
            FocusCalls().Should().ContainSingle()
                .Which.Arguments[0].Should().BeOfType<ElementReference>()
                .Which.Id.Should().Be(region.Instance.Element.Id);
        });
        region!.Find(".action-result").TextContent.Trim().Should().NotBeEmpty("the focus reads the result out");
        region!.Find(".action-result").GetAttribute("tabindex").Should().Be("-1");
    }

    [Theory]
    [MemberData(nameof(ScenariosThatLeave))]
    public void OnceAnActionThatLeavesThePageIsDone_ItMovesNoFocus_TheNextPageHasIt(string name)
    {
        var scenario = Scenarios[name];
        var hold = new Hold();
        var cut = scenario.Render(this, hold);

        scenario.Press(cut);
        cut.WaitForAssertion(() => hold.Count.Should().Be(1));

        hold.Release();

        cut.WaitForAssertion(() => Services.GetRequiredService<NavigationManager>().Uri.Should().EndWith(scenario.LeavesFor!));
        FocusCalls().Should().BeEmpty("the page it leaves for moves the focus to its heading (FocusOnNavigate)");
    }

    /// <summary>
    /// T399: an exception that is no refusal (the framework's, written for a developer) is never shown in its own text on
    /// any of these pages: each says its own fixed words instead, and the failure goes to the log.
    /// </summary>
    [Theory]
    [MemberData(nameof(RefusableScenarios))]
    public void OnceTheActionFails_ThePageSaysSo_NeverInTheExceptionsText(string name)
    {
        var scenario = Scenarios[name];
        var hold = new Hold();
        var cut = scenario.Render(this, hold);

        scenario.Press(cut);
        cut.WaitForAssertion(() => hold.Count.Should().Be(1));

        hold.Fail();

        cut.WaitForAssertion(() => cut.FindAll(".alert.alert-danger").Should().NotBeEmpty());
        cut.Find(".alert.alert-danger").TextContent.Should().NotBeNullOrWhiteSpace("the page says the action failed");
        cut.Markup.Should().NotContain(Hold.FailureText, "a failure's text is written for a developer");
    }

    [Theory]
    [MemberData(nameof(RefusableScenarios))]
    public void OnceTheActionIsRefused_TheRefusalIsShown_AndTheFocusStaysWhereItWas(string name)
    {
        var scenario = Scenarios[name];
        var hold = new Hold();
        var cut = scenario.Render(this, hold);

        scenario.Press(cut);
        cut.WaitForAssertion(() => hold.Count.Should().Be(1));

        hold.Refuse();

        cut.WaitForAssertion(() => cut.Find(".alert.alert-danger").TextContent.Should().Contain(Refusal));
        cut.Find(".alert.alert-danger").GetAttribute("role").Should().Be("alert", "a refusal is read at once");

        if (scenario.RefusalTakesFocus)
        {
            cut.WaitForAssertion(() => FocusCalls().Should().ContainSingle());
        }
        else
        {
            FocusCalls().Should().BeEmpty("the button that was pressed is still there, enabled, with the focus");
            scenario.Button(cut).HasAttribute("disabled").Should().BeFalse();
            scenario.Button(cut).HasAttribute("aria-disabled").Should().BeFalse("its action has answered");
        }
    }

    /// <summary>
    /// T234. A certificate's Download button was disabled, with every other, while it generated. A download says what it
    /// did itself, and a refusal is an alert, so the focus stays on the button pressed: only the others are disabled.
    /// </summary>
    [Fact]
    public void WhileACertificateIsGenerated_ItsButtonStaysEnabled_TheOthersAreNot_AndASecondPressSendsNothing()
    {
        SignIn(WombatRoles.Trainee);
        var hold = new Hold();
        var cut = Page<MyAuthorisations>(new Sender(
            hold,
            request => request is DownloadEntrustmentCertificateCommand,
            request => request switch
            {
                GetDecisionsForTraineeQuery => new[] { Decision(1, "PAED-001"), Decision(2, "PAED-002") },
                DownloadEntrustmentCertificateCommand => new EntrustmentCertificateResult([1, 2, 3], "star.pdf", "hash-1"),
                _ => null
            }));

        DownloadButtons(cut)[0].Click();

        cut.WaitForAssertion(() => DownloadButtons(cut)[0].TextContent.Trim().Should().Be("Generating…"));
        DownloadButtons(cut)[0].HasAttribute("disabled").Should().BeFalse("it has the focus (T234)");
        DownloadButtons(cut)[0].GetAttribute("aria-disabled").Should().Be("true", "a second press does nothing (T234 review)");
        DownloadButtons(cut)[1].HasAttribute("disabled").Should().BeTrue();

        DownloadButtons(cut)[0].Click();
        hold.Count.Should().Be(1, "a press while the certificate is generated sends nothing");

        hold.Release();

        cut.WaitForAssertion(() => DownloadButtons(cut).Should().OnlyContain(button => !button.HasAttribute("disabled")));
        DownloadButtons(cut).Should().OnlyContain(button => !button.HasAttribute("aria-disabled"));
        FocusCalls().Should().BeEmpty("the focus never left the button");
        hold.Count.Should().Be(1);
    }

    // ---- T239 review: the names of repeated actions outside a table ----
    //
    // These pages' repeated buttons sit in cards and lists, not a table's rows, so the source scan
    // (Design/RowActionMarkupTests) does not see them. They are here for the fixtures: each page renders as its focus
    // scenarios do.

    /// <summary>
    /// T239. Every card's button read "Download certificate". At rest each is named by its EPA; while its certificate is
    /// generated, by what it then says, "Generating…", as a sighted user reads it; and named again once it is done.
    /// </summary>
    [Fact]
    public void EachCertificatesDownload_IsNamedByItsEpa_AndWhileItRuns_ByWhatItSays()
    {
        SignIn(WombatRoles.Trainee);
        var hold = new Hold();
        var cut = Page<MyAuthorisations>(new Sender(
            hold,
            request => request is DownloadEntrustmentCertificateCommand,
            request => request switch
            {
                GetDecisionsForTraineeQuery => new[] { Decision(1, "PAED-001"), Decision(2, "PAED-002") },
                DownloadEntrustmentCertificateCommand => new EntrustmentCertificateResult([1, 2, 3], "star.pdf", "hash-1"),
                _ => null
            }));

        DownloadButtons(cut).Select(button => AccessibleNames.NameOf(cut, button))
            .Should().Equal("Download certificate for PAED-001", "Download certificate for PAED-002");

        DownloadButtons(cut)[0].Click();
        cut.WaitForAssertion(() => DownloadButtons(cut)[0].TextContent.Trim().Should().Be("Generating…"));
        // T366 (C19, board R3-5): while it runs its name keeps its EPA and says it is generating.
        DownloadButtons(cut).Select(button => AccessibleNames.NameOf(cut, button))
            .Should().Equal("Download certificate for PAED-001, generating", "Download certificate for PAED-002");

        hold.Release();
        cut.WaitForAssertion(() => DownloadButtons(cut).Select(button => AccessibleNames.NameOf(cut, button))
            .Should().Equal("Download certificate for PAED-001", "Download certificate for PAED-002"));
    }

    /// <summary>
    /// T239. Each of a user's roles had a "Remove" button, and a screen reader read "Remove" for every one. (Trainee has no
    /// Remove since T303: admission grants it and Mark complete takes it away, UserDetailTraineeRoleTests.)
    /// </summary>
    [Fact]
    public void EachRolesRemove_IsNamedByTheRoleItRemoves()
    {
        var cut = UserDetailPage(new Hold(), _ => false, User() with { Roles = [WombatRoles.Coordinator, WombatRoles.Assessor] });

        // T376 (flow 12, P02): "Remove ‹role› from ‹name›", the role by its label (Q14), each Remove… opening its dialog.
        cut.FindAll("button").Where(button => button.TextContent.Trim() == "Remove…" && button.Closest("dialog") is null)
            .Select(button => AccessibleNames.NameOf(cut, button))
            .Should().Equal("Remove Coordinator from Rene Registrar", "Remove Assessor from Rene Registrar");
    }

    /// <summary>T239. A review stages one decision an EPA, and each staged decision's Remove is named by it.</summary>
    [Fact]
    public void EachStagedDecisionsRemove_IsNamedByItsEpa()
    {
        // T361 (round 3 item 17): each staged decision's Remove… is in its agenda line.
        var review = Review(CommitteeReviewState.InProgress);
        review = review with
        {
            Agenda = review.Agenda! with
            {
                Lines = [.. review.Agenda.Lines, AgendaLine(2, "PAED-002", CommitteeAgendaLineStatus.Due, CommitteeAgendaLineState.Due)]
            }
        };
        var cut = ReviewPage(new Hold(), _ => false, review, review,
            [PendingStar(), PendingStar() with { Id = 10, EpaId = 2, EpaCode = "PAED-002", EpaTitle = "EPA 2" }]);

        cut.FindAll("button").Where(button => button.TextContent.Trim() == "Remove…")
            .Select(button => AccessibleNames.NameOf(cut, button))
            .Should().Equal("Remove the staged decision on PAED-001", "Remove the staged decision on PAED-002");
    }

    /// <summary>
    /// T239. A trainee's own requests: Withdraw names the request, and Download names what it downloads, the request's
    /// export, not the request (T239 review); in SAST since T387 (Q9).
    /// </summary>
    [Fact]
    public void EachOwnRequestsActions_NameTheRequest_AndDownloadNamesItsExport()
    {
        var withdrawable = new MyDataRightsRequestDto(
            RequestId, Created, DataRightsRequestType.Access, DataRightsRequestStatus.Submitted, null, null, null, []);
        var cut = Page<DataRights>(new Sender(new Hold(), _ => false, request => request switch
        {
            GetObjectionFlagsQuery => new ObjectionFlagsDto(false),
            GetMyDataRightsRequestsQuery => new MyDataRightsDto(null,
            [
                withdrawable,
                withdrawable with
                {
                    Id = new Guid("6a1f0000-0000-0000-0000-000000000002"),
                    RequestedOn = Created.AddHours(3),
                    Type = DataRightsRequestType.Export,
                    Status = DataRightsRequestStatus.Completed
                }
            ]),
            _ => null
        }));
        cut.WaitForState(() => cut.FindAll("tbody a.btn").Count == 1);

        cut.FindAll("tbody button.btn, tbody a.btn").Select(control => AccessibleNames.NameOf(cut, control)).Should().Equal(
            "Withdraw the Access request made 2026-01-01 02:00 SAST",
            "Download the export of the Export request made 2026-01-01 05:00 SAST");
    }

    /// <summary>
    /// T234 review. A confirmed action runs with its dialog open and the focus on the dialog's confirm button, which, like
    /// every button whose own action runs, stays enabled, says it is unavailable, and sends nothing on a second press.
    /// Cancel would race the action, so it is disabled until the action answers.
    /// </summary>
    [Fact]
    public void WhileAConfirmedActionRuns_TheConfirmButtonStaysEnabled_SaysItIsUnavailable_AndASecondPressSendsNothing()
    {
        var hold = new Hold();
        var cancelled = 0;
        var cut = RenderComponent<ConfirmDialog>(parameters => parameters
            .Add(dialog => dialog.Title, "Deactivate this EPA?")
            .Add(dialog => dialog.ConfirmLabel, "Deactivate")
            .Add(dialog => dialog.OnConfirm, () => hold.Next())
            .Add(dialog => dialog.OnCancel, () => cancelled++));

        IElement Confirm() => cut.FindAll("dialog button").Single(button => button.TextContent.Trim() == "Deactivate");
        IElement Cancel() => cut.FindAll("dialog button").Single(button => button.TextContent.Trim() == "Cancel");
        Confirm().HasAttribute("aria-disabled").Should().BeFalse();

        Confirm().Click();
        cut.WaitForAssertion(() => hold.Count.Should().Be(1));

        Confirm().HasAttribute("disabled").Should().BeFalse("it has the focus");
        Confirm().GetAttribute("aria-disabled").Should().Be("true");
        Cancel().HasAttribute("disabled").Should().BeTrue("closing the dialog would race the action");

        Confirm().Click();
        hold.Count.Should().Be(1, "a press while the action runs sends nothing");

        hold.Release();

        cut.WaitForAssertion(() => Confirm().HasAttribute("aria-disabled").Should().BeFalse());
        Cancel().HasAttribute("disabled").Should().BeFalse();
        cancelled.Should().Be(0);
        hold.Count.Should().Be(1);
    }

    /// <summary>
    /// T394 fix pass (pages S2). Save with the box unticked on a record stored active or open asks Deactivate…'s or Hold
    /// back…'s question first (D56, N20); Cancel and Escape give the focus back to Save, the control that asked, never to
    /// the Deactivate… or Hold back… beside it. The dialog's script is told so as it opens, for a browser whose clicked
    /// button never took the focus (T366, D6). The College, speciality and sub-speciality records have no box since T401:
    /// their state is a Status section's, as the institution's.
    /// </summary>
    [Theory]
    [InlineData("EpaEdit Save", "epa-active", "epa-save")]
    [InlineData("CurriculumEdit Save", "curriculum-open", "curriculum-save")]
    public void SavesQuestion_ReturnsTheFocusToSave(string name, string boxId, string saveId)
    {
        var scenario = Scenarios[name];
        var hold = new Hold();
        var cut = scenario.Render(this, hold);
        scenario.Button(cut).Id.Should().Be(saveId);

        cut.Find($"#{boxId}").Change(false);
        scenario.Press(cut);

        cut.WaitForAssertion(() => JSInterop.Invocations.Should().ContainSingle(call => call.Identifier == "wombatDialog.showModal")
            .Which.Arguments[1].Should().Be(saveId, "Cancel returns the focus to the Save that asked"));
        hold.Count.Should().Be(0, "nothing is sent until the question is answered");
    }

    private static IReadOnlyList<IElement> DownloadButtons(IRenderedFragment cut)
        => cut.FindAll(".detail-card button").ToList();

    private static EntrustmentDecisionDto Decision(int id, string epaCode)
        => new(id, "admin-1", 100 + id, epaCode, $"{epaCode} title", true, 3, "3a", 3, new DateOnly(2026, 7, 1), null, 30,
            "chair-1", "Consistent across the period.", EntrustmentDecisionStatus.Active, null, null, null, null, []);

    // ---- scenarios ----

    /// <param name="Render">Renders the page, ready to act, with its server answering from <paramref name="Render" />'s hold.</param>
    /// <param name="Button">The button the scenario presses.</param>
    /// <param name="Press">Presses it, filling in whatever the action needs first.</param>
    /// <param name="RefusalTakesFocus">A refusal leaves the button disabled, so its result takes the focus too.</param>
    /// <param name="CanBeRefused">The page reports a refusal of this request.</param>
    /// <param name="LeavesFor">Where a done action goes (a clone): the page it leaves for moves the focus, so it moves none.</param>
    private sealed record Scenario(
        Func<ActionFocusTests, Hold, IRenderedFragment> Render,
        Func<IRenderedFragment, IElement> Button,
        Action<IRenderedFragment> Press,
        bool RefusalTakesFocus = false,
        bool CanBeRefused = true,
        string? LeavesFor = null);

    private static readonly IReadOnlyDictionary<string, Scenario> Scenarios = new Dictionary<string, Scenario>
    {
        ["InstitutionEdit Save"] = new(
            (test, hold) => test.Page<InstitutionEdit>(
                new Sender(hold, request => request is UpdateInstitutionCommand, request => request switch
                {
                    GetInstitutionByIdQuery => Institution(),
                    UpdateInstitutionCommand => Institution(),
                    _ => null
                }),
                parameters => parameters.Add(page => page.Id, 4)),
            SubmitButton,
            Submit,
            // T376 (flow 12, S22): a refusal is the command's typed one, under its field and focused (I08), and any other
            // exception, as this test's refusal is, is an unexpected failure in fixed words (T329):
            // InstitutionEditRecordTests holds both.
            CanBeRefused: false),

        // T302, T264: Deactivate… is offered to those the Administrator policy admits, and asks first. The dialog's confirm
        // button has the focus while the deactivation runs, so it is the button held to the rule.
        ["InstitutionEdit Deactivate"] = new(
            (test, hold) =>
            {
                test._auth.SetPolicies("Administrator");
                return test.Page<InstitutionEdit>(
                    new Sender(hold, request => request is DeactivateInstitutionCommand, request => request switch
                    {
                        GetInstitutionByIdQuery => Institution(),
                        _ => null
                    }),
                    parameters => parameters.Add(page => page.Id, 4));
            },
            // T400 (flow 18, M1): Deactivate… in the record's Status section asks in the action mode; its confirm runs the
            // deactivation. A failure is T23's fixed words, never a refusal's (InstitutionEditStatusTests holds it).
            cut => InDialog(cut, "Deactivate"),
            cut => Confirm(cut, "Deactivate…", "Deactivate"),
            CanBeRefused: false),

        // T394 (flow 16, S13): a speciality's and a sub-speciality's Save returns to the College's tree by its token, which
        // writes and focuses the result there (CollegeTreePageTests). A refusal is a field's or fixed words (T272):
        // SpecialityPageTests and SubSpecialityPageTests hold both.
        ["SpecialityEdit Save"] = new(
            (test, hold) => test.Page<SpecialityEdit>(
                new Sender(hold, request => request is UpdateSpecialityCommand, request => request switch
                {
                    GetCollegeTreeQuery => CollegeTree(),
                    UpdateSpecialityCommand => Speciality(),
                    _ => null
                }),
                parameters => parameters.Add(page => page.CollegeId, 1).Add(page => page.Id, 5)),
            SubmitButton,
            Submit,
            CanBeRefused: false,
            LeavesFor: "/admin/colleges/1/specialities?saved=speciality:5"),

        ["SubSpecialityEdit Save"] = new(
            (test, hold) => test.Page<SubSpecialityEdit>(
                new Sender(hold, request => request is UpdateSubSpecialityCommand, request => request switch
                {
                    GetSpecialityByIdQuery => Speciality(),
                    GetCollegeTreeQuery => CollegeTree(),
                    UpdateSubSpecialityCommand => SubSpeciality(),
                    _ => null
                }),
                parameters => parameters.Add(page => page.SpecialityId, 5).Add(page => page.Id, 9)),
            SubmitButton,
            Submit,
            CanBeRefused: false,
            LeavesFor: "/admin/colleges/1/specialities?saved=sub:9"),

        ["CollegeEdit Save"] = new(
            (test, hold) => test.Page<CollegeEdit>(
                new Sender(hold, request => request is UpdateCollegeCommand, request => request switch
                {
                    GetCollegeByIdQuery => College(),
                    UpdateCollegeCommand => College(),
                    _ => null
                }),
                parameters => parameters.Add(page => page.Id, 1)),
            SubmitButton,
            Submit,
            // T394 (flow 16, lane B): a refusal is the command's typed one, under its field and focused, and any other
            // exception, as this test's is, the fixed sentence (T272): CollegePageTests holds both.
            CanBeRefused: false),

        ["CollegeEdit Deactivate"] = new(
            (test, hold) => test.Page<CollegeEdit>(
                new Sender(hold, request => request is DeactivateCollegeCommand, request => request switch
                {
                    GetCollegeByIdQuery => College(),
                    _ => null
                }),
                parameters => parameters.Add(page => page.Id, 1)),
            // T394 (D56): Deactivate… asks first; its dialog's confirm runs the deactivation.
            cut => InDialog(cut, "Deactivate"),
            cut => Confirm(cut, "Deactivate…", "Deactivate"),
            CanBeRefused: false),

        // T401: Reactivate… in the record's Status section asks first; its confirm runs the reactivation, as the institution's.
        ["CollegeEdit Reactivate"] = new(
            (test, hold) => test.Page<CollegeEdit>(
                new Sender(hold, request => request is ReactivateCollegeCommand, request => request switch
                {
                    GetCollegeByIdQuery => College() with { IsActive = false },
                    _ => null
                }),
                parameters => parameters.Add(page => page.Id, 1)),
            cut => InDialog(cut, "Reactivate"),
            cut => Confirm(cut, "Reactivate…", "Reactivate"),
            CanBeRefused: false),

        // T394 (flow 16, lane C): the page reads the South African day for a new version's start (N6), so it is given a clock.
        ["CurriculumEdit Save"] = new(
            (test, hold) => test.WithSystemClockForCurriculum().Page<CurriculumEdit>(
                new Sender(hold, request => request is UpdateCurriculumCommand, request => request switch
                {
                    GetCurriculumByIdQuery or UpdateCurriculumCommand => Curriculum(),
                    _ => null
                }),
                parameters => parameters.Add(page => page.Id, 2)),
            cut => cut.FindAll("form").First().QuerySelector("button[type=submit]")!,
            cut => cut.FindAll("form").First().Submit(),
            // T394 (T393): any failure but a field's is the fixed sentence, never the refusal's text: CurriculumPageTests.
            CanBeRefused: false),

        // T392 (flow 15, lane C): an EPA's Save, Deactivate…'s confirm and a reactivating Save. A refusal is a field's,
        // under it and focused, and any other failure the fixed sentence (T329): EpaPageTests and EpaEditDeactivationTests.
        ["EpaEdit Save"] = new(
            (test, hold) => test.Page<EpaEdit>(
                new Sender(hold, request => request is UpdateEpaCommand, request => request switch
                {
                    GetEpaPageQuery => EpaPage(isActive: true),
                    UpdateEpaCommand => new UpdateEpaResult(EpaPage(isActive: true).Epa!, 0),
                    _ => null
                }),
                parameters => parameters.Add(page => page.Id, 17)),
            SubmitButton,
            Submit,
            CanBeRefused: false),

        ["EpaEdit Deactivate"] = new(
            (test, hold) => test.Page<EpaEdit>(
                new Sender(hold, request => request is DeactivateEpaCommand, request => request switch
                {
                    GetEpaPageQuery => EpaPage(isActive: true),
                    _ => null
                }),
                parameters => parameters.Add(page => page.Id, 17)),
            cut => InDialog(cut, "Deactivate"),
            cut => Confirm(cut, "Deactivate…", "Deactivate"),
            CanBeRefused: false),

        ["EpaEdit Reactivate"] = new(
            (test, hold) => test.Page<EpaEdit>(
                new Sender(hold, request => request is UpdateEpaCommand, request => request switch
                {
                    GetEpaPageQuery => EpaPage(isActive: false),
                    UpdateEpaCommand => new UpdateEpaResult(EpaPage(isActive: true).Epa!, 1),
                    _ => null
                }),
                parameters => parameters.Add(page => page.Id, 17)),
            SubmitButton,
            cut =>
            {
                cut.Find("#epa-active").Change(true);
                Submit(cut);
            },
            CanBeRefused: false),

        ["EntrustmentScaleEdit Save"] = new(
            (test, hold) => test.Page<EntrustmentScaleEdit>(
                new Sender(hold, request => request is UpdateEntrustmentScaleCommand, request => request switch
                {
                    GetEntrustmentScaleByIdQuery => Scale(),
                    // T253: a save answers with the scale and any rename warning.
                    UpdateEntrustmentScaleCommand => new UpdateEntrustmentScaleResult(Scale(), null),
                    _ => null
                }),
                parameters => parameters.Add(page => page.Id, 3)),
            SubmitButton,
            Submit,
            // T394 (flow 16, lane B): the levels' refusals are the command's typed ones, worded by the page, and a field's
            // under its field; any other exception is the fixed sentence (T393): EntrustmentScalePageTests holds them.
            CanBeRefused: false),

        // T394 (Q11): Delete… asks first, and its dialog's Delete scale deletes; the result (or the refusal) takes the
        // focus once the dialog has closed.
        ["EntrustmentScalesList Delete… confirm"] = new(
            (test, hold) => test.Page<EntrustmentScalesList>(
                new Sender(hold, request => request is DeleteEntrustmentScaleCommand, request => request switch
                {
                    GetEntrustmentScalesListQuery => new[] { Scale() },
                    _ => null
                })),
            cut => InDialog(cut, "Delete scale"),
            cut => Confirm(cut, "Delete…", "Delete scale"),
            CanBeRefused: false),

        // T376 (flow 12, lane T): the old assessor form became a redirect (S10); training is saved in the user page's
        // Assessor training section, opened at ?section=training (T03), whose result takes the focus (T04, T07).
        ["AssessorTrainingSection Save training"] = new(
            (test, hold) => test.Page<AssessorTrainingSection>(
                new Sender(hold, request => request is CreateOrUpdateAssessorProfileCommand, request => request switch
                {
                    CreateOrUpdateAssessorProfileCommand => AssessorProfile(),
                    _ => null
                }),
                parameters => parameters
                    .Add(section => section.UserId, "assessor-1")
                    .Add(section => section.PersonName, "Asa Assessor")
                    .Add(section => section.HoldsAssessor, true)
                    .Add(section => section.Open, true)),
            cut => Named(cut, "Save training"),
            cut =>
            {
                cut.Find("#training-status-3").Change(AssessorTrainingStatus.Trained.ToString());
                cut.Find("#training-qualifications").Change("FCPaed");
                Named(cut, "Save training").Click();
            },
            CanBeRefused: false),

        // Change password (/account/change-password), Save name and Remove on My account (/account/profile) and Verify on the
        // export check (/portfolio/verify) are not here: since T265 (My account since the review of the t335 branch) each is
        // a form the browser sends, and its result arrives with the page it loads (ActionResult.FocusOnLoad; My account
        // focuses it once the circuit has drawn the page, T339).
        // Account/ChangePasswordPageTests, Account/ProfilePageTests and Portfolio/VerifyExportPageTests hold them to the rule.

        // T392 (flow 15, Q1, Q6): adoption is on Curricula, by rows. A first adoption of a discipline asks nothing; one that
        // supersedes asks first, and the dialog's confirm has the focus while it runs. The result takes the focus at the
        // page's top. A refusal is typed and goes to the open section's own result, focused, and any other failure is the
        // fixed sentence there (T329): CurriculaAdoptionPageTests holds both, so neither is this table's "stays where it was".
        ["CurriculaList Adopt"] = new(
            (test, hold) => test.CurriculaPage(hold, AdoptionRelation.None),
            cut => Named(cut, "Adopt"),
            cut => Named(cut, "Adopt").Click(),
            CanBeRefused: false),

        ["CurriculaList Adopt… confirm"] = new(
            (test, hold) => test.CurriculaPage(hold, AdoptionRelation.Newer),
            // The dialog's confirm is named for the row only once Adopt… has opened it, so it is found by its place.
            cut => cut.Find("dialog .form-actions .btn-primary"),
            cut => Confirm(cut, "Adopt…", "Adopt 11.2"),
            CanBeRefused: false),

        // T373 (flow 11, Q1): the issue is Invite a person's. A refusal sits under its field, which takes the focus
        // (InviteAPersonTests), so it is not this table's "stays where it was".
        ["InviteAPerson Issue invitation"] = new(
            (test, hold) =>
            {
                test.Services.AddSingleton(Options.Create(new WombatOptions { BaseUrl = "https://wombat.test" }));
                return test.Page<InviteAPerson>(
                    new Sender(hold, request => request is IssueInvitationCommand, request => request switch
                    {
                        GetInstitutionsListQuery => new[] { new InstitutionDto(4, "Groote Schuur Hospital", "GSH", null, true, Created) },
                        GetCollegesListQuery => Array.Empty<CollegeDto>(),
                        GetSpecialitiesListQuery => Array.Empty<SpecialityDto>(),
                        GetSubSpecialitiesListQuery => Array.Empty<SubSpecialityDto>(),
                        IssueInvitationCommand => new IssuedInvitationResult(1, "token-1") { ExpiresOn = new DateOnly(2026, 1, 15) },
                        _ => null
                    }));
            },
            SubmitButton,
            cut =>
            {
                cut.Find("#invitation-email").Change("registrar@hospital.test");
                if (cut.Find("#role-coordinator") is { } coordinator && !coordinator.HasAttribute("checked"))
                {
                    coordinator.Change(true);
                }

                if (cut.FindAll("#invitation-institution").Count == 1)
                {
                    cut.Find("#invitation-institution").Change("4");
                }

                Submit(cut);
            },
            CanBeRefused: false),

        ["GroupMappings Add mapping"] = new(
            (test, hold) =>
            {
                test.Services.AddSingleton(Options.Create(new SsoOptions
                {
                    Providers = [new SsoProviderOptions { Key = "hospital", DisplayName = "Hospital sign-in", InstitutionId = 4 }]
                }));
                return test.Page<GroupMappings>(
                    new Sender(hold, request => request is CreateSsoGroupMappingCommand, request => request switch
                    {
                        GetInstitutionsListQuery => new[] { Institution() },
                        _ => null
                    }));
            },
            SubmitButton,
            cut =>
            {
                // T376 (flow 12, M8): the institution is the provider's, read out; Coordinator asks no speciality.
                cut.Find("#mapping-group-id").Change("group-1");
                cut.Find("#mapping-group-name").Change("Registrars");
                cut.Find("#mapping-role").Change(WombatRoles.Coordinator);
                Submit(cut);
            },
            // T376 (S22, O06): the command's refusals are typed, under Wombat role or in the result; any other exception,
            // as this test's refusal is, is an unexpected failure in fixed words (T329): GroupMappingsPageTests holds both.
            CanBeRefused: false),

        // T376 (flow 12, Q5, T264): Lock out… confirms; the dialog's "Lock out ‹name›" is the action, and its result or
        // refusal shows in Lockout, focused, once the dialog has closed.
        ["UserDetail Lock out"] = new(
            (test, hold) => test.UserDetailPage(hold, request => request is SetUserLockoutCommand),
            cut => InDialog(cut, "Lock out Rene Registrar"),
            cut => Confirm(cut, "Lock out…", "Lock out Rene Registrar"),
            RefusalTakesFocus: true),

        // T376 (M2, F11): Add a role… opens its note panel; a role that needs no scope, then Add role. A refusal that is no
        // field's shows in Roles and scope, focused.
        ["UserDetail Add role"] = new(
            (test, hold) =>
            {
                // The panel open before the scenario acts: its Add role is the button pressed.
                var page = test.UserDetailPage(hold, request => request is AddRoleToUserCommand);
                page.Find("#add-role-toggle").Click();
                return page;
            },
            cut => Named(cut, "Add role"),
            cut =>
            {
                if (cut.FindAll("#add-role-panel").Count == 0)
                {
                    cut.Find("#add-role-toggle").Click();
                }

                if (cut.Find("#add-role-coordinator").HasAttribute("checked") == false)
                {
                    cut.Find("#add-role-coordinator").Change(WombatRoles.Coordinator);
                }

                Named(cut, "Add role").Click();
            },
            RefusalTakesFocus: true),

        ["UserDetail Reset password"] = new(
            (test, hold) => test.UserDetailPage(hold, request => request is ResetUserPasswordCommand),
            cut => Named(cut, "Reset password"),
            cut =>
            {
                cut.Find("#reset-password-input").Input("A-long-password-1");
                Named(cut, "Reset password").Click();
            },
            // The refusal shows in Password and takes the focus (T376): the password is cleared once the reset has answered.
            RefusalTakesFocus: true),

        // My data rights (T387, flow 14, lane M): a refusal is said in fixed words, never the exception's (T329), and takes
        // the focus in its section's result; MyDataRightsPageTests holds each, so these three are not refused here.
        ["DataRights Save"] = new(
            (test, hold) => test.Page<DataRights>(
                new Sender(hold, request => request is UpdateObjectionFlagsCommand, request => request switch
                {
                    GetObjectionFlagsQuery => new ObjectionFlagsDto(false),
                    GetMyDataRightsRequestsQuery => new MyDataRightsDto(null, []),
                    UpdateObjectionFlagsCommand command => new ReminderEmailsSaved(command.OptOutOfDigestEmails, true),
                    _ => null
                })),
            cut => Named(cut, "Save"),
            cut => Named(cut, "Save").Click(),
            CanBeRefused: false),

        ["DataRights Submit request"] = new(
            (test, hold) => test.Page<DataRights>(
                new Sender(hold, request => request is SubmitDataRightsRequestCommand, request => request switch
                {
                    GetObjectionFlagsQuery => new ObjectionFlagsDto(false),
                    GetMyDataRightsRequestsQuery => new MyDataRightsDto(null, []),
                    SubmitDataRightsRequestCommand => DataRightsRequest(DataRightsRequestStatus.Submitted),
                    _ => null
                })),
            cut => Named(cut, "Submit request"),
            cut =>
            {
                cut.Find("#dr-type-Access").Change(true);
                cut.Find("#dr-reason").Change("I would like a copy of my data.");
                Named(cut, "Submit request").Click();
            },
            CanBeRefused: false),

        // T387 (flow 14, lane P): a decision's result heads Decision once the request is read again (D03, D05, D09). A
        // refusal is the command's typed one, mapped to the board's words, and any other exception, as this test's refusal
        // is, is fixed words (T329): DataRightsRequestPageTests holds both.
        ["RequestDetail Approve"] = new(
            (test, hold) => test.Page<RequestDetail>(
                new Sender(hold, request => request is ApproveDataRightsRequestCommand, RequestPageAnswers(
                    DataRightsRequestPage(DataRightsRequestStatus.Submitted),
                    DataRightsRequestPage(DataRightsRequestStatus.Completed),
                    request => request is ApproveDataRightsRequestCommand
                        ? new ApproveDataRightsResult(DataRightsRequest(DataRightsRequestStatus.Completed), null)
                        : null)),
                parameters => parameters.Add(page => page.Id, RequestId)),
            cut => Named(cut, "Approve"),
            cut =>
            {
                cut.Find("#decision-note").Change("Identity confirmed.");
                Named(cut, "Approve").Click();
            },
            CanBeRefused: false),

        // Q3, Q19: Approve and erase... reads the forecast and opens the dialog; its Erase and approve is the button held to
        // the rule while the erasure runs, and the result heads Decision once the dialog has closed (D09).
        ["RequestDetail Erase and approve"] = new(
            (test, hold) => test.Page<RequestDetail>(
                new Sender(hold, request => request is ApproveDataRightsRequestCommand, RequestPageAnswers(
                    DataRightsRequestPage(DataRightsRequestStatus.Submitted, DataRightsRequestType.Erasure),
                    DataRightsRequestPage(DataRightsRequestStatus.Completed, DataRightsRequestType.Erasure),
                    request => request is ApproveDataRightsRequestCommand
                        ? new ApproveDataRightsResult(DataRightsRequest(DataRightsRequestStatus.Completed), new ErasureOutcome("deleted_user_0ae1d64b", 0, 1, 0, 0, 1))
                        : null,
                    new ErasureForecastDto("Tia Trainee", [], [], 0, [], [], null, []))),
                parameters => parameters.Add(page => page.Id, RequestId)),
            cut => cut.FindAll("dialog button").Single(button => button.TextContent.Trim() == "Erase and approve"),
            cut =>
            {
                if (cut.FindAll("#approve-and-erase").SingleOrDefault() is { } opener && !opener.HasAttribute("disabled"))
                {
                    cut.Find("#decision-note").Change("Identity confirmed.");
                    opener.Click();
                }

                cut.FindAll("dialog button").Single(button => button.TextContent.Trim() == "Erase and approve").Click();
            },
            CanBeRefused: false),

        // C05: a correction's result heads Correction; the form is cleared.
        ["RequestDetail Record correction"] = new(
            (test, hold) => test.Page<RequestDetail>(
                new Sender(hold, request => request is ApplyRectificationCommand, RequestPageAnswers(
                    RectificationPage([]),
                    RectificationPage([Correction()]),
                    request => request is ApplyRectificationCommand ? Correction() : null)),
                parameters => parameters.Add(page => page.Id, RequestId)),
            cut => Named(cut, "Record correction"),
            cut =>
            {
                cut.Find("#rec-last").Change(true);
                cut.Find("#before").Change("Mahlngu");
                cut.Find("#after").Change("Mahlangu");
                Named(cut, "Record correction").Click();
            },
            CanBeRefused: false),

        // C06: Complete's result heads Correction.
        ["RequestDetail Complete request"] = new(
            (test, hold) => test.Page<RequestDetail>(
                new Sender(hold, request => request is CompleteRectificationRequestCommand, RequestPageAnswers(
                    RectificationPage([Correction()]),
                    RectificationPage([Correction()]) with { Status = DataRightsRequestStatus.Completed, CompletedOn = Created, MayRecord = false },
                    request => request is CompleteRectificationRequestCommand ? DataRightsRequest(DataRightsRequestStatus.Completed) : null)),
                parameters => parameters.Add(page => page.Id, RequestId)),
            cut => Named(cut, "Complete request"),
            cut => Named(cut, "Complete request").Click(),
            CanBeRefused: false),

        ["ScheduledJobsList Disable"] = new(
            (test, hold) => test.Page<ScheduledJobsList>(
                new Sender(hold, request => request is DisableScheduledJobCommand, request => request switch
                {
                    GetScheduledJobStatusQuery => new[]
                    {
                        new ScheduledJobDto(1, "digest", "0 6 * * *", true, "Sends the daily digest.", null, null, null, null, null, null, false)
                    },
                    _ => null
                })),
            cut => Named(cut, "Disable"),
            cut => Named(cut, "Disable").Click(),
            // T400 (flow 18, T23): a failure is fixed words, never the exception's, and it takes the focus (N7);
            // ScheduledJobsPageTests holds the refusal, the failure and their focus.
            CanBeRefused: false),

        // T379, flow 13: the staff route is its own component, read through the export subject before its form (S2, M4).
        ["ExportTraineePortfolio Export PDF"] = new(
            (test, hold) => test.Page<ExportTraineePortfolio>(
                new Sender(hold, request => request is ExportPortfolioCommand, request => request switch
                {
                    GetExportSubjectQuery => new ExportSubjectDto(
                        "trainee-1", "Lerato Molefe", "Kgosi Kgari Teaching Hospital", "Paediatric EPA Curriculum", "11.1", 4,
                        new DateOnly(2023, 1, 15), null, 2),
                    ExportPortfolioCommand => new PortfolioExportResult([1, 2, 3], "portfolio.pdf", "hash-1"),
                    _ => null
                }),
                parameters => parameters.Add(page => page.TraineeUserId, "trainee-1")),
            cut => Named(cut, "Export PDF", "Generating..."),
            cut => Named(cut, "Export PDF", "Generating...").Click(),
            // Every failure but a date's is fixed words (R3-E13, T329), never a refusal's own text, and it takes the focus:
            // ExportPortfolioPageTests holds it.
            CanBeRefused: false),

        // T398 (flow 17, P1): the builder tells a refusal from a failure itself; the test's refusal is neither of its kinds,
        // so it is the fixed failure, focused: ActivityTypeRefusalTests holds the refusals.
        ["ActivityTypeEdit Save draft"] = new(
            (test, hold) => test.ActivityTypePage(hold, request => request is SaveActivityTypeDraftCommand, hasDraft: false),
            cut => Named(cut, "Save draft"),
            cut => Named(cut, "Save draft").Click(),
            CanBeRefused: false),

        // Q14: Discard draft… asks first; the confirmed action runs with the dialog's confirm pressed.
        ["ActivityTypeEdit Discard draft"] = new(
            (test, hold) => test.ActivityTypePage(hold, request => request is DiscardActivityTypeDraftCommand, hasDraft: true),
            cut => cut.FindAll("dialog button").Single(button => button.TextContent.Trim() == "Discard draft"),
            cut =>
            {
                Named(cut, "Discard draft…").Click();
                cut.FindAll("dialog button").Single(button => button.TextContent.Trim() == "Discard draft").Click();
            },
            CanBeRefused: false),

        ["ActivityTypeEdit Publish"] = new(
            (test, hold) => test.ActivityTypePage(hold, request => request is PublishActivityTypeDraftCommand, hasDraft: true),
            // The header's Publish, by its id: the Publish tab reads "Publish" too.
            cut => cut.Find("#builder-publish"),
            cut => cut.Find("#builder-publish").Click(),
            CanBeRefused: false),

        ["CurriculumProgressRebuild Rebuild progress"] = new(
            (test, hold) => test.Page<CurriculumProgressRebuild>(
                new Sender(hold, request => request is RebuildCommand, request => request switch
                {
                    RebuildCommand => new RebuildResult(6, 7, 4, 2, 5),
                    _ => null
                })),
            cut => cut.FindAll(".form-container button").Single(button => button.Closest("dialog") is null),
            cut =>
            {
                cut.FindAll(".form-container button").Single(button => button.Closest("dialog") is null).Click();
                cut.FindAll("dialog button").Single(button => button.TextContent.Trim() == "Rebuild progress").Click();
            },
            // T392 (Q16, S9): any failure is said in fixed words, never the exception's, and takes the focus in the result's
            // region; CurriculumProgressRebuildPageTests holds it, so it is not refused here.
            CanBeRefused: false),

        // T392 (flow 15, R3-D03): Save profile and move… asks first; Move and save sends, the dialog's confirm held while
        // it runs, and the result in Profile details takes the focus (R2-D05). A refusal in the handler's words does too.
        ["TraineeProfileEdit Move and save"] = new(
            (test, hold) =>
            {
                test.Services.AddSingleton<TimeProvider>(TimeProvider.System);
                return test.Page<TraineeProfileEdit>(
                    new Sender(hold, request => request is UpdateTraineeProfileCommand, request => request switch
                    {
                        GetTraineeProfileByIdQuery => TraineeProfileOn111(),
                        GetTraineeCurriculumChoicesQuery => new List<CurriculumChoiceDto>
                        {
                            new(1, "Paediatric EPA Curriculum", "11.1", 1, 1) { SupersededOn = new DateOnly(2026, 10, 30) },
                            new(2, "Paediatric EPA Curriculum", "11.2", 1, 1) { IsActiveAdoption = true }
                        },
                        UpdateTraineeProfileCommand => new UpdateTraineeProfileResult(
                            TraineeProfileOn111() with { CurriculumId = 2, CurriculumVersion = "11.2" },
                            new TraineeCreditRecount(CurriculumMoved: true, CompletionsChecked: 1, CompletionsCounting: 1)),
                        _ => null
                    }),
                    query: ("id", 2));
            },
            cut => InDialog(cut, "Move and save"),
            cut =>
            {
                cut.Find("#curriculum-id").Change("2");
                Submit(cut);
                InDialog(cut, "Move and save").Click();
            },
            // T392 build review P6: a refusal is the profile's typed one (an archived record) or D06's under Curriculum;
            // any other exception, as this test's refusal is, is fixed words (T329): TraineeProfilePageTests holds both.
            RefusalTakesFocus: true,
            CanBeRefused: false),

        // ---- T234 review: the actions reported fixed that no scenario held to the rule ----

        // T394 (flow 16, D56): Deactivate… asks first, so the dialog's confirm has the focus while the deactivation runs;
        // the record stays, its result focused. A refusal is fixed words (T272), so it is not this test's refusal.
        ["SpecialityEdit Deactivate"] = new(
            (test, hold) => test.Page<SpecialityEdit>(
                new Sender(hold, request => request is DeactivateSpecialityCommand, request => request switch
                {
                    GetCollegeTreeQuery => CollegeTree(),
                    _ => null
                }),
                parameters => parameters.Add(page => page.CollegeId, 1).Add(page => page.Id, 5)),
            cut => InDialog(cut, "Deactivate"),
            cut => Confirm(cut, "Deactivate…", "Deactivate"),
            CanBeRefused: false),

        ["SubSpecialityEdit Deactivate"] = new(
            (test, hold) => test.Page<SubSpecialityEdit>(
                new Sender(hold, request => request is DeactivateSubSpecialityCommand, request => request switch
                {
                    GetSpecialityByIdQuery => Speciality(),
                    GetCollegeTreeQuery => CollegeTree(),
                    _ => null
                }),
                parameters => parameters.Add(page => page.SpecialityId, 5).Add(page => page.Id, 9)),
            cut => InDialog(cut, "Deactivate"),
            cut => Confirm(cut, "Deactivate…", "Deactivate"),
            CanBeRefused: false),

        ["CurriculumEdit Clone"] = new(
            (test, hold) => test.WithSystemClockForCurriculum().Page<CurriculumEdit>(
                new Sender(hold, request => request is CloneCurriculumAsNewVersionCommand, request => request switch
                {
                    GetCurriculumByIdQuery => Curriculum(),
                    CloneCurriculumAsNewVersionCommand => Curriculum() with { Id = 7 },
                    _ => null
                }),
                parameters => parameters.Add(page => page.Id, 2)),
            cut => cut.Find("#clone-version").Closest("form")!.QuerySelector("button[type=submit]")!,
            cut =>
            {
                cut.Find("#clone-version").Change("v12");
                cut.Find("#clone-version").Closest("form")!.Submit();
            },
            CanBeRefused: false,
            LeavesFor: "/admin/curricula/7?cloned=2"),

        // T392 (flow 15, Q14, F1): an item's page of its own sends its add or save and leaves for the items list, which writes
        // the result from the token and focuses it (CurriculumItemPageTests). A refusal is the field's, under it, or fixed
        // words (T329), never the test's refusal text, so neither is this table's "stays where it was".
        ["CurriculumItemPage Add item"] = new(
            (test, hold) =>
            {
                var cut = test.Page<CurriculumItemPage>(
                    new Sender(hold, request => request is AddCurriculumItemCommand, request => request switch
                    {
                        // T394 (Q14, S8): the read says the discipline has national EPAs, else the add is "Cannot add an item".
                        GetCurriculumByIdQuery => ItemsCurriculum() with { HasNationalEpas = true },
                        ListCurriculumItemEpaOptionsQuery => new[] { ItemEpa(5, "PAED-005") },
                        AddCurriculumItemCommand => ItemsCurriculum() with { Items = [.. ItemsCurriculum().Items, Item(31, 5, "PAED-005")] },
                        _ => null
                    }),
                    parameters => parameters.Add(page => page.Id, 2));
                // Unpinned, so the minimum is a typed level; typed, Add item is on (R2-B04).
                cut.Find("#item-minimum").Change("3");
                return cut;
            },
            SubmitButton,
            Submit,
            CanBeRefused: false,
            LeavesFor: "/admin/curricula/2/items?added=31"),

        ["CurriculumItemPage Save item"] = new(
            (test, hold) => test.Page<CurriculumItemPage>(
                new Sender(hold, request => request is UpdateCurriculumItemCommand, request => request switch
                {
                    GetCurriculumByIdQuery or UpdateCurriculumItemCommand => ItemsCurriculum(),
                    ListCurriculumItemEpaOptionsQuery => new[] { ItemEpa(1, "PAED-001") },
                    _ => null
                }),
                parameters => parameters.Add(page => page.Id, 2).Add(page => page.ItemId, 21)),
            SubmitButton,
            Submit,
            CanBeRefused: false,
            LeavesFor: "/admin/curricula/2/items?saved=21"),

        // T3, T11: Remove… asks first; the dialog's "Remove item" is the action, its result at the list's top, focused.
        ["CurriculumItemsEdit Remove item"] = new(
            (test, hold) =>
            {
                var page = test.Page<CurriculumItemsEdit>(
                    new Sender(hold, request => request is RemoveCurriculumItemCommand, request => request switch
                    {
                        GetCurriculumByIdQuery => ItemsCurriculum(),
                        RemoveCurriculumItemCommand => ItemsCurriculum() with { Items = [] },
                        _ => null
                    }),
                    parameters => parameters.Add(page => page.Id, 2));
                Named(page, "Remove…").Click();
                return page;
            },
            cut => InDialog(cut, "Remove item"),
            cut => Confirm(cut, "Remove…", "Remove item"),
            CanBeRefused: false),

        ["InvitationsList Revoke"] = new(
            (test, hold) =>
            {
                test.Services.AddSingleton(Options.Create(new WombatOptions { BaseUrl = "https://wombat.test" }));
                return test.Page<InvitationsList>(
                    new Sender(hold, request => request is RevokeInvitationCommand, request => request switch
                    {
                        ListActiveInvitationsQuery => new[]
                        {
                            new ActiveInvitationDto(11, "registrar@hospital.test", WombatRoles.Trainee, 4, "Groote Schuur Hospital",
                                null, null, 5, "Paediatrics", 9, "Neonatology", Created, new DateOnly(2026, 12, 31),
                                InvitationDelivery.Sent, 0, false)
                        },
                        ListExpiredUnusedInvitationsQuery => Array.Empty<ExpiredInvitationDto>(),
                        _ => null
                    }));
            },
            // T264 (T373): Revoke… confirms; the dialog's Revoke invitation is the action.
            cut => InDialog(cut, "Revoke invitation"),
            cut => Confirm(cut, "Revoke…", "Revoke invitation"),
            CanBeRefused: false),

        // T283: a resend's result (the new link) takes the focus; a refusal that leaves the row its Resend keeps it there.
        ["InvitationsList Resend"] = new(
            (test, hold) =>
            {
                test.Services.AddSingleton(Options.Create(new WombatOptions { BaseUrl = "https://wombat.test" }));
                return test.Page<InvitationsList>(
                    new Sender(hold, request => request is ResendInvitationCommand, request => request switch
                    {
                        ListActiveInvitationsQuery => new[]
                        {
                            new ActiveInvitationDto(11, "registrar@hospital.test", WombatRoles.Trainee, 4, "Groote Schuur Hospital",
                                null, null, 5, "Paediatrics", 9, "Neonatology", Created, new DateOnly(2026, 12, 31),
                                InvitationDelivery.NotDelivered, 1, false)
                        },
                        ListExpiredUnusedInvitationsQuery => Array.Empty<ExpiredInvitationDto>(),
                        ResendInvitationCommand => new IssuedInvitationResult(11, "token-2"),
                        _ => null
                    }));
            },
            cut => Named(cut, "Resend"),
            cut => Named(cut, "Resend").Click(),
            CanBeRefused: false),

        ["GroupMappings Delete"] = new(
            (test, hold) =>
            {
                test.Services.AddSingleton(Options.Create(new SsoOptions
                {
                    Providers = [new SsoProviderOptions { Key = "hospital", DisplayName = "Hospital sign-in", InstitutionId = 4 }]
                }));
                return test.Page<GroupMappings>(
                    new Sender(hold, request => request is DeleteSsoGroupMappingCommand, request => request switch
                    {
                        GetInstitutionsListQuery => new[] { Institution() },
                        ListSsoGroupMappingsQuery => new[]
                        {
                            new SsoGroupMappingDto(12, "hospital", "group-1", "Registrars", WombatRoles.Coordinator, 4,
                                "Groote Schuur Hospital", null, null, null, null, "Hospital sign-in")
                        },
                        _ => null
                    }));
            },
            // T264 (T376, F8): Delete… confirms; the dialog's danger button, named for the mapping once one is chosen, is the
            // action.
            cut => cut.Find("dialog button.btn-danger"),
            cut => Confirm(cut, "Delete…", "Delete the Registrars mapping"),
            CanBeRefused: false),

        ["DataRights Withdraw"] = new(
            (test, hold) => test.Page<DataRights>(
                new Sender(hold, request => request is WithdrawDataRightsRequestCommand, request => request switch
                {
                    GetObjectionFlagsQuery => new ObjectionFlagsDto(false),
                    GetMyDataRightsRequestsQuery => new MyDataRightsDto(null,
                    [
                        new MyDataRightsRequestDto(
                            RequestId, Created, DataRightsRequestType.Access, DataRightsRequestStatus.Submitted,
                            null, null, null, [])
                    ]),
                    _ => null
                })),
            cut => Named(cut, "Withdraw"),
            cut => Named(cut, "Withdraw").Click(),
            CanBeRefused: false),

        ["RequestDetail Reject"] = new(
            (test, hold) => test.Page<RequestDetail>(
                new Sender(hold, request => request is RejectDataRightsRequestCommand, RequestPageAnswers(
                    DataRightsRequestPage(DataRightsRequestStatus.Submitted),
                    DataRightsRequestPage(DataRightsRequestStatus.Rejected),
                    request => request is RejectDataRightsRequestCommand ? DataRightsRequest(DataRightsRequestStatus.Rejected) : null)),
                parameters => parameters.Add(page => page.Id, RequestId)),
            cut => Named(cut, "Reject"),
            cut =>
            {
                cut.Find("#decision-note").Change("Identity not confirmed.");
                Named(cut, "Reject").Click();
            },
            CanBeRefused: false),

        // T376 (S3, T264): Remove… confirms per role; the dialog's "Remove Committee member" is the action.
        ["UserDetail Remove"] = new(
            (test, hold) =>
            {
                // The dialog opened for Committee member before the scenario acts: its words are the role's.
                var page = test.UserDetailPage(hold, request => request is RemoveRoleFromUserCommand);
                Named(page, "Remove…").Click();
                return page;
            },
            cut => InDialog(cut, "Remove Committee member"),
            cut => Confirm(cut, "Remove…", "Remove Committee member"),
            RefusalTakesFocus: true),

        // Q5: one press; its result or refusal shows in Lockout, focused (A5).
        ["UserDetail Reactivate user"] = new(
            (test, hold) => test.UserDetailPage(hold, request => request is SetUserLockoutCommand, User() with { IsLockedOut = true }),
            cut => Named(cut, "Reactivate user"),
            cut => Named(cut, "Reactivate user").Click(),
            RefusalTakesFocus: true),

        ["ScheduledJobsList Run now"] = new(
            (test, hold) => test.Page<ScheduledJobsList>(
                new Sender(hold, request => request is RunScheduledJobNowCommand, request => request switch
                {
                    GetScheduledJobStatusQuery => new[]
                    {
                        new ScheduledJobDto(1, "digest", "0 6 * * *", true, "Sends the daily digest.", null, null, null, null, null, null, false)
                    },
                    RunScheduledJobNowCommand => new ScheduledJobRunOutcome(ScheduledJobRunStatus.Succeeded, Created, Created, null),
                    _ => null
                })),
            // T400 (flow 18, T16): "Running…" while its run goes.
            cut => Named(cut, "Run now", "Running…"),
            cut => Named(cut, "Run now", "Running…").Click(),
            // T400 (flow 18, K6, T23): a refusal is ScheduledJobRefusal's words in a warning, anything else fixed words,
            // and both take the focus (N7); ScheduledJobsPageTests holds them.
            CanBeRefused: false),

        // ---- T234 review: the committee review page, which the sweep missed ----
        //
        // T361 (flow 07, round 3 items 15, 22): Start, Close, Record, Ratify and Remove are confirmed in a dialog, whose
        // confirm button has the focus while the action runs, so it is the button held to the rule; the page's opener is
        // disabled then, as every button that would race it is. A result and a refusal both sit beside their control and
        // take the focus (item 15), so a refusal takes it too.

        ["ReviewDetail Start review"] = new(
            (test, hold) => test.ReviewPage(hold, request => request is StartCommitteeReviewCommand,
                Review(CommitteeReviewState.Scheduled), Review(CommitteeReviewState.InProgress)),
            cut => InDialog(cut, "Start review"),
            cut => Confirm(cut, "Start review…", "Start review"),
            RefusalTakesFocus: true),

        ["ReviewDetail Close review"] = new(
            (test, hold) => test.ReviewPage(hold, request => request is CloseFormativeReviewCommand,
                Review(CommitteeReviewState.InProgress, formative: true), Review(CommitteeReviewState.Final, formative: true)),
            cut => InDialog(cut, "Close review"),
            cut => Confirm(cut, "Close review…", "Close review"),
            RefusalTakesFocus: true),

        ["ReviewDetail Record decision"] = new(
            (test, hold) => test.ReviewPage(hold, request => request is RecordCommitteeDecisionCommand,
                Review(CommitteeReviewState.InProgress), Review(CommitteeReviewState.Decided)),
            cut => InDialog(cut, "Record decision"),
            cut =>
            {
                // A category, a rationale and a quorum ticked, or Record decision… refuses before any dialog (T324, 16).
                cut.Find("#decision-category").Change(CommitteeDecisionCategory.SatisfactoryProgress.ToString());
                cut.Find("#decision-rationale").Change("On track.");
                if (!cut.Find("#decision-present-1").HasAttribute("checked"))
                {
                    cut.Find("#decision-present-1").Change(true);
                }

                cut.Find("#record-decision").Click();
                InDialog(cut, "Record decision").Click();
            },
            RefusalTakesFocus: true),

        ["ReviewDetail Ratify"] = new(
            (test, hold) => test.ReviewPage(hold, request => request is RatifyCommitteeDecisionCommand,
                Review(CommitteeReviewState.Decided), Review(CommitteeReviewState.Ratified)),
            cut => InDialog(cut, "Ratify the review"),
            cut => Confirm(cut, "Ratify…", "Ratify the review"),
            RefusalTakesFocus: true),

        ["ReviewDetail Resolve appeal"] = new(
            (test, hold) => test.ReviewPage(hold, request => request is ResolveAppealCommand,
                Review(CommitteeReviewState.UnderAppeal), Review(CommitteeReviewState.Final)),
            cut => InDialog(cut, "Dismiss the appeal"),
            cut =>
            {
                // The Outcome opens on none (T307), so one is chosen, as a resolver must; since T366 (C14c) the dismissal
                // confirms in its dialog.
                cut.Find("#appeal-outcome-dismissed").Change(CommitteeAppealOutcome.Dismissed.ToString());
                cut.Find("#appeal-outcome").Closest("form")!.Submit();
                InDialog(cut, "Dismiss the appeal").Click();
            },
            RefusalTakesFocus: true),

        ["ReviewDetail Stage pending decision"] = new(
            (test, hold) =>
            {
                var cut = test.ReviewPage(hold, request => request is StagePendingEntrustmentDecisionCommand,
                    Review(CommitteeReviewState.InProgress), Review(CommitteeReviewState.InProgress));

                // T361 (C2): the form is the agenda line's, opened by its Stage; opening it moves the focus by id. A line of
                // the snapshot is ticked, so Stage pending decision is available before it is pressed (round 3 item 16).
                cut.Find("#agenda-stage-1").Click();
                cut.Find("#stage-1-evidence-501").Change(true);
                test.IgnoreFocusSoFar();
                return cut;
            },
            cut => cut.Find("#stage-1-submit"),
            cut =>
            {
                cut.Find("#stage-1-level").Change("1");
                cut.Find("#stage-1-rationale").Change("Consistent across the period.");
                cut.Find("#stage-1-submit").Click();
            },
            RefusalTakesFocus: true),

        ["ReviewDetail Remove"] = new(
            (test, hold) => test.ReviewPage(hold, request => request is RemovePendingEntrustmentDecisionCommand,
                Review(CommitteeReviewState.InProgress), Review(CommitteeReviewState.InProgress), [PendingStar()]),
            cut => InDialog(cut, "Remove the decision"),
            cut =>
            {
                if (cut.FindAll("#agenda-remove-1").SingleOrDefault() is { } opener && !opener.HasAttribute("disabled"))
                {
                    opener.Click();
                }

                InDialog(cut, "Remove the decision").Click();
            },
            RefusalTakesFocus: true),

        // T342, flow 03 (C10, A10): the pressed move keeps the focus as "Submitting…", aria-disabled; once it has moved,
        // the result region takes the focus; a refusal naming no field leaves the focus on the button.
        ["ActivityView Submit"] = new(
            (test, hold) => test.ActivityPage(new Sender(hold, request => request is TransitionActivityCommand, request => request switch
            {
                GetActivityByIdQuery => ActivityDraft(),
                _ => null
            })),
            cut => Named(cut, "Submit", "Submitting…"),
            cut => Named(cut, "Submit", "Submitting…").Click()),

        // E3: Save draft is held to the same rule.
        ["ActivityView Save draft"] = new(
            (test, hold) => test.ActivityPage(new Sender(hold, request => request is SaveActivityDraftCommand, request => request switch
            {
                GetActivityByIdQuery => ActivityDraft(),
                _ => null
            })),
            cut => Named(cut, "Save draft", "Saving…"),
            cut =>
            {
                cut.Find("#notes-in").Input("Typed.");
                Named(cut, "Save draft", "Saving…").Click();
            }),
    };

    /// <summary>
    /// A2 (T342): arriving from Log an activity, the result the filing handed over takes the focus once the activity has
    /// loaded, after FocusOnNavigate's h1 (the T265 pattern): autofocus in the HTML, and a focus call once drawn.
    /// </summary>
    [Fact]
    public void OnArrivalFromLogAnActivity_TheHandedOverResultTakesTheFocus()
    {
        ActivityPage(new Sender(new Hold(), _ => false, request => request is GetActivityByIdQuery ? ActivityDraft() : null),
            notices => notices.Post(8, "success", "Submitted. It is now Requested."));

        var cut = (IRenderedComponent<ActivityView>)_lastPage!;
        var region = cut.FindComponent<ActionResult>();
        region.Find(".action-result").HasAttribute("autofocus").Should().BeTrue();
        region.Find(".action-result").TextContent.Should().Contain("Submitted. It is now Requested.");
        cut.WaitForAssertion(() => FocusCalls().Should().ContainSingle()
            .Which.Arguments[0].Should().BeOfType<ElementReference>()
            .Which.Id.Should().Be(region.Instance.Element.Id));
    }

    /// <summary>A2 (T342): a submit refused straight after the create arrives as the refusal summary, which takes the focus.</summary>
    [Fact]
    public void OnArrivalWithARefusedSubmit_TheRefusalSummaryTakesTheFocus()
    {
        ActivityPage(new Sender(new Hold(), _ => false, request => request is GetActivityByIdQuery ? ActivityDraft() : null),
            notices => notices.Post(
                8, "warning", "Saved as a draft, but not submitted. Fix the field below and submit again.", ["notes"],
                "Notes: A value is required."));

        var cut = _lastPage!;
        var summary = cut.Find("#refusal-summary");
        summary.HasAttribute("autofocus").Should().BeTrue();
        summary.QuerySelector("strong")!.TextContent.Should().Be("Saved as a draft, but not submitted.");
        summary.TextContent.Should().Contain("Fix the field below and submit again.");
        summary.QuerySelector("a")!.TextContent.Should().Be("Notes: A value is required.");
        cut.WaitForAssertion(() => FocusCalls().Should().ContainSingle());
    }

    private IRenderedFragment? _lastPage;

    private IRenderedFragment ActivityPage(IScopedSender sender, Action<ActivityNotices>? arrive = null)
    {
        Services.AddSingleton<IActivityReferenceDataService, StubActivityReferenceDataService>();
        Services.AddScoped<ActivityNotices>();
        Services.AddSingleton(sender);
        arrive?.Invoke(Services.GetRequiredService<ActivityNotices>());
        SetRendererInfo(new RendererInfo("Server", isInteractive: true));
        var cut = RenderComponent<ActivityView>(parameters => parameters.Add(page => page.ActivityId, 8));
        cut.WaitForState(() => cut.FindAll(".form-actions--moves button").Count > 0);
        _lastPage = cut;
        return cut;
    }

    // The caller's own draft (admin-1 is the subject here), one field to write, and a Submit.
    private static ActivityDetailDto ActivityDraft() => new(
        new ActivityDto(
            8, 4, "reflection", "Reflection", null, 1, TypeSchemaJson, TypeWorkflowJson, "[]", "{}", "admin-1", 4, "admin-1",
            "draft", "Draft", "{}", null, null, new DateOnly(2026, 1, 1), false, Created, Created, []),
        ["notes"],
        [new ActivityActionDto("submit", false) { TargetStateLabel = "Done", ResultSentence = "Done.", TargetIsFinal = true }])
    {
        Holder = new ActivityHolderDto(ActivityHolderKind.Author, "admin-1", "Ada Admin", true, Created),
        SubjectName = "Ada Admin"
    };

    // ---- rendering ----

    /// <summary>T394: a page that reads the day (CurriculumEdit, N6) is given the system clock.</summary>
    private ActionFocusTests WithSystemClockForCurriculum()
    {
        Services.AddSingleton<TimeProvider>(TimeProvider.System);
        return this;
    }

    private IRenderedFragment Page<TPage>(
        IScopedSender sender,
        Action<ComponentParameterCollectionBuilder<TPage>>? parameters = null,
        (string Name, object Value)? query = null)
        where TPage : IComponent
    {
        Services.AddSingleton(sender);

        if (query is { } supplied)
        {
            // Read through SupplyParameterFromQuery, which bUnit fills from the navigation manager's URI.
            var navigation = Services.GetRequiredService<NavigationManager>();
            navigation.NavigateTo(navigation.GetUriWithQueryParameter(supplied.Name, supplied.Value.ToString()));
        }

        // PasswordField reads it (T339, flow 02): every page here is interactive.
        SetRendererInfo(new RendererInfo("Server", isInteractive: true));
        var cut = RenderComponent<TPage>(parameters ?? (_ => { }));
        cut.WaitForState(() => cut.FindAll(".form-actions button, .form-container button, td button").Count > 0);
        return cut;
    }

    /// <summary>
    /// Curricula as an Institutional admin (T392, flow 15): one open version, which supersedes nothing
    /// (<see cref="AdoptionRelation.None" />, Adopt) or the adopted 11.1 (<see cref="AdoptionRelation.Newer" />, Adopt…).
    /// </summary>
    private IRenderedFragment CurriculaPage(Hold hold, AdoptionRelation relation)
    {
        SignIn(WombatRoles.InstitutionalAdmin, new Claim(WombatClaimTypes.InstitutionId, "4"));
        var open = new AdoptableCurriculumDto(3, 9, "CPSA", "Paediatrics", "Paediatrics", "Paediatric EPA Curriculum", "11.2")
        {
            EffectiveFrom = new DateOnly(2026, 10, 30),
            NationalItemCount = 16,
            Relation = relation,
            AdoptedCurriculumId = relation == AdoptionRelation.None ? null : 2,
            AdoptedName = relation == AdoptionRelation.None ? null : "Paediatric EPA Curriculum",
            AdoptedVersion = relation == AdoptionRelation.None ? null : "11.1",
            AdoptedRegistrarCount = relation == AdoptionRelation.None ? 0 : 3
        };
        return Page<CurriculaList>(
            new Sender(hold, request => request is AdoptCurriculumCommand, request => request switch
            {
                Wombat.Application.Features.Institutions.Queries.GetMyInstitutionName.GetMyInstitutionNameQuery => "Groote Schuur Hospital",
                GetAdoptableCurriculaQuery => new[] { open },
                AdoptCurriculumCommand => new AdoptionDto(
                    7, 4, 3, "Paediatric EPA Curriculum", "11.2", 9, "Paediatrics", "Paediatrics", "CPSA", new DateOnly(2026, 10, 30), true),
                _ => null
            }));
    }

    private IRenderedFragment UserDetailPage(Hold hold, Func<object, bool> held, UserDetailDto? user = null)
        => Page<UserDetail>(
            new Sender(hold, held, request => request switch
            {
                GetUserByIdQuery => user ?? User(),
                _ => null
            }),
            parameters => parameters.Add(page => page.UserId, "user-9"));

    /// <remarks>
    /// A committee member, so the one role has a Remove: until T303 the user was a trainee, whose role the page no longer
    /// offers to remove.
    /// </remarks>
    private static UserDetailDto User() => new(
        "user-9", "registrar@hospital.test", "Rene", "Registrar", 4, "Groote Schuur Hospital", [], [],
        [WombatRoles.CommitteeMember], false);

    /// <summary>
    /// The committee review page, read by the panel's chair, who is also its appeal body. Each command answers with the
    /// review as it stands afterwards (<paramref name="after" />); the reads after it answer as before.
    /// </summary>
    private IRenderedFragment ReviewPage(
        Hold hold,
        Func<object, bool> held,
        CommitteeReviewDetailDto review,
        CommitteeReviewDetailDto after,
        PendingEntrustmentDecisionDto[]? pending = null)
        => Page<ReviewDetail>(
            new Sender(hold, held, request => request switch
            {
                GetCommitteeReviewByIdQuery => review,
                GetCommitteeAgendaQuery => review.Agenda,
                ListPendingEntrustmentDecisionsForReviewQuery => pending ?? Array.Empty<PendingEntrustmentDecisionDto>(),
                CountMsfCampaignsOutsideSnapshotQuery => MsfCampaignsOutsideSnapshotDto.None,
                ListStarEpaOptionsForReviewQuery => new[] { new StarEpaOptionDto(1, "PAED-001", "EPA 1", null, null) },
                GetEntrustmentScalesListQuery => new[] { Scale() },
                StartCommitteeReviewCommand or CloseFormativeReviewCommand or RecordCommitteeDecisionCommand
                    or RatifyCommitteeDecisionCommand or ResolveAppealCommand => after,
                _ => null
            }),
            parameters => parameters.Add(page => page.ReviewId, 30));

    /// <summary>
    /// The activity type builder, on a type with a draft or without one. Saving leaves a draft; discarding and publishing
    /// leave none, which takes Discard draft away and disables Publish.
    /// </summary>
    private IRenderedFragment ActivityTypePage(Hold hold, Func<object, bool> held, bool hasDraft)
    {
        Services.AddSingleton<IActivityReferenceDataService>(new StubActivityReferenceDataService());
        return Page<ActivityTypeEdit>(
            new Sender(hold, held, request => request switch
            {
                GetActivityTypeEditorQuery => Editor(hasDraft),
                SaveActivityTypeDraftCommand => Editor(hasDraft: true),
                DiscardActivityTypeDraftCommand => Editor(hasDraft: false),
                PublishActivityTypeDraftCommand => Editor(hasDraft: false) with { PublishedVersion = 2 },
                _ => null
            }),
            parameters => parameters.Add(page => page.ActivityTypeId, 4));
    }

    private void SignIn(string role, params Claim[] claims)
    {
        _auth.SetAuthorized("caller@test");
        _auth.SetRoles(role);
        _auth.SetClaims([new Claim(ClaimTypes.NameIdentifier, "admin-1"), .. claims]);
    }

    /// <summary>The focus calls made since the scenario was ready to act.</summary>
    private IReadOnlyList<JSRuntimeInvocation> FocusCalls()
        => JSInterop.Invocations.Where(invocation => invocation.Identifier == FocusIdentifier).Skip(_focusCallsBefore).ToList();

    /// <summary>A scenario whose setup moved the focus (opening a form) counts only what its action does after.</summary>
    private void IgnoreFocusSoFar() => _focusCallsBefore += FocusCalls().Count;

    private static IElement SubmitButton(IRenderedFragment cut) => cut.Find("form button[type=submit]");

    private static void Submit(IRenderedFragment cut) => cut.Find("form button[type=submit]").Closest("form")!.Submit();

    /// <summary>A button of the page's dialogs, by its words (the committee review's confirms, T361).</summary>
    private static IElement InDialog(IRenderedFragment cut, string label)
        => cut.FindAll("dialog button").Single(button => button.TextContent.Trim() == label);

    /// <summary>Presses the page's opener while it is enabled, then the dialog's confirm (T361, round 3 item 22).</summary>
    private static void Confirm(IRenderedFragment cut, string opener, string confirm)
    {
        if (cut.FindAll("button").SingleOrDefault(button => button.Closest("dialog") is null && button.TextContent.Trim() == opener) is { } open &&
            !open.HasAttribute("disabled"))
        {
            open.Click();
        }

        InDialog(cut, confirm).Click();
    }

    private static IElement Named(IRenderedFragment cut, params string[] labels)
        => cut.FindAll("button").Single(button => button.Closest("dialog") is null
                                                  && labels.Contains(button.TextContent.Trim()));

    // ---- data ----

    private static readonly Guid RequestId = new("6a1f0000-0000-0000-0000-000000000001");

    private static EpaPageDto EpaPage(bool isActive) => new(
        new EpaDto(17, 9, "Paediatrics", "CPSA", "KGK-001", "Outreach", null, null, Wombat.Domain.Epas.EpaCategory.Elective, isActive, Created)
        {
            OwningInstitutionId = 4,
            OwningInstitutionName = "Groote Schuur Hospital",
            MayChange = true,
            DisciplineName = "Paediatrics / Paediatrics"
        },
        [new EpaDisciplineDto(9, "Paediatrics / Paediatrics")],
        false,
        null,
        true);

    private static InstitutionDto Institution() => new(4, "Groote Schuur Hospital", "GSH", null, true, Created);

    private static CollegeDto College() => new(1, "College of Paediatricians", "CPSA", null, true, Created);

    /// <summary>A running profile pinned to 11.1, which its institution has superseded (T392, the move).</summary>
    private static TraineeProfileDto TraineeProfileOn111() => new(
        2, "ndlovu", "ndlovu@kgk.wombat.local", "Sipho", "Ndlovu",
        1, "Paediatric EPA Curriculum", "11.1", 1, "Paediatrics", 1, "Paediatrics",
        new DateOnly(2026, 1, 15), new DateOnly(2030, 1, 14), IsActive: true);

    private static SpecialityDto Speciality() => new(5, 1, "Paediatrics", null, true);

    private static SubSpecialityDto SubSpeciality() => new(9, 5, "Neonatology", null, true);

    /// <summary>The College's tree (T394, flow 16): Paediatrics (5) holding Neonatology (9).</summary>
    private static CollegeTreeDto CollegeTree() => new(1, "College of Paediatricians", "CPSA",
        [new CollegeTreeSpecialityDto(5, "Paediatrics", null, true, [new CollegeTreeSubSpecialityDto(9, 5, "Neonatology", null, true, null, null)])]);

    private static CurriculumDto Curriculum() => new(
        2, 5, 9, "Paediatrics", "Neonatology", "CMSA", "Neonatal curriculum", "v11.1", new DateOnly(2026, 1, 1), null,
        true, [], null)
    {
        CanEditCurriculum = true
    };

    /// <summary>A curriculum's items as the College reads them (T392): one national item it may change, an add offered.</summary>
    private static CurriculumDto ItemsCurriculum() => Curriculum() with { Items = [Item(21, 1, "PAED-001")], MayAddItem = true };

    private static CurriculumItemDto Item(int id, int epaId, string code) => new(
        id, epaId, code, $"{code} title", 1, Wombat.Domain.Curricula.QuotaPeriod.AcademicYear, 3, 12, null, null, null, true,
        null, null, null, null, null, false)
    {
        CanEdit = true
    };

    private static EpaDto ItemEpa(int id, string code) => new(
        id, 9, "Neonatology", "CMSA", code, $"{code} title", null, null, Wombat.Domain.Epas.EpaCategory.Core, true, Created);

    private static EntrustmentScaleDto Scale() => new(3, "CPSA ladder", null,
    [
        new EntrustmentLevelDto(1, 1, "Observe", null),
        new EntrustmentLevelDto(2, 2, "Direct supervision", null)
    ]);

    private static AssessorProfileDto AssessorProfile() => new(
        6, "assessor-1", "assessor@hospital.test", "Asa", "Assessor", "FCPaed", 4, "Groote Schuur Hospital",
        AssessorTrainingStatus.Trained, null);

    private const string TypeSchemaJson = """
        { "version": 1, "sections": [ { "key": "s", "title": "Details", "fields": [ { "key": "notes", "type": "text", "label": "Notes" } ] } ] }
        """;

    private const string TypeWorkflowJson = """
        {
          "version": 1,
          "initial_state": "draft",
          "states": [ { "key": "draft", "label": "Draft" }, { "key": "done", "label": "Done", "terminal": true } ],
          "transitions": [ { "key": "submit", "from": "draft", "to": "done", "actor": "subject" } ]
        }
        """;

    private static ActivityTypeEditorDto Editor(bool hasDraft) => new(
        4, "reflection", "Reflection", null, ActivityScope.Global, null, true, null, 1, hasDraft,
        TypeSchemaJson, TypeWorkflowJson, "{}", "[]", TypeSchemaJson, TypeWorkflowJson, "{}", "[]", "admin-1", null, null, [], true, [new ActivityTypeScopeChoiceDto(ActivityScope.Global, [])], null);

    private static CommitteeReviewDetailDto Review(CommitteeReviewState state, bool formative = false)
        => new CommitteeReviewDetailDto(
            30,
            "trainee-1",
            20,
            "Paediatrics CCC",
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 6, 30),
            new DateOnly(2026, 7, 2),
            state,
            Created,
            "chair-1",
            null,
            null,
            null,
            state is CommitteeReviewState.Scheduled or CommitteeReviewState.InProgress || formative ? [] : [CommitteeDecision()],
            state == CommitteeReviewState.UnderAppeal
                ? [new CommitteeAppealDto(1, Created, "trainee-1", "Unfair.", null, null, null)]
                : [],
            [SnapshotLine(501, 1)])
        {
            AcademicYear = 2026,
            Semester = 1,
            IsFormative = formative,
            CallerChairs = true,
            CallerMayStart = true,
            CallerResolvesAppeals = true,
            TraineeName = "Lerato Molefe",
            Agenda = new CommitteeAgendaDto(
                30, 2026, 1, "2026 S1", formative,
                formative
                    ? []
                    :
                    [
                        AgendaLine(1, "PAED-001", CommitteeAgendaLineStatus.Due, CommitteeAgendaLineState.Due),
                        AgendaLine(4, "PAED-004", CommitteeAgendaLineStatus.AsOpportunityAllows, CommitteeAgendaLineState.Due)
                    ],
                []),
            PanelMembers =
            [
                new CommitteePersonDto("chair-1", DecisionPanelMemberRole.Chair) { Name = "Thandi Zulu", MaySit = true },
                new CommitteePersonDto("member-1", DecisionPanelMemberRole.Member) { Name = "Priya Naidoo", MaySit = true }
            ]
        };

    private static CommitteeDecisionDto CommitteeDecision()
        => new(41, CommitteeDecisionCategory.SatisfactoryProgress, "On track.", null, Created, "chair-1", null);

    private static CommitteeAgendaLineDto AgendaLine(
        int epaId, string code, CommitteeAgendaLineStatus status, CommitteeAgendaLineState state)
        => new(
            100 + epaId, epaId, code, $"EPA {epaId}", CommitteeAgendaLineOrigin.Cadence, 2026, 1, "2026 S1",
            status == CommitteeAgendaLineStatus.Due, false, state, status, false, false, null, 1);

    private static CommitteeEvidenceDto SnapshotLine(int id, int epaId)
        => new(
            id, CommitteeEvidenceSourceType.Activity, id, null, null, $"Mini-CEX #{id}", "State: completed.", Created,
            EpaId: epaId, EpaCode: $"PAED-00{epaId}", EpaTitle: $"EPA {epaId}", InstrumentName: "Mini-CEX",
            ObservedOn: new DateOnly(2026, 2, 10), ObservedOnDeclared: true, SourceState: "completed", SourceFinished: true);

    private static PendingEntrustmentDecisionDto PendingStar()
        => new(9, 30, 1, "PAED-001", "EPA 1", 1, "Observe", new DateOnly(2026, 7, 2), null, "Ready.", [501], Created, "chair-1");

    private static DataRightsRequestDto DataRightsRequest(DataRightsRequestStatus status) => new(
        RequestId, "trainee-1", "Tia Trainee", Created, DataRightsRequestType.Access, status, "A copy, please.",
        status == DataRightsRequestStatus.Submitted ? null : "Identity confirmed.", null, null, null);

    /// <summary>
    /// A request's page as the reviewer reads it (T387 § 0): Decide is drawn while it is Submitted; once decided, the
    /// Decision section, which a decision's result heads (lane P).
    /// </summary>
    private static DataRightsRequestDetailDto DataRightsRequestPage(
        DataRightsRequestStatus status, DataRightsRequestType type = DataRightsRequestType.Access) => new(
        RequestId, "trainee-1", "Tia Trainee", Created, type, status, "A copy, please.",
        status == DataRightsRequestStatus.Submitted ? null : "Identity confirmed.",
        status == DataRightsRequestStatus.Submitted ? null : "admin-1",
        status == DataRightsRequestStatus.Submitted ? null : Created,
        status == DataRightsRequestStatus.Completed ? Created : null)
    {
        MayDecide = status == DataRightsRequestStatus.Submitted
    };

    /// <summary>An approved Rectification the caller carries through (C02, C05), with <paramref name="corrections" />.</summary>
    private static DataRightsRequestDetailDto RectificationPage(IReadOnlyList<DataRightsCorrectionDto> corrections)
        => DataRightsRequestPage(DataRightsRequestStatus.Approved, DataRightsRequestType.Rectification) with
        {
            MayRecord = true,
            Corrections = corrections
        };

    private static DataRightsCorrectionDto Correction()
        => new(new Guid("6a1f0000-0000-0000-0000-0000000000c1"), DataRightsRecords.AccountLastName, "Mahlngu", "Mahlangu",
            "admin-1", "Pieter Smit", Created);

    /// <summary>
    /// A request page's reads and one command: the page reads <paramref name="before" /> until the command has answered,
    /// then <paramref name="after" />, as the server would after the decision, correction or completion.
    /// </summary>
    private static Func<object, object?> RequestPageAnswers(
        DataRightsRequestDetailDto before,
        DataRightsRequestDetailDto after,
        Func<object, object?> command,
        ErasureForecastDto? forecast = null)
    {
        var done = false;
        return request =>
        {
            switch (request)
            {
                case GetDataRightsRequestByIdQuery:
                    return done ? after : before;
                case GetErasureForecastQuery:
                    return forecast;
                default:
                    var answer = command(request);
                    done |= answer is not null;
                    return answer;
            }
        };
    }

    // ---- the server ----

    /// <summary>
    /// Holds each request <c>held</c> picks until the test releases or refuses it, and counts how many it was sent: the
    /// window a second press falls into. Every request is answered from <c>answer</c>; a list it does not name is empty.
    /// </summary>
    private sealed class Sender(Hold hold, Func<object, bool> held, Func<object, object?> answer) : IScopedSender
    {
        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            if (held(request))
            {
                await hold.Next();
            }

            return As<TResponse>(answer(request));
        }

        public async Task Send(IRequest request, CancellationToken cancellationToken = default)
        {
            if (held(request))
            {
                await hold.Next();
            }
        }

        private static T As<T>(object? value)
        {
            if (value is T typed)
            {
                return typed;
            }

            if (value is not null)
            {
                throw new InvalidCastException($"{value.GetType().Name} answers a request for {typeof(T).Name}.");
            }

            var type = typeof(T);
            if (type.IsInterface && type.IsGenericType && typeof(IEnumerable).IsAssignableFrom(type))
            {
                return (T)(object)Array.CreateInstance(type.GetGenericArguments()[0], 0);
            }

            return default!;
        }
    }

    /// <summary>The request the test holds open, released or refused when the test says.</summary>
    private sealed class Hold
    {
        private TaskCompletionSource? _pending;

        /// <summary>How many held requests the page has sent.</summary>
        public int Count { get; private set; }

        public Task Next()
        {
            Count++;
            _pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            return _pending.Task;
        }

        public void Release() => Pending.SetResult();

        // A handler's refusal in Wombat's words. The committee's own type (an InvalidOperationException), since a page may
        // show only a refusal's words and treat any other exception as a failure (T366, R1). Thrown, as a handler throws
        // it: a refusal is one Wombat's own code threw (RefusalText.IsRefusal, T399), and one never thrown has no throw site.
        public void Refuse()
        {
            try
            {
                throw new CommitteeRefusedException(Refusal);
            }
            catch (CommitteeRefusedException refusal)
            {
                Pending.SetException(refusal);
            }
        }

        /// <summary>The framework's own text, never a page's (T399).</summary>
        public const string FailureText = "Sequence contains no elements";

        // A failure that is no refusal: the framework's InvalidOperationException, thrown by LINQ, not by Wombat (T399).
        public void Fail()
        {
            try
            {
                _ = Array.Empty<int>().First();
            }
            catch (InvalidOperationException failure)
            {
                Pending.SetException(failure);
            }
        }

        private TaskCompletionSource Pending => _pending ?? throw new InvalidOperationException("Nothing was sent.");
    }
}
