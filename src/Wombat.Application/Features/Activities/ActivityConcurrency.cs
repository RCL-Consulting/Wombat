namespace Wombat.Application.Features.Activities;

/// <summary>
/// The refusal of a write to an activity that another write changed after this one read it (T344).
/// </summary>
/// <remarks>
/// An activity carries a concurrency token (Postgres's own <c>xmin</c>, <c>ActivityConfiguration</c>), so a draft save
/// and a move from another tab that read the same row cannot both commit: whichever saves second is refused whole, and
/// nothing it would have written is stored. Before T344 the second wrote its whole <c>DataJson</c> over the first's, and a
/// save could leave a Requested activity whose data differed from its submit's snapshot.
/// </remarks>
public static class ActivityConcurrency
{
    /// <summary>What the page shows the writer whose save lost the race.</summary>
    public const string Changed = "This activity changed while you were editing it, so nothing was saved. Reload the page and try again.";
}
