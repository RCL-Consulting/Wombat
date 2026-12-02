using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Persistence;
using Wombat.Application.Features.Invitations;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Infrastructure.Identity;

public sealed class InvitedUserProvisioner : IInvitedUserProvisioner
{
    private readonly UserManager<WombatIdentityUser> _userManager;
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<InvitedUserProvisioner> _logger;

    public InvitedUserProvisioner(
        UserManager<WombatIdentityUser> userManager,
        ApplicationDbContext dbContext,
        ILogger<InvitedUserProvisioner> logger)
    {
        _userManager = userManager;
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// The account created here takes the address as its email and as its user name, so an account holds the address when
    /// it has it as either, and Identity must accept the address as a user name, whose characters its rules limit. The user
    /// name is judged by Identity's own user validators, the ones <c>CreateAsync</c> runs, on the account that would be
    /// created, which is never added to the context. (T285)
    /// </summary>
    public async Task<InvitedAddressStatus> GetAddressStatusAsync(string email, CancellationToken cancellationToken = default)
    {
        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            return InvitedAddressStatus.Taken;
        }

        var prospective = new WombatIdentityUser { UserName = email, Email = email };
        var codes = new List<string>();
        foreach (var validator in _userManager.UserValidators)
        {
            var result = await validator.ValidateAsync(_userManager, prospective);
            codes.AddRange(result.Errors.Select(error => error.Code));
        }

        return StatusOf(codes);
    }

    public async Task<ProvisionedInvitationUser> ProvisionAsync(
        string email,
        string password,
        string firstName,
        string lastName,
        string targetRole,
        int? institutionId,
        int? collegeId,
        int? specialityId,
        int? subSpecialityId,
        CancellationToken cancellationToken = default)
    {
        // The test the invitation's preview asks, so a submit is refused as the page was (T285).
        if (InvitationRefusals.For(await GetAddressStatusAsync(email, cancellationToken)) is { } addressRefusal)
        {
            throw new InvitationRefusedException(addressRefusal);
        }

        var assignedRole = string.Equals(targetRole, WombatRoles.Trainee, StringComparison.Ordinal)
            ? WombatRoles.PendingTrainee
            : targetRole;

        var user = new WombatIdentityUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            InstitutionId = institutionId,
            CollegeId = collegeId
        };

        // A refusal travels as Identity's codes, never its descriptions: the register page describes each code in words of
        // its own, and a description can quote the address ("Username '...' is already taken."), which the audit row this
        // message becomes would keep. A refusal of the address itself, which the check above makes first unless another
        // registration took the address in between, is refused as that check refuses it (T285).
        IdentityResult createResult;
        try
        {
            createResult = await _userManager.CreateAsync(user, password);
        }
        catch (DbUpdateException exception) when (PostgresErrors.IsUniqueViolation(exception))
        {
            // Another registration, or any other writer, took the address after both passed Identity's checks, and the
            // unique index on the email or the user name refused this one: the user store throws rather than returning a
            // result. Until the T286 review it answered 500. Refused as the check refuses it. The account is taken out of
            // the context first, so nothing sends it again; the accept's transaction rolls back the rest.
            _dbContext.Entry(user).State = EntityState.Detached;
            throw new InvitationRefusedException(InvitationRefusal.AccountExists);
        }

        if (!createResult.Succeeded)
        {
            var codes = createResult.Errors.Select(error => error.Code).ToList();
            if (InvitationRefusals.For(StatusOf(codes)) is { } refusal)
            {
                throw new InvitationRefusedException(refusal);
            }

            _logger.LogInformation("Identity refused an invited account ({Codes}).", string.Join(", ", codes));
            throw new InvitationRefusedException(InvitationRefusal.AccountNotCreated, RefusalWords(codes), codes);
        }

        // A refused role is the account's refusal too (T286): the page says the account was not created, and the accept's
        // transaction (InOneTransactionAsync) takes back the account CreateAsync saved, so no account is left without a
        // role while its invitation stays unused. Until T286 it was a bare exception carrying Identity's descriptions.
        var roleResult = await _userManager.AddToRoleAsync(user, assignedRole);
        if (!roleResult.Succeeded)
        {
            var codes = roleResult.Errors.Select(error => error.Code).ToList();
            _logger.LogWarning("Identity refused an invited account's role ({Codes}).", string.Join(", ", codes));
            throw new InvitationRefusedException(InvitationRefusal.AccountNotCreated, RefusalWords(codes), codes);
        }

        if (specialityId.HasValue)
        {
            _dbContext.UserSpecialityScopes.Add(new WombatIdentityUserSpecialityScope
            {
                UserId = user.Id,
                SpecialityId = specialityId.Value
            });
        }

        if (subSpecialityId.HasValue)
        {
            _dbContext.UserSubSpecialityScopes.Add(new WombatIdentityUserSubSpecialityScope
            {
                UserId = user.Id,
                SubSpecialityId = subSpecialityId.Value
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return new ProvisionedInvitationUser(user.Id, assignedRole);
    }

    /// <summary>
    /// The Identity store shares this context (<c>AddEntityFrameworkStores&lt;ApplicationDbContext&gt;</c>), so the user,
    /// role and scope rows <see cref="ProvisionAsync" /> writes and the accept's own save are one transaction here
    /// (T373, flow 11, F10). Until T373 each was saved on its own: a fault after the account was created left an account
    /// whose invitation was still unused, and the page said nothing was saved. A provider with no transactions (the
    /// in-memory one the unit tests use) runs the work as it is.
    /// </summary>
    public Task<T> InOneTransactionAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken cancellationToken = default)
        => IdentityTransaction.RunAsync(_dbContext, work, cancellationToken);

    /// <summary>
    /// What the audit row of a refused registration stores (T402): the words the register page shows the person. A broken
    /// password rule reads as the rules' heading and each rule broken, in the one order ("The new password needs: At least
    /// 12 characters."), as Password says it (<c>RegisterOutcome.PasswordRulesMessage</c>) and as the administrator's reset
    /// stores it; anything else as the page's card, "The account could not be created.". Until T402 the row read "Identity
    /// refused the new account (PasswordTooShort).", Identity's codes, which the log now keeps instead.
    /// </summary>
    private string RefusalWords(IReadOnlyCollection<string> codes)
    {
        var broken = WombatIdentityErrorDescriber.Broken(codes, _userManager.Options.Password);
        return broken.Count > 0
            ? $"{WombatIdentityErrorDescriber.Heading} {string.Join(" ", broken)}"
            : InvitationRefusals.Describe(InvitationRefusal.AccountNotCreated);
    }

    /// <summary>What Identity's refusal of an account says about its address; <see cref="InvitedAddressStatus.Available" /> when nothing.</summary>
    private static InvitedAddressStatus StatusOf(IReadOnlyCollection<string> codes)
    {
        if (codes.Any(code => code is nameof(IdentityErrorDescriber.DuplicateUserName)
                or nameof(IdentityErrorDescriber.DuplicateEmail)))
        {
            return InvitedAddressStatus.Taken;
        }

        return codes.Any(code => code is nameof(IdentityErrorDescriber.InvalidUserName)
                or nameof(IdentityErrorDescriber.InvalidEmail))
            ? InvitedAddressStatus.NotAccepted
            : InvitedAddressStatus.Available;
    }
}
