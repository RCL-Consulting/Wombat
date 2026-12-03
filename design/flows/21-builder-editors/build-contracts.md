# T420 build contracts (flow 21, the builder's editors)

The names two or more lanes share, and the files each lane may touch. § 0 writes every § 0 name on `t420` before any
lane is cut; a lane uses them as written and never edits a § 0 file. Where § 0 has to depart from a name here (a board's
id it reads differently, a type the compiler will not take), `build-s0-notes.md` says so **and wins**. Paths: `D/` is
`src/Wombat.Domain/Activities/`, `A/` is `src/Wombat.Application/Features/Activities/`, `W/` is
`src/Wombat.Web/Components/Pages/Admin/ActivityTypes/`, `ATE` is `W/ActivityTypeEdit.razor(.cs)`, `TD/`, `TW/` are
`tests/Wombat.Domain.Tests/`, `tests/Wombat.Web.Tests/`. The plan is `build-plan.md` beside this file.

## § 0: on `t420` before any lane is cut (one Opus agent; two Sonnet reviews)

### § 0.1 The show_if shape (Domain, `D/Schema/`)

- `VisibilityRule`: `public abstract record VisibilityRule`. Its two shapes:
  - `VisibilityCondition(string Field, VisibilityOperator Operator, string? Value) : VisibilityRule`: unchanged
    parameters (T421's leaf), so `new VisibilityCondition(…)` in tests still compiles.
  - `VisibilityGroup(VisibilityJoin Join, IReadOnlyList<VisibilityRule> Rules) : VisibilityRule`, overriding `Equals`
    and `GetHashCode` by `Join` and `Rules.SequenceEqual` (value equality: `SystemManagedWording` compares by record).
  - `public enum VisibilityJoin { AllOf, AnyOf }`; JSON names `all_of`, `any_of` (`ShowIf.JoinName`, `TryParseJoin`).
- `FormSection.ShowIf` and `FormField.ShowIf` are `VisibilityRule?` (positions unchanged).
- `ShowIf` (static, extended; T421's members kept):
  - `const int MaxDepth = 3`; `int Depth(VisibilityRule? rule)` (none 0, a leaf 1, a group 1 + its deepest child): the
    parser's bound, the read's and the editor's cut-off (an editor shows depth ≤ 2 as rows: a leaf, or one group of leaves).
  - `VisibilityRule Group(VisibilityJoin join, IReadOnlyList<VisibilityRule> rules)`: one child returns the child; zero
    throws (callers refuse first).
  - `bool Holds(VisibilityRule?, JsonElement)`, `bool Holds(VisibilityRule?, JsonObject)`; `IReadOnlyList<string>
    FieldsRead(VisibilityRule?)` (the leaves' fields, distinct, in order); `bool CanHide(VisibilityRule?)`;
    `IEnumerable<(VisibilityCondition Leaf, int Number)> Leaves(VisibilityRule?)` (a bare leaf is 1; a one-level
    group's children 1…n; a deeper leaf `Number` 0).
  - `IReadOnlyList<VisibilityOperator> OperatorsFor(FieldType type)`: all six for Number, Scale, Likert, Rating;
    `EqualTo`, `NotEqualTo`, `IsSet`, `IsNotSet` for Text, LongText, Date, Choice, MultiChoice, Epa; `IsSet`,
    `IsNotSet` for User, ProcedureRef, File, Signature, DateTime, Checkbox, Markdown. **The server refuses outside it**
    (refusal 2) and lane A's Test list offers exactly it.
  - `VisibilityRule RenameFields(VisibilityRule rule, Func<string, string> rename)`: the same shape, each leaf's field
    mapped (lane D's renumbering, lane A's nothing).
- `FormSchemaParser`: `ParseOptionalVisibilityRule(element, "show_if", ownerKey)` and `WriteVisibilityRule(writer,
  "show_if", rule)` replace the condition pair; allowed properties `field, operator, value` for a leaf, exactly one of
  `all_of`, `any_of` (an array) for a group. Refusals (each a `SchemaParseException` with its place, § 0.2): a node with
  both shapes or both joins, an empty group (`ShowIfEmptyGroup`), a depth past `MaxDepth` (`InvalidShowIf`, words in
  § 0.8).

### § 0.2 Refusal kinds and places (`D/RefusalPlace.cs`)

`RefusalPlace` gains three members (each default null):

| Member | Type | Set by |
|---|---|---|
| `StateKey` | `string?` | a state's refusal; a move's "leaves a final state" (the state) |
| `RowNumber` | `int?` | a blank key: the state's or move's row, counted from 1 in the JSON's order |
| `ConditionNumber` | `int?` | a condition's leaf (`ShowIf.Leaves`' number; 0 for a leaf deeper than the editor shows, placed at the kept rule's box) |

`RefusalKind` gains, after `InvalidShowIf` (existing members unchanged, `UnknownActorName` widened as below):

| Kind | Tab | Members set | Refusal (boards) |
|---|---|---|---|
| `ShowIfNamesNoField` | Form | `SectionKey`, `FieldKeys` (the owner; empty for a section's own), `NamedField`, `ConditionNumber` | 1 (R3-A16) |
| `ShowIfTestNotForType` | Form | as above, `UnknownOperator` (the operator's JSON name) | 2 (R3-A17) |
| `ShowIfEmptyGroup` | Form | `SectionKey`, `FieldKeys` | A4 |
| `ShowIfReadsItself` | Form | `SectionKey`, `FieldKeys`, `ConditionNumber` | A4 |
| `ShowIfCycle` | Form | `SectionKey`, `FieldKeys` (the first owner), `NamedField` (the other) | A4 |
| `RequiredFieldNamesNoField` | Workflow | `MoveKey`, `NamedField` | 3 (R3-D12) |
| `MoveFromUndeclaredState`, `MoveToUndeclaredState` | Workflow | `MoveKey`, `StateKey` | 4 (R3-D10) |
| `UnreachableState` | Workflow | `StateKey` (one place a state, N3) | 5 (R3-D11) |
| `MoveFromFinalState` | Workflow | `MoveKey`, `StateKey` | 10, T14 (R3-D21) |
| `DuplicateStateKey`, `DuplicateMoveKey` | Workflow | `StateKey` or `MoveKey` (every holder one place, as `DuplicateFieldKey`) | A3 (R3-D22) |
| `BlankStateKey`, `BlankMoveKey` | Workflow | `RowNumber` | S8 |
| `MoveLeavesNoState`, `MoveGoesNowhere` | Workflow | `MoveKey` | S8 |
| `StartStateUndeclared` | Workflow | `StateKey` (the start as written) | the start select |
| `CreditLevelFieldNamesNoField`, `CreditLevelFieldNotScale` | Credit | `DirectiveNumber`, `NamedField` | 7 (R3-E08) |
| `CreditAmountBelowOne` | Credit | `DirectiveNumber` | S6 |
| `CreditItemFieldNamesNoField` | Credit | `DirectiveNumber`, `NamedField` | F2 (a kept card) |

- `UnknownActorName` now also carries `MoveKey` (a move's actor) or `StateKey` (a state's `editable_by`), `Tab =
  Workflow` for those (PROPOSED, `build-plan.md` § 4 item 2).
- `RefusalPlace.DirectiveNumber`'s comment is rewritten for T13 ("Credit, rule ‹n›:"); `EvidenceEpa`'s too (N2).
- Where each is found: the Form kinds in `ActorFieldRules.PublishProblems` (refusals 1, 2, self, cycle) and the parser
  (empty group, depth); the Workflow kinds in `WorkflowParser.ParseWorkflow`, **collected into one
  `WorkflowParseException(message, places)`**, and `RequiredFieldNamesNoField` and the widened `UnknownActorName` in
  `ActorFieldRules.PublishProblems`; the Credit kinds in `EvidenceEpa.CreditProblems`. Every sentence (`Sentence`) is
  § 0.8's; nothing else words them.

### § 0.3 The workflow's writers (`D/Workflow/`)

- `public enum StateWriterKind { Final, NoMoveLeaves, Rule, Usual }`; `public sealed record StateWriters(StateWriterKind
  Kind, ActorRule? Rule)`; `Workflow.WritersIn(string stateKey)`: Final when terminal; NoMoveLeaves when no move's From
  holds it; Rule when it has `editable_by`; else Usual. `FieldPermissionEvaluator.IsStateWritable` is not changed; a test
  holds the two in agreement on every seed.
- `A/Dtos/ActivityDtos.cs`: `ActivityTypeStateReadDto` gains `public string WhoMayWrite { get; init; } = ""`, filled by
  `ActivityTypeReadout.Workflow` from `WritersIn` ("Nobody: it is final.", "Nobody: no move leaves it.", the rule's
  `ActorRuleWords`, "The registrar, or whoever filed it (the usual).").

### § 0.4 The models over the JSON (Web, `W/`)

| Type | Members every lane may read | Owner of edits |
|---|---|---|
| `BuilderConditionModel` (in `BuilderModels.cs`) | `bool OnlyWhen`; `VisibilityJoin Join`; `List<BuilderConditionRow> Rows`; `string? KeptJson` (a rule deeper than `Rows` can hold, its canonical JSON, written back verbatim); `bool KeptReplaced`; `static From(VisibilityRule?)`; `VisibilityRule? ToRule(string ownerKey)` (Always or no rows: null; one row: a leaf; `ShowIf.Group` otherwise; `KeptJson` unchanged unless replaced) | lane A (`BuilderConditionModel.Edits.cs`) |
| `BuilderConditionRow` | `string? Field`, `string? Test` (the operator's JSON name), `string? Value` | lane A |
| `BuilderSectionModel.Condition`, `BuilderFieldModel.Condition` | replace `ShowIfField/Operator/Value` | § 0 |
| `BuilderWorkflowModel` | `int Version`; `string StartKey`; `List<BuilderStateModel> States`; `List<BuilderMoveModel> Moves`; `static Parse(string json)`; `string? TryToJson()` (through `WorkflowParser.Serialize`; null while a Who text does not parse); `IReadOnlyList<BuilderPageProblem> ProblemsBeforeSend()` | lane C (`BuilderWorkflowModel.Edits.cs`) |
| `BuilderStateModel` | `string Key`, `string Label`, `bool Final`, `string? WhoText`, `string? WhoClearedByFinal` (S5's restore) | lane C |
| `BuilderMoveModel` | `string Key`, `List<string> From`, `string? To`, `string? WhoText`, `bool NoteRequired`, `List<string> FieldsRequired`, `TransitionValidation Checks` | lane C |
| `BuilderCreditModel` | `List<BuilderCreditRuleModel> Rules`; `static Parse(string json)`; `string? TryToJson()` (through `CreditRulesParser.Serialize`); `ProblemsBeforeSend()` | lane B (`BuilderCreditModel.Edits.cs`) |
| `BuilderCreditRuleModel` | `string AmountText`, `string? EpaField`, `string? LevelField`, `CreditDirective? Kept` (non-null: the editor cannot show it; written back as parsed), `bool IsKept => Kept is not null` | lane B |
| `BuilderPageProblem` | `record (string InputId, string PlaceName, string Message)`: a refusal found before sending, in the summary as `BuilderRefusal.AddEditableBy` lines are | § 0 |
| `BuilderFieldReferences` | `static IReadOnlyList<BuilderFieldReference> Naming(IReadOnlyCollection<string> fieldKeys, BuilderSchemaModel schema, BuilderWorkflowModel? workflow, BuilderCreditModel? credit)`; `record BuilderFieldReference(string FieldKey, BuilderReferenceKind Kind, string PlaceWords)`; `enum BuilderReferenceKind { Condition, MoveFieldsRequired, MoveWho, StateWho, SectionOrFieldWho, CreditLevelFrom, FormSetting }`; `PlaceWords` as Q15's ("move Submit's Fields required", "the condition on ‹label›", "who makes move ‹label›", "who fills in ‹section or field› ‹label›", "who may write the form in state ‹label›", "credit rule ‹n›'s Level from") | § 0 (lane D reads it for Repeat) |

The page holds the models (`ActivityTypeEdit.Models.cs`, § 0): `_workflowModel`, `_creditModel` (null while their JSON
does not parse into one; then the JSON is the source), `_workflowJsonOpen`, `_creditJsonOpen`, and
`OnWorkflowEdited()` / `OnCreditEdited()`, which rewrite `_workflowJson` / `_creditRulesJson` from the model.
**Closing a disclosure re-reads the model from the JSON** (Q1: one source at a time). `HasUnsavedEdits` and the save
read `_workflowJson` and `_creditRulesJson` as today, and a null `TryToJson()` counts as unsaved and is refused before
sending (`ProblemsBeforeSend`).

### § 0.5 The page's partial files (`W/`)

`ActivityTypeEdit.razor.cs` keeps load, save, publish, discard, tabs, focus and `HasUnsavedEdits`. § 0 adds, each a
`partial class ActivityTypeEdit` with the members the stubs need:

| File | Owner |
|---|---|
| `ActivityTypeEdit.Models.cs` | § 0 |
| `ActivityTypeEdit.Conditions.cs` (the Shown and Section parts' callbacks, the preview's data for the hidden line) | lane A |
| `ActivityTypeEdit.Workflow.cs` | lane C |
| `ActivityTypeEdit.Credit.cs` | lane B |
| `ActivityTypeEdit.Copy.cs` (`?from`, the copy's defaults, the leave guard, Copy to a new type) and `ActivityTypeEdit.Repeat.cs` | lane D |

`CheckBeforeSend` (§ 0) calls one hook a lane: `ConditionProblems()`, `WorkflowProblems()`, `CreditProblems()`,
`RepeatProblems()` (stubs returning none), in that order.

### § 0.6 Components and ids

Each a stub at § 0 (today's markup where one exists, else nothing), placed once in `ATE.razor` by § 0. A lane fills its
own; **its parameters are the contract** and a lane that needs another stops and says so.

| Component (`W/`) | Placed | Parameters | Owner |
|---|---|---|---|
| `ConditionPart.razor` | last in `SectionEditor` and `FieldEditor` (T1) | `Schema`, `Section`, `Field` (null for the section's), `Writer` (`editor.CanWrite && !Wording`), `EpaOptions`, `Refusal` (`BuilderRefusal?`), `Changed` (`EventCallback`), `FocusRequested` (`EventCallback<string>`) | A |
| `ConditionRead.razor` | a row's meta line; a reader's View | `Schema`, `Condition`, `Id` | A |
| `MoveToSectionPart.razor` | after `ConditionPart` in `FieldEditor` | `Schema`, `Section`, `Field`, `Writer`, `Changed`, `FocusRequested` | A |
| `PreviewHiddenLine.razor` | under h2 Live preview, outside `ActivityForm` | `Schema`, `PreviewDataJson` | A |
| `RepeatPanel.razor` | after `ConditionPart` in `SectionEditor` | `Schema`, `Section`, `Workflow` (`BuilderWorkflowModel?`), `Credit` (`BuilderCreditModel?`), `Writer`, `Changed`, `FocusRequested` | D |
| `WorkflowEditor.razor` | the Workflow tab's body | `Editor` (`ActivityTypeEditorDto`), `Model`, `Json`, `JsonChanged`, `JsonOpen`, `JsonOpenChanged`, `Schema`, `Read` (`ActivityTypeWorkflowReadDto?`), `Refusal`, `Writer`, `Changed`, `FocusRequested` | C |
| `WorkflowDiagram.razor` | inside `WorkflowEditor` | `Model` | C |
| `CreditEditor.razor` | the Credit tab's body | as `WorkflowEditor`, with `Read` (`ActivityTypeCreditReadDto?`) | B |
| `CopyToNewTypeAction.razor` | the header's actions | `Editor`, `HasUnsavedEdits` | D |
| `CopyTypeDialog.razor` | `ActivityTypesList.razor`'s header | `Rows` (`IReadOnlyList<ActivityTypeAdminListItemDto>`), `CollegeName` | D |
| `ActorRuleInput.razor` (T418's `EditableByInput`, extracted) | sections' and fields' Who (§ 0); a move's and a state's (lane C) | `Id`, `Label`, `Value`, `ValueChanged`, `Help`, `Reads`, `Refusal`, `After` (`RenderFragment?`, the chips' slot) | § 0 |
| `BuilderJsonDisclosure.razor` (from `JsonEditor`) | Workflow, Credit | `Id` (`wf-json` / `cr-json`), `Label`, `Open`, `OpenChanged`, `Text`, `TextChanged`, `Refusal`, `Help` | § 0 |

`BuilderIds` (static, § 0) builds every id a refusal targets, so `BuilderRefusal` and the components agree. § 0 reads the
boards' ids and fixes these; a board's id wins where it differs:
- Form: `shown-{owner}` (the part), `shown-{owner}-read`, `cond-{owner}-{n}-field`, `-test`, `-value`, `-remove`,
  `kr-{owner}` (a kept rule), **`kj-{owner}-json` (its textarea: the place, S-1)**, `move-{owner}`, `rp-{section}`,
  `rp-{section}-n`, `st-{section}` / `st-fe-{field}` (Move's and Repeat's status lines); `{owner}` is the row's DOM id
  as `SectionDomId` and the field's row id make it today.
- Workflow: `wf-start`; `se-{key}` (a state's editor container), `se-{key}-key`, `-label`, `-final`, `-who`; `me-{key}`
  (a move's), `me-{key}-key`, `-from-{state}`, `-to`, `-who`, `-note`, `-fields-{field}`, `-checks`; a second holder of
  a key `me-{key}-{n}-…` (R3-D22's `me-log-2-key`); a blank key `se-row-{n}-…` / `me-row-{n}-…`; `wf-json`,
  `wf-json-region`.
- Credit: `re-{n}` (the card), `re-{n}-amount`, `re-{n}-level`; `cr-json`, `cr-json-region`.
- Editors' headings `h4-{container id}`; Done and Close carry `aria-controls` their container (S18).

`BuilderGoTo` gains `StateKey`, `MoveKey`, `RuleNumber`, `ConditionNumber`, and `InputId` holds the target; `BuilderRefusal`
places every § 0.2 kind (S19's table, `R3-0-spec-4` § 7). A component marks its row refused by asking `Refusal` for
its key or number; the row carries `is-refused`, the control `aria-invalid`, the words first in its `aria-describedby`.

### § 0.7 Publish warnings, reads and queries split by owner

| File | Owner |
|---|---|
| `W/BuilderPublishWarnings.cs`: `static IReadOnlyList<string> For(string? publishedSchema, string draftSchema, string? publishedWorkflow, string draftWorkflow, string? publishedCredit, string draftCredit)` and `RemovedFieldLabels(…)`, moved from `BuilderModels.cs:283–380`, **matching a field by key across sections (M2)**; the lines in order: Form's, Workflow's, Credit's, then the built pinned line | § 0 |
| `W/BuilderPublishWarnings.Form.cs` (`FormLines`) | A |
| `W/BuilderPublishWarnings.Workflow.cs` (`WorkflowLines`) | C |
| `W/BuilderPublishWarnings.Credit.cs` (`CreditLines`) | B |
| `A/Queries/GetActivityTypeEditor/ActivityTypeReadout.cs` (shared helpers) / `.Workflow.cs` / `.Credit.cs` | § 0 / C / B |
| `GetActivityTypeEditorQuery(int? ActivityTypeId, ClaimsPrincipal Principal, bool ForBuilder = true, int? CopyFromId = null)`; its handler `partial` | § 0 |
| `GetActivityTypeEditorQueryHandler.Copy.cs`: `Task<ActivityTypeEditorDto?> CopyAsync(int fromId, ClaimsPrincipal, CancellationToken)` (stub: null, the page's Unavailable) | D |
| `GetActivityTypeEditorQueryHandler.CreditItems.cs`: `Task<IReadOnlyDictionary<int, string>> CreditItemNamesAsync(CreditRules, CancellationToken)` (stub: empty) | B |
| `ActivityTypeEditorDto` gains `ActivityTypeCopySourceDto? CopiedFrom { get; init; }` (`Id`, `Name`, `OwnerWords`, `WbaToolName`) and `IReadOnlyDictionary<int, string> CurriculumItemNames { get; init; }` (empty) | § 0 declares; D, B fill |

### § 0.8 Words § 0 writes (`W/ActivityTypeEditWords.cs`, owned by § 0)

- Every refusal of § 0.2, the summary sentence (the Domain's `Sentence`) and the words at the place, from
  `R3-0-spec-2`'s NEW rows S8, S14 and S6 and the boards' refusals 1, 2, 3, 4, 5, 7, 10; **one set of words at the row
  and at its control** (S35); the depth refusal "Its condition is more than three levels deep. Wombat holds three at
  most." (NEW, no board).
- `StatePrefix(label)` "Workflow, state ‹label›:", `RulePrefix(n)` "Credit, rule ‹n›:" (replaces "Credit:"), the blank-key
  prefixes "Workflow, ‹state | move› in row ‹n›:".
- `KeptAsWritten(property)` "Kept as written: ‹property›."; `EditAsJson` "Edit as JSON", `CloseEditAsJson` "Close Edit as
  JSON", `EditingJsonWorkflow` / `EditingJsonCredit` (`R3-0-spec-2`'s two lines).
- `JoinAnd(IReadOnlyList<string>)`: "A", "A and B", "A, B and C" (S38; lane A's hidden line, lane D's lists).
- `ToolHelp` without "(T179)" (N19).

### § 0.9 Tests § 0 adds

`TD/Activities/ShowIfTests` (groups: holds, fields read, depth, `Group` of one, `RenameFields`, equality),
`FormSchemaParserTests` rows (a group parsed and written; mixed, empty, too deep refused, placed),
`tests/Wombat.Infrastructure.Tests/Activities/SeedRoundTripTests` (a fixture schema with one-, two- and three-level groups
on a section and a field; every seed unchanged), `WorkflowParserTests` (each new kind, its members; several at once in
one exception), `ActorFieldRulesTests` and `EvidenceEpaTests` (F2's kinds; a move's and a state's unknown role),
`SystemManagedWordingTests` (a wording-only save of a type holding a group is not refused), `TW/Admin/BuilderSchemaModelTests`
(a group round trip; a three-level rule kept verbatim through `Parse`/`ToJson`), `BuilderWorkflowModelTests` and
`BuilderCreditModelTests` (every seed's payload canonically equal through the model; a kept credit rule unchanged; a
Who that does not parse gives null), `ActivityTypeRefusalTests` (each kind's summary line, prefix and target id),
`StylesheetRuleTests.Flow21.cs`, `ActivityTypeWordsTests` rows. Shared test files lanes add rows to (none changed):
`BuilderKit.cs`, `ActivityTypeWordingTests`, `ActivityTypeReaderTests`, `RowNamesTests`, `AccessibleNamesTests`,
`IdReferencesTests`, `ActionFocusTests`.

### § 0.10 CSS (`src/Wombat.Web/wwwroot/app.css`)

Under `/* Flow 21: shared (T420). § 0. */` … `/* end Flow 21: shared */`, from `f21r3.css` (`R3-0-spec-3` § 4), the
canvas header and every `.cv-*` rule left out:

| Row | Selectors | Note |
|---|---|---|
| S1 | `.kept-rule .kept-rule`, `.kept-rule li + li` | the nested list's indent and hairline |
| S2 | `.workflow-diagram`, its `figcaption` and `svg`, `.wd-box`, `.wd-box--final`, `.wd-box--apart`, `.wd-label`, `.wd-tag`, `.wd-edge`, `.wd-head`, `.wd-move` | no `.wd-scroll` |
| S3 | `.workflow-readout .clinic-table--stack-wide …` | **in place of** today's 1024px rule (`app.css:7653`), at `max-width: 1150px`, with `table-layout: fixed` |
| S4 | `.workflow-readout th[scope="row"] .person-cell span` | `overflow-wrap: break-word` |
| R1 | `.clinic-table tbody tr.is-refused > :first-child`, `tr.is-editing > th:first-child`, `tr.is-editing.is-refused > :first-child`, `.detail-card.is-refused`, the 1150px stacked forms, forced colours | **plus** `@media (forced-colors: active) { .clinic-table tbody tr.is-editing > th:first-child { border-left: 4px solid Highlight; box-shadow: none; } }` (the check's nit) |
| R2 | `.condition-row`, `.condition-row + .condition-row`, `.condition-row > legend` | |

Reused as shipped, never redefined: `.note-panel`, `.note-panel--form`, `.note-panel-title`, `.btn-quiet`,
`.visually-hidden`, `.col-actions--single`, `.choice-group`, `.form-grid`, `.stack-list`, `.list-unstyled`,
`.detail-card`, `.badge-declined`, `.field-row.is-refused`, `.is-editing`. **No new token, badge or icon.** A lane that
needs a rule of its own adds it under its own heading, `/* Flow 21: lane X (T420). */` … `/* end Flow 21: lane X */`,
after § 0's, with a `StylesheetRuleTests.Flow21.cs` row and a line in its notes; nothing else in `app.css`.

## § 6: words on no board, and NEW words beside what they replace

Empty at § 0 but for § 0.8's depth refusal. Each lane appends, in its notes' "NEW words" table, every word it ships that
no board draws, with when it shows and what it replaces; the integrator merges them here at the squash. Words a board
draws (`R3-0-spec-2`) are not repeated here.

Merged by lane W (2026-12-02), each lane's table as its notes give it; where the code and a note differ, the code's words were checked (the integrator's `c963b02a` puts S6's "Counts must be a whole number from 1." in the summary, a board's words, so it is not listed).

### § 0 (`build-s0-notes.md` § 4; § 7 items 1 and 2)

| NEW (no board) | Shows | Replaces |
|---|---|---|
| "Its condition is more than three levels deep. Wombat holds three at most." | summary and the kept box | nothing |
| "Its condition asks whether ‹L› is|is not ‹v›, but ‹L› is a ‹Type› field. A condition can only ask whether it is filled in." and at Test "‹L› is a ‹Type› field, so a condition can only ask whether it is filled in. Choose another test." | refusal 2 for "is" on a set-only type | nothing |
| "Its condition reads ‹L2›, whose condition leads back to ‹L›. A condition cannot depend on itself: remove one of them." | a cycle of three or more | nothing |
| "The condition on '‹o›' has both all_of and any_of in one group: a group joins its rules one way." · "… is a condition and a group at once: write field, operator and value, or one of all_of and any_of." | a mixed node | nothing |
| "‹Move› leaves '‹s›', which is not a state of this workflow. Add the state, or untick it." | refusal 4's twin at From | nothing |
| "'‹s›' is not a state of this workflow. Choose the state a new one starts in." | the start select | nothing |
| "'‹f›' is not a field of this form. Choose a Scale field, or No level." | Level from naming no field | nothing |
| "Rule ‹n› takes its level from '‹f›', which is not a field of this form. A level comes from a Scale field." | its summary | nothing |
| "Rule ‹n› finds its curriculum item in '‹f›', which is not a field of this form." (+ " Change it under Edit as JSON." at the card) | a kept card's item field | nothing |
| "Transition '‹k›' actor names the role|scope …" · "State '‹k›' editable_by names …" | a move's and a state's unknown role or scope | nothing (sections' and fields' sentences unchanged) |
| "The condition is not valid JSON. Check the brackets and commas[ near line ‹n›]." | R3-A13 drew it; the no-line form NEW | nothing |
| ToolHelp without "(T179)" | Details | N19 |
| "‹L› is a Checkbox: choose ticked or unticked." | a Checkbox condition's value other than true or false, at its Value (§ 7 item 1) | nothing |
| "Its condition reads ‹L›, a field of this section, which is hidden with it, so the section would never open. Choose a field of another section." | a section's condition reading its own field (§ 7 item 2) | nothing |

### Lane A, conditions and Move to section (`build-lane-a-notes.md` § 3)

| NEW | Shows | Replaces |
|---|---|---|
| "Your condition is kept until you save the draft: choose Only when… to bring it back." | A5's line with one condition | nothing |
| "Choose a field for this condition, or remove it." / "… or choose Always." (one row) | at Field, before sending | nothing |
| "Give this condition a value, or choose a test that needs none." | at Value, before sending | nothing |
| "'‹v›' is not a number. Write a number, or choose another test." | at Value, a number test | ShowIf.Create's sentence at the field |
| "ticked", "unticked" | a Checkbox condition's Value options | nothing (§ 0 note 1) |
| "Field '‹label›' moves into '‹section›', whose rule and condition it now follows." | S1 with both | nothing |
| "Field / Section '‹name›' will be shown only when ‹read›." | Publish, a condition added or changed (R3-G02 draws it for a field) | nothing |
| "Field / Section '‹name›' will always be shown." | Publish, a condition removed | nothing |
| "When ‹read›" / "Always" (dd), "When all of these hold:" | a reader's View | nothing |
| "‹n› levels deep" for two ("two levels deep") | a kept rule of two group levels | nothing |

### Lane B, the credit editor (`build-lane-b-notes.md` § 3)

| NEW | Shows | Replaces |
|---|---|---|
| "Edit as JSON opens once every rule's Counts is a whole number." | beside a held Edit as JSON (§ 7.6) | nothing |
| "‹label› (‹key›)" in Matches through | an editable rule on a form with no EPA field setting (a stored rule; Add is not offered) | nothing |
| "‹label› (‹key›)" or "'‹key›'" as a Level from choice | the rule's own level field when it is no Scale field of the form (R3-E08 draws it kept, unworded) | nothing |
| "Counts ‹as typed› towards …" | a card while its Counts is not a whole number | nothing |
| "‹EPA code› ‹EPA title›, in ‹curriculum›" | a literal item's name (R2-E07's DATA) | "curriculum item ‹id›" on the writer's card |
| "Kept as written: curriculum_item_field." / "epa_field." / "minimum_level_fixed." | a kept card holding a property its sentence does not word (the spec's form; these three are the ones a parsed rule can hold) | nothing |
| "Credit rule ‹n› will be added: ‹sentence›" · "Credit rule ‹n› will be removed: ‹sentence›" · "Credit rule ‹n› changes from “‹before›” to “‹after›”." | Publish's lines | nothing |

### Lane C, the workflow editor (`build-lane-c-notes.md` § 4)

| NEW | Shows | Replaces |
|---|---|---|
| "Every state is final, so this move can leave none: nothing moves on from a final state." | a move's From when every state is final (R3-D17's note) | "A final state is not offered: nothing moves on from it." there |
| "Use only letters, digits and _ in a key." | at a state's or a move's Key, before sending | nothing |
| "Edit as JSON opens once every Who above reads as a rule: mend the one refused first." | under the waiting toggle | nothing |
| "State '‹label›' will be removed. Activities already filed stay on their version, in the state they are in." | Publish (T11) | R3-G02's "… stay on version 1, …" |
| "Move '‹label›' will change ‹the states it leaves, where it goes, who moves it, how much of the form it checks, whether it asks for a note, the fields it requires›." | Publish, a changed move | nothing |
| "‹key› (not a state)" in the start select | the start naming no declared state | R3-D10's To form, reused |
| "‹key› (not in the form)" | a Fields required tick naming no field | R3-D12's (drawn) |
| "Done with state ‹label›", "Delete state ‹label›" | row actions | R3-D02, D03 draw them; listed as words in markup |

### Lane D, the copy, the name rule and Repeat (`build-lane-d-notes.md` § 3)

| Words | Shows | Replaces |
|---|---|---|
| "Its published version is copied into a new draft: the form, the workflow and the credit rules. Nothing is saved until you press Save draft." | the dialog's body with no place (an Administrator) | nothing |
| "Repeat would copy ‹setting›. … Move it to another section first." | A7 with one form setting (the board draws two, "them") | nothing |
| "Give this section and each of its fields a key first." | Repeat with a blank key | nothing |
| "Repeat cannot check what the workflow names while its JSON does not read. Fix the workflow JSON first." / "… the credit rules name while their JSON does not read. Fix the credit rules JSON first." | Repeat while a model is null (review item 1) | nothing |
| "Copy ‹name› without your edits?" / "Your edits on this page are not saved. A copy starts from the published version, and leaving this page loses them. Save draft first to keep them." / "Copy without them" / "Keep editing" | Copy to a new type with unsaved edits (S12 d) | nothing |
| "its College", "its institution", "the platform" | the name refusal's owner where none is named | nothing |
| ids `rp-‹owner›-open`, `rp-‹owner›-h`, `rp-‹owner›-go`, `copy-from-trigger`, `copy-from-reason`, `copy-to-new-type`, `activity-type-copy` | | |

### After the replay: T424, T426, T427 (2026-12-03)

No new sentence: each fix places words this section or a board already holds, at a new moment or with a label for a key.

| Words | Shows | Replaces |
|---|---|---|
| "In the preview this offers nobody: …" (R2-B01's, unchanged) | only for a User field the preview shows now (T424) | the same line drawn for a field its condition hides |
| T418's Who refusals ("Write subject, creator, role:, scope: or field: with a name, joined by + or \|.", the unknown role's and scope's) | at a state's or a move's Who as typed, before Save draft; cleared by a good rule (T426) | nothing at the box until Save draft |
| "‹Move› moves to '‹state label›', which is not a state of this workflow. Add the state, or change where ‹Move› goes." · "‹Move› leaves '‹state label›', which is not a state of this workflow. Add the state, or untick it." · "'‹state label›' is not a state of this workflow. Choose the state a new one starts in." | refusal 4, its From twin and the start's, now refused by the page before sending after a Delete, at the control, in the move's row and as the summary line, the deleted state by its label (T427) | the summary's "Transition '‹k›' references undeclared target\|source state '‹s›'." and the key in '‹s›' |

### After the squash: T425's review (2026-12-03)

| NEW | Shows | Replaces |
|---|---|---|
| "It decides who acts on the activity (a field: rule names it), so no condition may hide it: a hidden field's value is removed when the activity is saved, and nobody could act. Choose Always." | a condition on a field a `field:` rule names, at its Shown part and in the summary (`ShowIfHidesActorField`) | nothing |
| "Its condition could hide ‹L›, which decides who acts on the activity (a field: rule names it): a hidden field's value is removed when the activity is saved, and nobody could act. Choose Always, or move ‹L› to a section that is always shown." | the same, on its section's condition | nothing |
| "Removed when hidden: ‹labels›" | the activity page's history line under a row whose save dropped a hidden field's value | nothing |

## Files each lane owns, and what none may touch

| Lane | Owns (and its tests) | Runbook steps it names (lane W writes) |
|---|---|---|
| **A** | `ConditionPart.razor`, `ConditionRead.razor`, `MoveToSectionPart.razor`, `PreviewHiddenLine.razor` (each with any `.razor.cs`); `BuilderConditionModel.Edits.cs`, `BuilderSchemaModel.Move.cs`; `ActivityTypeEdit.Conditions.cs`; `BuilderPublishWarnings.Form.cs`; NEW `BuilderConditionWords.cs` | 1.27, 1.27b (new), 1.30, 3.18, 3.18b (new), 6.14a, A.7.9 |
| **B** | `CreditEditor.razor`; `BuilderCreditModel.Edits.cs`; `ActivityTypeEdit.Credit.cs`; `BuilderPublishWarnings.Credit.cs`; `CreditReadout.razor`; `ActivityTypeReadout.Credit.cs`; `GetActivityTypeEditorQueryHandler.CreditItems.cs`; NEW `CreditEditorWords.cs` | 1.25, 1.29, 6.14a |
| **C** | `WorkflowEditor.razor`, `WorkflowDiagram.razor`, NEW `WorkflowDiagramLayout.cs`, any `StateEditor` / `MoveEditor` / `FillWithChips` sub-component; `BuilderWorkflowModel.Edits.cs`; `ActivityTypeEdit.Workflow.cs`; `BuilderPublishWarnings.Workflow.cs`; `WorkflowReadout.razor`; `ActivityTypeReadout.Workflow.cs`; NEW `WorkflowEditorWords.cs` | 1.25, 1.28, 6.14a, A.7.9, A.7.14 |
| **D** | `RepeatPanel.razor`, `CopyToNewTypeAction.razor`, `CopyTypeDialog.razor`; `BuilderSchemaModel.Repeat.cs`; `ActivityTypeEdit.Copy.cs`, `ActivityTypeEdit.Repeat.cs`; `ActivityTypesList.razor`, `ActivityTypesListWords.cs`; `GetActivityTypeEditorQueryHandler.Copy.cs`; `A/Commands/SaveActivityTypeDraft/SaveActivityTypeDraftCommand.cs` (the name rule; `ActivityTypeFieldMessages.NameTaken`); NEW `BuilderRepeatWords.cs`, `CopyWords.cs` | 1.24, 1.25, 1.26, 1.27, 1.27c (new), 1.31, 1.32 (new), 6.14a |
| **W** | `execution/architecture/DESIGN.md`, `CUSTOMIZATION.md`; `execution/knowledge/scenario-paediatrics/*.md`; `design/flows/21-builder-editors.md` § 8 (by the sync tool); `build-lane-w-notes.md` (the v63 records' changes) | all of the above |

**No lane edits** (a lane that needs a change to one stops and says so): anything under `D/` or `I/`; `ActivityType`,
the three parsers, `ShowIf`, `RefusalPlace`, `ActorFieldRules`, `EvidenceEpa`, `SystemManagedWording`; `BuilderModels.cs`,
`BuilderRefusal.cs`, `BuilderIds.cs`, `BuilderFieldReferences.cs`, the models' core files; `ActivityTypeEdit.razor`,
`ActivityTypeEdit.razor.cs`, `ActivityTypeEdit.Models.cs`; `ActorRuleInput.razor`, `BuilderJsonDisclosure.razor`;
`BuilderPublishWarnings.cs`; `ActivityTypeEditWords.cs`; `ActivityDtos.cs`; `GetActivityTypeEditorQuery.cs` and the
handler's core file; `ActivityTypeReadout.cs`; § 0's `app.css` block; `ActivityForm.razor`, `RefusalSummary.razor`, the
shell, any other flow's page; a seed; the credit engine, `ActivityService`, `SchemaValidator`; a migration or a package.
No lane but W edits DESIGN.md, CUSTOMIZATION.md, the runbook or `design/flows/*.md`.

## Across lanes

- **Merge order** A, B, C, D, then W. The lanes touch disjoint files; what crosses is only § 0's names.
- **What crosses:**
  - lane D's Repeat reads lane A's condition shape only through `ShowIf.RenameFields` and `ShowIf.Leaves`, and the
    workflow's and credit's references only through `BuilderFieldReferences`: it never calls lane B's or C's edit code;
  - lane A's Move and lane D's Repeat both mutate `BuilderSchemaModel.Sections`; each calls `Changed` after, and the
    page's `HasUnsavedEdits` follows;
  - lanes B and C both use `BuilderJsonDisclosure` and the "one editor open at a time" rule, each on its own tab;
  - lane C's Who and § 0's sections' and fields' Who are the one `ActorRuleInput` (T418: one input, one read, one
    refusal); lane C adds the chips through `After`;
  - every lane's Publish lines go through `BuilderPublishWarnings.For`, in § 0's order.
- **Wording-only and readers:** every part tests `Writer` (`editor.CanWrite && !Wording`), never the page's
  `CanWrite`; each lane adds its rows to `ActivityTypeWordingTests` and `ActivityTypeReaderTests`.
- **Suites:** Domain, Application, Infrastructure, Architecture and Web, one at a time, each with its own build, never
  `--no-build`. **No lane runs Integration**; it runs once, alone, on master after the squash.
