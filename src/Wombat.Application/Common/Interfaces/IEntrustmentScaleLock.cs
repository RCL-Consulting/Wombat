namespace Wombat.Application.Common.Interfaces;

/// <summary>
/// Serialises an entrustment scale's delete against an activity-type publish that binds the scale (T271), and a change to
/// its rungs against whatever starts to use it (T396), so neither pair can both pass their checks.
/// </summary>
/// <remarks>
/// <para>
/// The delete refuses while a published version binds the scale (<c>EntrustmentScaleUses</c>, T253), and the publish
/// refuses a draft whose field binds a scale that does not exist (<c>EntrustmentScaleBindings.ThrowIfAFieldBindsNoScaleAsync</c>).
/// Each is a read, then a save, and no database constraint covers a <c>scale_key</c>, which lives inside a schema's jsonb.
/// So before T271 a delete and a publish binding the same scale could each pass their check before the other committed,
/// and leave a published version whose field binds no ladder: the silent loss of a ladder T253 closes.
/// </para>
/// <para>
/// A hold is a transaction on the request's own context with a row lock on the scale, taken before the check and
/// released when the caller's save commits, as <see cref="IEpaCreditLock" /> holds an EPA. A publish holds the scales its
/// draft binds <em>shared</em>, so publishes never wait for one another; a delete holds its scale exclusively. Whichever
/// comes second waits for the first to commit, then checks against what it wrote: a delete that waited for a publish
/// finds the new version binding the scale and is refused; a publish that waited for a delete finds the scale gone and is
/// refused. Nobody else is refused unless the wait outlasts the command timeout, when the request is refused as busy
/// having changed nothing.
/// </para>
/// <para>
/// The update (T396) reads whether the scale is in use (<c>EntrustmentScaleUses</c>) before it moves or removes a rung,
/// and is refused if so: a stored row reads a rung by its rank. Before T396 nothing held the scale between that read and
/// the save, so a pin (an item's minimum set to the scale), a published binding, a progress row or a decision committed in
/// between went unseen, and the reorder changed what that row means. The update holds the scale and its rungs
/// <c>FOR UPDATE</c>: that conflicts with the shared holds a publish (<see cref="HoldForBindingAsync" />) and a pin
/// (<see cref="HoldForPinAsync" />) take, and also with the key-share lock every foreign-key check takes on the row it
/// references, so a progress row, an MSF question, a sub-speciality's default or a decision naming the scale or one of its
/// rungs waits for the update too, and an update that waited reads what they committed.
/// </para>
/// <para>
/// Only on PostgreSQL. Every other provider (the unit suites' in-memory one) gets a hold that does nothing.
/// </para>
/// </remarks>
public interface IEntrustmentScaleLock
{
    /// <summary>
    /// For a publish whose draft binds <paramref name="scaleIds" />: holds them shared until the returned hold is committed
    /// or disposed. Take it before checking that the draft's bindings resolve. No scales, no hold.
    /// </summary>
    /// <exception cref="InvalidOperationException">The wait outlasted the command timeout; nothing was held.</exception>
    Task<ICreditHold> HoldForBindingAsync(IReadOnlyCollection<int> scaleIds, CancellationToken cancellationToken);

    /// <summary>
    /// For the scale's delete: holds it against every publish binding it and every other delete until the returned hold is
    /// committed or disposed, though not against a row that merely names the scale through a foreign key, whose race the
    /// delete's read-back answers (T254). Take it before checking what uses the scale.
    /// </summary>
    /// <exception cref="InvalidOperationException">The wait outlasted the command timeout; nothing was held.</exception>
    Task<ICreditHold> HoldForDeleteAsync(int scaleId, CancellationToken cancellationToken);

    /// <summary>
    /// For the scale's update (T396): holds the scale and its rungs against every publish binding it, every pin, every
    /// other update or delete and every write that names the scale or a rung by a foreign key, until the returned hold is
    /// committed or disposed. Take it before reading the scale, and so before asking whether it is in use; the save that
    /// follows runs in the hold's transaction, so its writes commit or roll back together.
    /// </summary>
    /// <exception cref="InvalidOperationException">The wait outlasted the command timeout; nothing was held.</exception>
    Task<ICreditHold> HoldForUpdateAsync(int scaleId, CancellationToken cancellationToken);

    /// <summary>
    /// For a curriculum item's pin to <paramref name="scaleId" /> (T396): holds the scale shared until the returned hold is
    /// committed or disposed, so pins never wait for one another but an update of the scale's rungs waits for the pin, and
    /// a pin for the update. Take it before reading the scale's rungs. No scale, no hold.
    /// </summary>
    /// <exception cref="InvalidOperationException">The wait outlasted the command timeout; nothing was held.</exception>
    Task<ICreditHold> HoldForPinAsync(int? scaleId, CancellationToken cancellationToken);
}
