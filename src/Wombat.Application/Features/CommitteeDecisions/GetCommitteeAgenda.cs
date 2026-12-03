using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Curricula;
using Wombat.Domain.EntrustmentDecisions;

namespace Wombat.Application.Features.CommitteeDecisions;

/// <summary>
/// A review's agenda: the EPAs it is there to decide and where each stands, what another panel sitting as a College
/// committee still owes in the period, and what a STAR already decided in its window (T215). (T131 slice 4)
/// </summary>
/// <remarks>
/// Read through <see cref="CommitteeDecisionAuthorization.DemandReviewAccessAsync" />, the one read ladder of a review
/// and of everything computed from it, so a trainee sees their review's line states only once it is ratified.
/// <see cref="GetCommitteeReviewByIdQuery" /> answers with the same agenda; the review page reads this one again after
/// each action, because the commands answer with the review as the mapper they share builds it, which reads nothing.
/// </remarks>
/// <param name="Today">The day "missed" is judged on; the programme's today (<see cref="ProgrammeCalendar.DateOf" />) when null.</param>
public sealed record GetCommitteeAgendaQuery(int ReviewId, ClaimsPrincipal Principal, DateOnly? Today = null)
    : IRequest<CommitteeAgendaDto>;

public sealed class GetCommitteeAgendaQueryValidator : AbstractValidator<GetCommitteeAgendaQuery>
{
    public GetCommitteeAgendaQueryValidator()
    {
        RuleFor(query => query.ReviewId).GreaterThan(0);
        RuleFor(query => query.Principal).NotNull();
    }
}

public sealed class GetCommitteeAgendaQueryHandler : IRequestHandler<GetCommitteeAgendaQuery, CommitteeAgendaDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IUserAdministrationService _users;

    public GetCommitteeAgendaQueryHandler(IApplicationDbContext dbContext, IUserAdministrationService users)
    {
        _dbContext = dbContext;
        _users = users;
    }

    public async Task<CommitteeAgendaDto> Handle(GetCommitteeAgendaQuery request, CancellationToken cancellationToken)
    {
        var review = await _dbContext.Set<CommitteeReview>()
            .AsNoTracking()
            .Include(entity => entity.Panel)
                .ThenInclude(panel => panel.Members)
            .Include(entity => entity.AgendaLines)
            .Include(entity => entity.EvidenceItems)
            .SingleOrDefaultAsync(entity => entity.Id == request.ReviewId, cancellationToken);

        // One refusal for an unknown review and one out of reach, before anything about it is said (T194 item 1).
        review = await CommitteeDecisionAuthorization.DemandReviewAccessAsync(
            _dbContext, _users, request.Principal, review, cancellationToken);

        return await CommitteeAgendaReader.ReadAsync(
            _dbContext, review, request.Today ?? ProgrammeCalendar.DateOf(DateTime.UtcNow), cancellationToken);
    }
}

