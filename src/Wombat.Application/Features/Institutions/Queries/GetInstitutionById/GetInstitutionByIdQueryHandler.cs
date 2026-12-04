using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Institutions.Commands.SetInstitutionReviewDate;
using Wombat.Domain.Curricula;
using Wombat.Domain.Institutions;

namespace Wombat.Application.Features.Institutions.Queries.GetInstitutionById;

public sealed class GetInstitutionByIdQueryHandler : IRequestHandler<GetInstitutionByIdQuery, InstitutionDto?>
{
    private readonly IApplicationDbContext _dbContext;

    public GetInstitutionByIdQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<InstitutionDto?> Handle(GetInstitutionByIdQuery request, CancellationToken cancellationToken)
    {
        if (!request.Principal.CanAccessInstitution(request.Id))
        {
            return null;
        }

        var row = await _dbContext.Set<Institution>()
            .Where(entity => entity.Id == request.Id)
            .Select(entity => new
            {
                Dto = new InstitutionDto(entity.Id, entity.Name, entity.ShortCode, entity.ContactEmail, entity.IsActive, entity.CreatedOn),
                entity.SemesterOneReviewMonth,
                entity.SemesterOneReviewDay
            })
            .SingleOrDefaultAsync(cancellationToken);

        // T438: the committee review date the record's page shows and sets.
        return row is null
            ? null
            : row.Dto with
            {
                ReviewDate = InstitutionReviewDateDto.Of(
                    row.Dto.Id, CommitteeReviewDate.From(row.SemesterOneReviewMonth, row.SemesterOneReviewDay))
            };
    }
}
