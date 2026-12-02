---
id: T407
title: A system-managed type's wording cannot be adjusted without a release
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-12-01
promoted: 2026-12-02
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

- **2026-12-02, the operator decided: wording only. Administrators may edit labels, help text, section titles and option labels; field keys, workflow and credit rules stay locked; the next release's refresh still applies over it.**

- **2026-12-02, second queue drain (`d1285c82`; one Opus, one Sonnet review, no must).** Wording only (decided): SystemManagedWording strips labels, help, section titles and option labels and compares the rest canonically; the Administrator and the owning College's CollegeAdmin may save and publish words; the refresher keeps words while the seed is unchanged and publishes over them (discarding a words draft) when it changes. Design note: CUSTOMIZATION.md § "A system-managed type's words (T407)". Tests: SystemManagedWordingTests, SystemManagedActivityTypeTests (12 refusals), ActivityTypeSeedRefresherTests, ActivityTypeWordingTests. Step 6.14a updated. For the operator: CollegeAdmin admitted; name and description locked; a release discards a words draft.
