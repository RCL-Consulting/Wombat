using System.Globalization;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// Every id a refusal of the builder's editors targets (flow 21, T420, build-contracts § 0.6), so <see cref="BuilderRefusal" />
/// and the components agree. The Workflow and Credit ids are the boards' (R3-D*, R3-E*), by a state's or a move's key and a
/// rule's number; the Form ids take their owner from the row's DOM id as the page makes it today (<c>sec-‹s›</c> for a
/// section, <c>row-‹s›-‹f›</c> for a field), since the outline's ids are by position.
/// </summary>
internal static class BuilderIds
{
    // ---- Form: an owner is a section's or a field's row id ----

    /// <summary>A section's row id, as the outline gives it.</summary>
    public static string SectionOwner(int section) => string.Create(CultureInfo.InvariantCulture, $"sec-{section}");

    /// <summary>A field's row id, as the outline gives it.</summary>
    public static string FieldOwner(int section, int field) => string.Create(CultureInfo.InvariantCulture, $"row-{section}-{field}");

    /// <summary>The Shown part (a fieldset).</summary>
    public static string Shown(string owner) => $"shown-{owner}";

    /// <summary>The Shown part's read line.</summary>
    public static string ShownRead(string owner) => $"shown-{owner}-read";

    /// <summary>A condition row's control: <paramref name="part" /> is <c>field</c>, <c>test</c>, <c>value</c> or <c>remove</c>.</summary>
    public static string Condition(string owner, int number, string part)
        => string.Create(CultureInfo.InvariantCulture, $"cond-{owner}-{number}-{part}");

    public static string ConditionField(string owner, int number) => Condition(owner, number, "field");

    public static string ConditionTest(string owner, int number) => Condition(owner, number, "test");

    public static string ConditionValue(string owner, int number) => Condition(owner, number, "value");

    public static string ConditionRemove(string owner, int number) => Condition(owner, number, "remove");

    /// <summary>A kept rule's block (Q12, S17): what the Shown part's fieldset is described by.</summary>
    public static string KeptRule(string owner) => $"kr-{owner}";

    /// <summary>A kept rule's JSON box (S-1): the place a refusal of it targets.</summary>
    public static string KeptJson(string owner) => $"kj-{owner}-json";

    /// <summary>The kept rule's JSON region (the disclosure's aria-controls).</summary>
    public static string KeptJsonRegion(string owner) => $"kj-{owner}";

    /// <summary>A field's Section part: Move to section… (Q6).</summary>
    public static string MoveTo(string owner) => $"move-{owner}";

    /// <summary>A section's Repeat panel (Q10).</summary>
    public static string Repeat(string sectionOwner) => $"rp-{sectionOwner}";

    /// <summary>The Repeat panel's How many times.</summary>
    public static string RepeatCount(string sectionOwner) => $"rp-{sectionOwner}-n";

    /// <summary>A section's in-place status line (Move's and Repeat's results, T7).</summary>
    public static string SectionStatus(string sectionOwner) => $"st-{sectionOwner}";

    /// <summary>A field's in-place status line (Move's result, T7).</summary>
    public static string FieldStatus(string fieldOwner) => $"st-fe-{fieldOwner}";

    // ---- Workflow ----

    /// <summary>The start select.</summary>
    public const string Start = "wf-start";

    /// <summary>Edit as JSON's textarea on the Workflow tab, and its region.</summary>
    public const string WorkflowJson = "wf-json";

    public const string WorkflowJsonRegion = "wf-json-region";

    /// <summary>A state's editor container; <paramref name="holder" /> above 1 for a second holder of one key (R3-D22).</summary>
    public static string State(string key, int holder = 1) => $"se-{Holder(key, holder)}";

    /// <summary>A state with no key, by its row (S8).</summary>
    public static string StateRow(int row) => string.Create(CultureInfo.InvariantCulture, $"se-row-{row}");

    /// <summary>A control of a state's editor: <c>key</c>, <c>label</c>, <c>final</c> or <c>who</c>.</summary>
    public static string StatePart(string stateContainer, string part) => $"{stateContainer}-{part}";

    /// <summary>A state row's Edit button ("Edit state Cancelled"), the target when its editor is closed (S19, refusal 5).</summary>
    public static string StateEdit(string stateContainer) => $"ed-{stateContainer}";

    /// <summary>A move's editor container; <paramref name="holder" /> above 1 for a second holder of one key (R3-D22).</summary>
    public static string Move(string key, int holder = 1) => $"me-{Holder(key, holder)}";

    /// <summary>A move with no key, by its row (S8).</summary>
    public static string MoveRow(int row) => string.Create(CultureInfo.InvariantCulture, $"me-row-{row}");

    /// <summary>A control of a move's editor: <c>key</c>, <c>to</c>, <c>who</c>, <c>note</c>, <c>checks</c>.</summary>
    public static string MovePart(string moveContainer, string part) => $"{moveContainer}-{part}";

    /// <summary>A move's From group (S8's "Tick at least one state").</summary>
    public static string MoveFromGroup(string moveContainer) => $"{moveContainer}-from";

    /// <summary>A move's From checkbox for <paramref name="state" />.</summary>
    public static string MoveFrom(string moveContainer, string state) => $"{moveContainer}-from-{state}";

    /// <summary>A move's Fields required checkbox for <paramref name="field" /> (the boards' <c>-req-</c>).</summary>
    public static string MoveRequires(string moveContainer, string field) => $"{moveContainer}-req-{field}";

    /// <summary>A move row's Edit button ("Edit move Cancel").</summary>
    public static string MoveEdit(string moveContainer) => $"ed-{moveContainer}";

    // ---- Credit ----

    /// <summary>Edit as JSON's textarea on the Credit tab, and its region.</summary>
    public const string CreditJson = "cr-json";

    public const string CreditJsonRegion = "cr-json-region";

    /// <summary>A rule's card.</summary>
    public static string Rule(int rule) => string.Create(CultureInfo.InvariantCulture, $"re-{rule}");

    /// <summary>A rule's Counts (the boards' <c>-counts</c>).</summary>
    public static string RuleCounts(int rule) => $"{Rule(rule)}-counts";

    /// <summary>A rule's Level from.</summary>
    public static string RuleLevel(int rule) => $"{Rule(rule)}-level";

    /// <summary>A rule card's Edit button ("Edit credit rule 1").</summary>
    public static string RuleEdit(int rule) => $"ed-{Rule(rule)}";

    // ---- every editor ----

    /// <summary>An editor's heading, named by its container (S18).</summary>
    public static string Heading(string container) => $"h4-{container}";

    private static string Holder(string key, int holder)
        => holder > 1 ? string.Create(CultureInfo.InvariantCulture, $"{key}-{holder}") : key;
}
