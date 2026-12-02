using System.Globalization;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Application.Tests.TestHelpers;
using Wombat.Domain.Activities;
using Wombat.Domain.Curricula;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Domain.MultiSourceFeedback;
using Wombat.Infrastructure.Persistence;
using Wombat.Tests.Shared;

namespace Wombat.Application.Tests.Features.MultiSourceFeedback;

/// <summary>
/// Per EPA and per semester, whether a released MSF campaign covering the EPA closed in the semester (T168). D9: "MSF
/// completed for EPA 7" means a campaign covering EPA 7 was released this period. Released only, and only the EPAs the
/// release recorded evidence for, bucketed by the UTC day the campaign closed.
/// </summary>
/// <remarks>
/// "Recorded evidence for" is read from the campaign's <c>msf_cpsa</c> evidence rows, never from the per-EPA stamp
/// <c>MsfCampaignEpa.RecordedOn</c> (T186). The fixture writes the rows and leaves the stamp null, as it is on every
/// campaign released before the stamp existed, so every test here is also that case.
/// </remarks>
public sealed class GetMsfCoverageForTraineeTests
{
    private const string TraineeUserId = "trainee-1";
    private const int HostInstitution = 1;
    private const int OtherInstitution = 2;
    private const int CurriculumId = 10;
    private const int OtherCurriculumId = 11;
    private const int TemplateId = 40;
    private const int MsfTypeId = 60;

    private static readonly DateOnly Year2026From = new(2026, 1, 1);
    private static readonly DateOnly Year2026To = new(2026, 12, 31);

    // ─── Which campaigns ─────────────────────────────────────────────────────

