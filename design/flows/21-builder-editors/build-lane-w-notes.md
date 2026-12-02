# T420 lane W: the documents, the runbook and the v63 records (build notes)

One Opus agent, on `t420` after the merge of A–D and the integrator's four fixes (`fdd22f0f`), 2026-12-02. Sources:
`build-plan.md` § 6, `build-merge-notes.md` § 5, the lanes' notes (`build-s0-notes.md`, `build-lane-{a,b,c,d}-notes.md`),
`round-2-review.md` ("DESIGN.md changes" 1–12, "Design system re-sync"), `round-3/boards-text.md` (`R3-0-spec-3` § 5,
`R3-0-steps`). **The code on `t420` was the truth**: where a note and the code differed, the code is described (§ 5).
Commits: `2eafd468` (DESIGN.md, CUSTOMIZATION.md, the runbook, contracts § 6), `01a4ff91` (the v63 records), and this file.

## 1. DESIGN.md

- **Banner**: a Flow 21 line after flow 20's. **§ Builder layout**: its banner; the class list (`.condition-row`,
  `.kept-rule`, `.shown-part`, `.section-part`, the diagram's classes); Copy to a new type; a new type from an existing
  one (`?from=`, Q18, the notice, This tool is's Choose state); the name rule with its limit (T423); Shown, kept as
  written, Section: Move to…, Repeat this section…, the preview's hidden line; Who fills it in (the false "the builder has
  no state editor" removed; the state's input, its reads, Final clearing the rule); **Workflow** (the tables, the editor in
  place, Fill with, the key rule), **the derived diagram** (two drawings, `wd-fit-‹n›` and the container query, 308px),
  **Credit** (cards, the editor, kept cards, Add's reason), **Edit as JSON** (closed as the tab opens; open, the one
  source; held while the model is unwritable; a reader gets none); Publish's new lines; the read's "States, as saved" and
  its 1150px stack; the wording-only paragraph (change 4, S10).
- **§ Form system**: flow 21's prefixes and places (S19, S35), what the page refuses before sending, the condition row;
  the note panel's second instance (Repeat). **§ Table system**: the workflow tables stack from 1150px, a row holding its
  editor, the stripes (R1), forced colours; the flow 16 paragraph no longer puts "Moves, as saved" in the 1024px stack.
  **§ Button system**: Fill with, the disclosure, the three `aria-disabled` reasons and New from an existing type…'s,
  Copy to a new type's guard. **§ Alerts**: the warning inside an editor (and its hand-written markup, § 5), the copy's
  notice. **§ Accessibility**: a status line named by the focused heading; condition rows as named groups; Always keeping
  work; ids; 44px below 641px in the new parts. **§ app.css section order**: "The builder's editors (flow 21)" with its
  two sections; flow 16's and flow 17's lines corrected. Two stale lines elsewhere mended (the refusals' "move's JSON",
  the task-graph line on the JSON tabs).

## 2. CUSTOMIZATION.md

§ Schema format: `show_if` groups (`all_of`, `any_of`, three group levels, `MaxDepth` 4), the parser's refusals, the
value read exactly, each operator's meaning (including `not_equals` holding on a blank, text compared exactly, a
number stored as a number compared as one), the closed set by type (`ShowIf.OperatorsFor`; Checkbox `true`/`false`), the
save's cross-checks; Repeat replaces "no repeatable sections". § Workflow format: "What a save refuses". **§ Builder scope
rewritten** from `T019-builder-plan.md` as built: what is built (the form editor, conditions, Move, Repeat, the workflow
and credit editors, Edit as JSON, the copy, F2), and what is later (drag and drop, nested data, the template library,
drawn signatures, a canvas editor, a move label input, repointing on Repeat). § Rendering's and § Trade-offs' builder
lines brought to it.

## 3. The runbook (Expects and Notes only; no Actual or Gap written)

| Step | File | Changed | Source |
|---|---|---|---|
| Goal 4 | act-1 | three KGK types: the teaching log (with its condition, published), KGK QI Project (Repeat, a draft), KGK Case Presentation Log (a copy, a draft) | lanes A, D |
| 1.24 | act-1 | New from an existing type… beside New activity type; Note | R3-F01 |
| 1.25 | act-1 | Copy to a new type in the header; each View ends "Shown" / "Always"; Workflow's "States, as saved" (Requested "The person Assessor names") and each row header's key; no Add a credit rule, no Edit as JSON; Note | R2-D19, F10, R3-A18; `WorkflowReadout`, seed |
| 1.26 | act-1 | the list's second action; the default draft's Workflow and Credit as the editors show them; Note | R3-F01 |
| 1.27 | act-1 | Shown, Section, Repeat at the editors' ends; Note | R3-A01, B03, C01 |
| 1.30 | act-1 | version 1 carries 1.27b's condition; Note | R3-0-steps |
| outcome | act-1 | 15 types in KGK's reach; `count(*)` 25; the teaching log's `show_if` in its query; a new query for the two drafts; Save drafts "at least 8" | §§ 1.26–1.32 |
| 6.14a | act-6 | Do: open the copy dialog and Cancel; the subtitle's "the"; the dialog's 20 types in two groups; the MSF type: Workflow a reader's, Shown as text, no Shown part, no Section, no Copy; Prof Mbatha's "25 activity types." | R3-A18, D20, F11; lanes B, D |
| A.7.9 | appendix | Do: Edit the form, then the Workflow tab; the conditioned row's read; the Workflow tables stacked, 44px, the diagram top to bottom; Note | R3-G03, R2-A06 |
| states.md | — | eleven rows refreshed (1.24's header, the counts 24, the draft row's span, the empty scratch's three KGK keys, 1.25's Copy, 1.28's words now in Cancel's editor, 1.29's Add and closed JSON, A.7.9's Workflow capture, **the publish-warnings and publish-dialog scratches now delete Learning objectives, not Audience**); 19 new rows, each "Not yet captured (T420)" | lanes' notes § 5 |
| coverage.md | — | a T420 paragraph (341 steps, 80 page files, 90 templates); the list's and builder's page rows (1.27b, 1.27c, 1.32; `?from=`); `/activities/new` + 3.18b; journeys; two Not played rows (Illustrations; the editors' refusals) | — |

Every changed step's Note says "The Actual below predates T420; the next replay records its own." (1.28, 1.29 and 1.31
already did; 1.27b, 1.27c and 1.32 are new and unplayed.) **Departures from the brief**: the brief said Expect and Note
only; 6.14a's and A.7.9's Do each gained a clause, since their new Expects (the dialog's choices, the Workflow tables at
390) need a press no Do made. The brief's "Save drafts 3 → 7" is **8** by the steps as written: 1.26, 1.27, 1.27b, 1.27c
(three), 1.28, 1.32 (lane D's count left out 1.27b's).

