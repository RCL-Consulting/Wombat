---
id: T422
title: The activity-type editor reads by MayRead alone, wider than the list
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-12-02
promoted: 2026-12-03
started: 2026-12-03
completed: 2026-12-03
---

# T422 — The activity-type editor reads by MayRead alone, wider than the list

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Medium. An admin can open, and copy, an activity type their list never offers, by typing its address.
**Surfaced:** flow 21's round 2 code review (S4, `design/flows/21-builder-editors/round-2-review.md` § Q18 (a)); left
out of T420 by the operator's Q18. Promoted by the operator 2026-12-03.

## Symptom

`ListActivityTypesAdminQuery` keeps an institution's types to the caller's own institution, but the editor's read
(`CanReadAsync`, `ActivityTypeAdminScope.MayRead`) admits every active published type. So an admin of another scope can
open `/admin/activity-types/23` (KGK Teaching Session Log) by its address, and `/admin/activity-types/new?from=23`
copies it, though neither the list nor the copy chooser offers it.

## What to build

One read rule for the editor, the copy and the list: the editor's get-by-id and `?from=` use the list's own filter (a
type outside it is flow 17's Unavailable, 404-style, never a 403). A parity test holds the editor's read to the list,
caller by caller, as `TraineeScopeResolver`'s parity test does.

## Verification

- [x] An admin outside KGK gets Unavailable at `/admin/activity-types/<KGK type>` and at `?from=<KGK type>` — bUnit and
      an Application test
- [x] The parity test: for each cast caller, the editor reads exactly the types the list shows — Application test
- [x] Suites green; runbook steps touching the editor unchanged or replayed

## Related

T420 (flow 21), Q18; `ActivityTypeAdminScope.cs`, `ListActivityTypesAdminQuery.cs`.

## Outcome (2026-12-03)

q21 (`0e8f3476`, review fixes `5a699a81`): one rule, `ActivityTypeListRule.Shows`, for the list, the editor, the copy and
the name rule; role-aware (`CanAccessInstitution`), so a CollegeAdmin with an institution claim no longer reads that
institution's types; the filing read carries no draft. Parity tests over 11 callers; `ActivityTypeOutOfScopeTests` (bUnit).
No runbook step depends on the old read (checked by grep). Integration: run once on master after the drain.
