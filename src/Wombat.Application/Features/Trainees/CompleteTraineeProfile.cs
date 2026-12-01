using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.Curricula;
using Wombat.Application.Features.Curricula.Quota;
using Wombat.Domain.Activities;
using Wombat.Domain.Identity;

namespace Wombat.Application.Features.Trainees;

/// <summary>
/// Marks a trainee's programme complete (graduation): records the completion date, deactivates the
/// profile, removes the Trainee role (there is no Alumnus role — the profile is archived), and emails
/// the graduate. (T080 / F-5-4) An encounter observed after the completion day credits nothing on the profile, so
/// recording the day takes back any credit such an encounter already earned, in the same save (T281,
/// <see cref="ProgrammeEndCredit" />), under a hold on the profile that keeps every completion of the trainee's out until
/// it commits (<see cref="ITraineeCreditLock" />). The same save keeps the list the programme ended with (T312,
/// <see cref="ProgrammeItems.ReadEndedWithAsync" />), which the graduate's record and portfolio read from then on. It
/// answers with how many activities' credit it took back (T379, flow 13, F2: <see cref="ProgrammeEndResult" />).
/// </summary>
public sealed record CompleteTraineeProfileCommand(int Id, DateOnly CompletedOn, ClaimsPrincipal Principal) : IRequest<ProgrammeEndResult>;

public sealed class CompleteTraineeProfileCommandValidator : AbstractValidator<CompleteTraineeProfileCommand>
{
    public CompleteTraineeProfileCommandValidator()
    {
        RuleFor(command => command.Id).GreaterThan(0);
        RuleFor(command => command.Principal).NotNull();
    }
}

public sealed class CompleteTraineeProfileCommandHandler : IRequestHandler<CompleteTraineeProfileCommand, ProgrammeEndResult>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IUserAdministrationService _userAdministrationService;
    private readonly AccountNotices _notices;
    private readonly ICreditApplier _creditApplier;
    private readonly ITraineeCreditLock _traineeCreditLock;
    private readonly TimeProvider _timeProvider;
    private readonly IPersonErasureLock _erasureLock;

    /// <param name="notices">
    /// The graduation mail's sender (T403, flow 19, Q13): after the commit, a deactivated account skipped, a failed send
    /// logged and never a failed completion, its link to My progress under the configured base URL (T379, Q12).
    /// </param>
    public CompleteTraineeProfileCommandHandler(
        IApplicationDbContext dbContext,
        IUserAdministrationService userAdministrationService,
        AccountNotices notices,
        ICreditApplier creditApplier,
        ITraineeCreditLock traineeCreditLock,
        TimeProvider? timeProvider = null,
        IPersonErasureLock? erasureLock = null)
    {
        _dbContext = dbContext;
        _userAdministrationService = userAdministrationService;
        _notices = notices;
        _creditApplier = creditApplier;
        _traineeCreditLock = traineeCreditLock;
        _timeProvider = timeProvider ?? TimeProvider.System;
        _erasureLock = erasureLock ?? PersonErasureLocks.None;
    }

    public async Task<ProgrammeEndResult> Handle(CompleteTraineeProfileCommand request, CancellationToken cancellationToken)
    {
        TraineeAdministrationRules.DemandTraineeAdministration(request.Principal);

        // T281. Held before the profile is read, and until the save below commits, as a withdrawal holds it
        // (DeactivateTraineeProfileCommandHandler): no completion of the trainee's credits in between.
        // T276: the trainee's account row first, as an erasure takes it, then the profile (an erasure locks the account and
        // then updates the profile). One order on both sides, so neither holds what the other waits for. An erasure that
        // committed before this reads the profile finds it under the pseudonym and ended, and the end is refused in words.
        var accountUserId = await _dbContext.Set<TraineeProfile>()
            .Where(entity => entity.Id == request.Id)
            .Select(entity => entity.UserId)
            .SingleOrDefaultAsync(cancellationToken);
        await using var accountHold = accountUserId is null
            ? null
            : await _erasureLock.HoldForAccountChangeAsync(accountUserId, cancellationToken);

        await using var hold = await _traineeCreditLock.HoldForEndAsync(request.Id, cancellationToken);

        var profile = await _dbContext.Set<TraineeProfile>()
            .Include(entity => entity.Curriculum)
                .ThenInclude(entity => entity.SubSpeciality)
                    .ThenInclude(entity => entity.Speciality)
            .SingleOrDefaultAsync(entity => entity.Id == request.Id, cancellationToken)
            ?? throw new InvalidOperationException("The trainee profile could not be found.");

        if (!request.Principal.CanAccessInstitution(profile.InstitutionId))
        {
            throw new UnauthorizedAccessException("You do not have permission to complete this trainee profile.");
        }

        // T281: how many activities the completion day takes back credit from, given for encounters after it. Read before
        // the end is recorded, like every other read that can fail; the answer is what the command returns (T379, F2).
        var takenBack = await ProgrammeEndCredit.CountTakenBackAsync(
            _dbContext.Set<Activity>(), profile.UserId, request.CompletedOn, cancellationToken);

        // T312: the list the programme ends with, each item in force for the trainee on the last day with its target then,
        // which the record reads from now on whatever the catalogue does. Read here, before the end is recorded, like
        // every other read that can fail; kept with the end below, and so saved with it and put back with it.
        var endedWith = await ProgrammeItems.ReadEndedWithAsync(
            _dbContext, profile, request.CompletedOn, _timeProvider.GetUtcNow().UtcDateTime, cancellationToken);

        // Complete checks that the profile is active and that the day lies between the programme start and today (T209
        // review: D49 reads it) before it changes anything, so a refusal leaves nothing for the audit pipeline to commit.
        profile.Complete(request.CompletedOn, QuotaCalendar.Today(_timeProvider));
        profile.RecordEndedCurriculum(endedWith);

        // Saved with a replay of the trainee's credit when the end takes some back, and put back if that replay fails.
        await ProgrammeEndCredit.SaveAsync(
            _dbContext, _creditApplier, _dbContext.Set<Activity>(), profile, takenBack, cancellationToken);

        // Committed before the role change and the email, which write and send nothing the hold is for.
        await hold.CommitAsync(cancellationToken);
        if (accountHold is not null)
        {
            await accountHold.CommitAsync(cancellationToken);
        }

        // Role transition: there is no Alumnus role, so the Trainee role is removed and the profile archived.
        await _userAdministrationService.RemoveRoleAsync(profile.UserId, WombatRoles.Trainee, cancellationToken);

        // Q13 (T403): through AccountNotices, as every other one-off notice, so a deactivated account is skipped and a send
        // that throws is logged and never surfaces as a failed completion: the end has committed.
        var programmeName = profile.Curriculum.Name;
        await _notices.SendAsync(profile.UserId, "graduation", graduate => Task.FromResult(GraduationEmail.Build(
            graduate.Email,
            EmailWords.Name(graduate.FirstName, graduate.LastName),
            programmeName,
            request.CompletedOn,
            _notices.LinkTo(MailRoutes.MyProgress))));

        return new ProgrammeEndResult(takenBack);
    }
}
