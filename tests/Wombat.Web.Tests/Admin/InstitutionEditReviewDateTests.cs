using System.Security.Claims;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Features.Institutions;
using Wombat.Application.Features.Institutions.Commands.SetInstitutionReviewDate;
using Wombat.Application.Features.Institutions.Commands.UpdateInstitution;
using Wombat.Application.Features.Institutions.Queries.GetInstitutionById;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.Admin.Institutions;
using Wombat.Web.Components.Shared;
using Wombat.Web.Services;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// T438: the institution's record sets its committee's review date, for its own administrator and for an Administrator, in
/// a section and a form of its own, so the record's Save never sends it.
/// </summary>
public sealed class InstitutionEditReviewDateTests : TestContext
{
    private const int KgkId = 2;
    private const string KgkName = "Kgosi Kgari Teaching Hospital";

    private readonly TestAuthorizationContext _auth;

    public InstitutionEditReviewDateTests()
    {
        _auth = this.AddTestAuthorization();
        _auth.SetAuthorized("mbatha@test");
        _auth.SetRoles(WombatRoles.InstitutionalAdmin);
        _auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, "mbatha"));
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void NotSet_TheSectionSaysTheSemestersEnds_AndBothSelectsReadNotSet()
    {
        var cut = RenderPage(new FakeSender());

        var section = cut.Find("section[aria-labelledby=institution-review-heading]");
        Text(section.QuerySelector("h2")!).Should().Be("Committee review dates");
        Text(cut.Find("#institution-review-now")).Should().Be(
            "Not set: each semester's review is read as falling when the semester ends, on 30 June and 31 December.");
        Text(section.QuerySelector("legend")!).Should().Be("Semester 1 review");
        cut.Find("#institution-review-month").GetAttribute("value").Should().BeNullOrEmpty();
        cut.FindAll("#institution-review-month option").Select(Text).Should().Equal(
            "Not set", "April", "May", "June", "July", "August", "September");
        cut.FindAll("#institution-review-day option").Should().HaveCount(32);
        section.QuerySelector("form.form-container")!.GetAttribute("novalidate").Should().NotBeNull();
    }

    [Fact]
    public void Set_TheSectionNamesBothReviews()
    {
        var cut = RenderPage(new FakeSender { Review = new InstitutionReviewDateDto(KgkId, 5, 15, "15 May", "15 November") });

        Text(cut.Find("#institution-review-now")).Should().Be("The committee reviews on 15 May and 15 November.");
        cut.Find("#institution-review-month").GetAttribute("value").Should().Be("5");
        cut.Find("#institution-review-day").GetAttribute("value").Should().Be("15");
    }

    [Fact]
    public void Saved_TheDateIsSent_AndTheResultSaysBothReviews_AndTheRecordsOwnSaveIsNotSent()
    {
        var sender = new FakeSender();
        var cut = RenderPage(sender);

        cut.Find("#institution-review-month").Change("8");
        cut.Find("#institution-review-day").Change("31");
        cut.Find("section[aria-labelledby=institution-review-heading] form").Submit();

        sender.ReviewSets.Should().ContainSingle().Which.Should().Match<SetInstitutionReviewDateCommand>(
            command => command.InstitutionId == KgkId && command.Month == 8 && command.Day == 31);
        sender.Updates.Should().BeEmpty();
        Text(cut.Find(".action-result .alert-success")).Should().Be(
            $"{KgkName}'s committee now reviews on 31 August and 28 February.");
        Text(cut.Find("#institution-review-now")).Should().Be("The committee reviews on 31 August and 28 February.");
    }

    [Fact]
    public void AMonthWithoutADay_IsRefusedUnderDay_Focused_AndNothingIsSent()
    {
        var sender = new FakeSender();
        var cut = RenderPage(sender);

        cut.Find("#institution-review-month").Change("5");
        cut.Find("section[aria-labelledby=institution-review-heading] form").Submit();

        sender.ReviewSets.Should().BeEmpty();
        var day = cut.Find("#institution-review-day");
        day.GetAttribute("aria-invalid").Should().Be("true");
        Text(cut.Find($"#{day.GetAttribute("aria-describedby")}")).Should().Be(
            SetInstitutionReviewDateCommandValidator.BothOrNeither);
        cut.WaitForAssertion(() => JSInterop.Invocations.Should().Contain(call =>
            call.Identifier == PageFocus.FocusByIdIdentifier && Equals(call.Arguments[0], "institution-review-day")));
    }

    [Fact]
    public void ADayTheMonthDoesNotHave_IsRefused()
    {
        var sender = new FakeSender();
        var cut = RenderPage(sender);

        cut.Find("#institution-review-month").Change("6");
        cut.Find("#institution-review-day").Change("31");
        cut.Find("section[aria-labelledby=institution-review-heading] form").Submit();

        sender.ReviewSets.Should().BeEmpty();
        Text(cut.Find(".validation-message")).Should().Be(SetInstitutionReviewDateCommandValidator.NotADay);
    }

    [Fact]
    public void AnAdministrator_SeesTheSameSection()
    {
        _auth.SetAuthorized("devadmin@test");
        _auth.SetRoles(WombatRoles.Administrator);
        _auth.SetPolicies("Administrator");

        var cut = RenderPage(new FakeSender());

        cut.FindAll("section[aria-labelledby=institution-review-heading]").Should().ContainSingle();
    }

    private IRenderedComponent<InstitutionEdit> RenderPage(FakeSender sender)
    {
        Services.AddSingleton<IScopedSender>(sender);
        var cut = RenderComponent<InstitutionEdit>(parameters => parameters.Add(page => page.Id, KgkId));
        cut.WaitForState(() => cut.FindAll("#institution-review-month").Count > 0);
        return cut;
    }

    private static string Text(IElement element) => Regex.Replace(element.TextContent, @"\s+", " ").Trim();

    private sealed class FakeSender : IScopedSender
    {
        public InstitutionReviewDateDto Review { get; init; } = new(KgkId, null, null, null, null);

        public List<SetInstitutionReviewDateCommand> ReviewSets { get; } = [];

        public List<UpdateInstitutionCommand> Updates { get; } = [];

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            switch (request)
            {
                case GetInstitutionByIdQuery:
                    return Task.FromResult((TResponse)(object)new InstitutionDto(
                        KgkId, KgkName, "KGK", null, true, new DateTime(2026, 9, 26, 8, 0, 0, DateTimeKind.Utc))
                    {
                        ReviewDate = Review
                    });
                case SetInstitutionReviewDateCommand command:
                    ReviewSets.Add(command);
                    return Task.FromResult((TResponse)(object)new InstitutionReviewDateDto(
                        KgkId, command.Month, command.Day,
                        command.Month is null ? null : new DateOnly(2001, command.Month.Value, command.Day!.Value).ToString("d MMMM", System.Globalization.CultureInfo.InvariantCulture),
                        command.Month is null ? null : new DateOnly(2001, command.Month.Value, command.Day!.Value).AddMonths(6).ToString("d MMMM", System.Globalization.CultureInfo.InvariantCulture)));
                case UpdateInstitutionCommand command:
                    Updates.Add(command);
                    throw new NotSupportedException("The record's own save is not this section's.");
                default:
                    throw new NotSupportedException($"Unhandled request: {request.GetType().Name}");
            }
        }

        public Task Send(IRequest request, CancellationToken cancellationToken = default)
            => throw new NotSupportedException($"Unhandled request: {request.GetType().Name}");
    }
}
