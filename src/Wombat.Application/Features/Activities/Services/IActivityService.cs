using System.Security.Claims;
using Wombat.Application.Features.Activities.Commands.MoveActivityToCurrentVersion;
using Wombat.Application.Features.Activities.Commands.ReassignActivity;
using Wombat.Application.Features.Activities.Dtos;

namespace Wombat.Application.Features.Activities.Services;

public interface IActivityService
{
    /// <summary>
    /// Creates an activity a person files. Refuses a system-managed type (<c>ActivityType.SystemManaged</c>, T162)
    /// before anything is written; the system writes those through <see cref="StageCompletedAsync" />.
    /// </summary>
    Task<ActivityDto> CreateDraftAsync(CreateActivityInput input, CancellationToken cancellationToken = default);
    Task<ActivityDto> TransitionAsync(TransitionActivityInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves an activity's data without a move (T342, B5, E3): the caller's writable fields in the current state, and only
    /// while the activity is with the caller, meaning they have a move out of its state that leads on (T342, R1). Checked
    /// for format only (<c>validation: draft</c>) and through the encounter-date, nominee and EPA-to-tool gates for what
    /// the save changes. No history row, no credit.
    /// </summary>
    /// <remarks>
    /// The refusals are a move's: <see cref="ActivityFieldsRefusedException" />, naming the fields, for a field the caller
    /// may not change, a malformed value, a refused date, a refused nominee, or an EPA the instrument may not be filed on;
    /// a plain <see cref="InvalidOperationException" /> for an activity the caller cannot read ("The activity could not be
    /// found."), or one on which they have nothing to write in its state, or no move that leads on from it ("You cannot
    /// change this activity while it is Requested.": the author of a request already handed to its reviewer).
    /// </remarks>
    Task<ActivityDto> SaveDraftAsync(SaveActivityDraftInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Builds a batch of activities, drives each straight to the terminal state named by a single
    /// transition, and <b>stages them in the caller's unit of work without saving</b>. Returns how many
    /// were staged. (T121)
    /// </summary>
    /// <remarks>
    /// <para>
    /// For evidence a feature outside the activity platform has already collected and closed, where
    /// there is no draft for anyone to fill in and no intermediate state to sit in. The multi-source
    /// feedback release is the first caller: one record per EPA the campaign covered.
    /// </para>
    /// <para>
    /// <b>Nothing touches the DbContext until every payload has passed.</b> That ordering is the whole
    /// contract, and it is not a tidiness preference. <c>AuditWriter</c> shares the request's scoped
    /// <c>IApplicationDbContext</c> and calls <c>SaveChangesAsync</c>, and
    /// <c>AuditPipelineBehavior</c> writes an audit row from its <c>catch</c> — so <b>any</b> exception
    /// thrown while the context holds a half-finished mutation flushes that mutation to the database on
    /// the way out. A release that failed validation would have committed "Released" with no evidence,
    /// and <c>MsfCampaign.Release</c> refuses a second attempt, so there would be no way back.
    /// </para>
    /// <para>
    /// It therefore does not save either: the caller mutates its own aggregate after this returns and
    /// commits everything in one <c>SaveChangesAsync</c>. Calling <c>CreateDraftAsync</c> and
    /// <c>TransitionAsync</c> in a loop instead would be wrong for the same reason — they each save, so
    /// the first iteration would commit the caller's pending work and expose the rest of the batch.
    /// </para>
    /// <para>
    /// <b>It refuses a type that declares credit</b>, and that refusal is deliberate rather than a gap.
    /// The credit key is <c>"{activity.Id}:{transitionKey}"</c>, so credit cannot be applied before the
    /// ids exist, which cannot happen before a save, which is exactly what this method does not do.
    /// A crediting system-written type needs a two-phase design; when one exists, it can be designed
    /// against a real caller instead of guessed at.
    /// </para>
    /// <para>
    /// Everything else is the ordinary path, deliberately: the same subject-scope stamp (T101), the same
    /// field-permission filter (T070), the same schema validation, the same observation-date stamp
    /// (T119), the same <c>ApplyTransition</c>.
    /// </para>
    /// <para>
    /// It is the one path that writes a system-managed type (T162): it does not read
    /// <c>ActivityType.SystemManaged</c>, which only <see cref="CreateDraftAsync" /> and the type picker honour.
    /// </para>
    /// </remarks>
    Task<int> StageCompletedAsync(
        RecordCompletedActivitiesInput input,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// The activity plus this actor's writable field set and available transitions (T070), or null
    /// when this actor may not read it (T101).
    /// </summary>
    /// <remarks>
    /// Null means either "no such activity" or "not yours" — deliberately the same answer, so that
    /// walking the id space discloses nothing. Callers must render it as not-found and must not
    /// translate it into a message that distinguishes the two cases.
    /// </remarks>
    Task<ActivityDetailDto?> GetDetailAsync(int activityId, ClaimsPrincipal principal, CancellationToken cancellationToken = default);

    /// <summary>
    /// Hands a request waiting on one named person to another (T359, T412; CUSTOMIZATION.md § Reassigning a waiting
    /// request). Staff reach is the caller's to settle first (<c>ReassignActivityCommandHandler</c>); this judges the rest:
    /// that the request waits on one named person, the author's condition, the expected state, and the new person by
    /// <c>NomineeGate</c>. Answers every refusal; throws only for a failure. Mails after the commit.
    /// </summary>
    Task<ReassignActivityResult> ReassignAsync(ReassignActivityInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// The picker for <see cref="ReassignAsync" />, under the same conditions; null when the caller may not reassign the
    /// activity (staff reach is the caller's to settle first).
    /// </summary>
    Task<ReassignOptionsDto?> GetReassignOptionsAsync(
        int activityId,
        ReassignAs @as,
        ClaimsPrincipal principal,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Moves an activity filed on a superseded version of its type onto the current one (T171, D64): the T101 read gate,
    /// the caller (the author before anyone else has acted, or an Administrator), a state final in neither version, the
    /// same credit in both, the expected state and last write, the data against the current form (formats, no field it
    /// lacks, nothing it hides), the self-nomination guard, the nominee gate on every nominee whose rule changed, and the
    /// encounter-date and EPA-to-tool gates on what the current form reads differently; all before the first mutation.
    /// Writes the version, the two stamps and an audit row; never the data, never a history row, never credit. Answers
    /// every refusal; throws only for a failure.
    /// </summary>
    Task<MoveToCurrentVersionResult> MoveToCurrentVersionAsync(
        MoveToCurrentVersionInput input,
        CancellationToken cancellationToken = default);
}
