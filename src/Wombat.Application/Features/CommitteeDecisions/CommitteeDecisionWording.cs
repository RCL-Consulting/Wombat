using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Application.Features.CommitteeDecisions;

/// <summary>
/// How a committee review's type and its decision's outcome are said, wherever they are shown: the review pages, the
/// trainee's own reviews, and the portfolio PDF (T131 slice 5). One wording, so an entrustment-only review's decision reads
/// the same everywhere and never as a missing outcome.
/// </summary>
public static class CommitteeDecisionWording
{
    /// <summary>The outcome of an entrustment-only review's decision, which records no progression category.</summary>
    public const string EntrustmentOnlyOutcome = "Entrustment decisions only";

    /// <summary>The outcome of a review whose decision is not yet recorded.</summary>
    public const string PendingOutcome = "Pending";

    /// <summary>The outcome of a formative review, which records no binding decision.</summary>
    public const string FormativeOutcome = "No binding decision";

    /// <summary>
    /// The outcome of a review withdrawn while it was open (T258): nothing was ratified at it, whatever it had recorded.
    /// </summary>
    public const string WithdrawnOutcome = "None: the review was withdrawn";

    /// <summary>What an entrustment-only review decides, said to the panel until it is ratified.</summary>
    public const string EntrustmentOnlyForThePanel =
        "This review decides entrustment only. Its decision is the entrustment decisions staged below, and it records no " +
        "progression category: the trainee's progression is decided at a progression review.";

    /// <summary>
    /// What an entrustment-only review decided, said to the panel once it is ratified, when the staged decisions have become
    /// the STARs its agenda names.
    /// </summary>
    public const string EntrustmentOnlyIssuedForThePanel =
        "This review decided entrustment only. Its decision is the entrustment decisions it issued when it was ratified, " +
        "each named on its agenda, and it records no progression category.";

    /// <summary>
    /// Said where a remitted appeal's replacement is taken on an entrustment-only review: the replacement records the appeal
    /// body's reasoning and no category, and changes no STAR the review issued (T131 slice 5).
    /// </summary>
    public const string EntrustmentOnlyRemitForThePanel =
        "This review decides entrustment only, so the replacement decision records no progression category, and it " +
        "changes no entrustment decision: the STARs this review issued stand. To change one, revoke it and re-decide the " +
        "EPA at a new review.";

    /// <summary>What an entrustment-only review decided, said to the trainee.</summary>
    public const string EntrustmentOnlyForTheTrainee =
        "This review decided entrustment only, so it records no progression outcome.";

    /// <summary>
    /// Said to the trainee after <see cref="EntrustmentOnlyForTheTrainee" /> when an appeal remitted the review's decision:
    /// the replacement is the appeal body's reasoning, and no STAR changed with it (T131 slice 5).
    /// </summary>
    public const string EntrustmentOnlyRemittedForTheTrainee =
        "The appeal was remitted: this decision is the appeal body's, and the entrustment decisions this review " +
        "issued stand unless one is revoked.";

    /// <summary>Said to the trainee after <see cref="EntrustmentOnlyForTheTrainee" /> when the review's agenda is shown.</summary>
    public const string EntrustmentOnlySeeTheAgenda = "What it decided on each EPA is on its agenda below.";

    /// <summary>
    /// What an entrustment-only review was to decide, said to the panel once it is withdrawn (T258 review): nothing is
    /// staged at it, and it issued nothing.
    /// </summary>
    public const string EntrustmentOnlyWithdrawnForThePanel =
        "This review was to decide entrustment only. It was withdrawn before it was ratified, so it issued no entrustment " +
        "decision, and it records no progression category.";

    /// <summary>
    /// What an entrustment-only review decides, said to the panel in <paramref name="state" />: the decisions staged below
    /// until it is ratified, the decisions it issued after, and none once it is withdrawn (T258 review).
    /// </summary>
    public static string EntrustmentOnlyPanelNote(CommitteeReviewState state) => state switch
    {
        CommitteeReviewState.Ratified or CommitteeReviewState.UnderAppeal or CommitteeReviewState.Final =>
            EntrustmentOnlyIssuedForThePanel,
        CommitteeReviewState.Withdrawn => EntrustmentOnlyWithdrawnForThePanel,
        _ => EntrustmentOnlyForThePanel
    };

