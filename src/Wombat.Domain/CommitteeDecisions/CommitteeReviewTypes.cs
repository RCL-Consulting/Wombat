namespace Wombat.Domain.CommitteeDecisions;

/// <summary>
/// Which types a committee review may take, and what each decides (T131 slice 5). The scheduling handler refuses by it and
/// the scheduling form offers by it, so the form cannot offer a type the handler refuses.
/// </summary>
/// <remarks>
/// <para>
/// A panel's semester-2 sitting is the year's last, where the annual EPAs close (T131, Decision 5), and it decides the
/// trainee's progression for the year, so it is an annual progression or a pre-graduation review and never
/// entrustment-only. Its semester-1 sitting may decide progression as well, or entrustment only. One committee decides
/// every EPA (T431: the College's answer to Q13), so the panel itself never narrows the list.
/// </para>
/// <para>
/// Judged when the review is scheduled, and the review keeps its type: recording, ratifying and remitting branch on the
/// review's own type.
/// </para>
/// </remarks>
public static class CommitteeReviewTypes
{
    private static readonly CommitteeReviewType[] Semester1Types =
        [CommitteeReviewType.AnnualProgression, CommitteeReviewType.PreGraduation, CommitteeReviewType.EntrustmentOnly];

    private static readonly CommitteeReviewType[] Semester2Types =
        [CommitteeReviewType.AnnualProgression, CommitteeReviewType.PreGraduation];

    /// <summary>The refusal for a type that is none of the enum's values.</summary>
    public const string UnknownType = "Choose a review type from the list.";

    /// <summary>The refusal for an entrustment-only review of a semester-2 sitting.</summary>
    public const string EntrustmentOnlyNotAtSemester2 =
        "A semester-2 sitting decides the trainee's progression for the year, so it is an annual progression or a " +
        "pre-graduation review. An entrustment-only review sits in semester 1.";

    /// <summary>
    /// Whether a review of this type records a progression category with its decision: every type but
    /// <see cref="CommitteeReviewType.EntrustmentOnly" />, whose decision is the STARs staged at it.
    /// </summary>
    public static bool DecidesProgression(CommitteeReviewType type) => type != CommitteeReviewType.EntrustmentOnly;

    /// <summary>
    /// The types a review may take for this period, in the order the scheduling form offers them: the
    /// first is the one a review takes when none is asked for.
    /// </summary>
    /// <param name="semester">The semester, 1 or 2, of the period the review sits for.</param>
    public static IReadOnlyList<CommitteeReviewType> Allowed(int semester)
        => semester == 1 ? Semester1Types : Semester2Types;

    /// <summary>The type a review takes for this period when none is asked for.</summary>
    public static CommitteeReviewType DefaultFor(int semester) => Allowed(semester)[0];

    /// <summary>
    /// Why a review of <paramref name="type" /> cannot sit for this period, or null when it can.
    /// </summary>
    /// <param name="type">The type asked for.</param>
    /// <param name="semester">The semester, 1 or 2, of the period the review sits for.</param>
    public static string? Refusal(CommitteeReviewType type, int semester)
    {
        if (!Enum.IsDefined(type))
        {
            return UnknownType;
        }

        return Allowed(semester).Contains(type) ? null : EntrustmentOnlyNotAtSemester2;
    }
}