Checks: `sync_verbatim_steps.py` re-pasted 10 flow files (pointers, and 17's and 21's copies);
`check_verbatim_steps.py` 458 verbatim steps, 0 problems; `check_flow_completeness.py` every ASK ok, 341 runbook steps,
none unnamed; `dotnet test tests/Wombat.Web.Tests -c Release --filter "ScenarioRulesTests|ScenarioRunbookTests"` 49
passed, 0 failed.

## 4. Contracts § 6 and the v63 records

- **`build-contracts.md` § 6**: each lane's NEW-words table merged as its notes give it (§ 0 with § 7's two NEW
  sentences, A, B, C, D); a sample of each checked against the code (all found as written).
- **`design/system/` (version 63, written, not published)**: ActivityTypeOutline, ActivityTypeReadouts (rewritten: the
  old renditions of the JSON under the read removed), ActivityTypeBuilder and ActivityTypes, README and preview each;
  flow 21 paragraphs on ConfirmDialog, RefusalSummary, FormField, Button, DataTable, Alert, ActivityForm and TabBar;
  the system README's flow 21 section, its known gaps, the components paragraph and icons; `components/bundle.css`
  re-copied from app.css (flow 21's two sections and the drift since `2d0dd1d9`). **No new record folder**: the new
  components (ConditionPart, WorkflowEditor, WorkflowDiagram, CreditEditor, RepeatPanel, CopyTypeDialog, …) are recorded
  in the builder's three records and ActivityTypes, as flow 17 recorded WorkflowReadout and the rest, and as
  `round-2-review.md`'s re-sync list names them. `design-system.json` is untouched (no record added; its `lastChange` is
  the publish's).
- **The previews' new renditions are bUnit renders** of the built page (a throwaway test, not committed, rendered each
  state and wrote its markup; `blazor:` attributes stripped, ids prefixed `pvNN-` a rendition, the `plus` icon inlined).
  Checked: no duplicate id, no dangling `for`/`aria-*`, every class in `bundle.css`, no hex, no localhost. **The
  `@dsCard` heights are estimates** (Builder 11200, Outline 13500, Readouts 9600, ActivityTypes 4300): measure them at
  the publish. Not caught up (step 8's): T401, T390, T418, T407, T385 beyond what these records touch.

## 5. Where the code and a note differ (the code described)

1. **The never-all-hold warning is a hand-written `div.alert.alert-warning`** in `ConditionPart.razor`, not the `Alert`
   component, which DESIGN.md § Alerts forbids ("Never hand-write `<div class="alert …">`"). It has no role, so it reads
   as `Role=""` would. Written as a gap in DESIGN.md, Alert and ActivityTypeOutline: **for the sweep** (a one-line fix).
2. The credit cards sit inside `div.credit-readout`, not beside it.
3. A Counts of 0 is a whole number to the model, so Edit as JSON stays open to it; it is refused at Save draft ("Credit,
   rule 1: Counts must be a whole number from 1."), and only a non-integer holds Edit as JSON.
4. The diagram's `h3` "Drawn from the tables" stands outside the `figure`; the top-to-bottom drawing of KGK is 296px wide.
5. Remove's name is "Remove condition ‹n› of ‹owner›"; the kept rule's lead "Shown when any of these hold:".

## 6. For the sweep and the replay

- **States.md's scratches**: the T398 publish-warnings and publish-dialog rows deleted Audience, which 1.27b's condition
  now reads, so that save would be refused (refusal 1); they now delete Learning objectives. The empty-catalogue scratch
  moves KGK's three types, not one.
- The condition row from 900 to 1100px (S-4); the diagram's turn against R3-0-check-2; the 12-state fixture at 308 and
  390; the hidden SVG in a screen reader's tree; every control 44px below 641px; a copy's arrival focus (lane D, 5).
- A.7.9 and 6.14a's new Do clauses; states.md's 19 new rows to capture; `check_baseline_paths.py` will name them
  missing until they are taken.
