using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Domain.DataRights;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Infrastructure.Identity;

public sealed class UserAdministrationService : IUserAdministrationService
{
    /// <summary>The first words of a refused reset, before what was wrong with the password (T339, flow 02, E11).</summary>
    internal const string ResetRefusedMessage = "The password was not reset.";

    private readonly UserManager<WombatIdentityUser> _userManager;
    private readonly ApplicationDbContext _dbContext;
    private readonly IOptions<SsoOptions>? _ssoOptions;

    /// <param name="ssoOptions">
    /// The configured providers, whose names an institutional sign-in is shown by (T339). Optional, so the tests that make
    /// the service by hand need not pass it: without it a sign-in is named as it was stored when it was linked.
    /// </param>
    private readonly ILogger<UserAdministrationService>? _logger;

    public UserAdministrationService(
        UserManager<WombatIdentityUser> userManager,
        ApplicationDbContext dbContext,
        IOptions<SsoOptions>? ssoOptions = null,
        ILogger<UserAdministrationService>? logger = null)
    {
        _userManager = userManager;
        _dbContext = dbContext;
        _ssoOptions = ssoOptions;
        _logger = logger;
    }

    public async Task<UserIdentityDetails?> GetByIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await LoadUsersQuery()
            .SingleOrDefaultAsync(entity => entity.Id == userId, cancellationToken);

