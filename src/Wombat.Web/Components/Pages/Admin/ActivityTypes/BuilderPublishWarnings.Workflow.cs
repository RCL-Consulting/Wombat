using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>Lane C's Publish lines (flow 21, T420; R3-G02): a removed state (T11), a removed or changed move.</summary>
internal static partial class BuilderPublishWarnings
{
    /// <summary>
    /// The Workflow's lines, from the published and the draft JSON, matched by key: each state the draft removes (T11:
    /// "activities already filed stay on their version, in the state they are in"), each move it removes, and each move
    /// whose From, To, Who, checks, note or required fields it changes, saying which. A state or move the draft adds needs
    /// no line (nothing filed is in it). None when either side does not read as a workflow.
    /// </summary>
    private static IEnumerable<string> WorkflowLines(string? publishedWorkflow, string draftWorkflow, FormSchema draftSchema)
    {
        if (string.IsNullOrWhiteSpace(publishedWorkflow) || string.IsNullOrWhiteSpace(draftWorkflow))
        {
            return [];
        }

        Workflow published;
        Workflow draft;
        try
        {
            published = WorkflowParser.Parse(publishedWorkflow);
            draft = WorkflowParser.Parse(draftWorkflow);
        }
        catch (Exception exception) when (exception is WorkflowParseException or ArgumentException)
        {
            return [];
        }

        var lines = new List<string>();
        foreach (var state in published.States.Where(state => !draft.States.Any(other => other.Key == state.Key)))
        {
            lines.Add(WorkflowEditorWords.StateRemoved(state.Label));
        }

        foreach (var move in published.Transitions)
        {
            var label = WorkflowTransition.LabelFor(move.Key);
            if (draft.Transitions.FirstOrDefault(other => other.Key == move.Key) is not { } now)
            {
                lines.Add(WorkflowEditorWords.MoveRemoved(label));
                continue;
            }

            var changes = new List<string>();
            if (!move.From.ToHashSet(StringComparer.Ordinal).SetEquals(now.From))
            {
                changes.Add(WorkflowEditorWords.ChangesFrom);
            }

            if (move.To != now.To)
            {
                changes.Add(WorkflowEditorWords.ChangesTo);
            }

            if (ActorRuleParser.Serialize(move.Actor) != ActorRuleParser.Serialize(now.Actor))
            {
                changes.Add(WorkflowEditorWords.ChangesWho);
            }

            if (move.Validation != now.Validation)
            {
                changes.Add(WorkflowEditorWords.ChangesChecks);
            }

            if (move.RequiresNote != now.RequiresNote)
            {
                changes.Add(WorkflowEditorWords.ChangesNote);
            }

            if (!move.RequiresFields.SequenceEqual(now.RequiresFields))
            {
                changes.Add(WorkflowEditorWords.ChangesFields);
            }

            if (changes.Count > 0)
            {
                lines.Add(WorkflowEditorWords.MoveChanged(label, changes));
            }
        }

        return lines;
    }
}
