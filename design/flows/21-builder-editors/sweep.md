# T420 render sweep (flow 21, the builder's editors)

One Opus agent, on `t420` (from `63791a51`, lanes A–D and W merged), 2026-12-02. Plan: `build-plan.md` § 7.2, with
`build-merge-notes.md` § 5 and `build-lane-w-notes.md` § 6 "For the sweep and the replay".

## 1. What was rendered, and how

- **Database:** `recovery/scenario-t405-post-actA.dump` (the newest) restored into a new scratch
  **`wombat_scenario_t420sweep`** (dev PostgreSQL 16; left in place). No migration is new. The dump predates T420, so
  KGK Teaching Session Log carries no condition and credits nothing; the sweep built what it needed in the builder.
  Scratch-only changes: Prof Mbatha's and Dr Kruger's password hashes set to `devadmin`'s (so the sweep could sign in
  without the cast's passwords); `sweep_plain` (id 25)'s draft schema written by SQL to hold a two-level kept rule and a
  field of each type (choice, number, checkbox, multi-choice, date); sweep types 24–33 created by the copy flows.
- **App:** `tools/scenario-replay.ps1 publish` from the worktree, `start wombat_scenario_t420sweep 5181`, Development;
  republished after each fix. Stopped at the end.
- **Browser:** the Playwright MCP's Chromium, at 1280, 1250–1150, 1100, 1024, 1000, 900, 768, 720–641, 640, 412, 390,
  375, 360 and 320 px. This Chromium draws a classic 15px scrollbar, so a "390" viewport's page is 375px wide: the
  widths below a fit are a phone's less 15px (a desktop's, at 641–1280, are as a desktop has them).
- **Each check:** a script on every page and width: `scrollWidth` against `clientWidth` for the page and every
  `.table-container`; every element whose right edge passes the viewport; every button, input, select, textarea, `a.btn`
  and tab under 641px against 44px (checkbox and radio by their label); the tab bar's rows; the focused element after
  each press. Accessibility tree by CDP `Accessibility.getFullAXTree`; forced colours by `emulateMedia`.