/// <summary>Builds a review's <see cref="CommitteeAgendaDto" />. The caller has passed the review's read ladder.</summary>
internal static class CommitteeAgendaReader
{
    /// <param name="review">
    /// The review, with its <see cref="CommitteeReview.Panel" />, <see cref="CommitteeReview.AgendaLines" /> and
    /// <see cref="CommitteeReview.EvidenceItems" /> loaded.
    /// </param>
    public static async Task<CommitteeAgendaDto> ReadAsync(
        IApplicationDbContext dbContext,
        CommitteeReview review,
        DateOnly today,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(review);

        var staged = (await dbContext.Set<PendingEntrustmentDecision>()
                .AsNoTracking()
                .Where(pending => pending.ReviewId == review.Id)
                .Select(pending => pending.EpaId)
                .ToListAsync(cancellationToken))
            .ToHashSet();

        var evidenceByEpa = review.EvidenceItems
            .Where(item => item.EpaId is not null)
            .GroupBy(item => item.EpaId!.Value)
            .ToDictionary(group => group.Key, group => group.Count());

        var sitting = review.Period;

        // T235: the plan for the review's own sitting reads each line it still holds due against the window rule, as the
        // record and ratify handlers do, so a line another sitting has decided reads as optional here and there.
        var plan = await AgendaPlanner.PlanForReviewAsync(dbContext, review, today, cancellationToken);

        var stars = await LineStarsAsync(dbContext, review, cancellationToken);

        var lines = review.AgendaLines
            .OrderBy(line => line.EpaCode, StringComparer.Ordinal)
            .ThenBy(line => line.EpaId)
            .Select(line => ToDto(
                line,
                sitting,
                staged.Contains(line.EpaId),
                plan.DecidedElsewhere.Contains(line.EpaId),
                evidenceByEpa.GetValueOrDefault(line.EpaId),
                review.State) with
            {
                DecidedLevelLabel = line.EntrustmentDecisionId is int decided ? stars.LevelOf(decided) : null,
                DecidedExpiresOn = line.EntrustmentDecisionId is int expiring ? stars.ExpiryOf(expiring) : null,
                SupersedesStarId = line.EntrustmentDecisionId is int successor ? stars.SupersededBy(successor) : null,
                EarlierStar = line.Origin == CommitteeAgendaLineOrigin.Chair && line.State == CommitteeAgendaLineState.Due
                    ? stars.EarlierIn(line, review.Id)
                    : null,
                // T430: a sitting before six full months holds only lines put there by hand, and each says so, from the
                // day the review stored at scheduling, never the trainee's profile as it is now.
                BeforeSixMonthsEndOn = review.SixMonthsEndOn
            })
            .ToArray();

        // What a STAR already decided in its window, so the planner left it off (T215); an EPA this review holds a line
        // for is not named: its line says what this sitting did with it. The same holds the other way round (T235): an EPA
        // whose decision was revoked is named only while the review sits and holds no line for it, for the chair to stage.
        var onAgenda = review.AgendaLines.Select(line => line.EpaId).ToHashSet();

        return new CommitteeAgendaDto(
            review.Id,
            review.AcademicYear,
            review.Semester,
            sitting.ToString(),
            review.IsFormative,
            lines,
            plan.RoutedElsewhere)
        {
            DecidesProgression = review.DecidesProgression,
            DecidedInWindow = plan.DecidedInWindow.Where(epa => !onAgenda.Contains(epa.EpaId)).Select(epa => epa.Code).ToArray(),
            NoLongerDecided = review.State == CommitteeReviewState.InProgress
                ? plan.NoLongerDecided.Where(epa => !onAgenda.Contains(epa.EpaId)).ToArray()
                : []
        };
    }

    /// <summary>
    /// The STARs the agenda's lines speak of (T363): each Decided line's, with its level and expiry and the STAR it
    /// superseded, and the trainee's active STARs on the EPAs the chair added lines for, which such a line decides again.
    /// One query.
    /// </summary>
    private static async Task<LineStars> LineStarsAsync(
        IApplicationDbContext dbContext, CommitteeReview review, CancellationToken cancellationToken)
    {
        var decidedIds = review.AgendaLines.Select(line => line.EntrustmentDecisionId).OfType<int>().ToArray();
        var chairEpaIds = review.AgendaLines
            .Where(line => line.Origin == CommitteeAgendaLineOrigin.Chair && line.State == CommitteeAgendaLineState.Due)
            .Select(line => line.EpaId)
            .ToArray();
        if (decidedIds.Length == 0 && chairEpaIds.Length == 0)
        {
            return new LineStars([]);
        }

        var traineeUserId = review.TraineeUserId;
        var rows = await dbContext.Set<EntrustmentDecision>()
            .AsNoTracking()
            .Where(star => star.TraineeUserId == traineeUserId &&
                           (decidedIds.Contains(star.Id) ||
                            (star.SupersededByDecisionId != null && decidedIds.Contains(star.SupersededByDecisionId.Value)) ||
                            (chairEpaIds.Contains(star.EpaId) && star.Status == EntrustmentDecisionStatus.Active)))
            .Select(star => new LineStar(
                star.Id,
                star.EpaId,
                star.Status,
                star.AuthorisedLevel.Label,
                star.ExpiresOn,
                star.SupersededByDecisionId,
                star.IssuedByCommitteeReviewId,
                star.IssuedByCommitteeReview.AcademicYear,
                star.IssuedByCommitteeReview.Semester))
            .ToListAsync(cancellationToken);
        return new LineStars(rows);
    }

    private sealed record LineStar(
        int Id,
        int EpaId,
        EntrustmentDecisionStatus Status,
        string LevelLabel,
        DateOnly? ExpiresOn,
        int? SupersededById,
        int ReviewId,
        int AcademicYear,
        int Semester);

    private sealed class LineStars(IReadOnlyList<LineStar> stars)
    {
        public string? LevelOf(int starId) => stars.FirstOrDefault(star => star.Id == starId)?.LevelLabel;

        public DateOnly? ExpiryOf(int starId) => stars.FirstOrDefault(star => star.Id == starId)?.ExpiresOn;

        /// <summary>The STAR <paramref name="starId" /> superseded, if any.</summary>
        public int? SupersededBy(int starId) => stars
            .Where(star => star.SupersededById == starId)
            .Select(star => (int?)star.Id)
            .OrderByDescending(id => id)
            .FirstOrDefault();

