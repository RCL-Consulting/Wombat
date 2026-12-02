# Flow 21 round 2: the review, the cast, the values and the words

Read-only on the boards, 2026-12-02. Inputs: `design/flows/21-builder-editors.md` (§ 1, § 6 "Round 1 decided"), `round-2-ask.txt`,
`round-1-assessment.md`, the runbook (`act-1-setup.md` 1.26 to 1.29, `act-3-operations.md` 3.18), the seeds
(`design/upload/seeds/{mini_cex_cpsa,procedure_log,qi_project}`, `msf_cpsa` from `.scenario-app/bin/Activities/Seeds/`) and the 167 boards of the
canvas page "Round 2", saved at `round-2/project/` with `canvas.json` and `f21r2.css` (text of every board extracted and read; each -390 twin
diffed against its 1280 board: all 81 twins carry identical words; R2-G03 is 390 only by design). Code was read only to settle four words
(`ActivityTypeEditWords.cs:136-146`, `ActivityTypesListWords.cs:21,51`, `ShowIf.cs:55-70`, `SaveActivityTypeDraftCommand.cs:76`).
Severity: M must, S should, N nit, Q operator question.

## What holds

- **The cast.** Every person is the fixtures': Nolwazi Mbatha (Institutional admin), Anton Kruger (College admin), Demo Administrator
  (Administrator), none else; no title in a top bar. Acting role, top bar and owner line agree on all 82 boards (Mbatha 57, Kruger 15,
  devadmin 10). Kruger never appears on a KGK type; Mbatha never edits a College or Demo type (she reads them: A15, D19, E11, F10).
- **Decided values.** Q14 is exact: condition "Supervising consultant" shown when Audience is Registrars (value "Registrars"), A02, A03, A06,
  B01, F06b; copy key `kgk_case_presentation_log`, name "KGK Case Presentation Log", This tool is "Not a WBA instrument" (F06, F07,
  /new?from=23); `kgk_qi_project` "KGK QI Project", PDSA cycle `pdsa` x3, keys `pdsa_1` to `pdsa_3`, `pdsa_N_plan/do/study/act`, cycle 1
  required, the rest optional (C01 to C03; matches `qi_project`'s schema field for field).
- **Seeds.** Every field label and key on a Mini-CEX, Procedure Log, QI Project and MSF board matches its `schema.json`
  (A07, A08b, A11 to A15, A18, D15, E03 to E10). KGK's workflow is Step 1.28's JSON, in words and in A12's/D13's JSON. Mini-CEX's four moves,
  Who, checks and note rule are the seed's (D15, D19). The credit JSON on E10 is `mini_cex_cpsa/credit.json`.
- **Counts.** 24 rows at 1.31 after 1.27c (23 + KGK QI Project); 25 after 1.32; 22 for Dr Kruger; the chooser's 21 (1 + 10 + 10) and 20
  (10 + 10), with the unpublished draft and the two release-written types never offered. All seven Steps tasks recount to the board's figures by
  its stated rule (1+3, 1+3 and 2+6, 2+1, 3+1, 9+8 and 7+10, 1+1, 3+4 and 2+3).
- **Operators.** A08/A08b offer exactly T421's six per field type: Text, Date, Choice, EPA four tests; Number, Scale, Likert six (T2 decided);
  Multi-choice "includes / does not include"; a Choice never offers "is more than" except as the kept invalid value (A17).
- **Words.** No "directive" anywhere ("Rule n", "Credit, rule n:"); no "please"; no SAMPLE. Every save refusal opens "Nothing was saved." with
  "Everything you typed is kept." (A13, A16, A17, D06, D09 to D12, D14, D21, E08, E09, F08, F09, F14); Repeat's three refusals are not saves and carry
  no summary. T14 (D21) and T18 (F14) are drawn and worded as decided, summary line, row or field line, "Workflow 2 problems", "Details 1 problem".
  Built words kept: KeyTaken, MalformedJson ("The workflow is not valid JSON. Check the brackets and commas near line 12."), "Move Cancel cannot be
  read: 'topic' (Topic) is not a User field, so it names nobody.", "Transition 'cancel' references undeclared target state 'cancelled'.",
  "Workflow contains unreachable states: cancelled.". NEW/PROPOSED chips and the Illustration chip match Spec 2 § 6 exactly (44 boards).

## Must-fix

| # | Where | Defect | Fix |
|---|---|---|---|
| M1 | F05, F06, F07, F08, F09, F13, F14 (and twins) | **"This tool is" help is the pre-T179 text.** Boards read "Takes effect when you save the draft, not when you publish, and discarding the draft does not undo it. On a seeded type, publish or discard that draft afterwards …". The code at HEAD (`ActivityTypeEditWords.ToolHelp`) reads "Takes effect when you publish, for what is filed on the new version; activities already filed keep the instrument they were filed as (T179). On a seeded type, publish or discard the draft afterwards …". The ask says the code wins; this is a built sentence and says the opposite of what happens. | Draw ToolHelp as built. Check the same sentence in the design system's `ActivityTypes` record (probably stale at version 62). |
| M2 | E03, E04, E10 (and twins) | **Three boards play a state no step reaches and are not Illustrations.** Dr Kruger edits Mini-CEX (Paediatrics)'s credit; 6.14a opens only the MSF type. The ask: a state the story never reaches is an Illustration "in its board title and as a chip". E05, E06, E08, E09 (same person, same type) are chipped. All seven also show the strip "Draft: Saved 2026-11-29 by Anton Kruger", a saved draft no step makes. | Chip E03, E04, E10 as Illustration and add them to Spec 2 § 6 (now 44, would be 47). Bracket the draft's date: "Saved ‹…› by Anton Kruger" on A08b, D15, E03 to E06, E08 to E10, as the devadmin boards do. |
| M3 | D20 (and twin) | **Invented values beside a bracket, and a contradiction.** The MSF Workflow row is "‹the MSF release's states›‹state›", with "Where a new one starts" and "Nobody: no move leaves it." printed against it, over a Moves row of "‹the MSF release's moves›". If moves exist, "no move leaves it" is not known; if a state is where a new one starts, the other states are not. Spec 2 says the MSF states and moves are "in no reference file", but `msf_cpsa/workflow.json` is in the repo (Draft, Recorded final; one move, record, `role:Coordinator\|role:Administrator`, all). | Either bracket the Kind and Who cells too (‹…›), or draw the file's real values: Draft (where a new one starts, "The registrar, or whoever filed it (the usual)."), Recorded (Final, "Nobody: it is final."), Record, "A Coordinator, or an Administrator" ‹words› (the grammar's words for that rule are not in the ask: bracket). Correct Spec 2's "in no reference file". |
| M4 | 16 boards, 31 with twins: A04, C01, C02, C04, D02, D03, D04, D05, D09, E05, F01, F06, F07, F10, F11 (x3), R2-0-steps (x2) | **Gendered pronouns for a person**, against CHECK BEFORE YOU STOP ("no gendered pronoun for a person on any board"): "she typed 3", "She will type cancelled and Cancelled.", "her draft", "her own Edit rows", "his header offers New from an existing type…", "His list". All are in the notes card or the Steps rows; none in a drawn control. | Name the person ("Prof Mbatha typed 3", "Dr Kruger's header", "Prof Mbatha's own Edit rows") or use "the author". Mechanical; one pass over the notes. |
| M5 | C04 (and twin) | **The Repeat panel's title does not follow its section.** The section is "Section 4" (key `pdsa`), the panel title reads "Repeat PDSA cycle". Spec 2 § 7 says the title follows the section ("Repeat Teaching session", C05). Read against the row it illustrates, it names a section that is not open. | "Repeat Section 4", or rename the Illustration's section to "PDSA cycle" so the title is right and the collision still shows (the title and key are separate inputs). |

