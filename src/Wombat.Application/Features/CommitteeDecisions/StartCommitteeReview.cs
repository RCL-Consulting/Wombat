using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Users;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.Epas;
using Wombat.Application.Features.MultiSourceFeedback;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Curricula;
using Wombat.Domain.Epas;
using Wombat.Domain.MultiSourceFeedback;

namespace Wombat.Application.Features.CommitteeDecisions;

public sealed record StartCommitteeReviewCommand(int ReviewId, ClaimsPrincipal Principal) : IRequest<CommitteeReviewDetailDto>, ICommitteeReviewChange;

public sealed class StartCommitteeReviewCommandValidator : AbstractValidator<StartCommitteeReviewCommand>
{
    public StartCommitteeReviewCommandValidator()
    {
        RuleFor(command => command.ReviewId).GreaterThan(0);
        RuleFor(command => command.Principal).NotNull();
    }
}

public sealed class StartCommitteeReviewCommandHandler : IRequestHandler<StartCommitteeReviewCommand, CommitteeReviewDetailDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IUserAdministrationService _users;

    public StartCommitteeReviewCommandHandler(IApplicationDbContext dbContext, IUserAdministrationService users)
    {
        _dbContext = dbContext;
        _users = users;
    }

    public async Task<CommitteeReviewDetailDto> Handle(StartCommitteeReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await _dbContext.Set<CommitteeReview>()
            .Include(entity => entity.Panel)
                .ThenInclude(panel => panel.Members)
            .Include(entity => entity.Decisions)
                .ThenInclude(decision => decision.Attendees)
            .Include(entity => entity.Appeals)
            .Include(entity => entity.EvidenceItems)
            .Include(entity => entity.AgendaLines)
            .SingleOrDefaultAsync(entity => entity.Id == request.ReviewId, cancellationToken);

        // Authorise first: an unknown review and one of a panel the caller does not work on get the one refusal, before
        // the review's state is said (T194 item 1). A member of the panel works on it only while they may sit at it, read
        // from the user store: a start freezes the evidence and the agenda (T279).
        review = await CommitteeDecisionAuthorization.DemandStartableReviewAsync(
            request.Principal, review, _users, cancellationToken);
        await CommitteeTraineeScope.DemandTraineeAtPanelInstitutionAsync(_dbContext, request.Principal, review, cancellationToken);

        var actorUserId = CommitteeDecisionAuthorization.GetRequiredUserId(request.Principal);

        // Q11, E2 (T361): nothing starts while the panel's chair cannot act, so a stale tab cannot freeze a sitting nobody
        // can conduct. Refused with the sentence the review page shows in its place, before anything is staged.
        if (review.State == CommitteeReviewState.Scheduled)
        {
            var eligible = await PanelSeat.EligibleAsync(_users, review.Panel.InstitutionId, cancellationToken);
            if (!PanelSeat.SittingAt(review, eligible).Any(member => member.Role == DecisionPanelMemberRole.Chair))
            {
                var names = await UserDisplayNames.ResolveAsync(
                    _users,
                    review.Panel.Members.Where(member => member.Role == DecisionPanelMemberRole.Chair).Select(member => member.UserId),
                    cancellationToken);
                throw new InvalidOperationException(
                    GetCommitteeReviewByIdQueryHandler.ChairCannotActOf(review, request.Principal, eligible, names));
            }
        }

        var evidenceItems = await CommitteeEvidenceSnapshot.BuildAsync(_dbContext, review, cancellationToken);

        // T131 slice 4: the agenda is frozen with the snapshot. Planned again now, by the planner scheduling ran, and only
        // added to: an EPA already on the agenda keeps its line, and one that has come due, or routes here, since the
        // review was scheduled joins it. A formative review carries none. Read before the first mutation. A sitting before the
        // trainee's six full months of training, as stored at scheduling, plans nothing unless the coordinator ticked to put
        // the EPAs due on it by hand (T430).
        IReadOnlyList<CommitteeAgendaLine> agenda = [];
        if (!review.IsFormative && review.State == CommitteeReviewState.Scheduled)
        {
            agenda = (await AgendaPlanner.PlanForStartAsync(
                    _dbContext, review, ProgrammeCalendar.DateOf(DateTime.UtcNow), cancellationToken))
                .Lines;
        }

        // The first mutation.
        review.Start(evidenceItems, agenda, actorUserId, DateTime.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return review.ToDetailDto();
    }
}

