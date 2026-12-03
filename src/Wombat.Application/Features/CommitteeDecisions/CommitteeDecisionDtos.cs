using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Application.Features.CommitteeDecisions;

public sealed record DecisionPanelMemberInput(string UserId, DecisionPanelMemberRole Role);

public sealed record DecisionPanelMemberDto(
    int Id,
    string UserId,
    DecisionPanelMemberRole Role)
{
    /// <summary>
    /// The member's name as stored ("First Last", a pseudonym after an erasure), or null where the read names nobody: only
    /// <c>GetDecisionPanelByIdQuery</c> fills it, so a panel's page names a member who can no longer sit (T364, M6; T260).
    /// </summary>
    public string? Name { get; init; }
}

/// <summary>A panel member by name as stored, with the seat they hold: the panels list's Members (T364, round 3 M8).</summary>
public sealed record DecisionPanelMemberNameDto(string Name, DecisionPanelMemberRole Role);

/// <summary>
/// A review still open before a panel: scheduled, in progress, or decided and awaiting ratification, the states that hold
/// what the panel sits as (<c>SetDecisionPanelBodyCommand</c>). A panel's page lists them under About this panel and
/// links each the reader may open. (T364, round 2 "Data the build must add")
/// </summary>
/// <param name="Period">The review's period, "2026 S2".</param>
/// <param name="StateInSentence">Its state as a sentence says it, "scheduled".</param>
/// <param name="MayOpen">Whether the reader may open the review's page, by the review read ladder.</param>
public sealed record PanelOpenReviewDto(int Id, string Period, CommitteeReviewState State, string StateInSentence, bool MayOpen);

/// <param name="DecisionBodyKey">The College committee the panel sits as (T131), or null for a general panel.</param>
/// <param name="DecisionBodyName">That committee's name, or null for a general panel.</param>
public sealed record DecisionPanelSummaryDto(
    int Id,
    string Name,
    DecisionPanelScope Scope,
    int? InstitutionId,
    int? SpecialityId,
    int MemberCount,
    string? DecisionBodyKey = null,
    string? DecisionBodyName = null)
{
    /// <summary>
    /// Whether the caller may open this panel to change it: the rule panel update and the panel form's read demand
    /// (<c>CommitteeDecisionAuthorization.PanelReachAsync</c>), so the panel list offers Edit exactly where the form would
    /// open. Never for someone who holds Trainee (T256). Filled by <c>ListDecisionPanelsQuery</c>; false from everywhere
    /// else.
    /// </summary>
    public bool CallerMayManage { get; init; }

    /// <summary>The institution the panel runs at, by name; filled by <c>ListDecisionPanelsQuery</c> (T364).</summary>
    public string? InstitutionName { get; init; }

    /// <summary>The speciality a Speciality-scoped panel covers, by name; null for an institution-wide panel (T364).</summary>
    public string? SpecialityName { get; init; }

    /// <summary>
    /// Who sits on the panel, by name as stored: the chair, then the members, then the external members, each in the order
    /// they were seated. Filled by <c>ListDecisionPanelsQuery</c>, so the list names who sits (T364, round 3 M8).
    /// </summary>
    public IReadOnlyList<DecisionPanelMemberNameDto> MemberNames { get; init; } = [];
}

/// <param name="DecisionBodyKey">The College committee the panel sits as (T131), or null for a general panel.</param>
/// <param name="DecisionBodyName">That committee's name, or null for a general panel.</param>
public sealed record DecisionPanelDetailDto(
    int Id,
    string Name,
    DecisionPanelScope Scope,
    int? InstitutionId,
    int? SpecialityId,
    IReadOnlyList<DecisionPanelMemberDto> Members,
    string? DecisionBodyKey = null,
    string? DecisionBodyName = null)
{
    /// <summary>The institution the panel runs at, by name; filled by <c>GetDecisionPanelByIdQuery</c> (T364, Q6).</summary>
    public string? InstitutionName { get; init; }

    /// <summary>The speciality a Speciality-scoped panel covers, by name; filled by <c>GetDecisionPanelByIdQuery</c> (T364).</summary>
    public string? SpecialityName { get; init; }

    /// <summary>
    /// The reviews still open before the panel, oldest first (T364, Q6; C13). Filled by <c>GetDecisionPanelByIdQuery</c>.
    /// </summary>
    public IReadOnlyList<PanelOpenReviewDto> OpenReviews { get; init; } = [];

    /// <summary>
    /// Why the College committee the panel sits as cannot change now, in the words <c>SetDecisionPanelBodyCommand</c>
    /// refuses with, naming the first open review; null while no review holds it. The page shows it in place of the select,
    /// so the lock is read before anything is tried (T364, F5; step 4.13). Filled by <c>GetDecisionPanelByIdQuery</c>.
    /// </summary>
    public string? DecisionBodyLock { get; init; }
}

