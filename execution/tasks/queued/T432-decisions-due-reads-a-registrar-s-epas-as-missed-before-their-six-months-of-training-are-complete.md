---
id: T432
title: Decisions due reads a registrar's EPAs as Missed before their six months of training are complete
status: queued
priority: P3
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-03
---

# T432 — Decisions due reads a registrar's EPAs as Missed before their six months of training are complete

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. A registrar's first-semester EPAs read as Missed though no sitting may assess them yet.
**Surfaced:** T430's implementer (q26, 2026-12-03).

## Symptom

Decisions due has no sitting date, so a registrar who started on 15 January has semester 1 EPAs read as Missed, though
under T430 (College Q4) no sitting before 14 July puts them on an agenda.

## What to build

Decisions due reads the six months (`TrainingMonths`) against the period's end: an EPA due in a period that ends before
the registrar's six months are complete is not Missed; it reads as "Not yet assessed: six months of training end on
‹date›" (house wording).

## Verification

- [ ] A 15 January starter's semester 1 EPAs are not Missed on Decisions due — Application + bUnit

## Related

T430, College Q4 (EPA-PROGRAMME § 3F).
