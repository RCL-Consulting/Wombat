# Flow 21 round 1: assessment (T420)

**Decided (the operator, 2026-12-02).** The pick is § 7's hybrid on A's frame: A's condition editor, A's "Section"
picker for Move to section in the field's editor, A's Repeat as a note panel with its refusals, A's Workflow tables with
editors in place, A's credit cards, and A's derived diagram (read-only, under the tables, drawn properly, S5); B's copy
chooser as a dialog with a field (no second new route, S6); B's kept-as-written rule with "Edit this rule as JSON" and
"Replace it" (S1). **C's "Fill with" chips are taken** (§ 7 item 3, Q7): common rules that fill T418's input under a
move's "who" in one press, the input kept for anything else, marked NEW. **Every § 8 correction (1–13) applies, and M1
and S1–S12 are fixed** (M1's Scope select is moot with C6 dropped; the copy's Scope is the read-out of 1.26 and Q9).
The operators follow T421's `D/Schema/ShowIf.cs`. Round 2's ask is `round-2-ask.txt`, beside this file.

Read-only, at HEAD `2308fc42`. Canvas "Wombat 21" (https://claude.ai/artifact/EHjQK7VWHXYoqprGFwXj5d, version
`1796218025-c375`, design system `1796124042-b386`). Boards: `design/flows/21-builder-editors/round-1/` (Main, Steps,
A1–A6, B1–B6, C1–C6, `canvas.json`, `f21r1.css`; every board's text and markup read). Against the brief
`design/flows/21-builder-editors.md`, the ask `round-1-ask.txt`, `execution/architecture/DESIGN.md` § Builder layout,
`design/BRIEF.md` § 11 and the code (`D/Activities/Workflow/ActorRuleWords.cs`, `WorkflowParser.cs`, the seeds). The
baseline captures were not opened. **Obs** = observed on a board or in the code. **Inf** = inferred.
Severity: **must** (the fidelity round cannot go out with it), **should**, **nit**.

## Summary

- **Pick a hybrid: A's frame, B's copy dialog and kept-as-written rule, C's "Fill with" rule chips offered to the
  operator as an option.** A keeps flow 17's pattern (a row, an Edit that becomes Done, the editor in place under it,
  four row actions) and writes every new part inside it. B's five-button rows and C's dialogs add something new at every
  row and every one-shot act. A also answers the most screens completely (§ 3, § 4).
- **No board breaks a decided question** (Q1, Q2, Q9, Q10). Three things are wrong enough to carry: C6 draws a Scope
  select for Prof Mbatha (M1); A has no answer to Q12 on the Form tab (S1); the step counts do not say what they count
  (S2). Everything else is a should or a nit.
- **Values:** every person, type, key, label, state and move on the boards comes from the brief, the steps or the
  seeds, or is marked SAMPLE or a bracket. A few unmarked values are in S13.
