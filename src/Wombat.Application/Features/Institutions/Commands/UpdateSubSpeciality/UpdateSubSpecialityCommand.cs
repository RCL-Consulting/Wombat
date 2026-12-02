using System.Security.Claims;
using MediatR;

namespace Wombat.Application.Features.Institutions.Commands.UpdateSubSpeciality;

/// <summary>A sub-speciality's record. Its state is Deactivate's and Reactivate's, never a save's (T401).</summary>
public sealed record UpdateSubSpecialityCommand(
    int Id,
    int SpecialityId,
    string Name,
    string? Description,
    int? DefaultEntrustmentScaleId,
    ClaimsPrincipal Principal) : IRequest<SubSpecialityDto>;
