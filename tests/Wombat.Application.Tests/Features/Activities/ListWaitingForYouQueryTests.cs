using FluentAssertions;
using Wombat.Application.Common.Options;
using Wombat.Domain.Activities;
using Wombat.Tests.Shared;
using static Wombat.Application.Tests.TestHelpers.AssessorReads;

namespace Wombat.Application.Tests.Features.Activities;

/// <summary>
/// "Waiting for you" (T350, note 5; round 1, Q1, Q4, E5; round 2, E1): the one read the Activity inbox, the Assessor's
/// Home, the way on and the other-role line share. Every activity a move of which, one that leads on, the caller may make
/// now by the arms that are not the author's, less their own subject rows, oldest first; each with how long it has waited
/// and whether that is overdue, on one clock.
/// </summary>
public sealed class ListWaitingForYouQueryTests
{
    private static readonly DateTime Now = new(2026, 9, 30, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task TheRows_AreOldestFirst_ThenById()
    {
        await using var db = CreateDb();
        SeedTypes(db);
        AddRequested(db, 1, Now.AddHours(-1));
        AddRequested(db, 2, Now.AddDays(-3));
        AddRequested(db, 3, Now.AddDays(-3));
        AddRequested(db, 4, Now.AddDays(-1));
        await db.SaveChangesAsync();

        var result = await WaitingAsync(db, now: Now);

        result.Items.Select(item => item.Id).Should().Equal([2, 3, 4, 1], "the one that has waited longest leads; a tie goes by id");
        result.Count.Should().Be(4);
        result.Oldest!.Id.Should().Be(2);
    }

    /// <summary>
    /// E5: the caller's own subject rows moved in from the dashboard. A Coordinator may record an MSF draft by her role,
    /// her own included; her own is not work waiting on her for someone else, and an assessor who is also a trainee finds
    /// his own requests on My activities.
    /// </summary>
    [Fact]
    public async Task TheCallersOwnSubjectRows_AreLeftOut_WhateverArmAdmitsThem()
    {
        await using var db = CreateDb();
        SeedTypes(db);
        AddMsfDraft(db, 1, subject: "coordinator-1", Now.AddDays(-2));
        AddMsfDraft(db, 2, subject: TraineeId, Now.AddDays(-1));
        await db.SaveChangesAsync();

        var result = await WaitingAsync(db, CreatePrincipal("coordinator-1", "Coordinator"), now: Now);

        result.Items.Select(item => item.Id).Should().Equal(2);
    }

    /// <summary>
    /// A <c>role:</c> arm admits the caller (the MSF's record, by Coordinator), and a <c>field:</c> arm naming them does;
    /// the author's arms never do (T342, B6): a draft the assessor raised for a trainee is his to submit as its creator, so
    /// it is not waiting on him as its assessor.
    /// </summary>
    [Fact]
    public async Task ARoleArmAdmits_AFieldArmNamingThemAdmits_AndTheAuthorsArmsDoNot()
    {
        await using var db = CreateDb();
        SeedTypes(db);
        AddMsfDraft(db, 1, subject: TraineeId, Now.AddDays(-1));
        AddRequested(db, 2, Now.AddDays(-2));
        // A reflection the assessor created for the trainee, still a draft: its submit is "subject|creator".
        db.Activities.Add(new Activity
        {
            Id = 3, ActivityTypeId = ReflectiveTypeId, SchemaVersion = 1, SubjectUserId = TraineeId,
            CreatedByUserId = AssessorId, CurrentState = "draft", DataJson = NamesTheAssessor,
            CreatedOn = Now.AddDays(-3), UpdatedOn = Now.AddDays(-3)
        });
        await db.SaveChangesAsync();

        (await WaitingAsync(db, CreatePrincipal(AssessorId, "Assessor", "Coordinator"), now: Now))
            .Items.Select(item => item.Id).Should().Equal([2, 1], "the request by its field, the MSF by the role; not the draft");
        (await WaitingAsync(db, CreatePrincipal(AssessorId, "Assessor"), now: Now))
            .Items.Select(item => item.Id).Should().Equal([2], "without the role, only the field");
    }

    /// <summary>
    /// T351 (R3): a row waits from its newest move, never a save. The assessor opens a request seven days old, fills a
    /// field and saves it, which bumps <c>UpdatedOn</c>: it stays overdue, "Waiting 7 days" since the move, and first.
    /// </summary>
    [Fact]
    public async Task AnAssessorsSave_OnASevenDayRequest_KeepsItOverdueAndFirst()
    {
        await using var db = CreateDb();
        SeedTypes(db);
        var submitted = Now.AddDays(-7);
        var saved = AddFiled(db, 1, WbaTypeId, "requested", TraineeId, NamesTheAssessor, submitted,
            Move("submit", "draft", "requested", TraineeId, submitted));
        AddRequested(db, 2, Now.AddDays(-2));
        // The save: data written, no move recorded, UpdatedOn now.
        saved.UpdatedOn = Now.AddMinutes(-5);
        await db.SaveChangesAsync();

        var result = await WaitingAsync(db, now: Now);

        result.Items.Select(item => item.Id).Should().Equal([1, 2], "the save does not send it to the bottom");
        var first = result.Items[0];
        first.IsOverdue.Should().BeTrue("it has waited seven days since the move");
        first.WaitedDays.Should().Be(7);
        first.WaitingSince.Should().Be(submitted, "the since is the move's, as the status card's");
        result.OverdueCount.Should().Be(1);
    }

    /// <summary>
    /// T352 (review): a registrar the read cannot name is told apart by their account. No account, or an erased one
    /// (deactivated, its address cleared), is gone; a current account with no name on record is not.
    /// </summary>
    [Fact]
    public async Task ARegistrarWithNoName_IsFormerOnlyWhenTheirAccountIsGoneOrErased()
    {
        await using var db = CreateDb();
        SeedTypes(db);
        AddFiled(db, 1, WbaTypeId, "requested", "missing-trainee", NamesTheAssessor, Now.AddDays(-3),
            Move("submit", "draft", "requested", "missing-trainee", Now.AddDays(-3)));
        AddFiled(db, 2, WbaTypeId, "requested", "erased-trainee", NamesTheAssessor, Now.AddDays(-2),
            Move("submit", "draft", "requested", "erased-trainee", Now.AddDays(-2)));
        AddFiled(db, 3, WbaTypeId, "requested", "sso-trainee", NamesTheAssessor, Now.AddDays(-1),
            Move("submit", "draft", "requested", "sso-trainee", Now.AddDays(-1)));
        await db.SaveChangesAsync();
        var directory = new FakeUserDirectory()
            .With(new Wombat.Application.Common.Interfaces.UserIdentityDetails(
                "erased-trainee", "", "", "", null, [], [], [], IsDeactivated: true))
            .With(new Wombat.Application.Common.Interfaces.UserIdentityDetails(
                "sso-trainee", "sso@test.local", "", "", null, [], [], ["Trainee"]));

        var result = await WaitingAsync(db, directory: directory, now: Now);

        result.Items.Select(item => (item.Id, item.SubjectName, item.SubjectIsFormer)).Should().Equal(
            (1, "missing-trainee", true), (2, "erased-trainee", true), (3, "sso-trainee", false));
    }

    /// <summary>
    /// T351 (R4): asked for fewer, the read returns the oldest rows whole and counts every one, overdue included, so Home's
    /// five, the way on's one and the other-role line's one load whole and name only what they show; less an activity left
    /// out, before anything is counted (the way on's, the one just moved).
    /// </summary>
    [Fact]
    public async Task ATake_ReturnsTheOldestRows_AndCountsThemAll_LessTheOneLeftOut()
    {
        await using var db = CreateDb();
        SeedTypes(db);
        AddRequested(db, 1, Now.AddDays(-9));
        AddRequested(db, 2, Now.AddDays(-8));
        AddRequested(db, 3, Now.AddDays(-1));
        AddRequested(db, 4, Now.AddHours(-1));
        await db.SaveChangesAsync();

        var handler = new Wombat.Application.Features.Activities.Queries.ListWaitingForYou.ListWaitingForYouQueryHandler(
            db, new Wombat.Infrastructure.Activities.WorkflowEvaluator(), Wombat.Tests.Shared.FakeUserDirectory.Empty,
            Microsoft.Extensions.Options.Options.Create(new DashboardThresholds()), new FixedClock(Now));
        var principal = CreatePrincipal(AssessorId);

        var two = await handler.Handle(
            new Wombat.Application.Features.Activities.Queries.ListWaitingForYou.ListWaitingForYouQuery(principal, Take: 2),
            CancellationToken.None);
        two.Items.Select(item => item.Id).Should().Equal([1, 2]);
        two.Count.Should().Be(4);
        two.OverdueCount.Should().Be(2);

        var wayOn = await handler.Handle(
            new Wombat.Application.Features.Activities.Queries.ListWaitingForYou.ListWaitingForYouQuery(
                principal, Take: 1, ExceptActivityId: 1),
            CancellationToken.None);
        wayOn.Items.Select(item => item.Id).Should().Equal([2]);
        wayOn.Count.Should().Be(3);
        wayOn.OverdueCount.Should().Be(1);
    }

    /// <summary>
    /// E1: overdue at 7 × 24 h since the newest move, exactly, and not a minute before, so a whole-day count of 7 always
    /// carries it; the count of overdue rows is the badge's.
    /// </summary>
    [Fact]
    public async Task ARow_IsOverdueAtExactlySevenTimesTwentyFourHours_AndNotAMinuteBefore()
    {
        await using var db = CreateDb();
        SeedTypes(db);
        AddRequested(db, 1, Now.AddDays(-7));
        AddRequested(db, 2, Now.AddDays(-7).AddMinutes(1));
        await db.SaveChangesAsync();

        var result = await WaitingAsync(db, now: Now);

        result.Items.Select(item => (item.Id, item.IsOverdue, item.WaitedDays)).Should().Equal((1, true, 7), (2, false, 6));
        result.OverdueCount.Should().Be(1);
    }

    /// <summary>Spec § 7: whole days, rounded down, as the nudge counts them; under a day is 0.</summary>
    [Fact]
    public async Task TheWait_IsWholeDaysRoundedDown_AndUnderADayIsZero()
    {
        await using var db = CreateDb();
        SeedTypes(db);
        AddRequested(db, 1, Now.AddDays(-3).AddMinutes(1));
        AddRequested(db, 2, Now.AddHours(-23).AddMinutes(-59));
        AddRequested(db, 3, Now.AddHours(-24));
        await db.SaveChangesAsync();

        var result = await WaitingAsync(db, now: Now);

        result.Items.Select(item => (item.Id, item.WaitedDays)).Should().Equal((1, 2), (3, 1), (2, 0));
    }

    [Fact]
    public async Task TheDueDays_AreReadFromTheThresholds_AndDecideOverdue()
    {
        await using var db = CreateDb();
        SeedTypes(db);
        AddRequested(db, 1, Now.AddDays(-3));
        await db.SaveChangesAsync();

        var result = await WaitingAsync(db, now: Now, thresholds: new DashboardThresholds { AssessorDueDays = 3 });

        result.DueDays.Should().Be(3);
        result.Items.Single().IsOverdue.Should().BeTrue();
        (await WaitingAsync(db, now: Now)).Items.Single().IsOverdue.Should().BeFalse("the default is 7");
    }

    /// <summary>
    /// Note 5: two of a registrar's requests that share type, EPA and date are named with their nominee on her own lists
    /// (E7). Here the nominee is the reader, so the name never carries it; the page tells the two apart instead (note 9).
    /// </summary>
    [Fact]
    public async Task TheName_NeverCarriesTheReadersOwnName_AndTheRowSaysWhoseItIs()
    {
        await using var db = CreateDb();
        SeedCpsaTypes(db);
        foreach (var id in new[] { 1, 2 })
        {
            var activity = AddFiled(db, id, CpsaMiniCexTypeId, "requested", TraineeId, NamesTheAssessor, Now.AddHours(-id),
                Move("submit", "draft", "requested", TraineeId, Now.AddHours(-id)));
            activity.ObservedOn = new DateOnly(2026, 9, 20);
            activity.ObservedOnSource = ObservationDateSource.Declared;
        }

        await db.SaveChangesAsync();
        var directory = new FakeUserDirectory((AssessorId, "Mohammed Patel"), (TraineeId, "Anele Dlamini"));

        var result = await WaitingAsync(db, directory: directory, now: Now);

        result.Items.Should().HaveCount(2);
        result.Items.Should().AllSatisfy(item =>
        {
            item.DisplayName.Should().StartWith("Mini-CEX (Paediatrics)").And.NotContain("Mohammed Patel");
            item.DisplayNameHasNominee.Should().BeFalse();
            item.SubjectName.Should().Be("Anele Dlamini");
            item.DecidedOn.Should().BeNull("only the decided read says when it was decided");
        });
        directory.Lookups.Should().ContainSingle("the names are read in one lookup");
    }

    [Fact]
    public async Task NothingWaiting_IsAnEmptyRead_WithTheDueDays()
    {
        await using var db = CreateDb();
        SeedTypes(db);
        await db.SaveChangesAsync();

        var result = await WaitingAsync(db, now: Now);

        result.Items.Should().BeEmpty();
        result.Oldest.Should().BeNull();
        result.OverdueCount.Should().Be(0);
        result.DueDays.Should().Be(7);
    }

    /// <summary>A legacy Mini-CEX requested of the assessor, which he may accept: waiting on him since <paramref name="since" />.</summary>
    private static void AddRequested(Wombat.Infrastructure.Persistence.ApplicationDbContext db, int id, DateTime since)
        => AddFiled(db, id, WbaTypeId, "requested", TraineeId, NamesTheAssessor, since,
            Move("submit", "draft", "requested", TraineeId, since));

    /// <summary>An MSF row in draft, which a Coordinator records by her role.</summary>
    private static void AddMsfDraft(Wombat.Infrastructure.Persistence.ApplicationDbContext db, int id, string subject, DateTime since)
        => AddFiled(db, id, MsfTypeId, "draft", subject, "{}", since,
            Move(Wombat.Domain.Activities.Workflow.Workflow.CreateTransitionKey, "draft", "draft", subject, since));
}
