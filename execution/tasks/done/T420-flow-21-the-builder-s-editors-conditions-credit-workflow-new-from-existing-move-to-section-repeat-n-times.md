---
id: T420
title: Flow 21: the builder's editors (conditions, credit, workflow, new-from-existing; Move to section; Repeat N times)
status: done
priority: P3
owner: agent
depends_on: []
created: 2026-12-02
started: 2026-12-02
completed: 2026-12-03
---

# T420 — Flow 21: the builder's editors

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. The builder works; workflow and credit rules are typed as JSON, conditions cannot be authored at
all, and a new type always starts blank.
**Surfaced:** replaces T019-b to -g (June 2026), retired 2026-12-02 by the operator's decisions on
`knowledge/T019-builder-plan.md` ("proceed": yes to all five recommendations).

## Goal

One design flow, run as flows 17 to 20 were, delivering:

- **A. A conditions editor** on sections and fields ("Show this when…", one condition or several joined by all/any,
  read in words), with `all_of`/`any_of` groups in the DSL; and **"Move to section…"** for fields (replaces drag-drop).
- **B. A credit editor**: a guided form over today's grammar (evidence-EPA field, Scale rating field, amount; a literal
  curriculum item shown as "set in JSON" in v1), read by the existing sentence. No `for_each`, tags or proportional
  amounts.
- **C. A workflow editor** of forms and tables: states (label, initial, terminal, who may edit) and moves (from, to,
  who via T418's actor input, note required, fields required, validation), read in words; an optional diagram derived
  from the workflow, never stored. No canvas, no layout column.
- **D. New from an existing type**: copy a readable type's published version into a new draft, new key, the caller's
  scope; `SystemManaged` not copied; the instrument asked for, not copied silently. And **"Repeat this section N
  times"**, which writes N numbered sections with numbered keys (flat data, as `qi_project` does by hand).

Foundations, built first in the flow's § 0: **F2** cross-checked references (show_if, `requires_fields`,
`minimum_level_field`, `curriculum_item_field` must name a field of the right type, refused at save and placed);
**F3** builder models over the workflow and the credit rules, written back through the DSLs' own Serialize, anything
inexpressible kept verbatim as "set in JSON". **F1 is T421** and lands before this flow.

Dropped by the operator (refile only on a concrete ask): drag-and-drop, the template library, drawn signatures. True
nested or repeatable data is not built; refile it when a form needs an unbounded list.

## Verification

- [x] Designed: brief and rounds 1–3 on a "Wombat 21" Design page (memory: one Design page per flow), boards for A–D,
      390 px, refusals and words — canvas "Wombat 21", rounds 1–3 (`4fa0d235`, `1de98c56`, `5f9dd696`)
- [x] Built in lanes after § 0, each reviewed (two Sonnet reviews for the lanes touching a DSL), suites green, the
      integration suite run once on master — squash `1bd18cf4`, Integration 604 passed alone on master
- [x] Replayed: builder steps 1.26–1.31, 6.14a, A.7.9, A.7.14, plus new steps for a condition, a copy and a repeat;
      `states.md` captures refreshed — acts 1–3 fresh (`f7396ad0`, `42adb9de`, `a2b0090a`), 6.14a, A.7.9, A.7.14 and
      every capture (`6b5bd8b8`, missing 0); no flow 21 fault; T424–T427 proposed
- [x] Design system re-synced; CUSTOMIZATION.md § Builder scope rewritten from the plan; BRIEF § 11 lessons — version 67 (`5a08c5dd`, `a3363b8f`), CUSTOMIZATION in `1bd18cf4`, BRIEF `a2120eee`

## Related

`knowledge/T019-builder-plan.md`, `knowledge/T019-builder-audit-2026-12.md`; T421 (F1); T418 (the actor input);
flow 17 (`design/flows/17-activity-type-builder.md`).
