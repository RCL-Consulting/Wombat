using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Curricula;
using Wombat.Application.Audit;

namespace Wombat.Application.Features.CommitteeDecisions;

/// <remarks>
/// <para>
/// <c>RemittedRationale</c> and <c>RemittedConditions</c> are redacted for the same reason as
/// <see cref="RecordCommitteeDecisionCommand" />'s: they are the committee's judgement of a named
/// trainee. <c>Outcome</c> and <c>RemittedCategory</c> stay in the clear. (T101)
/// </para>
/// <para>
/// <c>PresentUserIds</c> is read only for a remitted appeal: who sat for the replacement decision, held to the quorum
/// the review's own decision was (T165). It stays in the clear, as it does when a decision is recorded.
/// </para>
/// <para>
/// <c>RemittedCategory</c> is read only for a remitted appeal, and follows the review's type as a recorded decision's
/// category does (T131 slice 5): required on a progression review, refused on an entrustment-only one.
/// </para>
/// <para>
/// <c>RemittedConditions</c> is read only for a remitted appeal, and is optional on either type of review, as a recorded
/// decision's conditions are: they are the replacement's (T307).
/// </para>
/// </remarks>
public sealed record ResolveAppealCommand(
    int ReviewId,
    CommitteeAppealOutcome Outcome,
    CommitteeDecisionCategory? RemittedCategory,
    [property: Redact] string? RemittedRationale,
    [property: Redact] string? RemittedConditions,
    IReadOnlyList<string>? PresentUserIds,
    ClaimsPrincipal Principal) : IRequest<CommitteeReviewDetailDto>, ICommitteeReviewChange;

public sealed class ResolveAppealCommandValidator : AbstractValidator<ResolveAppealCommand>
{
    public ResolveAppealCommandValidator()
    {
        RuleFor(command => command.ReviewId).GreaterThan(0);
        RuleFor(command => command.Principal).NotNull();
        // T307: Dismissed or Remitted, never a cast integer; 1 was Upheld, which is gone (D51). The domain refuses one too.
        RuleFor(command => command.Outcome).IsInEnum();
        // Whether a remitted replacement takes a category is its review's type (T131 slice 5), which the validator cannot
        // see: CommitteeReview.ResolveAppeal refuses a progression review's replacement without one, and an
        // entrustment-only review's with one, before anything changes.
        RuleFor(command => command.RemittedCategory).IsInEnum();
        When(command => command.Outcome == CommitteeAppealOutcome.Remitted, () =>
        {
            RuleFor(command => command.RemittedRationale).NotEmpty().MaximumLength(4000);
            // T165: the replacement is a committee decision, so it records a quorum present, as recording one does.
            RuleFor(command => command.PresentUserIds)
                .NotNull()
                .WithMessage(CommitteeReview.QuorumRule)
                .Must(present => present is null || present.All(userId => !string.IsNullOrWhiteSpace(userId)))
                .WithMessage("Every member recorded as present must be named.")
                .Must(present => present is null || DecisionPanelComposition.NamesEachMemberOnce(present))
                .WithMessage("A panel member is recorded as present more than once.")
                .Must(present => present is null || DecisionPanelComposition.HoldsAQuorum(present))
                .WithMessage(CommitteeReview.QuorumRule);
        });
        RuleFor(command => command.RemittedConditions).MaximumLength(4000);
    }
}

