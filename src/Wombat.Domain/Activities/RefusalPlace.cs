namespace Wombat.Domain.Activities;

/// <summary>
/// The builder's tab a refusal belongs to (T398, flow 17, Q6, J2): a schema problem Form's, a workflow problem
/// Workflow's, a credit problem Credit's, a Details refusal Details'. <c>EvidenceEpa</c>'s agreement check is Credit's;
/// <c>ActorFieldRules</c>' <c>field:</c> rule Workflow's, its duplicate keys and a user field's options Form's.
/// </summary>
public enum RefusalTab
{
    Details,
    Form,
    Workflow,
    Credit
}

/// <summary>
/// What kind of problem a <see cref="RefusalPlace" /> is, so the builder can word it at its place (T398, flow 17, Q6,
/// R3-0-spec-4 § 9). <see cref="Other" /> is worded by its <see cref="RefusalPlace.Sentence" /> alone, in the summary;
/// a kind the page does not word falls back to that too.
/// </summary>
public enum RefusalKind
{
    /// <summary>Anything else: the summary line alone.</summary>
    Other,

    /// <summary>A payload that is not JSON at all; <see cref="RefusalPlace.JsonLine" /> where the reader gave one.</summary>
    MalformedJson,

    /// <summary>Two sections share a key; <see cref="RefusalPlace.SectionKey" /> the key.</summary>
    DuplicateSectionKey,

    /// <summary>
    /// Two or more fields share a key; <see cref="RefusalPlace.FieldKeys" /> every holder's key (one entry each, the same
    /// key) and <see cref="RefusalPlace.SectionKey" /> the section of the first.
    /// </summary>
    DuplicateFieldKey,

    /// <summary>A section with no fields; <see cref="RefusalPlace.SectionKey" /> the section.</summary>
    EmptySection,

    /// <summary>A <c>field:</c> actor rule names no field of the form; <see cref="RefusalPlace.MoveKey" />, <see cref="RefusalPlace.NamedField" />.</summary>
    FieldRuleNamesNoField,

    /// <summary>A <c>field:</c> actor rule names a field that is not a User field; <see cref="RefusalPlace.MoveKey" />, <see cref="RefusalPlace.NamedField" />.</summary>
    FieldRuleNotUserField,

    /// <summary>A User field declares options; <see cref="RefusalPlace.FieldKeys" /> the field.</summary>
    UserFieldHasOptions,

    /// <summary>
    /// A credit directive reads its EPA from a field other than the form's EPA field; <see cref="RefusalPlace.DirectiveNumber" />,
    /// <see cref="RefusalPlace.NamedField" /> (what it reads), <see cref="RefusalPlace.ExpectedField" /> (what it should).
    /// </summary>
    CreditEpaFieldDisagrees,

    /// <summary>
    /// An actor rule names a role Wombat does not hold or a scope it does not resolve (T418), with
    /// <see cref="RefusalPlace.UnknownRole" /> or <see cref="RefusalPlace.UnknownScope" />: a section's or a field's
    /// <c>editable_by</c> on the Form tab (<see cref="RefusalPlace.SectionKey" />, <see cref="RefusalPlace.FieldKeys" />,
    /// empty for the section's own rule); a move's actor (<see cref="RefusalPlace.MoveKey" />) or a state's
    /// <c>editable_by</c> (<see cref="RefusalPlace.StateKey" />) on the Workflow tab (flow 21, T420, PROPOSED).
    /// </summary>
    UnknownActorName,

    /// <summary>
    /// A section's or a field's <c>show_if</c> is refused (T421): an operator outside the set, or a value it cannot take;
    /// <see cref="RefusalPlace.SectionKey" />, <see cref="RefusalPlace.FieldKeys" /> (empty for the section's own), and
    /// <see cref="RefusalPlace.UnknownOperator" /> when the operator is the problem.
    /// </summary>
    InvalidShowIf,

    // ---- flow 21 (T420): F2's cross-checks and the workflow parser's refusals ----

    /// <summary>
    /// A condition names no field of the form (refusal 1, R3-A16); <see cref="RefusalPlace.SectionKey" />,
    /// <see cref="RefusalPlace.FieldKeys" /> (the owner; empty for a section's own), <see cref="RefusalPlace.NamedField" />,
    /// <see cref="RefusalPlace.ConditionNumber" />.
    /// </summary>
    ShowIfNamesNoField,

