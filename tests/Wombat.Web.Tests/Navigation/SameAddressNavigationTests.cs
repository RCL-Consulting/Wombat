using System.Security.Claims;
using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Common.Options;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Institutions;
using Wombat.Application.Features.Institutions.Queries.GetInstitutionsList;
using Wombat.Application.Features.Invitations;
using Wombat.Domain.Identity;
using Wombat.Domain.Invitations;
using Wombat.Web.Components.Layout;
using Wombat.Web.Components.Pages.Admin.Institutions;
using Wombat.Web.Components.Pages.Admin.Invitations;
using Wombat.Web.Navigation;
using Wombat.Web.Services;

namespace Wombat.Web.Tests.Navigation;

/// <summary>
/// T433 (full replay act 2, step 2.12): pressing the menu item of the page already open re-reads it. A navigation to the
/// address shown is one the router answers by giving the page it has the same parameters, so a list read in
/// OnInitialized kept what it read; the shell draws the page afresh instead, for every page, by keying it.
/// </summary>
public sealed class SameAddressNavigationTests : TestContext
{
    public SameAddressNavigationTests()
    {
        var auth = this.AddTestAuthorization();
        auth.SetAuthorized("devadmin@test");
        auth.SetRoles(WombatRoles.Administrator);
        auth.SetPolicies("Administrator", "AdministratorOrInstitutionalAdmin");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, "devadmin"));
        Services.AddSingleton(Microsoft.Extensions.Options.Options.Create(new WombatOptions { BaseUrl = "https://wombat.test" }));
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void Invitations_PressedAgain_ShowsWhatChangedSinceItOpened()
    {
        var sender = new Sender { Invitations = [Invitation(1, "first@kgk.wombat.local")] };
        var cut = RenderPage<InvitationsList>(sender, NavItems.Invitations.Href);
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("first@"));

        // The invitee registered, and another was invited, elsewhere.
        sender.Invitations = [Invitation(2, "second@kgk.wombat.local")];
        Navigation.NavigateTo(NavItems.Invitations.Href);

        cut.WaitForAssertion(() =>
        {
            cut.Markup.Should().Contain("second@");
            cut.Markup.Should().NotContain("first@");
        });
        sender.Reads.Should().Be(2, "read once when it opened and once when its own item was pressed");
    }

    [Fact]
    public void Institutions_PressedAgain_ShowsWhatChangedSinceItOpened()
    {
        var sender = new Sender { Institutions = [Institution(1, "Demo Institution")] };
        var cut = RenderPage<InstitutionsList>(sender, NavItems.Institutions.Href);
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Demo Institution"));

        sender.Institutions = [Institution(1, "Demo Institution"), Institution(2, "Kgosi Kgari Teaching Hospital")];
        Navigation.NavigateTo(NavItems.Institutions.Href);

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Kgosi Kgari Teaching Hospital"));
        sender.Reads.Should().Be(2);
    }

    [Fact]
    public void ANavigationToAnotherAddress_LeavesThePageToTheRouter()
    {
        // A change of query (a filter, a tab) is the page's own to answer: the shell does not draw it afresh.
        var sender = new Sender { Institutions = [Institution(1, "Demo Institution")] };
        var cut = RenderPage<InstitutionsList>(sender, NavItems.Institutions.Href);
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Demo Institution"));

        Navigation.NavigateTo(NavItems.Institutions.Href + "?shown=all");
        cut.Render();

        sender.Reads.Should().Be(1);
    }

    /// <summary>bUnit's navigation manager; asked for once the page's services are in, since asking closes the container.</summary>
    private FakeNavigationManager Navigation => Services.GetRequiredService<FakeNavigationManager>();

    private IRenderedComponent<MainLayout> RenderPage<TPage>(Sender sender, string href)
        where TPage : IComponent
    {
        Services.AddSingleton<IScopedSender>(sender);
        Navigation.NavigateTo(href);
        return RenderComponent<MainLayout>(parameters => parameters
            .Add(layout => layout.Body, (RenderFragment)(builder =>
            {
                builder.OpenComponent<TPage>(0);
                builder.CloseComponent();
            }))
            .AddCascadingValue(ActingRoleResolver.Resolve(null, [WombatRoles.Administrator])));
    }

    private static ActiveInvitationDto Invitation(int id, string email)
        => new(id, email, WombatRoles.Coordinator, 1, "Kgosi Kgari Teaching Hospital", null, null, null, null, null, null,
            new DateTime(2026, 10, 19, 7, 22, 0, DateTimeKind.Utc), new DateOnly(2026, 11, 2), InvitationDelivery.Sent, 0, false);

    private static InstitutionDto Institution(int id, string name)
        => new(id, name, $"I{id}", null, true, new DateTime(2026, 11, 10, 6, 0, 0, DateTimeKind.Utc));

    /// <summary>Answers each list from what it holds at the time of asking, and counts the reads of the page's list.</summary>
    private sealed class Sender : IScopedSender
    {
        public IReadOnlyList<ActiveInvitationDto> Invitations { get; set; } = [];

        public IReadOnlyList<InstitutionDto> Institutions { get; set; } = [];

        public int Reads { get; private set; }

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            object answer = request switch
            {
                ListActiveInvitationsQuery => Read(Invitations),
                ListExpiredUnusedInvitationsQuery => (IReadOnlyList<ExpiredInvitationDto>)[],
                GetInstitutionsListQuery => Read(Institutions),
                _ => throw new NotSupportedException($"Unhandled request: {request.GetType().Name}"),
            };

            return Task.FromResult((TResponse)answer);
        }

        public Task Send(IRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();

        private object Read(object rows)
        {
            Reads++;
            return rows;
        }
    }
}
