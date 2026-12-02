using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Activities.Queries;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.Programme;
using Wombat.Domain.Activities;

namespace Wombat.Application.Features.Activities.Commands.ReassignActivity;

/// <summary>Whose reassignment it is (T359, T412; CUSTOMIZATION.md § Reassigning a waiting request).</summary>
public enum ReassignAs
{
    /// <summary>Programme staff, as one of <see cref="ProgrammeScope.WaitingRoles" />, within that role's scope (T359).</summary>
    Staff,

    /// <summary>The activity's author, only while the person named can no longer be named (T412).</summary>
    Author
}

/// <summary>What became of a reassignment.</summary>
public enum ReassignOutcome
{
    /// <summary>The request is now with the new person; the history records it and they are mailed.</summary>
    Reassigned,

    /// <summary>
    /// Refused in words (<see cref="ReassignActivityResult.Refusal" />): the new person cannot be named (NomineeGate's
    /// sentence), is the one already named, or the author's assessor can still be named.
    /// </summary>
    Refused,

    /// <summary>The request moved or was saved since the page read it: nothing changed.</summary>
    MovedMeanwhile,

    /// <summary>No such request, one out of the caller's reach, or one that waits on no single named person.</summary>
    NotFound
}

/// <summary>A reassignment's answer, and the words the page needs to say so.</summary>
/// <param name="Refusal">The sentence for <see cref="ReassignOutcome.Refused" />; null otherwise.</param>
/// <param name="FromName">Who had it, by name.</param>
/// <param name="ToName">Who has it now, by name; for a refusal, whom the caller chose.</param>
public sealed record ReassignActivityResult(
    ReassignOutcome Outcome,
    string? Refusal = null,
    string? FromName = null,
    string? ToName = null)
{
    public static ReassignActivityResult NotFound { get; } = new(ReassignOutcome.NotFound);

    public static ReassignActivityResult MovedMeanwhile { get; } = new(ReassignOutcome.MovedMeanwhile);
}

/// <summary>
/// The picker a reassignment offers (T359, T412): the people who may be named in place of the one named now, by
/// <c>NomineeDirectory</c>'s rule, less that person.
/// </summary>
/// <param name="FieldLabel">The nominee field's label in the pinned schema, "Assessor": the picker's label.</param>
/// <param name="CurrentUserId">The person named now.</param>
/// <param name="CurrentName">Their name, or the directory's "Someone" for an erased account.</param>
/// <param name="CurrentCanBeNamed">Whether the person named now could still be named (false: erased, locked, moved, no role).</param>
/// <param name="Options">Whom the caller may choose, by surname.</param>
/// <param name="State">The state read, which the command carries back.</param>
/// <param name="UpdatedOn">The last write read, which the command carries back.</param>
public sealed record ReassignOptionsDto(
    int ActivityId,
    string FieldLabel,
    string CurrentUserId,
    string CurrentName,
    bool CurrentCanBeNamed,
    IReadOnlyList<ActivityCatalogueOption> Options,
    string State,
    DateTime UpdatedOn);

/// <summary>What <see cref="IActivityService.ReassignAsync" /> is asked to do, once the caller's reach is settled.</summary>
public sealed record ReassignActivityInput(
    int ActivityId,
    ReassignAs As,
    string NewNomineeUserId,
    string? Note,
    string ExpectedState,
    DateTime ExpectedUpdatedOn,
    ClaimsPrincipal Principal);

/// <summary>
/// Hands a request waiting on one named person to another (T359, T412). <paramref name="ActingRole" /> null is the
/// author's own re-nomination; otherwise the staff role sent as, which must be one of
/// <see cref="ProgrammeScope.WaitingRoles" />, and whose scope must reach the request.
/// </summary>
public sealed record ReassignActivityCommand(
    ClaimsPrincipal Principal,
    string? ActingRole,
    int ActivityId,
    string NewNomineeUserId,
    string? Note,
    string ExpectedState,
    DateTime ExpectedUpdatedOn) : IRequest<ReassignActivityResult>;

