using FluentAssertions;
using MediatR;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Application.Features.EntrustmentDecisions;

namespace Wombat.Application.Tests.Features.CommitteeDecisions;

/// <summary>
/// T362: a committed change to a review tells that review's open pages, and only a command that carried out does. Every
/// command that changes what the review page shows is marked.
/// </summary>
public sealed class CommitteeReviewChangeTests
{
    [Fact]
    public async Task ASucceededReviewCommand_TellsThatReviewsReaders_AndNoOther()
    {
        var notifier = new CommitteeReviewChangeNotifier();
        var told = new List<int>();
        using var seven = notifier.Subscribe(7, () => { told.Add(7); return Task.CompletedTask; });
        using var eight = notifier.Subscribe(8, () => { told.Add(8); return Task.CompletedTask; });

        await new CommitteeReviewChangeBehavior<StartCommitteeReviewCommand, CommitteeReviewDetailDto>(notifier).Handle(
            new StartCommitteeReviewCommand(7, new System.Security.Claims.ClaimsPrincipal()),
            () => Task.FromResult<CommitteeReviewDetailDto>(null!),
            CancellationToken.None);

        told.Should().Equal(7);
    }

    [Fact]
    public async Task ARefusedCommand_TellsNobody()
    {
        var notifier = new CommitteeReviewChangeNotifier();
        var told = 0;
        using var reader = notifier.Subscribe(7, () => { told++; return Task.CompletedTask; });

        var act = () => new CommitteeReviewChangeBehavior<StartCommitteeReviewCommand, CommitteeReviewDetailDto>(notifier).Handle(
            new StartCommitteeReviewCommand(7, new System.Security.Claims.ClaimsPrincipal()),
            () => throw new UnauthorizedAccessException(),
            CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        told.Should().Be(0);
    }

    [Fact]
    public void AReaderThatFails_DoesNotStopTheOthers_AndADisposedReaderIsNotCalled()
    {
        var notifier = new CommitteeReviewChangeNotifier();
        var told = 0;
        using var failing = notifier.Subscribe(7, () => throw new InvalidOperationException("gone"));
        using var working = notifier.Subscribe(7, () => { told++; return Task.CompletedTask; });
        var gone = notifier.Subscribe(7, () => { told += 100; return Task.CompletedTask; });
        gone.Dispose();

        notifier.Changed(7);

        told.Should().Be(1);
        notifier.ReadersOf(7).Should().Be(2);
    }

    [Theory]
    [InlineData(typeof(StartCommitteeReviewCommand))]
    [InlineData(typeof(StagePendingEntrustmentDecisionCommand))]
    [InlineData(typeof(RemovePendingEntrustmentDecisionCommand))]
    [InlineData(typeof(RecordCommitteeDecisionCommand))]
    [InlineData(typeof(RatifyCommitteeDecisionCommand))]
    [InlineData(typeof(CloseFormativeReviewCommand))]
    [InlineData(typeof(LodgeAppealCommand))]
    [InlineData(typeof(ResolveAppealCommand))]
    public void EveryCommandThatChangesAReviewPage_IsMarked(Type command)
        => typeof(ICommitteeReviewChange).IsAssignableFrom(command).Should().BeTrue();
}
