using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Domain.CommitteeDecisions;

namespace Wombat.Web.Components.Pages.CommitteeDecisions;

/// <summary>The lines of one instrument under one EPA, in encounter order.</summary>
public sealed record EvidenceInstrumentGroup(string InstrumentName, IReadOnlyList<CommitteeEvidenceDto> Lines);

/// <summary>Every line about one EPA, grouped by instrument.</summary>
public sealed record EvidenceEpaGroup(
    int EpaId,
    string EpaCode,
    string? EpaTitle,
    IReadOnlyList<EvidenceInstrumentGroup> Instruments)
{
    public int LineCount => Instruments.Sum(instrument => instrument.Lines.Count);
}

/// <summary>
/// A frozen evidence snapshot as the committee page shows it (T167).
/// </summary>
/// <param name="ByEpa">The lines about one EPA each, grouped by EPA in code order and then by instrument.</param>
/// <param name="AcrossEpas">
/// The lines that are about no single EPA: an MSF campaign's report, which covers several (its per-EPA records are
/// ordinary activity lines under each EPA), and an activity whose type names no EPA.
/// </param>
/// <param name="FrozenBeforeLinesNamedTheirEpa">
/// Activity lines frozen before T167, which recorded no EPA, instrument, rating or encounter date. They are listed as
/// they were written, not under a heading that would claim they are about no EPA.
/// </param>
/// <param name="SelfAssessment">
/// The registrar's self-assessment and learning plan the panel reads (T170, <see cref="SelfAssessmentEvidence.Latest(IEnumerable{CommitteeEvidenceDto})" />),
/// or null when the window froze none. Lifted out of the lists above into its own slot, with
/// <see cref="EarlierSelfAssessments" />, wherever <see cref="EvidenceSnapshotGroups.Build" /> is asked to.
/// </param>
/// <param name="EarlierSelfAssessments">The window's other self-assessments, newest first.</param>
public sealed record EvidenceSnapshotView(
    IReadOnlyList<EvidenceEpaGroup> ByEpa,
    IReadOnlyList<CommitteeEvidenceDto> AcrossEpas,
    IReadOnlyList<CommitteeEvidenceDto> FrozenBeforeLinesNamedTheirEpa,
    CommitteeEvidenceDto? SelfAssessment = null,
    IReadOnlyList<CommitteeEvidenceDto>? EarlierSelfAssessments = null)
{
    /// <summary>Whether <see cref="AcrossEpas" /> holds an MSF campaign's report.</summary>
    public bool AcrossEpasHoldsACampaignReport
        => AcrossEpas.Any(line => line.SourceType == CommitteeEvidenceSourceType.MsfCampaign);

    /// <summary>Whether <see cref="AcrossEpas" /> holds an activity, which is then one whose type names no EPA.</summary>
    public bool AcrossEpasHoldsAnActivity
        => AcrossEpas.Any(line => line.SourceType == CommitteeEvidenceSourceType.Activity);

    /// <summary>Whether the view holds no line at all.</summary>
    public bool IsEmpty => ByEpa.Count == 0 && AcrossEpas.Count == 0 && FrozenBeforeLinesNamedTheirEpa.Count == 0 && SelfAssessment is null;
}

