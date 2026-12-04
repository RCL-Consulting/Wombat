---
id: T434
title: The self-assessment's noun reads 'a Self-Assessment and learning plan'
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-04
started: 2026-12-04
completed: 2026-12-04
---

# T434 — The self-assessment's noun reads 'a Self-Assessment and learning plan'

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. Mixed-case wording on the self-assessment.
**Surfaced:** Full replay act 3, step 3.17a (2026-12-03).

## Symptom

The status card and About's Credit read "a Self-Assessment and learning plan": `ActivityPageModel.LowerFirstWords` keeps a
word with an inner capital (it must, for Mini-CEX and Case-Based), and the seed's name is "Self-Assessment and Learning
Plan (Paediatrics)".

## What to build

Rename the seed to "Self-assessment and Learning Plan (Paediatrics)" (a seed change: the refresher republishes; check the
runbook's quotes of the name), or give the type a noun property. Prefer the rename.

## Verification

- [x] The status card reads "a self-assessment and learning plan" — bUnit; runbook quotes updated

## Related

`design/replays/2026-12-03-full/brief.md`.

## Done (2026-12-04)

**Root cause.** `ActivityPageModel.LowerFirstWords` lowered a word only when no letter after its first was a capital, so
"Self-Assessment" (an inner capital after the hyphen) was kept whole: "a Self-Assessment and learning plan". The same
rule gave "a Multi-Source feedback" on the MSF record's About.

**Fix: the derivation, not the rename (decided in the lane).** A hyphenated word is now lowered part by part when every
part is a capitalised word ("Self-Assessment" → "self-assessment", "Case-Based" → "case-based", "Multi-Source" →
"multi-source"), and kept whole when a part is an acronym ("Mini-CEX", as before; "DOPS", "KGK"). The seed name stays
"Self-Assessment and Learning Plan (Paediatrics)", in step with the catalogue's other title-case names. Chosen over the
rename because a type's name is written on create only (`ActivityTypeSeedCatalogue`; the refresher republishes
schema, workflow and credit, never the name), so the rename would reach dev and production only through a migration,
which this lane may not add; the derivation fixes every database at once and the MSF noun too. Case-Based and
Chart-Stimulated types credit, so their noun is never drawn in a sentence today.

**Evidence.** `ActivityPageSeedShapesTests`: a signed-off self-assessment, named from the catalogue entry, renders "A
self-assessment and learning plan credits nothing. Nothing more happens to it." and About's "None: a self-assessment
and learning plan credits nothing"; `NounOf` theory over eight names (Mini-CEX, DOPS, KGK kept). Runbook act 3 step
3.17a: the Expect names both lines, the Gap note says fixed. Suites: Domain 1217, Application 5142, Infrastructure
1368 (+2 skipped), Architecture 58, Web 5636.