/// <summary>
/// The evidence snapshot a review's Start freezes (T119, T138, T167), built by the one code that both Start and the Start
/// dialog's count run (<see cref="GetStartPreviewQuery" />; T361, round 2 review 11), so the dialog can never promise a
/// count Start does not freeze.
/// </summary>
internal static class CommitteeEvidenceSnapshot
{
    /// <summary>
    /// The lines Start freezes for <paramref name="review" />: every activity of its trainee observed in its window, in any
    /// state, and every MSF campaign released and closed in it. Read only; nothing is staged.
    /// </summary>
    public static async Task<IReadOnlyList<CommitteeEvidence>> BuildAsync(
        IApplicationDbContext dbContext,
        CommitteeReview review,
        CancellationToken cancellationToken)
    {
        // A review period is a clinical period: the panel is judging what the trainee DID between these
        // dates, so evidence falls in the window by its encounter date, not by when the form was filed.
        // An encounter in March that reached the system in September belongs to the March review. (T119,
        // decision D2 — and note this is a visible change to what a panel is shown.)
        //
        // Both bounds are DateOnly against a DateOnly column, inclusive at each end, which is what the
        // AddDays(1)-exclusive instant was emulating. MSF below windows on an instant column, so it turns
        // the same inclusive days into a half-open UTC range.
        var fromDate = review.ReviewPeriodFrom;
        var toDate = review.ReviewPeriodTo;

        // No state filter here, deliberately. A declined, cancelled or still-draft WBA is evidence about
        // the trainee's progress in the window - a run of declines is exactly what a panel should see - and
        // each row prints its state. MSF below is the opposite: a campaign is evidence only once released,
        // so do not "fix" this asymmetry by filtering activities to match. (T138)
        //
        // The sampling report on the same page (GetSamplingConcentrationWarnings) shares these date bounds
        // but NOT this row set: it samples only rated activities in a terminal state of their pinned workflow
        // (D44), and it is computed live while this list is frozen here. So it leaves out rows listed here,
        // and it can count rows this list never held (a WBA observed in the window and completed after
        // Start). Do not "fix" that either; the snapshot labels each row's state, and the report's
        // arithmetic has no label to carry a declined rating. (T135)
        var activities = await dbContext.Set<Activity>()
            .AsNoTracking()
            .Include(activity => activity.ActivityType)
            .Where(activity =>
                activity.SubjectUserId == review.TraineeUserId &&
                activity.ObservedOn >= fromDate &&
                activity.ObservedOn <= toDate)
            .OrderByDescending(activity => activity.UpdatedOn)
            .ToListAsync(cancellationToken);

        // A campaign falls in the window by the UTC day it actually closed (T138); MsfCampaignReviewWindow says
        // why, and is shared with the live notice that counts the campaigns this leaves out for being unreleased
        // at Start (T173). Every campaign here is released, and a released one always has ClosedOn: Release requires
        // UnderReview, which only Close produces, and Close stamps it.
        var msfCampaigns = await dbContext.Set<MsfCampaign>()
            .AsNoTracking()
            .Include(campaign => campaign.Template)
            // T164: each response's invitation, which carries the teaching context a learner was taught in, so a
            // learner-feedback campaign can say how many contexts answered.
            .Include(campaign => campaign.Responses)
                .ThenInclude(response => response.Invitation)
            // T121: so the campaign row can say what its evidence activities are FOR. A released
            // campaign now contributes both this row and one Activity row per covered EPA, and without
            // the coverage on the parent a panel sees one campaign and N unexplained siblings dated the
            // same minute. They are not duplicates; they are a report and its per-EPA claims, and the
            // summary below is where that is said.
            .Include(campaign => campaign.CoveredEpas)
                .ThenInclude(covered => covered.Epa)
            // Released only (T138), the same rule as PortfolioPdfService and ListMsfCampaignsForTraineeQuery.
            // Before release the trainee has not seen the report and the coordinator may still withdraw it;
            // a withdrawn campaign was deliberately retracted. Neither is evidence a panel should weigh.
            //
            // The cost: a campaign still under review when the chair starts is in no snapshot, ever. The
            // snapshot is frozen here and the release comes later, and the next review's window does not
            // cover the day it closed; the per-EPA activities the release creates miss both the same way,
            // exactly as a WBA observed in the window but filed after Start does. The panel is told instead
            // by a live count on the review (CountMsfCampaignsOutsideSnapshotQuery, T173), which is not
            // evidence and is not frozen here, and which still counts the campaign once it is released.
            .ClosedInWindowOf(review)
            .Where(campaign => campaign.State == MsfCampaignState.Released)
            .OrderByDescending(campaign => campaign.ClosedOn)
            .ToListAsync(cancellationToken);

        var describe = await ActivityDescriber.LoadAsync(dbContext, activities, cancellationToken);
        var activityEvidence = activities.Select(describe.Describe);

        // Which EPAs each campaign's evidence rows carry: the reader T168's coverage grid shares (T186). Each campaign is
        // read from the type its own kind's release writes, learner_feedback_cpsa for learner feedback (T164).
        var recorded = await MsfCampaignCoverage.RecordedEpasAsync(
            dbContext,
            review.TraineeUserId,
            msfCampaigns.Select(campaign => (campaign.Id, campaign.State, campaign.Template.Kind)),
            cancellationToken);

        var msfEvidence = msfCampaigns.Select(campaign => new CommitteeEvidence
        {
            SourceType = CommitteeEvidenceSourceType.MsfCampaign,
            MsfCampaignId = campaign.Id,
            SourceLabel = $"{campaign.Template.Name} #{campaign.Id}",
            Summary = DescribeCampaign(campaign, recorded[campaign.Id]),
            SourceRecordedOn = campaign.ReleasedOn ?? campaign.ClosedOn ?? campaign.OpenedOn ?? campaign.CreatedOn,
            // A campaign is a report across the EPAs it covers, not evidence for one: it has no EPA, instrument, rating
            // or encounter of its own. Its per-EPA claims are ordinary activities above, each under its EPA. (T167)
            SourceState = campaign.State.ToString(),
            // Every campaign here is released, and "Released" is the word for it (MsfCampaignText.State). (T220)
            SourceStateLabel = campaign.State.ToString(),
            // Every campaign here is released (the filter above), and a released report is finished work. (T131)
            SourceFinished = campaign.State == MsfCampaignState.Released
        });

        return activityEvidence.Concat(msfEvidence).ToArray();
    }

