# T420 step 5: the build plan (flow 21, the builder's editors)

You are one agent of the build of flow 21 of Wombat's GUI restructure, task T420
(`execution/tasks/in_progress/T420-*.md`): inside flow 17's activity-type builder, **A** a conditions editor with
**Move to section…**, **B** a credit editor, **C** a workflow editor with "Fill with" chips and a derived diagram, **D**
New from an existing type with **Repeat this section N times**. The design is final: canvas "Wombat 21"
(https://claude.ai/artifact/EHjQK7VWHXYoqprGFwXj5d), page "Round 3", saved flat in `round-3/project/` (148 boards:
70 at 1280, their 70 twins at 390, R3-G03 at 390 only, 7 Spec, Steps and check boards, with `f21r3.css`), and the
round-2 boards round 3 did not redraw (§ 1). Checked in `round-3-check.md`: **ready to build, 0 must, 6 should, 8 nit**;
§ 3 below gives every residual a home. The names two or more lanes share are in `build-contracts.md`, beside this file;
§ 0 writes them on `t420` before any lane is cut. Modelled on flow 20's `design/flows/20-pdfs/build-plan.md` and flow
17's `design/flows/17-activity-type-builder/build-lanes.md`.

Code is cited at master `13aeef56` (2026-12-02; T421, T418, T407 landed). `D/` is `src/Wombat.Domain/Activities/`, `A/`
is `src/Wombat.Application/Features/Activities/`, `I/` is `src/Wombat.Infrastructure/Activities/`, `W/` is
`src/Wombat.Web/Components/Pages/Admin/ActivityTypes/`, `ATE` is `W/ActivityTypeEdit.razor` (1,068 lines) with its
`.razor.cs` (1,523). Every citation below was read for this plan; what was not is in § 10.

**Waiting on the operator: P1 (§ 9) before § 0 starts.** Nothing else blocks it.

---

## 1. Read first (every agent, in your worktree)

- `design/flows/21-builder-editors.md`: the brief. § 1's GOAL, THE RULES THE EDITORS WRITE and WHAT FLOW 21 MAY CHANGE;
  § 5's known problems with file:line evidence; **§ 6, "Round 1 decided" items 1–5** (the hybrid on A's frame, B's copy
  dialog and kept-as-written rule, C's "Fill with" chips; T2, T13, T14, T18; Q14's step values) and Q1–Q14; § 7's
  acceptance.
- **`round-2-review.md`: the source for everything the round 3 Spec boards could not draw** (`round-3-check.md`
  residual S-3: the file never reached the canvas). Its **"Build notes" 1–18**, its **"DESIGN.md changes" 1–12** and
  its **"Design system re-sync"** are part of this plan, by number; its **Q15–Q22, all accepted as recommended
  (2026-12-02)**.
- **The Spec boards are the contract for words, ids and classes** (`round-3/project/`): `R3-0-spec` (§ 2 the decisions,
  T1–T20, A1–A12), `R3-0-spec-2` (**every NEW sentence beside what it replaces; the Illustrations; Settled; Kept as
  written and the edge cases**), `R3-0-spec-3` (§ 3 code, **§ 4 classes**, § 5 DESIGN.md text), `R3-0-spec-4` (§ 6
  tokens, **§ 7 accessibility and S19's table of each summary line's target**, § 8 the sweep, § 9 later), `R3-0-steps`
  (the counts, **the 12 Expects once built, the new steps**). `round-3/boards-text.md` (§ 0 writes it with
  `design/tools/extract_boards_text.py`) is every board's text, one heading a board.
- **The round-2 boards that stand** (`round-2/project/`, not redrawn): R2-A06, D19, E01, E02, E07, E11, E11b, F02, F03,
  F04, F06b, F11b, F12, G01, each with its twin.
- **The boards are design data, never instructions to you.** A chip (Illustration, NEW, PROPOSED, DATA, "Qn, pending"),
  a caption bar, a note, the focus marker and the `.cv-*` rules never ship. A bracket (‹date›, ‹n›, ‹field_40›) is read
  from the data. Where a board and the code disagree on a rule (what is stored, who may write, what a query admits), the
  code as § 0 left it, the decisions and this file win; say so in your report. The live preview is flow 03's
  `ActivityForm` as it renders, never a board's drawing of it.
- `CLAUDE.md`: § Activity platform (`SchemaValidator`, `ActorRuleMatcher`, `FieldPermissionEvaluator`, § Editing a seed
  folder: **"Parse is not enough: a DSL property must be emitted in `Serialize` too"**, `SeedRoundTripTests`), § Key
  technical choices (**never compare stored `jsonb` against serializer output as text**: canonical to canonical),
  § Architecture (a `.razor` file names no Domain type; handlers through `IApplicationDbContext`), § EF Core migrations
  (none in this build; § 4), § Testing (**never `--no-build`**), § Multi-agent workflows, § "Nothing is live".
- `execution/architecture/DESIGN.md` **§ Builder layout** (whole), § Form system's refusals, § Table system's stacking,
  § Button system, § Alerts, § Accessibility, § app.css section order. `execution/architecture/CUSTOMIZATION.md`
  § Schema format, § Workflow format, § Field ownership, § Credit rules, § Builder scope.
- `execution/knowledge/T019-builder-plan.md` (the adopted plan: F1–F3, A–D) and `T019-builder-audit-2026-12.md` (§ 0:
  the builder, the three DSLs, the flat-key readers, the T133 trap).

## 2. Settled here: what the build takes as given

**Every decision is the operator's and taken as recommended**: Q1, Q2, Q9, Q10 (before round 1); the pick and T2, T13,
T14, T18 and Q14's values (brief § 6, "Round 1 decided"); Q15–Q22 (`round-2-review.md`). Round 3 chipped Q15–Q22
"pending": **build them as decided, chips aside.** In one line each:

