using System.Security.Claims;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Activities;
using Wombat.Application.Features.Activities.Commands.ReassignActivity;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Identity;

namespace Wombat.Infrastructure.Activities;

/// <summary>
/// Reassigning a request that waits on one named person (T359, T412). The design, and what was rejected, is
/// CUSTOMIZATION.md § Reassigning a waiting request.
/// </summary>
public sealed partial class ActivityService
{
    /// <summary>The author's refusal while the person named can still be named (T412).</summary>
    public const string AuthorMayNotReassign =
        "You can name another assessor only when the one named can no longer be named. Ask your programme's coordinator to reassign it.";

    /// <summary>The refusal for choosing the person already named.</summary>
    internal static string AlreadyNamed(string name) => $"{name} is already named on this request. Choose someone else.";

    /// <inheritdoc />
    public async Task<ReassignOptionsDto?> GetReassignOptionsAsync(
        int activityId,
        ReassignAs @as,
        ClaimsPrincipal principal,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(principal);

        var subject = await ReadReassignableAsync(activityId, @as, principal, cancellationToken);
        if (subject is null || (@as == ReassignAs.Author && subject.CurrentCanBeNamed))
        {
            return null;
        }

        var options = (await NomineeDirectory.ListAsync(
                _dbContext, subject.Activity.InstitutionId, subject.Roles, subject.Activity.SubjectUserId, cancellationToken))
            .Where(option => !string.Equals(option.Value, subject.CurrentUserId, StringComparison.Ordinal))
            .ToList();
        var names = await NamesOfAsync([subject.CurrentUserId], cancellationToken);

        return new ReassignOptionsDto(
            activityId,
            subject.Schema.FieldLabel(subject.Fields[0]),
            subject.CurrentUserId,
            names.GetValueOrDefault(subject.CurrentUserId) ?? "Someone no longer in Wombat",
            subject.CurrentCanBeNamed,
            options,
            subject.Activity.CurrentState,
            subject.Activity.UpdatedOn);
    }

    /// <inheritdoc />
    public async Task<ReassignActivityResult> ReassignAsync(ReassignActivityInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(input.Principal);

        // ---- Every check first: nothing is changed until nothing can refuse (the audit pipeline's trap). ----

        var subject = await ReadReassignableAsync(input.ActivityId, input.As, input.Principal, cancellationToken);
        if (subject is null)
        {
            return ReassignActivityResult.NotFound;
        }

        var activity = subject.Activity;
        if (!string.Equals(activity.CurrentState, input.ExpectedState, StringComparison.Ordinal) ||
            activity.UpdatedOn.Ticks != input.ExpectedUpdatedOn.Ticks)
        {
            return ReassignActivityResult.MovedMeanwhile;
        }

        var newUserId = input.NewNomineeUserId.Trim();
        var names = await NamesOfAsync([subject.CurrentUserId, newUserId], cancellationToken);
        var fromName = names.GetValueOrDefault(subject.CurrentUserId) ?? "Someone no longer in Wombat";
        var toName = names.GetValueOrDefault(newUserId);

        if (input.As == ReassignAs.Author && subject.CurrentCanBeNamed)
        {
            return new ReassignActivityResult(ReassignOutcome.Refused, AuthorMayNotReassign, fromName, toName);
        }

        if (string.Equals(newUserId, subject.CurrentUserId, StringComparison.Ordinal))
        {
            return new ReassignActivityResult(ReassignOutcome.Refused, AlreadyNamed(fromName), fromName, toName);
        }

        if (!(JsonNode.Parse(activity.DataJson) is JsonObject data))
        {
            return ReassignActivityResult.NotFound;
        }

        foreach (var field in subject.Fields)
        {
            data[field] = newUserId;
        }

        var newDataJson = data.ToJsonString();

        // T102: the new person by the one gate every nominee write meets, on every field written. Its refusal is a sentence.
        try
        {
            await NomineeGate.EnsurePermittedAsync(
                _dbContext,
                subject.Schema,
                subject.RolesByField,
                subject.Fields.ToHashSet(StringComparer.Ordinal),
                newDataJson,
                activity.InstitutionId,
                activity.SubjectUserId,
                cancellationToken);
        }
        catch (ActivityFieldsRefusedException refusal)
        {
            return new ReassignActivityResult(ReassignOutcome.Refused, refusal.Message, fromName, toName);
        }

        // ---- Nothing can refuse it now but a concurrent write (the xmin token). ----

        var actorUserId = input.Principal.FindFirst(ClaimTypes.NameIdentifier)!.Value;
        var utcNow = UtcNow();
        var row = activity.RecordReassignment(actorUserId, newDataJson, input.Note, utcNow);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another write landed between the read and the save. Detached, so the audit pipeline's save does not send it.
            _dbContext.Set<ActivityTransition>().Entry(row).State = EntityState.Detached;
            _dbContext.Set<Activity>().Entry(activity).State = EntityState.Detached;

            return ReassignActivityResult.MovedMeanwhile;
        }

