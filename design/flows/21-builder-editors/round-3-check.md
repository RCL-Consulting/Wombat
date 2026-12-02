# Flow 21 round 3: the check

Round 3 (canvas "Wombat 21", page "Round 3", saved flat in `round-3/project/`: 148 boards + `f21r3.css` + `canvas.json`) was checked against `round-3-ask.txt` and the dispositions in `round-2-review.md`, 2026-12-02. Saved: 70 twins at 390, 70 boards at 1280 (67 redrawn + A05b, C07, D22), R3-G03 at 390 only, 7 check/Spec/Steps boards = 148, as asked. `canvas.json` lists 148 boards on page `round-3`; rounds 1 and 2 untouched (20 and 167).

Method: Python stdlib scripts over the saved files (text and markup of every board, every R2 to R3 sentence and word diff, every twin against its 1280 board, ids and references, chips, classes, SVG attributes, `f21r3.css` against the ask's R1/R2/S2 text). The designer's own check boards were not trusted; each claim was re-derived. **Not rendered by this check** (the saved boards do not carry `ds/` or `support.js`): every pixel figure (diagram widths against cards, condition-row heights, 44 px, "nothing sideways", 0 overflow) is the canvas's own, cross-read against the SVG `width` attributes (all within their card in the table: 1280 at most 910, 390 at most 308) but not measured here.

## Verdict

**Ready to build.** Every FIX row and every item of the ask landed or is a documented, harmless partial. There is no must-fix residual and no regression of what round 2 had right. The should-level residuals are small, mostly one-attribute edits that the build plan can take as notes instead of a fourth round.

Counts: 102 rows (94 ids: G1-G6, M1-M11, S1-S36 + S38, N3/N5/N7-N10/N12-N23/N26/N27, A1-A12, Q15-Q22; plus 8 duties: board counts, reference files, check board, Spec, Steps, R1, R2, S2). **Landed 94, partly 5, not 3** (N13 optional and not drawn; Spec § 3 build notes 1-18; Spec § 5 DESIGN.md changes 1-12, the last two because `round-2-review.md` never reached the canvas). Residuals: **0 must, 6 should, 8 nit**.

## Landed / partly / not

| Item | Status | Boards, evidence |
|---|---|---|
| G1 / M8 pronouns | Landed | 0 hits of he, she, his, her, hers, him, himself, herself in the text and the raw markup of all 148 files (notes, captions, Spec, Steps). "Prof Mbatha", "Dr Kruger" in place (A04, C01, C02, C04, D02-D05, D09, E05, F01, F06, F07, F10, F11). |
| G2 / S18 | Landed | 0 `aria-expanded="true"` without `aria-controls`; 0 closed button with `aria-controls`; every `aria-controls`, `aria-describedby`, `aria-labelledby`, `for`, `href="#"` resolves on its own board (0 dangling, 0 duplicate ids, 0 ids with a space or bracket). |
| G3 / S16 / N11 | Landed | 15 boards with condition rows, 30 with twins (A02-A05, A07-A10b, A14, A16, A17, B01, B02): each row `fieldset.condition-row`, legend "Condition n" (A08, A08b: five); inner "Show this field/section" legend `.visually-hidden` everywhere. |
| G4 / S17 | Landed | "Shown always." on Always parts (A01, A05b, B03, C01-C07); `kr-complication_details` on the kept block (A11-A13); 0 dangling describedby. |
| G5 / S26 | Landed | `.cv-focus` on A02 (Value), A04, A05, D02, D05, D10, D12, D21 (and on most other action boards). |
| G6 / M6 / N22 / S36 | Landed | 48 boards at 1280 carry the Illustration chip and "· Illustration" in the title; with R2-E07, F04, F12, G01 = 52, as Spec 2 says. New on R3: E03, E04, E10, D13, F11, A05b, C07, D22. All nine Kruger-on-Mini-CEX boards (A08b, D15, E03-E06, E08-E10) chipped. |
| M1 / Q15 | Landed | R3-C07: "Repeat would give Plan a new key in each copy, but move Submit's Fields required names it. Change that first." under How many times, chip "Q15, pending", Illustration, no summary, no tab count. C02, C04, C05, C06, C07: the new last sentence ("A condition inside this section that names one of its fields names that copy's field."). Spec: both refusals and the alternatives. |
| M2 / Q16 / S28 | Landed | B04, G02 (and twins): "Field 'Supervising consultant' moves from 'Teaching session' to 'Section 2'." chipped "Q16, pending"; the pinned line "Activities already filed stay on version 1. Only activities filed after the publish use version 2." under the warnings. Matches `ActivityTypeEditWords.PinnedLine`. |
| M3 / A1 / S24 | Landed (by markup) | No `.wd-scroll` on any board (only Spec 3 says it is gone); every SVG `role="img"` with its own `aria-label` ("Workflow: Draft to Logged or Cancelled"; "Logged to Logged" for D17). 390 twins: every SVG top to bottom (148/254/296/308 px wide in a 308 px card; D16 308 x 1476). 1280: left to right 260/530/800 or D16 top to bottom 514, all within 910. Check-2's table gives 0 overflow at 1280, 1100, 900, 768, 390 (not re-measured here). `f21r3.css` S2: rule gone, `max-width:none` kept. |
| M4 / R1 | Landed | `f21r3.css` R1 equals the ask's text exactly. `.is-refused` is on: D06 (move row and editor row, `is-editing is-refused`, so danger not blue), D10, D12 (both rows), D11 (state row), D21 (two rows + Cancel's row), D22 (Log row, new row, editor row), E08 and E09 (`section.detail-card.is-refused`); every one matched by an R1 selector (tr rows, the stacked <=1150 rule, `.detail-card.is-refused`). |
| M5 / N19 | Landed | F05-F09, F13, F14 and twins: the help is the code's `ToolHelp` word for word minus " (T179)" ("... keep the instrument they were filed as. On a seeded type, ..."); 0 "Takes effect when you save". The "(T179)" appears only in the notes that say the build drops it. F07 (after the save) draws no copy lead, as round 2. |
| M6 | Landed | Strip "Saved ‹date› by Anton Kruger" on A08b, D15, E03-E06, E08-E10: a bracket, not an invented date; "Saved 2026-11-29 by Anton Kruger" occurs on no board; no dated saved-draft strip invented. |
| M7 | Landed | D20: "Draft, where a new one starts · Recorded, final"; States as saved Draft (draft, "Where a new one starts", usual), Recorded (recorded, Final, "Nobody: it is final."); Moves as saved Record, Draft, Recorded, "A Coordinator or an Administrator", "The whole form", No. Equals `msf_cpsa/workflow.json` (draft; recorded terminal; `record`; `role:Coordinator|role:Administrator`; validation all). No bracket. Spec 2's "in no reference file" gone. |
| M9 | Landed | C04: panel title "Repeat Section 4" (h5 under the editor's h4). C02, C06, C07 keep "Repeat PDSA cycle"; C05 "Repeat Teaching session". |
| M10 / Q17 | Landed | A15: row "Shown when Complication is not None, or is blank.", View row "When Complication is not None, or is blank", chips "Q17, pending"; the preview lists Complication details and has no "Hidden now" line; the note says why (`ShowIf`). A11-A14 nested list "Complication is not None, or is blank". |
| M11 | Landed | Spec 3 § 3 (never on Multi-choice "includes" rows); A05's note says "a Choice field". |
| S1 | Landed | B01, B02 help ends "A field with no rule of its own takes its new section's rule and condition." (NEW); the Publish warning on the Spec (A11). |
| S2, S3, S5, S6, S7, S9-S15, N3, N5, N7, N12, N14 | Landed | Spec boards (Spec 2 NEW table, Spec 3 § 3). S5's words: Spec and D02's note ("Submitted holds no rule, so this board draws no line"). |
| S4 / Q18 | Landed | Spec only; F11 keeps 20 types. |
| S8 / A3 | Landed | R3-D22: summary "Workflow: Move key 'log' is used by 2 moves; give each move its own key.", at Key "Key 'log' is also the key of another move. Give each move its own key.", both Log rows refused, summary line `#me-log-2-key`, "Workflow 1 problem", Illustration. The blank-key, no-From, no-To words on Spec 2. |
| S19 | Partly | Every href resolves to the right element (A16 Field select, A17 Test select, D06 Who input, D10 To select, D11 "Edit state Cancelled", D12 the checkbox, D14 `#wf-json` textarea, D21 two lines, D22 Key, E08 Level from, E09 "Edit credit rule 1", F08, F09, F14). **A13's `#kj-complication_details` is the container `div`, not the textarea** (`kj-complication_details-json`): the summary link would not focus a control. See residual S-1. |
| S20 / A5 | Landed | R3-A05b: Always chosen, rows hidden, "Your 2 conditions are kept until you save the draft: choose Only when… to bring them back.", "Shown always.", focus on Always, preview shows the field, no hidden line; Illustration and PROPOSED. T5 restated as changed. |
| S21 / A6 | Landed | C02-C07 `div.detail-card.note-panel.note-panel--form`, Cancel `.btn-quiet` (Spec 3 § 4). |
| S22 | Landed | B02 `h4#h4-fe-supervisor_user_id aria-describedby="st-fe-supervisor_user_id"`, C03 `h3#sec-pdsa_1 aria-describedby="st-sec-pdsa_1"`; `p role="status"` with the id. |
| S23 | Landed | D11: the refusal sentence is in the Who cell after the cell's words, not in the `th`; Edit/Delete name it. |
| S25, N8 | Landed | A11-A14: "Edit this rule as JSON: Complication details", "Replace it: the rule on Complication details", "Put back the kept rule on Complication details"; `role="list"` and `role="listitem"` on the kept lists. |
| S27 | Landed | F13: `fieldset.form-group.choice-group role="radiogroup" aria-required="true"`, legend Scope with mark and "required", two radios, the read-out Paediatrics inside. |
| S29 / Q19 | Landed | "The workflow's state can narrow it further." is on no help (only quoted in the notes saying it is dropped): D04, D05, D06, D09, D10, D12, D15, D18, D21, D22, G03; help ends "... + for both."; chipped "Q19, pending" (11 boards); the state's own help unchanged. |
| S30 | Landed | A08b row 5 Assessor, "is filled in", no value. |
| S31 | Landed | Spec 2 "Kept as written and the edge cases". |
| S32 / Q20 | Landed | A07 "Act (PDSA cycle 1) is filled in", chip "Q20, pending"; KGK reads unbracketed. |
| S33, N23 | Landed | This tool is options: "Choose what this type is", Not a WBA instrument, Mini-CEX, DOPS, CBD, "‹the other nine instruments›" (F05, F13 confirmed in markup); Value "Choose a value" on every condition row. |
| S34 / A7 | Landed | C05: "Repeat would copy Date delivered, the form's encounter date field, and EPA, the form's EPA field. A form setting names one field, so a copy cannot be one. Move them to another section first." |
| S35 / A8 | Landed | D10, D12, D21, D22 (and D11 in its cell): row and control carry the same two-sentence text. |
| S38 / A9 | Landed | A02's note (Spec words). |
| N9 | Landed | Fill with groups `role="group" aria-labelledby` the visible span; no `aria-label` on any group. |
| N10, N15, N16, N17, N18, N20, N21, N22 | Landed | A05/Spec, A08 "PAED-001 — ‹title›", A08b bracketed selects, D16 note, C05-C07 "Repeat" buttons, Steps without backticks, Spec 1 version strings, F11. |
| N26 / Q21 | Landed | F11 body "... in the College of Paediatricians of South Africa: ..." chip "Q21, pending"; Steps 6.14a subtitle with "the". |
| N27 / Q22 | Landed | Spec (ShowIf.Create's built sentence); A13's note chipped "Q22, pending". |
| N13 | Not done | Optional; E02 stands on round 2 and was not redrawn. Fine. |
| A1-A12, Q15-Q22 | Landed | Spec § 2 apart (PENDING, then PROPOSED) with alternatives; every drawn Q line chipped "Qn, pending" (Q15 C07; Q16 B04, G02; Q17 A11-A15; Q19 11 boards; Q20 A07; Q21 F11 and Steps; Q22 A13); Q18 Spec only. |
| "Brackets never a control's value" | Partly | A08b rows 2-4 (by N16, asked), **A10b** (open editor Key input `‹field_40›`, Label `‹Field 40›`, two selects) and **D16** (start select `‹State 1›`) still put a bracket in a control, as round 2 drew them; the designer says so on check 1. F13 and F14 now draw Key/Name empty. |
| Stylesheet R1, R2, S2 | Landed | `f21r3.css` carries R1, R2 and S2 as the ask wrote them (diff against f21r2.css shows only these); no hex outside `:root`. Each board links tokens.css, bundle.css, f21r3.css in that order, `<style>` is `body{margin:0}`, 0 inline `style`, one h1. |
| Reference files first | Landed | R3-0-check lists them, says `round-2-review.md` did not arrive, names the four captures viewed and the contradictions by design (1.26-3's pre-T179 help). |
| Spec § 3 (build notes 1-18) | Not | "‹round-2-review.md did not arrive: not drawn›". Not the designer's fault: the file was never on the canvas. The build plan reads `round-2-review.md` itself. |
| Spec § 5 (DESIGN.md changes 1-12) | Partly | Round 2's text restated plus two R3 lines; changes 1-12 "not available". Same cause. |
| Spec § 6-9, Steps | Landed | Spec 4 holds tokens (stripe 5.95), accessibility with S19's table, the sweep re-measured, "later". Steps: pronoun-free, no backticks, 1.28 does not open Edit as JSON, 6.14a subtitle, counts unchanged. |
| Check board vs markup | Landed | Its claims match the markup, including the honest "not done" on three bracket boards and N13. |

## Regressions (round 2 had it right, round 3 changed it)

None of substance. Three small ones:
- `f21r3.css` line 1 still reads "f21r2.css — flow 21, round 2" (nit).
- F13 and F14 drop the bracket from Key and Name, correctly, but F13's Name no longer shows the default the build gives a copy ("‹source› (copy)", build note 15); the note covers it (nit).
- F09's title and caption keep "Choose…" ("This tool is left on Choose…"); the control says "Choose what this type is" (nit, N23).

## Residuals

**Must: none.**

**Should**
- S-1. R3-A13 (and twin): the summary line targets `#kj-complication_details`, the container `div`; the control is `#kj-complication_details-json`. Point the href at the textarea (build: the refusal's place is the box's textarea, as D14's `#wf-json`). Spec 4 § 7's table repeats "(the box)".
- S-2. R3-A10b and R3-D16 (and twins): a bracket still stands as a control's value (Key, Label, two selects; the start select). Draw them empty or with the select's first option, or write on the Spec that these two stress boards are the stated exception.
- S-3. Spec 3 § 3 and § 5: build notes 1-18 and DESIGN.md changes 1-12 are "not drawn". Carry them from `round-2-review.md` into the build plan directly; no board work.
- S-4. R3-0-spec-4 § 8: "Test and Value on one line from 361 px" is argued from `.form-grid`'s 250 px minimum, "no rule was changed to try it"; the ask said try it. The conclusion (they do not fit) is sound; say so as reasoned, not measured.
- S-5. A16 and A17: the refused field's row carries `field-row is-editing` and no `is-refused`, though `.field-row.is-refused` is shipped (bundle.css) and the ask's check list says every refused row carries it. Add `is-refused` to those two rows (round 2 had the same; not a regression).
- S-6. R3-C07: the button reads "Repeat" while the number (3) is accepted and only the references are refused; N18 says "Repeat 3 times" once accepted. Pick one and say which.

**Nit**
- `f21r3.css` header comment; forced-colors block has no `tr.is-editing` stripe line; F09 title "Choose…"; F13's Name default; "Who moves it's help" possessive in D-board notes; D22 and others: the canvas measured 44 px and 0 overflow, not re-measured here; "Published Version 1, ‹…›" for the Demo College types (A07, A11, A15, D17) is a bracket where the seed date may exist (carried from round 2, value not in the fixtures).

## Not checked by this pass

Rendering. Diagram widths against cards at 1100, 900 and 768, the condition-row heights, 44 px at 390 and "nothing sideways" are the designer's measurements (R3-0-check-2); the SVG attributes and the card widths on the boards are consistent with them.
