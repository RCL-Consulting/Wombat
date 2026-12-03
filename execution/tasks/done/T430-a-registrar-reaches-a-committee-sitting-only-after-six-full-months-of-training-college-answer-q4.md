---
id: T430
title: A registrar reaches a committee sitting only after six full months of training (College answer, Q4)
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-12-03
started: 2026-12-03
completed: 2026-12-03
---

# T430 — A registrar reaches a committee sitting only after six full months of training (College answer, Q4)

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Medium. A committee could be asked to decide on a registrar the College says may not yet be assessed.
**Surfaced:** the College's answer to Q4 (2026-12-03): a registrar starting mid-period "must only be assessed after a
full 6 month of completion of training at next review date". The operator decided: keep them off a sitting's agenda
until six months are complete by the sitting date; a coordinator can still add them by hand.

## Symptom

The agenda planner (`AgendaPlanner`, flow 08) offers every registrar in the programme for a sitting, whatever their
programme start. A registrar who started in April would be offered for a June sitting with two months of training.

## What to build

- The planner leaves out a registrar whose `ProgrammeStartDate` plus six calendar months falls after the sitting's
  date, and the planner's page says why for each one left out ("Starts being assessed at the first sitting after
  ‹date›: six months of training, as the College requires.").
- A coordinator may still add such a registrar by hand; the agenda line then carries a note for the committee.
- Define "six full months" once (a calendar-month count from the start date) in Domain, beside `QuotaWindow`, and use
  it in both places.
- DESIGN.md and the committee calendar's design-system records; the runbook steps of act 4 that build an agenda
  (check whether any cast registrar is affected on the scenario's dates and say so).

## Verification

- [x] A registrar with under six months by the sitting date is not offered, with the reason shown — Application + bUnit
- [x] Added by hand, the line carries the note — test
- [x] One Domain definition of six months, tested at the month edges
- [x] Suites green; Integration once on master

## Related

D42; flow 08 (T364); `AgendaPlanner.cs`; T429.

## Outcome (2026-12-03)

q26 (`e2f10db5`, review `34ee88f5`): `TrainingMonths` (Domain) defines six full months (month-end clamped, tested
2024-2028); the planner holds back a registrar's lines for a sitting on or before that end, saying when they start being
assessed; "Put the EPAs due on the agenda anyway" adds them with a note. The review stores the choice and the end date
(migration `T430_ReviewAssessedBeforeSixMonths`), so a later start-date edit rewrites nothing. No runbook Expect changed
(act 4 sits in semester 2; a setup note says so). T432 proposed (Decisions due). Domain 1197, Application 5177,
Infrastructure 1348, Architecture 58, Web 5628.
