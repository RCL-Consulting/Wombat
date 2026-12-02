using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Epas;
using Wombat.Infrastructure.Identity;

namespace Wombat.Infrastructure.Activities;

/// <summary>
/// The after-commit half of an activity's move mail (T320, D58, flow 19): given the recipients <see cref="MoveRecipients" />
/// chose before the move's first mutation, it words and sends each one's mail through <see cref="AccountNotices" />.
/// </summary>
/// <remarks>
/// <para>
/// Called only once the move's save and both credit holds have committed (T201, flow 19 build settlement 1). Everything
/// it reads for the mail (the mover's name, the EPA, the reader's own moves) is read inside
/// <see cref="AccountNotices.SendAsync" />'s build delegate, so a read that fails is logged by the notice there and can
/// neither refuse nor fail the move. A missing, deactivated or address-less reader is skipped by the notice; the opt-out
/// is not read (a one-off notice).
/// </para>
/// <para>
/// Labels come from the workflow and schema the activity is PINNED to, never the type's live version (T220): the states,
/// the move, the reader's moves and the encounter date's label. No free text goes in: the note is never read.
/// </para>
/// </remarks>
internal sealed class ActivityMoveNotices
{
    private readonly IApplicationDbContext _dbContext;
    private readonly AccountNotices? _notices;

    public ActivityMoveNotices(IApplicationDbContext dbContext, AccountNotices? notices)
    {
        _dbContext = dbContext;
        _notices = notices;
    }

    /// <summary>Whether this service mails at all: a caller built without <see cref="AccountNotices" /> sends nothing.</summary>
    public bool Sends => _notices is not null;

    /// <summary>Mails each of <paramref name="recipients" /> about <paramref name="move" />, one mail each.</summary>
    public async Task SendAsync(
        Activity activity,
        Workflow workflow,
        FormSchema schema,
        ActivityMove move,
        IReadOnlyList<MoveRecipient> recipients)
    {
        if (_notices is null || recipients.Count == 0)
        {
            return;
        }

        // Read once, by whichever recipient's mail is built first, inside that mail's try.
        Task<MoveFacts>? facts = null;
        Task<MoveFacts> Facts() => facts ??= ReadFactsAsync(activity, schema, move);

        var url = _notices.LinkTo(MailRoutes.Activity(activity.Id));

        foreach (var recipient in recipients)
        {
            if (recipient.Kind == MoveRecipientKind.Nominee)
            {
                await _notices.SendAsync(recipient.UserId, "activity request", async account =>
                    ActivityMovedEmail.BuildRequest(
                        account.Email,
                        Content(await Facts(), activity, workflow, move, ReaderMoves(workflow, activity, account)),
                        RequestKind(move),
                        url));
            }
            else
            {
                await _notices.SendAsync(recipient.UserId, "activity move", async account =>
                    ActivityMovedEmail.BuildMoved(
                        account.Email,
                        Content(await Facts(), activity, workflow, move, ReaderMoves(workflow, activity, account)),
                        url));
            }
        }
    }

    /// <summary>
    /// Mails a reassignment (T359, T412; CUSTOMIZATION.md § Reassigning a waiting request), after it has committed: the
    /// request mail to the new person, "no longer with you" to the former one (skipped by the notice when erased or
    /// deactivated), and, unless the subject made it, whom it is with now to the subject. Each inside the notice's try.
    /// </summary>
    public async Task SendReassignedAsync(
        Activity activity,
        Workflow workflow,
        FormSchema schema,
        string actorUserId,
        string formerUserId,
        string newUserId,
        DateTime occurredOnUtc)
    {
        if (_notices is null)
        {
            return;
        }

        var move = new ActivityMove(
            Workflow.ReassignTransitionKey, activity.CurrentState, activity.CurrentState, false, actorUserId, occurredOnUtc);
        Task<MoveFacts>? facts = null;
        Task<MoveFacts> Facts() => facts ??= ReadFactsAsync(activity, schema, move);
        Task<string>? names = null;
        var url = _notices.LinkTo(MailRoutes.Activity(activity.Id));

        await _notices.SendAsync(newUserId, "activity reassigned to", async account =>
            ActivityMovedEmail.BuildRequest(
                account.Email,
                Content(await Facts(), activity, workflow, move, ReaderMoves(workflow, activity, account)),
                ActivityRequestKind.Reassigned,
                url));

        if (!string.Equals(formerUserId, newUserId, StringComparison.Ordinal))
        {
            await _notices.SendAsync(formerUserId, "activity reassigned away", async account =>
                ActivityMovedEmail.BuildReassignedAway(
                    account.Email,
                    Content(await Facts(), activity, workflow, move, []),
                    await (names ??= NameOfAsync(activity.SubjectUserId))));
        }

        if (!string.Equals(activity.SubjectUserId, actorUserId, StringComparison.Ordinal))
        {
            await _notices.SendAsync(activity.SubjectUserId, "activity reassigned", async account =>
                ActivityMovedEmail.BuildReassignedForSubject(
                    account.Email,
                    Content(await Facts(), activity, workflow, move, ReaderMoves(workflow, activity, account)),
                    await NameOfAsync(newUserId),
                    url));
        }
    }

