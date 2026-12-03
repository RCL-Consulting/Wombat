using System.Security.Claims;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities;

namespace Wombat.Application.Features.Activities;

/// <summary>
/// Which activity types the caller may open in the builder: the one read rule of the builder's pages (T420, T422). The list
/// (<c>ListActivityTypesAdminQuery</c>) shows exactly these, the editor opens exactly these by id
/// (<c>GetActivityTypeEditorQuery</c>), the copy takes its source only from these (<c>?from=</c>, Q18), and the name
/// rule (T18) compares a new name only with these. A type outside it is flow 17's Unavailable, as an unknown id is
/// (CLAUDE.md § Roles: out of scope is not found). A parity test holds the editor to the list, caller by caller.
/// </summary>
/// <remarks>
/// <para>
/// <b>The rule.</b> An Administrator opens every type. Anyone else opens Global types, an InstitutionalAdmin's own
/// institution's types (<c>CanAccessInstitution</c>, role-aware as every institution gate is: the institution claim every
/// signed-in user carries, T113, makes nobody an institution's admin; T422 review) and every College discipline's
/// (disciplines are national, T091); and of those, only the ones <see cref="ActivityTypeAdminScope.MayRead" /> admits: an
/// active published type to anyone, a Global one to anyone, a draft or an inactive one only to whoever may write it.
/// </para>
/// <para>
/// <b>Decided with T422.</b> Until T422 the editor read by <see cref="ActivityTypeAdminScope.MayRead" /> alone, which admits
/// every active published type to anyone, so an admin of one institution could open, and copy, another institution's type
/// by its address though no list offered it. <see cref="ActivityTypeAdminScope.MayRead" /> stays the rule for the filing
/// page's read of a type's definition (<c>ForBuilder</c> false), which a registrar needs for any type they may file, and
/// which no builder page asks.
/// </para>
/// </remarks>
internal static class ActivityTypeListRule
{
    /// <summary>
    /// The rule, for a caller that has the College owning a speciality or sub-speciality target in hand (null for any
    /// other scope, or no such target): the list reads it once for all its rows.
    /// </summary>
    public static bool Shows(
        ClaimsPrincipal principal,
        ActivityScope scope,
        int? scopeId,
        int? owningCollegeId,
        bool isActive,
        int publishedVersion)
        => IsListedScope(principal, scope, scopeId)
           && ActivityTypeAdminScope.MayRead(principal, scope, scopeId, owningCollegeId, isActive, publishedVersion);

    /// <summary>
    /// <see cref="Shows" />, with the College that owns a speciality or sub-speciality read from the store only when the
    /// answer turns on it: one type opened by id.
    /// </summary>
    public static async Task<bool> ShowsAsync(
        IApplicationDbContext dbContext,
        ClaimsPrincipal principal,
        ActivityScope scope,
        int? scopeId,
        bool isActive,
        int publishedVersion,
        CancellationToken cancellationToken)
    {
        if (principal.IsAdministrator())
        {
            return true;
        }

        if (!IsListedScope(principal, scope, scopeId))
        {
            return false;
        }

        // Only a draft or an inactive type of a College discipline turns on the College that owns it. This fast path
        // mirrors ActivityTypeAdminScope.MayReadAsync's and must move with it.
        var owningCollegeId = (isActive && publishedVersion > 0) || scope is not (ActivityScope.Speciality or ActivityScope.SubSpeciality)
            ? null
            : (await ActivityTypeAdminScope.ScopeTargetAsync(dbContext, scope, scopeId, cancellationToken)).OwningCollegeId;

        return Shows(principal, scope, scopeId, owningCollegeId, isActive, publishedVersion);
    }

    /// <summary>
    /// Whether the type's scope is one the caller's list holds at all: every scope to an Administrator; to anyone else,
    /// Global, a College discipline, or, to an InstitutionalAdmin, their own institution.
    /// </summary>
    private static bool IsListedScope(ClaimsPrincipal principal, ActivityScope scope, int? scopeId)
    {
        if (principal.IsAdministrator())
        {
            return true;
        }

        return scope switch
        {
            ActivityScope.Global or ActivityScope.Speciality or ActivityScope.SubSpeciality => true,
            ActivityScope.Institution => scopeId is int institutionId && principal.CanAccessInstitution(institutionId),
            _ => false
        };
    }

    /// <summary>
    /// Whose a type is, in words, as the list's Set by names it: the institution by its name, the College by its short code,
    /// and the platform (NEW: no board draws a Global type's owner in a sentence).
    /// </summary>
    public static string OwnerWords(ActivityTypeOwnerDto owner) => owner.Kind switch
    {
        ActivityTypeOwnerKind.College => owner.Name ?? "its College",
        ActivityTypeOwnerKind.Institution => owner.Name ?? "its institution",
        _ => "the platform"
    };
}
