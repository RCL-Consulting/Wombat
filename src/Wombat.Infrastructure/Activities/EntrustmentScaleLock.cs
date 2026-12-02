using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;

namespace Wombat.Infrastructure.Activities;

/// <summary>
/// Row locks on <c>EntrustmentScales</c>, held in a transaction on the request's own context until its save commits
/// (T271). See <see cref="IEntrustmentScaleLock" /> for the race they close.
/// </summary>
/// <remarks>
/// <para>
/// <c>FOR SHARE</c> for a publish or a pin, <c>FOR NO KEY UPDATE</c> for a delete, and <c>FOR UPDATE</c> for an update
/// (T396, on <see cref="HoldForUpdateAsync" />). Shared locks do not conflict with one another,
/// so two publishes binding one scale never wait for each other; each conflicts with the delete's lock, and two deletes
/// conflict with each other. Not <c>FOR UPDATE</c>, for <see cref="EpaCreditLock" />'s reason:
/// it also conflicts with <c>FOR KEY SHARE</c>, the lock a foreign-key check takes on the row it references, so every
/// write naming the scale (a sub-speciality's default, a curriculum item's pin, a progress row, an MSF question) would
/// wait for the delete. Those are T254's races, which the delete's RESTRICT keys and its read-back already answer in
/// words (<c>EntrustmentScaleDeleteRacePostgresTests</c>); the lock is for the one reference no key can see, a jsonb
/// <c>scale_key</c>. The delete's own <c>DELETE</c> takes <c>FOR UPDATE</c> at its save, as it always has.
/// </para>
/// <para>
/// The plumbing is <see cref="CreditHolds" />, shared with <see cref="EpaCreditLock" /> and <see cref="TraineeCreditLock" />:
/// a <c>READ COMMITTED</c> transaction, so a request that waited reads what the other committed; a context that already
/// has one is joined; a wait bounded by the command timeout and refused as busy.
/// </para>
/// </remarks>
public sealed class EntrustmentScaleLock : IEntrustmentScaleLock
{
    private readonly DbContext? _dbContext;

    /// <param name="dbContext">
    /// The request's context: the lock must be held on the connection its save goes through. Anything that is not an EF
    /// context, or a context on another provider, gets holds that do nothing.
    /// </param>
    public EntrustmentScaleLock(IApplicationDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        _dbContext = dbContext as DbContext;
    }

    /// <summary>What a publish is refused with when its hold gives up waiting.</summary>
    public const string BindingBusy =
        "An entrustment scale this form uses is being deleted or changed right now, so nothing was published. Publish " +
        "again in a moment.";

    /// <summary>What a delete is refused with when its hold gives up waiting.</summary>
    public const string DeleteBusy =
        "This entrustment scale is being published into a form or changed elsewhere right now, so it has not been " +
        "deleted. Try again in a moment.";

    public Task<ICreditHold> HoldForBindingAsync(IReadOnlyCollection<int> scaleIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(scaleIds);
        if (scaleIds.Count == 0)
        {
            return Task.FromResult(CreditHolds.Nothing);
        }

        // In id order, so two holders of several scales take them in the same order.
        var ids = scaleIds.Distinct().Order().ToArray();
        return CreditHolds.HoldAsync(
            _dbContext,
            database => database.ExecuteSqlInterpolatedAsync(
                $"SELECT 1 FROM \"EntrustmentScales\" WHERE \"Id\" = ANY({ids}) ORDER BY \"Id\" FOR SHARE",
                cancellationToken),
            BindingBusy,
            cancellationToken);
    }

    /// <summary>What an update of the scale is refused with when its hold gives up waiting (T396).</summary>
    public const string UpdateBusy =
        "This entrustment scale is being used or changed elsewhere right now, so nothing was saved. Save again in a moment.";

    /// <summary>What a curriculum item's pin is refused with when its hold gives up waiting (T396).</summary>
    public const string PinBusy =
        "The entrustment scale this item is pinned to is being changed right now, so nothing was saved. Save again in a moment.";

    /// <summary>
    /// <c>FOR UPDATE</c>, not the delete's <c>FOR NO KEY UPDATE</c> (T396): the update must also wait for, and be waited
    /// for by, every foreign-key check naming the scale or one of its rungs (a progress row, an MSF question, a
    /// sub-speciality's default, a decision on a rung), each a use that makes a reorder change what a stored row means. The
    /// scale first, then its rungs in id order, so two holders take them in the same order.
    /// </summary>
    public Task<ICreditHold> HoldForUpdateAsync(int scaleId, CancellationToken cancellationToken)
        => CreditHolds.HoldAsync(
            _dbContext,
            async database =>
                await database.ExecuteSqlInterpolatedAsync(
                    $"SELECT 1 FROM \"EntrustmentScales\" WHERE \"Id\" = {scaleId} FOR UPDATE",
                    cancellationToken)
                + await database.ExecuteSqlInterpolatedAsync(
                    $"SELECT 1 FROM \"EntrustmentLevels\" WHERE \"ScaleId\" = {scaleId} ORDER BY \"Id\" FOR UPDATE",
                    cancellationToken),
            UpdateBusy,
            cancellationToken);

    public Task<ICreditHold> HoldForPinAsync(int? scaleId, CancellationToken cancellationToken)
        => scaleId is not { } id
            ? Task.FromResult(CreditHolds.Nothing)
            : CreditHolds.HoldAsync(
                _dbContext,
                database => database.ExecuteSqlInterpolatedAsync(
                    $"SELECT 1 FROM \"EntrustmentScales\" WHERE \"Id\" = {id} FOR SHARE",
                    cancellationToken),
                PinBusy,
                cancellationToken);

    public Task<ICreditHold> HoldForDeleteAsync(int scaleId, CancellationToken cancellationToken)
        => CreditHolds.HoldAsync(
            _dbContext,
            database => database.ExecuteSqlInterpolatedAsync(
                $"SELECT 1 FROM \"EntrustmentScales\" WHERE \"Id\" = {scaleId} FOR NO KEY UPDATE",
                cancellationToken),
            DeleteBusy,
            cancellationToken);
}
