---
id: T417
title: The activity form writes every value as a JSON string, so a number lands as "6" (T106 item 7)
status: done
priority: P3
owner: agent
depends_on: []
created: 2026-12-02
completed: 2026-12-02
---

# <id> — <one line that states the defect or the goal, not the solution>

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** _High / Medium / Low, and why — this is what `priority` above is derived from._
**Surfaced:** _When and how it was found. "While fixing T100" is worth more than a date alone._

## Symptom

_What is observably wrong, or what is missing. Written so someone who has never seen the code
can tell whether it is still true._

## Root cause

_Why it happens. If this is not yet known, say so rather than guessing._

## What to build

_The intended shape of the work. Enough that someone else could start it._

## Verification

_This repo's completion signal. Each item names how it will be checked — a command, a test,
an observation. "Code exists" is not a completion signal._

- [ ] _criterion_ — checked by _command or observation_

## Related

_Task ids, decisions (`D<n>` for product, `W-<n>` for process), files, commits._

## Notes

_Observed facts, inferences, and unknowns. Label them when the difference matters._

- **2026-12-02, built (`acaf2d6a`; one Opus, one Sonnet review: one must and three shoulds, fixed).** FormDataTypes stores each value in its field's type at create, move, save and both sides of the unchanged check; SchemaValidator is strict; the page's action check normalises too (review must). Older rows are retyped on their next move or save (no migration, accepted). Tests: FormDataTypesTests, SchemaValidatorTests, ActivityFieldPermissionTests (incl. a legacy text row: action enabled, move retypes it).
