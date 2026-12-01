using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Scheduling;
using Wombat.Domain.Activities;
using Wombat.Domain.Epas;

namespace Wombat.Infrastructure.Scheduling.Jobs;

/// <summary>
/// Nudges each assessor, daily, about the activities that have waited on them for more than
/// <see cref="DashboardThresholds.AssessorNudgeDays" /> days (5): one email per assessor listing them all.
/// </summary>
/// <remarks>
/// <para>
/// Whom the nudge does not write to (D50, T151) is <see cref="ReminderRecipientPolicy" />, shared with the other
/// periodic reminders since T240: not an id naming no account, not a deactivated account, not a user who opted out of
/// digest emails (the nudge is a digest), and not one with no address.
/// </para>
/// <para>
/// A nominee who has since lost the Assessor role or moved institution IS still nudged. The nominee gate (T102)
/// judges eligibility when the activity is handed to them, and lets them complete it afterwards; so this job
/// deliberately does not re-read <c>NomineeDirectory</c>, which would silence the one person able to act.
/// </para>
/// <para>
/// The number of days is one setting (T358, review 11), which the account page's help text and Waiting for assessors'
/// rule line ("Its assessor is emailed after 5.") read too, where three places used to write 5 by hand. A staff
/// member's reminder about one request (<c>SendActivityReminderCommand</c>) does not stop tonight's nudge listing it.
/// </para>
/// <para>
/// Each request is named by its type, its EPA code when one is set and its encounter date when its author declared one
/// (T403, M2), linked to its page, oldest first, at most ten (T4); the mail's days are this job's setting (K10). A send that
/// fails is logged with the nominee's id and counted at the end of the run's line, and the run goes on to the next nominee
/// (T274's mail half, K21).
/// </para>
/// <para>
/// Its line says whom it nudged, not whether they received it. A second line, once the mail worker has reported on every
/// nudge, counts those not delivered (<see cref="ScheduledJobMailTally" />, T283).
/// </para>
/// </remarks>
public sealed class AssessorPendingNudgeJob : IScheduledJob
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly int _nudgeDays;

    public AssessorPendingNudgeJob(IServiceScopeFactory scopeFactory, IOptions<DashboardThresholds> thresholds)
    {
        ArgumentNullException.ThrowIfNull(thresholds);
        _scopeFactory = scopeFactory;
        _nudgeDays = thresholds.Value.AssessorNudgeDays;
    }

    public string Key => "assessor-pending-nudge";
    public string CronExpression => "0 9 * * *";
    public string Description => $"Nudges assessors about activities waiting for their assessment for more than {_nudgeDays} days.";

    public async Task ExecuteAsync(ScheduledJobContext context, CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

        var cutoff = context.UtcNow.AddDays(-_nudgeDays);

        // Whom each activity waits on, by the reading the user page's waiting requests share (AwaitingNominees, T376,
        // flow 12, F6): awaiting a reviewer by its pinned workflow (ActivityWaiting, T297), so a request this mails about is
        // on the Coordinator's stalled card once it has waited the stall days, and named in a field, to mail. A move for a
        // role (a SpecialityAdmin's review of a teaching session) awaits a reviewer too, but names nobody to write to.
        var awaiting = await AwaitingNominees.LoadAsync(
            dbContext,
            // Waited since before the cutoff by the one clock, the newest move (T351): a save restarts no wait.
            dbContext.Set<Activity>().WaitingSinceBefore(cutoff),
            cancellationToken);

        // Oldest first (T403, R3-N02); the item's words by M2: the EPA only when set, the date only when declared.
        var pendingItems = awaiting
            .OrderBy(row => row.WaitingSince)
            .ThenBy(row => row.Activity.Id)
            .Select(row => new PendingItem(
                AssessorUserId: row.NomineeUserId,
                ActivityId: row.Activity.Id,
                ActivityTypeName: row.Activity.ActivityType.Name,
                EpaId: row.Activity.EpaId,
                DeclaredOn: row.Activity.ObservedOnSource == ObservationDateSource.Declared ? row.Activity.ObservedOn : null,
                TraineeUserId: row.Activity.SubjectUserId,
                DaysWaiting: (int)(context.UtcNow - row.WaitingSince).TotalDays))
            .ToList();

        var epaIds = pendingItems.Select(item => item.EpaId).OfType<int>().Distinct().ToList();
        var epaCodes = epaIds.Count == 0
            ? new Dictionary<int, string>()
            : await dbContext.Set<Epa>()
                .AsNoTracking()
                .Where(epa => epaIds.Contains(epa.Id))
                .ToDictionaryAsync(epa => epa.Id, epa => epa.Code, cancellationToken);
        var baseUrl = scope.ServiceProvider.GetService<IOptions<WombatOptions>>()?.Value.BaseUrl;

        // What became of each nudge is logged once the mail worker has reported on them all (T283).
        var mail = scope.ServiceProvider.GetRequiredService<ScheduledJobMailTally>().Start(nameof(AssessorPendingNudgeJob), context);
        try
        {
            var outcome = await NudgeAsync(
                dbContext, emailSender, mail, pendingItems, epaCodes, new NudgeWords(_nudgeDays, baseUrl), context.Logger, cancellationToken);

            // One line per run, whatever happened, so a quiet day and a day where every nominee was skipped read apart.
            // Each count follows its label, so the line reads right at 1 as well as at 0 or 2. Before the close, so that
            // it comes before the line counting what became of the nudges.
            context.Logger.LogInformation(
                "AssessorPendingNudgeJob: assessors nudged {NudgedCount} (activities {NudgedActivityCount}); nominees " +
                "skipped: no such account {UnknownUserCount}, deactivated {DeactivatedCount}, opted out of digest emails " +
                "{OptedOutCount}, no email address {NoEmailCount}. Sends failed {FailedCount}.",
                outcome.Nudged,
                outcome.NudgedActivities,
                outcome.Skipped[ReminderSkipReason.UnknownUser],
                outcome.Skipped[ReminderSkipReason.Deactivated],
                outcome.Skipped[ReminderSkipReason.OptedOut],
                outcome.Skipped[ReminderSkipReason.NoEmail],
                outcome.Failed);
        }
        finally
        {
            mail.Close();
        }
    }

    private static async Task<NudgeOutcome> NudgeAsync(
        IApplicationDbContext dbContext,
        IEmailSender emailSender,
        ScheduledJobMailRun mail,
        List<PendingItem> pendingItems,
        IReadOnlyDictionary<int, string> epaCodes,
        NudgeWords words,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        var outcome = new NudgeOutcome();
        if (pendingItems.Count == 0)
            return outcome;

        var grouped = pendingItems.GroupBy(p => p.AssessorUserId, StringComparer.Ordinal).ToList();
        var userIds = grouped.Select(g => g.Key)
            .Concat(pendingItems.Select(p => p.TraineeUserId))
            .Distinct()
            .ToList();

        var users = await ReminderRecipientPolicy.LoadAsync(dbContext, userIds, cancellationToken);

        foreach (var group in grouped)
        {
            // The shared reminder policy (T240), and nothing more: see the class remarks on who is NOT skipped.
            var nominee = users.GetValueOrDefault(group.Key);
            if (ReminderRecipientPolicy.SkipReasonFor(nominee) is { } reason)
            {
                outcome.Skipped.Add(reason);
                continue;
            }

            var items = group.Select(p =>
            {
                var traineeName = users.TryGetValue(p.TraineeUserId, out var trainee)
                    ? $"{trainee.FirstName} {trainee.LastName}"
                    : "Unknown trainee";
                return new PendingRequestItem(
                    p.ActivityId,
                    p.ActivityTypeName,
                    p.EpaId is int epaId ? epaCodes.GetValueOrDefault(epaId) : null,
                    p.DeclaredOn,
                    traineeName,
                    p.DaysWaiting);
            }).ToList();

            // One nominee's failed send never stops the run (T274's mail half, K21): logged by id, counted, and the next
            // nominee is still nudged.
            try
            {
                var email = AssessorPendingNudgeEmail.Build(nominee!.Email!, nominee.FirstName, items, words.NudgeDays, words.BaseUrl);
                await emailSender.SendAsync(mail.Keyed(email), cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "AssessorPendingNudgeJob: the nudge to user {UserId} could not be sent.", group.Key);
                outcome.Failed++;
                continue;
            }

            mail.HandedOver();
            outcome.Nudged++;
            outcome.NudgedActivities += items.Count;
        }

        return outcome;
    }

    /// <summary>One request a nominee waits on, as the run read it.</summary>
    private sealed record PendingItem(
        string AssessorUserId,
        int ActivityId,
        string ActivityTypeName,
        int? EpaId,
        DateOnly? DeclaredOn,
        string TraineeUserId,
        int DaysWaiting);

    /// <summary>What every nudge of the run says beside its items: the setting's days (K10) and the links' base (T17).</summary>
    private sealed record NudgeWords(int NudgeDays, string? BaseUrl);

    /// <summary>What a run did, for its one log line.</summary>
    private sealed class NudgeOutcome
    {
        public int Nudged { get; set; }

        public int NudgedActivities { get; set; }

        public int Failed { get; set; }

        public SkipTally<ReminderSkipReason> Skipped { get; } = new();
    }
}
