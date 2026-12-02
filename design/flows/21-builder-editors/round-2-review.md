# Flow 21 · round 2 · the merged review

Three Sonnet reviews of round 2's boards (`round-2/project/`: 86 boards at 1280, 81 twins at 390, R2-G03 at 390 only;
the Spec, Spec 2, Spec 3 and Steps; `f21r2.css`), 2026-12-02:
`round-2-review-code.md` (code and DSL truth: 4 M, 16 S, 6 N; opened about ten boards and judged the rest from the ask),
`round-2-review-ds.md` (design system, layout, accessibility: 2 M, 12 S, 8 N; every board's DOM parsed, none rendered),
`round-2-review-cast.md` (cast, values, words, runbook: 5 M, 8 S, 8 N, 8 word questions; every board's text read).
Each file keeps its own rows. This file merges them into one list, numbered here (M, S, N); the round 3 ask cites these
numbers. Where the code review judged a board it had not opened, the integrator read the saved board
(`round-2/project/R2-*.dc.html`) and the code, and says below whether the finding is **confirmed** or **withdrawn**.

Dispositions: **FIX** (a board or a Spec/Steps change in round 3), **BUILD** (code work, no board change; goes to the
build plan, § Build notes), **OPERATOR** (a decision, § Decisions for the operator; round 3 draws the recommendation,
marked pending). A row may carry two (a board fix and a build note).

## What holds (all three agree)

- The cast is the fixtures' and only theirs; acting role, top bar and owner line agree on all 82 page boards; Prof
  Mbatha never edits a College or Demo type, Dr Kruger never sees a KGK type.
- Q14's values are exact (1.27b, 1.27c, 1.32); every Mini-CEX, Procedure Log and QI Project label and key is its seed's;
  KGK's workflow is Step 1.28's JSON; the chooser's 21 and 20 are right (see S4: the list pre-filters).
- The tests per field type are exactly T421's six as `ShowIf.cs` evaluates them; T2, T13, T14, T18 drawn as decided;
  "rule", never "directive"; every save refusal opens "Nothing was saved." / "Everything you typed is kept.".
- No Bootstrap, no hex, no inline style, no undefined class; the mark is the canvas's image on every shell board; one h1
  a board, no skipped heading, every table captioned, no unnamed control, every row action named for its row; Delete
  asks nothing anywhere; unavailable is `aria-disabled` with its reason; contrast pairs recomputed and passing, no new
  token.
- Buildable: no migration and no new authorization rule (code review), given S4's narrowing below.

## The list

### Must (M1–M11)

| # | From | Boards | Finding | Disposition |
|---|---|---|---|---|
| M1 | code M3 | R2-C02, C04, C05; ask SCREEN 3 | **Repeat leaves references dangling.** Repeating `pdsa` removes `plan`, `do`, `study`, `act`; a condition in another section, a move's `requires_fields`, a `field:` rule (move, state, section, field) or a credit `minimum_level_field` naming one of them dangles, and nothing refuses it (only the three form settings are dropped, by `PointerIfStillValid`). A field key the copy would write that another section already holds is not refused either (the drawn refusal checks section keys only). C02's sentence "A condition naming a field of this section names the same field in each copy" is untrue for a condition outside the section. **Confirmed** (C02's panel holds the sentence; `BuilderModels.cs:96-124`). | OPERATOR (Q15: refuse, or repoint) + FIX (C02's sentence reworded; new R3-C07 draws the refusal; C04 adds the field-key check to its words) + BUILD |
| M2 | code M2 | R2-B04, R2-G02 | **"Field 'X' moves from 'A' to 'B'." cannot be produced**, and a moved field is counted removed: `GetPublishWarnings` and `RemovedFieldLabels` look a field up in the draft's section of the same key (`BuilderModels.cs:294-309`, `:359-374`). **Confirmed** (B04 and G02 draw the line). Whatever the line, the "removed" count is a bug: the built pinned line would name the moved field as filed-as-it-was. | OPERATOR (Q16: build the line, or drop it) + BUILD (match by key across sections, either way) |
| M3 | ds M1 | R2-D01 to D18, D21 and twins, R2-G03; worst D16 | **The diagram does not fit its column, and the top-to-bottom form T10 decided is not drawn.** SVG widths 530 / 800 / 2960 px; the 390 twins carry the 1280 SVG unchanged, so every drawing with a move scrolls sideways at 390, and D16 at 1280 too. | FIX (layout by fit: left to right when the columns fit the card at 1:1, else top to bottom; every diagram board and twin redrawn; T10 amended, PROPOSED) |
| M4 | ds M2 | R2-D06, D10, D11, D12, D21, E08, E09; Spec 3 § 10 | **The refused row and card stripe is promised and not shipped.** `.is-refused` is painted only on `.field-row` and `.outline-section-head` (bundle.css 8001-8003); E09's `section.detail-card.is-refused` paints nothing; state and move rows carry no class; `tr.is-editing`'s stripe is on `td:first-child`, but a move or state row's first child is its `th`. | FIX (named classes in f21r3.css, quoted in the round 3 ask; drawn on every refused row and card) |
| M5 | cast M1 | R2-F05, F06, F07, F08, F09, F13, F14 and twins | **"This tool is" help is pre-T179 text** ("Takes effect when you save the draft, not when you publish …"); the code says the opposite (`ActivityTypeEditWords.ToolHelp`, `:141-145`). | FIX (draw ToolHelp as built; see N19 for its "(T179)") |
| M6 | cast M2 | R2-E03, E04, E10 (chip); A08b, D15, E03-E06, E08-E10 (strip) | **Dr Kruger on Mini-CEX (Paediatrics)'s Credit is a state no step reaches**, yet E03, E04, E10 carry no Illustration chip (6.14a opens only the MSF type). Every Kruger board on Mini-CEX shows "Saved 2026-11-29 by Anton Kruger", a draft no step saves. | FIX (chip E03, E04, E10 Illustration; strip "Saved ‹date› by Anton Kruger" on all ten; Spec 2 § 6 lists them) |
| M7 | cast M3 | R2-D20 and twin; Spec 2 § 7 | **D20 brackets the MSF workflow beside invented cells** ("Where a new one starts", "Nobody: no move leaves it." against a bracketed state, over bracketed moves), and Spec 2 says the MSF workflow is "in no reference file"; `msf_cpsa/workflow.json` is in the repo. | FIX (draw the file's values, quoted in the ask; correct Spec 2) |
| M8 | cast M4 | 16 boards (31 with twins): A04, C01, C02, C04, D02, D03, D04, D05, D09, E05, F01, F06, F07, F10, F11, R2-0-steps | **Gendered pronouns for people** in notes and Steps ("she typed 3", "his header", "her own Edit rows"). | FIX (names, "the author", or they/them; mechanical) |
| M9 | cast M5 | R2-C04 and twin | **The Repeat panel's title names the wrong section**: the open section is "Section 4" (`pdsa`), the panel reads "Repeat PDSA cycle". | FIX ("Repeat Section 4") |
| M10 | code S6 (raised) | R2-A15 and twin; A02's note; Spec | **A15 draws behaviour the code does not have.** "Complication is not None" holds while Complication is blank (`ShowIf.cs:123`: `not_equals` is `!Matches`, and an unset value matches nothing), so Complication details **shows** on a blank form; A15's preview has it absent with "Hidden now by its condition: Complication details." Raised to must: a board drawing a false rule. | FIX (A15's preview shows the field, no hidden line) + OPERATOR (Q17: how the read says it) |
| M11 | code M1 | R2-A05 (right), the ask and Spec | **The never-all-hold warning is untrue for Multi-choice**: two "includes" rows both hold when both are chosen (`ShowIf.cs:193-206`). A05 draws a Choice, which is right; the rule as asked ("Choice or Multi-choice") would build wrong. | FIX (Spec: the warning fires on Choice, Text, Number, Date, Scale, Likert, EPA only, never on Multi-choice rows) + BUILD |

### Should (S1–S38)

| # | From | Boards | Finding | Disposition |
|---|---|---|---|---|
| S1 | code S1 | R2-B01, B02 | Move's help "Its key, label and rules stay as they are" under-says: a field with no rule of its own takes its new section's `editable_by` and `show_if` (Mini-CEX: into Entrustment it becomes the assessor's). **Confirmed** (B01's help). | FIX (help gains a clause, NEW) + BUILD (a Publish warning when the destination section's rule or condition differs) |
| S2 | code S2 | none drawn | Moving a section's only field leaves it empty; save refuses `EmptySection`. **Confirmed** (no board or word covers it). | FIX (Spec: the part offers no Move and says why, NEW words) + BUILD |
| S3 | code S3 | ask, Spec | "A hidden field is not filled in" is false: `ShowIf.Holds` reads the stored value, hidden or not. | FIX (Spec line corrected) |
| S4 | code S4 | R2-F11, Steps 6.14a | Code: Dr Kruger's chooser should hold 21 (KGK Teaching Session Log is readable by `MayRead`). **Withdrawn as to the count**: the list query pre-filters institution types to the caller's own institution (`ListActivityTypesAdminQuery.cs:43-54`), so the list, and a chooser built from it (build note 17), give 20, as F11 draws and 6.14a's Actual observed. **Residual, confirmed:** the editor's `CanReadAsync` uses `MayRead` alone, so `/new?from=23` typed by Dr Kruger would load KGK's type the chooser never offers (and `/admin/activity-types/23` opens for Dr Kruger today). | OPERATOR (Q18) + BUILD |
| S5 | code S5 | R2-D02; Spec | A stored final state may carry `editable_by`; ticking Final hides the input and would keep or drop the rule silently. | FIX (PROPOSED: Final clears the rule and the editor says so; unticking before Save draft restores it; words in the ask) + BUILD |
| S6 | code S7 | R2-E04 to E07; Spec | Credit constructs the editor cannot show are more than two: `curriculum_item_field`, a rule with both level properties, `epa_field` with no EPA setting. "From 1" is editor-only (the parser takes any int). A Scale field with no scale credits "Unpinned". | FIX (Spec: the kept-card list; Level from's help for an unbound Scale field) + BUILD (amount < 1 refused in `CreditProblems`) |
| S7 | code S8 | R2-A08b; Spec | DateTime, Checkbox, Rating, Markdown exist in the DSL, not in the builder's 13; a condition naming one needs a row. | FIX (Spec: such a field offers "is filled in / is not filled in" only) |
| S8 | code S9 | R2-D03, D05 | A state or move with a blank or duplicate key, a move with no From or no To: the parser refuses none; a duplicate move key is the worst (the activity page and history name moves by key). | FIX (PROPOSED refusals and words; new R3-D22 draws the duplicate move key) + BUILD |
| S9 | code S10 | R2-D01, D19 | The writer's states line and Who column, and the reader's "States, as saved" Who, need one shared "who may write in this state" function; today's read DTO is built from the saved draft and has no `editable_by`. | BUILD |
| S10 | code S11, ds N5 | A18, D20, E11b; Spec 3 § 11 | `CanWrite` is true in wording mode; every new part must test `editor.CanWrite`. Spec's wording-only text says "offers none of Shown" while A18 reads Shown as text. | BUILD + FIX (Spec: "reads Shown as text; offers none of the part, …") |
| S11 | code S12 | R2-B04, G02; Spec | The new Publish warnings need the published workflow and credit; a condition's value said by its option label; a condition on a rating field or its section, or a move into a conditional section, makes the rated evidence "not guaranteed" (`RatedEvidence.cs:482-486`). | FIX (Spec lists the rated-evidence warning, NEW words) + BUILD |
| S12 | code S13 | R2-F01 to F09 | Copy: (a) the page must itself refuse a system-managed or unpublished `?from`; (b) read only `Published*Json`; (c) "Choose…" needs a state apart from "Not a WBA instrument"; (d) "Copy to a new type" leaves unsaved edits with no guard; (e) a `?from` change must reload. | BUILD (+ Q18 for whose `?from`) |
| S13 | code S14 | R2-F14; Spec | T18's name rule covers types the caller can read; a same-name type the caller cannot read still merges in a portfolio (CR-3 partly fixed). Trim, case-insensitive, exclude itself, full-mode saves only; no unique index. | FIX (Spec: the limit stated) + BUILD |
| S14 | code S15 | R2-A04 to A06, A11 | A group with one child (saved as a bare condition), an empty group (refuse), the depth count (one function for the read and the cut-off), self-reference and cycles across fields (refused nowhere; T4 only stops the editor offering the field itself). | FIX (Spec: the shapes and PROPOSED refusal words) + BUILD |
| S15 | code M4 (lowered) | R2-A16, A17, D12, E08; Spec 3 § 8 | Refusals 1, 2, 3 and 7 are not refused by any code today, and `RefusalPlace` has no state member. **Checked:** Spec 3 § 8 lists F2's checks as new RefusalKinds, PROPOSED, not as built, so the must does not hold; but it omits refusal 7 and the state, rule and field places. | FIX (Spec 3 § 8 adds refusal 7 and the places) + BUILD |
| S16 | ds S1 | A02, A04, A05, A07 to A10, A14, A16, A17 (every board with condition rows) | Condition rows are neither grouped nor named: four stacked controls a row at 361 px, no divider; a screen reader hears "Field, Test, Value" four times. | FIX (each row a `fieldset.condition-row`, legend "Condition ‹n›"; a hairline between rows; NEW rule in f21r3.css) |
| S17 | ds S2 | A01, A10b, B03, C01, C02, C04, C05, C06 (`shownNN-read` absent on Always); A11, A12, A13 (`kr` absent) | Dangling `aria-describedby`. | FIX (draw "Shown always." as the read on Always; give the kept rule's block its id) |
| S18 | ds S3 | every board with an open editor (46 at 1280) | Done / Close carry `aria-expanded="true"` and no `aria-controls`; state, move and credit editors have no container id. | FIX |
| S19 | ds S4 | A13 (`#kj`), D11 (`#se-cancelled`), D14 (`#jr`); D06, D10, D12 | A summary line's target is missing, or is the editor's h4, not the control. | FIX (each line's target named on the Spec; the three anchors corrected) |
| S20 | ds S5 | A04, A05; T5 | Arrowing from "Only when…" to "Always" deletes every typed row at once. | FIX (T5 changed, PROPOSED: the rows are kept until Save draft and come back on "Only when…"; new R3-A05b) |
| S21 | ds S6 | C02 to C06 | The Repeat panel departs from DESIGN.md's form in a note panel (`.detail-card.note-panel`, Cancel `.btn-quiet`) without saying so. | FIX (follow DESIGN.md: `.detail-card.note-panel.note-panel--form`, Cancel `.btn-quiet`) |
| S22 | ds S7 | B02, C03 | A `role="status"` line inserted in the same render as the focus move may not be announced. | FIX (the focused heading's `aria-describedby` names the line) |
| S23 | ds S8 | D11 | The refusal sits inside the row header `th`, so it becomes part of every cell's row name. | FIX (its own cell; named by the row's Edit and Delete) |
| S24 | ds S9 | D01 to D18 | `.wd-scroll` is not a keyboard region; the SVG and the figure are both named by the whole figcaption. | FIX (with M3 nothing scrolls, so `.wd-scroll` goes; the SVG gets a short name of its own) |
| S25 | ds S10 | A11 to A14 | "Edit this rule as JSON" and "Replace it" lose their field; two kept rules on a page share names. | FIX (`aria-label`s that begin with the visible words) |
| S26 | ds S11 | A02, A04, A05, D02, D05, D10, D12, D21 | The focus marker is missing where the ask says the focus moves. | FIX |
| S27 | ds S12 | F13 | Dr Kruger's Scope radios are not 6.14a's markup (`role="radiogroup"`, `aria-required`, the target inside). | FIX |
| S28 | ds (DESIGN.md row 12) | R2-B04, G02 | The built pinned line ("Activities already filed stay on version 1. Only activities filed after the publish use version 2.", `ActivityTypeEditWords.PinnedLine`, `:418-424`) is absent from both Publish tabs. **Confirmed** in the boards' text. | FIX |
| S29 | cast S1 | D04, D05, D09 to D12, D15, D18, D21 | A move's Who help ends "The workflow's state can narrow it further." (T418's field and section sentence, `ActivityTypeEditWords.cs:310`); untrue for a move. | OPERATOR (Q19) |
| S30 | cast S2 | A08, A08b | No set-only type row (User, Procedure reference, File, Signature), the case with no Value. | FIX (a row on A08b: Assessor, "is filled in / is not filled in") |
| S31 | cast S3 | Spec 1 to 3 | Words and edge cases the ask told the Spec to hold are missing: "Kept as written: ‹property›."; a condition on its own field, on a field in a hidden section, a copy whose credit names another curriculum's item, a College copy of an institution's type, Move on a one-section form; Workflow's kept row; "Shown always." on no board. | FIX (Spec 2 gains "Kept as written and the edge cases"; S17 draws "Shown always.") |
| S32 | cast S4 | A07 and every read | Which read tells two same-labelled fields apart is undecided ("Act (PDSA cycle 1)" against "Act (pdsa_1_act)"). | OPERATOR (Q20) |
| S33 | cast S5 | F05 to F09, F13, F14 | "This tool is" shows 4 of 13 options with no ellipsis. | FIX (the other nine as one bracketed option) |
| S34 | cast S6 | C05 | The form-setting refusal names Date delivered alone; Teaching session also holds EPA, the EPA field setting. | FIX (PROPOSED: one sentence naming every setting it would copy) |
| S35 | cast S7 | D10, D11, D12, D21 | Row and control carry different words (row: first sentence; control: both). | FIX (PROPOSED: the same words at both places) |
| S36 | cast S8 | D13, E10 | Edit as JSON open, chipped as story; no rewritten step opens it. | FIX (chip Illustration) |
| S37 | cast word 5 | C05 | (See S34.) | (merged into S34) |
| S38 | cast word 7 | A02, A15, B02 | "Hidden now by its condition: ‹labels›." has no stated join for two or more. | FIX (PROPOSED: "A and B", "A, B and C", the Repeat line's join) |

### Nits (N1–N26)

| # | From | Where | Note | Disposition |
|---|---|---|---|---|
| N1 | code N1 | `BuilderRefusal.MoveLabel` | Reads a `label` no transition has; remove the dead branch. | BUILD |
| N2 | code N2 | `RefusalPlace.DirectiveNumber`, `EvidenceEpa.cs` | Comments record the "Credit:" rule T13 reverses. | BUILD |
| N3 | code N3 | D11; `WorkflowParser.cs:184-188` | The unreachable refusal is one sentence listing every state, printed under one state; emit one place and one sentence per state. | BUILD + FIX (Spec) |
| N4 | code N4 | Test select | `ShowIf.OperatorNames`' order is the unknown-operator sentence's; the Test select's order is the boards'. Keep apart. | BUILD |
| N5 | code N5 | Spec | A renamed state key: history rows and pinned activities keep the old key on their version; no data rule. | FIX (Spec line) |
| N6 | code N6 | Value input | A Text value is compared exactly: never trim or reformat it. | BUILD |
| N7 | code S16 | A08; Spec | An EPA condition stores an id a copy into another scope may not offer; a Scale condition stores a level number meaningful only against its scale. | FIX (Spec line) |
| N8 | ds N1 | A11 to A14 | `ul.list-unstyled` loses list semantics in Safari/VoiceOver: `role="list"` on `.kept-rule` and its lists. | FIX |
| N9 | ds N2 | D04, D05, D09, D15, D18 | "Fill with": `aria-labelledby` its visible span, not a second `aria-label`. | FIX |
| N10 | ds N3 | A05; T3 | Say whether the never-all-hold Alert and the hidden line are silent or live. | FIX (Spec: both silent, standing text; PROPOSED) |
| N11 | ds N4 | A01 to A18 | "Shown, Show this field, Always" read twice: the inner legend visually hidden. | FIX |
| N12 | ds N6 | D02 to D04, E04 | One editor open at a time on the Workflow tab, across states, moves and credit: say so and draw it. | FIX (Spec) |
| N13 | ds N7 | E02 | Optional: the reason's "Form tab" as a link. | FIX (optional; not drawn unless free) |
| N14 | ds N8 | D boards | Diagram text 12 / 13 px: fine at 1:1; say it is never scaled. | FIX (Spec) |
| N15 | cast N1 | A08 | "PAED-001 — …" literal ellipsis: `PAED-001 — ‹title›`. | FIX |
| N16 | cast N2 | A08b rows 2 to 4 | The Field select's value belongs to fields the select does not hold: bracket it. | FIX |
| N17 | cast N3 | D16 | Bracketed states carry real default words in Who and Checks: say they are the defaults. | FIX |
| N18 | cast N4 | C05, C06 | "Repeat 11 times" over a refusal: offer "Repeat" until the number is accepted. | FIX |
| N19 | integrator | F05 to F09, F13, F14; `ActivityTypeEditWords.cs:144` | The built ToolHelp prints a task id to authors: "… keep the instrument they were filed as (T179). …". | FIX (boards draw it without "(T179)", marked) + BUILD (drop it from the constant) |
| N20 | cast N5 | Steps 1.31 | Markdown backticks in an HTML table. | FIX |
| N21 | cast N6 | Spec 1 § 1 | Say which revision of the design system was read (1796215959-994b named; the canvas's is 1796124042-b386). | FIX |
| N22 | cast N7 | F11 | The dialog open on Dr Kruger's list at 6.14a is no step's: chip Illustration. | FIX |
| N23 | cast N8 | Value, This tool is | "Choose…" where a noun exists: "Choose a value", "Choose what this type is". | FIX |
| N24 | cast word 6 | D10 to D12, D21 | (See S35.) | (merged into S35) |
| N25 | cast word 8 | M6 | Dr Kruger's draft strip: bracketed (M6). | (merged into M6) |
| N26 | cast word 3 | F11; the built list subtitle (Steps 6.14a) | The College's name without "the" in the dialog body and the list subtitle. | OPERATOR (Q21) |
| N27 | cast word 4 | A12, A13; Spec | Which sentence a condition with an unknown operator, typed in the rule's JSON box, gets. | OPERATOR (Q22) |

**Counts by disposition** (73 rows; each counted once, by its first disposition; S37, N24 and N25 are merged into
other rows and not counted): **FIX 58** (M3 to M11; S1 to S3, S5 to S8, S11, S13 to S28, S30, S31, S33 to S36, S38;
N5, N7 to N23); **BUILD 8** (S9, S10, S12; N1 to N4, N6); **OPERATOR 7** rows (M1, M2, S4, S29, S32, N26, N27) carrying
the **8 decisions** Q15 to Q22 (Q17 rides on M10, a FIX). Rows with a second disposition: M1 (FIX, BUILD), M2 (BUILD),
M10 (OPERATOR), M11, S1, S2, S5, S6, S8, S11, S13, S14, S15, N19 (BUILD), S10, N3 (FIX), S12 (OPERATOR).

## Decisions for the operator (Q15–Q22): all eight accepted as recommended, 2026-12-02

Round 3 draws each RECOMMENDATION, marked "(decided by the operator, 2026-12-02)", so the main session can flip one
before sending. Pronouns are not among them: every board uses names or they/them (M8).

**Q15 (M1). Repeat, when a key it removes is named from outside the section.**
- (a) **RECOMMENDED:** refuse before writing, under "How many times", one line per reference ("Repeat would give Plan
  a new key in each copy, but move Submit requires Plan. Change that first."); also refuse a field key the copy would
  write that another section holds. Nothing guessed, and Repeat stays a one-shot that writes only inside its section.
- (b) Offer to repoint each outside reference to the first copy (`plan` to `pdsa_1_plan`), listed in the panel before
  Repeat is pressed.
- (c) Repoint them silently to the first copy.

**Q16 (M2). Publish's "moves from … to …" line.**
- (a) **RECOMMENDED:** build it: `GetPublishWarnings` and `RemovedFieldLabels` match a field by key across sections;
  a moved field gets the move line and is never counted removed. The count fix is needed either way.
- (b) Drop the line; fix only the "removed" count, so a move publishes with no warning.

**Q17 (M10). "is not" holds while the field is blank.**
- (a) **RECOMMENDED:** keep the evaluator (T421's, shared with the server) and say it: the read of an "is not" row adds
  ", or is blank" ("Shown when Complication is not None, or is blank."), on the row, in the editor and in a reader's
  View; procedure_log's preview shows Complication details on a blank form.
- (b) Change T421's rule so an unset value fails "is not" (hidden until chosen): an evaluator change on server and form,
  and procedure_log's behaviour changes.
- (c) Keep the words as drawn and accept the mismatch (not recommended: the read would be untrue).

**Q18 (S4, S12a). What `/admin/activity-types/new?from=‹id›` may copy.**
- (a) **RECOMMENDED:** exactly what the chooser offers: a published, not system-managed type that the caller's list
  shows (the list's rule, which keeps institution types to their own institution). Anything else reads as the page's
  Unavailable. The wider gap (Dr Kruger can open `/admin/activity-types/23` by address today, because the editor's read
  uses `MayRead` alone) is filed as its own task, not fixed here.
- (b) What the editor can read (`MayRead`): a typed `?from=23` lets Dr Kruger copy KGK's type though the chooser never
  offers it.

**Q19 (S29). A move's "Who moves it" help, whose last sentence "The workflow's state can narrow it further." is untrue
for a move.**
- (a) **RECOMMENDED:** drop the sentence on a move; the grammar help ends at "… + for both.".
- (b) Replace it with "Who may make this move is this rule alone." (NEW, the cast review's).

**Q20 (S32). A read that names a field whose label another field shares.**
- (a) **RECOMMENDED:** add the section in brackets only when two labels in the form match ("Act (PDSA cycle 1) is
  filled in"); KGK's reads stay "Audience is Registrars". The picker keeps the key in brackets, as built for Form
  settings.
- (b) Always add the section.
- (c) Never: the key in the picker only.

**Q21 (N26). "the College".** The copy dialog's body reads "copied into a new draft in College of Paediatricians of South
Africa"; the built list subtitle has the same gap ("the types College of Paediatricians of South Africa sets",
`ActivityTypesListWords.cs:51`).
- (a) **RECOMMENDED:** "the College of Paediatricians of South Africa" in both (the subtitle is a built-word change,
  and 6.14a's Expect with it).
- (b) Keep the built subtitle, and write the dialog the same way, without "the".

**Q22 (N27). The words of a condition typed under "Edit this rule as JSON" with an operator Wombat does not
know.** The ask quoted "Shown only when: 'between' is not a condition Wombat knows. …"; the code at HEAD (`ShowIf.Create`,
T421) says "The condition on 'complication_details' uses the operator 'between', which Wombat does not know. Use one of:
equals, not_equals, is_set, is_not_set, greater_than, less_than."
- (a) **RECOMMENDED:** the built sentence as it is: the box holds JSON, so the operator names are what the author
  types.
- (b) A builder-only sentence naming the tests' words ("is", "is not", …) beside the JSON names.

**Settled in the round 3 ask instead (PROPOSED, not put to the operator):** cast words 5 to 8 (S34, S35, S38, M6's
bracket); S5 (Final clears a state's rule, and says so); S8 and S14's refusal words; S20 (T5 keeps the rows); S21 (the
panel follows DESIGN.md); M3's layout by fit (T10 amended).

## Build notes (to the build plan; the code review's, consolidated)

**§ 0 / lane A (Domain, conditions; two Sonnet reviews).**
1. `VisibilityCondition` becomes a leaf or a group (`all_of` / `any_of` around a list). `FormSchemaParser` parses and
   `WriteVisibilityCondition` serializes both; `EnsureAllowedProperties` per shape; refuse an empty group and a node
   mixing shapes; bound the depth, counted by one function the read and the editor's cut-off share (S14). A one-child
   group saves as a bare condition. `ShowIf`: `Holds`, `FieldsRead` (union of leaves), `CanHide`; `Create` for leaves.
   Lists need value equality, or compare serialized text as `SystemManagedWording.SameBeyondWording` does.
2. Cross-schema checks in `ActorFieldRules.PublishProblems` (run in `ActivityType.ParseAll` on every save and publish):
   a `show_if` naming no field of the form (refusal 1); an operator the field's type does not take (refusal 2: numeric
   operators only on Number, Scale, Likert, Rating); self-reference and any cycle across fields (S14). New `RefusalKind`s
   with section, field and named-field members, so `BuilderRefusal.AddFormPlace` words them at the row.
3. `BuilderSchemaModel` carries a group, a kept (deep) group as raw JSON verbatim, and the one-level rows; `ToJson` writes
   them; `SeedRoundTripTests` gains a group (the T133 trap); `ActivityTypeSeedRefresher` canonicalises through
   `Serialize`, so groups must serialize identically.
4. `GetPublishWarnings` and `RemovedFieldLabels` match fields by key across sections (M2, whatever Q16 says); add the
   condition, moved-field, state and move warnings, the destination-section rule warning (S1) and the rated-evidence
   line (S11); widen the inputs to the published workflow and credit; a condition's value said by its option label.
5. The never-all-hold warning never on Multi-choice "includes" rows (M11).
6. Repeat is model code: before writing, check every outside reference and every field key it would write (M1, per
   Q15). Move: no Move for a section's only field (S2).
7. Wording-only mode: every new part tests `editor.CanWrite`, not the page's `CanWrite` (true in that mode,
   `ActivityTypeEdit.razor.cs:195`); `ActivityTypeWordingTests` holds each off (S10).

**Lane C (Workflow).**
8. `WorkflowParser` refuses a move from a terminal state (T14, at the move), a duplicate state key, a duplicate move key,
   a blank key, a move with no From or no To (S8); each with a place: `RefusalPlace` gains `StateKey`; the unreachable
   refusal becomes one place and one sentence per state (N3); `ActorFieldRules.FieldRuleLocations` places a state's rule.
9. `ActorFieldRules.PublishProblems`: `requires_fields` naming no field (refusal 3), at the move. `BuilderRefusal.AddWorkflowPlace`
   targets the row, the state row, the From checkbox, the To select, or the box while Edit as JSON is open; the prefix
   "Workflow, state ‹label›:".
10. One shared "who may write the form in this state" on `Workflow` (terminal, or no outgoing move, else the rule, else
    the default), used by the reader's DTO (`ActivityTypeStateReadDto` gains the words, T20) and the writer's model (S9).
11. The page's view model over states, moves and `requires_fields`; every edit rewrites `_workflowJson` through
    `WorkflowParser.Serialize` (so `HasUnsavedEdits` stays canonical-to-canonical); a key rename rewrites the start and
    every From/To (T9); ticking Final clears the state's rule, unticking before Save draft restores it (S5); the diagram
    computed from the model, its layout by fit (M3).
12. Remove `BuilderRefusal.MoveLabel`'s dead `label` branch (N1).

**Lane B (Credit).**
13. `EvidenceEpa.CreditProblems`: `minimum_level_field` naming no field, or not a Scale field (refusal 7), with
    `DirectiveNumber`; an amount below 1 (S6). `BuilderRefusal.AddCreditPlace` words "Credit, rule ‹n›:" and places at the
    card. Kept cards for: a fixed level, a literal item, `curriculum_item_field`, both level properties. Update the
    comments that record the old "Credit:" rule (N2).
14. "Level from" lists the model's Scale fields; an unbound one says it credits unpinned (S6); "Add a credit rule"
    unavailable while the model's EPA setting is null.

**Lane D (Copy, Repeat, the name rule).**
15. `?from=`: read the source through the editor query; refuse what the chooser would not offer (Q18: the list's rule),
    a system-managed or an unpublished source; take only `Published*Json`; key blank, name "‹name› (copy)", description
    blank, Active ticked, scope the first writable; an unchosen instrument state apart from "Not a WBA instrument", and
    "Choose what this type is." in `CheckBeforeSend`; a `NavigationLock` (or a guard) on "Copy to a new type" with unsaved
    edits; reload when `?from` changes on the same component (S12).
16. `SaveActivityTypeDraftCommand`: the name rule (T18) beside `KeyTaken`; readable set by the list's projection; exclude
    the type's own id; trim; case-insensitive; full mode only; no unique index (S13).
17. The list: the chooser reads the list DTO's rows (id, name, owner, published, system-managed), no new query; the header
    button `aria-disabled` when none qualifies (T15).
18. `ActivityTypeEditWords.ToolHelp` loses "(T179)" (N19); Q21's "the" in `ActivityTypesListWords.cs:51` if taken.

**Tests.** `ActivityTypeWordingTests` (nothing new offered); `BuilderPreviewParityTests` (a condition, a group and an "is
not" on a blank field hide and show alike in the preview, the filing page and the server); each new refusal at its
place; a group round trip; Move keeps keys, conditions and settings; a moved field is never "removed"; Repeat's
refusals; the name rule on a copy and on an ordinary save; a key rename across moves.

**File as its own task (not this flow):** the editor's read rule (`MayRead`) is wider than the list's (Q18's (a)); a
same-name type the caller cannot read (S13).

## DESIGN.md changes (the boards' rules as text the build must carry)

The DS review's twelve, with the code review's, consolidated; round 3's Spec writes each out.

1. **§ Builder layout, "The outline":** a row reads its condition in words under its meta line; a field's editor ends with
   **Shown** (legend; Always / Only when…; each condition a `fieldset.condition-row` with legend "Condition ‹n›"; Field,
   Test, Value, Remove; all of / any of from two rows; the read; Add a condition), then **Section** (Move to; a field's
   only; none for a section's only field); a section's editor ends with Shown, then **Repeat this section…** (a form in a
   note panel). The tests per field type (ShowIf's six; set-only types two; "is not" reads ", or is blank" per Q17). The
   preview's line "Hidden now by its condition: …" under h2 Live preview, outside ActivityForm. The kept-as-written
   pattern on Form (a nested list, `role="list"`, carried verbatim; "Edit this rule as JSON", "Replace it"), and on
   Workflow and Credit.
2. **"Who fills it in":** delete "A workflow state's `editable_by` stays in the Workflow JSON: the builder has no state
   editor"; add the state's input, its "Nobody" reads, and that Final clears a state's rule (S5).
3. **"Workflow and Credit":** the States and Moves tables are the writer's editor (captioned, Edit and Delete a row, the
   editor in place, `tr.is-editing`), the start select, Final a checkbox, From as checkboxes, Fill with, one editor open at
   a time on the tab; the derived diagram (a writer's only, never saved, laid out by fit: left to right when its columns
   fit at 1:1, else top to bottom; never scaled, never scrolled; its SVG's short name; the tables its text equivalent);
   the credit rules as `.detail-card` rules; Edit as JSON (a disclosure, closed as the tab opens, one source at a time).
   A reader's Workflow gains "States, as saved".
4. **T407's wording-only paragraph:** "reads Shown as text; offers none of the Shown part, Section, Repeat this section…,
   the workflow editor, the credit editor, Edit as JSON or Copy to a new type."
5. **§ Form system, refusals:** the prefixes "Workflow, state ‹label›:" and "Credit, rule ‹n›:"; F2's places; the same
   words at the row and at the control (S35); each summary line's target named (S19); the refused row and card stripe and
   its selectors (M4).
6. **§ Form system, "A form in a note panel":** the Repeat panel as its second instance, inside a section's editor,
   `.detail-card.note-panel.note-panel--form`, Cancel `.btn-quiet`; its refusals under its input, no summary.
7. **§ Table system, stacking:** the workflow tables stack from 1150 px; a stacked table that holds an editor row is laid
   out fixed; a key under its name breaks only where it would overflow; a row holding its editor is two `tr.is-editing`
   rows and the stripe reaches a `th` first child (M4).
8. **§ Button system:** buttons that fill an input (Fill with: `aria-labelledby` its visible label, each names what it
   fills, replaces the text, moves the focus, says what it replaced); a disclosure button (Edit as JSON: `aria-expanded`,
   `aria-controls`, read on the server on close); Done and Close carry `aria-controls` to their editor; three more
   `aria-disabled` reasons.
9. **§ Accessibility:** an in-place status line after a focus move is named by the focused heading's
   `aria-describedby`; condition rows are named groups; a radio that removes work keeps it until Save draft (S20).
10. **§ Alerts:** a warning Alert inside an editor (never-all-hold, silent standing text); the info "A copy of …".
11. **§ ConfirmDialog (dialog with a field):** a select as the field, `optgroup`s, its refusal, Cancel and Escape back to
    the trigger; the list header's second action and its unavailable form.
12. **§ Builder header:** "Copy to a new type" (`a.btn.btn-outline`) on a published, not system-managed type; the new
    draft at `/new?from=‹id›` (Q18's rule); the name rule (T18) with its limit; the Publish tab's new warnings with the
    built pinned line (S28).

## Design system re-sync

To **version 63** with the build, after the lanes; each record names what it gains.

- **ActivityTypeBuilder:** Copy to a new type; `/new?from=‹id›` (info Alert, Name default, Scope read-out, This tool is
  required with ToolHelp as built); the copy dialog is ConfirmDialog's; KeyTaken, tool required, name taken; the Publish
  tab's new warnings and pinned line; the narrow-width sentence for the header actions. Catch up T407 and T418.
- **ActivityTypeOutline:** the row's read line; Shown and its states (Always, Only when…, two rows, warning, kept rule,
  Replace it, rows kept on Always); `fieldset.condition-row`; Section; Repeat and its panel; the hidden line; the status
  lines and the focus after Move and Repeat; wording-only's reads; `.kept-rule`; Done's `aria-controls`.
- **ActivityTypeReadouts:** rewritten for a writer's editor: States and Moves tables, the three editors, the chips, the
  diagram and its fit rule, Edit as JSON's six states, credit and kept cards, the reader's "States, as saved", the 1150
  stack, `.workflow-diagram` and parts, `.workflow-readout` CHANGED; `preview.html` with an editor row and one diagram.
- **ActivityTypes:** the header's second action, its unavailable form, the count after a copy.
- **ConfirmDialog:** a dialog with a select field. **RefusalSummary:** the new prefixes, the places, a line's target.
- **FormField:** the condition row, the kept-rule read, read-outs for Scope and Matches through, the number input's help.
- **Button:** the chips, the disclosure button, the three `aria-disabled` reasons.
- **DataTable:** a row that holds its editor, `th` as its first child, the refused-row stripe, the 1150 stack.
- **Alert:** the warning inside an editor; the copy's info. **ActivityForm:** a hidden field is absent; the line stands
  outside it. **TabBar:** Workflow and Credit in the count examples.
- **project/README.md, design-system.json:** the class table (`.kept-rule`, `.condition-row`, `.workflow-diagram`, the
  stripe selectors), the version, the known gaps.
- **Caught up while re-syncing (lagging since version 62):** T401's Status sections, T390's pager, T418's input, T407's
  wording mode, T385's whole dates.
- **Not re-synced:** tokens (none new), Icon (`plus` only), PageHeader, the shell.
