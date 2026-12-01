using Wombat.Application.Features.MultiSourceFeedback;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// Section 5's data (T405, flow 20, lane A): the released feedback reports about the trainee, aggregate only, in print order,
/// each with its releaser's name (cdS12).
/// </summary>
internal sealed record MsfSectionData(List<MsfCampaignAggregateReportDto> Reports)
{
    /// <summary>Newest release first, then by campaign id, newest first (T25, cdS5).</summary>
    public static List<MsfCampaignAggregateReportDto> PrintOrder(IEnumerable<MsfCampaignAggregateReportDto> reports)
        => reports
            .OrderByDescending(report => report.ReleasedOn)
            .ThenByDescending(report => report.CampaignId)
            .ToList();
}
