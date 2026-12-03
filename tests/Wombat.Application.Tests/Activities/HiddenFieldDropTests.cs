using System.Security.Claims;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Activities;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Curricula;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Activities;

/// <summary>
/// T425, driven through the real <see cref="ActivityService" />: a field whose <c>show_if</c> (or its section's) does not
/// hold on what a save would store has its value dropped, at create, at a draft save and at a move, before validation and
/// the gates. The fixture is the scenario's KGK Teaching Session Log (runbook Steps 3.18b and 3.19): Supervising consultant
/// shows only for Registrars.
/// </summary>
public sealed class HiddenFieldDropTests
{
    private const int InstitutionId = 10;
    private const int OtherInstitutionId = 20;
    private const int TypeId = 425;

    private const string TraineeId = "trainee-1";
    private const string ConsultantId = "assessor-1";
    private const string ElsewhereConsultantId = "assessor-elsewhere";
    private const string AdministratorId = "admin-1";

    // ---- 3.19: the hidden consultant is not stored --------------------------------------------------------------

    [Fact]
    public async Task Step319_RegistrarsThenAConsultant_ThenMedicalStudents_AndLog_StoresNoConsultant()
    {
        // The page keeps a typed value until the save, so the create carries Dr Zulu though Medical students hid her.
        var options = await NewSeededDatabaseAsync();

        var created = await CreateAsync(options, Data(
            ("topic", "Neonatal jaundice for fourth-year students"),
            ("audience", "Medical students"),
            ("supervisor_user_id", ConsultantId)));
        Keys(created.DataJson).Should().BeEquivalentTo("topic", "audience");

        // No drop is silent: the create's row records the dropped consultant, by key and value, and names her field.
        var createRow = created.Transitions.Single();
        ReadString(createRow.DroppedJson!, "supervisor_user_id").Should().Be(ConsultantId);
        createRow.DroppedLabels.Should().Equal("Supervising consultant");

        var logged = await TransitionAsync(options, created.Id, "log", TraineeId, dataPatchJson: null);

        logged.CurrentState.Should().Be("logged");
        Keys(logged.DataJson).Should().BeEquivalentTo("topic", "audience");
        Keys(await StoredDataAsync(options, created.Id)).Should().NotContain("supervisor_user_id");
        logged.Transitions.Single(row => row.TransitionKey == "log").DroppedJson.Should().BeNull("the log dropped nothing more");
    }

    [Fact]
    public async Task ADraftSave_ThatHidesAStoredValue_DropsIt()
    {
        var options = await NewSeededDatabaseAsync();
        var created = await CreateAsync(options, Data(("audience", "Registrars"), ("supervisor_user_id", ConsultantId)));
        Keys(created.DataJson).Should().Contain("supervisor_user_id");

        var saved = await SaveDraftAsync(options, created.Id, TraineeId, Data(("audience", "Medical students")));

        Keys(saved.DataJson).Should().BeEquivalentTo("audience");
        Keys(await StoredDataAsync(options, created.Id)).Should().BeEquivalentTo("audience");

        // The values stay with the activity (T425 review): a history row of the draft save's own, which is no move, from
        // its state to itself, carrying what was dropped and naming the field.
        var row = saved.Transitions.Should().ContainSingle(transition => Workflow.IsDraftSave(transition.TransitionKey)).Which;
        (row.FromState, row.ToState).Should().Be(("draft", "draft"));
        row.ActorUserId.Should().Be(TraineeId);
        row.TransitionLabel.Should().Be("Saved as a draft");
        ReadString(row.DroppedJson!, "supervisor_user_id").Should().Be(ConsultantId);
        row.DroppedLabels.Should().Equal("Supervising consultant");

        // The audit log names the activity and the field, never the value: it redacts a draft's data, and erasure does not
        // reach it.
        var entry = (await DropEntriesAsync(options)).Should().ContainSingle().Which;
        entry.ActorUserId.Should().Be(TraineeId);
        entry.InstitutionId.Should().Be(InstitutionId);
        entry.SubjectType.Should().Be("Activity");
        entry.SummaryJson.Should().NotContain(ConsultantId);
        using var summary = JsonDocument.Parse(entry.SummaryJson);
        summary.RootElement.GetProperty("activityId").GetInt32().Should().Be(created.Id);
        summary.RootElement.TryGetProperty("dropped", out _).Should().BeFalse();
        summary.RootElement.GetProperty("fields")[0].GetProperty("key").GetString().Should().Be("supervisor_user_id");
        summary.RootElement.GetProperty("fields")[0].GetProperty("label").GetString().Should().Be("Supervising consultant");
    }

