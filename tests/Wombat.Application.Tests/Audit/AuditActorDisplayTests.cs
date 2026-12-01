using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Wombat.Application.Audit;
using Wombat.Application.Common.Security;
using Wombat.Infrastructure.Audit;

namespace Wombat.Application.Tests.Audit;

/// <summary>
/// T286 (the T295 replay, steps 3.55-3.56): a command's audit row names its actor as their sign-in row does, by the
/// display name sign-in issues, never by the sign-in name, which is the account's address. Until T286 /admin/audit showed
/// Sipho Ndlovu's Login rows as "Sipho Ndlovu" and his command and Logout rows as "ndlovu@kgk.wombat.local".
/// </summary>
public sealed class AuditActorDisplayTests
{
    [Fact]
    public void ACommandsRow_NamesTheActorByTheirDisplayName_NotTheirAddress()
    {
        var provider = ProviderFor(
            new Claim(ClaimTypes.NameIdentifier, "u-ndlovu"),
            new Claim(ClaimTypes.Name, "ndlovu@kgk.wombat.local"),
            new Claim(WombatClaimTypes.DisplayName, "Sipho Ndlovu"));

        provider.UserDisplay.Should().Be("Sipho Ndlovu");
        provider.UserId.Should().Be("u-ndlovu");
    }

    [Fact]
    public void APrincipalWithNoDisplayName_IsNamedNeutrally_NeverByTheAddress()
    {
        var provider = ProviderFor(
            new Claim(ClaimTypes.NameIdentifier, "u-ndlovu"),
            new Claim(ClaimTypes.Name, "ndlovu@kgk.wombat.local"));

        provider.UserDisplay.Should().Be(AuditActor.NoName);
        AuditActor.DisplayOf(null).Should().BeNull();
        AuditActor.DisplayOf(new ClaimsPrincipal(new ClaimsIdentity())).Should().BeNull("nobody is signed in");
    }

    /// <summary>
    /// The T286 review: sign-in issues a nameless account's display-name claim as its email (then its user name), so the
    /// shell can name the person to themselves. A row never carries it: the row's actor id says who it was.
    /// </summary>
    [Theory]
    [InlineData("nameless@kgk.wombat.local", "nameless@kgk.wombat.local", "nameless@kgk.wombat.local")]
    [InlineData("nameless-user", "nameless-user", null)]
    [InlineData("someone@kgk.wombat.local", "other-user-name", null)]
    public void ANamelessAccountsClaim_WhichIsItsAddress_ReadsAsNoName(string displayClaim, string userName, string? email)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "u-nameless"),
            new(ClaimTypes.Name, userName),
            new(WombatClaimTypes.DisplayName, displayClaim)
        };
        if (email is not null)
        {
            claims.Add(new Claim(ClaimTypes.Email, email));
        }

        ProviderFor([.. claims]).UserDisplay.Should().Be(AuditActor.NoName);
    }

    [Theory]
    [InlineData("Sipho", "Ndlovu", "Sipho Ndlovu")]
    [InlineData("  Sipho ", "", "Sipho")]
    [InlineData(" ", null, AuditActor.NoName)]
    [InlineData("sso-person@kgk.test", "", AuditActor.NoName)]
    public void AnAccountsName_IsItsNames_OrNoName_NeverAnAddress(string? first, string? last, string expected)
        => AuditActor.NameOf(first, last).Should().Be(expected);

    [Fact]
    public void ADeclaredActor_StillWins()
    {
        var provider = ProviderFor(new Claim(WombatClaimTypes.DisplayName, "Sipho Ndlovu"));
        provider.DeclareActor("system", "Startup rebuild");

        provider.UserDisplay.Should().Be("Startup rebuild");
    }

    private static HttpAuditContextProvider ProviderFor(params Claim[] claims)
        => new(new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) }
        });
}
