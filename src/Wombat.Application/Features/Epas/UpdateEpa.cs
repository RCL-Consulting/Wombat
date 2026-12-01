using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Persistence;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Activities;
using Wombat.Domain.Epas;

namespace Wombat.Application.Features.Epas;

/// <param name="IsActive">
/// Unticking it deactivates the EPA from now, as <see cref="DeactivateEpaCommand" /> does; ticking it on an inactive EPA
/// reactivates it and credits what was filed while it was inactive (T196, D48).
/// </param>
public sealed record UpdateEpaCommand(
    int Id,
    int SubSpecialityId,
    string Code,
    string Title,
    string? Description,
    string? RequiredKnowledgeSkills,
    EpaCategory Category,
    bool IsActive,
    ClaimsPrincipal Principal) : IRequest<UpdateEpaResult>;

/// <param name="CompletionsCredited">
/// Completions filed while the EPA was inactive that this save credited by reactivating it (T196); zero on any other save.
/// </param>
public sealed record UpdateEpaResult(EpaDto Epa, int CompletionsCredited);

public sealed class UpdateEpaCommandValidator : AbstractValidator<UpdateEpaCommand>
{
    public UpdateEpaCommandValidator()
    {
        RuleFor(command => command.Id).GreaterThan(0);
        RuleFor(command => command.SubSpecialityId).GreaterThan(0).WithMessage(EpaFieldMessages.SubSpecialityRequired);
        RuleFor(command => command.Code).NotEmpty().WithMessage(EpaFieldMessages.CodeRequired)
            .MaximumLength(64).WithMessage(EpaFieldMessages.CodeTooLong);
        RuleFor(command => command.Title).NotEmpty().WithMessage(EpaFieldMessages.TitleRequired)
            .MaximumLength(200).WithMessage(EpaFieldMessages.TitleTooLong);
        RuleFor(command => command.Description).MaximumLength(4000).WithMessage(EpaFieldMessages.DescriptionTooLong);
        RuleFor(command => command.RequiredKnowledgeSkills).MaximumLength(8000).WithMessage(EpaFieldMessages.RequiredKnowledgeSkillsTooLong);
        RuleFor(command => command.Category).IsInEnum().WithMessage(EpaFieldMessages.CategoryRequired);
    }
}

