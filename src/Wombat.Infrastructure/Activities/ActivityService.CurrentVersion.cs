using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Features.Activities;
using Wombat.Application.Features.Activities.Commands.MoveActivityToCurrentVersion;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Credit;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Audit;
using Wombat.Domain.Curricula;
using Wombat.Domain.Epas;
using Wombat.Infrastructure.Identity;

namespace Wombat.Infrastructure.Activities;

/// <summary>
/// Moving an activity filed on a superseded version of its type onto the current one (T171, D64; D33 part 2). Every
/// read and write of an activity judges it against the version it is pinned to (<see cref="GetPinnedVersion" />), and a
/// republish leaves activities in flight on the old one (T103), so an activity whose old version cannot be completed
/// stayed that way for life: only cancelling and filing again, which loses the encounter's history, got it out.
/// </summary>
/// <remarks>
/// <para>
/// The rules (D64). <b>Who:</b> the author (the subject or the creator) while nobody else has acted on it, or an
/// Administrator. Not the nominee: an assessor handed a request on the old form declines it, as before. <b>When:</b> the
/// type has published a later version, and the activity's state is not final in the version it is on and exists, not
/// final, in the current one, so a move can neither strand it in a state the current workflow lacks nor finish it without
/// credit. <b>Credit:</b> refused when the two versions credit differently (their credit rules, compared canonically;
/// their instrument; the scale of each rating their credit reads), which keeps D8's premise, that what an activity
/// counts for is fixed by the version it was filed on, true, and leaves <c>RebuildCurriculumProgress</c> replaying it as
/// the live completion will credit it.
/// </para>
/// <para>
/// <b>What must fit:</b> the stored data, against the current form, holds no value in a field the form lacks, none in a
/// field it hides, and nothing whose format it refuses (<c>validation: draft</c>); a field that decides who may act does
/// not name the subject; a nominee whose rule the current version changed is judged by the nominee gate (T102); and when
/// the current form reads the encounter date or the evidence EPA from elsewhere, the encounter-date gate (T160) and the
/// EPA-to-tool gate (T122) judge what it now reads. As on every write, what does not change is not judged again: a
/// nominee whose rule is unchanged, a date read from the same field. Required fields are not asked: whoever's move needs
/// them is asked then, as on the old version.
/// </para>
/// <para>
/// <b>What it writes:</b> the version and the moment, the encounter date and EPA stamped again from the current form,
/// and an audit row naming both versions (<see cref="MovedToCurrentVersionAction" />). Never the data, never a history
/// row (a move to another version is no move of the workflow, and every reader of "the last move" would take it for one),
/// never credit. Every check runs before the first mutation, so a refusal leaves nothing for the audit pipeline's catch
/// to commit; every refusal is answered, never thrown.
/// </para>
/// </remarks>
public sealed partial class ActivityService
{
    /// <summary>The audit action a move to the current version is recorded under: the activity, both versions and the actor.</summary>
    public const string MovedToCurrentVersionAction = "ActivityMovedToCurrentVersion";

    internal const string AlreadyOnCurrentVersion = "This activity is already on the current version of its form.";

    internal const string NotYoursToMoveToCurrentVersion =
        "Only the activity's author, before anyone else has acted on it, or an administrator can move it to the current version of its form.";

    internal const string CreditDiffersInCurrentVersion =
        "The current version of the form counts towards the curriculum differently, so this activity stays on the version it was filed on.";

    internal static string FinishedStaysOnItsVersion(string stateLabel)
        => $"This activity is {stateLabel}, and a finished activity stays on the version it was finished on.";

    internal static string CurrentVersionLacksState(string stateLabel)
        => $"The current version of the form has no {stateLabel} step, so this activity cannot move to it.";

    internal static string CurrentVersionFinishesState(string stateLabel)
        => $"In the current version of the form {stateLabel} is a final step, so this activity cannot move to it.";

    internal static string CurrentVersionLacksFields(IReadOnlyList<string> labels)
        => $"The current version of the form has no {JoinLabels(labels)}, so moving would lose what this activity holds there.";

    internal static string CurrentVersionHidesFields(IReadOnlyList<string> labels)
        => $"The current version of the form hides {JoinLabels(labels)} on what this activity holds, so moving would lose it.";

    internal const string DoesNotFitCurrentVersion = "What this activity holds does not fit the current version of the form.";

    /// <inheritdoc />
    public async Task<MoveToCurrentVersionResult> MoveToCurrentVersionAsync(
        MoveToCurrentVersionInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(input.Principal);

        // ---- Every check first: nothing is changed until nothing can refuse (the audit pipeline's trap). ----

        var callerUserId = input.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(callerUserId))
        {
            return MoveToCurrentVersionResult.NotFound;
        }

