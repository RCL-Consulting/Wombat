using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;

/// <summary>The workflow in words (Q2, T20): lane C's part of <see cref="ActivityTypeReadout" /> (flow 21, T420).</summary>
internal static partial class ActivityTypeReadout
{
    /// <summary>
    /// The workflow in words: each state by label, where a new activity starts and which are final; each move by its label,
    /// the states it leaves and enters by label, who may make it (<see cref="ActorRuleWords" />, a <c>field:</c> rule by
    /// the field's label in <paramref name="schemaJson" />), what it checks, and whether it asks for a note. Null when the
    /// workflow does not parse.
    /// </summary>
    public static ActivityTypeWorkflowReadDto? Workflow(string workflowJson, string schemaJson)
    {
        var workflow = TryParse(() => WorkflowParser.Parse(workflowJson));
        if (workflow is null)
        {
            return null;
        }

        var labelOf = FieldLabels(schemaJson);
        var stateLabels = workflow.States
            .GroupBy(state => state.Key, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First().Label, StringComparer.Ordinal);
        string StateLabel(string key) => stateLabels.TryGetValue(key, out var label) ? label : key;

        var states = workflow.States
            .Select(state => new ActivityTypeStateReadDto(
                state.Key,
                state.Label,
                string.Equals(state.Key, workflow.InitialState, StringComparison.Ordinal),
                state.Terminal)
            {
                WhoMayWrite = WhoMayWrite(workflow.WritersIn(state.Key), labelOf)
            })
            .ToList();

        var moves = workflow.Transitions
            .Select(move =>
            {
                var (who, worded) = ActorRuleWords.Describe(move.Actor, key => labelOf(key));
                return new ActivityTypeMoveReadDto(
                    move.Key,
                    WorkflowTransition.LabelFor(move.Key),
                    move.From.Select(StateLabel).ToList(),
                    StateLabel(move.To),
                    who,
                    ActorRuleWords.Validation(move.Validation),
                    move.RequiresNote)
                {
                    WhoAsWritten = worded ? null : who
                };
            })
            .ToList();

        return new ActivityTypeWorkflowReadDto(states, moves);
    }

    /// <summary>The usual writers of a state with no rule of its own, <c>subject|creator</c>, in words (T20).</summary>
    public const string UsualWriters = "The registrar, or whoever filed it (the usual).";

    /// <summary>Nobody writes the form in a final state (T8, T20).</summary>
    public const string NobodyFinal = "Nobody: it is final.";

    /// <summary>Nobody writes the form in a state no move leaves (T8, T20).</summary>
    public const string NobodyNoMoveLeaves = "Nobody: no move leaves it.";

    /// <summary>
    /// Who may write the form in a state, in words (flow 21, T420, T20, S9): <see cref="Workflow.WritersIn" />'s answer, a
    /// rule by <see cref="ActorRuleWords" /> (a <c>field:</c> rule by the field's label), or as written where it has no words.
    /// </summary>
    internal static string WhoMayWrite(StateWriters writers, Func<string, string?> labelOf) => writers.Kind switch
    {
        StateWriterKind.Final => NobodyFinal,
        StateWriterKind.NoMoveLeaves => NobodyNoMoveLeaves,
        StateWriterKind.Rule => ActorRuleWords.Describe(writers.Rule!, key => labelOf(key)).Words,
        _ => UsualWriters
    };
}
