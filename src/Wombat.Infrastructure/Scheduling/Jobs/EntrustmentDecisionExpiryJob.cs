using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Scheduling;
using Wombat.Domain.Curricula;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Domain.Epas;
using Wombat.Infrastructure.Identity;

namespace Wombat.Infrastructure.Scheduling.Jobs;

/// <summary>
/// Expires the STARs past their last day, and mails each trainee a STAR's notices: at 30 days and at 7 days before it
/// expires, and once when it expires (T403, flow 19, Q10, Q20; R3-S03 to S05).
/// </summary>
/// <remarks>
/// <para>
/// <b>One notice per run, the highest stage passed and not yet sent</b> (Q20). <see cref="ExpiryNotices.Due" /> names the
/// stage a STAR is in on the run's day; it is sent when it is above <see cref="EntrustmentDecision.ExpiryNoticeSent" />,
/// and only the stage sent is recorded. So a STAR issued with 19 days left gets the 30-day notice at its next run and the
/// 7-day one a fortnight later, and one issued with 5 days left gets the 7-day notice alone: never the same stage twice,
/// and never two notices in one run.
/// </para>
/// <para>
/// <b>Who is skipped</b> (T389): a trainee whose account <c>AccountNotices</c> would skip, missing, deactivated (an
/// administrator's lock or an erasure, <see cref="UserDeactivation.IsDeactivated" />, never a sign-in lockout of minutes)
/// or without an address. A skipped stage is not recorded, so an account reactivated while the stage is still due gets it
/// at the next run. The expired notice is the run that marks the STAR expired: it is sent then or never (a STAR expires
/// once). The notices are not digests, so the reminder opt-out is not read.
/// </para>
/// <para>
/// <b>A failed send</b> is logged with the trainee's id and counted at the end of the run's line, its stage left
/// unrecorded for the next run, and the run goes on (T274's mail half, K21).
/// </para>
/// <para>
/// "Today" is the South African day, as My authorisations reads a STAR's expiry (T325): a run between South African
/// midnight and 02:00 SAST (a Run now) expires what expired there yesterday, and counts days from there (T366, G5).
/// </para>
/// </remarks>
public sealed class EntrustmentDecisionExpiryJob : IScheduledJob
{
    private readonly IServiceScopeFactory _scopeFactory;

