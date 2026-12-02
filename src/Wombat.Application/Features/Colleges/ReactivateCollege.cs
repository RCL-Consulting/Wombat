using System.Security.Claims;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Institutions;

namespace Wombat.Application.Features.Colleges;

/// <summary>
/// Makes an inactive College active again, so a new invitation can name it once more. The Administrator's alone, as
/// deactivating is. Until T401 a save with Active ticked did this; each state change is now one command, as an
/// institution's is (T302, flow 18's Q5).
/// </summary>
/// <remarks>No validator: carries a single non-nullable int ID; EF lookup enforces existence.</remarks>
[NoValidator]
public sealed record ReactivateCollegeCommand(int Id, ClaimsPrincipal Principal) : IRequest;

public sealed class ReactivateCollegeCommandHandler : IRequestHandler<ReactivateCollegeCommand>
{
    private readonly IApplicationDbContext _dbContext;

    public ReactivateCollegeCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Handle(ReactivateCollegeCommand request, CancellationToken cancellationToken)
    {
        // Refused before anything is read or changed: the audit pipeline saves this context from its catch (T201).
        if (!request.Principal.IsAdministrator())
        {
            throw new UnauthorizedAccessException("Only global administrators may reactivate colleges.");
        }

        var college = await _dbContext.Set<College>().SingleOrDefaultAsync(entity => entity.Id == request.Id, cancellationToken)
            ?? throw new InvalidOperationException($"College {request.Id} was not found.");

        college.IsActive = true;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