    [Fact]
    public async Task AReleasedCampaignCoveringTwoEpas_CoversBothInItsSemester_AndNeitherInTheNext()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001"), Item(2, "PAED-002"), Item(7, "PAED-007")]);
        AddCampaign(db, 50, MsfCampaignState.Released, Utc(2026, 3, 10, 9), (1, true), (7, true));
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), Year2026From, Year2026To);

        coverage!.Periods.Select(period => period.Name).Should().Equal("Semester 1, 2026", "Semester 2, 2026");
        Covered(coverage, "PAED-001").Should().Equal((2026, 1, 50));
        Covered(coverage, "PAED-007").Should().Equal((2026, 1, 50));
        Covered(coverage, "PAED-002").Should().BeEmpty("the campaign did not cover it");

        var paed001 = coverage.Epas.Single(epa => epa.EpaCode == "PAED-001");
        paed001.For(2026, 1)!.Latest.Should().Be(new MsfCoveringCampaignDto(50, "Annual MSF", new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 13)));
        paed001.For(2026, 2)!.IsCovered.Should().BeFalse();
        coverage.Periods.Select(period => period.EpasCovered).Should().Equal(2, 0);
    }

    [Theory]
    [InlineData(MsfCampaignState.Draft)]
    [InlineData(MsfCampaignState.Open)]
    [InlineData(MsfCampaignState.Closed)]
    [InlineData(MsfCampaignState.UnderReview)]
    [InlineData(MsfCampaignState.Withdrawn)]
    public async Task ACampaignThatIsNotReleased_CoversNothing(MsfCampaignState state)
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001")]);
        // Closed in the span, with an evidence row naming it, so only the state can be what leaves it out.
        AddCampaign(db, 50, state, Utc(2026, 3, 10, 9), (1, true));
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), Year2026From, Year2026To);

        Covered(coverage!, "PAED-001").Should().BeEmpty("before release the coordinator may still withdraw it, and a withdrawn one was retracted");
    }

    /// <summary>
    /// A released learner-feedback campaign is run on the same aggregate, but it is another instrument (T164, D35): it
    /// must not tell a committee that MSF covered the EPA when only learners answered.
    /// </summary>
    [Fact]
    public async Task AReleasedLearnerFeedbackCampaign_CoversNothing_BecauseItIsNotMultiSourceFeedback()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001"), Item(15, "PAED-015")]);
        db.MsfTemplates.Add(new MsfTemplate { Id = TemplateId + 1, Name = "Learner feedback", Kind = MsfTemplateKind.LearnerFeedback });
        // Campaign 60 is given an msf_cpsa row naming it, which no learner-feedback release writes (it writes
        // learner_feedback_cpsa), so that only the campaign's kind can be what leaves it out.
        var learnerFeedback = AddCampaign(db, 60, MsfCampaignState.Released, Utc(2026, 3, 10, 9), (15, true));
        learnerFeedback.TemplateId = TemplateId + 1;
        AddCampaign(db, 61, MsfCampaignState.Released, Utc(2026, 4, 10, 9), (1, true));
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), Year2026From, Year2026To);

        Covered(coverage!, "PAED-015").Should().BeEmpty("only learners answered campaign 60, which is not MSF");
        Covered(coverage!, "PAED-001").Should().Equal((2026, 1, 61));
    }

    [Fact]
    public async Task ADeclaredEpaTheReleaseRecordedNoEvidenceFor_IsNotCovered()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001"), Item(3, "PAED-003")]);
        // PAED-003 was declared but had left the curriculum at release, so the release dropped it.
        AddCampaign(db, 50, MsfCampaignState.Released, Utc(2026, 3, 10, 9), (1, true), (3, false));
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), Year2026From, Year2026To);

        Covered(coverage!, "PAED-001").Should().Equal((2026, 1, 50));
        Covered(coverage!, "PAED-003").Should().BeEmpty("no msf_cpsa evidence row was written for it");
    }

    /// <summary>
    /// The dev case T186 was filed for: a campaign released before the per-EPA stamp existed has its evidence rows and a
    /// null stamp on every declared EPA. Its rows say what it covered.
    /// </summary>
    [Fact]
    public async Task ACampaignWhosePerEpaStampIsNull_IsCoveredByItsEvidenceRows()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001"), Item(10, "PAED-010"), Item(12, "PAED-012")]);
        var campaign = AddCampaign(db, 50, MsfCampaignState.Released, Utc(2026, 3, 10, 9), (1, true), (10, true), (12, true));
        await db.SaveChangesAsync();

        campaign.CoveredEpas.Should().OnlyContain(covered => covered.RecordedOn == null, "the fixture is the unstamped case");
        var coverage = await ReadAsync(db, Self(), Year2026From, Year2026To);

        Covered(coverage!, "PAED-001").Should().Equal((2026, 1, 50));
        Covered(coverage!, "PAED-010").Should().Equal((2026, 1, 50));
        Covered(coverage!, "PAED-012").Should().Equal((2026, 1, 50));
        coverage!.Periods[0].EpasCovered.Should().Be(3);
    }

    /// <summary>The other direction: a stamp with no evidence row behind it covers nothing.</summary>
    [Fact]
    public async Task ADeclaredEpaWhosePerEpaStampIsSetButWhichHasNoEvidenceRow_IsNotCovered()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001"), Item(3, "PAED-003")]);
        var campaign = AddCampaign(db, 50, MsfCampaignState.Released, Utc(2026, 3, 10, 9), (1, true), (3, false));
        foreach (var covered in campaign.CoveredEpas)
        {
            covered.RecordedOn = campaign.ReleasedOn;
        }

        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), Year2026From, Year2026To);

        Covered(coverage!, "PAED-001").Should().Equal((2026, 1, 50));
        Covered(coverage!, "PAED-003").Should().BeEmpty("the stamp is not the evidence; the row is");
    }

    /// <summary>
    /// A row covers the campaign its data names and no other, and only for the trainee it is about. The trainee's own row
    /// naming a campaign that does not exist, and another trainee's row naming this trainee's campaign, both leave the
    /// campaign's declared EPA uncovered.
    /// </summary>
    [Fact]
    public async Task AnEvidenceRowCoversOnlyTheCampaignItNames_AndOnlyForItsOwnSubject()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001"), Item(2, "PAED-002")]);
        AddCampaign(db, 50, MsfCampaignState.Released, Utc(2026, 3, 10, 9), (1, false), (2, true));
        db.Activities.Add(EvidenceRow(campaignId: 99, epaId: 1, TraineeUserId, Utc(2026, 3, 10, 9)));
        db.Activities.Add(EvidenceRow(campaignId: 50, epaId: 1, "trainee-2", Utc(2026, 3, 10, 9)));
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), Year2026From, Year2026To);

        Covered(coverage!, "PAED-002").Should().Equal((2026, 1, 50));
        Covered(coverage!, "PAED-001").Should().BeEmpty("neither row is campaign 50's evidence about this trainee");
    }

    [Fact]
    public async Task TheSemesterIsTheSouthAfricanDayTheCampaignClosed_NotTheDayItWasScheduledToOrReleased()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001"), Item(2, "PAED-002")]);

        // T325: the day is South Africa's. Scheduled to close in July, closed early at 21:30 UTC on 30 June (23:30 there),
        // and released in July: semester 1, the day its evidence is dated.
        var closedEarly = AddCampaign(db, 50, MsfCampaignState.Released, Utc(2026, 6, 30, 21), (1, true));
        closedEarly.ClosesOn = new DateOnly(2026, 7, 10);
        closedEarly.ReleasedOn = Utc(2026, 7, 3, 9);

        // Scheduled for the last day of June, auto-closed at 22:30 UTC, already 1 July in South Africa: semester 2.
        var closedLate = AddCampaign(db, 51, MsfCampaignState.Released, Utc(2026, 6, 30, 22), (2, true));
        closedLate.ClosesOn = new DateOnly(2026, 6, 30);
        closedLate.ReleasedOn = Utc(2026, 7, 2, 22);

        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), Year2026From, Year2026To);

        Covered(coverage!, "PAED-001").Should().Equal((2026, 1, 50));
        Covered(coverage!, "PAED-002").Should().Equal((2026, 2, 51));
        coverage!.Epas.Single(epa => epa.EpaCode == "PAED-001").For(2026, 1)!.Latest!.ClosedOn.Should().Be(new DateOnly(2026, 6, 30));
        var late = coverage.Epas.Single(epa => epa.EpaCode == "PAED-002").For(2026, 2)!.Latest!;
        late.ClosedOn.Should().Be(new DateOnly(2026, 7, 1));
        late.ReleasedOn.Should().Be(new DateOnly(2026, 7, 3), "released at 22:30 UTC on 2 July, 3 July in South Africa");
    }

    [Fact]
    public async Task AnotherTraineesCampaign_CoversNothingForThisOne()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001")]);
        AddCampaign(db, 50, MsfCampaignState.Released, Utc(2026, 3, 10, 9), subjectUserId: "trainee-2", epas: (1, true));
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), Year2026From, Year2026To);

        Covered(coverage!, "PAED-001").Should().BeEmpty();
    }

    [Fact]
    public async Task TwoCampaignsInOneSemester_AreBothListed_TheLatestFirst()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001")]);
        AddCampaign(db, 50, MsfCampaignState.Released, Utc(2026, 2, 10, 9), (1, true));
        AddCampaign(db, 51, MsfCampaignState.Released, Utc(2026, 5, 20, 9), (1, true));
        await db.SaveChangesAsync();

        var cell = (await ReadAsync(db, Self(), Year2026From, Year2026To))!.Epas.Single().For(2026, 1)!;

        cell.Campaigns.Select(campaign => campaign.CampaignId).Should().Equal(51, 50);
        cell.Latest!.ClosedOn.Should().Be(new DateOnly(2026, 5, 20));
    }

    /// <summary>
    /// T281. The lifecycle check (T252): a trainee whose last day was 20 August still had a campaign that closed on
    /// 25 September counted on their ended progress page. A campaign that closed after the last day covers nothing on the
    /// profile, as an encounter after it credits nothing; one that closed on the last day itself is inside.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ACampaignThatClosedAfterTheProgrammesLastDay_CoversNothing_AndOneThatClosedOnIt_Does(bool completed)
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001"), Item(2, "PAED-002")]);
        AddCampaign(db, 50, MsfCampaignState.Released, Utc(2026, 8, 20, 9), (1, true));
        AddCampaign(db, 51, MsfCampaignState.Released, Utc(2026, 9, 25, 9), (1, true), (2, true));
        await db.SaveChangesAsync();

        var profile = await db.Set<TraineeProfile>().SingleAsync();
        if (completed)
        {
            profile.Complete(new DateOnly(2026, 8, 20), today: new DateOnly(2026, 9, 25));
        }
        else
        {
            profile.Deactivate(new DateOnly(2026, 8, 20), today: new DateOnly(2026, 9, 25));
        }

        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        // What the ended progress page asks: the span to the last day, read on a later day.
        var coverage = await ReadAsync(db, Self(), from: null, to: new DateOnly(2026, 8, 20), asOf: new DateOnly(2026, 9, 25));

        Covered(coverage!, "PAED-001").Should().Equal((2026, 2, 50));
        Covered(coverage!, "PAED-002").Should().BeEmpty("the only campaign covering it closed after the programme ended");
        coverage!.Periods.Single(period => period.Semester == 2).EpasCovered.Should().Be(1);

        // The committee's span over the whole year says the same: the rule is the profile's, not the span's.
        var year = await ReadAsync(db, Self(), Year2026From, Year2026To, asOf: new DateOnly(2026, 9, 25));
        Covered(year!, "PAED-001").Should().Equal((2026, 2, 50));
        Covered(year!, "PAED-002").Should().BeEmpty();
    }

    [Fact]
    public async Task WhileTheProgrammeRuns_ACampaignClosedAtAnyTimeInTheSpanCovers()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001")]);
        AddCampaign(db, 51, MsfCampaignState.Released, Utc(2026, 9, 25, 9), (1, true));
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), Year2026From, Year2026To, asOf: new DateOnly(2026, 9, 26));

        Covered(coverage!, "PAED-001").Should().Equal((2026, 2, 51));
    }

    // ─── Which semesters ─────────────────────────────────────────────────────

    [Fact]
    public async Task AReviewPeriodAcrossTwoAcademicYears_ReadsEachSemesterItTouches_AndDecemberIsSemesterTwo()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001"), Item(2, "PAED-002"), Item(3, "PAED-003"), Item(4, "PAED-004")]);
        AddCampaign(db, 50, MsfCampaignState.Released, Utc(2025, 12, 5, 9), (1, true));
        AddCampaign(db, 51, MsfCampaignState.Released, Utc(2026, 4, 1, 9), (2, true));
        // The day after the span's last semester: outside it.
        AddCampaign(db, 52, MsfCampaignState.Released, Utc(2026, 7, 1, 9), (3, true));
        // The day before its first: outside it.
        AddCampaign(db, 53, MsfCampaignState.Released, Utc(2025, 6, 30, 9), (3, true));
        // The first and the last half hour the span's semesters hold, on the South African calendar (T325): 22:30 UTC on
        // 30 June 2025 is 00:30 on 1 July there, and 21:30 UTC on 30 June 2026 is 23:30. Inside it, though the review
        // period itself starts a month later.
        AddCampaign(db, 54, MsfCampaignState.Released, Utc(2025, 6, 30, 22), (4, true));
        AddCampaign(db, 55, MsfCampaignState.Released, Utc(2026, 6, 30, 21), (4, true));
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), new DateOnly(2025, 8, 1), new DateOnly(2026, 6, 30));

        coverage!.Periods.Select(period => (period.Year, period.Semester)).Should().Equal((2025, 2), (2026, 1));
        Covered(coverage, "PAED-001").Should().Equal((2025, 2, 50));
        Covered(coverage, "PAED-002").Should().Equal((2026, 1, 51));
        Covered(coverage, "PAED-003").Should().BeEmpty("both of its campaigns closed outside the semesters read");
        Covered(coverage, "PAED-004").Should().Equal([(2025, 2, 54), (2026, 1, 55)], "a semester is read whole, to its edges");
        coverage.Periods.Select(period => period.HasEnded).Should().Equal(true, true);
    }

    [Fact]
    public async Task WithNoSpanGiven_ItReadsTheSemesterBeforeAndTheCurrentOne()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001")]);
        AddCampaign(db, 50, MsfCampaignState.Released, Utc(2025, 11, 15, 9), (1, true));
        AddCampaign(db, 51, MsfCampaignState.Released, Utc(2026, 3, 10, 9), (1, true));
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), from: null, to: new DateOnly(2026, 9, 1));

        coverage!.To.Should().Be(new DateOnly(2026, 9, 1));
        coverage.Periods.Select(period => period.Name).Should().Equal("Semester 1, 2026", "Semester 2, 2026");
        Covered(coverage, "PAED-001").Should().Equal((2026, 1, 51));
    }

    [Fact]
    public async Task WithNoSpanGiven_ASemesterThatEndedBeforeTheProgrammeStarted_IsLeftOut()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001")], programmeStart: new DateOnly(2026, 2, 1));
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), from: null, to: new DateOnly(2026, 3, 1));

        coverage!.Periods.Select(period => period.Name).Should().Equal("Semester 1, 2026");
    }

    /// <summary>
    /// The earlier semester is listed exactly when the programme had started by its last day, that day included
    /// (<c>MsfSemesterCoverage.CountsIn</c>, the rule the programme's counts read too, T210): 30 June for semester 1, and
    /// 31 December for semester 2 (D40's December fold).
    /// </summary>
    [Theory]
    [InlineData("2026-06-30", "2026-09-01", true)]
    [InlineData("2026-07-01", "2026-09-01", false)]
    [InlineData("2025-12-31", "2026-03-01", true)]
    [InlineData("2026-01-01", "2026-03-01", false)]
    public async Task WithNoSpanGiven_TheEarlierSemester_IsListedWhenTheProgrammeStartedByItsLastDay(
        string programmeStart, string to, bool listed)
    {
        var start = DateOnly.Parse(programmeStart, CultureInfo.InvariantCulture);
        var today = DateOnly.Parse(to, CultureInfo.InvariantCulture);
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001")], programmeStart: start);
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), from: null, to: today);

        coverage!.Periods.Should().HaveCount(listed ? 2 : 1);
        var current = coverage.Periods[^1];
        (current.Start <= today && today <= current.End).Should().BeTrue("the current semester is always listed");
        if (listed)
        {
            coverage.Periods[0].End.Should().Be(current.Start.AddDays(-1));
            coverage.Periods[0].End.Should().BeOnOrAfter(start);
        }
    }

    [Fact]
    public async Task ASemesterStillRunning_HasNotEnded()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001")]);
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), new DateOnly(2099, 1, 1), new DateOnly(2099, 3, 1));

        coverage!.Periods.Should().ContainSingle().Which.HasEnded.Should().BeFalse();
    }

    [Fact]
    public async Task ASpanEndingInSemesterTwo_ReadsItTo31December_TheDecemberFold()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001"), Item(2, "PAED-002"), Item(3, "PAED-003")]);
        // After the College's 30 November, inside the bucket (D40): semester 2.
        AddCampaign(db, 50, MsfCampaignState.Released, Utc(2026, 12, 15, 9), (1, true));
        // The bucket's last half minute, in South Africa (T325): 23:59:30 there.
        AddCampaign(db, 51, MsfCampaignState.Released, new DateTime(2026, 12, 31, 21, 59, 30, DateTimeKind.Utc), (2, true));
        // The next year's first instant there: outside it.
        AddCampaign(db, 52, MsfCampaignState.Released, new DateTime(2026, 12, 31, 22, 0, 0, DateTimeKind.Utc), (3, true));
        await db.SaveChangesAsync();

        // The committee's span, a year of whole semesters; and the progress page's, which ends on the day read as today.
        var spanned = await ReadAsync(db, Self(), Year2026From, Year2026To);
        var progressPage = await ReadAsync(db, Self(), from: null, to: null, asOf: new DateOnly(2026, 12, 31));

        foreach (var coverage in new[] { spanned!, progressPage! })
        {
            coverage.Periods[^1].Name.Should().Be("Semester 2, 2026");
            Covered(coverage, "PAED-001").Should().Equal((2026, 2, 50));
            Covered(coverage, "PAED-002").Should().Equal((2026, 2, 51));
            Covered(coverage, "PAED-003").Should().BeEmpty("it closed in 2027");
            coverage.Periods[^1].EpasCovered.Should().Be(2);
        }
    }

    [Theory]
    [InlineData("2026-06-30", false, false)]
    [InlineData("2026-07-01", true, false)]
    [InlineData("2026-11-30", true, false)]
    [InlineData("2026-12-15", true, false)]
    [InlineData("2026-12-31", true, false)]
    [InlineData("2027-01-01", true, true)]
    public async Task ASemesterHasEnded_OnlyOnceItsLastDay_31DecemberForSemesterTwo_IsBehindTheDayReadAsToday(
        string asOf, bool firstEnded, bool secondEnded)
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001")]);
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), Year2026From, Year2026To, DateOnly.Parse(asOf, System.Globalization.CultureInfo.InvariantCulture));

        // A campaign can still close in semester 2 in December, so it is still running then: "yet" still holds.
        coverage!.Periods.Select(period => period.HasEnded).Should().Equal(firstEnded, secondEnded);
    }

    [Fact]
    public async Task WithNoSpanGiven_TheSpanEndsOnTheDayReadAsToday()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001")]);
        AddCampaign(db, 50, MsfCampaignState.Released, Utc(2026, 12, 20, 9), (1, true));
        await db.SaveChangesAsync();

        var coverage = await ReadAsync(db, Self(), from: null, to: null, asOf: new DateOnly(2027, 2, 1));

        coverage!.To.Should().Be(new DateOnly(2027, 2, 1));
        coverage.Periods.Select(period => (period.Name, period.HasEnded)).Should().Equal(("Semester 2, 2026", true), ("Semester 1, 2027", false));
        Covered(coverage, "PAED-001").Should().Equal((2026, 2, 50));
    }

    // ─── Which EPAs ──────────────────────────────────────────────────────────

    [Fact]
    public async Task TheRowsAreTheTraineesCurriculumInForce_WithOnlyTheirOwnInstitutionsLocalItems()
    {
        await using var db = CreateDb();
        await SeedAsync(
            db,
            [
                Item(1, "PAED-001"),
                Item(2, "HOST-002", owningInstitutionId: HostInstitution),
                Item(3, "ELSE-003", owningInstitutionId: OtherInstitution),
                Item(4, "PAED-004"),
                Item(5, "PAED-005", curriculumId: OtherCurriculumId)
            ]);
        (await db.Epas.SingleAsync(epa => epa.Id == 4)).Deactivate(DateTime.MinValue);
        await db.SaveChangesAsync();

        // An Administrator signed in at the other institution: the trainee's institution decides the local items.
        var administrator = TestPrincipals.InRole(WombatRoles.Administrator, "admin-elsewhere", OtherInstitution);
        var coverage = await ReadAsync(db, administrator, Year2026From, Year2026To);

        coverage!.Epas.Select(epa => (epa.EpaCode, epa.IsLocal)).Should().Equal(
            [("HOST-002", true), ("PAED-001", false)],
            "another institution's local item, a deactivated EPA (T158) and another curriculum's item are not this trainee's");
    }

    // ─── Who may ask ─────────────────────────────────────────────────────────

    [Fact]
    public async Task SomeoneWhoMayNotReadAboutTheTrainee_GetsNull()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001")]);
        AddCampaign(db, 50, MsfCampaignState.Released, Utc(2026, 3, 10, 9), (1, true));
        await db.SaveChangesAsync();

        (await ReadAsync(db, TestPrincipals.Coordinator(OtherInstitution), Year2026From, Year2026To)).Should().BeNull();
        (await ReadAsync(db, TestPrincipals.InRole(WombatRoles.CommitteeMember, "cm-elsewhere", OtherInstitution), Year2026From, Year2026To))
            .Should().BeNull();
        (await ReadAsync(db, TestPrincipals.Trainee("trainee-2", HostInstitution), Year2026From, Year2026To)).Should().BeNull();
        (await ReadAsync(db, TestPrincipals.InRole(WombatRoles.Assessor, "assessor-1", HostInstitution), Year2026From, Year2026To))
            .Should().BeNull("an assessor at the trainee's institution does not oversee their programme");
    }

    [Fact]
    public async Task TheTraineeAndThoseWhoOverseeTheirProgramme_ReadIt()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001")]);
        AddCampaign(db, 50, MsfCampaignState.Released, Utc(2026, 3, 10, 9), (1, true));
        await db.SaveChangesAsync();

        ClaimsPrincipal[] readers =
        [
            Self(),
            TestPrincipals.Coordinator(HostInstitution),
            TestPrincipals.InRole(WombatRoles.CommitteeMember, "cm-host", HostInstitution),
            TestPrincipals.Administrator()
        ];

        foreach (var reader in readers)
        {
            Covered((await ReadAsync(db, reader, Year2026From, Year2026To))!, "PAED-001").Should().Equal((2026, 1, 50));
        }
    }

    [Fact]
    public async Task ATraineeWithNoProfile_GetsNull()
    {
        await using var db = CreateDb();
        await SeedAsync(db, [Item(1, "PAED-001")]);
        await db.SaveChangesAsync();

        var coverage = await new GetMsfCoverageForTraineeQueryHandler(db).Handle(
            new GetMsfCoverageForTraineeQuery("nobody", TestPrincipals.Administrator(), Year2026From, Year2026To),
            CancellationToken.None);

        coverage.Should().BeNull();
    }

    // ─── The request ─────────────────────────────────────────────────────────

    [Fact]
    public void TheValidator_RefusesASpanWithNoLastDay_OneTheWrongWayRound_AndOneOverTenYears()
    {
        var validator = new GetMsfCoverageForTraineeQueryValidator();
        var principal = Self();

        validator.Validate(new GetMsfCoverageForTraineeQuery(TraineeUserId, principal)).IsValid.Should().BeTrue();
        validator.Validate(new GetMsfCoverageForTraineeQuery(TraineeUserId, principal, To: new DateOnly(2026, 9, 1))).IsValid.Should().BeTrue();
        validator.Validate(new GetMsfCoverageForTraineeQuery(TraineeUserId, principal, Year2026From, Year2026To)).IsValid.Should().BeTrue();

        validator.Validate(new GetMsfCoverageForTraineeQuery(TraineeUserId, principal, From: Year2026From)).IsValid.Should().BeFalse();
        validator.Validate(new GetMsfCoverageForTraineeQuery(TraineeUserId, principal, Year2026To, Year2026From)).IsValid.Should().BeFalse();
        validator.Validate(new GetMsfCoverageForTraineeQuery(TraineeUserId, principal, new DateOnly(2016, 1, 1), Year2026To)).IsValid.Should().BeFalse();
    }

    // ─── Fixtures ────────────────────────────────────────────────────────────

    /// <summary>Each semester an EPA is covered in, as (year, semester, latest campaign id).</summary>
    private static IEnumerable<(int Year, int Semester, int CampaignId)> Covered(MsfCoverageDto coverage, string epaCode)
        => coverage.Epas.Single(epa => epa.EpaCode == epaCode).Periods
            .Where(period => period.IsCovered)
            .Select(period => (period.Year, period.Semester, period.Latest!.CampaignId))
            .ToArray();

    private static Task<MsfCoverageDto?> ReadAsync(
        ApplicationDbContext db, ClaimsPrincipal principal, DateOnly? from, DateOnly? to, DateOnly? asOf = null)
        => new GetMsfCoverageForTraineeQueryHandler(db).Handle(
            new GetMsfCoverageForTraineeQuery(TraineeUserId, principal, from, to, asOf),
            CancellationToken.None);

    private static ClaimsPrincipal Self() => TestPrincipals.Trainee(TraineeUserId, HostInstitution);

    private static DateTime Utc(int year, int month, int day, int hour)
        => new(year, month, day, hour, 30, 0, DateTimeKind.Utc);

    /// <summary>
    /// A campaign as a release leaves it: every EPA in <paramref name="epas" /> declared, and for each one marked
    /// <c>Evidence</c> an <c>msf_cpsa</c> row naming the campaign. The per-EPA stamp is left null, as on a campaign
    /// released before it existed (T186). Added to <paramref name="db" />, unsaved.
    /// </summary>
    private static MsfCampaign AddCampaign(
        ApplicationDbContext db,
        int id,
        MsfCampaignState state,
        DateTime closedOn,
        params (int EpaId, bool Evidence)[] epas)
        => AddCampaign(db, id, state, closedOn, TraineeUserId, epas);

    private static MsfCampaign AddCampaign(
        ApplicationDbContext db,
        int id,
        MsfCampaignState state,
        DateTime closedOn,
        string subjectUserId,
        params (int EpaId, bool Evidence)[] epas)
    {
        var releasedOn = closedOn.AddDays(3);
        var campaign = new MsfCampaign
        {
            Id = id,
            SubjectUserId = subjectUserId,
            TemplateId = TemplateId,
            CreatedByUserId = "coord-1",
            CreatedOn = closedOn.AddDays(-30),
            OpensOn = DateOnly.FromDateTime(closedOn.AddDays(-30)),
            ClosesOn = DateOnly.FromDateTime(closedOn),
            State = state,
            OpenedOn = closedOn.AddDays(-30),
            ClosedOn = closedOn,
            ReleasedOn = state == MsfCampaignState.Released ? releasedOn : null,
            WithdrawnOn = state == MsfCampaignState.Withdrawn ? releasedOn : null
        };

        foreach (var (epaId, evidence) in epas)
        {
            campaign.CoveredEpas.Add(new MsfCampaignEpa { EpaId = epaId });
            if (evidence)
            {
                db.Activities.Add(EvidenceRow(id, epaId, subjectUserId, closedOn));
            }
        }

        db.MsfCampaigns.Add(campaign);
        return campaign;
    }

    /// <summary>One <c>msf_cpsa</c> row as <c>ReleaseMsfCampaign</c> writes it: the campaign in its data, the EPA stamped (T137).</summary>
    private static Activity EvidenceRow(int campaignId, int epaId, string subjectUserId, DateTime closedOn)
        => new()
        {
            ActivityTypeId = MsfTypeId,
            SchemaVersion = 1,
            SubjectUserId = subjectUserId,
            CreatedByUserId = "coord-1",
            CurrentState = "recorded",
            DataJson = $$"""{ "epa_id": {{epaId}}, "campaign_id": {{campaignId}}, "respondent_count": 8 }""",
            EpaId = epaId,
            CreatedOn = closedOn.AddDays(3),
            UpdatedOn = closedOn.AddDays(3),
            ObservedOn = DateOnly.FromDateTime(closedOn),
            ObservedOnSource = ObservationDateSource.Declared
        };

    private static CurriculumItem Item(
        int epaId,
        string code,
        int? owningInstitutionId = null,
        int curriculumId = CurriculumId)
        => new()
        {
            Id = 100 + epaId,
            CurriculumId = curriculumId,
            EpaId = epaId,
            Epa = new Epa { Id = epaId, SubSpecialityId = 1, Code = code, Title = $"{code} title", IsActive = true },
            RequiredCount = 3,
            QuotaPeriod = QuotaPeriod.Semester,
            MinimumLevelOrder = 6,
            WindowMonths = 12,
            OwningInstitutionId = owningInstitutionId
        };

    private static async Task SeedAsync(ApplicationDbContext db, CurriculumItem[] items, DateOnly? programmeStart = null)
    {
        db.Institutions.Add(new Institution { Id = HostInstitution, Name = "Host" });
        db.Institutions.Add(new Institution { Id = OtherInstitution, Name = "Elsewhere" });
        db.Specialities.Add(new Speciality { Id = 1, CollegeId = 1, Name = "Paediatrics" });
        db.SubSpecialities.Add(new SubSpeciality { Id = 1, SpecialityId = 1, Name = "General Paediatrics" });

        db.Curricula.Add(new Curriculum
        {
            Id = CurriculumId, SubSpecialityId = 1, Name = "Paediatric EPA Curriculum", Version = "11.1",
            EffectiveFrom = new DateOnly(2025, 1, 1), IsActive = true
        });
        db.Curricula.Add(new Curriculum
        {
            Id = OtherCurriculumId, SubSpecialityId = 1, Name = "Paediatric EPA Curriculum", Version = "10",
            EffectiveFrom = new DateOnly(2020, 1, 1), IsActive = false
        });
        db.CurriculumItems.AddRange(items);

        db.Set<TraineeProfile>().Add(new TraineeProfile
        {
            Id = 1, UserId = TraineeUserId, InstitutionId = HostInstitution, CurriculumId = CurriculumId,
            ProgrammeStartDate = programmeStart ?? new DateOnly(2025, 1, 1),
            ExpectedCompletionDate = new DateOnly(2029, 1, 1),
            IsActive = true
        });

        db.MsfTemplates.Add(new MsfTemplate { Id = TemplateId, Name = "Annual MSF" });
        db.ActivityTypes.Add(new ActivityType
        {
            Id = MsfTypeId,
            Key = MsfEvidenceKinds.MsfActivityTypeKey,
            Name = "Multi-Source Feedback (Paediatrics)",
            Version = 1,
            // The shipped workflow, whose terminal state is the rows' `recorded`: evidence is a finished activity (D44).
            WorkflowJson = File.ReadAllText(
                Path.Combine(AppContext.BaseDirectory, "Activities", "Seeds", "msf_cpsa", "workflow.json")),
            OwnerUserId = "seed-system",
            CreatedOn = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        }.WithPinnedVersion());

        await db.SaveChangesAsync();
    }

    private static ApplicationDbContext CreateDb()
        => new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
}