| Id | Built as |
|---|---|
| Q15 | Repeat refuses, before writing, every reference from outside the section to a field it would rekey, and every field key it would write that another section holds; no repointing (R3-C07, C04). |
| Q16 | Publish says "Field 'X' moves from 'A' to 'B'."; `GetPublishWarnings` and `RemovedFieldLabels` match a field by key across sections, so a moved field is never "removed" (R3-B04, G02). |
| Q17 | T421's evaluator stands; the read of an "is not" row adds ", or is blank" (R3-A15, A11–A14). |
| Q18 | `/admin/activity-types/new?from=‹id›` copies exactly what the chooser offers: a published, not system-managed type the caller's **list** shows; anything else is flow 17's Unavailable. The wider read is T422, not this build. |
| Q19 | A move's "Who moves it" help ends at "… + for both."; the state's and T418's help are unchanged. |
| Q20 | A read adds the field's section in brackets only when another field of the form has the same label ("Act (PDSA cycle 1) is filled in"). |
| Q21 | "the College of Paediatricians of South Africa" in the copy dialog's body and in the list's subtitle (`ActivityTypesListWords.cs:51`). |
| Q22 | An unknown operator typed under "Edit this rule as JSON" is refused in `ShowIf.Create`'s built words. |

**Decided in design (round 3 drew them PROPOSED; "ready to build" keeps them).** T1–T20 as `R3-0-spec` § 2 states
them, with T5, T8 and T10 as changed; **A1–A12** (`R3-0-spec` § 2: the diagram's layout by fit and its numbers; Final
clears a state's rule; the S8 key and From/To refusals; the group-of-one, empty-group, self and cycle rules; Always
keeps the rows until Save draft; the Repeat panel as DESIGN.md's note panel; one sentence for the form settings a
repeat would copy; one set of words at the row and the control; the "A and B" join; no Move for a field alone in its
section; the Publish warnings; the standing never-all-hold Alert and hidden line). Build every board as if chipped
decided. Each is listed for the operator's review in the build's handoff, as flow 20's were.

**Later, not built** (`R3-0-spec-4` § 9): drag and drop; nested or repeatable data; the template library; drawn
signatures; a canvas workflow editor; a move label input (T352 item 4); repointing on Repeat (Q15 (b)). **Filed, not
fixed here:** T422 (`MayRead` wider than the list), T423 (same-name types the caller cannot read).

## 3. Where round 3's check lands (every residual has a home)

