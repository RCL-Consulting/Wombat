using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Interfaces;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Epas;

namespace Wombat.Application.Features.Activities.Services;

/// <summary>
/// The category of evidence a workplace-based assessment tool produces. (T134)
/// </summary>
/// <remarks>
/// Three members, because three is what the repository actually distinguishes. This replaces
/// <c>WbaSourceCategory</c>, which carried <c>LongitudinalObservation</c> and <c>ProductEvaluation</c>
/// — both declared in June and referenced by nothing, in <c>src/</c> or <c>tests/</c>, ever. They
/// belonged to a different taxonomy from the one the trajectory chart prints, and keeping them would
/// have made a shared type carry two vocabularies, which is the drift this file exists to stop. When
/// MSF ([T121]) or the College's instrument vocabulary ([T122]'s <c>WbaTools</c>) need a longitudinal or product category, it
/// gets added against the College's vocabulary rather than guessed ahead of it.
/// </remarks>
public enum WbaEvidenceSource
{
    DirectObservation = 1,
    Conversation = 2,
    CaseAnalysis = 3
}

/// <summary>
/// What is known about one activity type: whether it produces an entrustment rating, and what kind of
/// evidence it is. (T134)
/// </summary>
/// <param name="IsRated">
/// Whether this type produces an entrustment rating at all. This is the gate two separate handlers had
/// their own private answer to before T134.
/// </param>
/// <param name="Category">
/// The evidence category, or null when there is none to give: the instrument the type declares is no
/// category of rated evidence (MSF, a reflective exercise), or the type declares no instrument and its key
/// matches no known family. See <see cref="RatedActivityTypes.Classify" />.
/// </param>
/// <param name="SourceBucket">
/// What to count and print as "the source". The category's label when there is one, otherwise the
/// type's own key, so two activities of the same unfamiliar type count as ONE source rather than as
/// none. Never empty.
/// </param>
public readonly record struct RatedTypeVerdict(bool IsRated, WbaEvidenceSource? Category, string SourceBucket);

