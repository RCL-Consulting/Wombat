using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;
using Wombat.Domain.Activities;
using Wombat.Domain.Institutions;

namespace Wombat.Application.Features.Activities;

/// <summary>
/// Who may write an activity type, and in which scopes they may put one (T300). The builder's commands refuse by
/// <see cref="MayWriteAsync" /> (<see cref="ActivityTypeScopeGuard" />), and its pages offer by the same two methods: the
/// editor's and the list's <c>CanWrite</c>, and the editor's Scope picker, which lists <see cref="WritableScopesAsync" />.
/// So a page offers exactly what the commands accept (DESIGN.md § Table system, T211), as <c>CurriculumAdminScope</c> does
/// for the curriculum pages.
/// </summary>
/// <remarks>
/// <para>
/// <b>The rule.</b> An Administrator writes every type. A Global type is the Administrator's alone. An Institution type is
/// its institution's: the InstitutionalAdmin of that institution writes it. A Speciality or SubSpeciality type is the
/// College's that owns the discipline, since disciplines are national (T091): that College's CollegeAdmin writes it. Each
/// role is judged only with its own claim, as <c>CanAccessInstitution</c> and <c>CanAccessCollege</c> judge it: every
/// signed-in user carries an institution claim (T113), and it makes nobody an InstitutionalAdmin.
/// </para>
/// <para>
/// <b>Decided with T300: the College writes its instruments in the builder.</b> The rule named the College as the author
/// of its disciplines' types from T091, but only an Administrator could open the builder, so the College could change
/// none of its own instruments. T300 admits the CollegeAdmin to both builder pages (<c>NationalCatalogueAccess</c>).
/// Rejected: narrowing the Speciality and SubSpeciality cases to the Administrator, so that a College instrument changes
/// only by a seed release. What follows: a seeded type that anyone other than the seeder publishes is handed over, and
/// <c>ActivityTypeSeedRefresher</c> (T103) no longer refreshes it from its seed folder, and a draft saved on one pauses
/// its refresh until the draft is published or discarded. That hand-over is intended, and it is why a scenario replay
/// saves no draft on a seeded type.
/// </para>
/// <para>
/// Before T300 the builder offered Save draft, Publish and every editor to every caller its policy admitted, and a new
/// type every scope, defaulting to Global, so an InstitutionalAdmin was refused on a College instrument's every save and
/// on a new type's first. The College, which the rule names as the author of its disciplines' types, was not admitted to
/// the builder at all.
/// </para>
/// <para>
/// <b>A system-managed type is written by its release alone (T398, flow 17, Q9, T334).</b> <see cref="MayWrite" />
/// refuses one to everyone, the Administrator included: <c>msf_cpsa</c> and <c>learner_feedback_cpsa</c> are written by
/// the MSF and learner-feedback releases (T162), and a save in the builder handed them over and could change what a
/// release writes into. Reading is untouched (Q19): <see cref="MayRead" /> judges the scope rule alone, ignoring the
/// flag, so an inactive system-managed type stays readable to whoever read it before.
/// </para>
/// <para>
/// <b>Except its words (T407, the operator's "wording only", 2026-12-02).</b> Whoever the scope rule admits may change a
/// system-managed type's words, and only them (<see cref="MayEditWording" />): <see cref="ActivityTypeScopeGuard" />
/// answers <see cref="ActivityTypeWriteMode.WordingOnly" />, and Save draft and Publish then hold the draft to the published
/// version by <c>SystemManagedWording</c>. <see cref="MayWrite" /> stays false, so nothing else is offered.
/// </para>
/// </remarks>
public static class ActivityTypeAdminScope
{
    /// <summary>
    /// Whether the caller may write a type at this scope and target, given the College that owns the target when it is a
    /// speciality or sub-speciality (null otherwise, or when the target does not exist), and whether the type is
    /// system-managed (false for a new type, which has no row). The rule itself, without a read, for a caller that has
    /// looked the College up already: a list does it once for all its rows.
    /// </summary>
    public static bool MayWrite(ClaimsPrincipal principal, ActivityScope scope, int? scopeId, int? owningCollegeId, bool systemManaged)
        => !systemManaged && ScopeAdmits(principal, scope, scopeId, owningCollegeId);

