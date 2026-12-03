---
id: T428
title: The committee evidence snapshot groups by instrument name, so two same-named types with no instrument merge
status: done
priority: P3
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-03
started: 2026-12-03
completed: 2026-12-03
---

# T428 — The committee evidence snapshot groups by instrument name, so two same-named types with no instrument merge

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. Two different activity types can merge in a committee's evidence snapshot.
**Surfaced:** T423's implementer (q23, 2026-12-03), checking every place that groups by a type's name.

## Symptom

`src/Wombat.Web/Components/Pages/CommitteeDecisions/EvidenceSnapshotGroups.cs` groups `CommitteeEvidence` rows by
`InstrumentName`. That is the College's instrument name, which is deliberate, but for a type with no WBA instrument it
falls back to the type's name, so two same-named types with no instrument merge into one group.

## What to build

Store the activity type's id on the frozen `CommitteeEvidence` row (a migration; nothing is live, so no backfill
needed beyond re-seeding), group instrument-less rows by it, and name colliding groups as T423 does (owner words).

## Verification

- [x] Two same-named types with no instrument show as two groups in the evidence snapshot — a test
- [x] Instrument grouping unchanged for types that declare one

## Related

T423 (`36682d73`), CR-3 (flow 20).

## Outcome (2026-12-03)

q24 (`e3e9d9ba`, review `b35f22e9`): `CommitteeEvidenceItems.ActivityTypeId` (migration
`T428_EvidenceActivityTypeId`, filled from each line's activity); instrument-less lines group by type id; T423's heading
rule shared as `ActivityTypeHeadings` (portfolio output unchanged); a clashing line's label names its owner
("Reflection, set by … #12") in the table, the picker, the reader and the agenda. Tests: Application
`CommitteeEvidenceSnapshotTests`, Web `EvidenceSnapshotGroupsTests` and two label tests.
