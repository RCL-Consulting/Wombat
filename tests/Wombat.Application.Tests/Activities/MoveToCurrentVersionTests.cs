using System.Security.Claims;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Activities.Commands.MoveActivityToCurrentVersion;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Activities;

/// <summary>
/// T171 (D64; D33 part 2): an activity filed on a superseded version of its type moves to the current one, by its author
/// before anyone else has acted or by an Administrator, when the data fits the current form and the two versions credit
/// alike; every refusal says what does not fit and changes nothing; the move is in the audit log with both versions and
/// the actor. Driven through <c>ActivityService</c> over EF in-memory, as <see cref="UnavailableActionTests" /> is, on its
/// stranded form: version 1 left the ratings on the author's default, so the assessor in <c>requested</c> could not write
/// them; version 2 gives them to the assessor.
/// </summary>
public sealed class MoveToCurrentVersionTests
{
    private const string TraineeId = "trainee-1";
    private const string AssessorId = "assessor-1";
    private const string AdminId = "admin-1";
    private const int InstitutionId = 10;

    private const int StrandedTypeId = 500;
    private const int LostFieldTypeId = 501;
    private const int LostStateTypeId = 502;
    private const int CreditChangedTypeId = 503;
    private const int CreditRewrittenTypeId = 504;
    private const int NomineeRuleTypeId = 505;
    private const int NarrowedOptionsTypeId = 506;

    private const string RequestOnly = """{ "assessor_user_id": "assessor-1", "case_summary": "Wheeze on the ward." }""";

    // ---- allowed ----

    [Fact]
    public async Task TheAuthor_MovesTheStrandedRequestToTheCurrentVersion_AndItsAssessorCanThenCompleteIt()
    {
        var options = await SeededAsync();
        await AddActivityAsync(options, 900, StrandedTypeId, RequestOnly);

        // Not vacuous: on version 1 the assessor's Complete is listed disabled (T107), and the author is offered the move.
        Action(await DetailAsync(options, 900, AssessorId), "complete").IsAvailable.Should().BeFalse();
        (await DetailAsync(options, 900, TraineeId)).CurrentVersionMove.Should().Be(new ActivityVersionMoveDto(1, 2));

        var result = await MoveAsync(options, 900, Principal(TraineeId));

        result.Should().Be(new MoveToCurrentVersionResult(MoveToCurrentVersionOutcome.Moved, null, 1, 2));
        var moved = await ReadAsync(options, 900);
        moved.SchemaVersion.Should().Be(2);
        moved.CurrentState.Should().Be("requested");
        JsonElement.DeepEquals(Parse(moved.DataJson), Parse(RequestOnly)).Should().BeTrue("the move changes the version, never the data");
        moved.Transitions.Should().BeEmpty("a move to another version is no move of the workflow, so it writes no history row");

        // The assessor named under the unchanged rule is not judged again: no user is seeded, and the gate would refuse.
        var assessorView = await DetailAsync(options, 900, AssessorId);
        assessorView.EditableFieldKeys.Should().Contain(["overall_level", "strengths"]);
        Action(assessorView, "complete").IsAvailable.Should().BeTrue();
        assessorView.CurrentVersionMove.Should().BeNull("it is on the current version now");

        var completed = await TransitionAsync(options, 900, "complete", AssessorId, """{ "overall_level": 3, "strengths": "Calm handover." }""");
        completed.CurrentState.Should().Be("completed");
        completed.SchemaVersion.Should().Be(2);
    }

    [Fact]
    public async Task TheMove_IsAudited_WithBothVersionsAndTheActor_AndAnAdministratorMayMakeItAfterOthersHaveActed()
    {
        var options = await SeededAsync();
        await AddActivityAsync(options, 901, StrandedTypeId, RequestOnly, actedBy: "coordinator-1");

        // The author may not, once someone else has acted; an Administrator still may.
        (await DetailAsync(options, 901, TraineeId)).CurrentVersionMove.Should().BeNull();
        (await DetailAsync(options, 901, AdminId, WombatRoles.Administrator)).CurrentVersionMove
            .Should().Be(new ActivityVersionMoveDto(1, 2));

        var result = await MoveAsync(options, 901, Principal(AdminId, WombatRoles.Administrator));

        result.Outcome.Should().Be(MoveToCurrentVersionOutcome.Moved);
        await using var db = new ApplicationDbContext(options);
        var row = await db.AuditEntries.SingleAsync(entry => entry.Action == ActivityService.MovedToCurrentVersionAction);
        row.Success.Should().BeTrue();
        row.ActorUserId.Should().Be(AdminId);
        row.InstitutionId.Should().Be(InstitutionId);
        using var summary = JsonDocument.Parse(row.SummaryJson);
        summary.RootElement.GetProperty("activityId").GetInt32().Should().Be(901);
        summary.RootElement.GetProperty("fromVersion").GetInt32().Should().Be(1);
        summary.RootElement.GetProperty("toVersion").GetInt32().Should().Be(2);
        summary.RootElement.GetProperty("state").GetString().Should().Be("requested");
    }

