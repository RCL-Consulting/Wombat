---
id: T431
title: Remove the neonatal-panel routing: EPAs 4 and 5 go to the institution's committee (College answer, Q13)
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-12-03
started: 2026-12-03
completed: 2026-12-03
---

# T431 — Remove the neonatal-panel routing: EPAs 4 and 5 go to the institution's committee (College answer, Q13)

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. A concept the College does not use: a separate neonatal committee for EPAs 4 and 5.
**Surfaced:** the College's answer to Q13 (2026-12-03): "Each university will set up their own CCC – this includes
neonatal. The neonatal EPAs will be evaluated by the same CCC." The operator decided: remove the routing.

## Symptom

`DecisionRouting` sends an item carrying a decision body (the neonatal CCC, `DecisionPanel.DecisionBodyKey`) to a
panel sitting as that body, falling back to the general panels when the institution has none. The panel form, the
routing page and the catalogue carry the body.

## What to build

Remove the decision-body concept end to end: the routing rule (every EPA goes to the institution's eligible
panels), `DecisionPanel.DecisionBodyKey` and the catalogue's body on EPAs 4 and 5 (a destructive migration is fine:
nothing is live), the panel form's field, the routing page's words, seeds and tests. Grep for `neonat` and
`DecisionBody` across src, tests, DESIGN.md, the design system records and the runbook (act 4 sets up panels) and
remove or reword each.

## Verification

- [x] EPAs 4 and 5 route to the institution's general committee — Application test
- [x] No `DecisionBody`/neonatal routing left in src, DESIGN.md or the runbook (grep) — migration read before keeping
- [x] Runbook and design tools clean; suites green; Integration once on master

## Related

T131 (panels and routing), flow 07/08; `DecisionRouting.cs`, `GetCommitteeRouting.cs`.

## Outcome (2026-12-03)

q27 (`ae783f1f`, merge `f8cfc465`, review nit `fff4ef1d`): the decision-body concept removed end to end (migration
`20261203110000_T431_OneCommitteeDecidesEveryEpa` drops `DecisionBodies` and both `DecisionBodyKey` columns;
`has-pending-model-changes`: none). Every eligible panel decides every EPA; one open binding review per trainee, period and
institution; review types by semester only. Runbook steps 2.20-2.25, 4.13, 4.14, 6.26, 6.30, A.7.7 rewritten, their
Actuals noted "predates T431". Domain 1212, Application 5136, Infrastructure 1368, Architecture 58, Web 5622.
