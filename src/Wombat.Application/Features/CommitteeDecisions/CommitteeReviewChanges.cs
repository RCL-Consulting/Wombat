using System.Collections.Concurrent;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Wombat.Application.Features.CommitteeDecisions;

/// <summary>
/// A command that changes one committee review: what an open review page shows (its state, its agenda, its staged
/// decisions, its decision, its appeals). <see cref="CommitteeReviewChangeBehavior{TRequest, TResponse}" /> tells every
/// open page of the review once such a command has succeeded (T362).
/// </summary>
public interface ICommitteeReviewChange
{
    /// <summary>The review the command changes.</summary>
    int ReviewId { get; }
}

/// <summary>
/// Tells the open pages of a committee review that it changed, so a panel member's page follows the chair's stages,
/// removals, record and ratify without a reload (T362). One per process: each Blazor Server circuit is a reader, and a
/// change committed in one circuit reaches the others through this. Nothing is said about what changed; a page reads
/// the review again, through its own authorisation.
/// </summary>
public interface ICommitteeReviewChangeNotifier
{
    /// <summary>Says that <paramref name="reviewId" /> changed. Returns at once; each reader is called on its own.</summary>
    void Changed(int reviewId);

    /// <summary>Calls <paramref name="onChanged" /> after each change to <paramref name="reviewId" />, until disposed.</summary>
    IDisposable Subscribe(int reviewId, Func<Task> onChanged);
}

/// <summary>The in-process notifier: a singleton. A reader that throws is logged and does not stop the others.</summary>
public sealed class CommitteeReviewChangeNotifier : ICommitteeReviewChangeNotifier
{
    private readonly ConcurrentDictionary<int, ConcurrentDictionary<Guid, Func<Task>>> _readers = new();
    private readonly ILogger _logger;

    public CommitteeReviewChangeNotifier(ILogger<CommitteeReviewChangeNotifier> logger) => _logger = logger;

    /// <summary>For a test: nothing is logged.</summary>
    public CommitteeReviewChangeNotifier()
        : this(NullLogger<CommitteeReviewChangeNotifier>.Instance)
    {
    }

    /// <inheritdoc />
    public void Changed(int reviewId)
    {
        if (!_readers.TryGetValue(reviewId, out var readers))
        {
            return;
        }

        foreach (var reader in readers.Values)
        {
            _ = CallAsync(reviewId, reader);
        }
    }

    /// <inheritdoc />
    public IDisposable Subscribe(int reviewId, Func<Task> onChanged)
    {
        ArgumentNullException.ThrowIfNull(onChanged);
        var key = Guid.NewGuid();
        _readers.GetOrAdd(reviewId, _ => new ConcurrentDictionary<Guid, Func<Task>>())[key] = onChanged;
        return new Subscription(this, reviewId, key);
    }

    /// <summary>How many readers follow <paramref name="reviewId" />: for a test.</summary>
    public int ReadersOf(int reviewId) => _readers.TryGetValue(reviewId, out var readers) ? readers.Count : 0;

    private async Task CallAsync(int reviewId, Func<Task> reader)
    {
        try
        {
            await reader();
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "A reader of committee review {ReviewId} failed to follow its change.", reviewId);
        }
    }

    // An emptied review keeps its (empty) map: removing it would race a reader subscribing at the same moment, and there
    // is one small map per review opened since the process started.
    private void Unsubscribe(int reviewId, Guid key)
    {
        if (_readers.TryGetValue(reviewId, out var readers))
        {
            readers.TryRemove(key, out _);
        }
    }

    private sealed class Subscription(CommitteeReviewChangeNotifier owner, int reviewId, Guid key) : IDisposable
    {
        private int _disposed;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                owner.Unsubscribe(reviewId, key);
            }
        }
    }
}

/// <summary>
/// After a <see cref="ICommitteeReviewChange" /> command succeeds, tells the review's open pages (T362). A refused or
/// failed command changed nothing, so says nothing.
/// </summary>
public sealed class CommitteeReviewChangeBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ICommitteeReviewChangeNotifier _notifier;

    public CommitteeReviewChangeBehavior(ICommitteeReviewChangeNotifier notifier) => _notifier = notifier;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var response = await next();
        if (request is ICommitteeReviewChange change)
        {
            _notifier.Changed(change.ReviewId);
        }

        return response;
    }
}