    /// <summary>
    /// Said above a decision recorded at a review that was then withdrawn (T258 review): its category is what the panel
    /// recorded, and it was never ratified, so it decided nothing.
    /// </summary>
    public const string WithdrawnDecisionNote =
        "Recorded, and never ratified: the review was withdrawn before it was, so this decision took no effect.";

    /// <summary>
    /// A review's state in words, wherever one is shown: the schedule, the review page, the trainee's own reviews and the
    /// portfolio PDF, through <see cref="CommitteeReviewListItemDto.StateLabel" /> and
    /// <see cref="CommitteeReviewDetailDto.StateLabel" /> (T250). "In progress", never <c>InProgress</c>.
    /// </summary>
    /// <remarks>
    /// <see cref="CommitteeReviewState.Final" /> reads "Closed": a review reaches it when a formative review is closed
    /// (its button is Close review) or when an appeal is resolved, and either way nothing more happens to it.
    /// </remarks>
    public static string StateLabel(CommitteeReviewState state) => state switch
    {
        CommitteeReviewState.Scheduled => "Scheduled",
        CommitteeReviewState.InProgress => "In progress",
        CommitteeReviewState.Decided => "Decided",
        CommitteeReviewState.Ratified => "Ratified",
        CommitteeReviewState.UnderAppeal => "Under appeal",
        CommitteeReviewState.Final => "Closed",
        CommitteeReviewState.Withdrawn => "Withdrawn",
        _ => state.ToString()
    };

    /// <summary>
    /// A review's state as a refusal says it mid-sentence: <see cref="StateLabel" /> in lower case, except that a decided
    /// review is "decided, not yet ratified", since those refusals turn on ratification (T250: one place for both).
    /// </summary>
    public static string StateInSentence(CommitteeReviewState state) => state == CommitteeReviewState.Decided
        ? "decided, not yet ratified"
        : StateLabel(state).ToLowerInvariant();

    /// <summary>
    /// A Record with no rationale, refused: the review page's own sentence, and the Record validator's, so a direct Record
    /// is refused in the page's words, not FluentValidation's default (T361, review R4).
    /// </summary>
    public const string GiveCommitteeRationale = "Give the committee's rationale.";

    /// <summary>A formative review's type, whatever type it was scheduled with (T361, T309 item 2).</summary>
    public const string FormativeTypeLabel = "Formative check-in";

    /// <summary>
    /// A formative review's type as a list column says it (T309 item 2): "Formative check-in", the words the review page
    /// and the schedule page's Review type use, now that Committee reviews has no Mode column (T364, C8).
    /// </summary>
    public const string FormativeTypeShortLabel = FormativeTypeLabel;

    /// <summary>
    /// The help under the schedule page's Formative check-in (T364, T309 item 3, where Formative only folded into Review
    /// type): what a check-in is, and that it takes no seat for the period.
    /// </summary>
    public const string FormativeCheckInHelp =
        "Closes without a binding decision and cannot issue entrustment decisions. Use for interim progress check-ins. It " +
        "takes no seat for the period.";

    /// <summary>The pre-graduation review's help (T364, C1).</summary>
    public const string PreGraduationHelp =
        "The final review before the programme ends: it decides the trainee's progression, and whether they may graduate.";

    /// <summary>
    /// What a review of <paramref name="type" /> decides, said under its radio on the schedule page (T364, S1): before a
    /// panel sitting as a College committee, entrustment only, named; at a general panel's semester-2 sitting, the year's
    /// progression.
    /// </summary>
    /// <param name="type">The type offered (<see cref="CommitteeReviewTypes.Allowed" />).</param>
    /// <param name="panelName">The panel chosen.</param>
    /// <param name="decisionBodyName">The College committee the panel sits as, or null for a general panel.</param>
    /// <param name="semester">The semester, 1 or 2, of the period chosen.</param>
    public static string ReviewTypeHelp(CommitteeReviewType type, string panelName, string? decisionBodyName, int semester)
        => type switch
        {
            CommitteeReviewType.AnnualProgression => semester == 2
                ? "The semester-2 sitting decides the trainee's progression for the year."
                : "Decides the trainee's progression for the year.",
            CommitteeReviewType.PreGraduation => PreGraduationHelp,
            CommitteeReviewType.EntrustmentOnly => decisionBodyName is not null
                ? $"{panelName} sits as the {decisionBodyName}, which decides entrustment only: a review before it records " +
                  "no progression category."
                : "Decides entrustment only: it records no progression category.",
            _ => ReviewTypeLabel(type)
        };

