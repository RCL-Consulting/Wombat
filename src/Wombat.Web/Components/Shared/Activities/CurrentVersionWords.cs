using Wombat.Application.Features.Activities.Commands.MoveActivityToCurrentVersion;

namespace Wombat.Web.Components.Shared.Activities;

/// <summary>
/// Every phrase of a move to the current version of the form (T171, D64): the activity page's card and the answers. One
/// place, so the card and the result cannot word one thing two ways. Versions by number only, never an id.
/// </summary>
public static class CurrentVersionWords
{
    /// <summary>The card's heading.</summary>
    public const string Title = "A newer version of this form";

    /// <summary>The button while the move is on its way.</summary>
    public const string Moving = "Moving…";

    /// <summary>The send failed (not a refusal): fixed words, the cause to the log (T329).</summary>
    public const string Failed =
        "Not moved. Something went wrong, and nothing changed. Try again, or come back in a few minutes.";

    /// <summary>
    /// "This activity was filed on version 1 of the form; the current version is 2. Moving it keeps what it holds and its
    /// history, and from then on it follows the current form."
    /// </summary>
    public static string Body(int fromVersion, int toVersion)
        => $"This activity was filed on version {fromVersion} of the form; the current version is {toVersion}. " +
           "Moving it keeps what it holds and its history, and from then on it follows the current form.";

    /// <summary>The button: "Move to version 2".</summary>
    public static string Button(int toVersion) => $"Move to version {toVersion}";

    /// <summary>Whether an answer is a refusal (the alert's tone).</summary>
    public static bool IsRefusal(MoveToCurrentVersionResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return result.Outcome != MoveToCurrentVersionOutcome.Moved;
    }

    /// <summary>The answer's first sentence, in bold.</summary>
    public static string Lead(MoveToCurrentVersionResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return result.Outcome == MoveToCurrentVersionOutcome.Moved
            ? $"Moved to version {result.ToVersion} of the form."
            : "Not moved.";
    }

    /// <summary>The rest of the answer.</summary>
    public static string Detail(MoveToCurrentVersionResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return result.Outcome switch
        {
            MoveToCurrentVersionOutcome.Moved => "It keeps what it holds and its history.",
            MoveToCurrentVersionOutcome.Refused => result.Refusal ?? string.Empty,
            MoveToCurrentVersionOutcome.MovedMeanwhile => "It moved or was saved since this page was read, and nothing changed. It is read again.",
            _ => "It is no longer one you can move."
        };
    }
}
