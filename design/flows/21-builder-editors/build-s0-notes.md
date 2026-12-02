# T420 § 0: what was built, and where it departs from the contracts

Branch `t420` (worktree `C:\dev\Wombat-t420`), from master `a494dcc6`. **This file wins over `build-contracts.md`
where the two differ** (the contracts' own rule). Lanes: read § 2 before you start; § 3 is the hooks you fill.

## 1. Built

| Contract | Where | Notes |
|---|---|---|
| § 0.1 show_if groups | `D/Schema/VisibilityCondition.cs` (`VisibilityRule`, `VisibilityCondition`, `VisibilityGroup` by value, `VisibilityJoin`), `ShowIf.cs`, `FormSchemaParser.cs` | `Holds`, `FieldsRead`, `CanHide`, `Depth`, `Group`, `Leaves`, `OperatorsFor`, `RenameFields`, `JoinName`, `TryParseJoin`; a group of one parses to its child; mixed, both joins, empty and too deep refused, placed at the section or field. |
| § 0.2 refusal kinds | `D/RefusalPlace.cs`, `ActorFieldRules.PublishProblems`, `EvidenceEpa.CreditProblems`, `WorkflowParser.ParseWorkflow` | Every kind in the table. The workflow's structural checks are collected into one `WorkflowParseException`; an element that does not parse still throws alone. |
| § 0.3 writers | `Workflow.WritersIn`, `StateWriterKind`, `StateWriters`; `ActivityTypeStateReadDto.WhoMayWrite` | Agreement with `FieldPermissionEvaluator`'s gate held on every seed (`StateWritersAgreementTests`). |
| § 0.4 models | `W/BuilderModels.cs` (`BuilderConditionModel`, `BuilderConditionRow`), `W/BuilderWorkflowModel.cs` (`BuilderPageProblem` too), `W/BuilderCreditModel.cs`, `W/BuilderFieldReferences.cs`; the page's `ActivityTypeEdit.Models.cs` | All three are partial for the lanes' `.Edits.cs`. |
| § 0.5 page split | `ActivityTypeEdit.{Models,Conditions,Workflow,Credit,Copy,Repeat}.cs` | Hooks in § 3. |
| § 0.6 components | `ConditionPart`, `ConditionRead`, `MoveToSectionPart`, `PreviewHiddenLine`, `RepeatPanel`, `WorkflowEditor`, `WorkflowDiagram`, `CreditEditor`, `CopyToNewTypeAction`, `CopyTypeDialog` (stubs); `ActorRuleInput`, `BuilderJsonDisclosure` (§ 0's, live); `BuilderIds` | Placed in `ATE.razor` but for `CopyTypeDialog` (§ 2.12). |
| § 0.7 | `W/BuilderPublishWarnings.cs` + `.Form.cs`/`.Workflow.cs`/`.Credit.cs` stubs; `ActivityTypeReadout.Workflow.cs`/`.Credit.cs`; the query's `CopyFromId`; handler partial with `.Copy.cs`, `.CreditItems.cs` stubs; `CopiedFrom`, `CurriculumItemNames` | M2 built. |
| § 0.8 words | `ActivityTypeEditWords.cs` (§ "flow 21"), Domain sentences | § 4 lists them. |
| § 0.10 CSS | `app.css`, `/* Flow 21: shared (T420). § 0. */` at the end | S1–S4, R1, R2. |
| plan § 4 item 10 | `round-3/boards-text.md` | Round 3's 148 boards, then the 28 standing round-2 boards appended. |

## 2. Departures from the contracts (lanes must know)

1. **`ShowIf.MaxDepth` is 4, not 3.** `Depth` counts as the contract says (a leaf 1, a group 1 + its deepest child),
   but R3-A11 keeps a rule of three nested groups and calls it "three levels deep": that is Depth 4, and the contract's
   3 would refuse it. Added `ShowIf.MaxGroupLevels = 3` and `ShowIf.GroupLevels(rule)` (Depth − 1) for the words.
   The editor's rows still hold `Depth ≤ 2`; `ShowIf.Leaves` numbers 1…n only then, else every leaf 0.
2. **New Domain API:** `FormSchemaParser.ParseVisibilityRule(json, ownerKey)` and `SerializeVisibilityRule(rule,
   indented)`, for the kept rule's JSON box. A malformed box is `RefusalKind.MalformedJson` on the Form tab, placed at
   its section/field; the page words it `ActivityTypeEditWords.ConditionMalformedJson(line)` at `kj-‹owner›-json`.
3. **The models and the refusal types are `public`**, not `internal` (a component's parameter type must be as visible
   as the component): `BuilderSchemaModel`, `BuilderSectionModel`, `BuilderFieldModel`, `BuilderConditionModel`,
   `BuilderConditionRow`, `BuilderWorkflowModel`, `BuilderStateModel`, `BuilderMoveModel`, `BuilderCreditModel`,
   `BuilderCreditRuleModel`, `BuilderRefusal`, `BuilderGoTo`, `BuilderTab`, `BuilderSummaryLine`, `BuilderPageProblem`,
   `BuilderFieldReference`, `BuilderReferenceKind`. `BuilderIds`, `BuilderFieldReferences`, `BuilderPublishWarnings`
   stay internal.
4. **`BuilderGoTo`** also has `Holder` (1, 2… for a second holder of a key) and `RowNumber`.
5. **`BuilderRefusal`** gains `AtInput` / `WordsAt(id)` (words under a control) and `Rows` / `RowWords(containerId)`
   (the same words on its row or card, S35), and `AddPageProblem(tab, problem, rowId?)`. A component asks these by
   `BuilderIds`. The Form's existing `Fields` / `Sections` dictionaries are also filled for a condition's refusal.
   `WorkflowWords` / `CreditWords` (under the JSON) keep only what they held before (malformed JSON, the field: rule,
   the EPA field disagreement).
6. **`BuilderPageProblem`** has an init `GoTo` (where the line goes when the control alone does not say).
7. **`BuilderFieldReference.InSection`** (init): the section holding a condition or a Who that refers, null for the
   workflow, credit and the settings, so Repeat can leave out its own section.
8. **`BuilderWorkflowModel.ProblemsBeforeSend()`** checks each state's and move's Who for the grammar and unknown
   role or scope (`BuilderSchemaModel.ActorRuleProblem(text, personFields)`, now static and shared with T418's check); a
   `field:` naming no person field is left to the save. **A blank move Who writes `subject|creator`**
   (`BuilderWorkflowModel.UsualMover`): the DSL requires an actor on a move.
9. **`TryToJson(bool indented = false)`** on both models; the page keeps the laid-out text in `_workflowJson` /
   `_creditRulesJson` (`OnWorkflowEdited`, `OnCreditEdited`). `BuilderWorkflowModel.TryParse` / `BuilderCreditModel.TryParse`
   return null where the JSON does not parse. A credit rule is kept as written unless it matches through `epa_field`
   alone with no fixed level (that covers the four S6 shapes and a rule with no target).
10. **`CreditItemNamesAsync` is `private static` with the context as its first parameter**, since `ForCallerAsync` is
    static (the commands' returned editors carry the names too). `CopyAsync` is an instance method as written.
11. **Ids (`BuilderIds`).** Form ids take their owner from today's positional ids (`sec-‹s›`, `row-‹s›-‹f›`), as the
    contract says; the boards' key-based Form ids are not used. Workflow and Credit follow the boards where they differ:
    Fields required `me-‹k›-req-‹field›` (not `-fields-`), Counts `re-‹n›-counts` (not `-amount`); Edit buttons
    `ed-se-‹k›`, `ed-me-‹k›`, `ed-re-‹n›`; a move's From group `me-‹k›-from`. A refusal's words are `FieldRefusal.Id(id)`
    (`‹id›-refusal`), the built convention, not the boards' `-err`. The disclosure's button is `‹id›-toggle`, its region
    `‹id›-region`. **The section editor stays `se-‹s›`** (the boards' `sx-`): it is on the Form tab, a state's
    `se-‹key›` on the Workflow tab, and only one tab's panel is ever rendered. Keys are used in ids as written; a key
    with a space makes an id with a space (lane C: see whether to refuse or encode).
12. **`CopyTypeDialog` is not placed by § 0**: `ActivityTypesList.razor` is lane D's file, so lane D places it in the
    list's header. `CopyToNewTypeAction` is placed in the builder's header; the header renders for a reader when
    lane D's `OffersCopy` (in `ActivityTypeEdit.Copy.cs`) is true.
13. **Every part is placed in every mode** (writer, wording-only, reader) with `Writer = editor.CanWrite`; each part
    decides what a reader and the wording mode see (R3-A18).
14. **Q22 is built in § 0**: `ActivityTypeEditWords.ShowIfUnknownOperator` is gone; an `InvalidShowIf` reads the
    Domain's sentence at the place and in the summary.
15. **"Credit:"** stays for a credit refusal at no rule (malformed JSON); every rule's is "Credit, rule ‹n›:".
16. **`FieldTypeLabels.For`** (Domain) is the one list of a type's words; `ActivityTypeEditWords.FieldTypeLabel`
    delegates to it (the Domain's refusal 7 sentence needs "Choice").
17. **`UnknownActorName`** now reads "‹Location› names the role …" with the location including its property
    ("Section 's' editable_by", "Transition 'log' actor", "State 'draft' editable_by"); a state's `field:` rule now
    carries `StateKey`.
18. **The workflow parser accepts a blank key, an absent or empty `from` and an absent or blank `to`** as elements, to
    refuse them by row and move in the collected refusal (S8). A blank key's move has `MoveKey` null.
19. **`ActorFieldRules.Distinct`** (internal): the T398 kinds are one place a sentence as before; flow 21's kinds one a
    sentence and place, since their sentences name no owner (the page's prefix does).
20. **The flow 16 1024px stack lost `.workflow-readout`**; the 1150px S3 rule is in Flow 21's block.
    `NarrowLayoutTests` was rewritten to hold that. Forced colours also gets `tr.is-editing.is-refused > :first-child
    { border-left: 4px solid CanvasText }`, so a refused open row stays CanvasText over the Highlight line.
21. **`BuilderPublishWarnings.For`'s lane methods**: `FormLines(FormSchema published, FormSchema draft)`,
    `WorkflowLines(string? publishedWorkflow, string draftWorkflow, FormSchema draftSchema)`,
    `CreditLines(string? publishedCredit, string draftCredit, FormSchema draftSchema)`. The tests pass
    `string.Empty` for a draft workflow or credit they do not care about: guard blank. M2: a removed section's line
    still stands for its fields; a field moved out of it is compared, never "removed".

## 3. The hooks a lane fills (its own partial; never the core file)

| Hook | File | Called by § 0 |
|---|---|---|
| `IReadOnlyList<BuilderPageProblem> ConditionProblems()` | `.Conditions.cs` (A) | `CheckBeforeSend`, Form |
| `string? ConditionTarget(BuilderGoTo)` (the control id where the part renders it, else null → the key) | A | `TargetIdOf` for a line with `ConditionNumber` |
| `WorkflowProblems()`, `string? WorkflowTarget(BuilderGoTo)`, `void OpenWorkflowPlace(BuilderGoTo)` | `.Workflow.cs` (C) | `CheckBeforeSend`; a Workflow line: while the model is the source and `WorkflowTarget` is non-null, `OpenWorkflowPlace` then focus it; else Edit as JSON opens and `wf-json` is focused |
| `CreditProblems()`, `CreditTarget`, `OpenCreditPlace` | `.Credit.cs` (B) | as Workflow's, with `cr-json` |
| `RepeatProblems()` | `.Repeat.cs` (D) | `CheckBeforeSend`, Form |
| `int? CopyFromId`, `bool OffersCopy` | `.Copy.cs` (D) | the editor query's `CopyFromId`; `HasHeaderActions` |

The page's models: `_workflowModel`, `_creditModel`, `_workflowJsonOpen`, `_creditJsonOpen`; `OnWorkflowEdited()` /
`OnCreditEdited()` (the components' `Changed`); `SetWorkflowJsonOpen` / `SetCreditJsonOpen` (closing reads the model
from the JSON and focuses the toggle); `RequestFocus(id)` (the components' `FocusRequested`); `ModelsUnwritable` counts
in `HasUnsavedEdits`. `WorkflowEditor` and `CreditEditor` stubs render today's read and the disclosure (closed as the tab
opens, Q1); a refusal's summary line opens it.

## 4. Words (§ 0.8) and NEW words (for `build-contracts.md` § 6)

Domain sentences (the summary prints them after the page's prefix): "Its condition names '‹f›', which is not a field of
this form." · "Its condition asks whether ‹L› is more|less than ‹v›, but ‹L› is a ‹Type› field. 'Is more than' and 'is
less than' compare numbers." · "Its condition reads its own value. Choose another field." · the cycle's two-field
sentence (S14) · "Its condition has an empty group. …" · "Fields required names '‹f›', which is not a field of this
form." · T14's "‹Move› moves on from ‹State›, which is a final state. Nothing moves on from a final state." · "State|Move
key '‹k›' is used by ‹n› states|moves; give each … its own key." · "It has no key." · S8's no-From and no-To ·
"Workflow contains unreachable states: ‹key›." (one a state, N3) · refusal 7's "Rule ‹n› takes its level from ‹L›, which
is a ‹Type› field. A level comes from a Scale field." · "Counts must be a whole number from 1.".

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

## 5. Tests and counts

Master `a494dcc6`: Domain 1085, Application 5104, Infrastructure 1319 (+2 skipped), Architecture 58, Web 5298
(Integration 604, not run). **§ 0: Domain 1150, Application 5105, Infrastructure 1342 (+2 skipped), Architecture 58,
Web 5404**; `dotnet build Wombat.sln -c Release` 0 warnings. **Integration not run, and no Integration test added.**

New (TD, TI, TA, TW: the Domain, Infrastructure, Application and Web test projects): `TD/ShowIfGroupTests`, `TD/WorkflowParserCollectedRefusalTests`, `TD/CrossCheckFlow21Tests`, a group row in
`SystemManagedWordingTests`; `TI/SeedRoundTripTests` (one-, two- and three-level groups on a section and a field),
`TI/StateWritersAgreementTests`; `TA/ActivityTypeEditorReadTests` (`WhoMayWrite`); `TW/BuilderModelRoundTripTests`
(every seed through the three models; kept rules; Always keeps rows; Who and Counts problems),
`TW/BuilderRefusalFlow21Tests`, `TW/BuilderEditAsJsonTests`, `TW/Design/StylesheetRuleTests.Flow21.cs`.

Changed fixtures (each now meets T14 or refusal 7, which they broke): `ActivityTestData`'s `score` is a Scale field;
`EvidenceEpaPublishCheckTests` gains an `item_ref` field; `ToolPermissionGateTests`' `overall_level` is a Scale field;
`SamplingEvidenceStateAndAttributionTests`' born-terminal workflow lost its `reopen` (a move from a final state).
**For the Integration run:** four Curricula fixtures name a Number `score` as `minimum_level_field`, and
`ActivityTypeEditorPostgresTests` / `NomineeDirectoryPostgresTests` hold workflows not checked against T14; where a
fixture goes through `SaveDraft` it may now be refused.

## 6. Open, for the reviews

- The cross-checks run at every save and publish, so a stored draft that predates them is refused on its next save
  (every seed passes; nothing is live).
- `WhoMayWrite`'s rule words are `ActorRuleWords`' ("The person Assessor names", no full stop) beside the three fixed
  sentences, which end with one (the boards draw both).
- A section's condition reading a field inside its own section is not refused (T4 is the picker's); a field's own is.

## 7. After the two § 0 reviews (no must; fixed on `t420`)

1. **Checkbox conditions.** A checkbox stores a JSON boolean, false as well as true, so "is filled in" holds either way.
   `ShowIf.OperatorsFor(Checkbox)` is now is, is not, filled in, not filled in, with the value `true` or `false`
   (`ShowIf.CheckboxValues`); any other value is refused as `ShowIfTestNotForType`, placed at the row's **Value**
   (`cond-‹owner›-‹n›-value`), worded "‹L› is a Checkbox: choose ticked or unticked." (NEW). Lane A: offer the value as
   ticked / unticked, and read it with `ActivityTypeEditWords.CheckboxTest(ticked)` ("is ticked", "is unticked"; NEW).
2. **A section's condition reading one of its own fields is refused** (it reads a field hidden with it, so the section
   could never open): kind `ShowIfReadsItself` at the section (no `FieldKeys`), sentence "Its condition reads ‹L›, a
   field of this section, which is hidden with it, so the section would never open. Choose a field of another section."
   (NEW). Lane A's section picker already leaves its own fields out (T4).
3. **R1's table stripes are scoped to `.workflow-readout`** (`.workflow-readout .clinic-table tbody tr.is-refused …`,
   `tr.is-editing > th:first-child`, and their forced-colours lines), so AgendaTable's open line is drawn as before.
   Lane C's States and Moves tables must sit inside `.workflow-readout` to get them. `.detail-card.is-refused` stays
   unscoped (no other page uses it).
4. **A stored workflow or credit JSON that does not parse opens Edit as JSON** on load (`LoadModels`), since there is no
   model to edit.
5. `NarrowLayoutTests` holds all eight stack parts at 1150px.
6. **For lane C: an unwritable Who leaves the JSON stale.** While a state's or a move's Who does not parse,
   `TryToJson()` is null and `OnWorkflowEdited` leaves `_workflowJson` as it last was. Opening Edit as JSON then would
   show (and make the source) the JSON without the edit. Lane C must block Edit as JSON while `_workflowModel.TryToJson()`
   is null (`aria-disabled` with its reason: the Who's refusal), or say at the disclosure that the unwritable edit is not
   in it. The same holds for lane B and a Counts that is no whole number.
7. **For lane C: id collisions.** `BuilderIds` builds ids from keys as written, so a state or move key such as `row-1`
   (`se-row-1`, the blank-key row's id) or `log-2` (`me-log-2`, the second holder of `log`) can collide with another
   id; a key with a space makes an id with a space. Rare, but lane C should refuse or encode such keys in the editor, or
   note the limit.
8. **The public models expose Domain types** (`CreditDirective`, `TransitionValidation`, `VisibilityJoin`,
   `FieldType`). Lanes may use them in `.razor.cs` and their partial `.cs` files; keep `.razor` markup on strings, the
   builder models and DTOs where practical (CLAUDE.md § Architecture: no Domain type named in a `.razor` file).
9. Nits: `ActorFieldRules.Distinct` keys on an explicit set of kinds (`PlacedKinds`), not the enum's order; the stale
   comment on `SamplingEvidenceStateAndAttributionTests`' born-terminal workflow is mended.
