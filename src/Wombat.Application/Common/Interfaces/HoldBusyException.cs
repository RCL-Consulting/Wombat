namespace Wombat.Application.Common.Interfaces;

/// <summary>
/// A credit or scale hold that gave up waiting for its lock (<see cref="ICreditHold" />): a refusal in the lock's own busy
/// sentence, with the provider's exception underneath. Typed so that a page shows that sentence: its inner exception is the
/// database's, and <c>DatabaseFailure.Is</c> would otherwise take it for the database failing (T272 review).
/// </summary>
public sealed class HoldBusyException : InvalidOperationException
{
    public HoldBusyException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
