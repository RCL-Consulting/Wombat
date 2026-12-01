using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Wombat.Application.Audit;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Email.Templates;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Curricula;
using Wombat.Domain.MultiSourceFeedback;

namespace Wombat.Application.Features.MultiSourceFeedback;

/// <remarks>
/// <c>Narrative</c> is redacted from the audit summary. The AuditPipelineBehavior audits every
/// request whose type name ends in "Command" and AuditPayloadSerializer writes its properties into
/// SummaryJson; this is the reviewer's written summary of what colleagues said about a named
/// trainee, up to 4000 characters of it, and it does not belong in an admin-searchable table. The
/// campaign and reviewer ids stay in the clear — who released what, and when. (T101)
/// <para>
/// <c>EntrustmentLevel</c> is NOT redacted, and deliberately: it is a single ordinal a named clinician
/// puts their name to, it is released to the trainee, and who asserted what level and when is exactly
/// the kind of thing an audit trail is for.
/// </para>
/// </remarks>
public sealed record ReleaseMsfCampaignCommand(
    int CampaignId,
    string ReviewerUserId,
    [property: Redact] string? Narrative,
    int? EntrustmentLevel,
    ClaimsPrincipal Principal) : IRequest;

public sealed class ReleaseMsfCampaignCommandValidator : AbstractValidator<ReleaseMsfCampaignCommand>
{
    public ReleaseMsfCampaignCommandValidator()
    {
        RuleFor(command => command.CampaignId).GreaterThan(0);
        RuleFor(command => command.ReviewerUserId).NotEmpty();
        RuleFor(command => command.Narrative).MaximumLength(4000);

        // A bound, not a ladder. The rung count is data — an entrustment scale is a seeded table — so
        // the real check is the pinned schema's min/max on `overall_level`, which SchemaValidator applies
        // when the evidence activity is built. This only rejects a value that cannot be an ordinal.
        RuleFor(command => command.EntrustmentLevel)
            .GreaterThanOrEqualTo(1)
            .When(command => command.EntrustmentLevel.HasValue);
    }
}

public sealed class ReleaseMsfCampaignCommandHandler : IRequestHandler<ReleaseMsfCampaignCommand>
{
    /// <summary>
    /// The single transition out of the evidence type's draft state, into its terminal one: <c>record</c>, on both
    /// <c>msf_cpsa</c> and <c>learner_feedback_cpsa</c>. Which of the two a release writes is
    /// <see cref="MsfEvidenceKinds.ActivityTypeKeyFor" />, the one mapping <see cref="MsfCampaignCoverage" /> reads
    /// coverage back by, so the writer and its readers cannot name two types (T186, T164).
    /// </summary>
    private const string RecordTransitionKey = "record";

    private readonly IApplicationDbContext _dbContext;
    private readonly IMsfAggregationService _aggregationService;
    private readonly IActivityService _activityService;
    private readonly IActivityReferenceDataService _referenceDataService;
    private readonly IUserAdministrationService _users;
    private readonly AccountNotices _notices;
    private readonly ILogger<ReleaseMsfCampaignCommandHandler> _logger;

    public ReleaseMsfCampaignCommandHandler(
        IApplicationDbContext dbContext,
        IMsfAggregationService aggregationService,
        IActivityService activityService,
        IActivityReferenceDataService referenceDataService,
        IUserAdministrationService users,
        AccountNotices notices,
        ILogger<ReleaseMsfCampaignCommandHandler> logger)
    {
        _dbContext = dbContext;
        _aggregationService = aggregationService;
        _activityService = activityService;
        _referenceDataService = referenceDataService;
        _users = users;
        _notices = notices;
        _logger = logger;
    }