    /// <summary>
    /// A review's type as a heading or a detail line says it, read from both fields: "Formative check-in" for a formative
    /// review, which decides nothing whatever its stored type (T361, T309 item 2), else <see cref="ReviewTypeLabel(CommitteeReviewType)" />.
    /// </summary>
    public static string ReviewTypeLabel(CommitteeReviewType type, bool isFormative)
        => isFormative ? FormativeTypeLabel : ReviewTypeLabel(type);

    /// <summary>A review's type as a list column says it: "Formative check-in" for a formative review (T309 item 2; T364, C8).</summary>
    public static string ReviewTypeShortLabel(CommitteeReviewType type, bool isFormative)
        => isFormative ? FormativeTypeShortLabel : ReviewTypeShortLabel(type);

    /// <summary>
    /// Who may act at a summative review in progress, said to a reader who is not its chair (T361, D53): "Only the panel's
    /// chair, Thandi Zulu, can stage entrustment decisions and record the committee's decision." Before D53 it named
    /// deferring agenda lines too.
    /// </summary>
    /// <param name="chairName">The chair's name, or null when the panel has no chair on record.</param>
    public static string OnlyTheChairSits(string? chairName)
        => $"{OnlyTheChair(chairName)} can stage entrustment decisions and record the committee's decision.";

    /// <summary>"Only the panel's chair, Thandi Zulu," or "Only the panel's chair": the start of a who-may-act sentence.</summary>
    public static string OnlyTheChair(string? chairName)
        => string.IsNullOrWhiteSpace(chairName) ? "Only the panel's chair" : $"Only the panel's chair, {chairName},";

    /// <summary>The review's type as a heading or a detail line says it: "Entrustment-only review".</summary>
    public static string ReviewTypeLabel(CommitteeReviewType type) => type switch
    {
        CommitteeReviewType.AnnualProgression => "Annual progression review",
        CommitteeReviewType.PreGraduation => "Pre-graduation review",
        CommitteeReviewType.EntrustmentOnly => "Entrustment-only review",
        _ => type.ToString()
    };

    /// <summary>
    /// A review's type in running text (T403, Q19, C3): "annual progression review", "pre-graduation review",
    /// "entrustment-only review", or "formative check-in" for a formative review whatever its stored type:
    /// <see cref="ReviewTypeLabel(CommitteeReviewType, bool)" /> with its first letter in lower case. Read by the committee's
    /// mails and the coordinator's digest.
    /// </summary>
    public static string ReviewInSentence(CommitteeReviewType type, bool isFormative)
    {
        var label = ReviewTypeLabel(type, isFormative);
        return label.Length == 0 ? label : char.ToLowerInvariant(label[0]) + label[1..];
    }

    /// <summary>
    /// What a remit replaces, as a clause with no full stop (T403, Q19, moved from the review page's words): "Satisfactory
    /// with Observations replaces Inadequate Progress — Additional Training", or, when either category is missing (an
    /// entrustment-only review records none, C17), "The appeal body's decision replaces the committee's". The mail continues
    /// it (", and it is final."); the page adds the full stop.
    /// </summary>
    public static string Replaces(CommitteeDecisionCategory? replacement, CommitteeDecisionCategory? current)
        => replacement is { } next && current is { } now
            ? $"{CategoryLabel(next)} replaces {CategoryLabel(now)}"
            : "The appeal body's decision replaces the committee's";

    /// <summary>
    /// What a dismissal leaves, as a clause with no full stop (T403, Q19): "Inadequate Progress — Additional Training stays
    /// in force", or "The committee's decision stays in force" when the review records no category.
    /// </summary>
    public static string StaysInForce(CommitteeDecisionCategory? current)
        => current is { } now
            ? $"{CategoryLabel(now)} stays in force"
            : "The committee's decision stays in force";

