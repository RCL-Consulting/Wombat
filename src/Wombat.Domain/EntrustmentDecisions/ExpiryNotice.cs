namespace Wombat.Domain.EntrustmentDecisions;

/// <summary>
/// The last expiry notice a STAR's trainee was sent (T403, Q10, Q20): none, the one at 30 days, or the one at 7 days.
/// Stored as its number on <see cref="EntrustmentDecision.ExpiryNoticeSent" />. The order is the stages' order, so a
/// stage is due only when it is above the one stored.
/// </summary>
public enum ExpiryNotice
{
    None = 0,
    ThirtyDays = 1,
    SevenDays = 2
}

/// <summary>
/// When a STAR's expiry notice is due (T403, Q10, Q20): the one rule the expiry job and its tests read. A notice at 30 days
/// and one at 7 days before the last day, once each; a run sends only the highest stage passed and not yet sent, so a STAR
/// issued with 5 days left gets the 7-day notice alone.
/// </summary>
public static class ExpiryNotices
{
    /// <summary>The first notice's threshold: 30 days or fewer left.</summary>
    public const int ThirtyDayThreshold = 30;

    /// <summary>The second notice's threshold: 7 days or fewer left.</summary>
    public const int SevenDayThreshold = 7;

    /// <summary>
    /// The stage due on <paramref name="today" /> for a STAR whose last day is <paramref name="expiresOn" />:
    /// <see cref="ExpiryNotice.SevenDays" /> from 7 days left to its last day, <see cref="ExpiryNotice.ThirtyDays" /> from
    /// 30 days left to 8, else <see cref="ExpiryNotice.None" /> (more than 30 days left, or already past its last day).
    /// </summary>
    public static ExpiryNotice Due(DateOnly expiresOn, DateOnly today)
    {
        var daysLeft = expiresOn.DayNumber - today.DayNumber;
        return daysLeft switch
        {
            < 0 => ExpiryNotice.None,
            <= SevenDayThreshold => ExpiryNotice.SevenDays,
            <= ThirtyDayThreshold => ExpiryNotice.ThirtyDays,
            _ => ExpiryNotice.None
        };
    }
}
