using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Infrastructure.Identity;

/// <summary>
/// Synchronises Wombat roles from IdP group claims on each SSO login.
/// Adds roles for matching groups, removes SSO-assigned roles that no longer match,
/// and never touches manually-assigned roles, nor a role the account held before the provider's group matched (T377).
/// </summary>
/// <remarks>
/// A sign-in that changes the account's roles or scopes changes its security stamp too, as an administrator's change does
/// (<see cref="SessionRevalidation" />), so the sessions the account has open elsewhere end at their next check rather than
/// keep the roles the provider has just taken away: a circuit keeps the claims it opened with until its check fails. The
/// sign-in in progress is issued after this, with the new stamp. Until the T279 review the mapper added and removed roles
/// without it.
/// </remarks>
public sealed class SsoGroupMapper
{
    private readonly UserManager<WombatIdentityUser> _userManager;
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<SsoGroupMapper> _logger;

    public SsoGroupMapper(
        UserManager<WombatIdentityUser> userManager,
        ApplicationDbContext dbContext,
        ILogger<SsoGroupMapper> logger)
    {
        _userManager = userManager;
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Apply group-to-role mappings for a user after SSO login.
    /// Returns the list of Wombat roles the user currently holds after sync.
    /// </summary>
    /// <param name="providerInstitutionId">
    /// The provider's own institution. Only its mappings apply (T288): every user who signs in through a provider is at
    /// its institution, and a mapping made at another institution for the same provider key grants nothing.
    /// </param>
    public async Task<IReadOnlyList<string>> ApplyAsync(
        WombatIdentityUser user,
        string providerKey,
        int providerInstitutionId,
        IReadOnlyList<string> externalGroupIds,
        CancellationToken cancellationToken = default)
    {
        // Load the mapping rules for this provider, at its own institution
        var mappings = await _dbContext.SsoGroupRoleMappings
            .AsNoTracking()
            .Where(m => m.ProviderKey == providerKey && m.InstitutionId == providerInstitutionId)
            .ToListAsync(cancellationToken);

        // Determine which roles should be active based on current group membership
        var desiredRoles = new HashSet<string>(StringComparer.Ordinal);
        foreach (var mapping in mappings)
        {
            if (externalGroupIds.Contains(mapping.ExternalGroupId))
            {
                // INVARIANT: Administrator cannot be assigned via SSO
                if (string.Equals(mapping.WombatRole, WombatRoles.Administrator, StringComparison.Ordinal))
                {
                    _logger.LogWarning(
                        "SSO group mapping {MappingId} for provider '{ProviderKey}' maps group '{GroupId}' to Administrator — skipping. " +
                        "Administrator role cannot be assigned via SSO.",
                        mapping.Id, providerKey, mapping.ExternalGroupId);
                    continue;
                }

                // Admission's roles (T333): only admission gives Trainee, and only the end of a programme takes it away.
                // A mapping to either, made before T333 refused it at create, grants nothing.
                if (WombatRoles.AdmissionManaged.Contains(mapping.WombatRole, StringComparer.Ordinal))
                {
                    _logger.LogWarning(
                        "SSO group mapping {MappingId} for provider '{ProviderKey}' maps group '{GroupId}' to {Role}, which only " +
                        "admission gives — skipping.",
                        mapping.Id, providerKey, mapping.ExternalGroupId, mapping.WombatRole);
                    continue;
                }

                desiredRoles.Add(mapping.WombatRole);
            }
        }

        // Load existing SSO-assigned role tracking records for this user and provider
        var existingSsoAssignments = await _dbContext.UserRoleAssignments
            .Where(a => a.UserId == user.Id && a.Source == RoleAssignmentSource.Sso && a.ProviderKey == providerKey)
            .ToListAsync(cancellationToken);

        // Admission's roles are never removed here either (T333): a tracking row left by a mapping made before T333 does
        // not let a group change take Trainee from a running trainee.
        var currentSsoRoles = existingSsoAssignments
            .Select(a => a.Role)
            .Where(role => !WombatRoles.AdmissionManaged.Contains(role, StringComparer.Ordinal))
            .ToHashSet(StringComparer.Ordinal);

        // Roles to add: desired but not currently SSO-assigned
        var rolesToAdd = desiredRoles.Except(currentSsoRoles, StringComparer.Ordinal).ToList();

        // Roles to remove: currently SSO-assigned but no longer desired
        var rolesToRemove = currentSsoRoles.Except(desiredRoles, StringComparer.Ordinal).ToList();

        // Whether the account's roles or scopes, which its sessions' claims carry, change here.
        var changed = false;

        // Add new roles. The tracking row says the provider gave the role, so it is written only when the provider did
        // (T377): a role the account already holds was given another way (by hand, by an invitation, by a seeder), and is
        // not the provider's to take away when the group stops matching. Until T377 a row was written for a role already
        // held, so a hand-given role whose holder also matched a group was removed when the group stopped matching.
        foreach (var role in rolesToAdd)
        {
            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Contains(role))
            {
                continue;
            }

            var result = await _userManager.AddToRoleAsync(user, role);
            if (!result.Succeeded)
            {
                // The codes, not the descriptions: Identity's describe the value they refused, and adding a role
                // re-validates the user, whose user name is their address.
                _logger.LogWarning("Failed to add role '{Role}' to user '{UserId}': {ErrorCodes}",
                    role, user.Id, string.Join("; ", result.Errors.Select(e => e.Code)));
                continue;
            }

            changed = true;
            _dbContext.UserRoleAssignments.Add(new UserRoleAssignment
            {
                UserId = user.Id,
                Role = role,
                Source = RoleAssignmentSource.Sso,
                ProviderKey = providerKey,
                AssignedOn = DateTime.UtcNow
            });
        }

        // Remove roles that were SSO-assigned and no longer match
        foreach (var role in rolesToRemove)
        {
            // Only remove the Identity role if there is no manual assignment keeping it: an administrator's Add role
            // writes one (T377, UserAdministrationService.AddRoleAsync), also for a role the provider gave first.
            var hasManualAssignment = await _dbContext.UserRoleAssignments
                .AnyAsync(a => a.UserId == user.Id && a.Role == role && a.Source == RoleAssignmentSource.Manual,
                    cancellationToken);

            if (!hasManualAssignment)
            {
                var removed = await _userManager.RemoveFromRoleAsync(user, role);
                changed |= removed.Succeeded;
            }

            // Remove the SSO tracking record regardless
            var assignment = existingSsoAssignments.First(a => a.Role == role);
            _dbContext.UserRoleAssignments.Remove(assignment);
        }

        // Apply speciality/sub-speciality scopes from matched mappings
        changed |= await ApplyScopesAsync(user, providerKey, externalGroupIds, mappings, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        // Ends the account's other sessions at their next check (see the remarks). A refusal (the account changed
        // elsewhere since it was read) is logged and the sign-in goes ahead: the roles are already saved, and a cookie's
        // check builds its claims again from them. The account is read again first, so neither the cookie about to be
        // issued nor a later save carries the stamp that was refused.
        if (changed)
        {
            var stamped = await _userManager.UpdateSecurityStampAsync(user);
            if (!stamped.Succeeded)
            {
                await _dbContext.Entry(user).ReloadAsync(cancellationToken);
                _logger.LogWarning(
                    "SSO sign-in changed the roles or scopes of user '{UserId}', but its security stamp could not be changed: {Errors}",
                    user.Id, string.Join("; ", stamped.Errors.Select(e => e.Code)));
            }
        }

        return (await _userManager.GetRolesAsync(user)).ToList();
    }

    /// <summary>Adds the scopes the matched mappings name; true when any was added.</summary>
    private async Task<bool> ApplyScopesAsync(
        WombatIdentityUser user,
        string providerKey,
        IReadOnlyList<string> externalGroupIds,
        List<SsoGroupRoleMapping> mappings,
        CancellationToken cancellationToken)
    {
        var matchedMappings = mappings.Where(m => externalGroupIds.Contains(m.ExternalGroupId)).ToList();

        // Speciality scopes
        var desiredSpecialityIds = matchedMappings
            .Where(m => m.SpecialityId.HasValue)
            .Select(m => m.SpecialityId!.Value)
            .Distinct()
            .ToList();

        var existingSpecialityIds = await _dbContext.UserSpecialityScopes
            .Where(s => s.UserId == user.Id)
            .Select(s => s.SpecialityId)
            .ToListAsync(cancellationToken);

        var added = false;
        foreach (var specialityId in desiredSpecialityIds.Except(existingSpecialityIds))
        {
            added = true;
            _dbContext.UserSpecialityScopes.Add(new WombatIdentityUserSpecialityScope
            {
                UserId = user.Id,
                SpecialityId = specialityId
            });
        }

        // Sub-speciality scopes
        var desiredSubSpecialityIds = matchedMappings
            .Where(m => m.SubSpecialityId.HasValue)
            .Select(m => m.SubSpecialityId!.Value)
            .Distinct()
            .ToList();

        var existingSubSpecialityIds = await _dbContext.UserSubSpecialityScopes
            .Where(s => s.UserId == user.Id)
            .Select(s => s.SubSpecialityId)
            .ToListAsync(cancellationToken);

        foreach (var subSpecialityId in desiredSubSpecialityIds.Except(existingSubSpecialityIds))
        {
            added = true;
            _dbContext.UserSubSpecialityScopes.Add(new WombatIdentityUserSubSpecialityScope
            {
                UserId = user.Id,
                SubSpecialityId = subSpecialityId
            });
        }

        return added;
    }
}