    /// <summary>
    /// Whether the caller may change a system-managed type's words (T407): the scope rule, on a system-managed type only.
    /// False on any other type, whose writer <see cref="MayWrite" /> admits to everything.
    /// </summary>
    public static bool MayEditWording(ClaimsPrincipal principal, ActivityScope scope, int? scopeId, int? owningCollegeId, bool systemManaged)
        => systemManaged && ScopeAdmits(principal, scope, scopeId, owningCollegeId);

    /// <summary>
    /// <see cref="MayEditWording" />, with the College that owns a speciality or sub-speciality read from the store only
    /// when the answer turns on it.
    /// </summary>
    public static async Task<bool> MayEditWordingAsync(
        IApplicationDbContext dbContext,
        ClaimsPrincipal principal,
        ActivityScope scope,
        int? scopeId,
        bool systemManaged,
        CancellationToken cancellationToken)
        => systemManaged
           && (principal.IsAdministrator()
               || ScopeAdmits(principal, scope, scopeId, await OwningCollegeIdAsync(dbContext, scope, scopeId, cancellationToken)));

    /// <summary>
    /// Whether the caller may read the type's definition (T300, T211; T398, Q19): a published, active type is a form
    /// template any authenticated user must be able to read in order to log an activity against it (a trainee on
    /// /activities/new); a Global one is read by anyone; anything else, a draft or an inactive type, by whoever the scope
    /// rule admits to write it. The scope rule alone: whether the type is system-managed is not asked, so the write refusal
    /// of T334 hides nothing (Q19). The builder's pages open narrower than this, only what the caller's list shows
    /// (<see cref="ActivityTypeListRule" />, T422, which asks this rule last).
    /// </summary>
    public static bool MayRead(
        ClaimsPrincipal principal,
        ActivityScope scope,
        int? scopeId,
        int? owningCollegeId,
        bool isActive,
        int publishedVersion)
        => (isActive && publishedVersion > 0)
           || scope == ActivityScope.Global
           || ScopeAdmits(principal, scope, scopeId, owningCollegeId);

    /// <summary>
    /// <see cref="MayRead" />, with the College that owns a speciality or sub-speciality read from the store only when the
    /// answer turns on it.
    /// </summary>
    public static async Task<bool> MayReadAsync(
        IApplicationDbContext dbContext,
        ClaimsPrincipal principal,
        ActivityScope scope,
        int? scopeId,
        bool isActive,
        int publishedVersion,
        CancellationToken cancellationToken)
        => (isActive && publishedVersion > 0)
           || scope == ActivityScope.Global
           || principal.IsAdministrator()
           || ScopeAdmits(principal, scope, scopeId, await OwningCollegeIdAsync(dbContext, scope, scopeId, cancellationToken));

    /// <summary>
    /// The scope rule both <see cref="MayWrite" /> and <see cref="MayRead" /> judge by: an Administrator every target, an
    /// InstitutionalAdmin their own institution's, a CollegeAdmin their College's disciplines'.
    /// </summary>
    private static bool ScopeAdmits(ClaimsPrincipal principal, ActivityScope scope, int? scopeId, int? owningCollegeId)
    {
        if (principal.IsAdministrator())
        {
            return true;
        }

        return scope switch
        {
            ActivityScope.Global => false,
            ActivityScope.Institution => principal.IsInstitutionalAdmin()
                && principal.GetInstitutionId() is int institutionId
                && scopeId == institutionId,
            ActivityScope.Speciality or ActivityScope.SubSpeciality => owningCollegeId is int collegeId
                && principal.CanAccessCollege(collegeId),
            _ => false
        };
    }

