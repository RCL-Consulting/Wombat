# T420 lane C: the workflow editor (built, deviations, words, what DESIGN.md must say)

Branch `t420-c` (worktree `C:\dev\Wombat-t420-c`), from `t420` at `82f7e796`. Boards R3-D01 to D18, D20 to D22, R2-D19,
R3-G03; items Q1 (Workflow), Q2, Q7, Q8, Q19; T6, T8 to T12, T14, T19, T20; A1, A2, A3, A8; M3, M7; S5, S8, S9, S18,
S19, S23, S24, S29, S35; N3, N5, N9, N12, N14, N17.

## 1. Built

| Part | Where |
|---|---|
| The model's edits: the one editor open (N12), Add state `state_‹n›` "New state" / Add move `move_‹n›` (T19), Delete (Q8), the key rename into the start and every From and To (T9, N5), Final clearing and restoring a state's rule (A2, S5), the chips' fill and "It replaced" (T6), From and Fields required kept in table and form order, the containers' ids by key, holder and row (agreeing with `BuilderRefusal`), `TargetOf` / `OpenAt` for the summary's lines, who may write in words (T8, S9, mirroring `Workflow.WritersIn`) | `W/BuilderWorkflowModel.Edits.cs` |
| The Workflow tab: states line; the start select `wf-start`; h3 States over the captioned table; Add state; h3 Moves over its table (the empty line, R3-D17); Add move; the diagram; Edit as JSON. Each row Edit/Done and Delete named for it; the editor in place as the next row's spanning cell, both rows `tr.is-editing`; refused rows `is-refused` with the words in a cell (S23, S35). The state editor: Key (help), Label, Final (help; A2's line), Who via `ActorRuleInput` (none on a final state). The move editor: Key (help made from the key), From as checkboxes of the non-final states (a refused final or undeclared tick kept), To, Who via `ActorRuleInput` with the "Fill with" chips in `After` (`role=group`, `aria-labelledby` its span, N9), How much of the form it checks, A note is required, Fields required by section (a missing key kept ticked). Edit as JSON open: the line, the tables a read, the diagram kept (R3-D13). A reader and the wording mode: `WorkflowReadout` alone | `W/WorkflowEditor.razor`, `.razor.cs` |
| The derived diagram: pure C# layout, two drawings (left to right, top to bottom), the figure's `wd-fit-‹n›` class and a container query choosing one; `role="img"` and `aria-label` "Workflow: ‹start› to ‹ends›" on both (S24) | `W/WorkflowDiagramLayout.cs`, `W/WorkflowDiagram.razor`, `.razor.cs` |
| A reader's "States, as saved" above "Moves, as saved", each row header the label with its key (T20, R2-D19, R3-D20) | `W/WorkflowReadout.razor` |
| The page's hooks: `WorkflowProblems` (the key rule below), `WorkflowTarget`, `OpenWorkflowPlace` | `W/ActivityTypeEdit.Workflow.cs` |
| Publish: a removed state (T11), a removed move, a changed move saying what changed | `W/BuilderPublishWarnings.Workflow.cs` |
| Words | `W/WorkflowEditorWords.cs` (NEW) |
| CSS: the figure a size container; `.wd-lr` hidden by default; four `@container` rules (260, 530, 800, 1070px) | `app.css`, `/* Flow 21: lane C (T420). */` … `/* end Flow 21: lane C */` |

`ActivityTypeReadout.Workflow.cs` needed nothing beyond § 0's `WhoMayWrite`.

## 2. Deviations (from the boards, the plan or the contracts)

1. **The row's refusal stands in a data cell, never the row header** (S23's rule, applied to every row): a state's in its
   "Who may write the form in it" cell (as R3-D11), a move's in its Fields required cell. R3-D06, D10, D12, D21 and D22
   draw a move's in the `th`; S23 says why not. The row's Edit/Done and Delete are described by it. Its id is
   `‹container›-row-refusal` (the built `FieldRefusal.Id` convention, as § 0's notes § 2.11 say for `-err`).
2. **The top-to-bottom drawing is laid out once, for the narrowest card (308 px)**, since the server does not know the
   card: two boxes a row where no move needs a lane and the drawing fits 308 px, else one a row. So at 1100 to 768 a
   workflow that does not fit left to right draws the 308-px form, not a wider re-flow (R3-D16 at 1280 draws 514 px; the
   build draws 308 px). Mini-CEX at 390 draws two boxes a row with no lane (R3-D15-390 drew one a row with three
   lanes): its rows by distance fit two a row and no move then skips a row.
3. **Lanes.** Left to right, a lane leaves the source's right side into the gap between columns, runs below the boxes
   and comes up the gap left of the target (A1 said "below the boxes"; the vertical drop from a box would otherwise cross
   the boxes under it). A move skipping a column takes a lane too. Top to bottom as A1 (to the right, 12 apart, from 14 px
   plus at most 56 px of name room, as 308 px allows).
4. **The drawing's choice is by CSS bucket, not by exact width:** the left-to-right width is A1's
   260 + 270 × (columns − 1) (wider only by a lane in the last gap), and the figure's class names the bucket (260, 530,
   800, 1070); more columns never fit and stay top to bottom (`wd-fit-none`). Both SVGs carry the one name; the hidden one
   is `display: none` (plan § 10's open question: the sweep checks it in a screen reader's tree).
