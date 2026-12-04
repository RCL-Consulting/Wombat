using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Security;
using Wombat.Application.Common.Users;
using Wombat.Application.Features.Curricula.Quota;
using Wombat.Application.Features.EntrustmentDecisions;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Curricula;
using Wombat.Domain.Institutions;

namespace Wombat.Application.Features.CommitteeDecisions;

/// <summary>
/// Where the entrustment decision on one EPA due in a period stands for one trainee: the decisions-due page's status.
/// "Missed" is computed when the page is read, never stored (Decision 6). (T131 slice 6)
/// </summary>
public enum EntrustmentDecisionDueStatus
{
    /// <summary>
    /// A STAR from a sitting in the window still decides it (<see cref="CommitteeAgendaStatus.StarDecides" />): Active,
    /// Expired (expiry is informational, Decision 10), or Superseded outside the window or by one that decides it.
    /// </summary>
    Decided = 1,

    /// <summary>It is on the agenda of an open review (scheduled, in progress, or decided and awaiting ratify).</summary>
    Scheduled = 2,

    /// <summary>
    /// A sitting left it not decided (T361, D53), and no later sitting has decided it since: shown only when the line was
    /// due at that sitting or its window has ended (E3). A later sitting in the window plans it again. The value was
    /// Deferred.
    /// </summary>
    NotDecided = 3,

    /// <summary>The window's decision was revoked, and no sitting has left it not decided since: it must be decided again.</summary>
    Revoked = 4,

    /// <summary>An annual EPA before its year's last semester: not scheduled yet, and decided by the year's last sitting.</summary>
    DueByYearEnd = 5,

    /// <summary>The trainee joined the window part-way through: optional, and never missed (Decision 9).</summary>
    PartialPeriod = 6,

    /// <summary>The College decides the EPA as opportunity allows (O7): optional, and never missed.</summary>
    AsOpportunityAllows = 7,

    /// <summary>Due in this period, not decided, and no open review holds it, while its window is still open.</summary>
    NotScheduled = 8,

    /// <summary>Its window has ended with nothing decided, and no sitting held it.</summary>
    Missed = 9,

    /// <summary>
    /// Its window ends before the trainee's six full months of training are complete (<see cref="TrainingMonths" />, T432;
    /// the College's answer to § 3F question 4): the trainee starts being assessed at the first sitting after them, so the
    /// planner holds it back (T430). Optional, and never missed.
    /// </summary>
    NotYetAssessed = 10
}

/// <summary>One EPA due for one trainee in the period, and where its decision stands. (T131 slice 6)</summary>
/// <param name="TraineeName">The trainee by name (T142), or their id where no name is on record.</param>
/// <param name="WindowLabel">"2026 S1" for a semester EPA, "2026" for an annual one.</param>
/// <param name="ReviewId">
/// The review the status is about: the one that issued the STAR for Decided and Revoked; the open review whose agenda
/// holds it for Scheduled; the one that left it not decided for NotDecided. Null otherwise.
/// </param>
/// <param name="MayOpenReview">Whether the caller passes that review's read ladder, so the page may link to it.</param>
/// <param name="EntrustmentDecisionId">The STAR a Decided or Revoked status is about.</param>
/// <param name="SchedulePanelId">
/// The panel the EPA's decision routes to for this trainee (<see cref="DecisionRouting" />), when the caller may schedule
/// the trainee before it: what the page's Schedule link fills in. Null when no panel at the institution covers the trainee.
/// </param>
/// <param name="SchedulePanelName">That panel's name.</param>
/// <param name="SchedulePeriodKey">
/// The period the page shows, as the schedule page's period select says it ("2026-1"): the row's own period, an ended one
/// included, for an annual EPA too (T364, F1). A sitting for a later period never decides what this one missed, since it
/// plans only its own windows. Before F1 it was the window's last semester.
/// </param>
/// <param name="SchedulePeriodLabel">That period: "2026 S1".</param>
/// <param name="HoldingReviewId">
/// The open binding review that already puts the trainee before <paramref name="SchedulePanelName" />'s seat for that
/// period, if any: scheduling another would be refused (one open binding review per trainee, period and seat), so the page
/// points to this one instead of offering Schedule.
/// </param>
/// <param name="MayOpenHoldingReview">Whether the caller passes that review's read ladder.</param>
/// <param name="ReviewPanelName">
/// The panel the review <paramref name="ReviewId" /> sits before: "On the agenda of review #1 before Paed Annual Review
/// Panel" (T364, T259). Null when there is no such review.
/// </param>
/// <param name="HoldingPanelName">
/// The panel the holding review sits before, which may be another panel in the same seat than
/// <paramref name="SchedulePanelName" /> (T364, T259). Null when nothing holds the seat.
/// </param>
/// <param name="SixMonthsEndOn">
/// The last day of the trainee's six full months of training (<see cref="TrainingMonths.SixFullMonthsEndOn" />) on a
/// <see cref="EntrustmentDecisionDueStatus.NotYetAssessed" /> row, which its sentence names (T432). Null on every other row.
/// </param>
/// <param name="SixMonthsHaveEnded">
/// Whether that day was before today, so the row's sentence says it in the past tense (T432 review). The status does not
/// change with it: the window ended before the months did, so its EPAs were never due, and it is never missed.
/// </param>
/// <param name="ReviewOn">
/// On a <see cref="EntrustmentDecisionDueStatus.NotYetAssessed" /> row, the institution's committee review that sits for the
/// window's last semester, when the institution has set a review date (T438): the sitting the six months were counted to,
/// which the row's sentence names. Null otherwise, and the sentence names the window's close, as before.
/// </param>
public sealed record EntrustmentDecisionDueDto(
    string TraineeUserId,
    string TraineeName,
    int EpaId,
    string EpaCode,
    string EpaTitle,
    string WindowLabel,
    EntrustmentDecisionDueStatus Status,
    int? ReviewId,
    bool MayOpenReview,
    int? EntrustmentDecisionId,
    int? SchedulePanelId,
    string? SchedulePanelName,
    string SchedulePeriodKey,
    string SchedulePeriodLabel,
    int? HoldingReviewId,
    bool MayOpenHoldingReview,
    string? ReviewPanelName = null,
    string? HoldingPanelName = null,
    DateOnly? SixMonthsEndOn = null,
    bool SixMonthsHaveEnded = false,
    DateOnly? ReviewOn = null)
{
    /// <summary>Whether nothing yet decides it: every status but Decided.</summary>
    public bool IsOutstanding => Status != EntrustmentDecisionDueStatus.Decided;
}