- **Who:** Prof Mbatha (KGK's teaching log; a copy of QI Project from the list's dialog, four more to repeat the first
  save; the copy turned into one PDSA cycle and repeated three times; `sweep_plain`'s kept rule and every field type);
  Dr Kruger (6.14a's Multi-Source Feedback in wording-only mode; the list and its dialog of 20; Mini-CEX (Paediatrics) as
  a writer, its diagram, Copy to a new type with unsaved edits, the tab counts; QI Project as a reader, its Copy to a new
  type).

## 2. Faults found, and where they were fixed

| # | Fault (seen in) | Fixed in | Commit |
|---|---|---|---|
| F1 | **The never-all-hold warning was a hand-written `div.alert.alert-warning`** (`ConditionPart.razor`), which DESIGN.md § Alerts forbids. | `ConditionPart.razor`: `<Alert Kind="warning" Role="">` (standing text, no role: rendered `div.alert.alert-warning` with no `role`, `sweep/never-all-hold-alert-1280.png`). DESIGN.md's two notes now say so. Test `ConditionPartTests.TheBuilder_WritesNoAlertByHand` reads the builder's `.razor` sources (fails with the old line). | `06dc52eb` |
| F2 | **Every page with a Shown part open scrolled sideways, at every width** (1280: 1623 in 1265; 390: 467 in 375; `sweep/before-shown-part-sideways-390.png`). The part's visually hidden inner legend ("Show this field") took T188's `fieldset.form-group fieldset.form-group > legend { width: 100% }`, which outranks `.visually-hidden`; an absolute box's 100% is the page's. | `app.css`: `fieldset.form-group fieldset.form-group > legend.visually-hidden` keeps the 1px box. After: nothing sideways from 1280 to 390 with condition rows, Move and Repeat open. Test `NarrowLayoutTests.ANestedGroupsHiddenLegend_StaysOnePixel_SoNoPageScrollsSideways`. | `9328f160` |
| F3 | **A copy's first save landed on Form, one save in two** (from the list's dialog and from `?from=9` directly: 1 of 2, then 2 of 4). The navigation sets the parameters twice; the query supplier's pass came with `?from` gone and the id unset, and the copy's `SetParametersAsync` marked the page unread, so a blank new type was read beside the saved one, and whichever read ended last decided the tab. | `ActivityTypeEdit.razor.cs`: a pass whose address names a saved type while the id is unset is skipped; one read an address (id, `?from`), a read under way counting as read; the copy partial's override removed. After: 4 of 4 first saves on Details, "Draft saved." focused. Test `ActivityTypeCopyPageTests.ACopysFirstSave_ReadsItsNewTypeOnce_AndKeepsDetails` (a gated read; failed on Form before). | `6663c7c4` |
| F4 | **The top-to-bottom diagram overflowed its figure under 308px, and at 320 the page scrolled sideways** (KGK's 296px drawing in a 223px figure at 320, 270px at 641 beside the sidebar, 278 on a 360px phone; `sweep/before-diagram-tb-overflow-320.png`, `-641.png`). A1 laid it out for the card at 390 only. | `WorkflowDiagramLayout.TopToBottomNarrow` (one box a row, laid out for 238px: 320 less gutters and padding), drawn as `.wd-tb-1` where it differs; the figure's `wd-tb-narrow` and a `@container (max-width: 307.98px)` show it instead. One image is still in the tree. After: `sweep/after-diagram-tb-narrow-320.png`, `-641.png`. Tests `WorkflowDiagramLayoutTests.UnderA308PxFigure_ANarrowDrawing_FitsTheReflowWidth`, `ADrawingThatFitsTheReflowWidth_HasNoNarrowTwin`, `StylesheetRuleTests.UnderA308PxFigure_TheNarrowDrawingShows`. DESIGN.md § Builder layout says it. | `c9abdaad` |
| F5 | **A long move key widened the stacked Moves table past its container** (279 in 261 at 360, 279 in 268 at 641; `sweep/before-moves-long-key-360.png`). Stacked, a row is a one-column grid that S4's `break-word` does not shrink. | `app.css`: under 1150px the stacked row header's key breaks anywhere; unstacked keeps S4's `break-word`. After: no container over at 1280–360 (`sweep/after-moves-long-key-360.png`). Test `StylesheetRuleTests.AStackedWorkflowRowsKey_BreaksAnywhere_UnstackedBreakWord`. | `64b846fd` |
| F6 | **The 12-state fixture's long move names ran past its 308px drawing and were clipped mid-word** ("Withdraw the activity and clos"; `sweep/before-workflow-12-states-names-1280.png`). | `WorkflowDiagramLayout.FitNames`: each name cut with "…" to the room between where it stands and the drawing's edge (6.5px a character at 13px); the tables carry the words. After: no name past its drawing at 1280, 768, 390, 360 (`sweep/after-workflow-12-states-names-1280.png`). Test `LongMoveNames_StandWithinTheDrawing_CutWithAnEllipsis`. | `46f58f94` |
| F7 | **Copy to a new type left the focus on the body.** From `/9` to `/new?from=9` the builder is the same component, and `FocusOnNavigate` focuses the h1 only when the page's type changes; the pressed link went. (From the list's dialog the h1 was focused: another page.) | `ActivityTypeEdit.razor.cs`: an arrival at another address on the same page focuses the heading after its read, unless a result (a first save's "Draft saved.") takes it. After: `H1 New activity type` focused (`sweep/after-copy-arrival-focus-1280.png`). Test `CopyToANewType_ArrivesWithTheFocusOnTheHeading` (failed before). | `e3bb03b2` |
| F8 | **An empty condition row's Test drew blank** (no option selected until a field was chosen; `sweep/before-empty-row-test-blank-1280.png`; R3-A14 draws "is"). | `ConditionPart`: the select shows the first test it offers while the row's Test is unset, as a field's choice arrives. Test: `R3A02_OnlyWhen_…` now asserts it (failed before). DESIGN.md's Value line corrected to the built decimal text input. | `6c9cb60b` |

Web suite after the fixes: 5,598 passed.

## 3. Checked and held

- **Nothing sideways at 390** on Details, Form (outline, field and section editors, condition rows, Move, Repeat panel
  with its refusal), Workflow (tables stacked, state and move editors, Fill with, the diagram), Credit (editor, refusal),
  Publish, the copy page and the list's dialog, after F2, F4 and F5. **320** holds too, but for the 12-state fixture's
  narrow drawing (§ 4).
- **44px below 641:** no control under 44px at 640, 390, 360 or 320 on any page above, the radio and checkbox rows by
  their labels (lane A's `.shown-part`, `.section-part` rules hold). The condition rows' selects are 38px from 641, as
  the rule says.
- **Five tabs in one row at 390 (A.7.9):** one row at 320–1280 with three counts showing ("Details 1 problem",
  "Workflow 1 problem", "Credit 1 problem"), each tab 44px; `sweep/tabs-with-counts-390.png`. A reader's four, one row.
- **Focus, as DESIGN.md says:** Edit → the editor's first input (Field key, Section key, the state's and move's Key,
  Counts); Done → its Edit; Only when… and Add a condition → the new row's Field; Delete section → the next section's
  Edit; Delete credit rule → Add a credit rule; Move → the field's `h4`, described by "Moved to PDSA cycle 2, at its
  end."; Repeat 3 times → PDSA cycle 1's `h3`, described by "Wrote 3 sections: PDSA cycle 1, PDSA cycle 2 and PDSA cycle
  3. Nothing is saved until Save draft."; a refused Repeat → its input, `aria-invalid`, described by its refusal first;
  Final with a rule → stays on Final, described by "Final removes its rule, role:Assessor: … Untick Final before you
  save to keep it." (unticking puts the rule back); a Fill with chip → the input, its read "Reads: … It replaced:
  subject."; Edit this rule as JSON → its box, Close the JSON → the toggle; Replace it → the new row's Field, Put back →
  Edit this rule as JSON; Edit as JSON's close with bad JSON → the box with its words; a refused save → the summary, and
  each summary link → its control (the tool select, `kj-row-0-6-json`, `re-1-counts`); the list's dialog → "Copy which
  type?", Escape → its trigger; the unsaved-edits question → Keep editing, which returns to Copy to a new type.
- **The copy page's arrival focus (judged):** from the list's dialog the h1 "New activity type" takes it, the core
  page's, as DESIGN.md says (R3-F05's Key focus is not built). Kept: the h1 is followed by the standing "A copy of …"
  notice, the only words that say it is a copy, which a focus on Key would skip. Copy to a new type now arrives the same
  way (F7).