    /// <summary>
    /// What an activity's snapshot line says about it: its EPA, instrument, rating, encounter date and state. (T167)
    /// </summary>
    /// <remarks>
    /// <para>
    /// Built once per snapshot from lookups bounded by the window's activities, never per row.
    /// </para>
    /// <list type="bullet">
    ///   <item><b>The EPA</b> is the stamped <c>Activity.EpaId</c> (T137), with its code and title. It is not re-read out
    ///   of <c>DataJson</c>; the stamp is the EPA the activity's list shows and its credit went to.</item>
    ///   <item><b>The instrument</b> is the pinned version's <c>WbaToolKey</c> (T122, T179) by the College's name for it,
    ///   and the type's own name when it declares none or the key names no instrument.</item>
    ///   <item><b>The rating</b> is the pinned version's <c>rated_level_field</c>, read by <see cref="RatedEvidenceProfile" />
    ///   (T135), the reader the sampling report and the trajectory share, and labelled as a rung on the ladder that field
    ///   names, falling back to the ordinal. It is read in every state and printed beside the state: a snapshot shows a
    ///   declined rating as declined, where the sampling report leaves it out (D44).</item>
    ///   <item><b>The encounter date</b> is <c>Activity.ObservedOn</c> (T119) with its source, so a date nobody stated is
    ///   shown as the day the activity was created (T161, T197), not as a clinical fact.</item>
    ///   <item><b>The state</b> is the stored key, with its label in the pinned workflow (<see cref="PinnedWorkflows" />,
    ///   T220), so a submitted clinical audit reads "Awaiting supervisor" here as it does on its own page.</item>
    /// </list>
    /// <para>
    /// Each is also written into <see cref="CommitteeEvidence.Summary" />, so the line reads on its own wherever the
    /// summary is quoted (an evidence link on a STAR, T131).
    /// </para>
    /// </remarks>
    private sealed class ActivityDescriber
    {
        private readonly IReadOnlyDictionary<(int ActivityTypeId, int Version), RatedEvidenceProfile> _profiles;
        private readonly IReadOnlyDictionary<(int ActivityTypeId, int Version), Workflow?> _workflows;
        private readonly EntrustmentRungLookup _ladders;
        private readonly IReadOnlyDictionary<int, (string Code, string Title)> _epas;
        private readonly IReadOnlyDictionary<string, string> _instrumentNames;
        private readonly IReadOnlyDictionary<(int ActivityTypeId, int Version), string?> _instrumentKeys;