- **The mark** is the `/_blob/b03bc47d27dd2148ccc3a7bd2f501717` image on every board with a frame (Obs: two uses per
  board, desktop and phone; none on A6 and B6's single frames). No drawn disc. **No Bootstrap class, no hex colour, no
  `bi bi-*`** in any board or in `f21r1.css` (Obs, grep). The new classes are named on the Spec's row table; no new
  colour token (Obs, `f21r1.css` uses `tokens.css` variables).

## 1. The Spec board

- **Files first, as asked (Obs).** § 1 says "Opened and read: all of them. Could not read: none", lists all 23 captures
  and the nine seed files, and says that `1.31-4-types-390.png` was opened only at reduced size. It names the two
  predating captures (T418, T407). It lists the design system as v62 and the CSS read.
  Seed facts it used are right (Obs): Mini-CEX's Requested state carries `editable_by: field:assessor_user_id`;
  procedure_log's one `show_if` (`complication_details`, `not_equals none`); qi_project's Review move
  `role:SpecialityAdmin+scope:speciality`. `Reviewed` is a real qi_project state (`draft`, `submitted`, `reviewed`).
- It carries the components table (NEW N1–N14 marked), the DESIGN.md rules each structure changes, everything
  PROPOSED, DATA, the classes (W1–W7 canvas-only; N1–N14 named), the edge cases of the ask, an accessibility review and
  ten questions. The edge cases cover every one of the ask's (§ 8).
- **One answer the code gives** to its ask in § 8, "does the workflow parser refuse a move from a final state?":
  `WorkflowParser.cs` mentions `terminal` only to read and write it (Obs, grep: lines 48, 50, 196, 201), so no refusal
  was found. A final state with a move leaving it saves today. C's "Add a move is not offered from a final state" would
  be a new rule.

## 2. Decided questions and constraints, per structure

| | A · Rows and editors in place | B · List and editor panel | C · Forms open, dialogs |
|---|---|---|---|
| **Q1** JSON closed behind "Edit as JSON" | Yes (`details.json-disclosure`, closed, A4, A5). Says "opened, it is the one source until closed" | Yes (B4, B5, once each) | Yes (C4, C5) |
| **Q2** diagram in one structure only, read-only, under the tables | Yes, A only (`.workflow-diagram`, `role="img"` with a text alternative). It is a row of pills that repeats "Draft · start" for each move, so it is a list of edges and not yet a diagram (S5) | None | None |
| **Q9** as written | Header action and "Copy to a new type"; `?from=‹id›`. Adds a **chooser page of its own** at `/new?from` with no id (PROPOSED, not in Q9) | Header action opens a **dialog with a field**; type's page needs no dialog; `?from=11` | Header action opens New activity type with "A copy of a published type" chosen; a **Start from choice on Details** (a third place, and a rewrite of the page) |
| **Q10** N 2 to 10, flat keys, first keeps Required | Yes (A3): the list of titles, section keys and field keys it will write, optional after the first, the key collision and the form-setting-field refusals drawn | Yes (B3), the list only; no refusal drawn | Yes (C3), the collision in the dialog; no form-setting refusal |
| Design-system components named | Yes: PageHeader, tab-bar, outline, FormField, Alert, RefusalSummary, DataTable StackWide, note-panel | Same, plus ConfirmDialog, dialog with a field | Same, plus ConfirmDialog, dialog with a field, `choice-group` |
| NEW marked | Yes | Yes | Yes |
| 390 drawn, all six screens | Yes | Yes, but B4's phone is two lines of text and B5's is a stub | Yes, but C4 says "nothing stacks" |
| 44 px at 390 | `.wf-phone .wf-btnrow .btn{min-height:44px}` in the CSS; the full-width buttons draw it | Same; B's five-button row wraps to two lines on every row (B1's own note) | Same |
| Reader of procedure_log's condition (Screen 1) | A1: "Shown when Complication is not None." | B1: same, no Move… and no Repeat… | **Not drawn** (S4) |
| Wording-only offers none of the new editors | Spec § 2 says so for all three; no board draws it (the ask puts it after the pick) | Same | Same |
| Readers get no JSON | Yes | Yes | Yes |
| Refusals placed | A5 (directive), A3 (Repeat), A4 (move); the condition's not yet | B5 (at the button), B4 none | C3, C4 (state and move), C5 reason |

## 3. Structure A

- **Screen 1 (A1).** In the field's editor, after Who fills in: **Shown**, `Show this field` as **Always / Only when…**
  (radios). Each condition is a row of three pickers (field, operator, value) and a Remove named for its row ("Remove
  condition 2 of Supervising consultant"). **Add a condition**, and the join (**any of these hold / all of these
  hold**) as two radios above the rows. Read line under the editor: "Shown when Audience is Registrars." and "Shown when
  any of: Audience is Registrars; Audience is Interns." On the closed row, the same line under the meta. A section's
  condition is the same part ("Act · PDSA cycle 1 is set": the field picker names a repeated label by its section; a
  value input is absent for **is set**, with "No value: 'is set' needs none"). The never-both-hold warning
  ("These can never both hold, so Supervising consultant would never show.") is drawn for **all of** Registrars and Interns.
  Procedure Log's View reads "Shown when Complication is not None." On a one-section form the Section part says "This
  form has one section, so Supervising consultant cannot move." Preview: a stand-in with "Hidden in the preview:
  Audience is not Registrars."
