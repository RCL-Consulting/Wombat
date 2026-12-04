using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Curricula;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.MultiSourceFeedback;

namespace Wombat.Infrastructure.Reporting;

internal sealed partial class PortfolioPdfService
{
    /// <summary>
    /// Section 5's data (T405, flow 20, lane A): each released feedback report about the trainee, newest release first, then
    /// by campaign id (T25), with who released it by name (cdS12). Like the STARs, not limited by the export's period.
    /// </summary>
    private async Task<MsfSectionData> LoadMsfAsync(
        PortfolioExportRequest request,
        PortfolioFrameData frame,
        IReadOnlyDictionary<int, EndedEpaName> epaNames,
        CancellationToken cancellationToken)
    {
        _ = frame;

        var msfCampaigns = await _dbContext.Set<MsfCampaign>()
            .AsNoTracking()
            .Include(campaign => campaign.Template)
                .ThenInclude(template => template.Questions)
            .Include(campaign => campaign.Invitations)
            .Include(campaign => campaign.Responses)
                .ThenInclude(response => response.Answers)
            // MsfAggregationService's very first act is to group responses by
            // `response.Invitation.RespondentCategory`, and this second Responses chain is what makes
            // that navigation non-null. It was missing, and the export threw a NullReferenceException
            // for any trainee with a released campaign — invisible until now only because no released
            // campaign existed on a database anyone exported from. Found browser-verifying T121; the
            // campaign a release creates is the first one most portfolios will ever hold.
            .Include(campaign => campaign.Responses)
                .ThenInclude(response => response.Invitation)
            // T121: MsfAggregationService reads the coverage to report what the campaign was evidence
            // for. Without this Include the navigation comes back empty and the printed portfolio
            // silently drops the EPA list while the activities section prints the per-EPA records.
            .Include(campaign => campaign.CoveredEpas)
                .ThenInclude(covered => covered.Epa)
            .Where(campaign => campaign.SubjectUserId == request.TraineeUserId)
            .Where(campaign => campaign.State == MsfCampaignState.Released)
            .ToListAsync(cancellationToken);

        // Which declared EPAs each campaign recorded, from its evidence rows, as every other reader of coverage has it
        // (T186). Not the per-EPA stamp, which a campaign released before it existed does not carry. Each campaign is read
        // from the type its own kind's release writes, so learner feedback from its learner_feedback_cpsa rows (T164).
        var recordedMsfEpas = await MsfCampaignCoverage.RecordedEpasAsync(
            _dbContext,
            request.TraineeUserId,
            msfCampaigns.Select(campaign => (campaign.Id, campaign.State, campaign.Template.Kind)),
            cancellationToken);

        var msfReports = msfCampaigns
            .Select(campaign => _msfAggregationService.BuildReport(campaign, recordedMsfEpas[campaign.Id]))
            .ToList();

        // The releasers by name (T142, cdS12), in one read through the shared name map.
        var names = await PortfolioPeople.LoadNamesAsync(
            _dbContext,
            msfReports.Select(report => report.ReleasedByUserId),
            cancellationToken);

        return new MsfSectionData(MsfSectionData.PrintOrder(msfReports
            .Select(report => report with
            {
                ReleasedByName = report.ReleasedByUserId is { } releaser ? names.GetValueOrDefault(releaser, releaser) : null,
                // T436: an EPA on the list an ended programme ended with, as the programme left it.
                CoveredEpas = report.CoveredEpas
                    .Select(epa => epaNames.GetValueOrDefault(epa.EpaId) is { } ended
                        ? epa with { Code = ended.Code, Title = ended.Title }
                        : epa)
                    .ToList()
            })));
    }
}
