using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities;
using Wombat.Domain.Curricula;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Activities;

/// <summary>
/// T170: the registrar's six-monthly self-assessment and learning plan, page 8's fourth information source, over its
/// shipped seed files. The registrar writes it and names their mentor (an Assessor); the mentor signs it off or returns it
/// with a note. It is unrated, names no EPA, credits nothing, and is dated the last day of its six months.
/// </summary>
public sealed class SelfAssessmentTests
{
    private const string TraineeId = "trainee-1";
    private const string MentorId = "mentor-1";
    private const string OtherTraineeId = "trainee-2";
    private const int InstitutionId = 10;
    private const int CurriculumId = 3000;

    private static readonly DateOnly ProgrammeStart = new(2026, 1, 12);

    [Fact]
    public async Task TheRegistrarFilesIt_TheMentorSignsItOff_AndItCreditsNothing()
    {
        var options = await SeededAsync();

        var draft = await CreateAsync(options, Data());
        draft.CurrentState.Should().Be("draft");
        (await TransitionAsync(options, draft.Id, "submit", TraineeId)).CurrentState.Should().Be("submitted");

        var signedOff = await TransitionAsync(options, draft.Id, "sign_off", MentorId, patch: """
            { "mentor_comments": "An honest account. We agreed to bring the neonatal resuscitation DOPS forward." }
            """);

        signedOff.CurrentState.Should().Be("signed_off");
        signedOff.Transitions.Single(transition => transition.TransitionKey == "sign_off")
            .CreditedItemCount.Should().BeNull("an empty counts_for declares no credit, so none is evaluated");

        await using var db = new ApplicationDbContext(options);
        (await db.CurriculumItemProgresses.CountAsync()).Should().Be(0);
        var stored = await db.Activities.AsNoTracking().SingleAsync(activity => activity.Id == draft.Id);
        stored.EpaId.Should().BeNull("it is about the registrar's milestones across their EPAs, not one EPA");
        stored.ObservedOn.Should().Be(new DateOnly(2026, 6, 30), "it is dated the last day of its six months");
        stored.ObservedOnSource.Should().Be(ObservationDateSource.Declared);
    }

    [Fact]
    public async Task TheMentorCanReturnIt_OnlyWithANote_AndTheRegistrarCanResubmit()
    {
        var options = await SeededAsync();
        var draft = await CreateAsync(options, Data());
        await TransitionAsync(options, draft.Id, "submit", TraineeId);

        var withoutNote = () => TransitionAsync(options, draft.Id, "return", MentorId);
        await withoutNote.Should().ThrowAsync<InvalidOperationException>();

        (await TransitionAsync(options, draft.Id, "return", MentorId, note: "Say which milestones the plan is for."))
            .CurrentState.Should().Be("draft");
        (await TransitionAsync(options, draft.Id, "submit", TraineeId, patch: """
            { "learning_plan": "Lead two resuscitations a month on the neonatal unit, with a DOPS for each." }
            """)).CurrentState.Should().Be("submitted");
    }

    [Fact]
    public async Task TheMentorCannotSignItOff_WithoutComments_OrRewriteTheRegistrarsWords()
    {
        var options = await SeededAsync();
        var draft = await CreateAsync(options, Data());
        await TransitionAsync(options, draft.Id, "submit", TraineeId);

        var bare = () => TransitionAsync(options, draft.Id, "sign_off", MentorId);
        (await bare.Should().ThrowAsync<InvalidOperationException>())
            .Which.Message.Should().Contain("Mentor's comments: A value is required.");

        var rewrite = () => TransitionAsync(options, draft.Id, "sign_off", MentorId, patch: """
            { "mentor_comments": "Fine.", "learning_plan": "Something else." }
            """);
        (await rewrite.Should().ThrowAsync<InvalidOperationException>())
            .Which.Message.Should().Contain("Learning plan");
    }

    [Fact]
    public async Task TheRegistrarCannotSignOffTheirOwn()
    {
        var options = await SeededAsync();
        var draft = await CreateAsync(options, Data());
        await TransitionAsync(options, draft.Id, "submit", TraineeId);

        var attempt = () => TransitionAsync(options, draft.Id, "sign_off", TraineeId, patch: """{ "mentor_comments": "Mine." }""");

        await attempt.Should().ThrowAsync<Exception>();
    }

    [Fact]
    public async Task ItIsSubmittedOnlyWhole_ButTheMentorsCommentsAreNotAskedOfTheRegistrar()
    {
        var options = await SeededAsync();
        var partial = System.Text.Json.Nodes.JsonNode.Parse(Data())!.AsObject();
        partial.Remove("learning_plan");

        var draft = await CreateAsync(options, partial.ToJsonString());
        var submit = () => TransitionAsync(options, draft.Id, "submit", TraineeId);

        var message = (await submit.Should().ThrowAsync<InvalidOperationException>()).Which.Message;
        message.Should().Contain("Learning plan: A value is required.");
        message.Should().NotContain("Mentor's comments");
    }

