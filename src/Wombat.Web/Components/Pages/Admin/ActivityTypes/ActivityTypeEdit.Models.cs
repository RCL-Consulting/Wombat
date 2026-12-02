using Wombat.Application.Features.Activities.Dtos;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>
/// The page's models over the workflow's and the credit rules' JSON (flow 21, T420, F3, Q1; build-contracts § 0.4): one
/// source at a time. While Edit as JSON is closed the model is the source and every edit writes the JSON from it
/// (<see cref="OnWorkflowEdited" />, <see cref="OnCreditEdited" />); while it is open the JSON is, and closing it reads the
/// model again from the JSON. A model is null while its JSON does not parse, and the JSON is then the source.
/// <c>HasUnsavedEdits</c> and the save read <c>_workflowJson</c> and <c>_creditRulesJson</c> as before.
/// </summary>
public partial class ActivityTypeEdit
{
    private BuilderWorkflowModel? _workflowModel;
    private BuilderCreditModel? _creditModel;
    private bool _workflowJsonOpen;
    private bool _creditJsonOpen;

    /// <summary>
    /// Reads both models from the JSON the page now holds. On arrival and after a discard Edit as JSON closes (Q1: closed as
    /// the tab opens); after a save or a publish (<paramref name="keepUi" />) it stays as it was, and the JSON comes back
    /// laid out by Wombat.
    /// </summary>
    private void LoadModels(bool keepUi)
    {
        _workflowModel = BuilderWorkflowModel.TryParse(_workflowJson);
        _creditModel = BuilderCreditModel.TryParse(_creditRulesJson);
        if (!keepUi)
        {
            _workflowJsonOpen = false;
            _creditJsonOpen = false;
        }

        // A stored payload the parser refuses has no model to edit: its JSON opens, so the writer sees it and can mend it
        // (the § 0 review), rather than an editor with nothing in it.
        _workflowJsonOpen |= _workflowModel is null;
        _creditJsonOpen |= _creditModel is null;
    }

    /// <summary>Lane C's editor changed the workflow model: the JSON follows it, laid out, while the model writes one.</summary>
    private void OnWorkflowEdited()
    {
        if (_workflowModel?.TryToJson(indented: true) is { } json)
        {
            _workflowJson = json;
        }
    }

    /// <summary>Lane B's editor changed the credit model: the JSON follows it, laid out, while the model writes one.</summary>
    private void OnCreditEdited()
    {
        if (_creditModel?.TryToJson(indented: true) is { } json)
        {
            _creditRulesJson = json;
        }
    }

    /// <summary>Edit as JSON on the Workflow tab opened or closed: closing reads the model from the JSON (Q1, T12).</summary>
    private void SetWorkflowJsonOpen(bool open)
    {
        _workflowJsonOpen = open;
        if (!open)
        {
            _workflowModel = BuilderWorkflowModel.TryParse(_workflowJson);
            _focusId = $"{BuilderIds.WorkflowJson}-toggle";
        }
    }

    /// <summary>Edit as JSON on the Credit tab opened or closed: closing reads the model from the JSON.</summary>
    private void SetCreditJsonOpen(bool open)
    {
        _creditJsonOpen = open;
        if (!open)
        {
            _creditModel = BuilderCreditModel.TryParse(_creditRulesJson);
            _focusId = $"{BuilderIds.CreditJson}-toggle";
        }
    }

    private void OnWorkflowJsonChanged(string json) => _workflowJson = json;

    private void OnCreditJsonChanged(string json) => _creditRulesJson = json;

    /// <summary>A part asked for the focus once the page has rendered.</summary>
    private void RequestFocus(string id) => _focusId = id;

    /// <summary>
    /// Whether a model holds an edit it cannot write (a Who that does not parse, a Counts that is no whole number): the
    /// page then holds unsaved edits, refused before sending (build-contracts § 0.4).
    /// </summary>
    private bool ModelsUnwritable
        => (!_workflowJsonOpen && _workflowModel is not null && _workflowModel.TryToJson() is null) ||
           (!_creditJsonOpen && _creditModel is not null && _creditModel.TryToJson() is null);

    /// <summary>The models' own problems before sending, while each is the source (build-contracts § 0.4).</summary>
    private void AddModelProblems(BuilderRefusal refusal)
    {
        if (!_workflowJsonOpen && _workflowModel is not null)
        {
            foreach (var problem in _workflowModel.ProblemsBeforeSend())
            {
                refusal.AddPageProblem(BuilderTab.Workflow, problem, RowOf(problem));
            }
        }

        if (!_creditJsonOpen && _creditModel is not null)
        {
            foreach (var problem in _creditModel.ProblemsBeforeSend())
            {
                refusal.AddPageProblem(BuilderTab.Credit, problem, problem.GoTo?.RuleNumber is { } rule ? BuilderIds.Rule(rule) : null);
            }
        }
    }

    /// <summary>A workflow problem's row: the container its control's id begins with (<c>se-‹key›</c>, <c>me-‹key›</c>).</summary>
    private static string? RowOf(BuilderPageProblem problem)
        => problem.InputId.EndsWith("-who", StringComparison.Ordinal) ? problem.InputId[..^"-who".Length] : null;

    /// <summary>The editor's DTO the parts read; never null once the builder renders.</summary>
    private ActivityTypeEditorDto EditorDto => _editor!;
}
