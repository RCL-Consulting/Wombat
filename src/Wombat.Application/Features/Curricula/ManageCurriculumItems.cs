using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Curricula;

namespace Wombat.Application.Features.Curricula;

/// <param name="RequiredCount">The target per <paramref name="QuotaPeriod" /> window, not a programme total (T130, D18).</param>
/// <param name="QuotaPeriod">
/// Which window the target is for. Positional and required, deliberately not defaulted: a defaulted argument is one
/// a future call site can silently drop, and dropping this one would turn a per-semester target into a per-year one.
/// </param>
/// <param name="PermittedToolKeys">
/// The instruments that may credit this EPA, as tool keys; null or empty means any instrument (T122, D21). Required,
/// not defaulted, for <paramref name="QuotaPeriod" />'s reason: an edit that dropped it would clear the list, and a
/// cleared list is permissive, so nothing would ever say it had happened.
/// </param>
/// <param name="DecisionCadence">
/// How often a committee decides this EPA, or null for no published cadence (T131). Required, not defaulted, and
/// nullable: <see cref="QuotaPeriod.AcademicYear" /> is the zero value, so a defaulted or non-nullable argument would make
/// an EPA due every year without anyone choosing it.
/// </param>
/// <param name="DecisionBodyKey">The body that decides this EPA, by key, or null for the general panel (T131). Required, not defaulted, for the same reason.</param>
/// <param name="DecisionIsOpportunistic">Whether the EPA is decided as opportunity allows (T131, O7). Needs a cadence.</param>
public sealed record AddCurriculumItemCommand(
    int CurriculumId,
    int EpaId,
    int RequiredCount,
    QuotaPeriod QuotaPeriod,
    int MinimumLevelOrder,
    int WindowMonths,
    double? Weight,
    string? MinimumLevelByStageJson,
    IReadOnlyList<string>? PermittedToolKeys,
    QuotaPeriod? DecisionCadence,
    string? DecisionBodyKey,
    bool DecisionIsOpportunistic,
    ClaimsPrincipal Principal,
    int? ScaleId = null) : IRequest<CurriculumDto>;

/// <param name="QuotaPeriod">Required, not defaulted: see <see cref="AddCurriculumItemCommand" />. An edit that omitted it would reset a semester item to a yearly one.</param>
/// <param name="PermittedToolKeys">Required, not defaulted: see <see cref="AddCurriculumItemCommand" />. An edit that omitted it would let every instrument credit this EPA.</param>
/// <param name="DecisionCadence">Required, not defaulted, null allowed: see <see cref="AddCurriculumItemCommand" />. An edit that omitted it would clear the cadence, or make the EPA due every year.</param>
/// <param name="DecisionBodyKey">Required, not defaulted, null allowed. An edit that omitted it would send EPAs 4 and 5 back to the general panel.</param>
/// <param name="DecisionIsOpportunistic">Required, not defaulted. An edit that omitted it would make EPAs 8, 9 and 13 closing lines.</param>
public sealed record UpdateCurriculumItemCommand(
    int CurriculumId,
    int ItemId,
    int EpaId,
    int RequiredCount,
    QuotaPeriod QuotaPeriod,
    int MinimumLevelOrder,
    int WindowMonths,
    double? Weight,
    string? MinimumLevelByStageJson,
    IReadOnlyList<string>? PermittedToolKeys,
    QuotaPeriod? DecisionCadence,
    string? DecisionBodyKey,
    bool DecisionIsOpportunistic,
    ClaimsPrincipal Principal,
    int? ScaleId = null) : IRequest<CurriculumDto>;

public sealed record RemoveCurriculumItemCommand(int CurriculumId, int ItemId, ClaimsPrincipal Principal) : IRequest<CurriculumDto>;

/// <summary>
/// The sentences an item's fields are refused with (T392 build review M1): the validators' and the item page's own checks
/// say the same, under the field (F4), never a property's name (T324), as <c>EpaFieldMessages</c> does for an EPA.
/// </summary>
public static class CurriculumItemFieldMessages
{
    public const string EpaRequired = "Choose an EPA.";
    public const string TargetTooLow = "Enter a target of 1 or more.";
    public const string MinimumLevelOutOfRange = "Choose a minimum level on the scale.";
    public const string WindowTooShort = "Enter a completion window of 1 month or more.";
}