    public async Task Handle(ReleaseMsfCampaignCommand request, CancellationToken cancellationToken)
    {
        await MsfCampaignRules.EnsureCampaignIsInScopeAsync(
            _dbContext, request.Principal, request.CampaignId, cancellationToken);

        var campaign = await MsfCampaignRules.GetCampaignGraphAsync(_dbContext, request.CampaignId, cancellationToken);

        // Learner feedback asserts no supervision level: its evidence type is unrated, because the learners judged the
        // teaching and nobody states what supervision it supports. Refused rather than dropped, so a level typed by
        // mistake is not silently lost, and before anything is touched (the audit pipeline commits a failed handler's
        // pending change). (T164)
        if (campaign.Template.Kind == MsfTemplateKind.LearnerFeedback && request.EntrustmentLevel is not null)
        {
            throw new MsfRefusedException(
                "Learner feedback records no supervision level. Release it without one.");
        }

        // The state is judged here, before any evidence is staged. MsfCampaign.Release judges it too, but by then the
        // evidence rows are staged on this context, and a refusal that is not a refused save is committed with them by the
        // audit pipeline (T201 discards only a refused save): a campaign withdrawn in another tab kept an MSF record on
        // the trainee's dashboard (the final browser check, 2026-09-25). A campaign released or withdrawn elsewhere gets
        // the same sentence as one that changed during the save.
        if (campaign.State is MsfCampaignState.Released or MsfCampaignState.Withdrawn)
        {
            throw new MsfRefusedException(CampaignChanged);
        }

        if (campaign.State != MsfCampaignState.UnderReview)
        {
            throw new MsfRefusedException("Only under-review campaigns can be released.");
        }

        // Only the release gates are read from this report, before the release has written any evidence.
        var report = _aggregationService.BuildReport(campaign, []);
        if (!report.ReadyForRelease)
        {
            throw new MsfRefusedException(
                report.TotalResponses < report.MinimumResponses
                    ? "The campaign cannot be released until the minimum response count is met."
                    : $"The campaign cannot be released until at least {report.MinimumRespondentCategories} " +
                      $"respondent groups report; only {report.SurvivingCategoryCount} did.");
        }

        // Whether the trainee is current, read before anything is touched: once her programme has ended she can no longer
        // open MSF reports, so no release mail is sent her (T369, F4). The release itself goes ahead (Q10).
        var standing = await MsfCampaignRules.SubjectStandingAsync(
            _dbContext, _users, campaign.SubjectUserId, cancellationToken);

        // EVERYTHING that can throw happens before the campaign is touched, and that ordering is the
        // point rather than a style. AuditWriter shares this scoped DbContext and saves, and
        // AuditPipelineBehavior writes an audit row from its catch - so an exception raised while
        // `State = Released` is pending on the tracked aggregate would COMMIT that release on the way
        // out, leaving a campaign released to the trainee with no evidence and no second attempt
        // possible, because MsfCampaign.Release refuses anything but UnderReview.
        var staged = await StageEvidenceAsync(campaign, request, cancellationToken);

        var utcNow = DateTime.UtcNow;
        campaign.Release(request.ReviewerUserId, request.Narrative, request.EntrustmentLevel, utcNow);

        if (staged > 0)
        {
            campaign.EvidenceRecordedOn = utcNow;
        }

        // One commit: the release, and the evidence it produced, or neither.
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            // The campaign's xmin token (MsfCampaignConfiguration) refused the save: it was withdrawn or released
            // elsewhere between this read and this save. Since T199 a campaign under review can be withdrawn, so a
            // coordinator's release can race another's withdraw. Carried as the inner exception, so the audit pipeline
            // still sees a refused save, discards the staged evidence and writes its row alone (T201); EF's own message
            // names row counts and a documentation link. (T199 review)
            throw new MsfRefusedException(CampaignChanged, exception);
        }

