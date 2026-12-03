# T420 — the replay brief (flow 21, the builder's editors: the whole runbook on a fresh database, against an SMTP sink)

Adapted from `design/flows/20-pdfs/replay-brief.md` (T405) and `design/flows/19-emails/replay-brief.md` (T403, whose
sections "The sink", "Every act's mail checks" and "The jobs" still hold and are not repeated here). Flow 21 (T420,
squashed onto master `1bd18cf4`, with `f9c2f9c9`) built four features and two affordances inside flow 17's builder: the
conditions editor with Move to section, the credit editor, the workflow editor with its derived diagram, and New from
an existing type with Repeat this section. Lane W rewrote the builder steps of acts 1, 3 and 6 and the appendix
(`build-lane-w-notes.md` § 3); 1.27b, 1.27c and 1.32 are new.

**A fresh database, built from master.** Flow 21's steps start in act 1 (the KGK types are built there, and act 3 files
the teaching log against them), so a copy of an older dump is not the replay: `wombat_scenario_t420` is created empty,
the app published from master (`f9c2f9c9`), and the seeders write the world act 1 starts from. Acts 1 to 6 and the
appendix are then played in order, **one agent per act**, each handed the database as the act before left it, with a
dump after each act. A `recovery/scenario-t420-post-act<N>.dump` is the next act's fallback and the scratch steps'
source; it is never the replay itself.

## The setup (done 2026-12-03, by act 1's agent)

