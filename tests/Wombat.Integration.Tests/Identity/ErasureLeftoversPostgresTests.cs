using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.Activities;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.DataRights;
using Wombat.Application.Features.DataRights.Commands;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.DataRights;
using Wombat.Domain.Identity;
using Wombat.Domain.Invitations;
using Wombat.Domain.MultiSourceFeedback;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.DataRights;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Integration.Tests.Identity;

/// <summary>
/// T276 on a real PostgreSQL server, through the real approval handler and the real <see cref="ErasureExecutor" />: after
/// an erasure no in-flight activity about the person can credit the pseudonym (one whose workflow offers its author a
/// withdrawal is withdrawn with the erasure's words; any other is refused every move), no nominee field holds the person's
/// id, in an activity's data or its history, and no invitation holds their address, as a respondent on someone else's
/// campaign or as the address an account invitation was sent to. And the erasure's hold on the person's account row
/// makes a write about them that takes the shared hold wait for it.
/// </summary>
/// <remarks>
/// Isolated as <c>ErasureEndsOpenRecordsPostgresTests</c> is: a migrated, demo-seeded schema of its own, dropped in a
/// finally and again on dispose. The demo seed gives the generic <c>mini_cex</c> (born <c>requested</c>, whose subject may
/// <c>cancel</c>) and <c>qi_project</c> (whose <c>submitted</c> state only a reviewer can leave, for credit).
/// </remarks>
public sealed class ErasureLeftoversPostgresTests : IAsyncLifetime
{
    private const string ErasedUserId = "trainee-t276-erased";
    private const string ControlUserId = "trainee-t276-control";
    private const string AssessorUserId = "assessor-t276";
    private const string CoordinatorUserId = "coordinator-t276";
    private const string Salt = "salt-for-tests";

    private static readonly DateTime ErasedAt = new(2026, 11, 30, 9, 0, 0, DateTimeKind.Utc);

    private readonly TestSchemas _schemas = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => _schemas.DropAllAsync();