    [Fact]
    public async Task ADraftSavesRow_IsNoMove_ForTheWaitTheLastMoveTheFilingOrCredit()
    {
        var options = await NewSeededDatabaseAsync();
        var created = await CreateAsync(options, Data(("audience", "Registrars"), ("supervisor_user_id", ConsultantId)));
        await SaveDraftAsync(options, created.Id, TraineeId, Data(("audience", "Medical students")));

        await using var db = new ApplicationDbContext(options);
        var activity = await db.Activities
            .Include(entity => entity.ActivityType).ThenInclude(type => type.Versions)
            .Include(entity => entity.Transitions)
            .SingleAsync(entity => entity.Id == created.Id);
        var createRow = activity.Transitions.Single(transition => transition.TransitionKey == Workflow.CreateTransitionKey);
        var draftRow = activity.Transitions.Single(transition => Workflow.IsDraftSave(transition.TransitionKey));
        draftRow.OccurredOn.Should().BeOnOrAfter(createRow.OccurredOn);
        var workflow = WorkflowParser.Parse(activity.ActivityType.Versions.Single().WorkflowJson);

        // The wait runs from the create, not from the save; the newest move is the create; the save files nothing; credit
        // would be keyed on the create, not on the save.
        ActivityWaitClock.Of(activity).Should().Be(createRow.OccurredOn);
        (await ActivityWaitClock.ReadAsync(db.Activities, [activity.Id]))[activity.Id].Should().Be(createRow.OccurredOn);
        ActivityRowFacts.From(activity, epaCode: null).LastMove!.TransitionKey.Should().Be(Workflow.CreateTransitionKey);
        workflow.LeftInitialStateLeadingOn(draftRow.FromState, draftRow.ToState, draftRow.TransitionKey).Should().BeFalse();
        CreditReplay.CreditedTransition(activity).Should().BeSameAs(createRow);

        // The detail's status card reads the create as the newest move too.
        var detail = await Service(db).GetDetailAsync(activity.Id, Principal(TraineeId));
        detail!.Activity.Transitions.Should().HaveCount(2, "the history shows the draft save's row");
    }

    [Fact]
    public async Task NothingDropped_RecordsNothing()
    {
        var options = await NewSeededDatabaseAsync();
        var created = await CreateAsync(options, Data(("audience", "Registrars"), ("supervisor_user_id", ConsultantId)));
        await SaveDraftAsync(options, created.Id, TraineeId, Data(("topic", "Fluids")));
        var logged = await TransitionAsync(
            options, created.Id, "log", TraineeId, Data(("supervisor_ward", "Ward 3")));

        logged.Transitions.Should().OnlyContain(row => row.DroppedJson == null && row.DroppedLabels.Count == 0);
        (await DropEntriesAsync(options)).Should().BeEmpty();
    }

    [Fact]
    public async Task AMoveWhosePatchHidesAStoredValue_DropsIt_AndTheMoveRecordsTheDroppedData()
    {
        var options = await NewSeededDatabaseAsync();
        var created = await CreateAsync(options, Data(("audience", "Registrars"), ("supervisor_user_id", ConsultantId)));

        var logged = await TransitionAsync(options, created.Id, "log", TraineeId, Data(("audience", "Medical students")));

        Keys(logged.DataJson).Should().BeEquivalentTo("audience");
        var row = logged.Transitions.Single(row => row.TransitionKey == "log");
        Keys(row.SnapshotJson!).Should().BeEquivalentTo("audience");

        // The move's row carries what it dropped, as it was before the drop, so an administrator can put it back.
        Keys(row.DroppedJson!).Should().Equal("supervisor_user_id");
        ReadString(row.DroppedJson!, "supervisor_user_id").Should().Be(ConsultantId);
        (await DropEntriesAsync(options)).Should().BeEmpty("a move records on its row, not in the audit log");
    }

    // ---- 3.18b: a shown value is stored -------------------------------------------------------------------------

    [Fact]
    public async Task Step318b_RegistrarsWithAConsultant_StoresTheConsultant()
    {
        var options = await NewSeededDatabaseAsync();

        var created = await CreateAsync(options, Data(
            ("audience", "Registrars"), ("supervisor_user_id", ConsultantId), ("supervisor_ward", "Ward 3")));
        var logged = await TransitionAsync(options, created.Id, "log", TraineeId, dataPatchJson: null);

        ReadString(logged.DataJson, "supervisor_user_id").Should().Be(ConsultantId);
        ReadString(logged.DataJson, "supervisor_ward").Should().Be("Ward 3");
        ReadString(logged.DataJson, "audience").Should().Be("Registrars");
    }

