---
id: T436
title: A finished programme's portfolio prints an EPA's current title, not the title it ended with
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-04
started: 2026-12-04
completed: 2026-12-04
---

# T436 — A finished programme's portfolio prints an EPA's current title, not the title it ended with

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. A finished record's words can change after it ended.
**Surfaced:** Full replay appendix (2026-12-03).

## Symptom

Dr Molefe's completed-programme portfolio prints act 6's retitled PAED-006 ("... in children"): the ended record keeps its
item list (T312, `EndedCurriculumJson`) but reads EPA titles live.

## What to build

Decide whether a finished record freezes EPA titles with its item list (likely yes, as it freezes targets and items); if
so, store the title in the ended list and read it there.

## Verification

- [ ] A retitle after a programme ends does not change its portfolio — test

## Related

`design/replays/2026-12-03-full/brief.md`.

## Done (2026-12-04)

- **Root cause:** T312 kept an ended programme's item list (`EndedCurriculumJson`) with identity and targets only, by
  design reading the EPA's code and title live ("a correction still shows"). So act 6's retitle of PAED-006 reached
  Dr Molefe's closed record and her portfolio.
- **Decided (agent, for review):** a closed record freezes the EPA's name with its list, as it freezes targets and items.
  `EndedCurriculumItem` gains `EpaCode` and `EpaTitle` (optional, last), written by `Of` from the item's EPA (which must be
  loaded; `ReadEndedWithAsync` now includes it). No schema change: a JSON shape change written at the end. Whether the
  EPA is in force stays live (the "(no longer in use)" mark, T255). A list stored before T436 has no names and reads them
  live; nothing is live, so the scenario's ended profiles get names when the next replay ends them again (no backfill).
- **Where it reads:** `ProgrammeItems.ReadAsync` (progress page, standing, MSF coverage, the PDF's progress section);
  `ProgrammeItems.EndedEpaNames` for everything else that names an EPA of the record: the trajectory chart's heading
  (`GetEpaTrajectoryForTrainee`), and in the portfolio the STAR table, the activities' EPA field labels and evidence
  codes, and the MSF section's covered EPAs. A running programme reads every name live.
- **Docs:** `ProgrammeItems` and `EndedCurriculumItem` remarks, DESIGN.md's ended-record paragraph, CLAUDE.md's
  CreditApplier paragraph. Runbook Step 6.14's Expect ("the title is read live wherever the EPA is named") now holds for
  running programmes only: a closed record keeps the old title (for the next replay to word).
- **Tests:** Infrastructure `PortfolioEpaProgressTests.AFinishedProgrammesPortfolio_NamesEachEpaAsTheProgrammeLeftIt_...`
  (data and rendered text: no retitled words) and `ARunningProgrammesPortfolio_ReadsTheEpasNameAsItStands`; Application
  `EndedCurriculumListTests.ARetitleAfterTheEnd_DoesNotReachTheRecord_WhileARunningProgrammeReadsIt` (replaces
  `CodesAndTitlesStayLive_OnTheRecord`), `AListStoredBeforeT436_...`, the end's stored list with names;
  `GetEpaTrajectoryForTraineeTests.AnEndedProgrammesChart_IsHeadedByTheNameItEndedWith`; Domain `EndedCurriculumItemTests`
  (+3). Integration's T312 migration test expects no names (built, not run). Suites: Domain 1220, Application 5147,
  Infrastructure 1370 (+2 skipped), Architecture 58, Web 5624.

### Review fixes (2026-12-04)

- **Also frozen** for an ended preferred profile, through `ProgrammeItems.EndedEpaNamesAsync(traineeUserId)` (the
  preferred profile when it has ended; empty while it runs) and `NameOf`:
  - the record's STAR list (`GetDecisionsForTraineeQuery`) and an EPA's STAR history (`GetDecisionHistoryForEpaQuery`),
    now agreeing with the portfolio's STAR table;
  - My activities / the record's activity list (`ListActivitiesBySubjectQuery`), its code feeding the row names;
  - the trajectory's evidence rows (their names, from the ended code), as well as its heading;
  - the MSF report's covered EPAs (`IMsfAggregationService.BuildReport` takes `epaNames`; `GetCampaignAggregateReport`
    and the PDF pass them), so the web report and the PDF agree;
  - an activity's page (`GetActivityByIdQuery`, About card and name) and a graduate's Home (`DecidedOnYours`);
  - **Proposed:** the STAR certificate (`EntrustmentCertificatePdfService`) of a trainee whose programme has ended prints
    the ended-with name, its successor line too, consistent with the record and the portfolio.
- **Left live, with reason:** `ActivityRowDetails` reads no EPA itself (it names from the codes its callers give);
  its `EpaCodeAsync` has no caller. Its callers left live are working lists of in-flight work across trainees (Needs
  you, Waiting for you, Decided by you, Waiting for assessors, the reminder, a user's waiting requests); committee
  actions (agenda planning, starting a review, decisions due, sampling warnings, ratify) act on running programmes and
  a review stores its own snapshot; STAR admin lists, staging and revoking; the expiry job's and move notices' emails
  (an event's words at the time); programme oversight (coverage, MSF programme coverage, paused items of a running
  programme); and the catalogue's own pages.
- **Tests added:** `EndedCurriculumListTests.HerStarList_AndAnEpasStarHistory_NameTheEpaAsTheProgrammeLeftIt`,
  `ActivityListProjectionTests.SubjectList_OfAnEndedProgramme_NamesEachEpaAsTheProgrammeLeftIt`,
  `GetEpaTrajectoryForTraineeTests.AnEndedProgrammesChart_IsHeadedByTheNameItEndedWith` (evidence row name),
  `LearnerFeedbackCampaignTests.TheReport_OfAnEndedTraineesCampaign_NamesTheEpaAsTheProgrammeLeftIt`. Suites: Domain
  1220, Application 5150, Infrastructure 1370 (+2 skipped), Architecture 58, Web 5624; Integration built.