public sealed class ResolveAppealCommandHandler : IRequestHandler<ResolveAppealCommand, CommitteeReviewDetailDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IUserAdministrationService _users;
    private readonly AccountNotices _notices;

    public ResolveAppealCommandHandler(
        IApplicationDbContext dbContext,
        IUserAdministrationService users,
        AccountNotices notices)
    {
        _dbContext = dbContext;
        _users = users;
        _notices = notices;
    }

    public async Task<CommitteeReviewDetailDto> Handle(ResolveAppealCommand request, CancellationToken cancellationToken)
    {
        var review = await _dbContext.Set<CommitteeReview>()
            .Include(entity => entity.Panel)
                .ThenInclude(panel => panel.Members)
            .Include(entity => entity.Decisions)
                .ThenInclude(decision => decision.Attendees)
            .Include(entity => entity.Appeals)
            .Include(entity => entity.EvidenceItems)
            .SingleOrDefaultAsync(entity => entity.Id == request.ReviewId, cancellationToken);

        // Authorise first: an unknown review and one whose appeal body the caller does not sit on get the one refusal,
        // before whether it is under appeal is said (T194 item 1). The appeal body is the panel's chair or an external
        // member, with no Administrator bypass (T165, D46). It answers an appeal against its own ratified review wherever
        // the trainee now trains: resolving it reads no evidence and supersedes no entrustment decision, and a trainee who
        // moved keeps their recourse. The review's trainee was held to the panel's institution when it was ratified.
        // (T182; CommitteeTraineeScope)
        review = CommitteeDecisionAuthorization.DemandAppealBodyReview(request.Principal, review);
        var resolverUserId = CommitteeDecisionAuthorization.GetRequiredUserId(request.Principal);

        // T237: and acts from that seat only while they may sit at the review now (PanelSeat), the rule the page's
        // appeal-body note names people by, so the note and this gate agree on who can resolve the appeal. The seat check
        // above reads claims, which cannot say whether the caller is still an active committee member at the panel's
        // institution, nor rule out the trainee under review once they no longer hold Trainee. The seat's own refusal only
        // to one who may still read the review; anyone else is given the one refusal (T279).
        var eligible = await PanelSeat.EligibleAsync(_users, review.Panel.InstitutionId, cancellationToken);
        await CommitteeDecisionAuthorization.DemandResolvesFromSeatAsync(
            _dbContext, request.Principal, review, eligible, cancellationToken);

        // T165: a remitted appeal replaces the committee's decision, so the replacement is held to what any committee
        // decision is: a quorum of the panel present, each of whom may sit now and none the trainee. Checked here and in
        // the domain before ResolveAppeal changes anything: the audit pipeline saves the request's context from its catch.
        // T366, R1: the rules below, the seat's and the review's own, are refusals in Wombat's words, raised as the
        // committee's refusal so the page shows them, and any other failure as a fixed sentence. Both read memory only.
        // What was appealed, read from memory before the resolve adds a remit's replacement; and one instant for the stamp
        // and the mail's day (T403, Settled here 8).
        var appealedCategory = review.GetCurrentDecision()?.Category;
        var utcNow = DateTime.UtcNow;
        try
        {
            var present = request.Outcome == CommitteeAppealOutcome.Remitted
                ? PanelSeat.DemandPresent(review, request.PresentUserIds, eligible)
                : null;

            review.ResolveAppeal(
                request.Outcome,
                resolverUserId,
                utcNow,
                request.RemittedCategory,
                request.RemittedRationale,
                request.RemittedConditions,
                present);
        }
        catch (InvalidOperationException refusal) when (refusal is not CommitteeRefusedException)
        {
            throw new CommitteeRefusedException(refusal.Message, refusal);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        var detail = review.ToDetailDto();

        // T320, D58: the trainee is told, after the save, so a refused resolve (4.46's quorum) mails nobody; a failure is
        // logged and the resolution stands (AccountNotices). No rationale, condition or attendance (T101).
        var replacementCategory = request.Outcome == CommitteeAppealOutcome.Remitted
            ? review.GetCurrentDecision()?.Category
            : null;
        await _notices.SendAsync(review.TraineeUserId, "appeal resolved", async trainee =>
        {
            var names = await _users.GetDisplayNamesAsync([resolverUserId], CancellationToken.None);
            return AppealResolvedEmail.Build(
                trainee.Email,
                names.GetValueOrDefault(resolverUserId),
                ProgrammeCalendar.DateOf(utcNow),
                request.Outcome,
                detail.PeriodLabel,
                review.ReviewType,
                review.IsFormative,
                appealedCategory,
                replacementCategory,
                _notices.LinkTo(MailRoutes.MyReview(review.Id)));
        });

        return detail;
    }
}