    // ---- the nominee gate judges no hidden value ----------------------------------------------------------------

    [Fact]
    public async Task AHiddenUserField_NamingSomeoneTheGateWouldRefuse_IsNotJudged()
    {
        var options = await NewSeededDatabaseAsync();

        // Shown, the consultant from another institution is refused by the nominee gate...
        var shown = () => CreateAsync(options, Data(("audience", "Registrars"), ("supervisor_user_id", ElsewhereConsultantId)));
        (await shown.Should().ThrowAsync<ActivityFieldsRefusedException>())
            .Which.Message.Should().StartWith("Supervising consultant: ");

        // ...hidden, at create, at a draft save and at a move, the value is dropped before the gate and nothing refuses.
        var created = await CreateAsync(options, Data(("audience", "Interns"), ("supervisor_user_id", ElsewhereConsultantId)));
        Keys(created.DataJson).Should().BeEquivalentTo("audience");

        var saved = await SaveDraftAsync(options, created.Id, TraineeId, Data(("supervisor_user_id", ElsewhereConsultantId)));
        Keys(saved.DataJson).Should().BeEquivalentTo("audience");

        var logged = await TransitionAsync(options, created.Id, "log", TraineeId, Data(("supervisor_user_id", "no-such-user")));
        logged.CurrentState.Should().Be("logged");
        Keys(logged.DataJson).Should().BeEquivalentTo("audience");
    }

    // ---- the chain: a hidden field's value decides nothing ------------------------------------------------------

    [Fact]
    public async Task AChain_AHiddenFieldsValue_IsReadAsBlank_ByEveryConditionThatReadsIt()
    {
        // Supervisor's note shows when the consultant is set; Why no consultant when it is not. Medical students hides the
        // consultant, so the conditions read it as blank whatever was typed: the note goes with it, the reason stays.
        var options = await NewSeededDatabaseAsync();

        var created = await CreateAsync(options, Data(
            ("audience", "Medical students"),
            ("supervisor_user_id", ConsultantId),
            ("supervisor_note", "Dr Zulu sat in"),
            ("self_directed_reason", "Taught alone")));

        Keys(created.DataJson).Should().BeEquivalentTo("audience", "self_directed_reason");

        // Guard: for Registrars the same data keeps the consultant and the note, and drops the reason.
        var shown = await CreateAsync(options, Data(
            ("audience", "Registrars"),
            ("supervisor_user_id", ConsultantId),
            ("supervisor_note", "Dr Zulu sat in"),
            ("self_directed_reason", "Taught alone")));

        Keys(shown.DataJson).Should().BeEquivalentTo("audience", "supervisor_user_id", "supervisor_note");
    }

    [Fact]
    public async Task AChain_TheValidator_RequiresNothingAHiddenFieldsValueWouldShow()
    {
        // The required Consultant's ward shows when the consultant is set. Hidden by Medical students, the consultant
        // cannot make it required: the log is filed without it.
        var options = await NewSeededDatabaseAsync();
        var created = await CreateAsync(options, Data(("audience", "Medical students"), ("supervisor_user_id", ConsultantId)));

        var logged = await TransitionAsync(options, created.Id, "log", TraineeId, dataPatchJson: null);

        logged.CurrentState.Should().Be("logged");

        // Guard: for Registrars, the ward is required at the log.
        var registrars = await CreateAsync(options, Data(("audience", "Registrars"), ("supervisor_user_id", ConsultantId)));
        var refused = () => TransitionAsync(options, registrars.Id, "log", TraineeId, dataPatchJson: null);
        (await refused.Should().ThrowAsync<ActivityFieldsRefusedException>())
            .Which.FieldKeys.Should().Contain("supervisor_ward");
    }

    // ---- the drop is the form's, not the mover's write ----------------------------------------------------------