/// <summary>
/// Groups a frozen snapshot by EPA and then by instrument (a type with no instrument by its type, T428), keeping every line in every state (T135): the panel reads a
/// run of declines as evidence too, so nothing is filtered here.
/// </summary>
public static class EvidenceSnapshotGroups
{
    /// <param name="items">The review's frozen lines.</param>
    /// <param name="liftSelfAssessments">
    /// Whether the self-assessments take their own slot (T170), out of the EPA groups and the lines about no single EPA. The
    /// snapshot does; the evidence picker does not, so a decision may still rest on one as on any line.
    /// </param>
    public static EvidenceSnapshotView Build(IEnumerable<CommitteeEvidenceDto> items, bool liftSelfAssessments = true)
    {
        ArgumentNullException.ThrowIfNull(items);

        var all = items.ToArray();
        var selfAssessments = liftSelfAssessments
            ? all.Where(line => !line.FrozenBeforeLinesNamedTheirEpa && SelfAssessmentEvidence.IsSelfAssessment(line)).ToArray()
            : [];
        var latest = SelfAssessmentEvidence.Latest(selfAssessments);
        var earlier = selfAssessments
            .Where(line => !ReferenceEquals(line, latest))
            .OrderByDescending(line => line.ObservedOn)
            .ThenByDescending(line => line.ActivityId)
            .ToArray();
        var lines = all.Except(selfAssessments).ToArray();

        var frozenBefore = lines
            .Where(line => line.FrozenBeforeLinesNamedTheirEpa)
            .OrderBy(line => line.SourceRecordedOn)
            .ThenBy(line => line.Id)
            .ToArray();

        var described = lines.Where(line => !line.FrozenBeforeLinesNamedTheirEpa).ToArray();

        var byEpa = described
            .Where(line => line.SourceType == CommitteeEvidenceSourceType.Activity && line.EpaId is not null)
            .GroupBy(line => line.EpaId!.Value)
            .Select(group =>
            {
                var first = group.First();
                var instruments = group
                    .GroupBy(line => GroupKeyOf(line), StringComparer.Ordinal)
                    .Select(instrument => (Heading: HeadingOf(instrument.First()), Key: instrument.Key, Lines: instrument))
                    .OrderBy(instrument => instrument.Heading, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(instrument => instrument.Key, StringComparer.Ordinal)
                    .Select(instrument => new EvidenceInstrumentGroup(
                        instrument.Heading,
                        instrument.Lines
                            .OrderBy(line => line.ObservedOn)
                            .ThenBy(line => line.ActivityId)
                            .ToArray()))
                    .ToArray();

                return new EvidenceEpaGroup(group.Key, first.EpaCode ?? $"EPA {group.Key}", first.EpaTitle, instruments);
            })
            .OrderBy(group => group.EpaCode, StringComparer.Ordinal)
            .ThenBy(group => group.EpaId)
            .ToArray();

        var acrossEpas = described
            .Where(line => line.SourceType != CommitteeEvidenceSourceType.Activity || line.EpaId is null)
            .OrderBy(line => line.SourceType)
            .ThenBy(line => line.ObservedOn)
            .ThenBy(line => line.SourceRecordedOn)
            .ThenBy(line => line.Id)
            .ToArray();

        return new EvidenceSnapshotView(byEpa, acrossEpas, frozenBefore, latest, earlier);
    }

    /// <summary>
    /// The lines a staged entrustment decision may name, grouped as <see cref="Build" /> groups them, with the chosen
    /// EPA's group first (D38, T131).
    /// </summary>
    /// <remarks>
    /// Only lines the staging handler accepts (<see cref="CommitteeEvidenceDto.CanGroundADecision" />), so the picker
    /// offers nothing the gate refuses: never a supervisor report. The chosen EPA's lines come first as a hint, never as
    /// a filter; a decision may rest on a line about any EPA. With no EPA chosen, or none of its lines in the snapshot,
    /// the groups keep <see cref="Build" />'s code order.
    /// </remarks>
    public static EvidenceSnapshotView BuildPicker(IEnumerable<CommitteeEvidenceDto> items, int chosenEpaId)
    {
        ArgumentNullException.ThrowIfNull(items);

        var view = Build(items.Where(line => line.CanGroundADecision), liftSelfAssessments: false);
        var byEpa = view.ByEpa
            .OrderBy(group => group.EpaId == chosenEpaId ? 0 : 1)
            .ToArray();

        return view with { ByEpa = byEpa };
    }

    /// <summary>What the picker says beside an EPA line's label: its rung, encounter date and state.</summary>
    public static string PickerDetail(CommitteeEvidenceDto line)
    {
        ArgumentNullException.ThrowIfNull(line);

        var parts = new List<string> { RatingText(line) };
        if (line.ObservedOn is DateOnly observedOn)
        {
            var day = observedOn.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            parts.Add(line.ObservedOnDeclared == false ? $"{day} (filed)" : day);
        }

        // The state by its label, frozen with the snapshot (T220).
        if (!string.IsNullOrWhiteSpace(line.SourceStateLabel))
        {
            parts.Add(line.SourceStateLabel);
        }

        return string.Join(" · ", parts);
    }

    /// <summary>The rating column's text: the rung, else whether the instrument rates at all.</summary>
    public static string RatingText(CommitteeEvidenceDto line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (!string.IsNullOrWhiteSpace(line.RatingLabel))
        {
            return line.RatingLabel;
        }

        return line.IsRatedInstrument == true ? "Not recorded" : "Unrated";
    }

    /// <summary>
    /// What an EPA's lines are grouped by (T428): a line whose type declares an instrument by the instrument's name, as
    /// always, so the College's instrument gathers every type that is one; a line whose type declares none by that type,
    /// since its "instrument name" is then only the type's name, which two types can share; a line frozen before T428
    /// whose activity is gone by the name, as before.
    /// </summary>
    private static string GroupKeyOf(CommitteeEvidenceDto line)
        => line.InstrumentKey is null && line.ActivityTypeId is int typeId
            ? string.Create(System.Globalization.CultureInfo.InvariantCulture, $"type:{typeId}")
            : $"name:{InstrumentOf(line)}";

    /// <summary>
    /// The group's heading: the instrument's name, or for a type with none the heading the query gave it, which says
    /// whose the type is where another shares its name (<see cref="CommitteeEvidenceDto.TypeHeading" />).
    /// </summary>
    private static string HeadingOf(CommitteeEvidenceDto line)
        => line.InstrumentKey is null && !string.IsNullOrWhiteSpace(line.TypeHeading) ? line.TypeHeading : InstrumentOf(line);

    private static string InstrumentOf(CommitteeEvidenceDto line)
        => string.IsNullOrWhiteSpace(line.InstrumentName) ? "Unnamed instrument" : line.InstrumentName;
}
