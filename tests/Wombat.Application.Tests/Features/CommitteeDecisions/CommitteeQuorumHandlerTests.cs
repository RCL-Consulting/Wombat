using Microsoft.Extensions.Logging.Abstractions;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Application.Features.EntrustmentDecisions;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Curricula;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Features.CommitteeDecisions;

/// <summary>
/// A committee decision is taken by a quorum: a panel holds the chair and at least one other, each of whom may sit on it;
/// the chair records who was present; the STARs staged at the review are fixed with the decision; only the panel's chair
/// ratifies a decision whose attendance holds the chair and one other; and an appeal that remits the decision records
/// its own quorum. (T165, D46)
/// </summary>
/// <remarks>
/// Every refusal below is followed by the save the audit pipeline makes from its catch and a cleared change tracker, and
/// the store is read back through a second context: a check that ran after a mutation would have the refusal commit it.
/// </remarks>
public sealed class CommitteeQuorumHandlerTests
{
    private const int InstitutionId = 1;
    private const int OtherInstitutionId = 2;
    private const int PanelId = 20;
    private const int ReviewId = 30;
    private const int EpaId = 7;
    private const int SecondEpaId = 8;
    private const int LevelId = 3;
    private const int EvidenceOnEpa = 40;
    private const int EvidenceOnSecondEpa = 41;
    private const string Trainee = "trainee-1";

    /// <summary>A committee member at the panel's institution who also holds Trainee: the trainees' representative (T237).</summary>
    private const string TraineeRepresentative = "trainee-rep-1";

    private readonly string _databaseName = Guid.NewGuid().ToString();

    /// <summary>
    /// The user store: the panel's three members, each an active committee member at the panel's institution, and the
    /// people who are not what a seat needs: deactivated, without the CommitteeMember role, at another institution, or
    /// holding Trainee beside CommitteeMember (T237). An erased member's pseudonym and a forged id are in the store as
    /// nobody. The directory's role listing answers as the real one does, each record carrying only the role it was
    /// listed by, so the trainee representative's committee-member record never says they hold Trainee.
    /// </summary>
    private readonly FakeUserDirectory _directory =
        FakeUserDirectory.CommitteeMembersAt(InstitutionId, "chair-1", "member-1", "external-1")
            .With(new UserIdentityDetails(
                "deactivated-1", "gone@test", "Gone", "Away", InstitutionId, [], [], [WombatRoles.CommitteeMember],
                IsLockedOut: true, IsDeactivated: true))
            .With(new UserIdentityDetails(
                "assessor-1", "assessor@test", "Only", "Assessor", InstitutionId, [], [], [WombatRoles.Assessor]))
            .With(new UserIdentityDetails(
                "elsewhere-1", "moved@test", "Moved", "Elsewhere", OtherInstitutionId, [], [], [WombatRoles.CommitteeMember]))
            .With(new UserIdentityDetails(
                TraineeRepresentative, "rep@test", "Demo", "Trainee", InstitutionId, [], [],
                [WombatRoles.CommitteeMember, WombatRoles.Trainee]));

    // ─── Panel composition ───────────────────────────────────────────────────

    public static TheoryData<string, DecisionPanelMemberInput[], string> PanelsThatCannotDecide => new()
    {
        { "one member", [Input("chair-1", DecisionPanelMemberRole.Chair)], DecisionPanelComposition.TooFewMembers },
        {
            "the chair twice",
            [Input("chair-1", DecisionPanelMemberRole.Chair), Input("chair-1", DecisionPanelMemberRole.Member)],
            DecisionPanelComposition.MemberListedTwice
        },
        {
            "one person, padded",
            [Input("chair-1", DecisionPanelMemberRole.Chair), Input(" chair-1 ", DecisionPanelMemberRole.Member)],
            DecisionPanelComposition.MemberListedTwice
        },
        {
            "no chair",
            [Input("member-1", DecisionPanelMemberRole.Member), Input("member-2", DecisionPanelMemberRole.External)],
            DecisionPanelComposition.ExactlyOneChair
        },
        {
            "two chairs",
            [Input("chair-1", DecisionPanelMemberRole.Chair), Input("chair-2", DecisionPanelMemberRole.Chair)],
            DecisionPanelComposition.ExactlyOneChair
        },
        {
            "a blank member",
            [Input("chair-1", DecisionPanelMemberRole.Chair), Input(" ", DecisionPanelMemberRole.Member)],
            "Every panel member must be named."
        },
        { "nobody", [], "'Members' must not be empty." }
    };

    [Theory]
    [MemberData(nameof(PanelsThatCannotDecide))]
    public void CreatingAPanel_ThatCannotDecideAsACommittee_IsRefused(string because, DecisionPanelMemberInput[] members, string message)
    {
        var result = new CreateDecisionPanelCommandValidator().Validate(new CreateDecisionPanelCommand(
            "Paediatrics CCC", DecisionPanelScope.Institution, InstitutionId, null, members, TestPrincipals.Administrator()));

        result.IsValid.Should().BeFalse(because);
        result.Errors.Select(error => error.ErrorMessage).Should().ContainSingle().Which.Should().Be(message, because);
    }

    [Theory]
    [MemberData(nameof(PanelsThatCannotDecide))]
    public void UpdatingAPanel_ToOneThatCannotDecideAsACommittee_IsRefused(string because, DecisionPanelMemberInput[] members, string message)
    {
        var result = new UpdateDecisionPanelCommandValidator().Validate(
            new UpdateDecisionPanelCommand(PanelId, members, TestPrincipals.Administrator()));

        result.IsValid.Should().BeFalse(because);
        result.Errors.Select(error => error.ErrorMessage).Should().ContainSingle().Which.Should().Be(message, because);
    }

    [Fact]
    public void APanel_OfTheChairAndOneOther_IsAccepted_OnCreateAndOnUpdate()
    {
        DecisionPanelMemberInput[] members =
            [Input("chair-1", DecisionPanelMemberRole.Chair), Input("external-1", DecisionPanelMemberRole.External)];

        new CreateDecisionPanelCommandValidator().Validate(new CreateDecisionPanelCommand(
                "Paediatrics CCC", DecisionPanelScope.Institution, InstitutionId, null, members, TestPrincipals.Administrator()))
            .IsValid.Should().BeTrue();
        new UpdateDecisionPanelCommandValidator().Validate(
                new UpdateDecisionPanelCommand(PanelId, members, TestPrincipals.Administrator()))
            .IsValid.Should().BeTrue();
    }

    // ─── Who may sit on a panel ──────────────────────────────────────────────

    /// <summary>
    /// Each is someone the panel form's picker never listed, and whom a forged request could name before T165: the
    /// quorum would have counted them.
    /// </summary>
    public static TheoryData<string, string> PeopleWhoMayNotSit => new()
    {
        { "a forged id", "nobody-at-all" },
        { "a deactivated committee member", "deactivated-1" },
        { "someone who holds no CommitteeMember role", "assessor-1" },
        { "a committee member at another institution", "elsewhere-1" },
        { "a committee member who holds Trainee", TraineeRepresentative }
    };

    [Theory]
    [MemberData(nameof(PeopleWhoMayNotSit))]
    public async Task CreatingAPanel_NamingSomeoneWhoMayNotSit_IsRefused_AndNothingIsWritten(string because, string userId)
    {
        await using var db = await SeededDbAsync();
        var panels = await db.DecisionPanels.CountAsync();

        var act = () => new CreateDecisionPanelCommandHandler(db, Directory()).Handle(
            new CreateDecisionPanelCommand(
                "Second CCC", DecisionPanelScope.Institution, InstitutionId, null,
                [Input("chair-1", DecisionPanelMemberRole.Chair), Input(userId, DecisionPanelMemberRole.Member)],
                TestPrincipals.Administrator()),
            CancellationToken.None);

        (await act.Should().ThrowAsync<InvalidOperationException>(because)).Which.Message.Should().Be(PanelSeat.NotEligible);
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        await using var read = CreateDb();
        (await read.DecisionPanels.CountAsync()).Should().Be(panels, because);
    }