        var activity = await FindActivityAsync(input.ActivityId, cancellationToken);
        if (activity is null || !IsReadableBy(activity, input.Principal))
        {
            // As GetDetailAsync answers: one outcome for "no such activity" and "not yours" (T101).
            return MoveToCurrentVersionResult.NotFound;
        }

        if (!string.Equals(activity.CurrentState, input.ExpectedState, StringComparison.Ordinal) ||
            activity.UpdatedOn.Ticks != input.ExpectedUpdatedOn.Ticks)
        {
            return MoveToCurrentVersionResult.MovedMeanwhile;
        }

        var pinned = GetPinnedVersion(activity);
        var target = CurrentVersionOf(activity);
        var fromVersion = activity.SchemaVersion;
        var toVersion = target?.Version ?? fromVersion;
        MoveToCurrentVersionResult Refused(string refusal) => MoveToCurrentVersionResult.Refused(refusal, fromVersion, toVersion);

        if (target is null)
        {
            return Refused(AlreadyOnCurrentVersion);
        }

        if (await ErasedSubjects.Pseudonyms(_dbContext).ContainsAsync(activity.SubjectUserId, cancellationToken))
        {
            return Refused(ActivityFilingRules.SubjectErased);
        }

        var move = VersionMove.Read(pinned, target);
        if (RuleRefusal(activity, move, input.Principal, callerUserId) is { } ruleRefusal)
        {
            return Refused(ruleRefusal);
        }

        // The data, as every write reads it (T417), against the current form. Stored unchanged.
        var dataJson = FormDataTypes.Normalize(move.TargetSchema, activity.DataJson);

        var lacking = FieldsWithValues(dataJson)
            .Where(key => !DeclaresField(move.TargetSchema, key))
            .Select(move.PinnedSchema.FieldLabel)
            .ToList();
        if (lacking.Count > 0)
        {
            return Refused(CurrentVersionLacksFields(lacking));
        }

        var hidden = ShowIf.DropHidden(move.TargetSchema, dataJson).DroppedKeys
            .Select(move.TargetSchema.FieldLabel)
            .ToList();
        if (hidden.Count > 0)
        {
            return Refused(CurrentVersionHidesFields(hidden));
        }

        var formatErrors = _schemaValidator.Validate(move.TargetSchema, dataJson, SchemaValidationMode.Draft);
        if (formatErrors.Count > 0)
        {
            return Refused($"{DoesNotFitCurrentVersion} {Sentences(move.TargetSchema, formatErrors)}");
        }

        try
        {
            ThrowIfActorFieldNamesSubject(move.TargetSchema, move.TargetWorkflow, dataJson, activity.SubjectUserId);

            // T102: a nominee is judged where the current version's rule for them differs from the old one's (a new
            // nominee field, or another role); one under the same rule was judged when it was written.
            var targetRoles = ActorFieldRules.RequiredRolesByNomineeField(move.TargetSchema, move.TargetWorkflow);
            var pinnedRoles = ActorFieldRules.RequiredRolesByNomineeField(move.PinnedSchema, move.PinnedWorkflow);
            await NomineeGate.EnsurePermittedAsync(
                _dbContext,
                move.TargetSchema,
                targetRoles,
                targetRoles
                    .Where(entry => !pinnedRoles.TryGetValue(entry.Key, out var before) ||
                                    !before.ToHashSet(StringComparer.Ordinal).SetEquals(entry.Value))
                    .Select(entry => entry.Key)
                    .ToHashSet(StringComparer.Ordinal),
                dataJson,
                activity.InstitutionId,
                activity.SubjectUserId,
                cancellationToken);
        }
        catch (ActivityFieldsRefusedException refusal)
        {
            return Refused(refusal.Message);
        }

        var utcNow = UtcNow();

        // T160: only when the current form reads the encounter date differently (another field, or one where there was
        // none): the date the old form read was judged when it was written.
        var (pinnedObservedOn, pinnedSource) = ObservationDateResolver.Resolve(activity, move.PinnedSchema, dataJson);
        var (targetObservedOn, targetSource) = ObservationDateResolver.Resolve(activity, move.TargetSchema, dataJson);
        if (pinnedObservedOn != targetObservedOn || pinnedSource != targetSource)
        {
            var dateErrors = await EncounterDateGate.ValidateAsync(
                _dbContext,
                activity,
                move.TargetSchema,
                dataJson,
                ProgrammeCalendar.DateOf(utcNow),
                target.CreditRulesJson,
                writerIsSubject: IsTheSubject(callerUserId, activity),
                cancellationToken);
            if (dateErrors.Count > 0)
            {
                return Refused($"{DoesNotFitCurrentVersion} {Sentences(move.TargetSchema, dateErrors)}");
            }
        }

