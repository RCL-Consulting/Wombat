using Wombat.Application.Features.Reporting;

namespace Wombat.Application.Features.DataRights;

public interface IAccessReportBuilder
{
    /// <summary>
    /// Builds a data-subject's download: data-export.json and the data-export summary, zipped.
    /// </summary>
    /// <param name="userId">The data subject: the request's requester.</param>
    /// <param name="request">
    /// The Access or Export request the download answers (T405, flow 20, cdS4): the summary's request box names its own
    /// type and when it was made.
    /// </param>
    Task<AccessExportResult> BuildAsync(string userId, DataExportRequestRef request, CancellationToken cancellationToken);
}
