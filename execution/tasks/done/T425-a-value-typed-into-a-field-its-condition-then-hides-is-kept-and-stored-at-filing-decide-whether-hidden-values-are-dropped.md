---
id: T425
title: Drop a hidden field's value at save
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-03
started: 2026-12-03
completed: 2026-12-03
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

- [x] 3.19's path: the hidden consultant is not in `DataJson` after Log — Application test (`HiddenFieldDropTests`); **the
      step not replayed on a live database** (the next replay records 3.19's Actual)
- [x] A shown value is stored (3.18b) — test
- [x] A hidden user field is not judged by `NomineeGate` — test
- [x] A chain (a hidden field whose value another condition reads) behaves as documented — test
- [x] Suites green; Integration once on master

## Related

T420, T421 (`ShowIf`); `NomineeGate.cs`, `SchemaValidator`.

## Notes

- Built `ef443537`; review fixes after it (T425 review). The operator, 2026-12-03, on the review: "Drop, but record it":
  a create's and a move's history row keeps the dropped values (`ActivityTransition.DroppedJson`, migration
  `T425_TransitionDroppedJson`), a draft save's go to the audit log (`ActivityHiddenValuesDropped`), and the history
  names the fields ("Removed when hidden: ‹labels›").
- A field a `field:` rule names may carry no condition, nor sit in a section that does (`ShowIfHidesActorField`), so a
  drop cannot strand an activity.
- Rows stored before T425 keep hidden values until their next save, and replays (credit rebuild, the erasure's rename)
  read stored data as it is. Acceptable: nothing is live.
- Second review (`59f12d2d`): the audit entry named the values. Now a draft save that drops writes a history row of its
  own (`Workflow.DraftSaveTransitionKey`, "Saved as a draft", no move: every reader of moves leaves it out), carrying
  the values; the audit entry names the fields only.
- S1: erasure renames a nominee id in `DroppedJson` but not free text, the same limit as `SnapshotJson`.
- S2: the access report omits `DroppedJson` as it omits `SnapshotJson`: consistent, both history.
- S3: a nominee `user` field no `field:` rule names may still be hidden, and its value dropped (and recorded).

## Outcome (2026-12-03)

q20 (`ef443537`, reviews `59f12d2d`, `07f88d13`; squash `e773d975`). Operator: drop at every save, and record it.
Drops settle to a fixed point; recorded in `ActivityTransition.DroppedJson` (migration `T425_TransitionDroppedJson`) on the
create's or move's row, or a `#save-draft` row that no move reader counts; the audit entry names fields only (review M1).
Publish refuses a condition that could hide a field a `field:` rule names (`ShowIfHidesActorField`). Suites on master:
1176/5166/1348/58/5616/604, 0 warnings.
