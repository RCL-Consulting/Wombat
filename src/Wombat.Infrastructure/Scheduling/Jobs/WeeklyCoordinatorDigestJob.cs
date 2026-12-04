using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Extensions;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Application.Features.Programme.Filing;
using Wombat.Application.Scheduling;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Curricula;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Domain.MultiSourceFeedback;
using Wombat.Infrastructure.Identity;

namespace Wombat.Infrastructure.Scheduling.Jobs;

/// <summary>
/// Mails each Coordinator, on Monday morning, the trainees at their institution who have filed nothing in 30 days, the
/// feedback campaigns there waiting on a review, and the committee reviews there scheduled this week.
/// </summary>
/// <remarks>
/// <para>
/// <b>The boundary is the recipient, not a request.</b> A push has no request principal, so no read gate runs on the way
/// out; until T117 the job built one body over every institution and mailed it to every coordinator in the country. Each
/// recipient is now judged as they would be signed in: their principal is built by the app's own claims factory
/// (<see cref="IUserClaimsPrincipalFactory{TUser}" />, <see cref="WombatUserClaimsPrincipalFactory" />) from their stored
/// roles, institution and speciality/sub-speciality scopes, and each list is narrowed by the rule the page showing the
/// same rows applies to that principal. No rule is restated here:
/// </para>
/// <list type="bullet">
/// <item>trainees: those whose record the recipient may read (<see cref="TraineeScopeResolver.ReadableAsync" />, T113),
/// keyed by where each trains (<c>TraineeProfile.InstitutionId</c> on the preferred profile); the inactive list is then
/// held to current trainees (<see cref="TraineeScopeResolver.WhichAreCurrentAsync" />, T284);</item>
/// <item>feedback campaigns: those the recipient runs (<see cref="MsfCampaignRules.WhereRunBy" />, the campaign list's
/// rule, which also keeps a recipient off campaigns about themselves);</item>
/// <item>committee reviews: those the recipient may open (<see cref="CommitteeReviewReadAccess.ReadableAsync" />,
/// the review page's ladder), on a panel run by their institution (<c>DecisionPanel.InstitutionId</c>).</item>
/// </list>
/// <para>
/// Every list is then held to the recipient's own institution, whatever wider reach another role lends them: this is an
/// institution's digest, so an Administrator who also coordinates is mailed their institution's roster, not the
/// country's. A Coordinator's reach under those rules is the whole institution (T182: the Coordinator arm of
/// <see cref="TraineeScopeResolver.IsAdministeredOrCoordinatedBy" /> does not read speciality claims), so a coordinator's
/// speciality or sub-speciality scopes neither narrow nor widen what they are sent; if that rule ever narrows, the digest
/// follows it.
/// </para>
/// <para>
/// <b>Only a current trainee is inactive.</b> The list names trainees who have logged nothing in 30 days, which is a
/// prompt to follow them up, and only someone in a programme now can be followed up: an active profile, on an account that
/// still holds Trainee and that no administrator has locked (<see cref="TraineeScopeResolver" />, T238, T268). Until T284 the
/// list read every holder of Trainee the recipient may read, so a trainee who had withdrawn and kept the role, or whose
/// account was locked, was listed as inactive every Monday for as long as the record stayed. A campaign about such a
/// trainee still waits on its review, and a review of them already scheduled still happens, so the other two lists are
/// not narrowed: a campaign or a review already under way is finished (<see cref="MsfCampaignRules.MayStartCampaignAboutAsync" />).
/// </para>
/// <para>
/// Some coordinators are sent nothing, counted by reason in the run's one log line. First, whoever the shared reminder
/// policy skips (<see cref="ReminderRecipientPolicy" />, T240): a deactivated account, one who opted out of digest emails
/// (this is the email that flag is named after), and one with no address. Then two of the digest's own: one with no
/// institution, who oversees nobody, rather than the national roster the job used to send; and one who holds Trainee
/// (<see cref="TraineeScopeResolver.ActsAsTrainee" />, T185), who reads no peer's record, and whose own is on their own
/// pages. An empty digest to either would say "no items requiring attention", which is not what the job knows.
/// </para>
/// <para>
/// That line says whom it wrote to, not whether they received it: the mail leaves after the run. A second line, once the
/// mail worker has reported on every digest, counts those not delivered (<see cref="ScheduledJobMailTally" />, T283).
/// </para>
/// <para>
/// <b>Filed nothing in 30 days</b> is Programme trainees' and the Coordinator's Home card's rule (<see cref="FilingMoments" />,
/// T358, E5): an activity counts once it has left draft (a recorded MSF included), and the 30 days start at the later of
/// the trainee's admission (<c>TraineeProfile.AdmittedOn</c>) and 30 South African days before the run, so a trainee
/// admitted last week is not listed. Until T358 it was any activity <i>created</i> about the trainee in 30 days, drafts and
/// cancelled requests included, and a trainee admitted the day before was listed.
/// </para>
/// <para>
/// <b>The mail</b> (T403, flow 19, R3-G01 to G03) names the institution, the run's moment and the eight South African days
/// from the run's day (T325: a run at 23:30 UTC on a Sunday reads Monday's week). Each list is typed: a registrar by their
/// profile and last filing, ordered as Programme trainees orders its Nothing filed view, never filed first, then the oldest
/// last filing, then by surname (K12 b); a campaign by its registrar, questionnaire and window; a review by its registrar,
/// kind and day. A recipient whose institution claim names no institution is skipped as having none. One coordinator's
/// failed send is logged by their id and counted at the end of the run's line, and the run goes on (T274's mail half, K21).
/// </para>
/// <para>
/// The activity table is read outside <c>ActivityReadScope.WhereReadableBy</c> (an Application extension over a
/// principal's stamps), and only for the moments current trainees filed (<see cref="FilingMoments.LastFiledAsync" />). No
/// activity reaches a mail; what a recipient is told is decided by the roster above, so the per-recipient boundary is the
/// roster, not a per-activity gate.
/// </para>
/// </remarks>
public sealed class WeeklyCoordinatorDigestJob : IScheduledJob
{
    private readonly IServiceScopeFactory _scopeFactory;