/// <summary>
/// The one answer to "does this activity type produce an entrustment rating, and what kind of evidence
/// is it?" (T134)
/// </summary>
/// <remarks>
/// <para>
/// Before T134 there were three disagreeing answers. `GetSamplingConcentrationWarnings` matched EXACT
/// keys over <c>mini_cex</c>/<c>dops</c>/<c>cbd</c>/<c>acat</c> — so every seeded CPSA v11.1 tool fell
/// outside it and a v11.1 trainee's committee sampling report said there was no rated evidence at all.
/// `GetEpaTrajectoryForTraineeQuery` asked the same question by family prefix and got a different
/// answer. The credit rules asked it a third way. Each read correctly on its own, which is why the
/// disagreement was invisible.
/// </para>
/// <para>
/// <b>The gate is the declaration, and only the declaration.</b> A type is rated when it declares
/// <c>rated_level_field</c> (T126) — the authoritative answer, and the one a type states about itself.
/// </para>
/// <para>
/// This was briefly a disjunction, rated when the pointer was declared <b>or</b> the key matched a
/// known family, because four operator-built <c>*_paed</c> types existed only as scenario rows, could
/// never be given a pointer, and would otherwise have stopped counting. The dev database was emptied
/// and rebuilt on 2026-09-20 and those rows are gone: every activity type now comes from a seed
/// folder and every rated one declares its pointer. The second arm was preserving data that no longer
/// exists, so it is gone too — CLAUDE.md is explicit that backward compatibility is not a design
/// constraint here.
/// </para>
/// <para>
/// The category answers "what kind of evidence is this", which feeds <c>DistinctSourceCount</c> on the
/// committee sampling report and the trajectory's source label. It never decides what is rated. It is read
/// from the instrument the type DECLARES, <c>ActivityType.WbaToolKey</c> ([T122]), and guessed from the
/// type's key only when the type declares no instrument (T144). For an activity, the instrument is its PINNED
/// version's (<see cref="LoadSourceBucketsAsync" />, T179).
/// </para>
/// </remarks>
public static class RatedActivityTypes
{
    /// <summary>
    /// The evidence each instrument of the College's vocabulary produces, keyed on <c>WbaTool.Key</c>. (T144)
    /// </summary>
    /// <remarks>
    /// <para>
    /// A static map rather than a <c>Category</c> column on <c>WbaTools</c>. The category is a vocabulary
    /// this file owns (three members, see <see cref="WbaEvidenceSource" />), not something the College's
    /// catalogue states, and the seeder reconciles that table from the catalogue file on every boot. A column
    /// would have needed a migration and a catalogue field the College never wrote.
    /// </para>
    /// <para>
    /// Every key of the vocabulary is stated, including the six that are no category of rated evidence
    /// (MSF, reflective exercise, clinical audit, portfolio review, learner feedback, and T170's self-assessment), so a missing key is a
    /// decision nobody made rather than one made as "none". <c>SeedScaleKeyTests</c> holds this list against
    /// the catalogue's vocabulary.
    /// </para>
    /// <para>
    /// <c>chart_stimulated_recall</c> is filed under Conversation, which is what it has always charted as, and
    /// is arguably case analysis; re-filing it belongs to the College. "Case note review" and "Directly
    /// observed clinical examination" are not keys: the College made them CCA (D4) and Mini-CEX (D12).
    /// </para>
    /// </remarks>
    private static readonly IReadOnlyDictionary<string, WbaEvidenceSource?> CategoryByWbaToolKey =
        new Dictionary<string, WbaEvidenceSource?>(StringComparer.Ordinal)
        {
            ["mini_cex"] = WbaEvidenceSource.DirectObservation,
            ["dops"] = WbaEvidenceSource.DirectObservation,
            ["direct_observation"] = WbaEvidenceSource.DirectObservation,
            ["cbd"] = WbaEvidenceSource.Conversation,
            ["chart_stimulated_recall"] = WbaEvidenceSource.Conversation,
            ["cca"] = WbaEvidenceSource.CaseAnalysis,
            ["rca"] = WbaEvidenceSource.CaseAnalysis,
            ["msf"] = null,
            ["reflective_exercise"] = null,
            ["clinical_audit"] = null,
            ["portfolio_review"] = null,
            ["learner_feedback"] = null,
            ["self_assessment"] = null
        };

    /// <summary>
    /// The fallback for a type that declares no instrument: its key matched exactly or as a
    /// <c>"&lt;family&gt;_"</c> prefix, so an unkeyed <c>mini_cex_paed</c> still reads as Direct observation.
    /// </summary>
    /// <remarks>
    /// Not a second hand-kept list. [T122] spelled the instrument keys like the families, so the families are
    /// the categorised instruments above plus the one family that is no College instrument: <c>acat</c>,
    /// seeded unkeyed (D21), which keeps its Conversation label this way.
    /// </remarks>
    private static readonly IReadOnlyDictionary<string, WbaEvidenceSource> CategoryByUnkeyedFamily =
        CategoryByWbaToolKey
            .Where(entry => entry.Value is not null)
            .Select(entry => KeyValuePair.Create(entry.Key, entry.Value!.Value))
            .Append(KeyValuePair.Create("acat", WbaEvidenceSource.Conversation))
            .ToDictionary(StringComparer.Ordinal);

    /// <summary>
    /// The instrument keys this classifier has a stated answer for, "no category" included.
    /// </summary>
    public static IReadOnlyCollection<string> ClassifiedWbaToolKeys { get; } = CategoryByWbaToolKey.Keys.ToArray();

    /// <summary>
    /// The category as a clinician reads it. These three strings are what the trajectory chart has
    /// always printed; they are reproduced verbatim so no tooltip, axis or accessibility table changes.
    /// </summary>
    public static string Label(this WbaEvidenceSource source) => source switch
    {
        WbaEvidenceSource.DirectObservation => "Direct observation",
        WbaEvidenceSource.Conversation => "Conversation",
        WbaEvidenceSource.CaseAnalysis => "Case analysis",
        _ => "Other"
    };

