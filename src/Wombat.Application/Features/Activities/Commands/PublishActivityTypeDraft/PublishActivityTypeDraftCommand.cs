using System.Security.Claims;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Activities.Commands.SaveActivityTypeDraft;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;
using Wombat.Application.Features.Epas;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Application.Features.Activities.Commands.PublishActivityTypeDraft;

/// <summary>
/// No validator: ActivityTypeId is a non-nullable int (structural guarantee); ActorUserId is
/// the authenticated user's ID set by the caller — validated by Identity middleware, not here.
/// </summary>
[NoValidator]
public sealed record PublishActivityTypeDraftCommand(
    int ActivityTypeId,
    string ActorUserId,
    ClaimsPrincipal Principal) : IRequest<ActivityTypeEditorDto>;

public sealed class PublishActivityTypeDraftCommandHandler : IRequestHandler<PublishActivityTypeDraftCommand, ActivityTypeEditorDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IUserAdministrationService _users;
    private readonly IEntrustmentScaleLock _scaleLock;

    public PublishActivityTypeDraftCommandHandler(
        IApplicationDbContext dbContext,
        IUserAdministrationService users,
        IEntrustmentScaleLock scaleLock)
    {
        _dbContext = dbContext;
        _users = users;
        _scaleLock = scaleLock;
    }

    public async Task<ActivityTypeEditorDto> Handle(PublishActivityTypeDraftCommand request, CancellationToken cancellationToken)
    {
        var activityType = await _dbContext.Set<ActivityType>()
            .Include(entity => entity.Versions)
            .SingleOrDefaultAsync(entity => entity.Id == request.ActivityTypeId, cancellationToken)
            ?? throw new InvalidOperationException("The activity type could not be found.");

        var mode = await ActivityTypeScopeGuard.EnsureCallerCanWriteAsync(_dbContext, request.Principal, activityType, activityType.Scope, activityType.ScopeId, cancellationToken);

        // T407: a system-managed type publishes its words alone. Asked again of the staged draft, against the version
        // published now, so a draft saved before a release republished the type cannot publish the old form back over it.
        if (mode == ActivityTypeWriteMode.WordingOnly && activityType.HasDraft)
        {
            var places = SystemManagedWording.Problems(
                activityType, activityType.StagingSchemaJson!, activityType.StagingWorkflowJson!, activityType.StagingCreditRulesJson!);
            if (places.Count > 0)
            {
                throw new ActivityTypeDraftRefusedException(places);
            }

            // Canonical to canonical: both are jsonb, rendered by PostgreSQL (CLAUDE.md).
            if (!string.Equals(
                    ActivityType.NormalizeDisplayFieldsJson(activityType.StagingDisplayFieldsJson ?? "[]"),
                    ActivityType.NormalizeDisplayFieldsJson(activityType.DisplayFieldsJson),
                    StringComparison.Ordinal)
                || !string.Equals(activityType.StagingWbaToolKey, activityType.WbaToolKey, StringComparison.Ordinal))
            {
                throw new ActivityTypeDraftRefusedException(
                    [new RefusalPlace(RefusalTab.Details, RefusalKind.Other, ActivityTypeFieldMessages.WordingOnlyDetails)]);
            }
        }

        // T253 review: a draft may bind a scale deleted since it was saved (the delete asks only about published
        // versions), and publishing it would leave the new version's field with no ladder from its first activity on.
        // Asked before PublishDraft, the first mutation, because the audit pipeline's catch saves this context. With no
        // draft, PublishDraft refuses on its own. The draft is checked whole first (CheckDraft, assigning nothing), so a
        // staged draft wrong on a tab is refused as PublishDraft refuses it, every place at once, before the scale's
        // question (the fix pass, N-3).
        //
        // T271: the scales the draft binds are held shared until the publish commits, and the check is asked under the
        // hold, so a delete of one of them cannot pass its own check (no published version binds it) in between. A delete
        // that came first is waited for, and its scale is then found gone; one that comes second waits for this publish
        // and then finds the new version binding its scale (IEntrustmentScaleLock). Taken among the reads, before the
        // first mutation: a hold that fails leaves nothing for the audit pipeline's catch to commit.
        await using var scaleHold = await HoldBoundScalesAsync(activityType, cancellationToken);
        if (activityType.HasDraft)
        {
            await EntrustmentScaleBindings.ThrowIfAFieldBindsNoScaleAsync(_dbContext, activityType.CheckDraft(), cancellationToken);
        }

        activityType.PublishDraft(request.ActorUserId);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await scaleHold.CommitAsync(cancellationToken);

        return await GetActivityTypeEditorQueryHandler.ForCallerAsync(_dbContext, _users, request.Principal, activityType, cancellationToken);
    }

    /// <summary>
    /// Holds the scales the draft's fields bind, by the one binding rule (<see cref="EntrustmentScaleBindings.ResolveAsync" />).
    /// A key that binds nothing holds nothing: the check under the hold refuses it.
    /// </summary>
    private async Task<ICreditHold> HoldBoundScalesAsync(ActivityType activityType, CancellationToken cancellationToken)
    {
        if (!activityType.HasDraft)
        {
            return await _scaleLock.HoldForBindingAsync([], cancellationToken);
        }

        var keys = activityType.CheckDraft().Sections
            .SelectMany(section => section.Fields)
            .Select(field => field.ScaleKey)
            .Where(key => !string.IsNullOrWhiteSpace(key))
            .ToList();
        var resolved = keys.Count == 0
            ? new Dictionary<string, int>()
            : await EntrustmentScaleBindings.ResolveAsync(_dbContext, keys, cancellationToken);
        return await _scaleLock.HoldForBindingAsync(resolved.Values.Distinct().ToList(), cancellationToken);
    }
}
