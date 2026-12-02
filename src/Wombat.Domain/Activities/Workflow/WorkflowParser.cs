using System.Text.Json;

namespace Wombat.Domain.Activities.Workflow;

public static class WorkflowParser
{
    public static Workflow Parse(string workflowJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(workflowJson);

        try
        {
            using var document = JsonDocument.Parse(workflowJson);
            return ParseWorkflow(document.RootElement);
        }
        catch (JsonException exception)
        {
            // T398 (Q6, S11): at the line the reader stopped on, so the builder can say where.
            throw WorkflowParseException.At(
                DslJson.Malformed(RefusalTab.Workflow, $"Workflow JSON is malformed: {exception.Message}", exception));
        }
    }

    public static string Serialize(Workflow workflow) => Serialize(workflow, indented: false);

    /// <summary>
    /// The workflow as JSON: compact, as it is stored; or, with <paramref name="indented" />, laid out for the builder's
    /// page alone (T398, Q13, S11), one property a line in the same key order. Never store the indented text.
    /// </summary>
    public static string Serialize(Workflow workflow, bool indented)
    {
        ArgumentNullException.ThrowIfNull(workflow);

        using var stream = new MemoryStream();
        using var writer = DslJson.Writer(stream, indented);
        writer.WriteStartObject();
        writer.WriteNumber("version", workflow.Version);
        writer.WriteString("initial_state", workflow.InitialState);
        writer.WritePropertyName("states");
        writer.WriteStartArray();

        foreach (var state in workflow.States)
        {
            writer.WriteStartObject();
            writer.WriteString("key", state.Key);
            writer.WriteString("label", state.Label);

            if (state.Terminal)
            {
                writer.WriteBoolean("terminal", true);
            }

            if (state.EditableBy is not null)
            {
                writer.WriteString("editable_by", ActorRuleParser.Serialize(state.EditableBy));
            }

            writer.WriteEndObject();
        }

        writer.WriteEndArray();
        writer.WritePropertyName("transitions");
        writer.WriteStartArray();

        foreach (var transition in workflow.Transitions)
        {
            writer.WriteStartObject();
            writer.WriteString("key", transition.Key);
            writer.WritePropertyName("from");

            if (transition.From.Count == 1)
            {
                writer.WriteStringValue(transition.From[0]);
            }
            else
            {
                writer.WriteStartArray();
                foreach (var fromState in transition.From)
                {
                    writer.WriteStringValue(fromState);
                }

                writer.WriteEndArray();
            }

            writer.WriteString("to", transition.To);
            writer.WriteString("actor", ActorRuleParser.Serialize(transition.Actor));

            if (transition.RequiresNote)
            {
                writer.WriteBoolean("requires_note", true);
            }

            if (transition.RequiresFields.Count > 0)
            {
                writer.WritePropertyName("requires_fields");
                writer.WriteStartArray();
                foreach (var requiredField in transition.RequiresFields)
                {
                    writer.WriteStringValue(requiredField);
                }

                writer.WriteEndArray();
            }

            // Always written, the default included, so a stored workflow says how each move is checked (T105).
            writer.WriteString("validation", ToJsonValue(transition.Validation));

            writer.WriteEndObject();
        }

        writer.WriteEndArray();
        writer.WriteEndObject();
        writer.Flush();
        return System.Text.Encoding.UTF8.GetString(stream.ToArray());
    }

    /// <remarks>
    /// An element that does not parse (a state or a move with a property of the wrong kind) is refused alone, at its move
    /// where it has one. Once every element has parsed, the checks across them (flow 21, T420: the start, blank and
    /// duplicate keys, a move's From and To, T14's move from a final state, and each unreachable state, N3) are collected
    /// into one <see cref="WorkflowParseException" /> with every place, as a draft's refusal collects across its payloads;
    /// its message is their sentences joined.
    /// </remarks>
    private static Workflow ParseWorkflow(JsonElement root)
    {
        EnsureObject(root, "Workflow root must be an object.");
        EnsureAllowedProperties(root, ["version", "initial_state", "states", "transitions"], "workflow");

        var version = GetRequiredInt(root, "version");
        var initialState = GetRequiredString(root, "initial_state");
        var states = GetRequiredArray(root, "states", "Workflow states must be an array.")
            .EnumerateArray()
            .Select(ParseState)
            .ToList();
        var transitions = GetRequiredArray(root, "transitions", "Workflow transitions must be an array.")
            .EnumerateArray()
            .Select(ParseTransition)
            .ToList();

        var problems = StructuralProblems(initialState, states, transitions);
        if (problems.Count > 0)
        {
            throw new WorkflowParseException(string.Join(" ", problems.Select(place => place.Sentence)), problems);
        }

        return new Workflow(version, initialState, states, transitions);
    }

