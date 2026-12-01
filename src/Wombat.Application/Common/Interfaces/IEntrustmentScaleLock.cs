namespace Wombat.Application.Common.Interfaces;

/// <summary>
/// Serialises an entrustment scale's delete against an activity-type publish that binds the scale (T271), so the two can
/// never both pass their checks.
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
}