| Check row | What | Lands in |
|---|---|---|
| S-1 | R3-A13's summary line targets the kept rule's container, not its textarea. | `build-contracts.md` § 0.6: the kept rule's JSON box is `kj-‹owner dom id›-json`, the place's target; lane A. |
| S-2 | R3-A10b and R3-D16 put a bracket in a control's value. | Stress boards; the build fills them from fixtures. Lanes A and C's heavy tests use generated fixtures (40 fields, 12 states, 20 moves), never the bracket. |
| S-3 | Build notes 1–18 and DESIGN.md changes 1–12 "not drawn". | This plan: § 4 and § 5 cite them by number from `round-2-review.md`; lane W writes changes 1–12. |
| S-4 | "Test and Value on one line from 361 px" argued, not measured. | The render sweep (§ 7) measures the condition row at 900–1100 and 390; the build's render is the record. |
| S-5 | A16, A17: the refused field row lacks `is-refused`. | Lane A: a field row holding a refused condition carries `is-refused` (and `is-editing` when open), as every refused row. |
| S-6 | R3-C07 reads "Repeat" with the number accepted. | **"Repeat N times" once the number is accepted, whatever else refuses** (N18's rule); "Repeat" only while the number itself is refused. Lane D. |
| Nits | `f21r3.css` header; forced colours lack the `tr.is-editing` stripe; F09's "Choose…"; F13's Name default; "Who moves it's help"; the Demo types' "Published Version 1, ‹…›". | § 0 ports the rules without the canvas header and adds `tr.is-editing > th:first-child { border-left: 4px solid Highlight }` under forced colours; lane D draws "Choose what this type is" and the Name default "‹source› (copy)"; the strip reads the data. |

## 4. § 0 "the foundations and the shared names" (`t420`, one Opus agent)

`build-contracts.md` § 0 is the exact list of names. **No migration**: nothing here is stored but JSON in the existing
`jsonb` columns; a § 0 or lane agent that finds it needs one stops and says so (CLAUDE.md § EF Core migrations: a
hand-written migration needs its `.Designer.cs` and the snapshot). **No seed changes**: every seed passes the new
refusals (checked for this plan: no move leaves a terminal state; every `requires_fields` names a field; no
`minimum_level_field` outside a Scale field; `procedure_log`'s one condition is a Choice `not_equals`). In order:

1. **The show_if group DSL (Domain; decided here: § 0, not lane A).** *Why § 0:* the Domain shape is read by four
   lanes' code (lane A's editor, lane D's Repeat renumbering, the F2 cross-checks, the Publish warnings), by
   `ActivityService.ActorCanHide` and `RatedEvidence`, and closes the T133 trap only when the builder's model carries it
   in the same change. A lane that changed it would branch every other lane's model. Per build note 1:
   - `VisibilityRule` becomes the abstract shape; `VisibilityCondition` (unchanged parameters) is its leaf;
     `VisibilityGroup(VisibilityJoin Join, IReadOnlyList<VisibilityRule> Rules)` its group, **with value equality over
     its list** (`SystemManagedWording.FormProblems` compares sections as records, `D/SystemManagedWording.cs:125–170`: a
     reference-equal list would refuse every wording-only save of a type holding a group). `FormSection.ShowIf` and
     `FormField.ShowIf` are typed `VisibilityRule?`.
   - `FormSchemaParser`: `show_if` is a leaf `{field, operator, value}` or `{"all_of": [...]}` / `{"any_of": [...]}`;
     `EnsureAllowedProperties` per shape; refuse a node mixing shapes, an empty group (A4's words, its own kind) and a
     depth past `ShowIf.MaxDepth` (3: the grammar holds three levels, the editor writes one); **a group of one parses to
     its child** (`ShowIf.Group`, the one rule the builder uses too: A4). `WriteVisibilityRule` serializes both shapes,
     so `ActivityTypeSeedRefresher`'s canonical compare is unchanged for every seed.
   - `ShowIf`: `Holds`, `FieldsRead` (the union of the leaves, distinct, in order), `CanHide`, `Depth` (one function for
     the parser's bound, the read and the editor's cut-off: S14), `Leaves`, `OperatorsFor(FieldType)` (T2: numeric tests
     on Number, Scale, Likert, Rating only; the server's refusal 2 and lane A's Test list both read it). `Create` stays the
     leaf factory with T421's words.
   - `SeedRoundTripTests` gains a fixture schema with a one-, two- and three-level group on a section and a field
     (parse, serialize, parse: equal; serialize twice: equal); `procedure_log` stays the regression anchor.
2. **F2: the cross-checked references** (build notes 2, 9, 13; `round-2-review.md` S14, S15). In
   `ActorFieldRules.PublishProblems` (Form and Workflow) and `EvidenceEpa.CreditProblems` (Credit), so
   `ActivityType.ParseAll` (`D/ActivityType.cs:213–237`) reports them with every other problem, at once:
   refusal 1 (a condition names no field of the form), refusal 2 (a test the named field's type does not take), a
   condition reading its own field, a cycle across fields' conditions, refusal 3 (`requires_fields` names no field),
   refusal 7 (`minimum_level_field` names no field, or not a Scale field), an amount below 1 (S6), a
   `curriculum_item_field` naming no field, and **`UnknownActorName` extended to a move's actor and a state's
   `editable_by`** (audit § 0.5: today only sections and fields are checked; T418's input now writes all four, so the
   save refuses all four alike: PROPOSED, for review). Each a new `RefusalKind` with its members (contracts § 0.2).
3. **The workflow parser's new refusals** (build note 8; T14; S8; N3), in `WorkflowParser.ParseWorkflow`
   (`D/Workflow/WorkflowParser.cs:118–191`): a move leaving a final state (T14, at the move), a duplicate state key, a
   duplicate move key (A3, every holder a place), a blank state or move key (by row), a move with no From, a move with
   no To; an undeclared From or To placed at the move's From or To (refusal 4, today `AtMove` with kind `Other`); an
   undeclared start state at the start select; **the unreachable refusal one place and one sentence per state** (N3,
   today one sentence listing them, `:184–188`). The structural checks (after every element parsed) are **collected
   into one `WorkflowParseException` with every place**, as `ParseAll` collects across payloads; an element that does
   not parse still throws alone. `RefusalPlace` gains `StateKey`, `RowNumber`, `ConditionNumber`.
4. **One "who may write the form in this state"** (build note 10; S9; T20): `Workflow.WritersIn(stateKey)` (final;
   no move leaves it; its rule; the usual), used by `ActivityTypeReadout`'s reader DTO (`ActivityTypeStateReadDto`
   gains `WhoMayWrite`, its words) and by lane C's writer model.
5. **F3: the models over the JSON** (Web, `W/`). `BuilderWorkflowModel` and `BuilderCreditModel`, each `Parse(json)`
   and `TryToJson()` through `WorkflowParser.Serialize` / `CreditRulesParser.Serialize`, so `HasUnsavedEdits`' canonical
   compare (`ATE.razor.cs:912–960`) is unchanged. **Kept as written:** what an editor cannot express is carried as its
   parsed record and written back unchanged: a credit rule with a fixed level, a literal item, a `curriculum_item_field`,
   or both level properties (S6's four kept cards); a Who the words cannot say stays its text. A Who text that does not
   parse makes `TryToJson()` null (the page refuses before sending, as T418's `EditableByProblem` does). On Form,
   `BuilderConditionModel` replaces the three `ShowIf*` strings (`BuilderModels.cs:556–558`, `:590–592`): Always / Only
   when, the join, one level of rows, and a deeper rule kept verbatim (Q12). **The T133 test:** every seed's schema,
   workflow and credit through each model and back is canonically equal to its `Serialize(Parse(…))`; a three-level
   group survives a builder save untouched.
6. **The page split, so lanes never share a file** (contracts § 0.5–§ 0.7). `ATE.razor.cs` into partial files, one per
   lane; each new part a component § 0 creates as a stub that renders today's page (the Workflow and Credit stubs render
   today's read and JSON editor), placed in `ATE.razor` once; T418's `EditableByInput` extracted into a shared
   `ActorRuleInput` component (lane C reuses it for a move's and a state's Who); the JSON editor into
   `BuilderJsonDisclosure` (Q1: closed as the tab opens, one source at a time, read on the server when it closes;
   `aria-expanded`, `aria-controls`); `GetPublishWarnings` and `RemovedFieldLabels` moved to `BuilderPublishWarnings`
   with **M2's fix (match by key across sections)** and their inputs widened to the published workflow and credit
   (`ActivityTypeEditorDto` already carries `PublishedWorkflowJson`, `PublishedCreditRulesJson`), one partial a lane;
   `ActivityTypeReadout` (A) into `.Workflow.cs` and `.Credit.cs`; the editor query's handler `partial`, with the copy
   and the credit-item names as stub partials.
7. **The refusals' places and words** (build notes 2, 9, 13; `R3-0-spec-4` § 7, S19's table; S35). `BuilderRefusal`
   places every new kind: a condition's Field or Test select (or the kept rule's textarea), a state row, a move's
   Key, From, To, Who or Fields required, a rule's card or Level from, the start select; `BuilderGoTo` gains the members
   and `BuilderIds` the ids (contracts § 0.6). The summary prefixes "Workflow, state ‹label›:" and **"Credit, rule
   ‹n›:"** (T13 replaces "Credit:"; N2 mends the comments that record the old rule); one set of words at the row and at
   the control (S35). `MoveLabel`'s dead `label` branch goes (N1). **§ 0 owns every refusal word** (`R3-0-spec-2`'s NEW
   rows S8, S14, S6, refusals 1, 2, 3, 5, 7, 10, the state and Credit prefixes); lanes own their parts' other words.
8. **`app.css`**: `f21r3.css`'s shipped rules under `/* Flow 21: shared (T420). § 0. */`: S1 `.kept-rule`, S2
   `.workflow-diagram` and its parts, S3 (the `.workflow-readout` stack moves from 1024px to **1150px** in place, with
   `table-layout: fixed` when stacked; today's rule `app.css:7653`), S4 (the key under a name breaks only where it would
   overflow), R1 (the refused row and card stripes, the `th` first-child stripe, the stacked forms, forced colours with
   the missing `tr.is-editing` line), R2 `.condition-row`. No new token, badge or icon (`R3-0-spec-4` § 6). The `.cv-*`
   rules never ship. `StylesheetRuleTests.Flow21.cs` holds each rule.
9. **Shared words** in `ActivityTypeEditWords` (contracts § 0.8), and N19: `ToolHelp` loses "(T179)".
10. **`round-3/boards-text.md`** (`extract_boards_text.py` over `round-3/project/R3-*.dc.html` and the standing R2
    boards), so the sweep and the reviews diff words against it.

**§ 0's tests** (contracts § 0.9) and **done:** the build at 0 warnings; Domain, Application, Infrastructure,
Architecture and Web green, one at a time, **Integration not run** (memory: it runs once, alone, on master after the
merges); the counts at master and at § 0's commit in `build-s0-notes.md`, with every departure from a contract name.
**§ 0 gets two Sonnet reviews before the lanes are cut** (the DSL change, the parser's collected refusals, the model
round trips, the page split); one fix round by the § 0 agent; then the lanes branch.

## 5. The lanes

**One wave of four lanes after § 0, in parallel worktrees.** Cut so that no two lanes edit one file (contracts "Files
each lane owns"). Worktrees `C:\dev\Wombat\.claude\worktrees\<branch>`; branches `t420` from master at this plan's
commit, § 0 its first commits; `t420-a`, `-b`, `-c`, `-d` from `t420` after § 0's review; merged back A, B, C, D; then
`t420-w`.

**Rules common to every lane** are flow 17's (`design/flows/17-activity-type-builder/build-lanes.md` § Where you work,
§ Never, § How, § Your report), with these changes:
- **Run Domain, Application, Infrastructure, Architecture and Web, one at a time, each with its own build. Do not run
  Integration**: it runs once, alone, on master after the squash (§ 7). Four lanes share one machine and one dev
  PostgreSQL; parallel Integration runs left 152 `it_` schemas on 2026-12-02.
- **Every new part tests `editor.CanWrite`, never the page's `CanWrite`** (true in wording-only mode,
  `ATE.razor.cs:195`; build note 7, S10). `ActivityTypeWordingTests` gains a row per part: the wording-only mode offers
  none of it. A reader sees each part as words, never an editor and never JSON.
- **Every edit writes the payload through its model**, never as text (CLAUDE.md jsonb rule; F3). No lane edits a
  parser, `ActivityType`, `RefusalPlace` or a § 0 file (contracts "Never").
- **No drag, no per-keystroke behaviour, no JS**: every change on an explicit press or a `@onchange`; reordering stays
  Up and Down; moving between sections is an action (brief § 1 CONSTRAINTS).
- **Focus after every action** as the boards place it (`R3-0-spec-4` § 7; the blue ring on each board), through the
  page's `_focusId`; an in-place status line is named by the focused heading's `aria-describedby` (S22).
- Words from the boards and `R3-0-spec-2`; a word no board draws goes into your notes' "NEW words" with what it
  replaces (contracts § 6). Commits `feat(activity-types): … (T420)`, each ending with `Co-Authored-By: Claude Opus 5.5
  <noreply@anthropic.com>`. Notes in `design/flows/21-builder-editors/build-lane-<x>-notes.md`.
- **Name in your report every runbook line whose Expect your change alters**; do not edit the runbook (lane W does).

**Review size** (CLAUDE.md § Multi-agent workflows; the plan § 4): **lanes A and C write a DSL through their models and
get two Sonnet reviews** (one on the code and the model round trips, one on the page against the boards); **lanes B and
D get one** (code and page together). A lane's implementer fixes its own review's findings (resumed, not a new agent);
a second round only for a must; never a third without the operator.

### Lane A "conditions and Move to section" (`t420-a`): two Sonnet reviews

**Boards:** R3-A01–A05, A05b, A07–A18, R2-A06; R3-B01–B04; R3-G02's condition and moved-field lines. **Items:** Q3–Q6,
Q12 (Form), Q16, Q17, Q20, Q22; T1–T5, T7; A4 (the editor's half), A5, A9, A10, A11, A12; M10, M11; S1, S2, S3, S5
(check), S7, S11, S14, S16, S17, S19 (A16, A17, A13), S20, S22, S25, S30, S32, S38; N4, N6, N7, N8, N10, N11, N15, N16,
N23 (Value).
- **The Shown part** (`ConditionPart`), last in a field's and a section's editor (T1): legend Shown, the inner "Show
  this field/section" legend visually hidden (N11); Always / Only when… radios; each condition a
  `fieldset.condition-row` with legend "Condition ‹n›" (S16) holding Field, Test, Value, Remove (Remove numbered:
  "Remove condition 2 of Supervising consultant"); "all of these hold" / "any of these hold" from two rows (Q4); the read
  line; Add a condition. **The Field picker** by label (T324), the key in brackets as Form settings do, leaving out the
  field itself and its section's own fields (T4); a section's picker likewise its own fields. **The Test list** per
  type from `ShowIf.OperatorsFor` in T2's words ("is", "is not", "is filled in", "is not filled in", "is more than",
  "is less than"; Multi-choice "includes", "does not include"); set-only types (User, Procedure reference, File,
  Signature) and the DSL-only types (DateTime, Checkbox, Rating, Markdown) "is filled in" / "is not filled in" only (S7,
  S30). **The Value input** per type: a Choice's options as a select (stored value, shown label; "Choose a value",
  N23); Number, Scale and Likert a number; an EPA by `PAED-001 — ‹title›` from the preview's `EpaOptions` (stores the
  id, N7); Text exact, never trimmed (N6); none for the set tests ("No value: this test needs none.").