    [Fact]
    public async Task TheMentorMustBeAnAssessor()
    {
        var options = await SeededAsync();

        var attempt = () => CreateAsync(options, Data(mentor: OtherTraineeId));

        await attempt.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task SixMonthsThatHaveNotEnded_AreRefused()
    {
        var options = await SeededAsync();

        var attempt = () => CreateAsync(options, Data(periodFrom: "2099-01-01", periodTo: "2099-06-30"));

        await attempt.Should().ThrowAsync<InvalidOperationException>();
    }

    /// <summary>One every six months is what the College asks; a second for the same six months is not refused.</summary>
    [Fact]
    public async Task ASecondForTheSameSixMonths_IsNotRefused()
    {
        var options = await SeededAsync();

        await CreateAsync(options, Data());
        var second = await CreateAsync(options, Data());

        second.CurrentState.Should().Be("draft");
    }

    /// <summary>
    /// A known limit (CUSTOMIZATION.md): the DSL has no cross-field rule, so six months whose first day is after their
    /// last are not refused. The fields' help says which way round they go. Pinned so that a rule added later changes
    /// this test deliberately.
    /// </summary>
    [Fact]
    public async Task APeriodWhoseFirstDayIsAfterItsLast_IsNotRefused_AKnownLimit()
    {
        var options = await SeededAsync();

        var draft = await CreateAsync(options, Data(periodFrom: "2026-06-30", periodTo: "2026-01-12"));

        (await TransitionAsync(options, draft.Id, "submit", TraineeId)).CurrentState.Should().Be("submitted");
    }

    private static string Data(string mentor = MentorId, string periodFrom = "2026-01-12", string periodTo = "2026-06-30") => $$"""
        {
          "mentor_user_id": "{{mentor}}",
          "period_from": "{{periodFrom}}",
          "period_to": "{{periodTo}}",
          "milestones_reflection": "Entrusted at 3b on PAED-001 and PAED-008; PAED-004 still needs direct supervision at night.",
          "learning_plan": "Two neonatal resuscitations a month with a DOPS for each, and a CBD on fluid management."
        }
        """;

    private static async Task<ActivityDto> CreateAsync(DbContextOptions<ApplicationDbContext> options, string dataJson)
    {
        await using var db = new ApplicationDbContext(options);
        return await Service(db).CreateDraftAsync(new CreateActivityInput(1, TraineeId, TraineeId, dataJson, Principal(TraineeId)));
    }

    private static async Task<ActivityDto> TransitionAsync(
        DbContextOptions<ApplicationDbContext> options,
        int activityId,
        string transitionKey,
        string actorUserId,
        string? patch = null,
        string? note = null)
    {
        await using var db = new ApplicationDbContext(options);
        return await Service(db).TransitionAsync(new TransitionActivityInput(
            activityId, transitionKey, actorUserId, Principal(actorUserId), patch, note));
    }

    private static async Task<DbContextOptions<ApplicationDbContext>> SeededAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var db = new ApplicationDbContext(options);

        NomineeSeed.AddUser(db, TraineeId, InstitutionId, WombatRoles.Trainee);
        NomineeSeed.AddUser(db, MentorId, InstitutionId, WombatRoles.Assessor);
        NomineeSeed.AddUser(db, OtherTraineeId, InstitutionId, WombatRoles.Trainee);
        db.Set<TraineeProfile>().Add(new TraineeProfile
        {
            Id = 1,
            UserId = TraineeId,
            InstitutionId = InstitutionId,
            CurriculumId = CurriculumId,
            ProgrammeStartDate = ProgrammeStart,
            ExpectedCompletionDate = ProgrammeStart.AddYears(4),
            IsActive = true
        });

        static string Read(string file)
            => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Activities", "Seeds", "self_assessment_cpsa", file));
        var schemaJson = Read("schema.json");
        var workflowJson = Read("workflow.json");
        var creditJson = Read("credit.json");

        var type = new ActivityType
        {
            Id = 1,
            Key = "self_assessment_cpsa",
            Name = "Self-Assessment and Learning Plan (Paediatrics)",
            Scope = ActivityScope.Global,
            Version = 1,
            WbaToolKey = "self_assessment",
            SchemaJson = schemaJson,
            WorkflowJson = workflowJson,
            CreditRulesJson = creditJson,
            DisplayFieldsJson = "[]",
            OwnerUserId = "system",
            CreatedOn = DateTime.UtcNow
        };
        type.Versions.Add(new ActivityTypeVersion
        {
            WbaToolKey = "self_assessment",
            ActivityTypeId = 1,
            Version = 1,
            SchemaJson = schemaJson,
            WorkflowJson = workflowJson,
            CreditRulesJson = creditJson,
            DisplayFieldsJson = "[]",
            PublishedByUserId = "system",
            PublishedOn = DateTime.UtcNow
        });
        db.ActivityTypes.Add(type);

        await db.SaveChangesAsync();
        return options;
    }

    private static ActivityService Service(ApplicationDbContext db)
        => new(db, new SchemaValidator(), new WorkflowEvaluator(), new CreditApplier(db), new FieldPermissionEvaluator());

    private static ClaimsPrincipal Principal(string userId)
        => new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId)], "test"));
}
