using Wombat.Domain.Activities.Schema;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Identity;

namespace Wombat.Domain.Activities;

/// <summary>
/// Which fields of an activity type name a person who may act on it, what that person must be, and the invariants a
/// type must meet before it can be published with them (T102).
/// </summary>
/// <remarks>
/// <para>
/// A <c>field:</c> actor rule makes whoever a data field names an actor on the activity: a transition's actor, the
/// writer of a state or section, a reader through the read gate, a row in their inbox. That value is authorization
/// input, so everything that asks "which fields are those?" — the self-nomination guard, the nominee gate, the read
/// gate, the publish check — walks the rules through this one class, so no two of them can disagree about the set.
/// </para>
/// <para>
/// A <b>nominee field</b> is every <c>user</c> field plus every field a <c>field:</c> rule names. The union, not either
/// half: a <c>user</c> field no rule names still lands a person on the record, and a pinned version whose rule names a
/// non-user field (refused at publish from T102 on, but a stored version may predate that) still grants rights.
/// </para>
/// </remarks>
public static class ActorFieldRules
{
    /// <summary>
    /// Every actor rule a type declares: transition actors, state <c>editable_by</c>, and section and field
    /// <c>editable_by</c>.
    /// </summary>
    public static IEnumerable<ActorRule> DeclaredActorRules(FormSchema schema, Workflow.Workflow workflow)
    {
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentNullException.ThrowIfNull(workflow);

        foreach (var transition in workflow.Transitions)
        {
            yield return transition.Actor;
        }

        foreach (var state in workflow.States)
        {
            if (state.EditableBy is not null)
            {
                yield return state.EditableBy;
            }
        }

        foreach (var section in schema.Sections)
        {
            if (section.EditableBy is not null)
            {
                yield return section.EditableBy;
            }

            foreach (var field in section.Fields)
            {
                if (field.EditableBy is not null)
                {
                    yield return field.EditableBy;
                }
            }
        }
    }

    /// <summary>
    /// Collects the names of every field a <c>field:</c> rule reads, anywhere in the rule tree.
    /// </summary>
    public static void CollectFieldNames(ActorRule? rule, ISet<string> into)
    {
        ArgumentNullException.ThrowIfNull(into);

        switch (rule)
        {
            case null:
                return;
            case FieldUserActorRule fieldUser:
                into.Add(fieldUser.Field);
                return;
            case CombinedActorRule combined:
                foreach (var child in combined.Rules)
                {
                    CollectFieldNames(child, into);
                }

                return;
        }
    }

