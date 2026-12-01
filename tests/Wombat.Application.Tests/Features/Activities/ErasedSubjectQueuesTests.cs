using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.DataRights;
using Wombat.Domain.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;
using static Wombat.Application.Tests.TestHelpers.AssessorReads;
using Waiting = Wombat.Application.Tests.Features.Programme.ProgrammeWaitingFixture;

namespace Wombat.Application.Tests.Features.Activities;

/// <summary>
/// T276 (review, the coordinator's decision): an unfinished activity about an erased person, which the erasure could not
/// withdraw and on which no move is taken, is in no queue or inbox. One predicate (<see cref="ErasedSubjects" />), applied
/// where the waiting reads narrow (<see cref="WaitingStates.Narrow" />): Waiting for you (the Activity inbox, the
/// Assessor's Home and the reviewer's queue), Needs you, Waiting for assessors (the coordinator's queue and Home), the
/// user page's requests and the assessor nudge (<see cref="AwaitingNominees" />). The draft reminder is
/// <c>ActivityDraftNudgeJobTests.ADraftAboutAnErasedPerson_IsNotReminded</c>.
/// </summary>
/// <remarks>
/// Each test has a control: the same activity about a current registrar is listed, so the left-out one is left out for
/// the erasure alone. The stuck activity is a request whose assessor the data still names, so only the erasure record
/// tells it apart.
/// </remarks>
public sealed class ErasedSubjectQueuesTests
{
    private const string Pseudonym = "deleted_user_ab12cd34";
    private static readonly DateTime Now = new(2026, 9, 30, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task WaitingForYou_AndTheNomineeReads_LeaveOutAnErasedPersonsRequest()
    {
        await using var db = CreateDb();
        SeedTypes(db);
        AddFiled(db, 1, WbaTypeId, "requested", TraineeId, NamesTheAssessor, Now.AddDays(-2),
            Move("submit", "draft", "requested", TraineeId, Now.AddDays(-2)));
        AddFiled(db, 2, WbaTypeId, "requested", Pseudonym, NamesTheAssessor, Now.AddDays(-3),
            Move("submit", "draft", "requested", Pseudonym, Now.AddDays(-3)));
        Erase(db);
        await db.SaveChangesAsync();

        (await WaitingAsync(db, now: Now)).Items.Select(item => item.Id)
            .Should().Equal([1], "the inbox, Home and the reviewer's queue read Waiting for you");

        var movable = await ActivityWaiting.LoadActionableAsync(db.Activities, db, new Wombat.Infrastructure.Activities.WorkflowEvaluator(), CreatePrincipal(AssessorId));
        movable.Select(row => row.Activity.Id).Should().Equal([1], "Needs you and Waiting for you load through this");

        (await AwaitingNominees.LoadAsync(db, db.Activities)).Select(row => row.Activity.Id)
            .Should().Equal([1], "the assessor nudge reads this");
        (await AwaitingNominees.LoadForAsync(db, db.Activities, AssessorId)).Select(row => row.Activity.Id)
            .Should().Equal([1], "the user page's requests read this");
    }

    [Fact]
    public async Task WaitingForAssessors_LeavesOutAnErasedPersonsRequest()
    {
        await using var db = Waiting.Seeded();
        Waiting.AddRequest(db, 1, Waiting.Mahlangu, Waiting.Zulu, Waiting.Now.AddDays(-2));
        Waiting.AddRequest(db, 2, Pseudonym, Waiting.Zulu, Waiting.Now.AddDays(-9));
        Erase(db);
        await db.SaveChangesAsync();

        (await Waiting.WaitingAsync(db, Waiting.Coordinator(), WombatRoles.Coordinator))!.Items.Select(item => item.Id)
            .Should().Equal([1], "the coordinator's queue and Home read Waiting for assessors");
    }

    private static void Erase(ApplicationDbContext db)
        => db.Set<DataRightsErasureRecord>().Add(DataRightsErasureRecord.Create(Guid.NewGuid(), "erased-user", Pseudonym, Now, "[]"));
}