- **Screen 2 (A2).** **Section** in the field's own editor (a picker and "Move to Supervision"), so the row keeps four
  actions. It lands at the end; the editor goes with it and stays open; focus on its heading, with "Moved to
  Supervision, at its end." above. Publish's warning names it. 3 + 1.
- **Screen 3 (A3).** **Repeat this section** is a note panel in the section's editor (flow 12's pattern): the field "How
  many times" (From 2 to 10), the list "It will write these sections", the first copy's Required kept, "Repeat 3 times".
  After: three sections, focus on PDSA cycle 1's heading, "Wrote 3 sections…". Two refusals before writing (a key that
  exists; a section holding the encounter date field).
- **Screen 4 (A4).** Captioned **States** and **Moves** tables, each row Edit / Delete named for its row ("Edit state
  Draft", "Delete state Cancelled", "Edit move Log"), the editor opening in place under its row. The start state is a
  picker above the table; Final is a checkbox ("Final: no move leaves it"); a state's "who may write the form in it"
  is T418's input again (the state's usual is a bracket, correctly). A move: key (with "Its label on the activity page
  is made from its key: 'Cancel'", so no label input and T352 item 4 is left alone), From as checkboxes, To, who
  (T418's input, read "The registrar, or the person Supervising consultant names."), Checks (three radios), a note,
  Fields required "by label" grouped by section. A refusal for a deleted state sits at its move, with the tab's
  "Workflow 1 problem". The diagram, then "Edit as JSON". Heavy: Mini-CEX's moves table, its editors not drawn.
- **Screen 5 (A5).** A card per directive: its sentence, Edit, Delete; the editor in place with Counts (whole number from
  1), "Matches through" as text (the form's EPA field, not a choice), "Level from" (Scale fields, or No level, with the
  line that this is not a threshold). **Add a directive** is `aria-disabled` with its reason beside it until the form has
  an EPA field setting (the flow 17 pattern; Q11's recommendation). A directive the form cannot show is its own card,
  "Set in JSON", with bracketed content. Two refusals at directive 1, "Credit 2 problems".
- **Screen 6 (A6).** A header action "New from an existing type", a chooser page with one select, then
  `/new?from=11` with an info line "A copy of Mini-CEX (Paediatrics), version 1." and the key focused. Name "Mini-CEX
  (Paediatrics) (copy)", Scope as the read-out, "This tool is" asked with the source's named in its help. The empty
  chooser is drawn.
- **Counts as claimed:** condition 4 + 2; second 5 + 2; move 3 + 1; repeat 4 + 1; workflow 10 + 10; credit 3 + 1; copy
  3 + 4.
- **Changes in DESIGN.md:** § Builder layout (the outline's Shown and Section; Who fills it in for a state; the Workflow
  and Credit bodies); § Form system's refusals; § Table system's stacking (States and Moves, Directives at 390).
- **Breaks the brief:** A has no answer to Q12 on the Form tab (S1). Its chooser is a second new route (S6).

## 4. Structures B and C

**B · List and editor panel.**
- **Screen 1 (B1).** **Shown only when…** is a disclosure in the field's editor whose summary reads the rule; the rows
  are as A's, and the join is a select under them. A rule of three levels is drawn (SAMPLE): "This rule is three levels
  deep; this editor writes one. Wombat keeps it as written." with **Edit this rule as JSON** and **Replace it**. This is
  the only structure to answer Q12 on Form with a way to keep the rule and change it.
- **Screen 2 (B2).** A fifth row action **Move…** on every field, opening a note panel under the row. After: the row
  at the end of the chosen section, focus on its label, "Moved here from Teaching session." under it. A one-section
  form: Move… is shown with "One section: nowhere to move it."
- **Screen 3 (B3).** A fifth action **Repeat…** on every section's head, the same panel as A's but without the refusals.
- **Screen 4 (B4).** Not tables: a list of states and moves beside **one editor panel** (`.list-panel`). The panel holds a
  state's key, label, start, final, who and "Moves reaching it: Log"; a move's key, From, To, who, checks, note, fields
  (a picker, "Choose…"). **Delete state…** opens a ConfirmDialog (PROPOSED) naming the moves, focus on Cancel. The
  heavy case is a sentence about a sticky panel, with "sticky: ask". At 390 the panel stands under the list.
- **Screen 5 (B5).** A captioned Directives table beside a panel; "Add a directive" is offered and, on a form with no
  EPA field, **refused when pressed**, at the button, focus staying on it.
- **Screen 6 (B6).** A dialog with a field on the list (flow 09); "Copy to a new type" on the type's page. The new draft
  and the empty chooser are **not drawn**.
- **Counts:** 4 + 2, 4 + 3, 3 + 1, 3 + 1, 6 + 10, 2 + 1, 3 + 4.
- **Breaks the brief / the rules:** B1's own note says five buttons wrap to two lines of 44 px on every row at 390, so the
  outline grows by a line a field (it is the one structure that changes A.7.9's Expect). A delete that asks contradicts
  DESIGN.md: "Delete is an outline button that asks nothing (Q8)". B4's states and moves are not tables, so there is no
  caption and no Stack to check, and only "Delete state Logged" is a named action.

**C · Forms open, dialogs for one-shot acts.**
- **Screen 1 (C1).** The condition is written as a sentence, "Show this field only when [field] [operator] [value]",
  and "no separate read: the sentence is the read". With two: "[any of] of these hold:". A Q12 rule is read as "Shown
  when all of: Complication is not None; and a group Wombat cannot put in words here." with **Replace this rule…**
  asking first (a ConfirmDialog: the rule is gone when you save). No closed-row read and no reader's View are drawn.
- **Screen 2 (C2).** **Move to section…** at the foot of the editor opens a dialog with a select; focus back on the
  button in its new place. 4 + 1.
- **Screen 3 (C3).** **Repeat this section…** opens a dialog with the number and the list.
- **Screen 4 (C4).** A card per state with its moves out under it, Cancel opened in place; **NEW "Fill with:" chips** that
  write a rule into T418's input ("The registrar, or whoever filed it", "The person Supervising consultant names", "The
  registrar"); a delete that is unavailable with its reason while a move names the state ("Delete state Cancelled is
  unavailable: Cancel moves to it."); "Add a move" is not offered from a final state; the unreached-state refusal and
  the `field:topic` refusal at card and move.
- **Screen 5 (C5).** Radios "Credits nothing / Counts towards curriculum items" and an open fieldset per directive;
  the second radio disabled with its reason on a form with no EPA field setting.
- **Screen 6 (C6).** A "Start from" choice on New activity type's Details ("The default draft" or "A copy of a published
  type") and a select with "Copy it" (a confirmation, "ask").
- **Counts:** 4 + 2, 4 + 3, 4 + 1, 4 + 1, 12 + 7 (10 + 9 typing the rule), 2 + 1, 3 + 4.
- **Breaks the brief / the rules:** see M1. Replace this rule… destroys what the T133 trap says to keep, with a
  confirmation as the only guard. A dialog for each of Move and Repeat adds a dialog's focus rules (the Spec asks whether
  a choice's dialog opens on its select). The chips change § Button system ("buttons that fill an input").

## 5. Findings

| # | Board(s) | Finding | Sev |
|---|---|---|---|
| M1 | C6 | **Draws a Scope select ("Choose…", required) for Prof Mbatha**, who has one writable scope: 1.26's Expect is a read-out "The one scope you can write in.", and Q9 says the scope is the caller's first writable one. Also draws a third way in (Details' Start from) that rewrites the new-type page and copies into a draft that may already hold a typed key and name. Q9 decided two places and `?from=‹id›`. | must |
| S1 | A1 (all of A) | **No answer to Q12 on the Form tab**: A draws no condition the editor cannot show. Spec § 2 defers ("As B or C: pick"). The model carries a deeper group verbatim today, so the editor has to say it and offer something. | should |
| S2 | Steps | **The counts are not reproducible.** "Presses + fields typed" counts a picker as a field in the condition rows, an Edit/Done pair as two presses in A, and nothing for a list choice in B. The second condition's count (A 5 + 2, B and C 4 + 3) is incremental from a field with one condition; the first is from the tab. Workflow: A 10 + 10, B 6 + 10, C 12 + 7 differ by how a state's list choice is counted. The difference between A and B is small (20 and 16); state the rule and recount in round 2. | should |
| S3 | B5 | **Q11 breaks.** Brief Screen 5 allowed "refused, or not offered". Q11's text says "a directive not offered until that setting is set". B offers it and refuses at the button, a new place for a refusal (§ Form system's refusals) and a button that does nothing useful. A5 and C5 give a reason beside an unavailable control (flow 17's `aria-disabled` pattern). | should |
| S4 | C1 | **No reader's View of procedure_log's condition** (Screen 1) and **no closed row** carrying a condition: the Spec says "closed rows read 'Shown when …' as in A", but nothing is drawn. | should |
| S5 | A4 | **The diagram does not show a diagram.** Q2 needs the operator to judge it against the tables. A pill row "Draft · start — Log → Logged · final · Draft · start — Cancel → Cancelled" repeats the start state, has no branch or merge, and says nothing for Mini-CEX's five states with Cancel from two. Draw Mini-CEX's, and a 12-state, 20-move one, to judge it. | should |
| S6 | A6, B6 | **A's chooser is a page at `/new?from` with no id** (a second PROPOSED route). B's dialog with a field (flow 09) needs no route and goes to the same `?from=‹id›` draft. B6 also draws neither the draft nor the empty chooser. | should |
| S7 | B1–B3 | **Five row actions** (Edit, Up, Down, Delete, Move… / Repeat…) at 390: two lines of 44 px each row. Not carried. | should |
| S8 | B4 | **A delete that asks** contradicts DESIGN.md ("Delete is an outline button that asks nothing") and is a new confirmation. In a draft nothing is lost; the refusal at save, placed at the move, is the rule. | should |
| S9 | all | **Names of row actions differ from the built ones.** Flow 17's are "Move field Topic up" (DESIGN.md), the boards draw "Up Topic", "Down Topic". Up on the first row and Down on the last are natively `disabled` in the build; no board draws a disabled one (no `disabled` in A1). | should |
| S10 | A1, B1, C1 | **The preview is a stand-in**: labels over `.wf-inp` boxes, with inline `font-size:14px`, under a label that says "placed (not redrawn)". The brief says place flow 03's ActivityForm. Round 2 must use the 3.18 capture or the form itself. | should |
| S11 | Spec § 3 | **Operators for Scale, Likert, Multi-choice, User, EPA, Procedure reference are open questions** (asked of the operator). The brief gives greater than and less than "on numbers"; so Scale and Likert would offer is / is not / is set / is not set only, unless the T421 evaluator compares ratings as numbers. Read T421's evaluator before round 2 and answer, not ask. The labels "is", "is not", "is greater than" are PROPOSED. | should |
| S12 | A4, B4, C4 | **Edit as JSON's one-source rule is a note, not a state**: what happens to table edits not yet saved when the JSON is opened and edited, and to the JSON when a table is edited afterwards? A parse error in the box has no place drawn. | should |
| S13 | A3 | An unmarked value: "Date observed, the form's encounter date field" in the refusal on a PDSA draft is Mini-CEX's label; mark it SAMPLE. Also unmarked: C4's refusal on "Reviewed" in KGK's editor (qi_project's state); A3's `pdsa`, `plan`, `do`, `study`, `act` keys (derivable from the brief's "‹key›_‹n›_‹field›", so a nit); B4's Cancel with `role:SpecialityAdmin+scope:speciality` is SAMPLE-marked, correctly. | nit |
| S14 | Spec § 3 | The compound "who" words on A4 ("The registrar, or the person Supervising consultant names.") match `ActorRuleWords` (Obs: `Phrase` joins choices with "or" and lowers the first letter; a field rule reads "The person {label} names"). Right. A role with a scope reads "A Speciality admin of the activity's speciality" (Obs, the brief too). | nit |
| S15 | Steps | 1.25's Expect changes in all three: a state's who-may-write joins the reader's Workflow read (DATA marked). A.7.9 changes only in B. Both right. | nit |
| S16 | A4, C4 | Neither draws the heavy cases (12 states, 20 moves; a field with four conditions; a form of 6 sections and 40 fields). The outline's "Hide fields" appears above 20 fields (DESIGN.md) and the condition's field picker would be 40 long. The ask puts the states after the pick, but the picker's shape (grouped by section, as A4's Fields required) should be drawn in round 2. | nit |
| S17 | Spec § 4 | C's chips fill a text input, which can silently replace a rule the author typed. If the operator wants them, they should be a "Fill with" that asks nothing but shows the replaced text in the read. | nit |

**Accessibility (Obs on the markup).** One h1 per page (the `wf-h1` paragraph stands in); h2 per tab panel, h3 per
section or state, h4 per editor, in order (Spec § 9). Tables captioned in A4 (States, Moves) and B5, not B4 (a list).
Row actions are named for their rows in A4 and C4 ("Edit state Draft", "Delete move Cancel") and for conditions in all
three ("Remove condition 2 of Supervising consultant"). Focus after each act is drawn in A (the heading, the first
copy, the new row's Remove), B (a row's label) and C (the trigger). `aria-describedby` for a refusal is drawn only in
A5. No drag; the join, the operator and the number are read on change, not per keystroke. The diagram has a text
alternative (`role="img"` with an `aria-label`).

## 6. Comparison

| | A | B | C |
|---|---|---|---|
| Keeps flow 17's outline pattern | Yes | A fifth row action; workflow is a list and panel | Yes for the outline; dialogs for one-shot acts |
| Presses, as claimed (the six tasks, no workflow) | 3 to 5 | 2 to 4 | 2 to 4 |
| Workflow editor | Captioned tables, editors in place | List beside one panel (no tables) | Card per state |
| 390 | Stacks; rows as today | Rows grow a line a field | Cards are a column already |
| Condition, closed row read | Yes | Yes (summary) | No |
| Q12 on Form | **Not answered** | Keep + JSON box + Replace | Replace only, asks first |
| Q11 | Unavailable with a reason | Refused at the button | Disabled radio with a reason |
| Q9 | Two places and a chooser page | Two places and a dialog | Three places, a Scope select (M1) |
| Q2 diagram | Drawn (thin) | None | None |
| Delete a state a move names | Allowed; refused at save | Asks first | Unavailable, reason |
| New rules to build | Fewest | Most (confirmation, refusal at button) | Chips; Replace; Start from |
| Boards complete for the six screens | Mostly | B6 and B4/B5 at 390 thin | C1's reader and closed row missing |

## 7. Recommendation

**Pick A as the frame, and take three things from B and C.**
1. **From A:** the condition part (Always / Only when… radios, the rows, the join as radios, the read line on the row
   and in the editor, the never-both-hold warning); **Section** (move) in the field's editor; Repeat as a note panel in the
   section's editor with its refusals; the Workflow editor's captioned tables with editors in place and the state's
   input; the diagram, **drawn properly** (S5); the credit cards with Add unavailable and its reason (S3).
2. **From B:** the **copy chooser as a dialog with a field** on the list's header (one fewer route; S6), with A6's draft
   page and empty chooser; and **B's kept-as-written rule** with "Edit this rule as JSON" (a one-rule box, closed like
   Q1's disclosure) and "Replace it" (S1). C's Replace-only throws away what the T133 trap says to keep.
3. **From C, as a question to the operator and not a pick:** the two or three "Fill with" chips for a move's who (Q7).
   Prof Mbatha is at ease with forms, not the actor grammar; the chips help her, cost 2 presses against 10 typed, and
   are marked NEW. If the operator says no, T418's input stands alone.

**Why not B or C whole:** B adds a fifth button to every row (it changes A.7.9's Expect for the worse), a list and
panel in place of the tables DESIGN.md's § Table system already styles, and a delete that asks. C changes the page of a
new type (M1), adds a dialog for each one-shot act, and has the one Q12 answer that loses data. A costs one or two more
presses in places (Edit, Done), which is what the flow 17 outline already costs.

## 8. Corrections the fidelity round carries, whatever is picked

1. **No Scope select for a one-scope caller** (M1): the read-out "Institution · Kgosi Kgari Teaching Hospital" over "The
   one scope you can write in." (1.26), on the copy's Details.
2. **Answer Q12 on Form** with a drawn kept-as-written rule (a three-level group from a seed shape, a fixed rating, a
   literal curriculum item) in every part that shows a condition or a directive; show what the T133 trap keeps and what
   a save writes back.
3. **Restate the counts' rule** and recount all seven tasks the same way for the one picked (S2).
4. **Use the built names** for every row action ("Move field Topic up"), natively `disabled` Up and Down at the ends
   (S9), and the built `Show` choice at 390.
5. **Place the real preview** (S10). Draw "Hidden in the preview: …" as the built text, or a bracket.
6. **Draw the Edit as JSON states:** closed, open, an edit in the JSON then a table edit, a parse error, a reader's none
   (S12). Say what unsaved table edits do when the JSON is opened.
7. **Answer Q5's open operators from T421's evaluator** (S11), and the words for each operator.
8. **Every STATE after the pick**, from the brief's list: the reader (Prof Mbatha on Mini-CEX (Paediatrics); procedure_log's
   condition in View), wording-only (Dr Kruger on MSF) with none of the new editors, the nine refusals (a condition
   naming a deleted field; "greater than" on a Choice; a move's fields required naming a deleted field; a move to an
   undeclared state; a state no move reaches; a `field:` rule naming a non-User field; a credit rating field that is
   not a Scale field; an EPA field that is not the form's setting; Repeat writing an existing key), each with
   `aria-describedby`, RefusalSummary's line and the tab's count; the three kept-as-written cases; Publish's unsaved line
   and warnings naming a moved field or a removed state; the copy's states (empty chooser, the first save, a colliding
   name or key); the heavy volumes (a 12-state, 20-move workflow; a field with four conditions; 6 sections and 40
   fields).
9. **A move from a final state** is not refused by today's parser (§ 1): decide whether the editor offers it, and say a
   save does not refuse it unless a rule is added (PROPOSED).
10. **Mark and ask** for words still bracketed: a state's blank who ("the usual"), what a removed state does to the
    activities in it, today's duplicate-key and duplicate-name words for a copy, which properties a copy carries (the
    description, Active, each field's Who fills in, catalogue and scale keys).
11. **Mark SAMPLE** the unmarked values in S13; draw no value the brief, the steps or the seeds do not hold.
12. **DESIGN.md text to change in the same commit:** § Builder layout (Who fills it in: a state's `editable_by` now has
    an editor; Workflow and Credit's body; the wording-only mode's list of what it offers none of); § Form system's
    refusals (F2's new ones); § Table system's stacking (States, Moves, Directives); § Button system only if the chips
    are kept.
13. **Runbook:** the new steps (1.27b, 1.27c, 1.28 rewritten, 1.28b, 1.29b, 1.32, 6.14b, 3.18b) and the Expects of 1.24,
    1.25, 1.27 to 1.29 and 6.14a, written after the pick; A.7.9 only if B's rows were chosen.