    [Fact]
    public async Task CreditRulesWrittenDifferently_ButAlike_AreTheSameCredit_SoTheMoveIsAllowed()
    {
        // D64 compares canonically (CLAUDE.md: never stored jsonb against serializer output): keys reordered and spaced.
        var options = await SeededAsync();
        await AddActivityAsync(options, 902, CreditRewrittenTypeId, RequestOnly);

        (await MoveAsync(options, 902, Principal(TraineeId))).Outcome.Should().Be(MoveToCurrentVersionOutcome.Moved);
        (await ReadAsync(options, 902)).SchemaVersion.Should().Be(2);
    }

    // ---- refused, changing nothing ----

    [Fact]
    public async Task AcrossDifferingCreditRules_TheMoveIsRefused_AndNotOffered()
    {
        var options = await SeededAsync();
        await AddActivityAsync(options, 903, CreditChangedTypeId, RequestOnly);

        (await DetailAsync(options, 903, AdminId, WombatRoles.Administrator)).CurrentVersionMove.Should().BeNull();
        await RefusedAsync(options, 903, Principal(AdminId, WombatRoles.Administrator), ActivityService.CreditDiffersInCurrentVersion);
    }

    [Fact]
    public async Task TheNamedAssessor_MayNotMoveIt_NorTheAuthorOnceSomeoneElseHasActed()
    {
        var options = await SeededAsync();
        await AddActivityAsync(options, 904, StrandedTypeId, RequestOnly);
        await AddActivityAsync(options, 905, StrandedTypeId, RequestOnly, actedBy: "coordinator-1");

        (await DetailAsync(options, 904, AssessorId)).CurrentVersionMove.Should().BeNull();
        await RefusedAsync(options, 904, Principal(AssessorId), ActivityService.NotYoursToMoveToCurrentVersion);
        await RefusedAsync(options, 905, Principal(TraineeId), ActivityService.NotYoursToMoveToCurrentVersion);
    }

    [Fact]
    public async Task AFinishedActivity_StaysOnItsVersion()
    {
        var options = await SeededAsync();
        await AddActivityAsync(options, 906, StrandedTypeId,
            """{ "assessor_user_id": "assessor-1", "case_summary": "Wheeze.", "overall_level": 3, "strengths": "Calm." }""",
            state: "completed");

        (await DetailAsync(options, 906, AdminId, WombatRoles.Administrator)).CurrentVersionMove.Should().BeNull();
        await RefusedAsync(options, 906, Principal(AdminId, WombatRoles.Administrator), ActivityService.FinishedStaysOnItsVersion("Completed"));
    }

    [Fact]
    public async Task AStateTheCurrentWorkflowLacks_IsRefused_NamingItByItsLabel()
    {
        var options = await SeededAsync();
        await AddActivityAsync(options, 907, LostStateTypeId, RequestOnly);

        await RefusedAsync(options, 907, Principal(TraineeId), "The current version of the form has no Requested step, so this activity cannot move to it.");
    }

    [Fact]
    public async Task AValueInAFieldTheCurrentFormLacks_IsRefused_NamingTheField()
    {
        var options = await SeededAsync();
        await AddActivityAsync(options, 908, LostFieldTypeId,
            """{ "assessor_user_id": "assessor-1", "case_summary": "Wheeze.", "ward_round_note": "Seen at 07:00." }""");

        await RefusedAsync(options, 908, Principal(TraineeId),
            "The current version of the form has no Ward round note, so moving would lose what this activity holds there.");

        // An empty one is nothing to lose.
        await AddActivityAsync(options, 909, LostFieldTypeId,
            """{ "assessor_user_id": "assessor-1", "case_summary": "Wheeze.", "ward_round_note": "" }""");
        (await MoveAsync(options, 909, Principal(TraineeId))).Outcome.Should().Be(MoveToCurrentVersionOutcome.Moved);
    }

    [Fact]
    public async Task AValueTheCurrentFormRefuses_IsRefused_InTheFormsOwnWords()
    {
        var options = await SeededAsync();
        await AddActivityAsync(options, 910, NarrowedOptionsTypeId,
            """{ "assessor_user_id": "assessor-1", "case_summary": "Wheeze.", "escalated": "maybe" }""");

        var result = await RefusedAsync(options, 910, Principal(TraineeId));
        result.Refusal.Should().StartWith(ActivityService.DoesNotFitCurrentVersion + " Escalated: ");
    }

