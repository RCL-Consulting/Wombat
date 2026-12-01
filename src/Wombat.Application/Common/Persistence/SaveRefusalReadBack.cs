namespace Wombat.Application.Common.Persistence;

/// <summary>
/// A read a handler makes after the database refused its save, to say in words which refusal it was (T272).
/// </summary>
/// <remarks>
/// The read can itself fail: the connection that refused may be gone, or the server busy. Before T272 such a failure
/// replaced the refusal, so the exception that reached the audit pipeline no longer carried the refused save, and the
/// pipeline's ordinary write sent it again (T201). Here a failed read is answered as "not known", and the caller rethrows
/// the refusal it caught, which the page shows in <see cref="DatabaseFailure.Sentence" />. A cancellation is not swallowed.
/// </remarks>
public static class SaveRefusalReadBack
{
    /// <summary>What <paramref name="read" /> returns, or null when it fails.</summary>
    public static async Task<T?> TryAsync<T>(Func<Task<T?>> read)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(read);
        try
        {
            return await read();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return null;
        }
    }

    /// <summary>Whether <paramref name="read" /> answered true; null when it failed.</summary>
    public static async Task<bool?> TryAsync(Func<Task<bool>> read)
    {
        ArgumentNullException.ThrowIfNull(read);
        try
        {
            return await read();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return null;
        }
    }
}
