namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// Lane B's part of the page (flow 21, T420): where a Credit line of the refusal summary lands (S19's table, R3-0-spec-4
/// § 7): Counts or Level from inside the rule's editor, opened first (R3-E08); a rule's own Edit, its editor left closed
/// (R3-E09); a kept card itself. Anything else, or a rule the cards do not show, opens Edit as JSON (§ 0).
/// </summary>
public partial class ActivityTypeEdit
{
    /// <summary>
    /// What the credit editor refuses before sending, beyond the model's own (Counts, <c>BuilderCreditModel.ProblemsBeforeSend</c>):
    /// none. Every other credit refusal is the server's (<c>EvidenceEpa.CreditProblems</c>), placed by § 0.
    /// </summary>
    private IReadOnlyList<BuilderPageProblem> CreditProblems() => [];

    /// <summary>
    /// The control a Credit line goes to while the cards are the source, or null while no card renders it (the line then
    /// opens Edit as JSON): Counts and Level from of an editable rule; its Edit; a kept card's own container.
    /// </summary>
    private string? CreditTarget(BuilderGoTo goTo)
    {
        if (goTo is not { RuleNumber: { } number, InputId: { } inputId } || _creditModel?.RuleAt(number) is not { } rule)
        {
            return null;
        }

        if (rule.IsKept)
        {
            return inputId == BuilderIds.Rule(number) ? inputId : null;
        }

        return inputId == BuilderIds.RuleCounts(number) || inputId == BuilderIds.RuleLevel(number) || inputId == BuilderIds.RuleEdit(number)
            ? inputId
            : null;
    }

    /// <summary>
    /// Opens the editor of the rule that holds <paramref name="goTo" />'s control (N12: one at a time): Counts and Level from
    /// open it; a line on the rule's Edit closes any (R3-E09 draws its editor closed).
    /// </summary>
    private void OpenCreditPlace(BuilderGoTo goTo)
    {
        if (_creditModel is null || goTo.RuleNumber is not { } number || goTo.InputId is not { } inputId)
        {
            return;
        }

        _creditModel.OpenRule = inputId == BuilderIds.RuleCounts(number) || inputId == BuilderIds.RuleLevel(number)
            ? number
            : null;
    }
}
