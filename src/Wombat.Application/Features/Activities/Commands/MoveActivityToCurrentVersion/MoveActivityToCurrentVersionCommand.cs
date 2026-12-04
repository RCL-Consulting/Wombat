using System.Security.Claims;
using FluentValidation;
using MediatR;
using Wombat.Application.Features.Activities.Services;

namespace Wombat.Application.Features.Activities.Commands.MoveActivityToCurrentVersion;

/// <summary>What became of a move to the current version of the form (T171, D64).</summary>
public enum MoveToCurrentVersionOutcome
{
    /// <summary>The activity is now on its type's current version; the audit log records both versions and the actor.</summary>
    Moved,

    /// <summary>Refused in words (<see cref="MoveToCurrentVersionResult.Refusal" />): nothing changed.</summary>
    Refused,

    /// <summary>The activity moved or was saved since the page read it: nothing changed.</summary>
    MovedMeanwhile,

    /// <summary>No such activity, or one the caller may not read (T101: one answer for both).</summary>
    NotFound
}

/// <summary>A move's answer, and the words the page needs to say so.</summary>
/// <param name="Refusal">The sentence for <see cref="MoveToCurrentVersionOutcome.Refused" />; null otherwise.</param>
/// <param name="FromVersion">The version it was on; null for <see cref="MoveToCurrentVersionOutcome.NotFound" />.</param>
/// <param name="ToVersion">The type's current version; null for <see cref="MoveToCurrentVersionOutcome.NotFound" />.</param>
public sealed record MoveToCurrentVersionResult(
    MoveToCurrentVersionOutcome Outcome,
    string? Refusal = null,
    int? FromVersion = null,
    int? ToVersion = null)
{
    public static MoveToCurrentVersionResult NotFound { get; } = new(MoveToCurrentVersionOutcome.NotFound);

    public static MoveToCurrentVersionResult MovedMeanwhile { get; } = new(MoveToCurrentVersionOutcome.MovedMeanwhile);

    public static MoveToCurrentVersionResult Refused(string refusal, int fromVersion, int toVersion)
        => new(MoveToCurrentVersionOutcome.Refused, refusal, fromVersion, toVersion);
}

/// <summary>What <see cref="IActivityService.MoveToCurrentVersionAsync" /> is asked to do.</summary>
/// <param name="ExpectedState">The state the page read, so a move made meanwhile is not overtaken.</param>
/// <param name="ExpectedUpdatedOn">The last write the page read, for the same reason.</param>
public sealed record MoveToCurrentVersionInput(
    int ActivityId,
    string ExpectedState,
    DateTime ExpectedUpdatedOn,
    ClaimsPrincipal Principal);

/// <summary>
/// Moves an activity filed on a superseded version of its type's form onto the current one (T171, D64; D33 part 2): for
/// its author before anyone else has acted on it, or an Administrator, in a state that is not final, when the two
/// versions credit alike and the activity's data fits the current form. Every refusal is answered, not thrown.
/// </summary>
public sealed record MoveActivityToCurrentVersionCommand(
    ClaimsPrincipal Principal,
    int ActivityId,
    string ExpectedState,
    DateTime ExpectedUpdatedOn) : IRequest<MoveToCurrentVersionResult>;

public sealed class MoveActivityToCurrentVersionCommandValidator : AbstractValidator<MoveActivityToCurrentVersionCommand>
{
    public MoveActivityToCurrentVersionCommandValidator()
    {
        RuleFor(command => command.Principal).NotNull();
        RuleFor(command => command.ActivityId).GreaterThan(0);
        RuleFor(command => command.ExpectedState).NotEmpty();
    }
}

public sealed class MoveActivityToCurrentVersionCommandHandler
    : IRequestHandler<MoveActivityToCurrentVersionCommand, MoveToCurrentVersionResult>
{
    private readonly IActivityService _activities;

    public MoveActivityToCurrentVersionCommandHandler(IActivityService activities) => _activities = activities;

    public Task<MoveToCurrentVersionResult> Handle(MoveActivityToCurrentVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return _activities.MoveToCurrentVersionAsync(
            new MoveToCurrentVersionInput(request.ActivityId, request.ExpectedState, request.ExpectedUpdatedOn, request.Principal),
            cancellationToken);
    }
}