    [Fact]
    public async Task AnAnswerTheMoverMayWrite_HidesAFieldTheyMayNot_AndTheSaveDropsIt_WithoutRefusing()
    {
        // A stored row, as the fixture's type is: since T425's review the save refuses a condition on a field a field: rule
        // names, so this runtime case cannot be published any more; the drop's rule is still the form's, not the mover's.
        // The consultant's comment is hers to write (field:supervisor_user_id). She writes it and returns the log; the
        // registrar, who may not write it, changes the audience, which hides the consultant's section. The save is not an
        // unauthorised write of the comment: the drop is the form's, after the merge judged what the registrar sent.
        var options = await NewSeededDatabaseAsync();
        var created = await CreateAsync(options, Data(
            ("audience", "Registrars"), ("supervisor_user_id", ConsultantId), ("supervisor_ward", "Ward 3")));
        await TransitionAsync(options, created.Id, "ask", TraineeId, dataPatchJson: null);
        var returned = await TransitionAsync(options, created.Id, "return", ConsultantId, Data(("consultant_comment", "Well taught")));
        ReadString(returned.DataJson, "consultant_comment").Should().Be("Well taught");

        // Guard: the registrar may not write the comment herself.
        var forged = () => SaveDraftAsync(options, created.Id, TraineeId, Data(("consultant_comment", "Excellent")));
        (await forged.Should().ThrowAsync<ActivityFieldsRefusedException>()).Which.FieldKeys.Should().Equal("consultant_comment");

        var saved = await SaveDraftAsync(options, created.Id, TraineeId, Data(("audience", "Interns")));

        Keys(saved.DataJson).Should().BeEquivalentTo("audience");

        // The history row of the move that stored it keeps what the consultant wrote.
        ReadString(saved.Transitions.Single(row => row.TransitionKey == "return").SnapshotJson!, "consultant_comment")
            .Should().Be("Well taught");
    }

    // ---- helpers ------------------------------------------------------------------------------------------------

    private static async Task<ActivityDto> CreateAsync(DbContextOptions<ApplicationDbContext> options, string dataJson)
    {
        await using var db = new ApplicationDbContext(options);
        return await Service(db).CreateDraftAsync(new CreateActivityInput(TypeId, TraineeId, TraineeId, dataJson, Principal(TraineeId)));
    }

    private static async Task<ActivityDto> SaveDraftAsync(
        DbContextOptions<ApplicationDbContext> options, int activityId, string actor, string dataPatchJson)
    {
        await using var db = new ApplicationDbContext(options);
        return await Service(db).SaveDraftAsync(new SaveActivityDraftInput(activityId, actor, Principal(actor), dataPatchJson));
    }

    private static async Task<ActivityDto> TransitionAsync(
        DbContextOptions<ApplicationDbContext> options, int activityId, string transitionKey, string actor, string? dataPatchJson)
    {
        await using var db = new ApplicationDbContext(options);
        return await Service(db).TransitionAsync(
            new TransitionActivityInput(activityId, transitionKey, actor, Principal(actor), dataPatchJson, Note: null));
    }

    private static async Task<string> StoredDataAsync(DbContextOptions<ApplicationDbContext> options, int activityId)
    {
        await using var db = new ApplicationDbContext(options);
        return (await db.Activities.AsNoTracking().SingleAsync(activity => activity.Id == activityId)).DataJson;
    }

    private static async Task<IReadOnlyList<Wombat.Domain.Audit.AuditEntry>> DropEntriesAsync(DbContextOptions<ApplicationDbContext> options)
    {
        await using var db = new ApplicationDbContext(options);
        return await db.AuditEntries.AsNoTracking()
            .Where(entry => entry.Action == ActivityService.HiddenValuesDroppedAction)
            .ToListAsync();
    }

    private static ActivityService Service(ApplicationDbContext db)
        => new(db, new SchemaValidator(), new WorkflowEvaluator(), new CreditApplier(db), new FieldPermissionEvaluator());

    private static string Data(params (string Key, object? Value)[] fields)
        => JsonSerializer.Serialize(fields.ToDictionary(field => field.Key, field => field.Value, StringComparer.Ordinal));

    private static IReadOnlyList<string> Keys(string dataJson)
    {
        using var document = JsonDocument.Parse(dataJson);
        return document.RootElement.EnumerateObject().Select(property => property.Name).ToList();
    }

    private static string? ReadString(string dataJson, string key)
    {
        using var document = JsonDocument.Parse(dataJson);
        return document.RootElement.TryGetProperty(key, out var value) ? value.GetString() : null;
    }

