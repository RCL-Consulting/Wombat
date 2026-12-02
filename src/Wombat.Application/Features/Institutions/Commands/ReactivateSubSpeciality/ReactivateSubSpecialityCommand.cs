using System.Security.Claims;
using MediatR;
using Wombat.Application.Common;

namespace Wombat.Application.Features.Institutions.Commands.ReactivateSubSpeciality;

/// <summary>
/// Makes an inactive sub-speciality active again (T401): a new invitation can name it, and an institution can give a role
/// for it. Whoever may deactivate it may: its College's admin or the Administrator. Until T401 a save with Active ticked
/// did this.
/// </summary>
/// <remarks>No validator: carries a single non-nullable int ID; EF lookup enforces existence.</remarks>
[NoValidator]
public sealed record ReactivateSubSpecialityCommand(int Id, ClaimsPrincipal Principal) : IRequest;
