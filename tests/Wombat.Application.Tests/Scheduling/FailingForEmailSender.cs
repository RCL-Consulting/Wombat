using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;

namespace Wombat.Application.Tests.Scheduling;

/// <summary>
/// A sender that throws for one address and records every other message (T403, T274's mail half, K21): a looping job
/// must log the failure, count it, and still mail the next recipient.
/// </summary>
internal sealed class FailingForEmailSender(string failingAddress) : IEmailSender
{
    public List<EmailMessage> Sent { get; } = [];

    public int Attempts { get; private set; }

    public IReadOnlyList<string> Recipients => Sent.Select(message => message.To).ToList();

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        Attempts++;
        if (string.Equals(message.To, failingAddress, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The mail queue is closed.");
        }

        Sent.Add(message);
        return Task.CompletedTask;
    }
}