public sealed record CommitteeReviewListItemDto(
    int Id,
    string TraineeUserId,
    int PanelId,
    string PanelName,
    DateOnly ReviewPeriodFrom,
    DateOnly ReviewPeriodTo,
    DateOnly ScheduledOn,
    CommitteeReviewState State,
    CommitteeDecisionCategory? CurrentDecisionCategory,
    DateTime? RatifiedOn,
    bool IsFormative = false,
    CommitteeReviewType ReviewType = CommitteeReviewType.AnnualProgression)
{
    /// <summary>The academic year of the period the review sits for (T131, Decision 4).</summary>
    public required int AcademicYear { get; init; }

    /// <summary>The semester, 1 or 2, of the period the review sits for.</summary>
    public required int Semester { get; init; }

    /// <summary>The period the review sits for: "2026 S1".</summary>
    public string PeriodLabel => $"{AcademicYear} S{Semester}";

    /// <summary>The review's state in words, "In progress", as every surface prints it (T250).</summary>
    public string StateLabel => CommitteeDecisionWording.StateLabel(State);

    /// <summary>
    /// Whether the review's decision records a progression category: false for an entrustment-only review (T131 slice 5),
    /// whose <see cref="CurrentDecisionCategory" /> is null once decided as well as before.
    /// </summary>
    public bool DecidesProgression => CommitteeReviewTypes.DecidesProgression(ReviewType);

    /// <summary>
    /// Whether the committee has recorded its decision: a summative review that is decided, ratified, under appeal or
    /// final. Said apart from <see cref="CurrentDecisionCategory" />, which is null on an entrustment-only review's
    /// decision too (T131 slice 5).
    /// </summary>
    public bool HasDecision => !IsFormative && State is CommitteeReviewState.Decided or CommitteeReviewState.Ratified
        or CommitteeReviewState.UnderAppeal or CommitteeReviewState.Final;

    /// <summary>
    /// Whose review it is, by name (<see cref="Wombat.Application.Common.Users.UserDisplayNames.NameOf" />): the
    /// schedule's Trainee column (T142). Filled by <c>ListReviewsForPanelQuery</c> in one lookup for the page. Null from
    /// the trainee's own list and the chair's, which do not show it, and from scheduling.
    /// </summary>
    public string? TraineeName { get; init; }

    /// <summary>
    /// The name of the institution whose panel holds the review: Committee reviews' caption names it, "Committee reviews
    /// at Kgosi Kgari Teaching Hospital, newest scheduled first" (T364, C10). Filled by <c>ListReviewsForPanelQuery</c>;
    /// null elsewhere.
    /// </summary>
    public string? InstitutionName { get; init; }
}

/// <param name="Category">
/// The progression outcome, or null on an entrustment-only review's decision, whose decision is the STARs staged at it
/// (T131 slice 5).
/// </param>
public sealed record CommitteeDecisionDto(
    int Id,
    CommitteeDecisionCategory? Category,
    string Rationale,
    string? Conditions,
    DateTime DecidedOn,
    string DecidedByChairUserId,
    int? SupersedesDecisionId)
{
    /// <summary>
    /// The committee's one sentence about the EPAs it did not decide at the sitting, or null (T361, D53): printed under every
    /// line that reads "Not decided at this sitting" (<see cref="CommitteeAgendaLineDto.ReadsNotDecided" />). A remitted
    /// appeal's replacement carries the original's (E5).
    /// </summary>
    public string? UndecidedNote { get; init; }

    /// <summary>
    /// Who was recorded as present when this decision was taken, chair first, with the role each held then (T165).
    /// Each decision keeps its own sitting: a decision an appeal remitted names whoever sat for the appeal.
    /// </summary>
    public IReadOnlyList<CommitteePersonDto> Attendees { get; init; } = [];
}

