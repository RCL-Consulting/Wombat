# T019-b to -g: the builder's later features: a plan (2026-12-02)

**Status:** adopted 2026-12-02. The operator answered "proceed", taking every recommendation in § 6: one flow (T420), structured workflow
editing, "Repeat N times" over flat keys, the three drops, and F1 first (T421). T019-b to -g were dropped and point here.
**Sources:** the audit `T019-builder-audit-2026-12.md` (beside this file); the six task files (`tasks/queued/T019-*.md`, written June 2026); a read-only audit of the code at
`33b92bc6` (2026-12-02); flow 17's records (`design/flows/17-activity-type-builder.md`); `CUSTOMIZATION.md` § Builder
scope; `DESIGN.md` § the activity-type builder.

## 1. Why the task files cannot be built as written

They predate flow 17 (T398), which redesigned and rebuilt the builder. Flow 17 left all six as "later, not built".
Against today's code:

- **Every file path is stale.** The builder is one page: `ActivityTypeEdit.razor` (with its `.cs`), `BuilderModels.cs`
  and a set of words and refusal files. There is no `FormTab`, `ShowIfEditor`, `ConditionEvaluator`, `FieldRenderers/`,
  `Wombat.Web.styles.css` or `Infrastructure/Portfolio`.
- **Several "existing" features never existed:**
  - the builder has no "Test against sample activity" or "Test transition" button and no state diagram (flow 17 Q2
    decided against a diagram);
  - the builder has **no show_if editor at all**;
  - the signature field is a plain text box and File is a stub, and there is no upload store;
  - nothing cross-checks `requires_fields` or the credit fields against the form.
- **Two semantics are wrong in the tasks.**
  - **Credit's "minimum level"** (T019-e): the task treats it as an author's threshold ("level 3 or above"). In the
    engine, it is the field that holds the rating, compared against the curriculum item's own stage-aware level.
  - **show_if** (T019-f): it is evaluated in two places with **different operator sets**. The server knows `exists`
    and `truthy`; the form knows `is_set` and `greater_than`. Only `equals` and `not_equals` agree. The one seed that
    uses show_if survives because it uses `not_equals`. This is a latent defect today, not just a T019-f concern.
- **One trap governs every schema change.** The Form tab edits only a hand-written model (`BuilderSchemaModel`). A
  schema property the model does not carry is erased on the first builder save (the T133 lesson). Every new property
  needs four parts in one change: the model, `ToJson`, `Parse` and `Serialize`.
- **T019-c is the only task that changes the stored data shape**, and about twenty readers assume flat top-level keys:
  - the write merge and field permissions;
  - the nominee, tool and encounter-date gates;
  - credit and its replay;
  - the PDF;
  - erasure's SQL. A user id inside a nested array would escape erasure, which is a privacy gap.

## 2. What is already there to build on

- **Words for the workflow and credit rules.** `ActivityTypeReadout` already writes both in plain English, the
  sentence T019-e planned a new summariser for. `WorkflowReadout` and `CreditReadout` render them above the JSON editor.
- **The actor input.** T418's "Who fills in" is a grammar input with a reading in words and refusals. A workflow
  editor's "who may make this move" reuses it.
- **Reordering.** Up/Down already move sections and fields, with focus handling. There is no cross-section move.
- **JS modules.** A precedent exists: `js/review-appeal.js` is imported per component. No library is vendored, and
  the CSP allows same-origin scripts.
- **Copying is cheap.** The editor query already opens a type's payloads, so "new from existing" is one more way of
  pre-filling the new-type draft.

## 3. The recommended shape

Do not build the six as six. Build one design flow, **flow 21, "the builder's editors"**, through the project's usual
design process:
- brief and three rounds of boards on a "Wombat 21" Design page;
- build plan and lanes;
- render sweep and reviews;
- replay of the builder steps;
- design system re-sync.

The flow has three foundations and four features. Three items are recommended against.

### 3.1 Foundations (no new UI; they make the features safe)

- **F1, one show_if evaluator.** One canonical operator set, one Domain function, and both the server's validator and
  the form calling it. `ActivityService.ActorCanHide` and `RatedEvidence` read every field a condition names. Unknown
  operators are refused at parse, not treated as "visible". The `procedure_log` seed is the regression anchor. This
  fixes the latent defect in § 1 by itself, and is worth doing even if nothing else in this plan is built.
- **F2, cross-checked references.** At save, refuse a `show_if`, a `requires_fields` entry, a `minimum_level_field` or
  a `curriculum_item_field` that names no field, or a field of the wrong type. Each refusal is placed at its tab and
  row through `BuilderRefusal`, with new refusal kinds and their Words tests.
- **F3, a model over the workflow and the credit rules.** A `BuilderWorkflowModel` and a `BuilderCreditModel`, each
  parsed from the JSON and written back through the DSL's own `Serialize`, so canonical-to-canonical comparison and
  `HasUnsavedEdits` keep working. Anything a model cannot express is kept verbatim and shown as "set in JSON". The
  JSON stays available to writers as the advanced view.

### 3.2 Features