public sealed class AddCurriculumItemCommandValidator : AbstractValidator<AddCurriculumItemCommand>
{
    public AddCurriculumItemCommandValidator()
    {
        RuleFor(command => command.CurriculumId).GreaterThan(0);
        RuleFor(command => command.EpaId).GreaterThan(0).WithMessage(CurriculumItemFieldMessages.EpaRequired);
        RuleFor(command => command.RequiredCount).GreaterThan(0).WithMessage(CurriculumItemFieldMessages.TargetTooLow);
        RuleFor(command => command.QuotaPeriod).IsInEnum();
        RuleFor(command => command.MinimumLevelOrder).InclusiveBetween(1, 20).WithMessage(CurriculumItemFieldMessages.MinimumLevelOutOfRange);
        RuleFor(command => command.WindowMonths).GreaterThan(0).WithMessage(CurriculumItemFieldMessages.WindowTooShort);
        RuleFor(command => command.MinimumLevelByStageJson)
            .Must(StageOverridesValidation.BeValidStageOverridesJson)
            .WithMessage("Stage overrides must be a JSON object keyed by training year, with integer levels 1-20.");
        RuleForEach(command => command.PermittedToolKeys).NotEmpty().MaximumLength(64);
        RuleFor(command => command.DecisionCadence).IsInEnum();
        RuleFor(command => command.DecisionBodyKey).MaximumLength(DecisionBody.KeyMaxLength);
        RuleFor(command => command.DecisionIsOpportunistic)
            .Equal(false)
            .When(command => command.DecisionCadence is null)
            .WithMessage(DecisionValidation.OpportunisticNeedsACadence);
    }
}

public sealed class UpdateCurriculumItemCommandValidator : AbstractValidator<UpdateCurriculumItemCommand>
{
    public UpdateCurriculumItemCommandValidator()
    {
        RuleFor(command => command.CurriculumId).GreaterThan(0);
        RuleFor(command => command.ItemId).GreaterThan(0);
        RuleFor(command => command.EpaId).GreaterThan(0).WithMessage(CurriculumItemFieldMessages.EpaRequired);
        RuleFor(command => command.RequiredCount).GreaterThan(0).WithMessage(CurriculumItemFieldMessages.TargetTooLow);
        RuleFor(command => command.QuotaPeriod).IsInEnum();
        RuleFor(command => command.MinimumLevelOrder).InclusiveBetween(1, 20).WithMessage(CurriculumItemFieldMessages.MinimumLevelOutOfRange);
        RuleFor(command => command.WindowMonths).GreaterThan(0).WithMessage(CurriculumItemFieldMessages.WindowTooShort);
        RuleFor(command => command.MinimumLevelByStageJson)
            .Must(StageOverridesValidation.BeValidStageOverridesJson)
            .WithMessage("Stage overrides must be a JSON object keyed by training year, with integer levels 1-20.");
        RuleForEach(command => command.PermittedToolKeys).NotEmpty().MaximumLength(64);
        RuleFor(command => command.DecisionCadence).IsInEnum();
        RuleFor(command => command.DecisionBodyKey).MaximumLength(DecisionBody.KeyMaxLength);
        RuleFor(command => command.DecisionIsOpportunistic)
            .Equal(false)
            .When(command => command.DecisionCadence is null)
            .WithMessage(DecisionValidation.OpportunisticNeedsACadence);
    }
}

public sealed class RemoveCurriculumItemCommandValidator : AbstractValidator<RemoveCurriculumItemCommand>
{
    public RemoveCurriculumItemCommandValidator()
    {
        RuleFor(command => command.CurriculumId).GreaterThan(0);
        RuleFor(command => command.ItemId).GreaterThan(0);
    }
}

internal static class DecisionValidation
{
    /// <summary>
    /// An opportunistic decision is one that is never overdue within its cadence (T131, O7); with no cadence it is never
    /// due at all, so the flag would say nothing and a later cadence would inherit a choice nobody made for it.
    /// </summary>
    public const string OpportunisticNeedsACadence =
        "An EPA can be decided as opportunity allows only if it has a decision cadence.";
}

internal static class StageOverridesValidation
{
    public static bool BeValidStageOverridesJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return true;
        }

        try
        {
            var parsed = CurriculumItem.ParseStageOverrides(json);
            // If the caller provided something non-trivial but parsing dropped everything, reject.
            using var document = System.Text.Json.JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != System.Text.Json.JsonValueKind.Object)
            {
                return false;
            }
            var declared = 0;
            foreach (var _ in document.RootElement.EnumerateObject())
            {
                declared++;
            }
            return declared == 0 || parsed.Count == declared;
        }
        catch (System.Text.Json.JsonException)
        {
            return false;
        }
    }
}

