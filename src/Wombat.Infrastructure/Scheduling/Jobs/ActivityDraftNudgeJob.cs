using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Common.Options;
using Wombat.Application.Scheduling;
using Wombat.Domain.Activities;
using Wombat.Domain.Epas;

namespace Wombat.Infrastructure.Scheduling.Jobs;

/// <summary>
/// Reminds each trainee, daily, of their drafts untouched for <see cref="ReminderCadence.DraftUntouchedDays" /> (14) days:
/// one email per trainee listing them all, oldest first.
/// </summary>
/// <remarks>
/// <para>
/// Written to each draft's subject, through <see cref="ReminderRecipientPolicy" /> (T240). The reminder is a periodic,
/// unsolicited summary, so it counts as a digest: a trainee who opted out of digest emails is not sent it, and neither is
/// an account an administrator locked.
/// </para>
/// <para>
/// An erased trainee is never reached at all. Erasure keeps their drafts on the record but writes a pseudonym into each
/// one's subject (<see cref="Wombat.Infrastructure.DataRights.ErasureExecutor" />), and a pseudonym names no account, so
/// those drafts are counted under "no such account", not "deactivated".
/// </para>
/// <para>
/// Each draft is named by its type, its EPA code when one is set and its encounter date when its author declared one (T403,
/// M2). The 14 days are one constant, read by the cutoff and the mail's words alike (K10). A send that fails is logged with
/// the trainee's id and counted at the end of the run's line, and the run goes on (T274's mail half, K21).
/// </para>
/// <para>
/// Its line says whom it reminded, not whether they received it: the mail leaves after the run. A second line, once the
/// mail worker has reported on every reminder, counts those not delivered (<see cref="ScheduledJobMailTally" />, T283).
/// </para>
/// </remarks>
public sealed class ActivityDraftNudgeJob : IScheduledJob
{
    private readonly IServiceScopeFactory _scopeFactory;

    public ActivityDraftNudgeJob(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public string Key => "activity-draft-nudge";
    public string CronExpression => "0 7 * * *";
    public string Description => $"Reminds trainees about draft activities older than {ReminderCadence.DraftUntouchedDays} days.";

    public async Task ExecuteAsync(ScheduledJobContext context, CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

        // What became of each reminder is logged once the mail worker has reported on them all (T283).
        var mail = scope.ServiceProvider.GetRequiredService<ScheduledJobMailTally>().Start(nameof(ActivityDraftNudgeJob), context);
        try
        {
            var baseUrl = scope.ServiceProvider.GetService<IOptions<WombatOptions>>()?.Value.BaseUrl;
            await RemindAsync(context, dbContext, emailSender, mail, baseUrl, cancellationToken);
        }
        finally
        {
            mail.Close();
        }
    }

    private static async Task RemindAsync(
        ScheduledJobContext context,
        IApplicationDbContext dbContext,
        IEmailSender emailSender,
        ScheduledJobMailRun mail,
        string? baseUrl,
        CancellationToken cancellationToken)
    {
        var cutoff = context.UtcNow.AddDays(-ReminderCadence.DraftUntouchedDays);

        // Oldest first (R3-N05), with what M2's item line reads: the EPA's code only when one is set, the date only when it
        // was declared (T403).
        // T276: never a draft about an erased person (ErasedSubjects).
        var staleActivities = await ErasedSubjects.Exclude(dbContext.Set<Activity>(), ErasedSubjects.Pseudonyms(dbContext))
            .AsNoTracking()
            .Where(a => a.CurrentState == "draft" && a.UpdatedOn < cutoff)
            .OrderBy(a => a.UpdatedOn)
            .ThenBy(a => a.Id)
            .Select(a => new
            {
                a.Id,
                a.SubjectUserId,
                ActivityTypeName = a.ActivityType.Name,
                EpaCode = a.EpaId == null
                    ? null
                    : dbContext.Set<Epa>().Where(epa => epa.Id == a.EpaId).Select(epa => epa.Code).FirstOrDefault(),
                a.ObservedOn,
                a.ObservedOnSource,
                a.UpdatedOn
            })
            .ToListAsync(cancellationToken);

        var bySubject = staleActivities.GroupBy(a => a.SubjectUserId, StringComparer.Ordinal).ToList();
        var recipients = await ReminderRecipientPolicy.LoadAsync(dbContext, bySubject.Select(g => g.Key), cancellationToken);

        var reminded = 0;
        var remindedDrafts = 0;
        var skipped = new SkipTally<ReminderSkipReason>();
        var failed = 0;

        foreach (var drafts in bySubject)
        {
            var recipient = recipients.GetValueOrDefault(drafts.Key);
            if (ReminderRecipientPolicy.SkipReasonFor(recipient) is { } reason)
            {
                skipped.Add(reason);
                continue;
            }

            var items = drafts
                .Select(a => new StaleDraftItem(
                    a.Id,
                    a.ActivityTypeName,
                    a.EpaCode,
                    a.ObservedOnSource == ObservationDateSource.Declared ? a.ObservedOn : null,
                    (int)(context.UtcNow - a.UpdatedOn).TotalDays))
                .ToList();

            // One trainee's failed send never stops the run (T274's mail half, K21): logged by id, counted, and the next
            // trainee is still reminded.
            try
            {
                var email = DraftNudgeEmail.Build(recipient!.Email!, recipient.FirstName, items, baseUrl);
                await emailSender.SendAsync(mail.Keyed(email), cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                context.Logger.LogError(exception, "ActivityDraftNudgeJob: the reminder to user {UserId} could not be sent.", drafts.Key);
                failed++;
                continue;
            }

            mail.HandedOver();
            reminded++;
            remindedDrafts += items.Count;
        }

        // One line per run, whatever happened, as the assessor nudge logs (T151): a quiet day reads apart from a day on
        // which every trainee was skipped.
        context.Logger.LogInformation(
            "ActivityDraftNudgeJob: trainees reminded {RemindedCount} (drafts {RemindedDraftCount}); trainees skipped: " +
            "no such account {UnknownUserCount}, deactivated {DeactivatedCount}, opted out of digest emails " +
            "{OptedOutCount}, no email address {NoEmailCount}. Sends failed {FailedCount}.",
            reminded,
            remindedDrafts,
            skipped[ReminderSkipReason.UnknownUser],
            skipped[ReminderSkipReason.Deactivated],
            skipped[ReminderSkipReason.OptedOut],
            skipped[ReminderSkipReason.NoEmail],
            failed);
    }
}