| # | Feature | Was | Recommendation | Size, risk |
|---|---|---|---|---|
| A | **A conditions editor** on sections and fields: "Show this when…", with one condition or several joined by all or any, and the rule read back in words | T019-f | Build. The builder has no show_if editor at all today. Groups `all_of`/`any_of` go to one level in the UI and three in the DSL. Built on F1 and F2 | M; a DSL change, so the full pipeline |
| B | **A credit editor**: a guided form over today's seven-property grammar, choosing the EPA field (only the schema's evidence-EPA field), the rating field (Scale fields only) or a literal item, and the amount, with the existing sentence as its read | T019-e | Build, **without** `for_each`, tags or proportional amounts, which the engine lacks. A literal curriculum item needs a curriculum lookup the page lacks: show it as "set in JSON" in v1 | M; UI over the DSL plus F2, one implementer and two reviews |
| C | **A workflow editor**: states (label, initial, terminal, who may edit) and moves (from, to, who, note required, fields required, validation) edited as **forms and tables**, read in words, with an optional diagram derived from the workflow and never stored | T019-d | Build as **structured editing, not a drag-and-connect canvas**. A canvas needs pointer JS, a new layout column and migration, undo and auto-layout, for 5–15-state workflows that tables show better (flow 17 Q2 also chose words over a diagram). It also gives workflow states the "who may edit" input T418 left out | M–L; authorization-adjacent through actor rules, so the full pipeline |
| D | **New from an existing type**: copy a readable type's **published** version into a new draft, with a new key, scoped where the caller may write. `SystemManaged` and the instrument (`WbaToolKey`) are not copied silently: the copy asks for the instrument | T019-g item 1 | Build. The largest win for the least risk | S–M; contained |

### 3.3 Recommended against, or deferred

- **Drag-and-drop** (T019-b). Up/Down already work, are the keyboard path, and meet the 44 px rule. Drag would bring
  the app's first vendored library and per-gesture interop that flow 17 asked to avoid. **Replace it with a "Move to
  section…" action**, the one thing Up/Down cannot do: a menu, keyboard-first, no JS. Fold it into feature A's lane.
- **Nested and repeatable sections** (T019-c). The real need is PDSA cycles and logbook rows. `qi_project` already
  meets it with numbered sections `pdsa_1..3`. A true nested shape touches about twenty readers, erasure and credit
  keys. **Instead, offer "Repeat this section N times"** in the builder: it writes N numbered sections with numbered
  keys, so the stored data stays flat and nothing downstream changes. The real nested model stays filed for the day a
  form needs an unbounded list.
- **A template library** (T019-g item 2). Copy-from-existing (feature D) plus the seeded types cover it. Drop it.
- **Drawn signatures** (T019-g item 3). They need a file store that File fields lack too (D34), plus erasure, export
  and PDF handling. Drop it now, and refile it with file uploads if a College or institution asks.

## 4. Order and gates

1. **F1** as its own small task, now. It fixes a real defect and is the base for A.
2. **The flow 21 design**: a brief, then rounds 1–3 covering A, B, C and D and the Move and Repeat affordances. The
   boards decide placement within the five tabs, 390 px behaviour, refusals and words. Every round follows the house
   rules: DESIGN.md, the design system at version 62, and 44 px targets.
3. **The build**, in lanes after § 0 (F2 and F3):
   - lane A, conditions and "Move to section";
   - lane B, credit;
   - lane C, workflow;
   - lane D, copy and "Repeat N times".

   Each lane gets one Opus implementer. The lanes touching the DSL (A, C) get two Sonnet reviews. The integration
   suite runs once on master after the merge (memory: one at a time).
4. **Replay** the builder steps and re-sync the design system, then record BRIEF § 11 lessons.

## 5. What it changes elsewhere

- **Runbook:** builder steps 1.26–1.31 and 6.14a change their Expects. 1.28 (typed workflow JSON) and 1.29 (credit)
  become editor interactions; new steps cover authoring a condition, a copy, and a repeat. A.7.9 and A.7.14 (390 px)
  need re-capturing, and `states.md`'s `activity-type-edit--*` and `activity-types-list--*` captures need refreshing.
- **CUSTOMIZATION.md § Builder scope**: rewritten from this plan.
- **DESIGN.md § the activity-type builder**: the flow's records.
- **The task register**: retire T019-b to -g with a pointer here, and file the flow and F1 as new tasks.

## 6. Decisions for the operator

1. **The shape:** one design flow (flow 21) instead of six separate tasks?
2. **The workflow editor:** structured forms and tables with a derived diagram, or the drag-and-connect canvas with a
   stored layout?
3. **Repeatable sections:** "Repeat N times" with flat numbered keys now, and true nested data later only on a real
   need?
4. **Drops:** drag-and-drop, the template library and drawn signatures? Each would be refiled only on a concrete ask.
5. **F1 now**, ahead of the flow?

## 7. Cost, roughly

- **F1:** one implementer and one review.
- **Flow 21:**
  - design: three rounds with one reviewer each;
  - build: four lanes, five or six reviews in all, and a render sweep;
  - replay: one or two agents.

  That comes to about 15–20 agent runs over several sessions, the size of flows 17 to 20.
