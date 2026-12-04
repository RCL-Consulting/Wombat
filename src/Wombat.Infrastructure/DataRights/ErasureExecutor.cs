using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Wombat.Application.Features.Curricula;
using Wombat.Application.Features.DataRights;
using Wombat.Application.Features.Invitations;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Curricula;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Domain.DataRights;
using Wombat.Domain.Identity;
using Wombat.Domain.Invitations;
using Wombat.Domain.MultiSourceFeedback;
using Wombat.Domain.Reporting;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;

namespace Wombat.Infrastructure.DataRights;

/// <summary>
/// Erases a data subject: every reference to them is moved to a pseudonym no account holds, and their account keeps no
/// name, address, password, role or login (T026).
/// </summary>
/// <remarks>
/// <para>
/// What was open about the person is ended, and what was settled is kept under the pseudonym (T258). Ended: every trainee
/// profile, deactivated on the erasure day; every committee review still open (<see cref="CommitteeReview.OpenStates" />),
/// withdrawn with its reason, and the decisions staged at it removed, since only ratifying issues one; and every multi-source
/// feedback campaign about them not yet released, withdrawn, which anonymises its invitations. Kept: ratified reviews and
/// their appeals, issued STARs, released feedback reports, activities and progress. Until T258 only the first profile moved,
/// it stayed active, and the open reviews and campaigns ran on under the pseudonym, so a panel could still ratify a review
/// and a release could still write activities about someone who had left.
/// </para>
/// <para>
/// All of it or none of it: the work runs in one transaction, and a failure leaves nothing tracked, since the audit
/// pipeline writes its failure row through this same context and would otherwise commit what was still tracked, the
/// request's approval with it. So a refused erasure leaves the request as it was, to be approved again. The request's
/// approval and completion are written inside this transaction too, with everything else: the approving handler
/// marks both before it calls this, so no erasure stands under a request left merely approved.
/// </para>
/// <para>
/// A row about the person that changed between being read here and the save (a review ratified, a campaign closed by
/// the auto-close job, the account updated, the request itself withdrawn) fails the save on its concurrency token. That
/// is refused as <see cref="PersonChanged" /> (a <see cref="DataRightsRefusedException" />, T387), carrying EF's
/// exception inside, rather than as EF's own message about row counts. The account's conflict arrives differently:
/// Identity's user store catches EF's exception and returns a failed result.
/// Every Identity write's result is checked (T156): a conflict is refused as <see cref="PersonChanged" /> too, and any
/// other refusal fails the erasure naming the step, so no erased account keeps a role or an institutional sign-in.
/// </para>
/// </remarks>
public sealed class ErasureExecutor : IErasureExecutor
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<WombatIdentityUser> _userManager;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<ErasureExecutor> _logger;

    /// <param name="logger">Where an activity whose pinned version cannot be read is reported, by its id alone (T276).</param>
    public ErasureExecutor(
        ApplicationDbContext dbContext,
        UserManager<WombatIdentityUser> userManager,
        TimeProvider? timeProvider = null,
        ILogger<ErasureExecutor>? logger = null)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _timeProvider = timeProvider ?? TimeProvider.System;
        _logger = logger ?? NullLogger<ErasureExecutor>.Instance;
    }

    public async Task<ErasureOutcome> ExecuteAsync(
        DataRightsRequest request,
        string pseudonymSalt,
        CancellationToken cancellationToken)
    {
        // Raw UPDATEs run beside the tracked changes, and UserManager saves this context several times on the way, so
        // without a transaction a failure part-way would leave the person half erased.
        await using var transaction = _dbContext.Database.CurrentTransaction is null
            ? await _dbContext.Database.BeginTransactionAsync(cancellationToken)
            : null;

        try
        {
            var record = await EraseAsync(request, pseudonymSalt, cancellationToken);
            if (transaction is not null)
            {
                await transaction.CommitAsync(cancellationToken);
            }

            return record;
        }
        catch (DbUpdateConcurrencyException exception)
        {
            // As below, and said in words: EF's message names row counts. Carried inside, so the audit pipeline still sees
            // a refused save (T201). Typed (T387), so the page maps the reason, and the approving handler reads the request
            // again to tell its own withdrawal or decision from a change to something else about the person.
            _dbContext.ChangeTracker.Clear();
            throw new DataRightsRefusedException(DataRightsRefusal.PersonChanged, PersonChanged, exception);
        }
        catch
        {
            // The transaction rolls back when it is disposed. What is still tracked goes too: the audit pipeline saves this
            // context from its catch (the audit trap), and would commit it, and the request's approval, without the rest.
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    /// <summary>
    /// Deletes every recorded leave (T139, <see cref="TraineeLeave" />) of <paramref name="profiles" />, loaded with their leave,
    /// directly as rows, and leaves each profile's stored expected completion as it is. The erasure's step for the leave, apart
    /// so a test can run it on a context with no transactions.
    /// </summary>
    public static void ForgetLeave(ApplicationDbContext dbContext, IEnumerable<TraineeProfile> profiles)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        ArgumentNullException.ThrowIfNull(profiles);
        dbContext.Set<TraineeLeave>().RemoveRange(profiles.SelectMany(profile => profile.Leave).ToList());
    }

    /// <summary>
    /// The refusal when something about the person changed while they were being erased: nothing is erased, and the
    /// request stays as it was, to be approved again (T258 review).
    /// </summary>
    public const string PersonChanged = DataRightsRefusalSentences.PersonChanged;

    private async Task<ErasureOutcome> EraseAsync(
        DataRightsRequest request,
        string pseudonymSalt,
        CancellationToken cancellationToken)
    {
        var userId = request.RequesterUserId;
        var pseudonym = GeneratePseudonym(userId, pseudonymSalt);
        var retentionReasons = new List<string>();
        var utcNow = _timeProvider.GetUtcNow().UtcDateTime;

        // The erasure day on the South African calendar: the last day of every profile it ends (T258, D49).
        var erasedOn = ProgrammeCalendar.DateOf(utcNow);
        var erasedText = DataRightsLabels.ErasedText(erasedOn);

        // T276: the person's account row, held until this commits, before anything about them is read. Scheduling a review,
        // creating a campaign and admitting hold the same row (IPersonErasureLock), so a record created while this runs
        // either lands first, and is read and ended below, or waits, and then finds the person erased and is refused.
        await LockPersonAsync(userId, cancellationToken);

        // Read before the account is cleared below: the address the person is invited and asked for feedback by.
        var personEmail = await _dbContext.Users
            .Where(user => user.Id == userId)
            .Select(user => user.Email)
            .SingleOrDefaultAsync(cancellationToken);

        // --- Activities: pseudonymise subject and author ---
        var activitiesAsSubject = await _dbContext.Set<Activity>()
            .Where(a => a.SubjectUserId == userId)
            .ToListAsync(cancellationToken);

        // T276: each still in its workflow is withdrawn by the move its author could have made to withdraw it
        // (Workflow.AuthorsWithdrawal), recorded on its history with the erasure's words and whoever approved the erasure
        // as its actor, so no assessor completes it and nothing credits the pseudonym. A workflow that declares no such
        // move from the activity's state leaves it where it is, and ActivityService refuses every move and save on it
        // (ActivityFilingRules.SubjectErased). Written through the tracker: an activity carries an xmin token (T344), and
        // one changed elsewhere meanwhile fails the save below, refused as PersonChanged.
        var pinned = await PinnedFlowsAsync(activitiesAsSubject, cancellationToken);
        // Never the person's own id: an Administrator who approved their own erasure is recorded as the pseudonym, as every
        // other row that named them is.
        var withdrawnBy = request.DecidedByUserId is { } decider && !string.Equals(decider, userId, StringComparison.Ordinal)
            ? decider
            : pseudonym;
        var activitiesWithdrawn = 0;
        foreach (var activity in activitiesAsSubject)
        {
            if (!pinned.ContainsKey((activity.ActivityTypeId, activity.SchemaVersion)))
            {
                LogUnreadablePin(activity.Id);
            }

            if (pinned.TryGetValue((activity.ActivityTypeId, activity.SchemaVersion), out var flow) &&
                IsInFlight(flow.Workflow, activity.CurrentState) &&
                flow.Workflow.AuthorsWithdrawal(
                    activity.CurrentState,
                    subjectIsCreator: string.Equals(activity.CreatedByUserId, userId, StringComparison.Ordinal)) is { } withdrawal)
            {
                activity.ApplyTransition(flow.Workflow, withdrawal.Key, withdrawnBy, activity.DataJson, erasedText, utcNow);
                activitiesWithdrawn++;
            }

            activity.SubjectUserId = pseudonym;
        }

        var activitiesAsCreator = await _dbContext.Set<Activity>()
            .Where(a => a.CreatedByUserId == userId)
            .ToListAsync(cancellationToken);
        foreach (var activity in activitiesAsCreator)
            activity.CreatedByUserId = pseudonym;

        if (activitiesAsSubject.Count > 0 || activitiesAsCreator.Count > 0)
            retentionReasons.Add("ratified_assessment_record");

        // --- Nominee ids in activity data (T276) ---
        // An activity names a person in its data where a nominee field holds their id: the assessor asked, a supervisor.
        // The database finds the activities whose data, now or in a history row's snapshot, holds the id as any top-level
        // value; which of those values is a nominee's is ActorFieldRules' to say, against each activity's pinned version,
        // so a free-text field that happens to equal the id is left alone. Rewritten through the tracker, never raw SQL.
        await RenameNomineesAsync(userId, pseudonym, cancellationToken);

        // --- Activity transitions ---
        var transitions = await _dbContext.Set<ActivityTransition>()
            .Where(t => t.ActorUserId == userId)
            .ToListAsync(cancellationToken);
        foreach (var transition in transitions)
            transition.ActorUserId = pseudonym;

        // --- Activity reminders (T358, review 1): who sent one, and the assessor it was sent to ---
        var reminders = await _dbContext.Set<ActivityReminder>()
            .Where(r => r.SentByUserId == userId || r.AssessorUserId == userId)
            .ToListAsync(cancellationToken);
        foreach (var reminder in reminders)
        {
            if (reminder.SentByUserId == userId)
                reminder.SentByUserId = pseudonym;
            if (reminder.AssessorUserId == userId)
                reminder.AssessorUserId = pseudonym;
        }

        // --- Activity types (owner/staging) ---
        var activityTypes = await _dbContext.Set<ActivityType>()
            .Where(at => at.OwnerUserId == userId || at.StagingUpdatedByUserId == userId)
            .ToListAsync(cancellationToken);
        foreach (var activityType in activityTypes)
        {
            if (activityType.OwnerUserId == userId)
                activityType.OwnerUserId = pseudonym;
            if (activityType.StagingUpdatedByUserId == userId)
                activityType.StagingUpdatedByUserId = pseudonym;
        }

        // --- Activity type versions ---
        var activityTypeVersions = await _dbContext.Set<ActivityTypeVersion>()
            .Where(v => v.PublishedByUserId == userId)
            .ToListAsync(cancellationToken);
        foreach (var version in activityTypeVersions)
            version.PublishedByUserId = pseudonym;

        // --- Committee reviews: pseudonymise trainee and actor references ---
        // CommitteeReview.StartedByUserId and RatifiedByUserId are private set — use raw SQL.
        //
        // Before the tracked load below, deliberately: a review carries an xmin concurrency token (T131), and a raw
        // UPDATE of a row already loaded would move its xmin under the tracker, so the save at the end would find the
        // review "changed" and refuse the whole erasure. That happens whenever the person erased is both a review's
        // trainee and the one who started or ratified it. Loaded after, the tracker holds the xmin these leave.
        await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE \"CommitteeReviews\" SET \"StartedByUserId\" = {pseudonym} WHERE \"StartedByUserId\" = {userId}",
            cancellationToken);
        await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE \"CommitteeReviews\" SET \"RatifiedByUserId\" = {pseudonym} WHERE \"RatifiedByUserId\" = {userId}",
            cancellationToken);

        var reviewsAsTrainee = await _dbContext.Set<CommitteeReview>()
            .Where(r => r.TraineeUserId == userId)
            .ToListAsync(cancellationToken);
        var reviewsWithdrawn = 0;
        foreach (var review in reviewsAsTrainee)
        {
            review.TraineeUserId = pseudonym;

            // T258: a review still open is withdrawn, so no panel starts, records or ratifies a review of someone who has
            // left. Only open reviews are asked, and those Withdraw accepts, so it refuses nothing here. A ratified review,
            // and one under appeal, is settled and kept as it is.
            if (CommitteeReview.OpenStates.Contains(review.State))
            {
                review.Withdraw(CommitteeReview.WithdrawnTraineeErased, utcNow);
                reviewsWithdrawn++;
            }
        }

        if (reviewsAsTrainee.Count > 0)
            retentionReasons.Add("committee_decision");

        // --- Pending entrustment decisions staged at the trainee's reviews (T258) ---
        // Only ratifying issues a staged decision, and a withdrawn review is never ratified, so what was staged at the
        // reviews just withdrawn goes. A review ratified already staged nothing that is left: ratifying cleared it.
        var traineeReviewIds = reviewsAsTrainee.Select(review => review.Id).ToArray();
        var stagedForTrainee = await _dbContext.Set<PendingEntrustmentDecision>()
            .Where(pending => traineeReviewIds.Contains(pending.ReviewId))
            .ToListAsync(cancellationToken);
        _dbContext.Set<PendingEntrustmentDecision>().RemoveRange(stagedForTrainee);

        // --- Committee decisions ---
        await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE \"CommitteeDecisions\" SET \"DecidedByChairUserId\" = {pseudonym} WHERE \"DecidedByChairUserId\" = {userId}",
            cancellationToken);

        // --- Committee appeals ---
        await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE \"CommitteeAppeals\" SET \"LodgedByUserId\" = {pseudonym} WHERE \"LodgedByUserId\" = {userId}",
            cancellationToken);
        await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE \"CommitteeAppeals\" SET \"ResolvedByUserId\" = {pseudonym} WHERE \"ResolvedByUserId\" = {userId}",
            cancellationToken);

        // --- Committee attendance (T165): who sat when a decision was taken ---
        var attendances = await _dbContext.Set<CommitteeDecisionAttendee>()
            .Where(attendee => attendee.UserId == userId)
            .ToListAsync(cancellationToken);
        foreach (var attendee in attendances)
            attendee.UserId = pseudonym;

        // --- Committee evidence snapshot lines naming the user as the assessor (T165) ---
        var assessedLines = await _dbContext.Set<CommitteeEvidence>()
            .Where(line => line.AssessorUserId == userId)
            .ToListAsync(cancellationToken);
        foreach (var line in assessedLines)
            line.AssessorUserId = pseudonym;

        // --- Decision panel members ---
        var panelMembers = await _dbContext.Set<DecisionPanelMember>()
            .Where(m => m.UserId == userId)
            .ToListAsync(cancellationToken);
        foreach (var member in panelMembers)
            member.UserId = pseudonym;

        // --- Entrustment decisions (STAR): pseudonymise trainee, chair, revoker references ---
        // All three columns are private set on the aggregate; use raw SQL.
        var entrustmentCount = await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE \"EntrustmentDecisions\" SET \"TraineeUserId\" = {pseudonym} WHERE \"TraineeUserId\" = {userId}",
            cancellationToken);
        await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE \"EntrustmentDecisions\" SET \"IssuedByChairUserId\" = {pseudonym} WHERE \"IssuedByChairUserId\" = {userId}",
            cancellationToken);
        await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE \"EntrustmentDecisions\" SET \"RevokedByUserId\" = {pseudonym} WHERE \"RevokedByUserId\" = {userId}",
            cancellationToken);

        if (entrustmentCount > 0)
            retentionReasons.Add("entrustment_decision");

        // --- Pending entrustment decisions: chair-staging transient state ---
        await _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE \"PendingEntrustmentDecisions\" SET \"StagedByUserId\" = {pseudonym} WHERE \"StagedByUserId\" = {userId}",
            cancellationToken);

        // --- MSF campaigns: pseudonymise subject, creator, reviewer, closer (T369, F5) ---
        // The invitations are loaded because withdrawing a campaign anonymises them (MsfCampaign.Withdraw): an unloaded
        // collection is empty, and nothing would be anonymised.
        var campaigns = await _dbContext.Set<MsfCampaign>()
            .Include(c => c.Invitations)
            .Where(c => c.SubjectUserId == userId || c.CreatedByUserId == userId || c.ReviewedByUserId == userId ||
                        c.ClosedByUserId == userId)
            .ToListAsync(cancellationToken);
        var campaignsWithdrawn = 0;
        foreach (var campaign in campaigns)
        {
            // T258: a campaign about the person that is not yet released is withdrawn, which ends it for good: no invitee
            // is added, it is not opened, closed or released, and no release writes activities about the pseudonym. That
            // includes one under review, whose report could only be released to someone who has left. A released report
            // is settled and kept. The states asked are exactly the ones Withdraw accepts (every one but Released and
            // Withdrawn, so Closed too, which nothing produces today), so it refuses nothing here.
            if (campaign.SubjectUserId == userId && campaign.State is not
                    (MsfCampaignState.Released or MsfCampaignState.Withdrawn))
            {
                campaign.Withdraw(utcNow);
                campaignsWithdrawn++;
            }

            if (campaign.SubjectUserId == userId) campaign.SubjectUserId = pseudonym;
            if (campaign.CreatedByUserId == userId) campaign.CreatedByUserId = pseudonym;
            if (campaign.ReviewedByUserId == userId) campaign.ReviewedByUserId = pseudonym;
            if (campaign.ClosedByUserId == userId) campaign.ClosedByUserId = pseudonym; // T369, F5
        }
        // MSF responses are already anonymous — no action needed.

        // --- The person as a respondent on others' campaigns (T276) ---
        // Their address on an invitation to someone else's campaign goes now, not when that campaign closes, as a close
        // would take it (MsfInvitation.Anonymize). The campaign's row is written too, unchanged, under its xmin token, as a
        // close moves it, so a reminder being sent to the address meanwhile is refused at its store
        // (MsfInvitationExpiryReminderJob) and its link is kept nowhere.
        if (!string.IsNullOrWhiteSpace(personEmail))
        {
            var addressKey = MsfInvitation.AddressKey(personEmail);
            var asRespondent = await _dbContext.Set<MsfInvitation>()
                .Include(invitation => invitation.Campaign)
                .Where(invitation => invitation.RespondentEmail != null && invitation.RespondentEmail.ToLower() == addressKey)
                .ToListAsync(cancellationToken);
            foreach (var invitation in asRespondent)
            {
                invitation.Anonymize(utcNow);
                _dbContext.Entry(invitation.Campaign).Property(campaign => campaign.State).IsModified = true;
            }
        }

        // --- Curriculum item progress ---
        var progress = await _dbContext.Set<CurriculumItemProgress>()
            .Where(p => p.TraineeUserId == userId)
            .ToListAsync(cancellationToken);
        foreach (var item in progress)
            item.TraineeUserId = pseudonym;

        // --- Portfolio exports ---
        var exports = await _dbContext.Set<PortfolioExport>()
            .Where(e => e.TraineeUserId == userId || e.ExportedByUserId == userId)
            .ToListAsync(cancellationToken);
        foreach (var export in exports)
        {
            if (export.TraineeUserId == userId) export.TraineeUserId = pseudonym;
            if (export.ExportedByUserId == userId) export.ExportedByUserId = pseudonym;
        }

        // --- Trainee profiles: every one, each ended on the erasure day (T258) ---
        // A trainee holds one active profile and any number that have ended. Until T258 only the first moved, and it stayed
        // active. A profile that had already ended keeps its recorded end (TraineeProfile.Erase).
        var traineeProfiles = await _dbContext.Set<TraineeProfile>()
            .Include(p => p.Leave)
            .Where(p => p.UserId == userId)
            .ToListAsync(cancellationToken);

        // T139 review: dated maternity and long sick leave is health-adjacent, and nothing about a pseudonymised record needs
        // it. Deleted outright, never through RemoveLeave, which refuses on an ended profile: an erasure is never refused.
        // The expected completion the leave pushed out stays as it was stored.
        ForgetLeave(_dbContext, traineeProfiles);
        var profilesEnded = traineeProfiles.Count(profile => profile.IsActive);
        foreach (var traineeProfile in traineeProfiles)
        {
            // T312: a profile this erasure ends keeps the list it ended with, as an end by Mark complete or Deactivate
            // does; read before the end is recorded. One that had already ended keeps the list its end recorded. The erasure
            // takes no end hold (ITraineeCreditLock), as before T312, so the list is read outside it: benign, because an EPA
            // paused concurrently has a DeactivatedOn at or after the moment read, which keeps it on either order (review B8).
            var endedWith = traineeProfile.IsActive
                ? await ProgrammeItems.ReadEndedWithAsync(_dbContext, traineeProfile, erasedOn, utcNow, cancellationToken)
                : null;
            traineeProfile.Erase(pseudonym, erasedOn);
            if (endedWith is not null)
            {
                traineeProfile.RecordEndedCurriculum(endedWith);
            }
        }

        // --- Assessor profiles: every one (T258) ---
        // The table holds one per user, but nothing is left under the id whatever it holds. An assessor profile has no
        // active state to end: it is a directory entry, and the assessor list drops one whose account is gone.
        var assessorProfiles = await _dbContext.Set<AssessorProfile>()
            .Where(p => p.UserId == userId)
            .ToListAsync(cancellationToken);
        foreach (var assessorProfile in assessorProfiles)
            assessorProfile.UserId = pseudonym;

        // --- Invitations (issued by erased user) ---
        var invitations = await _dbContext.Set<Invitation>()
            .Where(i => i.IssuedByUserId == userId)
            .ToListAsync(cancellationToken);
        foreach (var invitation in invitations)
            invitation.IssuedByUserId = pseudonym;

        // --- Invitations addressed to the person (T276) ---
        // Each carries the pseudonym where it carried the address, as the person's data-rights requests carry it in place
        // of their name. One not yet used is revoked too: accepting it would make an account at the address it held.
        if (!string.IsNullOrWhiteSpace(personEmail))
        {
            var addressedToPerson = await _dbContext.Set<Invitation>()
                .ToAddress(personEmail)
                .ToListAsync(cancellationToken);
            foreach (var invitation in addressedToPerson)
            {
                invitation.Email = pseudonym;
                if (invitation.UsedOn is null && invitation.RevokedOn is null)
                    invitation.RevokedOn = utcNow;
            }
        }

        // --- Data-rights requests and their corrections (T387, F3, Q11) ---
        // Every request is kept as the record of what the person asked and what was decided, RequesterUserId with it (the
        // erasure record below pairs that id with the request and the pseudonym). Until T387 the requester's name stayed
        // on each, an address most often, so the queue went on naming an erased person. Now every request of the person
        // carries the pseudonym, the approving one included (tracked: it is the request saved here); where the person
        // decided a request or recorded a correction, so does that column; and their other open requests are withdrawn,
        // since nobody may decide, or carry through, a request of someone who is gone. Each is tracked, never a raw
        // UPDATE: a request carries an xmin concurrency token, and a raw write under the tracker would refuse the save.
        // Here, before the save that precedes the account's update, so a request changed elsewhere meanwhile is EF's
        // concurrency exception, refused as PersonChanged, not an Identity result.
        //
        // What the person typed goes too (T387, review S1, the operator's decision of 2026-10-30): the reason on every one
        // of their requests, and each correction's value before and after on them, read "Erased with the person's data on
        // ‹day›." (DataRightsLabels.ErasedText), so a pseudonymous request does not name the person in their own words or in
        // a corrected name. The staff's decision note, and the record a correction names, are the staff's, and are kept.
        var erasedValueJson = JsonSerializer.Serialize(erasedText);
        request.RequesterDisplayName = pseudonym;
        request.Reason = erasedText;
        var requestsOfPerson = await _dbContext.Set<DataRightsRequest>()
            .Where(r => r.RequesterUserId == userId || r.DecidedByUserId == userId)
            .ToListAsync(cancellationToken);
        var requestsWithdrawn = 0;
        foreach (var other in requestsOfPerson)
        {
            if (other.RequesterUserId == userId)
            {
                other.RequesterDisplayName = pseudonym;
                other.Reason = erasedText;
                if (other.Id != request.Id && other.IsOpen)
                {
                    other.WithdrawOnErasure();
                    requestsWithdrawn++;
                }
            }

            if (other.DecidedByUserId == userId)
                other.DecidedByUserId = pseudonym;
        }

        var correctionsRecorded = await _dbContext.Set<DataRightsRectification>()
            .Where(c => c.AppliedByUserId == userId)
            .ToListAsync(cancellationToken);
        foreach (var correction in correctionsRecorded)
            correction.AppliedByUserId = pseudonym;

        // The values corrected on the person's own requests (S1): a name before and after is the person's, whoever recorded it.
        var ownRequestIds = requestsOfPerson.Where(r => r.RequesterUserId == userId).Select(r => r.Id).ToArray();
        var correctionsOfPerson = await _dbContext.Set<DataRightsRectification>()
            .Where(c => ownRequestIds.Contains(c.RequestId))
            .ToListAsync(cancellationToken);
        foreach (var correction in correctionsOfPerson)
        {
            correction.FromValueJson = erasedValueJson;
            correction.ToValueJson = erasedValueJson;
        }

        // --- UserRoleAssignment: remove SSO/manual role tracking records ---
        var roleAssignments = await _dbContext.Set<UserRoleAssignment>()
            .Where(a => a.UserId == userId)
            .ToListAsync(cancellationToken);
        _dbContext.Set<UserRoleAssignment>().RemoveRange(roleAssignments);

        // --- Audit entries: RETAINED unchanged (legitimate interest / legal obligation) ---
        retentionReasons.Add("audit_log");

        // Everything so far is saved before the account is touched, inside the transaction (T156 review). Identity's user
        // store saves the whole context on each write and reports a concurrency conflict as a failed result, not as EF's
        // exception, so a review or campaign changed elsewhere would otherwise be refused inside the account's update and
        // read as the account's. Saved here, its conflict is EF's exception, refused below as PersonChanged, and only a
        // conflict on the account itself reaches the Identity calls.
        await _dbContext.SaveChangesAsync(cancellationToken);

        // --- Identity user: clear PII, disable login ---
        var identityUser = await _userManager.FindByIdAsync(userId);
        if (identityUser is not null)
        {
            identityUser.UserName = pseudonym;
            identityUser.NormalizedUserName = pseudonym.ToUpperInvariant();
            identityUser.Email = null;
            identityUser.NormalizedEmail = null;
            identityUser.PhoneNumber = null;
            identityUser.PasswordHash = null;
            identityUser.SecurityStamp = Guid.NewGuid().ToString();
            identityUser.ConcurrencyStamp = Guid.NewGuid().ToString();
            identityUser.LockoutEnd = UserDeactivation.IndefiniteLockoutEnd;
            identityUser.TwoFactorEnabled = false;
            identityUser.FirstName = string.Empty;
            identityUser.LastName = string.Empty;
            identityUser.OptOutOfDigestEmails = true;
            identityUser.InstitutionId = null;

            // The acting role names a role the person held, and every role is removed below (T335).
            identityUser.ActingRole = null;

            EnsureSucceeded(await _userManager.UpdateAsync(identityUser), "clear the account");

            // Remove all roles
            var roles = await _userManager.GetRolesAsync(identityUser);
            if (roles.Count > 0)
                EnsureSucceeded(await _userManager.RemoveFromRolesAsync(identityUser, roles), "remove the account's roles");

            // Remove every external login (T149). A linked provider subject is an identifier of the person, and a live
            // one is a way back in: SSO sign-in finds the account by it.
            foreach (var login in await _userManager.GetLoginsAsync(identityUser))
            {
                EnsureSucceeded(
                    await _userManager.RemoveLoginAsync(identityUser, login.LoginProvider, login.ProviderKey),
                    "remove the account's institutional sign-in");
            }

            // Remove institution scope associations
            var specialityScopes = await _dbContext.Set<WombatIdentityUserSpecialityScope>()
                .Where(s => s.UserId == userId)
                .ToListAsync(cancellationToken);
            _dbContext.Set<WombatIdentityUserSpecialityScope>().RemoveRange(specialityScopes);

            var subSpecialityScopes = await _dbContext.Set<WombatIdentityUserSubSpecialityScope>()
                .Where(s => s.UserId == userId)
                .ToListAsync(cancellationToken);
            _dbContext.Set<WombatIdentityUserSubSpecialityScope>().RemoveRange(subSpecialityScopes);
        }

        // --- Create erasure record ---
        var retentionJson = JsonSerializer.Serialize(retentionReasons.Distinct().Order().ToArray());
        var erasureRecord = DataRightsErasureRecord.Create(
            request.Id,
            userId,
            pseudonym,
            utcNow,
            retentionJson);

        _dbContext.Set<DataRightsErasureRecord>().Add(erasureRecord);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // What it ended, for the approval's result (T387, S6): counted here, where each was ended, never re-read.
        return new ErasureOutcome(pseudonym, activitiesWithdrawn, reviewsWithdrawn, campaignsWithdrawn, requestsWithdrawn, profilesEnded);
    }

    /// <summary>
    /// Holds the person's account row until the erasure's transaction ends (T276): <c>FOR NO KEY UPDATE</c>, which conflicts
    /// with the shared hold scheduling and campaign creation take and with admission's (<see cref="PersonErasureLock" />).
    /// An account that does not exist locks nothing.
    /// </summary>
    internal Task<int> LockPersonAsync(string userId, CancellationToken cancellationToken)
        => _dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT 1 FROM \"AspNetUsers\" WHERE \"Id\" = {userId} FOR NO KEY UPDATE",
            cancellationToken);

    /// <summary>
    /// An activity the erasure could neither withdraw nor search for nominees, because its pinned version has no row: named
    /// by its id alone, never by the person.
    /// </summary>
    private void LogUnreadablePin(int activityId)
        => _logger.LogWarning(
            "Erasure: activity {ActivityId}'s pinned version could not be read, so it was neither withdrawn nor searched for nominee ids.",
            activityId);

    /// <summary>Whether an activity in <paramref name="state" /> is still in its workflow: not terminal, and able to reach credit.</summary>
    private static bool IsInFlight(Workflow workflow, string state)
        => !workflow.States.Any(candidate => candidate.Terminal && string.Equals(candidate.Key, state, StringComparison.Ordinal)) &&
           workflow.CanReachTerminal(state);

    /// <summary>Each activity's pinned version, parsed, by type and version.</summary>
    private async Task<Dictionary<(int ActivityTypeId, int Version), (FormSchema Schema, Workflow Workflow)>> PinnedFlowsAsync(
        IReadOnlyCollection<Activity> activities,
        CancellationToken cancellationToken)
    {
        var typeIds = activities.Select(activity => activity.ActivityTypeId).Distinct().ToArray();
        var wanted = activities.Select(activity => (activity.ActivityTypeId, activity.SchemaVersion)).ToHashSet();
        var versions = await _dbContext.Set<ActivityTypeVersion>()
            .AsNoTracking()
            .Where(version => typeIds.Contains(version.ActivityTypeId))
            .ToListAsync(cancellationToken);

        return versions
            .Where(version => wanted.Contains((version.ActivityTypeId, version.Version)))
            .ToDictionary(
                version => (version.ActivityTypeId, version.Version),
                version => (FormSchemaParser.Parse(version.SchemaJson), WorkflowParser.Parse(version.WorkflowJson)));
    }

    /// <summary>
    /// Every nominee field naming <paramref name="userId" />, in an activity's data and in its history rows' snapshots and
    /// dropped values (T425), rewritten to <paramref name="pseudonym" /> (T276). The candidates are found in SQL, as any
    /// top-level value equal to the id; <see cref="ActorFieldRules.RenameNominee" /> decides which values are a nominee's.
    /// </summary>
    private async Task RenameNomineesAsync(string userId, string pseudonym, CancellationToken cancellationToken)
    {
        var candidateIds = await _dbContext.Database.SqlQuery<int>($"""
            SELECT a."Id" AS "Value"
            FROM "Activities" AS a
            WHERE CASE WHEN jsonb_typeof(a."DataJson") = 'object'
                       THEN EXISTS (SELECT 1 FROM jsonb_each_text(a."DataJson") AS field WHERE field.value = {userId})
                       ELSE false END
               OR EXISTS (
                   SELECT 1
                   FROM "ActivityTransitions" AS t
                   WHERE t."ActivityId" = a."Id"
                     AND (CASE WHEN jsonb_typeof(t."SnapshotJson") = 'object'
                               THEN EXISTS (SELECT 1 FROM jsonb_each_text(t."SnapshotJson") AS field WHERE field.value = {userId})
                               ELSE false END
                          OR CASE WHEN jsonb_typeof(t."DroppedJson") = 'object'
                               THEN EXISTS (SELECT 1 FROM jsonb_each_text(t."DroppedJson") AS field WHERE field.value = {userId})
                               ELSE false END))
            """).ToListAsync(cancellationToken);
        if (candidateIds.Count == 0)
        {
            return;
        }

        var candidates = await _dbContext.Set<Activity>()
            .Include(activity => activity.Transitions)
            .Where(activity => candidateIds.Contains(activity.Id))
            .ToListAsync(cancellationToken);
        var pinned = await PinnedFlowsAsync(candidates, cancellationToken);

        foreach (var activity in candidates)
        {
            if (!pinned.TryGetValue((activity.ActivityTypeId, activity.SchemaVersion), out var flow))
            {
                LogUnreadablePin(activity.Id);
                continue;
            }

            if (ActorFieldRules.RenameNominee(flow.Schema, flow.Workflow, activity.DataJson, userId, pseudonym) is { } data)
            {
                activity.DataJson = data;
            }

            foreach (var transition in activity.Transitions)
            {
                if (ActorFieldRules.RenameNominee(flow.Schema, flow.Workflow, transition.SnapshotJson, userId, pseudonym) is { } snapshot)
                {
                    transition.SnapshotJson = snapshot;
                }

                // T425: a nominee a save dropped because the form hid the field is kept on the row, so it is renamed too.
                if (transition.DroppedJson is { } droppedJson &&
                    ActorFieldRules.RenameNominee(flow.Schema, flow.Workflow, droppedJson, userId, pseudonym) is { } dropped)
                {
                    transition.DroppedJson = dropped;
                }
            }
        }
    }

    /// <summary>
    /// Fails the erasure on a refused Identity write, which the transaction then rolls back with everything else (T156).
    /// The user store reports a refusal as a result rather than an exception, and until T156 the erasure went on past it
    /// and committed an erased account that kept its roles or its institutional sign-in.
    /// </summary>
    /// <remarks>
    /// A concurrency conflict means the account changed elsewhere while it was being erased, and is refused as
    /// <see cref="PersonChanged" />, as a conflict on any other row about the person is. Anything else names the step and
    /// Identity's codes, never its descriptions, which can quote the person's address.
    /// </remarks>
    private static void EnsureSucceeded(IdentityResult result, string step)
    {
        if (result.Succeeded)
        {
            return;
        }

        var codes = result.Errors.Select(error => error.Code).ToArray();
        if (codes.Contains(ConcurrencyFailureCode))
        {
            throw new DataRightsRefusedException(DataRightsRefusal.PersonChanged, PersonChanged);
        }

        throw new InvalidOperationException(
            $"The erasure could not {step} ({string.Join(", ", codes)}); nothing was erased.");
    }

    /// <summary>The code Identity's error describer gives a concurrency conflict.</summary>
    private const string ConcurrencyFailureCode = nameof(IdentityErrorDescriber.ConcurrencyFailure);

    /// <summary>
    /// Generates a stable, deterministic pseudonym: deleted_user_ + first 8 hex chars
    /// of SHA-256(salt + userId). Unlinkable without the salt.
    /// </summary>
    internal static string GeneratePseudonym(string userId, string salt)
    {
        var input = Encoding.UTF8.GetBytes(salt + userId);
        var hash = SHA256.HashData(input);
        var hexPrefix = Convert.ToHexString(hash).Substring(0, 8).ToLowerInvariant();
        return $"deleted_user_{hexPrefix}";
    }
}
