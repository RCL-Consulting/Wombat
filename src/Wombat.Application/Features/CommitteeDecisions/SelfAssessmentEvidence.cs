using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Epas;

namespace Wombat.Application.Features.CommitteeDecisions;

/// <summary>
/// The registrar's six-monthly self-assessment and learning plan (T170): page 8's fourth information source for every
/// EPA's summative decision, "the candidate". Which of a review's frozen lines it is, and which one the panel reads.
/// </summary>
/// <remarks>
/// <para>
/// Known by its instrument, never by a type's key: the line's frozen <see cref="CommitteeEvidence.InstrumentKey" />, which
/// is the pinned version's <c>WbaToolKey</c> (T122, T179). So a self-assessment form an institution builds for itself and
/// declares as this instrument takes the same slot as the seeded <c>self_assessment_cpsa</c>.
/// </para>
/// <para>
/// The College asks for one every six months (2026-12-03), and nothing refuses a second: a registrar may write one again
/// after their mentor's discussion, or before a sitting moved. The panel reads <see cref="Latest{T}" />, and the others in
/// the window stay listed beside it.
/// </para>
/// </remarks>
public static class SelfAssessmentEvidence
{
    /// <summary>The instrument's key in the College vocabulary (<c>wbaToolVocabulary</c>, <c>WbaTools</c>).</summary>
    public const string WbaToolKey = "self_assessment";

    /// <summary>Whether an instrument key is this instrument's, as <see cref="WbaTool.NormalizeKey" /> compares keys.</summary>
    public static bool IsSelfAssessment(string? instrumentKey)
        => string.Equals(WbaTool.NormalizeKey(instrumentKey), WbaToolKey, StringComparison.Ordinal);

    /// <summary>Whether a frozen line is an activity of this instrument.</summary>
    public static bool IsSelfAssessment(CommitteeEvidenceDto line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return line.SourceType == CommitteeEvidenceSourceType.Activity && line.ActivityId is not null && IsSelfAssessment(line.InstrumentKey);
    }

    /// <summary>Whether a frozen line is an activity of this instrument.</summary>
    public static bool IsSelfAssessment(CommitteeEvidence line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return line.SourceType == CommitteeEvidenceSourceType.Activity && line.ActivityId is not null && IsSelfAssessment(line.InstrumentKey);
    }

    /// <summary>The self-assessment the panel reads among a review's lines, or null when it froze none.</summary>
    public static CommitteeEvidenceDto? Latest(IEnumerable<CommitteeEvidenceDto> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return Latest(lines.Where(IsSelfAssessment), line => (line.SourceFinished, line.ObservedOn, line.ActivityId));
    }

    /// <summary>The self-assessment the panel reads among a review's lines, or null when it froze none.</summary>
    public static CommitteeEvidence? Latest(IEnumerable<CommitteeEvidence> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return Latest(lines.Where(IsSelfAssessment), line => (line.SourceFinished, line.ObservedOn, line.ActivityId));
    }

    /// <summary>
    /// The one to read: one signed off before one that is not, then the latest six months (its encounter date is the
    /// period's last day), then the later activity. A draft or a returned one is read only when none was signed off, and
    /// is shown in its state.
    /// </summary>
    private static T? Latest<T>(IEnumerable<T> selfAssessments, Func<T, (bool? Finished, DateOnly? ObservedOn, int? ActivityId)> read)
        where T : class
        => selfAssessments
            .OrderByDescending(line => read(line).Finished == true)
            .ThenByDescending(line => read(line).ObservedOn)
            .ThenByDescending(line => read(line).ActivityId)
            .FirstOrDefault();
}
