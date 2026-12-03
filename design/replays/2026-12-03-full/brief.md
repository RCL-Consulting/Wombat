# The 2026-12-03 full replay — brief

The whole runbook (`execution/knowledge/scenario-paediatrics/`: acts 1 to 6 and the appendix) played on a **fresh
database built from master**, after flow 21 and the day's three drains. Asked by the operator ("run the full replay").
**One agent per act**, in order, each handed the database as the act before left it, with a dump after each act.

## Result (2026-12-03, 14:34–18:30 SAST)

Played whole on `wombat_scenario_r1203` (PostgreSQL 18, master `f24e92f8` and the runbook fixes below), D = 2026-12-03:
act 1 `c8463c18`, act 2 `b17d1017`, act 3 `c3dad458`, act 4 `e3bb0deb`, act 5 `0c832228`, act 6 `7b2b448f`, appendix
`a3dea252`. **342 steps, no regression from the day's work and no app fix needed.** Gaps: runbook-wrong (fixed in the
act commits or `fae445da`, `4679c9a6`, `78f46bdc`), mostly counts T170's seed shifted; harness slips (all replayed; act 3
left a second withdrawn MSF campaign for du Plessis); four new defects, proposed: T433 (a menu press on the open page does
not re-read it), T434 ("a Self-Assessment and learning plan"), T435 (a re-admitted trainee's Home shows the old
programme), T436 (a finished portfolio prints an EPA's current title). Every outcome query matched; the sink held 105
mails, all expected; no log named a cast address. The flow 20 PDF baseline is re-captured (ten files), and
`check_baseline_paths.py` reports missing 0. Not shown on this date: T429's November exemption (du Plessis's last day
fell in December). Dumps `recovery/scenario-r1203-post-act{1..6,A}.dump`.

## Why this replay

Everything built since the last whole replay (flow 20, T405, 2026-12-01) has been checked by the suites but not by a
person's journey. Acts 1–3 were replayed for flow 21 this morning (`f7396ad0`, `42adb9de`, `a2b0090a`) but only
before most of the following landed; acts 4–6 and the appendix last ran on 2026-12-01. Since then, on master:

| Task | What a replayer will see | Runbook steps written for it, not yet played |
|---|---|---|
| T420 (flow 21) | the builder's editors | 1.24–1.32, 1.27b, 1.27c, 3.18, 3.18b, 6.14a, A.7.9, A.7.14 (played this morning) |
| T422 | the type editor and copy read only what the list shows | — |
| T423, T428 | same-named types split, with owner words, in the portfolio and the committee snapshot | — |
| T424, T426, T427 | builder preview note; Who box refusal; a named state's delete | — |
| T425 | a hidden field's value dropped at save and recorded ("Removed when hidden") | 3.18b, 3.19 |
| T429 | semester 2 and the year end 31 December; no December notice | Expects in acts 2–6 at `12-31` |
| T430 | a registrar off a sitting's agenda until six months of training | act 4 setup note |
| T431 | one committee decides every EPA; no neonatal routing | 2.20–2.25, 4.13, 4.14, 6.26, 6.30, A.7.7 |
| T170 | the six-monthly self-assessment, signed off by a mentor | 3.17a (new), 4.16's slot, counts in acts 1–6 |
| T432 | Decisions due: "Not yet assessed" before six months | 4.2 |

Many Expects carry "Note: The Actual below predates T…": write the new Actual, leave the Note.

## The setup (act 1's agent does it, then records it here)

