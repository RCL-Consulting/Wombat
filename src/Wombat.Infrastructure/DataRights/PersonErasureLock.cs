using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;
using Wombat.Infrastructure.Activities;

namespace Wombat.Infrastructure.DataRights;

/// <summary>
/// Row locks on the person's account (<c>AspNetUsers</c>), held in a transaction on the request's own context until its
/// save commits (T276). See <see cref="IPersonErasureLock" /> for the race they close.
/// </summary>
/// <remarks>
/// <c>FOR SHARE</c> for a write about the person that leaves their account alone, <c>FOR NO KEY UPDATE</c> for admission
/// and a programme end, which write it or the profile, and for the erasure (<see cref="ErasureExecutor.LockPersonAsync" />). Each shared lock conflicts with
/// the two update locks, and the update locks with each other; shared locks do not conflict, so scheduling and campaign
/// creation for one person never wait for each other. An id that names no account locks nothing, and the caller's own
/// check then finds no current trainee. Held the way the credit locks are (<see cref="CreditHolds" />).
/// </remarks>
public sealed class PersonErasureLock : IPersonErasureLock
{
    /// <summary>What a write about the person is refused with when its hold gives up waiting on an erasure.</summary>
    public const string Busy =
        "This person's data is being erased or changed right now, so nothing was saved. Try again in a moment.";

    private readonly DbContext? _dbContext;

    /// <param name="dbContext">
    /// The request's context: the lock must be held on the connection its save goes through. Anything that is not an EF
    /// context, or a context on another provider, gets holds that do nothing.
    /// </param>
    public PersonErasureLock(IApplicationDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        _dbContext = dbContext as DbContext;
    }

    public Task<ICreditHold> HoldAgainstErasureAsync(string userId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        return CreditHolds.HoldAsync(
            _dbContext,
            database => database.ExecuteSqlInterpolatedAsync(
                $"SELECT 1 FROM \"AspNetUsers\" WHERE \"Id\" = {userId} FOR SHARE",
                cancellationToken),
            Busy,
            cancellationToken);
    }

    public Task<ICreditHold> HoldForAccountChangeAsync(string userId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        return CreditHolds.HoldAsync(
            _dbContext,
            database => database.ExecuteSqlInterpolatedAsync(
                $"SELECT 1 FROM \"AspNetUsers\" WHERE \"Id\" = {userId} FOR NO KEY UPDATE",
                cancellationToken),
            Busy,
            cancellationToken);
    }
}