    private async Task<string> NameOfAsync(string userId)
    {
        var user = await _dbContext.Set<WombatIdentityUser>()
            .AsNoTracking()
            .Where(entity => entity.Id == userId)
            .Select(entity => new { entity.FirstName, entity.LastName })
            .SingleOrDefaultAsync(CancellationToken.None);
        var name = EmailWords.Name(user?.FirstName, user?.LastName);
        return name.Length > 0 ? name : EmailWords.Unnamed;
    }

    /// <summary>
    /// The reader's own moves out of the activity's new state (flow 19 K5, S2; build settlement 4): each move whose actor
    /// rule names no <c>role:</c> and no <c>scope:</c> arm, asked of <see cref="ActorRuleMatcher" /> against the activity as
    /// saved, with a principal carrying only the reader's id and roles. A move for a role is left out: the mail is to one
    /// person about what is theirs. Named by the pinned workflow, in its order.
    /// </summary>
    internal static IReadOnlyList<string> ReaderMoves(Workflow workflow, Activity activity, UserIdentityDetails reader)
    {
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, reader.UserId) };
        claims.AddRange(reader.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "activity-move-notice"));

        return workflow.Transitions
            .Where(transition => transition.From.Contains(activity.CurrentState, StringComparer.Ordinal))
            .Where(transition => !NamesRoleOrScope(transition.Actor))
            .Where(transition => ActorRuleMatcher.Matches(transition.Actor, activity, principal))
            .Select(transition => workflow.TransitionLabel(transition.Key))
            .ToList();
    }

    private static bool NamesRoleOrScope(ActorRule rule) => rule switch
    {
        NamedRoleActorRule or ScopeMatchActorRule => true,
        CombinedActorRule combined => combined.Rules.Any(NamesRoleOrScope),
        _ => false
    };

    private static ActivityRequestKind RequestKind(ActivityMove move) => move.TransitionKey switch
    {
        null => ActivityRequestKind.Filed,
        "submit" => ActivityRequestKind.Submitted,
        _ => ActivityRequestKind.Chose
    };

    private static ActivityMoveEmailContent Content(
        MoveFacts facts,
        Activity activity,
        Workflow workflow,
        ActivityMove move,
        IReadOnlyList<string> readerMoves)
        => new(
            ActivityTypeName: facts.TypeName,
            EpaCode: facts.EpaCode,
            EpaTitle: facts.EpaTitle,
            EncounterDateLabel: facts.EncounterDateLabel,
            EncounterDate: facts.EncounterDateLabel is null ? null : activity.ObservedOn,
            ActorName: facts.ActorName,
            OccurredOnUtc: move.OccurredOnUtc,
            MoveLabel: move.TransitionKey is null ? string.Empty : workflow.TransitionLabel(move.TransitionKey),
            FromStateLabel: workflow.StateLabel(move.FromState),
            ToStateLabel: workflow.StateLabel(move.ToState),
            RequiresNote: move.RequiresNote,
            ReaderMoves: readerMoves);

    private async Task<MoveFacts> ReadFactsAsync(Activity activity, FormSchema schema, ActivityMove move)
    {
        var actor = await _dbContext.Set<WombatIdentityUser>()
            .AsNoTracking()
            .Where(user => user.Id == move.ActorUserId)
            .Select(user => new { user.FirstName, user.LastName })
            .SingleOrDefaultAsync(CancellationToken.None);
        var actorName = EmailWords.Name(actor?.FirstName, actor?.LastName);

        var epa = activity.EpaId is { } epaId
            ? await _dbContext.Set<Epa>()
                .AsNoTracking()
                .Where(entity => entity.Id == epaId)
                .Select(entity => new { entity.Code, entity.Title })
                .SingleOrDefaultAsync(CancellationToken.None)
            : null;

        var typeName = activity.ActivityType?.Name
            ?? await _dbContext.Set<ActivityType>()
                .AsNoTracking()
                .Where(type => type.Id == activity.ActivityTypeId)
                .Select(type => type.Name)
                .SingleAsync(CancellationToken.None);

        // M2's rule, applied to the move mail: the date only when someone stated it, under the pinned schema's label.
        var dateLabel = activity.ObservedOnSource == ObservationDateSource.Declared &&
                        !string.IsNullOrWhiteSpace(schema.ObservationDateField)
            ? schema.FieldLabel(schema.ObservationDateField)
            : null;

        return new MoveFacts(
            // The mover is signed in and so has a name; "Someone" only for a row the directory cannot answer.
            actorName.Length > 0 ? actorName : EmailWords.Unnamed,
            typeName.Trim(),
            string.IsNullOrWhiteSpace(epa?.Code) ? null : epa.Code,
            epa?.Title,
            dateLabel);
    }

    private sealed record MoveFacts(
        string ActorName,
        string TypeName,
        string? EpaCode,
        string? EpaTitle,
        string? EncounterDateLabel);
}

/// <summary>
/// A move to mail about (<see cref="ActivityMoveNotices" />): which transition (null for a create that is the filing, Q16),
/// from and to which state, whether it required a note, who made it and when.
/// </summary>
internal sealed record ActivityMove(
    string? TransitionKey,
    string FromState,
    string ToState,
    bool RequiresNote,
    string ActorUserId,
    DateTime OccurredOnUtc);
