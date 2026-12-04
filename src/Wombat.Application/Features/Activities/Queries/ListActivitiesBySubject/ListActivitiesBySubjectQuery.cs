using System.Security.Claims;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.Curricula;
using Wombat.Application.Features.Curricula.Quota;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;

namespace Wombat.Application.Features.Activities.Queries.ListActivitiesBySubject;

/// <summary>
/// One trainee's activity list, a page at a time: My activities' All activities table.
/// </summary>
/// <remarks>
/// <see cref="SubjectUserId" /> is whose list is being asked for; <see cref="Principal" /> is who is
/// asking. Both are needed: the query used to carry only the first, and since the subject id arrives
/// from the caller, anyone who could reach the handler could read any trainee's list by naming them.
/// (T101)
/// </remarks>
/// <param name="Page">The page to serve, from 1; brought within the list's pages (T342, B7).</param>
/// <param name="PageSize">Rows per page, 20 by default as the page offers; brought within 1 and <see cref="MaxPageSize" />.</param>
public sealed record ListActivitiesBySubjectQuery(
    string SubjectUserId,
    ClaimsPrincipal Principal,
    int Page = 1,
    int PageSize = ListActivitiesBySubjectQuery.DefaultPageSize)
    : IRequest<ActivityListPageDto>
{
    /// <summary>The page size My activities opens with.</summary>
    public const int DefaultPageSize = 20;

    /// <summary>The largest page served.</summary>
    public const int MaxPageSize = 100;

    /// <summary>
    /// When set, only the subject's activities stamped with this EPA and finished in their pinned workflow (T355, C10):
    /// the EPA page's "Activities on this EPA". A Declined or cancelled request is a dead end, not finished, so it is never
    /// listed; an MSF row, finished in <c>recorded</c>, is. Ordered, paged and named as without it: each name by E7 over
    /// the subject's whole list, not the filtered rows. Null: the list as My activities reads it.
    /// </summary>
    public int? EpaId { get; init; }
}