    /// <summary>
    /// Whether the caller may write a type at this scope and target: <see cref="MayWrite" />, with the College that owns a
    /// speciality or sub-speciality read from the store. A new type passes <paramref name="systemManaged" /> false. It
    /// never throws for a refusal; <see cref="ActivityTypeScopeGuard" /> does, on false.
    /// </summary>
    public static async Task<bool> MayWriteAsync(
        IApplicationDbContext dbContext,
        ClaimsPrincipal principal,
        ActivityScope scope,
        int? scopeId,
        bool systemManaged,
        CancellationToken cancellationToken)
        => !systemManaged
           && (principal.IsAdministrator()
               || ScopeAdmits(principal, scope, scopeId, await OwningCollegeIdAsync(dbContext, scope, scopeId, cancellationToken)));

    /// <summary>
    /// Whose type it is, from its scope and its target as <see cref="ScopeTargetsAsync" /> reads it (T398, flow 17, Q7,
    /// Q12), so the list and the builder name an owner alike: the platform for Global; the College that owns a speciality
    /// or sub-speciality, by its short code; the institution, by its name. The name is null for a target that no longer
    /// exists.
    /// </summary>
    internal static ActivityTypeOwnerDto OwnerOf(ActivityScope scope, ScopeTarget target) => scope switch
    {
        ActivityScope.Speciality or ActivityScope.SubSpeciality => new ActivityTypeOwnerDto(ActivityTypeOwnerKind.College, target.OwningCollegeShortCode),
        ActivityScope.Institution => new ActivityTypeOwnerDto(ActivityTypeOwnerKind.Institution, target.Name),
        _ => new ActivityTypeOwnerDto(ActivityTypeOwnerKind.Platform, null)
    };

    /// <summary>
    /// Whose each of these types is, in the words the list's Set by and the copy chooser name an owner in
    /// (<see cref="OwnerOf" />, then <c>ActivityTypeListRule.OwnerWords</c>): the College by its short code, the institution
    /// by its name, "the platform"; with the discipline a College type is set for ("Paediatrics", "Paediatrics /
    /// Neonatology"), null for any other. For a reader outside the admin pages that must tell two types sharing a name
    /// apart (T423: the portfolio PDF's instrument headings). At most three queries, none for Global types alone.
    /// </summary>
    /// <remarks>
    /// It takes no principal and judges no access: it names the owner of whatever types it is given. A caller must already
    /// have authorised its reader to see those types' activities (the portfolio export reads only what
    /// <c>WhereReadableBy</c> admits), and must not use it to reveal types the reader could not otherwise see.
    /// </remarks>
    public static async Task<IReadOnlyDictionary<int, ActivityTypeOwnerWords>> OwnerWordsAsync(
        IApplicationDbContext dbContext,
        IReadOnlyCollection<(int ActivityTypeId, ActivityScope Scope, int? ScopeId)> types,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(types);
        var targets = await ScopeTargetsAsync(
            dbContext, types.Select(type => (type.Scope, type.ScopeId)).ToList(), cancellationToken);
        var words = new Dictionary<int, ActivityTypeOwnerWords>();
        foreach (var (id, scope, scopeId) in types)
        {
            var target = targets(scope, scopeId);
            words[id] = new ActivityTypeOwnerWords(
                ActivityTypeListRule.OwnerWords(OwnerOf(scope, target)),
                scope is ActivityScope.Speciality or ActivityScope.SubSpeciality ? target.Name : null);
        }

        return words;
    }

