using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Application.Features.CommitteeDecisions;

/// <summary>The one mapping of a panel to its form's DTO, and what counts as a review still open before it.</summary>
internal static class DecisionPanelReads
{
    /// <summary>
    /// The states of a review still open before a panel: scheduled, in progress, or decided and awaiting ratification. A
    /// panel's page lists the reviews in them as its open reviews (<c>GetDecisionPanelByIdQuery</c>, T364).
    /// </summary>
    internal static readonly CommitteeReviewState[] OpenStates =
        [CommitteeReviewState.Scheduled, CommitteeReviewState.InProgress, CommitteeReviewState.Decided];

    /// <summary>The panel form's DTO.</summary>
    public static DecisionPanelDetailDto ToDetailDto(DecisionPanel panel)
        => new(
            panel.Id,
            panel.Name,
            panel.Scope,
            panel.InstitutionId,
            panel.SpecialityId,
            panel.Members
                .OrderBy(member => member.Role)
                .ThenBy(member => member.UserId, StringComparer.Ordinal)
                .Select(member => new DecisionPanelMemberDto(member.Id, member.UserId, member.Role))
                .ToArray());
}