public sealed class AddCurriculumItemCommandHandler : IRequestHandler<AddCurriculumItemCommand, CurriculumDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurriculumLock _curriculumLock;
    private readonly IEntrustmentScaleLock _scaleLock;

    public AddCurriculumItemCommandHandler(IApplicationDbContext dbContext, ICurriculumLock curriculumLock, IEntrustmentScaleLock scaleLock)
    {
        _dbContext = dbContext;
        _curriculumLock = curriculumLock;
        _scaleLock = scaleLock;
    }

    public async Task<CurriculumDto> Handle(AddCurriculumItemCommand request, CancellationToken cancellationToken)
    {
        // T396: the version shared, so a change of its sub-speciality cannot pass its "holds no item" read while this adds
        // one, nor this read the sub-speciality it is moving from (ICurriculumLock); and the scale it pins shared, so an
        // update of the scale's rungs cannot pass its "in use" read while this pins it (IEntrustmentScaleLock). Both before
        // anything is read; the version first, as every holder of both takes them.
        // The save below therefore runs in the hold's transaction. A refused save does not leave it aborted for the
        // EPA-held read-back that follows (EpaHeldRefusalAsync): EF Core takes a savepoint before a save inside a caller's
        // transaction and rolls back to it on failure, as the scale delete's read-back relies on (T271).
        // CurriculumItemEpaPerOwnerPostgresTests holds the named words (Q10) under the hold.
        await using var curriculumHold = await _curriculumLock.HoldForUseAsync(request.CurriculumId, cancellationToken);
        await using var scaleHold = await _scaleLock.HoldForPinAsync(request.ScaleId, cancellationToken);

        var curriculum = await CurriculumMappings.LoadCurriculumAsync(_dbContext, request.CurriculumId, cancellationToken);

        // The curriculum's CollegeAdmin or an Administrator edits the national core; an InstitutionalAdmin adds an
        // institution-local item to the (adopted) national curriculum (T091 phase 3). Decided for this curriculum's
        // College, so a CollegeAdmin of another College who is also an InstitutionalAdmin adds their institution's item.
        var owningInstitutionId = CurriculumItemEpas.OwnerOfNewItem(request.Principal, curriculum.SubSpeciality.Speciality.CollegeId);

        if (!CurriculumItemEpas.MayWrite(request.Principal, curriculum.SubSpeciality.Speciality.CollegeId, owningInstitutionId))
        {
            throw new UnauthorizedAccessException("You do not have permission to modify this curriculum.");
        }

        // T223: an institution adds items of its own only to a curriculum it has adopted, now or before.
        await CurriculumAdminScope.EnsureOwnerAdoptedAsync(_dbContext, curriculum.Id, owningInstitutionId, request.Principal, cancellationToken);

        // F6 (T392 build review C2): and adds one only while that adoption is the active one; Update and Remove stay allowed.
        await CurriculumAdminScope.EnsureOwnerAddsOnActiveAdoptionAsync(_dbContext, curriculum.Id, owningInstitutionId, cancellationToken);

        // T195: a national item names a national EPA of the curriculum's sub-speciality; a local one may also name its
        // institution's own local EPAs. The Add picker lists exactly these.
        await CurriculumItemEpas.EnsureNameableAsync(_dbContext, curriculum, owningInstitutionId, request.EpaId, cancellationToken);

        await CurriculumAdminScope.EnsureEpaNotYetOnAsync(_dbContext, curriculum, request.EpaId, exceptItemId: null, owningInstitutionId, cancellationToken);

        await CurriculumMappings.EnsureScaleCanExpressMinimaAsync(
            _dbContext, request.ScaleId, request.MinimumLevelOrder, request.MinimumLevelByStageJson, currentScaleId: null, cancellationToken);
        await CurriculumMappings.EnsurePermittedToolsExistAsync(_dbContext, request.PermittedToolKeys, cancellationToken);
        await CurriculumMappings.EnsureDecisionBodyExistsAsync(_dbContext, request.DecisionBodyKey, cancellationToken);

        curriculum.Items.Add(new CurriculumItem
        {
            EpaId = request.EpaId,
            OwningInstitutionId = owningInstitutionId,
            RequiredCount = request.RequiredCount,
            QuotaPeriod = request.QuotaPeriod,
            MinimumLevelOrder = request.MinimumLevelOrder,
            WindowMonths = request.WindowMonths,
            Weight = request.Weight,
            MinimumLevelByStageJson = CurriculumItem.NormalizeStageOverridesJson(request.MinimumLevelByStageJson),
            ScaleId = request.ScaleId,
            PermittedToolsJson = CurriculumItem.NormalizePermittedToolsJson(request.PermittedToolKeys),
            DecisionCadence = request.DecisionCadence,
            DecisionBodyKey = DecisionBody.NormalizeKey(request.DecisionBodyKey),
            DecisionIsOpportunistic = request.DecisionIsOpportunistic
        });

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (CurriculumAdminScope.IsEpaHeldRefusal(exception))
        {
            // Another item took the EPA after the check above (T223 review): refused in the check's words, not EF's.
            throw await CurriculumAdminScope.EpaHeldRefusalAsync(
                _dbContext, curriculum.Id, request.EpaId, exceptItemId: null, owningInstitutionId, exception, cancellationToken);
        }

        await scaleHold.CommitAsync(cancellationToken);
        await curriculumHold.CommitAsync(cancellationToken);

        curriculum = await CurriculumMappings.LoadCurriculumAsync(_dbContext, request.CurriculumId, cancellationToken);
        return await CurriculumMappings.ToDtoAsync(_dbContext, curriculum, curriculum.SubSpeciality.SpecialityId, curriculum.SubSpeciality.Speciality.Name, curriculum.SubSpeciality.Name, curriculum.SubSpeciality.Speciality.College.Name, request.Principal, cancellationToken);
    }
}