    /// <summary>The sentence of a state or a move with no key (S8); the page's prefix says which row.</summary>
    public const string NoKey = "It has no key.";

    /// <summary>A move with no From (S8).</summary>
    public const string LeavesNoState = "It leaves no state. Tick at least one state in From.";

    /// <summary>A move with no To (S8).</summary>
    public const string GoesNowhere = "It goes to no state. Choose one in To.";

    /// <summary>Every problem across the parsed states and moves, each at its place, in the order a reader meets them.</summary>
    private static List<RefusalPlace> StructuralProblems(
        string initialState,
        IReadOnlyList<WorkflowState> states,
        IReadOnlyList<WorkflowTransition> transitions)
    {
        var problems = new List<RefusalPlace>();
        var declared = states.Where(state => state.Key.Length > 0).ToList();
        var stateKeys = declared.Select(state => state.Key).ToHashSet(StringComparer.Ordinal);
        var startDeclared = stateKeys.Contains(initialState);

        if (!startDeclared)
        {
            problems.Add(Place(RefusalKind.StartStateUndeclared, $"Initial state '{initialState}' is not declared.") with
            {
                StateKey = initialState
            });
        }

        for (var row = 0; row < states.Count; row++)
        {
            if (states[row].Key.Length == 0)
            {
                problems.Add(Place(RefusalKind.BlankStateKey, NoKey) with { RowNumber = row + 1 });
            }
        }

        foreach (var duplicate in declared.GroupBy(state => state.Key, StringComparer.Ordinal).Where(group => group.Count() > 1))
        {
            problems.Add(Place(
                RefusalKind.DuplicateStateKey,
                $"State key '{duplicate.Key}' is used by {duplicate.Count()} states; give each state its own key.") with
            {
                StateKey = duplicate.Key
            });
        }

        for (var row = 0; row < transitions.Count; row++)
        {
            if (transitions[row].Key.Length == 0)
            {
                problems.Add(Place(RefusalKind.BlankMoveKey, NoKey) with { RowNumber = row + 1 });
            }
        }

        foreach (var duplicate in transitions
                     .Where(transition => transition.Key.Length > 0)
                     .GroupBy(transition => transition.Key, StringComparer.Ordinal)
                     .Where(group => group.Count() > 1))
        {
            problems.Add(Place(
                RefusalKind.DuplicateMoveKey,
                $"Move key '{duplicate.Key}' is used by {duplicate.Count()} moves; give each move its own key.") with
            {
                MoveKey = duplicate.Key
            });
        }

        var terminal = declared.Where(state => state.Terminal).Select(state => state.Key).ToHashSet(StringComparer.Ordinal);
        string StateLabel(string key) => declared.FirstOrDefault(state => state.Key == key)?.Label ?? key;

        foreach (var transition in transitions)
        {
            var moveKey = transition.Key.Length == 0 ? null : transition.Key;
            var moveLabel = WorkflowTransition.LabelFor(transition.Key);

            if (transition.From.Count == 0)
            {
                problems.Add(Place(RefusalKind.MoveLeavesNoState, LeavesNoState) with { MoveKey = moveKey });
            }

            foreach (var fromState in transition.From.Distinct(StringComparer.Ordinal))
            {
                if (!stateKeys.Contains(fromState))
                {
                    problems.Add(Place(
                        RefusalKind.MoveFromUndeclaredState,
                        $"Transition '{transition.Key}' references undeclared source state '{fromState}'.") with
                    {
                        MoveKey = moveKey,
                        StateKey = fromState
                    });
                }
                else if (terminal.Contains(fromState))
                {
                    // T14: nothing moves on from a final state; refused at the move, one line a move and state.
                    problems.Add(Place(
                        RefusalKind.MoveFromFinalState,
                        $"{moveLabel} moves on from {StateLabel(fromState)}, which is a final state. Nothing moves on from a final state.") with
                    {
                        MoveKey = moveKey,
                        StateKey = fromState
                    });
                }
            }

            if (transition.To.Length == 0)
            {
                problems.Add(Place(RefusalKind.MoveGoesNowhere, GoesNowhere) with { MoveKey = moveKey });
            }
            else if (!stateKeys.Contains(transition.To))
            {
                problems.Add(Place(
                    RefusalKind.MoveToUndeclaredState,
                    $"Transition '{transition.Key}' references undeclared target state '{transition.To}'.") with
                {
                    MoveKey = moveKey,
                    StateKey = transition.To
                });
            }
        }

        if (startDeclared)
        {
            var reachable = new HashSet<string>(StringComparer.Ordinal) { initialState };
            var queue = new Queue<string>([initialState]);
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var next in transitions
                             .Where(transition => transition.From.Contains(current, StringComparer.Ordinal))
                             .Select(transition => transition.To))
                {
                    if (reachable.Add(next))
                    {
                        queue.Enqueue(next);
                    }
                }
            }

