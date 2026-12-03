using System.Security.Claims;
using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.Epas;
using Wombat.Domain.Activities;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;
using Wombat.Web.Services;
using Wombat.Web.Tests.Activities;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// T422: an admin outside KGK gets flow 17's Unavailable at KGK Teaching Session Log's address and at its copy, though the
/// type is active and published: the builder opens only what her list shows. The real editor query runs against an
/// in-memory store, as in <c>ReviewsScheduleListScopeTests</c>: which types a caller may open is the handler's rule, and a
/// stub would prove only that the page renders what it is handed.
/// </summary>
public sealed class ActivityTypeOutOfScopeTests : TestContext
{
    private const int Kgk = 1;
    private const int Baragwanath = 2;
    private const int KgkLogId = 23;

    private readonly string _databaseName = Guid.NewGuid().ToString();
    private readonly TestAuthorizationContext _auth;

    public ActivityTypeOutOfScopeTests()
    {
        _auth = this.AddTestAuthorization();
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddSingleton<IScopedSender>(new HandlerSender(CreateDb));
        Services.AddSingleton<IActivityReferenceDataService>(new StubActivityReferenceDataService());
        Seed();
    }

    [Theory]
    [InlineData("/admin/activity-types/23")]
    [InlineData("/admin/activity-types/new?from=23")]
    public void AnAdminOutsideKgk_IsToldItIsUnavailable_AtItsAddressAndItsCopy(string address)
    {
        SignInAt(Baragwanath);

        var cut = Render(address);

        cut.Find("h1").TextContent.Should().Be("Activity type unavailable");
        cut.Find(".state-panel-copy").TextContent.Should().Be("This activity type does not exist, or you cannot open it.");
        cut.Markup.Should().NotContain("KGK Teaching Session Log", "nothing of the type reaches her, not even its name");
        cut.FindAll(".tab-bar, button#builder-save").Should().BeEmpty();
    }

    [Theory]
    [InlineData("/admin/activity-types/23")]
    [InlineData("/admin/activity-types/new?from=23")]
    public void KgksOwnAdmin_OpensItAndCopiesIt(string address)
    {
        SignInAt(Kgk);

        var cut = Render(address);

        cut.Find("h1").TextContent.Should().NotBe("Activity type unavailable", "guard: the type is there to open");
        cut.FindAll(".tab-bar").Should().NotBeEmpty();
    }

    private IRenderedComponent<ActivityTypeEdit> Render(string address)
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo(address);
        int? id = address.Contains("/new", StringComparison.Ordinal) ? null : KgkLogId;
        var cut = RenderComponent<ActivityTypeEdit>(parameters => parameters.Add(page => page.ActivityTypeId, id));
        cut.WaitForState(() => cut.FindAll(".tab-bar, #activity-type-no-scope, .state-panel-copy").Count > 0);
        return cut;
    }

    private void SignInAt(int institutionId)
    {
        _auth.SetAuthorized("caller@test");
        _auth.SetRoles(WombatRoles.InstitutionalAdmin);
        _auth.SetClaims(
            new Claim(ClaimTypes.NameIdentifier, "inst-admin"),
            new Claim(WombatClaimTypes.InstitutionId, institutionId.ToString()));
    }

    private void Seed()
    {
        using var db = CreateDb();
        db.Institutions.AddRange(
            new Institution { Id = Kgk, Name = "Kgosi Kgari Teaching Hospital", ShortCode = "KGK", IsActive = true, CreatedOn = DateTime.UtcNow },
            new Institution { Id = Baragwanath, Name = "Baragwanath", ShortCode = "CHBAH", IsActive = true, CreatedOn = DateTime.UtcNow });
        db.ActivityTypes.Add(new ActivityType
        {
            Id = KgkLogId,
            Key = "kgk_teaching_log",
            Name = "KGK Teaching Session Log",
            Scope = ActivityScope.Institution,
            ScopeId = Kgk,
            IsActive = true,
            Version = 1,
            SchemaJson = BuilderKit.KgkSchema,
            WorkflowJson = BuilderKit.Workflow,
            CreditRulesJson = BuilderKit.Credit,
            OwnerUserId = "nolwazi",
            CreatedOn = DateTime.UtcNow
        });
        db.SaveChanges();
    }

    private ApplicationDbContext CreateDb()
        => new(new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(_databaseName).Options);

    /// <summary>Sends the editor read to the real handler, on a fresh context over the one store.</summary>
    private sealed class HandlerSender(Func<ApplicationDbContext> createDb) : IScopedSender
    {
        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            await using var db = createDb();

            object? answer = request switch
            {
                GetActivityTypeEditorQuery query =>
                    await new GetActivityTypeEditorQueryHandler(db, FakeUserDirectory.Empty).Handle(query, cancellationToken),
                GetWbaToolsQuery => (IReadOnlyList<WbaToolDto>)[],
                _ => throw new NotSupportedException($"Unhandled request: {request.GetType().Name}")
            };

            return (TResponse)answer!;
        }

        public Task Send(IRequest request, CancellationToken cancellationToken = default)
            => throw new NotSupportedException($"Unhandled request: {request.GetType().Name}");
    }
}