/// <summary>How the trainees stand on one EPA in the period: the page's summary row. (T131 slice 6)</summary>
/// <param name="Due">How many trainees owe a decision on the EPA in the period, whatever its status.</param>
/// <param name="ToSchedule">Not scheduled, due by year end, or revoked: no open review holds it yet.</param>
/// <param name="Optional">
/// A partial period, before six months of training (T432), or decided as opportunity allows: never missed.
/// </param>
public sealed record EntrustmentDecisionDueEpaSummaryDto(
    int EpaId,
    string EpaCode,
    string EpaTitle,
    int Due,
    int Decided,
    int Scheduled,
    int NotDecided,
    int ToSchedule,
    int Missed,
    int Optional);

/// <summary>
/// The trainee line's read for one panel that can hold the period (T364, C2): the open binding review that holds the
/// trainee's seat before it, by the scheduling handler's own seat rule (<see cref="CommitteeReviewSeats" />), or none.
/// </summary>
/// <param name="PanelId">A panel a row of the trainee's routes to, before which the caller may schedule the trainee.</param>
/// <param name="PanelName">That panel's name: what "Schedule a review before …" names when the trainee has two.</param>
/// <param name="HoldingReviewId">The open binding review holding that seat for the period, or null.</param>
/// <param name="HoldingReviewTypeLabel">Its type as a list column says it ("Annual progression").</param>
/// <param name="HoldingPanelName">The panel it sits before (T259).</param>
/// <param name="HoldingScheduledOn">The day it is scheduled on.</param>
/// <param name="MayOpenHoldingReview">Whether the caller passes its read ladder.</param>
public sealed record DecisionsDueSeatLineDto(
    int PanelId,
    string PanelName,
    int? HoldingReviewId,
    string? HoldingReviewTypeLabel,
    string? HoldingPanelName,
    DateOnly? HoldingScheduledOn,
    bool MayOpenHoldingReview);

/// <summary>An open formative check-in of the trainee for the period: it takes no seat (T364, C2).</summary>
public sealed record DecisionsDueCheckInDto(int ReviewId, bool MayOpen);

/// <summary>
/// A current trainee in the caller's reach: the Trainee filter's option, and, once the filter names them, the trainee line
/// (T364, Q2, C2).
/// </summary>
/// <param name="SeatLines">The trainee's seat for the period: one line, or none where no panel the caller may schedule before covers them (T431).</param>
/// <param name="CheckIns">The open formative check-ins for the period, oldest first.</param>
public sealed record DecisionsDueTraineeDto(
    string UserId,
    string Name,
    IReadOnlyList<DecisionsDueSeatLineDto> SeatLines,
    IReadOnlyList<DecisionsDueCheckInDto> CheckIns);