5. **T11's line names no version number**: "State 'Cancelled' will be removed. Activities already filed stay on their
   version, in the state they are in." (R3-G02 has "version 1"). `WorkflowLines` is not given the version (§ 0's
   signature); the built pinned line under the warnings names it.
6. **A move's Who help** is `ActivityTypeEditWords.EditableByHelp` without its last sentence (Q19); the state's replaces
   that sentence with "Each section's and field's own rule still applies: a person must meet both." The boards' grammar
   text ("Blank for the usual. Otherwise: …") is not the build's (R3-0-spec-2 § 7: the build's own words go in its
   place), so neither ends "… + for both." as the boards do.
7. **A `field:` rule reads by label only for a person (User) field**; any other is "Wombat cannot put this rule in words;
   it is saved as written." with the rule as code (R3-D06), in the row and under the input. The input's read is the
   built one-line `EditableByUnworded` (no code after it: `ActorRuleInput.Reads` is a string).
8. **Close Edit as JSON is refused while the JSON does not read as a workflow** (R3-D14 "On Close … the region stays
   open"): the words under the box are `MalformedJson(workflow, line)` for bad JSON, else the parser's own message
   (structural refusals included: § 0's model does not parse a workflow the parser refuses), and the focus goes to the
   box. A stored draft whose JSON does not parse opens Edit as JSON (§ 0).
9. **Edit as JSON waits while a Who does not read as a rule** (build-s0-notes § 7.6): the toggle `wf-json-toggle` is
   `aria-disabled="true"`, described by `wf-json-waits`, and does nothing.
10. **Keys the ids cannot hold are refused before sending** (build-s0-notes § 7.7, PROPOSED, for review): a state's or a
    move's key with anything but ASCII letters, digits and `_`, at its Key, "Use only letters, digits and _ in a key."
    Every seed's keys pass. (`AddPageProblem` is called by § 0 without a row id, so only the control carries the words.)
11. **A blank key's model problem** (§ 0's `ProblemsBeforeSend` on a blank-keyed state's or move's Who) names
    `se-` / `me-` with no key, where the editor's container is `se-row-‹n›` / `me-row-‹n›`: such a line opens Edit as
    JSON. Rare (a blank key and a bad Who at once); § 0's file, not changed here.
12. **Server refusals of a stored draft.** A draft the parser refuses has no model, so its places land in the JSON. The
    editor's places (R3-D10 to D12, D21, D22, the start) are reached when the writer edits into them, as in the build:
    the tests do so.
13. **The row actions' words are in the markup** (`aria-label="@($"Edit state {name}")">Edit`), as
    `RowActionMarkupTests` reads a row action's name; Done carries `aria-expanded="true"` and `aria-controls` its
    container, Edit `aria-expanded="false"` alone (S18).
14. **The editor's ids are read at the press** (Edit, Done, a chip), so a key changed just before (its change runs first)
    does not leave the focus on a renamed id.

## 3. Tests

New: `TW/Admin/WorkflowEditorTests` (22: the default draft read as tables, Step 1.28 through the editor saved as KGK's
workflow, Final's clear and restore, the states' Who reads, Q19's help and the chips' group, the chip's replace line,
an unworded rule, Delete, one editor open and Edit as JSON, Close refused, Edit as JSON waiting, the key rule, refusals
4, 5, 3, 10, A3, 6 and the start at their places, a reader, the wording mode, the Publish lines),
`TW/Admin/WorkflowDiagramLayoutTests` (7: KGK, procedure_log, Mini-CEX from the seeds, a state apart, an undeclared
state, the 12-state 20-move fixture, a move back), `StylesheetRuleTests.Flow21` (one row: the container query), rows in
`ActivityTypeWordingTests` and `ActivityTypeReaderTests`.

Changed (expectations that followed the § 0 stub or the pre-T20 read, not weakened): `WorkflowReadoutTests` (the first
caption is now "States, as saved"; the moves' row header carries its key, R2-D19; two rows added),
`ActivityTypeRefusalTests.AFieldRuleOnAMove_…` (the line now opens Cancel's editor at Who moves it, R3-D06, where the
stub opened Edit as JSON). No Integration test added.

## 4. NEW words (no board draws them; for build-contracts § 6)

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

## 5. What DESIGN.md and the design-system records must say (lane W)

- § Builder layout "Workflow and Credit": the writer's two captioned tables, States (State, Kind, "Who may write the
  form in it", actions) and Moves (Move, From, To, Who moves it, Checks, Note, Fields required, actions), the row header a
  label over its key; Edit/Done and Delete a row; the editor in place as the next row's spanning cell, both
  `tr.is-editing`; one editor open at a time across states, moves and Edit as JSON; the start select above; Final a
  checkbox that clears a state's rule and says so; From as checkboxes of the non-final states; Fill with; Add state and
  Add move open their editor with Key focused; Delete asks nothing. The diagram under the tables: "Drawn from the
  tables", two drawings, the left-to-right shown where the card holds it (`wd-fit-‹n›`, a container query), else top to
  bottom laid out for 308 px; never scaled or scrolled; both SVGs one name. A reader's "States, as saved".
- § Form system, refusals: a workflow row's words stand in a data cell (a state's Who cell, a move's Fields required
  cell), never the `th`; the row's actions are described by them; the control's words are the same (S35).
- § Table system: the builder's workflow tables are hand-written (a row holding its editor), `.clinic-table--stack
  .clinic-table--stack-wide`, inside `.workflow-readout`; the empty Moves table keeps its header with one spanning row.
- § Button system: Fill with (`role=group`, `aria-labelledby` its visible "Fill with", each chip "Fill Who moves it
  with: ‹words›", replaces the text, focus to the input, "It replaced: ‹text›." until the next change); the waiting
  Edit as JSON (`aria-disabled` with its reason).
- § app.css section order: "Flow 21: lane C" after "Flow 21: shared".
- Records: ActivityTypeReadouts (the editor, the chips, the diagram and its fit rule, Edit as JSON's states incl. Close
  refused and waiting, the reader's States as saved); DataTable (a hand-written table holding an editor row); Button (the
  chips, the waiting disclosure).

## 6. Runbook

**1.28 rewritten** (`act-1-setup.md`; `sync_verbatim_steps.py` re-pasted it into flows 17 and 21; the three checks exit
0): Do through the editor (R3-0-steps task 5, with the slip in Cancel's Who fixed by a chip; Edit as JSON not opened);
Expect per R3-D01 to D07, D09; Note "The Actual below predates T420; the next replay records its own."; the JSON block's
lead now "The workflow Step 1.28 saves through the editor.". **Expects lane W must change** (not edited here): 1.25 (the
Workflow tab gains "States, as saved", Requested "The person Assessor names", and each row header carries its key);
6.14a (the MSF type's Workflow is a reader's, R3-D20); A.7.9 (both tables stacked at 390, 44 px, R3-G03). A.7.14
unchanged (existing token pairs). `states.md`'s `activity-type-edit--field-rule` row: the words now stand under Who
moves it in Cancel's editor, not under the JSON.

## 7. For another lane, and the integrator

- `app.css`: lane C appends its own block after § 0's; lanes A, B, D appending theirs at the end will conflict
  textually at the merge (keep every block, in lane order).
- The sweep: measure the diagram's turn (wd-fit buckets) against R3-0-check-2's table; the 12-state fixture top to
  bottom is 308 px wide (ten lanes, the name room narrowed to 34 px): check it at 390, and that long move names in a
  lane's stub do not run into the lanes.

## 8. After the two Sonnet reviews (no must; fixed on `t420-c`)

1. A state's key cleared no longer cascades "" into the start and every From/To: the key its references hold is
   remembered, and the next key typed renames them.
2. A rename onto a key another state holds merges nothing: the references stay under the remembered key (A3 refuses the
   duplicate at the save), and a later key moves them on.
3. A bad Who on a blank-keyed row: `BuilderWorkflowModel.ProblemsBeforeSend` now builds the container with `ContainerOf`
   (`se-row-‹n›` / `me-row-‹n›`), and `ActivityTypeEdit.GoToLineAsync` never opens Edit as JSON over a model that cannot
   write its JSON. **Both are § 0 files, edited at the coordinator's direction** (two small hunks).
4. Final's cleared line carries `role="status"`.
5. Forced colours for the diagram (lane C's CSS block): `.wd-move` CanvasText on a Canvas halo, `.wd-edge`, `.wd-box`
   and `.wd-head` CanvasText, `.wd-box--final` Highlight.
Nits: a move's From compared as a set in the Publish lines; the From fieldset no longer carries `aria-invalid` (its
words stay in its description). A renamed state or move still reads as removed (not done: matching by label would guess).
Suites after: Domain 1159, Application 5105, Web 5447; build 0 warnings.