        private ActivityDescriber(
            IReadOnlyDictionary<(int ActivityTypeId, int Version), RatedEvidenceProfile> profiles,
            IReadOnlyDictionary<(int ActivityTypeId, int Version), Workflow?> workflows,
            EntrustmentRungLookup ladders,
            IReadOnlyDictionary<int, (string Code, string Title)> epas,
            IReadOnlyDictionary<string, string> instrumentNames,
            IReadOnlyDictionary<(int ActivityTypeId, int Version), string?> instrumentKeys)
        {
            _profiles = profiles;
            _workflows = workflows;
            _ladders = ladders;
            _epas = epas;
            _instrumentNames = instrumentNames;
            _instrumentKeys = instrumentKeys;
        }

        public static async Task<ActivityDescriber> LoadAsync(
            IApplicationDbContext dbContext,
            IReadOnlyCollection<Activity> activities,
            CancellationToken cancellationToken)
        {
            var profiles = await RatedEvidenceProfiles.LoadAsync(
                dbContext,
                activities.Select(activity => (activity.ActivityTypeId, activity.SchemaVersion)),
                cancellationToken);

            var workflows = await PinnedWorkflows.LoadAsync(
                dbContext,
                activities.Select(activity => (activity.ActivityTypeId, activity.SchemaVersion)),
                cancellationToken);

            var ladders = await EntrustmentRungLabels.LoadForScaleKeysAsync(
                dbContext,
                profiles.Values.Select(profile => profile.RatedScaleKey),
                cancellationToken);

            var epaIds = activities.Select(activity => activity.EpaId).OfType<int>().Distinct().ToArray();
            var epas = epaIds.Length == 0
                ? new Dictionary<int, (string Code, string Title)>()
                : (await dbContext.Set<Epa>()
                    .AsNoTracking()
                    .Where(epa => epaIds.Contains(epa.Id))
                    .Select(epa => new { epa.Id, epa.Code, epa.Title })
                    .ToListAsync(cancellationToken))
                    .ToDictionary(epa => epa.Id, epa => (epa.Code, epa.Title));

            // T179: each activity's instrument is the one its pinned version was published as, so a builder draft that
            // names another changes no snapshot, and a published change changes only what is filed on the new version.
            var typeIds = activities.Select(activity => activity.ActivityTypeId).Distinct().ToArray();
            var versionKeys = await dbContext.Set<ActivityTypeVersion>()
                .AsNoTracking()
                .Where(version => typeIds.Contains(version.ActivityTypeId))
                .Select(version => new { version.ActivityTypeId, version.Version, version.WbaToolKey })
                .ToListAsync(cancellationToken);
            var pinnedKeys = versionKeys.ToDictionary(
                version => (version.ActivityTypeId, version.Version), version => WbaTool.NormalizeKey(version.WbaToolKey));
            var instrumentKeys = activities
                .Select(activity => (activity.ActivityTypeId, activity.SchemaVersion))
                .Distinct()
                .ToDictionary(
                    pin => pin,
                    pin => pinnedKeys.TryGetValue(pin, out var key)
                        ? key
                        : WbaTool.NormalizeKey(activities.First(activity =>
                            activity.ActivityTypeId == pin.ActivityTypeId).ActivityType.WbaToolKey));

            var toolKeys = instrumentKeys.Values
                .OfType<string>()
                .Distinct(StringComparer.Ordinal)
                .ToArray();
            var instrumentNames = toolKeys.Length == 0
                ? new Dictionary<string, string>(StringComparer.Ordinal)
                : await dbContext.Set<WbaTool>()
                    .AsNoTracking()
                    .Where(tool => toolKeys.Contains(tool.Key))
                    .ToDictionaryAsync(tool => tool.Key, tool => tool.Name, StringComparer.Ordinal, cancellationToken);

            return new ActivityDescriber(profiles, workflows, ladders, epas, instrumentNames, instrumentKeys);
        }

