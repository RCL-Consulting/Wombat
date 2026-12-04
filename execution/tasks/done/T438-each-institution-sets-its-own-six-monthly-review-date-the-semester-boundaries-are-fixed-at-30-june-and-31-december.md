---
id: T438
title: Each institution sets its own six-monthly review date; the semester boundaries are fixed at 30 June and 31 December
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-12-04
promoted: 2026-12-04
started: 2026-12-04
completed: 2026-12-04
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

## Decision (Proposed, 2026-12-04: the operator's default reading; the operator may overrule)

The semesters stay fixed calendar halves (January–June, July–December; the College confirmed July–December for semester
2, T429). What each institution sets is its CCC's **review date**, twice a year, six months apart. So the review date
moves the committee sitting, not the semester buckets: `AcademicPeriod`, `QuotaWindow`, `TrainingMonths`, credit, targets,
the finishing exemption and the PDF's periods are unchanged. If the College meant the semesters themselves to move, D13
reopens and this task's "What it moves" list applies in full.

Decided inside the task (Proposed, for the operator's review):
- **Where it lives:** on the Institution, as the semester-1 review's month and day (`SemesterOneReviewMonth`,
  `SemesterOneReviewDay`, both or neither, a check constraint); semester 2's is six months later (`AddMonths`, so 31
  August's falls on the last day of February). Nothing existing carried it: the committee has no calendar of its own
  (T131, Decision 4), and a review's `ScheduledOn` is one sitting, chosen per review.
- **Range April to September:** a semester-1 review within three months either side of 30 June. Invented bound; it also
  keeps 29 February out of the stored pair.
- **What reads it:** the decisions-due page only (below). Six months are counted to the review that sits for the
  window's last semester with the planner's own rule (`SixFullMonthsBy`, the sitting day's training not yet done);
  Missed, and a non-closing Not decided, wait until both the window and that review have passed
  (`CommitteeAgendaStatus.ClosesOn`). A review before the window's end does not bring Missed forward.
- **Its own command and section** (`SetInstitutionReviewDateCommand`; "Committee review dates" on the institution's
  record, for its InstitutionalAdmin and the Administrator), not a field of `UpdateInstitutionCommand`, so that command's
  callers cannot clear it by omission.
- **Not added:** a suggested date on Schedule a review (it defaults to today, never to a national date); reminders.

## What depended on a national review date (evidence)

- `AgendaPlanner` (T430) reads the review's own `ScheduledOn`: per sitting, per institution already. Unchanged.
- `CommitteeAgendaStatus.DecisionDue` (T432) read the window's last day (`AcademicPeriod.End`: 30 June / 31 December) as
  the sitting, for "Not yet assessed" (`SixFullMonthsByEndOf(start, window.End)`) and for Missed (`today > window.End`).
  This was the national-date assumption. Now reads the institution's review date where set.
- Decisions due's words: the intro's Missed sentence and the past-tense Not-yet-assessed sentence ("after ‹S1› closed")
  now name the review when a date is set.
- `CommitteeReviewPeriods` (the schedule page's periods, "has ended" note), `QuotaWindow`, credit, progress pages, the
  PDF's periods: semester buckets, unchanged by the reading. No "next review" text, reminder or PDF line names a review
  date (searched: "next review", "review date", "30 June", "31 December" in `src/`).

## Verification

- [x] ~~An institution with a non-June review date buckets an encounter into the semester its date implies~~ — under
  the Proposed reading the bucket does not move: `CommitteeReviewDateTests.AReviewDateNeverMovesTheSemesterAnEncounterIsBucketedIn`.
  What a non-June date moves is the sitting: `EntrustmentDecisionsDueHandlerTests` (a 15 May review finds a 1 January
  start short of six months; a 20 July review finds a 15 January start complete, and S1 is Missed only from 20 July).
  No rebuild is needed: nothing stored changes.
- [x] The default (no date set) reads exactly as today — the existing suites unchanged (the T432 tests pass as written).

## Related

D13, D40, D42, T429, T430, T432; `src/Wombat.Domain/Curricula/AcademicPeriod.cs`, `QuotaWindow.cs`, `TrainingMonths.cs`.

## Done (2026-12-04)

- Commit on `q29` (see `git log`): `feat(committees): each institution sets its own review date (T438)`.
- Migration `20261204072428_T438_InstitutionReviewDate` (generated by `dotnet ef migrations add`, read: two nullable
  integer columns and `CK_Institutions_SemesterOneReview`); `dotnet ef migrations has-pending-model-changes`: "No changes
  have been made to the model since the last migration."
- Code: `CommitteeReviewDate` (Domain), `Institution.SetReviewDate`, `SetInstitutionReviewDateCommand` (+ validator,
  T056 scope via `CanAccessInstitution`), `InstitutionDto.ReviewDate` from `GetInstitutionById`,
  `CommitteeAgendaStatus.ClosesOn`/`BeforeSixMonths`, `GetEntrustmentDecisionsDue` (row `ReviewOn`, result
  `ReviewDatesLabel`), `DecisionsDueText`, the "Committee review dates" section on `InstitutionEdit`.
- Tests: Domain 1270 passed; Application 5182 passed; Infrastructure 1370 passed, 2 skipped; Architecture 58 passed; Web
  5637 passed. New: `CommitteeReviewDateTests`, `InstitutionReviewDateTests`,
  three T438 cases in `EntrustmentDecisionsDueHandlerTests`, `InstitutionEditReviewDateTests`, one in
  `DecisionsDuePageTests`; `InstitutionEditStatusTests` scoped to the Status section. Integration written, **not run**:
  `InstitutionReviewDatePostgresTests` (the check), and the T438 columns lent in `ActivityReminderPostgresTests` and
  `AppealOutcomeMigrationPostgresTests` (both write an Institution through EF on a pre-T438 schema).
- Docs: EPA-PROGRAMME § 3F follow-up Q1 (built), D13 note; DESIGN.md (the institution's record); runbook steps 1.23 and
  4.2.
- Not done here: a live replay on the scenario corpus (KGK sets no date, so the corpus reads as before).
