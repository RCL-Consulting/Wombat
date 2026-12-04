---
id: T139
title: The v11.1 items are seeded with a 12-month window, and max(WindowMonths) gives a four-year registrar a one-year completion date
status: done
priority: P3
owner: agent
model: sonnet
depends_on: []
created: 2026-09-23
started: 2026-12-04
completed: 2026-12-04
---

# T139 — The v11.1 items are seeded with a 12-month window, and max(WindowMonths) gives a four-year registrar a one-year completion date

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. Nothing enforces `WindowMonths` (D19), so no figure is wrong today; but the one place that reads
it produces a wrong date, and the seed misstates the College's expiry period.
**Surfaced:** 2026-09-23, during [T130]. Found by the domain critic of the design; not fixed because D19 keeps T130 off
`WindowMonths`.

## Symptom

- `PaediatricCatalogueSeeder.BuildCurriculumItem` sets `WindowMonths = 12` on all fifteen v11.1 items. The source's
  "expiry period if not practised" is **six months** for EPAs 1, 2, 4 and 5 ("Must be performed each semester (six
  months)"), twelve for the rest.
- `AdmitTrainee` defaults `ExpectedCompletionDate` to `ProgrammeStartDate + max(WindowMonths)` months, so a paediatric
  registrar admitted without an explicit completion date is expected to finish **one year** after starting a four-year
  programme. `DevUserSeeder` side-steps it with `AddYears(4)`.

## Root cause

`WindowMonths` has one reader, and it treats a per-item currency figure as a programme length.

## What to build

Decide what `WindowMonths` is. Either seed the College's expiry period into it (six for 1, 2, 4, 5) and stop
`AdmitTrainee` deriving a programme length from it, or delete it and give the curriculum an explicit programme length.
Nothing is live, so a re-seed is fine.

## Verification

- [x] A paediatric admission gets a four-year completion (48 months of training, its last day), with nothing typed —
  checked by `AdmitTraineeCommandHandlerTests` and `AdmissionFlow11Tests.T139_TheExpectedCompletion_IsFourYearsOfTraining_PassedOrNot`
- [x] ~~The seed matches the source's expiry column — checked by a seed test against a hard-coded table~~ Superseded by
  Decision 1 below: `WindowMonths` is deleted, so no seed holds an expiry; `SeedRoundTripTests` and the seed suites pass
  without it
- [x] Recorded leave pushes the completion out by its days; month-end starts, leave across month ends and several leaves —
  `ProgrammeLengthTests`, `TraineeProfileLeaveTests`
- [x] Recording and removing leave: validation, authorization scope, archived profiles, a start change against leave —
  `TraineeLeaveCommandTests`
- [x] The profile's Leave section, the read-out completion, Admit's output and Current trainees' leave line — bUnit,
  `TraineeProfilePageTests.T139_*`, `AdmissionPagesTests`
- [x] The migration (drop the column, add `TraineeLeaves`, rewrite every completion by the rule) — written,
  `FourYearsOfTrainingMigrationPostgresTests`; **not run** (Integration runs once on master)

## Related

[T130] (D19, left alone there); `AdmitTrainee.cs:81-82,126`; `PaediatricCatalogueSeeder.BuildCurriculumItem`.

## The College's answer, 2026-12-04 (EPA-PROGRAMME § 3F, the follow-up's question 3)

"Yes - fixed 4 years. However when they go on maternity leave or long sick leave this time gets added. For them to have
a full 4 years training in months." So the expected completion date is **48 months of training** from the programme
start, pushed out by the length of recorded leave. Not a `max(WindowMonths)` and not a per-item value. Wombat records
no leave today, so this task needs a way to record an interruption (from, to, kind: maternity, long sick leave) on the
trainee's profile, and the completion date reads start + 48 months + the leave. Open for the operator: whether leave
also pauses semester targets and the six-months-before-a-sitting count (T430). It is no longer gated on the College.

## Decisions (2026-12-04, the build)