    [Theory]
    [MemberData(nameof(PeopleWhoMayNotSit))]
    public async Task UpdatingAPanel_ToSeatSomeoneWhoMayNotSit_IsRefused_AndTheMembersAreUnchanged(string because, string userId)
    {
        await using var db = await SeededDbAsync();
        var before = await PanelMembersAsync();

        var act = () => new UpdateDecisionPanelCommandHandler(db, Directory()).Handle(
            new UpdateDecisionPanelCommand(
                PanelId,
                [Input("chair-1", DecisionPanelMemberRole.Chair), Input(userId, DecisionPanelMemberRole.External)],
                TestPrincipals.Administrator()),
            CancellationToken.None);

        (await act.Should().ThrowAsync<InvalidOperationException>(because)).Which.Message.Should().Be(PanelSeat.NotEligible);
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await PanelMembersAsync()).Should().Equal(before, because);
    }

    [Fact]
    public async Task UpdatingAPanel_WithEveryoneWhoMaySit_Succeeds()
    {
        // The control for the refusals above.
        await using var db = await SeededDbAsync();

        await new UpdateDecisionPanelCommandHandler(db, Directory()).Handle(
            new UpdateDecisionPanelCommand(
                PanelId,
                [Input("member-1", DecisionPanelMemberRole.Chair), Input("chair-1", DecisionPanelMemberRole.Member)],
                TestPrincipals.Administrator()),
            CancellationToken.None);

        (await PanelMembersAsync()).Should().Equal("chair-1:Member", "member-1:Chair");
    }

    [Fact]
    public async Task ThePanelPicker_ListsOnlyWhoMaySit_AtThePanelsInstitution()
    {
        var picker = new ListPanelMemberCandidatesQueryHandler(Directory());

        var forAdministrator = await picker.Handle(
            new ListPanelMemberCandidatesQuery(TestPrincipals.Administrator(), InstitutionId), CancellationToken.None);
        var forAdministratorBeforeChoosing = await picker.Handle(
            new ListPanelMemberCandidatesQuery(TestPrincipals.Administrator()), CancellationToken.None);
        var forInstitutionalAdmin = await picker.Handle(
            // Their own institution, whatever is asked: they manage panels nowhere else.
            new ListPanelMemberCandidatesQuery(TestPrincipals.InstitutionalAdmin(InstitutionId), OtherInstitutionId),
            CancellationToken.None);

        forAdministrator.Select(candidate => candidate.UserId).Should().BeEquivalentTo("chair-1", "member-1", "external-1");
        forAdministratorBeforeChoosing.Should().BeEmpty("an Administrator belongs to no institution until they name the panel's");
        forInstitutionalAdmin.Select(candidate => candidate.UserId).Should().BeEquivalentTo("chair-1", "member-1", "external-1");
    }

    // ─── No one who holds Trainee sits, in any seat (T237) ────────────────────

    /// <summary>
    /// Each seat with the trainee representative in it, and the rest of a panel that would otherwise be accepted. Since
    /// T194 someone who holds Trainee acts from no seat (<c>CommitteeDecisionAuthorization.HoldsSeat</c>), so a panel
    /// that seated one as its Chair had no working chair, and one seated anywhere could be counted towards a quorum.
    /// </summary>
    public static TheoryData<DecisionPanelMemberRole, DecisionPanelMemberInput[]> PanelsSeatingATrainee => new()
    {
        {
            DecisionPanelMemberRole.Chair,
            [Input(TraineeRepresentative, DecisionPanelMemberRole.Chair), Input("member-1", DecisionPanelMemberRole.Member)]
        },
        {
            DecisionPanelMemberRole.Member,
            [Input("chair-1", DecisionPanelMemberRole.Chair), Input(TraineeRepresentative, DecisionPanelMemberRole.Member)]
        },
        {
            DecisionPanelMemberRole.External,
            [
                Input("chair-1", DecisionPanelMemberRole.Chair), Input("member-1", DecisionPanelMemberRole.Member),
                Input(TraineeRepresentative, DecisionPanelMemberRole.External)
            ]
        }
    };

    [Theory]
    [MemberData(nameof(PanelsSeatingATrainee))]
    public async Task CreatingAPanel_SeatingSomeoneWhoHoldsTrainee_InAnySeat_IsRefused_AndNothingIsWritten(
        DecisionPanelMemberRole seat, DecisionPanelMemberInput[] members)
    {
        // Straight to the handler, as a crafted request would come: the form never offers them.
        await using var db = await SeededDbAsync();
        var panels = await db.DecisionPanels.CountAsync();
        var seats = await db.Set<DecisionPanelMember>().CountAsync();

        var act = () => new CreateDecisionPanelCommandHandler(db, Directory()).Handle(
            new CreateDecisionPanelCommand(
                "Second CCC", DecisionPanelScope.Institution, InstitutionId, null, members, TestPrincipals.Administrator()),
            CancellationToken.None);

        (await act.Should().ThrowAsync<InvalidOperationException>(seat.ToString())).Which.Message.Should().Be(PanelSeat.NotEligible);
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        await using var read = CreateDb();
        (await read.DecisionPanels.CountAsync()).Should().Be(panels, seat.ToString());
        (await read.Set<DecisionPanelMember>().CountAsync()).Should().Be(seats, seat.ToString());
    }

    [Theory]
    [MemberData(nameof(PanelsSeatingATrainee))]
    public async Task UpdatingAPanel_ToSeatSomeoneWhoHoldsTrainee_InAnySeat_IsRefused_AndTheMembersAreUnchanged(
        DecisionPanelMemberRole seat, DecisionPanelMemberInput[] members)
    {
        await using var db = await SeededDbAsync();
        var before = await PanelMembersAsync();

        var act = () => new UpdateDecisionPanelCommandHandler(db, Directory()).Handle(
            new UpdateDecisionPanelCommand(PanelId, members, TestPrincipals.Administrator()),
            CancellationToken.None);

        (await act.Should().ThrowAsync<InvalidOperationException>(seat.ToString())).Which.Message.Should().Be(PanelSeat.NotEligible);
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await PanelMembersAsync()).Should().Equal(before, seat.ToString());
    }

    [Fact]
    public async Task UpdatingAPanel_ThatKeepsAMemberGivenTraineeSinceJoining_IsRefused_AndDroppingThemIsAccepted()
    {
        // Seated before they held Trainee: the panel's next save takes them off, as the form does, and a save that keeps
        // them is refused like any other (T165's rule: the panel as saved holds only people who may sit on it now).
        await using var db = await SeededDbAsync(extraMember: TraineeRepresentative, extraRole: DecisionPanelMemberRole.External);
        var before = await PanelMembersAsync();

        var keep = () => new UpdateDecisionPanelCommandHandler(db, Directory()).Handle(
            new UpdateDecisionPanelCommand(
                PanelId,
                [
                    Input("chair-1", DecisionPanelMemberRole.Chair), Input("member-1", DecisionPanelMemberRole.Member),
                    Input("external-1", DecisionPanelMemberRole.External),
                    Input(TraineeRepresentative, DecisionPanelMemberRole.External)
                ],
                TestPrincipals.Administrator()),
            CancellationToken.None);

        (await keep.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Be(PanelSeat.NotEligible);
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await PanelMembersAsync()).Should().Equal(before);

        await new UpdateDecisionPanelCommandHandler(db, Directory()).Handle(
            new UpdateDecisionPanelCommand(
                PanelId,
                [
                    Input("chair-1", DecisionPanelMemberRole.Chair), Input("member-1", DecisionPanelMemberRole.Member),
                    Input("external-1", DecisionPanelMemberRole.External)
                ],
                TestPrincipals.Administrator()),
            CancellationToken.None);

        (await PanelMembersAsync()).Should().Equal("chair-1:Chair", "external-1:External", "member-1:Member");
    }

    [Fact]
    public async Task ThePanelPicker_OffersNoOneWhoHoldsTrainee_ForAnySeat()
    {
        // The form's Chair, Members and External members selects all list these candidates: one picker, one rule, the
        // rule the save enforces.
        var picker = new ListPanelMemberCandidatesQueryHandler(Directory());

        var forAdministrator = await picker.Handle(
            new ListPanelMemberCandidatesQuery(TestPrincipals.Administrator(), InstitutionId), CancellationToken.None);
        var forInstitutionalAdmin = await picker.Handle(
            new ListPanelMemberCandidatesQuery(TestPrincipals.InstitutionalAdmin(InstitutionId)), CancellationToken.None);

        forAdministrator.Select(candidate => candidate.UserId).Should().NotContain(TraineeRepresentative)
            .And.BeEquivalentTo("chair-1", "member-1", "external-1");
        forInstitutionalAdmin.Select(candidate => candidate.UserId).Should().NotContain(TraineeRepresentative);
    }

    [Fact]
    public async Task TheReview_DoesNotOfferAsPresent_AMemberWhoHoldsTrainee()
    {
        await using var db = await SeededDbAsync(extraMember: TraineeRepresentative);

        var review = await new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, Chair()), CancellationToken.None);

        review.PanelMembers.Single(person => person.UserId == TraineeRepresentative).MaySit.Should().BeFalse();
        review.PanelMembers.Where(person => person.MaySit).Select(person => person.UserId)
            .Should().BeEquivalentTo("chair-1", "member-1", "external-1");
    }

    [Fact]
    public async Task APanelChairedBySomeoneWhoHoldsTrainee_SaysItsChairCannotBeRecordedAsPresent()
    {
        // A chair given Trainee after being seated: the chair's actions refuse them (T194), so the page says the panel
        // cannot decide until another chair is named, rather than offer a Record that refuses.
        await using var db = await SeededDbAsync();
        var panel = await db.DecisionPanels.Include(entity => entity.Members).SingleAsync(entity => entity.Id == PanelId);
        panel.Members.Single(member => member.Role == DecisionPanelMemberRole.Chair).UserId = TraineeRepresentative;
        await SaveAndClearAsAuditPipelineWouldAsync(db);

        var review = await new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, TestPrincipals.InRole(WombatRoles.CommitteeMember, "member-1", InstitutionId)),
            CancellationToken.None);

        review.PanelShortfall.Should().StartWith("The panel's chair cannot be recorded as present");
    }

    /// <summary>The readers of a review under appeal who are not offered the resolve form, and so read the note.</summary>
    public static TheoryData<string> WhoReadsTheAppealBodyNote => new() { "member", "trainee" };

    [Theory]
    [MemberData(nameof(WhoReadsTheAppealBodyNote))]
    public async Task UnderAppeal_TheAppealBody_IsTheChairAndTheExternalsWhoCanAct_NeverOneWhoHoldsTrainee(string who)
    {
        // The committee chain's browser check (T237's note): an external member who holds Trainee was named in the
        // appeal-body note, to the trainee on their own appeal too, though since T194 they cannot resolve it.
        await using var db = await AppealedDbAsync(extraMember: TraineeRepresentative, extraRole: DecisionPanelMemberRole.External);
        var reader = who == "trainee"
            ? TestPrincipals.Trainee(Trainee, InstitutionId)
            : TestPrincipals.InRole(WombatRoles.CommitteeMember, "member-1", InstitutionId);

        var review = await new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, reader), CancellationToken.None);

        review.State.Should().Be(CommitteeReviewState.UnderAppeal);
        review.AppealBody.Select(person => $"{person.UserId}:{person.Role}")
            .Should().Equal(["chair-1:Chair", "external-1:External"], who);
        review.PanelMembers.Should().Contain(person => person.UserId == TraineeRepresentative, "they still hold the seat");
    }

    [Fact]
    public async Task BeforeAnAppeal_NoAppealBodyIsNamed()
    {
        await using var db = await RatifiedDbAsync();

        var review = await new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, Chair()), CancellationToken.None);

        review.AppealBody.Should().BeEmpty();
    }

    /// <summary>
    /// Appeal-body seats whose holder may not sit at the review now, with the claims they would act with: the seat is
    /// theirs and their claims still say CommitteeMember, as a circuit that signed in before the change would, and only the
    /// user store says they cannot sit. (The T237 review: the note named people by the store's rule while the resolve
    /// handler let them act on the seat alone, so a de-roled chair could dismiss an appeal the note said no one could.)
    /// </summary>
    public static TheoryData<string, string, int> AppealSeatsWhoseHolderCannotSitNow => new()
    {
        { "a chair who is no longer a committee member", "assessor-1", InstitutionId },
        { "an external member who moved to another institution", "elsewhere-1", OtherInstitutionId },
        { "a deactivated external member", "deactivated-1", InstitutionId }
    };

    [Theory]
    [MemberData(nameof(AppealSeatsWhoseHolderCannotSitNow))]
    public async Task UnderAppeal_ASeatOnTheAppealBodyWhoseHolderCannotSitNow_IsNotOfferedTheResolveForm_AndResolvingIsRefused(
        string who, string userId, int claimedInstitutionId)
    {
        var asChair = userId == "assessor-1";
        await using var db = await AppealedDbAsync(
            extraMember: asChair ? null : userId,
            extraRole: DecisionPanelMemberRole.External);
        if (asChair)
        {
            var panel = await db.DecisionPanels.Include(entity => entity.Members).SingleAsync(entity => entity.Id == PanelId);
            panel.Members.Single(member => member.Role == DecisionPanelMemberRole.Chair).UserId = userId;
            await SaveAndClearAsAuditPipelineWouldAsync(db);
        }

        // Since T279 the seat admits its holder to the review only while they may sit at it: one who may not, and holds no
        // other role that reads it, reads nothing, and is told nothing about the id, not even that they hold a seat.
        var caller = TestPrincipals.InRole(WombatRoles.CommitteeMember, userId, claimedInstitutionId);
        var read = () => new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, caller), CancellationToken.None);

        (await read.Should().ThrowAsync<UnauthorizedAccessException>(who))
            .Which.Message.Should().Be("The committee review could not be found among the reviews you can view.");
        await AssertResolvingIsRefusedAsync(db, caller, who, expectedRefusal: NotAmongTheAppealsYouResolve);

        // The same seat's holder who reads the review as a coordinator of the panel's institution, as they signed in
        // before the change: the page offers no resolve form and names who can act, and resolving gives the seat's own
        // refusal, which tells them nothing the page does not.
        var coordinator = TestPrincipals.InRoles([WombatRoles.CommitteeMember, WombatRoles.Coordinator], userId, InstitutionId);
        var review = await new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, coordinator), CancellationToken.None);

        review.CallerResolvesAppeals.Should().BeFalse(who);
        review.AppealBody.Select(person => person.UserId).Should().NotContain(userId, who)
            .And.Contain("external-1", $"{who}: the note names who can act");

        await AssertResolvingIsRefusedAsync(db, coordinator, who);
    }

    [Fact]
    public async Task UnderAppeal_TheTraineeUnderReview_SeatedOnTheAppealBodyAfterLosingTrainee_CannotResolveTheirOwnAppeal()
    {
        // Seated as an external member once they no longer held Trainee, which the panel's save allows, since it knows no
        // review: the seat check reads only claims, which no longer say Trainee, so until the T237 review they could uphold
        // their own appeal. The store now holds them as an active committee member at the panel's institution, so only the
        // "never the trainee under review" arm of the rule stands in the way.
        await using var db = await AppealedDbAsync(extraMember: Trainee, extraRole: DecisionPanelMemberRole.External);
        // Since T279 the seat admits its holder to the review only while they may sit at it, and the trainee under review
        // never does: through the seat they read their own review no more than they resolve its appeal.
        var directory = FakeUserDirectory.CommitteeMembersAt(InstitutionId, "chair-1", "member-1", "external-1", Trainee);
        var caller = TestPrincipals.InRole(WombatRoles.CommitteeMember, Trainee, InstitutionId);

        var read = () => new GetCommitteeReviewByIdQueryHandler(db, directory).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, caller), CancellationToken.None);

        (await read.Should().ThrowAsync<UnauthorizedAccessException>())
            .Which.Message.Should().Be("The committee review could not be found among the reviews you can view.");
        await AssertResolvingIsRefusedAsync(
            db, caller, "the trainee under review", directory, expectedRefusal: NotAmongTheAppealsYouResolve);

        // Reading it as a coordinator of the panel's institution, the page names the appeal body without them, and the
        // resolve handler gives the seat's own refusal.
        var coordinator = TestPrincipals.InRoles([WombatRoles.CommitteeMember, WombatRoles.Coordinator], Trainee, InstitutionId);
        var review = await new GetCommitteeReviewByIdQueryHandler(db, directory).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, coordinator), CancellationToken.None);

        review.CallerResolvesAppeals.Should().BeFalse();
        review.AppealBody.Select(person => $"{person.UserId}:{person.Role}").Should().Equal("chair-1:Chair", "external-1:External");

        await AssertResolvingIsRefusedAsync(db, coordinator, "the trainee under review", directory);
    }

    /// <summary>The one refusal of a review id whose appeals the caller does not resolve (T194 item 1).</summary>
    private const string NotAmongTheAppealsYouResolve =
        "The committee review could not be found among the reviews whose appeals you resolve.";

    /// <summary>
    /// Dismissing and remitting (with the chair present) are each refused with the seat's refusal, or with
    /// <paramref name="expectedRefusal" /> where one is given, and after the save the audit pipeline makes from its catch
    /// the store is as it was: the appeal open, the review under appeal.
    /// </summary>
    private async Task AssertResolvingIsRefusedAsync(
        ApplicationDbContext db,
        ClaimsPrincipal caller,
        string who,
        IUserAdministrationService? directory = null,
        string expectedRefusal = PanelSeat.MayNotResolveFromSeat)
    {
        var before = await SnapshotAsync();
        var userId = caller.FindFirst(ClaimTypes.NameIdentifier)!.Value;

        foreach (var outcome in new[] { CommitteeAppealOutcome.Dismissed, CommitteeAppealOutcome.Remitted })
        {
            db.ChangeTracker.Clear();
            var resolve = () => new ResolveAppealCommandHandler(db, directory ?? Directory(), TestNotices.None(directory ?? Directory())).Handle(
                new ResolveAppealCommand(
                    ReviewId,
                    outcome,
                    outcome == CommitteeAppealOutcome.Remitted ? CommitteeDecisionCategory.SatisfactoryProgress : null,
                    outcome == CommitteeAppealOutcome.Remitted ? "Conditions lifted on appeal." : null,
                    null,
                    outcome == CommitteeAppealOutcome.Remitted ? ["chair-1", userId] : null,
                    caller),
                CancellationToken.None);

            (await resolve.Should().ThrowAsync<UnauthorizedAccessException>($"{who}: {outcome}"))
                .Which.Message.Should().Be(expectedRefusal, $"{who}: {outcome}");
            await SaveAndClearAsAuditPipelineWouldAsync(db);
            (await SnapshotAsync()).Should().BeEquivalentTo(before, $"{who}: {outcome}");
        }

        before.Review.Should().StartWith(nameof(CommitteeReviewState.UnderAppeal));
        before.Appeals.Should().ContainSingle().Which.Should().EndWith("::", "the appeal is still open");
    }

    // ─── Recording the decision, and who was present ─────────────────────────

    [Fact]
    public async Task TheChair_RecordsTheDecision_AndWhoWasPresent()
    {
        await using var db = await SeededDbAsync();

        var decided = await RecordAsync(db, Chair(), "chair-1", "external-1");

        decided.State.Should().Be(CommitteeReviewState.Decided);
        decided.Decisions.Should().ContainSingle().Which.Attendees.Select(person => $"{person.UserId}:{person.Role}")
            .Should().Equal("chair-1:Chair", "external-1:External");
        decided.QuorumShortfall.Should().BeNull();

        await using var read = CreateDb();
        var decisionId = await read.Set<CommitteeDecision>().Where(decision => decision.ReviewId == ReviewId).Select(decision => decision.Id).SingleAsync();
        (await read.Set<CommitteeDecisionAttendee>().CountAsync(attendee => attendee.DecisionId == decisionId)).Should().Be(2);
    }

    public static TheoryData<string, string[], string> AttendanceTheRecordRefuses => new()
    {
        { "the chair alone", ["chair-1"], CommitteeReview.QuorumRule },
        { "nobody", [], CommitteeReview.QuorumRule },
        { "someone not on the panel", ["chair-1", "stranger"], "Only members of this review's panel can be recorded as present." },
        { "without the chair", ["member-1", "external-1"], "The chair recording the decision must be recorded as present, as the chair." },
        { "a member twice", ["chair-1", "member-1", "member-1"], "A panel member is recorded as present more than once." }
    };

    [Theory]
    [MemberData(nameof(AttendanceTheRecordRefuses))]
    public async Task RecordingADecision_WithoutAQuorumOfThePanelPresent_IsRefused_AndNothingIsWritten(
        string because, string[] present, string message)
    {
        // Straight to the handler, past the validator, as a caller that skipped the page would come.
        await using var db = await SeededDbAsync();
        var before = await SnapshotAsync();

        var act = () => RecordAsync(db, Chair(), present);

        (await act.Should().ThrowAsync<InvalidOperationException>(because)).Which.Message.Should().Be(message);
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await SnapshotAsync()).Should().BeEquivalentTo(before, because);
    }

    /// <summary>
    /// A panel member who may no longer sit, or the trainee under review, counted as the chair's second. Each is on the
    /// panel, so only the seat rule, read from the user store, can refuse them. (T165)
    /// </summary>
    public static TheoryData<string, string> PanelMembersWhoMayNotBePresent => new()
    {
        { "deactivated since joining", "deactivated-1" },
        { "no longer a committee member", "assessor-1" },
        { "moved to another institution", "elsewhere-1" },
        { "erased: the id is a pseudonym", "erased-7f3a" },
        { "given the Trainee role since joining", TraineeRepresentative },
        { "the trainee under review", Trainee }
    };

    [Theory]
    [MemberData(nameof(PanelMembersWhoMayNotBePresent))]
    public async Task RecordingADecision_CountingSomeoneWhoMayNotSit_IsRefused_AndNothingIsWritten(string because, string userId)
    {
        await using var db = await SeededDbAsync(extraMember: userId);
        var before = await SnapshotAsync();

        var act = () => RecordAsync(db, Chair(), "chair-1", userId);

        (await act.Should().ThrowAsync<InvalidOperationException>(because)).Which.Message.Should().Be(
            userId == Trainee ? PanelSeat.TraineeUnderReview : PanelSeat.NotEligibleToBePresent, because);
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await SnapshotAsync()).Should().BeEquivalentTo(before, because);
    }

    public static TheoryData<string[]> AttendanceThatCannotBeAQuorum => new()
    {
        Array.Empty<string>(),
        new[] { "chair-1" },
        new[] { "chair-1", "chair-1" },
        new[] { "chair-1", " " }
    };

    [Theory]
    [MemberData(nameof(AttendanceThatCannotBeAQuorum))]
    public void TheRecordCommandValidator_RefusesAnAttendanceThatCannotBeAQuorum(string[] present)
    {
        var result = new RecordCommitteeDecisionCommandValidator().Validate(
            new RecordCommitteeDecisionCommand(ReviewId, CommitteeDecisionCategory.SatisfactoryProgress, "On track.", null, null, present, Chair()));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void TheRecordCommandValidator_AcceptsTheChairAndOneOther()
        => new RecordCommitteeDecisionCommandValidator().Validate(
                new RecordCommitteeDecisionCommand(
                    ReviewId, CommitteeDecisionCategory.SatisfactoryProgress, "On track.", null, null, ["chair-1", "member-1"], Chair()))
            .IsValid.Should().BeTrue();

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void TheRecordCommandValidator_RefusesNoRationale_InTheReviewPagesOwnWords(string rationale)
    {
        // T361, review R4: a direct Record with no rationale reads as the page's refusal does.
        var result = new RecordCommitteeDecisionCommandValidator().Validate(
            new RecordCommitteeDecisionCommand(
                ReviewId, CommitteeDecisionCategory.SatisfactoryProgress, rationale, null, null, ["chair-1", "member-1"], Chair()));

        result.Errors.Should().ContainSingle().Which.ErrorMessage.Should().Be("Give the committee's rationale.");
    }

    // ─── The STARs staged with the decision ──────────────────────────────────

    [Fact]
    public async Task OnceTheDecisionIsRecorded_NoStarCanBeStaged_AndNothingIsWritten()
    {
        await using var db = await SeededDbAsync();
        await StageThroughTheHandlerAsync(db, EpaId);
        await RecordAsync(db, Chair(), "chair-1", "member-1");
        db.ChangeTracker.Clear();
        var before = await SnapshotAsync();

        var act = () => StageThroughTheHandlerAsync(db, SecondEpaId);

        (await act.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Be(StagedStars.FixedWhenDecided);
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await SnapshotAsync()).Should().BeEquivalentTo(before);
    }

    [Fact]
    public async Task OnceTheDecisionIsRecorded_AStagedStarCannotBeChanged_AndNothingIsWritten()
    {
        await using var db = await SeededDbAsync();
        var staged = await StageThroughTheHandlerAsync(db, EpaId);
        await RecordAsync(db, Chair(), "chair-1", "member-1");
        db.ChangeTracker.Clear();
        var before = await SnapshotAsync();

        // The update path: the same handler, naming the staged decision, with a new rationale and date.
        var act = () => StageThroughTheHandlerAsync(db, EpaId, pendingId: staged.Id, rationale: "Raised after the sitting.");

        (await act.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Be(StagedStars.FixedWhenDecided);
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await SnapshotAsync()).Should().BeEquivalentTo(before);
        await using var read = CreateDb();
        (await read.Set<PendingEntrustmentDecision>().SingleAsync()).Rationale.Should().Be("Ready for indirect supervision.");
    }

    [Fact]
    public async Task OnceTheDecisionIsRecorded_AStagedStarThatStillFits_CannotBeRemoved_AndNothingIsWritten()
    {
        await using var db = await SeededDbAsync();
        var staged = await StageThroughTheHandlerAsync(db, EpaId);
        await RecordAsync(db, Chair(), "chair-1", "member-1");
        db.ChangeTracker.Clear();
        var before = await SnapshotAsync();

        var act = () => RemoveAsync(db, staged.Id);

        (await act.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Be(StagedStars.FixedWhenDecided);
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await SnapshotAsync()).Should().BeEquivalentTo(before);
    }

    [Fact]
    public async Task OnceTheDecisionIsRecorded_AStagedStarThatNoLongerFits_CanStillBeRemoved_SoTheReviewCanBeRatified()
    {
        // T167's recovery: a STAR that no longer fits the trainee's curriculum can never be issued, and while it is staged
        // the review cannot be ratified at all. Removing it is the only change a decided review still admits.
        await using var db = await SeededDbAsync();
        var stale = await StageThroughTheHandlerAsync(db, SecondEpaId);
        var fitting = await StageThroughTheHandlerAsync(db, EpaId);
        await RecordAsync(db, Chair(), "chair-1", "member-1");
        (await db.Epas.SingleAsync(epa => epa.Id == SecondEpaId)).Deactivate(DateTime.MinValue);
        await SaveAndClearAsAuditPipelineWouldAsync(db);

        var listed = await new ListPendingEntrustmentDecisionsForReviewQueryHandler(db, FakeUserDirectory.PanelMembersOf(db)).Handle(
            new ListPendingEntrustmentDecisionsForReviewQuery(ReviewId, Chair()), CancellationToken.None);
        listed.Single(pending => pending.Id == stale.Id).NoLongerFits.Should().Contain("PAED-008");
        listed.Single(pending => pending.Id == fitting.Id).NoLongerFits.Should().BeNull();

        await RemoveAsync(db, stale.Id);
        await RatifyAsync(db, Chair());

        await using var read = CreateDb();
        (await read.Set<EntrustmentDecision>().Select(decision => decision.EpaId).ToListAsync()).Should().Equal(EpaId);
    }

    [Fact]
    public async Task Ratifying_IssuesExactlyTheStarsStagedWhenTheDecisionWasRecorded()
    {
        await using var db = await SeededDbAsync();
        await StageThroughTheHandlerAsync(db, EpaId);
        await RecordAsync(db, Chair(), "chair-1", "member-1");

        // After the sitting: an attempt to add a second STAR, refused.
        await ((Func<Task>)(() => StageThroughTheHandlerAsync(db, SecondEpaId))).Should().ThrowAsync<InvalidOperationException>();
        await SaveAndClearAsAuditPipelineWouldAsync(db);

        await RatifyAsync(db, Chair());

        await using var read = CreateDb();
        (await read.Set<EntrustmentDecision>().Select(decision => decision.EpaId).ToListAsync()).Should().Equal(EpaId);
    }

    // ─── Ratifying ───────────────────────────────────────────────────────────

    [Fact]
    public async Task TheChair_RatifiesADecisionTakenByAQuorum_AndTheStagedStarIsIssued()
    {
        // The control for the refusals below: the same fixture, a quorate attendance, and the chair.
        await using var db = await SeededDbAsync();
        await StageAsync(db);
        await RecordAsync(db, Chair(), "chair-1", "member-1");

        var ratified = await RatifyAsync(db, Chair());

        ratified.State.Should().Be(CommitteeReviewState.Ratified);
        await using var read = CreateDb();
        (await read.Set<EntrustmentDecision>().CountAsync(decision => decision.TraineeUserId == Trainee)).Should().Be(1);
    }

    [Fact]
    public async Task Ratifying_ADecisionWhoseAttendanceIsTheChairAlone_IsRefused_AndIssuesNoStar()
    {
        // A decision recorded before T165, or whose attendance was since cut to the chair: either way one person.
        await using var db = await SeededDbAsync();
        await StageAsync(db);
        await RecordAsync(db, Chair(), "chair-1", "member-1");
        db.Set<CommitteeDecisionAttendee>().RemoveRange(db.Set<CommitteeDecisionAttendee>().Where(attendee => attendee.UserId == "member-1"));
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        var before = await SnapshotAsync();

        var act = () => RatifyAsync(db, Chair());

        (await act.Should().ThrowAsync<InvalidOperationException>())
            .Which.Message.Should().Be("Only the chair was recorded as present when this decision was recorded. " + CommitteeReview.QuorumRule);
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await SnapshotAsync()).Should().BeEquivalentTo(before);

        await using var read = CreateDb();
        (await read.Set<EntrustmentDecision>().AnyAsync()).Should().BeFalse("a refused ratify issues no STAR");
        (await read.Set<PendingEntrustmentDecision>().CountAsync()).Should().Be(1, "the staged decision stays staged");
    }

    [Fact]
    public async Task AnAdministratorNotOnThePanel_CannotRatify_EvenAQuorateDecision_AndNoStarIsIssued()
    {
        await using var db = await SeededDbAsync();
        await StageAsync(db);
        await RecordAsync(db, Chair(), "chair-1", "member-1");
        db.ChangeTracker.Clear();
        var before = await SnapshotAsync();

        var act = () => RatifyAsync(db, TestPrincipals.Administrator());

        // Ratify authorises first, with the one refusal for a review the caller does not chair (T131, T194 item 1).
        (await act.Should().ThrowAsync<UnauthorizedAccessException>()).Which.Message
            .Should().Be("The committee review could not be found among the reviews you chair.");
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await SnapshotAsync()).Should().BeEquivalentTo(before);
    }

    [Fact]
    public async Task AnAdministratorNotOnThePanel_CannotRecordADecision()
    {
        await using var db = await SeededDbAsync();
        var before = await SnapshotAsync();

        var act = () => RecordAsync(db, TestPrincipals.Administrator(), "chair-1", "member-1");

        // The one refusal for a review the caller does not chair, which an unknown id gets too (T194 item 1).
        (await act.Should().ThrowAsync<UnauthorizedAccessException>()).Which.Message
            .Should().Be("The committee review could not be found among the reviews you chair.");
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await SnapshotAsync()).Should().BeEquivalentTo(before);
    }

    [Fact]
    public async Task AnAdministrator_StillReadsTheReview()
    {
        // D46 removes the Administrator from the decision, not from oversight.
        await using var db = await SeededDbAsync();
        await RecordAsync(db, Chair(), "chair-1", "member-1");

        var review = await new GetCommitteeReviewByIdQueryHandler(db, FakeUserDirectory.Empty).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, TestPrincipals.Administrator()), CancellationToken.None);

        review.Decisions.Should().ContainSingle().Which.Attendees.Should().HaveCount(2);
    }

    // ─── The appeal ──────────────────────────────────────────────────────────

    [Fact]
    public async Task AnAdministrator_CannotLodgeAnAppeal_OnTheTraineesBehalf()
    {
        // An appeal is the trainee's own. Before T165 an Administrator could lodge one, and with the appeal body's bypass
        // reopen and replace a ratified committee decision alone.
        await using var db = await RatifiedDbAsync();
        var before = await SnapshotAsync();

        var act = () => new LodgeAppealCommandHandler(db, FakeUserDirectory.Empty, TestNotices.None(FakeUserDirectory.Empty), NullLogger<LodgeAppealCommandHandler>.Instance).Handle(
            new LodgeAppealCommand(ReviewId, "Lodged for the trainee.", TestPrincipals.Administrator()), CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await SnapshotAsync()).Should().BeEquivalentTo(before);
    }

    [Theory]
    [InlineData(CommitteeAppealOutcome.Dismissed)]
    [InlineData(CommitteeAppealOutcome.Remitted)]
    public async Task AnAdministratorNotOnThePanel_CannotResolveAnAppeal_AndNothingIsWritten(CommitteeAppealOutcome outcome)
    {
        await using var db = await AppealedDbAsync();
        var before = await SnapshotAsync();

        var act = () => ResolveAsync(db, TestPrincipals.Administrator(), outcome, "chair-1", "member-1");

        (await act.Should().ThrowAsync<UnauthorizedAccessException>())
            .Which.Message.Should().Be("The committee review could not be found among the reviews whose appeals you resolve.");
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await SnapshotAsync()).Should().BeEquivalentTo(before);
    }

    public static TheoryData<string, string[]?, string> RemittalsWithoutAQuorum => new()
    {
        { "no attendance sent", null, CommitteeReview.QuorumRule },
        { "the resolver alone", ["external-1"], CommitteeReview.QuorumRule },
        { "without the chair", ["external-1", "member-1"], "The chair must be recorded as present. " + CommitteeReview.QuorumRule },
        { "without the resolver", ["chair-1", "member-1"], "Whoever records the decision must be recorded as present." },
        { "the trainee counted", ["chair-1", "external-1", Trainee], "Only members of this review's panel can be recorded as present." },
        { "a stranger counted", ["external-1", "stranger"], "Only members of this review's panel can be recorded as present." }
    };

    [Theory]
    [MemberData(nameof(RemittalsWithoutAQuorum))]
    public async Task RemittingAnAppeal_WithoutAQuorumPresent_IsRefused_AndNothingIsWritten(
        string because, string[]? present, string message)
    {
        await using var db = await AppealedDbAsync();
        var before = await SnapshotAsync();

        var act = () => ResolveAsync(db, External(), CommitteeAppealOutcome.Remitted, present);

        (await act.Should().ThrowAsync<InvalidOperationException>(because)).Which.Message.Should().Be(message, because);
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await SnapshotAsync()).Should().BeEquivalentTo(before, because);
    }

    [Fact]
    public async Task RemittingAnAppeal_RecordsWhoSatForTheReplacement_AndThePageNamesEachDecisionsOwnSitting()
    {
        // Before T165 the replacement was the resolver's alone, and every page showed the first sitting's attendance
        // beside it.
        await using var db = await AppealedDbAsync();

        await ResolveAsync(db, External(), CommitteeAppealOutcome.Remitted, "chair-1", "external-1");

        var users = new FakeUserDirectory(("chair-1", "Thandi Zulu"), ("member-1", "Priya Naidoo"), ("external-1", "Anna Botha"))
            .WithCommitteeMembers(InstitutionId, "chair-1", "member-1", "external-1");
        var review = await new GetCommitteeReviewByIdQueryHandler(db, users).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, Chair()), CancellationToken.None);

        review.State.Should().Be(CommitteeReviewState.Final);
        review.Decisions.Select(decision => string.Join(", ", decision.Attendees.Select(person => person.Label)))
            .Should().Equal("Thandi Zulu (chair), Anna Botha (external)", "Thandi Zulu (chair), Priya Naidoo");
        review.Decisions[0].SupersedesDecisionId.Should().Be(review.Decisions[1].Id);
    }

    [Fact]
    public void TheResolveCommandValidator_AsksARemittalForAQuorum_AndNoOtherOutcome()
    {
        var validator = new ResolveAppealCommandValidator();

        validator.Validate(new ResolveAppealCommand(
                ReviewId, CommitteeAppealOutcome.Remitted, CommitteeDecisionCategory.SatisfactoryProgress, "Lifted.", null,
                ["external-1"], External()))
            .IsValid.Should().BeFalse();
        validator.Validate(new ResolveAppealCommand(
                ReviewId, CommitteeAppealOutcome.Remitted, CommitteeDecisionCategory.SatisfactoryProgress, "Lifted.", null,
                ["chair-1", "external-1"], External()))
            .IsValid.Should().BeTrue();
        validator.Validate(new ResolveAppealCommand(
                ReviewId, CommitteeAppealOutcome.Dismissed, null, null, null, null, External()))
            .IsValid.Should().BeTrue();
    }

    /// <summary>
    /// An outcome the enum does not define, 1 among them (Upheld's old value, removed by T307, D51), is refused by the
    /// validator; and one that reaches the handler anyway is refused by the domain before anything changes, so the save
    /// the audit pipeline makes from its catch writes nothing.
    /// </summary>
    [Theory]
    [InlineData(1)]
    [InlineData(99)]
    public async Task AnUndefinedOutcome_IsRefused_AndNothingIsResolved(int outcome)
    {
        new ResolveAppealCommandValidator()
            .Validate(new ResolveAppealCommand(ReviewId, (CommitteeAppealOutcome)outcome, null, null, null, null, External()))
            .Errors.Should().ContainSingle(error => error.PropertyName == nameof(ResolveAppealCommand.Outcome));

        await using var db = await AppealedDbAsync();
        var before = await SnapshotAsync();

        var act = () => ResolveAsync(db, External(), (CommitteeAppealOutcome)outcome);

        (await act.Should().ThrowAsync<InvalidOperationException>())
            .Which.Message.Should().Be("An appeal is resolved as dismissed or remitted.");
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await SnapshotAsync()).Should().BeEquivalentTo(before);
        before.Appeals.Should().ContainSingle().Which.Should().EndWith("::", "the appeal is still open");
    }

    // ─── The review page's read ──────────────────────────────────────────────

    [Fact]
    public async Task TheReview_NamesItsPanelAndWhoWasPresent_InOneLookup()
    {
        await using var db = await SeededDbAsync();
        await RecordAsync(db, Chair(), "chair-1", "external-1");
        var users = new FakeUserDirectory(
                (Trainee, "Lerato Molefe"), ("chair-1", "Thandi Zulu"), ("member-1", "Priya Naidoo"), ("external-1", "Anna Botha"))
            .WithCommitteeMembers(InstitutionId, "chair-1", "member-1", "external-1");

        var review = await new GetCommitteeReviewByIdQueryHandler(db, users).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, Chair()), CancellationToken.None);

        review.PanelMembers.Select(person => person.Label)
            .Should().Equal("Thandi Zulu (chair)", "Priya Naidoo", "Anna Botha (external)");
        review.Decisions.Single().Attendees.Select(person => person.Label).Should().Equal("Thandi Zulu (chair)", "Anna Botha (external)");
        review.TraineeName.Should().Be("Lerato Molefe");
        users.Lookups.Should().ContainSingle();
    }

    [Fact]
    public async Task TheReview_OffersAsPresentOnlyThoseWhoMaySit()
    {
        // The deactivated member is on the panel but may not sit, so the page must not offer them: the form cannot send
        // someone the server refuses.
        await using var db = await SeededDbAsync(extraMember: "deactivated-1");

        var review = await new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, Chair()), CancellationToken.None);

        review.PanelMembers.Where(person => person.MaySit).Select(person => person.UserId)
            .Should().BeEquivalentTo("chair-1", "member-1", "external-1");
        review.PanelMembers.Single(person => person.UserId == "deactivated-1").MaySit.Should().BeFalse();
        review.PanelShortfall.Should().BeNull();
    }

    [Fact]
    public async Task APanelWithOnlyItsChairSeatable_SaysWhyNoDecisionCanBeRecorded()
    {
        await using var db = await SeededDbAsync();

        var review = await new GetCommitteeReviewByIdQueryHandler(db, FakeUserDirectory.CommitteeMembersAt(InstitutionId, "chair-1"))
            .Handle(new GetCommitteeReviewByIdQuery(ReviewId, Chair()), CancellationToken.None);

        review.PanelShortfall.Should().StartWith("Only the chair can be recorded as present");
    }

    [Fact]
    public async Task ADecidedReviewWithoutAQuorum_SaysWhyItCannotBeRatified()
    {
        await using var db = await SeededDbAsync();
        await RecordAsync(db, Chair(), "chair-1", "member-1");
        db.Set<CommitteeDecisionAttendee>().RemoveRange(db.Set<CommitteeDecisionAttendee>());
        await SaveAndClearAsAuditPipelineWouldAsync(db);

        var review = await new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, Chair()), CancellationToken.None);

        review.QuorumShortfall.Should().Be("Nobody was recorded as present when this decision was recorded. " + CommitteeReview.QuorumRule);
    }

    /// <summary>
    /// T213: the review page offers the chair's controls, and the resolve-appeal form, by what the query says the caller
    /// may do, and the query asks the predicates the handlers demand. Each principal below is let through, or refused, by
    /// the handler exactly as its flag says: recording is the chair's, and resolving the appeal body's.
    /// </summary>
    public static TheoryData<string, bool, bool> WhoMayDoWhat => new()
    {
        { "chair", true, true },
        { "member", false, false },
        { "external", false, true },
        { "administrator", false, false },
        { "coordinator", false, false }
    };

    [Theory]
    [MemberData(nameof(WhoMayDoWhat))]
    public async Task TheReview_SaysWhatTheCallerMayDo_ByThePredicatesTheHandlersDemand(
        string who, bool chairs, bool resolvesAppeals)
    {
        await using var db = await SeededDbAsync();

        var review = await new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, Caller(who)), CancellationToken.None);

        review.CallerChairs.Should().Be(chairs, who);
        review.CallerResolvesAppeals.Should().Be(resolvesAppeals, who);
        review.TraineeElsewhere.Should().BeNull($"{who}: the trainee trains at the panel's institution");

        // The picker is the gate: the record handler lets through exactly those the flag offers the form to.
        db.ChangeTracker.Clear();
        var record = () => RecordAsync(db, Caller(who), "chair-1", "member-1");
        if (chairs)
        {
            await record.Should().NotThrowAsync(who);
        }
        else
        {
            await record.Should().ThrowAsync<UnauthorizedAccessException>(who);
        }
    }

    public static TheoryData<string, bool> WhoMayResolveAnAppeal => new()
    {
        { "chair", true },
        { "member", false },
        { "external", true },
        { "administrator", false },
        { "coordinator", false }
    };

    [Theory]
    [MemberData(nameof(WhoMayResolveAnAppeal))]
    public async Task TheResolveForm_IsOfferedToExactlyThoseTheResolveHandlerLetsThrough(string who, bool resolvesAppeals)
    {
        await using var db = await AppealedDbAsync();

        var review = await new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, Caller(who)), CancellationToken.None);
        review.CallerResolvesAppeals.Should().Be(resolvesAppeals, who);

        db.ChangeTracker.Clear();
        var dismiss = () => ResolveAsync(db, Caller(who), CommitteeAppealOutcome.Dismissed);
        if (resolvesAppeals)
        {
            await dismiss.Should().NotThrowAsync(who);
        }
        else
        {
            await dismiss.Should().ThrowAsync<UnauthorizedAccessException>(who);
        }
    }

    /// <summary>
    /// T213 review. Starting a review and every chair's action also demand that its trainee still trains at the panel's
    /// institution, a global Administrator excepted (<c>CommitteeTraineeScope</c>). The query says when that fails for the
    /// caller, by the same predicate, so the page offers the chair none of the controls each click of which would refuse,
    /// and shows the sentence they refuse with instead.
    /// </summary>
    public static TheoryData<string, bool> WhoIsToldTheTraineeHasMoved => new()
    {
        { "chair", true },
        { "member", true },
        { "coordinator", true },
        { "administrator", false },
        { "administrator in the chair", false }
    };

    [Theory]
    [MemberData(nameof(WhoIsToldTheTraineeHasMoved))]
    public async Task WhenTheTraineeHasMoved_TheReviewSaysThePanelCannotAct_ByThePredicateTheChairsActionsDemand(
        string who, bool told)
    {
        await using var db = await SeededDbAsync();
        await MoveTraineeAsync(db);

        var review = await new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, Caller(who)), CancellationToken.None);

        review.TraineeElsewhere.Should().Be(told ? TraineeMoved : null, who);
    }

    [Fact]
    public async Task WhenTheTraineeHasMoved_TheChairsRecordIsRefused_WithTheSentenceTheReviewShows_AndNothingIsWritten()
    {
        await using var db = await SeededDbAsync();
        await MoveTraineeAsync(db);
        var review = await new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, Chair()), CancellationToken.None);
        review.CallerChairs.Should().BeTrue("the chair still holds the seat");
        var before = await SnapshotAsync();
        db.ChangeTracker.Clear();

        var record = () => RecordAsync(db, Chair(), "chair-1", "member-1");

        (await record.Should().ThrowAsync<UnauthorizedAccessException>()).Which.Message.Should().Be(review.TraineeElsewhere);
        await SaveAndClearAsAuditPipelineWouldAsync(db);
        (await SnapshotAsync()).Should().BeEquivalentTo(before);
    }

    [Fact]
    public async Task WhenTheTraineeHasMoved_AnAdministratorInTheChair_IsToldNothing_AndMayRecord()
    {
        // The demand's bypass: a review stranded by a move is finished by an Administrator who takes the chair.
        await using var db = await SeededDbAsync();
        await MoveTraineeAsync(db);
        var administratorInTheChair = Caller("administrator in the chair");

        var review = await new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, administratorInTheChair), CancellationToken.None);
        review.CallerChairs.Should().BeTrue();
        review.TraineeElsewhere.Should().BeNull();
        db.ChangeTracker.Clear();

        var record = () => RecordAsync(db, administratorInTheChair, "chair-1", "member-1");

        await record.Should().NotThrowAsync();
    }

    [Fact]
    public async Task WhenTheTraineeHasMoved_ARatifiedReview_SaysNothing_ForNoActionItGatesIsOpen()
    {
        // An appeal is not gated by the trainee check (CommitteeTraineeScope), and nothing else can be done now.
        await using var db = await RatifiedDbAsync();
        await MoveTraineeAsync(db);

        var review = await new GetCommitteeReviewByIdQueryHandler(db, Directory()).Handle(
            new GetCommitteeReviewByIdQuery(ReviewId, Chair()), CancellationToken.None);

        review.State.Should().Be(CommitteeReviewState.Ratified);
        review.TraineeElsewhere.Should().BeNull();
    }

    private const string TraineeMoved =
        "This review's trainee does not train at the panel's institution, so the panel cannot act on it.";

    private static async Task MoveTraineeAsync(ApplicationDbContext db)
    {
        (await db.Set<TraineeProfile>().SingleAsync(profile => profile.UserId == Trainee)).InstitutionId = OtherInstitutionId;
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
    }

    private static ClaimsPrincipal Caller(string who) => who switch
    {
        "administrator in the chair" =>
            TestPrincipals.InRoles([WombatRoles.Administrator, WombatRoles.CommitteeMember], "chair-1", InstitutionId),
        "chair" => Chair(),
        "member" => TestPrincipals.InRole(WombatRoles.CommitteeMember, "member-1", InstitutionId),
        "external" => External(),
        "administrator" => TestPrincipals.Administrator(),
        "coordinator" => TestPrincipals.InRole(WombatRoles.Coordinator, "coordinator-1", InstitutionId),
        _ => throw new ArgumentOutOfRangeException(nameof(who), who, null)
    };

    [Fact]
    public void ACommandsAnswer_TakesItsNamesAndSeatsFromThePageItReplaces()
    {
        var loaded = Detail() with
        {
            TraineeName = "Lerato Molefe",
            CallerChairs = true,
            CallerResolvesAppeals = true,
            TraineeElsewhere = "Moved.",
            PanelMembers =
            [
                new CommitteePersonDto("chair-1", DecisionPanelMemberRole.Chair) { Name = "Thandi Zulu", MaySit = true },
                new CommitteePersonDto("member-1", DecisionPanelMemberRole.Member) { Name = "Priya Naidoo", MaySit = true }
            ]
        };
        var answered = Detail() with
        {
            PanelMembers =
            [
                new CommitteePersonDto("chair-1", DecisionPanelMemberRole.Chair),
                new CommitteePersonDto("member-1", DecisionPanelMemberRole.Member)
            ],
            Decisions =
            [
                new CommitteeDecisionDto(1, CommitteeDecisionCategory.SatisfactoryProgress, "On track.", null, DateTime.UtcNow, "chair-1", null)
                {
                    Attendees =
                    [
                        new CommitteePersonDto("chair-1", DecisionPanelMemberRole.Chair),
                        new CommitteePersonDto("member-1", DecisionPanelMemberRole.Member)
                    ]
                }
            ]
        };

        var named = answered.WithNamesFrom(loaded);

        named.TraineeName.Should().Be("Lerato Molefe");
        named.Decisions.Single().Attendees.Select(person => person.Label).Should().Equal("Thandi Zulu (chair)", "Priya Naidoo");
        named.PanelMembers.Select(person => person.DisplayName).Should().Equal("Thandi Zulu", "Priya Naidoo");
        named.PanelMembers.Should().OnlyContain(person => person.MaySit);

        // The mapper knows no caller, so what the caller may do is the loaded page's too (T213).
        answered.CallerChairs.Should().BeFalse();
        named.CallerChairs.Should().BeTrue();
        named.CallerResolvesAppeals.Should().BeTrue();
        answered.TraineeElsewhere.Should().BeNull();
        named.TraineeElsewhere.Should().Be("Moved.", "the trainee's institution does not change with the action");
    }

    // ─── Commands ────────────────────────────────────────────────────────────

    private Task<CommitteeReviewDetailDto> RecordAsync(ApplicationDbContext db, ClaimsPrincipal principal, params string[] present)
        => new RecordCommitteeDecisionCommandHandler(db, Directory()).Handle(
            new RecordCommitteeDecisionCommand(
                ReviewId, CommitteeDecisionCategory.SatisfactoryProgress, "On track.", null, null, present, principal),
            CancellationToken.None);

    private Task<CommitteeReviewDetailDto> RatifyAsync(ApplicationDbContext db, ClaimsPrincipal principal)
        => new RatifyCommitteeDecisionCommandHandler(db, Directory(), TestNotices.None(Directory())).Handle(
            new RatifyCommitteeDecisionCommand(ReviewId, principal), CancellationToken.None);

    private Task<CommitteeReviewDetailDto> ResolveAsync(
        ApplicationDbContext db, ClaimsPrincipal principal, CommitteeAppealOutcome outcome, params string[]? present)
        => new ResolveAppealCommandHandler(db, Directory(), TestNotices.None(Directory())).Handle(
            new ResolveAppealCommand(
                ReviewId,
                outcome,
                outcome == CommitteeAppealOutcome.Remitted ? CommitteeDecisionCategory.SatisfactoryProgress : null,
                outcome == CommitteeAppealOutcome.Remitted ? "Conditions lifted on appeal." : null,
                null,
                present,
                principal),
            CancellationToken.None);

    private Task<PendingEntrustmentDecisionDto> StageThroughTheHandlerAsync(
        ApplicationDbContext db, int epaId, int? pendingId = null, string rationale = "Ready for indirect supervision.")
        => new StagePendingEntrustmentDecisionCommandHandler(db, Directory()).Handle(
            new StagePendingEntrustmentDecisionCommand(
                ReviewId, pendingId, epaId, LevelId, new DateOnly(2026, 7, 2), null, rationale,
                [epaId == EpaId ? EvidenceOnEpa : EvidenceOnSecondEpa], Chair()),
            CancellationToken.None);

    private Task RemoveAsync(ApplicationDbContext db, int pendingId)
        => new RemovePendingEntrustmentDecisionCommandHandler(db, Directory()).Handle(
            new RemovePendingEntrustmentDecisionCommand(ReviewId, pendingId, Chair()), CancellationToken.None);

    private static async Task StageAsync(ApplicationDbContext db)
    {
        db.Set<PendingEntrustmentDecision>().Add(PendingEntrustmentDecision.Stage(
            ReviewId, EpaId, LevelId, new DateOnly(2026, 7, 2), null, "Ready for indirect supervision.", [EvidenceOnEpa], "chair-1",
            new DateTime(2026, 7, 2, 9, 0, 0, DateTimeKind.Utc)));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
    }

    private static ClaimsPrincipal Chair() => TestPrincipals.InRole(WombatRoles.CommitteeMember, "chair-1", InstitutionId);

    private static ClaimsPrincipal External() => TestPrincipals.InRole(WombatRoles.CommitteeMember, "external-1", InstitutionId);

    private static DecisionPanelMemberInput Input(string userId, DecisionPanelMemberRole role) => new(userId, role);

    private static CommitteeReviewDetailDto Detail()
        => new(
            ReviewId, Trainee, PanelId, "Paediatrics CCC", new DateOnly(2026, 1, 1), new DateOnly(2026, 6, 30),
            new DateOnly(2026, 7, 2), CommitteeReviewState.Decided, null, null, null, null, null, [], [], [])
        {
            AcademicYear = 2026,
            Semester = 1
        };

    private IUserAdministrationService Directory() => _directory;

    // ─── Fixture ─────────────────────────────────────────────────────────────

    /// <param name="extraMember">A fourth panel member, as the panel holds them: someone who may not sit, for a refusal.</param>
    /// <param name="extraRole">The seat the fourth member holds.</param>
    private async Task<ApplicationDbContext> SeededDbAsync(
        string? extraMember = null, DecisionPanelMemberRole extraRole = DecisionPanelMemberRole.Member)
    {
        var db = CreateDb();

        db.Institutions.Add(new Institution { Id = InstitutionId, Name = "A", ShortCode = "A", IsActive = true, CreatedOn = DateTime.UtcNow });
        db.Specialities.Add(new Speciality { Id = 1, CollegeId = 1, Name = "Paediatrics", IsActive = true });
        db.SubSpecialities.Add(new SubSpeciality { Id = 11, SpecialityId = 1, Name = "General Paediatrics", IsActive = true });
        db.Curricula.Add(new Curriculum { Id = 100, SubSpecialityId = 11, Name = "General Paediatrics", Version = "11.1" });
        db.Set<TraineeProfile>().Add(new TraineeProfile
        {
            Id = 1,
            UserId = Trainee,
            InstitutionId = InstitutionId,
            CurriculumId = 100,
            ProgrammeStartDate = new DateOnly(2024, 1, 15),
            ExpectedCompletionDate = new DateOnly(2028, 1, 15),
            IsActive = true
        });
        db.EntrustmentScales.Add(new EntrustmentScale { Id = 1, Name = "v11.1 rungs" });
        db.EntrustmentLevels.Add(new EntrustmentLevel { Id = LevelId, ScaleId = 1, Order = 3, Label = "3a" });
        db.Epas.Add(new Epa { Id = EpaId, SubSpecialityId = 11, Code = "PAED-007", Title = "Triage", IsActive = true });
        db.Epas.Add(new Epa { Id = SecondEpaId, SubSpecialityId = 11, Code = "PAED-008", Title = "Handover", IsActive = true });
        db.CurriculumItems.Add(new CurriculumItem { Id = 1000, CurriculumId = 100, EpaId = EpaId, RequiredCount = 1, MinimumLevelOrder = 3 });
        db.CurriculumItems.Add(new CurriculumItem { Id = 1001, CurriculumId = 100, EpaId = SecondEpaId, RequiredCount = 1, MinimumLevelOrder = 3 });

        var members = new List<DecisionPanelMember>
        {
            new() { UserId = "chair-1", Role = DecisionPanelMemberRole.Chair },
            new() { UserId = "member-1", Role = DecisionPanelMemberRole.Member },
            new() { UserId = "external-1", Role = DecisionPanelMemberRole.External }
        };
        if (extraMember is not null)
        {
            members.Add(new DecisionPanelMember { UserId = extraMember, Role = extraRole });
        }

        db.DecisionPanels.Add(new DecisionPanel
        {
            Id = PanelId,
            Name = "Paediatrics CCC",
            Scope = DecisionPanelScope.Institution,
            InstitutionId = InstitutionId,
            CreatedOn = DateTime.UtcNow,
            Members = members
        });

        var review = new CommitteeReview
        {
            Id = ReviewId,
            AcademicYear = 2026,
            Semester = 1,
            PanelId = PanelId,
            TraineeUserId = Trainee,
            ReviewPeriodFrom = new DateOnly(2026, 1, 1),
            ReviewPeriodTo = new DateOnly(2026, 6, 30),
            ScheduledOn = new DateOnly(2026, 7, 2)
        };
        // One frozen line about each EPA, which a staged decision names as the evidence it rests on (D38, T131).
        review.Start(
            [
                new CommitteeEvidence
                {
                    Id = EvidenceOnEpa, SourceType = CommitteeEvidenceSourceType.Activity, ActivityId = 700, EpaId = EpaId,
                    SourceLabel = "Mini-CEX #700", Summary = "State: completed."
                },
                new CommitteeEvidence
                {
                    Id = EvidenceOnSecondEpa, SourceType = CommitteeEvidenceSourceType.Activity, ActivityId = 701, EpaId = SecondEpaId,
                    SourceLabel = "CbD #701", Summary = "State: completed."
                }
            ],
            "chair-1",
            new DateTime(2026, 7, 2, 9, 0, 0, DateTimeKind.Utc));
        db.CommitteeReviews.Add(review);

        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        return db;
    }

    private async Task<ApplicationDbContext> RatifiedDbAsync(
        string? extraMember = null, DecisionPanelMemberRole extraRole = DecisionPanelMemberRole.Member)
    {
        var db = await SeededDbAsync(extraMember, extraRole);
        await RecordAsync(db, Chair(), "chair-1", "member-1");
        await RatifyAsync(db, Chair());
        db.ChangeTracker.Clear();
        return db;
    }

    private async Task<ApplicationDbContext> AppealedDbAsync(
        string? extraMember = null, DecisionPanelMemberRole extraRole = DecisionPanelMemberRole.Member)
    {
        var db = await RatifiedDbAsync(extraMember, extraRole);
        await new LodgeAppealCommandHandler(db, FakeUserDirectory.Empty, TestNotices.None(FakeUserDirectory.Empty), NullLogger<LodgeAppealCommandHandler>.Instance).Handle(
            new LodgeAppealCommand(ReviewId, "The conditions are disproportionate.", TestPrincipals.Trainee(Trainee, InstitutionId)),
            CancellationToken.None);
        db.ChangeTracker.Clear();
        return db;
    }

    private ApplicationDbContext CreateDb()
        => new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(_databaseName)
            .Options);

    private static async Task SaveAndClearAsAuditPipelineWouldAsync(ApplicationDbContext db)
    {
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
    }

    private async Task<IReadOnlyList<string>> PanelMembersAsync()
    {
        await using var read = CreateDb();
        return await read.Set<DecisionPanelMember>()
            .Where(member => member.PanelId == PanelId)
            .OrderBy(member => member.UserId)
            .Select(member => $"{member.UserId}:{member.Role}")
            .ToListAsync();
    }

    private sealed record StoreSnapshot(
        string Review,
        IReadOnlyList<string> Decisions,
        IReadOnlyList<string> Attendees,
        IReadOnlyList<string> Appeals,
        IReadOnlyList<string> Pending,
        IReadOnlyList<string> EntrustmentDecisions);

    private async Task<StoreSnapshot> SnapshotAsync()
    {
        await using var read = CreateDb();
        var review = await read.CommitteeReviews.SingleAsync(entity => entity.Id == ReviewId);
        return new StoreSnapshot(
            $"{review.State}:{review.RatifiedOn}:{review.RatifiedByUserId}:{review.FinalizedOn}",
            await read.Set<CommitteeDecision>().OrderBy(decision => decision.Id)
                .Select(decision => $"{decision.Id}:{decision.Category}:{decision.DecidedByChairUserId}").ToListAsync(),
            await read.Set<CommitteeDecisionAttendee>().OrderBy(attendee => attendee.Id)
                .Select(attendee => $"{attendee.DecisionId}:{attendee.UserId}:{attendee.Role}").ToListAsync(),
            await read.Set<CommitteeAppeal>().OrderBy(appeal => appeal.Id)
                .Select(appeal => $"{appeal.Id}:{appeal.LodgedByUserId}:{appeal.Outcome}:{appeal.ResolvedOn}").ToListAsync(),
            await read.Set<PendingEntrustmentDecision>().OrderBy(pending => pending.Id)
                .Select(pending => $"{pending.Id}:{pending.EpaId}:{pending.AuthorisedLevelId}:{pending.Rationale}").ToListAsync(),
            await read.Set<EntrustmentDecision>().OrderBy(decision => decision.Id)
                .Select(decision => $"{decision.Id}:{decision.Status}").ToListAsync());
    }
}