/// <summary>The decisions due at one institution in one period. (T131 slice 6)</summary>
/// <param name="PeriodLabel">"2026 S1".</param>
/// <param name="Items">One row per trainee per EPA due, ordered by trainee surname (T364, S4), then EPA code.</param>
/// <param name="Trainees">
/// The current trainees in the caller's reach, by surname, a trainee with nothing due included: the Trainee filter's
/// options, each with its trainee line (T364).
/// </param>
/// <param name="HasEnded">Whether the period ended before today: the Schedule links then name it (T364, F1).</param>
public sealed record EntrustmentDecisionsDueDto(
    int InstitutionId,
    string InstitutionName,
    int AcademicYear,
    int Semester,
    string PeriodLabel,
    IReadOnlyList<EntrustmentDecisionDueDto> Items,
    IReadOnlyList<DecisionsDueTraineeDto> Trainees,
    bool HasEnded)
{
    /// <summary>
    /// The institution's committee review dates, "15 May and 15 November" (T438), or null when it has set none and each
    /// semester's review is read as falling when the semester ends.
    /// </summary>
    public string? ReviewDatesLabel { get; init; }

    /// <summary>How many trainees owe at least one decision in the period.</summary>
    public int TraineeCount => Items.Select(item => item.TraineeUserId).Distinct(StringComparer.Ordinal).Count();

    /// <summary>One row per EPA due, in code order.</summary>
    public IReadOnlyList<EntrustmentDecisionDueEpaSummaryDto> ByEpa
        => Items
            .GroupBy(item => (item.EpaId, item.EpaCode, item.EpaTitle))
            .Select(group => new EntrustmentDecisionDueEpaSummaryDto(
                group.Key.EpaId,
                group.Key.EpaCode,
                group.Key.EpaTitle,
                group.Count(),
                group.Count(item => item.Status == EntrustmentDecisionDueStatus.Decided),
                group.Count(item => item.Status == EntrustmentDecisionDueStatus.Scheduled),
                group.Count(item => item.Status == EntrustmentDecisionDueStatus.NotDecided),
                group.Count(item => item.Status is EntrustmentDecisionDueStatus.NotScheduled
                    or EntrustmentDecisionDueStatus.DueByYearEnd
                    or EntrustmentDecisionDueStatus.Revoked),
                group.Count(item => item.Status == EntrustmentDecisionDueStatus.Missed),
                group.Count(item => item.Status is EntrustmentDecisionDueStatus.PartialPeriod
                    or EntrustmentDecisionDueStatus.NotYetAssessed
                    or EntrustmentDecisionDueStatus.AsOpportunityAllows)))
            .OrderBy(summary => summary.EpaCode, StringComparer.Ordinal)
            .ThenBy(summary => summary.EpaId)
            .ToArray();
}

/// <summary>
/// Which EPAs are due for decision in a period, per trainee at an institution, and where each decision stands: the
/// decisions-due page. (T131 slice 6)
/// </summary>
/// <remarks>
/// <para>
/// <b>Who and where.</b> An institution's trainees, so it is scoped like one (the T056 family). A global Administrator
/// must name the institution. Anyone else reads their own, whatever they name: institution B's query ignores
/// <c>InstitutionId = A</c>. The trainees are the current trainees whose active profile is at the institution
/// (<see cref="TraineeScopeResolver.ResolveAllCurrentAsync" />, T238), each kept only when the caller administers or
/// coordinates them (<see cref="TraineeScopeResolver.IsAdministeredOrCoordinatedBy" />): the reach of the roles that
/// schedule reviews, with no CommitteeMember arm. A trainee whose programme has ended owes the committee nothing, and is
/// not listed; nor is an erased trainee's pseudonym, whose profile stayed active until T258 ended it, nor anyone
/// who no longer holds Trainee, nor a trainee whose account an administrator has locked (T268). The page's Schedule
/// link is then offered only for a trainee scheduling accepts.
/// </para>
/// <para>
/// <b>A trainee first</b> (<see cref="TraineeScopeResolver.ActsAsTrainee" />, T185). A registrar who also coordinates, or
/// administers, the programme, the Administrator role included, is shown nobody's decisions here: this page names every
/// trainee's standing on every EPA, which is a peer's record. They get what a caller with nothing to see gets, null, asked
/// before any other role that would admit them.
/// </para>
/// <para>
/// <b>What is due.</b> The planner's rule, without a panel: each of the trainee's admitted curriculum items
/// (<see cref="StarCurriculum.AdmittedItems" />, scoped on <c>OwningInstitutionId</c>) that has a decision cadence, in its
/// cadence window holding the period (<see cref="QuotaWindow.For" />, read on the period's last day), when the trainee had
/// started by the period's end (<see cref="CommitteeAgendaLine.IsDueAt" />): someone who starts in semester 2 owes
/// nothing in semester 1, their annual EPAs included. No calendar is read but <see cref="AcademicPeriod" />'s, and the
/// institution's own committee review date where it has set one (<see cref="CommitteeReviewDate" />, T438).
/// </para>
/// <para>
/// <b>Where it stands</b> is <see cref="CommitteeAgendaStatus.DecisionDue" />, over the records the planner reads
/// (<see cref="DecisionWindowRecords" />), with the trainee's programme start, so a window that ends before their six
/// full months of training reads Not yet assessed, never Missed (T432), as the planner holds it back (T430). A STAR is in the window when the sitting that issued it sat for a period the
/// window holds, so a sitting held after its period ends still decides that period. A line still due or not decided at
/// another institution's panel (a review the trainee stranded when they moved) says nothing about where the decision
/// stands here; a Decided line, like a STAR, goes with the trainee.
/// </para>
/// <para>
/// <b>Schedule.</b> Each row names the panel a sitting that decides it would sit before, and the period it would sit for:
/// the period shown, ended or not (<see cref="EntrustmentDecisionDueDto.SchedulePeriodKey" />, T364, F1). Where an open
/// binding review already holds the trainee's seat before that panel for that period, the row names it instead, with the
/// panel it sits before (<see cref="EntrustmentDecisionDueDto.HoldingReviewId" />, <see cref="CommitteeReviewSeats" />,
/// T259), since scheduling another would be refused.
/// </para>
/// <para>
/// <b>The trainees</b> (T364, Q2, C2): every current trainee in reach, by surname, with a seat line for the panel their
/// rows name for Schedule, read by the same seat rule, and their open formative check-ins for
/// the period, which take no seat.
/// </para>
/// <para>
/// Reads only. "Today" is the programme's (<see cref="ProgrammeCalendar.DateOf" />) unless a test pins it.
/// </para>
/// </remarks>
/// <param name="InstitutionId">The institution to read: required of an Administrator, ignored for anyone else.</param>
/// <param name="Today">The day "missed" is judged on; the programme's today when null.</param>
public sealed record GetEntrustmentDecisionsDueQuery(
    int AcademicYear,
    int Semester,
    int? InstitutionId,
    ClaimsPrincipal Principal,
    DateOnly? Today = null) : IRequest<EntrustmentDecisionsDueDto?>;

