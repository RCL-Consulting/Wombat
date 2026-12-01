using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Wombat.Application.Common.Persistence;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Integration.Tests.TestSupport;

namespace Wombat.Integration.Tests.Identity;

/// <summary>
/// T286 on a real PostgreSQL server: an account's normalised email is unique, held by the database and not only by the
/// handlers' checks. Identity's own index on it was not unique, and <c>RequireUniqueEmail</c> is off (its validator
/// would refuse erasure's null address), so until T286 two writers that both checked before either saved could leave two
/// accounts sharing an address, which breaks the sign-in page's look-up for both.
/// </summary>
/// <remarks>
/// Isolated as <c>AccountCountPostgresTests</c> is: a migrated schema of its own, dropped in a finally and on dispose.
/// </remarks>
public sealed class UniqueEmailPostgresTests : IAsyncLifetime
{
    private const string Password = "Unique-Email-Pa55word!";

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task TwoAccountsCreatedTogetherWithOneAddress_TheIndexRefusesTheSecond()
    {
        var schema = await _schemas.CreateAsync();
        try
        {
            await using var root = await MigratedServicesAsync(schema);
            await using var first = root.CreateAsyncScope();
            await using var second = root.CreateAsyncScope();
            var firstUsers = first.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>();
            var secondUsers = second.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>();

            // Both writers check first, as the handlers do, and both find the address free.
            (await firstUsers.FindByEmailAsync("Shared@Example.test")).Should().BeNull();
            (await secondUsers.FindByEmailAsync("shared@example.TEST")).Should().BeNull();

            // Different user names, so Identity's unique user-name index does not decide it: only the email index can.
            var created = await firstUsers.CreateAsync(Account("first-name", "Shared@Example.test"), Password);
            created.Succeeded.Should().BeTrue(string.Join("; ", created.Errors.Select(error => error.Code)));

            var duplicate = () => secondUsers.CreateAsync(Account("second-name", "shared@example.TEST"), Password);

            var refusal = (await duplicate.Should().ThrowAsync<DbUpdateException>()).Which;
            PostgresErrors.IsUniqueViolation(refusal).Should().BeTrue();
            refusal.InnerException.Should().BeOfType<PostgresException>()
                .Which.ConstraintName.Should().Be(ApplicationDbContext.UniqueEmailIndex);

            await using var read = root.CreateAsyncScope();
            (await read.ServiceProvider.GetRequiredService<ApplicationDbContext>().Users.AsNoTracking()
                    .CountAsync(user => user.NormalizedEmail == "SHARED@EXAMPLE.TEST"))
                .Should().Be(1);
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    [Fact]
    public async Task ErasedAccounts_WhoseAddressIsNull_AreNotRefused_AndTheIndexIsPartial()
    {
        var schema = await _schemas.CreateAsync();
        try
        {
            await using var root = await MigratedServicesAsync(schema);
            await using (var arrange = root.CreateAsyncScope())
            {
                var db = arrange.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                // Erasure keeps the account with its address nulled (ErasureExecutor); two such accounts are not a clash.
                db.Users.Add(new WombatIdentityUser { Id = "erased-1", UserName = "erased-1", NormalizedUserName = "ERASED-1" });
                db.Users.Add(new WombatIdentityUser { Id = "erased-2", UserName = "erased-2", NormalizedUserName = "ERASED-2" });
                await db.SaveChangesAsync();
            }

            await using var read = root.CreateAsyncScope();
            var definition = await read.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database
                .SqlQueryRaw<string>(
                    """SELECT indexdef AS "Value" FROM pg_indexes WHERE schemaname = current_schema() AND indexname = 'EmailIndex'""")
                .SingleAsync();
            definition.Should().StartWith("CREATE UNIQUE INDEX").And.Contain("WHERE (\"NormalizedEmail\" IS NOT NULL)");
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    private static WombatIdentityUser Account(string userName, string email)
        => new() { UserName = userName, Email = email, FirstName = "Shared", LastName = "Address" };

    private static async Task<ServiceProvider> MigratedServicesAsync(string schema)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(TestDatabase.SchemaConnectionString(schema)));
        services.AddIdentity<WombatIdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        var root = services.BuildServiceProvider();
        await using (var migrationScope = root.CreateAsyncScope())
        {
            await migrationScope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
        }

        return root;
    }
}