    /// <summary>
    /// Classify one activity type from its key, the instrument it declares, and a schema (one of its published versions).
    /// </summary>
    /// <remarks>
    /// <para>
    /// The category comes from <paramref name="wbaToolKey" /> whenever the type declares one, so a
    /// builder-made Mini-CEX under a key nobody has heard of reads as Direct observation, and a type keyed
    /// <c>msf</c> has no category whatever it is called. The type's own key is consulted only when the type
    /// declares no instrument. (T144)
    /// </para>
    /// <para>
    /// <b>The instrument changes only at publish, and only for what is pinned to it</b> (T179). The builder stages it
    /// with the draft and a publish copies it into the new version, so an activity's category is read from its pinned
    /// version's key (<see cref="LoadSourceBucketsAsync" />): a saved draft relabels nothing, and a published change of
    /// instrument relabels only the activities filed on the new version. Before T179 the builder wrote the type's key
    /// on SAVE, so a draft relabelled every activity of the type, completed ones included, and could move a committee
    /// sampling report's <c>DistinctSourceCount</c> before anything was published. What is RATED still follows the
    /// schema it is handed.
    /// </para>
    /// <para>
    /// Whether an ACTIVITY is rated is a fact about the version it was filed on (T416), as the ladder its rating sits on
    /// is: <c>RatedEvidenceProfile.IsRatedInstrument</c>, read from the pin. Before T416 this was read from the type's
    /// current schema, so a republish that dropped or renamed the rated field reclassified every activity already filed.
    /// <see cref="LoadAsync" /> now asks each type's published versions.
    /// </para>
    /// </remarks>
    public static RatedTypeVerdict Classify(string? activityTypeKey, string? wbaToolKey, string? schemaJson)
    {
        var key = activityTypeKey?.Trim() ?? string.Empty;
        var toolKey = WbaTool.NormalizeKey(wbaToolKey);
        var category = toolKey is null
            ? ResolveFamily(key)
            : CategoryByWbaToolKey.GetValueOrDefault(toolKey);
        var declaresRating = DeclaresRating(schemaJson);

        return new RatedTypeVerdict(
            IsRated: declaresRating,
            Category: category,
            SourceBucket: category?.Label() ?? key);
    }

    /// <summary>
    /// Classify every activity type named, keyed by id, for a handler that has activity rows and needs
    /// to know which of their types MAY hold rated rows: <see cref="RatedTypeVerdict.IsRated" /> is true when any of the
    /// type's published versions declares a rating (T416).
    /// </summary>
    /// <remarks>
    /// <para>
    /// A prefilter, not the verdict on a row: a row is rated when its PINNED version declares a rating, which the caller
    /// reads from <c>RatedEvidenceProfile.IsRatedInstrument</c>. Reading the type's live schema here (as before T416)
    /// would drop every row of a type whose latest version stopped rating, and keep rows of versions that never did.
    /// </para>
    /// <para>
    /// A static loader rather than an injected service, following
    /// <c>EntrustmentRungLabels.LoadAsync</c>: no handler constructor changes, so no call site moves.
    /// </para>
    /// </remarks>
    public static async Task<IReadOnlyDictionary<int, RatedTypeVerdict>> LoadAsync(
        IApplicationDbContext dbContext,
        IEnumerable<int> activityTypeIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        var ids = activityTypeIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            return new Dictionary<int, RatedTypeVerdict>();
        }

        var types = await dbContext.Set<ActivityType>()
            .AsNoTracking()
            .Where(type => ids.Contains(type.Id))
            .Select(type => new { type.Id, type.Key, type.WbaToolKey })
            .ToListAsync(cancellationToken);
        var ratedTypeIds = (await dbContext.Set<ActivityTypeVersion>()
                .AsNoTracking()
                .Where(version => ids.Contains(version.ActivityTypeId))
                .Select(version => new { version.ActivityTypeId, version.SchemaJson })
                .ToListAsync(cancellationToken))
            .Where(version => DeclaresRating(version.SchemaJson))
            .Select(version => version.ActivityTypeId)
            .ToHashSet();