    /// <summary>
    /// A condition asks a test its field's type does not take (<c>ShowIf.OperatorsFor</c>; refusal 2, R3-A17); as
    /// <see cref="ShowIfNamesNoField" />, with <see cref="RefusalPlace.UnknownOperator" /> the operator's JSON name.
    /// </summary>
    ShowIfTestNotForType,

    /// <summary>A condition holds an empty group (S14, A4); <see cref="RefusalPlace.SectionKey" />, <see cref="RefusalPlace.FieldKeys" />.</summary>
    ShowIfEmptyGroup,

    /// <summary>
    /// A field's condition reads its own value (S14, A4); <see cref="RefusalPlace.SectionKey" />,
    /// <see cref="RefusalPlace.FieldKeys" />, <see cref="RefusalPlace.ConditionNumber" />.
    /// </summary>
    ShowIfReadsItself,

    /// <summary>
    /// Fields' conditions read each other in a circle (S14, A4); <see cref="RefusalPlace.SectionKey" />,
    /// <see cref="RefusalPlace.FieldKeys" /> (the first owner), <see cref="RefusalPlace.NamedField" /> (the field it reads).
    /// </summary>
    ShowIfCycle,

    /// <summary>
    /// A condition could hide a field a <c>field:</c> rule names (T425 review): the field's own (<see cref="RefusalPlace.SectionKey" />,
    /// <see cref="RefusalPlace.FieldKeys" />) or its section's (<see cref="RefusalPlace.SectionKey" /> alone);
    /// <see cref="RefusalPlace.NamedField" /> is the field. Placed at the owner's Shown part.
    /// </summary>
    ShowIfHidesActorField,

    /// <summary>A move's <c>requires_fields</c> names no field (refusal 3, R3-D12); <see cref="RefusalPlace.MoveKey" />, <see cref="RefusalPlace.NamedField" />.</summary>
    RequiredFieldNamesNoField,

    /// <summary>A move leaves a state the workflow does not declare (refusal 4); <see cref="RefusalPlace.MoveKey" />, <see cref="RefusalPlace.StateKey" />.</summary>
    MoveFromUndeclaredState,

    /// <summary>A move goes to a state the workflow does not declare (refusal 4, R3-D10); <see cref="RefusalPlace.MoveKey" />, <see cref="RefusalPlace.StateKey" />.</summary>
    MoveToUndeclaredState,

    /// <summary>No move reaches a state from the start (refusal 5, R3-D11, N3: one place a state); <see cref="RefusalPlace.StateKey" />.</summary>
    UnreachableState,

    /// <summary>A move leaves a final state (T14, refusal 10, R3-D21); <see cref="RefusalPlace.MoveKey" />, <see cref="RefusalPlace.StateKey" /> (the final state).</summary>
    MoveFromFinalState,

    /// <summary>Two or more states share a key (A3); <see cref="RefusalPlace.StateKey" />, every holder by the key.</summary>
    DuplicateStateKey,

    /// <summary>Two or more moves share a key (A3, R3-D22); <see cref="RefusalPlace.MoveKey" />, every holder by the key.</summary>
    DuplicateMoveKey,

    /// <summary>A state with no key (S8); <see cref="RefusalPlace.RowNumber" />.</summary>
    BlankStateKey,

    /// <summary>A move with no key (S8); <see cref="RefusalPlace.RowNumber" />.</summary>
    BlankMoveKey,

    /// <summary>A move with no From (S8); <see cref="RefusalPlace.MoveKey" />.</summary>
    MoveLeavesNoState,

    /// <summary>A move with no To (S8); <see cref="RefusalPlace.MoveKey" />.</summary>
    MoveGoesNowhere,

    /// <summary>The start state is not declared; <see cref="RefusalPlace.StateKey" />, the start as written.</summary>
    StartStateUndeclared,

    /// <summary>
    /// A credit rule's <c>minimum_level_field</c> names no field of the form (refusal 7);
    /// <see cref="RefusalPlace.DirectiveNumber" />, <see cref="RefusalPlace.NamedField" />.
    /// </summary>
    CreditLevelFieldNamesNoField,

