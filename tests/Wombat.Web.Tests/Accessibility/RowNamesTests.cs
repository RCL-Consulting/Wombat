using FluentAssertions;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Application.Features.DataRights;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.DataRights;
using Wombat.Web.Components.Pages.Admin.DataRights;
using Wombat.Web.Components.Pages.CommitteeDecisions;
using Wombat.Web.Components.Shared;
using Wombat.Web.Components.Shared.Activities;

namespace Wombat.Web.Tests.Accessibility;

/// <summary>
/// T239: a list's row actions name their rows, and no two on one list read the same. <see cref="RowNames" /> keeps a
/// row's own name where no other row has it, and adds a tie-breaker only where two rows would otherwise share one.
/// </summary>
public sealed class RowNamesTests
{
    [Fact]
    public void ANameNoOtherRowHas_IsKeptPlain_AndASharedOne_TakesTheTieBreakers_InTurn()
    {
        Row[] rows = [new(1, "Thandi Nkosi", "a@x"), new(2, "Thandi Nkosi", "b@x"), new(3, "Sam Smit", "c@x")];

        var names = RowNames.Distinct(rows, row => row.Id, row => row.Name, row => $" ({row.Detail})", row => $" #{row.Id}");

        names.Should().BeEquivalentTo(new Dictionary<int, string>
        {
            [1] = "Thandi Nkosi (a@x)",
            [2] = "Thandi Nkosi (b@x)",
            [3] = "Sam Smit"
        }, "the second tie-breaker is not needed once the first has made every name different");
    }

    [Fact]
    public void ANameTheFirstTieBreakerLeavesShared_TakesTheNext()
    {
        Row[] rows = [new(1, "Edit", "d1"), new(2, "Edit", "d1"), new(3, "Edit", "d2")];

        var names = RowNames.Distinct(rows, row => row.Id, row => row.Name, row => $", {row.Detail}", row => $", #{row.Id}");

        names.Values.Should().OnlyHaveUniqueItems();
        names.Should().BeEquivalentTo(new Dictionary<int, string>
        {
            [1] = "Edit, d1, #1",
            [2] = "Edit, d1, #2",
            [3] = "Edit, d2"
        });
    }

    [Fact]
    public void ATieBreakerThatSaysTheSameOfEveryRowSharingAName_IsNotAdded()
    {
        // Rows 1 and 2 share "Edit" and a detail; rows 3 and 4 share "Open" and differ in it. The detail tells 1 and 2
        // nothing, so they go straight to the next tie-breaker.
        Row[] rows = [new(1, "Edit", "d1"), new(2, "Edit", "d1"), new(3, "Open", "d1"), new(4, "Open", "d2")];

        var names = RowNames.Distinct(rows, row => row.Id, row => row.Name, row => $", {row.Detail}", row => $", #{row.Id}");

        names.Should().BeEquivalentTo(new Dictionary<int, string>
        {
            [1] = "Edit, #1",
            [2] = "Edit, #2",
            [3] = "Open, d1",
            [4] = "Open, d2"
        });
    }

    [Fact]
    public void RowsNoTieBreakerTellsApart_AreNumberedInListOrder_SoNoTwoNamesAreTheSame()
    {
        // T239 review: a last tie-breaker that is not a key (a panel's scope, a time to the minute) can leave rows alike.
        Row[] rows = [new(1, "CCC", "d1"), new(2, "Other", "d1"), new(3, "CCC", "d1"), new(4, "CCC", "d2"), new(5, "CCC", "d1")];

        var names = RowNames.Distinct(rows, row => row.Id, row => row.Name, row => $" ({row.Detail})");

        names.Values.Should().OnlyHaveUniqueItems();
        names.Should().BeEquivalentTo(new Dictionary<int, string>
        {
            [1] = "CCC (d1) (1 of 3)",
            [2] = "Other",
            [3] = "CCC (d1) (2 of 3)",
            [4] = "CCC (d2)",
            [5] = "CCC (d1) (3 of 3)"
        });
    }

    [Fact]
    public void AReview_IsNamedByItsPeriodAndPanel_AndByItsTrainee_OnAListOfMany()
    {
        var mine = ReviewRowNames.For([Review(1, "General CCC", semester: 2)], withTrainee: false);
        var schedule = ReviewRowNames.For([Review(1, "General CCC", semester: 2) with { TraineeName = "Thandi Nkosi" }], withTrainee: true);

        mine[1].Should().Be("the 2026 S2 review before General CCC");
        schedule[1].Should().Be("the 2026 S2 review of Thandi Nkosi before General CCC");
    }

