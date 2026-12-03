using Microsoft.EntityFrameworkCore;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Application.Features.Reporting;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.EntrustmentDecisions;

namespace Wombat.Infrastructure.Reporting;

internal sealed partial class PortfolioPdfService
{
    /// <summary>
    /// Section 2's data (T405, flow 20, lane A): each summative review of this record that was ratified, is under appeal,
    /// or was closed after an appeal (Q22, cdS3: a formative check-in decides nothing, though <see cref="CommitteeReview.Close" />
    /// stamps it ratified, and is not printed). Like the STARs, not limited by the export's period.
    /// </summary>
    private async Task<CommitteeSectionData> LoadCommitteeAsync(
        PortfolioExportRequest request,
        PortfolioFrameData frame,
        CancellationToken cancellationToken)
    {
        _ = frame;

        var reviews = await _dbContext.Set<CommitteeReview>()
            .AsNoTracking()
            // T165: each decision says who took it.
            .Include(review => review.Decisions)
                .ThenInclude(decision => decision.Attendees)
            .Include(review => review.Appeals)
            .Include(review => review.Panel)
            .Where(review => review.TraineeUserId == request.TraineeUserId)
            .Where(review => !review.IsFormative
                && (review.State == CommitteeReviewState.Ratified
                    || review.State == CommitteeReviewState.UnderAppeal
                    || (review.State == CommitteeReviewState.Final && review.Appeals.Any())))
            .ToListAsync(cancellationToken);

        // The STARs each review issued (S4), by number, from IssuedByCommitteeReviewId (cdN1).
        var reviewIds = reviews.Select(review => review.Id).ToArray();
        var issued = await _dbContext.Set<EntrustmentDecision>()
            .AsNoTracking()
            .Where(decision => reviewIds.Contains(decision.IssuedByCommitteeReviewId))
            .Select(decision => new { decision.Id, decision.IssuedByCommitteeReviewId })
            .ToListAsync(cancellationToken);
        var issuedByReview = issued
            .GroupBy(decision => decision.IssuedByCommitteeReviewId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<int>)group.Select(decision => decision.Id).Order().ToList());

        // T170: the self-assessment each review froze, the one its snapshot reads (SelfAssessmentEvidence.Latest). Read from
        // the frozen lines, not the live activity, so the card says what the panel had. A review that froze none prints no
        // line, so a record without one prints as it did before.
        // Filtered in the query: Start freezes the key as WbaTool.NormalizeKey writes it, so the stored key is already in
        // that form; SelfAssessmentEvidence.Latest compares it again, as every reader does.
        var instrumentLines = await _dbContext.Set<CommitteeEvidence>()
            .AsNoTracking()
            .Where(line => reviewIds.Contains(line.ReviewId)
                && line.SourceType == CommitteeEvidenceSourceType.Activity
                && line.InstrumentKey == SelfAssessmentEvidence.WbaToolKey)
            .ToListAsync(cancellationToken);
        var selfAssessments = instrumentLines
            .GroupBy(line => line.ReviewId)
            .Select(group => SelfAssessmentEvidence.Latest(group))
            .OfType<CommitteeEvidence>()
            .ToDictionary(line => line.ReviewId);

        // Who signs each off, by its own form's word for them ("Mentor"), from the activity's pinned version.
        var signOffLabels = await FinishingNominee.LabelsByActivityAsync(
            _dbContext, selfAssessments.Values.Select(line => line.ActivityId!.Value), cancellationToken);

        // Everyone the cards name, in one read (T142's rule: a person is named, not shown by id). The composer has no
        // database, so it is handed the views with their names in them.
        var names = await PortfolioPeople.LoadNamesAsync(
            _dbContext,
            reviews.SelectMany(review => review.Decisions.SelectMany(decision => decision.Attendees).Select(attendee => attendee.UserId)
                .Append(review.RatifiedByUserId)
                .Concat(review.Appeals.SelectMany(appeal => new[] { appeal.LodgedByUserId, appeal.ResolvedByUserId })))
                .Concat(selfAssessments.Values.Select(line => line.AssessorUserId)),
            cancellationToken);