        await _moveNotices.SendReassignedAsync(
            activity, subject.Workflow, subject.Schema, actorUserId, subject.CurrentUserId, newUserId, utcNow);

        return new ReassignActivityResult(ReassignOutcome.Reassigned, null, fromName, toName ?? "Someone");
    }

    /// <summary>
    /// The activity, tracked, with what a reassignment of it needs, when <paramref name="as" /> may reassign it: it waits on
    /// one named person, its subject is not erased, and the caller is staff (whose reach the caller settled) and not its
    /// subject, or its author. Null otherwise.
    /// </summary>
    private async Task<Reassignable?> ReadReassignableAsync(
        int activityId,
        ReassignAs @as,
        ClaimsPrincipal principal,
        CancellationToken cancellationToken)
    {
        var callerUserId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(callerUserId))
        {
            return null;
        }

        var activity = await FindActivityAsync(activityId, cancellationToken);
        if (activity is null || !IsReadableBy(activity, principal))
        {
            return null;
        }

        var isAuthor = string.Equals(activity.SubjectUserId, callerUserId, StringComparison.Ordinal) ||
                       string.Equals(activity.CreatedByUserId, callerUserId, StringComparison.Ordinal);
        if ((@as == ReassignAs.Author && !isAuthor) ||
            (@as == ReassignAs.Staff && string.Equals(activity.SubjectUserId, callerUserId, StringComparison.Ordinal)))
        {
            return null;
        }

        if (await ErasedSubjects.Pseudonyms(_dbContext).ContainsAsync(activity.SubjectUserId, cancellationToken))
        {
            return null;
        }

        var version = activity.ActivityType.Versions.SingleOrDefault(entity => entity.Version == activity.SchemaVersion);
        if (version is null)
        {
            return null;
        }

        var schema = FormSchemaParser.Parse(version.SchemaJson);
        var workflow = WorkflowParser.Parse(version.WorkflowJson);
        var holder = ActivityHolders.Resolve(
            workflow, activity.CurrentState, activity.SubjectUserId, activity.CreatedByUserId, activity.DataJson, null, callerUserId);
        var fields = ActivityHolders.HolderFields(workflow, activity.CurrentState);
        if (holder is not { Kind: ActivityHolderKind.Person, UserId: { } currentUserId } ||
            fields.Count == 0 ||
            // The assessor never hands it on: they decline.
            string.Equals(currentUserId, callerUserId, StringComparison.Ordinal))
        {
            return null;
        }

        var rolesByField = ActorFieldRules.RequiredRolesByNomineeField(schema, workflow);
        var roles = fields
            .SelectMany(field => rolesByField.TryGetValue(field, out var declared) ? declared : [WombatRoles.Assessor])
            .Distinct(StringComparer.Ordinal)
            .ToList();
        var currentCanBeNamed = await NomineeDirectory.IsEligibleAsync(
            _dbContext, currentUserId, activity.InstitutionId, roles, activity.SubjectUserId, cancellationToken);

        return new Reassignable(activity, schema, workflow, fields, rolesByField, roles, currentUserId, currentCanBeNamed);
    }

    private sealed record Reassignable(
        Activity Activity,
        FormSchema Schema,
        Workflow Workflow,
        IReadOnlyList<string> Fields,
        IReadOnlyDictionary<string, IReadOnlyList<string>> RolesByField,
        IReadOnlyList<string> Roles,
        string CurrentUserId,
        bool CurrentCanBeNamed);
}
