using System.Security.Claims;
using FluentValidation;
using MediatR;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Identity;

namespace Wombat.Application.Features.Users.Commands.SetUserLockout;

public sealed record SetUserLockoutCommand(string UserId, bool Locked, ClaimsPrincipal Principal) : IRequest;

public sealed class SetUserLockoutCommandValidator : AbstractValidator<SetUserLockoutCommand>
{
    public SetUserLockoutCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();
    }
}

public sealed class SetUserLockoutCommandHandler : IRequestHandler<SetUserLockoutCommand>
{
    private readonly IUserAdministrationService _userAdministrationService;
    private readonly AccountLockNotices? _lockNotices;

    /// <param name="lockNotices">
    /// The lock's mail (T411); the container always gives it. A test that builds the handler without it sends none.
    /// </param>
    public SetUserLockoutCommandHandler(IUserAdministrationService userAdministrationService, AccountLockNotices? lockNotices = null)
    {
        _userAdministrationService = userAdministrationService;
        _lockNotices = lockNotices;
    }

    /// <remarks>
    /// Every refusal comes before the lockout is written (T278): who the caller is before anything is looked up, then the
    /// user. The caller's own account is refused either way, a lock or a reactivation: until T278 only a lock was, and
    /// only after the lookup.
    /// </remarks>
    public async Task Handle(SetUserLockoutCommand request, CancellationToken cancellationToken)
    {
        UserAdministrationRules.DemandUserAdministration(request.Principal);
        UserAdministrationRules.DemandNotCaller(request.Principal, request.UserId, UserAdministrationRules.OwnLockoutNotChangeable);

        var user = UserAdministrationRules.DemandInScope(
            request.Principal,
            await _userAdministrationService.GetByIdAsync(request.UserId, cancellationToken),
            "You do not have permission to modify this user.");

        if (user.Roles.Contains(WombatRoles.Administrator, StringComparer.Ordinal))
        {
            throw new InvalidOperationException("A global administrator cannot be locked out from this surface.");
        }

        await _userAdministrationService.SetLockoutAsync(request.UserId, request.Locked, cancellationToken);

        // The person is told by email (T411): the sign-in page refuses a locked account in a wrong password's words. Only
        // for a lock of an account that was not locked already, so a second press sends nothing; to the address read before
        // the lock, as the account is deactivated now. After the save: a failed send is logged and the lock stands.
        if (request.Locked && !user.IsDeactivated && _lockNotices is not null)
        {
            await _lockNotices.LockedByAdministratorAsync(user.Email, user.UserId);
        }
    }
}
