---
id: T436
title: A finished programme's portfolio prints an EPA's current title, not the title it ended with
status: queued
priority: P2
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-04
---

# T436 — A finished programme's portfolio prints an EPA's current title, not the title it ended with

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. A finished record's words can change after it ended.
**Surfaced:** Full replay appendix (2026-12-03).

## Symptom

Dr Molefe's completed-programme portfolio prints act 6's retitled PAED-006 ("... in children"): the ended record keeps its
item list (T312, `EndedCurriculumJson`) but reads EPA titles live.

## What to build

Decide whether a finished record freezes EPA titles with its item list (likely yes, as it freezes targets and items); if
so, store the title in the ended list and read it there.

## Verification

- [ ] A retitle after a programme ends does not change its portfolio — test

## Related

`design/replays/2026-12-03-full/brief.md`.
