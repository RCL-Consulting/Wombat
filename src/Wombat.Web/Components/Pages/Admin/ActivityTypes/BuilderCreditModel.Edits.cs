using Wombat.Domain.Activities.Credit;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// Lane B's edits to the credit rules (flow 21, T420, Q11, N12): add a rule, delete one, open one rule's editor at a time,
/// and write the form's EPA field setting into a rule the editor touches. Every edit is to the model; the page writes the
/// JSON from it (<c>OnCreditEdited</c>), so nothing here is text.
/// </summary>
/// <remarks>
/// Which rule's editor is open lives here, not on the editor component, so the page's summary line can open it
/// (<c>OpenCreditPlace</c>) through the one parameter the component takes, the model. Reading the model again from its JSON
/// (closing Edit as JSON, a save) closes it.
/// </remarks>
public sealed partial class BuilderCreditModel
{
    /// <summary>The rule whose editor is open, from 1; null when none is (N12: one at a time).</summary>
    public int? OpenRule { get; set; }

    /// <summary>The rule numbered <paramref name="number" /> (from 1), or null.</summary>
    public BuilderCreditRuleModel? RuleAt(int number)
        => number >= 1 && number <= Rules.Count ? Rules[number - 1] : null;

    /// <summary>
    /// Adds a rule through the form's EPA field setting, Counts 1, No level (R3-E05), and opens its editor; returns its
    /// number. The caller offers Add only while the setting is chosen (Q11).
    /// </summary>
    public int Add(string? evidenceEpaField)
    {
        Rules.Add(new BuilderCreditRuleModel { AmountText = "1", EpaField = evidenceEpaField, LevelField = null });
        OpenRule = Rules.Count;
        return Rules.Count;
    }

    /// <summary>Deletes rule <paramref name="number" /> (Delete asks nothing, S7); the rules after it move up a number.</summary>
    public void Delete(int number)
    {
        if (RuleAt(number) is null)
        {
            return;
        }

        Rules.RemoveAt(number - 1);
        OpenRule = OpenRule switch
        {
            { } open when open == number => null,
            { } open when open > number => open - 1,
            var open => open
        };
    }

    /// <summary>
    /// A rule the editor changed matches through the form's EPA field setting (Q11: "Matches through" is that setting, never a
    /// choice), so the setting's change since the rule was written is mended by editing the rule's Counts or Level from
    /// (R3-E09's "Use '‹key›'"); Done alone, and a kept rule, write nothing.
    /// </summary>
    public static void MatchThroughSetting(BuilderCreditRuleModel rule, string? evidenceEpaField)
    {
        ArgumentNullException.ThrowIfNull(rule);
        if (!rule.IsKept && !string.IsNullOrWhiteSpace(evidenceEpaField))
        {
            rule.EpaField = evidenceEpaField;
        }
    }

    /// <summary>Whether the model writes JSON now: false while a rule's Counts is not a whole number (build-s0-notes § 7.6).</summary>
    public bool Writable => TryToJson() is not null;

    /// <summary>A rule as the sentence reads it: the kept directive as parsed, else the editor's parts.</summary>
    internal static (string Amount, CurriculumItemMatchRule Match, string? LevelField, string? LevelFixed) PartsOf(BuilderCreditRuleModel rule)
        => rule.Kept is { } kept
            ? (kept.Amount.ToString(System.Globalization.CultureInfo.InvariantCulture), kept.CurriculumItemMatchRule, kept.MinimumLevelField, kept.MinimumLevelFixed)
            : (rule.AmountText, new CurriculumItemMatchRule(string.IsNullOrWhiteSpace(rule.EpaField) ? null : rule.EpaField, null, null), rule.LevelField, null);
}