    /// <summary>
    /// The scopes the caller may put a type in, each with every target the caller may put it at, in the order the Scope
    /// picker offers them: Global, Institution, Speciality, SubSpeciality. Exactly the pairs <see cref="MayWriteAsync" />
    /// admits among the targets that exist. A scope with no target is left out, so an empty list means the caller may
    /// create no type at all.
    /// </summary>
    public static async Task<IReadOnlyList<ActivityTypeScopeChoiceDto>> WritableScopesAsync(
        IApplicationDbContext dbContext,
        ClaimsPrincipal principal,
        CancellationToken cancellationToken)
    {
        // Each role only with its own claim, as MayWrite reads them.
        var isAdministrator = principal.IsAdministrator();
        var institutionId = !isAdministrator && principal.IsInstitutionalAdmin() ? principal.GetInstitutionId() : null;
        var collegeId = !isAdministrator && principal.IsCollegeAdmin() ? principal.GetCollegeId() : null;

        var choices = new List<ActivityTypeScopeChoiceDto>();
        if (isAdministrator)
        {
            choices.Add(new ActivityTypeScopeChoiceDto(ActivityScope.Global, []));
        }

        if (isAdministrator || institutionId is not null)
        {
            AddIfAny(choices, ActivityScope.Institution, await dbContext.Set<Institution>()
                .AsNoTracking()
                .Where(entity => isAdministrator || entity.Id == institutionId)
                .OrderBy(entity => entity.Name)
                .Select(entity => new ActivityTypeScopeTargetDto(entity.Id, entity.Name))
                .ToListAsync(cancellationToken));
        }

        if (isAdministrator || collegeId is not null)
        {
            AddIfAny(choices, ActivityScope.Speciality, await dbContext.Set<Speciality>()
                .AsNoTracking()
                .Where(entity => isAdministrator || entity.CollegeId == collegeId)
                .OrderBy(entity => entity.Name)
                .Select(entity => new ActivityTypeScopeTargetDto(entity.Id, entity.Name) { OwningCollegeShortCode = entity.College.ShortCode })
                .ToListAsync(cancellationToken));

            AddIfAny(choices, ActivityScope.SubSpeciality, await dbContext.Set<SubSpeciality>()
                .AsNoTracking()
                .Where(entity => isAdministrator || entity.Speciality.CollegeId == collegeId)
                .OrderBy(entity => entity.Speciality.Name)
                .ThenBy(entity => entity.Name)
                .Select(entity => new ActivityTypeScopeTargetDto(entity.Id, entity.Speciality.Name + " / " + entity.Name)
                {
                    OwningCollegeShortCode = entity.Speciality.College.ShortCode
                })
                .ToListAsync(cancellationToken));
        }

        return choices;
    }

    /// <summary>
    /// The stored scope's target as a reader sees it: the institution's or the speciality's name, or "Speciality /
    /// Sub-speciality"; null for Global, or for a target that does not exist. <see cref="ScopeTargetsAsync" /> for one
    /// target, so the editor and the list name a target alike.
    /// </summary>
    internal static async Task<string?> ScopeTargetNameAsync(
        IApplicationDbContext dbContext,
        ActivityScope scope,
        int? scopeId,
        CancellationToken cancellationToken)
        => (await ScopeTargetAsync(dbContext, scope, scopeId, cancellationToken)).Name;

    /// <summary>
    /// One target as <see cref="ScopeTargetsAsync" /> reads it: its name, and the College that owns it with that College's
    /// short code where it is a speciality or sub-speciality (T398: the editor's owner, <see cref="OwnerOf" />). Every
    /// member null for Global, or for a target that does not exist.
    /// </summary>
    internal static async Task<ScopeTarget> ScopeTargetAsync(
        IApplicationDbContext dbContext,
        ActivityScope scope,
        int? scopeId,
        CancellationToken cancellationToken)
        => scopeId is null
            ? default
            : (await ScopeTargetsAsync(dbContext, [(scope, scopeId)], cancellationToken))(scope, scopeId);

    /// <summary>The College that owns a speciality or sub-speciality target; null for any other scope, or no such target.</summary>
    private static async Task<int?> OwningCollegeIdAsync(
        IApplicationDbContext dbContext,
        ActivityScope scope,
        int? scopeId,
        CancellationToken cancellationToken)
    {
        if (scopeId is not int id)
        {
            return null;
        }

        return scope switch
        {
            ActivityScope.Speciality => await dbContext.Set<Speciality>()
                .Where(entity => entity.Id == id)
                .Select(entity => (int?)entity.CollegeId)
                .SingleOrDefaultAsync(cancellationToken),
            ActivityScope.SubSpeciality => await dbContext.Set<SubSpeciality>()
                .Where(entity => entity.Id == id)
                .Select(entity => (int?)entity.Speciality.CollegeId)
                .SingleOrDefaultAsync(cancellationToken),
            _ => null
        };
    }