        public CommitteeEvidence Describe(Activity activity)
        {
            var profile = _profiles[(activity.ActivityTypeId, activity.SchemaVersion)];

            (string Code, string Title)? epa = activity.EpaId is int epaId && _epas.TryGetValue(epaId, out var found)
                ? found
                : null;

            var instrumentKey = _instrumentKeys[(activity.ActivityTypeId, activity.SchemaVersion)];
            var instrumentName = instrumentKey is not null && _instrumentNames.TryGetValue(instrumentKey, out var toolName)
                ? toolName
                : activity.ActivityType.Name;

            var rating = profile.ReadRating(activity.DataJson);
            var ratingLabel = rating is int order ? _ladders.FormatByScaleKey(profile.RatedScaleKey, order) : null;
            var declared = activity.ObservedOnSource == ObservationDateSource.Declared;
            var stateLabel = PinnedWorkflows.StateLabel(
                _workflows[(activity.ActivityTypeId, activity.SchemaVersion)], activity.CurrentState);

            // T405 (flow 20, T26): "‹state› · EPA ‹code› · rated ‹label› · encounter ‹date› · last changed ‹date› ‹HH:mm›
            // SAST", read after the source label ("Mini-CEX (Paediatrics) #12 · Completed · …") on the review page and on
            // the STAR's certificate. The label names the type, so the instrument is not repeated; the last change is on the
            // South African clock, never UTC.
            var summary = new List<string>
            {
                stateLabel,
                epa is { } described ? $"EPA {described.Code}" : "about no EPA",
                ratingLabel is not null
                    ? $"rated {ratingLabel}"
                    : profile.IsRatedInstrument ? "no rating recorded" : "unrated",
                // The one wording of an encounter date (T161, D28), so the summary says what the page's column does.
                $"encounter {EncounterDate.Label(activity.ObservedOn, declared)}",
                $"last changed {LastChanged(activity.UpdatedOn)}"
            };

            return new CommitteeEvidence
            {
                SourceType = CommitteeEvidenceSourceType.Activity,
                ActivityId = activity.Id,
                SourceLabel = $"{activity.ActivityType.Name} #{activity.Id}",
                Summary = string.Join(EvidenceSeparator, summary),
                SourceRecordedOn = activity.UpdatedOn,
                EpaId = epa is null ? null : activity.EpaId,
                EpaCode = epa?.Code,
                EpaTitle = epa?.Title,
                InstrumentKey = instrumentKey,
                InstrumentName = instrumentName,
                // T428: the type, so a line whose type declares no instrument groups by it, never by its name alone.
                ActivityTypeId = activity.ActivityTypeId,
                IsRatedInstrument = profile.IsRatedInstrument,
                RatingOrder = rating,
                RatingLabel = ratingLabel,
                // T165: who the version names as the assessor, read in every state as the rating is, so the review page
                // can tell the panel when every rated line was its own chair's. An unrated version names no rater (T416),
                // so its line names the person whose sign-off finishes it instead, where exactly one nominee field does
                // (FinishingNominee): the mentor who signs off a self-assessment (T170), the supervisor who discusses a
                // reflection. Nothing that counts ratings reads an unrated line.
                AssessorUserId = profile.IsRatedInstrument
                    ? profile.ReadAssessor(activity.DataJson)
                    : FinishingNominee.Read(_workflows[(activity.ActivityTypeId, activity.SchemaVersion)], activity.DataJson),
                ObservedOn = activity.ObservedOn,
                ObservedOnSource = activity.ObservedOnSource,
                SourceState = activity.CurrentState,
                SourceStateLabel = stateLabel,
                // D44's "finished": a terminal state of the pinned workflow, the one answer the sampling report and the
                // trajectory share. Frozen here, where the pin is known, so the page can say when a staged decision
                // names only unfinished forms. (T131)
                SourceFinished = profile.IsEvidence(activity.CurrentState)
            };
        }

    }

    /// <summary>The separator between an evidence line's parts, and between its source label and its summary.</summary>
    internal const string EvidenceSeparator = " · ";

    /// <summary>"2026-11-29 06:06 SAST": an instant's South African day and clock, as the evidence line prints it (T26).</summary>
    internal static string LastChanged(DateTime utc)
        => $"{EmailWords.Day(ProgrammeCalendar.DateOf(DateTime.SpecifyKind(utc, DateTimeKind.Utc)))} {EmailWords.Time(utc)}";

    /// <summary>
    /// A released campaign's line after its label (T405, flow 20, R3-C07): "Released · 8 responses · closed 2026-11-29 ·
    /// evidence recorded for PAED-010 and PAED-012, one activity each". The closing day is South African. Learner
    /// feedback says its kind first, and how many teaching contexts answered.
    /// </summary>
    private static string DescribeCampaign(MsfCampaign campaign, IEnumerable<MsfRecordedEpa> recorded)
    {
        var parts = new List<string>();
        if (campaign.Template.Kind == MsfTemplateKind.LearnerFeedback)
        {
            parts.Add(MsfEvidenceKinds.Describe(campaign.Template.Kind));
        }

        parts.Add(campaign.State.ToString());
        parts.Add(EmailWords.Count(campaign.Responses.Count, "response", "responses") + DescribeTeachingContexts(campaign));
        if (campaign.ClosedOn is { } closedOn)
        {
            parts.Add($"closed {EmailWords.Day(ProgrammeCalendar.DateOf(DateTime.SpecifyKind(closedOn, DateTimeKind.Utc)))}");
        }

        parts.AddRange(DescribeCoverage(campaign, recorded));
        return string.Join(EvidenceSeparator, parts);
    }