- **The hidden drawing is out of the tree:** CDP's tree holds one `image`, "Workflow: Draft to Completed, Declined or
  Cancelled", on Mini-CEX at 1280 (left to right), 900 (top to bottom) and 390 (the narrow one), with three drawings in
  the figure; Playwright's ARIA snapshot of KGK's figure the same, one `img`.
- **The diagram's turn against R3-0-check-2:** KGK (wd-fit-2) and Mini-CEX (wd-fit-3) left to right at 1280 (530 / 910,
  800 / 909), KGK at 1000–1150 too; top to bottom below. One difference: at 900 the figure is 529px (the board's 544),
  so KGK turns top to bottom there; the rule (left to right only at 1:1) holds. Mini-CEX's top-to-bottom drawing is 296
  (two a row), the board's 348 / 254; the layout tests hold A1's numbers. The 12-state fixture is `wd-fit-none`, top to
  bottom at every width.
- **Workflow tables against their container, 900–1250:** stacked to 1150, tables from 1151, no container over (S3).
- **Forced colours (emulated):** the diagram's marks in system colours, the final box in Highlight, names on a halo
  (`sweep/workflow-12-states-forced-colours-1280.png`, `-390.png`); the Shown part with the editing stripe
  (`sweep/form-shown-part-forced-colours-1280.png`).
- **The conditions editor:** Always / Only when…, one row then joins ("all of these hold" / "any of these hold"), the
  read under the rows ("Shown when all of: Audience is Registrars; Audience is Interns."), the warning (F1), each type's
  tests (text, long text, choice, date, EPA: is, is not, the filled-in two; number: those and is more than, is less than;
  multi-choice: includes, does not include; checkbox: is / is not with ticked / unticked), each Value (select of options,
  EPAs, ticked / unticked; date input; decimal text input; "No value: this test needs none."); Always keeps the rows
  ("Your condition is kept until you save the draft: …"); a section's condition, read under its head; the preview's
  "Hidden now by its condition: Notes and More." (form order); a kept rule two levels deep as a `ul.kept-rule[role=list]`,
  its JSON (`kj-row-0-6`, 23 lines laid out), an unknown operator refused in the summary ("Form, field Notes: …") and at
  the box.
- **Move to section:** its select, Move `aria-disabled` with "Choose a section to move it to." until chosen, "Move to
  PDSA cycle 2"; "Score cannot move: every other section's condition reads it."; one section's sentence on KGK.
- **Repeat:** the panel (`rp-sec-1`, `.detail-card.note-panel.note-panel--form`), its words, "Repeat" while refused (1,
  11: "Write a whole number from 2 to 10."), "Repeat 3 times" with the list once 3 is accepted, the three sections
  written with qi_project's keys (`pdsa_1` … `pdsa_3_act`, Required on the first copy only) and saved.
- **The copy:** the list's dialog (Prof Mbatha's 21 types in three groups, Dr Kruger's 20 and "the College of
  Paediatricians of South Africa" in its body and the list's subtitle, Q21); the copy page's notice, Name "QI Project
  (copy)", "This tool is" on "Choose what this type is" with "Not copied: …" leading its help, the refusal at the select
  and "Details: Choose what this type is." in the summary; T18's name refusal ("Another activity type, kgk_qi_sweep
  (Kgosi Kgari Teaching Hospital), is already named 'QI Project (copy)'. …").
- **6.14a, wording-only:** Save draft and Publish, the release notice, no Shown part or Section, a field's "Shown /
  Always" as text, Workflow and Credit a reader's (no buttons, no JSON, no diagram), no Copy; nothing sideways, 44px.
- **A reader (Dr Kruger on QI Project):** four tabs, View on every row, Workflow "States, as saved" / "Moves, as saved"
  and no diagram, Copy to a new type the one header action.
- **Publish:** "Field 'Supervising consultant' will be shown only when Audience is Registrars." after the save.
- **Words against `round-3/boards-text.md`:** R3-A01, A02, A05 (the warning), A13 (the kept rule), C01–C03 (Repeat),
  D01 (the workflow tab), E03 (the credit sentence), F01 (the list), F05 (the copy page), and Q21's dialog and subtitle,
  match the build, brackets and data aside (Who moves it reads the KGK data, "The registrar, or whoever filed it").

## 4. Left, for the replay or the operator

- **The 12-state fixture at 320px:** its narrow drawing is 274px (ten lanes, 12px each, past one-a-row boxes) in a
  223px figure, so the page scrolls 10px sideways at 320 (and is 36px past a 238px figure on a phone). Every real
  workflow measured fits (KGK, Mini-CEX, procedure_log). A narrower lane gap there is a layout decision (A1).
- **A move name is cut by an estimate** (6.5px a character); a name of wide capitals could still touch the edge.
- **Counts 0** does not hold Edit as JSON (0 is a whole number); the save refuses it ("Counts must be a whole number
  from 1."). Kept: the help's words say "whole number".
- **An unreadable stored Form draft** (a `show_if` value not a string, written by SQL) fails the whole page with the
  load error, not a place to mend it; not reachable from the builder, which writes strings.
- **The preview's hidden line** names sections and fields in form order ("Notes and More"), where DESIGN.md reads
  "sections by title, then the shown sections' fields"; the code's own comment says form order. The operator's call.
- **For the replay:** the condition row's Test and Value at 900–1100 on a real 1280 screen (here, Field and Test share
  a line from 1000 to 1100, Value under them, as R3-0-spec-4 § 8 says); the first save from a copy on Details (F3);
  `states.md`'s 19 new rows; A.7.9 and 6.14a's new Do clauses.
- **Scratch database `wombat_scenario_t420sweep` is left**, holding the sweep's types 24–33 and two cast accounts with
  the dev password; drop it when the replay no longer needs it.
