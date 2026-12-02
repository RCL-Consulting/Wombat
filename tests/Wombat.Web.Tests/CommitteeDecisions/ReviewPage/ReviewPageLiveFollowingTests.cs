using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Application.Features.EntrustmentDecisions;
using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Web.Tests.CommitteeDecisions.ReviewPage;

/// <summary>
/// T362: a panel member's open review page follows the chair's changes live. A change committed in another circuit
/// (<see cref="ICommitteeReviewChangeNotifier" />) reads the review again in place, as Refresh does, and the status says
/// what changed; nothing is said when nothing did; the page stops following when it is gone.
/// </summary>
public sealed class ReviewPageLiveFollowingTests : ReviewPageTestBase
{
    private readonly CommitteeReviewChangeNotifier _notifier = new();

    public ReviewPageLiveFollowingTests() => Services.AddSingleton<ICommitteeReviewChangeNotifier>(_notifier);

    [Fact]
    public void TheChairStagingADecision_ReachesAMembersOpenPage_WithoutAReload()
    {
        SignInAs(Naidoo);
        var cut = Render(Review(callerChairs: false));
        _notifier.ReadersOf(ReviewId).Should().Be(1, "the page follows its review");

        Clock.Value = Now.AddMinutes(3);
        Sender.Now<ListPendingEntrustmentDecisionsForReviewQuery>(_ => new[] { Pending(1, "5", [12]) });
        _notifier.Changed(ReviewId);

        cut.WaitForAssertion(() => Text(cut.Find("#sitting-as-of")).Should().Be("As of 14:05 SAST. Now 1 staged."));
    }

    [Fact]
    public void TheChairRecordingTheDecision_TurnsAMembersPageToDecided()
    {
        SignInAs(Naidoo);
        var cut = Render(Review(callerChairs: false));

        Sender.Now<GetCommitteeReviewByIdQuery>(_ => Review(CommitteeReviewState.Decided, callerChairs: false));
        _notifier.Changed(ReviewId);

        cut.WaitForAssertion(() => Text(cut.Find(".sitting-bar-state")).Should().Be("Decided"));
        Text(cut.Find("#sitting-as-of")).Should().Be("As of 14:02 SAST. Now Decided.");
    }

    [Fact]
    public void AChangeThatArrivesWhileTheReviewIsBeingReadAgain_IsReadOnceMore_NotDropped()
    {
        SignInAs(Naidoo);
        var cut = Render(Review(callerChairs: false));

        // The first re-read is answered with the review as it was, and the chair records while it is under way; only a
        // second read sees it.
        var reads = 0;
        Sender.Now<GetCommitteeReviewByIdQuery>(_ =>
        {
            reads++;
            if (reads == 1)
            {
                _notifier.Changed(ReviewId);
                return Review(callerChairs: false);
            }

            return Review(CommitteeReviewState.Decided, callerChairs: false);
        });
        _notifier.Changed(ReviewId);

        cut.WaitForAssertion(() => Text(cut.Find(".sitting-bar-state")).Should().Be("Decided"));
        reads.Should().Be(2);
        Text(cut.Find("#sitting-as-of")).Should().Be("As of 14:02 SAST. Now Decided.");
    }

    [Fact]
    public void AChangeWhileTheReadersOwnRefreshReads_IsReadOnceMore_AndKeepsWhatRefreshFound()
    {
        SignInAs(Naidoo);
        var cut = Render(Review(callerChairs: false));

        var reads = 0;
        Sender.Now<GetCommitteeReviewByIdQuery>(_ =>
        {
            reads++;
            if (reads == 1)
            {
                _notifier.Changed(ReviewId);
            }

            return Review(CommitteeReviewState.Decided, callerChairs: false);
        });
        Button(cut, "Refresh").Click();

        cut.WaitForAssertion(() => reads.Should().Be(2));
        Text(cut.Find("#sitting-as-of")).Should().Be("As of 14:02 SAST. Now Decided.", "the second read found nothing new");
    }

    [Fact]
    public void AReviewThatDidNotLoad_IsNotFollowed()
    {
        SignInAs(Naidoo);
        Sender.On<GetCommitteeReviewByIdQuery>(_ => throw new UnauthorizedAccessException());

        RenderComponent<Wombat.Web.Components.Pages.CommitteeDecisions.ReviewDetail>(
            parameters => parameters.Add(page => page.ReviewId, ReviewId));

        _notifier.ReadersOf(ReviewId).Should().Be(0);
    }

    [Fact]
    public void AChangeThatChangesNothingTheStatusReports_OnlyMovesTheTime()
    {
        SignInAs(Naidoo);
        var cut = Render(Review(callerChairs: false));

        Clock.Value = Now.AddMinutes(10);
        _notifier.Changed(ReviewId);

        cut.WaitForAssertion(() => Text(cut.Find("#sitting-as-of")).Should().Be("As of 14:12 SAST"));
    }

    [Fact]
    public void AnotherReviewsChange_IsNotRead()
    {
        SignInAs(Naidoo);
        var cut = Render(Review(callerChairs: false));
        var reads = Sender.Sent<GetCommitteeReviewByIdQuery>().Count;

        _notifier.Changed(ReviewId + 1);

        Sender.Sent<GetCommitteeReviewByIdQuery>().Count.Should().Be(reads);
        Text(cut.Find("#sitting-as-of")).Should().Be("As of 14:02 SAST");
    }

    [Fact]
    public void AClosedPage_StopsFollowing()
    {
        SignInAs(Naidoo);
        Render(Review(callerChairs: false));

        DisposeComponents();

        _notifier.ReadersOf(ReviewId).Should().Be(0);
    }
}
