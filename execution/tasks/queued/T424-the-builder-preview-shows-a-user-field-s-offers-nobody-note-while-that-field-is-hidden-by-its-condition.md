---
id: T424
title: The builder preview shows a user field's 'offers nobody' note while that field is hidden by its condition
status: queued
priority: P3
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-03
---

# T424 — The builder preview shows a user field's 'offers nobody' note while that field is hidden by its condition

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. A misleading note in the builder's preview.
**Surfaced:** flow 21's replay, act 1 (`f7396ad0`), the act's one Gap. Promoted by the operator 2026-12-03.

## Symptom

The builder's preview shows a user field's "offers nobody" note while that field is hidden by its condition, so the
preview warns about a field it is not showing.

## What to build

The preview draws the note only for a field it shows, as the filing page does. Batch with T426 and T427.

## Verification

- [ ] With the condition false, no note; with it true and no one to offer, the note — bUnit
- [ ] `BuilderPreviewParityTests` still green

## Related

T420; the `activity-type-edit--condition` capture.
