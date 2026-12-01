using System.Security.Claims;
using FluentAssertions;
using Wombat.Application.Common.Extensions;
using Wombat.Domain.Identity;

namespace Wombat.Application.Tests.Common.Extensions;

/// <summary>
/// T115: every role check in Wombat (<c>IsAdministrator</c>, <c>IsCollegeAdmin</c>, <c>IsInstitutionalAdmin</c>, and the
/// actor grammar's <c>role:</c> rules in <c>ActorRuleMatcher</c>) is <see cref="ClaimsPrincipal.IsInRole" />, the BCL's,
/// which reads the claim type each identity names as its <see cref="ClaimsIdentity.RoleClaimType" />.
/// </summary>
/// <remarks>
/// <para>
/// Until T115 <c>ClaimsPrincipalExtensions</c> also declared an <c>IsInRole(this ClaimsPrincipal, string)</c> extension that
/// matched <see cref="ClaimTypes.Role" /> by ordinal comparison. C# considers an extension only where no instance method
/// applies, and the BCL's always does, so it never ran, at any call site; nothing called it statically either. Deleting
/// it changed no binding, and so no <c>role:</c> rule's meaning: the build proves the first (no call site named it), and
/// this pins which method decides.
/// </para>
/// <para>
/// The difference matters the day a principal's identity names another role claim type: the sign-in cookie's identity
/// is built by <c>WombatUserClaimsPrincipalFactory</c> with Identity's <c>ClaimsIdentity.RoleClaimType</c>, which is
/// <see cref="ClaimTypes.Role" />, so roles match. An institution's own <c>roles</c> claim never reaches a check: SSO
/// signs the account in through the same factory, and its roles come from the group mappings (INFRASTRUCTURE.md § SSO).
/// </para>
/// </remarks>
public sealed class RoleClaimTypeTests
{
    [Fact]
    public void ARoleIsReadFromTheIdentitysOwnRoleClaimType()
    {
        var namedRoles = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("roles", WombatRoles.Administrator)], "oidc", ClaimTypes.Name, "roles"));

        namedRoles.IsAdministrator().Should().BeTrue("the identity says its roles are carried as \"roles\"");
        namedRoles.IsInRole(WombatRoles.Administrator).Should().BeTrue();
    }

    [Fact]
    public void AClaimOfTheDefaultRoleType_IsNoRole_WhereTheIdentityNamesAnother()
    {
        // The deleted extension would have answered true here: it matched ClaimTypes.Role whatever the identity said.
        var otherRoleType = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, WombatRoles.Administrator)], "oidc", ClaimTypes.Name, "roles"));

        otherRoleType.IsAdministrator().Should().BeFalse();
        otherRoleType.IsInstitutionalAdmin().Should().BeFalse();
    }

    [Fact]
    public void TheDefaultRoleClaimType_IsTheOneEverySignInIssues()
    {
        var signedIn = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, WombatRoles.InstitutionalAdmin)], "Identity.Application"));

        new ClaimsIdentity().RoleClaimType.Should().Be(ClaimTypes.Role);
        signedIn.IsInstitutionalAdmin().Should().BeTrue();
        signedIn.IsAdministrator().Should().BeFalse();
    }

    [Fact]
    public void ARoleIsMatchedWholeAndByCase()
    {
        var signedIn = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, "administrator")], "Identity.Application"));

        // ClaimsPrincipal.IsInRole compares role values ordinally, as the deleted extension did.
        signedIn.IsAdministrator().Should().BeFalse();
    }
}