public sealed class GetEntrustmentDecisionsDueQueryValidator : AbstractValidator<GetEntrustmentDecisionsDueQuery>
{
    public GetEntrustmentDecisionsDueQueryValidator()
    {
        RuleFor(query => query.AcademicYear).InclusiveBetween(ReviewPeriodRules.FirstYear, ReviewPeriodRules.LastYear);
        RuleFor(query => query.Semester).InclusiveBetween(1, 2).WithMessage(ReviewPeriodRules.SemesterMessage);
        RuleFor(query => query.Principal).NotNull();
    }
}

public sealed class GetEntrustmentDecisionsDueQueryHandler
    : IRequestHandler<GetEntrustmentDecisionsDueQuery, EntrustmentDecisionsDueDto?>
{
    /// <summary>The refusal a global Administrator gets for not naming an institution.</summary>
    internal const string AdministratorMustNameInstitution = "Choose the institution whose decisions due to show.";

    private readonly IApplicationDbContext _dbContext;
    private readonly IUserAdministrationService _users;

    public GetEntrustmentDecisionsDueQueryHandler(IApplicationDbContext dbContext, IUserAdministrationService users)
    {
        _dbContext = dbContext;
        _users = users;
    }

    public async Task<EntrustmentDecisionsDueDto?> Handle(
        GetEntrustmentDecisionsDueQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request.Principal);
        var principal = request.Principal;

        // The trainee rung first (T185): a registrar with an admin or coordinating role reads no peer's record here.
        if (TraineeScopeResolver.ActsAsTrainee(principal))
        {
            return null;
        }

        if (ResolveInstitution(request) is not int institutionId)
        {
            return null;
        }

        var institutionRow = await _dbContext.Set<Institution>()
            .AsNoTracking()
            .Where(institution => institution.Id == institutionId)
            .Select(institution => new { institution.Name, institution.SemesterOneReviewMonth, institution.SemesterOneReviewDay })
            .FirstOrDefaultAsync(cancellationToken);

        if (institutionRow is null)
        {
            return null;
        }

        var institutionName = institutionRow.Name;

        // The institution's own committee review date (T438): the sitting each window's six months and its close are read
        // against; null reads the semester's own end, as before.
        var reviewDate = CommitteeReviewDate.From(institutionRow.SemesterOneReviewMonth, institutionRow.SemesterOneReviewDay);

        var period = new AcademicPeriod(request.AcademicYear, request.Semester);
        var today = request.Today ?? ProgrammeCalendar.DateOf(DateTime.UtcNow);

        var hasEnded = period.End < today;

        var trainees = await TraineesAsync(principal, institutionId, cancellationToken);
        if (trainees.Count == 0)
        {
            return new EntrustmentDecisionsDueDto(
                institutionId, institutionName, period.Year, period.Semester, period.ToString(), [], [], hasEnded)
            {
                ReviewDatesLabel = ReviewDatesLabelOf(reviewDate)
            };
        }

        var traineeIds = trainees.Select(trainee => trainee.UserId).ToArray();

        var itemsByCurriculum = new Dictionary<int, IReadOnlyList<DueItem>>();
        foreach (var curriculumId in trainees.Select(trainee => trainee.CurriculumId).Distinct())
        {
            itemsByCurriculum[curriculumId] = await StarCurriculum.AdmittedItems(_dbContext, curriculumId, institutionId)
                .Where(item => item.DecisionCadence != null)
                .Select(item => new DueItem(
                    item.EpaId,
                    item.Epa.Code,
                    item.Epa.Title,
                    item.DecisionCadence!.Value,
                    item.DecisionIsOpportunistic))
                .ToListAsync(cancellationToken);
        }

        // Every window of the period lies in its academic year, a semester's or the whole year's, so the year bounds both.
        var records = await DecisionWindowRecords.LoadAsync(_dbContext, traineeIds, period.Year, cancellationToken);

        var panels = await _dbContext.Set<DecisionPanel>()
            .AsNoTracking()
            .Where(panel => panel.InstitutionId == institutionId)
            .ToListAsync(cancellationToken);

        // The open binding reviews that hold a seat before the institution's panels for the period shown, the scheduling
        // handler's predicate (CommitteeReviewSeats): one query, matched in memory. Every Schedule link names this period
        // (T364, F1), so no other period's seat is asked about.
        var openReviews = (await _dbContext.Set<CommitteeReview>()
                .AsNoTracking()
                .OpenBinding()
                .Where(review => traineeIds.Contains(review.TraineeUserId) &&
                                 review.Panel.InstitutionId == institutionId &&
                                 review.AcademicYear == period.Year &&
                                 review.Semester == period.Semester)
                .Select(review => new OpenSeatReview(
                    review.Id,
                    review.TraineeUserId,
                    review.Panel.Name,
                    review.ReviewType,
                    review.ScheduledOn))
                .ToListAsync(cancellationToken))
            .ToLookup(review => review.TraineeUserId, StringComparer.Ordinal);

        // The open formative check-ins for the period: they take no seat, and the trainee line names them (T364, C2).
        var checkIns = (await _dbContext.Set<CommitteeReview>()
                .AsNoTracking()
                .Where(review => review.IsFormative &&
                                 CommitteeReview.OpenStates.Contains(review.State) &&
                                 traineeIds.Contains(review.TraineeUserId) &&
                                 review.Panel.InstitutionId == institutionId &&
                                 review.AcademicYear == period.Year &&
                                 review.Semester == period.Semester)
                .Select(review => new { review.Id, review.TraineeUserId })
                .ToListAsync(cancellationToken))
            .ToLookup(review => review.TraineeUserId, review => review.Id, StringComparer.Ordinal);

        var names = await UserDisplayNames.ResolveAsync(_users, traineeIds, cancellationToken);
        // The surname every list of the programme's registrars sorts by (T298; T364, S4).
        var contacts = await _users.GetContactsAsync(traineeIds, cancellationToken);

        var rows = new List<EntrustmentDecisionDueDto>();
        foreach (var trainee in trainees)
        {
            foreach (var item in itemsByCurriculum[trainee.CurriculumId])
            {
                var window = QuotaWindow.For(item.Cadence, period.End, trainee.ProgrammeStart);
                if (!CommitteeAgendaLine.IsDueAt(window, period))
                {
                    continue;
                }

                rows.Add(Row(
                    principal,
                    trainee,
                    names.NameOf(trainee.UserId),
                    item,
                    window,
                    period,
                    today,
                    records,
                    records.LinesIn(trainee.UserId, item.EpaId, window)
                        .Where(line => line.State == CommitteeAgendaLineState.Decided || line.PanelInstitutionId == institutionId)
                        .ToArray(),
                    panels,
                    openReviews[trainee.UserId],
                    reviewDate));
            }
        }

        var traineeLines = trainees
            .Select(trainee => new DecisionsDueTraineeDto(
                trainee.UserId,
                names.NameOf(trainee.UserId),
                SeatLines(rows.Where(row => string.Equals(row.TraineeUserId, trainee.UserId, StringComparison.Ordinal)), panels, openReviews[trainee.UserId]),
                checkIns[trainee.UserId].Order().Select(id => new DecisionsDueCheckInDto(id, MayOpen: false)).ToArray()))
            .ToList();

        (rows, traineeLines) = await LinkReviewsAsync(principal, rows, traineeLines, cancellationToken);

        return new EntrustmentDecisionsDueDto(
            institutionId,
            institutionName,
            period.Year,
            period.Semester,
            period.ToString(),
            rows
                .OrderBy(_ => 0)
                .ThenBySurname(row => row.TraineeUserId, contacts)
                .ThenBy(row => row.EpaCode, StringComparer.Ordinal)
                .ThenBy(row => row.EpaId)
                .ToArray(),
            traineeLines
                .OrderBy(_ => 0)
                .ThenBySurname(trainee => trainee.UserId, contacts)
                .ToArray(),
            hasEnded)
        {
            ReviewDatesLabel = ReviewDatesLabelOf(reviewDate)
        };
    }

    /// <summary>"15 May and 15 November" (T438), or null when the institution has set no review date.</summary>
    internal static string? ReviewDatesLabelOf(CommitteeReviewDate? reviewDate)
        => reviewDate is { } date ? $"{date.SemesterOneLabel} and {date.SemesterTwoLabel}" : null;

    /// <summary>
    /// The trainee line's seat (T364, C2): the panel the trainee's rows name for Schedule, which the caller may schedule
    /// before, with the open binding review holding the trainee's seat at the institution for the period, the rule the rows
    /// and the scheduling handler read (<see cref="CommitteeReviewSeats" />). One committee decides every EPA (T431), so a
    /// trainee has one seat.
    /// </summary>
    private static IReadOnlyList<DecisionsDueSeatLineDto> SeatLines(
        IEnumerable<EntrustmentDecisionDueDto> rows,
        IReadOnlyList<DecisionPanel> panels,
        IEnumerable<OpenSeatReview> openReviews)
    {
        var holding = openReviews.MinBy(review => review.Id);
        var panelIds = rows.Select(row => row.SchedulePanelId).OfType<int>().ToHashSet();

        return panels
            .Where(panel => panelIds.Contains(panel.Id))
            .OrderBy(panel => panel.Id)
            .Take(1)
            .Select(panel =>
            {
                return new DecisionsDueSeatLineDto(
                    panel.Id,
                    panel.Name,
                    holding?.Id,
                    holding is null ? null : CommitteeDecisionWording.ReviewTypeShortLabel(holding.ReviewType),
                    holding?.PanelName,
                    holding?.ScheduledOn,
                    MayOpenHoldingReview: false);
            })
            .ToArray();
    }

    /// <summary>The institution to read, or null when the caller may read none.</summary>
    private static int? ResolveInstitution(GetEntrustmentDecisionsDueQuery request)
    {
        var principal = request.Principal;

        if (principal.IsAdministrator())
        {
            return request.InstitutionId ?? throw new CommitteeRefusedException(AdministratorMustNameInstitution);
        }

        // Their own institution, whatever they named. Who among its trainees they see is TraineesAsync's question.
        return principal.GetInstitutionId();
    }

    /// <summary>
    /// The current trainees at the institution (T238), each kept only if the caller administers or coordinates them; a
    /// global Administrator keeps every one.
    /// </summary>
    private async Task<IReadOnlyList<DueTrainee>> TraineesAsync(
        ClaimsPrincipal principal,
        int institutionId,
        CancellationToken cancellationToken)
    {
        // Current trainees only, by the rule scheduling resolves its trainee by, so every Schedule link this page offers
        // is one the handler accepts, and a profile that outlived its trainee is not listed (T238).
        var scopes = await TraineeScopeResolver.ResolveAllCurrentAsync(_dbContext, _users, institutionId, cancellationToken);
        var inScope = scopes
            .Where(pair => principal.IsAdministrator() || TraineeScopeResolver.IsAdministeredOrCoordinatedBy(pair.Value, principal))
            .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);

        if (inScope.Count == 0)
        {
            return [];
        }

        var userIds = inScope.Keys.ToArray();

        // ActiveProfiles is PreferredProfiles narrowed to the active one, and a trainee holds at most one: the profile, and so
        // the programme start, the agenda planner reads (AgendaPlanner.LoadContextAsync), so the six months this page
        // reads (T432) are the ones a sitting holds back by (T430).
        var profiles = await TraineeScopeResolver.ActiveProfiles(_dbContext)
            .AsNoTracking()
            .Where(profile => profile.InstitutionId == institutionId && userIds.Contains(profile.UserId))
            .Select(profile => new { profile.UserId, profile.CurriculumId, profile.ProgrammeStartDate })
            .ToListAsync(cancellationToken);

        return profiles
            .Select(profile => new DueTrainee(profile.UserId, inScope[profile.UserId], profile.CurriculumId, profile.ProgrammeStartDate))
            .ToArray();
    }

    private static EntrustmentDecisionDueDto Row(
        ClaimsPrincipal principal,
        DueTrainee trainee,
        string traineeName,
        DueItem item,
        QuotaWindow window,
        AcademicPeriod period,
        DateOnly today,
        DecisionWindowRecords records,
        IReadOnlyList<RecordedAgendaLine> lines,
        IReadOnlyList<DecisionPanel> panels,
        IEnumerable<OpenSeatReview> openReviews,
        CommitteeReviewDate? reviewDate)
    {
        var stars = records.StarsIn(trainee.UserId, item.EpaId, window)
            .Select(star => (Star: star, Standing: records.Standing(star, window)))
            .ToArray();
        var standings = lines.Select(line => (Line: line, Standing: records.Standing(line, window))).ToArray();

        var status = CommitteeAgendaStatus.DecisionDue(
            standings.Select(line => line.Standing),
            stars.Select(star => star.Standing),
            item.IsOpportunistic,
            window,
            period,
            trainee.ProgrammeStart,
            today,
            reviewDate);

        var (reviewId, starId) = ReferenceOf(status, stars, standings, CommitteeAgendaStatus.ClosesOn(window, reviewDate), today);
        DateOnly? sixMonthsEndOn = status == EntrustmentDecisionDueStatus.NotYetAssessed
            ? TrainingMonths.SixFullMonthsEndOn(trainee.ProgrammeStart)
            : null;

        // The panel the Schedule link fills in: one eligible for this trainee, and only when the scheduling rule would accept
        // the caller putting the trainee before it (picker = gate).
        var schedulePanel = panels
            .Where(panel => DecisionRouting.IsEligible(panel, trainee.Scope))
            .OrderBy(panel => panel.Scope == DecisionPanelScope.Speciality ? 0 : 1)
            .ThenBy(panel => panel.Id)
            .FirstOrDefault(panel => CommitteeTraineeScope.MayScheduleFor(principal, panel, trainee.Scope));

        // The row's own period, ended or not (T364, F1): the only sitting that clears what it missed. The open reviews read
        // are this period's.
        var schedulePeriod = period;

        // One open binding review per trainee, period and institution: where one holds the seat, Schedule would be refused.
        var holding = schedulePanel is null ? null : openReviews.MinBy(review => review.Id);

        return new EntrustmentDecisionDueDto(
            trainee.UserId,
            traineeName,
            item.EpaId,
            item.Code,
            item.Title,
            CommitteeAgendaLine.WindowLabelOf(window.AcademicYear, DecisionWindowRecords.WindowSemesterOf(window)),
            status,
            reviewId,
            MayOpenReview: false,
            starId,
            schedulePanel?.Id,
            schedulePanel?.Name,
            CommitteeReviewPeriods.KeyOf(schedulePeriod.Year, schedulePeriod.Semester),
            schedulePeriod.ToString(),
            holding?.Id,
            MayOpenHoldingReview: false,
            ReviewPanelName: null,
            HoldingPanelName: holding?.PanelName,
            SixMonthsEndOn: sixMonthsEndOn,
            SixMonthsHaveEnded: sixMonthsEndOn is { } endOn && today > endOn,
            ReviewOn: sixMonthsEndOn is null ? null : CommitteeReviewDate.ReviewOn(reviewDate, window.Semesters[^1]));
    }

    /// <summary>
    /// The review a status is about, and the STAR, each the latest in sitting order: the STAR that decides the window for
    /// Decided, the one it lost for Revoked; the open review holding it for Scheduled; the review that left it not decided
    /// for NotDecided, read by the status's own predicate (<see cref="CommitteeAgendaStatus.CountsAsNotDecided" />), so an
    /// optional sitting's Not decided that does not count is never the one named (T361, review R3). Nothing otherwise.
    /// </summary>
    private static (int? ReviewId, int? StarId) ReferenceOf(
        EntrustmentDecisionDueStatus status,
        IReadOnlyList<(DecisionWindowStar Star, StarStanding Standing)> stars,
        IReadOnlyList<(RecordedAgendaLine Line, AgendaLineStanding Standing)> lines,
        DateOnly windowEnd,
        DateOnly today)
    {
        switch (status)
        {
            case EntrustmentDecisionDueStatus.Decided:
                var deciding = stars.Where(star => star.Standing.Decides).Select(star => star.Star).MaxBy(star => star.Sitting.Key);
                return deciding is not null
                    ? (deciding.Sitting.ReviewId, deciding.Id)
                    : (Latest(lines.Where(line => line.Standing.Decides)), null);
            case EntrustmentDecisionDueStatus.Revoked:
                var lapsed = stars.Where(star => !star.Standing.Decides).Select(star => star.Star).MaxBy(star => star.Sitting.Key);
                return lapsed is not null
                    ? (lapsed.Sitting.ReviewId, lapsed.Id)
                    : (Latest(lines.Where(line => line.Standing.Lapsed)), null);
            case EntrustmentDecisionDueStatus.Scheduled:
                return (Latest(lines.Where(line =>
                    line.Standing.State == CommitteeAgendaLineState.Due && IsOpen(line.Standing.Review))), null);
            case EntrustmentDecisionDueStatus.NotDecided:
                return (Latest(lines.Where(line =>
                    CommitteeAgendaStatus.CountsAsNotDecided(line.Standing, windowEnd, today))), null);
            default:
                return (null, null);
        }
    }

    private static int? Latest(IEnumerable<(RecordedAgendaLine Line, AgendaLineStanding Standing)> lines)
        => lines.Select(line => (CommitteeSitting?)line.Line.Sitting).MaxBy(sitting => sitting?.Key)?.ReviewId;

    private static bool IsOpen(CommitteeReviewState state)
        => state is CommitteeReviewState.Scheduled or CommitteeReviewState.InProgress or CommitteeReviewState.Decided;

    /// <summary>
    /// Says, row by row and line by line, whether the caller may open the reviews each names, the one a status is about,
    /// the one holding its seat, and the trainee lines' holding reviews and check-ins (T364): the review's own read ladder,
    /// in its set form (<see cref="CommitteeDecisionAuthorization.ReadableReviewsAsync" />), asked of each review rather
    /// than copied, so the page links only to a review that will open. One query for every review named, one resolve of
    /// their trainees where the ladder asks where they train (a speciality administrator's, T218), and one read of who may
    /// sit on the panels of each institution where the caller holds a seat (T279). It also names the panel the status's
    /// review sits before (T259).
    /// </summary>
    private async Task<(List<EntrustmentDecisionDueDto> Rows, List<DecisionsDueTraineeDto> Trainees)> LinkReviewsAsync(
        ClaimsPrincipal principal,
        List<EntrustmentDecisionDueDto> rows,
        List<DecisionsDueTraineeDto> trainees,
        CancellationToken cancellationToken)
    {
        var reviewIds = rows.Select(row => row.ReviewId)
            .Concat(rows.Select(row => row.HoldingReviewId))
            .Concat(trainees.SelectMany(trainee => trainee.SeatLines).Select(line => line.HoldingReviewId))
            .Concat(trainees.SelectMany(trainee => trainee.CheckIns).Select(checkIn => (int?)checkIn.ReviewId))
            .OfType<int>()
            .Distinct()
            .ToArray();
        if (reviewIds.Length == 0)
        {
            return (rows, trainees);
        }

        var reviews = await _dbContext.Set<CommitteeReview>()
            .AsNoTracking()
            .Include(review => review.Panel)
                .ThenInclude(panel => panel.Members)
            .Where(review => reviewIds.Contains(review.Id))
            .ToListAsync(cancellationToken);

        var panelNames = reviews.ToDictionary(review => review.Id, review => review.Panel.Name);
        var readable = (await CommitteeDecisionAuthorization.ReadableReviewsAsync(
                _dbContext, _users, principal, reviews, cancellationToken))
            .Select(review => review.Id)
            .ToHashSet();

        var linkedRows = rows
            .Select(row => row with
            {
                MayOpenReview = row.ReviewId is int id && readable.Contains(id),
                MayOpenHoldingReview = row.HoldingReviewId is int holdingId && readable.Contains(holdingId),
                ReviewPanelName = row.ReviewId is int named && panelNames.TryGetValue(named, out var panelName) ? panelName : null
            })
            .ToList();

        var linkedTrainees = trainees
            .Select(trainee => trainee with
            {
                SeatLines = trainee.SeatLines
                    .Select(line => line with
                    {
                        MayOpenHoldingReview = line.HoldingReviewId is int holdingId && readable.Contains(holdingId)
                    })
                    .ToArray(),
                CheckIns = trainee.CheckIns
                    .Select(checkIn => checkIn with { MayOpen = readable.Contains(checkIn.ReviewId) })
                    .ToArray()
            })
            .ToList();

        return (linkedRows, linkedTrainees);
    }

    private sealed record DueTrainee(string UserId, TraineeScope Scope, int CurriculumId, DateOnly ProgrammeStart);

    private sealed record DueItem(
        int EpaId,
        string Code,
        string Title,
        QuotaPeriod Cadence,
        bool IsOpportunistic);

    /// <summary>
    /// An open binding review of a trainee before one of the institution's panels for the period, the seat it holds, and
    /// what the trainee line says of it (T364, C2).
    /// </summary>
    private sealed record OpenSeatReview(
        int Id,
        string TraineeUserId,
        string PanelName,
        CommitteeReviewType ReviewType,
        DateOnly ScheduledOn);
}
