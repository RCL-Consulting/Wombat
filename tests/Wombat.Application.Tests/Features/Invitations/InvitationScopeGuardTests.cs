using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Invitations;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Domain.Invitations;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Features.Invitations;

/// <summary>
/// T056.d scope-guard tests for invitations.
/// </summary>
public sealed class InvitationScopeGuardTests
{
    private readonly IInvitationTokenService _tokenService = new InvitationTokenService();

    [Fact]
    public async Task IssueInvitation_InstitutionalAdmin_OtherInstitution_Rejected()
    {
        await using var db = CreateDb();
        db.Institutions.AddRange(
            new Institution { Id = 1, Name = "A", ShortCode = "A", IsActive = true, CreatedOn = DateTime.UtcNow },
            new Institution { Id = 2, Name = "B", ShortCode = "B", IsActive = true, CreatedOn = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var handler = new IssueInvitationCommandHandler(
            db,
            _tokenService,
            Mock.Of<IEmailSender>(),
            FakeUserDirectory.Empty,
            Options.Create(new WombatOptions { BaseUrl = "https://x" }));

        var command = new IssueInvitationCommand(
            "x@example.test",
            WombatRoles.Coordinator,
            InstitutionId: 2,
            CollegeId: null,
            SpecialityId: null,
            SubSpecialityId: null,
            IssuedByUserId: "u1",
            Principal: TestPrincipals.InstitutionalAdmin(institutionId: 1));

        await ((Func<Task>)(() => handler.Handle(command, CancellationToken.None)))
            .Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task RevokeInvitation_InstitutionalAdmin_OtherInstitution_Rejected()
    {
        await using var db = CreateDb();
        db.Institutions.Add(new Institution { Id = 2, Name = "B", ShortCode = "B", IsActive = true, CreatedOn = DateTime.UtcNow });
        db.Set<Invitation>().Add(new Invitation
        {
            Id = 10,
            Email = "x@example.test",
            TokenHash = "hash",
            TargetRole = WombatRoles.Coordinator,
            InstitutionId = 2,
            IssuedByUserId = "u1",
            IssuedOn = DateTime.UtcNow,
            ExpiresOn = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))
        });
        await db.SaveChangesAsync();

        var handler = new RevokeInvitationCommandHandler(db);
        var act = () => handler.Handle(
            new RevokeInvitationCommand(10, TestPrincipals.InstitutionalAdmin(institutionId: 1)),
            CancellationToken.None);
        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    /// <summary>
    /// T286: a CollegeAdmin invitation is the Administrator's alone (T093), as the issue and the resend judge it (T283).
    /// Until T286 the command let the College's own CollegeAdmin revoke it, through <c>CanAccessCollege</c>.
    /// </summary>
    [Fact]
    public async Task RevokeInvitation_ACollegeAdminInvitation_IsTheAdministratorsAlone()
    {
        await using var db = CreateDb();
        db.Set<Invitation>().Add(new Invitation
        {
            Id = 11,
            Email = "next-college-admin@example.test",
            TokenHash = "hash",
            TargetRole = WombatRoles.CollegeAdmin,
            CollegeId = 3,
            IssuedByUserId = "u1",
            IssuedOn = DateTime.UtcNow,
            ExpiresOn = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))
        });
        await db.SaveChangesAsync();

        // The College's CollegeAdmin who is also an InstitutionalAdmin, so the Users rule (T278) lets them through to the
        // invitation's own check: a CollegeAdmin alone is refused before it.
        var collegeAndInstitutionAdmin = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(
        [
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, "college-admin-user"),
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, WombatRoles.CollegeAdmin),
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, WombatRoles.InstitutionalAdmin),
            new System.Security.Claims.Claim(WombatClaimTypes.CollegeId, "3"),
            new System.Security.Claims.Claim(WombatClaimTypes.InstitutionId, "1")
        ], "test"));

        var handler = new RevokeInvitationCommandHandler(db);
        var byTheCollege = () => handler.Handle(new RevokeInvitationCommand(11, collegeAndInstitutionAdmin), CancellationToken.None);
        await byTheCollege.Should().ThrowAsync<UnauthorizedAccessException>();
        (await db.Set<Invitation>().AsNoTracking().SingleAsync(entity => entity.Id == 11)).RevokedOn.Should().BeNull();

        await handler.Handle(new RevokeInvitationCommand(11, TestPrincipals.Administrator()), CancellationToken.None);
        (await db.Set<Invitation>().AsNoTracking().SingleAsync(entity => entity.Id == 11)).RevokedOn.Should().NotBeNull();
    }

    [Fact]
    public async Task ListActiveInvitations_InstitutionalAdmin_SeesOnlyOwn()
    {
        await using var db = CreateDb();
        db.Institutions.AddRange(
            new Institution { Id = 1, Name = "A", ShortCode = "A", IsActive = true, CreatedOn = DateTime.UtcNow },
            new Institution { Id = 2, Name = "B", ShortCode = "B", IsActive = true, CreatedOn = DateTime.UtcNow });
        db.Set<Invitation>().AddRange(
            new Invitation { Id = 1, Email = "a@x", TokenHash = "h", TargetRole = WombatRoles.Coordinator, InstitutionId = 1, IssuedByUserId = "u", IssuedOn = DateTime.UtcNow, ExpiresOn = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)) },
            new Invitation { Id = 2, Email = "b@x", TokenHash = "h", TargetRole = WombatRoles.Coordinator, InstitutionId = 2, IssuedByUserId = "u", IssuedOn = DateTime.UtcNow, ExpiresOn = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)) });
        await db.SaveChangesAsync();

        var handler = new ListActiveInvitationsQueryHandler(db);
        var result = await handler.Handle(
            new ListActiveInvitationsQuery(TestPrincipals.InstitutionalAdmin(institutionId: 1)),
            CancellationToken.None);

        result.Should().ContainSingle().Which.InstitutionId.Should().Be(1);
    }

    private static ApplicationDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
}
