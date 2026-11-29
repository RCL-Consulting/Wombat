using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.EntrustmentDecisions;

namespace Wombat.Domain.Tests.EntrustmentDecisions;

/// <summary>
/// T403 (Q10, Q20): a STAR's expiry notice is due at 30 days and at 7 days before its last day, once each, and a run sends
/// only the highest stage passed and not yet sent (<see cref="ExpiryNotices.Due" />). The stage is recorded on the STAR,
/// never backwards and never twice.
/// </summary>
public sealed class ExpiryNoticeTests
{
    private static readonly DateOnly Today = new(2026, 11, 12);

    [Theory]
    [InlineData(31, ExpiryNotice.None)]
    [InlineData(30, ExpiryNotice.ThirtyDays)]
    [InlineData(19, ExpiryNotice.ThirtyDays)]
    [InlineData(8, ExpiryNotice.ThirtyDays)]
    [InlineData(7, ExpiryNotice.SevenDays)]
    [InlineData(5, ExpiryNotice.SevenDays)]
    [InlineData(1, ExpiryNotice.SevenDays)]
    [InlineData(0, ExpiryNotice.SevenDays)]
    [InlineData(-1, ExpiryNotice.None)]
    public void Due_ByDaysLeft(int daysLeft, ExpiryNotice expected)
        => Assert.Equal(expected, ExpiryNotices.Due(Today.AddDays(daysLeft), Today));

    [Fact]
    public void TheThresholds_AreThirtyAndSevenDays()
    {
        Assert.Equal(30, ExpiryNotices.ThirtyDayThreshold);
        Assert.Equal(7, ExpiryNotices.SevenDayThreshold);
    }

    [Fact]
    public void AStarIssuedWith19DaysLeft_IsDueTheThirtyDayNotice_AndOneWith5_TheSevenDayNoticeAlone()
    {
        var nineteen = Issue(Today.AddDays(19));
        var five = Issue(Today.AddDays(5));

        Assert.Equal(ExpiryNotice.None, nineteen.ExpiryNoticeSent);
        Assert.Equal(ExpiryNotice.ThirtyDays, ExpiryNotices.Due(nineteen.ExpiresOn!.Value, Today));
        Assert.Equal(ExpiryNotice.SevenDays, ExpiryNotices.Due(five.ExpiresOn!.Value, Today));
    }

    [Fact]
    public void RecordExpiryNotice_KeepsTheStage_AndMovesOnlyForward()
    {
        var decision = Issue(Today.AddDays(19));

        decision.RecordExpiryNotice(ExpiryNotice.ThirtyDays);
        Assert.Equal(ExpiryNotice.ThirtyDays, decision.ExpiryNoticeSent);

        decision.RecordExpiryNotice(ExpiryNotice.SevenDays);
        Assert.Equal(ExpiryNotice.SevenDays, decision.ExpiryNoticeSent);
    }

    [Fact]
    public void RecordExpiryNotice_TheSevenDayOneFirst_SkipsTheThirtyDayOne()
    {
        var decision = Issue(Today.AddDays(5));

        decision.RecordExpiryNotice(ExpiryNotice.SevenDays);

        Assert.Equal(ExpiryNotice.SevenDays, decision.ExpiryNoticeSent);
    }

    [Fact]
    public void RecordExpiryNotice_RefusesNone()
    {
        var decision = Issue(Today.AddDays(19));

        Assert.Throws<ArgumentOutOfRangeException>(() => decision.RecordExpiryNotice(ExpiryNotice.None));
        Assert.Equal(ExpiryNotice.None, decision.ExpiryNoticeSent);
    }

    [Fact]
    public void RecordExpiryNotice_RefusesTheSameStageTwice()
    {
        var decision = Issue(Today.AddDays(19));
        decision.RecordExpiryNotice(ExpiryNotice.ThirtyDays);

        Assert.Throws<InvalidOperationException>(() => decision.RecordExpiryNotice(ExpiryNotice.ThirtyDays));
        Assert.Equal(ExpiryNotice.ThirtyDays, decision.ExpiryNoticeSent);
    }

    [Fact]
    public void RecordExpiryNotice_RefusesALowerStage()
    {
        var decision = Issue(Today.AddDays(5));
        decision.RecordExpiryNotice(ExpiryNotice.SevenDays);

        Assert.Throws<InvalidOperationException>(() => decision.RecordExpiryNotice(ExpiryNotice.ThirtyDays));
        Assert.Equal(ExpiryNotice.SevenDays, decision.ExpiryNoticeSent);
    }

    [Fact]
    public void RecordExpiryNotice_RefusesAStageThatIsNotOne()
    {
        var decision = Issue(Today.AddDays(19));

        Assert.Throws<ArgumentOutOfRangeException>(() => decision.RecordExpiryNotice((ExpiryNotice)3));
    }

    private static EntrustmentDecision Issue(DateOnly expiresOn) => EntrustmentDecision.Issue(
        traineeUserId: "trainee-1",
        epaId: 7,
        authorisedLevelId: 3,
        issuedOn: Today,
        expiresOn: expiresOn,
        committeeReviewId: 11,
        chairUserId: "chair-1",
        rationale: "Sufficient evidence across four sources.",
        evidenceLinks: [EntrustmentEvidenceLink.FromSnapshot(new CommitteeEvidence
        {
            Id = 501,
            ReviewId = 11,
            SourceType = CommitteeEvidenceSourceType.Activity,
            ActivityId = 42,
            SourceLabel = "Mini-CEX #42",
            Summary = "Direct observation.",
            SourceRecordedOn = new DateTime(2026, 11, 1, 8, 0, 0, DateTimeKind.Utc)
        })]);
}
