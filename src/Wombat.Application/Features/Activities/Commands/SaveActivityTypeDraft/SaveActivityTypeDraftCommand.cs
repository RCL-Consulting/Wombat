using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;
using Wombat.Domain.Activities;
using Wombat.Domain.Epas;

namespace Wombat.Application.Features.Activities.Commands.SaveActivityTypeDraft;

/// <summary>
/// Saves an activity type's draft, creating the type on its first save. Details' Key and Name are checked by
/// <see cref="SaveActivityTypeDraftCommandValidator" /> (T398, S10); the three payloads by the domain parsers, every
/// problem at once (<see cref="ActivityTypeDraftRefusedException" />, P2).
/// </summary>
/// <param name="WbaToolKey">
/// Which College-named instrument this type is, or null for "Not a WBA instrument" (T122, D21). Positional and
/// not defaulted, like <c>QuotaPeriod</c> on the curriculum item commands: this command writes every metadata
/// column on every save, so a caller that forgot a defaulted argument would silently withdraw the type's
/// instrument, and under D21 that failure is permissive and therefore invisible. Staged with the draft and published
/// with it (T179), never written to the type on a save.
/// </param>
public sealed record SaveActivityTypeDraftCommand(
    int? ActivityTypeId,
    string Key,
    string Name,
    string? Description,
    ActivityScope Scope,
    int? ScopeId,
    bool IsActive,
    string? WbaToolKey,
    string DraftSchemaJson,
    string DraftWorkflowJson,
    string DraftCreditRulesJson,
    string DraftDisplayFieldsJson,
    string ActorUserId,
    ClaimsPrincipal Principal) : IRequest<ActivityTypeEditorDto>;

/// <summary>
/// The words Details' fields are refused in (T398, flow 17, S10): under Key and Name, as the page shows them. Key's two
/// are NEW; Name's are the College's (<c>CollegeHolders</c>, N1).
/// </summary>
public static class ActivityTypeFieldMessages
{
    /// <summary>The key's column (<c>ActivityTypeConfiguration</c>).</summary>
    public const int KeyMaxLength = 100;

    /// <summary>The name's column.</summary>
    public const int NameMaxLength = 200;

    public const string KeyRequired = "Enter a key.";

    public const string KeyTooLong = "A key is at most 100 characters.";

    public const string NameRequired = "Enter a name.";

    public const string NameTooLong = "A name is at most 200 characters.";

    /// <summary>The description's column (<c>ActivityTypeConfiguration</c>): the page's counter stops there too.</summary>
    public const int DescriptionMaxLength = 2000;

    /// <summary>NEW (the fix pass, code review N-1): the class S10 closes for Key and Name, under Description.</summary>
    public const string DescriptionTooLong = "A description is at most 2,000 characters.";

    /// <summary>
    /// NEW (T407): a system-managed type's words-only save that changes anything on Details. The page offers none of
    /// them, so only a typed-around page reaches it.
    /// </summary>
    public const string WordingOnlyDetails =
        "Its name, description, scope, Active and instrument stay as its release wrote them: only the words of its form can change here.";

    /// <summary>The built sentence (R3-C22), now under Key.</summary>
    public static string KeyTaken(string key) => $"An activity type with key '{key}' already exists.";

    /// <summary>
    /// T18 (flow 21, T420, lane D; R3-F14, refusal 11): a name another type the caller can read already holds, under Name.
    /// The other type is named by its key and whose it is, since its name is the same. One sentence for the summary and the
    /// place (the board draws the place's as "…, already has this name. …"; a field refusal carries one message).
    /// </summary>
    public static string NameTaken(string otherKey, string otherOwner, string name)
        => $"Another activity type, {otherKey} ({otherOwner}), is already named '{name}'. Give this one another name.";
}

/// <summary>
/// Details' Key and Name (T398, S10): blank or too long, in the words the page shows under each. Lengths are judged as the
/// handler stores them, trimmed. Until T398 the command had none, so a blank name saved and a long key reached the
/// database as a failure.
/// </summary>
public sealed class SaveActivityTypeDraftCommandValidator : AbstractValidator<SaveActivityTypeDraftCommand>
{
    public SaveActivityTypeDraftCommandValidator()
    {
        RuleFor(command => command.Key)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ActivityTypeFieldMessages.KeyRequired)
            .Must(key => key.Trim().Length <= ActivityTypeFieldMessages.KeyMaxLength).WithMessage(ActivityTypeFieldMessages.KeyTooLong);

        RuleFor(command => command.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ActivityTypeFieldMessages.NameRequired)
            .Must(name => name.Trim().Length <= ActivityTypeFieldMessages.NameMaxLength).WithMessage(ActivityTypeFieldMessages.NameTooLong);

        // T398 fix (N-1): a description past its column was a database failure, not a refusal.
        RuleFor(command => command.Description)
            .Must(description => description is null || description.Trim().Length <= ActivityTypeFieldMessages.DescriptionMaxLength)
            .WithMessage(ActivityTypeFieldMessages.DescriptionTooLong);
    }
}

