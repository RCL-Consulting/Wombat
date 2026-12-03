---
id: T426
title: The workflow editor's 'Who moves it' box shows no error while it holds a rule the grammar refuses
status: done
priority: P3
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-03
started: 2026-12-03
completed: 2026-12-03
---

# T426 — The workflow editor's 'Who moves it' box shows no error while it holds a rule the grammar refuses

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. A refusal shown late.
**Surfaced:** flow 21's replay checks (`6b5bd8b8`). Promoted by the operator 2026-12-03.

## Symptom

Typing `bogus` or `subject|x` into a move's "Who moves it" shows nothing at the box (no `aria-invalid`, no message; its
"Reads:" line vanishes), while Edit as JSON already says "mend the one refused first". The refusal appears only at
Save draft.

## What to build

The box marks a rule the actor grammar refuses, with its words under it (`aria-invalid`, `aria-describedby`), as the
other builder inputs do, before Save draft. Batch with T424 and T427.

## Verification

- [x] A refused rule is marked at its box with its words; a good one clears it — bUnit

## Related

T420, T418 (the actor input); `ActorRuleMatcher`.

## Outcome (2026-12-03)

q22: a state's or move's Who box marks a refused rule as typed (ActorRuleParser via `ActorRuleProblem`), aria-invalid and its words; a good rule or chip clears it; three bUnit tests. Web 5611, Application 5155, Architecture 58.
