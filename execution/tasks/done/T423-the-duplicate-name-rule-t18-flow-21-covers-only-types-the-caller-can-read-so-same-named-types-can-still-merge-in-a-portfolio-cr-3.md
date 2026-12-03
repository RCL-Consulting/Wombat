---
id: T423
title: The portfolio groups activities by type name, so two types sharing a name merge under one heading (CR-3)
status: done
priority: P3
owner: agent
depends_on: []
created: 2026-12-02
promoted: 2026-12-03
started: 2026-12-03
completed: 2026-12-03
---

# T423 — The portfolio groups activities by type name, so two types sharing a name merge under one heading (CR-3)

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. A registrar's portfolio PDF can merge two different activity types under one heading.
**Surfaced:** flow 20's build review (CR-3, `design/flows/20-pdfs/build-review.md`); flow 21's name rule (T18) narrows
it, but only among types the saver can read (round 2 S13). Reframed by the operator 2026-12-03: fix the grouping, not
the name rule.

## Symptom

The portfolio's sections group activities with `GroupBy(ActivityType.Name)`. Two types with the same name (an
institution's and the College's, which T18 cannot see across) print as one heading with their activities mixed.

## What to build

Group by the activity type's id (or key) and print its name; where two groups share a name, tell them apart by their
owner, as the copy chooser does. The name rule stays as T420 built it.

## Verification

- [x] Two same-named types from different owners print as two headings, each named with its owner — a
      `PortfolioPdfService` test
- [x] The scenario's PDFs render as before where names are unique (baseline hashes unchanged or re-captured)

## Related

CR-3 (flow 20), T18 (flow 21), T420.

## Outcome (2026-12-03)

q23 (`643d4cb6`, review `f4257f45`): groups by `ActivityTypeId` (versions of one type stay one group); a heading adds
", set by ‹owner›" (then the discipline, then "(i of n)") only where names collide; the audit appendix names a type as its
group does. The 11 corpus PDFs hash identically before and after. Found the same fault in the committee evidence
snapshot: T428 proposed. Infrastructure 1346, Application 5155, Web 5602, Architecture 58.
