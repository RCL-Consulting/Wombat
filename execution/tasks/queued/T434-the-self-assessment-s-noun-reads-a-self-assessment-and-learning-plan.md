---
id: T434
title: The self-assessment's noun reads 'a Self-Assessment and learning plan'
status: queued
priority: P2
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-04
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

- [ ] The status card reads "a self-assessment and learning plan" — bUnit; runbook quotes updated

## Related

`design/replays/2026-12-03-full/brief.md`.
