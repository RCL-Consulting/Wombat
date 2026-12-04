using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Identity;

namespace Wombat.Application.Features.Trainees;

/// <summary>One recorded interruption of training (T139), as the profile page lists it.</summary>
/// <param name="Days">The days it holds, both ends included: what it adds to the expected completion.</param>
public sealed record TraineeLeaveDto(int Id, DateOnly FromDate, DateOnly ToDate, TraineeLeaveKind Kind, int Days)
{
    /// <summary>The leave's own projection, so every reader builds it alike.</summary>
    public static TraineeLeaveDto Of(TraineeLeave leave)
    {
        ArgumentNullException.ThrowIfNull(leave);
        return new TraineeLeaveDto(leave.Id, leave.FromDate, leave.ToDate, leave.Kind, leave.Days);
    }

    /// <summary>A profile's leave in date order.</summary>
    public static IReadOnlyList<TraineeLeaveDto> ListOf(TraineeProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return profile.Leave.OrderBy(leave => leave.FromDate).Select(Of).ToList();
    }
}

/// <summary>What a leave command left: the expected completion it moved, and the profile's leave in date order.</summary>
public sealed record TraineeLeaveResult(DateOnly ExpectedCompletionDate, IReadOnlyList<TraineeLeaveDto> Leave)
{
    /// <summary>The days of leave recorded in all.</summary>
    public int LeaveDays => Leave.Sum(leave => leave.Days);
}

/// <summary>
/// Records leave that interrupts a running programme's training (T139): from one day to another, both inclusive, of one kind
/// (maternity leave, long sick leave). Its days push the expected completion out (<see cref="ProgrammeLength" />).
/// </summary>
/// <remarks>
/// <para>
/// <b>Who:</b> whoever administers trainee profiles (<see cref="TraineeAdministrationRules" />: an Administrator, or an
/// InstitutionalAdmin of the profile's institution, never one who also holds Trainee), as a profile save is. Another
/// institution's profile is refused with <see cref="UnauthorizedAccessException" /> (T056), an ended one as archived (T305).
/// </para>
/// <para>
/// <b>What:</b> refused, before anything changes, for leave that ends before it starts, starts before the programme or after
/// the training it would interrupt, or shares a day with leave already recorded (<see cref="TraineeProfile.RecordLeave" />).
/// Audited as every command is. Leave moves only the expected completion: no target, exemption or committee count reads it
/// (Proposed in T139).
/// </para>
/// </remarks>
public sealed record RecordTraineeLeaveCommand(
    int TraineeProfileId,
    DateOnly FromDate,
    DateOnly ToDate,
    TraineeLeaveKind Kind,
    ClaimsPrincipal Principal) : IRequest<TraineeLeaveResult>;

public sealed class RecordTraineeLeaveCommandValidator : AbstractValidator<RecordTraineeLeaveCommand>
{
    public RecordTraineeLeaveCommandValidator()
    {
        RuleFor(command => command.TraineeProfileId).GreaterThan(0);
        RuleFor(command => command.Kind).IsInEnum().WithMessage(TraineeLeaveWords.KindRequired);
        RuleFor(command => command.FromDate)
            .InclusiveBetween(UpdateTraineeProfileCommandValidator.EarliestDate, UpdateTraineeProfileCommandValidator.LatestDate);
        RuleFor(command => command.ToDate)
            .InclusiveBetween(UpdateTraineeProfileCommandValidator.EarliestDate, UpdateTraineeProfileCommandValidator.LatestDate);

        // T139 review (Proposed): one leave is at most two years, a bound against a mistyped year. The domain refuses it too.
        RuleFor(command => command)
            .Must(command => ProgrammeLength.LeaveDays(command.FromDate, command.ToDate) <= ProgrammeLength.MaxLeaveDays)
            .WithMessage(ProgrammeLength.TooLong)
            .OverridePropertyName(nameof(RecordTraineeLeaveCommand.ToDate));
    }
}

