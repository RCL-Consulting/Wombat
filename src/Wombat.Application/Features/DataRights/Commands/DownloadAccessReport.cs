using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.DataRights;
using Wombat.Domain.Reporting;

namespace Wombat.Application.Features.DataRights.Commands;

/// <summary>
/// Downloads a completed Access or Export request's data: data-export.json and the data-export summary, zipped. A command
/// since T405 (flow 20, Q8): each download records the summary it produced by its SHA-256, so Verify answers for it.
/// </summary>
/// <remarks>
/// Its route is a GET (<c>/account/data-rights/download/{id}</c>), so a link from another site could add a row; the row
/// records a file Wombat really produced for its owner's session, and only adds to Verify's count (build-plan B3).
/// </remarks>
public sealed record DownloadAccessReportCommand(
    Guid RequestId,
    ClaimsPrincipal Principal) : IRequest<AccessExportResult>;

public sealed class DownloadAccessReportCommandValidator : AbstractValidator<DownloadAccessReportCommand>
{
    public DownloadAccessReportCommandValidator()
    {
        RuleFor(command => command.RequestId).NotEmpty();
        RuleFor(command => command.Principal).NotNull();
    }
}

public sealed class DownloadAccessReportCommandHandler : IRequestHandler<DownloadAccessReportCommand, AccessExportResult>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IAccessReportBuilder _reportBuilder;

    public DownloadAccessReportCommandHandler(IApplicationDbContext dbContext, IAccessReportBuilder reportBuilder)
    {
        _dbContext = dbContext;
        _reportBuilder = reportBuilder;
    }

    public async Task<AccessExportResult> Handle(DownloadAccessReportCommand request, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.Set<DataRightsRequest>()
            .FirstOrDefaultAsync(r => r.Id == request.RequestId, cancellationToken)
            ?? throw new InvalidOperationException("Data rights request not found.");

        // Authorize BEFORE the state checks, so a caller who may not have this request cannot learn
        // its type or whether it has completed.
        DataRightsAuthorization.DemandExportAccess(request.Principal, entity);

        if (entity.Type is not (DataRightsRequestType.Access or DataRightsRequestType.Export))
            throw new InvalidOperationException("This request is not an access or export request.");

        if (entity.Status != DataRightsRequestStatus.Completed)
            throw new InvalidOperationException("The request must be approved and completed before the report can be downloaded.");

        var result = await _reportBuilder.BuildAsync(
            entity.RequesterUserId,
            new DataExportRequestRef(entity.Id, entity.Type, entity.RequestedOn),
            cancellationToken);

        // The summary is recorded only when it was made; a zip holding data-export.json alone has nothing to verify (Q8).
        if (result.SummaryContentHash is { } hash)
        {
            _dbContext.Set<PortfolioExport>().Add(new PortfolioExport
            {
                TraineeUserId = entity.RequesterUserId,
                ExportedByUserId = request.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty,
                ExportedOn = result.ProducedOnUtc,
                ContentHash = hash,
                FileName = AccessExportResult.SummaryFileName,
                Kind = ProducedDocumentKind.DataExportSummary,
                DataRightsRequestId = entity.Id,
                ArchiveFileName = result.FileName
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return result;
    }
}