        if (standing.IsCurrent)
        {
            await SendReleasedNoticeAsync(campaign, request.ReviewerUserId, utcNow);
        }
    }

    /// <summary>
    /// The release mail (T369, Q8): after the save has committed, so a refused release mails nobody; a failed send is logged
    /// and the release stands (<see cref="AccountNotices" />). It names the questionnaire, the day and the releaser, and
    /// holds none of the feedback (<see cref="MsfReportReleasedEmail" />).
    /// </summary>
    private Task SendReleasedNoticeAsync(MsfCampaign campaign, string releasedByUserId, DateTime releasedOn)
        => _notices.SendAsync(campaign.SubjectUserId, "msf-report-released", async trainee =>
        {
            var names = await _users.GetDisplayNamesAsync([releasedByUserId], CancellationToken.None);
            return MsfReportReleasedEmail.Build(
                trainee.Email,
                campaign.Template.Name,
                campaign.Template.Kind,
                ProgrammeCalendar.DateOf(releasedOn),
                names.TryGetValue(releasedByUserId, out var name) ? name : null,
                // The report itself (T403, T13), not the list of them.
                _notices.LinkTo(MailRoutes.MyMsfReport(campaign.Id)));
        });

    /// <summary>
    /// MSF reports, the trainee's list: the Web's <c>MsfLinks.MyReports</c> (a Web test holds the two equal). Since T403 (T13)
    /// the release mail links the released report itself (<see cref="MailRoutes.MyMsfReport" />), under this path.
    /// </summary>
    public const string MyReportsPath = "/msf/my-reports";

    /// <summary>
    /// The refusal when the campaign changed between being read and the save: it was released or withdrawn elsewhere.
    /// Nothing this attempt did is stored, the evidence it staged included. (T199 review) Shown on the report page, which
    /// reads the campaign again and shows its state, so it names no other page, as the close's refusal is worded (T225).
    /// </summary>
    public const string CampaignChanged =
        "The campaign changed while it was being released: it was released or withdrawn elsewhere. This attempt did not " +
        "release it and recorded no evidence. If it is still under review, release it again.";

    /// <summary>
    /// Stages one terminal evidence activity per covered EPA that the campaign may still cover, without saving:
    /// <c>msf_cpsa</c> for multi-source feedback, <c>learner_feedback_cpsa</c> for learner feedback. Returns how many.
    /// (T121, T164)
    /// </summary>
    /// <remarks>
    /// <para>
    /// One activity per EPA rather than one naming many, because <c>curriculum_item_match</c> reads a
    /// single integer out of <c>DataJson</c>. A list would need a new match rule - a DSL change carrying
    /// the Parse-and-Serialize trap - for no gain, and per-EPA rows are what a committee wants anyway:
    /// each EPA's evidence standing on its own.
    /// </para>
    /// <para>
    /// Nothing respondent-identifying goes into <c>DataJson</c>, ever. No email, no per-respondent
    /// comment, no per-category breakdown. <c>AccessReportBuilder</c> puts an activity's whole
    /// <c>DataJson</c> into the subject's data-subject access report (T112), and the portfolio PDF
    /// prints it. The payload is therefore built from campaign fields and from the request, never from
    /// the aggregate report this handler is also holding - that object contains every verbatim comment.
    /// </para>
    /// <para>
    /// Per College decision D8 the seed ships <c>"counts_for": []</c>: MSF is required evidence tracked
    /// in its own right and consumes none of Annexure A's 55 encounters. So no
    /// <c>CurriculumItemProgress</c> row moves and <c>ActivityTransition.CreditedItemCount</c> stays
    /// null - T108's three-valued contract for "credit was never evaluated".
    /// </para>
    /// </remarks>
    private async Task<int> StageEvidenceAsync(
        MsfCampaign campaign,
        ReleaseMsfCampaignCommand request,
        CancellationToken cancellationToken)
    {
        if (campaign.EvidenceRecordedOn is not null)
        {
            _logger.LogInformation(
                "MSF campaign {CampaignId} already recorded its evidence on {RecordedOn}; not repeating the fan-out.",
                campaign.Id,
                campaign.EvidenceRecordedOn);
            return 0;
        }

        // Re-validated rather than trusted from creation: a trainee may have been moved between curricula
        // while the response window was open. An EPA that has left the curriculum is DROPPED with a log
        // line, not thrown on - a release must not fail because an administrator moved someone, and the
        // feedback is still released to the trainee either way. The predicate is the one create applied
        // (MsfCampaignRules.CoverableEpaIdsAsync), so for learner feedback an EPA whose list has stopped
        // naming it since is dropped the same way. (T164)
        var kind = campaign.Template.Kind;
        var coverable = await MsfCampaignRules.CoverableEpaIdsAsync(
            _referenceDataService, campaign.SubjectUserId, kind, cancellationToken);

        var declared = campaign.CoveredEpas.Select(covered => covered.EpaId).Distinct().OrderBy(id => id).ToArray();
        var covered = declared.Where(coverable.Contains).ToArray();

        foreach (var dropped in declared.Except(covered))
        {
            _logger.LogWarning(
                "MSF campaign {CampaignId} ({Kind}) declared EPA {EpaId} but it may no longer cover it for " +
                "{SubjectUserId}; no evidence recorded for it.",
                campaign.Id,
                kind,
                dropped,
                campaign.SubjectUserId);
        }

        if (covered.Length == 0)
        {
            _logger.LogWarning(
                "MSF campaign {CampaignId} released with no coverable EPA, so it recorded no evidence.",
                campaign.Id);
            return 0;
        }

        var payloads = covered
            .Select(epaId => BuildEvidenceDataJson(campaign, request, epaId))
            .ToArray();

        var staged = await _activityService.StageCompletedAsync(
            new RecordCompletedActivitiesInput(
                MsfEvidenceKinds.ActivityTypeKeyFor(kind),
                campaign.SubjectUserId,
                request.ReviewerUserId,
                RecordTransitionKey,
                payloads,
                request.Principal),
            cancellationToken);

        // Marked per EPA, not only on the campaign: declaring coverage and recording evidence are
        // different facts, and a release honours the first for EPAs it cannot honour the second for.
        // Nothing reads this stamp any more (T186): the committee snapshot, the coverage grid, the campaign
        // report and the portfolio PDF all read the rows staged above (MsfCampaignCoverage), because
        // campaigns released before the stamp existed have the rows and not the stamp.
        var recordedOn = DateTime.UtcNow;
        foreach (var epa in campaign.CoveredEpas.Where(entry => covered.Contains(entry.EpaId)))
        {
            epa.RecordedOn = recordedOn;
        }

        return staged;
    }

    /// <summary>
    /// The one evidence payload for one EPA. Reads the narrative and the level from the REQUEST
    /// rather than from the campaign, because the campaign has deliberately not been released yet
    /// when this runs.
    /// </summary>
    private static string BuildEvidenceDataJson(
        MsfCampaign campaign,
        ReleaseMsfCampaignCommand request,
        int epaId)
    {
        var data = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["epa_id"] = epaId,
            // The link back to the campaign, and the only one: coverage is read from these rows by it (T186).
            [MsfCampaignCoverage.CampaignIdField] = campaign.Id,

            // The day the window actually shut, not the release date: that is when the evidence was
            // complete. It is what Activity.ObservedOn is stamped from (T119) and what [T130]'s period
            // resolver will bucket on, so it has to be the clinical date rather than the paperwork one.
            ["observed_on"] = EvidenceCompleteOn(campaign).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["respondent_count"] = campaign.Responses.Count
        };

        if (campaign.Template.Kind == MsfTemplateKind.LearnerFeedback)
        {
            // A count, never the contexts' names: the record is printed in the portfolio and handed over in an access
            // report, and the names stay on the campaign's report beside the feedback they describe. (T164)
            data["teaching_context_count"] = campaign.RespondedTeachingContexts().Count;
        }
        else if (request.EntrustmentLevel is int level)
        {
            data["overall_level"] = level;
        }

        if (!string.IsNullOrWhiteSpace(request.Narrative))
        {
            data["summary"] = request.Narrative.Trim();
        }

        return JsonSerializer.Serialize(data);
    }

    /// <summary>
    /// The day the response window actually shut.
    /// </summary>
    /// <remarks>
    /// <c>ClosedOn</c> rather than <c>ClosesOn</c>, because a coordinator can close a campaign early
    /// and <c>ClosesOn</c> is only the date it was scheduled to shut. Dating the evidence from the
    /// schedule would stamp a FUTURE <c>ObservedOn</c> on a campaign closed ahead of time, which would
    /// put it outside the committee review window it belongs to and into the wrong period for
    /// [T130]'s quota. The fallback cannot be reached today - release refuses anything but
    /// <c>UnderReview</c>, which only <c>Close</c> produces - and is here so that stops being an
    /// assumption. <c>StartCommitteeReview</c> windows the campaign itself by the same South African date (T325), so a
    /// panel sees the report and these activities together; change one and you must change the other.
    /// </remarks>
    private static DateOnly EvidenceCompleteOn(MsfCampaign campaign)
        => campaign.ClosedOn is DateTime closedOn
            ? ProgrammeCalendar.DateOf(closedOn)
            : campaign.ClosesOn;
}