public sealed record CommitteeAppealDto(
    int Id,
    DateTime LodgedOn,
    string LodgedByUserId,
    string Reason,
    DateTime? ResolvedOn,
    string? ResolvedByUserId,
    CommitteeAppealOutcome? Outcome)
{
    /// <summary>
    /// Who lodged the appeal, by name (<see cref="Wombat.Application.Common.Users.UserDisplayNames.NameOf" />): the
    /// committee's "Appeal by Nomsa Mahlangu" (T366, T308). Filled by <c>GetCommitteeReviewByIdQuery</c> and
    /// <c>GetMyCommitteeReviewQuery</c> for every reader, in the one lookup that names the page; null from the commands,
    /// whose mapper names nobody.
    /// </summary>
    public string? LodgedByName { get; init; }

    /// <summary>
    /// Who resolved the appeal, by name, or null while it is open: "Resolved 2026-10-13 by Thandi Zulu" (T366, T308).
    /// Filled as <see cref="LodgedByName" /> is.
    /// </summary>
    public string? ResolvedByName { get; init; }
}

/// <summary>
/// One frozen line of a review's evidence snapshot. The parameters from <paramref name="EpaId" /> on are T167's and are
/// null on a line frozen before it, and on an MSF campaign's line, which reports across EPAs.
/// </summary>
/// <param name="EpaId">The EPA the activity is evidence for (its stamped <c>Activity.EpaId</c>), or null.</param>
/// <param name="EpaCode">That EPA's code when the review started.</param>
/// <param name="EpaTitle">That EPA's title when the review started.</param>
/// <param name="InstrumentKey">The type's <c>WbaToolKey</c>, or null when it declares none.</param>
/// <param name="InstrumentName">The instrument by name, else the activity type's name.</param>
/// <param name="IsRatedInstrument">
/// Whether the pinned version rates the trainee at all. False is an unrated instrument; true with no
/// <paramref name="RatingLabel" /> is a rating nobody recorded.
/// </param>
/// <param name="RatingOrder">The rung as the stored ordinal.</param>
/// <param name="RatingLabel">The rung as a clinician reads it ("3a"), else the bare ordinal.</param>
/// <param name="ObservedOn">When the encounter happened.</param>
/// <param name="ObservedOnDeclared">
/// False when nobody stated an encounter date and <paramref name="ObservedOn" /> is only the day the activity was
/// created (T161, T197).
/// </param>
/// <param name="SourceState">The activity's workflow state, or the campaign's state, when the review started.</param>
/// <param name="SourceStateLabel">
/// That state as the page prints it: the label frozen with it (T220), or the key for a line frozen before T220.
/// </param>
/// <param name="SourceFinished">
/// Whether that was finished work: a terminal state of the activity's pinned workflow (D44), or a released campaign. Null
/// on a line frozen before T131. The page says when every item a staged decision names was unfinished; nothing refuses it.
/// </param>
/// <param name="AssessorUserId">
/// Who the pinned version names as the assessor, as frozen at Start (T165): the rater, or for an unrated line the person
/// whose sign-off finishes it (T170); null when it names nobody. An id, used to compare a rated line with the panel's
/// chair, and named on the page by <see cref="CommitteeEvidenceDto.AssessorName" />.
/// </param>
public sealed record CommitteeEvidenceDto(
    int Id,
    CommitteeEvidenceSourceType SourceType,
    int? ActivityId,
    int? MsfCampaignId,
    int? SupervisorReportId,
    string SourceLabel,
    string Summary,
    DateTime? SourceRecordedOn,
    int? EpaId = null,
    string? EpaCode = null,
    string? EpaTitle = null,
    string? InstrumentKey = null,
    string? InstrumentName = null,
    bool? IsRatedInstrument = null,
    int? RatingOrder = null,
    string? RatingLabel = null,
    DateOnly? ObservedOn = null,
    bool? ObservedOnDeclared = null,
    string? SourceState = null,
    bool? SourceFinished = null,
    string? AssessorUserId = null,
    string? SourceStateLabel = null,
    int? ActivityTypeId = null)
{
    /// <summary>
    /// The heading the snapshot groups a line under when its type declares no instrument (T428): the type's name, and
    /// where another type in the snapshot shares it, or a College instrument in it is called the same, whose the type is
    /// (<see cref="Wombat.Application.Features.Activities.ActivityTypeHeadings" />). Filled by
    /// <c>GetCommitteeReviewByIdQuery</c>; null on a line with an instrument, a line frozen before T428 whose activity is
    /// gone, and from the commands, whose mapper reads no owner. The page then prints <see cref="InstrumentName" />.
    /// </summary>
    /// <remarks>
    /// Read live, not frozen: the name is the one frozen at Start, but whose the type is is read when the page is, so an
    /// owner renamed since (an institution, a College's short code) changes the words. Which lines group together does not
    /// change; that rests on the frozen <see cref="ActivityTypeId" />.
    /// </remarks>
    public string? TypeHeading { get; init; }

    /// <summary>
    /// The line's item label as the snapshot table and the evidence picker print it (T428 review): its
    /// <see cref="SourceLabel" />, except where its type's name clashes with another's in the snapshot, when the heading
    /// that says whose it is takes the name's place, "Reflection, set by the platform #12". A unique name reads as before.
    /// </summary>
    public string ItemLabel
        => ActivityId is int activityId &&
           !string.IsNullOrWhiteSpace(TypeHeading) &&
           !string.Equals(TypeHeading, InstrumentName, StringComparison.Ordinal)
            ? string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{TypeHeading} #{activityId}")
            : SourceLabel;

    /// <summary>
    /// An activity line frozen before T167, which recorded none of the columns above: every activity line frozen since
    /// carries its encounter date. The page lists these as they were written rather than under an EPA they never named.
    /// </summary>
    public bool FrozenBeforeLinesNamedTheirEpa => SourceType == CommitteeEvidenceSourceType.Activity && ObservedOn is null;

    /// <summary>
    /// Whether a staged entrustment decision may name this line as evidence it rests on: the predicate the staging
    /// handler enforces, so the page's picker offers exactly those lines (D38, T131).
    /// </summary>
    public bool CanGroundADecision => Wombat.Application.Features.EntrustmentDecisions.StagedEvidence.CanGround(SourceType);

    /// <summary>
    /// The assessor <see cref="AssessorUserId" /> names, by name (<c>UserDisplayNames.NameOf</c>), for the review page's
    /// snapshot and its line form: "Mini-CEX (Paediatrics) #12 · Thandi Zulu" (T361, round 3 items 23, 30). Filled by
    /// <c>GetCommitteeReviewByIdQuery</c> in the one lookup it already makes; null where the line names nobody, and from the
    /// commands, whose mapper names nobody.
    /// </summary>
    public string? AssessorName { get; init; }

    /// <summary>
    /// For a self-assessment line (T170), the label its pinned version gives the field whose nominee signs it off
    /// ("Mentor"), so a form an institution declares as the instrument with a "Supervisor" reads as such. Filled by
    /// <c>GetCommitteeReviewByIdQuery</c>; null where the activity is gone or its version names no single such field.
    /// </summary>
    public string? SignOffLabel { get; init; }
}

