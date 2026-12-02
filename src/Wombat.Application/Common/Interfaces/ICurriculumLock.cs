namespace Wombat.Application.Common.Interfaces;

/// <summary>
/// Serialises a curriculum version's change of sub-speciality against the first item added to it and against its
/// adoption (T396), so the two can never both pass their checks.
/// </summary>
/// <remarks>
/// <para>
/// <c>UpdateCurriculumCommand</c> keeps a version's sub-speciality once it holds an item or has an adoption row (T394, Q19),
/// so that an adoption's <c>SubSpecialityId</c> always equals its curriculum's and an item's EPA is always of the
/// version's sub-speciality. That is a read, then a save, and before T396 nothing held the version between them: an item or
/// an adoption committed in between went unseen and the move went through; and an adoption that read the version before
/// the move, and saved after it, copied the old sub-speciality.
/// </para>
/// <para>
/// A hold is a transaction on the request's own context with a row lock on the version, taken before the version is read
/// and released when the caller's save commits, as <see cref="IEntrustmentScaleLock" /> holds a scale. An item's add and
/// an adoption hold the version <em>shared</em>, so they never wait for one another; the update holds it against both and
/// against any other update. Whichever comes second waits for the first to commit, then reads what it wrote: an update
/// that waited finds the item or the adoption and is refused; an add or an adoption that waited reads the new
/// sub-speciality. Nobody is refused unless the wait outlasts the command timeout, when the request is refused as busy
/// having changed nothing.
/// </para>
/// <para>
/// Only on PostgreSQL. Every other provider (the unit suites' in-memory one) gets a hold that does nothing.
/// </para>
/// </remarks>
public interface ICurriculumLock
{
    /// <summary>
    /// For the version's update: holds it against every item's add, every adoption and every other update until the returned
    /// hold is committed or disposed. Take it before reading the version.
    /// </summary>
    /// <exception cref="InvalidOperationException">The wait outlasted the command timeout; nothing was held.</exception>
    Task<ICreditHold> HoldForChangeAsync(int curriculumId, CancellationToken cancellationToken);

    /// <summary>
    /// For an item's add or an adoption: holds the version shared until the returned hold is committed or disposed. Take it
    /// before reading the version.
    /// </summary>
    /// <exception cref="InvalidOperationException">The wait outlasted the command timeout; nothing was held.</exception>
    Task<ICreditHold> HoldForUseAsync(int curriculumId, CancellationToken cancellationToken);
}