public sealed class UpdateEpaCommandHandler : IRequestHandler<UpdateEpaCommand, UpdateEpaResult>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICreditApplier _creditApplier;
    private readonly IEpaCreditLock _epaCreditLock;
    private readonly ITraineeCreditLock _traineeCreditLock;
    private readonly TimeProvider _timeProvider;

    public UpdateEpaCommandHandler(
        IApplicationDbContext dbContext,
        ICreditApplier creditApplier,
        IEpaCreditLock epaCreditLock,
        ITraineeCreditLock traineeCreditLock,
        TimeProvider? timeProvider = null)
    {
        _dbContext = dbContext;
        _creditApplier = creditApplier;
        _epaCreditLock = epaCreditLock;
        _traineeCreditLock = traineeCreditLock;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    private const string ProgressChanged =
        "Curriculum progress changed while this EPA was being reactivated, so nothing was saved. Save again.";

    public async Task<UpdateEpaResult> Handle(UpdateEpaCommand request, CancellationToken cancellationToken)
    {
        // T230. Held before the EPA is read, and until the save below commits, so no completion's credit can judge the EPA
        // in between: one that already holds it is waited for, and is then among the candidates a reactivation reads; one
        // that comes after waits for this save and reads what it wrote. The deactivation's moment is read under it too, so
        // every completion it let credit has an earlier moment, as a rebuild judges. Before the authorization check, which
        // needs the EPA read; a refused caller holds it only until the throw disposes the hold.
        await using var hold = await _epaCreditLock.HoldForChangeAsync(request.Id, cancellationToken);

        var epa = await _dbContext.Set<Epa>()
            .Include(entity => entity.SubSpeciality)
            .ThenInclude(subSpeciality => subSpeciality.Speciality)
            .SingleOrDefaultAsync(entity => entity.Id == request.Id, cancellationToken);

        if (epa is null)
        {
            throw new InvalidOperationException("The requested EPA was not found.");
        }

        // National EPA -> CollegeAdmin; institution-local extra -> the owning InstitutionalAdmin (T091 phase 3).
        var authorized = EpaReads.MayChange(request.Principal, epa.SubSpeciality.Speciality.CollegeId, epa.OwningInstitutionId);
        if (!authorized)
        {
            throw new UnauthorizedAccessException("You do not have permission to update this EPA.");
        }

        var subSpeciality = await _dbContext.Set<Domain.Institutions.SubSpeciality>()
            .Where(entity => entity.Id == request.SubSpecialityId)
            .Select(entity => new
            {
                entity.Name,
                SpecialityName = entity.Speciality.Name,
                entity.Speciality.CollegeId,
                CollegeName = entity.Speciality.College.Name
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (subSpeciality is null)
        {
            throw new InvalidOperationException("The selected sub-speciality was not found.");
        }

        var targetAuthorized = epa.OwningInstitutionId is null
            ? request.Principal.CanAccessCollege(subSpeciality.CollegeId)
            : request.Principal.CanAccessInstitution(epa.OwningInstitutionId.Value);
        if (!targetAuthorized)
        {
            throw new UnauthorizedAccessException("You do not have permission to move this EPA to that sub-speciality.");
        }

        // F9 (T392, S5): an institution's own EPA moves only into a discipline its institution has actively adopted, as it is
        // created only in one. A save that keeps the sub-speciality is not refused, so an own EPA left in a discipline the
        // institution no longer adopts keeps its Edit and its Save. Read here, before anything below is changed or staged
        // (T201).
        var disciplineName = EpaReads.DisciplineName(subSpeciality.SpecialityName, subSpeciality.Name);
        if (epa.OwningInstitutionId is { } owner
            && request.SubSpecialityId != epa.SubSpecialityId
            && !(await EpaReads.AdoptedDisciplinesAsync(_dbContext, owner, cancellationToken)).Contains(request.SubSpecialityId))
        {
            var ownerName = EpaReads.NamesOwners(request.Principal)
                ? await EpaReads.InstitutionNameAsync(_dbContext, owner, cancellationToken)
                : null;
            throw new FieldRefusalException(nameof(UpdateEpaCommand.SubSpecialityId), EpaFieldMessages.NotAdopted(disciplineName, ownerName));
        }

        // T196, D48: reactivating credits what was filed while the EPA was inactive. Every read that needs happens here,
        // before the first mutation below, because the audit pipeline's catch saves this request's DbContext: a failure
        // after the reactivation would otherwise commit it without the credit it owes. The rows are confined to the
        // pause and reach no caller; only a count comes back (ActivityReadBoundaryTests.ScopeExemptHandlers).
        var reactivating = request.IsActive && !epa.IsActive;
        var candidates = reactivating
            ? await ResumedEpaCredit.LoadCandidatesAsync(
                _dbContext.Set<Activity>(), _dbContext.Set<ActivityTypeVersion>(), epa.DeactivatedOn, cancellationToken)
            : [];

        // T281. The plans read each candidate's trainee, whose programme end they judge the encounter against, so those
        // trainees are held shared until the save below commits, in the EPA hold's transaction: an end in flight for one
        // of them is waited for and read, and one recorded after this waits for this save and takes back what it credited
        // after the last day. Before the plans, among the reads.
        await using var traineeHold = await _traineeCreditLock.HoldForCreditAsync(
            candidates.Select(activity => activity.SubjectUserId).Distinct(StringComparer.Ordinal).ToList(), cancellationToken);

        var resumedCredit = reactivating
            ? await ResumedEpaCredit.PlanAsync(_creditApplier, epa, candidates, cancellationToken)
            : null;

        epa.SubSpecialityId = request.SubSpecialityId;
        epa.Code = request.Code.Trim();
        epa.Title = request.Title.Trim();
        epa.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        epa.RequiredKnowledgeSkills = string.IsNullOrWhiteSpace(request.RequiredKnowledgeSkills) ? null : request.RequiredKnowledgeSkills.Trim();
        epa.Category = request.Category;

        var completionsCredited = 0;
        if (request.IsActive)
        {
            epa.Reactivate();
            completionsCredited = resumedCredit?.Apply() ?? 0;
        }
        else
        {
            // From now. An EPA already inactive keeps the moment its pause began (Epa.DeactivatedOn).
            epa.Deactivate(_timeProvider.GetUtcNow().UtcDateTime);
        }

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            // Something moved one of the same progress rows while this save was being made (the rows' xmin token). Not a
            // completion on this EPA, which waits for the hold above (T230): an Administrator rebuild, which takes none.
            // The audit pipeline discards a refused save (T201), so nothing was written.
            throw new InvalidOperationException(ProgressChanged, exception);
        }
        catch (DbUpdateException exception) when (PostgresErrors.IsUniqueViolation(exception))
        {
            // Two unique indexes can refuse this save: the EPA's code within its sub-speciality, and, on a reactivation, a
            // progress row's (item, trainee, semester), when another save opened the same row after this one read the table
            // (a rebuild, say; a second reactivation of the same EPA now waits for the hold above, T230). Which one is read
            // back, as ScheduleCommitteeReview does, rather than parsed out of a provider exception this layer cannot see.
            // Before the T196 review every refusal was reported as a duplicate code. The refusal stays underneath, so the
            // audit pipeline drops the save (T201).
            //
            // Under the hold (T230) the read-back runs in its transaction, which EF rolled back to the savepoint it takes
            // before a save in a transaction of the caller's, so the refusal has not left it unusable.
            //
            // T272: the read-back can fail too, and then the refusal is rethrown as it is, so the pipeline still sees the
            // refused save and the page shows its database sentence, never the read's own exception.
            switch (await SaveRefusalReadBack.TryAsync(() => CodeTakenAsync(epa, cancellationToken)))
            {
                case true:
                    throw new FieldRefusalException(nameof(UpdateEpaCommand.Code), EpaFieldMessages.DuplicateCode, exception);
                case false:
                    throw new InvalidOperationException(ProgressChanged, exception);
                default:
                    throw;
            }
        }

        // The trainee hold joined the EPA hold's transaction (ICreditHold), so committing both commits it once.
        await hold.CommitAsync(cancellationToken);
        await traineeHold.CommitAsync(cancellationToken);

        var institutionName = epa.OwningInstitutionId is { } owningInstitutionId
            ? await EpaReads.InstitutionNameAsync(_dbContext, owningInstitutionId, cancellationToken)
            : null;

        return new UpdateEpaResult(
            new EpaDto(epa.Id, epa.SubSpecialityId, subSpeciality.Name, subSpeciality.CollegeName, epa.Code, epa.Title, epa.Description, epa.RequiredKnowledgeSkills, epa.Category, epa.IsActive, epa.CreatedOn)
            {
                OwningInstitutionId = epa.OwningInstitutionId,
                OwningInstitutionName = institutionName,
                NamesOwner = EpaReads.NamesOwners(request.Principal),
                MayChange = true,
                DisciplineName = disciplineName
            },
            completionsCredited);
    }

    /// <summary>
    /// Whether another EPA already holds this one's code in the namespace its unique index enforces: the sub-speciality
    /// for a national EPA, the sub-speciality and owning institution for a local one (<c>EpaConfiguration</c>).
    /// </summary>
    private Task<bool> CodeTakenAsync(Epa epa, CancellationToken cancellationToken)
        => _dbContext.Set<Epa>()
            .AsNoTracking()
            .AnyAsync(other => other.Id != epa.Id
                && other.SubSpecialityId == epa.SubSpecialityId
                && other.OwningInstitutionId == epa.OwningInstitutionId
                && other.Code == epa.Code, cancellationToken);
}