public sealed class RecordTraineeLeaveCommandHandler : IRequestHandler<RecordTraineeLeaveCommand, TraineeLeaveResult>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ITraineeCreditLock _traineeCreditLock;

    public RecordTraineeLeaveCommandHandler(IApplicationDbContext dbContext, ITraineeCreditLock traineeCreditLock)
    {
        _dbContext = dbContext;
        _traineeCreditLock = traineeCreditLock;
    }

    public async Task<TraineeLeaveResult> Handle(RecordTraineeLeaveCommand request, CancellationToken cancellationToken)
    {
        // Asked before the hold, so a caller who may not administer trainees waits on nothing (T290).
        TraineeAdministrationRules.DemandTraineeAdministration(request.Principal);

        // T139 review: the profile save's hold (T304), taken before the profile is read and committed with the save, so a
        // leave and a change of start, or two leaves, serialise: each judges the leave the other committed.
        await using var hold = await _traineeCreditLock.HoldForMoveAsync(request.TraineeProfileId, cancellationToken);
        var profile = await TraineeLeaveAccess.ProfileAsync(_dbContext, request.TraineeProfileId, request.Principal, cancellationToken);

        profile.RecordLeave(request.FromDate, request.ToDate, request.Kind);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await hold.CommitAsync(cancellationToken);

        return new TraineeLeaveResult(profile.ExpectedCompletionDate, TraineeLeaveDto.ListOf(profile));
    }
}

/// <summary>
/// Removes recorded leave from a running programme (T139), bringing the expected completion back by its days: a mistake
/// corrected, or leave that was planned and not taken. The same callers and refusals as
/// <see cref="RecordTraineeLeaveCommand" />, and one more: a later leave that would then start after the training it
/// interrupts (<see cref="TraineeProfile.RemoveLeave" />).
/// </summary>
public sealed record RemoveTraineeLeaveCommand(int TraineeProfileId, int LeaveId, ClaimsPrincipal Principal)
    : IRequest<TraineeLeaveResult>;

public sealed class RemoveTraineeLeaveCommandValidator : AbstractValidator<RemoveTraineeLeaveCommand>
{
    public RemoveTraineeLeaveCommandValidator()
    {
        RuleFor(command => command.TraineeProfileId).GreaterThan(0);
        RuleFor(command => command.LeaveId).GreaterThan(0);
    }
}

public sealed class RemoveTraineeLeaveCommandHandler : IRequestHandler<RemoveTraineeLeaveCommand, TraineeLeaveResult>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ITraineeCreditLock _traineeCreditLock;

    public RemoveTraineeLeaveCommandHandler(IApplicationDbContext dbContext, ITraineeCreditLock traineeCreditLock)
    {
        _dbContext = dbContext;
        _traineeCreditLock = traineeCreditLock;
    }

    public async Task<TraineeLeaveResult> Handle(RemoveTraineeLeaveCommand request, CancellationToken cancellationToken)
    {
        // Asked before the hold, so a caller who may not administer trainees waits on nothing (T290).
        TraineeAdministrationRules.DemandTraineeAdministration(request.Principal);

        // T139 review: the profile save's hold (T304), taken before the profile is read and committed with the save, so a
        // leave and a change of start, or two leaves, serialise: each judges the leave the other committed.
        await using var hold = await _traineeCreditLock.HoldForMoveAsync(request.TraineeProfileId, cancellationToken);
        var profile = await TraineeLeaveAccess.ProfileAsync(_dbContext, request.TraineeProfileId, request.Principal, cancellationToken);

        profile.RemoveLeave(request.LeaveId);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await hold.CommitAsync(cancellationToken);

        return new TraineeLeaveResult(profile.ExpectedCompletionDate, TraineeLeaveDto.ListOf(profile));
    }
}

/// <summary>The leave commands' shared read: the caller first, then the profile with its leave, in the caller's scope.</summary>
internal static class TraineeLeaveAccess
{
    public static async Task<TraineeProfile> ProfileAsync(
        IApplicationDbContext dbContext,
        int profileId,
        ClaimsPrincipal principal,
        CancellationToken cancellationToken)
    {
        // Asked before anything is looked up (T290), as every Trainees command asks it.
        TraineeAdministrationRules.DemandTraineeAdministration(principal);

        var profile = await dbContext.Set<TraineeProfile>()
            .Include(entity => entity.Leave)
            .SingleOrDefaultAsync(entity => entity.Id == profileId, cancellationToken)
            ?? throw new InvalidOperationException("The trainee profile could not be found.");

        if (!principal.CanAccessInstitution(profile.InstitutionId))
        {
            throw new UnauthorizedAccessException("You do not have permission to change this trainee profile.");
        }

        if (profile.IsEnded)
        {
            throw new TraineeProfileRefusedException(UpdateTraineeProfileCommandHandler.Archived(profile.EndedOn));
        }

        return profile;
    }
}

/// <summary>The leave's words the command and the page share (T139).</summary>
public static class TraineeLeaveWords
{
    public const string KindRequired = "Choose the kind of leave.";

    /// <summary>The kind as a list names it, capitalised: "Maternity leave", "Long sick leave".</summary>
    public static string KindLabel(TraineeLeaveKind kind)
    {
        var words = ProgrammeLength.KindWords(kind);
        return char.ToUpperInvariant(words[0]) + words[1..];
    }
}