- `<G>` = `C:\Users\Renier\AppData\Local\Temp\claude\67560d182d14635f\30e0c4a9-8b2b-42ec-afae-717cb5bb63ce\scratchpad\g420`:
  - `pw\`: flow 20's `lib.mjs` with playwright-core 1.56.1 (copied from `g405\pw`), plus the T420 helpers appended to
    `lib.mjs` (`castPw`, `newCastPw`, `devPw`, `attach`, `shot`, `fit`, `focused`, `out`) and `chrome.mjs` (below);
  - `sink\`: flow 19's `sink.mjs`, `mail.py`, `shot.mjs`, copied, with a fresh `mail\` and index;
  - `replay-pw.env`: this replay's own password file, **started empty**. No other replay's file is read.
  - `act-<N>\`: each act's scripts and its `out\` (what each step saw).
- **The database** `wombat_scenario_t420` (`tools\scenario-replay.ps1 create`), **the app** published from master
  `f9c2f9c9` (`publish`) and started with `start wombat_scenario_t420 5186 smtp=keep` on **port 5186** (the runbook's
  mail links name it). The last migration applied on start: `20261202071543_T359_ReminderPerAssessor`. Scratch apps:
  **port 5187**, without `smtp=keep`.
- **The sink**, started detached before the app on `127.0.0.1:25` and `[::1]:25`: 0 mails at the app's start.
- **The day.** D is the replay's own date, the real clock's, in South African time: **D = 2026-12-03** (a Thursday) for
  act 1, played 02:00–05:30 SAST. Every date a step types or reads is computed from D (README § The clock); `J` is
  2026-01-15. An act played on a later day records its own D and says which steps read which; rows an earlier act wrote
  keep that act's day, and a date that differs for that reason is an Actual, not a regression. The first start ran the
  scheduler's catch-up of seven jobs (all but `weekly-coordinator-digest`, whose first run is Monday 2026-12-07 10:00
  SAST); none sent mail.
- **Snapshots:** `recovery/scenario-t420-post-act1.dump`, `-post-act2`, …, `-post-actA`. Kept and never touched:
  `wombat_scenario_t420sweep` (the build sweep's), `wombat_scenario_t403*`, `wombat_scenario_t400*`,
  `wombat_scenario_t398`.

## The cast's passwords

The cast registers in acts 1 and 2 with passwords chosen at replay time. A script makes each one with `newCastPw
'<SURNAME>'`, which writes `WB_PW_<SURNAME>=…` to `<G>\replay-pw.env` and nothing else; `castPw('<SURNAME>')` reads it.
**No password is ever printed, written into a tracked file, or quoted in an Actual.** A step that changes a cast
password first copies the old one to `WB_PW_<SURNAME>_<ACT>`. Dev accounts' passwords are constants in
`src/Wombat.Infrastructure/Identity/DevUserSeeder.cs`, read by `devPw('<ConstName>')` (devadmin's is
`AdministratorPassword`); never printed. Registration and MSF links come from the sink (`mail.py links <seq>`); no token
goes into a tracked file. `pwd_DO_NOT_COMMIT.txt` and `recovery\` are not opened.

## The browser

Playwright with the machine's Chrome. Each person gets **a long-lived headless Chrome with its own profile and a CDP
port**, started detached by `node <G>\pw\chrome.mjs <port> <name>` (act 1 used 9331 devadmin, 9332 Kruger, 9333
Mbatha, 9334 an anonymous visitor; scratch 9341, 9342); a step's script attaches with `attach(<port>)` and finds the
page as the last script left it. So a step can be played over several scripts without losing unsaved edits, an open
editor or a sign-in. Stop them at the act's end (by the command line naming `g420\profiles`).
- **Full-page captures go through `shot()`, which scrolls to the top first.** A CDP-attached page captured while
  scrolled draws the fixed sidebar and top bar at the scroll offset, in the middle of the image (act 1's harness fault:
  seventeen captures were retaken on a scratch, below). Check a capture's top-left pixel is the sidebar's navy.
- 390 px is 390×844; this Chrome draws a 15px scrollbar, so the page is 375 wide there.
- Blazor's `@bind` writes on change: press Tab after `fill` before reading a row or pressing a button that reads it.
- A radio or checkbox whose label covers it is pressed by its label.

## What to record, per step

For every step of the act, in order: play its Role, Route and Do as written; check every clause of its Expect against
the page, the sink, the log or SQL as the Expect says; then replace its `Actual` line (and continuation lines) with one
`Actual (<D>, T420 replay, wombat_scenario_t420): …` and its `Gap` with `Gap: none` or the finding. Quote on-screen,
mail and refusal words where the Expect does; give each mail by seq, To and Subject. A bracket in an Expect (‹n›,
`{Id}`, hh:mm) is filled from what is shown. Lines under 120 characters, continuations indented two spaces. Role,
Route, Do, Expect and Note lines are not edited; a step that cannot be played as written, or whose Expect disagrees
with what the build does, is recorded `Gap: runbook: …`. A step whose Note says its Actual predates T420: write the new
Actual and leave the Note.

**Screenshots** go to `design/baseline/act-<N>/<step>-<n>-<slug>.png` (gitignored), full page from the top, keeping the
file name a step already has when the state is the same, a new number only for a new state (list the folder first).
`states.md` rows are captured to `design/baseline/states/` at the step their row names.

**The 19 "Not yet captured (T420)" rows of `states.md`** are captured where their steps reach them, and the phrase
removed from the row once its file exists:
- act 1 (taken 2026-12-03): `activity-type-edit--condition` (1.27b), `--repeat`, `--repeat-done` (1.27c),
  `--workflow-editor` (1.28), `activity-types-list--copy-dialog`, `--copy-refused`, `activity-type-edit--copy`,
  `--copy-tool-refused` (1.32);
- the appendix: `activity-type-edit--workflow-narrow` (A.7.9);
- scratch copies after the appendix (port 5187, the log sender; restore `scenario-t420-post-actA` into
  `wombat_scenario_t420_s<n>`): `activity-types-list--copy-unavailable` (the empty-catalogue scratch, post-act1 fits
  too), `--name-taken`, `--copy-leave`, `--never-all-hold`, `--kept-rule`, `--condition-refused`, `--moved`,
  `--repeat-refused`, `--workflow-refused`, `--workflow-json` (with `-json-waits`), `--credit-rule` (with
  `-credit-refused`). Each row says what to do; none saves on the replay's database.
- `python -I design/tools/check_baseline_paths.py` reports `missing 0` once all are taken.

## How a fault is reported

- A **fault in flow 21's build** (the builder's editors, the copy, Repeat, the diagram, the condition's preview line,
  the runbook steps lane W wrote) that is **small** (one component, one rule, a word) is fixed on master, the app
  republished and restarted, and the step replayed; its Gap reads `regression-t420 (fixed <commit>): …`. Anything
  larger, or anything not flow 21's, is **not fixed**: it is the step's Gap and the act's report.
- Gap classes: **regression-t420** (flow 21 made it wrong), **known-task** (an open task already names it: cite it),
  **runbook-wrong**, **new-defect** (wrong, not flow 21's doing, or flow 21's but not small), **not-played**,
  **harness** (the replay's own tooling).
- Report blocking only if the app, the sink or the database is broken so the next act cannot run.

## Each act's end

1. The act file's outcome queries (`act-<N>\outcome.sql`, `tools\scenario-replay.ps1 sql`), each against its comment.
2. The sink's count (`python -I <G>\sink\mail.py status`) and every mail the act caused, by seq, step, To, Subject;
   the act's part of the app log searched for the cast's addresses (none may appear).
3. `powershell -File tools\scenario-replay.ps1 dump wombat_scenario_t420 scenario-t420-post-act<N>`.
4. The act file's Actuals and Gaps and any `states.md` row changes committed on master,
   `docs(replay): flow 21 replay act <N> (T420)`; baseline images are gitignored and not committed. Never push.

## Act 1 (played 2026-12-03)

Act 1 played whole on the fresh database: 35 steps (1.1 to 1.32, with 1.27b and 1.27c), the sink at 2 mails (seq 1,
1.5, Kruger's invitation; seq 2, 1.7, Mbatha's). Dump `recovery/scenario-t420-post-act1.dump`. The app was stopped at
the end; the database and the sink were left.

**Harness: captures retaken.** Seventeen captures taken while the page was scrolled showed the sidebar mid-image
(1.5-1, 1.25-2/3/5, 1.26-3, 1.27-3, 1.27b-1/2, 1.27c-1/2, 1.28-3, and `states/` condition, field-rule, repeat,
repeat-done, user-field, workflow-editor). They were retaken through the mended `shot()` on a scratch,
`wombat_scenario_t420_s1` restored from the post-act1 dump (port 5187), each state reproduced as the act reached it:
KGK QI Project's draft set back by SQL to its one PDSA section before Repeat; the teaching log's draft cleared and its
Cancel move deleted in the page, then added again as at 1.28 (so the retaken workflow-editor and field-rule captures
show Draft "None" in the strip where the act's had a saved draft); the user-field capture with Shown put back on Always,
unsaved. `wombat_scenario_t420_s1` is left for the integrator to drop.

## For act 2's agent

- Database `wombat_scenario_t420` (state: the post-act1 dump), app port **5186**, started with
  `start wombat_scenario_t420 5186 smtp=keep` **after** checking the sink answers (`mail.py status`: 2 mails stored);
  if the sink is down, start it detached first (`Start-Process node -ArgumentList '<G>\sink\sink.mjs' -WindowStyle
  Hidden`).
- Passwords: `<G>\replay-pw.env` holds `WB_PW_KRUGER` and `WB_PW_MBATHA`; act 2 adds the people it registers with
  `newCastPw`.
- Ids recorded in act 1: `{CollegeId}` 2, `{ScaleId}` 2, `{InstitutionId}` 2, `{SpecialityId}` 2, `{SubSpecialityId}` 2,
  `{CurriculumId}` 2, `{ActivityTypeId}` 23 (kgk_teaching_log), `{QiProjectId}` 24, `{CopyId}` 25; Mini-CEX
  (Paediatrics) is 11.
- D for act 1 was 2026-12-03; act 2 records its own.
