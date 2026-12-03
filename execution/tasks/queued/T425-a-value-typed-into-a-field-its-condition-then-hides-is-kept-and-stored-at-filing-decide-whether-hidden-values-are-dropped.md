---
id: T425
title: Drop a hidden field's value at save
status: queued
priority: P2
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-03
---

# T425 — Drop a hidden field's value at save

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Medium. A record holds data its own form says was not asked for, and the gates judge it.
**Surfaced:** flow 21's replay, act 3 step 3.19 (`a2b0090a`): Registrars chosen, a consultant picked, then Medical
students and Log; `supervisor_user_id` stayed in `DataJson`. That was the design (round 1 ask line 91; round 2 review
S3). **Decided by the operator 2026-12-03: drop at save** (not at filing only, not keep).

## Symptom

A value typed into a field whose `show_if` (or whose section's) no longer holds is kept and stored, can reach a
portfolio PDF or a data export, and is still judged by `NomineeGate` and the other gates.

## What to build

On every save (create, draft, transition), the server evaluates each field's and section's condition against the
submitted data (the one `ShowIf` evaluator, T421) and removes the values of hidden fields, before validation and the
gates. Where a hidden field's value decides another condition, evaluate to a fixed point, or document that conditions
read the data after dropping. The page keeps a typed value until the save. DESIGN.md, CUSTOMIZATION.md and
`ActivityForm`'s design-system record say so; round 1's line and the 3.18b and 3.19 Expects change.

## Verification

- [ ] 3.19's path: the hidden consultant is not in `DataJson` after Log — Application test, and the step replayed
- [ ] A shown value is stored (3.18b) — test
- [ ] A hidden user field is not judged by `NomineeGate` — test
- [ ] A chain (a hidden field whose value another condition reads) behaves as documented — test
- [ ] Suites green; Integration once on master

## Related

T420, T421 (`ShowIf`); `NomineeGate.cs`, `SchemaValidator`.
