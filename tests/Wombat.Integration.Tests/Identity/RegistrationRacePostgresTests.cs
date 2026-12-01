using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Features.Invitations;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Integration.Tests.TestSupport;

namespace Wombat.Integration.Tests.Identity;

/// <summary>
/// The T286 review, on a real PostgreSQL server: a registration whose address another writer takes after Identity's
/// checks have passed meets the unique email index (T286), and is refused as the address check refuses it,
/// <see cref="InvitationRefusal.AccountExists" />. Until then the user store's <c>DbUpdateException</c> answered 500.
/// </summary>
public sealed class RegistrationRacePostgresTests : IAsyncLifetime
{
    private const string Address = "raced@example.test";

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task AnAddressTakenAfterTheChecks_IsRefusedAsAccountExists_NotA500()
    {
        var schema = await _schemas.CreateAsync();
        try
        {
            await using var root = await MigratedServicesAsync(schema);
            await using (var roles = root.CreateAsyncScope())
            {
                await roles.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>()
                    .CreateAsync(new IdentityRole(WombatRoles.Coordinator));
            }

            await using var act = root.CreateAsyncScope();
            var users = act.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>();

            // The other writer saves its account, under another user name, as the create's validators run: after the
            // provisioner's own look-up and Identity's checks, before the create's save.
            var race = new TakesTheAddressDuringTheCreate(root);
            users.UserValidators.Add(race);

            var provision = () => act.ServiceProvider.GetRequiredService<InvitedUserProvisioner>().ProvisionAsync(
                Address, "Registered-Pa55word!", "Refilwe", "Dlamini", WombatRoles.Coordinator, null, null, null, null);

            (await provision.Should().ThrowAsync<InvitationRefusedException>())
                .Which.Reason.Should().Be(InvitationRefusal.AccountExists);
            race.Ran.Should().BeTrue("guard: the other account was saved between the checks and the save");

            await using var read = root.CreateAsyncScope();
            (await read.ServiceProvider.GetRequiredService<ApplicationDbContext>().Users.AsNoTracking()
                    .Where(user => user.NormalizedEmail == Address.ToUpperInvariant())
                    .Select(user => user.UserName)
                    .ToListAsync())
                .Should().Equal("the-other-writer");
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    private sealed class TakesTheAddressDuringTheCreate(IServiceProvider root) : IUserValidator<WombatIdentityUser>
    {
        public bool Ran { get; private set; }

        public async Task<IdentityResult> ValidateAsync(UserManager<WombatIdentityUser> manager, WombatIdentityUser user)
        {
            if (!Ran && user.PasswordHash is not null)
            {
                Ran = true;
                await using var other = root.CreateAsyncScope();
                var db = other.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Users.Add(new WombatIdentityUser
                {
                    UserName = "the-other-writer",
                    NormalizedUserName = "THE-OTHER-WRITER",
                    Email = Address,
                    NormalizedEmail = Address.ToUpperInvariant(),
                    SecurityStamp = Guid.NewGuid().ToString()
                });
                await db.SaveChangesAsync();
            }

            return IdentityResult.Success;
        }
    }

    private static async Task<ServiceProvider> MigratedServicesAsync(string schema)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(TestDatabase.SchemaConnectionString(schema)));
        services.AddIdentity<WombatIdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();
        services.AddScoped<InvitedUserProvisioner>();

        var root = services.BuildServiceProvider();
        await using (var migrationScope = root.CreateAsyncScope())
        {
            await migrationScope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
        }

        return root;
    }
}