## Should-fix

| # | Where | Defect | Fix |
|---|---|---|---|
| S1 | D04, D05, D09 to D12, D15, D18, D21 (every move editor) | **A move's Who help ends "The workflow's state can narrow it further."** That is T418's field and section sentence; the ask replaced it for a state ("Each section's and field's own rule still applies …") but left it on a move, where it is not true: a state's `editable_by` narrows who writes the form, not who makes a move. | Drop the sentence from the move's help, or give the move its own last sentence (Q, below). |
| S2 | A08, A08b | **No set-only type row.** The ask's R2-A08 lists "a set-only type" (User, Procedure reference, File, Signature: "is filled in", "is not filled in" only). Every row drawn has four or six tests; the 2-test case is the one that most needs showing (no Value, no "is"). | Add a row on A08b, Dr Kruger on Mini-CEX, naming Assessor (a User field): Test "is filled in / is not filled in", "No value: this test needs none.". |
| S3 | R2-0-spec, -2, -3 | **Words the ask told the Spec to hold are missing.** "Kept as written: ‹property›." (NEW; an unknown future property) is on no board and not in § 5; the edge cases the ask said to "draw as words on the Spec" (a condition on its own field, a condition naming a field in a hidden section, a copy whose credit names a literal item of another curriculum, a College copy of an institution's type, Move on a one-section form) are in none of the three Spec boards (only some are in "Settled"). Workflow's "Kept as written" row (Q12) is drawn on Credit (E06, E07) and nowhere on Workflow. "Shown always." (T5) is in § 4 but on no board. | Add a "Kept as written and the edge cases" section to Spec 2 with each sentence, and one Workflow row (a move whose actor the editor cannot word, as built) or say on the Spec that Workflow has none. |
| S4 | A07, A08 and every read | **The disambiguating read is undecided.** A07 reads "Act (PDSA cycle 1) is filled in" (section in brackets) where the picker reads "Act (pdsa_1_act)" (key in brackets) and KGK's reads give the label alone ("Audience is Registrars"). The rule (add the section when two fields share a label?) is stated nowhere; a build will guess. | Q4 below. |
| S5 | F05 to F09, F13, F14 | **"This tool is" shows 4 of the 13 options with no ellipsis** ("Choose…", "Not a WBA instrument", "Mini-CEX", "DOPS", "CBD"). Step 1.26: "offers Not a WBA instrument and the twelve instruments". | Draw all twelve, or `‹the other nine instruments›` as the last option. |
| S6 | C05 (and twin) | **The refusal names one field of two.** "Repeat would copy Date delivered, the form's encounter date field." Teaching session also holds EPA (`epa_id`), the form's EPA field setting, so a real Repeat would name both (the ask's own list: "the same for the EPA field and the rating field"). | Q5. Draw the two-field sentence on this board, since it is the real one for KGK. |
| S7 | D10 vs the ask's refusal 4 | **Row and control carry different words.** At the Cancel row: "Cancel moves to 'cancelled', which is not a state of this workflow." At To: the same plus "Add the state, or change where Cancel goes." D11, D12 and D21 do the same (row: first sentence; control: both). Every other flow puts one text at the place. | Q6. |
| S8 | D13, E10 | **Open states chipped as story.** D13 and E10 (Edit as JSON open) are not Illustrations, but no rewritten step opens it (1.28 now ends on the editor; 1.29 leaves the tab as it opens). If 1.28/1.29's new Expects do open it, say so in Steps. | Chip them, or write the open into 1.28's and 1.29's Do. |