    public EntrustmentDecisionExpiryJob(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public string Key => "entrustment-decision-expiry";
    public string CronExpression => "30 3 * * *";

    public string Description =>
        "Expires STARs past their last day, and mails each trainee a notice at 30 days and at 7 days before, and once when it expires.";

    public async Task ExecuteAsync(ScheduledJobContext context, CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
        var baseUrl = scope.ServiceProvider.GetService<IOptions<WombatOptions>>()?.Value.BaseUrl;

        var today = ProgrammeCalendar.DateOf(context.UtcNow);
        var windowEnd = today.AddDays(ExpiryNotices.ThirtyDayThreshold);

        var expired = await dbContext.Set<EntrustmentDecision>()
            .Include(d => d.Epa)
            .Where(d => d.Status == EntrustmentDecisionStatus.Active
                && d.ExpiresOn.HasValue
                && d.ExpiresOn.Value < today)
            .ToListAsync(cancellationToken);

        foreach (var decision in expired)
        {
            decision.MarkExpired(context.UtcNow);
        }

        // Within 30 days, and due a stage above the one sent (Q20): read in memory, the stage being the Domain's one rule.
        var dueSoon = (await dbContext.Set<EntrustmentDecision>()
            .Include(d => d.Epa)
            .Where(d => d.Status == EntrustmentDecisionStatus.Active
                && d.ExpiresOn.HasValue
                && d.ExpiresOn.Value >= today
                && d.ExpiresOn.Value <= windowEnd)
            .ToListAsync(cancellationToken))
            .Where(d => ExpiryNotices.Due(d.ExpiresOn!.Value, today) > d.ExpiryNoticeSent)
            .ToList();

        var traineeUserIds = expired.Select(d => d.TraineeUserId)
            .Concat(dueSoon.Select(d => d.TraineeUserId))
            .Distinct()
            .ToList();
        var trainees = await dbContext.Set<WombatIdentityUser>()
            .AsNoTracking()
            .Where(u => traineeUserIds.Contains(u.Id))
            .Select(u => new { u.Id, u.Email, u.LockoutEnd })
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var levelIds = expired.Concat(dueSoon).Select(d => d.AuthorisedLevelId).Distinct().ToList();
        var levelLabels = await dbContext.Set<EntrustmentLevel>()
            .AsNoTracking()
            .Where(level => levelIds.Contains(level.Id))
            .ToDictionaryAsync(level => level.Id, level => level.Label, cancellationToken);

        var tally = new NoticeTally();

        foreach (var decision in expired)
        {
            var account = trainees.GetValueOrDefault(decision.TraineeUserId);
            if (AddressOf(account?.Email, account?.LockoutEnd, account is not null) is not { } address)
            {
                // A STAR expires once: a skipped expired notice is not sent again (T389).
                tally.Skipped++;
                continue;
            }

            var sent = await TrySendAsync(
                () => EntrustmentDecisionExpiredEmail.Build(
                    address,
                    decision.Epa?.Code ?? string.Empty,
                    decision.Epa?.Title ?? string.Empty,
                    levelLabels.GetValueOrDefault(decision.AuthorisedLevelId),
                    decision.ExpiresOn!.Value,
                    baseUrl),
                decision.TraineeUserId);
            if (sent)
            {
                tally.ExpiredSent++;
            }
        }

        foreach (var decision in dueSoon)
        {
            var account = trainees.GetValueOrDefault(decision.TraineeUserId);
            if (AddressOf(account?.Email, account?.LockoutEnd, account is not null) is not { } address)
            {
                // Not recorded: a reactivated account gets the stage at the next run while it is still due (T389).
                tally.Skipped++;
                continue;
            }

            var stage = ExpiryNotices.Due(decision.ExpiresOn!.Value, today);
            var sent = await TrySendAsync(
                () => EntrustmentDecisionExpiringReminderEmail.Build(
                    address,
                    decision.Epa?.Code ?? string.Empty,
                    decision.Epa?.Title ?? string.Empty,
                    levelLabels.GetValueOrDefault(decision.AuthorisedLevelId),
                    decision.ExpiresOn.Value,
                    today,
                    baseUrl),
                decision.TraineeUserId);
            if (sent)
            {
                // Only the stage actually sent (Q20): RecordExpiryNotice refuses one not above the stored stage.
                decision.RecordExpiryNotice(stage);
                tally.ReminderSent++;
            }
        }

        if (expired.Count > 0 || tally.ReminderSent > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        // The line's words before T403 are kept (the runbook's Actuals quote them); the skipped and failed counts follow.
        context.Logger.LogInformation(
            "EntrustmentDecisionExpiryJob: expired {ExpiredCount} decisions (sent {ExpiredEmailCount}), reminded {ReminderCount} " +
            "expiring soon (sent {ReminderEmailCount}). Trainees skipped {SkippedCount}. Sends failed {FailedCount}.",
            expired.Count, tally.ExpiredSent, dueSoon.Count, tally.ReminderSent, tally.Skipped, tally.Failed);

        // One send, caught (T274's mail half): a failure is logged by the trainee's id, never an address, and the run goes on.
        async Task<bool> TrySendAsync(Func<Wombat.Application.Common.Email.EmailMessage> build, string traineeUserId)
        {
            try
            {
                await emailSender.SendAsync(build(), cancellationToken);
                return true;
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                context.Logger.LogError(
                    exception, "EntrustmentDecisionExpiryJob: the notice to user {UserId} could not be sent.", traineeUserId);
                tally.Failed++;
                return false;
            }
        }
    }

    /// <summary>
    /// The address to write to, or null for an account <c>AccountNotices</c> would skip: missing, deactivated (T389: an
    /// administrator's lock or an erasure, not a sign-in lockout of minutes), or without an address.
    /// </summary>
    private static string? AddressOf(string? email, DateTimeOffset? lockoutEnd, bool exists)
        => !exists || UserDeactivation.IsDeactivated(lockoutEnd) || string.IsNullOrWhiteSpace(email) ? null : email;

    private sealed class NoticeTally
    {
        public int ExpiredSent { get; set; }

        public int ReminderSent { get; set; }

        public int Skipped { get; set; }

        public int Failed { get; set; }
    }
}