- **`<G>`** = `C:\Users\Renier\AppData\Local\Temp\claude\67560d182d14635f\30e0c4a9-8b2b-42ec-afae-717cb5bb63ce\scratchpad\g1203`:
  - `pw\`: the T420 replay's helpers (`lib.mjs`, `chrome.mjs`, playwright-core). `castPw` now reads the **last**
    `WB_PW_<SURNAME>` line, so a re-registration's new password wins.
  - `sink\`: `sink.mjs`, `mail.py`, `shot.mjs`, with **no mail yet**; start it detached before the app
    (`Start-Process node -ArgumentList '<G>\sink\sink.mjs' -WindowStyle Hidden`) and check `python -I <G>\sink\mail.py status`.
  - `replay-pw.env`: **empty**; this replay's own. No other replay's file is read.
  - `act-<N>\`: each act's scripts and `out\`.
- **The database** `wombat_scenario_r1203` on **PostgreSQL 18** (dev moved there with T275; `tools\scenario-replay.ps1`
  now uses 18's client): `powershell -File tools\scenario-replay.ps1 create wombat_scenario_r1203`, then `publish`
  from master (record the commit), then `start wombat_scenario_r1203 5186 smtp=keep` on **port 5186**. Record the last
  migration applied on start (expect `..._T431_OneCommitteeDecidesEveryEpa` or later). Scratch apps: port 5187, without
  `smtp=keep`, on `wombat_scenario_r1203_s<n>` restored from a dump; drop each scratch database when done.
- **The day.** D is each act's own real date in South African time; record it per act. `J` is 2026-01-15. Dates are
  computed from D (README § The clock). An act played on a later day says so; a date that differs for that reason is
  an Actual, not a regression. D in December reads the December end (T429): "‹n› more by ‹Y›-12-31", no notice.
- **Dumps:** `recovery/scenario-r1203-post-act1.dump`, `-act2`, …, `-actA` (`tools\scenario-replay.ps1 dump
  wombat_scenario_r1203 scenario-r1203-post-act<N>`). Never committed.

## The mechanics (unchanged; read them there)

`design/flows/21-builder-editors/replay-brief.md` §§ "The cast's passwords", "The browser" and "What to record, per
step" hold for this replay with these substitutions: `g420` → `g1203`, `wombat_scenario_t420` → `wombat_scenario_r1203`,
the Actual tag `(<D>, T420 replay, wombat_scenario_t420)` → **`(<D>, full replay, wombat_scenario_r1203)`**. In short:
**no password is ever printed, written into a tracked file or quoted**; full-page captures go through `shot()` (it scrolls
to the top first; check the top-left pixel is the sidebar's navy); press Tab after `fill`; one long-lived headless Chrome
per person (`node <G>\pw\chrome.mjs <port> <name>`), stopped at the act's end.

**Screenshots:** `design/baseline/act-<N>/<step>-<n>-<slug>.png` (gitignored), keeping a step's existing file name for
the same state. `states.md` rows are captured at the step their row names; a row whose words changed with a task above
is retaken. At the end of the appendix, `python -I design/tools/check_baseline_paths.py` should report `missing 0`
(rows that need a scratch are taken on a scratch from `post-actA`, as flow 21's brief describes).

## How a fault is reported

- A **fault in anything listed above** that is **small** (one component, one rule, one word, one runbook line) is fixed
  on master as its own commit, the app republished and restarted, and the step replayed; its Gap reads
  `regression-<task> (fixed <commit>): …`. Run the suites the fix touches (never `--no-build`; **never Integration** —
  the integrator runs it once at the end). Anything larger is **not fixed**: it is the step's Gap and goes in the act's
  report.
- Gap classes: **regression-‹task›**, **known-task** (cite it), **runbook-wrong**, **new-defect**, **not-played**,
  **harness**.
- Stop and report only if the app, the sink or the database is broken so the act cannot continue.

## Each act's end

1. The act file's outcome queries (`act-<N>\outcome.sql` if the act has one, `tools\scenario-replay.ps1 sql`), each
   against its comment.
2. The sink's count and every mail the act caused, by seq, step, To and Subject; the act's part of the app log
   searched for the cast's addresses (none may appear).
3. The dump.
4. The act file's Actuals and Gaps, and any `states.md` changes, committed on master as
   `docs(replay): full replay act <N> (2026-12-03)`, with the trailer `Co-Authored-By: Claude Opus 5.5
   <noreply@anthropic.com>`. Baseline images are not committed. **Never push.**
5. A short section below, "Act <N>", for the next act's agent: D, the ids recorded, the app/sink state, anything odd.

## Acts

### Act 1 (played 2026-12-03, 14:34–14:51 SAST)

**The setup.** Master `f24e92f8` (`publish`, Debug, to `.scenario-app\bin`). The sink started detached first
(`sink.pid` 25836), 0 mails. `wombat_scenario_r1203` created empty on PostgreSQL 18 at 14:34, the app started at 14:35
with `start wombat_scenario_r1203 5186 smtp=keep`: 95 migrations applied, the last
`20261203110000_T431_OneCommitteeDecidesEveryEpa`; the scheduler's catch-up ran seven jobs, none sent mail. **D =
2026-12-03** (a Thursday). Act 1's scripts are the T420 replay's, copied into `<G>\act-1` (only `s1_8.mjs`'s `g420` path
and the type id 23 → 24 changed). Chrome on 9331 devadmin, 9332 Kruger, 9333 Mbatha, 9334 anonymous.

**Played:** all 34 steps (1.1 to 1.32, with 1.27b and 1.27c). Gap: none on 32; two runbook-wrong, fixed on master
`fae445da` (no app change, so no republish): 1.31's Expect and Note counted 26 and 24 types, 1.32's dialog 21 with
CPSA 10, both before T170 seeded `self_assessment_cpsa` (now 25, and 22 with CPSA 11); the instruments table gained
its row. T424 closed the T420 replay's 1.27b finding (the preview's picker line no longer stands while the field is
hidden); T431 shows at 1.18 (no committee named). The outcome queries all match (26 types, 8 successful Save drafts,
2 refused, 1 refused invitation; `_cpsa` query 14 rows). Sink 2: seq 1 (1.5) Kruger's invitation, seq 2 (1.7)
Mbatha's. The log names no cast address. Dump `recovery/scenario-r1203-post-act1.dump` (0.22 MB). Captures under
`design/baseline/act-1/` and the act's `states/` rows (the builder's and the list's, including the two T170 changed:
`activity-types-list--search`, `--all`); every new capture's top-left is the sidebar's navy, but the sign-in pages, the
390 px ones (the top bar) and the dialog (its backdrop).

**For act 2's agent.**
- Database `wombat_scenario_r1203` (state: the post-act1 dump). The app is **stopped**; start it with
  `start wombat_scenario_r1203 5186 smtp=keep` after `python -I <G>\sink\mail.py status` answers (2 mails). The
  sink is left running; if it is down, start it detached first.
- Passwords: `<G>\replay-pw.env` holds `WB_PW_KRUGER` and `WB_PW_MBATHA`.
- Ids: `{CollegeId}` 2, `{ScaleId}` 2, `{InstitutionId}` 2, `{SpecialityId}` 2, `{SubSpecialityId}` 2, `{CurriculumId}`
  2, `{ActivityTypeId}` **24** (kgk_teaching_log; one higher than the T420 replay's, T170's seeded type), `{QiProjectId}`
  25, `{CopyId}` 26. The `*_cpsa` types a registrar files: mini_cex 11, dops 12, cbd 13, direct_observation 14, cca 15,
  rca 16, chart_stimulated_recall 17, reflective_exercise 18, clinical_audit 19, portfolio_review 20, self_assessment 21.
- The Chrome profiles are under `<G>\profiles` (all four stopped).

### Act 2 (played 2026-12-03, 14:56–16:20 SAST)

**D = 2026-12-03** (the same day as act 1). The T420 replay's act-2 scripts were copied into `<G>\act-2` (paths, the
database name and van Rensburg's user id changed; `outcome.sql` lost `DecisionBodyKey`, which T431 dropped). Chrome on
9333 mbatha, 9351 a2-staff, 9352 a2-mahlangu (the held tab), 9353 a2-second, 9354 a2-anon. The app was restarted once
at 16:07 (the same `start … smtp=keep`) while the hour 2.26 needs passed; Mahlangu's held tab was reopened on Home
from her profile before 2.29, and `watch31.mjs` saw it move 31 s after her admission.

**Played:** all 44 steps (2.1 to 2.44), in order. Gap: none on 42. One runbook-wrong, fixed on master `4679c9a6`: 2.23's
Expect (T431's rewrite) still put Sarah Botha before David Naidoo; the list orders members by display name (T370's
`PanelOrder`). One **new-defect**, not fixed (2.12): pressing Invitations in the menu while Invitations is open does not
re-read the list. Checked twice on purpose (after 2.26's SentOn was cleared, and after du Plessis registered at 2.27): the
menu press kept the old rows; a reload, or another page and back, showed the change. No task filed (the harness script
was not found from this session); the coordinator may file it. T431 holds through 2.20–2.25 (no Decides for, no
"Who decides each EPA"); T429 shows at 2.33 and 2.39 ("ends on 2026-12-31", "3 more by 2026-12-31", no December notice);
T170 at 2.42 (twelve types, "4 types" discussed). The 2.26 copy-refused state was not reached (clearing the clipboard
permission on a CDP-attached Chrome does not block it).

**End.** Outcome queries all as their comments (15 users and roles; scopes; 5 profiles pinned, J−3y … J, completions
2027-01-14 … 2030-01-14; training D−8y, D−6y, D−1 month; panel Scope 2, 1 zulu, 2 botha, 2 naidoo, 3 vanrensburg;
invitations 15 | 1 | 0; activities and reviews 0 | 0). Sink **23**: act 2's seq 3–11 staff invitations (2.2–2.7), 12–16
registrars' (2.16, 16 the revoked ndlvou@), 17 ndlovu@ (2.17), 18 du Plessis's resend (2.26, "Your new Wombat invitation
link: …"), 19–23 "You are admitted: Paediatric EPA Curriculum (11.1)" to molefe, dlamini, duplessis, mahlangu (2.29) and
ndlovu (2.30). The act's logs (`wombat_scenario_r1203-20261203-160700.log` and `wombat_scenario_r1203.log`) name no cast
address and hold no exception. Dump `recovery/scenario-r1203-post-act2.dump` (0.23 MB).

**For act 3's agent.**
- Database `wombat_scenario_r1203` (state: the post-act2 dump). The app is **stopped**; start it with `start
  wombat_scenario_r1203 5186 smtp=keep` after `mail.py status` answers (23 mails). The sink is left running (pid 25836).
- Passwords: `<G>\replay-pw.env` holds WB_PW_ for KRUGER, MBATHA, SMIT, PATEL, ZULU, NAIDOO, BOTHA, KHUMALO,
  VANRENSBURG, MOKOENA, SITHOLE, MOLEFE, DLAMINI, NDLOVU, MAHLANGU, DUPLESSIS.
- Ids: panel 1 (Paed Annual Review Panel); trainee profiles Molefe 2, Dlamini 3, du Plessis 4, Mahlangu 5, Ndlovu 6;
  Zulu's assessor profile 1; EPA ids PAED-001 … 015 are 2 … 16. Act 1's ids hold.
- Khumalo is "Fatima" since 2.41. All Chrome profiles under `<G>\profiles` are stopped.

### Act 3 (played 2026-12-03, 16:26–16:59 SAST)

**D = 2026-12-03** (the same day). The app was started at 16:22 with `start wombat_scenario_r1203 5186 smtp=keep` (sink
at 23). The T420 replay's act-3 scripts were copied into `<G>\act-3` (paths, database, the sitting's start 16:26 SAST /
14:26 UTC in `outcome.sql`, `s3_55`, `s3_57`); `ch.sh` starts and stops each person's Chrome (`a3-<name>` profiles),
at most five at once. Steps in order, 3.17a last; 3.43 by the Note's stand-in four minutes after the open; the
`my-msf-reports--foreign` capture (3.50's Note) taken before the release.

**Played:** all 62 steps. Gap: none on 56 (six carry T429's December wording, as the Notes ask). 3.17a (T170): filed,
refused empty, signed off; one **runbook-wrong**, fixed `78f46bdc` (the sign-off reads "Signed off. 1 more waits for
you.": Dr Patel still holds 3.22's review; the act's refusals count five), and one **new-defect**, not fixed: the noun
reads "a Self-Assessment and learning plan" (`ActivityPageModel.LowerFirstWords` keeps a hyphenated word with an inner
capital). 3.18b holds; 3.19 (T425) holds: the hidden consultant is not stored, the Create row's `DroppedJson` holds Dr
Zulu's id and the history reads "Removed when hidden: Supervising consultant". **Harness** at 3.38: a rerun created a
second du Plessis draft (campaign 3); a SQL delete was refused, so it was withdrawn in the page too, and MSF Withdrawn
reads 2, 3.55's "Msf" 21. 3.43: harness (the stand-in, not the hour), as before.

**End.** Outcome queries: 24 activities in 13 groups; 8 progress rows; recorded 15, late 2; MSF Released 1, Withdrawn 2,
8 responses, 9 invitations / 0 addresses, 1 template, 1 reminder; failed since 14:26 UTC Create 2, Transition 3. Sink
**73**: act 3's seq 24–73 (requests, moves, 57 the reminder, 58–59 the nudges, 61–69 invitations, 70 the resent link,
71 the release, 72–73 the self-assessment's request and sign-off), each From Wombat, no Reply-To, img 0. The act's log
(`wombat_scenario_r1203.log`, from 16:22) names no cast address and holds no fail line. Dump
`recovery/scenario-r1203-post-act3.dump` (0.24 MB).

**For act 4's agent.**
- Database `wombat_scenario_r1203` (state: the post-act3 dump). The app is **stopped**; start it with `start
  wombat_scenario_r1203 5186 smtp=keep` after `mail.py status` answers (73 mails). The sink is left running (pid 25836).
- Ids: activities R1–R21 are 1–21 as the act's table (R2 2 declined, R3 3, R4 4, R5–R7 5–7, R8 8, R9 9 the open CBD,
  R10 10 the open review, R11 11, R12–R17 12–17, R18–R20 18–20, R21 21); MSF records 22 (PAED-010), 23 (PAED-012);
  self-assessment 24 (Signed off, period 2026-06-04 to 2026-12-02). MSF campaign 1 Released (Molefe); 2 and 3 Withdrawn
  (du Plessis). Zulu and Botha act as Committee member; Naidoo as Assessor.
- Chrome profiles `a3-*` under `<G>\profiles`, all stopped.

### Act 4 (played 2026-12-03, 17:08–17:20 SAST)

**D = 2026-12-03** (the same day; semester 2, so T430's six-months rule holds nothing back: every agenda held 15 EPAs,
Mahlangu's and Ndlovu's six months having ended 2026-07-14). The app was started at 17:07:57 with `start
wombat_scenario_r1203 5186 smtp=keep` (sink at 73). The T405 replay's act-4 scripts were copied into `<G>\act-4` (paths,
D, the snapshot item ids +1 for the self-assessment, the mail seqs); each script launches its own headless Chrome and
closes it, so no CDP profile was used. One harness slip: 4.49's first run pressed the label-covered Formative radio and
timed out before Create (nothing created); rerun by its label.

**Played:** all 50 steps (4.1 to 4.51; there is no 4.21). Gap: none on all 50; no fix was needed. T432 at 4.2: Mahlangu's
and Ndlovu's twelve S1 semester rows read "Not yet assessed" (grey) with the past-tense sentence, 18 Missed, By EPA
Missed 3 / Optional 2; T365 no longer shows (the S1 Agenda reads 008/009/013 "As opportunity allows"). T431 at 4.13
and 4.14: the panel page has two sections and "Its members can, even while its reviews are open."; the list has no
Decides for and no "Who decides each EPA". T170 at 4.16: the snapshot (10 items) opens on "The registrar's
self-assessment and learning plan", #24, "Mentor: Mohammed Patel · Signed off · …"; the other four snapshots read "None
is dated within this review's window." T429: no Period help line (4.1), no semester-2 note (4.6), no rule line over
the list (4.7), "3 more by 2026-12-31" (4.40). T370 now holds: every Present list names Naidoo before Botha. Act 3's
harness campaign 3 does not show in act 4 (no step counts campaigns or "Msf" rows).

**End.** Outcome queries all as their comments (frozen lines molefe 10 with the self-assessment). Sink **81**: seq 74–78
the ratifications (molefe, dlamini, duplessis, mahlangu, ndlovu), 79 the revocation (dlamini), 80 the appeal (zulu),
81 the remit (mahlangu); each From Wombat, no Reply-To, img 0, links agree. The act's log (`wombat_scenario_r1203.log`,
from 17:07:57) names no cast address and holds no fail line. Dump `recovery/scenario-r1203-post-act4.dump` (0.25 MB).
States retaken: `decisions-due--missed` (Mbatha, S1, after the act: the same rows), `panel-edit--open-reviews` (new),
`panels-list--member`, `review-detail--in-progress` (copies of 4.13-1, 4.14-1, 4.16-1).

**For act 5's agent.**
- Database `wombat_scenario_r1203` (state: the post-act4 dump). The app is **stopped**; start it with `start
  wombat_scenario_r1203 5186 smtp=keep` after `mail.py status` answers (81 mails). The sink is left running (pid 25836).
- Reviews: Molefe #1, Dlamini #2, du Plessis #3, Mahlangu #4 (Closed, remitted), Ndlovu #5, Ndlovu's formative #6.
  STARs: Molefe #1 PAED-001 5, #2 PAED-010 4 (expires 2026-12-23), #3 PAED-012 5; Dlamini #4 PAED-001 4, #5 PAED-002 3b
  (Revoked). Decisions 1–6 (6 supersedes 4); appeal 1 remitted.
- Kept for 5.14a: `<G>\keep\star-certificate-PAED-010-2-cd4f6aea.pdf` (and the PAED-001 and revoked PAED-002 ones).
- Zulu, Botha and Naidoo act as Committee member; van Rensburg is a CommitteeMember only.

### Act 5 (played 2026-12-03, 17:27–17:38 SAST)

**D = 2026-12-03** (the same day; so `D−2`, du Plessis's last day, is 2026-12-01, in December). The app was started at
17:27:32 with `start wombat_scenario_r1203 5186 smtp=keep` (sink at 81). The T405 replay's act-5 scripts were copied into
`<G>\act-5` (paths, D, `envPw` reading the last line, the mail seqs 82/83, the kept file names); each launches its own
headless Chrome and closes it. Two harness mends: radios and checkboxes covered by their labels pressed by the label
(`force`), and two small probes added (`r517.mjs`, the Add a role panel and the Admit link; `r522.mjs`, MSF reports' View).

**Played:** all 30 steps (5.1 to 5.29, with 5.14a). Gap: none on all 30; no fix was needed. T370 holds (Present names
Naidoo before Botha). T404 now holds at 5.22 (MSF reports opens for the graduate, with View). T382 holds at 5.28 (the
cancelled DOPS, stored on 2026-12-03, carries no note). T429: no December notice on My progress (5.15, 5.26), "3 more by
2026-12-31" in the PDF; the November exemption cannot show today, since `D` and `D−2` are both in December, so 5.20 and
5.28 read their period's target (the act's clock note). T170 in the PDF: Contents "4 Activities · 9, in 6 instruments"
and "6 Audit trail · 25 moves on the 9 activities" (25 printed: 18 + 4 + 3), both reviews' "Self-assessment:
Self-Assessment and Learning Plan (Paediatrics) #24 · Signed off · dated 2026-12-02 · Mentor: Mohammed Patel", and the
card "#24 · Signed off · encounter 2026-12-02"; T423: section 4's headings unchanged (every name unique); T425: no draft
row in the trail. The running portfolio is `portfolio-8d6e355f2c35.pdf` (11 pages, contents 2, 3, 3, 6, 10, 10), the
graduate's `portfolio-38538cbaac97.pdf` (11 pages, 2, 3, 4, 7, 10, 11). Act 3's harness campaign 3 shows nowhere in act 5.

**End.** Outcome queries all as their comments (Molefe f, 2026-12-03; du Plessis f, 2026-12-01; no roles; 15 STARs at
or above their minima; review 7 = 2, 4, 7, 4, 0 staged; exports 8d6e355f2c35 x3, 38538cbaac97 x1; after the last day
#25 completed, plus #8 and #10 without the state filter; no PAED-002 row for du Plessis). Sink **85**: seq 82 the
ratification (molefe, 5.6), 83 the graduation (molefe, 5.18), 84 the request (naidoo, 5.24), 85 the completion
(duplessis, 5.25); each From Wombat, no Reply-To, img 0, links agree. The act's log (`wombat_scenario_r1203.log`, from
17:27:32) names no cast address, holds no fail line and none of the act's free text. Dump
`recovery/scenario-r1203-post-act5.dump` (0.25 MB). Baseline: act-5 captures; states `my-progress--exit-met`,
`--completed`, `--withdrawn` retaken (T429); the PDF baseline's five files re-captured
(`design/flows/20-pdfs/replay-baseline.md` § 6), five left stale and named there.

**For act 6's agent.**
- Database `wombat_scenario_r1203` (state: the post-act5 dump). The app is **stopped**; start it with `start
  wombat_scenario_r1203 5186 smtp=keep` after `mail.py status` answers (85 mails). The sink is left running (pid 25836).
- Current trainees: Dlamini (profile 3), Mahlangu (5), Ndlovu (6). Ended: Molefe (profile 2, Completed 2026-12-03),
  du Plessis (profile 4, Withdrawn 2026-12-01); neither holds a role.
- Reviews: #7 Molefe's pre-graduation, Ratified, Graduate. STARs: Molefe #1, #3, #6–#18 active (15), #2 Superseded by
  #18; Dlamini #4 PAED-001 4, #5 PAED-002 3b Revoked.
- Activities: #25 du Plessis's Mini-CEX PAED-002 (encounter 2026-12-02, completed, credits nothing). The next new
  activity is #26.
- Kept: `<G>\keep\portfolio-8d6e355f2c35.pdf`, `portfolio-38538cbaac97.pdf`, and the three certificates.

### Act 6 (played 2026-12-03, 17:43–17:56 SAST)

**D = 2026-12-03** (the same day). The app was started at 17:43:06 with `start wombat_scenario_r1203 5186 smtp=keep`
(sink at 85). No earlier act-6 scripts survived, so `<G>\act-6` holds new ones (`sA`–`sK`, `item.mjs`, and act 5's
`h.mjs` with sign-in helpers for devadmin and Dr Kruger); each launches its own headless Chrome and closes it. Two
harness slips, nothing sent: 6.18's first run looked for a rung label by `for` (the rung is a radio named "4"), and
6.41's first run looked for My activities in the menu (a former trainee reaches it from the record's link).

**Played:** all 42 steps (6.1 to 6.41, with 6.14a), in order. Gap: none on 41. One **runbook-wrong**, fixed in the act's
commit: 6.14a's copy dialog offers 21 types (CPSA eleven, DEMO-C ten), not 20 with ten: T170's `self_assessment_cpsa`.
T170 elsewhere: Dr Kruger's list "23 activity types." (thirteen `*_cpsa`), "24" after his draft, Prof Mbatha's 26; the
draft is type **27** (one higher than the T420 replay's 26). T422 at 6.14a: Prof Mbatha's /admin/activity-types/27 reads
"Activity type unavailable", Activity types lit, no id. Flow 21's 6.14a: the copy dialog, the MSF type's words-only
editor (no Copy to a new type, Workflow and Credit read only), the scope radios, Neonatology in the Sub-speciality
select. T431: 6.26's and 6.30's item forms have no Decided by field. T429: "… by 2026-12-31" at 6.15, 6.24, 6.27; no
December notice. T357: KGK-001 marked in muted words, no badge (6.27, 6.35, 6.37). The pause (6.17–6.24) and the
rebuild (6.38: 15 re-read, 14 credited, 9 tallies, 0 stale, 15 re-stamped) as written.

**End.** Outcome queries all as their comments (activity 26 credited 1; 27 types, 13 `*_cpsa`; Molefe and du Plessis
hold no role). Sink **87**: seq 86 (6.16) patel, "Anele Dlamini asks you: Mini-CEX (Paediatrics) · PAED-012"; 87 (6.18)
dlamini, "Your Mini-CEX (Paediatrics) · PAED-012 moved to Completed"; each From Wombat, no Reply-To, img 0, links agree.
The act's logs (`wombat_scenario_r1203-20261203-180005.log`, from 17:43:06, and `wombat_scenario_r1203.log`, a read-only
restart at 18:00 to retake one state) name no cast address and hold no fail line or the act's free text. Dump
`recovery/scenario-r1203-post-act6.dump` (0.26 MB), taken at 17:57 before that restart. States: the act's paused-EPA,
local-item, adoption and move rows retaken; `activity-types-list--copy-dialog` (Prof Mbatha's, Step 1.32's state) was
overwritten by Dr Kruger's dialog and retaken as hers at 18:00 (22 types, three groups); its row and the two local-item
rows (T357, T170) reworded.

**For the appendix's agent.**
- Database `wombat_scenario_r1203` (state: the post-act6 dump). The app is **stopped**; start it with `start
  wombat_scenario_r1203 5186 smtp=keep` after `mail.py status` answers (87 mails). The sink is left running (pid 25836).
- Ids: College CNSA 3; scale CNSA 3; speciality Neurology 3; sub-specialities Adult Neurology 3, Neonatology 4;
  curricula Neonatology 1.0 3 (held back), 11.2 4 (open, KGK's active adoption 2); EPAs KGK-001 17, PAED-016 18,
  PAED-012 13 (active again), PAED-006 7; 11.2's PAED-011 item 28; Dlamini's Mini-CEX 26 (PAED-012, credited);
  `cpsa_case_presentation_log` 27 (draft, no version); `msf_cpsa` 22. Ndlovu (profile 6) is on 11.2; Dlamini (3, expected
  completion 2028-07-14) and Mahlangu (5) on 11.1, superseded. One rebuild run.

### Appendix (played 2026-12-03, 18:02–18:28 SAST; scratches to 18:40)

**D = 2026-12-03** (the same day). The app was started at 18:02:54 with `start wombat_scenario_r1203 5186 smtp=keep` (sink
at 87). The T405 replay's A.1 and A.7.12 scripts were copied into `<G>ct-A` (paths, D, ids); the rest are new (`s2a`
to `s8`, `m.mjs` for the phone measures); each launches its own headless Chrome and closes it. A dump
`recovery/scenario-r1203-pre-a515.dump` was taken after A.5.14 for the A.5.15 scratches.

**Played:** all 80 steps, in order (A.5.15 on `_s1`, A.5.15a and A.5.15b on `_s2`, both from `pre-a515`, port 5187, the
log sender). Gap: none on 77. Two **runbook-wrong** (T170), fixed in the appendix's commit: A.6.8 (Dr Patel's Recent
decisions are four, the self-assessment's sign-off among them) and A.7.13 (the snapshot's h3 "The registrar's
self-assessment and learning plan"). One **new-defect**, not fixed (A.8.2): after D61's re-admission, Dr du Plessis's
Home lists the ended programme's Mini-CEX #25 under Recent decisions ("Credits nothing"). A.7.7 (T431): Decision panels
is one table, no Who decides each EPA. A.7.9: the workflow drawing at 390 is the 296 px two-ends layout in a 308 px card
(this headless Chrome draws no scrollbar; the T420 replay's 293 px card drew the 222 px column), never scaled or
scrolled. A.7.14: every badge now read (Withdrawn 11.81, Ratified/Closed 11.23, the grey "As opportunity allows" 11.36);
no review is Scheduled, so no grey badge on Committee reviews. T429: "3 more by 2026-12-31", no December notice (A.5.3,
A.7.3). Harness, nothing lost: A.1.10's label-covered radio (rerun), A.4.2's early read (rerun), A.6.4's closed second
browser (Dr Patel reactivated and locked again, so a second lock mail, 102, and SetUserLockout 4 as the outcome counts),
A.7.1's keyboard typing dropped characters of the presenting problem (stored "A nimp for three days").

**End.** Outcome queries all match (recorded in the appendix's Outcome state). Sink **105**: 88 (A.1.3) dlamini approved,
89 (A.1.8) mahlangu rejected, 90 and 91 (A.1.8a) approved and complete, 92 (A.1.12) ndlovu erased, 93 and 94 the Demo
digests, 95 (A.2.6) smit's digest, 96 (A.2.7) khumalo request, 97 to 99 (A.2.8) the nudges (mahlangu, patel, khumalo),
100 (A.4.4) duplessis reset link, 101 and 102 (A.6.4) patel locked, 103 (A.7.1) patel request, 104 (A.7.2) dlamini
completed, 105 (A.8.1) duplessis admitted; each From Wombat, no Reply-To, img 0, links agree. The log
(`wombat_scenario_r1203.log`, from 18:02:54) names no cast address, holds no fail line and none of the appendix's free
text. Dump `recovery/scenario-r1203-post-actA.dump` (0.27 MB). The app is stopped.

**Scratch work** (port 5187, the log sender, `Wombat:BaseUrl` kept at 5186 by a scratchpad copy of the script; each
database dropped): `states/invitations-list--copy-failed.png` on `_s3` (post-actA; an invitation issued, its delivery
marked failed by SQL, Resend, Copy link with `writeText` stubbed to reject: "Could not copy. Select the link and copy it
yourself."); the five stale PDFs (§ 6 of `design/flows/20-pdfs/replay-baseline.md`: molefe-staff and the two PAED-010
certificates on `_s3`, du Plessis's withdrawn on `_s4` from `pre-a515`, since post-actA's export page offers only his new
programme; the summary is A.1.5's own); `states/review-detail--entrustment-only.png` on `_s5` (post-act4), the one
states row naming T422–T432 whose image predated today. `check_baseline_paths.py`: missing 0 (7 named but never taken).

**For the integrator.** `wombat_scenario_r1203` is as the appendix left it (post-actA); the sink is left running (pid
25836, 105 mails). No app and no Chrome of this replay is running. `pre-a515` is a scratch source only.
