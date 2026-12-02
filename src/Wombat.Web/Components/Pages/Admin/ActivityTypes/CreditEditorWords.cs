using System.Globalization;
using Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;
using Wombat.Domain.Activities.Schema;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// The credit editor's words (flow 21, T420, lane B; R2-E01, E02, E07, R3-E03 to E10, R3-0-spec-2's S6 row), and what the
/// cards read of the model: a rule's sentence, its kept lines, Level from's choices. Computed here so
/// <c>CreditEditor.razor</c> names no Domain type.
/// </summary>
internal static class CreditEditorWords
{
    /// <summary>T13: a card's h3 and its editor's h4.</summary>
    public static string RuleHeading(int rule) => string.Create(CultureInfo.InvariantCulture, $"Rule {rule}");

    public const string Edit = "Edit";

    public const string Done = "Done";

    public const string Delete = "Delete";

    public static string EditRule(int rule) => string.Create(CultureInfo.InvariantCulture, $"Edit credit rule {rule}");

    public static string DoneWithRule(int rule) => string.Create(CultureInfo.InvariantCulture, $"Done with credit rule {rule}");

    public static string DeleteRule(int rule) => string.Create(CultureInfo.InvariantCulture, $"Delete credit rule {rule}");

    public const string AddRule = "Add a credit rule";

    /// <summary>Q11, R2-E02: why Add is unavailable, beside it as text.</summary>
    public const string AddReason = "Choose the form's EPA field on the Form tab to add a credit rule.";

    public const string Counts = "Counts";

    public const string CountsHelp = "A whole number, from 1.";

    public const string MatchesThrough = "Matches through";

    /// <summary>"EPA (epa_id), the form's EPA field setting" (R3-E04).</summary>
    public static string MatchesThroughSetting(string label, string key) => $"{label} ({key}), the form's EPA field setting";

    /// <summary>NEW: an editable rule on a form with no EPA field setting (Add is not offered; a stored rule may be).</summary>
    public static string MatchesThroughField(string label, string key) => $"{label} ({key})";

    public const string LevelFrom = "Level from";

    public const string NoLevel = "No level";

    public const string LevelHelp =
        "Wombat compares this rating with the curriculum item's own required level for the registrar's stage. It is not a threshold you set.";

    /// <summary>A Level from choice: "‹label› (‹key›)", or S6's "‹label› (‹key›), no scale".</summary>
    public static string LevelOption(string label, string key, bool hasScale)
        => hasScale ? $"{label} ({key})" : $"{label} ({key}), no scale";

    /// <summary>S6: an unbound Scale field chosen.</summary>
    public static string NoScaleHelp(string label)
        => $"{label} has no entrustment scale, so Wombat cannot check its rating against the item's scale.";

    /// <summary>Q12, R3-E06, R2-E07.</summary>
    public const string KeptLine = "Wombat keeps this rule as written. Change it under Edit as JSON.";

    /// <summary>
    /// NEW (build-s0-notes § 7.6): Edit as JSON while a rule's Counts is not a whole number, whose edit the JSON cannot yet
    /// hold. Replaces nothing (Edit as JSON was always offered).
    /// </summary>
    public const string JsonWaitsForCounts = "Edit as JSON opens once every rule's Counts is a whole number.";

    // ---- Publish (NEW: no board draws a credit line; "a rule added, removed or changed, by its sentence") ----

    public static string RuleAdded(int rule, string sentence)
        => string.Create(CultureInfo.InvariantCulture, $"Credit rule {rule} will be added: {sentence}");

    public static string RuleRemoved(int rule, string sentence)
        => string.Create(CultureInfo.InvariantCulture, $"Credit rule {rule} will be removed: {sentence}");

    public static string RuleChanged(int rule, string before, string after)
        => string.Create(CultureInfo.InvariantCulture, $"Credit rule {rule} changes from “{Bare(before)}” to “{Bare(after)}”.");