    public WeeklyCoordinatorDigestJob(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public string Key => "weekly-coordinator-digest";
    public string CronExpression => "0 8 * * 1";
    public string Description => "Sends weekly digest emails to Coordinators.";

    public async Task ExecuteAsync(ScheduledJobContext context, CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<WombatIdentityUser>>();
        var users = scope.ServiceProvider.GetRequiredService<IUserAdministrationService>();
        var claimsFactory = scope.ServiceProvider.GetRequiredService<IUserClaimsPrincipalFactory<WombatIdentityUser>>();

        var outcome = new DigestOutcome();
        var coordinators = await userManager.GetUsersInRoleAsync(WombatRoles.Coordinator);
        var baseUrl = scope.ServiceProvider.GetService<IOptions<WombatOptions>>()?.Value.BaseUrl;

        // What became of each digest is logged once the mail worker has reported on them all (T283).
        var mail = scope.ServiceProvider.GetRequiredService<ScheduledJobMailTally>().Start(nameof(WeeklyCoordinatorDigestJob), context);
        try
        {
            if (coordinators.Count > 0)
            {
                var facts = await ReadFactsAsync(dbContext, userManager, users, context.UtcNow, cancellationToken);

                foreach (var coordinator in coordinators)
                {
                    // The account first, so a locked or opted-out coordinator's principal is never even built.
                    if (ReminderRecipientPolicy.SkipReasonFor(ReminderRecipientPolicy.From(coordinator)) is { } accountReason)
                    {
                        outcome.SkippedAccounts.Add(accountReason);
                        continue;
                    }

                    // One coordinator's failed digest never stops the run (T274's mail half, K21): logged by id, counted, and
                    // the next coordinator is still sent theirs. Their own reads (the principal, the digest) are under the same
                    // catch as the send, so a read that fails for one coordinator fails only theirs (build review N5).
                    try
                    {
                        var recipient = await claimsFactory.CreateAsync(coordinator);
                        if (SkipReasonFor(recipient) is { } reason)
                        {
                            outcome.SkippedRecipients.Add(reason);
                            continue;
                        }

                        var institutionId = recipient.GetInstitutionId()!.Value;
                        if (facts.InstitutionNames.GetValueOrDefault(institutionId) is not { } institutionName)
                        {
                            // An institution claim naming no institution oversees nobody, as ProgrammeScope reads it.
                            outcome.SkippedRecipients.Add(DigestSkipReason.NoInstitution);
                            continue;
                        }

                        var digest = await DigestForAsync(dbContext, users, facts, recipient, institutionId, cancellationToken);

                        var email = CoordinatorDigestEmail.Build(
                            coordinator.Email!,
                            new CoordinatorDigestContent(
                                coordinator.FirstName,
                                institutionName,
                                context.UtcNow,
                                digest.NothingFiled,
                                digest.Campaigns,
                                digest.Reviews,
                                facts.FiledSince,
                                facts.WeekStart,
                                facts.WeekEnd),
                            baseUrl);
                        await emailSender.SendAsync(mail.Keyed(email), cancellationToken);
                    }
                    catch (Exception exception) when (exception is not OperationCanceledException)
                    {
                        context.Logger.LogError(
                            exception, "WeeklyCoordinatorDigestJob: the digest to user {UserId} could not be sent.", coordinator.Id);
                        outcome.Failed++;
                        continue;
                    }

                    mail.HandedOver();
                    outcome.Sent++;
                }
            }

            // One line per run, whatever happened, as the assessor nudge logs (T151). The reasons are in the order asked.
            // Before the close, so that it comes before the line counting what became of the digests.
            context.Logger.LogInformation(
                "WeeklyCoordinatorDigestJob: digests sent {SentCount}; coordinators skipped: deactivated {DeactivatedCount}, " +
                "opted out of digest emails {OptedOutCount}, no email address {NoEmailCount}, holds Trainee " +
                "{HoldsTraineeCount}, no institution {NoInstitutionCount}. Sends failed {FailedCount}.",
                outcome.Sent,
                outcome.SkippedAccounts[ReminderSkipReason.Deactivated],
                outcome.SkippedAccounts[ReminderSkipReason.OptedOut],
                outcome.SkippedAccounts[ReminderSkipReason.NoEmail],
                outcome.SkippedRecipients[DigestSkipReason.HoldsTrainee],
                outcome.SkippedRecipients[DigestSkipReason.NoInstitution],
                outcome.Failed);
        }
        finally
        {
            mail.Close();
        }
    }

    /// <summary>
    /// Why a coordinator the reminder policy lets through is still sent no digest, or null when they are sent one. One
    /// reason each, the first that applies in this order. Asked of the principal the app's claims factory builds for
    /// them, so it sees the roles and institution a sign-in would.
    /// </summary>
    internal static DigestSkipReason? SkipReasonFor(ClaimsPrincipal recipient)
    {
        if (TraineeScopeResolver.ActsAsTrainee(recipient))
        {
            return DigestSkipReason.HoldsTrainee;
        }

        return recipient.GetInstitutionId() is null ? DigestSkipReason.NoInstitution : null;
    }

    /// <summary>
    /// What is read once per run, for every institution. None of it reaches a mail until <see cref="DigestForAsync" />
    /// narrows it to one recipient.
    /// </summary>
    private static async Task<DigestFacts> ReadFactsAsync(
        IApplicationDbContext dbContext,
        UserManager<WombatIdentityUser> userManager,
        IUserAdministrationService users,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        // The South African day, for the 30 days and the week alike (T325): a run at 23:30 UTC on a Sunday is Monday's.
        var today = ProgrammeCalendar.DateOf(utcNow);
        var weekStart = today;
        var weekEnd = weekStart.AddDays(7);

        var trainees = await userManager.GetUsersInRoleAsync(WombatRoles.Trainee);
        var traineeNames = trainees.ToDictionary(
            trainee => trainee.Id,
            trainee => $"{trainee.FirstName} {trainee.LastName}",
            StringComparer.Ordinal);
        var traineeSurnames = trainees.ToDictionary(
            trainee => trainee.Id,
            trainee => (LastName: trainee.LastName ?? string.Empty, FirstName: trainee.FirstName ?? string.Empty),
            StringComparer.Ordinal);

        // Which of them are current trainees, by the one rule every list of the programme's trainees reads (T284): see the
        // class remarks. Only they can be inactive, so only their activities are asked about.
        var currentTraineeIds = await TraineeScopeResolver.WhichAreCurrentAsync(
            dbContext, users, traineeNames.Keys, cancellationToken);
        var traineeIds = currentTraineeIds.ToArray();

        // When each filed last, and nothing else about the activities, against the day each was admitted (E5): see the
        // class remarks. A current trainee's active profile is their preferred one, so its admission is theirs.
        var lastFiled = await FilingMoments.LastFiledAsync(dbContext, traineeIds, cancellationToken);
        var profiles = await TraineeScopeResolver.ActiveProfiles(dbContext)
            .AsNoTracking()
            .Where(profile => traineeIds.Contains(profile.UserId))
            .Select(profile => new { profile.UserId, profile.Id, profile.AdmittedOn })
            .ToDictionaryAsync(profile => profile.UserId, StringComparer.Ordinal, cancellationToken);
        var inactiveTrainees = traineeIds
            .Where(userId => profiles.TryGetValue(userId, out var profile) &&
                             FilingMoments.NothingFiled(
                                 profile.AdmittedOn,
                                 lastFiled.TryGetValue(userId, out var filed) ? filed : null,
                                 today))
            .ToDictionary(
                userId => userId,
                userId => new InactiveTrainee(
                    profiles[userId].Id,
                    lastFiled.TryGetValue(userId, out var filed) ? ProgrammeCalendar.DateOf(filed) : null),
                StringComparer.Ordinal);

        // Panel and members loaded, as the review read ladder requires.
        var reviewsThisWeek = await dbContext.Set<CommitteeReview>()
            .AsNoTracking()
            .Include(review => review.Panel)
                .ThenInclude(panel => panel.Members)
            .Where(review => review.ScheduledOn >= weekStart && review.ScheduledOn <= weekEnd &&
                             review.State == CommitteeReviewState.Scheduled)
            .ToListAsync(cancellationToken);

        var reviewTraineeIds = reviewsThisWeek.Select(review => review.TraineeUserId).Distinct().ToArray();
        var reviewTraineeNames = await dbContext.Set<WombatIdentityUser>()
            .AsNoTracking()
            .Where(user => reviewTraineeIds.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, user => $"{user.FirstName} {user.LastName}", cancellationToken);

        var institutionNames = await dbContext.Set<Institution>()
            .AsNoTracking()
            .ToDictionaryAsync(institution => institution.Id, institution => institution.Name, cancellationToken);

        return new DigestFacts(
            traineeNames,
            traineeSurnames,
            currentTraineeIds,
            inactiveTrainees,
            reviewsThisWeek,
            reviewTraineeNames,
            institutionNames,
            today.AddDays(-FilingMoments.WindowDays),
            weekStart,
            weekEnd);
    }

    /// <summary>
    /// One recipient's three lists: the per-recipient boundary the class remarks describe. Every row is admitted by the
    /// rule its own page applies to <paramref name="recipient" />, and is at <paramref name="institutionId" />, theirs.
    /// </summary>
    private static async Task<Digest> DigestForAsync(
        IApplicationDbContext dbContext,
        IUserAdministrationService users,
        DigestFacts facts,
        ClaimsPrincipal recipient,
        int institutionId,
        CancellationToken cancellationToken)
    {
        // The trainees this recipient may read who train at their institution: T113's ladder, then the digest's own
        // institution bound, which is a narrowing only.
        var readable = await TraineeScopeResolver.ReadableAsync(dbContext, recipient, cancellationToken);
        var roster = readable
            .Where(entry => entry.Value.InstitutionId == institutionId)
            .Select(entry => entry.Key)
            .ToArray();

        // Programme trainees' Nothing filed order (ProgrammeRosterReader.Order, K12 b): never filed first, then the oldest
        // last filing, then by surname, first name and id, so a tie reads as the page does.
        var nothingFiled = roster
            .Where(facts.CurrentTraineeIds.Contains)
            .Where(facts.InactiveTrainees.ContainsKey)
            .Where(facts.TraineeNames.ContainsKey)
            .OrderBy(userId => facts.InactiveTrainees[userId].LastFiledOn ?? DateOnly.MinValue)
            .ThenBy(userId => Surname(facts, userId), StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(userId => facts.TraineeSurnames[userId].FirstName, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(userId => userId, StringComparer.Ordinal)
            .Select(userId => new DigestRegistrar(
                facts.InactiveTrainees[userId].ProfileId,
                facts.TraineeNames[userId],
                facts.InactiveTrainees[userId].LastFiledOn))
            .ToList();

        var campaignRows = await dbContext.Set<MsfCampaign>()
            .AsNoTracking()
            .Where(campaign => campaign.State == MsfCampaignState.UnderReview)
            .WhereRunBy(recipient)
            // T153, D63: the campaigns raised at this institution, by the stamp the campaign list reads too, not by where
            // their trainees train now: one whose trainee has moved on stays in the digest of the institution that runs it.
            .Where(campaign => campaign.InstitutionId == institutionId)
            .OrderBy(campaign => campaign.Id)
            .Select(campaign => new
            {
                campaign.Id,
                campaign.SubjectUserId,
                QuestionnaireName = campaign.Template.Name,
                campaign.OpensOn,
                campaign.ClosesOn
            })
            .ToListAsync(cancellationToken);
        // A campaign about someone who no longer holds Trainee still waits on its review (the class remarks): named from
        // the directory, as the reviews' registrars are.
        var unnamed = campaignRows.Select(campaign => campaign.SubjectUserId)
            .Where(userId => !facts.TraineeNames.ContainsKey(userId))
            .Distinct()
            .ToList();
        var otherNames = unnamed.Count == 0
            ? new Dictionary<string, string>()
            : await dbContext.Set<WombatIdentityUser>()
                .AsNoTracking()
                .Where(user => unnamed.Contains(user.Id))
                .ToDictionaryAsync(user => user.Id, user => $"{user.FirstName} {user.LastName}", cancellationToken);
        var campaigns = campaignRows
            .Select(campaign => new DigestCampaign(
                campaign.Id,
                facts.TraineeNames.GetValueOrDefault(campaign.SubjectUserId)
                    ?? otherNames.GetValueOrDefault(campaign.SubjectUserId)
                    ?? "Unknown trainee",
                campaign.QuestionnaireName,
                campaign.OpensOn,
                campaign.ClosesOn))
            .ToList();

        var reviewsAtInstitution = facts.ReviewsThisWeek
            .Where(review => review.Panel.InstitutionId == institutionId)
            .ToList();
        var readableReviews = await CommitteeReviewReadAccess.ReadableAsync(
            dbContext, users, recipient, reviewsAtInstitution, cancellationToken);

        var reviews = readableReviews
            .OrderBy(review => review.ScheduledOn)
            .ThenBy(review => review.Id)
            .Select(review => new DigestReview(
                review.Id,
                facts.ReviewTraineeNames.GetValueOrDefault(review.TraineeUserId) ?? "Unknown trainee",
                CommitteeDecisionWording.ReviewInSentence(review.ReviewType, review.IsFormative),
                review.ScheduledOn))
            .ToList();

        return new Digest(nothingFiled, campaigns, reviews);
    }

    /// <summary>What a registrar sorts by first: the surname, else the name shown (as <c>ThenBySurname</c> reads it).</summary>
    private static string Surname(DigestFacts facts, string userId)
        => !string.IsNullOrWhiteSpace(facts.TraineeSurnames[userId].LastName)
            ? facts.TraineeSurnames[userId].LastName.Trim()
            : facts.TraineeNames[userId];

    /// <summary>The digest's own reasons, asked after <see cref="ReminderSkipReason" />'s.</summary>
    internal enum DigestSkipReason
    {
        HoldsTrainee,
        NoInstitution
    }

    private sealed record DigestFacts(
        IReadOnlyDictionary<string, string> TraineeNames,
        IReadOnlyDictionary<string, (string LastName, string FirstName)> TraineeSurnames,
        IReadOnlySet<string> CurrentTraineeIds,
        IReadOnlyDictionary<string, InactiveTrainee> InactiveTrainees,
        IReadOnlyList<CommitteeReview> ReviewsThisWeek,
        IReadOnlyDictionary<string, string> ReviewTraineeNames,
        IReadOnlyDictionary<int, string> InstitutionNames,
        DateOnly FiledSince,
        DateOnly WeekStart,
        DateOnly WeekEnd);

    /// <summary>A current trainee with nothing filed in 30 days: their active profile and last filing's day, if any.</summary>
    private sealed record InactiveTrainee(int ProfileId, DateOnly? LastFiledOn);

    private sealed record Digest(
        IReadOnlyList<DigestRegistrar> NothingFiled,
        IReadOnlyList<DigestCampaign> Campaigns,
        IReadOnlyList<DigestReview> Reviews);

    private sealed class DigestOutcome
    {
        public int Sent { get; set; }

        public SkipTally<ReminderSkipReason> SkippedAccounts { get; } = new();

        public SkipTally<DigestSkipReason> SkippedRecipients { get; } = new();

        public int Failed { get; set; }
    }
}