public sealed class UpdateCurriculumItemCommandHandler : IRequestHandler<UpdateCurriculumItemCommand, CurriculumDto>
{
    /// <summary>The refusal for changing the EPA of an item on the list a programme ended with (T381).</summary>
    public static string EndedRecordsHoldTheEpa(int records)
        => (records == 1
               ? "This item is on the record of a programme that has ended, "
               : $"This item is on the records of {records} programmes that have ended, ") +
           "which keeps the EPA it ended with and the progress counted against it, so its EPA cannot be changed. " +
           "Add an item for the other EPA instead.";

    private readonly IApplicationDbContext _dbContext;
    private readonly IEntrustmentScaleLock _scaleLock;

    public UpdateCurriculumItemCommandHandler(IApplicationDbContext dbContext, IEntrustmentScaleLock scaleLock)
    {
        _dbContext = dbContext;
        _scaleLock = scaleLock;
    }

    public async Task<CurriculumDto> Handle(UpdateCurriculumItemCommand request, CancellationToken cancellationToken)
    {
        // T396: the scale it pins, shared, before anything is read, so an update of the scale's rungs cannot pass its "in
        // use" read while this pins it (IEntrustmentScaleLock). The version needs no hold: it holds this item already, so
        // its sub-speciality is fixed.
        await using var scaleHold = await _scaleLock.HoldForPinAsync(request.ScaleId, cancellationToken);

        var curriculum = await CurriculumMappings.LoadCurriculumAsync(_dbContext, request.CurriculumId, cancellationToken);

        // Coarse gate (don't leak item existence): only the curriculum's CollegeAdmin or some InstitutionalAdmin
        // (who may own a local item) may touch it. The fine-grained per-item owner check follows. (T091 phase 3.)
        if (!request.Principal.CanAccessCollege(curriculum.SubSpeciality.Speciality.CollegeId)
            && !request.Principal.IsInstitutionalAdmin())
        {
            throw new UnauthorizedAccessException("You do not have permission to modify this curriculum.");
        }

        var item = curriculum.Items.SingleOrDefault(entity => entity.Id == request.ItemId);
        if (item is null)
        {
            throw new InvalidOperationException("The requested curriculum item was not found.");
        }

        // National core item -> CollegeAdmin; institution-local item -> the owning InstitutionalAdmin.
        if (!CurriculumItemEpas.MayWrite(request.Principal, curriculum.SubSpeciality.Speciality.CollegeId, item.OwningInstitutionId))
        {
            throw new UnauthorizedAccessException("You do not have permission to modify this curriculum.");
        }

        // T223: an institution's own item is changed only on a curriculum that institution has adopted, now or before.
        await CurriculumAdminScope.EnsureOwnerAdoptedAsync(_dbContext, curriculum.Id, item.OwningInstitutionId, request.Principal, cancellationToken);

        // T195: judged against the STORED item's owner, and on the requested EPA whether or not it changed. The edit
        // row's picker lists exactly these.
        await CurriculumItemEpas.EnsureNameableAsync(_dbContext, curriculum, item.OwningInstitutionId, request.EpaId, cancellationToken);

        await CurriculumAdminScope.EnsureEpaNotYetOnAsync(_dbContext, curriculum, request.EpaId, request.ItemId, item.OwningInstitutionId, cancellationToken);

        // T381: an ended programme's record names the item with the EPA it ended with, and the item's progress rows would
        // follow a new one, so the closed record's card and its rows would disagree. Refused under the EPA, as removing
        // such an item is (T312, B1); its targets may still change, which no closed record reads.
        if (request.EpaId != item.EpaId)
        {
            var held = await ProgrammeItems.EndedRecordsNamingAsync(_dbContext, item.CurriculumId, item.Id, cancellationToken);
            if (held > 0)
            {
                throw new FieldRefusalException(nameof(UpdateCurriculumItemCommand.EpaId), EndedRecordsHoldTheEpa(held))
                {
                    KeepsChoice = true
                };
            }
        }

        // Before the first mutation (the audit pipeline commits a half-finished one), and judged on the REQUESTED
        // values: a save that changes the scale, the flat minimum and the stage minima together is re-pinning the
        // item, and must not be refused for the values it replaces (T136). item.ScaleId is still the stored ladder
        // here, so the refusal can name each value as the rung the operator knew it by.
        await CurriculumMappings.EnsureScaleCanExpressMinimaAsync(
            _dbContext, request.ScaleId, request.MinimumLevelOrder, request.MinimumLevelByStageJson, item.ScaleId, cancellationToken);
        await CurriculumMappings.EnsurePermittedToolsExistAsync(_dbContext, request.PermittedToolKeys, cancellationToken);
        await CurriculumMappings.EnsureDecisionBodyExistsAsync(_dbContext, request.DecisionBodyKey, cancellationToken);

        item.EpaId = request.EpaId;
        item.RequiredCount = request.RequiredCount;
        item.QuotaPeriod = request.QuotaPeriod;
        item.MinimumLevelOrder = request.MinimumLevelOrder;
        item.WindowMonths = request.WindowMonths;
        item.Weight = request.Weight;
        item.MinimumLevelByStageJson = CurriculumItem.NormalizeStageOverridesJson(request.MinimumLevelByStageJson);
        item.ScaleId = request.ScaleId;
        item.PermittedToolsJson = CurriculumItem.NormalizePermittedToolsJson(request.PermittedToolKeys);
        item.DecisionCadence = request.DecisionCadence;
        item.DecisionBodyKey = DecisionBody.NormalizeKey(request.DecisionBodyKey);
        item.DecisionIsOpportunistic = request.DecisionIsOpportunistic;

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (CurriculumAdminScope.IsEpaHeldRefusal(exception))
        {
            // Another item took the EPA after the check above (T223 review): refused in the check's words, not EF's.
            throw await CurriculumAdminScope.EpaHeldRefusalAsync(
                _dbContext, curriculum.Id, request.EpaId, request.ItemId, item.OwningInstitutionId, exception, cancellationToken);
        }

        await scaleHold.CommitAsync(cancellationToken);

        curriculum = await CurriculumMappings.LoadCurriculumAsync(_dbContext, request.CurriculumId, cancellationToken);
        return await CurriculumMappings.ToDtoAsync(_dbContext, curriculum, curriculum.SubSpeciality.SpecialityId, curriculum.SubSpeciality.Speciality.Name, curriculum.SubSpeciality.Name, curriculum.SubSpeciality.Speciality.College.Name, request.Principal, cancellationToken);
    }
}

