using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Curricula;
using Wombat.Application.Features.EntrustmentDecisions;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.EntrustmentDecisions;

namespace Wombat.Infrastructure.Reporting;

internal sealed partial class PortfolioPdfService
{
    /// <summary>
    /// Section 1's data (T405, flow 20, lane A): every STAR on record for the trainee, whatever its status, each with its
    /// status on the record day (cdS7) and, once no longer in force, since when and why (T7); and the scales of their
    /// levels, for one key per scale (Q23). STARs are standing decisions, so the export's period does not limit them.
    /// </summary>
    /// <param name="epaNames">An ended programme's EPA names (T436, <see cref="ProgrammeItems.EndedEpaNames" />).</param>
    private async Task<StarsSectionData> LoadStarsAsync(
        PortfolioExportRequest request,
        PortfolioFrameData frame,
        IReadOnlyDictionary<int, EndedEpaName> epaNames,
        CancellationToken cancellationToken)
    {
        var decisions = await _dbContext.Set<EntrustmentDecision>()
            .AsNoTracking()
            .Include(decision => decision.Epa)
            .Include(decision => decision.AuthorisedLevel)
            .Where(decision => decision.TraineeUserId == request.TraineeUserId)
            .ToListAsync(cancellationToken);

        // The revokers by name (T142): one read, through the shared name map.
        var names = await PortfolioPeople.LoadNamesAsync(
            _dbContext,
            decisions.Select(decision => decision.RevokedByUserId),
            cancellationToken);

        var rows = StarRows(decisions, names, frame.RecordDay, epaNames);
        var levels = await PortfolioLevels.LoadAsync(
            _dbContext,
            rows.Select(row => row.ScaleId),
            frame.SubSpecialityId,
            cancellationToken);

        return new StarsSectionData(rows, levels);
    }

    /// <summary>
    /// Each STAR as section 1 prints it, read on <paramref name="recordDay" />. A successor is looked up among the same
    /// trainee's STARs (a STAR is superseded only by one for the same trainee and EPA).
    /// </summary>
    /// <param name="epaNames">
    /// An ended programme's EPA names (T436): a STAR for an EPA on the list it ended with is named as the programme left
    /// it. Null or empty, the EPA's live name.
    /// </param>
    internal static IReadOnlyList<StarRow> StarRows(
        IReadOnlyCollection<EntrustmentDecision> decisions,
        IReadOnlyDictionary<string, string> names,
        DateOnly recordDay,
        IReadOnlyDictionary<int, EndedEpaName>? epaNames = null)
    {
        var byId = decisions.ToDictionary(decision => decision.Id);

        return decisions.Select(decision =>
        {
            var status = decision.EffectiveStatusOn(recordDay);
            var successor = decision.SupersededByDecisionId is { } successorId ? byId.GetValueOrDefault(successorId) : null;
            var revokedBy = decision.RevokedByUserId is { } revoker ? names.GetValueOrDefault(revoker, revoker) : null;

            var since = status == EntrustmentDecisionStatus.Superseded
                ? successor?.IssuedOn
                : StarWording.Since(status, decision.RevokedOn, decision.ExpiresOn);
            var whatHappened = status switch
            {
                EntrustmentDecisionStatus.Active => string.Empty,
                EntrustmentDecisionStatus.Superseded => EntrustmentSummaryComponent.SupersededLine(
                    decision.SupersededByDecisionId,
                    successor?.IssuedOn,
                    successor?.AuthorisedLevel?.Label,
                    decision.IssuedOn,
                    decision.IssuedByCommitteeReviewId,
                    decision.ExpiresOn),
                _ => StarWording.Why(status, revokedBy, decision.RevocationReason, decision.ExpiresOn)
            };

            var endedName = epaNames?.GetValueOrDefault(decision.EpaId);
            return new StarRow(
                decision.Id,
                endedName?.Code ?? decision.Epa.Code,
                endedName?.Title ?? decision.Epa.Title,
                decision.AuthorisedLevel.Label,
                decision.AuthorisedLevel.ScaleId,
                decision.IssuedOn,
                decision.ExpiresOn,
                decision.IssuedByCommitteeReviewId,
                status,
                since,
                whatHappened);
        }).ToList();
    }
}