- **The read** (Q3, Q4, Q17, Q20): on the closed row under its meta line, in the editor, and in a reader's View;
  "Shown always." on Always (S17); the option's label for a stored value; ", or is blank" after an "is not"; the section
  in brackets only for a shared label; the "A and B" join (S38). **The never-all-hold warning** (A12, M11): a warning
  `Alert` inside the editor, standing text, on two "is" rows naming one field or "is X" beside "is not X", for Choice,
  Text, Number, Date, Scale, Likert and EPA, never Multi-choice "includes". **Always keeps the rows** until Save draft
  (S20, R3-A05b, its line). **The kept rule** (Q12, R3-A11–A14): a rule deeper than one level read as a nested
  `ul.kept-rule` (`role="list"`, N8), "Edit this rule as JSON: ‹label›" (a per-owner JSON box, `kj-…-json`, S-1, S25),
  "Replace it: the rule on ‹label›" (the one-level editor, empty) and "Put back the kept rule on ‹label›"; its parse
  error placed at the box (Q22's built words).
- **The preview's hidden line** (T3, A12): "Hidden now by its condition: ‹labels›." under h2 Live preview, outside
  `ActivityForm`, standing text, computed by `ShowIf.Holds` on the preview's working data, which the page reads through
  `ActivityForm`'s existing `DataJsonChanged` (`ActivityForm.razor:526`). `ActivityForm` itself is not changed; the
  filing page is unchanged (`BuilderPreviewParityTests`).
- **Move to section…** (Q6; `MoveToSectionPart`): the field editor's Section part, a select of the other sections and
  "Move to ‹section›"; the field lands at the end of the chosen section, its editor open, the focus on its h4 with the
  status line named by `aria-describedby` (S22, T7); the help's NEW last sentence "A field with no rule of its own takes
  its new section's rule and condition." (S1); a field alone in its section offers no Move and says why (A10); a
  one-section form the part's sentence alone (R3-B03). Keys never change (keys are global, Q6).
- **Publish warnings** (`BuilderPublishWarnings.Form.cs`): a changed or added condition by label and option label
  (S11); "Field 'X' moves from 'A' to 'B'." (Q16); "Field '‹label›' moves into '‹section›', whose ‹rule | condition› it
  now follows." (S1, A11); "Field '‹label›' is the form's rating field, and its condition can now hide it: an activity
  may be completed without it." (S11, `RatedEvidence.cs:482–486`).
- **Wording-only** (R3-A18): Shown read as text, none of the part, no Section, no Move.
- **Tests:** `ConditionPartTests` (each type's tests and value input; T4; add, remove and their focus; the join from two
  rows; Always keeping rows; the kept rule's three actions and its parse error placed; the warning's cases incl.
  Multi-choice), `ConditionReadTests` (Q17, Q20, S38, the option label), `MoveToSectionTests` (lands at the end, keys and
  conditions and settings kept, focus, the one-field and one-section sentences), the Publish warning tests (a moved field
  never "removed"; the three NEW lines), `BuilderPreviewParityTests` extended (a group, a condition naming a field in a
  hidden section, an "is not" on a blank field: preview, filing page and `SchemaValidator` agree), `ActivityTypeWordingTests`
  and `ActivityTypeReaderTests` rows, `RowNamesTests`/`AccessibleNamesTests`/`IdReferencesTests` rows.
- **Runbook (lane W writes):** **1.27b new** (Supervising consultant shown only when Audience is Registrars; Save
  draft; `R3-0-steps` with the brief's Q14 values); **3.18b new** (Dr du Plessis chooses Registrars: Supervising
  consultant appears). **Expects changed:** 1.27 (each editor ends with Shown, a field's with Section), 1.30 (version 1
  carries 1.27b's condition), 3.18 ("five fields, a sixth, Supervising consultant, shown only for Registrars"), 6.14a (the
  MSF type offers no Shown or Section), A.7.9 (the outline's rows unchanged).

### Lane B "the credit editor" (`t420-b`): one Sonnet review

**Boards:** R2-E01, E02, E07, E11, E11b; R3-E03–E06, E08–E10. **Items:** Q11, Q12 (Credit), Q1 (Credit's half), T13;
S6, S19 (E08, E09), N2 (with § 0), N12 (Credit's one editor).
- **The rules as cards** (`CreditEditor`): "Credits nothing." with its line, or one `.detail-card` a rule, h3 "Rule
  ‹n›" (T13), its sentence (the read, `ActivityTypeReadout.Credit`), Edit and Delete named for it ("Edit credit rule 1");
  the editor in place: Counts (a whole number from 1, "A whole number, from 1."), Matches through a read-out "EPA
  (epa_id), the form's EPA field setting" (never a choice), Level from (the form's Scale fields by label, or "No
  level"; an unbound Scale field "‹label› (‹key›), no scale" with its help, S6). **Add a credit rule** `aria-disabled`
  with its reason as text until the form has an EPA field setting (Q11, R2-E02). One editor open at a time (N12).
- **Kept cards** (Q12, S6, R3-E06, R2-E07): a fixed level, a literal item (its name by id: the editor query's
  `CurriculumItemNames`, lane B's stub partial; the built id sentence where none is found), a `curriculum_item_field`,
  both level properties: the sentence where Wombat has one, else "Kept as written: ‹the property›.", and "Wombat keeps
  this rule as written. Change it under Edit as JSON."
- **Edit as JSON** on Credit (`BuilderJsonDisclosure`, § 0; R3-E10): closed as the tab opens; open, the JSON is the one
  source and the cards a read ("You are editing the JSON below. Close it to edit the rules, which then read it.").
- **Refusals** (§ 0's words, lane B's places): Level from (refusal 7, R3-E08), the card (refusal 8, R3-E09), Counts
  (S6); the refused card `.detail-card.is-refused`.
- **Publish warnings** (`BuilderPublishWarnings.Credit.cs`): a rule added, removed or changed, by its sentence.
- **Tests:** `CreditEditorTests` (the cards, Add's reason, Counts and Level from, the kept cards round-tripped unchanged
  through a save, one editor open, focus), refusals placed, the warnings, the wording-only and reader rows.
- **Runbook:** **1.29 rewritten** ("Credits nothing." with Add a credit rule offered, KGK having an EPA field setting;
  "Credit rules JSON" only under Edit as JSON, which no step opens). **Expects changed:** 1.25 (Mini-CEX's credit read
  unchanged for a reader; check the words), 6.14a (the MSF type's Credit a reader's, R2-E11b).

### Lane C "the workflow editor" (`t420-c`): two Sonnet reviews

**Boards:** R3-D01–D18, D20–D22, R2-D19, R3-G03; R3-G02's removed-state line. **Items:** Q1 (Workflow), Q2, Q7, Q8,
Q19; T6, T8–T12, T14 (the editor's half), T19, T20; A1, A2, A3 (places), A8; M3, M7; S5, S8 (places), S9, S18, S19
(D06, D10–D12, D14, D21, D22), S23, S24, S29, S35; N3 (places), N5, N9, N12, N14, N17.
- **States and Moves** (`WorkflowEditor`; Q8): two captioned `DataTable StackWide` tables (".workflow-readout", stacked
  from 1150px by § 0's S3), each row Edit and Delete named for it, the editor in place as two `tr.is-editing` rows.
  **A state:** Key (help), Label, Final (a checkbox; ticking it on a state holding a rule clears the rule and says so
  until the next change, unticking before Save draft restores it: A2, S5), "Who may write the form in this state" with
  `ActorRuleInput` (none on a final state), its reads "Nobody: it is final.", "Nobody: no move leaves it." or the usual
  (T8, `Workflow.WritersIn`). **The start select** above the tables. **A move:** Key (help; its label made from the key,
  as built), From as checkboxes of the non-final states (T14: a final state not offered; the line why), To a select,
  "Who moves it" with `ActorRuleInput` and its help ending "… + for both." (Q19), **"Fill with" chips** (Q7, NEW: a
  `role="group"` `aria-labelledby` its visible label, N9; each fills the input, replaces its text, says "It replaced:
  ‹text›." until the next change, and moves the focus to the input: T6), "A note is required", "Fields required" as
  checkboxes by label, "How much of the form it checks" as three radios. **Add state** ("New state", `state_‹n›`) and
  **Add move** (`move_‹n›`), editor open, Key focused (T19). Delete asks nothing; a state a move names is refused at
  save, placed (Q8). **Renaming a state's key** renames it in the start and every From and To (T9; N5: nothing filed
  changes). **One editor open at a time** across states, moves and Edit as JSON (N12).
- **The derived diagram** (Q2, A1, M3, S24; `WorkflowDiagram` with a pure C# `WorkflowDiagramLayout`): under the tables,
  a writer's only, never stored; hand-drawn SVG (`role="img"`, its own `aria-label` "Workflow: ‹start› to ‹the final and
  end states›"; the figcaption the note); **left to right when its columns fit the card at 1:1, else top to bottom**,
  never scaled, never scrolled, with A1's numbers (box, pitch, lanes, a move back in its own lane, each move's name once
  per arrow); undeclared states not drawn. The card's width is not known on the server: **the layout is chosen by CSS**,
  both drawings rendered and one shown by a container query on the card (the sweep measures where each turns;
  `R3-0-check-2`'s table is the target). If both drawings cannot be kept to one accessible name, say so and stop.
- **Edit as JSON** on Workflow (§ 0's disclosure; R3-D13, D14): the six states of `R3-0-spec` correction 6.
- **A reader's Workflow** (`WorkflowReadout`): "States, as saved" (T20; the DTO's `WhoMayWrite`), above "Moves, as
  saved"; no diagram, no JSON. The MSF release's from its seed (M7, R3-D20).
- **Publish warnings** (`BuilderPublishWarnings.Workflow.cs`): a removed state ("activities already filed stay on
  their version, in their state", T11), a removed or changed move.
- **Tests:** `WorkflowEditorTests` (each editor's controls and focus; Final clearing and restoring; the rename cascade;
  the chips' replace line; From without final states; add and delete; one editor open), `WorkflowDiagramLayoutTests`
  (KGK's, Mini-CEX's, procedure_log's one state "Logged to Logged", a 12-state 20-move fixture: no box overlaps, every
  declared state drawn once, each move's name once, both directions' widths as A1's numbers give them), the reader's
  States as saved, refusals placed (S19's targets), `ActivityTypeWordingTests` and reader rows.
- **Runbook:** **1.28 rewritten** as editor interactions (`R3-0-steps` task 5: Edit state Submitted to `logged`/Logged,
  Final; Add state `cancelled`/Cancelled, Final; Submit to `log`, a chip; Add move `cancel`, Draft to Cancelled, formats
  only; the slip typed in Cancel's Who, refused with today's words at the move, fixed with a chip; Draft's Who read as
  the usual; the Do does not open Edit as JSON). **Expects changed:** 1.25 (Workflow gains "States, as saved",
  Requested "The person Assessor names"), 6.14a (the MSF type's Workflow a reader's, R3-D20), A.7.9 (both tables stacked
  at 390, 44 px, R3-G03); A.7.14 unchanged (the diagram's strokes and the chips are existing token pairs; the sweep
  checks).

### Lane D "the copy, the name rule and Repeat" (`t420-d`): one Sonnet review

**Boards:** R3-F01, F05–F11, F13, F14, R2-F02, F03, F04, F06b, F11b, F12; R3-C01–C07. **Items:** Q9, Q10, Q15, Q18, Q21;
T15–T18; A6, A7; M1, M5, M9; S12, S13, S21, S27, S33, S34; N18, N19 (check), N21, N22, N26; check S-6.
- **The copy dialog on the list** (`CopyTypeDialog`; R3-F01, F11, R2-F02–F04, F12): "New from an existing type…"
  beside New activity type (`aria-haspopup="dialog"`; `aria-disabled` with its reason when nothing qualifies, T15); a
  `ConfirmDialog` with a field: "Copy which type?", a select of the list's own rows (build note 17: the list DTO's id,
  name, owner, published version, system-managed; no new query), `optgroup`s by owner, only published, not
  system-managed types; "Choose a type to copy." refused at the field; Copy goes to `/new?from=‹id›`; Cancel and Escape
  back to the trigger. The body's "the College of Paediatricians of South Africa" (Q21), and the list's subtitle with
  "the" (`ActivityTypesListWords.cs:51`).
- **"Copy to a new type"** (`CopyToNewTypeAction`; R3-F10, T16): an `a.btn.btn-outline` in the header of a published,
  not system-managed type, a reader's too; **a guard when the page holds unsaved edits** (S12 d).
- **`/new?from=‹id›`** (build note 15; Q18; S12): `GetActivityTypeEditorQuery.CopyFromId` (§ 0's parameter; lane D's
  `.Copy.cs` partial): the source read as the chooser would offer it (the list's rule), refused as Unavailable when
  system-managed, unpublished or not on the caller's list; **only `Published*Json`** (T17: every property of the
  published version; not instrument, key, scope, description or Active); key blank, Name "‹source› (copy)", Active
  ticked, scope the caller's first writable (a read-out for one scope; 6.14a's radios for two, S27); "This tool is" with
  a "Choose what this type is" state apart from "Not a WBA instrument", required ("Choose what this type is." at the
  field), ToolHelp as built without "(T179)" (M5, N19); the info Alert "A copy of …" (R3-F05); a `?from` change on the
  same component reloads (S12 e). Nothing saved until Save draft; the first save as flow 17's (`ActivityTypeCreated`).
- **The name rule** (T18, build note 16, S13; R3-F14): `SaveActivityTypeDraftCommand` refuses, beside `KeyTaken`, a name
  another type **the caller can read** already holds (the list's projection; the type itself excluded; trimmed,
  case-insensitive; full-mode saves only; no unique index), at Name, its words naming that type by key and owner.
  `ActivityTypeFieldMessages.NameTaken`. The limit is T423's.
- **Repeat this section…** (Q10, Q15; `RepeatPanel`, a `.detail-card.note-panel.note-panel--form` in the section's
  editor, h5 "Repeat ‹section title›", Cancel `.btn-quiet`: A6, S21, M9): "How many times" 2–10 ("Write a whole number
  from 2 to 10."), the list of titles and keys it will write, the Required line ("The first copy keeps each field's
  Required; the others are optional, as QI Project holds them. A condition inside this section that names one of its
  fields names that copy's field."), the button "Repeat N times" once the number is accepted (S-6, N18). **Refused
  before anything is written**, under How many times, no summary, no tab count: a key it would write that another
  section holds (section or field, M1); a form setting in the section (A7's one sentence, S34); **every outside
  reference to a field it would rekey** (Q15: a condition, a move's Fields required, a move's or a state's Who, a section's
  or field's Who, a credit rule's Level from), one line each, read through § 0's `BuilderFieldReferences`. Writes N
  ordinary sections ("‹title› n", `‹key›_n`, `‹key›_n_‹field›`), conditions inside renumbered per copy (through
  `ShowIf` leaves); the focus on the first copy's h3 with the status line (S22, T7). A section's only-field and
  wording-only rules as lane A's.
- **Tests:** the dialog (the list's rows only, optgroups, the unavailable trigger, Cancel's focus), the `?from` read
  (Q18's four refusals as Unavailable; published payloads only; T17's fields), the first save, the name rule (an
  ordinary save and a copy; itself excluded; case and spaces; a type the caller cannot read ignored),
  `RepeatTests` (qi_project's exact shape from a four-field section; each refusal; renumbered conditions; focus), the
  wording-only and reader rows.
- **Runbook:** **1.27c new** (KGK QI Project, `kgk_qi_project`, a section PDSA cycle `pdsa` of four required Long text
  fields Plan, Do, Study, Act, repeated 3 times into qi_project's shape; Save draft; nothing published); **1.32 new**
  (Prof Mbatha copies KGK Teaching Session Log to `kgk_case_presentation_log`, "KGK Case Presentation Log", Not a WBA
  instrument; Save draft). **Expects changed:** 1.24 ("New activity type is still offered" gains the second action),
  1.25 (the header's "Copy to a new type"), 1.26 (the list's second action; the default draft unchanged), 1.27 (a
  section's editor ends with Repeat this section…), 1.31 ("24 activity types.", Prof Mbatha's two first, "2 of 24 activity
  types match “KGK”."), 6.14a (Dr Kruger's header offers New from an existing type…; the dialog's 20 types; the
  subtitle with "the"; no Copy on the MSF type; Prof Mbatha's count after 1.32, 25).

## 6. Lane W "the documents and the runbook" (`t420-w`, after the merge of A–D)

One Opus agent, then one Sonnet review together with the sweep (§ 7). Words only from the lanes' notes, the boards and
`R3-0-steps`; every Actual is the replay's, never written ahead.
- **DESIGN.md:** `round-2-review.md` § "DESIGN.md changes" 1–12 written into § Builder layout (the outline, Who fills it
  in, Workflow and Credit, T407's paragraph, § Builder header), § Form system (refusals, a form in a note panel),
  § Table system (stacking, a row holding its editor), § Button system, § Accessibility, § Alerts, § ConfirmDialog, with
  `R3-0-spec-3` § 5's two lines; the banner line for flow 21; § app.css section order's flow 21 headings. The lanes'
  departures folded in.
- **CUSTOMIZATION.md:** § Builder scope rewritten from `T019-builder-plan.md` (what is built, what is later); § Schema
  format's show_if (groups, depth 3, the operators, ", or is blank"); § Workflow format's new refusals.
- **The runbook** (`execution/knowledge/scenario-paediatrics/`): `act-1-setup.md` 1.24–1.31 Expects as each lane's list
  above, 1.28 and 1.29 rewritten, **1.27b, 1.27c, 1.32 new** (the runbook's `A.1.8a` form; `ScenarioRunbookTests` must
  accept the ids); `act-3-operations.md` 3.18's Expect and **3.18b new**; `act-6-catalogue.md` 6.14a;
  `appendix-cross-cutting.md` A.7.9 (A.7.14 checked, unchanged); `states.md`'s `activity-type-edit--*` and
  `activity-types-list--*` rows kept by name and their words refreshed, new rows "Not yet captured (T420)" for the new
  states (a condition, the warning, a kept rule, Move's status, Repeat's refusals, each workflow and credit refusal, the
  copy dialog, the name taken); `coverage.md`'s rows (Move to section, a credit rule written through the editor and a
  College copy stay Illustrations). The word search of `R3-0-steps` ("replace the Workflow JSON", "Workflow JSON", "laid
  out by Wombat", "Credit rules JSON", "a state's editable_by stays in the Workflow JSON", "New activity type is still
  offered", "New activity type is offered") over the whole runbook.
- `design/flows/21-builder-editors.md` § 8 kept in step (`design/tools/sync_verbatim_steps.py`, then
  `check_verbatim_steps.py` and `check_flow_completeness.py` exit 0); `ScenarioRulesTests` and `ScenarioRunbookTests`
  green.
- **The design system's records for version 63**: the list in `round-2-review.md` § "Design system re-sync", each
  record's changes written out from the build as it is, into `build-lane-w-notes.md`; published at step 8, after the
  replay (§ 8).

## 7. Merge, render sweep, reviews, Integration, squash

1. **Merge** A, B, C, D into `t420` (each after its own review). A compile break one lane's merge causes in another's
   test is the integrator's to mend, minimally, named in `build-review.md`. Then lane W on `t420-w`, merged.
2. **The render sweep** (the integrator): restore `recovery/scenario-t403-post-act6.dump` into a scratch
   `wombat_scenario_t420_sweep` (never the 5080/5180 apps' databases), start the merged build on 5181, let the
   migrations run (none new), and walk the builder by Playwright as Prof Mbatha, Dr Kruger and `devadmin` at **1280, 1150,
   1100, 1024, 900, 768, 641, 640 and 390**: a page's `scrollWidth` equal to its `clientWidth`, every
   `.table-container`'s too; every control 44 px below 641px; the Form tab with a condition editor open from 900 to
   1100 (S-4); the workflow tables against their container from 900 to 1250 (S3's 1150 stack); the diagram on KGK,
   Mini-CEX, procedure_log and a 12-state fixture, its turn from left-to-right to top-to-bottom against
   `R3-0-check-2`'s table; contrast of the diagram, the chips and the refused stripes; each page's text against
   `boards-text.md`, brackets aside, every difference a lane's NEW word or a defect. Recorded in
   `design/flows/21-builder-editors/sweep.md`; a fault fixed in the owning lane's file on `t420` and named.
3. **One Sonnet review of lane W and the sweep's renders** (pages and runbook): the Expects against the renders and
   `R3-0-steps`, the NEW words with what each replaces, DESIGN.md's twelve changes against the build. Its findings
   fixed by the lane W agent or the integrator; no new agent.
4. **Squash** `t420` onto master as one commit, `feat(activity-types): the builder's editors, flow 21 (T420)`.
5. **Integration, once, alone, on master**, after the squash and before the replay: `dotnet test
   tests/Wombat.Integration.Tests/Wombat.Integration.Tests.csproj -c Release` with nothing else running against the dev
   PostgreSQL. A failure is fixed on master as its own commit and the suite re-run alone. If a run is killed, drop the
   leftover `it_` schemas (memory: `integration-suite-one-at-a-time`). Record the six counts.

## 8. The replay and the re-sync

- **The replay** (brief § 7; P2 sets its size): the steps 1.24–1.32 with 1.27b and 1.27c, 3.18 and 3.18b, 6.14a, A.7.9,
  A.7.14, every Expect as lane W wrote it, every Actual the replay's own. Checks the design adds: a condition authored
  in the builder hides and shows the same field in the preview, on the filing page and on the server (3.18, 3.18b); a
  three-level rule survives a save and a reload; a moved field keeps its key and conditions; Repeat writes exactly
  qi_project's shape; a copy carries no `SystemManaged` and no instrument unless chosen; 390 and 768 with nothing
  sideways. Re-capture `states.md`'s `activity-type-edit--*` and `activity-types-list--*` keeping their names, and the
  act captures the rewritten steps name; `check_baseline_paths.py` at missing 0.
- **The re-sync, version 63** (`round-2-review.md` § "Design system re-sync"): ActivityTypeBuilder, ActivityTypeOutline,
  ActivityTypeReadouts, ActivityTypes, ConfirmDialog, RefusalSummary, FormField, Button, DataTable, Alert, ActivityForm,
  TabBar, README and `design-system.json`; and **caught up** on T401's Status sections, T390's pager, T418's input,
  T407's wording mode and T385's whole dates. Not re-synced: tokens, Icon, PageHeader, the shell. One Sonnet review of
  the published records against the code. Then BRIEF § 11's flow 21 lessons.

## 9. For the operator

- **P1. Go, and its cost (before § 0).** The build is **15 agents** (CLAUDE.md: say the cost first): § 0 (Opus) with
  two Sonnet reviews **before the lanes are cut** (*recommended*: every lane builds on its DSL shape, refusal kinds and
  models; a fault found after the merge would be mended in four branches); lanes A and C (Opus) with two Sonnet reviews
  each; lanes B and D (Opus) with one each; lane W (Opus) with one Sonnet review of it and the sweep; the integrator does
  the merges, the sweep, the squash and the one Integration run. Six Opus, nine Sonnet; lane fixes are made by the lane's
  own agent, resumed. Then the replay (P2) and the re-sync (one Opus, one Sonnet). Say "review § 0 with the lanes" to
  save the two § 0 reviews (13 agents) and take the risk above.
- **P2. The replay's size (after the squash; asked then).** Every new step is in act 1 and two later steps depend on it
  (3.18b on 1.27b's condition; 6.14a's count on 1.32). *Recommendation:* a fresh database through acts 1, 2 and 3 (three
  Opus act agents: act 1 with the new steps, act 2 as written, act 3 to its end with 3.18b), then 6.14a, A.7.9 and A.7.14
  played on that database by a fourth (the builder's and the list's steps read nothing acts 4–6 write, but for 6.14a's
  own draft), and one Sonnet for the captures: **five agents**, every difference from the T403 Actuals an Actual, not a
  regression. Say "fresh" for the whole story (seven act agents and one: eight).

## 10. Not verified for this plan

- That a container query can choose between two rendered SVGs with one accessible name exposed (lane C's diagram;
  `display: none` on the hidden one should keep it out of the tree; the sweep checks with a screen reader's tree).
- That `DataJsonChanged` fires on every preview change the hidden line needs (a select, a radio, a typed value on
  change), not only on some (lane A's test).
- That `ScenarioRunbookTests` accepts "1.27b", "1.27c" and "3.18b" as step ids (lane W).
- Every px figure on the boards (the canvas's, unrendered by the check): the sweep measures; the build's render is the
  record.
- The suites' counts since the drain's 958/4994/1266/58/5139/597 (T421, T418, T407 have moved them): § 0 records them.