    private static string Bare(string sentence) => sentence.TrimEnd('.');

    // ---- what the cards read of the model ----

    /// <summary>A field's label by key, the first declaration's, across the form as the page holds it.</summary>
    public static Func<string, string?> LabelsOf(BuilderSchemaModel schema)
    {
        ArgumentNullException.ThrowIfNull(schema);
        return key => schema.Sections.SelectMany(section => section.Fields)
            .FirstOrDefault(field => string.Equals(field.Key, key, StringComparison.Ordinal))?.Label;
    }

    /// <summary>A rule's sentence as it stands (R3-E05: it follows on change), the reader's own words.</summary>
    public static string Sentence(BuilderCreditRuleModel rule, BuilderSchemaModel schema, IReadOnlyDictionary<int, string>? itemNames)
    {
        var (amount, match, levelField, levelFixed) = BuilderCreditModel.PartsOf(rule);
        return CreditRuleSentences.For(amount, match, levelField, levelFixed, LabelsOf(schema), itemNames);
    }

    /// <summary>A kept rule's "Kept as written: ‹property›." lines, one a property its sentence does not word (S6).</summary>
    public static IReadOnlyList<string> KeptLines(BuilderCreditRuleModel rule)
        => rule.Kept is { } kept
            ? CreditRuleSentences.Unworded(kept).Select(ActivityTypeEditWords.KeptAsWritten).ToList()
            : [];

    /// <summary>"Matches through"'s read-out: the form's EPA field setting, else the rule's own field.</summary>
    public static string MatchesThroughOf(BuilderCreditRuleModel rule, BuilderSchemaModel schema)
    {
        var labelOf = LabelsOf(schema);
        if (!string.IsNullOrWhiteSpace(schema.EvidenceEpaField))
        {
            var key = schema.EvidenceEpaField;
            return MatchesThroughSetting(labelOf(key) ?? key, key);
        }

        var own = rule.EpaField ?? string.Empty;
        return MatchesThroughField(labelOf(own) ?? own, own);
    }

    /// <summary>
    /// Level from's choices after "No level": the form's Scale fields by label, the key after (R3-E04), an unbound one so
    /// said (S6); then the rule's own field when it is none of them (R3-E08: kept chosen, and invalid).
    /// </summary>
    public static IReadOnlyList<(string Key, string Text)> LevelChoices(BuilderCreditRuleModel rule, BuilderSchemaModel schema)
    {
        var choices = schema.Sections.SelectMany(section => section.Fields)
            .Where(field => field.Type == FieldType.Scale && !string.IsNullOrWhiteSpace(field.Key))
            .GroupBy(field => field.Key, StringComparer.Ordinal)
            .Select(group => group.First())
            .Select(field => (field.Key, LevelOption(field.Label, field.Key, !string.IsNullOrWhiteSpace(field.ScaleKey))))
            .ToList();

        if (!string.IsNullOrWhiteSpace(rule.LevelField) && choices.All(choice => choice.Key != rule.LevelField))
        {
            var label = LabelsOf(schema)(rule.LevelField);
            choices.Add((rule.LevelField, label is null ? $"'{rule.LevelField}'" : $"{label} ({rule.LevelField})"));
        }

        return choices;
    }

    /// <summary>S6's help, when the chosen Level from is a Scale field with no entrustment scale; else null.</summary>
    public static string? NoScaleOf(BuilderCreditRuleModel rule, BuilderSchemaModel schema)
    {
        if (string.IsNullOrWhiteSpace(rule.LevelField))
        {
            return null;
        }

        var field = schema.Sections.SelectMany(section => section.Fields)
            .FirstOrDefault(candidate => string.Equals(candidate.Key, rule.LevelField, StringComparison.Ordinal));
        return field is { Type: FieldType.Scale } && string.IsNullOrWhiteSpace(field.ScaleKey) ? NoScaleHelp(field.Label) : null;
    }
}