    [Fact]
    public async Task OnPostgres_AfterErasure_NoInFlightActivityCanCredit_NoNomineeFieldHoldsTheId_AndNoInvitationTheAddress()
    {
        try
        {
            var (root, _) = await MigratedAndSeededServicesAsync();
            await using var services = root;
            var seeded = await ArrangeAsync(services);

            ApproveDataRightsResult result;
            await using (var act = services.CreateAsyncScope())
            {
                result = await Approver(act.ServiceProvider).Handle(
                    new ApproveDataRightsRequestCommand(seeded.RequestId, "Erased at the trainee's request.", Coordinator(seeded.HostId)),
                    CancellationToken.None);
            }

            await using var read = services.CreateAsyncScope();
            var db = read.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var pseudonym = (await db.DataRightsErasureRecords.SingleAsync(record => record.UserId == ErasedUserId)).Pseudonym;

            // T413: the result counts the activities it withdrew: the in-flight Mini-CEX alone (the submitted QI project
            // has no withdrawal to take, and the completed Mini-CEX is settled).
            result.Erasure!.ActivitiesWithdrawn.Should().Be(1);

            // In flight with a withdrawal its author may take: withdrawn, by whoever approved the erasure, in its words.
            var miniCex = await db.Activities.Include(activity => activity.Transitions).SingleAsync(activity => activity.Id == seeded.InFlightMiniCexId);
            miniCex.SubjectUserId.Should().Be(pseudonym);
            miniCex.CurrentState.Should().Be("cancelled", "the subject's own withdrawal, never the assessor's decline");
            var withdrawal = miniCex.Transitions.OrderBy(transition => transition.Id).Last();
            withdrawal.TransitionKey.Should().Be("cancel");
            withdrawal.ActorUserId.Should().Be(CoordinatorUserId);
            withdrawal.Note.Should().Be("Erased with the person's data on 2026-11-30.");

            // Settled before the erasure: kept as it was.
            (await db.Activities.SingleAsync(activity => activity.Id == seeded.CompletedMiniCexId)).CurrentState.Should().Be("completed");

            // In flight with no withdrawal: left where it was, and no move or save on it is taken, so it never credits.
            (await db.Activities.SingleAsync(activity => activity.Id == seeded.SubmittedQiProjectId)).CurrentState.Should().Be("submitted");
            var review = () => Service(db).TransitionAsync(new TransitionActivityInput(
                seeded.SubmittedQiProjectId, "review", AssessorUserId, Principal(AssessorUserId), null, null));
            (await review.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Be(ActivityFilingRules.SubjectErased);
            db.ChangeTracker.Clear();
            (await db.Activities.SingleAsync(activity => activity.Id == seeded.SubmittedQiProjectId)).CurrentState.Should().Be("submitted");
            (await db.ActivityTransitions.CountAsync(transition => transition.ActivityId == seeded.SubmittedQiProjectId && transition.CreditedItemCount != null))
                .Should().Be(0);

            // Nominee ids: the control trainee's Mini-CEX that named the erased person as its assessor names the pseudonym,
            // in its data and in every history row's snapshot. Read as parsed JSON, never compared as raw text.
            var asAssessor = await db.Activities.Include(activity => activity.Transitions).SingleAsync(activity => activity.Id == seeded.NamedAsAssessorId);
            Value(asAssessor.DataJson, "assessor_user_id").Should().Be(pseudonym);
            asAssessor.Transitions.Where(transition => !Workflow.IsDraftSave(transition.TransitionKey)).Should().NotBeEmpty()
                .And.OnlyContain(transition => Value(transition.SnapshotJson, "assessor_user_id") == pseudonym);
            Value(asAssessor.Transitions.Single(transition => Workflow.IsDraftSave(transition.TransitionKey)).DroppedJson!, "assessor_user_id")
                .Should().Be(pseudonym, "a draft save's dropped nominee is renamed too (T425)");
            Value(asAssessor.DataJson, "presenting_complaint").Should().Be(ErasedUserId, "a free-text value is not a nominee's, and is left as written");
            (await db.Activities.SingleAsync(activity => activity.Id == seeded.ControlAssessedId)).DataJson
                .Should().Contain(AssessorUserId, "nobody else's nominee is touched");

            // The erased person as a respondent on another's open campaign: no address left; the control respondent's kept.
            var invitations = await db.MsfInvitations.Where(invitation => invitation.CampaignId == seeded.ControlCampaignId)
                .OrderBy(invitation => invitation.Id).ToListAsync();
            invitations[0].RespondentEmail.Should().BeNull();
            invitations[0].AnonymizedOn.Should().Be(ErasedAt);
            invitations[1].RespondentEmail.Should().Be("nurse-t276@host.test");
            (await db.MsfInvitations.AnyAsync(invitation => invitation.RespondentEmail != null &&
                                                           invitation.RespondentEmail.ToLower() == $"{ErasedUserId}@test.local"))
                .Should().BeFalse();

            // The account invitations sent to the address carry the pseudonym; the one not yet used is revoked.
            var unused = await db.Invitations.SingleAsync(invitation => invitation.Id == seeded.UnusedInvitationId);
            unused.Email.Should().Be(pseudonym);
            unused.RevokedOn.Should().Be(ErasedAt);
            var used = await db.Invitations.SingleAsync(invitation => invitation.Id == seeded.UsedInvitationId);
            used.Email.Should().Be(pseudonym);
            used.RevokedOn.Should().BeNull("a used invitation is a record of the onboarding, not a way in");
            (await db.Invitations.AnyAsync(invitation => invitation.Email.ToLower() == $"{ErasedUserId}@test.local")).Should().BeFalse();
            (await db.Invitations.SingleAsync(invitation => invitation.Id == seeded.ControlInvitationId)).Email
                .Should().Be("someone-else@host.test");
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>
    /// The lock (T276): while an erasure holds the person's account row, a write about them that takes the shared hold
    /// (scheduling, campaign creation) waits, and goes on when the erasure's transaction ends.
    /// </summary>
    [Fact]
    public async Task OnPostgres_AWriteAboutThePerson_WaitsForAnErasureHoldingTheirAccount()
    {
        try
        {
            var (root, schema) = await MigratedAndSeededServicesAsync();
            await using var services = root;
            var seeded = await ArrangeAsync(services);

            await using var erasing = NewContext(schema);
            await using var erasure = await erasing.Database.BeginTransactionAsync();
            await new ErasureExecutor(erasing, null!).LockPersonAsync(ErasedUserId, CancellationToken.None);

            await using var scheduling = NewContext(schema);
            var hold = new PersonErasureLock(scheduling).HoldAgainstErasureAsync(ErasedUserId, CancellationToken.None);

            (await Task.WhenAny(hold, Task.Delay(TimeSpan.FromSeconds(2)))).Should().NotBe(hold, "the erasure holds the account row");

            await erasure.RollbackAsync();
            await using var held = await hold.WaitAsync(TimeSpan.FromSeconds(10));
            await held.CommitAsync(CancellationToken.None);
            seeded.RequestId.Should().NotBeEmpty();
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>
    /// An Administrator who approves their own erasure: the withdrawal's history row names the pseudonym, never their id,
    /// and no history row is left under it.
    /// </summary>
    [Fact]
    public async Task OnPostgres_ASelfApprovedErasure_RecordsTheWithdrawalUnderThePseudonym()
    {
        try
        {
            var (root, _) = await MigratedAndSeededServicesAsync();
            await using var services = root;
            var seeded = await ArrangeAsync(services);

            await using (var act = services.CreateAsyncScope())
            {
                var db = act.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var request = await db.DataRightsRequests.SingleAsync(entity => entity.Id == seeded.RequestId);
                request.Approve(ErasedUserId, "My own.", ErasedAt);
                request.Complete(ErasedAt);
                await act.ServiceProvider.GetRequiredService<ErasureExecutor>().ExecuteAsync(request, Salt, CancellationToken.None);
            }

            await using var read = services.CreateAsyncScope();
            var readDb = read.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var pseudonym = (await readDb.DataRightsErasureRecords.SingleAsync(record => record.UserId == ErasedUserId)).Pseudonym;
            var withdrawal = await readDb.ActivityTransitions
                .Where(transition => transition.ActivityId == seeded.InFlightMiniCexId)
                .OrderBy(transition => transition.Id)
                .LastAsync();
            withdrawal.TransitionKey.Should().Be("cancel");
            withdrawal.ActorUserId.Should().Be(pseudonym);
            (await readDb.ActivityTransitions.AnyAsync(transition => transition.ActorUserId == ErasedUserId)).Should().BeFalse();
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    /// <summary>
    /// Mark complete during an erasure (T276 review): the erasure holds the account row, then updates the profile; the end
    /// takes the account row first too, so it waits on the erasure and holds nothing the erasure needs. The erasure's
    /// update of the profile goes through at once (no lock cycle, so no 40P01), and the completion goes on when the erasure
    /// ends.
    /// </summary>
    [Fact]
    public async Task OnPostgres_MarkCompleteDuringAnErasure_Waits_AndNeverDeadlocks()
    {
        try
        {
            var (root, schema) = await MigratedAndSeededServicesAsync();
            await using var services = root;
            await ArrangeAsync(services);

            await using var erasing = NewContext(schema);
            await using var erasure = await erasing.Database.BeginTransactionAsync();
            await new ErasureExecutor(erasing, null!).LockPersonAsync(ErasedUserId, CancellationToken.None);
            var profileId = await erasing.TraineeProfiles.Where(profile => profile.UserId == ErasedUserId).Select(profile => profile.Id).SingleAsync();

            await using var completing = services.CreateAsyncScope();
            var db = completing.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var users = new UserAdministrationService(completing.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>(), db);
            var completion = new Wombat.Application.Features.Trainees.CompleteTraineeProfileCommandHandler(
                    db, users, TestNotices.None(users), new CreditApplier(db), new TraineeCreditLock(db), new FixedClock(ErasedAt),
                    new PersonErasureLock(db))
                .Handle(
                    new Wombat.Application.Features.Trainees.CompleteTraineeProfileCommand(profileId, new DateOnly(2026, 11, 20), Administrator()),
                    CancellationToken.None);

            (await Task.WhenAny(completion, Task.Delay(TimeSpan.FromSeconds(2)))).Should().NotBe(completion, "the erasure holds the account row");

            // What the erasure does next: update the profile. The completion holds nothing on it, so this does not wait.
            var update = erasing.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE \"TraineeProfiles\" SET \"IsActive\" = \"IsActive\" WHERE \"Id\" = {profileId}");
            (await Task.WhenAny(update, Task.Delay(TimeSpan.FromSeconds(5)))).Should().Be(update, "no lock cycle: the erasure's update goes through");
            await update;

            await erasure.RollbackAsync();
            (await completion.WaitAsync(TimeSpan.FromSeconds(30))).Should().NotBeNull("the completion went on once the erasure ended");
        }
        finally
        {
            await _schemas.DropAllAsync();
        }
    }

    private static ClaimsPrincipal Administrator()
        => new(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "admin-t276"), new Claim(ClaimTypes.Role, WombatRoles.Administrator)],
            "IntegrationTest",
            ClaimTypes.Name,
            ClaimTypes.Role));

    private static string? Value(string json, string key)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.TryGetProperty(key, out var value) ? value.GetString() : null;
    }

    private sealed record Seeded(
        int HostId,
        Guid RequestId,
        int InFlightMiniCexId,
        int CompletedMiniCexId,
        int SubmittedQiProjectId,
        int NamedAsAssessorId,
        int ControlAssessedId,
        int ControlCampaignId,
        int UnusedInvitationId,
        int UsedInvitationId,
        int ControlInvitationId);

    private static async Task<Seeded> ArrangeAsync(ServiceProvider root)
    {
        await using var arrange = root.CreateAsyncScope();
        var db = arrange.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var now = new DateTime(2026, 11, 20, 9, 0, 0, DateTimeKind.Utc);

        var hostId = await db.Institutions.Where(entity => entity.ShortCode == "DEMO").Select(entity => entity.Id).SingleAsync();
        var curriculumId = await db.Curricula.OrderBy(entity => entity.Id).Select(entity => entity.Id).FirstAsync();

        NomineeSeed.AddUser(db, ErasedUserId, hostId, WombatRoles.Trainee, WombatRoles.Assessor);
        NomineeSeed.AddUser(db, ControlUserId, hostId, WombatRoles.Trainee);
        NomineeSeed.AddUser(db, AssessorUserId, hostId, WombatRoles.Assessor);
        db.TraineeProfiles.AddRange(Profile(ErasedUserId, hostId, curriculumId), Profile(ControlUserId, hostId, curriculumId));

        var miniCex = await db.ActivityTypes.Include(type => type.Versions).SingleAsync(type => type.Key == "mini_cex");
        var qiProject = await db.ActivityTypes.Include(type => type.Versions).SingleAsync(type => type.Key == "qi_project");

        var inFlight = Activity(miniCex, ErasedUserId, "requested", AssessorUserId, now);
        var completed = Activity(miniCex, ErasedUserId, "completed", AssessorUserId, now);
        var submitted = Activity(qiProject, ErasedUserId, "submitted", assessor: null, now);
        var namedAsAssessor = Activity(miniCex, ControlUserId, "requested", ErasedUserId, now);
        var controlAssessed = Activity(miniCex, ControlUserId, "requested", AssessorUserId, now);
        db.Activities.AddRange(inFlight, completed, submitted, namedAsAssessor, controlAssessed);

        var template = new MsfTemplate
        {
            Name = "T276 MSF",
            Questions = [new MsfQuestion { Order = 1, Prompt = "Overall", Type = MsfQuestionType.Scale, Required = true }]
        };
        db.MsfTemplates.Add(template);
        await db.SaveChangesAsync();

        var controlCampaign = new MsfCampaign
        {
            SubjectUserId = ControlUserId,
            InstitutionId = await MsfCampaignStamp.InstitutionOfAsync(db, ControlUserId),
            TemplateId = template.Id,
            CreatedByUserId = CoordinatorUserId,
            CreatedOn = now,
            OpensOn = new DateOnly(2026, 11, 1),
            ClosesOn = new DateOnly(2026, 12, 15),
            State = MsfCampaignState.Open,
            OpenedOn = now,
            Invitations =
            [
                // The address as typed, in another case: matched as the campaign matches addresses (MsfInvitation.AddressKey).
                Invitation($"{ErasedUserId.ToUpperInvariant()}@TEST.LOCAL", now),
                Invitation("nurse-t276@host.test", now)
            ]
        };
        db.MsfCampaigns.Add(controlCampaign);

        var unusedInvitation = AccountInvitation($"{ErasedUserId}@test.local", hostId, now, used: false);
        var usedInvitation = AccountInvitation($"{ErasedUserId}@Test.Local", hostId, now.AddYears(-2), used: true);
        var controlInvitation = AccountInvitation("someone-else@host.test", hostId, now, used: false);
        db.Invitations.AddRange(unusedInvitation, usedInvitation, controlInvitation);
        await db.SaveChangesAsync();

        var request = await new SubmitDataRightsRequestCommandHandler(db, FakeUserDirectory.Empty).Handle(
            new SubmitDataRightsRequestCommand(DataRightsRequestType.Erasure, "Leaving the programme.", Trainee(hostId)),
            CancellationToken.None);

        return new Seeded(
            hostId, request.Id, inFlight.Id, completed.Id, submitted.Id, namedAsAssessor.Id, controlAssessed.Id,
            controlCampaign.Id, unusedInvitation.Id, usedInvitation.Id, controlInvitation.Id);
    }

    /// <summary>
    /// An activity in <paramref name="state" />, on its type's newest version, with a history row whose snapshot is its
    /// data. Its free-text complaint is the erased person's id, which is no nominee's value.
    /// </summary>
    private static Activity Activity(ActivityType type, string subject, string state, string? assessor, DateTime now)
    {
        var version = type.Versions.Max(entity => entity.Version);
        var data = assessor is null
            ? """{"project_title":"Hand hygiene"}"""
            : JsonSerializer.Serialize(new Dictionary<string, string>
            {
                ["assessor_user_id"] = assessor,
                ["presenting_complaint"] = ErasedUserId
            });
        return new Activity
        {
            ActivityTypeId = type.Id,
            SchemaVersion = version,
            SubjectUserId = subject,
            CreatedByUserId = subject,
            CurrentState = state,
            DataJson = data,
            CreatedOn = now,
            UpdatedOn = now,
            ObservedOn = DateOnly.FromDateTime(now),
            Transitions = assessor is null
                ?
                [
                    new ActivityTransition
                    {
                        FromState = state, ToState = state, TransitionKey = "create", ActorUserId = subject, OccurredOn = now,
                        SnapshotJson = data
                    }
                ]
                :
                [
                    new ActivityTransition
                    {
                        FromState = state, ToState = state, TransitionKey = "create", ActorUserId = subject, OccurredOn = now,
                        SnapshotJson = data
                    },
                    // T425 review: a draft save that dropped the assessor's value keeps it on its own row, which erasure
                    // renames as it renames a snapshot.
                    new ActivityTransition
                    {
                        FromState = state, ToState = state, TransitionKey = Workflow.DraftSaveTransitionKey, ActorUserId = subject,
                        OccurredOn = now, SnapshotJson = "{}",
                        DroppedJson = JsonSerializer.Serialize(new Dictionary<string, string> { ["assessor_user_id"] = assessor })
                    }
                ]
        };
    }

    private static MsfInvitation Invitation(string address, DateTime now) => new()
    {
        RespondentEmail = address,
        RespondentCategory = MsfRespondentCategory.Nurse,
        TokenHash = $"hash-{Guid.NewGuid():N}",
        IssuedOn = now,
        ExpiresOn = new DateOnly(2026, 12, 22)
    };

    private static Invitation AccountInvitation(string address, int institutionId, DateTime now, bool used) => new()
    {
        Email = address,
        TokenHash = $"hash-{Guid.NewGuid():N}",
        TargetRole = WombatRoles.PendingTrainee,
        InstitutionId = institutionId,
        IssuedByUserId = CoordinatorUserId,
        IssuedOn = now,
        ExpiresOn = DateOnly.FromDateTime(now).AddDays(14),
        UsedOn = used ? now.AddDays(1) : null
    };

    private static TraineeProfile Profile(string userId, int institutionId, int curriculumId) => new()
    {
        UserId = userId,
        InstitutionId = institutionId,
        CurriculumId = curriculumId,
        ProgrammeStartDate = new DateOnly(2025, 1, 15),
        ExpectedCompletionDate = new DateOnly(2029, 1, 14),
        IsActive = true
    };

    private static ActivityService Service(ApplicationDbContext db)
        => new(
            db,
            new SchemaValidator(),
            new WorkflowEvaluator(),
            new CreditApplier(db),
            new FieldPermissionEvaluator(),
            new FixedClock(ErasedAt.AddDays(1)),
            new EpaCreditLock(db),
            new TraineeCreditLock(db));

    private static ClaimsPrincipal Principal(string userId)
        => new(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, userId), new Claim(ClaimTypes.Role, WombatRoles.Assessor)],
            "IntegrationTest",
            ClaimTypes.Name,
            ClaimTypes.Role));

    private static ClaimsPrincipal Trainee(int institutionId)
        => new(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, ErasedUserId),
                new Claim(ClaimTypes.Name, "Erased Trainee"),
                new Claim(ClaimTypes.Role, WombatRoles.Trainee),
                new Claim(WombatClaimTypes.InstitutionId, institutionId.ToString(CultureInfo.InvariantCulture))
            ],
            "IntegrationTest",
            ClaimTypes.Name,
            ClaimTypes.Role));

    private static ClaimsPrincipal Coordinator(int institutionId)
        => new(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, CoordinatorUserId),
                new Claim(ClaimTypes.Role, WombatRoles.Coordinator),
                new Claim(WombatClaimTypes.InstitutionId, institutionId.ToString(CultureInfo.InvariantCulture))
            ],
            "IntegrationTest",
            ClaimTypes.Name,
            ClaimTypes.Role));

    private static ApproveDataRightsRequestCommandHandler Approver(IServiceProvider services)
    {
        var users = new UserAdministrationService(
            services.GetRequiredService<UserManager<WombatIdentityUser>>(), services.GetRequiredService<ApplicationDbContext>());
        return new(
            services.GetRequiredService<ApplicationDbContext>(),
            services.GetRequiredService<ErasureExecutor>(),
            users,
            new TestNotices(users).Notices,
            Options.Create(new WombatOptions { PseudonymSalt = Salt }),
            NullLogger<ApproveDataRightsRequestCommandHandler>.Instance);
    }

    private static ApplicationDbContext NewContext(string schema)
        => new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(TestDatabase.SchemaConnectionString(schema))
            .Options);

    private sealed class FixedClock(DateTime utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(utcNow);
    }

    private async Task<(ServiceProvider Root, string Schema)> MigratedAndSeededServicesAsync()
    {
        var schema = await _schemas.CreateAsync();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(TestDatabase.SchemaConnectionString(schema)));
        services.AddIdentity<WombatIdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();
        services.AddSingleton<TimeProvider>(new FixedClock(ErasedAt));
        services.AddScoped<ErasureExecutor>();

        var root = services.BuildServiceProvider();

        await using (var scope = root.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
        }

        await using (var scope = root.CreateAsyncScope())
        {
            await new DataSeeder(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>()).SeedAsync();
        }

        return (root, schema);
    }
}