    /// <summary>The review's type as a list column says it: "Entrustment only".</summary>
    public static string ReviewTypeShortLabel(CommitteeReviewType type) => type switch
    {
        CommitteeReviewType.AnnualProgression => "Annual progression",
        CommitteeReviewType.PreGraduation => "Pre-graduation",
        CommitteeReviewType.EntrustmentOnly => "Entrustment only",
        _ => type.ToString()
    };

    /// <summary>A progression category in words: "Satisfactory with Observations".</summary>
    public static string CategoryLabel(CommitteeDecisionCategory category) => category switch
    {
        CommitteeDecisionCategory.SatisfactoryProgress => "Satisfactory Progress",
        CommitteeDecisionCategory.SatisfactoryWithObservations => "Satisfactory with Observations",
        CommitteeDecisionCategory.InadequateProgressAdditionalTraining => "Inadequate Progress — Additional Training",
        CommitteeDecisionCategory.InadequateProgressRepeat => "Inadequate Progress — Repeat",
        CommitteeDecisionCategory.ReleaseFromTraining => "Release from Training",
        CommitteeDecisionCategory.OutcomeDeferred => "Outcome Deferred",
        CommitteeDecisionCategory.Graduate => "Graduate (programme complete)",
        _ => category.ToString()
    };

    /// <summary>
    /// A resolved appeal's outcome as the review's Appeals list names it (T307, D51): "Dismissed" or "Remitted". The one
    /// source for the word, which <see cref="AppealOutcomeLabel" /> also starts with. Never the enum's name.
    /// </summary>
    public static string AppealOutcomeName(CommitteeAppealOutcome outcome) => outcome switch
    {
        CommitteeAppealOutcome.Dismissed => "Dismissed",
        CommitteeAppealOutcome.Remitted => "Remitted",
        _ => outcome.ToString()
    };

    /// <summary>
    /// An appeal's outcome in words, with what it does to the appealed decision (T307, D51): "Dismissed: the decision
    /// stands", "Remitted: the appeal body replaces the decision". Never the enum's name.
    /// </summary>
    public static string AppealOutcomeLabel(CommitteeAppealOutcome outcome) => outcome switch
    {
        CommitteeAppealOutcome.Dismissed => $"{AppealOutcomeName(outcome)}: the decision stands",
        CommitteeAppealOutcome.Remitted => $"{AppealOutcomeName(outcome)}: the appeal body replaces the decision",
        _ => outcome.ToString()
    };

    /// <summary>
    /// Said with the appeal body's Outcome select (T307): what each outcome does to the committee's decision, and that
    /// either one closes the review for good.
    /// </summary>
    public const string AppealOutcomeHelp =
        "Dismissed leaves the committee's decision in force. Remitted replaces it with a decision the appeal body takes " +
        "now, recorded below with who sat for it. Either closes the review, and nothing reopens it.";

    /// <summary>
    /// A recorded decision's outcome: its progression category, or, on an entrustment-only review's decision, which
    /// records none, <see cref="EntrustmentOnlyOutcome" />.
    /// </summary>
    public static string OutcomeLabel(CommitteeDecisionCategory? category)
        => category is { } value ? CategoryLabel(value) : EntrustmentOnlyOutcome;

    /// <summary>
    /// A listed review's outcome: none for a withdrawn review, no binding decision for a formative review, pending until the
    /// decision is recorded, then the decision's outcome (<see cref="OutcomeLabel" />).
    /// </summary>
    public static string OutcomeLabel(CommitteeReviewListItemDto review)
    {
        ArgumentNullException.ThrowIfNull(review);

        // Asked first: a review decided and then withdrawn holds a decision that was never ratified, and one never decided
        // is not pending, since nothing more is decided at it (T258).
        if (review.State == CommitteeReviewState.Withdrawn)
        {
            return WithdrawnOutcome;
        }

        if (review.IsFormative)
        {
            return FormativeOutcome;
        }

        if (!review.HasDecision)
        {
            return PendingOutcome;
        }

        return review.DecidesProgression
            ? review.CurrentDecisionCategory is { } category ? CategoryLabel(category) : PendingOutcome
            : EntrustmentOnlyOutcome;
    }
}
