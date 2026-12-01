---
id: T179
title: A rated type's evidence category changes when a draft is saved, not when it is published
status: done
priority: P3
owner: agent
depends_on: []
created: 2026-09-24
completed: 2026-12-01
---

# T179 — A rated type's evidence category changes when a draft is saved, not when it is published

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. Only a committee's source count can move, and only while a builder draft is in flight.
**Surfaced:** 2026-09-24, the T144 review (minor, confirmed, documented rather than fixed).

## Symptom

Since T144, `RatedActivityTypes.Classify` reads a rated source's category from `ActivityType.WbaToolKey`.
`SaveActivityTypeDraftCommand` writes `WbaToolKey` on **save**, and discarding the draft does not undo it. Saving a
draft that picks another instrument therefore relabels every activity of the type, completed ones included. That can
move a committee sampling report's distinct-source count before anything is published. What counts as *rated* still
follows the published schema.

## What to build

Stage `WbaToolKey` with the draft (a draft column, applied at `PublishDraft`), so the instrument changes only on
publish, as the schema does. This touches T122's write path, where the tool gate reads the live key. Decide whether
the gate should also read only the published key, and record the decision.

## Verification

- [x] Saving a draft with a different instrument changes no classification and no gate verdict until it is
      published. Test.
- [x] Publishing it does. Test.

## Related

T144, T122 (the `WbaToolKey` write path and the gate).

- **2026-12-01, queue drain (`f9f7c37b`; one Opus, one Sonnet review, no must, one should fixed).** The instrument staged with the draft and versioned at publish (migration with backfill); the gate, evidence source and committee snapshot read the pinned version's key; ActivityTypeInstrumentStagingTests, ToolPermissionGateTests (three T179 cases). CLAUDE.md amended. The design-system README quotes for the builder's help and the discard question wait for the next re-sync.