public sealed record CommitteeReviewDetailDto(
    int Id,
    string TraineeUserId,
    int PanelId,
    string PanelName,
    DateOnly ReviewPeriodFrom,
    DateOnly ReviewPeriodTo,
    DateOnly ScheduledOn,
    CommitteeReviewState State,
    DateTime? StartedOn,
    string? StartedByUserId,
    DateTime? RatifiedOn,
    string? RatifiedByUserId,
    DateTime? FinalizedOn,
    IReadOnlyList<CommitteeDecisionDto> Decisions,
    IReadOnlyList<CommitteeAppealDto> Appeals,
    IReadOnlyList<CommitteeEvidenceDto> EvidenceItems,
    bool IsFormative = false,
    CommitteeReviewType ReviewType = CommitteeReviewType.AnnualProgression)
{
    /// <summary>The academic year of the period the review sits for (T131, Decision 4).</summary>
    public required int AcademicYear { get; init; }

    /// <summary>The semester, 1 or 2, of the period the review sits for.</summary>
    public required int Semester { get; init; }

    /// <summary>The period the review sits for: "2026 S1".</summary>
    public string PeriodLabel => $"{AcademicYear} S{Semester}";

    /// <summary>The review's state in words, "Under appeal", as every surface prints it (T250).</summary>
    public string StateLabel => CommitteeDecisionWording.StateLabel(State);

    /// <summary>
    /// Whether the review's decision records a progression category (T131 slice 5): false for an entrustment-only review,
    /// whose decision is the STARs staged at it. The page's decision and remit forms ask for a category only when true,
    /// which is when the handlers require one.
    /// </summary>
    public bool DecidesProgression => CommitteeReviewTypes.DecidesProgression(ReviewType);

    /// <summary>
    /// The review's type as the page says it: "Formative check-in" for a formative review, else the type's label
    /// (<see cref="CommitteeDecisionWording.ReviewTypeLabel(CommitteeReviewType, bool)" />, T361, T309 item 2).
    /// </summary>
    public string ReviewTypeLabel => CommitteeDecisionWording.ReviewTypeLabel(ReviewType, IsFormative);

    /// <summary>
    /// The review's agenda (T131 slice 4). Filled by <c>GetCommitteeReviewByIdQuery</c>, through the review's read ladder.
    /// Null from the commands that answer with the review: the mapper they share reads nothing, so the review page reads
    /// the agenda again (<c>GetCommitteeAgendaQuery</c>) after each action.
    /// </summary>
    public CommitteeAgendaDto? Agenda { get; init; }

    /// <summary>
    /// Whose review it is, by name (<see cref="Wombat.Application.Common.Users.UserDisplayNames.NameOf" />): the
    /// review page's Trainee (T142). Filled by <c>GetCommitteeReviewByIdQuery</c>. Null from the commands that answer
    /// with the review: <c>CommitteeDecisionMappings.ToDetailDto</c> is shared with six commands and does no lookup, so
    /// the review page reads the review back through the query after each action.
    /// </summary>
    public string? TraineeName { get; init; }

    /// <summary>
    /// Whether the caller may export the trainee's portfolio (T379, flow 13, F1 and M1): the export command's own check,
    /// <c>TraineeScopeResolver.MayReadAsync</c> on <see cref="TraineeUserId" />, so the page offers "Export ‹name›'s
    /// portfolio" in its header only where the export would not be refused (a review whose trainee is elsewhere, say).
    /// Filled by <c>GetCommitteeReviewByIdQuery</c>; false from the commands that answer with the review, as
    /// <see cref="TraineeName" /> is, so the page keeps the value it read.
    /// </summary>
    public bool MayExport { get; init; }

    /// <summary>
    /// The day the review was withdrawn, or null (<c>CommitteeReview.Withdraw</c>, T258): the South African calendar day of
    /// the moment it records (<c>ProgrammeCalendar.DateOf</c>), the day an erasure ends the trainee's profile on.
    /// </summary>
    public DateOnly? WithdrawnOn { get; init; }

    /// <summary>Why the review was withdrawn, as recorded with the withdrawal, or null (T258).</summary>
    public string? WithdrawalReason { get; init; }

    /// <summary>
    /// The trainee's preferred profile (<c>TraineeScopeResolver.PreferredProfiles</c>) while it is at the panel's
    /// institution, or null: the registrar page's id (<c>/programme/trainees/{id}</c>, flow 06), which the review page
    /// links to as "Lerato Molefe's progress" for the roles that page admits (T361, round 2 review 10). Null once the
    /// trainee trains elsewhere, where that page would not open for this panel's staff. Filled by
    /// <c>GetCommitteeReviewByIdQuery</c>; null from the commands that answer with the review.
    /// </summary>
    public int? TraineeProfileId { get; init; }

    /// <summary>
    /// The trainee's training year at the end of the review's period (<c>TraineeProfile.GetStage</c>), read on the
    /// programme's last day when it ended sooner, from the profile at the panel's institution; null with none, or before
    /// the programme started (T361, E6: "Training year 4" in the page's subtitle). Filled by
    /// <c>GetCommitteeReviewByIdQuery</c>; null from the commands that answer with the review.
    /// </summary>
    public int? TrainingYear { get; init; }

    /// <summary>
    /// The panel's institution by name, "Kgosi Kgari Teaching Hospital": whose coordinators and institutional
    /// administrators read an appeal's reason, as the trainee's lodge block says (T366, round 2's data row). Filled by
    /// <c>GetMyCommitteeReviewQuery</c>, the one page that says it; null everywhere else.
    /// </summary>
    public string? PanelInstitutionName { get; init; }

    /// <summary>The rule a decision's attendance is held to, as the review page states it (T165).</summary>
    public static string QuorumRule => CommitteeReview.QuorumRule;

    /// <summary>
    /// The review's panel as it stands, chair first (T165). The record-decision and remit forms offer as present only
    /// those who may sit (<see cref="CommitteePersonDto.MaySit" />).
    /// </summary>
    public IReadOnlyList<CommitteePersonDto> PanelMembers { get; init; } = [];

    /// <summary>
    /// Whether the caller holds the panel's Chair seat and may sit at this review now, and so may take the chair's actions
    /// at it: record the decision, ratify it, close a formative review, and stage and remove entrustment decisions (T213,
    /// T256). Filled by <c>GetCommitteeReviewByIdQuery</c> with the predicate those
    /// handlers demand (<c>CommitteeDecisionAuthorization.Chairs</c>), so the review page offers the chair's controls to
    /// the chair alone, and only while the chair may sit (<c>PanelSeat.SittingAt</c>): before T213 it offered them to every
    /// reader, and each refused on the click, and before T256 it offered them to a chair who had lost the CommitteeMember
    /// role, moved or been deactivated. False from everywhere else, so nobody is offered them on the strength of a copy
    /// that never asked. Those handlers also demand the trainee check, so the page offers the controls only while
    /// <see cref="TraineeElsewhere" /> is null as well.
    /// </summary>
    public bool CallerChairs { get; init; }

    /// <summary>
    /// Why nobody can take the chair's actions at this review now, or null when its chair can: the panel's chair may not
    /// sit at it (<c>PanelSeat.SittingAt</c>: an active committee member at the panel's institution who is not a trainee,
    /// and never the trainee under review), which every chair's action demands (T256). To the Chair seat's holder it is the
    /// sentence their click would be refused with (<c>PanelSeat.MayNotChairFromSeat</c>); to everyone else it names the
    /// chair (<c>PanelSeat.ChairCannotAct</c>). Filled by <c>GetCommitteeReviewByIdQuery</c> while the review is
    /// scheduled, in progress or decided; null in every other state, where no chair's action is open or to come, and
    /// from everywhere else. The review page shows it where the chair's controls, or the note naming the chair, would be.
    /// </summary>
    public string? ChairCannotAct { get; init; }

    /// <summary>
    /// Whether the caller may start this review: it is scheduled, and they are a member of its panel who may sit at it now
    /// (an active committee member at the panel's institution who is not a trainee, and never the trainee under review,
    /// T279), a Coordinator of the panel's institution, or a global Administrator (T194). Filled by
    /// <c>GetCommitteeReviewByIdQuery</c> with the predicate starting demands
    /// (<c>CommitteeDecisionAuthorization.WorksOnReview</c>), so the review page offers Start to exactly the people the
    /// handler lets start it: an InstitutionalAdmin who reads the review without a seat on its panel is not offered it.
    /// Starting also demands the trainee check (<see cref="TraineeElsewhere" />). False in every other state, where
    /// nobody may start it, and from everywhere else.
    /// </summary>
    public bool CallerMayStart { get; init; }

    /// <summary>
    /// Whether the caller sits on the panel's appeal body, as its chair or an external member, and may act from that seat
    /// now, and so may resolve an appeal (T213, T237): the two checks resolving demands, the seat
    /// (<c>CommitteeDecisionAuthorization.ResolvesAppeals</c>) and being on the appeal body that can act
    /// (<c>PanelSeat.AppealBodyAt</c>, the list <see cref="AppealBody" /> names). So a reader offered the resolve form is
    /// always among those the appeal-body note would name, and one who holds the seat but may no longer sit reads the
    /// note instead. Filled by <c>GetCommitteeReviewByIdQuery</c>; false from everywhere else.
    /// </summary>
    public bool CallerResolvesAppeals { get; init; }

    /// <summary>
    /// Why the panel cannot act on this review now, or null when it can: its trainee no longer trains at the panel's
    /// institution, so starting it and every one of the chair's actions refuse (<c>CommitteeTraineeScope</c>, T182). The
    /// sentence those handlers refuse with. Filled by <c>GetCommitteeReviewByIdQuery</c> for this caller, by the predicate
    /// they demand, while the review is scheduled, in progress or decided; null for a global Administrator, whom they do
    /// not refuse on it, and in every other state, where no action it gates is open. The review page offers the chair's
    /// controls, and Start, only while it is null, and shows it instead (T213 review). An appeal is not gated by it.
    /// </summary>
    public string? TraineeElsewhere { get; init; }

    /// <summary>
    /// Why this panel cannot take a decision now, or null when it can: its chair may not sit, or fewer than
    /// <see cref="CommitteeReview.Quorum" /> of its members may (T165, <c>PanelSeat</c>). The page disables Record, and
    /// the remit form's Resolve, and shows this as the reason, rather than let the server refuse after the chair has
    /// written the decision.
    /// </summary>
    public string? PanelShortfall
    {
        get
        {
            var chair = PanelMembers.FirstOrDefault(member => member.Role == DecisionPanelMemberRole.Chair);
            if (chair is not { MaySit: true })
            {
                return "The panel's chair cannot be recorded as present: only an active committee member at the " +
                       "panel's institution who is not a trainee can, and never the trainee under review. A panel " +
                       "administrator must name another chair.";
            }

            return PanelMembers.Count(member => member.MaySit) < CommitteeReview.Quorum
                ? "Only the chair can be recorded as present: a decision needs the chair and at least one other, each an " +
                  "active committee member at the panel's institution who is not a trainee, and none the trainee under " +
                  "review. A panel administrator must add a member."
                : null;
        }
    }

    /// <summary>
    /// Who can resolve the appeal now, chair first: the panel's Chair and External members who may sit on it now
    /// (<c>PanelSeat.AppealBodyAt</c>: an active committee member at the panel's institution who is not a trainee), and
    /// never the trainee under review. The resolve handler demands the caller is on this list, and the note that tells a
    /// reader not offered the resolve form who resolves the appeal names only these (T237): before T237 it named every
    /// External member, a trainee seated as one included, who since T194 cannot act, and it said so to the trainee on
    /// their own appeal. Filled by <c>GetCommitteeReviewByIdQuery</c> while the review is under appeal, for every reader,
    /// the trainee included, and empty on the query's copy of a review in any other state. A command's answer carries the
    /// page's own copy over (<see cref="WithNamesFrom" />), so it can be stale there once the answer has left the appeal;
    /// the page reads it only under appeal.
    /// </summary>
    public IReadOnlyList<CommitteePersonDto> AppealBody { get; init; } = [];

    /// <summary>
    /// Why the decision cannot be ratified for want of a quorum, or null when it can (<c>CommitteeReview.QuorumShortfall</c>,
    /// T165). Set only on a decided summative review: the page disables Ratify and shows this as its reason.
    /// </summary>
    public string? QuorumShortfall { get; init; }

    /// <summary>
    /// The panel's chair, when every rated line of the evidence snapshot names them as its assessor; otherwise null.
    /// </summary>
    /// <remarks>
    /// The College's summative decision is "never by a single assessor", and a committee whose chair is also the only
    /// assessor of the evidence is close to exactly that. T165 flags it on the review page rather than refusing it (D46):
    /// in a small programme it can be unavoidable, and the panel should weigh it, not be blocked by it. Read from the
    /// frozen snapshot (<see cref="CommitteeEvidenceDto.AssessorUserId" />), so it says what the panel weighed. A rated
    /// line that names nobody, an MSF's for one, is not the chair's, so it clears the flag.
    /// </remarks>
    public CommitteePersonDto? ChairRatedEveryLine
    {
        get
        {
            var chair = PanelMembers.FirstOrDefault(member => member.Role == DecisionPanelMemberRole.Chair);
            if (chair is null)
            {
                return null;
            }

            var rated = EvidenceItems.Where(item => item.RatingOrder is not null).ToArray();
            return rated.Length > 0 && rated.All(item => string.Equals(item.AssessorUserId, chair.UserId, StringComparison.Ordinal))
                ? chair
                : null;
        }
    }

    /// <summary>
    /// This review, named from an earlier copy of it: the trainee's name, the names of the panel and of those present at
    /// each decision, which panel members may sit, who can resolve an appeal, what the caller may do at it, and why the
    /// chair cannot act where they cannot (T213, T237, T256).
    /// </summary>
    /// <remarks>
    /// A command answers with the review from the lookup-free mapper, which names nobody, seats nobody and knows no caller
    /// (T142, T165, T213).
    /// The review page and the trainee's list keep what they loaded with instead of reading the review back. Everyone
    /// recorded as present at a decision the page has just taken was a panel member when it loaded, so their names are
    /// among the panel's.
    /// </remarks>
    public CommitteeReviewDetailDto WithNamesFrom(CommitteeReviewDetailDto? earlier)
    {
        if (earlier is null)
        {
            return this;
        }

        var names = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var person in earlier.PanelMembers.Concat(earlier.Decisions.SelectMany(decision => decision.Attendees)))
        {
            if (person.Name is not null)
            {
                names.TryAdd(person.UserId, person.Name);
            }
        }

        var seated = earlier.PanelMembers
            .Where(member => member.MaySit)
            .Select(member => member.UserId)
            .ToHashSet(StringComparer.Ordinal);

        CommitteePersonDto Named(CommitteePersonDto person)
            => person.Name is null && names.TryGetValue(person.UserId, out var name) ? person with { Name = name } : person;

        // T366 (T308): who lodged and resolved each appeal. The trainee lodges, and a member of the panel resolves, so
        // both are among the names the earlier copy holds.
        if (earlier.TraineeName is not null)
        {
            names.TryAdd(earlier.TraineeUserId, earlier.TraineeName);
        }

        string? NameOf(string? userId)
            => userId is not null && names.TryGetValue(userId, out var name) ? name : null;

        var headings = earlier.EvidenceItems
            .Where(item => item.TypeHeading is not null)
            .GroupBy(item => item.Id)
            .ToDictionary(group => group.Key, group => group.First().TypeHeading!);

        return this with
        {
            TraineeName = earlier.TraineeName,
            PanelInstitutionName = earlier.PanelInstitutionName,
            Appeals = Appeals
                .Select(appeal => appeal with
                {
                    LodgedByName = appeal.LodgedByName ?? NameOf(appeal.LodgedByUserId),
                    ResolvedByName = appeal.ResolvedByName ?? NameOf(appeal.ResolvedByUserId)
                })
                .ToArray(),
            CallerChairs = earlier.CallerChairs,
            ChairCannotAct = earlier.ChairCannotAct,
            CallerMayStart = earlier.CallerMayStart,
            CallerResolvesAppeals = earlier.CallerResolvesAppeals,
            TraineeElsewhere = earlier.TraineeElsewhere,
            AppealBody = earlier.AppealBody,
            // T370: named again, so ordered again.
            PanelMembers = PanelOrder.Sort(PanelMembers
                .Select(Named)
                .Select(member => member with { MaySit = member.MaySit || seated.Contains(member.UserId) })),
            Decisions = Decisions
                .Select(decision => decision with { Attendees = PanelOrder.Sort(decision.Attendees.Select(Named)) })
                .ToArray(),
            // T428 review: a clashing line's heading, which only the query reads, so its label keeps the owner's words.
            EvidenceItems = EvidenceItems
                .Select(item => item.TypeHeading is null && headings.TryGetValue(item.Id, out var heading)
                    ? item with { TypeHeading = heading }
                    : item)
                .ToArray()
        };
    }
}

