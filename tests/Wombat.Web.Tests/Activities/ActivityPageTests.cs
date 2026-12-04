using System.Security.Claims;
using System.Text.Json;
using System.Text.RegularExpressions;
using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Wombat.Application.Features.Activities.Commands.MoveActivityToCurrentVersion;
using Wombat.Application.Features.Activities.Commands.SaveActivityDraft;
using Wombat.Application.Features.Activities.Commands.TransitionActivity;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.GetActivityById;
using Wombat.Application.Features.Activities.Queries.GetActivityCountLine;
using Wombat.Application.Features.Activities.Queries.ListWaitingForYou;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.Curricula.Quota;
using Wombat.Application.Features.Epas;
using Wombat.Domain.Curricula;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.Activities;
using Wombat.Web.Components.Shared;
using Wombat.Web.Components.Shared.Activities;
using Wombat.Web.Navigation;
using Wombat.Web.Services;
using Wombat.Web.Tests.TestSupport;

namespace Wombat.Web.Tests.Activities;

/// <summary>
/// T342, flow 03 (R3-C-Activity, R3-Spec § 1 and § 2): the activity page's status card for each holder, File it again,
/// the Cancel dialogs' words, Save draft, the refusal summary, the history's times and notes, and one page for an activity
/// that does not exist and one the reader may not open. On the seeded Mini-CEX's own form and workflow.
/// </summary>
public sealed class ActivityPageTests : TestContext
{
    private const string Subject = "trainee-1";
    private const string Assessor = "assessor-1";

    // 2026-09-29 07:12 UTC is 09:12 in South Africa.
    private static readonly DateTime Created = new(2026, 9, 29, 7, 10, 0, DateTimeKind.Utc);
    private static readonly DateTime Submitted = new(2026, 9, 29, 7, 12, 0, DateTimeKind.Utc);
    private static readonly DateTime Moved = new(2026, 9, 29, 9, 5, 0, DateTimeKind.Utc);

    private readonly TestAuthorizationContext _auth;
    private readonly RungStub _reference = new();

