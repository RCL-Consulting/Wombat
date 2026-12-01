namespace Wombat.Domain.EntrustmentDecisions;

/// <summary>
/// A STAR's status as a reader sees it on a day (T405, flow 20, cdS7): an Active STAR whose expiry date is before that day
/// is Expired, whether or not the expiry job has marked it yet, by the rule <see cref="EntrustmentDecision.MarkExpired" />
/// applies. The portfolio's STAR tables, the certificate and Verify each call this; none re-derives it.
/// </summary>
public static class EntrustmentDecisionStatusRules
{
    /// <param name="status">The stored status.</param>
    /// <param name="expiresOn">The STAR's last day, or null for none.</param>
    /// <param name="today">The reader's day, on the South African calendar (<c>ProgrammeCalendar.DateOf</c>).</param>
    public static EntrustmentDecisionStatus EffectiveOn(EntrustmentDecisionStatus status, DateOnly? expiresOn, DateOnly today)
        => status == EntrustmentDecisionStatus.Active && expiresOn is { } lastDay && lastDay < today
            ? EntrustmentDecisionStatus.Expired
            : status;
}