/// <summary>
/// A person on a review's panel, or recorded as present at its decision, with the role they held (T165).
/// </summary>
public sealed record CommitteePersonDto(string UserId, DecisionPanelMemberRole Role)
{
    /// <summary>
    /// Their name (<see cref="Wombat.Application.Common.Users.UserDisplayNames.NameOf" />), filled by
    /// <c>GetCommitteeReviewByIdQuery</c>; null from the commands, whose mapper names nobody.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// A panel member only: whether they may be recorded as present at this review now, an active committee member at
    /// the panel's institution who is not a trainee and not the trainee under review (<c>PanelSeat</c>, T165, T237).
    /// Filled by <c>GetCommitteeReviewByIdQuery</c> while the review can still take a decision; false everywhere else,
    /// so nobody is offered as present on the strength of a copy that never asked.
    /// </summary>
    public bool MaySit { get; init; }

    /// <summary>The name, or the id only where no name could be found (T142).</summary>
    public string DisplayName => Name ?? UserId;

    /// <summary>The name with the role a reader needs beside it: "Thandi Zulu (chair)", "Ann Lee (external)".</summary>
    public string Label => Role switch
    {
        DecisionPanelMemberRole.Chair => $"{DisplayName} (chair)",
        DecisionPanelMemberRole.External => $"{DisplayName} (external)",
        _ => DisplayName
    };
}
