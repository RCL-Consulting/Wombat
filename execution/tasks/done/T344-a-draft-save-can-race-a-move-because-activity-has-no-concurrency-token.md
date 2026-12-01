---
id: T344
title: A draft save can race a move because Activity has no concurrency token
status: done
priority: P3
owner: agent
depends_on: []
created: 2026-09-29
completed: 2026-12-01
---

# T344 — A draft save can race a move because Activity has no concurrency token

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low: a milliseconds window, two tabs.
**Surfaced:** 2026-09-29, flow 03's build review (T342, `design/flows/03-trainee-files-activity/build-review.md`), filed under the agreed stopping line.

## Symptom

A draft save (`ActivityService.SaveDraftAsync`, T342) and a submit of the same activity from another tab can interleave: the save reads the draft, the submit commits, then the save writes the whole `DataJson`, `EpaId` and `ObservedOn`, leaving a Requested row whose data differs from the submit's snapshot.

## Root cause

`Activity` has no concurrency token; `MsfCampaign` and `CommitteeReview` use `xmin`.

## What to build

Add an `xmin` concurrency token to `Activity` (migration), and turn a `DbUpdateConcurrencyException` on save or move into a refusal the page shows ("This activity changed while you were editing it. Reload it and try again.").

## Verification

- [x] A save racing a move is refused, not merged — checked by a Postgres integration test with two contexts

## Related

T342 (flow 03), `design/flows/03-trainee-files-activity/build-review.md`.

## Notes

Observed by the T342 build review (code read at `t342`, 2026-09-29); not yet replayed.

- **2026-12-01, queue drain (`f9f7c37b`; one Opus, one Sonnet review, no must, one should fixed).** Activity's xmin concurrency token (no-op migration, snapshot updated); a lost race refused in words; ActivityConcurrencyPostgresTests (save vs submit, submit vs save, in turn).
