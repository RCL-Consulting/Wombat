using System.Security.Claims;
using FluentValidation;
using MediatR;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;

namespace Wombat.Application.Features.Accounts;

/// <summary>
/// Renames the signed-in user: whoever <paramref name="Principal" /> names, and nobody else. (T185)
/// </summary>
/// <remarks>
/// Until T185 the user to rename was an id in the request, so the handler would rename whoever it was handed. The id is
/// now read from the caller, before anything is written.
/// </remarks>
public sealed record UpdateCurrentUserProfileCommand(
    ClaimsPrincipal Principal,
    string FirstName,
    string LastName) : IRequest<UserProfileDto>;

public sealed class UpdateCurrentUserProfileCommandValidator : AbstractValidator<UpdateCurrentUserProfileCommand>
{
    public UpdateCurrentUserProfileCommandValidator()
    {
        RuleFor(command => command.Principal).NotNull();
        RuleFor(command => command.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.LastName).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpdateCurrentUserProfileCommandHandler : IRequestHandler<UpdateCurrentUserProfileCommand, UserProfileDto>
{
    private readonly IUserAdministrationService _userAdministrationService;

    public UpdateCurrentUserProfileCommandHandler(IUserAdministrationService userAdministrationService)
    {
        _userAdministrationService = userAdministrationService;
    }

    public async Task<UserProfileDto> Handle(UpdateCurrentUserProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = request.Principal.GetRequiredUserId();

        // An account with an institutional sign-in has its name from the institution (T388): a name saved here would be
        // written over at the next sign-in through it, so it is refused, in the words My account would show.
        var signIns = await _userAdministrationService.GetSignInMethodsAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("The user profile could not be found.");
        if (NameManagedByInstitution.Of(signIns.InstitutionalSignIns) is { } institution)
        {
            throw new NameManagedByInstitution(institution);
        }

        await _userAdministrationService.UpdateNamesAsync(userId, request.FirstName, request.LastName, cancellationToken);

        var user = await _userAdministrationService.GetByIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("The user profile could not be found.");

        return new UserProfileDto(user.UserId, user.Email, user.FirstName, user.LastName, user.Roles);
    }
}

/// <summary>
/// A name save refused because the person's institution manages the name (T388): the account has an institutional
/// sign-in, and <c>ExternalLoginHandler</c> writes both names from the provider at every sign-in through it. Until T388 the
/// save went through and the name reverted at the next institutional sign-in. Derived from
/// <see cref="InvalidOperationException" />, so the audit row keeps its message as the refusal's words.
/// </summary>
public sealed class NameManagedByInstitution : InvalidOperationException
{
    public NameManagedByInstitution(string institution)
        : base(WordsFor(institution))
    {
        Institution = institution;
    }

    /// <summary>The institutional sign-in that manages the name, by its provider's name.</summary>
    public string Institution { get; }

    /// <summary>The sign-in that manages a name: the first of <paramref name="signIns" />, by name; null when there is none.</summary>
    public static string? Of(IReadOnlyList<InstitutionalSignIn> signIns)
    {
        ArgumentNullException.ThrowIfNull(signIns);
        return signIns.Count == 0 ? null : signIns[0].DisplayName;
    }

    /// <summary>The refusal's words, as the audit row keeps them.</summary>
    public static string WordsFor(string institution)
        => $"Your name was not saved. It comes from your {institution} sign-in, so your institution corrects it.";
}