        /// <summary>
        /// The trainee's newest active STAR on the line's EPA from another review that sat in the line's window: what a
        /// chair's line decides again.
        /// </summary>
        public CommitteeAgendaEarlierStarDto? EarlierIn(CommitteeAgendaLine line, int reviewId) => stars
            .Where(star => star.EpaId == line.EpaId &&
                           star.Status == EntrustmentDecisionStatus.Active &&
                           star.ReviewId != reviewId &&
                           star.AcademicYear == line.WindowYear &&
                           (line.WindowSemester is null || star.Semester == line.WindowSemester))
            .OrderByDescending(star => star.Id)
            .Select(star => new CommitteeAgendaEarlierStarDto(star.Id, star.LevelLabel))
            .FirstOrDefault();
    }

    /// <summary>A line as the page shows it. <paramref name="evidenceCount" /> is the snapshot's lines about its EPA.</summary>
    /// <param name="decidedElsewhere">
    /// Whether the line is still due and another sitting has decided its window (<see cref="AgendaPlan.DecidedElsewhere" />,
    /// T235): false for a line the planner has just planned, which it plans only when the window is undecided.
    /// </param>
    /// <param name="reviewState">
    /// The line's review's state: withdrawn (T258) and decided (T361, D53) each change how a line still due reads; see
    /// <see cref="StatusOf" />. Scheduled for a line only planned.
    /// </param>
    public static CommitteeAgendaLineDto ToDto(
        CommitteeAgendaLine line,
        AcademicPeriod sitting,
        bool staged,
        bool decidedElsewhere,
        int evidenceCount,
        CommitteeReviewState reviewState = CommitteeReviewState.Scheduled)
    {
        ArgumentNullException.ThrowIfNull(line);

        var status = StatusOf(line, sitting, staged, decidedElsewhere, reviewState);
        return new CommitteeAgendaLineDto(
            line.Id,
            line.EpaId,
            line.EpaCode,
            line.EpaTitle,
            line.Origin,
            line.WindowYear,
            line.WindowSemester,
            line.WindowLabel,
            line.IsClosing,
            line.IsPartialPeriod,
            line.State,
            status,
            staged && line.State == CommitteeAgendaLineState.Due,
            // T361, D53, E1: the same words between Record and Ratify; a withdrawn review's line reads its own (T258).
            status == CommitteeAgendaLineStatus.NotDecided && reviewState != CommitteeReviewState.Withdrawn,
            line.EntrustmentDecisionId,
            evidenceCount);
    }

    /// <summary>
    /// How a line reads: its state, and for a line still due, whether it is staged, decided at another sitting (T235),
    /// closing, or optional and why. A line still due on a withdrawn review was not decided, and nothing more is decided at
    /// it (T258). On a decided review a line still due with nothing staged on it is settled: ratify writes it NotDecided,
    /// so it reads so already (T361, D53, E1), unless another sitting has decided its window.
    /// </summary>
    public static CommitteeAgendaLineStatus StatusOf(
        CommitteeAgendaLine line,
        AcademicPeriod sitting,
        bool staged,
        bool decidedElsewhere,
        CommitteeReviewState reviewState = CommitteeReviewState.Scheduled)
    {
        ArgumentNullException.ThrowIfNull(line);

        return line.State switch
        {
            CommitteeAgendaLineState.Decided => CommitteeAgendaLineStatus.Decided,
            CommitteeAgendaLineState.NotDecided => CommitteeAgendaLineStatus.NotDecided,
            CommitteeAgendaLineState.DecidedElsewhere => CommitteeAgendaLineStatus.DecidedElsewhere,
            _ when reviewState == CommitteeReviewState.Withdrawn => CommitteeAgendaLineStatus.NotDecided,
            _ when staged => CommitteeAgendaLineStatus.Staged,
            _ when decidedElsewhere => CommitteeAgendaLineStatus.DecidedElsewhere,
            _ when reviewState == CommitteeReviewState.Decided => CommitteeAgendaLineStatus.NotDecided,
            _ when line.IsClosing => CommitteeAgendaLineStatus.Due,
            _ when line.IsPartialPeriod => CommitteeAgendaLineStatus.PartialPeriod,
            // T365: an EPA decided as opportunity allows is optional at every sitting of its window, as Decisions due reads it.
            _ when line.IsOpportunistic => CommitteeAgendaLineStatus.AsOpportunityAllows,
            _ when line.Origin == CommitteeAgendaLineOrigin.Cadence && line.WindowSemesters[^1] != sitting
                => CommitteeAgendaLineStatus.DueByYearEnd,
            _ => CommitteeAgendaLineStatus.AsOpportunityAllows
        };
    }
}