        var views = reviews.Select(review => View(
            review,
            issuedByReview.GetValueOrDefault(review.Id) ?? [],
            names,
            selfAssessments.TryGetValue(review.Id, out var selfAssessment)
                ? CommitteeSectionComponent.SelfAssessmentLine(
                    selfAssessment, names, signOffLabels.GetValueOrDefault(selfAssessment.ActivityId!.Value))
                : null));
        return new CommitteeSectionData(CommitteeReviewView.PrintOrder(views), names);
    }

    /// <summary>
    /// One review as its card prints it. The committee's decision is the one ratified: the decision a remitted appeal's
    /// replacement supersedes, else the latest recorded by the ratification. The appeal is the review's latest; a review
    /// is appealed once, since a resolved appeal closes it.
    /// </summary>
    internal static CommitteeReviewView View(
        CommitteeReview review,
        IReadOnlyList<int> starsIssued,
        IReadOnlyDictionary<string, string> names,
        string? selfAssessment = null)
    {
        var appeal = review.Appeals
            .OrderByDescending(item => item.LodgedOn)
            .ThenByDescending(item => item.Id)
            .FirstOrDefault();

        var current = review.GetCurrentDecision();
        var replacement = appeal?.Outcome == CommitteeAppealOutcome.Remitted && current?.SupersedesDecisionId is not null
            ? current
            : null;
        var ratified = replacement is not null
            ? review.Decisions.FirstOrDefault(decision => decision.Id == replacement.SupersedesDecisionId)
            : review.Decisions
                .Where(decision => review.RatifiedOn is not { } ratifiedOn || decision.DecidedOn <= ratifiedOn)
                .OrderByDescending(decision => decision.DecidedOn)
                .ThenByDescending(decision => decision.Id)
                .FirstOrDefault() ?? current;

        return new CommitteeReviewView(
            review.Id,
            CommitteeSectionComponent.TypeLine(review),
            review.State,
            review.Panel.Name,
            review.ReviewPeriodFrom,
            review.ReviewPeriodTo,
            review.ScheduledOn,
            review.RatifiedOn,
            Named(review.RatifiedByUserId, ratified, names),
            ratified is null ? null : DecisionView(ratified, names),
            starsIssued,
            appeal is null
                ? null
                : new CommitteeAppealView(
                    appeal.LodgedOn,
                    names.GetValueOrDefault(appeal.LodgedByUserId, appeal.LodgedByUserId),
                    appeal.Reason,
                    appeal.Outcome,
                    appeal.ResolvedOn,
                    Named(appeal.ResolvedByUserId, replacement, names)),
            replacement is null ? null : DecisionView(replacement, names),
            selfAssessment);
    }

    private static CommitteeDecisionView DecisionView(CommitteeDecision decision, IReadOnlyDictionary<string, string> names)
        => new(decision.Category, decision.Rationale, decision.Conditions, CommitteeSectionComponent.PresentLine(decision.Attendees, names));

    /// <summary>
    /// A person by name, "(chair)" after it when they sat as the chair of <paramref name="sitting" /> (S9: "by Thandi Zulu
    /// (chair)"); the id where no name is held; null for nobody.
    /// </summary>
    private static string? Named(string? userId, CommitteeDecision? sitting, IReadOnlyDictionary<string, string> names)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return null;
        }

        var name = names.GetValueOrDefault(userId, userId);
        var chaired = sitting?.Attendees.Any(attendee =>
            attendee.Role == DecisionPanelMemberRole.Chair && string.Equals(attendee.UserId, userId, StringComparison.Ordinal)) == true;
        return chaired ? $"{name} (chair)" : name;
    }
}
