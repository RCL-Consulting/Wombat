using System.Security.Claims;
using AngleSharp.Dom;
using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.ListActivitiesBySubject;
using Wombat.Application.Features.Activities.Queries.ListNeedsYou;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.Activities;
using Wombat.Web.Services;
using Wombat.Web.Tests.TestSupport;

namespace Wombat.Web.Tests.Activities;

/// <summary>
/// T342, flow 03 (R3-C-Mine, R3-Spec § 1): My activities opens with Needs you when there is any, then All activities a
/// page at a time, each row its activity's link, who has it now, its state and its credit.
/// </summary>
public sealed class MyActivitiesTests : TestContext
{
    private readonly TestAuthorizationContext _auth;

    public MyActivitiesTests()
    {
        _auth = this.AddTestAuthorization();
        _auth.SetAuthorized("trainee@test");
        // D55: the Log an activity links are offered to the Trainee role alone. Before the claims: bUnit's SetRoles drops
        // the claims set before it.
        _auth.SetRoles(WombatRoles.Trainee);
        _auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, "trainee-1"));
        // A page turn moves the focus (ElementReference.FocusAsync, a JS call).
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    /// <summary>What <see cref="Microsoft.AspNetCore.Components.ElementReference" />.FocusAsync calls.</summary>
    private const string FocusIdentifier = "Blazor._internal.domWrapper.focus";

    [Fact]
    public void TheSubtitle_SaysTheListsOrder()
    {
        var cut = RenderMine([], [ActivityRows.Row(1)]);

        cut.Find(".page-subtitle").TextContent.Trim().Should().Be("Everything you have filed or logged, newest encounter first.");
    }

    [Fact]
    public void NeedsYou_ComesFirst_WithItsCountInWords_ItsRule_AndWhyEachRowIsThere()
    {
        var returned = ActivityRows.Returned(2);
        var draft = ActivityRows.Row(1);
        var cut = RenderMine([returned, draft], [draft, returned, ActivityRows.Row(3, "completed", "Completed")]);

        var sections = cut.FindAll("section").ToList();
        sections.Should().HaveCount(2);
        var needsYou = sections[0];
        needsYou.QuerySelector("h2")!.Id.Should().Be("needs-you-heading");
        Text(needsYou.QuerySelector("h2")!).Should().Be("Needs you 2, 2 items");
        needsYou.QuerySelector("h2 .badge")!.GetAttribute("aria-hidden").Should().Be("true", "the figure is read as words (A16)");
        needsYou.QuerySelector(".needs-you-rule")!.TextContent.Should().Be(
            "Your drafts, and work returned to you. A request you can still cancel is with its assessor, so it is not here: it is under All activities.");

        needsYou.QuerySelectorAll(".needs-you-why").Select(why => why.TextContent).Should().Equal(
            "Returned to you by Sarah Botha on 2026-09-29. Change it and submit again.",
            "Not submitted yet. It is in nobody's inbox until you submit it.");
        needsYou.QuerySelectorAll(".needs-you-row .badge").Select(badge => badge.TextContent).Should().Equal("Draft", "Draft");

        Text(sections[1].QuerySelector("h2")!).Should().Be("All activities (3)");
    }

    /// <summary>T348: a teaching log's draft names its own move, Log, not Submit.</summary>
    [Fact]
    public void ATeachingLogsDraft_InNeedsYou_SaysUntilYouLogIt()
    {
        var log = ActivityRows.Row(1) with { AuthorMoveKey = "log", AuthorMoveFinishes = true };
        var cut = RenderMine([log], [log]);

        cut.Find(".needs-you-why").TextContent.Should().Be("Not logged yet. Nothing happens to it until you log it.");
    }

    [Fact]
    public void NeedsYou_IsNotDrawn_WhenNothingNeedsYou()
    {
        var cut = RenderMine([], [ActivityRows.Row(1, "requested", "Requested")]);

        cut.FindAll("#needs-you-heading").Should().BeEmpty();
        cut.Markup.Should().NotContain("needs-you-rule");
    }

    /// <summary>
    /// The link's second line: "to" the one a request goes to, "with" the one a reflection or a review is discussed with
    /// (the type's shape), none without a nominee, and none where the name already ends with the nominee (E7). A visually
    /// hidden ", " parts the two lines (A16).
    /// </summary>
    [Fact]
    public void EachLink_NamesItsNominee_ToOrWith_BehindAHiddenComma()
    {
        var cut = RenderMine([], [
            ActivityRows.Row(1),
            ActivityRows.Row(2, typeName: "Reflective Exercise (Paediatrics)", nominee: "Sarah Botha", shape: ActivityTypeShape.DiscussedOrReviewed, epaCode: "PAED-001"),
            ActivityRows.Row(3, typeName: "KGK Teaching Session Log", nominee: null, shape: ActivityTypeShape.LoggedByYou, epaCode: "PAED-015"),
            ActivityRows.Row(4, epaCode: "PAED-002") with { DisplayName = "Mini-CEX (Paediatrics) · PAED-002 · 2026-09-25 · Sarah Botha", DisplayNameHasNominee = true, NomineeName = "Sarah Botha" }
        ]);

        var links = cut.FindAll("tbody a.activity-link").ToList();
        links.Select(link => link.TextContent).Should().Equal(
            "Mini-CEX (Paediatrics) · PAED-003 · 2026-09-25, to David Naidoo",
            "Reflective Exercise (Paediatrics) · PAED-001 · 2026-09-25, with Sarah Botha",
            "KGK Teaching Session Log · PAED-015 · 2026-09-25",
            "Mini-CEX (Paediatrics) · PAED-002 · 2026-09-25 · Sarah Botha");
        links[0].QuerySelector(".visually-hidden")!.TextContent.Should().Be(", ");
        links[0].QuerySelector(".activity-link-to")!.TextContent.Should().Be("to David Naidoo");
        links.Should().OnlyContain(link => !link.HasAttribute("aria-label"), "no two links read the same here");
    }

    /// <summary>
    /// T385: a link's date never breaks at its hyphens ("2026-10-" / "18" at 901 and 1000px): it is a nowrap span inside the
    /// name, and the link reads as before.
    /// </summary>
    [Fact]
    public void ALinksDate_IsKeptWhole()
    {
        var cut = RenderMine([], [ActivityRows.Row(1, observedOn: new DateOnly(2026, 10, 18))]);

        var link = cut.Find("tbody a.activity-link");
        link.QuerySelectorAll("span.nowrap").Select(span => span.TextContent).Should().Equal("2026-10-18");
        link.TextContent.Should().Be("Mini-CEX (Paediatrics) · PAED-003 · 2026-10-18, to David Naidoo");
    }

    /// <summary>T280: two links that would read the same are told apart by their state, in a name that starts with their words.</summary>
    [Fact]
    public void TwoLinksThatReadTheSame_AreToldApartByTheirState()
    {
        var cut = RenderMine([], [
            ActivityRows.Row(1, nominee: null),
            ActivityRows.Row(2, "cancelled", "Cancelled", nominee: null, holder: new ActivityHolderDto(ActivityHolderKind.Closed, null, null, false, null))
        ]);

        cut.FindAll("tbody a.activity-link").Select(link => link.GetAttribute("aria-label")).Should().Equal(
            "Mini-CEX (Paediatrics) · PAED-003 · 2026-09-25, Draft",
            "Mini-CEX (Paediatrics) · PAED-003 · 2026-09-25, Cancelled");
    }

    [Fact]
    public void WhoHasItNow_IsWordedForEachKindOfHolder()
    {
        var cut = RenderMine([], [
            ActivityRows.Row(1),
            ActivityRows.Row(2, "requested", "Requested", holder: new ActivityHolderDto(ActivityHolderKind.Person, "thandi", "Thandi Zulu", false, ActivityRows.When)),
            ActivityRows.Row(3, "awaiting_review", "Awaiting review", holder: new ActivityHolderDto(ActivityHolderKind.Waiting, null, null, false, ActivityRows.When)),
            ActivityRows.Row(4, "completed", "Completed", holder: new ActivityHolderDto(ActivityHolderKind.Done, null, null, false, ActivityRows.When), creditedItemCount: 1),
            ActivityRows.Row(5, "declined", "Declined", holder: new ActivityHolderDto(ActivityHolderKind.Closed, null, null, false, ActivityRows.When)),
            ActivityRows.Row(6, "requested", "Requested", holder: new ActivityHolderDto(ActivityHolderKind.Person, "trainee-1", "Sipho Ndlovu", true, ActivityRows.When))
        ]);

        Cells(cut, 1).Should().Equal("You", "Thandi Zulu", "Nobody named", "Done", "Closed", "You");
        Cells(cut, 3).Should().Equal("—", "—", "—", "1 item", "—", "—");
        // Done is green whatever the state is called (D44); a refusal is red.
        cut.FindAll("tbody tr").ToList()[3].QuerySelector(".badge")!.ClassList.Should().Contain("badge-completed");
        cut.FindAll("tbody tr").ToList()[4].QuerySelector(".badge")!.ClassList.Should().Contain("badge-declined");
    }

    /// <summary>A8: the table stacks below 641px with its header row still in it, and says so in roles, not only in tags.</summary>
    [Fact]
    public void TheTable_StacksWithAHiddenHeaderAndExplicitRoles()
    {
        var cut = RenderMine([], [ActivityRows.Row(1)]);

        var table = cut.Find("table");
        table.ClassList.Should().Contain("clinic-table").And.Contain("clinic-table--stack");
        table.GetAttribute("role").Should().Be("table");
        cut.Find("thead").GetAttribute("role").Should().Be("rowgroup");
        cut.Find("tbody").GetAttribute("role").Should().Be("rowgroup");
        cut.FindAll("tr").Should().OnlyContain(row => row.GetAttribute("role") == "row");
        cut.FindAll("th").Should().OnlyContain(header => header.GetAttribute("role") == "columnheader" && header.GetAttribute("scope") == "col");
        cut.FindAll("td").Select(cell => cell.GetAttribute("data-label")).Should().Equal(null, "Who has it now", null, "Credit");
    }

    [Fact]
    public void ACreditedRow_LinksItsCreditToTheEpasPage_NamedForWhereItLands()
    {
        // T355 (C7; Q7; R3-W-mine-credit): "1 item" is a link to the EPA's page under My progress, named "1 item to
        // PAED-001, in My progress"; "—" (MSF, which credits nothing towards a target) and "None" stay text.
        var done = new ActivityHolderDto(ActivityHolderKind.Done, null, null, false, ActivityRows.When);
        var cut = RenderMine([],
        [
            ActivityRows.Row(1, state: "recorded", stateLabel: "Recorded", typeName: "Multi-Source Feedback (Paediatrics)", nominee: null,
                holder: done, creditedItemCount: null, epaCode: "PAED-010"),
            ActivityRows.Row(2, state: "completed", stateLabel: "Completed", holder: done, creditedItemCount: 1, epaCode: "PAED-001"),
            ActivityRows.Row(3, state: "completed", stateLabel: "Completed", holder: done, creditedItemCount: 0, epaCode: "PAED-012",
                observedOn: new DateOnly(2026, 10, 3)) with { EpaInForce = false }
        ]);

        var credit = cut.FindAll("tbody tr").Select(row => row.QuerySelectorAll("td")[3]).ToList();
        credit[0].QuerySelector("a").Should().BeNull();
        Text(credit[0]).Should().Be("—");

        var link = credit[1].QuerySelector("a.credit-link")!;
        link.TextContent.Trim().Should().Be("1 item");
        link.GetAttribute("href").Should().Be("/portfolio/progress/5000");
        link.GetAttribute("aria-label").Should().Be("1 item to PAED-001, in My progress");

        credit[2].QuerySelector("a").Should().BeNull();
        Text(credit[2]).Should().Be("None");
        // Nothing else on the page changes (the fence): the paused mark is flow 03's.
        Text(cut.FindAll("tbody tr").ToList()[2].QuerySelectorAll("td").First()).Should().Contain("PAED-012 (no longer in use)");
    }

    [Fact]
    public void ACreditToAnEpaWhosePageDoesNotOpen_StaysText()
    {
        // T355, build review G4: credited under a curriculum she no longer holds (a version move, a removed item), the EPA
        // has no page under My progress; a link would land on "Page not found".
        var done = new ActivityHolderDto(ActivityHolderKind.Done, null, null, false, ActivityRows.When);
        var cut = RenderMine([],
        [
            ActivityRows.Row(2, state: "completed", stateLabel: "Completed", holder: done, creditedItemCount: 1, epaCode: "PAED-001")
                with { EpaPageOpens = false }
        ]);

        var credit = cut.Find("tbody tr").QuerySelectorAll("td")[3];
        credit.QuerySelector("a").Should().BeNull();
        Text(credit).Should().Be("1 item");
    }

    [Fact]
    public void AllActivities_ComeAPageAtATime()
    {
        var sender = new Sender([], Enumerable.Range(1, 20).Select(id => ActivityRows.Row(id)).ToList(), totalCount: 45);
        var cut = Render(sender);

        Text(cut.Find("#all-activities-heading")).Should().Be("All activities (45)");
        cut.Find(".pager-info").TextContent.Should().Be("Showing 1–20 of 45");
        sender.Pages.Should().Equal(1);

        cut.FindAll(".pager-actions button").Single(button => button.TextContent == "Next").Click();

        cut.WaitForAssertion(() => sender.Pages.Should().Equal(1, 2));
        cut.Find(".pager-info").TextContent.Should().Be("Showing 21–40 of 45");
        // The button pressed may now be disabled: the list's heading takes the focus.
        cut.WaitForAssertion(() => JSInterop.Invocations[FocusIdentifier].Should().ContainSingle());
    }

    [Fact]
    public void OnePageOfActivities_DrawsNoPager()
    {
        // P3: R3-R07's seven rows draw none; the pager comes only past one page, as every flow 12 and 13 list.
        var cut = Render(new Sender([], Enumerable.Range(1, 7).Select(id => ActivityRows.Row(id)).ToList(), totalCount: 7));

        Text(cut.Find("#all-activities-heading")).Should().Be("All activities (7)");
        cut.FindAll(".pager, .pager-info").Should().BeEmpty();
    }

    [Fact]
    public void Empty_SaysNoActivitiesYet_AndOffersLogAnActivity()
    {
        var cut = RenderMine([], []);

        cut.Find(".state-panel-title").TextContent.Should().Be("No activities yet");
        cut.Find(".state-panel-copy").TextContent.Should().Be("Log an activity to ask an assessor to rate an encounter, or to log a teaching session.");
        cut.Find(".detail-card--empty a[href='/activities/new']").TextContent.Trim().Should().Be("Log an activity");
        cut.FindAll("table").Should().BeEmpty();
    }

    [Theory]
    [InlineData]
    [InlineData(WombatRoles.PendingTrainee)]
    [InlineData(WombatRoles.Assessor)]
    public void WithoutTheTraineeRole_NeitherLogAnActivityLinkIsOffered(params string[] roles)
    {
        // D55: /activities/new admits the Trainee role alone, so a graduate (no role), a pending trainee or an assessor
        // reading their own list is not offered a page that would refuse them, nor told to log one.
        _auth.SetRoles(roles);
        _auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, "trainee-1"));

        var cut = RenderMine([], []);

        cut.Find(".state-panel-title").TextContent.Should().Be("No activities yet");
        cut.Find(".state-panel-copy").TextContent.Should().Be("Nothing has been filed about you.");
        cut.FindAll("a[href='/activities/new']").Should().BeEmpty();
        cut.FindAll(".actions-cell").Should().BeEmpty("T379 step 8: with nothing to offer, the header draws no empty actions cell");
    }

    [Fact]
    public void ALoadFailure_SaysSoInItsOwnWords_NeverTheExceptions_AndOffersTryAgain()
    {
        var cut = Render(new Sender([], [], fail: new InvalidOperationException("Npgsql: connection refused")));

        cut.WaitForAssertion(() => cut.Find(".alert").TextContent.Should().Contain(MyActivities.LoadFailed));
        cut.Markup.Should().NotContain("Npgsql");
        cut.Find(".alert button").TextContent.Trim().Should().Be("Try again");
    }

    // ---- a former trainee (T379, flow 13, S7, S18, N7; R3-R07) ----

    [Fact]
    public void TheTable_IsCaptioned_WithWhatItsHeadingDoesNotSay()
    {
        var cut = RenderMine([], [ActivityRows.Row(1)]);

        cut.Find("table caption").TextContent.Should().Be("Every activity filed by you or about you, with who has it now and its credit.");
    }

    [Fact]
    public void AFormerTrainee_IsToldTheListIsReadOnly_AndWhy_AfterTheBuiltSubtitle()
    {
        SignInAsAFormerTrainee();

        var cut = Render(new Sender([], [ActivityRows.Row(1, "completed", "Completed")], endedOn: new DateOnly(2026, 10, 24)));

        cut.Find(".page-subtitle").TextContent.Trim().Should().Be(
            "Everything you have filed or logged, newest encounter first. Read-only: your programme ended on 2026-10-24, so nothing new can be filed.");
        cut.FindAll("a[href='/activities/new']").Should().BeEmpty("D55: no Log an activity");
    }

    [Fact]
    public void AnActivityObservedAfterTheLastDay_CarriesItsNoteRow_UnderIt()
    {
        // R3-R07: Pieter du Plessis's Mini-CEX, observed 2026-10-25, the day after his last; "to David Naidoo" under its title
        // as built for any row (N7), then flow 03's note row, the line sharing the row's edge.
        SignInAsAFormerTrainee();
        var after = ActivityRows.Row(2, "completed", "Completed", epaCode: "PAED-002", observedOn: new DateOnly(2026, 10, 25), creditedItemCount: 0)
            with { ObservedAfterEnd = true };
        var before = ActivityRows.Row(1, "completed", "Completed", observedOn: new DateOnly(2026, 10, 20));

        var cut = Render(new Sender([], [after, before], endedOn: new DateOnly(2026, 10, 24)));

        var rows = cut.FindAll("tbody tr").ToList();
        rows.Should().HaveCount(3);
        rows[0].ClassList.Should().Contain("has-note");
        rows[0].QuerySelector(".activity-link-to")!.TextContent.Should().Be("to David Naidoo");
        var note = rows[1].QuerySelector("td.history-note")!;
        note.GetAttribute("colspan").Should().Be("4");
        note.TextContent.Should().Be("Observed after your last day in the programme, 2026-10-24, so it counts towards nothing.");
        rows[2].ClassList.Should().NotContain("has-note");
    }

    [Fact]
    public void ATrainee_IsToldNothingNew_WhenNoProgrammeHasEnded()
    {
        var cut = RenderMine([], [ActivityRows.Row(1)]);

        cut.Find(".page-subtitle").TextContent.Should().NotContain("Read-only");
        cut.FindAll("td.history-note").Should().BeEmpty();
    }

    private void SignInAsAFormerTrainee()
    {
        _auth.SetRoles();
        _auth.SetClaims(
            new Claim(ClaimTypes.NameIdentifier, "trainee-1"),
            new Claim(Wombat.Application.Common.Security.WombatClaimTypes.TraineeRecord, "true"));
    }

    // The Activity inbox's tests, the registrar's empty state among them, moved to ActivityInboxTests when T350 (flow 04)
    // redrew the page in two sections.

    // ---- helpers -----------------------------------------------------------------------------------------------------

    private IRenderedComponent<MyActivities> RenderMine(IReadOnlyList<ActivitySummaryDto> needsYou, IReadOnlyList<ActivitySummaryDto> rows)
        => Render(new Sender(needsYou, rows));

    private IRenderedComponent<MyActivities> Render(Sender sender)
    {
        Services.AddSingleton<IScopedSender>(sender);
        var cut = RenderComponent<MyActivities>();
        cut.WaitForState(() => cut.FindAll(".skeleton").Count == 0);
        return cut;
    }

    private static IReadOnlyList<string> Cells(IRenderedFragment cut, int column)
        => cut.FindAll("tbody tr").Select(row => row.QuerySelectorAll("td")[column].TextContent.Trim()).ToList();

    private static string Text(IElement element)
        => string.Join(" ", element.TextContent.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private sealed class Sender(
        IReadOnlyList<ActivitySummaryDto> needsYou,
        IReadOnlyList<ActivitySummaryDto> rows,
        int? totalCount = null,
        Exception? fail = null,
        DateOnly? endedOn = null) : IScopedSender
    {
        public List<int> Pages { get; } = [];

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            if (fail is not null)
            {
                throw fail;
            }

            object answer = request switch
            {
                ListNeedsYouQuery => needsYou,
                ListActivitiesBySubjectQuery query => Page(query),
                _ => throw new NotSupportedException($"Unhandled request: {request.GetType().Name}")
            };
            return Task.FromResult((TResponse)answer);
        }

        private ActivityListPageDto Page(ListActivitiesBySubjectQuery query)
        {
            Pages.Add(query.Page);
            query.PageSize.Should().Be(20, "the page opens at 20 rows");
            query.SubjectUserId.Should().Be("trainee-1");
            return new ActivityListPageDto(rows, query.Page, query.PageSize, totalCount ?? rows.Count) { SubjectEndedOn = endedOn };
        }

        public Task Send(IRequest request, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();
    }
}
