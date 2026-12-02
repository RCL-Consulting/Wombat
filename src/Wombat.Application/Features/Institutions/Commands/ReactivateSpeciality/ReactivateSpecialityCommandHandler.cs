using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Institutions;

namespace Wombat.Application.Features.Institutions.Commands.ReactivateSpeciality;

public sealed class ReactivateSpecialityCommandHandler : IRequestHandler<ReactivateSpecialityCommand>
{
    private readonly IApplicationDbContext _dbContext;

    public ReactivateSpecialityCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Handle(ReactivateSpecialityCommand request, CancellationToken cancellationToken)
    {
        var speciality = await _dbContext.Set<Speciality>().SingleOrDefaultAsync(entity => entity.Id == request.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Speciality {request.Id} was not found.");

        if (!request.Principal.CanAccessCollege(speciality.CollegeId))
        {
            throw new UnauthorizedAccessException("You do not have permission to reactivate this speciality.");
        }

        speciality.IsActive = true;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