## Nits

- **N1** A08 row 4: the EPA option reads "PAED-001 — …" (a literal ellipsis); the ask's rule is a bracket: `PAED-001 — ‹title›` (and the Spec says DATA).
- **N2** A08b rows 2 to 4: the Field select holds Mini-CEX's own nine fields while the read names ‹a Number field›, ‹a Likert field›, ‹a Multi-choice field›: the
  test lists belong to fields the select does not hold. Bracket the Field select's value on those rows too.
- **N3** D16: the bracketed states and moves carry real words in every Who ("The registrar, or whoever filed it") and Checks ("The whole form") cell. They are
  the defaults, so harmless; say so on the board.
- **N4** C06: the button reads "Repeat 11 times" over "Write a whole number from 2 to 10."; C05 "Repeat 2 times" over a refusal. Offer "Repeat" until the number is accepted (the ask: "Repeat" while empty).
- **N5** R2-0-steps, 1.31: the Expect reads "`KGK` leaves both" with markdown backticks in an HTML table.
- **N6** R2-0-spec § 1: "The design system's records: not in this canvas" is plain and honest, but the ask said they were under `ds/wombat/components/`. Say which
  revision of the design system artifact was read (version 1796215959-994b is named; the canvas's own is 1796124042-b386).
- **N7** F11: a dialog drawn open on Dr Kruger's list at 6.14a; the step only looks at his header. Chip Illustration, or say the dialog is 1.32's twin.
- **N8** "Choose…" (Value, This tool is) beside "Choose a state / a section / a type / what this type is": the noun is dropped only on the first two. House voice
  prefers the noun where there is one.

## Word decisions for the operator

1. **The move's Who help (S1).** "The workflow's state can narrow it further." is false on a move. Drop it, or end it with "Who may make this move is this rule alone." (my proposal; NEW).
2. **A read that must tell two fields apart (S4).** (a) Add the section only when two labels in the form match: "Act (PDSA cycle 1)", as A07 draws (my
   recommendation: KGK's reads stay short); (b) always add it; (c) never, key in brackets in the picker only.
3. **The College's words.** Dialog body "copied into a new draft in College of Paediatricians of South Africa" lacks "the"; the built list subtitle ("the types
   College of Paediatricians of South Africa sets") has the same gap. Fix both ("in the College of …"), or keep as built?
4. **The grammar refusal's words (A12's text, not drawn).** The ask's "built" sentence is "Shown only when: 'between' is not a condition Wombat knows. Use one of: …"; the
   code at HEAD (`ShowIf.Create`, T421) says "The condition on 'complication_details' uses the operator 'between', which Wombat does not know. Use one of: equals, not_equals, …"
   and offers the six machine names, not the tests' words ("is", "is not", …). Which does the build show, and should "Use one of" name the editor's own words?
5. **Repeat's form-setting refusal (S6).** One sentence naming every field it would copy ("Repeat would copy Date delivered, the form's encounter date field, and EPA, the
   form's EPA field.") or the first only?
6. **One text or two at a refused place (S7).** Row: the first sentence, control: both. Or the same two sentences at both?
7. **"Hidden now by its condition: ‹labels›."** The separator for two hidden fields ("A and B"? "A, B"?) and its tense for a hidden section ("Hidden now by its condition: PDSA cycle 2." reads right) are
   not set.
8. **Dr Kruger's draft strip (M2).** Bracket it, or accept "Saved 2026-11-29 by Anton Kruger" as the Illustrations' shared fiction?