/// <summary>The picker for <see cref="ReassignActivityCommand" />, under the same reach; null when the caller may not reassign it.</summary>
public sealed record GetReassignOptionsQuery(
    ClaimsPrincipal Principal,
    string? ActingRole,
    int ActivityId) : IRequest<ReassignOptionsDto?>;

public sealed class ReassignActivityCommandValidator : AbstractValidator<ReassignActivityCommand>
{
    /// <summary>The note's longest, as a move's note is kept (ActivityTransition.Note).</summary>
    public const int NoteMaxLength = 2000;

    public ReassignActivityCommandValidator()
    {
        RuleFor(command => command.Principal).NotNull();
        RuleFor(command => command.ActivityId).GreaterThan(0);
        RuleFor(command => command.NewNomineeUserId).NotEmpty();
        RuleFor(command => command.ExpectedState).NotEmpty();
        RuleFor(command => command.Note).MaximumLength(NoteMaxLength);
    }
}

/// <summary>Whether staff acting as a role reach a request: the reach of Waiting for assessors and of Send a reminder.</summary>
internal static class StaffReassignReach
{
    public static async Task<bool> ReachesAsync(
        IApplicationDbContext dbContext,
        ClaimsPrincipal principal,
        string actingRole,
        int activityId,
        CancellationToken cancellationToken)
    {
        if (!ProgrammeScope.WaitingRoles.Contains(actingRole, StringComparer.Ordinal))
        {
            return false;
        }

        var scope = await ProgrammeScope.ResolveAsync(dbContext, principal, actingRole, cancellationToken);
        var callerUserId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (scope is null || string.IsNullOrEmpty(callerUserId))
        {
            return false;
        }

        // The list's own narrowing (E4), the read rule (T101), and never the caller's own request.
        return await ProgrammeScope.Activities(dbContext.Set<Activity>().AsNoTracking(), scope)
            .WhereReadableBy(principal)
            .AnyAsync(activity => activity.Id == activityId && activity.SubjectUserId != callerUserId, cancellationToken);
    }
}

public sealed class ReassignActivityCommandHandler : IRequestHandler<ReassignActivityCommand, ReassignActivityResult>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IActivityService _activities;

    public ReassignActivityCommandHandler(IApplicationDbContext dbContext, IActivityService activities)
    {
        _dbContext = dbContext;
        _activities = activities;
    }

    public async Task<ReassignActivityResult> Handle(ReassignActivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var @as = request.ActingRole is null ? ReassignAs.Author : ReassignAs.Staff;
        if (request.ActingRole is { } role &&
            !await StaffReassignReach.ReachesAsync(_dbContext, request.Principal, role, request.ActivityId, cancellationToken))
        {
            return ReassignActivityResult.NotFound;
        }

        return await _activities.ReassignAsync(
            new ReassignActivityInput(
                request.ActivityId,
                @as,
                request.NewNomineeUserId.Trim(),
                request.Note,
                request.ExpectedState,
                request.ExpectedUpdatedOn,
                request.Principal),
            cancellationToken);
    }
}

public sealed class GetReassignOptionsQueryHandler : IRequestHandler<GetReassignOptionsQuery, ReassignOptionsDto?>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IActivityService _activities;

    public GetReassignOptionsQueryHandler(IApplicationDbContext dbContext, IActivityService activities)
    {
        _dbContext = dbContext;
        _activities = activities;
    }

    public async Task<ReassignOptionsDto?> Handle(GetReassignOptionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.ActingRole is { } role &&
            !await StaffReassignReach.ReachesAsync(_dbContext, request.Principal, role, request.ActivityId, cancellationToken))
        {
            return null;
        }

        return await _activities.GetReassignOptionsAsync(
            request.ActivityId,
            request.ActingRole is null ? ReassignAs.Author : ReassignAs.Staff,
            request.Principal,
            cancellationToken);
    }
}