    [Fact]
    public async Task ANomineeWhoseRuleTheCurrentVersionChanged_IsJudgedByTheNomineeGate()
    {
        // Version 2 asks the assessor to be a Coordinator; the one named is an Assessor.
        var options = await SeededAsync();
        await using (var db = new ApplicationDbContext(options))
        {
            NomineeSeed.AddUser(db, AssessorId, InstitutionId, WombatRoles.Assessor);
            await db.SaveChangesAsync();
        }

        await AddActivityAsync(options, 911, NomineeRuleTypeId, RequestOnly);

        var result = await RefusedAsync(options, 911, Principal(TraineeId));
        result.Refusal.Should().StartWith("Assessor: ").And.EndWith("Choose someone else.");
    }

    [Fact]
    public async Task AMoveOrSaveMadeSinceThePageRead_OvertakesNothing()
    {
        var options = await SeededAsync();
        await AddActivityAsync(options, 912, StrandedTypeId, RequestOnly);
        var read = await ReadAsync(options, 912);

        await using (var db = new ApplicationDbContext(options))
        {
            (await Service(db).MoveToCurrentVersionAsync(new MoveToCurrentVersionInput(
                912, read.CurrentState, read.UpdatedOn.AddSeconds(-1), Principal(TraineeId))))
                .Should().Be(MoveToCurrentVersionResult.MovedMeanwhile);
        }

        await using (var db = new ApplicationDbContext(options))
        {
            (await Service(db).MoveToCurrentVersionAsync(new MoveToCurrentVersionInput(
                912, "draft", read.UpdatedOn, Principal(TraineeId))))
                .Should().Be(MoveToCurrentVersionResult.MovedMeanwhile);
        }

        await NothingChangedAsync(options, 912);
    }

    [Fact]
    public async Task AnActivityAlreadyOnTheCurrentVersion_IsNotOffered_AndIsRefused()
    {
        var options = await SeededAsync();
        await AddActivityAsync(options, 913, StrandedTypeId, RequestOnly, schemaVersion: 2);

        (await DetailAsync(options, 913, TraineeId)).CurrentVersionMove.Should().BeNull();
        var result = await MoveAsync(options, 913, Principal(TraineeId));
        result.Outcome.Should().Be(MoveToCurrentVersionOutcome.Refused);
        result.Refusal.Should().Be(ActivityService.AlreadyOnCurrentVersion);
    }

    [Fact]
    public async Task SomeoneWhoCannotReadIt_IsAnsweredNotFound()
    {
        var options = await SeededAsync();
        await AddActivityAsync(options, 914, StrandedTypeId, RequestOnly);

        (await MoveAsync(options, 914, Principal("stranger-1"))).Should().Be(MoveToCurrentVersionResult.NotFound);
        (await MoveAsync(options, 9999, Principal(TraineeId))).Should().Be(MoveToCurrentVersionResult.NotFound);
        await NothingChangedAsync(options, 914);
    }

    // ---- helpers -------------------------------------------------------------------------------------------------

    private static async Task<MoveToCurrentVersionResult> RefusedAsync(
        DbContextOptions<ApplicationDbContext> options, int activityId, ClaimsPrincipal principal, string? refusal = null)
    {
        var result = await MoveAsync(options, activityId, principal);

        result.Outcome.Should().Be(MoveToCurrentVersionOutcome.Refused);
        result.FromVersion.Should().Be(1);
        result.ToVersion.Should().Be(2);
        if (refusal is not null)
        {
            result.Refusal.Should().Be(refusal);
        }

        result.Refusal.Should().NotMatchRegex(@"\d{3}", "a refusal names what does not fit, never an id");
        await NothingChangedAsync(options, activityId);
        return result;
    }

    private static async Task NothingChangedAsync(DbContextOptions<ApplicationDbContext> options, int activityId)
    {
        await using var db = new ApplicationDbContext(options);
        var activity = await db.Activities.AsNoTracking().SingleAsync(entity => entity.Id == activityId);
        activity.SchemaVersion.Should().Be(1);
        activity.UpdatedOn.Should().Be(Stamped);
        (await db.AuditEntries.AnyAsync(entry => entry.Action == ActivityService.MovedToCurrentVersionAction))
            .Should().BeFalse();
    }