    /// <summary>"A", "A and B", "A, B and C".</summary>
    private static string AndList(IReadOnlyList<string> items)
        => items.Count <= 1 ? string.Concat(items) : $"{string.Join(", ", items.Take(items.Count - 1))} and {items[^1]}";

    /// <summary>
    /// For learner feedback, how many distinct teaching contexts the responses came from; nothing for multi-source
    /// feedback. (T164)
    /// </summary>
    /// <remarks>
    /// <para>
    /// EPA 15 asks for feedback "across at least two teaching contexts" before entrustment. The panel is told the count and
    /// judges it: how the College counts two contexts is its open question 9 (§ 3F), so nothing here says met or unmet.
    /// </para>
    /// <para>
    /// Counted, never named. A context is a finer breakdown than the respondent group the suppression threshold protects,
    /// its name is the coordinator's free text, and this line is frozen and copied onto any STAR that rests on it, whose
    /// certificate the trainee holds. The campaign's own report names them for the coordinator who typed them.
    /// </para>
    /// </remarks>
    private static string DescribeTeachingContexts(MsfCampaign campaign)
    {
        if (campaign.Template.Kind != MsfTemplateKind.LearnerFeedback)
        {
            return string.Empty;
        }

        return campaign.RespondedTeachingContexts().Count switch
        {
            0 => " from no recorded teaching context",
            1 => " from 1 teaching context",
            var count => $" from {count} teaching contexts"
        };
    }

    /// <summary>
    /// What a campaign declared itself evidence for, and which of that reached the portfolio. (T121, T186)
    /// </summary>
    /// <remarks>
    /// <para>
    /// A released campaign appears in this snapshot twice over: once here, and once per covered EPA as
    /// an ordinary <c>msf_cpsa</c> (or, for learner feedback, <c>learner_feedback_cpsa</c>) activity. That is deliberate — the panel wants both the report and
    /// the per-EPA claims — but it is only readable if the parent names the children, which is what this
    /// sentence does. An empty coverage set is worth printing too: it is the one case where a released
    /// campaign left no evidence at all. Only released campaigns reach the snapshot (T138), so there is
    /// no "to be recorded on release" case to describe.
    /// </para>
    /// <para>
    /// "Recorded" is read from the evidence rows themselves (<see cref="MsfCampaignCoverage" />), the rows
    /// the panel sees listed as activities, never from the per-EPA stamp <c>MsfCampaignEpa.RecordedOn</c>:
    /// a campaign released before the stamp existed has its rows and no stamp, and this sentence used to
    /// say its EPAs were no longer on the trainee's curriculum (T186). A declared EPA with no row is said
    /// to be declared but not recorded, and no more. The release does drop an EPA that has left the
    /// curriculum, but a missing row does not show that that was the reason, so the sentence gives none.
    /// </para>
    /// </remarks>
    private static IEnumerable<string> DescribeCoverage(MsfCampaign campaign, IEnumerable<MsfRecordedEpa> evidence)
    {
        var recorded = evidence.ToArray();
        var recordedEpaIds = recorded.Select(epa => epa.EpaId).ToHashSet();

        // Per EPA, never per campaign: a campaign can be half recorded, and a panel told "recorded as one
        // activity each" about an EPA whose activity was never written would go looking for a record that
        // does not exist. Released with nothing recorded is terminal, not pending: Release refuses a second
        // attempt.
        var notRecorded = campaign.CoveredEpas
            .Where(entry => entry.Epa is not null && !recordedEpaIds.Contains(entry.EpaId))
            .Select(entry => entry.Epa.Code)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(code => code, StringComparer.Ordinal)
            .ToArray();

        if (recorded.Length == 0 && notRecorded.Length == 0)
        {
            yield return "names no EPA, so it recorded no evidence";
            yield break;
        }

        if (recorded.Length > 0)
        {
            yield return $"evidence recorded for {AndList(recorded.Select(epa => epa.EpaCode).ToArray())}, one activity each";
        }

        if (notRecorded.Length > 0)
        {
            yield return $"declared but not recorded: {AndList(notRecorded)}";
        }
    }
}
