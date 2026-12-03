---
id: T427
title: Deleting a state that a move still names is refused in the parser's words, not the builder's
status: done
priority: P3
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-03
started: 2026-12-03
completed: 2026-12-03
---

# T427 — Deleting a state that a move still names is refused in the parser's words, not the builder's

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. The parser's words reach the builder.
**Surfaced:** flow 21's replay checks (`6b5bd8b8`). Promoted by the operator 2026-12-03.

## Symptom

Deleting the Cancelled state and saving is refused with "Transition 'cancel' references undeclared target state
'cancelled'.": the DSL's message, with keys, not labels, and not placed at the move.

## What to build

The workflow editor refuses (or warns before deleting) a state a move still names, in the builder's words, naming the
move and the state by their labels, placed at the move's row. Batch with T424 and T426.

## Verification

- [x] The refusal names the move and the state by label, at the move's row — bUnit or Application test

## Related

T420; `WorkflowParser`.

## Outcome (2026-12-03)

q22: deleting a state a move still names is refused before sending at the move's To/From and the start, in the builder's words with labels; a state mid-rename is not refused as deleted (review); four bUnit tests, none shows "undeclared". Web 5611, Application 5155, Architecture 58.