    [Fact]
    public void ReviewsThatReadTheSame_AreToldApart_ByFormative_ThenTheDayScheduled_ThenTheirNumber()
    {
        // A formative review beside the binding one for the same period and panel; a second binding review scheduled once
        // the first was ratified; and two formative reviews scheduled for the same day, whose day tells them nothing.
        var names = ReviewRowNames.For(
        [
            Review(10, "General CCC", semester: 2, scheduledOn: new DateOnly(2026, 11, 2)),
            Review(11, "General CCC", semester: 2, scheduledOn: new DateOnly(2026, 12, 7)),
            Review(12, "General CCC", semester: 2, scheduledOn: new DateOnly(2026, 9, 1), formative: true),
            Review(13, "General CCC", semester: 2, scheduledOn: new DateOnly(2026, 9, 1), formative: true),
            Review(14, "Paediatrics CCC", semester: 2)
        ], withTrainee: false);

        names.Values.Should().OnlyHaveUniqueItems();
        names[10].Should().Be("the 2026 S2 review before General CCC, scheduled 2026-11-02");
        names[11].Should().Be("the 2026 S2 review before General CCC, scheduled 2026-12-07");
        names[12].Should().Be("the 2026 S2 formative review before General CCC, review #12");
        names[13].Should().Be("the 2026 S2 formative review before General CCC, review #13");
        names[14].Should().Be("the 2026 S2 review before Paediatrics CCC");
    }

    [Fact]
    public void ReviewsOfOnePeriodBeforeOnePanel_AreToldApart_FirstByTheTypeTheirRowShows()
    {
        // T239 review: an entrustment-only review scheduled once the annual one was ratified. The Type column tells the two
        // apart on the trainee's list, which shows no Scheduled column; so the name does the same.
        var names = ReviewRowNames.For(
        [
            Review(20, "General CCC", semester: 2, scheduledOn: new DateOnly(2026, 11, 2)),
            Review(21, "General CCC", semester: 2, scheduledOn: new DateOnly(2027, 1, 8)) with
            {
                ReviewType = CommitteeReviewType.EntrustmentOnly
            }
        ], withTrainee: false);

        names[20].Should().Be("the 2026 S2 review before General CCC, Annual progression");
        names[21].Should().Be("the 2026 S2 review before General CCC, Entrustment only");
    }

    [Fact]
    public void FormativeCheckIns_AreNotToldApartByAStoredTypeTheirRowDoesNotShow()
    {
        // T361, review R1: a formative check-in's Type column reads "Formative check-in" (T364, C8) whatever its stored
        // type, so two that share a name are told apart by what the row shows next, never by "Annual progression" against
        // "Entrustment only".
        var names = ReviewRowNames.For(
        [
            Review(40, "General CCC", semester: 2, scheduledOn: new DateOnly(2026, 9, 1), formative: true),
            Review(41, "General CCC", semester: 2, scheduledOn: new DateOnly(2026, 9, 8), formative: true) with
            {
                ReviewType = CommitteeReviewType.EntrustmentOnly
            }
        ], withTrainee: false);

        names[40].Should().Be("the 2026 S2 formative review before General CCC, scheduled 2026-09-01");
        names[41].Should().Be("the 2026 S2 formative review before General CCC, scheduled 2026-09-08");
    }

    /// <summary>
    /// T342 (flow 03; T280, A16): an activity link's name is its words, the name, ", " and its second line; two alike add
    /// their state, then a number. One activity listed twice on a page, in Needs you and in All activities, has one name.
    /// </summary>
    [Fact]
    public void ActivityLinks_AreNamedByTheirWords_AndTwoAlikeAreToldApart()
    {
        var draft = TestSupport.ActivityRows.Row(1);
        var cancelled = TestSupport.ActivityRows.Row(2, "cancelled", "Cancelled");
        var reflection = TestSupport.ActivityRows.Returned(3);
        var twin = TestSupport.ActivityRows.Row(4);

        var names = ActivityRowNames.Links([draft, reflection, draft, cancelled, reflection, twin]);

        names.Should().HaveCount(4, "an activity in both lists is one link, one name");
        names[3].Should().Be("Reflective Exercise (Paediatrics) · PAED-001 · 2026-09-09, with Sarah Botha");
        ActivityRowNames.LinkWords(reflection).Should().Be(names[3], "a name no other link has is the link's own words");
        names[2].Should().Be("Mini-CEX (Paediatrics) · PAED-003 · 2026-09-25, to David Naidoo, Cancelled");
        names[1].Should().Be("Mini-CEX (Paediatrics) · PAED-003 · 2026-09-25, to David Naidoo, Draft (1 of 2)");
        names[4].Should().Be("Mini-CEX (Paediatrics) · PAED-003 · 2026-09-25, to David Naidoo, Draft (2 of 2)");
    }