        // T122, D20: the credit rules and the instrument are the same (RuleRefusal), so only an unrated instrument's
        // evidence EPA can be read from another field; a target the current form reads differently is judged, while credit
        // can still follow from the state.
        if (move.TargetWorkflow.CanReachTerminal(activity.CurrentState))
        {
            var changedTargets = ChangedGatedTargets(move, dataJson);
            if (changedTargets.Count > 0)
            {
                try
                {
                    await ToolPermissionGate.EnsurePermittedAsync(
                        _dbContext,
                        target.WbaToolKey,
                        target.CreditRulesJson,
                        move.TargetSchema,
                        activity.SubjectUserId,
                        targetObservedOn,
                        dataJson,
                        cancellationToken,
                        changedTargets.Contains);
                }
                catch (ActivityFieldsRefusedException refusal)
                {
                    return Refused(refusal.Message);
                }
            }
        }

        var epaId = await EvidenceEpaResolver.ResolveAsync(_dbContext, move.TargetSchema, activity.DataJson, cancellationToken);
        var names = await NamesOfAsync([callerUserId], cancellationToken);
        var auditRow = AuditEntry.Create(
            utcNow,
            AuditCategory.Command,
            MovedToCurrentVersionAction,
            success: true,
            actorUserId: callerUserId,
            actorDisplay: names.GetValueOrDefault(callerUserId),
            subjectType: nameof(Activity),
            institutionId: activity.InstitutionId,
            summaryJson: JsonSerializer.Serialize(new
            {
                activityId = activity.Id,
                activityType = activity.ActivityType.Name,
                state = activity.CurrentState,
                fromVersion,
                toVersion
            }));

        // ---- The first mutation. Nothing below awaits before the save but the save, and nothing can refuse. ----

