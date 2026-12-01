using Wombat.Domain.EntrustmentDecisions;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// Section 1's data (T405, flow 20, lane A): every STAR the trainee holds or held, each with its status on the record day,
/// and the scales their levels are on (Q23). Not limited by the export's period: a STAR is a standing decision.
/// </summary>
/// <param name="Stars">Every STAR on record, in any order: <see cref="InForce" /> and <see cref="NoLongerInForce" /> order them.</param>
/// <param name="Levels">The scales the STARs' levels are on, for the keys; null prints no key.</param>
internal sealed record StarsSectionData(IReadOnlyList<StarRow> Stars, PortfolioLevelScales? Levels = null)
{
    /// <summary>
    /// The STARs in force on the record day, by EPA code (<see cref="ReportOrder.Text" />), then issue day, then id (T25,
    /// cdS5).
    /// </summary>
    public IReadOnlyList<StarRow> InForce => Stars
        .Where(star => star.Status == EntrustmentDecisionStatus.Active)
        .OrderBy(star => star.EpaCode, ReportOrder.Text)
        .ThenBy(star => star.IssuedOn)
        .ThenBy(star => star.Id)
        .ToList();

    /// <summary>The STARs no longer in force on the record day, by EPA code, then id (T25, cdS5).</summary>
    public IReadOnlyList<StarRow> NoLongerInForce => Stars
        .Where(star => star.Status != EntrustmentDecisionStatus.Active)
        .OrderBy(star => star.EpaCode, ReportOrder.Text)
        .ThenBy(star => star.Id)
        .ToList();
}

/// <summary>One STAR as section 1 prints it.</summary>
/// <param name="Id">The STAR's number, "#n" (T8): the decision's id.</param>
/// <param name="Level">The authorised level's label, as stored (M1).</param>
/// <param name="ScaleId">The scale the level is on: which key describes it (Q23).</param>
/// <param name="ReviewId">The issuing review (<see cref="EntrustmentDecision.IssuedByCommitteeReviewId" />, cdN1): "Decided at".</param>
/// <param name="Status">The status on the record day (cdS7): an Active STAR past its expiry reads Expired.</param>
/// <param name="Since">The day it stopped being in force; null while in force.</param>
/// <param name="WhatHappened">Why it is no longer in force, in the record's words (T7, cdS10); empty while in force.</param>
internal sealed record StarRow(
    int Id,
    string EpaCode,
    string EpaTitle,
    string Level,
    int ScaleId,
    DateOnly IssuedOn,
    DateOnly? ExpiresOn,
    int ReviewId,
    EntrustmentDecisionStatus Status,
    DateOnly? Since,
    string WhatHappened);
