using System.Text.Json;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Domain.Activities;

public sealed class Activity
{
    public int Id { get; set; }
    public int ActivityTypeId { get; set; }
    public int SchemaVersion { get; set; }
    public string SubjectUserId { get; set; } = string.Empty;
    public string CreatedByUserId { get; set; } = string.Empty;
    public string CurrentState { get; set; } = string.Empty;
    public string DataJson { get; set; } = "{}";

    /// <summary>
    /// The EPA this activity is evidence for, or null. (T137)
    /// </summary>
    /// <remarks>
    /// <para>
    /// Resolved from the field the PINNED schema's <c>evidence_epa_field</c> names, and stamped by <c>ActivityService</c>
    /// wherever it stamps <see cref="ObservedOn" />: at create, on every transition, and on the system-written path that
    /// records a released MSF campaign's per-EPA evidence. Null when the pinned schema declares no pointer, when the
    /// field is empty or not an integer, or when no EPA with that id exists, so a reader can join on it without a
    /// dangling id.
    /// </para>
    /// <para>
    /// Before T137 the column existed and nothing wrote it. The EPA lived only inside <see cref="DataJson" />, which is
    /// not SQL-projectable, so the trainee's own list could not say which EPA a row was about, and a campaign covering
    /// eight EPAs left eight identical rows. It agrees with credit by construction: <c>EvidenceEpa.EnsureCreditAgrees</c>
    /// refuses a type whose credit reads its EPA from any other field.
    /// </para>
    /// </remarks>
    public int? EpaId { get; set; }
    public int? CurriculumItemId { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime UpdatedOn { get; set; }

    /// <summary>
    /// When the encounter actually happened, as distinct from when the paperwork was filed. (T119)
    /// </summary>
    /// <remarks>
    /// <para>
    /// Resolved from the field the PINNED schema's <c>observation_date_field</c> names, and stamped by
    /// <c>ActivityService</c> on every write — create, draft update and transition — so it cannot go
    /// stale when a trainee corrects the date before submitting. Pinned rather than live, for the reason
    /// T109 already recorded: a binding must not drift under an activity that is already in flight.
    /// </para>
    /// <para>
    /// Before this existed, every date-shaped question in the product — which stage the trainee was in
    /// when it happened, where the point sits on a trajectory, which evidence falls inside a committee
    /// review window, what the exported portfolio prints — was answered with <see cref="CreatedOn" />,
    /// the audit clock. The four CPSA schemas collect the real date and captioned it "When the encounter
    /// happened, not when this form is completed", and nothing read it.
    /// </para>
    /// <para>
    /// Non-null on purpose. A nullable column would push <c>COALESCE</c> into four SQL sites and into
    /// every phase-3 <c>GROUP BY</c>, which is both an index problem and four chances to forget; the
    /// provenance lives in <see cref="ObservedOnSource" /> instead.
    /// </para>
    /// <para>
    /// <b>Not the same question as a trainee's current stage.</b> A progress page asks "what is expected
    /// of me this year?" and is right to use today. This asks "when did this happen?". After T119 the
    /// minimum a page displays and the minimum a completion was graded against can legitimately differ.
    /// </para>
    /// </remarks>
    public DateOnly ObservedOn { get; set; }

    /// <inheritdoc cref="ObservationDateSource" />
    public ObservationDateSource ObservedOnSource { get; set; }

    /// <summary>
    /// Where this activity sits organisationally, stamped at creation from the subject's
    /// <see cref="Wombat.Domain.Identity.TraineeProfile" />. (T101)
    /// </summary>
    /// <remarks>
    /// <para>
    /// These are the activity's OWN scope, not its <see cref="ActivityType" />'s. The type's
    /// <c>Scope</c>/<c>ScopeId</c> say which programme may *offer* the tool; these say which
    /// programme the assessment is *about*. They diverge in practice — a trainee in one speciality
    /// filing a tool published by another — and before T101 the actor grammar's <c>scope:</c> rules
    /// resolved against the type, so a SpecialityAdmin overseeing the trainee did not match while an
    /// admin of the tool's speciality did. Oversight follows the trainee, so it resolves from here.
    /// </para>
    /// <para>
    /// Stamped rather than derived so that read authorization is a column comparison rather than a
    /// three-table join, and so that a trainee transferring institutions does not retroactively move
    /// the visibility of assessments written about them elsewhere.
    /// </para>
    /// <para>
    /// Null when the subject had no trainee profile at creation — a self-logged activity by a user
    /// who is not an admitted trainee. Null never matches a <c>scope:</c> rule and never satisfies a
    /// scoped read, so an unstamped activity is readable only by the people named on it. That is the
    /// safe direction: it withholds oversight rather than granting it.
    /// </para>
    /// </remarks>
    public int? InstitutionId { get; set; }

    /// <inheritdoc cref="InstitutionId" />
    public int? SpecialityId { get; set; }

    /// <inheritdoc cref="InstitutionId" />
    public int? SubSpecialityId { get; set; }

    public ActivityType ActivityType { get; set; } = null!;
    public ICollection<ActivityTransition> Transitions { get; set; } = [];

    /// <summary>
    /// Applies a declared transition and records it. Returns the recorded
    /// <see cref="ActivityTransition" /> so the caller can stamp the outcome of anything that runs
    /// as a consequence of the move — credit, for one (T108) — onto the very row it belongs to,
    /// rather than fishing the newest one back out of the collection.
    /// </summary>
    /// <param name="occurredOn">
    /// The UTC instant of the move, when the caller has already taken one, so the row's timestamp is the instant its
    /// checks were judged at (T160's "today"); the current time otherwise.
    /// </param>
    public ActivityTransition ApplyTransition(
        Workflow.Workflow workflow,
        string transitionKey,
        string actorUserId,
        string newDataJson,
        string? note,
        DateTime? occurredOn = null)
    {
        ArgumentNullException.ThrowIfNull(workflow);
        ArgumentException.ThrowIfNullOrWhiteSpace(transitionKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(newDataJson);

        using var snapshotDocument = JsonDocument.Parse(newDataJson);
        var normalizedDataJson = JsonUtilities.Normalize(snapshotDocument.RootElement);
        var transition = workflow.Transitions.SingleOrDefault(candidate =>
            string.Equals(candidate.Key, transitionKey, StringComparison.Ordinal) &&
            candidate.From.Contains(CurrentState, StringComparer.Ordinal));

        if (transition is null)
        {
            throw new InvalidOperationException(
                $"Transition '{transitionKey}' is not declared for state '{CurrentState}'.");
        }

        var previousState = CurrentState;
        CurrentState = transition.To;
        DataJson = normalizedDataJson;
        UpdatedOn = occurredOn ?? DateTime.UtcNow;

        var record = new ActivityTransition
        {
            FromState = previousState,
            ToState = transition.To,
            TransitionKey = transitionKey,
            ActorUserId = actorUserId.Trim(),
            OccurredOn = UpdatedOn,
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
            SnapshotJson = normalizedDataJson
        };

        Transitions.Add(record);
        return record;
    }

    /// <summary>
    /// Records a reassignment (T359, T412): the data naming the new nominee, and a history row with the reserved key
    /// <see cref="Workflow.Workflow.ReassignTransitionKey" /> from the current state to itself. The state does not move.
    /// Which fields change, who may, and whom they may name are <c>ActivityService.ReassignAsync</c>'s to decide.
    /// </summary>
    /// <param name="occurredOn">The UTC instant of the reassignment: the row's time, and so the restarted wait's start.</param>
    public ActivityTransition RecordReassignment(string actorUserId, string newDataJson, string? note, DateTime occurredOn)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(newDataJson);
        if (occurredOn.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("A reassignment's moment is UTC.", nameof(occurredOn));
        }

        using var snapshotDocument = JsonDocument.Parse(newDataJson);
        var normalizedDataJson = JsonUtilities.Normalize(snapshotDocument.RootElement);
        DataJson = normalizedDataJson;
        UpdatedOn = occurredOn;

        var record = new ActivityTransition
        {
            FromState = CurrentState,
            ToState = CurrentState,
            TransitionKey = Workflow.Workflow.ReassignTransitionKey,
            ActorUserId = actorUserId.Trim(),
            OccurredOn = occurredOn,
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
            SnapshotJson = normalizedDataJson
        };

        Transitions.Add(record);
        return record;
    }

    /// <summary>
    /// Pins the activity to a later published version of its type (T171, D64): the version, and the moment of the write.
    /// Nothing else: not the data, not the state, and no history row. Which version, who may, and what must fit first are
    /// <c>ActivityService.MoveToCurrentVersionAsync</c>'s to decide; it re-stamps the encounter date and EPA itself.
    /// </summary>
    public void MoveToVersion(int version, DateTime occurredOn)
    {
        if (version <= SchemaVersion)
        {
            throw new InvalidOperationException(
                $"An activity moves only to a later version of its form; it is on version {SchemaVersion}.");
        }

        if (occurredOn.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("A move's moment is UTC.", nameof(occurredOn));
        }

        SchemaVersion = version;
        UpdatedOn = occurredOn;
    }

    /// <summary>
    /// Records a draft save that dropped a hidden field's value (T425 review): a history row with the reserved key
    /// <see cref="Workflow.Workflow.DraftSaveTransitionKey" /> from the current state to itself, its snapshot the saved data
    /// and <see cref="ActivityTransition.DroppedJson" /> what the save removed. No move: the state does not change, and every
    /// reader of moves leaves the row out. The caller sets the data; a draft save that dropped nothing writes no row.
    /// </summary>
    public ActivityTransition RecordDraftSaveDrop(string actorUserId, string savedDataJson, string droppedJson, DateTime occurredOn)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(savedDataJson);
        ArgumentException.ThrowIfNullOrWhiteSpace(droppedJson);

        var record = new ActivityTransition
        {
            FromState = CurrentState,
            ToState = CurrentState,
            TransitionKey = Workflow.Workflow.DraftSaveTransitionKey,
            ActorUserId = actorUserId.Trim(),
            OccurredOn = occurredOn,
            SnapshotJson = JsonUtilities.Normalize(savedDataJson),
            DroppedJson = JsonUtilities.Normalize(droppedJson)
        };

        Transitions.Add(record);
        return record;
    }
}
