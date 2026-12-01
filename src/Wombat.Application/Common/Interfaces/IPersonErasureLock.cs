namespace Wombat.Application.Common.Interfaces;

/// <summary>
/// The lock an erasure and the writes that create something about a person share, on the person's account row (T276).
/// </summary>
/// <remarks>
/// <para>
/// An erasure (<c>ErasureExecutor</c>) holds the person's account row from before it reads anything about them until it
/// commits. Scheduling a committee review, creating a feedback campaign and admitting a registrar each hold the same row,
/// from before they check that the person is a current trainee until their save commits. So one waits for the other:
/// a review, campaign or profile created while the erasure runs either lands before it, and the erasure reads it and ends
/// it, or after it, and its check reads the erased account and refuses. Until T276 the erasure read under READ COMMITTED
/// and locked nothing, so a record created in between landed under the original id.
/// </para>
/// <para>
/// The hold is a <see cref="ICreditHold" />: commit it after the save; disposing it uncommitted rolls the save back. A
/// context with a transaction already open is joined. On anything but PostgreSQL a hold does nothing.
/// </para>
/// </remarks>
public interface IPersonErasureLock
{
    /// <summary>
    /// For a write that creates something about the person without changing their account (a review, a campaign): holds
    /// the account row shared, so such writes never wait for one another, only for an erasure. Take it before the check
    /// that the person is a current trainee.
    /// </summary>
    /// <exception cref="InvalidOperationException">The wait outlasted the command timeout; nothing was held.</exception>
    Task<ICreditHold> HoldAgainstErasureAsync(string userId, CancellationToken cancellationToken);

    /// <summary>
    /// For a write that changes the account or ends the person's programme (admission, Mark complete, Deactivate): holds
    /// the account row as an update does, so two such writes for one person take turns, and an erasure waits for either.
    /// Admission takes it as its transaction's first statement, joined to it; an erasure that committed after the
    /// admission's checks has taken PendingTrainee away, so the role swap fails and the admission rolls back.
    /// </summary>
    /// <remarks>
    /// Lock order: the account row before any trainee profile (<c>ITraineeCreditLock</c>), as the erasure takes them (it
    /// locks the account, then updates the profiles). A programme end takes this before its end hold for that reason, so the
    /// two never each hold what the other waits for. A credit hold on a profile takes no account lock, so it is outside
    /// the order and only ever waits.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The wait outlasted the command timeout; nothing was held.</exception>
    Task<ICreditHold> HoldForAccountChangeAsync(string userId, CancellationToken cancellationToken);
}

/// <summary>
/// A lock that holds nothing: what a handler constructed without one (a unit test on EF InMemory, where no lock can be
/// taken) uses. The host always injects <c>PersonErasureLock</c>.
/// </summary>
public static class PersonErasureLocks
{
    public static IPersonErasureLock None { get; } = new NoLock();

    private sealed class NoLock : IPersonErasureLock
    {
        public Task<ICreditHold> HoldAgainstErasureAsync(string userId, CancellationToken cancellationToken)
            => Task.FromResult<ICreditHold>(NoHold.Instance);

        public Task<ICreditHold> HoldForAccountChangeAsync(string userId, CancellationToken cancellationToken)
            => Task.FromResult<ICreditHold>(NoHold.Instance);
    }

    private sealed class NoHold : ICreditHold
    {
        public static NoHold Instance { get; } = new();

        public Task CommitAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
