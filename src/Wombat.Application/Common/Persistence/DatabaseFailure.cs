using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;

namespace Wombat.Application.Common.Persistence;

/// <summary>
/// Whether an exception that reached a page is the database failing, not a refusal written for the person who clicked
/// (T272), and the sentence a page shows for it.
/// </summary>
/// <remarks>
/// <para>
/// A handler's refusal is a sentence, and may carry the database's refusal underneath it for the audit pipeline (T201): an
/// <c>InvalidOperationException</c> or a typed refusal whose inner exception is a <see cref="DbUpdateException" />. That is
/// shown as it is. What is the database's own is the exception that reached the page unwrapped: EF's
/// <see cref="DbUpdateException" /> ("An error occurred while saving the entity changes"), the provider's
/// <see cref="DbException" /> or a <see cref="TimeoutException" />, or the <see cref="InvalidOperationException" /> EF's
/// execution strategy throws around one of the last two ("An exception has been raised that is likely due to a transient
/// failure", the T295 states sweep). So it is keyed on the outer exception and, for the last, on its direct inner one, never
/// on an inner exception at any depth, which would hide a handler's refusal behind the fixed sentence. A hold that gave up
/// waiting for its lock has the same shape as the last, and is told apart by its type (<see cref="HoldBusyException" />).
/// </para>
/// </remarks>
public static class DatabaseFailure
{
    /// <summary>What a page shows for a failure of the database's (<see cref="Is" />), whatever the page was doing.</summary>
    public const string Sentence =
        "Wombat's database did not complete this, so nothing was changed. Try again in a minute; if it keeps failing, " +
        "reload the page.";

    /// <summary>Whether <paramref name="exception" /> is the database failing rather than a refusal (see the remarks).</summary>
    public static bool Is(Exception? exception)
        => exception switch
        {
            null => false,
            // A lock that gave up waiting is refused in its own busy sentence, the provider's exception underneath.
            HoldBusyException => false,
            DbUpdateException or DbException or TimeoutException => true,
            InvalidOperationException { InnerException: DbException or TimeoutException } => true,
            _ => false
        };
}