    public ActivityPageTests()
    {
        _auth = this.AddTestAuthorization();
        SignIn(Subject);
        Services.AddSingleton<IActivityReferenceDataService>(_reference);
        Services.AddScoped<ActivityNotices>();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    // ---- the status card, one holder at a time ----

    [Fact]
    public void TheAuthorsDraft_IsWithThem_AndItsCardSaysItIsInNobodysInbox()
    {
        var cut = Render(new PageSender(Draft()));

        var card = cut.Find(".activity-status");
        card.ClassList.Should().Contain("detail-card--emphasis", "the viewer's move takes the emphasis stripe (T6)");
        card.QuerySelector(".activity-status-label")!.TextContent.Should().Be("Who has it now");
        card.QuerySelector(".badge")!.TextContent.Trim().Should().Be("Draft");
        Text(card, ".activity-status-headline").Should().Be("With you. Not submitted yet.");
        Text(card, ".activity-status-body").Should().Be("Finish the request and submit it. It is in nobody's inbox until you submit it.");
        cut.Find(".page-subtitle").TextContent.Trim().Should().Be("Sipho Ndlovu's request to Fatima Khumalo");
    }

    [Fact]
    public void TheAuthorsDraftsForm_IsOneCardDeep()
    {
        // T323: the activity page's form sat three cards deep (the host's card, .form-container, each section's).
        var cut = Render(new PageSender(Draft()));

        var depths = LogAnActivityTests.CardsAroundEachField(cut.Find(".activity-form"));
        depths.Should().NotBeEmpty("guard: the author's draft shows its form");
        depths.Should().OnlyContain(depth => depth == 1, "one card between the page and each field");
    }

    [Fact]
    public void ARequestHeldByItsAssessor_SaysSinceWhenInSouthAfricanTime_AndOffersTheQuietCancel()
    {
        var cut = Render(new PageSender(Requested()));

        var card = cut.Find(".activity-status");
        card.ClassList.Should().Contain("activity-status--others");
        Text(card, ".activity-status-headline").Should().Be("With Fatima Khumalo since 2026-09-29 09:12 SAST.");
        Text(card, ".activity-status-body").Should().Be("Nothing for you to do. You can cancel the request until Fatima Khumalo acts on it.");
        var cancel = card.QuerySelector(".activity-status-action button")!;
        cancel.TextContent.Trim().Should().Be("Cancel request…");
        cancel.ClassList.Should().Contain("btn-quiet");
        cut.FindAll(".form-actions--moves button").Should().BeEmpty("the one action is on the card while someone else holds it");
    }

    [Fact]
    public void ARequestReassignedToTheViewer_NamesWhoReassignedIt()
    {
        // T359: the newest move is the reassignment; whoever made it asked, not the registrar.
        SignIn(Assessor);
        var reassignedAt = Submitted.AddDays(2);
        var detail = Detail("requested", "Requested",
            new ActivityHolderDto(ActivityHolderKind.Person, Assessor, "Fatima Khumalo", true, reassignedAt),
            [CreateRow(), SubmitRow(), Row(3, "requested", "requested", "reassign", "Requested", "Requested", "smit", "Pieter Smit", reassignedAt)],
            [new ActivityActionDto("complete", false), new ActivityActionDto("decline", true)]);

        var cut = Render(new PageSender(detail));

        Text(cut.Find(".activity-status"), ".activity-status-headline").Should().Be(
            $"Your move. Pieter Smit reassigned it to you on {ActivityMoments.When(reassignedAt)}.");
    }

    // ---- T171, D64: the move to the current version of the form ----

    [Fact]
    public void TheMoveToTheCurrentVersion_IsShown_WhenTheServerOffersIt()
    {
        var offered = Requested() with { CurrentVersionMove = new ActivityVersionMoveDto(1, 2) };

        var cut = Render(new PageSender(offered));

        var card = cut.Find("section[aria-labelledby='current-version-title']");
        card.ClassList.Should().Contain("detail-card");
        card.QuerySelector("h2")!.TextContent.Trim().Should().Be("A newer version of this form");
        Text(card, "#current-version-body").Should().Be(
            "This activity was filed on version 1 of the form; the current version is 2. Moving it keeps what it holds " +
            "and its history, and from then on it follows the current form.");
        var button = card.QuerySelector("button")!;
        button.TextContent.Trim().Should().Be("Move to version 2");
        button.ClassList.Should().Contain(["btn", "btn-primary"]);
    }

    [Fact]
    public void TheMoveToTheCurrentVersion_IsNotShown_WhenTheServerDoesNotOfferIt()
    {
        var cut = Render(new PageSender(Requested()));

        cut.FindAll("#current-version-title").Should().BeEmpty("the server did not offer it to this reader");
    }

    [Fact]
    public void TheMoveToTheCurrentVersion_SendsTheStateRead_AndSaysWhatHappened_InTheResult()
    {
        var offered = Requested() with { CurrentVersionMove = new ActivityVersionMoveDto(1, 2) };
        var sender = new PageSender(offered, Requested())
        {
            VersionMoveResult = new MoveToCurrentVersionResult(MoveToCurrentVersionOutcome.Moved, null, 1, 2)
        };
        var cut = Render(sender);

        cut.Find("section[aria-labelledby='current-version-title'] button").Click();

        cut.WaitForState(() => cut.FindAll("#current-version-title").Count == 0);
        var move = sender.VersionMoves.Should().ContainSingle().Which;
        move.ActivityId.Should().Be(7);
        move.ExpectedState.Should().Be("requested");
        move.ExpectedUpdatedOn.Should().Be(offered.Activity.UpdatedOn);
        cut.Find("#activity-result").TextContent.Should().Contain("Moved to version 2 of the form.");
    }

    [Fact]
    public void ARefusedMoveToTheCurrentVersion_SaysWhatDoesNotFit()
    {
        var offered = Requested() with { CurrentVersionMove = new ActivityVersionMoveDto(1, 2) };
        var sender = new PageSender(offered)
        {
            VersionMoveResult = MoveToCurrentVersionResult.Refused(
                "The current version of the form has no Ward round note, so moving would lose what this activity holds there.", 1, 2)
        };
        var cut = Render(sender);

        cut.Find("section[aria-labelledby='current-version-title'] button").Click();

        cut.WaitForState(() => cut.Find("#activity-result").TextContent.Contains("Not moved."));
        cut.Find("#activity-result [role='alert']").TextContent.Should().Contain("has no Ward round note");
    }

    [Fact]
    public void ARequestToTheViewer_IsTheirMove_NamingWhoAskedAndWhen()
    {
        SignIn(Assessor);
        var cut = Render(new PageSender(Requested(
            holder: new ActivityHolderDto(ActivityHolderKind.Person, Assessor, "Fatima Khumalo", true, Submitted),
            actions: [new ActivityActionDto("complete", false), new ActivityActionDto("decline", true)])));

        var card = cut.Find(".activity-status");
        card.ClassList.Should().Contain("detail-card--emphasis");
        Text(card, ".activity-status-headline").Should().Be("Your move. Sipho Ndlovu asked you on 2026-09-29 09:12 SAST.");
        Text(card, ".activity-status-body").Should().Be("Complete it, or decline it with a note Sipho Ndlovu will read.");
    }

    [Fact]
    public void AMoveHeldByNoOnePerson_SaysNobodyIsNamed_BesideItsState()
    {
        var cut = Render(new PageSender(Requested(holder: new ActivityHolderDto(ActivityHolderKind.Waiting, null, null, false, Submitted))));

        Text(cut.Find(".activity-status"), ".activity-status-headline").Should().Be("Nobody is named for the next step.",
            "never \"Waiting for Requested.\" (T349)");
        cut.Find(".activity-status .badge").TextContent.Trim().Should().Be("Requested", "the badge says the state");
    }

    [Fact]
    public void ADeclinedRequest_QuotesTheReason_AndOffersItsRegistrarFileItAgain()
    {
        var cut = Render(new PageSender(Declined()));

        var card = cut.Find(".activity-status");
        card.ClassList.Should().Contain("activity-status--declined");
        Text(card, ".activity-status-headline").Should().Be("Closed. Fatima Khumalo declined it on 2026-09-29 11:05 SAST.");
        Text(card, ".activity-status-quote p").Should().Be("Not my patient.");
        Text(card, ".activity-status-quote cite").Should().Be("Fatima Khumalo");
        Text(card, ".activity-status-body").Should().Contain("file it again and name someone else");
        var again = card.QuerySelector(".activity-status-action a")!;
        again.TextContent.Trim().Should().Be("File it again, to someone else");
        again.GetAttribute("href").Should().Be("/activities/new?from=7");
    }

    [Fact]
    public void ADeclinedRequest_OffersFileItAgain_OnlyToItsRegistrar()
    {
        // E5: the assessor who declined it reads the same record, and has nothing to file.
        SignIn(Assessor);
        var cut = Render(new PageSender(Declined()));

        cut.FindAll(".activity-status-action").Should().BeEmpty();
        cut.Markup.Should().NotContain("/activities/new?from=");
        Text(cut.Find(".activity-status"), ".activity-status-body").Should().NotContain("file it again");
    }

    [Fact]
    public void ACompletedRequest_SaysWhoCompletedIt_TheRungItRated_AndWhatItCredited()
    {
        var cut = Render(new PageSender(Completed()));

        var card = cut.Find(".activity-status");
        card.ClassList.Should().Contain("activity-status--done");
        Text(card, ".activity-status-headline").Should().Be("Done. David Naidoo completed it on 2026-09-29 11:05 SAST.");
        // The stored order is 5; its rung reads "4" (B12). "1 of 3 this semester" needs a progress read the page does not make.
        Text(card, ".activity-status-body").Should().Be("Rated 4. Credited 1 item to PAED-001.");
        var progress = card.QuerySelector(".activity-status-action a")!;
        progress.TextContent.Trim().Should().Be("Open My progress");
        progress.GetAttribute("href").Should().Be("/portfolio/progress");
    }

    // ---- the completed card's count and where "Open My progress" lands (T355, C5; E5; R3-W-*) ----

    [Fact]
    public void ACompletedRequest_AddsTheCountItMade_AndOpensMyProgressAtItsEpa()
    {
        // R3-W-card-count: the count read as part of the page's own load, the sentence after the credit, the link to the
        // EPA's page named for where it lands.
        var sender = new PageSender(Completed()) { CountLine = Line(isCurrent: true, count: 1) };
        var cut = Render(sender);

        var card = cut.Find(".activity-status");
        Text(card, ".activity-status-body").Should().Be("Rated 4. Credited 1 item to PAED-001. PAED-001: 1 of 3 this semester.");
        var progress = card.QuerySelector(".activity-status-action a")!;
        progress.TextContent.Trim().Should().Be("Open My progress", "its words and place are flow 03's");
        progress.GetAttribute("href").Should().Be("/portfolio/progress/2");
        progress.GetAttribute("aria-label").Should().Be("Open My progress at PAED-001");
        sender.CountLineReads.Should().ContainSingle().Which.ActivityId.Should().Be(7);
    }

    [Fact]
    public void ACompletedRequest_ReadLater_SaysTheCountAsItIsNow()
    {
        // R3-W-card-count-later: the window is still the current one; the count is read live.
        var cut = Render(new PageSender(Completed()) { CountLine = Line(isCurrent: true, count: 3) });

        Text(cut.Find(".activity-status"), ".activity-status-body")
            .Should().Be("Rated 4. Credited 1 item to PAED-001. PAED-001: 3 of 3 this semester, met.");
    }

    [Fact]
    public void ACompletedRequest_InAnOlderWindow_NamesThatWindow()
    {
        // R3-W-card-older (round 1 correction 5): the activity's own window, named when it is not the current one.
        var cut = Render(new PageSender(Completed()) { CountLine = Line(isCurrent: false, count: 3) });

        Text(cut.Find(".activity-status"), ".activity-status-body")
            .Should().Be("Rated 4. Credited 1 item to PAED-001. PAED-001, Semester 1, 2026: 3 of 3, met.");
    }

    [Fact]
    public void APausedEpasCompletion_WaitsInFlow03sWords_AndOpensMyProgressAtThatEpa()
    {
        // R3-W-card-paused: flow 03's sentence, unchanged, and no count (the count read names no paused EPA). The paused
        // EPA's page opens, so "Open My progress" lands there, driven by the activity's EPA, named for where it lands
        // (T355, build review D1: the board wins).
        var cut = Render(new PageSender(CompletedOnPausedEpa(credited: 0)));

        var card = cut.Find(".activity-status");
        Text(card, ".activity-status-body").Should().Be("Rated 4. Its credit to PAED-001 waits while the EPA is paused.");
        var progress = card.QuerySelector(".activity-status-action a")!;
        progress.TextContent.Trim().Should().Be("Open My progress");
        progress.GetAttribute("href").Should().Be($"/portfolio/progress/{CompletedOnPausedEpa(credited: 0).Activity.EpaId}");
        progress.GetAttribute("aria-label").Should().Be("Open My progress at PAED-001");
    }

    [Fact]
    public void ACompletionCreditedBeforeThePause_ReadsAsCredited_NotAsWaiting()
    {
        // Note 2: the paused sentence keys on the credit and the pause together.
        var cut = Render(new PageSender(CompletedOnPausedEpa(credited: 1)));

        Text(cut.Find(".activity-status"), ".activity-status-body").Should().Be("Rated 4. Credited 1 item to PAED-001.");
    }

    [Fact]
    public void ACompletionThatCreditedNothing_KeepsTheBuiltSentence_WithNoCount()
    {
        // Spec § 1: credited 0 keeps "It counted towards no curriculum requirement." and no count.
        var cut = Render(new PageSender(Completed(credited: 0)) { CountLine = Line(isCurrent: true, count: 1) });

        Text(cut.Find(".activity-status"), ".activity-status-body")
            .Should().Be("Rated 4. It counted towards no curriculum requirement.");
    }

    [Fact]
    public void ACompletionAboutNoEpaOfHerCurriculum_HasNoCount_AndOpensMyProgressItself()
    {
        // The count read answers null (no EPA, or none in force on her curriculum): flow 03's card, the plain link.
        var cut = Render(new PageSender(Completed()));

        var card = cut.Find(".activity-status");
        Text(card, ".activity-status-body").Should().Be("Rated 4. Credited 1 item to PAED-001.");
        var progress = card.QuerySelector(".activity-status-action a")!;
        progress.GetAttribute("href").Should().Be("/portfolio/progress");
        progress.HasAttribute("aria-label").Should().BeFalse();
    }

    [Fact]
    public void AFailedCountRead_DropsTheSentence_KeepsFlow03sCard_AndIsLogged()
    {
        // Note 4: the failure never fails the page, and never shows its text.
        var logger = new CapturingLogger<ActivityView>();
        Services.AddSingleton<Microsoft.Extensions.Logging.ILogger<ActivityView>>(logger);
        var cut = Render(new PageSender(Completed()) { CountLineFailure = new InvalidOperationException("Npgsql: gone") });

        var card = cut.Find(".activity-status");
        Text(card, ".activity-status-body").Should().Be("Rated 4. Credited 1 item to PAED-001.");
        card.QuerySelector(".activity-status-action a")!.GetAttribute("href").Should().Be("/portfolio/progress");
        cut.Markup.Should().NotContain("Npgsql");
        logger.Entries.Should().ContainSingle(entry => entry.Level == Microsoft.Extensions.Logging.LogLevel.Warning)
            .Which.Exception.Should().BeOfType<InvalidOperationException>();
    }

    [Fact]
    public void TheCountIsReadOnlyForItsRegistrar()
    {
        // Her own count, never shown to her assessor (C5): the page does not ask for it.
        SignIn(Assessor);
        var sender = new PageSender(Completed()) { CountLine = Line(isCurrent: true, count: 1) };
        var cut = Render(sender);

        sender.CountLineReads.Should().BeEmpty();
        Text(cut.Find(".activity-status"), ".activity-status-body").Should().NotContain("this semester");
        cut.FindAll(".activity-status-action").Should().BeEmpty();
    }

    [Fact]
    public void TheCountIsNotReadForAnUnfinishedActivity()
    {
        var sender = new PageSender(Requested()) { CountLine = Line(isCurrent: true, count: 1) };
        Render(sender);

        sender.CountLineReads.Should().BeEmpty();
    }

    [Fact]
    public void ReturnedWork_IsWithItsAuthor_QuotingTheNote()
    {
        var cut = Render(new PageSender(Returned()));

        var card = cut.Find(".activity-status");
        Text(card, ".activity-status-headline").Should().Be("With you. Sarah Botha returned it on 2026-09-29 11:05 SAST.");
        Text(card, ".activity-status-quote p").Should().Be("Say more about the handover.");
        Text(card, ".activity-status-body").Should().Be("Change your request and submit it again.");
    }

    // ---- T347: a closed record's locked sections say why they are empty ----

    [Fact]
    public void ADeclinedRequestsLockedSections_SayTheyWereNeverFilledIn_BecauseItWasDeclined()
    {
        var cut = Render(new PageSender(Declined()));

        cut.FindAll(".form-section--locked .form-section-empty").Select(body => body.TextContent.Trim())
            .Should().NotBeEmpty().And.OnlyContain(body => body == "Not filled in: it was declined.");
    }

    [Fact]
    public void ADraftCancelledBeforeFiling_SaysItWasCancelledBeforeItWasSubmitted()
    {
        var draft = Draft();
        var cancelled = draft with
        {
            Activity = draft.Activity with
            {
                CurrentState = "cancelled",
                CurrentStateLabel = "Cancelled",
                Transitions = [CreateRow(), Row(2, "draft", "cancelled", "cancel", "Draft", "Cancelled", Subject, "Sipho Ndlovu", Moved)]
            },
            Holder = new ActivityHolderDto(ActivityHolderKind.Closed, null, null, false, Moved),
            AvailableActions = []
        };
        var cut = Render(new PageSender(cancelled));

        cut.FindAll(".form-section--locked .form-section-empty").Select(body => body.TextContent.Trim())
            .Should().NotBeEmpty().And.OnlyContain(body => body == "Not filled in: it was cancelled before it was submitted.");
    }

    [Fact]
    public void AClosedStateWhoseLabelIsNoParticiple_IsQuoted_NotLowercasedIntoASentence()
    {
        var declined = Declined();
        var noShow = declined with { Activity = declined.Activity with { CurrentStateLabel = "No show" } };

        ActivityPageModel.From(noShow, Subject).LockedClosedReason.Should().Be("it closed as No show");
        ActivityPageModel.From(declined, Subject).LockedClosedReason.Should().Be("it was declined");
    }

    [Fact]
    public void ACompletedRecordsEmptyLockedSection_GivesNoReason()
        => ActivityPageModel.From(Completed(), Subject).LockedClosedReason.Should().BeNull("finished work was not closed");

    // ---- About ----

    [Fact]
    public void About_NamesTheNomineeByItsFieldsLabel_TheEpaInFull_AndALateFiling()
    {
        var cut = Render(new PageSender(Requested(daysAfterEncounter: 20)));

        var about = About(cut);
        about["Registrar"].Should().Be("Sipho Ndlovu");
        about["Assessor"].Should().Be("Fatima Khumalo");
        about["EPA"].Should().Be("PAED-002 — Managing common paediatric presentations");
        about["Filed"].Should().Be("2026-09-29, 20 days after the encounter (late)");
        about["Credit"].Should().Be("None until it is completed");
        about.Should().ContainKey("Date observed", "the date row takes the form's own label for it (T347)")
            .And.NotContainKey("Encounter");
        Text(cut.Find(".activity-status"), ".activity-status-meta").Should().Be("Filed 20 days after the encounter: recorded as late.");
    }

    // ---- Cancel ----

    [Fact]
    public void CancelOnADraft_IsLastInTheBar_AndItsDialogSpeaksOfTheDraft()
    {
        var cut = Render(new PageSender(Draft()));

        cut.FindAll(".activity-moves > .form-actions--moves > button").Last().TextContent.Trim().Should().Be("Cancel this draft…");
        var dialog = cut.Find("dialog");
        dialog.QuerySelector("h2")!.TextContent.Should().Be("Cancel this draft?");
        dialog.QuerySelector("p")!.TextContent.Should().Be("A cancelled draft cannot be reopened, and it credits nothing.");
        dialog.QuerySelectorAll("button").Select(button => button.TextContent.Trim()).Should().Equal("Keep the draft", "Cancel draft");
    }

    [Fact]
    public void CancelOnARequest_AsksFirst_InTheRequestsWords_ThenMovesAndSaysCancelled()
    {
        var sender = new PageSender(Requested(), Cancelled());
        var cut = Render(sender);

        var dialog = cut.Find("dialog");
        dialog.QuerySelector("h2")!.TextContent.Should().Be("Cancel this request?");
        dialog.QuerySelector("p")!.TextContent.Should().Be(
            "It leaves Fatima Khumalo's Activity inbox. A cancelled request cannot be reopened, and it credits nothing.");
        dialog.QuerySelectorAll("button").Select(button => button.TextContent.Trim()).Should().Equal("Keep the request", "Cancel request");

        cut.Find(".activity-status-action button").Click();
        sender.Transitions.Should().BeEmpty("the dialog asks first");
        cut.Find("dialog .btn-danger").Click();

        sender.Transitions.Should().ContainSingle().Which.TransitionKey.Should().Be("cancel");
        cut.WaitForAssertion(() => cut.Find("#activity-result").TextContent.Should().Contain("Cancelled."));
    }

    // ---- moves, Save draft and refusals ----

    [Fact]
    public void ASubmit_SaysWhereItIsNow_AndWhoseInboxItIsIn()
    {
        var sender = new PageSender(Draft(), Requested());
        var cut = Render(sender);

        Button(cut, "Submit to Fatima Khumalo").Click();

        cut.WaitForAssertion(() => cut.Find("#activity-result").TextContent.Should()
            .Contain("Submitted. It is now Requested.").And.Contain("It is in Fatima Khumalo's Activity inbox."));
        cut.Find("#activity-result .alert-success strong").TextContent.Should().Be("Submitted. It is now Requested.");

        // T350: a move made as its author has no way on, and the page reads nothing more for one.
        sender.WaitingReads.Should().Be(0);
        cut.FindAll(".way-on, .way-on-none").Should().BeEmpty();
    }

    [Fact]
    public void TheCheckLine_NamesTheNomineeAndTheStateItWillWaitIn()
    {
        // Encountered today, so the check line has no late clause to add (D6, below).
        var cut = Render(new PageSender(DraftEncountered(0)));

        cut.Find(".submit-check").TextContent.Trim().Should().Be(
            "When you submit: it goes to Fatima Khumalo's Activity inbox and stays Requested until Fatima Khumalo acts on it.");
    }

    [Fact]
    public void SaveDraft_SavesTheEditsWithoutAMove_AndSaysItIsNotSubmitted()
    {
        var sender = new PageSender(Draft(), Draft());
        var cut = Render(sender);

        cut.Find("#presenting_problem-in").Input("Nine-month-old with gastroenteritis");
        Button(cut, "Save draft").Click();

        var save = sender.Saves.Should().ContainSingle().Subject;
        save.ActivityId.Should().Be(7);
        using (var patch = JsonDocument.Parse(save.DataPatchJson))
        {
            patch.RootElement.GetProperty("presenting_problem").GetString().Should().Be("Nine-month-old with gastroenteritis");
        }

        sender.Transitions.Should().BeEmpty("a save is not a move (E3)");
        cut.WaitForAssertion(() => cut.Find("#activity-result").TextContent.Should()
            .Contain("Draft saved. It has not been submitted.").And.Contain("It is in nobody's inbox until you submit it."));
    }

    /// <summary>
    /// T348: a teaching log's move is Log and nobody acts on it after, so its draft's card and its Draft saved result name
    /// the move: "Not logged yet", "until you log it", never "submit".
    /// </summary>
    [Fact]
    public void ATeachingLogsDraft_SaysLog_OnItsCardAndInItsSaveResult()
    {
        var sender = new PageSender(TeachingLogDraft(), TeachingLogDraft());
        var cut = Render(sender);

        var card = cut.Find(".activity-status");
        Text(card, ".activity-status-headline").Should().Be("With you. Not logged yet.");
        Text(card, ".activity-status-body").Should().Be(
            "Finish the teaching session and log it. Nothing happens to it until you log it.");

        cut.Find("#topic-in").Input("Bronchiolitis for the interns");
        Button(cut, "Save draft").Click();

        cut.WaitForAssertion(() => cut.Find("#activity-result").TextContent.Should()
            .Contain("Draft saved. It has not been logged.").And.Contain("Nothing happens to it until you log it.")
            .And.NotContain("submit"));
    }

    [Fact]
    public void ATeachingLogsDraft_HeldBySomeoneElse_SaysUntilTheyLogIt()
    {
        SignIn(Assessor);
        var draft = TeachingLogDraft();
        var cut = Render(new PageSender(draft with
        {
            Holder = new ActivityHolderDto(ActivityHolderKind.Author, Subject, "Sipho Ndlovu", false, Created),
            AvailableActions = []
        }));

        var card = cut.Find(".activity-status");
        Text(card, ".activity-status-headline").Should().Be("With Sipho Ndlovu. Not logged yet.");
        Text(card, ".activity-status-body").Should().Be("Nothing happens to it until Sipho Ndlovu logs it.");
    }

    [Fact]
    public void ASaveRefusedForAField_IsSummarised_WithALinkToItsInput()
    {
        var sender = new PageSender(Draft())
        {
            SaveFailure = new ActivityFieldsRefusedException("Date observed: The date cannot be after today (2026-09-29).", ["observed_on"])
        };
        var cut = Render(sender);

        cut.Find("#presenting_problem-in").Input("Something");
        Button(cut, "Save draft").Click();

        cut.WaitForAssertion(() => cut.Find($"#{RefusalSummary.DefaultId}").Should().NotBeNull());
        var summary = cut.Find($"#{RefusalSummary.DefaultId}");
        summary.TextContent.Should().Contain("Not saved. It is still a draft.").And.Contain("Fix the field below and save again.");
        var link = summary.QuerySelector("a")!;
        link.GetAttribute("href").Should().Be("#observed_on-in");
        link.TextContent.Should().Be("Date observed: The date cannot be after today (2026-09-29).");
    }

    [Fact]
    public void ASubmitRefusedForTwoFields_SaysItIsStillADraft_AndLinksEachField()
    {
        var sender = new PageSender(Draft())
        {
            TransitionFailure = new ActivityFieldsRefusedException(
                "Presenting problem: A value is required. Case complexity: A value is required.",
                ["presenting_problem", "complexity"])
        };
        var cut = Render(sender);

        Button(cut, "Submit to Fatima Khumalo").Click();

        cut.WaitForAssertion(() => cut.Find($"#{RefusalSummary.DefaultId}").Should().NotBeNull());
        var summary = cut.Find($"#{RefusalSummary.DefaultId}");
        summary.GetAttribute("tabindex").Should().Be("-1", "it takes the focus (Spec § 1, Refusal)");
        summary.QuerySelector("strong")!.TextContent.Should().Be("Not submitted. It is still a draft.");
        summary.TextContent.Should().Contain("Fix the 2 fields below and submit again.");
        summary.QuerySelectorAll("a").Select(link => (link.GetAttribute("href"), link.TextContent)).Should().Equal(
            ("#presenting_problem-in", "Presenting problem: A value is required."),
            ("#complexity-in", "Case complexity: A value is required."));
    }

    [Fact]
    public void ARefusedSubmit_ShowsEachFieldItsOwnPartOfTheRefusal_UnderItsControl()
    {
        // The page hands the form the refusal's words (RefusalMessage), as Log an activity does, so the field says what is
        // wrong with it and not only the summary (T342, C8; the integration of lanes B and C).
        var sender = new PageSender(Draft())
        {
            TransitionFailure = new ActivityFieldsRefusedException(
                "Presenting problem: A value is required. Case complexity: A value is required.",
                ["presenting_problem", "complexity"])
        };
        var cut = Render(sender);

        Button(cut, "Submit to Fatima Khumalo").Click();

        cut.WaitForAssertion(() => cut.Find("#presenting_problem-msg").TextContent.Trim().Should().Be("A value is required."));
        cut.Find("#presenting_problem-in").GetAttribute("aria-describedby").Should().Contain(RefusalSummary.DefaultId);
    }

    [Fact]
    public void AFilledSection_SaysWhoFilledItIn_AndOnWhatDay()
    {
        // The mover who left the state the section could be filled in: the registrar's submit for the request, the
        // assessor's complete for the entrustment; the day on the South African calendar (Spec § 2). The feedback holds
        // nothing here, so it is a locked section, which names who was to fill it in instead.
        var cut = Render(new PageSender(Completed()));

        string Owner(string sectionKey)
            => cut.Find($"#{ActivityFieldIds.Section(sectionKey)}").ParentElement!.QuerySelector(".form-section-owner")!.TextContent.Trim();

        Owner("request").Should().Be("Filled in by Sipho Ndlovu, 2026-09-29");
        Owner("assessment").Should().Be("Filled in by David Naidoo, 2026-09-29");
        Owner("feedback").Should().Be("David Naidoo was to fill this in.");
    }

    [Fact]
    public void ACancelledRequest_NamesWhoFilledInTheRequest_AndNobodyForTheAssessorsPart()
    {
        var model = ActivityPageModel.From(Cancelled(), Subject);

        model.SectionAttributions().Should().Equal(new Dictionary<string, string>
        {
            ["request"] = "Filled in by Sipho Ndlovu, 2026-09-29"
        });
    }

    // ---- the history ----

    [Fact]
    public void TheHistory_IsOldestFirst_InSouthAfricanTime_WithTheCreateRowFromNothing_AndANoteOnItsOwnRow()
    {
        var cut = Render(new PageSender(Declined()));

        var rows = cut.FindAll("table.history-table tbody tr").ToList();
        rows.Should().HaveCount(4, "three moves and the decline's note");
        rows[0].QuerySelectorAll("td").Select(cell => cell.TextContent.Trim()).Take(4).Should().Equal(
            "Create", "— → Draft", "Sipho Ndlovu", "2026-09-29 09:10 SAST");
        rows[1].QuerySelectorAll("td")[3].TextContent.Trim().Should().Be("2026-09-29 09:12 SAST");
        var note = rows[3].QuerySelector("td")!;
        note.GetAttribute("colspan").Should().Be("5");
        note.TextContent.Trim().Should().Be("Note: Not my patient.");

        cut.Find(".history-details summary").TextContent.Trim().Should().Be("All 3 moves");
        cut.FindAll(".history-details summary svg.history-details-marker").Should().ContainSingle(
            "the flex summary draws its own disclosure marker (A7)");
        cut.Find(".history-zone").TextContent.Should().Be("Times are South African time.");
    }

    // ---- the page's other states ----

    [Fact]
    public void AnActivityThatDoesNotExist_OrCannotBeOpened_IsOnePage_ActivityUnavailable()
    {
        // C7, T101: the query answers null for both, and the page never tells them apart.
        var cut = Render(new PageSender((ActivityDetailDto?)null), waitFor: "Activity unavailable", acting: Acting(WombatRoles.Trainee));

        cut.Find("h1").TextContent.Trim().Should().Be("Activity unavailable");
        TabTitle.Of(this, cut).Should().Be("Activity unavailable · Wombat");
        cut.Find(".detail-card--empty").TextContent.Should().Contain("This activity does not exist, or you cannot open it.");
        cut.Find(".detail-card--empty a").GetAttribute("href").Should().Be("/activities/mine");
        cut.FindAll(".activity-status").Should().BeEmpty();
    }

    [Fact]
    public void ALoadThatFails_SaysNothingChanged_OffersTryAgain_AndNeverShowsTheExceptionsText()
    {
        var sender = new PageSender(Draft()) { LoadFailure = new InvalidOperationException("Npgsql: connection refused on 10.0.0.4") };
        var cut = Render(sender, waitFor: "Could not load this activity.");

        var alert = cut.Find(".alert-danger");
        alert.GetAttribute("role").Should().Be("alert");
        alert.TextContent.Should().Contain("Could not load this activity. Nothing has changed. Try again, or come back in a few minutes.");
        cut.Markup.Should().NotContain("Npgsql");
        cut.Find("h1").TextContent.Trim().Should().Be("Activity");

        sender.LoadFailure = null;
        Button(cut, "Try again").Click();
        cut.WaitForAssertion(() => cut.FindAll(".activity-status").Should().ContainSingle());
    }

    [Fact]
    public void TheHeadingIsTheActivitysName_AndSoIsItsTab()
    {
        var cut = Render(new PageSender(Requested()));

        cut.Find("h1").TextContent.Trim().Should().Be("Mini-CEX (Paediatrics) · PAED-002 · 2026-09-09");
        TabTitle.Of(this, cut).Should().Be("Mini-CEX (Paediatrics) · PAED-002 · 2026-09-09 · Wombat");
    }

    // ---- the fix pass (T342 step 6, the build review) ----

    [Fact]
    public void TheCheckLine_OnALateDraft_SaysItWillBeRecordedAsLate()
    {
        // D6: the draft's check line counts as Log an activity's does, from the encounter date and today in South Africa.
        var cut = Render(new PageSender(DraftEncountered(20)));

        cut.Find(".submit-check").TextContent.Trim().Should().Be(
            "When you submit: it goes to Fatima Khumalo's Activity inbox and stays Requested until Fatima Khumalo acts on it. " +
            "Filed today, 20 days after the encounter: it will be recorded as late.");
    }

    [Fact]
    public void AStoredNomineeNoLongerOffered_IsNamedNowhere_NotOnTheButtonTheCheckLineOrTheLockedSections()
    {
        // D1, Step A.6.6: the assessor named on the draft is no longer on the directory's list (locked out, or gone). The
        // server still sends their name as HandsToName and NomineeName; the page names them nowhere the draft is written,
        // as Log an activity names nobody for a value it no longer offers.
        _reference.Nominees = [new ActivityCatalogueOption(Assessor, $"Fatima Khumalo {NomineeNames.NotOnTheListSuffix}")];
        var cut = Render(new PageSender(DraftEncountered(0)));

        cut.FindAll(".activity-moves > .form-actions--moves > button").First().TextContent.Trim().Should().Be("Submit");
        cut.Find(".submit-check").TextContent.Trim().Should().Be(
            "When you submit: it goes to the Activity inbox of the assessor you name, and stays Requested until that assessor acts on it.");
        cut.FindAll(".form-section--locked .form-section-owner").Select(owner => owner.TextContent.Trim())
            .Should().NotBeEmpty().And.OnlyContain(line => line == "The assessor you name fills this in");
        cut.Find(".form-actions--moves").TextContent.Should().NotContain("Fatima Khumalo");
    }

    [Fact]
    public void ARefusalSummarysLink_FocusesItsFieldInPlace_AndNavigatesNowhere()
    {
        // A1: <base href="/"> would make "#observed_on-in" a navigation to Home, losing what was typed. The link keeps its
        // href for a page with no circuit, and pressed, focuses the field by script.
        var sender = new PageSender(Draft())
        {
            TransitionFailure = new ActivityFieldsRefusedException("Date observed: The date cannot be after today (2026-09-29).", ["observed_on"])
        };
        var cut = Render(sender);
        var navigation = Services.GetRequiredService<FakeNavigationManager>();
        var before = navigation.Uri;

        Button(cut, "Submit to Fatima Khumalo").Click();
        cut.WaitForAssertion(() => cut.Find($"#{RefusalSummary.DefaultId} a").Should().NotBeNull());
        var link = cut.Find($"#{RefusalSummary.DefaultId} a");
        link.GetAttribute("href").Should().Be("#observed_on-in");
        link.Attributes.Select(attribute => attribute.Name).Should().Contain(
            "blazor:onclick:preventdefault", "the browser must not follow the fragment against <base href=\"/\">");

        link.Click();

        JSInterop.Invocations.Where(call => call.Identifier == PageFocus.FocusByIdIdentifier)
            .Should().ContainSingle().Which.Arguments.Should().Equal("observed_on-in");
        navigation.Uri.Should().Be(before, "the link moves the focus, never the page");
        navigation.History.Should().BeEmpty();
    }

    [Fact]
    public void TryAgain_ThatReads_FocusesTheHeading_AndOneThatFailsAgain_FocusesTheAlert()
    {
        // A3: one StatePanel across the retry, so its answer takes the focus: the h1 (by script, FocusOnNavigate does not
        // run again on the same page), or the alert drawn again.
        var sender = new PageSender(Draft()) { LoadFailure = new InvalidOperationException("down") };
        var cut = Render(sender, waitFor: "Could not load this activity.");

        Button(cut, "Try again").Click();
        cut.WaitForAssertion(() => JSInterop.Invocations.Count(call => call.Identifier == "Blazor._internal.domWrapper.focus").Should().Be(1));
        var alert = cut.FindComponent<ActionResult>().Instance.Element;
        JSInterop.Invocations.Single(call => call.Identifier == "Blazor._internal.domWrapper.focus")
            .Arguments[0].Should().BeOfType<Microsoft.AspNetCore.Components.ElementReference>().Which.Id.Should().Be(alert.Id);
        JSInterop.Invocations.Should().NotContain(call => call.Identifier == PageFocus.FocusHeadingIdentifier);

        sender.LoadFailure = null;
        Button(cut, "Try again").Click();
        cut.WaitForAssertion(() => cut.FindAll(".activity-status").Should().ContainSingle());
        cut.WaitForAssertion(() => JSInterop.Invocations.Should().Contain(call => call.Identifier == PageFocus.FocusHeadingIdentifier));
        cut.Find("h1").TextContent.Trim().Should().Be("Mini-CEX (Paediatrics) · PAED-002 · 2026-09-09");
    }

    [Fact]
    public void OneHeader_HeadsTheLoadAndTheLoadedPage_ItsTitleChanging_AndTheLoadingLineIsAlwaysThere()
    {
        // A5: the h1 FocusOnNavigate focused on arrival is the one the loaded page shows, not a second header drawn in its
        // place. A6: the loading line's live region is on the page before it has words, and stays after.
        var sender = new PageSender(Draft()) { Gate = new TaskCompletionSource() };
        Services.AddSingleton<IScopedSender>(sender);
        var cut = RenderComponent<ActivityView>(parameters => parameters.Add(page => page.ActivityId, 7));

        var header = cut.FindComponent<PageHeader>();
        cut.FindComponents<PageHeader>().Should().ContainSingle();
        cut.Find("h1").TextContent.Trim().Should().Be("Loading the activity");
        StatusLine(cut).Should().Be("Loading the activity.");

        sender.Gate.SetResult();
        cut.WaitForState(() => cut.Markup.Contains("Who has it now"));

        cut.FindComponents<PageHeader>().Should().ContainSingle().Which.Should().BeSameAs(header);
        cut.Find("h1").TextContent.Trim().Should().Be("Mini-CEX (Paediatrics) · PAED-002 · 2026-09-09");
        StatusLine(cut).Should().BeEmpty("the region stays, emptied");
    }

    [Fact]
    public void OnArrival_OnlyTheResultIsBold_WhoseInboxItIsIn_IsPlain()
    {
        // D7: Log an activity hands over one message; the page shows it as it shows a move made here.
        Services.AddSingleton<IScopedSender>(new PageSender(Requested()));
        Services.GetRequiredService<ActivityNotices>().Post(
            7, "success", "Submitted. It is now Requested. It is in Fatima Khumalo's Activity inbox.");
        var cut = RenderComponent<ActivityView>(parameters => parameters.Add(page => page.ActivityId, 7));
        cut.WaitForState(() => cut.Markup.Contains("Who has it now"));

        var result = cut.Find("#activity-result .alert-success");
        result.QuerySelector("strong")!.TextContent.Should().Be("Submitted. It is now Requested.");
        result.TextContent.Trim().Should().EndWith("It is in Fatima Khumalo's Activity inbox.");
    }

    [Fact]
    public void SplitResult_PartsTheResultFromWhoseInboxItIsIn()
    {
        ActivityPageModel.SplitResult("Draft saved. It has not been submitted. It is in nobody's inbox until you submit it.")
            .Should().Be(("Draft saved. It has not been submitted.", "It is in nobody's inbox until you submit it."));
        ActivityPageModel.SplitResult("Logged.").Should().Be(("Logged.", (string?)null));
    }


    // ---- T350, flow 04: the assessor's side (R3-C-Activity; R3-Spec § 1, § 3, § 4; DESIGN.md R3) ----

    [Fact]
    public void AfterACompletion_TheResultSaysWhatIsLeft_AndTheWayOnFollowsItOutsideTheLiveRegion()
    {
        // Q6, C1, C2 (R3-P-completed-next): "Completed. 1 more waits for you.", then the next row, Open the next named for
        // it, and Back to the acting role's list. The activity just moved is left out of the read.
        SignIn(Assessor);
        var sender = new PageSender(ToRate(), Completed()) { Waiting = Waiting(Moved7(), Review9()) };
        var cut = Render(sender, acting: Acting(WombatRoles.Assessor));

        Button(cut, "Complete").Click();

        cut.WaitForAssertion(() => cut.FindAll(".way-on").Should().ContainSingle());
        sender.WaitingReads.Should().Be(1, "one more read, after the move commits");
        // T351 (R4): the first row and the count, less the activity just moved; not the whole list.
        sender.WaitingQueries.Should().ContainSingle().Which.Should().Match<ListWaitingForYouQuery>(
            query => query.Take == 1 && query.ExceptActivityId == 7);
        var result = cut.Find("#activity-result");
        Words(result).Should().Be("Completed. 1 more waits for you.", "the live region holds the sentence and the count only");
        result.QuerySelector(".alert")!.GetAttribute("role").Should().Be("status");
        result.QuerySelector("strong")!.TextContent.Should().Be("Completed.");
        result.QuerySelectorAll(".way-on, a, button").Should().BeEmpty();

        var wayOn = cut.Find("section.way-on");
        wayOn.GetAttribute("aria-label").Should().Be("The next activity waiting for you");
        result.NextElementSibling!.ClassList.Should().Contain("way-on", "straight after the result, outside it");
        var row = wayOn.QuerySelector("li.needs-you-row")!;
        row.ClassList.Should().Contain("needs-you-row--overdue");
        row.QuerySelector(".activity-link")!.TextContent.Should().Contain("Portfolio and Logbook Review (Paediatrics) · PAED-015 · 2026-09-29")
            .And.Contain("from Pieter du Plessis");
        row.QuerySelector(".needs-you-badges")!.TextContent.Should().Contain("Awaiting review").And.Contain("Overdue");
        row.QuerySelector(".needs-you-why")!.TextContent.Trim().Should().Be("Waiting 8 days, since 2026-09-22 08:06 SAST.");

        var buttons = wayOn.QuerySelectorAll(".form-actions a").ToList();
        buttons.Select(button => button.TextContent.Trim()).Should().Equal("Open the next", "Back to Activity inbox");
        buttons[0].ClassList.Should().Contain("btn-primary");
        buttons[0].GetAttribute("href").Should().Be("/activities/9");
        buttons[0].GetAttribute("aria-label").Should().Be(
            "Open the next: Portfolio and Logbook Review (Paediatrics) · PAED-015 · 2026-09-29, from Pieter du Plessis");
        buttons[1].GetAttribute("href").Should().Be("/activities/inbox");

        // C10 d: the result takes the focus; the next Tab is Open the next, the row's own link being out of the tab order.
        wayOn.QuerySelectorAll("a[href]:not([tabindex='-1']), button").First().TextContent.Trim().Should().Be("Open the next");
        row.QuerySelector(".activity-link")!.GetAttribute("tabindex").Should().Be("-1");
        cut.WaitForAssertion(() => JSInterop.Invocations.Should().Contain(call =>
            call.Identifier == "Blazor._internal.domWrapper.focus" &&
            ((Microsoft.AspNetCore.Components.ElementReference)call.Arguments[0]!).Id == cut.FindComponent<ActionResult>().Instance.Element.Id));
    }

    [Theory]
    [InlineData("Completed.", "Completed. Nothing else waits for you.")]
    [InlineData("Discussed.", "Discussed. Nothing else waits for you.")]
    public void WithNothingLeft_TheResultSaysSo_AndTheWayOnIsGoToHome(string sentence, string expected)
    {
        // C1 (R3-P-completed-last, R3-P-discussed): a move into a final state reads as that state (a Return: the next
        // test). Nothing left: no row, and Go to Home.
        SignIn(Assessor);
        var sender = new PageSender(ToRate(sentence), Completed()) { Waiting = Waiting(Moved7()) };
        var cut = Render(sender, acting: Acting(WombatRoles.Assessor));

        Button(cut, "Complete").Click();

        cut.WaitForAssertion(() => cut.FindAll(".way-on-none").Should().ContainSingle());
        Words(cut.Find("#activity-result")).Should().Be(expected);
        cut.FindAll("section.way-on").Should().BeEmpty();
        var home = cut.Find("p.way-on-none a");
        home.TextContent.Trim().Should().Be("Go to Home");
        home.GetAttribute("href").Should().Be("/");
        cut.Find("#activity-result").NextElementSibling!.ClassList.Should().Contain("way-on-none");
    }

    /// <summary>
    /// T351 (R5): the way on follows the arm that admits the move, not who the reader is. Dr Khumalo raised this request
    /// on Sipho's behalf, so she is its creator, and completes it as its named assessor: "Nothing else waits for you."
    /// and the way on, not flow 03's inbox sentence.
    /// </summary>
    [Fact]
    public void ACreatorWhoCompletesAsTheNamedAssessor_GetsTheWayOn()
    {
        SignIn(Assessor);
        var raisedByHer = ToRate() with { Activity = ToRate().Activity with { CreatedByUserId = Assessor } };
        var sender = new PageSender(raisedByHer, Completed()) { Waiting = Waiting(Moved7()) };
        var cut = Render(sender, acting: Acting(WombatRoles.Assessor));

        Button(cut, "Complete").Click();

        cut.WaitForAssertion(() => cut.FindAll(".way-on-none").Should().ContainSingle());
        Words(cut.Find("#activity-result")).Should().Be("Completed. Nothing else waits for you.");
        sender.WaitingReads.Should().Be(1);
        cut.Find("p.way-on-none a").TextContent.Trim().Should().Be("Go to Home");
    }

    /// <summary>
    /// T351 (R5), the other half: the same creator submitting a request she raised moves it by the author's arm only
    /// (<c>subject|creator</c>), so she keeps flow 03's sentence, whose inbox it is in, and no way on.
    /// </summary>
    [Fact]
    public void ACreatorWhoSubmits_KeepsFlow03sSentence()
    {
        SignIn(Assessor);
        var draft = Detail("draft", "Draft", new ActivityHolderDto(ActivityHolderKind.Author, Assessor, "Fatima Khumalo", true, Created),
            [CreateRow()], [SubmitAction()],
            editable: ["epa_id", "assessor_user_id", "observed_on", "setting", "presenting_problem", "complexity"],
            createdBy: Assessor);
        var sender = new PageSender(draft, Requested()) { Waiting = Waiting(Moved7()) };
        var cut = Render(sender, acting: Acting(WombatRoles.Assessor));

        Button(cut, "Submit to Fatima Khumalo").Click();

        cut.WaitForAssertion(() => cut.Find("#activity-result").TextContent.Should()
            .Contain("Submitted. It is now Requested.").And.Contain("It is in Fatima Khumalo's Activity inbox."));
        sender.WaitingReads.Should().Be(0);
        cut.FindAll(".way-on, .way-on-none").Should().BeEmpty();
    }

    [Fact]
    public void AReturn_SaysItWentBackToTheRegistrar_ByName_NotTheStateItLeftBehind()
    {
        // T350 build review, D5: "It is now Draft." was the only result that named no act, and "Draft" read as the
        // assessor's own. A Return names the act and the person it went back to; the status card below still says Draft.
        SignIn(Assessor);
        var toReturn = ToRate() with
        {
            AvailableActions =
            [
                new ActivityActionDto("return", false) { TargetStateLabel = "Draft", ResultSentence = "It is now Draft.", AdmitsOtherThanAuthor = true }
            ]
        };
        var sender = new PageSender(toReturn, Returned()) { Waiting = Waiting(Moved7()) };
        var cut = Render(sender, acting: Acting(WombatRoles.Assessor));

        Button(cut, "Return").Click();

        cut.WaitForAssertion(() => cut.FindAll(".way-on-none").Should().ContainSingle());
        Words(cut.Find("#activity-result")).Should().Be("Returned to Sipho Ndlovu. Nothing else waits for you.");
    }

    [Fact]
    public void FromTheOtherRoleLine_ACommitteeMembersWayOn_GoesBackToHome_AndHerTrailIsHomeThenTheActivity()
    {
        // § 8 (R3-P-from-the-line): Dr Zulu, acting as Committee member, opens the Mini-CEX from her Home's line. No list
        // owns the page for her acting role: nothing is lit, the trail is Home › the activity, and Back to Home.
        SignIn(Assessor);
        var zulu = ActingRoleResolver.Resolve(WombatRoles.CommitteeMember, [WombatRoles.CommitteeMember, WombatRoles.Assessor]);
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, WombatRoles.CommitteeMember), new Claim(ClaimTypes.Role, WombatRoles.Assessor)], "Test"));
        NavOwners.TrailTo(typeof(ActivityView), zulu.Role, NavItems.For(zulu, user)).Should().Equal(new Crumb("Home", "/"));
        NavOwners.Lit(typeof(ActivityView), zulu.Role, NavItems.For(zulu, user)).Current.Should().Be(NavCurrent.None);

        var sender = new PageSender(ToRate(), Completed()) { Waiting = Waiting(Moved7(), Review9()) };
        var cut = Render(sender, acting: zulu);
        Button(cut, "Complete").Click();

        cut.WaitForAssertion(() => cut.FindAll(".way-on").Should().ContainSingle());
        var back = cut.FindAll(".way-on .form-actions a").Last();
        back.TextContent.Trim().Should().Be("Back to Home");
        back.GetAttribute("href").Should().Be("/");
    }

    [Fact]
    public void AWayOnReadThatFails_CostsOnlyTheTailAndTheWayOn_NeverTheResult()
    {
        SignIn(Assessor);
        var sender = new PageSender(ToRate(), Completed()) { WaitingFailure = new InvalidOperationException("Npgsql: gone") };
        var cut = Render(sender, acting: Acting(WombatRoles.Assessor));

        Button(cut, "Complete").Click();

        cut.WaitForAssertion(() => Words(cut.Find("#activity-result")).Should().Be("Completed."));
        cut.FindAll(".way-on, .way-on-none").Should().BeEmpty();
        cut.Markup.Should().NotContain("Npgsql");
    }

    [Theory]
    [InlineData(WombatRoles.Assessor, "Go to Activity inbox", "/activities/inbox")]
    [InlineData(WombatRoles.Trainee, "Go to My activities", "/activities/mine")]
    [InlineData(WombatRoles.CommitteeMember, "Go to Home", "/")]
    public void ActivityUnavailable_GoesToTheActingRolesList_ElseHome(string role, string label, string href)
    {
        // Round 1, E4; R3 (R3-P-unavailable).
        var cut = Render(new PageSender((ActivityDetailDto?)null), waitFor: "Activity unavailable", acting: Acting(role));

        var link = cut.Find(".detail-card--empty a");
        link.TextContent.Trim().Should().Be(label);
        link.GetAttribute("href").Should().Be(href);
    }

    [Fact]
    public void AReaderWithASectionToFill_HasAboutTwice_TheSecondUnderTheBarForAPhone_AndTheFormFolds()
    {
        // Round 1, E3; round 2, E2: About for 641px and up where it is, and under the bar below it, its ids suffixed.
        SignIn(Assessor);
        var cut = Render(new PageSender(ToRate()), acting: Acting(WombatRoles.Assessor));

        var abouts = cut.FindAll(".activity-about").ToList();
        abouts.Should().HaveCount(2);
        abouts[0].ClassList.Should().Contain("only-wide").And.NotContain("only-narrow");
        abouts[0].GetAttribute("aria-labelledby").Should().Be("activity-about-title");
        abouts[1].ClassList.Should().Contain("only-narrow").And.NotContain("only-wide");
        abouts[1].GetAttribute("aria-labelledby").Should().Be("activity-about-title-narrow");
        abouts[1].QuerySelector("#activity-about-title-narrow").Should().NotBeNull();
        abouts[1].QuerySelector("#activity-encounter-date-narrow").Should().NotBeNull();
        abouts[1].PreviousElementSibling!.ClassList.Should().Contain("activity-sections", "under the bar");
        cut.FindAll("[id]").GroupBy(element => element.Id).Where(group => group.Count() > 1).Should().BeEmpty("no id twice");
        cut.FindComponent<ActivityForm>().Instance.FoldFilledSections.Should().BeTrue();
    }

    [Fact]
    public void TheAuthorWritingTheirOwnDraft_KeepsFlow03sOrder_AboutOnce_AndNoFold()
    {
        var cut = Render(new PageSender(Draft()), acting: Acting(WombatRoles.Trainee));

        cut.FindAll(".activity-about").Should().ContainSingle().Which.ClassList.Should().NotContain("only-wide");
        cut.FindComponent<ActivityForm>().Instance.FoldFilledSections.Should().BeFalse();
    }

    [Fact]
    public void AnAssessorReadingWhatIsDone_KeepsThePagesOrder_AboutOnce_AndNoFold()
    {
        SignIn(Assessor);
        var cut = Render(new PageSender(Completed()), acting: Acting(WombatRoles.Assessor));

        cut.FindAll(".activity-about").Should().ContainSingle().Which.ClassList.Should().NotContain("only-wide");
        cut.FindComponent<ActivityDetail>().Instance.FoldFilledSections.Should().BeFalse();
    }

    [Fact]
    public void TheStatusCardsRegion_IsNamedByItsLabel_WhoHasItNow()
    {
        // Nit A10: a short name for the region, not the whole headline.
        var cut = Render(new PageSender(Requested()));

        var card = cut.Find(".activity-status");
        var labelledBy = card.GetAttribute("aria-labelledby");
        labelledBy.Should().Be("activity-status-label");
        cut.Find($"#{labelledBy}").TextContent.Trim().Should().Be("Who has it now");
    }

    [Fact]
    public void TheNotePanel_OnThePage_SpeaksOfTheRequest_AndARefusedNoteSaysItIsStillRequested()
    {
        // Note 4 and note 3's wiring (R3-P-decline-note, R3-P-decline-refused): the part is the form's first section's.
        SignIn(Assessor);
        var sender = new PageSender(ToRate()) { TransitionFailure = new InvalidOperationException("Decline requires a note.") };
        var cut = Render(sender, acting: Acting(WombatRoles.Assessor));

        Button(cut, "Decline").Click();
        cut.Find("#note-panel-title").TextContent.Should().Be("Decline this request");
        cut.Find("label[for='note-in']").TextContent.Trim().Should().Be("Note for Sipho Ndlovu *");
        Button(cut, "Keep the request").Should().NotBeNull();

        Button(cut, "Decline with this note").Click();

        cut.WaitForAssertion(() => cut.Find("#note-summary strong").TextContent.Should().Be("Not declined. It is still Requested."));
        cut.Find("#note-summary a").TextContent.Should().Be("Note for Sipho Ndlovu: Decline requires a note.");
    }

    // ---- helpers ----

    private static string StatusLine(IRenderedComponent<ActivityView> cut)
        => cut.FindAll("p[role='status']").Single(line => line.ParentElement!.ClassList.Contains("activity-page")).TextContent.Trim();

    private void SignIn(string userId)
    {
        _auth.SetAuthorized(userId);
        _auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, userId));
    }

    private IRenderedComponent<ActivityView> Render(PageSender sender, string waitFor = "Who has it now", ActingRole? acting = null)
    {
        Services.AddSingleton<IScopedSender>(sender);
        var cut = RenderComponent<ActivityView>(parameters =>
        {
            parameters.Add(page => page.ActivityId, 7);
            if (acting is not null)
            {
                parameters.AddCascadingValue(acting);
            }
        });
        cut.WaitForState(() => cut.Markup.Contains(waitFor));
        return cut;
    }

    private static ActingRole Acting(string role) => ActingRoleResolver.Resolve(role, [role]);

    // An element's words, its whitespace collapsed.
    private static string Words(AngleSharp.Dom.IElement element) => Regex.Replace(element.TextContent, @"\s+", " ").Trim();

    private static string Text(AngleSharp.Dom.IElement scope, string selector)
        => scope.QuerySelector(selector)!.TextContent.Trim();

    private static AngleSharp.Dom.IElement Button(IRenderedComponent<ActivityView> cut, string label)
        => cut.FindAll("button").First(button => button.TextContent.Trim() == label);

    private static Dictionary<string, string> About(IRenderedComponent<ActivityView> cut)
        => cut.FindAll(".activity-about .details-list > div").ToDictionary(
            row => row.QuerySelector("dt")!.TextContent.Trim(),
            row => row.QuerySelector("dd")!.TextContent.Trim());

    private static ActivityTransitionDto Row(int id, string from, string to, string key, string fromLabel, string toLabel,
        string actor, string actorName, DateTime at, string? note = null, int? credited = null, int? daysAfter = null)
        => new(id, from, to, key, fromLabel, toLabel, key == "create" ? "Create" : char.ToUpperInvariant(key[0]) + key[1..],
            actor, at, note, "{}", credited, null, daysAfter) { ActorName = actorName };

    private static ActivityTransitionDto CreateRow() => Row(1, "draft", "draft", "create", "Draft", "Draft", Subject, "Sipho Ndlovu", Created);

    private static ActivityTransitionDto SubmitRow(int? daysAfter = null)
        => Row(2, "draft", "requested", "submit", "Draft", "Requested", Subject, "Sipho Ndlovu", Submitted, daysAfter: daysAfter);

    private const string StoredData = """{"epa_id":"12","assessor_user_id":"assessor-1","observed_on":"2026-09-09"}""";

    private static ActivityDetailDto Detail(
        string state,
        string stateLabel,
        ActivityHolderDto holder,
        IReadOnlyList<ActivityTransitionDto> transitions,
        IReadOnlyList<ActivityActionDto> actions,
        IReadOnlyList<string>? editable = null,
        string dataJson = StoredData,
        ActivityReturnDto? returned = null,
        string createdBy = Subject)
    {
        var activity = new ActivityDto(
            7, 2, "mini_cex_cpsa", "Mini-CEX (Paediatrics)", "mini_cex",
            1,
            SeedSchemas.Schema("mini_cex_cpsa"),
            SeedSchemas.Workflow("mini_cex_cpsa"),
            "[]",
            SeedSchemas.CreditRules("mini_cex_cpsa")!,
            Subject, 1, createdBy, state, stateLabel, dataJson, 12, null,
            new DateOnly(2026, 9, 9), true, Created, Submitted, transitions);

        return new ActivityDetailDto(activity, editable ?? [], actions)
        {
            Holder = holder,
            Returned = returned,
            NomineeName = "Fatima Khumalo",
            DisplayName = "Mini-CEX (Paediatrics) · PAED-002 · 2026-09-09",
            SubjectName = "Sipho Ndlovu",
            EpaCode = "PAED-002",
            EpaTitle = "Managing common paediatric presentations",
            EpaInForce = true
        };
    }

    private static ActivityActionDto SubmitAction() => new("submit", false)
    {
        HandOffFieldKey = "assessor_user_id",
        HandsToName = "Fatima Khumalo",
        TargetStateLabel = "Requested",
        ResultSentence = "Submitted. It is now Requested."
    };

    private static ActivityActionDto CancelAction() => new("cancel", false)
    {
        TargetStateLabel = "Cancelled",
        ResultSentence = "Cancelled.",
        TargetIsFinal = true
    };

    private static ActivityDetailDto Draft(string dataJson = StoredData)
        => Detail("draft", "Draft", new ActivityHolderDto(ActivityHolderKind.Author, Subject, "Sipho Ndlovu", true, Created),
            [CreateRow()], [SubmitAction(), CancelAction()],
            editable: ["epa_id", "assessor_user_id", "observed_on", "setting", "presenting_problem", "complexity"],
            dataJson: dataJson);

    /// <summary>The teaching log (T348): its author's move is Log, into a terminal state; nobody else acts on it.</summary>
    private const string TeachingLogSchema = """
        {
          "version": 1,
          "sections": [
            {
              "key": "session",
              "title": "Teaching session",
              "fields": [
                { "key": "topic", "type": "text", "label": "Topic", "required": true },
                { "key": "supervisor", "type": "user", "label": "Supervising consultant (optional)" }
              ]
            }
          ]
        }
        """;

    private const string TeachingLogWorkflow = """
        {
          "version": 1,
          "initial_state": "draft",
          "states": [
            { "key": "draft", "label": "Draft" },
            { "key": "logged", "label": "Logged", "terminal": true }
          ],
          "transitions": [
            { "key": "log", "from": "draft", "to": "logged", "actor": "subject|creator", "validation": "owned" }
          ]
        }
        """;

    private static ActivityDetailDto TeachingLogDraft()
    {
        var draft = Detail("draft", "Draft", new ActivityHolderDto(ActivityHolderKind.Author, Subject, "Sipho Ndlovu", true, Created),
            [CreateRow()],
            [new ActivityActionDto("log", false) { TargetStateLabel = "Logged", ResultSentence = "Logged.", TargetIsFinal = true, TargetIsTerminal = true }],
            editable: ["topic", "supervisor"],
            dataJson: "{}");
        return draft with
        {
            Activity = draft.Activity with
            {
                ActivityTypeKey = "kgk_teaching_log",
                ActivityTypeName = "KGK Teaching Session Log",
                SchemaJson = TeachingLogSchema,
                WorkflowJson = TeachingLogWorkflow,
                CreditRulesJson = """{ "counts_for": [] }""",
                EpaId = null
            },
            NomineeName = null,
            DisplayName = "KGK Teaching Session Log · 2026-09-09",
            EpaCode = null,
            EpaTitle = null,
            EpaInForce = null
        };
    }

    /// <summary>A draft whose encounter was <paramref name="daysAgo" /> days before today in South Africa.</summary>
    private static ActivityDetailDto DraftEncountered(int daysAgo)
        => Draft($$"""{"epa_id":"12","assessor_user_id":"assessor-1","observed_on":"{{FilingLateness.Today().AddDays(-daysAgo):yyyy-MM-dd}}"}""");

    private static ActivityDetailDto Returned()
        => Detail("draft", "Draft", new ActivityHolderDto(ActivityHolderKind.Author, Subject, "Sipho Ndlovu", true, Moved),
            [CreateRow(), SubmitRow(), Row(3, "requested", "draft", "return", "Requested", "Draft", "sup-1", "Sarah Botha", Moved, "Say more about the handover.")],
            [SubmitAction(), CancelAction()],
            editable: ["presenting_problem"],
            returned: new ActivityReturnDto("sup-1", "Sarah Botha", Moved, "Say more about the handover."));

    private static ActivityDetailDto Requested(
        ActivityHolderDto? holder = null, IReadOnlyList<ActivityActionDto>? actions = null, int? daysAfterEncounter = null)
        => Detail("requested", "Requested",
            holder ?? new ActivityHolderDto(ActivityHolderKind.Person, Assessor, "Fatima Khumalo", false, Submitted),
            [CreateRow(), SubmitRow(daysAfterEncounter)],
            actions ?? [CancelAction()]);

    /// <summary>
    /// The request to its assessor, the viewer (T350): theirs to complete or decline, the Entrustment and Feedback theirs
    /// to write. <paramref name="completeSentence" /> is the Complete move's result sentence.
    /// </summary>
    private static ActivityDetailDto ToRate(string completeSentence = "Completed.")
        => Detail("requested", "Requested",
            new ActivityHolderDto(ActivityHolderKind.Person, Assessor, "Fatima Khumalo", true, Submitted),
            [CreateRow(), SubmitRow()],
            [
                new ActivityActionDto("complete", false)
                {
                    TargetStateLabel = "Completed", ResultSentence = completeSentence, TargetIsFinal = true, AdmitsOtherThanAuthor = true
                },
                new ActivityActionDto("decline", true)
                {
                    TargetStateLabel = "Declined", ResultSentence = "Declined.", TargetIsFinal = true, AdmitsOtherThanAuthor = true
                }
            ],
            editable: ["overall_level", "strengths", "improvements", "plan"]);

    // What waits for the assessor after the move: this activity (7), which the read leaves out (ExceptActivityId), and the
    // others.
    private static WaitingForYouDto Waiting(params ActivitySummaryDto[] items)
        => new(items, items.Length, items.Count(item => item.IsOverdue), 7);

    private static ActivitySummaryDto Moved7() => ActivityRows.Waiting(7, subjectName: "Sipho Ndlovu");

    // Dr Patel's portfolio review, aged by Step 3.30: waiting 8 days since 2026-09-22 08:06 SAST.
    private static ActivitySummaryDto Review9()
        => ActivityRows.Waiting(
            9, typeName: "Portfolio and Logbook Review (Paediatrics)", subjectName: "Pieter du Plessis", state: "awaiting_review",
            stateLabel: "Awaiting review", waitedDays: 8, overdue: true, since: new DateTime(2026, 9, 22, 6, 6, 0, DateTimeKind.Utc),
            epaCode: "PAED-015", observedOn: new DateOnly(2026, 9, 29));

    private static ActivityDetailDto Declined()
        => Detail("declined", "Declined", new ActivityHolderDto(ActivityHolderKind.Closed, null, null, false, Moved),
            [CreateRow(), SubmitRow(), Row(3, "requested", "declined", "decline", "Requested", "Declined", Assessor, "Fatima Khumalo", Moved, "Not my patient.")],
            []);

    private static ActivityDetailDto Cancelled()
        => Detail("cancelled", "Cancelled", new ActivityHolderDto(ActivityHolderKind.Closed, null, null, false, Moved),
            [CreateRow(), SubmitRow(), Row(3, "requested", "cancelled", "cancel", "Requested", "Cancelled", Subject, "Sipho Ndlovu", Moved)],
            []);

    private static ActivityDetailDto Completed(int credited = 1)
        => Detail("completed", "Completed", new ActivityHolderDto(ActivityHolderKind.Done, null, null, false, Moved),
            [CreateRow(), SubmitRow(), Row(3, "requested", "completed", "complete", "Requested", "Completed", "assessor-2", "David Naidoo", Moved, credited: credited)],
            [],
            dataJson: """{"epa_id":"12","assessor_user_id":"assessor-2","observed_on":"2026-09-09","overall_level":"5"}""")
            with { NomineeName = "David Naidoo", EpaCode = "PAED-001" };

    /// <summary>A completion on an EPA paused since (D48): what it credited is <paramref name="credited" />.</summary>
    private static ActivityDetailDto CompletedOnPausedEpa(int credited) => Completed(credited) with { EpaInForce = false };

    /// <summary>
    /// The count PAED-001's completion made (T355, E5): "PAED-001: 1 of 3 this semester." in the current window, or
    /// "PAED-001, Semester 1, 2026: 3 of 3, met." in an older one.
    /// </summary>
    private static EpaCountLineDto Line(bool isCurrent, int count)
        => new(
            2, "PAED-001", QuotaPeriod.Semester,
            new QuotaWindowDto(
                isCurrent ? "Semester 2, 2026" : "Semester 1, 2026", "July to December",
                isCurrent ? new DateOnly(2026, 7, 1) : new DateOnly(2026, 1, 1),
                isCurrent ? new DateOnly(2026, 12, 31) : new DateOnly(2026, 6, 30),
                QuotaWindowStatus.Counting, count, 3,
                IsMet: count >= 3, Shortfall: Math.Max(0, 3 - count), PercentOfTarget: Math.Min(100, count * 100 / 3),
                MinimumLevelReachedCount: count, LastObservedOn: null, LastObservedOnDeclared: false,
                FirstCountedName: null, FirstCountedOn: null),
            IsCurrentWindow: isCurrent);

    private sealed class CapturingLogger<T> : ILogger<T>
    {
        public List<(LogLevel Level, Exception? Exception)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => Entries.Add((logLevel, exception));
    }

    /// <summary>
    /// The CPSA ladder: order 5 reads "4". And the nominee directory, as the server answers it: Fatima Khumalo is offered.
    /// Since D1 an editable form names its nominee from this list, as the picker does, so a stored nominee the directory no
    /// longer offers is not named (<see cref="Nominees" />, "(not on the current list)", C4).
    /// </summary>
    private sealed class RungStub : StubActivityReferenceDataService
    {
        public IReadOnlyList<ActivityCatalogueOption> Nominees { get; set; } =
            [new ActivityCatalogueOption(Assessor, "Fatima Khumalo (fatima@kgk)")];

        public override Task<IReadOnlyList<ActivityCatalogueOption>> GetNomineeOptionsAsync(
            NomineeOptionScope scope, CancellationToken cancellationToken = default)
            => Task.FromResult(Nominees);

        public override Task<IReadOnlyList<EntrustmentRung>> GetEntrustmentScaleRungsAsync(
            string? scaleKey, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<EntrustmentRung>>(
            [
                new EntrustmentRung(1, "1", null), new EntrustmentRung(2, "2", null), new EntrustmentRung(3, "3a", null),
                new EntrustmentRung(4, "3b", null), new EntrustmentRung(5, "4", "Rung 4"), new EntrustmentRung(6, "5", null)
            ]);
    }

    private sealed class PageSender : IScopedSender
    {
        private readonly ActivityDetailDto?[] _details;
        private int _loads;

        public PageSender(params ActivityDetailDto?[] details) => _details = details;

        public List<TransitionActivityCommand> Transitions { get; } = [];

        public List<SaveActivityDraftCommand> Saves { get; } = [];

        /// <summary>What <see cref="MoveActivityToCurrentVersionCommand" /> answers (T171).</summary>
        public MoveToCurrentVersionResult? VersionMoveResult { get; set; }

        public List<MoveActivityToCurrentVersionCommand> VersionMoves { get; } = [];

        public Exception? TransitionFailure { get; set; }

        public Exception? SaveFailure { get; set; }

        public Exception? LoadFailure { get; set; }

        /// <summary>What <see cref="ListWaitingForYouQuery" /> answers after a move (T350, the way on).</summary>
        public WaitingForYouDto? Waiting { get; set; }

        public Exception? WaitingFailure { get; set; }

        public int WaitingReads { get; private set; }

        public List<ListWaitingForYouQuery> WaitingQueries { get; } = [];

        /// <summary>What <see cref="GetActivityCountLineQuery" /> answers (T355, E5); null by default, as for no EPA.</summary>
        public EpaCountLineDto? CountLine { get; set; }

        public Exception? CountLineFailure { get; set; }

        public List<GetActivityCountLineQuery> CountLineReads { get; } = [];

        /// <summary>Held, the first load waits for it: the page is seen loading.</summary>
        public TaskCompletionSource? Gate { get; set; }

        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            if (request is GetActivityByIdQuery && Gate is { } gate)
            {
                await gate.Task;
            }

            return await SendNow(request);
        }

        private Task<TResponse> SendNow<TResponse>(IRequest<TResponse> request)
        {
            switch (request)
            {
                case GetActivityByIdQuery:
                    if (LoadFailure is not null)
                    {
                        throw LoadFailure;
                    }

                    var detail = _details[Math.Min(_loads, _details.Length - 1)];
                    _loads++;
                    return Task.FromResult((TResponse)(object)detail!);
                case TransitionActivityCommand transition:
                    Transitions.Add(transition);
                    if (TransitionFailure is not null)
                    {
                        throw TransitionFailure;
                    }

                    return Task.FromResult((TResponse)(object)_details[^1]!.Activity);
                case ListWaitingForYouQuery waitingQuery:
                    WaitingReads++;
                    WaitingQueries.Add(waitingQuery);
                    if (WaitingFailure is not null)
                    {
                        throw WaitingFailure;
                    }

                    // As WaitingForYou answers it (T351): less the activity left out, counted whole, cut to the Take.
                    var left = Waiting!.Items.Where(item => item.Id != waitingQuery.ExceptActivityId).ToList();
                    return Task.FromResult((TResponse)(object)new WaitingForYouDto(
                        waitingQuery.Take is int take ? left.Take(take).ToList() : left,
                        left.Count,
                        left.Count(item => item.IsOverdue),
                        Waiting.DueDays));
                case SaveActivityDraftCommand save:
                    Saves.Add(save);
                    if (SaveFailure is not null)
                    {
                        throw SaveFailure;
                    }

                    return Task.FromResult((TResponse)(object)_details[^1]!.Activity);
                case MoveActivityToCurrentVersionCommand versionMove:
                    VersionMoves.Add(versionMove);
                    return Task.FromResult((TResponse)(object)VersionMoveResult!);
                case GetActivityCountLineQuery countLine:
                    CountLineReads.Add(countLine);
                    if (CountLineFailure is not null)
                    {
                        throw CountLineFailure;
                    }

                    return Task.FromResult((TResponse)(object)CountLine!);
                default:
                    // The programme start the form's hint reads (T192): none.
                    return Task.FromResult(default(TResponse)!);
            }
        }

        public Task Send(IRequest request, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