    /// <summary>
    /// T358 (flow 06, lane D; R2-Waiting w9; round 3 item 29): Waiting for assessors names its links as the waiting lists
    /// do, so two requests from one registrar on one EPA and date are told apart by their state, then their wait's start,
    /// then their number; the row's Send a reminder takes the same name (<c>ReminderWords.ButtonName</c>).
    /// </summary>
    [Fact]
    public void WaitingForAssessors_TellsTwoAlikeRequestsApart_ByStateThenSinceThenNumber()
    {
        var since = new DateTime(2026, 9, 25, 6, 10, 0, DateTimeKind.Utc);
        var requested = TestSupport.ActivityRows.Waiting(31, subjectName: "Nomsa Mahlangu", since: since, epaCode: "PAED-003",
            observedOn: new DateOnly(2026, 9, 24));
        var discussed = requested with { Id = 32, CurrentState = "awaiting_discussion", CurrentStateLabel = "Awaiting discussion" };
        var later = requested with { Id = 33, WaitingSince = since.AddHours(6) };
        var twin = requested with { Id = 34, WaitingSince = since.AddSeconds(20) };

        var byState = ActivityRowNames.Waiting([requested, discussed]);
        var bySince = ActivityRowNames.Waiting([requested, later]);
        var byNumber = ActivityRowNames.Waiting([requested, twin]);

        byState[31].Should().Be("Mini-CEX (Paediatrics) · PAED-003 · 2026-09-24, from Nomsa Mahlangu, Requested");
        byState[32].Should().Be("Mini-CEX (Paediatrics) · PAED-003 · 2026-09-24, from Nomsa Mahlangu, Awaiting discussion");
        bySince[33].Should().Be("Mini-CEX (Paediatrics) · PAED-003 · 2026-09-24, from Nomsa Mahlangu, waiting since 2026-09-25 14:10 SAST");
        byNumber[31].Should().Be("Mini-CEX (Paediatrics) · PAED-003 · 2026-09-24, from Nomsa Mahlangu (1 of 2)");
        byNumber[34].Should().Be("Mini-CEX (Paediatrics) · PAED-003 · 2026-09-24, from Nomsa Mahlangu (2 of 2)");
    }

    // T387 (flow 14, N4, T6): the queue's Review names its row by type, person and minute; two of one type from one person
    // in one minute carry the seconds, and two the seconds leave alike are numbered.
    [Fact]
    public void TheDataRightsQueue_NamesEachReview_ByTypePersonAndMinute_TheSecondsOnlyWhereTwoShareAMinute()
    {
        var at = new DateTime(2026, 10, 27, 22, 3, 0, DateTimeKind.Utc);
        DataRightsRequestSummaryDto Request(int n, DataRightsRequestType type, string name, int seconds)
            => new(new Guid($"00000000-0000-0000-0000-{n:D12}"), name, at.AddSeconds(seconds), type, DataRightsRequestStatus.Submitted);
        var rows = new[]
        {
            Request(1, DataRightsRequestType.Rectification, "Nomsa Mahlangu", 17),
            Request(2, DataRightsRequestType.Rectification, "Nomsa Mahlangu", 41),
            Request(3, DataRightsRequestType.Access, "Pieter du Plessis", 17),
            Request(4, DataRightsRequestType.Export, "Anele Dlamini", 5),
            Request(5, DataRightsRequestType.Export, "Anele Dlamini", 5)
        };

        var names = DataRightsRequestWords.ReviewNames(rows);

        rows.Select(row => $"Review {names[row.Id]}").Should().Equal(
            "Review the Rectification request from Nomsa Mahlangu, 2026-10-28 00:03:17 SAST",
            "Review the Rectification request from Nomsa Mahlangu, 2026-10-28 00:03:41 SAST",
            "Review the Access request from Pieter du Plessis, 2026-10-28 00:03 SAST",
            "Review the Export request from Anele Dlamini, 2026-10-28 00:03:05 SAST (1 of 2)",
            "Review the Export request from Anele Dlamini, 2026-10-28 00:03:05 SAST (2 of 2)");
    }

    private sealed record Row(int Id, string Name, string Detail);

    private static CommitteeReviewListItemDto Review(
        int id, string panel, int semester, DateOnly? scheduledOn = null, bool formative = false)
        => new(
            id, "trainee-1", 20, panel, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31),
            scheduledOn ?? new DateOnly(2026, 11, 2), CommitteeReviewState.Ratified, null, null, formative)
        {
            AcademicYear = 2026,
            Semester = semester
        };
}
