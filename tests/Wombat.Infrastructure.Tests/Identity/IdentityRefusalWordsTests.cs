using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Audit;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.DataRights;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Infrastructure.Tests.Identity;

/// <summary>
/// T402: a write Identity refuses is a refusal in fixed words a person can read, which the failed command's audit row
/// stores (<see cref="AuditFailureText" />); Identity's codes and descriptions go to the log, never into the message.
/// Until T402 these threw Identity's descriptions joined with "; ", or a sentence listing its codes.
/// </summary>
public sealed class IdentityRefusalWordsTests : IDisposable
{
    private readonly ServiceProvider _root;
    private readonly IServiceScope _scope;

    public IdentityRefusalWordsTests()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddIdentity<WombatIdentityUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
        services.AddScoped<UserAdministrationService>();
        services.AddScoped<ObjectionFlagService>();
        _root = services.BuildServiceProvider();
        _scope = _root.CreateScope();
    }

    public void Dispose()
    {
        _scope.Dispose();
        _root.Dispose();
    }

    private UserManager<WombatIdentityUser> Users => _scope.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>();

    private UserAdministrationService Service => _scope.ServiceProvider.GetRequiredService<UserAdministrationService>();

    public static TheoryData<string, string> Writes() => new()
    {
        { "names", IdentityRefusal.NameNotSaved },
        { "admit", IdentityRefusal.NotAdmitted },
        { "add role", IdentityRefusal.RoleNotAdded },
        { "remove role", IdentityRefusal.RoleNotRemoved },
        { "lockout", IdentityRefusal.LockoutNotChanged },
        { "reminders", IdentityRefusal.ReminderPreferenceNotSaved },
        { "reset", "The password was not reset. Try again." }
    };

    [Theory]
    [MemberData(nameof(Writes))]
    public async Task AWriteIdentityRefuses_IsRefusedInFixedWords_WhichTheAuditRowStores(string write, string words)
    {
        var userId = await SeedAsync();
        Users.UserValidators.Add(new RefusesEveryUpdate());

        Func<Task> act = write switch
        {
            "names" => () => Service.UpdateNamesAsync(userId, "New", "Name"),
            "admit" => () => Service.PromotePendingTraineeAsync(userId),
            "add role" => () => Service.AddRoleAsync(userId, WombatRoles.Coordinator),
            "remove role" => () => Service.RemoveRoleAsync(userId, WombatRoles.PendingTrainee),
            "lockout" => () => Service.SetLockoutAsync(userId, locked: true),
            "reminders" => () => _scope.ServiceProvider.GetRequiredService<ObjectionFlagService>().UpdateAsync(userId, true, CancellationToken.None),
            "reset" => () => Service.ResetPasswordAsync(userId, "Another-Pa55word!"),
            _ => throw new ArgumentOutOfRangeException(nameof(write))
        };

        var refusal = (await act.Should().ThrowAsync<InvalidOperationException>()).Which;
        refusal.Message.Should().Be(words).And.NotContain(nameof(IdentityErrorDescriber.ConcurrencyFailure))
            .And.NotContain("Optimistic concurrency");
        AuditFailureText.Of(refusal).Should().Be(words, "thrown by Wombat's code, so the row keeps its words");
    }

    private async Task<string> SeedAsync()
    {
        var roles = _scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { WombatRoles.PendingTrainee, WombatRoles.Trainee, WombatRoles.Coordinator })
        {
            (await roles.CreateAsync(new IdentityRole(role))).Succeeded.Should().BeTrue();
        }

        var user = new WombatIdentityUser { UserName = "held@kgk.test", Email = "held@kgk.test", FirstName = "Held", LastName = "Account" };
        (await Users.CreateAsync(user, "Held-Account-Pa55word!")).Succeeded.Should().BeTrue();
        (await Users.AddToRoleAsync(user, WombatRoles.PendingTrainee)).Succeeded.Should().BeTrue();
        return user.Id;
    }

    /// <summary>Refuses every write to an account already stored, as a concurrency failure would.</summary>
    private sealed class RefusesEveryUpdate : IUserValidator<WombatIdentityUser>
    {
        public async Task<IdentityResult> ValidateAsync(UserManager<WombatIdentityUser> manager, WombatIdentityUser user)
            => user.Id is { } id && await manager.Users.AnyAsync(stored => stored.Id == id)
                ? IdentityResult.Failed(new IdentityErrorDescriber().ConcurrencyFailure())
                : IdentityResult.Success;
    }
}