            // N3: one place and one sentence a state, in the order the workflow declares them.
            foreach (var stateKey in declared.Select(state => state.Key).Distinct(StringComparer.Ordinal).Where(key => !reachable.Contains(key)))
            {
                problems.Add(Place(RefusalKind.UnreachableState, $"Workflow contains unreachable states: {stateKey}.") with
                {
                    StateKey = stateKey
                });
            }
        }

        return problems;
    }

    private static RefusalPlace Place(RefusalKind kind, string sentence) => new(RefusalTab.Workflow, kind, sentence);

    private static WorkflowState ParseState(JsonElement element)
    {
        EnsureObject(element, "State must be an object.");
        EnsureAllowedProperties(element, ["key", "label", "terminal", "editable_by"], "state");

        // A blank key is the structural check's, by row (S8), so every other problem is found with it.
        return new WorkflowState(
            GetKeyOrBlank(element, "key"),
            GetRequiredString(element, "label"),
            GetBooleanOrDefault(element, "terminal"),
            ParseOptionalActorRule(element, "editable_by"));
    }

    private static ActorRule? ParseOptionalActorRule(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property) || property.ValueKind is JsonValueKind.Null)
        {
            return null;
        }

        return ActorRuleParser.Parse(GetRequiredTrimmedStringValue(property, propertyName));
    }

    /// <remarks>
    /// A refusal of a move whose key has been read is placed at that move (T398, Q6): the helpers below, and the actor
    /// rule's parser, refuse with their message alone.
    /// </remarks>
    private static WorkflowTransition ParseTransition(JsonElement element)
    {
        string? key = null;
        try
        {
            EnsureObject(element, "Transition must be an object.");
            EnsureAllowedProperties(
                element,
                ["key", "from", "to", "actor", "requires_note", "requires_fields", "validation"],
                "transition");

            // A blank key, no From and no To are the structural checks' (S8), so every other problem is found with them.
            key = GetKeyOrBlank(element, "key");
            if (key.Length == 0)
            {
                key = null;
            }

            return new WorkflowTransition(
                key ?? string.Empty,
                element.TryGetProperty("from", out var from) && from.ValueKind != JsonValueKind.Null ? ParseFromStates(from) : [],
                GetKeyOrBlank(element, "to"),
                ActorRuleParser.Parse(GetRequiredString(element, "actor")),
                GetBooleanOrDefault(element, "requires_note"),
                ParseOptionalStringArray(element, "requires_fields"),
                ParseValidation(element, key ?? string.Empty));
        }
        catch (WorkflowParseException exception) when (key is not null)
        {
            var moveKey = key;
            throw exception.PlacedAt(place => place with { MoveKey = moveKey });
        }
    }

    /// <summary>
    /// A transition's optional <c>validation</c> (T105): <c>all</c> (the default), <c>owned</c> or <c>draft</c>.
    /// </summary>
    private static TransitionValidation ParseValidation(JsonElement element, string transitionKey)
    {
        if (!element.TryGetProperty("validation", out var property) || property.ValueKind == JsonValueKind.Null)
        {
            return TransitionValidation.All;
        }

        if (property.ValueKind != JsonValueKind.String)
        {
            throw new WorkflowParseException($"Transition '{transitionKey}': 'validation' must be \"all\", \"owned\" or \"draft\".");
        }

        return property.GetString()?.Trim() switch
        {
            "all" => TransitionValidation.All,
            "owned" => TransitionValidation.Owned,
            "draft" => TransitionValidation.Draft,
            var other => throw new WorkflowParseException(
                $"Transition '{transitionKey}': validation '{other}' is not one of \"all\", \"owned\" or \"draft\".")
        };
    }

    private static string ToJsonValue(TransitionValidation validation) => validation switch
    {
        TransitionValidation.All => "all",
        TransitionValidation.Owned => "owned",
        TransitionValidation.Draft => "draft",
        _ => throw new ArgumentOutOfRangeException(nameof(validation), validation, null)
    };

    private static IReadOnlyList<string> ParseFromStates(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String when string.IsNullOrWhiteSpace(element.GetString()) => [],
            JsonValueKind.String => [GetRequiredTrimmedStringValue(element, "from")],
            JsonValueKind.Array => element
                .EnumerateArray()
                .Select(item => GetRequiredTrimmedStringValue(item, "from"))
                .ToList(),
            _ => throw new WorkflowParseException("Property 'from' must be a string or array of strings.")
        };
    }

    private static IReadOnlyList<string> ParseOptionalStringArray(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var arrayElement))
        {
            return [];
        }

        if (arrayElement.ValueKind != JsonValueKind.Array)
        {
            throw new WorkflowParseException($"Property '{propertyName}' must be an array.");
        }

        return arrayElement
            .EnumerateArray()
            .Select(item => GetRequiredTrimmedStringValue(item, propertyName))
            .ToList();
    }

    private static string GetRequiredTrimmedStringValue(JsonElement element, string propertyName)
    {
        if (element.ValueKind != JsonValueKind.String)
        {
            throw new WorkflowParseException($"Property '{propertyName}' entries must be strings.");
        }

        var value = element.GetString()?.Trim();
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new WorkflowParseException($"Property '{propertyName}' entries must not be empty.");
        }

        return value;
    }

    /// <summary>A key or a state named by key, trimmed; blank when absent, null or empty (the structural checks refuse it).</summary>
    private static string GetKeyOrBlank(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property) || property.ValueKind == JsonValueKind.Null)
        {
            return string.Empty;
        }

        if (property.ValueKind != JsonValueKind.String)
        {
            throw new WorkflowParseException($"Property '{propertyName}' must be a string.");
        }

        return property.GetString()?.Trim() ?? string.Empty;
    }

    private static void EnsureAllowedProperties(JsonElement element, IEnumerable<string> allowedProperties, string subject)
    {
        var allowed = allowedProperties.ToHashSet(StringComparer.Ordinal);

        foreach (var property in element.EnumerateObject())
        {
            if (!allowed.Contains(property.Name))
            {
                throw new WorkflowParseException($"Unknown property '{property.Name}' in {subject}.");
            }
        }
    }

    private static JsonElement GetRequiredProperty(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            throw new WorkflowParseException($"Required property '{propertyName}' is missing.");
        }

        return property;
    }

    private static JsonElement GetRequiredArray(JsonElement element, string propertyName, string errorMessage)
    {
        var property = GetRequiredProperty(element, propertyName);
        if (property.ValueKind != JsonValueKind.Array)
        {
            throw new WorkflowParseException(errorMessage);
        }

        return property;
    }

    private static string GetRequiredString(JsonElement element, string propertyName)
    {
        var property = GetRequiredProperty(element, propertyName);
        return GetRequiredTrimmedStringValue(property, propertyName);
    }

    private static bool GetBooleanOrDefault(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return false;
        }

        if (property.ValueKind != JsonValueKind.True && property.ValueKind != JsonValueKind.False)
        {
            throw new WorkflowParseException($"Property '{propertyName}' must be a boolean.");
        }

        return property.GetBoolean();
    }

    private static int GetRequiredInt(JsonElement element, string propertyName)
    {
        var property = GetRequiredProperty(element, propertyName);
        if (property.ValueKind != JsonValueKind.Number || !property.TryGetInt32(out var value))
        {
            throw new WorkflowParseException($"Property '{propertyName}' must be an integer.");
        }

        return value;
    }

    private static void EnsureObject(JsonElement element, string message)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw new WorkflowParseException(message);
        }
    }
}