/// <summary>
/// The Add command's refusal of an institution's own item on a version the institution has superseded (T392 build review
/// C2, F6), typed so the item page says it in the command's own words without printing an exception's text (T329). Still an
/// <see cref="InvalidOperationException" />, so the audit pipeline reads it as every refusal; thrown before anything is staged.
/// </summary>
public sealed class CurriculumVersionSupersededException() : InvalidOperationException(Refusal)
{
    /// <summary>The sentence the page shows: R3-B21's line, with the failure's "Nothing has changed."</summary>
    public const string Refusal = "Your institution has superseded this version, so no item is added to it. Nothing has changed.";
}

/// <summary>
/// The Remove command's refusal of an item on the list a programme ended with (T312, review B1), typed so the items page
/// says it in the command's own words without printing an exception's text (T392, flow 15, T329). Its message is
/// <see cref="RemoveCurriculumItemCommandHandler.EndedRecordsHoldTheItem" />, as before; it is still an
/// <see cref="InvalidOperationException" />, so the audit pipeline and every caller that caught one read it as before.
/// </summary>
public sealed class CurriculumItemOnEndedRecordsException(int records)
    : InvalidOperationException(RemoveCurriculumItemCommandHandler.EndedRecordsHoldTheItem(records))
{
    /// <summary>How many ended programmes' records name the item.</summary>
    public int Records { get; } = records;
}

