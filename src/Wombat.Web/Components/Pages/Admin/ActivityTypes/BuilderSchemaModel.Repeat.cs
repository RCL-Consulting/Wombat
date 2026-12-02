using System.Globalization;
using System.Text.RegularExpressions;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>One section Repeat would write: its title and key, and each field's label and key, in order.</summary>
public sealed record BuilderRepeatCopy(string Title, string Key, IReadOnlyList<(string Label, string Key)> Fields);

/// <summary>What the last Repeat wrote: its first copy (where the page says so, T7) and the words it says (R3-C03).</summary>
public sealed record BuilderRepeatResult(BuilderSectionModel First, string Words);

/// <summary>
/// Repeat this section… (flow 21, T420, lane D; Q10, Q15, M1, A7): N ordinary sections in place of one, written by the
/// model, never as text. The copies are "‹title› n" with the key "‹key›_n", each field "‹key›_n_‹field›"; the first copy
/// keeps each field's Required and the others are optional (qi_project's shape); a condition inside the section that names
/// one of its fields names that copy's field. Nothing remembers they were repeated.
/// </summary>
/// <remarks>
/// Q15 (decided, (a)): Repeat refuses, before writing anything, every reference from outside the section to a field it would
/// rekey (read through <see cref="BuilderFieldReferences" />), every key it would write that another section or another
/// section's field already holds, and a form setting naming a field of the section (A7): it never repoints.
/// </remarks>
public sealed partial class BuilderSchemaModel
{
    /// <summary>The fewest and the most copies Repeat writes (Q10).</summary>
    public const int RepeatMin = 2;

    public const int RepeatMax = 10;

    /// <summary>What the last Repeat wrote, for the page's status line under its first copy (T7); null until one has.</summary>
    public BuilderRepeatResult? LastRepeat { get; private set; }

    /// <summary>How many times, as typed: a whole number from 2 to 10, else null (refused with "Write a whole number …").</summary>
    public static int? RepeatTimes(string? typed)
        => int.TryParse(typed?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var times)
           && times is >= RepeatMin and <= RepeatMax
            ? times
            : null;

    /// <summary>The sections Repeat would write in place of <paramref name="section" />, <paramref name="times" /> of them.</summary>
    public static IReadOnlyList<BuilderRepeatCopy> RepeatPlan(BuilderSectionModel section, int times)
    {
        ArgumentNullException.ThrowIfNull(section);
        var key = section.Key.Trim();
        var title = SectionTitle(section);
        return Enumerable.Range(1, times)
            .Select(n => new BuilderRepeatCopy(
                CopyTitle(title, n),
                CopyKey(key, n),
                section.Fields.Select(field => (BuilderRefusal.Name(field), CopyFieldKey(key, n, field.Key.Trim()))).ToList()))
            .ToList();
    }