public sealed class ListActivitiesBySubjectQueryHandler : IRequestHandler<ListActivitiesBySubjectQuery, ActivityListPageDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IUserAdministrationService _users;

    public ListActivitiesBySubjectQueryHandler(IApplicationDbContext dbContext, IUserAdministrationService users)
    {
        _dbContext = dbContext;
        _users = users;
    }

    public async Task<ActivityListPageDto> Handle(ListActivitiesBySubjectQuery request, CancellationToken cancellationToken)
    {
        var readable = _dbContext.Set<Activity>()
            .AsNoTracking()
            .Where(activity => activity.SubjectUserId == request.SubjectUserId)
            // Applied to the rows rather than to the subject, so that the answer to "may I see this
            // trainee?" is decided per activity by the stamps on it. A trainee who moved institution
            // keeps their old assessments out of their new overseers' sight, which is what the stamps
            // are for. Out of scope yields an empty list, not an error: this is a list, and a refusal
            // would confirm the trainee exists. (T101)
            .WhereReadableBy(request.Principal);

        // T343. Paged in SQL, and only the page's rows are read whole. Until T343 every readable row of the subject was read,
        // with its DataJson and two correlated subqueries on its transitions, and the page cut in memory, because a name's
        // E7 collision key was counted over the rows read. The keys are counted in SQL now, over the rows' columns
        // (ActivityRowDetails.SharedKeysAsync), so nothing but the page needs the data.
        var pageSize = Math.Clamp(request.PageSize, 1, ListActivitiesBySubjectQuery.MaxPageSize);
        IQueryable<Activity> pageSource;
        int total;
        int page;
        if (request.EpaId is int epaId)
        {
            // T355 (C10): that EPA's finished activities, by each pin's workflow (D44, ActivityCompletion), never a state's
            // key: a Declined or cancelled request is a dead end and is left out; a recorded MSF row is finished and kept.
            // What "finished" means is the PINNED workflow's terminal states, which SQL cannot read, so this branch pages
            // what SQL can and no more: SQL narrows to the EPA and reads four narrow columns of each of its rows (no data,
            // no transitions); the pins decide each row here; the page is cut from the survivors' ids, in the list's order;
            // and only the page's rows are read whole below. One EPA's rows, not the subject's whole list.
            var candidates = await Ordered(readable.Where(activity => activity.EpaId == epaId))
                .Select(activity => new { activity.Id, activity.ActivityTypeId, activity.SchemaVersion, activity.CurrentState })
                .ToListAsync(cancellationToken);
            var finished = await ActivityCompletion.LoadFinishedStatesAsync(
                _dbContext, candidates.Select(row => (row.ActivityTypeId, row.SchemaVersion)), cancellationToken);
            var finishedIds = candidates
                .Where(row => finished[(row.ActivityTypeId, row.SchemaVersion)].Contains(row.CurrentState))
                .Select(row => row.Id)
                .ToList();

            total = finishedIds.Count;
            page = PageWithin(request.Page, total, pageSize);
            var pageIds = finishedIds.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            pageSource = readable.Where(activity => pageIds.Contains(activity.Id));
        }
        else
        {
            total = await readable.CountAsync(cancellationToken);
            page = PageWithin(request.Page, total, pageSize);
            pageSource = Ordered(readable).Skip((page - 1) * pageSize).Take(pageSize);
        }

        // T137. The EPA comes from the stamped column, joined LEFT: an activity about no EPA is still listed. Before
        // the stamp existed the EPA lived only inside DataJson, so a released MSF campaign covering eight EPAs listed
        // as eight identical rows. An EPA that is not in force now is marked on the row (T231). The credit column is
        // T106 item 14: the latest transition that evaluated credit.
        // In the list's order (Ordered): the encounter date, the column the list shows in place of the audit clock.
        // T342 (B7): with the data, the creator and the newest move, which say who has each row now, whom it names and
        // whether it came back: for the page's rows only (T343).
        var rows = await (
                from activity in pageSource
                join epa in _dbContext.Set<Epa>() on activity.EpaId equals (int?)epa.Id into epas
                from epa in epas.DefaultIfEmpty()
                orderby activity.ObservedOn descending, activity.UpdatedOn descending, activity.Id descending
                select new
                {
                    activity.Id,
                    activity.ActivityTypeId,
                    activity.SchemaVersion,
                    TypeKey = activity.ActivityType.Key,
                    TypeName = activity.ActivityType.Name,
                    activity.SubjectUserId,
                    activity.CreatedByUserId,
                    activity.CurrentState,
                    activity.CreatedOn,
                    activity.UpdatedOn,
                    activity.EpaId,
                    EpaCode = epa == null ? null : epa.Code,
                    EpaTitle = epa == null ? null : epa.Title,
                    // T231. In force now, by the rule the activity's own picker labels by (EpaOptionLabel).
                    EpaInForce = epa == null ? null : (bool?)epa.IsActive,
                    activity.ObservedOn,
                    ObservedOnDeclared = activity.ObservedOnSource == ObservationDateSource.Declared,
                    activity.DataJson,
                    // Null when no transition evaluated credit, which is the honest answer for an activity still in
                    // flight and for a type that credits nothing by design (T108).
                    CreditedItemCount = activity.Transitions
                        .Where(transition => transition.CreditedItemCount != null)
                        .OrderByDescending(transition => transition.OccurredOn)
                        .ThenByDescending(transition => transition.Id)
                        .Select(transition => transition.CreditedItemCount)
                        .FirstOrDefault(),
                    // The newest move, by the order the credit column reads: when it entered its state, and whether that
                    // was a return (T342, B6).
                    LastMove = activity.Transitions
                        .Where(transition => transition.TransitionKey != Workflow.DraftSaveTransitionKey)
                        .OrderByDescending(transition => transition.OccurredOn)
                        .ThenByDescending(transition => transition.Id)
                        .Select(transition => new
                        {
                            transition.FromState,
                            transition.ToState,
                            transition.ActorUserId,
                            transition.OccurredOn,
                            transition.Note,
                            transition.TransitionKey
                        })
                        .FirstOrDefault()
                })
            .ToListAsync(cancellationToken);

        // T436: an ended programme's record names each EPA as the programme left it; a running one reads the EPA as it is.
        var epaNames = await ProgrammeItems.EndedEpaNamesAsync(_dbContext, request.SubjectUserId, cancellationToken);
        if (epaNames.Count > 0)
        {
            rows = rows
                .Select(row =>
                {
                    if (row.EpaCode is null)
                    {
                        return row;
                    }

                    var (code, title) = epaNames.NameOf(row.EpaId, row.EpaCode, row.EpaTitle ?? string.Empty);
                    return row with { EpaCode = code, EpaTitle = title };
                })
                .ToList();
        }

        var pageFacts = rows
            .Select(row => new ActivityRowFacts(
                row.Id,
                row.ActivityTypeId,
                row.SchemaVersion,
                row.TypeName,
                row.SubjectUserId,
                row.CreatedByUserId,
                row.CurrentState,
                row.EpaId,
                row.EpaCode,
                row.ObservedOn,
                row.ObservedOnDeclared,
                row.DataJson,
                row.LastMove is { } last
                    ? new ActivityLastMove(
                        last.FromState, last.ToState, last.ActorUserId, last.OccurredOn, last.Note, last.TransitionKey)
                    : null))
            .ToList();

        // E7: the keys more than one of the subject's readable activities share, counted in SQL over the whole list, not
        // the page, and not the EPA filter either: a row reads the same on the EPA page as on My activities (T355, C10).
        var shared = await ActivityRowDetails.SharedKeysAsync(readable, pageFacts, cancellationToken);

        // T220: each state in the words of the workflow the activity is pinned to, read once per pin; T342: with the pinned
        // form, whose EPA and date fields decide the name's segments (E9).
        var forms = await PinnedForms.LoadAsync(
            _dbContext, pageFacts.Select(fact => (fact.ActivityTypeId, fact.SchemaVersion)), cancellationToken);
        var (details, _) = await ActivityRowDetails.ResolveAsync(
            pageFacts,
            fact => forms[(fact.ActivityTypeId, fact.SchemaVersion)],
            fact => shared.Contains(fact.CollisionKey),
            request.Principal,
            _users,
            cancellationToken);

        // The EPA pages that open for the caller, on their own list only: the Credit cell links there and nowhere else
        // (T355, build review G4).
        var callerId = request.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var epaPages = string.Equals(callerId, request.SubjectUserId, StringComparison.Ordinal)
            ? await TraineeQuotaProgressReader.EpasWithAPageAsync(_dbContext, request.SubjectUserId, cancellationToken)
            : new HashSet<int>();

        // T379 (flow 13, R3-R07; S18): on the caller's own list, the last day of their programme once it has ended, and
        // which rows were observed after it and so count towards nothing (T281). The programme is the preferred profile
        // (TraineeScopeResolver.PreferredProfiles), the one credit and the record read: a running one, a re-admission
        // included, ends nothing. Never read for someone else's list, whose subject's end is not the caller's to learn.
        var endedOn = string.Equals(callerId, request.SubjectUserId, StringComparison.Ordinal)
            ? await TraineeScopeResolver.PreferredProfiles(_dbContext)
                .AsNoTracking()
                .Where(profile => profile.UserId == request.SubjectUserId && !profile.IsActive)
                .Select(profile => profile.CompletedOn ?? profile.DeactivatedOn)
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        var byId = rows.ToDictionary(row => row.Id);
        var items = pageFacts
            .Select(fact =>
            {
                var row = byId[fact.Id];
                var detail = details[fact.Id];
                return new ActivitySummaryDto(
                    row.Id,
                    row.ActivityTypeId,
                    row.TypeKey,
                    row.TypeName,
                    row.SubjectUserId,
                    row.CurrentState,
                    PinnedWorkflows.StateLabel(forms[(row.ActivityTypeId, row.SchemaVersion)].Workflow, row.CurrentState),
                    row.CreatedOn,
                    row.UpdatedOn,
                    row.EpaId,
                    row.EpaCode,
                    row.EpaTitle,
                    row.EpaInForce,
                    row.ObservedOn,
                    row.ObservedOnDeclared,
                    row.CreditedItemCount)
                {
                    Holder = detail.Holder,
                    NomineeName = detail.NomineeName,
                    Returned = detail.Returned,
                    DisplayName = detail.DisplayName,
                    DisplayNameHasNominee = detail.DisplayNameHasNominee,
                    Shape = detail.Shape,
                    AuthorMoveKey = detail.AuthorMoveKey,
                    AuthorMoveFinishes = detail.AuthorMoveFinishes,
                    EpaPageOpens = row.EpaId is int rowEpaId && epaPages.Contains(rowEpaId),
                    // T382: only a row with an encounter date says it was observed after the last day. An undated one's
                    // ObservedOn is the day it was created, which the row does not show ("no date").
                    ObservedAfterEnd = row.ObservedOnDeclared && TraineeProfile.IsAfterEnd(endedOn, row.ObservedOn)
                };
            })
            .ToList();

        return new ActivityListPageDto(items, page, pageSize, total) { SubjectEndedOn = endedOn };
    }

    /// <summary>
    /// The list's order: the encounter date, newest first, so an encounter filed late sits at its own date rather than at
    /// the top of a list that would then look unsorted; ties by the most recently updated, then the id, so it is total.
    /// </summary>
    private static IQueryable<Activity> Ordered(IQueryable<Activity> activities)
        => activities
            .OrderByDescending(activity => activity.ObservedOn)
            .ThenByDescending(activity => activity.UpdatedOn)
            .ThenByDescending(activity => activity.Id);

    /// <summary>The page asked for, brought within the list's pages; an empty list has one (T342, B7).</summary>
    private static int PageWithin(int requested, int total, int pageSize)
        => Math.Clamp(requested, 1, Math.Max(1, (total + pageSize - 1) / pageSize));
}