        if (user is null)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        return Map(user, roles.ToArray());
    }

    /// <summary>
    /// One query on Identity's normalised email, the column its own unique-email rule reads (T373, flow 11, Q12, S4): an
    /// address typed in another case, or with spaces round it, finds the account that holds it.
    /// </summary>
    public async Task<UserIdentityDetails?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(email);
        var normalised = _userManager.NormalizeEmail(email.Trim());
        if (string.IsNullOrEmpty(normalised))
        {
            return null;
        }

        var user = await LoadUsersQuery()
            .Where(entity => entity.NormalizedEmail == normalised)
            .OrderBy(entity => entity.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        return Map(user, roles.ToArray());
    }

    public async Task<IReadOnlyList<UserIdentityDetails>> ListUsersInRoleAsync(string role, CancellationToken cancellationToken = default)
    {
        var usersInRole = await _userManager.GetUsersInRoleAsync(role);
        var userIds = usersInRole.Select(user => user.Id).ToArray();

        if (userIds.Length == 0)
        {
            return [];
        }

        var users = await LoadUsersQuery()
            .Where(entity => userIds.Contains(entity.Id))
            .OrderBy(entity => entity.LastName)
            .ThenBy(entity => entity.FirstName)
            .ToListAsync(cancellationToken);

        var usersById = users.ToDictionary(entity => entity.Id, entity => entity);

        return usersInRole
            .Where(user => usersById.ContainsKey(user.Id))
            .Select(user => Map(usersById[user.Id], [role]))
            .OrderBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .ToArray();
    }

    /// <summary>
    /// The accounts but the erased, and the locked among them, in one query (T400, flow 18, K2). An erased account is the
    /// one a <see cref="DataRightsErasureRecord" /> names (its row is kept with its names blanked, and its lockout is the
    /// indefinite one, <see cref="UserDeactivation" />), so it is in neither figure. A lockout is running while it ends
    /// after <paramref name="nowUtc" />: an administrator's lock (stored as PostgreSQL's <c>infinity</c>) and a sign-in
    /// lockout alike; one that has lapsed is not.
    /// </summary>
    public async Task<AccountCount> CountAccountsAsync(DateTime nowUtc, CancellationToken cancellationToken = default)
    {
        var now = new DateTimeOffset(DateTime.SpecifyKind(nowUtc, DateTimeKind.Utc));
        var counts = await _dbContext.Users
            .AsNoTracking()
            .Where(entity => !_dbContext.Set<DataRightsErasureRecord>().Any(record => record.UserId == entity.Id))
            .GroupBy(_ => 1)
            .Select(group => new
            {
                Accounts = group.Count(),
                Locked = group.Count(entity => entity.LockoutEnd != null && entity.LockoutEnd > now)
            })
            .SingleOrDefaultAsync(cancellationToken);

        return counts is null ? new AccountCount(0, 0) : new AccountCount(counts.Accounts, counts.Locked);
    }

    public async Task<IReadOnlyDictionary<string, string>> GetDisplayNamesAsync(
        IReadOnlyCollection<string> userIds,
        CancellationToken cancellationToken = default)
    {
        if (userIds.Count == 0)
        {
            return new Dictionary<string, string>(StringComparer.Ordinal);
        }

        var ids = userIds.Distinct(StringComparer.Ordinal).ToArray();
        var users = await _dbContext.Users
            .AsNoTracking()
            .Where(entity => ids.Contains(entity.Id))
            .Select(entity => new { entity.Id, entity.FirstName, entity.LastName })
            .ToListAsync(cancellationToken);

        return users.ToDictionary(user => user.Id, user => $"{user.FirstName} {user.LastName}".Trim(), StringComparer.Ordinal);
    }

    /// <summary>
    /// One query over exactly the users asked about, reading only their names and emails: the campaign form's trainee
    /// picker labels an institution's current trainees by it, and would otherwise read each one's account and roles in
    /// turn (T248).
    /// </summary>
    public async Task<IReadOnlyDictionary<string, UserContact>> GetContactsAsync(
        IReadOnlyCollection<string> userIds,
        CancellationToken cancellationToken = default)
    {
        if (userIds.Count == 0)
        {
            return new Dictionary<string, UserContact>(StringComparer.Ordinal);
        }

        var ids = userIds.Distinct(StringComparer.Ordinal).ToArray();
        var users = await _dbContext.Users
            .AsNoTracking()
            .Where(entity => ids.Contains(entity.Id))
            .Select(entity => new { entity.Id, entity.FirstName, entity.LastName, entity.Email })
            .ToListAsync(cancellationToken);

        return users.ToDictionary(
            user => user.Id,
            user => new UserContact(user.Id, user.FirstName, user.LastName, user.Email ?? string.Empty),
            StringComparer.Ordinal);
    }

    /// <summary>
    /// One query over the role links of exactly the users asked about, never the role's whole listing: who may sit on a
    /// decision panel asks it of the committee members at one institution, and would otherwise load every trainee in the
    /// country with their scopes on each review page (T237).
    /// </summary>
    public Task<IReadOnlySet<string>> WhichHoldRoleAsync(
        IReadOnlyCollection<string> userIds,
        string role,
        CancellationToken cancellationToken = default)
        => HoldersOfRoleAsync(userIds, role, activeOnly: false, cancellationToken);

    /// <summary>
    /// <see cref="WhichHoldRoleAsync" />, less every account an administrator has locked or an erasure has closed
    /// (<see cref="UserDeactivation" />), in the same one query: a current trainee is asked of it (T268). A brute-force
    /// lockout, which lifts itself after minutes, leaves an account in the answer.
    /// </summary>
    public Task<IReadOnlySet<string>> WhichActivelyHoldRoleAsync(
        IReadOnlyCollection<string> userIds,
        string role,
        CancellationToken cancellationToken = default)
        => HoldersOfRoleAsync(userIds, role, activeOnly: true, cancellationToken);

    private async Task<IReadOnlySet<string>> HoldersOfRoleAsync(
        IReadOnlyCollection<string> userIds,
        string role,
        bool activeOnly,
        CancellationToken cancellationToken)
    {
        if (userIds.Count == 0)
        {
            return new HashSet<string>(StringComparer.Ordinal);
        }

        var ids = userIds.Distinct(StringComparer.Ordinal).ToArray();
        var normalizedRole = _userManager.NormalizeName(role);
        var holders = _dbContext.UserRoles
            .AsNoTracking()
            .Where(link => ids.Contains(link.UserId))
            .Join(
                _dbContext.Roles.Where(entity => entity.NormalizedName == normalizedRole),
                link => link.RoleId,
                entity => entity.Id,
                (link, _) => link.UserId);

        if (activeOnly)
        {
            // The same threshold NomineeDirectory translates (UserDeactivation): a constant, so the SQL never changes.
            holders = holders.Join(
                _dbContext.Users.Where(entity =>
                    entity.LockoutEnd == null || entity.LockoutEnd < UserDeactivation.Threshold),
                userId => userId,
                entity => entity.Id,
                (userId, _) => userId);
        }

        return (await holders.Distinct().ToListAsync(cancellationToken)).ToHashSet(StringComparer.Ordinal);
    }

    public async Task<IReadOnlyList<UserIdentityDetails>> ListAllUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await LoadUsersQuery()
            .OrderBy(entity => entity.LastName)
            .ThenBy(entity => entity.FirstName)
            .ToListAsync(cancellationToken);

        var results = new List<UserIdentityDetails>(users.Count);
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            results.Add(Map(user, roles.ToArray()));
        }
        return results;
    }

    public async Task<AccountSignInMethods?> GetSignInMethodsAsync(string userId, CancellationToken cancellationToken = default)
    {
        var account = await _dbContext.Users
            .AsNoTracking()
            .Where(entity => entity.Id == userId)
            .Select(entity => new { entity.AllowLocalPassword, HasPassword = entity.PasswordHash != null })
            .SingleOrDefaultAsync(cancellationToken);
        if (account is null)
        {
            return null;
        }

        var logins = await _dbContext.UserLogins
            .AsNoTracking()
            .Where(login => login.UserId == userId)
            .ToListAsync(cancellationToken);

        // Each provider once: an account holds at most one subject a provider asserts (ExternalLoginHandler refuses a
        // second link), and a removal names the provider, not the subject.
        var signIns = logins
            .GroupBy(login => login.LoginProvider, StringComparer.Ordinal)
            .Select(group => new InstitutionalSignIn(group.Key, DisplayNameOf(group.First())))
            .OrderBy(signIn => signIn.DisplayName, StringComparer.CurrentCulture)
            .ThenBy(signIn => signIn.Provider, StringComparer.Ordinal)
            .ToList();

        return new AccountSignInMethods(account.AllowLocalPassword && account.HasPassword, signIns, account.AllowLocalPassword);
    }

    #region Users, one page (T376, flow 12, lane U)

    /// <summary>
    /// One page of Users in SQL (T376, flow 12, S6, S7, K26): two counts (the scope's and the match's), the page's accounts
    /// with their scopes, and the roles of exactly those accounts in one query, whatever the page's size. Until T376 Users
    /// read every account and then each one's roles in turn (<see cref="ListAllUsersAsync" />'s N+1).
    /// </summary>
    /// <remarks>
    /// Each word is matched case-blind as part of the first name, the last name or the email, so a name in either order or
    /// part of one finds its person. The order is the database's (S7): <c>lower(LastName)</c>, <c>lower(FirstName)</c>, then
    /// the id, so "du Plessis" and "van Rensburg" sort by their letters, not by the capital a particle lacks. Locked out is
    /// the administrative lock's threshold (<see cref="UserDeactivation" />, K25), a constant, as
    /// <see cref="WhichActivelyHoldRoleAsync" /> reads it.
    /// </remarks>
    public async Task<UserDirectoryPage> ListUsersPageAsync(UserDirectoryFilter filter, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var scoped = _dbContext.Users.AsNoTracking();
        if (filter.InstitutionId is int institutionId)
        {
            scoped = scoped.Where(entity => entity.InstitutionId == institutionId);
        }

        var totalCount = await scoped.CountAsync(cancellationToken);

        var matching = scoped;
        foreach (var word in filter.Words)
        {
            var part = word.ToLowerInvariant();
            matching = matching.Where(entity =>
                entity.FirstName.ToLower().Contains(part) ||
                entity.LastName.ToLower().Contains(part) ||
                (entity.Email != null && entity.Email.ToLower().Contains(part)));
        }

        if (filter.NoRole)
        {
            matching = matching.Where(entity => !_dbContext.UserRoles.Any(link => link.UserId == entity.Id));
        }
        else if (filter.Role is { } role)
        {
            var normalizedRole = _userManager.NormalizeName(role);
            matching = matching.Where(entity => _dbContext.UserRoles.Any(link =>
                link.UserId == entity.Id &&
                _dbContext.Roles.Any(candidate => candidate.Id == link.RoleId && candidate.NormalizedName == normalizedRole)));
        }

        matching = filter.Status switch
        {
            UserDirectoryStatus.LockedOut => matching.Where(entity =>
                entity.LockoutEnd != null && entity.LockoutEnd >= UserDeactivation.Threshold),
            UserDirectoryStatus.Active => matching.Where(entity =>
                entity.LockoutEnd == null || entity.LockoutEnd < UserDeactivation.Threshold),
            _ => matching
        };

        var matchCount = await matching.CountAsync(cancellationToken);
        var page = filter.PageWithin(matchCount);
        var size = Math.Max(1, filter.PageSize);

        var users = await matching
            .Include(entity => entity.SpecialityScopes)
            .Include(entity => entity.SubSpecialityScopes)
            .OrderBy(entity => entity.LastName.ToLower())
            .ThenBy(entity => entity.FirstName.ToLower())
            .ThenBy(entity => entity.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        var rolesByUser = new Dictionary<string, string[]>(StringComparer.Ordinal);
        var ids = users.Select(entity => entity.Id).ToArray();
        if (ids.Length > 0)
        {
            var links = await _dbContext.UserRoles
                .AsNoTracking()
                .Where(link => ids.Contains(link.UserId))
                .Join(_dbContext.Roles, link => link.RoleId, entity => entity.Id, (link, entity) => new { link.UserId, entity.Name })
                .ToListAsync(cancellationToken);
            foreach (var group in links.Where(link => link.Name is not null).GroupBy(link => link.UserId, StringComparer.Ordinal))
            {
                rolesByUser[group.Key] = group.Select(link => link.Name!).ToArray();
            }
        }

        return new UserDirectoryPage(
            users.Select(user => Map(user, rolesByUser.TryGetValue(user.Id, out var held) ? held : [])).ToArray(),
            totalCount,
            matchCount,
            page);
    }

    #endregion

    /// <summary>
    /// The guard and the removal, in that order (T339, flow 02; the round 2 review's B-D6). The account is read before its
    /// logins, and <see cref="UserManager{TUser}.RemoveLoginAsync" /> saves the removal with the account's new security
    /// stamp against the concurrency stamp read here. So a removal another tab saved before the logins were read is seen by
    /// the count, and one saved after the account was read fails the save: two tabs cannot each leave the other's sign-in
    /// as the last way in and then remove it too.
    /// </summary>
    public async Task<InstitutionalSignInRemoval> RemoveInstitutionalSignInAsync(
        string userId,
        string provider,
        CancellationToken cancellationToken = default)
    {
        // Tracked: in a request that has already read the account (the endpoint's session check), this is that instance,
        // so the concurrency stamp is the one read first.
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("The user could not be found.");

        var logins = await _dbContext.UserLogins
            .AsNoTracking()
            .Where(login => login.UserId == userId)
            .ToListAsync(cancellationToken);

        var target = logins.FirstOrDefault(login => string.Equals(login.LoginProvider, provider, StringComparison.Ordinal));
        if (target is null)
        {
            return InstitutionalSignInRemoval.NotLinked;
        }

        // The last way in: a password that cannot sign the account in (AllowLocalPassword false, as the sign-in endpoint
        // refuses it) is no way in, whatever the row holds.
        var hasPassword = user.AllowLocalPassword && user.PasswordHash is not null;
        if (!hasPassword && logins.Count(login => !ReferenceEquals(login, target)) == 0)
        {
            return InstitutionalSignInRemoval.LastWayIn;
        }

        var result = await _userManager.RemoveLoginAsync(user, target.LoginProvider, target.ProviderKey);
        if (result.Succeeded)
        {
            return InstitutionalSignInRemoval.Removed;
        }

        // Identity's store catches the concurrency conflict and answers a failed result, leaving the login's deletion and
        // the account's new stamps staged. The handler throws on this answer, and the audit pipeline's row would send them
        // again (T201): take them back, and read the account as it now stands.
        foreach (var entry in _dbContext.ChangeTracker.Entries<IdentityUserLogin<string>>()
                     .Where(entry => entry.Entity.UserId == userId && entry.State == EntityState.Deleted)
                     .ToList())
        {
            entry.State = EntityState.Detached;
        }

        await _dbContext.Entry(user).ReloadAsync(cancellationToken);
        return InstitutionalSignInRemoval.Conflict;
    }

    /// <summary>
    /// The provider's name as configured now, else as it was stored when the sign-in was linked, else its key: a provider
    /// renamed in configuration is shown by its new name.
    /// </summary>
    private string DisplayNameOf(IdentityUserLogin<string> login)
    {
        var configured = _ssoOptions?.Value.Providers
            .FirstOrDefault(provider => string.Equals(provider.Key, login.LoginProvider, StringComparison.Ordinal))?
            .DisplayName;

        return !string.IsNullOrWhiteSpace(configured) ? configured
            : !string.IsNullOrWhiteSpace(login.ProviderDisplayName) ? login.ProviderDisplayName
            : login.LoginProvider;
    }

    public async Task UpdateNamesAsync(string userId, string firstName, string lastName, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users.SingleOrDefaultAsync(entity => entity.Id == userId, cancellationToken)
            ?? throw new InvalidOperationException("The user could not be found.");

        user.FirstName = firstName.Trim();
        user.LastName = lastName.Trim();

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw IdentityRefusal.Of(IdentityRefusal.NameNotSaved, result, user.Id, _logger);
        }
    }

    public async Task UpdateScopeAsync(
        string userId,
        int institutionId,
        IReadOnlyCollection<int> specialityIds,
        IReadOnlyCollection<int> subSpecialityIds,
        CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users
            .Include(entity => entity.SpecialityScopes)
            .Include(entity => entity.SubSpecialityScopes)
            .SingleOrDefaultAsync(entity => entity.Id == userId, cancellationToken)
            ?? throw new InvalidOperationException("The user could not be found.");

        // An external login belongs to an institution's identity provider, and SSO refuses an account that is not in
        // the provider's institution (T149). So a move drops the old links, in this one save: otherwise the stale link
        // is found first at every sign-in and the moved user is refused for ever, and an SSO-only user could not link
        // at the new institution either.
        if (user.InstitutionId != institutionId)
        {
            var logins = await _dbContext.UserLogins.Where(login => login.UserId == userId).ToListAsync(cancellationToken);
            _dbContext.UserLogins.RemoveRange(logins);
        }

        var desiredSpecialityIds = specialityIds.Distinct().OrderBy(id => id).ToArray();
        var desiredSubSpecialityIds = subSpecialityIds.Distinct().OrderBy(id => id).ToArray();

        // The institution and the scopes are claims every sign-in carries (WombatUserClaimsPrincipalFactory), and gates
        // read them from the claims. So a change to them changes the security stamp, in this one save, as a change of roles
        // does: every session already signed in to the account is signed out within SessionRevalidation.Interval, rather
        // than working on at the old institution for as long as its cookie or circuit lives (T279). A save that changes
        // neither leaves the stamp, and so the account's sessions, alone.
        var scopeChanged = user.InstitutionId != institutionId ||
                           !user.SpecialityScopes.Select(scope => scope.SpecialityId).Distinct().Order()
                               .SequenceEqual(desiredSpecialityIds) ||
                           !user.SubSpecialityScopes.Select(scope => scope.SubSpecialityId).Distinct().Order()
                               .SequenceEqual(desiredSubSpecialityIds);
        if (scopeChanged)
        {
            user.SecurityStamp = Guid.NewGuid().ToString();
            user.ConcurrencyStamp = Guid.NewGuid().ToString();
        }

        user.InstitutionId = institutionId;

        SyncScopes(
            user.SpecialityScopes,
            desiredSpecialityIds,
            existing => existing.SpecialityId,
            value => new WombatIdentityUserSpecialityScope
            {
                UserId = userId,
                SpecialityId = value
            });

        SyncScopes(
            user.SubSpecialityScopes,
            desiredSubSpecialityIds,
            existing => existing.SubSpecialityId,
            value => new WombatIdentityUserSubSpecialityScope
            {
                UserId = userId,
                SubSpecialityId = value
            });

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>One transaction on the context the user store shares (T373 fix pass, B2; <see cref="IdentityTransaction" />).</summary>
    public Task<T> InOneTransactionAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken cancellationToken = default)
        => IdentityTransaction.RunAsync(_dbContext, work, cancellationToken);

    /// <summary>
    /// The admission's role change: Trainee given, and PendingTrainee taken away when held. An account that was never
    /// pending (a former trainee, or staff starting a programme: D61, T374) keeps every other role it holds. Refuses an
    /// account that already holds Trainee, and a deactivated one (an erasure deactivates); who may be admitted at all is the admission's to judge, before this runs.
    /// The provider's record of a PendingTrainee it gave at a first sign-in goes with the role (T377).
    /// </summary>
    public async Task PromotePendingTraineeAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("The user could not be found.");

        // Read again, so an erasure or a lock committed since the account was first read in this scope is seen (T276): an
        // erased account holds no role, and since D61 nothing here needs PendingTrainee, so its absence no longer refuses.
        await _dbContext.Entry(user).ReloadAsync(cancellationToken);
        if (UserDeactivation.IsDeactivated(user.LockoutEnd))
        {
            throw new InvalidOperationException("The account is deactivated, so it was not admitted.");
        }

        if (await _userManager.IsInRoleAsync(user, WombatRoles.Trainee))
        {
            throw new InvalidOperationException("Only an account that does not hold the Trainee role can be admitted.");
        }

        if (await _userManager.IsInRoleAsync(user, WombatRoles.PendingTrainee))
        {
            var removeResult = await _userManager.RemoveFromRoleAsync(user, WombatRoles.PendingTrainee);
            if (!removeResult.Succeeded)
            {
                throw IdentityRefusal.Of(IdentityRefusal.NotAdmitted, removeResult, user.Id, _logger);
            }
        }

        var addResult = await _userManager.AddToRoleAsync(user, WombatRoles.Trainee);
        if (!addResult.Succeeded)
        {
            throw IdentityRefusal.Of(IdentityRefusal.NotAdmitted, addResult, user.Id, _logger);
        }

        await ForgetAssignmentsAsync(user.Id, WombatRoles.PendingTrainee, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _userManager.UpdateSecurityStampAsync(user);
    }

    /// <summary>
    /// Gives the role by hand, and records it as given by hand (T377): a <see cref="RoleAssignmentSource.Manual" /> row,
    /// which the SSO group mapper reads before it takes away a role whose group stopped matching. Written also for a role
    /// the account already holds (one the provider gave), so the administrator's choice outlives the group. Until T377
    /// nothing wrote the row, and a hand-given role could go at the holder's next institutional sign-in.
    /// </summary>
    public async Task AddRoleAsync(string userId, string role, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("The user could not be found.");

        if (await _userManager.IsInRoleAsync(user, role))
        {
            if (await RecordManualAsync(user.Id, role, cancellationToken))
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }

            return;
        }

        var result = await _userManager.AddToRoleAsync(user, role);
        if (!result.Succeeded)
        {
            throw IdentityRefusal.Of(IdentityRefusal.RoleNotAdded, result, user.Id, _logger);
        }

        // Staged only once the role is given, so a refusal leaves nothing for the audit pipeline's save to commit.
        await RecordManualAsync(user.Id, role, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await _userManager.UpdateSecurityStampAsync(user);
    }

    /// <summary>
    /// Takes the role away, with every record of how it was given (T377): the account no longer holds it, so neither a
    /// manual row nor a provider's row has anything left to say. A provider whose group still matches gives it again at the
    /// next institutional sign-in, as it gives any role its groups name.
    /// </summary>
    public async Task RemoveRoleAsync(string userId, string role, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("The user could not be found.");

        if (!await _userManager.IsInRoleAsync(user, role))
        {
            if (await ForgetAssignmentsAsync(user.Id, role, cancellationToken))
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }

            return;
        }

        var result = await _userManager.RemoveFromRoleAsync(user, role);
        if (!result.Succeeded)
        {
            throw IdentityRefusal.Of(IdentityRefusal.RoleNotRemoved, result, user.Id, _logger);
        }

        await ForgetAssignmentsAsync(user.Id, role, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await _userManager.UpdateSecurityStampAsync(user);
    }

    /// <summary>Stages a <see cref="RoleAssignmentSource.Manual" /> row for the role unless one is there; true when staged.</summary>
    private async Task<bool> RecordManualAsync(string userId, string role, CancellationToken cancellationToken)
    {
        if (await _dbContext.UserRoleAssignments.AnyAsync(
                assignment => assignment.UserId == userId && assignment.Role == role && assignment.Source == RoleAssignmentSource.Manual,
                cancellationToken))
        {
            return false;
        }

        _dbContext.UserRoleAssignments.Add(new UserRoleAssignment
        {
            UserId = userId,
            Role = role,
            Source = RoleAssignmentSource.Manual,
            AssignedOn = DateTime.UtcNow
        });
        return true;
    }

    /// <summary>Stages the removal of every record of how the role was given; true when there was any.</summary>
    private async Task<bool> ForgetAssignmentsAsync(string userId, string role, CancellationToken cancellationToken)
    {
        var assignments = await _dbContext.UserRoleAssignments
            .Where(assignment => assignment.UserId == userId && assignment.Role == role)
            .ToListAsync(cancellationToken);
        _dbContext.UserRoleAssignments.RemoveRange(assignments);
        return assignments.Count > 0;
    }

    public async Task ResetPasswordAsync(string userId, string newPassword, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("The user could not be found.");

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
        if (!result.Succeeded)
        {
            throw IdentityRefusal.Of(ResetRefusal(result.Errors), result, user.Id, _logger);
        }

        await _userManager.UpdateSecurityStampAsync(user);
    }

    public async Task SetLockoutAsync(string userId, bool locked, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("The user could not be found.");

        // Lockout uses DateTimeOffset.MaxValue as the "indefinite" sentinel. Clearing the lockout
        // requires setting LockoutEnd to null (UserManager.SetLockoutEndDateAsync only writes the
        // column; we also need lockout enabled to be true to honour it).
        if (locked)
        {
            await _userManager.SetLockoutEnabledAsync(user, true);
        }

        var lockoutEnd = locked ? UserDeactivation.IndefiniteLockoutEnd : (DateTimeOffset?)null;
        var result = await _userManager.SetLockoutEndDateAsync(user, lockoutEnd);
        if (!result.Succeeded)
        {
            throw IdentityRefusal.Of(IdentityRefusal.LockoutNotChanged, result, user.Id, _logger);
        }

        await _userManager.UpdateSecurityStampAsync(user);
    }

    /// <summary>
    /// What the administrator's reset card says when Identity refuses the new password: that it was not reset, then each
    /// rule broken, once, in the one order the rules are always listed in, under their one heading (T339, flow 02, E11).
    /// Until T339 it was Identity's descriptions joined with "; ", in the order Identity found them. The words are
    /// <see cref="WombatIdentityErrorDescriber" />'s, which Identity's own errors carry; any other refusal reads as "Try
    /// again." (T402), its code going to the log.
    /// </summary>
    internal static string ResetRefusal(IEnumerable<IdentityError> errors)
    {
        var all = errors.ToList();
        var rules = WombatIdentityErrorDescriber.RuleOrder
            .Select(code => all.FirstOrDefault(error => string.Equals(error.Code, code, StringComparison.Ordinal)))
            .OfType<IdentityError>()
            .Select(error => error.Description)
            .ToList();

        // Any other refusal reads as "Try again." (T402): Identity's own descriptions are written for a developer, and the
        // audit row stores these words. Its codes go to the log (ResetPasswordAsync).
        var words = new List<string> { ResetRefusedMessage };
        if (rules.Count > 0)
        {
            words.Add(WombatIdentityErrorDescriber.Heading);
            words.AddRange(rules);
        }
        else
        {
            words.Add("Try again.");
        }

        return string.Join(" ", words);
    }

    private IQueryable<WombatIdentityUser> LoadUsersQuery()
        => _dbContext.Users
            .AsNoTracking()
            .Include(entity => entity.SpecialityScopes)
            .Include(entity => entity.SubSpecialityScopes);

    private static UserIdentityDetails Map(WombatIdentityUser user, IReadOnlyCollection<string> roles)
        => new(
            user.Id,
            user.Email ?? string.Empty,
            user.FirstName,
            user.LastName,
            user.InstitutionId,
            user.SpecialityScopes.Select(scope => scope.SpecialityId).Distinct().ToArray(),
            user.SubSpecialityScopes.Select(scope => scope.SubSpecialityId).Distinct().ToArray(),
            roles,
            IsLockedOut: user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow,
            IsDeactivated: UserDeactivation.IsDeactivated(user.LockoutEnd),
            CollegeId: user.CollegeId);

    private static void SyncScopes<TScope>(
        ICollection<TScope> currentScopes,
        IReadOnlyCollection<int> desiredValues,
        Func<TScope, int> getValue,
        Func<int, TScope> createScope)
        where TScope : class
    {
        var toRemove = currentScopes
            .Where(existing => !desiredValues.Contains(getValue(existing)))
            .ToArray();

        foreach (var scope in toRemove)
        {
            currentScopes.Remove(scope);
        }

        var existingValues = currentScopes.Select(getValue).ToHashSet();
        foreach (var value in desiredValues)
        {
            if (!existingValues.Contains(value))
            {
                currentScopes.Add(createScope(value));
            }
        }
    }
}