1. **`WindowMonths` is deleted** (column, DTO, commands, item editor, seeds, clone). *Options weighed:* (a) seed the
   College's expiry (6 for EPAs 1, 2, 4, 5, 10, 12) and stop the admission reading it; (b) delete it. (a) leaves a
   column nothing reads, beside `DecisionCadence`, which already holds Annexure B's semester-or-annual split, and the
   College answered "Not sure" whether the currency column is an expiry at all (§ 3F, 2026-12-03, Q6). An unread,
   admin-editable field labelled as a window is the wrong reader waiting to happen (D19's warning). (b) leaves none.
   *Chosen:* (b). If the College later says entrustments expire, that is a new, named concept, built where credit reads
   it. Supersedes D19.
2. **The completion is a stored, derived value, never typed.** `TraineeProfile.ExpectedCompletionDate` is written only by
   the rule (`ProgrammeLength.ExpectedCompletion`): at admission, and by `ChangeProgrammeStart`, `RecordLeave` and
   `RemoveLeave`. It stays a column so the lists read it in their query; it is init-only so a test fixture can still
   state it. Admit's Expected completion field and the profile page's are gone (Admit shows an `<output>` beside
   Training year; Profile details reads it out). The admission's F4 refusal (a derived completion that had passed) is
   gone too: with nothing to type, a registrar whose 48 months have passed is admitted (M07 still warns), and leave
   recorded afterwards moves the date.
3. **The date arithmetic** (own decision): the expected completion is the **last day** of training, start + 48 months − 1
   day (15 January 2023 → 14 January 2027, the date the runbook always typed); every day of leave, both ends included,
   adds a day. Days, not months: a part-month needs no rule, and the registrar trains exactly as many days as one who took
   none. `DateOnly.AddMonths` clamps a 29 February start in a year with none; Postgres's month arithmetic in the
   migration agrees.
4. **What leave may be** (own decision): from ≤ to; no day shared with other leave; it starts on or after the programme
   start and no later than the expected completion the leave before it leaves (walked in date order, so a leave cannot
   make room for itself). Future (planned) leave may be recorded. The same rule refuses a remove that would strand a
   later leave, and a start change that would put leave outside the programme. An ended (archived) profile takes no
   leave changes (T305). Kinds: maternity leave, long sick leave; **no "Other"**: nothing reads the kind beyond showing
   it, and a third kind is one enum member, one check value and one label when the College names one.
5. **Who records leave** (own decision, following the existing pattern): whoever administers trainee profiles,
   `TraineeAdministrationRules` (Administrator, or InstitutionalAdmin of the profile's institution; never one who also
   holds Trainee), scope-checked by `CanAccessInstitution` (T056: `UnauthorizedAccessException`). SpecialityAdmin is not
   in that rule today and is not added. Audited as every command is (`RecordTraineeLeaveCommand`,
   `RemoveTraineeLeaveCommand`).
6. **Where it shows:** a Leave section on the running programme's page, between Profile details and End this programme;
   the ended record lists its leave read-only; Profile details reads the completion out with "48 months of training from
   the programme start, plus ‹n› days of leave."; Current trainees' Expected completion says "includes ‹n› days of leave"
   under a date that holds leave; Admit's output and its result say "after 48 months of training".
7. **A single programme length** (own decision): `ProgrammeLength.TrainingMonths = 48`, one constant, not a curriculum
   column: the College's answer is the programme's, and every curriculum seeded is the CPSA's. A second College with
   another length would make it a curriculum value. *Rejected for now:* a per-curriculum length (editor, clone and DTO
   work for a value no one has asked to vary).

**Proposed (the operator's; may overrule), T139 review: one leave is at most 730 days (two years).** A sanity bound
against a mistyped year, not a College rule (`ProgrammeLength.MaxLeaveDays`); the command's validator refuses a longer
one beside Last day of leave, "A leave can be at most 730 days (two years). Check the dates.", and the domain refuses it
too. A longer absence can still be recorded as two leaves end to end. Change the constant to move it.

**Proposed (the operator's; may overrule): leave only pushes out the expected completion.** It does **not** pause
semester or year targets (D39, D41), the finishing exemption (D49, which reads the actual end, not the expected one), or
the six full months before a committee sitting (T430, which counts from the programme start). If it should:
- *Targets:* a period wholly or mostly inside leave would be exempt as a late start's first period is: a `QuotaWindow`
  rule reading the profile's leave, applied when progress is read (D41), so no rebuild; the progress pages, Home, the
  PDF and the committee's periods all read `QuotaWindow`.
- *Six months before a sitting (T430):* `TrainingMonths.SixFullMonthsEndOn` would move out by the leave taken in the
  first six months, so `CommitteeReview.AssessedBeforeSixMonths` and `SixMonthsEndOn` would read it; they are stored on
  the review, so only reviews scheduled after the change move.
- *Training year:* `TraineeProfile.StageOn` counts 365-day blocks from the start; leave-adjusted, it would subtract leave
  days, which moves the stage-dependent minimum levels in credit, and so needs a replay of the trainee's credit, as a
  start change does (T304).

## Done (2026-12-04)

Built on branch `q29` (worktree `C:\dev\Wombat-q29`), on top of T439's `f59a6c45`; commit in this file's history.
- **Migration** `20261204065221_T139_FourYearsOfTrainingPlusLeave` (via `dotnet ef migrations add`, no `--no-build`; read):
  drops `CurriculumItems.WindowMonths`, creates `TraineeLeaves` (FK to the profile, cascade; `CK_TraineeLeaves_Kind`,
  `CK_TraineeLeaves_ToNotBeforeFrom`; index on profile and from), and a hand-added `UPDATE` writing every profile's
  `ExpectedCompletionDate` as start + 48 months − 1 day. `dotnet ef migrations has-pending-model-changes`: "No changes
  have been made to the model since the last migration."
- **Domain:** `ProgrammeLength` (48 months, leave days, the walk that refuses misplaced leave), `TraineeLeave`,
  `TraineeLeaveKind`; `TraineeProfile.RecordLeave`, `RemoveLeave`, `ChangeProgrammeStart`, `ExpectedFor`;
  `CurriculumItem.WindowMonths` gone.
- **Application:** `RecordTraineeLeaveCommand`, `RemoveTraineeLeaveCommand` (validators; audited by the pipeline);
  `AdmitTraineeCommand` and `UpdateTraineeProfileCommand` lose their completion argument; `GetAdmissionDatesQuery` is
  the start alone; `TraineeAdmissionRefusal.CompletionPassed` gone; `TraineeProfileDto.Leave`, `LeaveDays`.
- **Web:** the profile's Leave section; the completion read out on Profile details and Admit; Current trainees' leave
  line; the item editor's Completion window gone. DESIGN.md records the section.
- **Docs:** EPA-PROGRAMME § 2A row, D19 superseded, § 3F follow-up Q3 built; DOMAIN.md; runbook act 1 (item record),
  act 2 Steps 2.29 and 2.30 (2.30 now records leave on Dr Ndlovu and removes it, leaving `J+4y−1d`; its end-of-act SQL
  counts `TraineeLeaves`), act 5's ended record; states.md's three admission rows; coverage.md's new journey row.
- **Suites** (`dotnet test`, no `--no-build`): Domain 1248/1248, Application 5166/5166, Infrastructure 1370/1372 (2
  skipped, as before), Architecture 58/58, Web 5630/5630. Integration not run (one run on master):
  `FourYearsOfTrainingMigrationPostgresTests` written for the migration's data move and the table's checks.
- **Not done here:** the live replay of Step 2.30; the leave records are not in the data-rights export or touched by
  erasure (pseudonymised with the profile) — for the operator.

### Review fixes (2026-12-04, branch `q32`)

1. **Erasure** (`88db519e`): `ErasureExecutor` loads each trainee profile with its leave and deletes the rows directly
   (`ErasureExecutor.ForgetLeave`), never through `RemoveLeave`, which refuses on an ended profile; the stored expected
   completion is kept. Tests: `ErasureLeaveTests` (Infrastructure, InMemory: the erased person's leave on an ended and a
   running profile goes, another's stays, the completion stays); `ErasureEndsOpenRecordsPostgresTests` extended (not run).
2. **Access export** (`2f01cfc3`): `data-export.json` version 5 adds `traineeProfiles` (id, institution, curriculum,
   start, expected completion, isActive, completedOn and deactivatedOn when ended, and each leave: fromDate, toDate, kind,
   days). `data-export.schema.json` (a description on every field), the reference `data-export-schema.md` (regenerated
   with `WOMBAT_WRITE_SCHEMA_REFERENCE=1`) and `CurrentSchemaVersion` moved together; the schema tests check the leave kind
   enum against `TraineeLeaveKind`. Test: `AccessReportProfileTests.TheTraineeProfiles_CarryTheirDates_TheirEnd_AndEachLeave`.
3. **Concurrency** (`993fb110`): both leave handlers take `ITraineeCreditLock.HoldForMoveAsync` before reading the
   profile (after the who-may check) and commit it with the save. `ProgrammeEndWritePathTests` now requires the hold of
   any caller of `RecordLeave`/`RemoveLeave`, with a guard that sees both handlers, and counts `ChangeProgrammeStart` as a
   move. `TraineeLeaveCommandTests` checks the order (hold before any read, commit after the save; no commit on a refusal;
   no hold for a caller refused outright).
4. **A leave's length** (this commit): at most 730 days, Proposed above; validator and domain tests.

Suites after the fixes (no `--no-build`): Domain 1249/1249, Application 5172/5172, Infrastructure 1373 passed and 2 skipped (1375), Architecture 60/60, Web 5630/5630. Integration not run.