    /// <summary>
    /// A credit rule's <c>minimum_level_field</c> names a field that is not a Scale field (refusal 7, R3-E08);
    /// <see cref="RefusalPlace.DirectiveNumber" />, <see cref="RefusalPlace.NamedField" />.
    /// </summary>
    CreditLevelFieldNotScale,

    /// <summary>A credit rule's amount is below 1 (S6); <see cref="RefusalPlace.DirectiveNumber" />.</summary>
    CreditAmountBelowOne,

    /// <summary>
    /// A credit rule's <c>curriculum_item_field</c> names no field of the form (F2);
    /// <see cref="RefusalPlace.DirectiveNumber" />, <see cref="RefusalPlace.NamedField" />.
    /// </summary>
    CreditItemFieldNamesNoField
}

/// <summary>
/// Where in the builder one refusal of a draft belongs, and its sentence (T398, flow 17, Q6, J2, S2): the builder's
/// summary prints <see cref="Sentence" /> after the page's prefix ("Form:", "Workflow, move Cancel:"), word for word, and
/// words the problem again at its place by <see cref="Kind" /> and the members that kind sets. A member the kind does
/// not use is left at its default.
/// </summary>
/// <param name="Tab">The tab the place is on.</param>
/// <param name="Kind">What kind of problem it is.</param>
/// <param name="Sentence">The built sentence: what the parser or cross-check says, as its exception's message says it.</param>
public sealed record RefusalPlace(RefusalTab Tab, RefusalKind Kind, string Sentence)
{
    /// <summary>The section the place is in, by key; null when the place is in none.</summary>
    public string? SectionKey { get; init; }

    /// <summary>The fields at the place, by key: every holder of a duplicate key, or the one field. Empty by default.</summary>
    public IReadOnlyList<string> FieldKeys { get; init; } = [];

    /// <summary>The workflow move at the place, by key; null when the place is no move.</summary>
    public string? MoveKey { get; init; }

    /// <summary>
    /// The credit directive at the place, counted from 1: the builder's "Rule ‹n›", and its summary's prefix "Credit, rule
    /// ‹n›:" (T13, flow 21; S4's "Credit:" before it).
    /// </summary>
    public int? DirectiveNumber { get; init; }

    /// <summary>The workflow state at the place, by key as written (flow 21, T420); null when the place is no state.</summary>
    public string? StateKey { get; init; }

    /// <summary>
    /// The row of a state or a move with no key, counted from 1 in the JSON's order (S8); null for any other place.
    /// </summary>
    public int? RowNumber { get; init; }

    /// <summary>
    /// The condition at the place, as <c>ShowIf.Leaves</c> numbers it ("Condition 2"); 0 for a condition deeper than the
    /// builder's rows, placed at the kept rule's box; null when the place is no condition.
    /// </summary>
    public int? ConditionNumber { get; init; }

    /// <summary>The field a rule names, by key, as written.</summary>
    public string? NamedField { get; init; }

    /// <summary>The field the rule should name, by key.</summary>
    public string? ExpectedField { get; init; }

    /// <summary>The role a rule names that Wombat does not hold (<see cref="RefusalKind.UnknownActorName" />).</summary>
    public string? UnknownRole { get; init; }

    /// <summary>The scope a rule names that Wombat does not resolve (<see cref="RefusalKind.UnknownActorName" />).</summary>
    public string? UnknownScope { get; init; }

    /// <summary>The <c>show_if</c> operator Wombat does not know, as written (<see cref="RefusalKind.InvalidShowIf" />).</summary>
    public string? UnknownOperator { get; init; }

    /// <summary>The line of the JSON the reader stopped at, counted from 1; null when it gave none.</summary>
    public long? JsonLine { get; init; }
}

/// <summary>
/// A refusal of a draft that says where each of its problems is (T398, flow 17, Q6): the three parse exceptions, and
/// <see cref="ActivityTypeDraftRefusedException" />. <see cref="Places" /> is never empty: a refusal with no place of
/// its own carries one of its tab, <see cref="RefusalKind.Other" />, its message as the sentence.
/// </summary>
public interface IActivityTypeRefusal
{
    IReadOnlyList<RefusalPlace> Places { get; }
}
