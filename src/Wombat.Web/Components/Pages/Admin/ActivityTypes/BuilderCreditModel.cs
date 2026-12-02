using System.Globalization;
using Wombat.Domain.Activities.Credit;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// The credit rules as the builder edits them (flow 21, T420, F3, Q11): a card a rule, over the JSON, written back only
/// through <see cref="CreditRulesParser.Serialize(CreditRules, bool)" />, so the page's canonical compare is unchanged. Lane
/// B's editor changes it (<c>BuilderCreditModel.Edits.cs</c>).
/// </summary>
/// <remarks>
/// Kept as written (Q12, S6): a rule the editor cannot show (a fixed level, a literal item, a <c>curriculum_item_field</c>,
/// both level properties, or no EPA field to match through) is carried as its parsed directive
/// (<see cref="BuilderCreditRuleModel.Kept" />) and written back unchanged.
/// </remarks>
public sealed partial class BuilderCreditModel
{
    public List<BuilderCreditRuleModel> Rules { get; } = [];

    /// <summary>The model of <paramref name="creditRulesJson" />; throws the parser's refusal when it does not parse.</summary>
    public static BuilderCreditModel Parse(string creditRulesJson)
    {
        var rules = CreditRulesParser.Parse(creditRulesJson);
        var model = new BuilderCreditModel();
        foreach (var directive in rules.CountsFor)
        {
            model.Rules.Add(BuilderCreditRuleModel.From(directive));
        }

        return model;
    }

    /// <summary>The model of <paramref name="creditRulesJson" />, or null when it does not parse (the JSON is then the source).</summary>
    public static BuilderCreditModel? TryParse(string? creditRulesJson)
    {
        if (string.IsNullOrWhiteSpace(creditRulesJson))
        {
            return null;
        }

        try
        {
            return Parse(creditRulesJson);
        }
        catch (Exception exception) when (exception is CreditRulesParseException or ArgumentException)
        {
            return null;
        }
    }

    /// <summary>
    /// The rules as JSON (laid out with <paramref name="indented" />); null while a rule's Counts is not a whole number
    /// (<see cref="ProblemsBeforeSend" /> says so). A kept rule is written as it was parsed.
    /// </summary>
    public string? TryToJson(bool indented = false)
    {
        var directives = new List<CreditDirective>();
        foreach (var rule in Rules)
        {
            if (rule.Kept is { } kept)
            {
                directives.Add(kept);
                continue;
            }

            if (!rule.TryAmount(out var amount))
            {
                return null;
            }

            directives.Add(new CreditDirective(
                new CurriculumItemMatchRule(Blank(rule.EpaField), null, null),
                amount,
                Blank(rule.LevelField),
                null));
        }

        return CreditRulesParser.Serialize(new CreditRules(directives), indented);
    }

    /// <summary>
    /// What the page refuses before sending: a rule's Counts that is not a whole number from 1 (S6), at its Counts, the
    /// summary under "Credit, rule ‹n›:" (T13).
    /// </summary>
    public IReadOnlyList<BuilderPageProblem> ProblemsBeforeSend()
    {
        var problems = new List<BuilderPageProblem>();
        for (var index = 0; index < Rules.Count; index++)
        {
            var rule = Rules[index];
            var number = index + 1;
            if (!rule.IsKept && (!rule.TryAmount(out var amount) || amount < 1))
            {
                problems.Add(new BuilderPageProblem(
                    BuilderIds.RuleCounts(number),
                    ActivityTypeEditWords.RulePrefix(number),
                    ActivityTypeEditWords.CountsWholeNumber)
                {
                    GoTo = new BuilderGoTo(BuilderTab.Credit) { RuleNumber = number, InputId = BuilderIds.RuleCounts(number) },
                    SummaryMessage = ActivityTypeEditWords.CountsMustBeWhole,
                });
            }
        }

        return problems;
    }

    private static string? Blank(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}

/// <summary>One credit rule as the builder edits it (Q11).</summary>
public sealed class BuilderCreditRuleModel
{
    /// <summary>Counts, as typed: a whole number from 1.</summary>
    public string AmountText { get; set; } = "1";

    /// <summary>The EPA field it matches through (the form's EPA field setting, never a choice).</summary>
    public string? EpaField { get; set; }

    /// <summary>The Scale field its level comes from, or null for "No level".</summary>
    public string? LevelField { get; set; }

    /// <summary>A rule the editor cannot show, as parsed; written back unchanged. Null for a rule the editor writes.</summary>
    public CreditDirective? Kept { get; set; }

    public bool IsKept => Kept is not null;

    /// <summary>The builder's model of a stored directive: kept as written unless it matches through an EPA field alone.</summary>
    public static BuilderCreditRuleModel From(CreditDirective directive)
    {
        var match = directive.CurriculumItemMatchRule;
        var editable = !string.IsNullOrWhiteSpace(match.EpaField) &&
                       match.CurriculumItemId is null &&
                       string.IsNullOrWhiteSpace(match.CurriculumItemField) &&
                       string.IsNullOrWhiteSpace(directive.MinimumLevelFixed);

        return editable
            ? new BuilderCreditRuleModel
            {
                AmountText = directive.Amount.ToString(CultureInfo.InvariantCulture),
                EpaField = match.EpaField,
                LevelField = directive.MinimumLevelField
            }
            : new BuilderCreditRuleModel
            {
                AmountText = directive.Amount.ToString(CultureInfo.InvariantCulture),
                EpaField = match.EpaField,
                LevelField = directive.MinimumLevelField,
                Kept = directive
            };
    }

    /// <summary>Counts as a whole number, when it is one.</summary>
    public bool TryAmount(out int amount)
        => int.TryParse(AmountText?.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out amount);
}
