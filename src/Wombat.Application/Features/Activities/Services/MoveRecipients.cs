using Wombat.Domain.Activities.Workflow;

namespace Wombat.Application.Features.Activities.Services;

/// <summary>
/// Whom an activity's move mails (T320, D58, flow 19 Q16): the one implementation of D58's activity rule, pure, read from
/// the workflow the activity is PINNED to, with no DSL property of its own.
/// </summary>
/// <remarks>
/// <list type="number">
/// <item><b>The nominee</b>: a move into a state whose way on belongs to a <c>field:</c> actor mails the person that field
/// names, read by <see cref="AwaitingNominees.NomineeOf" />, the nudge's own reading, so the nightly nudge and the move's
/// notice cannot name different people (T320's "one shared resolver"). Not when the nominee is the mover, nor the
/// subject (whom <c>ThrowIfActorFieldNamesSubject</c> refuses as a nominee anyway).</item>
/// <item><b>The subject</b>: a move made by someone other than the subject mails the subject (complete, decline, return,
/// sign-off; a creator's submit for them). Independent of the first: one move may mail both, and each person once.</item>
/// <item><b>Nobody else.</b> A <c>role:</c> or <c>scope:</c> actor is never mailed: a role is many people, and the inbox
/// and the nudge serve them (<see cref="AwaitingNominees.NomineeOf" /> reads <c>field:</c> arms only). The mover is never
/// mailed about their own move (flow 19, build settlement 2): without it every generic <c>accept</c> would mail its
/// own maker that a request waits for them.</item>
/// </list>
/// <para>
/// A move calls it among its reads, before the first mutation, with the move's target state and the MERGED data the move
/// is about to write, never the activity's stored state and data (flow 19 K3, S1). A create that is the filing (Q16)
/// calls it with the workflow's initial state and the created data, and mails only the <see cref="MoveRecipientKind.Nominee" />
/// it returns (P2: a create is not a move; the registrar finds it in My activities).
/// </para>
/// </remarks>
public static class MoveRecipients
{
    public static IReadOnlyList<MoveRecipient> For(
        Workflow workflow,
        string toState,
        string dataJsonAfter,
        string subjectUserId,
        string actorUserId)
    {
        ArgumentNullException.ThrowIfNull(workflow);

        var recipients = new List<MoveRecipient>(2);

        var nominee = AwaitingNominees.NomineeOf(workflow, toState, dataJsonAfter ?? "{}");
        if (!string.IsNullOrWhiteSpace(nominee) &&
            !string.Equals(nominee, actorUserId, StringComparison.Ordinal) &&
            !string.Equals(nominee, subjectUserId, StringComparison.Ordinal))
        {
            recipients.Add(new MoveRecipient(nominee, MoveRecipientKind.Nominee));
        }

        if (!string.IsNullOrWhiteSpace(subjectUserId) &&
            !string.Equals(subjectUserId, actorUserId, StringComparison.Ordinal))
        {
            recipients.Add(new MoveRecipient(subjectUserId, MoveRecipientKind.Subject));
        }

        return recipients;
    }
}

/// <summary>One person a move mails, and why (<see cref="MoveRecipients" />).</summary>
public sealed record MoveRecipient(string UserId, MoveRecipientKind Kind);

/// <summary>Why a move mails someone (D58).</summary>
public enum MoveRecipientKind
{
    /// <summary>The move hands the activity to them: a field of it names them for the next move. A request mail.</summary>
    Nominee,

    /// <summary>The activity is about them, and someone else moved it. A moved mail.</summary>
    Subject
}
