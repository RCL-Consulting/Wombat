using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Credit;
using Wombat.Domain.Epas;

namespace Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;

/// <summary>Lane D's part of the editor query (flow 21, T420): a new type copied from a published one.</summary>
public sealed partial class GetActivityTypeEditorQueryHandler
{
    /// <summary>
    /// A new type's editor whose draft is <paramref name="fromId" />'s published version (Q9, Q18, T17), or null (the page's
    /// Unavailable) for a source the chooser would not offer: none, system-managed, unpublished, or not on the caller's list
    /// (<see cref="ActivityTypeListRule" />, the list's own rule: Q18 (a); the editor's wider read is T422's).
    /// </summary>
    /// <remarks>
    /// T17: the copy carries every property of the published version (the form, the workflow, the credit rules and the
    /// display fields, as published), and nothing else: not the instrument, the key, the scope, the description or Active.
    /// It starts as a new type does (<see cref="NewTypeAsync" />): in the caller's first writable scope at its first target,
    /// Active ticked, its key blank, named "‹source› (copy)" (the check's nit, F13). Nothing is saved until Save draft.
    /// </remarks>
    private async Task<ActivityTypeEditorDto?> CopyAsync(int fromId, ClaimsPrincipal principal, CancellationToken cancellationToken)
    {
        var source = await _dbContext.Set<ActivityType>()
            .AsNoTracking()
            .SingleOrDefaultAsync(entity => entity.Id == fromId, cancellationToken);

        if (source is null
            || source.SystemManaged
            || source.Version <= 0
            || source.SchemaJson is null
            || source.WorkflowJson is null
            || source.CreditRulesJson is null)
        {
            return null;
        }

        var sourceTarget = await ActivityTypeAdminScope.ScopeTargetAsync(_dbContext, source.Scope, source.ScopeId, cancellationToken);
        if (!ActivityTypeListRule.Shows(principal, source.Scope, source.ScopeId, sourceTarget.OwningCollegeId, source.IsActive, source.Version))
        {
            return null;
        }

        var editor = await NewTypeAsync(principal, cancellationToken);
        var toolName = source.WbaToolKey is { } toolKey
            ? await _dbContext.Set<WbaTool>()
                .AsNoTracking()
                .Where(tool => tool.Key == toolKey)
                .Select(tool => tool.Name)
                .SingleOrDefaultAsync(cancellationToken) ?? toolKey
            : null;

        var schemaJson = source.SchemaJson;
        var workflowJson = source.WorkflowJson;
        var creditRulesJson = source.CreditRulesJson;
        var creditRules = ActivityTypeReadout.TryParse(() => CreditRulesParser.Parse(creditRulesJson));
        var itemNames = creditRules is not null
            ? await CreditItemNamesAsync(_dbContext, creditRules, cancellationToken)
            : new Dictionary<int, string>();
        return editor with
        {
            Name = $"{source.Name} (copy)",
            DraftSchemaJson = ActivityTypeReadout.LaidOutSchema(schemaJson),
            DraftWorkflowJson = ActivityTypeReadout.LaidOutWorkflow(workflowJson),
            DraftCreditRulesJson = ActivityTypeReadout.LaidOutCreditRules(creditRulesJson),
            DraftDisplayFieldsJson = source.DisplayFieldsJson,
            WorkflowRead = ActivityTypeReadout.Workflow(workflowJson, schemaJson),
            CreditRead = ActivityTypeReadout.Credit(creditRulesJson, schemaJson, itemNames),
            CurriculumItemNames = itemNames,
            CopiedFrom = new ActivityTypeCopySourceDto(
                source.Id,
                source.Name,
                ActivityTypeListRule.OwnerWords(ActivityTypeAdminScope.OwnerOf(source.Scope, sourceTarget)),
                toolName)
            {
                Version = source.Version
            }
        };
    }
}

/// <summary>
/// Which types the caller's activity-type list shows (flow 21, T420, lane D): the rule <c>ListActivityTypesAdminQuery</c>
/// filters by, for one type, so the copy's source (Q18) and the name rule (T18) admit exactly what the list does. A caller
/// other than an Administrator sees Global types, their own institution's and every College discipline's; of those, only
/// the ones <see cref="ActivityTypeAdminScope.MayRead" /> admits (a draft or inactive type only to whoever may write it).
/// </summary>
internal static class ActivityTypeListRule
{
    public static bool Shows(
        ClaimsPrincipal principal,
        ActivityScope scope,
        int? scopeId,
        int? owningCollegeId,
        bool isActive,
        int publishedVersion)
    {
        if (!principal.IsAdministrator())
        {
            var institutionId = principal.GetInstitutionId();
            var listed = scope switch
            {
                ActivityScope.Global or ActivityScope.Speciality or ActivityScope.SubSpeciality => true,
                ActivityScope.Institution => institutionId is int own && scopeId == own,
                _ => false
            };
            if (!listed)
            {
                return false;
            }
        }

        return ActivityTypeAdminScope.MayRead(principal, scope, scopeId, owningCollegeId, isActive, publishedVersion);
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