    private static ClaimsPrincipal Principal(string userId)
        => new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId)], "test"));

    // ---- fixture ------------------------------------------------------------------------------------------------

    /// <summary>
    /// The KGK Teaching Session Log of Step 1.27b, with a chain on the consultant (a note and a ward when one is named, a
    /// reason when none is) and a section of the consultant's own, shown for Registrars.
    /// </summary>
    private const string SchemaJson = """
        {
          "version": 1,
          "sections": [
            {
              "key": "session",
              "title": "Teaching session",
              "fields": [
                { "key": "topic", "type": "text", "label": "Topic" },
                {
                  "key": "audience",
                  "type": "choice",
                  "label": "Audience",
                  "options": [
                    { "value": "Interns", "label": "Interns" },
                    { "value": "Medical students", "label": "Medical students" },
                    { "value": "Nursing staff", "label": "Nursing staff" },
                    { "value": "Registrars", "label": "Registrars" }
                  ]
                },
                {
                  "key": "supervisor_user_id",
                  "type": "user",
                  "label": "Supervising consultant",
                  "show_if": { "field": "audience", "operator": "equals", "value": "Registrars" }
                },
                {
                  "key": "supervisor_note",
                  "type": "text",
                  "label": "Supervisor's note",
                  "show_if": { "field": "supervisor_user_id", "operator": "is_set" }
                },
                {
                  "key": "supervisor_ward",
                  "type": "text",
                  "label": "Consultant's ward",
                  "required": true,
                  "show_if": { "field": "supervisor_user_id", "operator": "is_set" }
                },
                {
                  "key": "self_directed_reason",
                  "type": "text",
                  "label": "Why no consultant",
                  "show_if": { "field": "supervisor_user_id", "operator": "is_not_set" }
                }
              ]
            },
            {
              "key": "consultant",
              "title": "Consultant",
              "editable_by": "field:supervisor_user_id",
              "show_if": { "field": "audience", "operator": "equals", "value": "Registrars" },
              "fields": [
                { "key": "consultant_comment", "type": "longtext", "label": "Consultant's comment" }
              ]
            }
          ]
        }
        """;

    /// <summary>Log at once, or ask the consultant, who may return it with her comment.</summary>
    private const string WorkflowJson = """
        {
          "version": 1,
          "initial_state": "draft",
          "states": [
            { "key": "draft", "label": "Draft" },
            { "key": "requested", "label": "With the consultant", "editable_by": "field:supervisor_user_id" },
            { "key": "logged", "label": "Logged", "terminal": true }
          ],
          "transitions": [
            { "key": "log", "from": "draft", "to": "logged", "actor": "subject|creator" },
            { "key": "ask", "from": "draft", "to": "requested", "actor": "subject|creator", "validation": "draft" },
            { "key": "return", "from": "requested", "to": "draft", "actor": "field:supervisor_user_id", "validation": "draft" }
          ]
        }
        """;

    private static async Task<DbContextOptions<ApplicationDbContext>> NewSeededDatabaseAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var db = new ApplicationDbContext(options);

        NomineeSeed.AddUser(db, TraineeId, InstitutionId, WombatRoles.Trainee);
        NomineeSeed.AddUser(db, ConsultantId, InstitutionId, WombatRoles.Assessor);
        NomineeSeed.AddUser(db, ElsewhereConsultantId, OtherInstitutionId, WombatRoles.Assessor);
        NomineeSeed.AddUser(db, AdministratorId, InstitutionId, WombatRoles.Administrator);

        db.TraineeProfiles.Add(new TraineeProfile
        {
            Id = 1,
            UserId = TraineeId,
            InstitutionId = InstitutionId,
            CurriculumId = 3000,
            ProgrammeStartDate = new DateOnly(2025, 4, 14),
            ExpectedCompletionDate = new DateOnly(2029, 4, 13),
            IsActive = true
        });

        var publishedOn = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var activityType = new ActivityType
        {
            Id = TypeId,
            Key = "kgk_teaching_log_under_test",
            Name = "KGK Teaching Session Log",
            Scope = ActivityScope.Institution,
            ScopeId = InstitutionId,
            Version = 1,
            SchemaJson = SchemaJson,
            WorkflowJson = WorkflowJson,
            CreditRulesJson = """{ "counts_for": [] }""",
            DisplayFieldsJson = "[]",
            OwnerUserId = AdministratorId,
            CreatedOn = publishedOn
        };
        activityType.Versions.Add(new ActivityTypeVersion
        {
            ActivityTypeId = TypeId,
            Version = 1,
            SchemaJson = SchemaJson,
            WorkflowJson = WorkflowJson,
            CreditRulesJson = """{ "counts_for": [] }""",
            DisplayFieldsJson = "[]",
            PublishedByUserId = AdministratorId,
            PublishedOn = publishedOn
        });
        db.ActivityTypes.Add(activityType);

        await db.SaveChangesAsync();
        return options;
    }
}
