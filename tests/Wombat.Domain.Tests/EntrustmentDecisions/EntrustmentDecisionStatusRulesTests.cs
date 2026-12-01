using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.EntrustmentDecisions;

namespace Wombat.Domain.Tests.EntrustmentDecisions;

/// <summary>
/// T405 (flow 20, cdS7): a STAR's status on a day. An Active STAR whose expiry date is before that day is Expired, before the
/// expiry job marks it, by the rule <see cref="EntrustmentDecision.MarkExpired" /> applies (valid through its last day);
/// every other status is as stored.
/// </summary>
public sealed class EntrustmentDecisionStatusRulesTests
{
    private static readonly DateOnly LastDay = new(2026, 12, 19);

    [Theory]
    [InlineData(2026, 12, 18, EntrustmentDecisionStatus.Active)]
    [InlineData(2026, 12, 19, EntrustmentDecisionStatus.Active)]
    [InlineData(2026, 12, 20, EntrustmentDecisionStatus.Expired)]
    public void AnActiveStar_IsExpired_OnlyAfterItsLastDay(int year, int month, int day, EntrustmentDecisionStatus expected)
        => Assert.Equal(expected,
            EntrustmentDecisionStatusRules.EffectiveOn(EntrustmentDecisionStatus.Active, LastDay, new DateOnly(year, month, day)));

    [Fact]
    public void AnActiveStar_WithNoExpiry_StaysActive()
        => Assert.Equal(EntrustmentDecisionStatus.Active,
            EntrustmentDecisionStatusRules.EffectiveOn(EntrustmentDecisionStatus.Active, null, new DateOnly(2099, 1, 1)));

    [Theory]
    [InlineData(EntrustmentDecisionStatus.Superseded)]
    [InlineData(EntrustmentDecisionStatus.Revoked)]
    [InlineData(EntrustmentDecisionStatus.Expired)]
    public void AStarNoLongerInForce_KeepsItsStatus(EntrustmentDecisionStatus status)
        => Assert.Equal(status, EntrustmentDecisionStatusRules.EffectiveOn(status, LastDay, new DateOnly(2027, 1, 1)));

    /// <summary>The entity's reading agrees with the rule and with the job: the day the job may mark it is the day it reads Expired.</summary>
    [Fact]
    public void TheEntity_ReadsTheSameRule_AsTheJobApplies()
    {
        var star = EntrustmentDecision.Issue(
            traineeUserId: "trainee-1",
            epaId: 7,
            authorisedLevelId: 3,
            issuedOn: new DateOnly(2026, 11, 29),
            expiresOn: LastDay,
            committeeReviewId: 11,
            chairUserId: "chair-1",
            rationale: "Sufficient evidence.",
            evidenceLinks: [EntrustmentEvidenceLink.FromSnapshot(new CommitteeEvidence
            {
                Id = 1,
                ReviewId = 11,
                SourceType = CommitteeEvidenceSourceType.Activity,
                ActivityId = 42,
                SourceLabel = "Mini-CEX #42",
                Summary = "Completed."
            })]);

        Assert.Equal(EntrustmentDecisionStatus.Active, star.EffectiveStatusOn(LastDay));
        Assert.Equal(EntrustmentDecisionStatus.Expired, star.EffectiveStatusOn(LastDay.AddDays(1)));
        Assert.Equal(EntrustmentDecisionStatus.Active, star.Status); // reading changes nothing stored

        // 22:00 UTC on the 19th is already the 20th in South Africa: the job may mark it, and it reads Expired that day.
        star.MarkExpired(new DateTime(2026, 12, 19, 22, 0, 0, DateTimeKind.Utc));
        Assert.Equal(EntrustmentDecisionStatus.Expired, star.EffectiveStatusOn(LastDay.AddDays(1)));
    }
}