public sealed class RemoveCurriculumItemCommandHandler : IRequestHandler<RemoveCurriculumItemCommand, CurriculumDto>
{
    /// <summary>The refusal for an item on the list a programme ended with (T312, review B1).</summary>
    public static string EndedRecordsHoldTheItem(int records)
        => (records == 1
               ? "This item is on the record of a programme that has ended, "
               : $"This item is on the records of {records} programmes that have ended, ") +
           "which keeps the targets it ended with and the progress counted against them, so it cannot be removed. " +
           "Change its targets, or pause its EPA, instead: neither changes a closed record.";

    private readonly IApplicationDbContext _dbContext;

    public RemoveCurriculumItemCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CurriculumDto> Handle(RemoveCurriculumItemCommand request, CancellationToken cancellationToken)
    {
        var curriculum = await CurriculumMappings.LoadCurriculumAsync(_dbContext, request.CurriculumId, cancellationToken);

        // Coarse gate (don't leak item existence): only the curriculum's CollegeAdmin or some InstitutionalAdmin
        // (who may own a local item) may touch it. The fine-grained per-item owner check follows. (T091 phase 3.)
        if (!request.Principal.CanAccessCollege(curriculum.SubSpeciality.Speciality.CollegeId)
            && !request.Principal.IsInstitutionalAdmin())
        {
            throw new UnauthorizedAccessException("You do not have permission to modify this curriculum.");
        }

        var item = curriculum.Items.SingleOrDefault(entity => entity.Id == request.ItemId);
        if (item is null)
        {
            throw new InvalidOperationException("The requested curriculum item was not found.");
        }

        // National core item -> CollegeAdmin; institution-local item -> the owning InstitutionalAdmin. The same rule as Add,
        // Update and the EPA picker (CurriculumItemEpas.MayWrite), so the four cannot drift apart.
        if (!CurriculumItemEpas.MayWrite(request.Principal, curriculum.SubSpeciality.Speciality.CollegeId, item.OwningInstitutionId))
        {
            throw new UnauthorizedAccessException("You do not have permission to modify this curriculum.");
        }

        // T312 (review B1): an ended programme's record reads the list it ended with, and its progress rows go with the
        // item (cascade), so removing an item on such a list would leave a closed record a card it could only read as
        // "0 of N, short". Refused, before anything is changed, as a catalogue edit that would rewrite a closed record.
        var held = await ProgrammeItems.EndedRecordsNamingAsync(_dbContext, item.CurriculumId, item.Id, cancellationToken);
        if (held > 0)
        {
            throw new CurriculumItemOnEndedRecordsException(held);
        }

        // Unlike Add and Update, no adoption is asked for (T223): an institution takes its own item off a curriculum wherever
        // it is, on a version it has moved off (T211) or on one it never adopted.
        _dbContext.Set<CurriculumItem>().Remove(item);
        await _dbContext.SaveChangesAsync(cancellationToken);

        curriculum = await CurriculumMappings.LoadCurriculumAsync(_dbContext, request.CurriculumId, cancellationToken);
        return await CurriculumMappings.ToDtoAsync(_dbContext, curriculum, curriculum.SubSpeciality.SpecialityId, curriculum.SubSpeciality.Speciality.Name, curriculum.SubSpeciality.Name, curriculum.SubSpeciality.Speciality.College.Name, request.Principal, cancellationToken);
    }
}
