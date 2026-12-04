using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Security;
using Wombat.Domain.Activities;

namespace Wombat.Application.Features.Activities;

/// <summary>
/// D62 (T146): a type that declares credit is filed only about a registrar whose programme lies inside the type's
/// scope. The one predicate the type menu (<c>ListActivityTypesQuery</c>), the create and the filing move of a draft
/// (<c>ActivityService</c>) all ask, so the menu never offers what the write path refuses.
/// </summary>
/// <remarks>
/// <para>
/// Credit resolves its items from the SUBJECT's curriculum, whatever the type's scope, so until D62 a type's scope was
/// only a menu filter on the caller's claims: a Speciality-scoped General Medicine ACAT (unkeyed, so unrestricted by the
/// tool lists, D21) filed about a paediatric registrar credited the paediatric curriculum. Now the scope binds what a
/// crediting type may credit.
/// </para>
/// <para>
/// The programme is the trainee's preferred profile (<see cref="TraineeScopeResolver.ResolveAsync" />), the one credit
/// reads (<c>CreditTargetResolver.PickProfileAsync</c>). The comparisons: Global passes; Institution is the profile's
/// institution; Speciality is the curriculum's sub-speciality's speciality; SubSpeciality is the curriculum's
/// sub-speciality. A level that does not resolve matches nothing.
/// </para>
/// <para>
/// A type that credits nothing, and a subject with no profile, are not narrowed: neither can credit a curriculum.
/// (A create needs an active profile anyway, D55, so the second matters only to the menu.)
/// </para>
/// </remarks>
public static class ActivityTypeCreditScope
{
    /// <summary>Whether a type of this scope may credit a programme in this place.</summary>
    public static bool Covers(
        ActivityScope scope,
        int? scopeId,
        int? institutionId,
        int? specialityId,
        int? subSpecialityId)
        => scope switch
        {
            ActivityScope.Global => true,
            ActivityScope.Institution => scopeId.HasValue && institutionId == scopeId,
            ActivityScope.Speciality => scopeId.HasValue && specialityId == scopeId,
            ActivityScope.SubSpeciality => scopeId.HasValue && subSpecialityId == scopeId,
            _ => false
        };

    /// <summary>
    /// Whether a type of this scope, declaring credit or not, may be filed about a registrar on this programme.
    /// </summary>
    /// <param name="declaresCredit">
    /// Whether the type's credit rules (of the version a filing would be pinned to) carry a non-empty
    /// <c>counts_for</c> (<see cref="EncounterDatePolicy.CanCredit" />).
    /// </param>
    /// <param name="programme">The subject's programme, or null when they hold no profile.</param>
    public static bool Admits(ActivityScope scope, int? scopeId, bool declaresCredit, TraineeScope? programme)
        => !declaresCredit ||
           programme is null ||
           Covers(scope, scopeId, programme.InstitutionId, programme.SpecialityId, programme.SubSpecialityId);

    /// <summary>The subject's programme, as credit reads it: their preferred profile, or null when they hold none.</summary>
    public static Task<TraineeScope?> ProgrammeOfAsync(
        IApplicationDbContext dbContext,
        string subjectUserId,
        CancellationToken cancellationToken)
        => TraineeScopeResolver.ResolveAsync(dbContext, subjectUserId, cancellationToken);

    /// <summary>
    /// Refuses a crediting type filed about a registrar whose programme lies outside its scope. Before any mutation, so
    /// the refusal leaves nothing for the audit pipeline to commit. The words name the type, never an id.
    /// </summary>
    public static async Task EnsureAdmitsAsync(
        IApplicationDbContext dbContext,
        ActivityType activityType,
        string? creditRulesJson,
        string subjectUserId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(activityType);

        // Global needs no programme read, and a type inside the scope needs no rules read: the rules are parsed only for
        // a type that would otherwise be refused.
        if (activityType.Scope == ActivityScope.Global)
        {
            return;
        }

        var programme = await ProgrammeOfAsync(dbContext, subjectUserId, cancellationToken);
        if (Admits(activityType.Scope, activityType.ScopeId, declaresCredit: true, programme))
        {
            return;
        }

        if (EncounterDatePolicy.CanCredit(creditRulesJson))
        {
            throw new InvalidOperationException(OutsideScope(activityType.Name, activityType.Scope));
        }
    }

    /// <summary>The refusal's words: the type by name, and why, with no raw id.</summary>
    public static string OutsideScope(string typeName, ActivityScope scope)
        => scope == ActivityScope.Institution
            ? $"'{typeName}' belongs to another institution, so it cannot count towards this registrar's programme " +
              "and cannot be filed about them."
            : $"'{typeName}' belongs to another discipline, so it cannot count towards this registrar's curriculum " +
              "and cannot be filed about them.";
}
