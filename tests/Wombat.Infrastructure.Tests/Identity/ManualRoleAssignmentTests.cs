using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Infrastructure.Tests.Identity;

/// <summary>
/// T377: a role given by hand is recorded as manual, so the SSO group mapper does not take it away when the holder's group
/// stops matching; and the mapper records, and so takes away, only a role it gave itself. Until T377 nothing wrote a
/// <see cref="RoleAssignmentSource.Manual" /> row, and the mapper wrote its own row for a role the account already held, so
/// a hand-given role went at the holder's next institutional sign-in after the group stopped matching.
/// </summary>
public sealed class ManualRoleAssignmentTests : IDisposable
{
    private const string Provider = "kgk-sso";
    private const int Institution = 1;

    private readonly ServiceProvider _root;
    private readonly IServiceScope _scope;

    public ManualRoleAssignmentTests()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        var database = Guid.NewGuid().ToString();
        services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(database));
        services.AddIdentity<WombatIdentityUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
        services.AddScoped<UserAdministrationService>();
        _root = services.BuildServiceProvider();
        _scope = _root.CreateScope();
    }

    public void Dispose()
    {
        _scope.Dispose();
        _root.Dispose();
    }

    private UserManager<WombatIdentityUser> Users => _scope.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>();

    private ApplicationDbContext Db => _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    private UserAdministrationService Service => _scope.ServiceProvider.GetRequiredService<UserAdministrationService>();

    private SsoGroupMapper Mapper => new(Users, Db, NullLogger<SsoGroupMapper>.Instance);

    [Fact]
    public async Task AHandGivenRole_IsRecordedAsManual_AndOutlivesTheGroupThatAlsoNamesIt()
    {
        var user = await SeedAsync();
        await Service.AddRoleAsync(user.Id, WombatRoles.Coordinator);

        Db.UserRoleAssignments.Should().ContainSingle(row =>
            row.UserId == user.Id && row.Role == WombatRoles.Coordinator && row.Source == RoleAssignmentSource.Manual);

        // The group matches, then stops matching.
        await Mapper.ApplyAsync(user, Provider, Institution, ["coordinators"]);
        await Mapper.ApplyAsync(user, Provider, Institution, []);

        (await Users.IsInRoleAsync(user, WombatRoles.Coordinator)).Should().BeTrue();
    }

    [Fact]
    public async Task ARoleTheProviderGaveFirst_ThenGivenByHand_OutlivesTheGroup()
    {
        var user = await SeedAsync();
        await Mapper.ApplyAsync(user, Provider, Institution, ["coordinators"]);
        Db.UserRoleAssignments.Should().ContainSingle(row => row.Role == WombatRoles.Coordinator && row.Source == RoleAssignmentSource.Sso);

        await Service.AddRoleAsync(user.Id, WombatRoles.Coordinator);
        await Mapper.ApplyAsync(user, Provider, Institution, []);

        (await Users.IsInRoleAsync(user, WombatRoles.Coordinator)).Should().BeTrue();
        Db.UserRoleAssignments.Should().ContainSingle(row => row.Role == WombatRoles.Coordinator && row.Source == RoleAssignmentSource.Manual);
    }

    [Fact]
    public async Task ARoleHeldBeforeTheGroupMatched_IsNotRecordedAsTheProviders_SoTheGroupDoesNotTakeIt()
    {
        // Given another way that writes no row (an invitation, a seeder): the provider did not give it.
        var user = await SeedAsync();
        (await Users.AddToRoleAsync(user, WombatRoles.Coordinator)).Succeeded.Should().BeTrue();

        await Mapper.ApplyAsync(user, Provider, Institution, ["coordinators"]);
        Db.UserRoleAssignments.Should().BeEmpty();

        await Mapper.ApplyAsync(user, Provider, Institution, []);
        (await Users.IsInRoleAsync(user, WombatRoles.Coordinator)).Should().BeTrue();
    }

    [Fact]
    public async Task ARoleOnlyTheProviderGave_StillGoesWhenTheGroupStopsMatching()
    {
        var user = await SeedAsync();
        await Mapper.ApplyAsync(user, Provider, Institution, ["coordinators"]);
        (await Users.IsInRoleAsync(user, WombatRoles.Coordinator)).Should().BeTrue();

        await Mapper.ApplyAsync(user, Provider, Institution, []);

        (await Users.IsInRoleAsync(user, WombatRoles.Coordinator)).Should().BeFalse();
        Db.UserRoleAssignments.Should().BeEmpty();
    }

    [Fact]
    public async Task RemoveRole_TakesEveryRecordOfTheRoleWithIt()
    {
        var user = await SeedAsync();
        await Mapper.ApplyAsync(user, Provider, Institution, ["coordinators"]);
        await Service.AddRoleAsync(user.Id, WombatRoles.Coordinator);
        Db.UserRoleAssignments.Should().HaveCount(2);

        await Service.RemoveRoleAsync(user.Id, WombatRoles.Coordinator);

        (await Users.IsInRoleAsync(user, WombatRoles.Coordinator)).Should().BeFalse();
        Db.UserRoleAssignments.Should().BeEmpty();
    }

    [Fact]
    public async Task Admission_TakesTheProvidersPendingTraineeRecord_AndKeepsEveryOtherRole()
    {
        var user = await SeedAsync();
        (await Users.AddToRoleAsync(user, WombatRoles.PendingTrainee)).Succeeded.Should().BeTrue();
        Db.UserRoleAssignments.Add(new UserRoleAssignment
        {
            UserId = user.Id,
            Role = WombatRoles.PendingTrainee,
            Source = RoleAssignmentSource.Sso,
            ProviderKey = Provider,
            AssignedOn = DateTime.UtcNow
        });
        await Db.SaveChangesAsync();
        await Service.AddRoleAsync(user.Id, WombatRoles.Assessor);

        await Service.PromotePendingTraineeAsync(user.Id);

        (await Users.GetRolesAsync(user)).Should().BeEquivalentTo([WombatRoles.Assessor, WombatRoles.Trainee]);
        Db.UserRoleAssignments.Should().ContainSingle(row => row.Role == WombatRoles.Assessor && row.Source == RoleAssignmentSource.Manual);
    }

    /// <summary>D61 (T374): an account that was never pending is admitted with every role it holds kept.</summary>
    [Fact]
    public async Task Admission_OfAnAccountThatNeverWaited_GivesTrainee_AndKeepsItsRoles()
    {
        var user = await SeedAsync();
        await Service.AddRoleAsync(user.Id, WombatRoles.Assessor);

        await Service.PromotePendingTraineeAsync(user.Id);

        (await Users.GetRolesAsync(user)).Should().BeEquivalentTo([WombatRoles.Assessor, WombatRoles.Trainee]);
    }

    [Fact]
    public async Task Admission_OfAnAccountThatHoldsTrainee_IsRefused()
    {
        var user = await SeedAsync();
        (await Users.AddToRoleAsync(user, WombatRoles.Trainee)).Succeeded.Should().BeTrue();

        var act = () => Service.PromotePendingTraineeAsync(user.Id);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    /// <summary>
    /// Review MUST (T276): an account erased or locked after it was first read in this scope is refused at the role swap,
    /// read again from the database. Since D61 the swap no longer needs PendingTrainee, which an erasure takes away.
    /// </summary>
    [Fact]
    public async Task Admission_OfAnAccountDeactivatedSinceItWasRead_IsRefused_AndGivesNoRole()
    {
        var user = await SeedAsync();
        (await Users.FindByIdAsync(user.Id)).Should().NotBeNull("tracked in this scope, as the admission's first read leaves it");

        // Another writer deactivates it, behind this scope's tracked copy.
        await using (var other = _root.CreateAsyncScope())
        {
            var otherUsers = other.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>();
            var stored = await otherUsers.FindByIdAsync(user.Id);
            (await otherUsers.SetLockoutEndDateAsync(stored!, DateTimeOffset.MaxValue)).Succeeded.Should().BeTrue();
        }

        var act = () => Service.PromotePendingTraineeAsync(user.Id);

        (await act.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Be("The account is deactivated, so it was not admitted.");
        await using var check = _root.CreateAsyncScope();
        var checkUsers = check.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>();
        (await checkUsers.GetRolesAsync((await checkUsers.FindByIdAsync(user.Id))!)).Should().BeEmpty();
    }

    private async Task<WombatIdentityUser> SeedAsync()
    {
        var roles = _scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { WombatRoles.PendingTrainee, WombatRoles.Trainee, WombatRoles.Coordinator, WombatRoles.Assessor })
        {
            (await roles.CreateAsync(new IdentityRole(role))).Succeeded.Should().BeTrue();
        }

        Db.SsoGroupRoleMappings.Add(new SsoGroupRoleMapping
        {
            ProviderKey = Provider,
            ExternalGroupId = "coordinators",
            ExternalGroupDisplayName = "Coordinators",
            WombatRole = WombatRoles.Coordinator,
            InstitutionId = Institution
        });
        await Db.SaveChangesAsync();

        var user = new WombatIdentityUser
        {
            UserName = "held@kgk.test",
            Email = "held@kgk.test",
            FirstName = "Held",
            LastName = "Account",
            InstitutionId = Institution
        };
        (await Users.CreateAsync(user, "Held-Account-Pa55word!")).Succeeded.Should().BeTrue();
        return user;
    }
}
