using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;

namespace Wombat.Infrastructure.Activities;

/// <summary>
/// Row locks on <c>Curricula</c>, held in a transaction on the request's own context until its save commits (T396). See
/// <see cref="ICurriculumLock" /> for the race they close.
/// </summary>
/// <remarks>
/// <c>FOR SHARE</c> for an item's add or an adoption, and <c>FOR UPDATE</c> for the version's update. Not
/// <c>FOR NO KEY UPDATE</c>, which the update's own <c>UPDATE</c> takes and which a foreign-key check's key-share lock does
/// not wait for: <c>FOR UPDATE</c> also holds off any other write that inserts a row naming the version (an item, an
/// adoption) by its foreign key, whether or not that write took the shared hold. The plumbing is
/// <see cref="CreditHolds" />, shared with the other holds: a <c>READ COMMITTED</c> transaction, so a request that waited
/// reads what the other committed; a context that already has one is joined; a wait bounded by the command timeout and
/// refused as busy.
/// </remarks>
public sealed class CurriculumLock : ICurriculumLock
{
    private readonly DbContext? _dbContext;

    /// <param name="dbContext">
    /// The request's context: the lock must be held on the connection its save goes through. Anything that is not an EF
    /// context, or a context on another provider, gets holds that do nothing.
    /// </param>
    public CurriculumLock(IApplicationDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        _dbContext = dbContext as DbContext;
    }

    /// <summary>What a version's update is refused with when its hold gives up waiting.</summary>
    public const string ChangeBusy =
        "This curriculum version is being adopted or given items elsewhere right now, so nothing was saved. Save again in a " +
        "moment.";

    /// <summary>What an item's add or an adoption is refused with when its hold gives up waiting.</summary>
    public const string UseBusy =
        "This curriculum version is being changed elsewhere right now, so nothing was saved. Try again in a moment.";

    public Task<ICreditHold> HoldForChangeAsync(int curriculumId, CancellationToken cancellationToken)
        => CreditHolds.HoldAsync(
            _dbContext,
            database => database.ExecuteSqlInterpolatedAsync(
                $"SELECT 1 FROM \"Curricula\" WHERE \"Id\" = {curriculumId} FOR UPDATE",
                cancellationToken),
            ChangeBusy,
            cancellationToken);

    public Task<ICreditHold> HoldForUseAsync(int curriculumId, CancellationToken cancellationToken)
        => CreditHolds.HoldAsync(
            _dbContext,
            database => database.ExecuteSqlInterpolatedAsync(
                $"SELECT 1 FROM \"Curricula\" WHERE \"Id\" = {curriculumId} FOR SHARE",
                cancellationToken),
            UseBusy,
            cancellationToken);
}
