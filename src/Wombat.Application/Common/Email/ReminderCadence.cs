namespace Wombat.Application.Common.Email;

/// <summary>
/// How long a draft waits before its author is reminded (T403, flow 19, K10): read by the draft reminder's job and its
/// mail, and by My data rights' Reminder emails help, so the three cannot name different days. The assessor's nudge reads
/// its own days from <c>DashboardThresholds.AssessorNudgeDays</c>, a setting.
/// </summary>
public static class ReminderCadence
{
    /// <summary>A draft untouched for this many days is in its author's draft reminder.</summary>
    public const int DraftUntouchedDays = 14;
}
