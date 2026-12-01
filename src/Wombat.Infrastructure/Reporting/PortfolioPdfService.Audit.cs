using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Infrastructure.Reporting;

internal sealed partial class PortfolioPdfService
{
    /// <summary>
    /// Section 6's data (lane B): every recorded move of the file's activities, each mover by name (Q2), in the order made:
    /// the moment, then the move's id (cdS5).
    /// </summary>
    private async Task<AuditSectionData> LoadAuditAsync(
        PortfolioExportRequest request,
        PortfolioActivityRead read,
        CancellationToken cancellationToken)
    {
        _ = request;

        var names = await PortfolioPeople.LoadNamesAsync(
            _dbContext,
            read.Activities.SelectMany(activity => activity.Transitions).Select(transition => transition.ActorUserId),
            cancellationToken);

        // T220: the appendix names each state and move as the activity's page does, from the pinned workflow.
        var auditEntries = read.Activities
            .SelectMany(activity =>
            {
                var workflow = read.Workflows[(activity.ActivityTypeId, activity.SchemaVersion)];
                return activity.Transitions.Select(transition => new AuditEntry(
                    activity.ActivityType.Name,
                    activity.Id,
                    PinnedWorkflows.StateLabel(workflow, transition.FromState),
                    PinnedWorkflows.StateLabel(workflow, transition.ToState),
                    PinnedWorkflows.TransitionLabel(workflow, transition.TransitionKey),
                    transition.ActorUserId,
                    transition.OccurredOn,
                    transition.Id,
                    names.GetValueOrDefault(transition.ActorUserId),
                    string.Equals(transition.TransitionKey, Workflow.CreateTransitionKey, StringComparison.Ordinal)));
            })
            .OrderBy(entry => entry.OccurredOn)
            .ThenBy(entry => entry.MoveId)
            .ToList();

        return new AuditSectionData(auditEntries);
    }
}