    private static async Task<MoveToCurrentVersionResult> MoveAsync(
        DbContextOptions<ApplicationDbContext> options, int activityId, ClaimsPrincipal principal)
    {
        var read = await ReadAsync(options, activityId, required: false);
        await using var db = new ApplicationDbContext(options);
        return await Service(db).MoveToCurrentVersionAsync(new MoveToCurrentVersionInput(
            activityId, read?.CurrentState ?? "requested", read?.UpdatedOn ?? Stamped, principal));
    }

    private static async Task<Activity?> ReadAsync(DbContextOptions<ApplicationDbContext> options, int activityId, bool required)
    {
        await using var db = new ApplicationDbContext(options);
        var activity = await db.Activities.AsNoTracking().Include(entity => entity.Transitions)
            .SingleOrDefaultAsync(entity => entity.Id == activityId);
        if (required)
        {
            activity.Should().NotBeNull();
        }

        return activity;
    }

    private static async Task<Activity> ReadAsync(DbContextOptions<ApplicationDbContext> options, int activityId)
        => (await ReadAsync(options, activityId, required: true))!;

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement.Clone();

    private static ActivityActionDto Action(ActivityDetailDto detail, string transitionKey)
        => detail.AvailableActions.Should().ContainSingle(action => action.TransitionKey == transitionKey).Which;

    private static async Task<ActivityDetailDto> DetailAsync(
        DbContextOptions<ApplicationDbContext> options, int activityId, string userId, string? role = null)
    {
        await using var db = new ApplicationDbContext(options);
        var detail = await Service(db).GetDetailAsync(activityId, Principal(userId, role));
        detail.Should().NotBeNull();
        return detail!;
    }

    private static async Task<ActivityDto> TransitionAsync(
        DbContextOptions<ApplicationDbContext> options, int activityId, string transitionKey, string actorUserId, string? dataPatchJson)
    {
        await using var db = new ApplicationDbContext(options);
        return await Service(db).TransitionAsync(new TransitionActivityInput(
            activityId, transitionKey, actorUserId, Principal(actorUserId), dataPatchJson, null));
    }

    private static readonly DateTime Stamped = new(2026, 11, 2, 8, 0, 0, DateTimeKind.Utc);

    private static async Task AddActivityAsync(
        DbContextOptions<ApplicationDbContext> options,
        int id,
        int typeId,
        string dataJson,
        string state = "requested",
        int schemaVersion = 1,
        string? actedBy = null)
    {
        await using var db = new ApplicationDbContext(options);
        var activity = new Activity
        {
            Id = id,
            ActivityTypeId = typeId,
            SchemaVersion = schemaVersion,
            SubjectUserId = TraineeId,
            CreatedByUserId = TraineeId,
            CurrentState = state,
            DataJson = dataJson,
            InstitutionId = InstitutionId,
            CreatedOn = Stamped,
            UpdatedOn = Stamped
        };

        if (actedBy is not null)
        {
            // Someone other than the author has acted: a staff reassignment (T359), which is no move of the workflow.
            activity.Transitions.Add(new ActivityTransition
            {
                FromState = state,
                ToState = state,
                TransitionKey = Domain.Activities.Workflow.Workflow.ReassignTransitionKey,
                ActorUserId = actedBy,
                OccurredOn = Stamped,
                SnapshotJson = dataJson
            });
        }

        db.Activities.Add(activity);
        await db.SaveChangesAsync();
    }

    private static async Task<DbContextOptions<ApplicationDbContext>> SeededAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var db = new ApplicationDbContext(options);

        db.ActivityTypes.Add(Type(StrandedTypeId, "stranded_under_test",
            [new(Schema(null)), new(Schema("field:assessor_user_id"))]));
        db.ActivityTypes.Add(Type(LostFieldTypeId, "lost_field_under_test",
            [new(Schema(null, extraRequestField: """{ "key": "ward_round_note", "type": "text", "label": "Ward round note" }""")),
             new(Schema("field:assessor_user_id"))]));
        db.ActivityTypes.Add(Type(LostStateTypeId, "lost_state_under_test",
            [new(Schema(null)), new(Schema("field:assessor_user_id"), Workflow("awaiting", "Awaiting assessor"))]));
        db.ActivityTypes.Add(Type(CreditChangedTypeId, "credit_changed_under_test",
            [new(Schema(null)), new(Schema("field:assessor_user_id"), Credit: CreditingRules)]));
        db.ActivityTypes.Add(Type(CreditRewrittenTypeId, "credit_rewritten_under_test",
            [new(Schema(null), Credit: CreditingRules), new(Schema("field:assessor_user_id"), Credit: CreditingRulesRewritten)]));
        db.ActivityTypes.Add(Type(NomineeRuleTypeId, "nominee_rule_under_test",
            [new(Schema(null)), new(Schema("field:assessor_user_id", assessorRole: "Coordinator"))]));
        db.ActivityTypes.Add(Type(NarrowedOptionsTypeId, "narrowed_options_under_test",
            [new(Schema(null, escalatedOptions: """["yes", "no", "maybe"]""")), new(Schema("field:assessor_user_id"))]));

