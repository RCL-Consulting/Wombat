using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Curricula;
using Wombat.Application.Audit;

namespace Wombat.Application.Features.CommitteeDecisions;

/// <remarks>
/// <c>Reason</c> is redacted from the audit summary: it is the trainee's own grounds for appealing
/// a progression decision, written in the expectation that the appeal panel reads it — not every
/// administrator with access to the audit log. (T101)
/// </remarks>
public sealed record LodgeAppealCommand(
    int ReviewId,
    [property: Redact] string Reason,
    ClaimsPrincipal Principal) : IRequest<CommitteeReviewDetailDto>, ICommitteeReviewChange
{
    /// <summary>The longest reason the appeal keeps, in characters, as the lodge block's counter says (T366).</summary>
    public const int MaxReasonLength = 4000;

    /// <summary>A blank reason, refused (T366, round 3 board 2 b).</summary>
    public const string GiveReason = "Give your reason for appealing.";

    /// <summary>A reason over <see cref="MaxReasonLength" />, refused.</summary>
    public const string ReasonTooLong = "Give your reason in 4,000 characters or fewer.";
}

public sealed class LodgeAppealCommandValidator : AbstractValidator<LodgeAppealCommand>
{
    public LodgeAppealCommandValidator()
    {
        RuleFor(command => command.ReviewId).GreaterThan(0);
        // T366: Wombat's words, as the page says them, never the validator's default.
        RuleFor(command => command.Reason)
            .Must(reason => !string.IsNullOrWhiteSpace(reason)).WithMessage(LodgeAppealCommand.GiveReason)
            .MaximumLength(LodgeAppealCommand.MaxReasonLength).WithMessage(LodgeAppealCommand.ReasonTooLong);
        RuleFor(command => command.Principal).NotNull();
    }
}

/// <remarks>
/// After the save, the appeal body is told (T320, D58; T403, Q17): one mail, to the first member
/// <see cref="PanelSeat.AppealBodyAt" /> returns, who may sit at the review now. With nobody seated, no mail and one log
/// line naming the review. Everything read for the mail runs after the lodge has committed, inside a catch, so nothing it
/// reads can refuse or fail the lodge.
/// </remarks>
public sealed class LodgeAppealCommandHandler : IRequestHandler<LodgeAppealCommand, CommitteeReviewDetailDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IUserAdministrationService _users;
    private readonly AccountNotices _notices;
    private readonly ILogger<LodgeAppealCommandHandler> _logger;

    public LodgeAppealCommandHandler(
        IApplicationDbContext dbContext,
        IUserAdministrationService users,
        AccountNotices notices,
        ILogger<LodgeAppealCommandHandler> logger)
    {
        _dbContext = dbContext;
        _users = users;
        _notices = notices;
        _logger = logger;
    }

    public async Task<CommitteeReviewDetailDto> Handle(LodgeAppealCommand request, CancellationToken cancellationToken)
    {
        // Only a trainee lodges an appeal, asked before the review is looked up (T165).
        CommitteeDecisionAuthorization.DemandLodgesAppeals(request.Principal);

        var review = await _dbContext.Set<CommitteeReview>()
            .Include(entity => entity.Panel)
                .ThenInclude(panel => panel.Members)
            .Include(entity => entity.Decisions)
                .ThenInclude(decision => decision.Attendees)
            .Include(entity => entity.Appeals)
            .Include(entity => entity.EvidenceItems)
            .SingleOrDefaultAsync(entity => entity.Id == request.ReviewId, cancellationToken);

        // Then one refusal for an unknown review, another trainee's, and the caller's own before it is ratified, before
        // the review's state is said (T194 item 1).
        review = CommitteeDecisionAuthorization.DemandOwnRatifiedReview(request.Principal, review);

        // One instant for the stamp and the mail's day (T403, Settled here 8).
        var utcNow = DateTime.UtcNow;
        try
        {
            review.LodgeAppeal(request.Reason, CommitteeDecisionAuthorization.GetRequiredUserId(request.Principal), utcNow);
        }
        catch (InvalidOperationException refusal) when (refusal.Message is CommitteeReview.OnlyRatifiedAppealed or CommitteeReview.AppealAlreadyOpen)
        {
            // The review's own state rules, in Wombat's words ("Only ratified reviews can be appealed.", a second tab's
            // lodge, M3), which her page shows as they are; any other failure stays one, a fixed sentence there (T366, D3).
            // Raised before anything is staged (T201).
            throw new CommitteeRefusedException(refusal.Message, refusal);
        }

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            // Two tabs read the review Ratified and both lodged: the review's xmin refuses the second save. The first tab's
            // appeal exists, so this one is told the review's rule, and her page reads the review again (T366, R6). Carried
            // as the inner exception, so the audit pipeline still sees a refused save (T201).
            throw new CommitteeRefusedException(CommitteeReview.OnlyRatifiedAppealed, exception);
        }

        var detail = review.ToDetailDto();
        await NotifyAppealBodyAsync(review, detail.PeriodLabel, ProgrammeCalendar.DateOf(utcNow));
        return detail;
    }

    /// <summary>
    /// The lodged appeal's mail to the appeal body's first member who may sit now (Q17): the Chair when they may, else the
    /// first External member. Never the appeal's reason (T101, D58). The lodge has committed: a failure here is logged by
    /// the review's id and the lodge stands.
    /// </summary>
    private async Task NotifyAppealBodyAsync(CommitteeReview review, string periodLabel, DateOnly lodgedOn)
    {
        try
        {
            var eligible = await PanelSeat.EligibleAsync(_users, review.Panel.InstitutionId, CancellationToken.None);
            var body = PanelSeat.AppealBodyAt(review, eligible);
            if (body.Count == 0)
            {
                _logger.LogInformation(
                    "The appeal lodged on committee review {ReviewId} was not mailed: nobody on its appeal body may sit at it now.",
                    review.Id);
                return;
            }

            var reader = body[0];
            var others = body.Skip(1).Select(member => member.UserId).ToArray();
            await _notices.SendAsync(reader.UserId, "appeal lodged", async account =>
            {
                var names = await _users.GetDisplayNamesAsync([review.TraineeUserId, .. others], CancellationToken.None);

                return AppealLodgedEmail.Build(
                    account.Email,
                    names.GetValueOrDefault(review.TraineeUserId),
                    periodLabel,
                    review.ReviewType,
                    review.IsFormative,
                    review.GetCurrentDecision()?.Category,
                    lodgedOn,
                    review.Panel.Name,
                    reader.Role == DecisionPanelMemberRole.Chair,
                    others.Select(userId => names.GetValueOrDefault(userId) ?? string.Empty).ToArray(),
                    _notices.LinkTo(MailRoutes.Review(review.Id)));
            });
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception, "The appeal lodged on committee review {ReviewId} could not be mailed to its appeal body.", review.Id);
        }
    }
}
