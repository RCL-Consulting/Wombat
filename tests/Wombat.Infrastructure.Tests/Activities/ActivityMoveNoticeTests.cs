using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities;
using Wombat.Domain.Curricula;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Infrastructure.Tests.Activities;

/// <summary>
/// T320's Verification, D58 with flow 19 Q16 and P2, driven through the real <see cref="ActivityService" /> with a recording
/// sender behind <see cref="AccountNotices" />: whom a move and a create mail, that each mail is sent after the save, and
/// that nothing a mail needs can refuse or fail a move.
/// </summary>
/// <remarks>
/// Each call runs on its own context over one InMemory store, as each request does. The recording sender opens another
/// context when it is handed a mail and reads the activity as stored: what it finds is what the move committed.
/// </remarks>
public sealed partial class ActivityMoveNoticeTests
{
    private const string Trainee = "trainee-1";
    private const string Assessor = "assessor-1";
    private const string OtherAssessor = "assessor-2";
    private const string Coordinator = "coordinator-1";
    private const string SpecialityAdmin = "speciality-admin-1";
    private const string NotAnAssessor = "trainee-2";
    private const int InstitutionId = 10;
    private const int CurriculumId = 3000;

    private const int CpsaMiniCex = 1;
    private const int GenericMiniCex = 2;
    private const int TeachingSession = 3;
    private const int Reflection = 4;

    private const int Paed001 = 5001;
    private const int ForbiddingEpa = 5005;

    private const string Note = "The history was thin and the plan left out safety-netting.";

    private static readonly DateTimeOffset Now = new(2026, 11, 12, 3, 5, 0, TimeSpan.Zero);

    // ─── T320: submit, complete, decline, cancel, a role ─────────────────────

    [Fact]
    public async Task Submitting_MailsTheNamedAssessorExactlyOnce_AfterTheSave()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.DraftAsync(CpsaMiniCex, CpsaRequest());

        await fixture.MoveAsync(id, "submit", Trainee);