    /// <summary>
    /// Each target among these by name, as <see cref="ScopeTargetNameAsync" /> names one, with the College that owns it
    /// where it is a speciality or sub-speciality: read in at most three queries, as a lookup the list judges and labels
    /// every row by (<see cref="MayWrite" />) without a read per row. A target not among them, or that does not exist,
    /// has neither.
    /// </summary>
    internal static async Task<Func<ActivityScope, int?, ScopeTarget>> ScopeTargetsAsync(
        IApplicationDbContext dbContext,
        IReadOnlyCollection<(ActivityScope Scope, int? ScopeId)> targets,
        CancellationToken cancellationToken)
    {
        var institutionIds = IdsIn(targets, ActivityScope.Institution);
        var specialityIds = IdsIn(targets, ActivityScope.Speciality);
        var subSpecialityIds = IdsIn(targets, ActivityScope.SubSpeciality);

        var institutions = new Dictionary<int, ScopeTarget>();
        if (institutionIds.Count > 0)
        {
            institutions = await dbContext.Set<Institution>()
                .Where(entity => institutionIds.Contains(entity.Id))
                .Select(entity => new { entity.Id, entity.Name })
                .ToDictionaryAsync(entity => entity.Id, entity => new ScopeTarget(entity.Name, null, null), cancellationToken);
        }

        var specialities = new Dictionary<int, ScopeTarget>();
        if (specialityIds.Count > 0)
        {
            specialities = await dbContext.Set<Speciality>()
                .Where(entity => specialityIds.Contains(entity.Id))
                .Select(entity => new { entity.Id, entity.Name, entity.CollegeId, CollegeShortCode = entity.College.ShortCode })
                .ToDictionaryAsync(entity => entity.Id, entity => new ScopeTarget(entity.Name, entity.CollegeId, entity.CollegeShortCode), cancellationToken);
        }

        var subSpecialities = new Dictionary<int, ScopeTarget>();
        if (subSpecialityIds.Count > 0)
        {
            subSpecialities = await dbContext.Set<SubSpeciality>()
                .Where(entity => subSpecialityIds.Contains(entity.Id))
                .Select(entity => new
                {
                    entity.Id,
                    Name = entity.Speciality.Name + " / " + entity.Name,
                    entity.Speciality.CollegeId,
                    CollegeShortCode = entity.Speciality.College.ShortCode
                })
                .ToDictionaryAsync(entity => entity.Id, entity => new ScopeTarget(entity.Name, entity.CollegeId, entity.CollegeShortCode), cancellationToken);
        }

        return (scope, scopeId) =>
        {
            var byId = scope switch
            {
                ActivityScope.Institution => institutions,
                ActivityScope.Speciality => specialities,
                ActivityScope.SubSpeciality => subSpecialities,
                _ => null
            };

            return byId is not null && scopeId is int id && byId.TryGetValue(id, out var target) ? target : default;
        };
    }

    private static List<int> IdsIn(IEnumerable<(ActivityScope Scope, int? ScopeId)> targets, ActivityScope scope)
        => targets
            .Where(target => target.Scope == scope && target.ScopeId.HasValue)
            .Select(target => target.ScopeId!.Value)
            .Distinct()
            .ToList();

    private static void AddIfAny(List<ActivityTypeScopeChoiceDto> choices, ActivityScope scope, IReadOnlyList<ActivityTypeScopeTargetDto> targets)
    {
        if (targets.Count > 0)
        {
            choices.Add(new ActivityTypeScopeChoiceDto(scope, targets));
        }
    }
}

/// <summary>
/// A scope's target as <see cref="ActivityTypeAdminScope.ScopeTargetsAsync" /> reads it: its name as a reader sees it,
/// and the College that owns it, with that College's short code (T398, the owner's words), where it is a speciality or
/// sub-speciality. All null for a target that does not exist.
/// </summary>
internal readonly record struct ScopeTarget(string? Name, int? OwningCollegeId, string? OwningCollegeShortCode);

