---
id: T435
title: A re-admitted trainee's Home lists the ended programme's activities under Recent decisions
status: in_progress
priority: P2
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-04
started: 2026-12-04
---

# T435 — A re-admitted trainee's Home lists the ended programme's activities under Recent decisions

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. A re-admitted trainee sees the old programme's work as recent.
**Surfaced:** Full replay appendix, A.8.2 (2026-12-03).

## Symptom

After Dr du Plessis is admitted again (D61/T374), his Home lists the ended programme's Mini-CEX #25 under Recent decisions
("Credits nothing"); the step's Expect says the new programme has nothing in it.

## What to build

Home's Recent decisions (and any other Home card) read the current programme's activities only, as the progress pages do;
the ended programme's stay readable from its record.

## Verification

- [ ] A re-admitted trainee's Home shows no activity from the ended programme — Application + bUnit; A.8.2 replayed

## Related

`design/replays/2026-12-03-full/brief.md`.