        var mail = fixture.Sent.Should().ContainSingle().Which;
        mail.Message.To.Should().Be($"{Assessor}@mail.test");
        mail.Message.Subject.Should().Be("Anele Dlamini asks you: Mini-CEX (Paediatrics) · PAED-001");
        mail.StoredState.Should().Be("requested", "the mail is handed over only once the move has committed");
        mail.Message.TextBody.Should().Contain(
            "Anele Dlamini submitted a Mini-CEX (Paediatrics) on 2026-11-12 at 05:05 SAST and named you. It is now Requested, in your Activity inbox.")
            .And.Contain("\nYour moves on it: Complete or Decline.\n")
            .And.Contain("\nEPA: PAED-001 — Providing paediatric emergency care to children\nDate observed: 2026-11-02\n")
            .And.Contain("https://wombat.test/activities/" + id);
        MailAssert.Shell(mail.Message);
        MailAssert.LinksAbsolute(mail.Message, "https://wombat.test");
    }

    [Fact]
    public async Task Completing_MailsTheSubjectOnce()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.RequestedAsync();

        await fixture.MoveAsync(id, "complete", Assessor, Assessment());

        var mail = fixture.Sent.Should().ContainSingle().Which;
        mail.Message.To.Should().Be($"{Trainee}@mail.test");
        mail.Message.Subject.Should().Be("Your Mini-CEX (Paediatrics) · PAED-001 moved to Completed");
        mail.StoredState.Should().Be("completed");
        mail.Message.TextBody.Should().Contain("David Naidoo chose Complete on 2026-11-12 at 05:05 SAST: Requested → Completed.")
            .And.Contain("\nRead it on its page.\n")
            .And.NotContain("on it:", "a completed Mini-CEX leaves its subject no move");
    }

    [Fact]
    public async Task Declining_MailsTheSubjectOnce_AndTheMailHoldsNoPartOfTheNote()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.RequestedAsync();

        await fixture.MoveAsync(id, "decline", Assessor, note: Note);

        var mail = fixture.Sent.Should().ContainSingle().Which;
        mail.Message.To.Should().Be($"{Trainee}@mail.test");
        mail.Message.Subject.Should().Be("Your Mini-CEX (Paediatrics) · PAED-001 moved to Declined");
        mail.Message.TextBody.Should().Contain("\nDavid Naidoo left a note: read it on its page.\n");
        MailAssert.HoldsNone(mail.Message, Note, "safety-netting", "history was thin");
    }

    [Fact]
    public async Task TheSubjectsCancel_MailsNobody()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.RequestedAsync();

        await fixture.MoveAsync(id, "cancel", Trainee);

        fixture.Sent.Should().BeEmpty("Cancelled awaits nobody and the subject made the move (K25's known gap)");
        (await fixture.StoredAsync(id)).CurrentState.Should().Be("cancelled");
    }

    [Fact]
    public async Task ARoleActor_IsNeverMailed()
    {
        // teaching_session's submit hands it to role:SpecialityAdmin+scope:speciality: a role is many people.
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.DraftAsync(TeachingSession, TeachingSessionData());

        await fixture.MoveAsync(id, "submit", Trainee);

        (await fixture.StoredAsync(id)).CurrentState.Should().Be("submitted");
        fixture.Sent.Should().BeEmpty();
    }

    [Fact]
    public async Task TheAssessorsOwnAccept_MailsOnlyTheSubject_WithTheirOneMove()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.CreateAsync(GenericMiniCex, GenericRequest());
        fixture.Sent.Clear();

        await fixture.MoveAsync(id, "accept", Assessor);

        var mail = fixture.Sent.Should().ContainSingle().Which;
        mail.Message.To.Should().Be($"{Trainee}@mail.test");
        mail.Message.Subject.Should().Be("Your Mini-CEX · PAED-001 moved to Accepted");
        mail.Message.TextBody.Should().Contain("\nYour move on it: Cancel.\n");
    }

    [Fact]
    public async Task ACreatorsSubmitForAnother_MailsTheNomineeAndTheSubject_EachOnce()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.DraftAsync(CpsaMiniCex, CpsaRequest(), createdBy: Coordinator);

        await fixture.MoveAsync(id, "submit", Coordinator);

        fixture.Sent.Select(sent => sent.Message.To).Should().Equal($"{Assessor}@mail.test", $"{Trainee}@mail.test");
        fixture.Sent[0].Message.Subject.Should().Be("Pieter Smit asks you: Mini-CEX (Paediatrics) · PAED-001");
        fixture.Sent[1].Message.Subject.Should().Be("Your Mini-CEX (Paediatrics) · PAED-001 moved to Requested");
        fixture.Sent[1].Message.TextBody.Should().Contain("\nYour move on it: Cancel.\n");
    }

    [Fact]
    public async Task TheNominee_IsReadFromTheSubmitsOwnPatch()
    {
        // The stored draft names nobody; the submit's patch names the assessor (K3: the merged data, never the stored).
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.DraftAsync(CpsaMiniCex, CpsaRequest(assessor: null));

        await fixture.MoveAsync(id, "submit", Trainee, $$"""{ "assessor_user_id": "{{OtherAssessor}}" }""");

        fixture.Sent.Should().ContainSingle().Which.Message.To.Should().Be($"{OtherAssessor}@mail.test");
    }

    [Fact]
    public async Task AReflectionsReturn_MailsTheSubject_WithTheirMovesInDraft()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.DraftAsync(Reflection, ReflectionData());
        await fixture.MoveAsync(id, "submit", Trainee);
        fixture.Sent.Should().ContainSingle().Which.Message.To.Should().Be($"{Assessor}@mail.test");
        fixture.Sent.Clear();

        await fixture.MoveAsync(id, "return", Assessor, note: Note);

        var mail = fixture.Sent.Should().ContainSingle().Which.Message;
        mail.To.Should().Be($"{Trainee}@mail.test");
        mail.Subject.Should().Be("Your Reflective Exercise (Paediatrics) · PAED-001 moved to Draft");
        mail.TextBody.Should().Contain("David Naidoo chose Return on 2026-11-12 at 05:05 SAST: Awaiting discussion → Draft.")
            .And.Contain("\nYour moves on it: Submit or Cancel.\n")
            .And.Contain("\nDate of the case or incident: 2026-11-02\n");
        MailAssert.HoldsNone(mail, Note);
    }

    // ─── refusals mail nobody ────────────────────────────────────────────────

    [Fact]
    public async Task AMoveTheToolGateRefuses_MailsNobody()
    {
        // The submit's own patch moves the EPA to one whose item forbids a Mini-CEX (T122).
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.DraftAsync(CpsaMiniCex, CpsaRequest());

        await fixture.RefusedAsync(id, "submit", Trainee, $$"""{ "epa_id": {{ForbiddingEpa}} }""");

        fixture.Sent.Should().BeEmpty();
    }

    [Fact]
    public async Task ACreateBornRequestedThatTheToolGateRefuses_MailsNobody_AndLeavesNoRow()
    {
        var fixture = await Fixture.CreateAsync();

        var create = () => fixture.CreateAsync(GenericMiniCex, GenericRequest(epa: ForbiddingEpa));

        await create.Should().ThrowAsync<InvalidOperationException>();
        fixture.Sent.Should().BeEmpty();
        await using var db = fixture.Db();
        (await db.Activities.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task AMoveTheNomineeGateRefuses_MailsNobody()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.DraftAsync(CpsaMiniCex, CpsaRequest(assessor: null));

        await fixture.RefusedAsync(id, "submit", Trainee, $$"""{ "assessor_user_id": "{{NotAnAssessor}}" }""");

        fixture.Sent.Should().BeEmpty();
    }

    [Fact]
    public async Task AMoveTheEncounterDateGateRefuses_MailsNobody()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.DraftAsync(CpsaMiniCex, CpsaRequest());

        await fixture.RefusedAsync(id, "submit", Trainee, """{ "observed_on": "2026-11-20" }""");

        fixture.Sent.Should().BeEmpty();
    }

    [Fact]
    public async Task AMoveTheEvaluatorRefuses_MailsNobody()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.RequestedAsync();

        await fixture.RefusedAsync(id, "complete", OtherAssessor, Assessment());

        fixture.Sent.Should().BeEmpty();
    }

    [Fact]
    public async Task ADeclineWithNoNote_IsRefused_AndMailsNobody()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.RequestedAsync();

        await fixture.RefusedAsync(id, "decline", Assessor);

        fixture.Sent.Should().BeEmpty();
    }

    // ─── the move stands ─────────────────────────────────────────────────────

    [Fact]
    public async Task ADeactivatedNominee_IsSkipped_AndTheMoveStands()
    {
        var fixture = await Fixture.CreateAsync(deactivated: Assessor);
        var id = await fixture.DraftAsync(CpsaMiniCex, CpsaRequest());

        await fixture.MoveAsync(id, "submit", Trainee);

        fixture.Sent.Should().BeEmpty();
        (await fixture.StoredAsync(id)).CurrentState.Should().Be("requested");
    }

    [Fact]
    public async Task AThrowingSender_DoesNotFailTheMove()
    {
        var fixture = await Fixture.CreateAsync(failSends: true);
        var id = await fixture.DraftAsync(CpsaMiniCex, CpsaRequest());

        var moved = await fixture.MoveAsync(id, "submit", Trainee);

        moved.CurrentState.Should().Be("requested");
        (await fixture.StoredAsync(id)).CurrentState.Should().Be("requested");
        fixture.Attempts.Should().Be(1, "the send was tried, failed, and was logged by the notice");
    }

    // ─── a create (Q16, P2) ──────────────────────────────────────────────────

    [Fact]
    public async Task ACreateBornRequested_MailsTheAssessorOnce()
    {
        var fixture = await Fixture.CreateAsync();

        var id = await fixture.CreateAsync(GenericMiniCex, GenericRequest());

        var mail = fixture.Sent.Should().ContainSingle().Which;
        mail.Message.To.Should().Be($"{Assessor}@mail.test");
        mail.StoredState.Should().Be("requested", "the create's mail is handed over after its save");
        mail.Message.Subject.Should().Be("Anele Dlamini asks you: Mini-CEX · PAED-001");
        mail.Message.TextBody.Should().Contain(
            "Anele Dlamini filed a Mini-CEX on 2026-11-12 at 05:05 SAST and named you. It is now Requested, in your Activity inbox.")
            .And.Contain("\nYour moves on it: Accept, Decline or Cancel.\n")
            .And.Contain("/activities/" + id);
    }

    [Fact]
    public async Task ACreateByAnotherForTheSubject_MailsOnlyTheNominee()
    {
        // P2: a create is not a move; the registrar finds it in My activities.
        var fixture = await Fixture.CreateAsync();

        await fixture.CreateAsync(GenericMiniCex, GenericRequest(), createdBy: Coordinator);

        fixture.Sent.Should().ContainSingle().Which.Message.To.Should().Be($"{Assessor}@mail.test");
    }

    [Fact]
    public async Task ADraftBornCreate_MailsNobody()
    {
        var fixture = await Fixture.CreateAsync();

        await fixture.CreateAsync(CpsaMiniCex, CpsaRequest());

        fixture.Sent.Should().BeEmpty();
    }

    // ─── silent paths ────────────────────────────────────────────────────────

    [Fact]
    public async Task SavingADraft_MailsNobody()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.DraftAsync(CpsaMiniCex, CpsaRequest(assessor: null));

        await using var db = fixture.Db();
        await fixture.Service(db).SaveDraftAsync(new SaveActivityDraftInput(
            id, Trainee, Principal(Trainee), $$"""{ "assessor_user_id": "{{Assessor}}" }"""));

        fixture.Sent.Should().BeEmpty("a save is not a move");
    }

    [Fact]
    public async Task TheStagedSystemPath_MailsNobody()
    {
        // The MSF release's system writes: the release's own mail tells the trainee; D58 names no other.
        var fixture = await Fixture.CreateAsync();

        await using var db = fixture.Db();
        var staged = await fixture.Service(db).StageCompletedAsync(new RecordCompletedActivitiesInput(
            "msf_cpsa",
            Trainee,
            Coordinator,
            "record",
            [$$"""{ "epa_id": {{Paed001}}, "campaign_id": 7, "observed_on": "2026-11-02", "respondent_count": 4 }"""],
            Principal(Coordinator, WombatRoles.Coordinator)));
        await db.SaveChangesAsync();

        staged.Should().Be(1);
        fixture.Sent.Should().BeEmpty();
    }

    // ─── the pinned version ──────────────────────────────────────────────────

    [Fact]
    public async Task YourMoves_AndTheLabels_AreThePinnedVersions()
    {
        var fixture = await Fixture.CreateAsync();
        var id = await fixture.DraftAsync(CpsaMiniCex, CpsaRequest());
        await fixture.PublishVersion2Async();

        await fixture.MoveAsync(id, "submit", Trainee);

        var text = fixture.Sent.Should().ContainSingle().Which.Message.TextBody;
        text.Should().Contain("It is now Requested, in your Activity inbox.")
            .And.Contain("\nYour moves on it: Complete or Decline.\n")
            .And.NotContain("Awaiting the assessor").And.NotContain("Finish");
    }

    // ─── the data ────────────────────────────────────────────────────────────

    private static string CpsaRequest(int epa = Paed001, string? assessor = Assessor) => $$"""
        {
          "epa_id": {{epa}},
          {{(assessor is null ? string.Empty : $"\"assessor_user_id\": \"{assessor}\",")}}
          "observed_on": "2026-11-02",
          "setting": "ward",
          "presenting_problem": "Bronchiolitis",
          "complexity": "moderate"
        }
        """;

    private static string GenericRequest(int epa = Paed001) => $$"""
        {
          "epa_id": {{epa}},
          "assessor_user_id": "{{Assessor}}",
          "observed_on": "2026-11-02",
          "setting": "ward",
          "presenting_complaint": "Bronchiolitis",
          "complexity": "moderate"
        }
        """;

    private static string ReflectionData() => $$"""
        {
          "epa_id": {{Paed001}},
          "assessor_user_id": "{{Assessor}}",
          "observed_on": "2026-11-02",
          "prompt": "challenging_case",
          "what_happened": "A child deteriorated.",
          "analysis": "Escalation was late.",
          "learning": "Escalate earlier.",
          "action_plan": "Use the early-warning chart."
        }
        """;

    private static string TeachingSessionData() => """
        {
          "topic": "Bronchiolitis",
          "observed_on": "2026-11-02",
          "audience_type": "students",
          "audience_count": 12,
          "duration_minutes": 45,
          "format": "bedside",
          "self_evaluation": "It went well."
        }
        """;

    private static string Assessment() => """
        { "overall_level": 3, "strengths": "Clear.", "improvements": "Earlier escalation.", "plan": "Repeat." }
        """;

    private static ClaimsPrincipal Principal(string userId, params string[] roles)
        => new(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, userId), .. roles.Select(role => new Claim(ClaimTypes.Role, role))],
            "test"));

    private sealed record SentMail(EmailMessage Message, string? StoredState);

    private sealed class Fixture
    {
        private readonly DbContextOptions<ApplicationDbContext> _options;
        private readonly AccountNotices _notices;
        private readonly RecordingSender _sender;

        private Fixture(DbContextOptions<ApplicationDbContext> options, FakeUserDirectory directory, bool failSends)
        {
            _options = options;
            _sender = new RecordingSender(options, failSends);
            _notices = new AccountNotices(
                directory,
                _sender,
                Options.Create(new WombatOptions { BaseUrl = "https://wombat.test" }),
                NullLogger<AccountNotices>.Instance);
        }

        public List<SentMail> Sent => _sender.Sent;

        public int Attempts => _sender.Attempts;

        public static async Task<Fixture> CreateAsync(string? deactivated = null, bool failSends = false)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var people = new (string Id, string First, string Last, string[] Roles)[]
            {
                (Trainee, "Anele", "Dlamini", [WombatRoles.Trainee]),
                (Assessor, "David", "Naidoo", [WombatRoles.Assessor]),
                (OtherAssessor, "Fatima", "Khumalo", [WombatRoles.Assessor]),
                (Coordinator, "Pieter", "Smit", [WombatRoles.Coordinator]),
                (SpecialityAdmin, "Sarah", "Botha", [WombatRoles.SpecialityAdmin]),
                (NotAnAssessor, "Sipho", "Ndlovu", [WombatRoles.Trainee])
            };

            var directory = new FakeUserDirectory();
            await using (var db = new ApplicationDbContext(options))
            {
                foreach (var person in people)
                {
                    var user = NomineeSeed.AddUser(db, person.Id, InstitutionId, person.Roles);
                    user.FirstName = person.First;
                    user.LastName = person.Last;
                    directory.With(new UserIdentityDetails(
                        person.Id, $"{person.Id}@mail.test", person.First, person.Last, InstitutionId, [], [], person.Roles,
                        IsDeactivated: person.Id == deactivated));
                }

                db.WbaTools.AddRange(new WbaTool { Key = "mini_cex", Name = "Mini-CEX" }, new WbaTool { Key = "cbd", Name = "CBD" });
                db.Epas.AddRange(
                    new Epa { Id = Paed001, SubSpecialityId = 1, Code = "PAED-001", Title = "Providing paediatric emergency care to children" },
                    new Epa { Id = ForbiddingEpa, SubSpecialityId = 1, Code = "PAED-005", Title = "Providing neonatal care" });
                // PAED-005's item on the trainee's curriculum permits CBD only, so it forbids a Mini-CEX (T122).
                db.CurriculumItems.Add(new CurriculumItem
                {
                    Id = 4005,
                    CurriculumId = CurriculumId,
                    EpaId = ForbiddingEpa,
                    RequiredCount = 3,
                    QuotaPeriod = QuotaPeriod.Semester,
                    MinimumLevelOrder = 3,
                    WindowMonths = 12,
                    PermittedToolsJson = """["cbd"]"""
                });
                NomineeSeed.AddCurrentProgramme(db, Trainee, InstitutionId, CurriculumId, new DateOnly(2025, 1, 6));

                db.ActivityTypes.AddRange(
                    Type(CpsaMiniCex, "mini_cex_cpsa", "Mini-CEX (Paediatrics)", "mini_cex"),
                    Type(GenericMiniCex, "mini_cex", "Mini-CEX", "mini_cex"),
                    Type(TeachingSession, "teaching_session", "Teaching Session", null),
                    Type(Reflection, "reflective_exercise_cpsa", "Reflective Exercise (Paediatrics)", null),
                    Type(5, "msf_cpsa", "Multi-Source Feedback", null));

                await db.SaveChangesAsync();
            }

            return new Fixture(options, directory, failSends);
        }

        public ApplicationDbContext Db() => new(_options);

        public ActivityService Service(ApplicationDbContext db)
            => new(
                db,
                new SchemaValidator(),
                new WorkflowEvaluator(),
                new CreditApplier(db),
                new FieldPermissionEvaluator(),
                new FixedClock(Now),
                notices: _notices);

        /// <summary>A create, as the page's: the subject files it unless <paramref name="createdBy" /> says otherwise.</summary>
        public async Task<int> CreateAsync(int typeId, string data, string createdBy = Trainee)
        {
            await using var db = Db();
            var principal = createdBy == Coordinator ? Principal(Coordinator, WombatRoles.Coordinator) : Principal(createdBy);
            return (await Service(db).CreateDraftAsync(new CreateActivityInput(typeId, Trainee, createdBy, data, principal))).Id;
        }

        /// <summary>A draft-born create: nothing is mailed, so <see cref="Sent" /> is asserted empty to keep each test honest.</summary>
        public async Task<int> DraftAsync(int typeId, string data, string createdBy = Trainee)
        {
            var id = await CreateAsync(typeId, data, createdBy);
            Sent.Should().BeEmpty("a draft-born create awaits nobody");
            return id;
        }

        /// <summary>A CPSA Mini-CEX submitted to the assessor, its request mail cleared.</summary>
        public async Task<int> RequestedAsync()
        {
            var id = await DraftAsync(CpsaMiniCex, CpsaRequest());
            await MoveAsync(id, "submit", Trainee);
            Sent.Clear();
            return id;
        }

        public async Task<ActivityDto> MoveAsync(int id, string move, string actor, string? patch = null, string? note = null)
        {
            await using var db = Db();
            return await Service(db).TransitionAsync(new TransitionActivityInput(
                id, move, actor, actor == Coordinator ? Principal(Coordinator, WombatRoles.Coordinator) : Principal(actor), patch, note));
        }

        public async Task RefusedAsync(int id, string move, string actor, string? patch = null, string? note = null)
        {
            var before = (await StoredAsync(id)).CurrentState;
            var attempt = () => MoveAsync(id, move, actor, patch, note);

            await attempt.Should().ThrowAsync<InvalidOperationException>();
            (await StoredAsync(id)).CurrentState.Should().Be(before);
        }

        public async Task<Activity> StoredAsync(int id)
        {
            await using var db = Db();
            return await db.Activities.AsNoTracking().SingleAsync(activity => activity.Id == id);
        }

        /// <summary>
        /// A second published version of the CPSA Mini-CEX that relabels Requested and renames complete: an activity pinned
        /// to version 1 is mailed in version 1's words.
        /// </summary>
        public async Task PublishVersion2Async()
        {
            await using var db = Db();
            var type = await db.ActivityTypes.Include(entity => entity.Versions).SingleAsync(entity => entity.Id == CpsaMiniCex);
            var workflow = type.WorkflowJson!
                .Replace("\"label\": \"Requested\"", "\"label\": \"Awaiting the assessor\"", StringComparison.Ordinal)
                .Replace("\"key\": \"complete\"", "\"key\": \"finish\"", StringComparison.Ordinal);
            workflow.Should().NotBe(type.WorkflowJson, "guard: version 2 must differ");
            type.WorkflowJson = workflow;
            type.Version = 2;
            type.Versions.Add(new ActivityTypeVersion
            {
                ActivityTypeId = CpsaMiniCex,
                Version = 2,
                SchemaJson = type.SchemaJson!,
                WorkflowJson = workflow,
                CreditRulesJson = type.CreditRulesJson!,
                DisplayFieldsJson = "[]",
                PublishedByUserId = "system",
                PublishedOn = Now.UtcDateTime
            });
            await db.SaveChangesAsync();
        }

        private static ActivityType Type(int id, string seed, string name, string? wbaToolKey)
        {
            var type = new ActivityType
            {
                Id = id,
                Key = seed,
                Name = name,
                Scope = ActivityScope.Global,
                Version = 1,
                WbaToolKey = wbaToolKey,
                SchemaJson = ReadSeed(seed, "schema.json"),
                WorkflowJson = ReadSeed(seed, "workflow.json"),
                CreditRulesJson = ReadSeed(seed, "credit.json"),
                DisplayFieldsJson = "[]",
                OwnerUserId = "system",
                CreatedOn = Now.UtcDateTime
            };
            type.Versions.Add(new ActivityTypeVersion
            {
                WbaToolKey = wbaToolKey,
                ActivityTypeId = id,
                Version = 1,
                SchemaJson = type.SchemaJson,
                WorkflowJson = type.WorkflowJson,
                CreditRulesJson = type.CreditRulesJson,
                DisplayFieldsJson = "[]",
                PublishedByUserId = "system",
                PublishedOn = Now.UtcDateTime
            });
            return type;
        }

        private static string ReadSeed(string folder, string file)
            => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Activities", "Seeds", folder, file));
    }

    /// <summary>
    /// Records each mail with the state the activity it links to has in the store when the mail is handed over, read on a
    /// context of its own; or throws for every send.
    /// </summary>
    private sealed class RecordingSender(DbContextOptions<ApplicationDbContext> options, bool fail) : IEmailSender
    {
        public List<SentMail> Sent { get; } = [];

        public int Attempts { get; private set; }

        public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            Attempts++;
            if (fail)
            {
                throw new InvalidOperationException("The mail server refused the connection.");
            }

            var link = System.Text.RegularExpressions.Regex.Match(message.TextBody, @"/activities/(\d+)");
            string? state = null;
            if (link.Success)
            {
                await using var db = new ApplicationDbContext(options);
                state = await db.Activities.AsNoTracking()
                    .Where(activity => activity.Id == int.Parse(link.Groups[1].Value))
                    .Select(activity => activity.CurrentState)
                    .SingleOrDefaultAsync(cancellationToken);
            }

            Sent.Add(new SentMail(message, state));
        }
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