        return types.ToDictionary(
            type => type.Id,
            type => Classify(type.Key, type.WbaToolKey, schemaJson: null) with { IsRated = ratedTypeIds.Contains(type.Id) });
    }

    /// <summary>
    /// Each pin's evidence source (<see cref="RatedTypeVerdict.SourceBucket" />), classified from the type's key and the
    /// instrument the PINNED version was published as (T179): what an activity on that pin counts as one source of.
    /// </summary>
    /// <remarks>
    /// The source is a fact about the activity, as the ladder its rating sits on is
    /// (<c>AttributedRatings.ResolveRatedScaleIdsAsync</c>): an encounter filed as a Mini-CEX stays one after its type is
    /// republished as another instrument. A pin with no version row (publishing always writes one) is answered from the
    /// type's key alone, never from its live instrument (T416).
    /// </remarks>
    public static async Task<IReadOnlyDictionary<(int ActivityTypeId, int Version), string>> LoadSourceBucketsAsync(
        IApplicationDbContext dbContext,
        IEnumerable<(int ActivityTypeId, int Version)> pins,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        ArgumentNullException.ThrowIfNull(pins);

        var wanted = pins.Distinct().ToArray();
        if (wanted.Length == 0)
        {
            return new Dictionary<(int, int), string>();
        }

        var typeIds = wanted.Select(pin => pin.ActivityTypeId).Distinct().ToArray();
        var types = await dbContext.Set<ActivityType>()
            .AsNoTracking()
            .Where(type => typeIds.Contains(type.Id))
            .Select(type => new { type.Id, type.Key, type.WbaToolKey })
            .ToDictionaryAsync(type => type.Id, cancellationToken);
        var versions = await dbContext.Set<ActivityTypeVersion>()
            .AsNoTracking()
            .Where(version => typeIds.Contains(version.ActivityTypeId))
            .Select(version => new { version.ActivityTypeId, version.Version, version.WbaToolKey })
            .ToDictionaryAsync(version => (version.ActivityTypeId, version.Version), cancellationToken);

        var buckets = new Dictionary<(int ActivityTypeId, int Version), string>();
        foreach (var pin in wanted)
        {
            var key = types.TryGetValue(pin.ActivityTypeId, out var type) ? type.Key : null;
            var toolKey = versions.TryGetValue(pin, out var version) ? version.WbaToolKey : null;
            buckets[pin] = SourceBucketOf(key, toolKey);
        }

        return buckets;
    }

    /// <summary>The source a type key and an instrument name: the instrument's category, else the key's family, else the key.</summary>
    private static string SourceBucketOf(string? activityTypeKey, string? wbaToolKey)
    {
        var key = activityTypeKey?.Trim() ?? string.Empty;
        var toolKey = WbaTool.NormalizeKey(wbaToolKey);
        var category = toolKey is null
            ? ResolveFamily(key)
            : CategoryByWbaToolKey.GetValueOrDefault(toolKey);
        return category?.Label() ?? key;
    }

    private static WbaEvidenceSource? ResolveFamily(string activityTypeKey)
    {
        if (string.IsNullOrEmpty(activityTypeKey))
        {
            return null;
        }

        foreach (var (family, category) in CategoryByUnkeyedFamily)
        {
            if (activityTypeKey == family ||
                activityTypeKey.StartsWith(family + "_", StringComparison.Ordinal))
            {
                return category;
            }
        }

        return null;
    }

    /// <summary>
    /// Whether the schema declares which field carries its entrustment rating (T126).
    /// </summary>
    /// <remarks>
    /// A schema that does not parse is treated as declaring nothing rather than as an error. A stored
    /// version that no longer parses is a real defect, but it is not a committee report's to raise.
    /// </remarks>
    private static bool DeclaresRating(string? schemaJson)
    {
        if (string.IsNullOrWhiteSpace(schemaJson))
        {
            return false;
        }

        try
        {
            return FormSchemaParser.Parse(schemaJson).RatedLevelField is not null;
        }
        catch (SchemaParseException)
        {
            return false;
        }
    }
}
