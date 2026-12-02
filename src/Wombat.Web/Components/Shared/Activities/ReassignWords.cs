using Wombat.Application.Features.Activities.Commands.ReassignActivity;

namespace Wombat.Web.Components.Shared.Activities;

/// <summary>
/// Every phrase of a reassignment (T359, T412; CUSTOMIZATION.md § Reassigning a waiting request): Waiting for assessors'
/// Reassign… and its dialog, the activity page's Name another assessor, and the answers. One place, so the two cannot
/// word one thing two ways. No third-person pronoun: every sentence names the people.
/// </summary>
public static class ReassignWords
{
    /// <summary>The row's trigger, which opens the dialog. Its accessible name is <see cref="ButtonName" />.</summary>
    public const string Button = "Reassign…";

    /// <summary>The dialog's confirm, and the activity page's.</summary>
    public const string Confirm = "Reassign";

    /// <summary>The confirm while the reassignment is on its way.</summary>
    public const string Reassigning = "Reassigning…";

    /// <summary>The note's label.</summary>
    public const string NoteLabel = "Note (optional)";

    /// <summary>The note's help: where it is kept, and where it is not.</summary>
    public const string NoteHelp = "Kept in the request's history, which the registrar reads. Not in any email.";

    /// <summary>A press with no one chosen.</summary>
    public const string ChooseSomeone = "Choose who has it instead.";

    /// <summary>The picker's empty first option.</summary>
    public const string ChooseOption = "Choose…";

    /// <summary>The options could not be read, or the request can no longer be reassigned.</summary>
    public const string CannotReassign =
        "This request cannot be reassigned now: it moved, or no one else can be named on it. The list is read again.";

    /// <summary>The send failed (not a refusal): fixed words, the cause to the log (T329).</summary>
    public const string Failed =
        "Not reassigned. Something went wrong, and nothing changed. Try again, or come back in a few minutes.";

    /// <summary>The activity page's section heading (T412).</summary>
    public const string RenominateTitle = "Name another assessor";

    /// <summary>"Reassign Mini-CEX (Paediatrics) · PAED-004 · 2026-10-01, from Nomsa Mahlangu, now with Thandi Zulu".</summary>
    public static string ButtonName(string linkName, string holderName) => $"Reassign {linkName}, now with {holderName}";

    /// <summary>The dialog's title: "Reassign this request from Thandi Zulu?".</summary>
    public static string DialogTitle(string holderName) => $"Reassign this request from {holderName}?";

    /// <summary>
    /// What a reassignment does: "Mini-CEX (Paediatrics) from Nomsa Mahlangu waits for Thandi Zulu. Whoever you choose has it
    /// in their Activity inbox, and its wait starts again. Thandi Zulu and Nomsa Mahlangu are emailed too."
    /// </summary>
    public static string DialogBody(string activityName, string subjectName, string holderName)
        => $"{activityName} from {subjectName} waits for {holderName}. Whoever you choose has it in their Activity inbox, " +
           $"and its wait starts again. {holderName} and {subjectName} are emailed too.";

    /// <summary>The safe button: what is kept.</summary>
    public static string Keep(string holderName) => $"Keep it with {holderName}";

    /// <summary>
    /// The activity page's sentence (T412): "Thandi Zulu can no longer be named as assessor on this request. Choose someone
    /// else; they have it in their Activity inbox at once."
    /// </summary>
    public static string RenominateBody(string holderName, string fieldLabel)
        => $"{holderName} can no longer be named as {fieldLabel.ToLowerInvariant()} on this request. " +
           "Choose someone else; they have it in their Activity inbox at once.";

    /// <summary>No one else can be named.</summary>
    public static string NobodyElse(string fieldLabel)
        => $"No one else can be named as {fieldLabel.ToLowerInvariant()} on it: ask your programme's coordinator.";

    /// <summary>Whether an answer is a refusal (the alert's tone).</summary>
    public static bool IsRefusal(ReassignActivityResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return result.Outcome != ReassignOutcome.Reassigned;
    }

    /// <summary>The answer's first sentence, in bold.</summary>
    public static string Lead(ReassignActivityResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return result.Outcome == ReassignOutcome.Reassigned ? "Reassigned." : "Not reassigned.";
    }

    /// <summary>The rest of the answer.</summary>
    public static string Detail(ReassignActivityResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return result.Outcome switch
        {
            ReassignOutcome.Reassigned =>
                $"It is now with {result.ToName}, in their Activity inbox, and its wait starts again. {result.FromName} is no longer named on it.",
            ReassignOutcome.Refused => result.Refusal ?? string.Empty,
            ReassignOutcome.MovedMeanwhile => "It moved or was saved since this page was read, and nothing changed. It is read again.",
            _ => "It is no longer one you can reassign."
        };
    }
}