        activity.MoveToVersion(toVersion, utcNow);
        StampObservedOn(activity, move.TargetSchema, activity.DataJson);
        activity.EpaId = epaId;
        _dbContext.Set<AuditEntry>().Add(auditRow);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another write landed between the read and the save. Detached, so the audit pipeline's save does not send them.
            _dbContext.Set<AuditEntry>().Entry(auditRow).State = EntityState.Detached;
            _dbContext.Set<Activity>().Entry(activity).State = EntityState.Detached;
            return MoveToCurrentVersionResult.MovedMeanwhile;
        }

        return new MoveToCurrentVersionResult(MoveToCurrentVersionOutcome.Moved, null, fromVersion, toVersion);
    }

    /// <summary>
    /// The move the detail offers (<see cref="ActivityDetailDto.CurrentVersionMove" />): every rule that does not read the
    /// data, as <see cref="MoveToCurrentVersionAsync" /> asks them. Null when one refuses, or when the caller has no id.
    /// </summary>
    private static ActivityVersionMoveDto? CurrentVersionMoveFor(Activity activity, ClaimsPrincipal principal)
    {
        var callerUserId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(callerUserId) || CurrentVersionOf(activity) is not { } target)
        {
            return null;
        }

        try
        {
            var move = VersionMove.Read(GetPinnedVersion(activity), target);
            return RuleRefusal(activity, move, principal, callerUserId) is null
                ? new ActivityVersionMoveDto(activity.SchemaVersion, target.Version)
                : null;
        }
        catch (Exception exception) when (exception is IActivityTypeRefusal)
        {
            // A version that does not read (published before its DSL refused it) is offered nothing, and never fails the
            // page that shows the activity; the move itself would fail on it as every write does.
            return null;
        }
    }

    /// <summary>The type's current published version, when it is later than the one the activity is pinned to; else null.</summary>
    private static ActivityTypeVersion? CurrentVersionOf(Activity activity)
        => activity.SchemaVersion < activity.ActivityType.Version
            ? activity.ActivityType.Versions.SingleOrDefault(version => version.Version == activity.ActivityType.Version)
            : null;

    /// <summary>
    /// The rules that do not read the data (D64): who, the state in both versions, and the credit. The words of the
    /// first that refuses; null when all allow it.
    /// </summary>
    private static string? RuleRefusal(Activity activity, VersionMove move, ClaimsPrincipal principal, string callerUserId)
    {
        if (!principal.IsAdministrator() && !(IsTheAuthor(callerUserId, activity) && OnlyTheAuthorHasActed(activity)))
        {
            return NotYoursToMoveToCurrentVersion;
        }

        var pinnedState = move.PinnedWorkflow.States
            .FirstOrDefault(state => string.Equals(state.Key, activity.CurrentState, StringComparison.Ordinal));
        var stateLabel = move.PinnedWorkflow.StateLabel(activity.CurrentState);
        if (pinnedState is { Terminal: true })
        {
            return FinishedStaysOnItsVersion(stateLabel);
        }

        var targetState = move.TargetWorkflow.States
            .FirstOrDefault(state => string.Equals(state.Key, activity.CurrentState, StringComparison.Ordinal));
        if (targetState is null)
        {
            return CurrentVersionLacksState(stateLabel);
        }

        if (targetState.Terminal)
        {
            return CurrentVersionFinishesState(stateLabel);
        }

        return string.Equals(CreditFingerprint(move.Pinned, move.PinnedSchema), CreditFingerprint(move.Target, move.TargetSchema), StringComparison.Ordinal)
            ? null
            : CreditDiffersInCurrentVersion;
    }

    /// <summary>
    /// What a version's credit is, canonically (CLAUDE.md: never stored jsonb against serializer output): its credit rules
    /// parsed and written again (blank as "credits nothing", as <see cref="DeclaresCredit" /> reads it), its instrument
    /// (T179), and the <c>scale_key</c> of each rating its credit reads (<c>CreditApplier</c>'s achieved ladder).
    /// </summary>
    private static string CreditFingerprint(ActivityTypeVersion version, FormSchema schema)
    {
        var rules = string.IsNullOrWhiteSpace(version.CreditRulesJson)
            ? new CreditRules([])
            : CreditRulesParser.Parse(version.CreditRulesJson);

        var scales = rules.CountsFor
            .Select(directive => directive.MinimumLevelField)
            .OfType<string>()
            .Where(field => !string.IsNullOrWhiteSpace(field))
            .Distinct(StringComparer.Ordinal)
            .OrderBy(field => field, StringComparer.Ordinal)
            .Select(field => new
            {
                field,
                scale = schema.Sections.SelectMany(section => section.Fields)
                    .FirstOrDefault(candidate => string.Equals(candidate.Key, field, StringComparison.Ordinal))?.ScaleKey?.Trim()
            })
            .ToList();

        return JsonSerializer.Serialize(new
        {
            rules = CreditRulesParser.Serialize(rules),
            tool = WbaTool.NormalizeKey(version.WbaToolKey),
            scales
        });
    }

    /// <summary>The indexes of the current version's gated targets (T122) that read differently from the old version's.</summary>
    private static IReadOnlySet<int> ChangedGatedTargets(VersionMove move, string dataJson)
    {
        var before = ToolPermissionGate.GatedTargets(move.Pinned.CreditRulesJson, move.PinnedSchema);
        var after = ToolPermissionGate.GatedTargets(move.Target.CreditRulesJson, move.TargetSchema);

        using var document = JsonDocument.Parse(dataJson);
        var changed = new HashSet<int>();
        for (var index = 0; index < after.Count; index++)
        {
            if (index >= before.Count ||
                CreditTargetResolver.DescribeTarget(before[index], document.RootElement) !=
                CreditTargetResolver.DescribeTarget(after[index], document.RootElement))
            {
                changed.Add(index);
            }
        }

        return changed;
    }

    /// <summary>The keys of the data that hold a value: not null, not an empty string, not an empty list.</summary>
    private static IEnumerable<string> FieldsWithValues(string dataJson)
    {
        if (JsonNode.Parse(dataJson) is not JsonObject data)
        {
            return [];
        }

        return data
            .Where(property => property.Value switch
            {
                null => false,
                JsonValue value when value.TryGetValue<string>(out var text) => !string.IsNullOrWhiteSpace(text),
                JsonArray array => array.Count > 0,
                _ => true
            })
            .Select(property => property.Key)
            .ToList();
    }

    private static bool DeclaresField(FormSchema schema, string fieldKey)
        => schema.Sections.Any(section => section.Fields.Any(field => string.Equals(field.Key, fieldKey, StringComparison.Ordinal)));

    /// <summary>Each error a sentence, its field named as the form names it: <see cref="ThrowIfInvalid" />'s words.</summary>
    private static string Sentences(FormSchema schema, IReadOnlyList<ActivityValidationErrorDto> errors)
        => string.Join(" ", errors.Select(error => AsSentence(
            error.FieldKey is null ? error.Message : $"{schema.FieldLabel(error.FieldKey)}: {error.Message}")));

    /// <summary>The two versions of a move, parsed once.</summary>
    private sealed record VersionMove(
        ActivityTypeVersion Pinned,
        ActivityTypeVersion Target,
        FormSchema PinnedSchema,
        Workflow PinnedWorkflow,
        FormSchema TargetSchema,
        Workflow TargetWorkflow)
    {
        public static VersionMove Read(ActivityTypeVersion pinned, ActivityTypeVersion target)
            => new(
                pinned,
                target,
                FormSchemaParser.Parse(pinned.SchemaJson),
                WorkflowParser.Parse(pinned.WorkflowJson),
                FormSchemaParser.Parse(target.SchemaJson),
                WorkflowParser.Parse(target.WorkflowJson));
    }
}