    /// <summary>
    /// Why Repeat may not write <paramref name="times" /> copies of <paramref name="section" />, each a line in the words the
    /// panel shows under How many times (Q15, M1, A7); none when it may. Read from the models as they stand on the page; a
    /// null model (its JSON does not parse) refuses, since its references cannot be read.
    /// </summary>
    public IReadOnlyList<string> RepeatProblems(
        BuilderSectionModel section,
        int times,
        BuilderWorkflowModel? workflow,
        BuilderCreditModel? credit)
    {
        ArgumentNullException.ThrowIfNull(section);
        if (string.IsNullOrWhiteSpace(section.Key) || section.Fields.Any(field => string.IsNullOrWhiteSpace(field.Key)))
        {
            return [BuilderRepeatWords.KeysMissing];
        }

        // Q15 reads the workflow's and the credit rules' references from their models; while one's JSON does not parse there
        // is no model, so nothing can say what it names: refused until it is fixed (the lane D review, item 1).
        var problems = new List<string>();
        if (workflow is null)
        {
            problems.Add(BuilderRepeatWords.WorkflowUnread);
        }

        if (credit is null)
        {
            problems.Add(BuilderRepeatWords.CreditUnread);
        }

        var inside = section.Fields.Select(field => field.Key.Trim()).ToHashSet(StringComparer.Ordinal);
        var labelOf = section.Fields
            .GroupBy(field => field.Key.Trim(), StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => BuilderRefusal.Name(group.First()), StringComparer.Ordinal);

        // A7, S34: one sentence naming every form setting it would copy, in the settings' order.
        var settings = new List<string>();
        AddSetting(settings, inside, labelOf, ObservationDateField, BuilderRepeatWords.EncounterDateSetting);
        AddSetting(settings, inside, labelOf, RatedLevelField, BuilderRepeatWords.RatingSetting);
        AddSetting(settings, inside, labelOf, EvidenceEpaField, BuilderRepeatWords.EpaSetting);
        if (settings.Count > 0)
        {
            problems.Add(BuilderRepeatWords.FormSettings(settings));
        }

        // Q15: every reference from outside the section to a field it would rekey, one line each.
        foreach (var reference in BuilderFieldReferences.Naming(inside, this, workflow, credit))
        {
            if (reference.Kind == BuilderReferenceKind.FormSetting || ReferenceEquals(reference.InSection, section))
            {
                continue;
            }

            var line = BuilderRepeatWords.ReferenceDangles(labelOf[reference.FieldKey], reference.PlaceWords);
            if (!problems.Contains(line, StringComparer.Ordinal))
            {
                problems.Add(line);
            }
        }

        // M1: a key it would write that another section, or another section's field, already holds.
        var otherSections = Sections.Where(other => !ReferenceEquals(other, section)).ToList();
        var sectionKeys = otherSections.Select(other => other.Key.Trim()).ToHashSet(StringComparer.Ordinal);
        var fieldHolders = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var other in otherSections)
        {
            foreach (var field in other.Fields)
            {
                fieldHolders.TryAdd(field.Key.Trim(), BuilderRefusal.Name(other));
            }
        }

        var written = RepeatPlan(section, times)
            .SelectMany(copy => copy.Fields.Select(field => field.Key).Prepend(copy.Key))
            .ToList();

        var heldAsSections = written.Where(sectionKeys.Contains).Distinct(StringComparer.Ordinal).ToList();
        if (heldAsSections.Count > 0)
        {
            problems.Add(BuilderRepeatWords.SectionKeysHeld(heldAsSections));
        }

        foreach (var key in written.Where(fieldHolders.ContainsKey).Distinct(StringComparer.Ordinal))
        {
            problems.Add(BuilderRepeatWords.FieldKeyHeld(key, fieldHolders[key]));
        }