public sealed class SaveActivityTypeDraftCommandHandler : IRequestHandler<SaveActivityTypeDraftCommand, ActivityTypeEditorDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IUserAdministrationService _users;

    public SaveActivityTypeDraftCommandHandler(IApplicationDbContext dbContext, IUserAdministrationService users)
    {
        _dbContext = dbContext;
        _users = users;
    }

    /// <remarks>
    /// <para>
    /// Every check runs before the first mutation, and the order is load-bearing (T122). The audit pipeline's catch
    /// saves this request's DbContext, so anything left dirty when a check throws is COMMITTED. Before T122 a new
    /// type was <c>Add</c>ed before the scope guard ran, so an InstitutionalAdmin's refused create committed a
    /// blank-named, Version-0 Global type that squatted the key, and a seeder skips keys that already exist. The
    /// metadata was also written before the DSL parse, so a malformed draft committed a rename.
    /// </para>
    /// <para>
    /// The scope guards run before any parse or lookup, so an out-of-scope caller learns nothing about the
    /// vocabulary and is refused as unauthorised whatever else is wrong with the request.
    /// </para>
    /// </remarks>
    public async Task<ActivityTypeEditorDto> Handle(SaveActivityTypeDraftCommand request, CancellationToken cancellationToken)
    {
        ActivityType? existing = null;
        var normalizedKey = request.Key.Trim();
        var mode = ActivityTypeWriteMode.Full;

        if (request.ActivityTypeId is > 0)
        {
            existing = await _dbContext.Set<ActivityType>()
                .Include(entity => entity.Versions)
                .SingleOrDefaultAsync(entity => entity.Id == request.ActivityTypeId.Value, cancellationToken)
                ?? throw new InvalidOperationException("The activity type could not be found.");

            mode = await ActivityTypeScopeGuard.EnsureCallerCanWriteAsync(_dbContext, request.Principal, existing, existing.Scope, existing.ScopeId, cancellationToken);
        }

        // The requested new scope (which may differ from the existing) must also be within the
        // caller's reach — InstitutionalAdmin cannot retarget a type into another institution
        // or up to Global. (A system-managed type is judged by its own scope; its words-only save refuses a new one.)
        await ActivityTypeScopeGuard.EnsureCallerCanWriteAsync(_dbContext, request.Principal, existing, request.Scope, request.ScopeId, cancellationToken);

        if (mode == ActivityTypeWriteMode.WordingOnly)
        {
            return await SaveWordingAsync(request, existing!, normalizedKey, cancellationToken);
        }

        if (existing is not null)
        {
            if (existing.Version > 0 && !string.Equals(existing.Key, normalizedKey, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Published activity type keys cannot be changed.");
            }
        }
        else if (await _dbContext.Set<ActivityType>().AnyAsync(entity => entity.Key == normalizedKey, cancellationToken))
        {
            // Under Key (T398, S10, R3-C22), still before anything is staged.
            throw new FieldRefusalException(nameof(SaveActivityTypeDraftCommand.Key), ActivityTypeFieldMessages.KeyTaken(normalizedKey));
        }

        // T18 (flow 21, lane D; S13): a name another type the caller can read already holds, under Name, still before
        // anything is staged. Full-mode saves only (a words-only save cannot rename), the type itself excluded.
        // Only a new type, or a name changed (the lane D review): a type that already shares a name stays saveable.
        if (existing is null || !string.Equals(existing.Name.Trim(), request.Name.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            await EnsureNameFreeAsync(request.Principal, request.Name, existing?.Id, cancellationToken);
        }

        var wbaToolKey = await ResolveWbaToolKeyAsync(request.WbaToolKey, cancellationToken);

        var activityType = existing ?? new ActivityType
        {
            Key = normalizedKey,
            OwnerUserId = request.ActorUserId.Trim(),
            CreatedOn = DateTime.UtcNow
        };

        // Parses all four payloads before assigning any of them, so a malformed draft throws here with the entity
        // untouched. Nothing below this line can throw.
        // T179: the instrument is staged with the draft, as the schema is, and becomes the type's at publish. Until then
        // no activity is judged or labelled by it.
        activityType.SaveDraft(
            request.DraftSchemaJson,
            request.DraftWorkflowJson,
            request.DraftCreditRulesJson,
            request.DraftDisplayFieldsJson,
            request.ActorUserId,
            wbaToolKey);

        activityType.Key = normalizedKey;
        activityType.Name = request.Name.Trim();
        activityType.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        activityType.Scope = request.Scope;
        activityType.ScopeId = request.ScopeId;
        activityType.IsActive = request.IsActive;

        if (existing is null)
        {
            _dbContext.Set<ActivityType>().Add(activityType);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetActivityTypeEditorQueryHandler.ForCallerAsync(_dbContext, _users, request.Principal, activityType, cancellationToken);
    }

    /// <summary>
    /// A system-managed type's words-only save (T407, the operator's "wording only"): the draft is held to the published
    /// version, and anything beyond its words is refused, every place at once, before anything is staged. The display
    /// fields and the instrument are the published ones, never the caller's: the builder derives display fields from the
    /// form, which a release need not. See CUSTOMIZATION.md § "A system-managed type's words".
    /// </summary>
    private async Task<ActivityTypeEditorDto> SaveWordingAsync(
        SaveActivityTypeDraftCommand request,
        ActivityType existing,
        string normalizedKey,
        CancellationToken cancellationToken)
    {
        var places = new List<RefusalPlace>();
        if (!string.Equals(normalizedKey, existing.Key, StringComparison.Ordinal) ||
            !string.Equals(request.Name.Trim(), existing.Name, StringComparison.Ordinal) ||
            !string.Equals(NullIfBlank(request.Description), NullIfBlank(existing.Description), StringComparison.Ordinal) ||
            request.Scope != existing.Scope ||
            request.ScopeId != existing.ScopeId ||
            request.IsActive != existing.IsActive ||
            !string.Equals(WbaTool.NormalizeKey(request.WbaToolKey), existing.WbaToolKey, StringComparison.Ordinal))
        {
            places.Add(new RefusalPlace(RefusalTab.Details, RefusalKind.Other, ActivityTypeFieldMessages.WordingOnlyDetails));
        }

        places.AddRange(SystemManagedWording.Problems(existing, request.DraftSchemaJson, request.DraftWorkflowJson, request.DraftCreditRulesJson));
        if (places.Count > 0)
        {
            throw new ActivityTypeDraftRefusedException(places);
        }

        // Parses and stages as any save does: a payload that does not parse is refused here in its own words.
        existing.SaveDraft(
            request.DraftSchemaJson,
            request.DraftWorkflowJson,
            request.DraftCreditRulesJson,
            existing.DisplayFieldsJson,
            request.ActorUserId,
            existing.WbaToolKey);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetActivityTypeEditorQueryHandler.ForCallerAsync(_dbContext, _users, request.Principal, existing, cancellationToken);
    }

    /// <summary>
    /// T18 (flow 21, T420, lane D; build note 16, S13): refuses a name another type already holds, trimmed and compared
    /// ordinal ignoring case, among the types the caller's list shows (<see cref="ActivityTypeListRule" />). A type the caller
    /// cannot read may share the name: the rule covers the types the caller can read, and no unique index backs it (T423
    /// holds the rest).
    /// </summary>
    private async Task EnsureNameFreeAsync(ClaimsPrincipal principal, string requestedName, int? ownId, CancellationToken cancellationToken)
    {
        var name = requestedName.Trim();
        if (name.Length == 0)
        {
            return;
        }

        // Compared here, ordinal ignoring case, not in SQL: Postgres's lower() and .NET's can disagree on accented letters
        // (the lane D review). The catalogue is small, so every other type's name is read.
        var others = (await _dbContext.Set<ActivityType>()
                .AsNoTracking()
                .Where(entity => ownId == null || entity.Id != ownId)
                .Select(entity => new { entity.Key, entity.Name, entity.Scope, entity.ScopeId, entity.IsActive, entity.Version })
                .ToListAsync(cancellationToken))
            .Where(entity => string.Equals(entity.Name.Trim(), name, StringComparison.OrdinalIgnoreCase))
            .OrderBy(entity => entity.Key, StringComparer.Ordinal)
            .ToList();
        if (others.Count == 0)
        {
            return;
        }

        var targets = await ActivityTypeAdminScope.ScopeTargetsAsync(
            _dbContext, others.Select(other => (other.Scope, other.ScopeId)).ToList(), cancellationToken);
        foreach (var other in others)
        {
            var target = targets(other.Scope, other.ScopeId);
            if (ActivityTypeListRule.Shows(principal, other.Scope, other.ScopeId, target.OwningCollegeId, other.IsActive, other.Version))
            {
                throw new FieldRefusalException(
                    nameof(SaveActivityTypeDraftCommand.Name),
                    ActivityTypeFieldMessages.NameTaken(
                        other.Key, ActivityTypeListRule.OwnerWords(ActivityTypeAdminScope.OwnerOf(other.Scope, target)), name));
            }
        }
    }

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>
    /// The normalised key, or null for "Not a WBA instrument". A key the vocabulary does not hold is refused: a
    /// recognised-but-unknown key would be NotPermitted on every EPA that has a tool list, so the type could never
    /// be filed against any of them, and nothing would say why.
    /// </summary>
    private async Task<string?> ResolveWbaToolKeyAsync(string? requestedKey, CancellationToken cancellationToken)
    {
        var key = WbaTool.NormalizeKey(requestedKey);
        if (key is null)
        {
            return null;
        }

        if (!await _dbContext.Set<WbaTool>().AnyAsync(tool => tool.Key == key, cancellationToken))
        {
            throw new InvalidOperationException($"'{key}' is not a workplace-based assessment instrument Wombat knows.");
        }

        return key;
    }
}