/// <summary>
/// Whose an activity type is, in words (T423): <see cref="ActivityTypeAdminScope.OwnerWordsAsync" />.
/// </summary>
/// <param name="Owner">The owner as the list's Set by names it, for a sentence: "CPSA", "Kgosi Kgari Teaching Hospital", "the platform".</param>
/// <param name="Discipline">
/// The speciality ("Paediatrics") or "Speciality / Sub-speciality" a College's type is set for; null for an institution's
/// or the platform's type, and for a target that no longer exists.
/// </param>
public sealed record ActivityTypeOwnerWords(string Owner, string? Discipline);

/// <summary>What a caller the guard admits may change (T407).</summary>
public enum ActivityTypeWriteMode
{
    /// <summary>Everything the builder writes: any type that is not system-managed.</summary>
    Full,

    /// <summary>
    /// A system-managed type's words alone: labels, help text, section titles and option labels, held to the published
    /// version by <c>SystemManagedWording</c>. Discard draft needs nothing more.
    /// </summary>
    WordingOnly
}

/// <summary>
/// Refuses a save, discard or publish the caller may not make: <see cref="ActivityTypeAdminScope.MayWriteAsync" />, thrown
/// on false (T300); on a system-managed type, <see cref="ActivityTypeAdminScope.MayEditWordingAsync" /> (T407), answering
/// <see cref="ActivityTypeWriteMode.WordingOnly" />. A read only, so every command asks it before its first mutation: the
/// audit pipeline's catch saves the request's context (T201).
/// </summary>
internal static class ActivityTypeScopeGuard
{
    /// <param name="activityType">
    /// The stored type the command acts on, or null for a new one. A system-managed type is judged by its own scope alone,
    /// whatever <paramref name="scope" /> asks for (a words-only save refuses a change of scope itself). Whoever that scope
    /// admits may change its words (T407); anyone else who may read it is refused in the release's words (T398, Q9, T334,
    /// N10), and an outsider sent the id of an inactive one learns nothing of it, not even its name, and is told the
    /// scope's words (T398 fix, code review N-2).
    /// </param>
    /// <returns>
    /// <see cref="ActivityTypeWriteMode.WordingOnly" /> on a system-managed type, which the save and the publish then hold to
    /// its words; <see cref="ActivityTypeWriteMode.Full" /> otherwise. A discard needs no more than the answer.
    /// </returns>
    public static async Task<ActivityTypeWriteMode> EnsureCallerCanWriteAsync(
        IApplicationDbContext dbContext,
        ClaimsPrincipal principal,
        ActivityType? activityType,
        ActivityScope scope,
        int? scopeId,
        CancellationToken cancellationToken)
    {
        if (activityType is { SystemManaged: true })
        {
            if (await ActivityTypeAdminScope.MayEditWordingAsync(
                    dbContext, principal, activityType.Scope, activityType.ScopeId, systemManaged: true, cancellationToken))
            {
                return ActivityTypeWriteMode.WordingOnly;
            }

            // The release's words, with the type's name, only to a caller who may open it in the builder (T422).
            if (await ActivityTypeListRule.ShowsAsync(
                    dbContext, principal, activityType.Scope, activityType.ScopeId, activityType.IsActive, activityType.Version, cancellationToken))
            {
                var writtenBy = SystemManagedReleases.WrittenBy(activityType.Key) ?? "a release of Wombat";
                throw new UnauthorizedAccessException(
                    $"Nothing was saved. {activityType.Name} is written by {writtenBy}, so it cannot be changed here.");
            }

            throw ScopeRefusal(activityType.Scope);
        }

        if (await ActivityTypeAdminScope.MayWriteAsync(dbContext, principal, scope, scopeId, systemManaged: false, cancellationToken))
        {
            return ActivityTypeWriteMode.Full;
        }

        throw ScopeRefusal(scope);
    }

    private static UnauthorizedAccessException ScopeRefusal(ActivityScope scope) => new(scope switch
    {
        ActivityScope.Global => "Only global administrators may edit a globally-scoped activity type.",
        ActivityScope.Institution => "You do not have permission to modify activity types in that institution.",
        ActivityScope.Speciality => "You do not have permission to modify activity types in that speciality.",
        ActivityScope.SubSpeciality => "You do not have permission to modify activity types in that sub-speciality.",
        _ => "Unknown activity-type scope."
    });
}
