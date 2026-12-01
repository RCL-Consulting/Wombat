---
id: T334
title: The builder lets the College edit the system-managed MSF and learner-feedback types, whose data the releases write
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-09-26
started: 2026-12-01
completed: 2026-12-01
---

# T334 — The builder lets the College edit the system-managed MSF and learner-feedback types, whose data the releases write

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** High, before real users. `msf_cpsa` and `learner_feedback_cpsa` are system-managed (T162, T164): the MSF
release and the learner-feedback release write their activities' data, so their schema and workflow are a contract
with code. Since T300 admitted the College to the builder (D52), its CollegeAdmin can open either and save a draft that
breaks that contract.
**Surfaced:** 2026-09-26, T300's adversarial review (its nit 8, deferred by the fix).

## Symptom

As a CollegeAdmin of the CPSA, open `/admin/activity-types`, then `msf_cpsa` or `learner_feedback_cpsa`: the builder
offers Save draft and Publish, and `SaveActivityTypeDraftCommand` accepts the save, because `ActivityTypeScopeGuard`
admits the owning College for any Speciality-scoped type and nothing reads `ActivityType.SystemManaged` there.

## Root cause

`ActivityTypeAdminScope.MayWrite` (the guard, the editor's `CanWrite` and the list's Edit) judges scope only. The
`SystemManaged` flag is read by the type picker and the create path (`ListActivityTypesQuery`, `IActivityService`), not
by the builder or its commands. Before T300 the College could not reach the builder, so only the Administrator could.

## What to build

- A system-managed type is read-only in the builder for everyone: `MayWrite` (and so the editor, the list's View, and
  the save, discard and publish commands) refuses it, with a refusal naming why ("Its data is written by the MSF
  release; its form changes only with the code").
- Its schema and workflow change only by migration or seed, as its tool key does.

## Verification

- [x] Application test: Save draft and Publish refused to everyone
  (`SystemManagedActivityTypeTests.SavingAndPublishingASystemManagedTypeInTheBuilder_IsRefused_ToEveryone`;
  `ActivityTypeScopeGuardTests.TheGuard_RefusesASystemManagedType_BeforeTheScope`, `ASystemManagedType_IsWrittenByNobodyHere_…`).
  **Discard departs, by design (T398, flow 17, Q9):** a draft the type already holds may be discarded by whoever its
  scope admits (`ADraftASystemManagedTypeHolds_MayBeDiscarded_…`), since discarding restores the release's version.
  68/68 (2026-12-01).
- [x] bUnit: `ActivityTypeReaderTests.ASystemManagedType_IsReadOnly_WithTheReleasesNotice`,
  `ActivityTypesListPageTests.ASystemManagedRow_CarriesItsReleaseLine_AndOffersView`, `ActivityTypeDiscardTests`'
  two; 31/31 (2026-12-01).
- [x] Browser: Act 6's step before 6.14a, "A system-managed type. Multi-Source Feedback (Paediatrics) opens
  read-only": the T403 replay (2026-11-29) opened it at /admin/activity-types/21, read-only; Gap: none.

## Related

T300 (D52), T162, T164, T091.

## Notes

- **2026-12-01.** Started as the next ready P2, and found done by T398 (flow 17, Q9): `ActivityTypeAdminScope.MayWrite`
  takes `systemManaged` and its doc comment names T334. Closed with the evidence above; no code change. The discard is
  the one departure from "What to build", decided in flow 17.
