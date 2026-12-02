using System.Globalization;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities.Credit;

namespace Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;

/// <summary>The credit rules in words (Q2): lane B's part of <see cref="ActivityTypeReadout" /> (flow 21, T420).</summary>
internal static partial class ActivityTypeReadout
{
    /// <summary>
    /// The credit rules in words: "Credits nothing." when there is no directive (the page words it), else one sentence a
    /// directive, its fields by label: "Counts 1 towards the curriculum item for the EPA in EPA, at the level Supervision
    /// required for this encounter records." (R2-B05). A literal item by its name where <paramref name="itemNames" /> has
    /// it, as the writer's cards read it. Null when the rules do not parse. The sentence is
    /// <see cref="CreditRuleSentences" />', the one the builder's cards read (flow 21, lane B).
    /// </summary>
    public static ActivityTypeCreditReadDto? Credit(
        string creditRulesJson,
        string schemaJson,
        IReadOnlyDictionary<int, string>? itemNames = null)
    {
        var rules = TryParse(() => CreditRulesParser.Parse(creditRulesJson));
        if (rules is null)
        {
            return null;
        }

        var labelOf = FieldLabels(schemaJson);
        var sentences = rules.CountsFor
            .Select(directive => CreditRuleSentences.For(directive, labelOf, itemNames))
            .ToList();

        return new ActivityTypeCreditReadDto(sentences.Count == 0, sentences);
    }
}

/// <summary>
/// One credit rule in words (T398, Q2; flow 21, T420, lane B): the reader's read and the writer's cards read the same
/// sentence, so the two cannot drift. Public so the builder's cards (Web) word a rule as it is edited, before any save.
/// </summary>
public static class CreditRuleSentences
{
    /// <summary>
    /// "Counts ‹n› towards ‹target›‹, level›.": the target an item first, as the credit engine resolves one first
    /// (<c>CreditTargetResolver</c>): a literal item by its name where <paramref name="itemNames" /> has it, else "curriculum
    /// item ‹id›"; an item field; the EPA field; else "no curriculum item". The level: the field's ("at the level ‹label›
    /// records"), else the fixed one ("at the fixed level ‹v›", R3-E06). A field the form does not hold reads by its key
    /// in quotes.
    /// </summary>
    public static string For(
        CreditDirective directive,
        Func<string, string?> labelOf,
        IReadOnlyDictionary<int, string>? itemNames = null)
    {
        ArgumentNullException.ThrowIfNull(directive);
        return For(
            directive.Amount.ToString(CultureInfo.InvariantCulture),
            directive.CurriculumItemMatchRule,
            directive.MinimumLevelField,
            directive.MinimumLevelFixed,
            labelOf,
            itemNames);
    }

    /// <summary>
    /// The sentence of a rule as the builder holds it: <paramref name="amount" /> as typed (a Counts that is not yet a whole
    /// number reads as typed until it is refused).
    /// </summary>
    public static string For(
        string amount,
        CurriculumItemMatchRule match,
        string? levelField,
        string? levelFixed,
        Func<string, string?> labelOf,
        IReadOnlyDictionary<int, string>? itemNames = null)
    {
        ArgumentNullException.ThrowIfNull(match);
        ArgumentNullException.ThrowIfNull(labelOf);
        string Field(string key) => labelOf(key) ?? $"'{key}'";

        var target = match.CurriculumItemId is int itemId
            ? itemNames is not null && itemNames.TryGetValue(itemId, out var name)
                ? name
                : string.Create(CultureInfo.InvariantCulture, $"curriculum item {itemId}")
            : !string.IsNullOrWhiteSpace(match.CurriculumItemField)
                ? $"the curriculum item in {Field(match.CurriculumItemField)}"
                : !string.IsNullOrWhiteSpace(match.EpaField)
                    ? $"the curriculum item for the EPA in {Field(match.EpaField)}"
                    : "no curriculum item";

        var level = !string.IsNullOrWhiteSpace(levelField)
            ? $", at the level {Field(levelField)} records"
            : !string.IsNullOrWhiteSpace(levelFixed)
                ? $", at the fixed level {levelFixed}"
                : string.Empty;

        var counts = string.IsNullOrWhiteSpace(amount) ? "?" : amount.Trim();
        return $"Counts {counts} towards {target}{level}.";
    }

    /// <summary>
    /// The properties a rule holds that <see cref="For(CreditDirective, Func{string, string?}, IReadOnlyDictionary{int, string}?)" />
    /// does not word (S6, "Kept as written: ‹the property›."), in the JSON's names: an item field beside a literal item, an
    /// EPA field beside an item target (the save refuses that one; the card still says what it holds), and a fixed level
    /// beside a level field.
    /// </summary>
    public static IReadOnlyList<string> Unworded(CreditDirective directive)
    {
        ArgumentNullException.ThrowIfNull(directive);
        var match = directive.CurriculumItemMatchRule;
        var unworded = new List<string>();
        var itemTarget = match.CurriculumItemId is not null || !string.IsNullOrWhiteSpace(match.CurriculumItemField);
        if (match.CurriculumItemId is not null && !string.IsNullOrWhiteSpace(match.CurriculumItemField))
        {
            unworded.Add("curriculum_item_field");
        }

        if (itemTarget && !string.IsNullOrWhiteSpace(match.EpaField))
        {
            unworded.Add("epa_field");
        }

        if (!string.IsNullOrWhiteSpace(directive.MinimumLevelField) && !string.IsNullOrWhiteSpace(directive.MinimumLevelFixed))
        {
            unworded.Add("minimum_level_fixed");
        }

        return unworded;
    }
}
