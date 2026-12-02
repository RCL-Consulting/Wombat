using FluentValidation;
using Microsoft.Extensions.Logging;
using Wombat.Application.Audit;
using Wombat.Application.Common.Persistence;

namespace Wombat.Web.Components.Shared;

/// <summary>
/// What a page shows when a request is refused: the refusal in its own words (T213).
/// </summary>
/// <remarks>
/// <para>
/// A command's validator refuses through the validation pipeline with a FluentValidation <see cref="ValidationException" />,
/// whose <see cref="Exception.Message" /> is written for a log: "Validation failed: -- PresentUserIds: A committee decision
/// needs … Severity: Error". The committee review page printed that to a chair whose attendance fell short, and the panel
/// page to an administrator whose panel had one member. The page shows each failure's message instead, once, in the
/// order the validator gave them. The exception itself is unchanged: the audit row still records the full message,
/// property names and all.
/// </para>
/// <para>
/// The database's own failure (<see cref="DatabaseFailure.Is" />: EF's refused save, the provider's exception, a timeout, or
/// the execution strategy's "likely due to a transient failure" around one) is shown as <see cref="DatabaseFailure.Sentence" />,
/// never in its own text, which was written for a developer (T272). A handler's refusal that carries the database's
/// underneath is a refusal, and keeps its words.
/// </para>
/// <para>
/// Every other refusal a handler throws is already a sentence written for the person who clicked, so its message is
/// shown as it is.
/// </para>
/// <para>
/// A failure is not a refusal (T399): an exception the framework threw ("Sequence contains no elements.", a null
/// reference, EF's own) is written for a developer, and until T399 the pages beside the activity-type builder printed it
/// as if it were a refusal the person could act on. What is a refusal is the audit row's rule,
/// <see cref="AuditFailureText.RefusalOf" /> (T400): a validator's, or an <see cref="InvalidOperationException" /> or an
/// <see cref="UnauthorizedAccessException" /> thrown by Wombat's own code. <see cref="Of(Exception, string, ILogger)" />
/// shows a refusal's words and anything else as the page's own fixed sentence, the exception to the log; a page that judges
/// the refusal by a narrower rule of its own (<c>CommitteeRefusals</c>, <c>InvitationIssueRefusals</c>, …) calls
/// <see cref="WordsOf" /> once it has.
/// </para>
/// </remarks>
public static class RefusalText
{
    /// <summary>
    /// What a page shows for <paramref name="exception" />: a refusal's own words (<see cref="IsRefusal" />); the database's
    /// failure as <see cref="DatabaseFailure.Sentence" />; anything else as <paramref name="failed" />, the page's own fixed
    /// sentence. Every failure, the database's included, goes to <paramref name="logger" />. (T399)
    /// </summary>
    public static string Of(Exception exception, string failed, ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(exception);
        ArgumentException.ThrowIfNullOrWhiteSpace(failed);
        ArgumentNullException.ThrowIfNull(logger);

        if (IsRefusal(exception))
        {
            return WordsOf(exception);
        }

        logger.LogError(exception, "A request failed; the page showed its fixed sentence, not the exception's text.");
        return DatabaseFailure.Is(exception) ? DatabaseFailure.Sentence : failed;
    }

    /// <summary>
    /// Whether <paramref name="exception" /> is a refusal written for the person who clicked, by the audit row's rule
    /// (<see cref="AuditFailureText.RefusalOf" />), and not the database's failure (<see cref="DatabaseFailure.Is" />).
    /// </summary>
    public static bool IsRefusal(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        return !DatabaseFailure.Is(exception) && AuditFailureText.RefusalOf(exception) is not null;
    }

    /// <summary>
    /// A refusal's words: a validator's messages, each once; the database's failure as its fixed sentence; any other
    /// exception's message as it is. Only for an exception the page has already judged a refusal (T399): anything else goes
    /// through <see cref="Of(Exception, string, ILogger)" />.
    /// </summary>
    public static string WordsOf(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        if (DatabaseFailure.Is(exception))
        {
            return DatabaseFailure.Sentence;
        }

        if (exception is ValidationException validation)
        {
            var messages = validation.Errors
                .Select(failure => failure.ErrorMessage?.Trim())
                .Where(message => !string.IsNullOrEmpty(message))
                .Distinct(StringComparer.Ordinal)
                .ToArray();

            if (messages.Length > 0)
            {
                return string.Join(" ", messages);
            }
        }

        return exception.Message;
    }
}
