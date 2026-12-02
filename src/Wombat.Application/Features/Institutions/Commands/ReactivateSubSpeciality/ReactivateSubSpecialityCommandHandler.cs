using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Institutions;

namespace Wombat.Application.Features.Institutions.Commands.ReactivateSubSpeciality;

public sealed class ReactivateSubSpecialityCommandHandler : IRequestHandler<ReactivateSubSpecialityCommand>
{
    private readonly IApplicationDbContext _dbContext;

    public ReactivateSubSpecialityCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Handle(ReactivateSubSpecialityCommand request, CancellationToken cancellationToken)
    {
        var subSpeciality = await _dbContext.Set<SubSpeciality>()
            .Include(entity => entity.Speciality)
            .SingleOrDefaultAsync(entity => entity.Id == request.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Sub-speciality {request.Id} was not found.");

        if (!request.Principal.CanAccessCollege(subSpeciality.Speciality.CollegeId))
        {
            throw new UnauthorizedAccessException("You do not have permission to reactivate this sub-speciality.");
        }

        subSpeciality.IsActive = true;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
