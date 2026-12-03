namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>Lane C's part of the page (flow 21, T420): the workflow editor's callbacks.</summary>
public partial class ActivityTypeEdit
{
    /// <summary>
    /// What the workflow editor refuses before sending, beyond the model's own, while the editor is the source: a state's
    /// or a move's key its ids cannot hold (<see cref="BuilderWorkflowModel.KeyProblems" />), and a state a move or the
    /// start still names after it was deleted (<see cref="BuilderWorkflowModel.NamedStateProblems" />, T427).
    /// </summary>
    private IReadOnlyList<BuilderPageProblem> WorkflowProblems()
        => !_workflowJsonOpen && _workflowModel is not null ? [.. _workflowModel.KeyProblems(), .. _workflowModel.NamedStateProblems()] : [];

    /// <summary>
    /// The control a Workflow line goes to, its row's editor to be opened first (S19's table: a move's From, To, Who, Key or
    /// Fields required; a state's Key or Who; the start select; a state's Edit for refusal 5), or null while the editor
    /// does not render it: the line then opens Edit as JSON.
    /// </summary>
    private string? WorkflowTarget(BuilderGoTo goTo) => _workflowModel?.TargetOf(goTo);

    /// <summary>Opens the editor that holds <paramref name="goTo" />'s control (one editor open at a time, N12).</summary>
    private void OpenWorkflowPlace(BuilderGoTo goTo) => _workflowModel?.OpenAt(goTo);
}
