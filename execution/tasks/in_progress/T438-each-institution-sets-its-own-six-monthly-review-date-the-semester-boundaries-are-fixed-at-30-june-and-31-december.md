---
id: T438
title: Each institution sets its own six-monthly review date; the semester boundaries are fixed at 30 June and 31 December
status: in_progress
priority: P2
owner: agent
depends_on: []
created: 2026-12-04
promoted: 2026-12-04
started: 2026-12-04
---

# T438 — Each institution sets its own six-monthly review date; the semester boundaries are fixed at 30 June and 31 December

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Medium: every semester target, exemption and committee window reads the fixed boundary, so an
institution whose review falls elsewhere is judged against the wrong half-year.
**Surfaced:** 2026-12-04, the College's answer to the follow-up's question 1 (EPA-PROGRAMME § 3F): "Each university
will set their own review date for the CCC but it would always be 6 monthly."

## Symptom

`AcademicPeriod` fixes semester 1 as 1 January to 30 June and semester 2 as 1 July to 31 December for everyone (D13,
D40, T429). No institution can say its CCC reviews on, say, 15 May and 15 November.

## Root cause

D13's interim: the College had said "a boundary in June" without a date. It has now said the date is each
university's, six months apart.

## What to build

Needs a design decision first (the operator's), then the change:
- Where the date lives: on the institution (one review date a year, the second six months later) is the College's
  wording; per programme is the alternative.
- What it moves: the semester buckets (`AcademicPeriod`, `QuotaWindow`, `TrainingMonths`), the finishing exemption's
  "last month", T430's six-months-before-a-sitting rule, Decisions due, the committee calendar, and the PDF's periods.
- T429 settled that semester 2 is July to December; check with the College whether a non-June date moves that too, or
  whether the review date only moves the committee sitting inside fixed semesters. **Ask before building.**

## Verification

- [ ] An institution with a non-June review date buckets an encounter into the semester its date implies — a domain
  test and a rebuild on the scenario corpus.
- [ ] The default (no date set) reads exactly as today — the existing suites unchanged.

## Related

D13, D40, D42, T429, T430, T432; `src/Wombat.Domain/Curricula/AcademicPeriod.cs`, `QuotaWindow.cs`, `TrainingMonths.cs`.
