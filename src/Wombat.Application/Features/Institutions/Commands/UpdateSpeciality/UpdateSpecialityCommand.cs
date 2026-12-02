using System.Security.Claims;
using MediatR;

namespace Wombat.Application.Features.Institutions.Commands.UpdateSpeciality;

/// <summary>A speciality's record. Its state is Deactivate's and Reactivate's, never a save's (T401).</summary>
public sealed record UpdateSpecialityCommand(
    int Id,
    int CollegeId,
    string Name,
    string? Description,
    ClaimsPrincipal Principal) : IRequest<SpecialityDto>;
