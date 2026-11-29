using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Workflow;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Infrastructure.Tests.Activities;

/// <summary>
/// T320's "one shared resolver" (D58): for every seeded workflow and every state in it that awaits a reviewer, the nightly
/// nudge's reading (<see cref="AwaitingNominees.LoadAsync" />, over an activity in that state) and the move's notice
/// (<see cref="MoveRecipients.For" />, into that state with the same data) name the same person, or both nobody.
/// </summary>
public sealed class MoveNomineeSeedCatalogueTests
{
    private const string Subject = "subject-1";
    private const string Mover = "mover-1";

    public static TheoryData<string> Seeds()
    {
        var data = new TheoryData<string>();
        foreach (var entry in ActivityTypeSeedCatalogue.Entries)
        {
            data.Add(entry.Key);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public async Task TheNudgeAndTheMoveNotice_NameTheSameNominee_InEveryAwaitingState(string key)
    {
        var entry = ActivityTypeSeedCatalogue.Entries.Single(candidate => candidate.Key == key);
        var payload = await ActivityTypeSeedCatalogue.ReadCanonicalAsync(entry, CancellationToken.None);
        var workflow = WorkflowParser.Parse(payload.WorkflowJson);

        // Each field a `field:` arm reads names its own person, so a resolver reading the wrong field would differ.
        var fields = workflow.Transitions.SelectMany(transition => FieldArms(transition.Actor)).Distinct().ToList();
        var dataJson = "{" + string.Join(", ", fields.Select(field => $"\"{field}\": \"nominee-of-{field}\"")) + "}";

        foreach (var state in workflow.States.Where(state => ActivityWaiting.AwaitsReviewer(workflow, state.Key)))
        {
            var nudge = await NudgeNomineeAsync(payload, state.Key, dataJson);
            var notice = MoveRecipients.For(workflow, state.Key, dataJson, Subject, Mover)
                .SingleOrDefault(recipient => recipient.Kind == MoveRecipientKind.Nominee)?.UserId;

            notice.Should().Be(nudge, $"{key}'s '{state.Key}': the nudge and the move's notice share one resolver");
        }
    }

    [Fact]
    public async Task TheCatalogue_HasStatesThatNameANominee_SoTheTheoryProvesSomething()
    {
        var named = 0;
        foreach (var entry in ActivityTypeSeedCatalogue.Entries)
        {
            var workflow = WorkflowParser.Parse((await ActivityTypeSeedCatalogue.ReadCanonicalAsync(entry, CancellationToken.None)).WorkflowJson);
            var fields = workflow.Transitions.SelectMany(transition => FieldArms(transition.Actor)).Distinct().ToList();
            var dataJson = "{" + string.Join(", ", fields.Select(field => $"\"{field}\": \"nominee-of-{field}\"")) + "}";
            named += workflow.States.Count(state =>
                MoveRecipients.For(workflow, state.Key, dataJson, Subject, Mover).Any(recipient => recipient.Kind == MoveRecipientKind.Nominee));
        }

        named.Should().BeGreaterThanOrEqualTo(10, "every CPSA rated instrument's Requested names its assessor");
    }

    private static async Task<string?> NudgeNomineeAsync(ActivityTypeSeedPayload payload, string state, string dataJson)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var now = new DateTime(2026, 11, 12, 3, 5, 0, DateTimeKind.Utc);

        await using var db = new ApplicationDbContext(options);
        var type = new ActivityType
        {
            Id = 1,
            Key = "under_test",
            Name = "Under test",
            Scope = ActivityScope.Global,
            Version = 1,
            SchemaJson = payload.SchemaJson,
            WorkflowJson = payload.WorkflowJson,
            CreditRulesJson = payload.CreditRulesJson,
            DisplayFieldsJson = "[]",
            OwnerUserId = "system",
            CreatedOn = now
        };
        type.Versions.Add(new ActivityTypeVersion
        {
            ActivityTypeId = 1,
            Version = 1,
            SchemaJson = payload.SchemaJson,
            WorkflowJson = payload.WorkflowJson,
            CreditRulesJson = payload.CreditRulesJson,
            DisplayFieldsJson = "[]",
            PublishedByUserId = "system",
            PublishedOn = now
        });
        db.ActivityTypes.Add(type);
        db.Activities.Add(new Activity
        {
            Id = 1,
            ActivityTypeId = 1,
            SchemaVersion = 1,
            SubjectUserId = Subject,
            CreatedByUserId = Subject,
            CurrentState = state,
            DataJson = dataJson,
            CreatedOn = now,
            UpdatedOn = now
        });
        await db.SaveChangesAsync();

        var awaiting = await AwaitingNominees.LoadAsync(db, db.Activities);
        return awaiting.SingleOrDefault()?.NomineeUserId;
    }

    private static IEnumerable<string> FieldArms(ActorRule rule) => rule switch
    {
        FieldUserActorRule field => [field.Field],
        CombinedActorRule combined => combined.Rules.SelectMany(FieldArms),
        _ => []
    };
}
