---
id: T346
title: The completed activity's status card lacks the semester count (1 of 3 this semester)
status: done
priority: P3
owner: agent
depends_on: []
created: 2026-09-29
completed: 2026-12-01
---

# T346 — The completed activity's status card lacks the semester count (1 of 3 this semester)

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low: the design's words, not a defect.
**Surfaced:** 2026-09-29, flow 03's build review (T342, `design/flows/03-trainee-files-activity/build-review.md`), filed under the agreed stopping line.

## Symptom

The completed status card reads "Rated 4. Credited 1 item to PAED-001." The accepted design (flow 03 round 3, Step 3.6's board) adds ": 1 of 3 this semester".

## Root cause

The activity page makes no progress read (T342 lane C left it out; build review D2).

## What to build

Read the credited item's window count (the per-semester target, D39) for the subject on the completed page, cheaply, or move the count to flow 05's progress work. Update Step 3.6's Expect.

## Verification

- [x] The completed card shows the semester count — checked by a page test and the replay of Step 3.6
  - Evidence (2026-12-01): `ActivityPageTests` (54 pass) :155-169 `ACompletedRequest_AddsTheCountItMade_...` ('Rated 4. Credited 1 item to PAED-001. PAED-001: 1 of 3 this semester.'); `GetActivityCountLineQueryTests` (Application, 3 pass); runbook act-3-operations.md Step 3.6 (:227, T403 replay, Gap: none).

## Related

T342 (flow 03), `design/flows/03-trainee-files-activity/build-review.md`.

## Notes

Observed by the T342 build review (code read at `t342`, 2026-09-29); not yet replayed.
- **2026-12-01.** Closed in the queue drain: the triage found it done by later work, and a Sonnet check confirmed each
  verification item (evidence under each item; all six suites green that day).
