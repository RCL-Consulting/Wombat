---
id: T435
title: A re-admitted trainee's Home lists the ended programme's activities under Recent decisions
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-04
started: 2026-12-04
completed: 2026-12-04
---

# T435 — A re-admitted trainee's Home lists the ended programme's activities under Recent decisions

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. A re-admitted trainee sees the old programme's work as recent.
**Surfaced:** Full replay appendix, A.8.2 (2026-12-03).

## Symptom

After Dr du Plessis is admitted again (D61/T374), his Home lists the ended programme's Mini-CEX #25 under Recent decisions
("Credits nothing"); the step's Expect says the new programme has nothing in it.

## What to build

Home's Recent decisions (and any other Home card) read the current programme's activities only, as the progress pages do;
the ended programme's stay readable from its record.

## Verification

- [ ] A re-admitted trainee's Home shows no activity from the ended programme — Application + bUnit; A.8.2 replayed

## Related

`design/replays/2026-12-03-full/brief.md`.

## Done (2026-12-04)

- **Root cause:** Home's Recent decisions (`DecidedOnYours.ReadAsync`) read every activity whose subject is the caller.
  Activities carry no profile, so after a re-admission (D61) the ended programme's decisions were hers too.
- **Fix:** `DecidedOnYours.RunningProgrammeStartAsync`: when the caller has an active profile and an ended one, only
  decisions whose encounter date is on or after the running profile's `ProgrammeStartDate` are listed. A first programme
  holds nothing back (a reflection dated before the start is still hers), nor does a graduate's Home (no running
  profile). E7 naming still reads her whole list. #25 of A.8.2 (encounter 2026-12-02, after the old last day 12-01 and
  before the new start 12-03) is the ended record's. My activities and Needs you are unchanged (Needs you is My
  activities' own section, T297; work still in hand is not hidden).
- **Tests:** `TraineeDashboardQueryTests.AReAdmittedTrainee_RecentDecisions_AreTheRunningProgrammesOnly` (fails without the
  fix: lists 1, 2, 3) and `WithNoEarlierProgramme_OrNoRunningOne_NoDecisionIsHeldBack` (two cases). No page logic
  changed, so no bUnit test. Suites: Domain 1217, Application 5145, Infrastructure 1368 (+2 skipped), Architecture 58, Web
  5624. A.8.2 not replayed live (lane rule: no app run); for the next replay.