        return problems;
    }

    /// <summary>
    /// Writes <paramref name="times" /> copies of <paramref name="section" /> in its place and returns the first. The caller
    /// asks <see cref="RepeatProblems" /> first: this writes what it is told.
    /// </summary>
    public BuilderSectionModel Repeat(BuilderSectionModel section, int times)
    {
        ArgumentNullException.ThrowIfNull(section);
        var index = Sections.IndexOf(section);
        if (index < 0)
        {
            throw new InvalidOperationException("The section to repeat is not on this form.");
        }

        var key = section.Key.Trim();
        var title = SectionTitle(section);
        var copies = new List<BuilderSectionModel>();
        for (var n = 1; n <= times; n++)
        {
            var copyNumber = n;
            var rekey = section.Fields
                .Select(field => field.Key.Trim())
                .Distinct(StringComparer.Ordinal)
                .ToDictionary(fieldKey => fieldKey, fieldKey => CopyFieldKey(key, copyNumber, fieldKey), StringComparer.Ordinal);
            string Rename(string fieldKey) => rekey.TryGetValue(fieldKey.Trim(), out var renamed) ? renamed : fieldKey;

            copies.Add(new BuilderSectionModel
            {
                Key = CopyKey(key, n),
                Title = CopyTitle(title, n),
                Condition = CopyCondition(section.Condition, Rename, CopyKey(key, n)),
                EditableBy = RenameWho(section.EditableBy, Rename),
                Fields = section.Fields.Select(field => CopyField(field, Rename, keepRequired: copyNumber == 1)).ToList()
            });
        }

        Sections.RemoveAt(index);
        Sections.InsertRange(index, copies);
        LastRepeat = new BuilderRepeatResult(copies[0], BuilderRepeatWords.Wrote(copies.Select(copy => copy.Title).ToList()));
        return copies[0];
    }

    private static string SectionTitle(BuilderSectionModel section) => BuilderRefusal.Name(section);

    private static string CopyTitle(string title, int n) => string.Create(CultureInfo.InvariantCulture, $"{title} {n}");

    private static string CopyKey(string key, int n) => string.Create(CultureInfo.InvariantCulture, $"{key}_{n}");

    private static string CopyFieldKey(string key, int n, string fieldKey)
        => string.Create(CultureInfo.InvariantCulture, $"{key}_{n}_{fieldKey}");

    private static void AddSetting(
        List<string> settings,
        HashSet<string> inside,
        Dictionary<string, string> labelOf,
        string? pointer,
        Func<string, string> words)
    {
        if (!string.IsNullOrWhiteSpace(pointer) && inside.Contains(pointer.Trim()))
        {
            settings.Add(words(labelOf[pointer.Trim()]));
        }
    }

    /// <summary>
    /// A field's copy: every property as it is, the key renamed, Required kept on the first copy only, and its condition and
    /// Who naming that copy's fields. <c>BuilderRepeatTests</c> holds that every property of the model is carried.
    /// </summary>
    private static BuilderFieldModel CopyField(BuilderFieldModel field, Func<string, string> rename, bool keepRequired)
    {
        var key = rename(field.Key);
        return new BuilderFieldModel
        {
            Key = key,
            Type = field.Type,
            Label = field.Label,
            HelpText = field.HelpText,
            Required = keepRequired && field.Required,
            OptionsText = field.OptionsText,
            CatalogueKey = field.CatalogueKey,
            ScaleKey = field.ScaleKey,
            NomineeRole = field.NomineeRole,
            Min = field.Min,
            Max = field.Max,
            Regex = field.Regex,
            MinLength = field.MinLength,
            MaxLength = field.MaxLength,
            Condition = CopyCondition(field.Condition, rename, key),
            EditableBy = RenameWho(field.EditableBy, rename)
        };
    }

    /// <summary>
    /// A condition's copy, each field it reads inside the section renamed: the rows' fields, and a kept rule's through
    /// <see cref="ShowIf.RenameFields" /> (a kept rule that does not parse is copied as written; the save refuses it).
    /// </summary>
    private static BuilderConditionModel CopyCondition(BuilderConditionModel condition, Func<string, string> rename, string ownerKey)
    {
        string? keptJson = condition.KeptJson;
        if (keptJson is not null)
        {
            try
            {
                keptJson = FormSchemaParser.SerializeVisibilityRule(
                    ShowIf.RenameFields(FormSchemaParser.ParseVisibilityRule(keptJson, ownerKey), rename));
            }
            catch (SchemaParseException)
            {
                // Kept as written: the save refuses it in its own words, at its place.
            }
        }

        return new BuilderConditionModel
        {
            OnlyWhen = condition.OnlyWhen,
            Join = condition.Join,
            Rows = condition.Rows
                .Select(row => new BuilderConditionRow
                {
                    Field = row.Field is null ? null : rename(row.Field),
                    Test = row.Test,
                    Value = row.Value
                })
                .ToList(),
            KeptJson = keptJson,
            KeptReplaced = condition.KeptReplaced
        };
    }

    private static readonly Regex FieldRulePart = new(@"(field:\s*)([^\s|+()]+)", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    /// <summary>A Who's copy, each <c>field:</c> part naming a field of the section naming that copy's field.</summary>
    private static string? RenameWho(string? who, Func<string, string> rename)
        => string.IsNullOrWhiteSpace(who)
            ? who
            : FieldRulePart.Replace(who, match => match.Groups[1].Value + rename(match.Groups[2].Value));
}