    /// <summary>
    /// The fields some <c>field:</c> rule in the type reads.
    /// </summary>
    public static IReadOnlySet<string> ActorFieldNames(FormSchema schema, Workflow.Workflow workflow)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var rule in DeclaredActorRules(schema, workflow))
        {
            CollectFieldNames(rule, names);
        }

        return names;
    }

    /// <summary>
    /// Every nominee field, with the roles its nominee must hold — ALL of them, not any.
    /// </summary>
    /// <remarks>
    /// A key the schema declares more than once (refused at publish from T102 on, but possible in a stored version)
    /// requires every role any of its <c>user</c> declarations names, so the weaker declaration can never be the one
    /// that decides. A key named only by a <c>field:</c> rule requires <see cref="WombatRoles.Assessor" />, the role
    /// every such rule in the corpus means.
    /// </remarks>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> RequiredRolesByNomineeField(
        FormSchema schema,
        Workflow.Workflow workflow)
    {
        var result = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);

        foreach (var field in schema.Sections.SelectMany(section => section.Fields))
        {
            if (field.Type == FieldType.User && !result.ContainsKey(field.Key))
            {
                result[field.Key] = RequiredRolesForUserField(schema, field.Key);
            }
        }

        foreach (var name in ActorFieldNames(schema, workflow))
        {
            result.TryAdd(name, [WombatRoles.Assessor]);
        }

        return result;
    }

    /// <summary>
    /// <paramref name="dataJson" /> with every nominee field (<see cref="RequiredRolesByNomineeField" />) that names
    /// <paramref name="fromUserId" /> naming <paramref name="toUserId" /> instead, normalised; or null when no nominee field
    /// names <paramref name="fromUserId" />. (T276)
    /// </summary>
    /// <remarks>
    /// How an erasure moves a person's id out of the activities that name them as a nominee, through this one walker, so
    /// the set of fields it rewrites is the set every gate reads. Only a nominee field is rewritten: a value equal to the id
    /// in any other field (free text, say) is not an actor's id, and is left as written. The value is compared as the
    /// parsed string, never as raw JSON text.
    /// </remarks>
    public static string? RenameNominee(
        FormSchema schema,
        Workflow.Workflow workflow,
        string dataJson,
        string fromUserId,
        string toUserId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fromUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(toUserId);

        if (System.Text.Json.Nodes.JsonNode.Parse(dataJson) is not System.Text.Json.Nodes.JsonObject data)
        {
            return null;
        }

        var changed = false;
        foreach (var field in RequiredRolesByNomineeField(schema, workflow).Keys)
        {
            if (data[field] is System.Text.Json.Nodes.JsonValue value &&
                value.TryGetValue<string>(out var userId) &&
                string.Equals(userId, fromUserId, StringComparison.Ordinal))
            {
                data[field] = toUserId;
                changed = true;
            }
        }

        return changed ? JsonUtilities.Normalize(data.ToJsonString()) : null;
    }

    /// <summary>
    /// The roles a <c>user</c> field's nominee must hold. The picker asks this; so, through
    /// <see cref="RequiredRolesByNomineeField" />, does the server.
    /// </summary>
    public static IReadOnlyList<string> RequiredRolesForUserField(FormSchema schema, string fieldKey)
    {
        ArgumentNullException.ThrowIfNull(schema);

        var roles = schema.Sections
            .SelectMany(section => section.Fields)
            .Where(field => field.Type == FieldType.User && string.Equals(field.Key, fieldKey, StringComparison.Ordinal))
            .Select(field => field.NomineeRole ?? WombatRoles.Assessor)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray();

        return roles.Length == 0 ? [WombatRoles.Assessor] : roles;
    }

    /// <summary>
    /// Refuses a type whose nominee fields could not be judged unambiguously, naming every problem and its repair.
    /// </summary>
    /// <remarks>
    /// Checked at save and at publish rather than in the parser, so a stored version that predates the rule still
    /// parses and its in-flight activities still move. Refuses:
    /// <list type="bullet">
    ///   <item>a section or field key declared twice — DataJson, the writable set and the actor grammar all treat a key
    ///   as one field, so a second declaration can only disagree with the first;</item>
    ///   <item>a <c>field:</c> rule naming no field, or a field that is not a <c>user</c> field — such a field renders
    ///   as free text, so the rule's actor is whatever id someone types;</item>
    ///   <item>inline <c>options</c> or a <c>catalogue</c> on a <c>user</c> field — the people a user field offers
    ///   come from the directory, which is also what the server checks.</item>
    /// </list>
    /// <para>
    /// Each problem is one <see cref="RefusalPlace" /> (T398, flow 17, Q6, J2), so the builder words it at its row: a
    /// duplicate section key at the section; a duplicate field key at every field holding it; a user field's options at
    /// the field; a <c>field:</c> rule at the move that declares it (the Workflow tab), or, for a section's or a field's
    /// <c>editable_by</c>, at that section or field (the Form tab), and for a state's at the Workflow tab alone. The
    /// refusal's message is the problems' sentences joined, word for word as before.
    /// </para>
    /// </remarks>
    public static void EnsurePublishable(FormSchema schema, Workflow.Workflow workflow)
    {
        var places = PublishProblems(schema, workflow);
        if (places.Count > 0)
        {
            throw new SchemaParseException(string.Join(" ", places.Select(place => place.Sentence)), places);
        }
    }

    /// <summary>
    /// Every problem <see cref="EnsurePublishable" /> refuses, each at its place, one place a distinct sentence in the order
    /// the check finds them; empty when there is none (T398, Q6).
    /// </summary>
    public static IReadOnlyList<RefusalPlace> PublishProblems(FormSchema schema, Workflow.Workflow workflow)
    {
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentNullException.ThrowIfNull(workflow);

        var problems = new List<RefusalPlace>();

        foreach (var duplicate in schema.Sections
                     .GroupBy(section => section.Key, StringComparer.Ordinal)
                     .Where(group => group.Count() > 1))
        {
            problems.Add(new RefusalPlace(
                RefusalTab.Form,
                RefusalKind.DuplicateSectionKey,
                $"Section key '{duplicate.Key}' is used by {duplicate.Count()} sections; give each section its own key.")
            {
                SectionKey = duplicate.Key
            });
        }

        var fieldsByKey = schema.Sections
            .SelectMany(section => section.Fields.Select(field => (Section: section, Field: field)))
            .GroupBy(entry => entry.Field.Key, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.ToList(), StringComparer.Ordinal);

        foreach (var (key, entries) in fieldsByKey.Where(pair => pair.Value.Count > 1))
        {
            problems.Add(new RefusalPlace(
                RefusalTab.Form,
                RefusalKind.DuplicateFieldKey,
                $"Field key '{key}' is used by {entries.Count} fields ({string.Join(", ", entries.Select(entry => $"'{entry.Field.Label}' in '{entry.Section.Title}'"))}); " +
                "give each field its own key.")
            {
                // Every holder's row is a place (R3-C14, C15): one entry each, the same key; the first's section.
                SectionKey = entries[0].Section.Key,
                FieldKeys = entries.Select(entry => entry.Field.Key).ToList()
            });
        }

        foreach (var (location, fieldName, at) in FieldRuleLocations(schema, workflow))
        {
            if (!fieldsByKey.TryGetValue(fieldName, out var entries))
            {
                problems.Add(at(new RefusalPlace(
                    RefusalTab.Workflow,
                    RefusalKind.FieldRuleNamesNoField,
                    $"{location} names 'field:{fieldName}', but the form has no field '{fieldName}'; add a User field with that key on the Form tab.")
                {
                    NamedField = fieldName
                }));
            }
            else if (entries.Any(entry => entry.Field.Type != FieldType.User))
            {
                problems.Add(at(new RefusalPlace(
                    RefusalTab.Workflow,
                    RefusalKind.FieldRuleNotUserField,
                    $"{location} names 'field:{fieldName}', but '{fieldName}' is not a User field; a field: rule must name a User field.")
                {
                    NamedField = fieldName
                }));
            }
        }

        foreach (var section in schema.Sections)
        {
            foreach (var field in section.Fields.Where(field => field.Type == FieldType.User))
            {
                if (field.Options.Count > 0 || !string.IsNullOrWhiteSpace(field.CatalogueKey))
                {
                    problems.Add(new RefusalPlace(
                        RefusalTab.Form,
                        RefusalKind.UserFieldHasOptions,
                        $"User field '{field.Key}' declares its own options; the people it offers come from the directory, so remove them.")
                    {
                        SectionKey = section.Key,
                        FieldKeys = [field.Key]
                    });
                }
            }
        }

        // T418: who fills in a section or a field names only roles Wombat holds and scopes the matcher resolves, as the
        // builder's page checks before it sends; refused here too, so a command sent directly gets the same refusal.
        foreach (var section in schema.Sections)
        {
            var sectionKey = section.Key;
            AddUnknownActorNames(problems, $"Section '{section.Key}' editable_by", section.EditableBy,
                place => place with { SectionKey = sectionKey });
            foreach (var field in section.Fields)
            {
                var fieldKey = field.Key;
                AddUnknownActorNames(problems, $"Field '{field.Key}' editable_by", field.EditableBy,
                    place => place with { SectionKey = sectionKey, FieldKeys = [fieldKey] });
            }
        }

        // Flow 21 (T420, PROPOSED): T418's input writes a move's and a state's rule too, so the save refuses all four alike.
        foreach (var transition in workflow.Transitions)
        {
            var moveKey = transition.Key;
            AddUnknownActorNames(problems, $"Transition '{transition.Key}' actor", transition.Actor,
                place => place with { Tab = RefusalTab.Workflow, MoveKey = moveKey });
        }

        foreach (var state in workflow.States)
        {
            var stateKey = state.Key;
            AddUnknownActorNames(problems, $"State '{state.Key}' editable_by", state.EditableBy,
                place => place with { Tab = RefusalTab.Workflow, StateKey = stateKey });
        }

        AddConditionProblems(problems, schema, fieldsByKey);
        AddHiddenActorFieldProblems(problems, schema, workflow);

        // F2 (flow 21, T420; refusal 3): a move's Fields required names fields of the form.
        foreach (var transition in workflow.Transitions)
        {
            foreach (var required in transition.RequiresFields.Distinct(StringComparer.Ordinal).Where(key => !fieldsByKey.ContainsKey(key)))
            {
                problems.Add(new RefusalPlace(
                    RefusalTab.Workflow,
                    RefusalKind.RequiredFieldNamesNoField,
                    $"Fields required names '{required}', which is not a field of this form.")
                {
                    MoveKey = transition.Key,
                    NamedField = required
                });
            }
        }

        // One place a sentence, as the message has always said each problem once (a key declared twice with options
        // in both reads once). Flow 21's kinds word their owner in the page's prefix, not the sentence, so they are one
        // place a problem.
        return Distinct(problems);
    }

    /// <summary>
    /// The places with one a problem: T398's kinds one a sentence, flow 21's cross-check kinds (<see cref="PlacedKinds" />)
    /// one a sentence and place, since their sentences do not name the owner (the page's prefix does).
    /// </summary>
    private static readonly HashSet<RefusalKind> PlacedKinds =
    [
        RefusalKind.ShowIfNamesNoField, RefusalKind.ShowIfTestNotForType, RefusalKind.ShowIfEmptyGroup,
        RefusalKind.ShowIfReadsItself, RefusalKind.ShowIfCycle, RefusalKind.ShowIfHidesActorField, RefusalKind.RequiredFieldNamesNoField,
        RefusalKind.CreditLevelFieldNamesNoField, RefusalKind.CreditLevelFieldNotScale, RefusalKind.CreditAmountBelowOne,
        RefusalKind.CreditItemFieldNamesNoField
    ];

    internal static List<RefusalPlace> Distinct(IEnumerable<RefusalPlace> problems)
        => problems
            .GroupBy(place => PlacedKinds.Contains(place.Kind)
                ? $"{place.Kind}|{place.Sentence}|{place.Tab}|{place.SectionKey}|{string.Join(",", place.FieldKeys)}|{place.MoveKey}|" +
                  $"{place.StateKey}|{place.DirectiveNumber}|{place.ConditionNumber}|{place.RowNumber}"
                : place.Sentence, StringComparer.Ordinal)
            .Select(group => group.First())
            .ToList();

    /// <summary>
    /// T425 (review): a field a <c>field:</c> rule names (a move's actor, or a state's, a section's or a field's
    /// <c>editable_by</c>) decides who acts, so no condition may hide it: a save drops a hidden field's value
    /// (<see cref="ShowIf.DropHidden" />), and the activity would then wait on nobody. Refused at the field when its own
    /// condition could hide it, and at the section when the section's could, naming the field; each at the Shown part.
    /// </summary>
    private static void AddHiddenActorFieldProblems(List<RefusalPlace> problems, FormSchema schema, Workflow.Workflow workflow)
    {
        var actorFields = ActorFieldNames(schema, workflow);
        if (actorFields.Count == 0)
        {
            return;
        }

        foreach (var section in schema.Sections)
        {
            foreach (var field in section.Fields.Where(field => actorFields.Contains(field.Key)))
            {
                if (ShowIf.CanHide(field.ShowIf))
                {
                    problems.Add(new RefusalPlace(
                        RefusalTab.Form,
                        RefusalKind.ShowIfHidesActorField,
                        "It decides who acts on the activity (a field: rule names it), so no condition may hide it: a hidden " +
                        "field's value is removed when the activity is saved, and nobody could act. Choose Always.")
                    {
                        SectionKey = section.Key,
                        FieldKeys = [field.Key],
                        NamedField = field.Key
                    });
                }

                if (ShowIf.CanHide(section.ShowIf))
                {
                    var label = string.IsNullOrWhiteSpace(field.Label) ? field.Key : field.Label.Trim();
                    problems.Add(new RefusalPlace(
                        RefusalTab.Form,
                        RefusalKind.ShowIfHidesActorField,
                        $"Its condition could hide {label}, which decides who acts on the activity (a field: rule names it): a " +
                        $"hidden field's value is removed when the activity is saved, and nobody could act. Choose Always, or " +
                        $"move {label} to a section that is always shown.")
                    {
                        SectionKey = section.Key,
                        NamedField = field.Key
                    });
                }
            }
        }
    }

    /// <summary>
    /// F2 (flow 21, T420; refusals 1 and 2, S14): every condition names a field of the form, asks a test its type takes
    /// (<see cref="ShowIf.OperatorsFor" />), and does not read its own field; no fields' conditions read each other in a
    /// circle. Each at its section or field, with the condition's number.
    /// </summary>
    private static void AddConditionProblems(
        List<RefusalPlace> problems,
        FormSchema schema,
        IReadOnlyDictionary<string, List<(FormSection Section, FormField Field)>> fieldsByKey)
    {
        foreach (var section in schema.Sections)
        {
            AddLeafProblems(problems, section.ShowIf, section, null, fieldsByKey);
            foreach (var field in section.Fields)
            {
                AddLeafProblems(problems, field.ShowIf, section, field, fieldsByKey);
            }
        }

        // A cycle across fields' conditions, each circle once, at its first owner in the form's order.
        var reads = schema.Sections
            .SelectMany(section => section.Fields)
            .GroupBy(field => field.Key, StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => ShowIf.FieldsRead(group.First().ShowIf).Where(key => key != group.Key && fieldsByKey.ContainsKey(key)).ToList(),
                StringComparer.Ordinal);

        bool Reaches(string from, string to)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal) { from };
            var frontier = new Queue<string>([from]);
            while (frontier.Count > 0)
            {
                foreach (var next in reads.GetValueOrDefault(frontier.Dequeue()) ?? [])
                {
                    if (next == to)
                    {
                        return true;
                    }

                    if (seen.Add(next))
                    {
                        frontier.Enqueue(next);
                    }
                }
            }

            return false;
        }

        var inReportedCircle = new HashSet<string>(StringComparer.Ordinal);
        foreach (var section in schema.Sections)
        {
            foreach (var field in section.Fields.Where(field => !inReportedCircle.Contains(field.Key)))
            {
                var other = reads.GetValueOrDefault(field.Key)?.FirstOrDefault(key => Reaches(key, field.Key));
                if (other is null)
                {
                    continue;
                }

                var label = field.Label;
                var otherLabel = fieldsByKey[other][0].Field.Label;
                var direct = reads.GetValueOrDefault(other)?.Contains(field.Key) == true;
                problems.Add(new RefusalPlace(
                    RefusalTab.Form,
                    RefusalKind.ShowIfCycle,
                    direct
                        ? $"Its condition reads {otherLabel}, and {otherLabel}'s condition reads {label}. A condition cannot depend on itself: remove one of them."
                        : $"Its condition reads {otherLabel}, whose condition leads back to {label}. A condition cannot depend on itself: remove one of them.")
                {
                    SectionKey = section.Key,
                    FieldKeys = [field.Key],
                    NamedField = other
                });

                foreach (var member in reads.Keys.Where(key => Reaches(field.Key, key) && Reaches(key, field.Key)))
                {
                    inReportedCircle.Add(member);
                }

                inReportedCircle.Add(field.Key);
            }
        }
    }

    private static void AddLeafProblems(
        List<RefusalPlace> problems,
        VisibilityRule? rule,
        FormSection section,
        FormField? owner,
        IReadOnlyDictionary<string, List<(FormSection Section, FormField Field)>> fieldsByKey)
    {
        IReadOnlyList<string> ownerKeys = owner is null ? [] : [owner.Key];
        foreach (var (leaf, number) in ShowIf.Leaves(rule))
        {
            RefusalPlace At(RefusalKind kind, string sentence) => new(RefusalTab.Form, kind, sentence)
            {
                SectionKey = section.Key,
                FieldKeys = ownerKeys,
                NamedField = leaf.Field,
                ConditionNumber = number
            };

            if (owner is not null && string.Equals(leaf.Field, owner.Key, StringComparison.Ordinal))
            {
                problems.Add(At(RefusalKind.ShowIfReadsItself, ShowIfReadsItself));
                continue;
            }

            // The § 0 review: a section's condition reading one of its own fields reads a field hidden with it, so on a
            // new activity the section could never open. Refused as reading itself, at the section.
            if (owner is null && section.Fields.FirstOrDefault(field => string.Equals(field.Key, leaf.Field, StringComparison.Ordinal)) is { } inside)
            {
                problems.Add(At(RefusalKind.ShowIfReadsItself, SectionReadsItsOwnField(inside.Label)));
                continue;
            }

            if (!fieldsByKey.TryGetValue(leaf.Field, out var named))
            {
                problems.Add(At(RefusalKind.ShowIfNamesNoField, $"Its condition names '{leaf.Field}', which is not a field of this form."));
                continue;
            }

            var target = named[0].Field;
            if (!ShowIf.OperatorsFor(target.Type).Contains(leaf.Operator))
            {
                problems.Add(At(RefusalKind.ShowIfTestNotForType, TestNotForType(leaf, target)) with
                {
                    UnknownOperator = ShowIf.OperatorName(leaf.Operator)
                });
            }
            else if (target.Type == FieldType.Checkbox &&
                     leaf.Operator is VisibilityOperator.EqualTo or VisibilityOperator.NotEqualTo &&
                     !ShowIf.CheckboxValues.Contains(leaf.Value ?? string.Empty, StringComparer.Ordinal))
            {
                problems.Add(At(RefusalKind.ShowIfTestNotForType,
                    $"Its condition asks whether {target.Label} is {leaf.Value}, but {target.Label} is a Checkbox: it is true (ticked) or false (unticked).") with
                {
                    UnknownOperator = ShowIf.OperatorName(leaf.Operator)
                });
            }
        }
    }

    /// <summary>A section's condition reading a field of that section, which is hidden with it (the § 0 review, NEW).</summary>
    public static string SectionReadsItsOwnField(string label)
        => $"Its condition reads {label}, a field of this section, which is hidden with it, so the section would never open. Choose a field of another section.";

    /// <summary>A field's condition reading its own value (S14, A4).</summary>
    public const string ShowIfReadsItself = "Its condition reads its own value. Choose another field.";

    /// <summary>
    /// Refusal 2's sentence (R3-A17): a numeric test on a field that holds no number, in the board's words; any other test
    /// a type does not take (NEW: an "is" on a field a condition can only ask is filled in).
    /// </summary>
    private static string TestNotForType(VisibilityCondition leaf, FormField target)
    {
        var type = FieldTypeLabels.For(target.Type);
        return leaf.Operator switch
        {
            VisibilityOperator.GreaterThan or VisibilityOperator.LessThan =>
                $"Its condition asks whether {target.Label} is {(leaf.Operator == VisibilityOperator.GreaterThan ? "more" : "less")} than {leaf.Value}, " +
                $"but {target.Label} is a {type} field. 'Is more than' and 'is less than' compare numbers.",
            _ =>
                $"Its condition asks whether {target.Label} {(leaf.Operator == VisibilityOperator.EqualTo ? "is" : "is not")} {leaf.Value}, " +
                $"but {target.Label} is a {type} field. A condition can only ask whether it is filled in."
        };
    }

    private static void AddUnknownActorNames(
        List<RefusalPlace> problems,
        string location,
        ActorRule? rule,
        Func<RefusalPlace, RefusalPlace> at)
    {
        if (ActorRuleNames.UnknownRole(rule) is { } role)
        {
            problems.Add(at(new RefusalPlace(
                RefusalTab.Form,
                RefusalKind.UnknownActorName,
                $"{location} names the role '{role}', which Wombat does not hold.")
            {
                UnknownRole = role
            }));
        }

        if (ActorRuleNames.UnknownScope(rule) is { } scope)
        {
            problems.Add(at(new RefusalPlace(
                RefusalTab.Form,
                RefusalKind.UnknownActorName,
                $"{location} names the scope '{scope}', which Wombat does not resolve; use " +
                $"{string.Join(", ", ActorRuleNames.Scopes.Take(4))}.")
            {
                UnknownScope = scope
            }));
        }
    }

    /// <summary>
    /// Every <c>field:</c> rule's field, with the words the refusal opens with and where the rule is declared: a move's
    /// at that move (Workflow), a state's at the Workflow tab, a section's or a field's at that row (Form).
    /// </summary>
    private static IEnumerable<(string Location, string FieldName, Func<RefusalPlace, RefusalPlace> At)> FieldRuleLocations(
        FormSchema schema,
        Workflow.Workflow workflow)
    {
        foreach (var transition in workflow.Transitions)
        {
            foreach (var name in FieldNamesOf(transition.Actor))
            {
                var moveKey = transition.Key;
                yield return ($"Transition '{transition.Key}' actor", name, place => place with { MoveKey = moveKey });
            }
        }

        foreach (var state in workflow.States)
        {
            var stateKey = state.Key;
            foreach (var name in FieldNamesOf(state.EditableBy))
            {
                // Flow 21 (T420): at the state, whose editor now holds the rule.
                yield return ($"State '{state.Key}' editable_by", name, place => place with { StateKey = stateKey });
            }
        }

        foreach (var section in schema.Sections)
        {
            var sectionKey = section.Key;
            foreach (var name in FieldNamesOf(section.EditableBy))
            {
                yield return ($"Section '{section.Key}' editable_by", name,
                    place => place with { Tab = RefusalTab.Form, SectionKey = sectionKey });
            }

            foreach (var field in section.Fields)
            {
                var fieldKey = field.Key;
                foreach (var name in FieldNamesOf(field.EditableBy))
                {
                    yield return ($"Field '{field.Key}' editable_by", name,
                        place => place with { Tab = RefusalTab.Form, SectionKey = sectionKey, FieldKeys = [fieldKey] });
                }
            }
        }
    }

    /// <summary>The fields a rule's <c>field:</c> parts name, by key, in ordinal order, each once.</summary>
    public static IEnumerable<string> FieldNamesOf(ActorRule? rule)
    {
        var names = new SortedSet<string>(StringComparer.Ordinal);
        CollectFieldNames(rule, names);
        return names;
    }
}