        await db.SaveChangesAsync();
        return options;
    }

    private const string CreditingRules =
        """{ "counts_for": [ { "curriculum_item_match": { "epa_field": "case_summary" }, "amount": 1 } ] }""";

    private const string CreditingRulesRewritten =
        """{"counts_for":[{"amount":1,"curriculum_item_match":{"epa_field":"case_summary"}}]}""";

    private static string Schema(
        string? assessmentEditableBy,
        string? extraRequestField = null,
        string assessorRole = "Assessor",
        string escalatedOptions = """["yes", "no"]""")
        => $$"""
            {
              "version": 1,
              "sections": [
                {
                  "key": "request",
                  "title": "Request",
                  "fields": [
                    { "key": "assessor_user_id", "type": "user", "label": "Assessor", "required": true, "role": "{{assessorRole}}" },
                    { "key": "case_summary", "type": "longtext", "label": "Case summary", "required": true },
                    { "key": "escalated", "type": "choice", "label": "Escalated", "options": {{escalatedOptions}} }
                    {{(extraRequestField is null ? string.Empty : "," + extraRequestField)}}
                  ]
                },
                {
                  "key": "assessment",
                  "title": "Assessment",
                  {{(assessmentEditableBy is null ? string.Empty : $"\"editable_by\": \"{assessmentEditableBy}\",")}}
                  "fields": [
                    { "key": "overall_level", "type": "number", "label": "Overall level", "required": true },
                    { "key": "strengths", "type": "longtext", "label": "Strengths", "required": true }
                  ]
                }
              ]
            }
            """;

    private static string Workflow(string waitingState = "requested", string waitingLabel = "Requested")
        => $$"""
            {
              "version": 1,
              "initial_state": "draft",
              "states": [
                { "key": "draft", "label": "Draft" },
                { "key": "{{waitingState}}", "label": "{{waitingLabel}}", "editable_by": "field:assessor_user_id" },
                { "key": "completed", "label": "Completed", "terminal": true },
                { "key": "declined", "label": "Declined" },
                { "key": "cancelled", "label": "Cancelled" }
              ],
              "transitions": [
                { "key": "submit", "from": "draft", "to": "{{waitingState}}", "actor": "subject", "validation": "owned" },
                { "key": "complete", "from": "{{waitingState}}", "to": "completed", "actor": "field:assessor_user_id", "validation": "all" },
                { "key": "decline", "from": "{{waitingState}}", "to": "declined", "actor": "field:assessor_user_id", "requires_note": true, "validation": "draft" },
                { "key": "cancel", "from": "{{waitingState}}", "to": "cancelled", "actor": "subject", "validation": "draft" }
              ]
            }
            """;

    private sealed record VersionSpec(string Schema, string? Workflow = null, string Credit = """{ "counts_for": [] }""");

    /// <summary>A type on its last version, with every version before it still published for pinned activities.</summary>
    private static ActivityType Type(int id, string key, IReadOnlyList<VersionSpec> versions)
    {
        var current = versions[^1];
        var type = new ActivityType
        {
            Id = id,
            Key = key,
            Name = key,
            Scope = ActivityScope.Global,
            Version = versions.Count,
            SchemaJson = current.Schema,
            WorkflowJson = current.Workflow ?? Workflow(),
            CreditRulesJson = current.Credit,
            DisplayFieldsJson = "[]",
            OwnerUserId = "system",
            CreatedOn = Stamped
        };

        for (var index = 0; index < versions.Count; index++)
        {
            type.Versions.Add(new ActivityTypeVersion
            {
                ActivityTypeId = id,
                Version = index + 1,
                SchemaJson = versions[index].Schema,
                WorkflowJson = versions[index].Workflow ?? Workflow(),
                CreditRulesJson = versions[index].Credit,
                DisplayFieldsJson = "[]",
                PublishedByUserId = "system",
                PublishedOn = Stamped
            });
        }

        return type;
    }

    private static ActivityService Service(ApplicationDbContext db)
        => new(db, new SchemaValidator(), new WorkflowEvaluator(), new CreditApplier(db), new FieldPermissionEvaluator());

    private static ClaimsPrincipal Principal(string userId, string? role = null)
    {
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, userId) };
        if (role is not null)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }
}
