# Handoff — wombat

Cap: 80 lines. The most recent session only; `harness.py trim` archives the rest into `log/`.

## Session 2026-12-03 (Opus): flow 21, three drains, the College's answers, T275, the full replay

The 2 December part (the second drain, T106, the College message, flow 21's design) is in `log/_handoff_history.md`.

**Flow 21 done (T420, 2026-12-03):** squash `1bd18cf4`; replay "Acts 1-3 fresh + 3 checks" on `wombat_scenario_t420`
(kept, with the sink and dumps post-act1..3, post-actA): acts `f7396ad0`, `42adb9de`, `a2b0090a`, checks `6b5bd8b8`;
no flow 21 fault. Design system **version 67** (planned 63; the type's releases moved the count): records `5a08c5dd`,
index `a3363b8f`; T338's 13 redrawn icons re-uploaded. DESIGN.md's condition read brought to the code (`75116a7c`).
BRIEF § 11 lessons `a2120eee`. Worktrees t420* and scratch DBs removed.
- **Third drain (operator: "empty the queue", 2026-12-03):** six proposals promoted (T425 decided: drop a hidden
  field's value at every save, then "drop, but record it"); q20–q23, one Opus each, Sonnet reviews (T425 three), squashed:
  T422 `e18177fb` (one role-aware list rule: a CollegeAdmin's institution claim no longer reads that institution's
  types), T424/T426/T427 `b3c7965b`, T423 `36682d73`, T425 `e773d975` (migration T425_TransitionDroppedJson; a
  `#save-draft` history row; the audit names fields only). Integration 604 once on master. T428 proposed.
- **For review (the operator's):** T423's ", set by ‹owner›" headings and "(i of n)"; T425's refusal words
  (build-contracts § 6) and the S1–S3 notes (erasure leaves free text; access report omits DroppedJson; a nominated
  field no `field:` rule names can still be hidden); 3.19 not yet replayed live. Harness: `task propose` drops `--why`.
- **Then T428** (operator: "promote T428 and do it"): `9ecb2b76`, migration T428_EvidenceActivityTypeId; a clashing
  evidence line's label names its owner. Suites 1176/5169/1348/58/5623/604.
- **T275 done:** dev moved to PostgreSQL 18.3 (port 5433): the operator reset the 18 cluster's postgres password and made
  `wombat`; `wombat_t002_verify` restored there (counts match), user secret's port 5432 → 5433, Integration 604/604 on 18.
  16 left running (ClinicAssist; the old wombat copy and replay DBs stay there). Production's version not read (SSH
  refused here): the operator runs `deploy/verify/drift-check.sh`.
- **For the deploy (T157):** two more migrations (T425, T428).

- **The College answered (2026-12-03, pasted):** recorded in EPA-PROGRAMME § 3F. Operator decided: semester 2 and the
  year end 31 December (T429); six full months before a committee sitting (T430); neonatal routing removed, one CCC
  (T431); T170's mentor is a consultant the registrar names. MSF stays off the trajectory (our advice, in the follow-up).
  Follow-up `knowledge/college-message-2026-12-followup.md`: seven points (Q1 date, finishing, length, audit, form,
  other-institution assessors, appeal window). The old wombat DBs on PG 16 dropped (26; ClinicAssist kept).

- **The College's answers built (operator: "proceed with tasks that are now unblocked"):** q25-q28, one Opus each,
  Sonnet reviews (two for T429 and T170), squashed: T429 `28ed134b` (31 December end; a November finish is now exempt),
  T430 `200f1de4` (six months before a sitting; stored on the review), T170 `81b4cfd9` (self_assessment_cpsa, mentor
  sign-off, committee slot, PDF row; runbook step 3.17a not yet played), T431 `74b61827` (decision bodies dropped).
  Integration found T170's and T430's test pins (`b6ad3f3e`): 595/595 on PG 18. Then T432 `d276babb` (operator: "T432"): Decisions due reads a
  pre-six-months window as Not yet assessed, for good (integrator's reading of Q4; review wanted it to lapse); 595/595.
- **For the deploy (T157):** now also migrations T430_ReviewAssessedBeforeSixMonths, T431_OneCommitteeDecidesEveryEpa.
- **For the next replay:** acts 4-6 and the appendix (flow 21 played 1-3 only); 3.17a and 4.16's slot; act counts shifted by T170's seed; T431's rewritten steps; PDF baseline
  predates T429; activity-type ids shift by one from msf_cpsa.

- **Full replay (operator: "run the full replay"):** acts 1–6 and the appendix on `wombat_scenario_r1203` (PG 18, kept,
  with its sink and dumps), one Opus per act: 342 steps, no regression; runbook counts fixed; T433–T436 proposed. Tools
  now use PG 18's client (`4e84d943`). Result: `design/replays/2026-12-03-full/brief.md` § Result.

- **T157 done (2026-12-04): production runs master.** Deployed from here, operator approving. Dump
  `/var/backups/wombat/pre-T157-20261204-0518.dump`; Caddyfile installed (old kept `.pre-T157`), token redaction seen;
  95 migrations to T431, 23 types, PAED-001..015, six-level v11.1 scale, 0 warnings; smoke and cookie checks pass
  (`smoke-test.sh` now asks `/account/profile`). The admin's password was set on the box from the env's
  `Wombat__SeedAdminPassword` (no audit row). **Mail on production is down:** the mail host rs62.cphost.co.za drops all
  traffic from 172.236.8.144 (after failed SMTP logins on a stale password, now fixed); ticket with the host; T437 proposed.

- **The College answered the follow-up (2026-12-04, pasted):** § 3F's second table. Review dates are each university's,
  six-monthly (T438 proposed); 4 years plus leave (T139 notes; needs leave recording); audit on EPA 10 (T439 proposed);
  the self-assessment form is in the logbook, attachment not received; other-institution assessors stay out (T152:
  operator's drop or keep); D36 closed (MSF evidence only). Linode firewall `wombat` attached (deploy/README).

- **Drain (operator: "do them all", 2026-12-04):** q29–q32, Opus builds, Sonnet reviews (two rounds for T436, T139),
  cherry-picked: T439 `07181a14` (audit on PAED-010; migration T439_ClinicalAuditOnPaed010); T433 `effffeb5` (a menu item
  on its own page redraws it: `MainLayout` keys the page); T434 `6f7d2d76` (noun lowers hyphenated words); T435
  `e8b6eaae`+`785ef18f`; T436 `67010799`+`646ce511` (an ended record names EPAs as it ended, everywhere); T139
  `68be964f`..`686b6b36` (completion = start + 48 months − 1 day + leave; `TraineeLeaves`; `WindowMonths` dropped;
  erasure, export v5, hold, 730-day cap); T438 + `664c1c59` (institution's semester-1 review date; Decisions due).
  Integration found test pins (`a3959946`, `19c69b51`) and T438's NULL-passing check (fixed in place). Suites
  1274/5196/1375/60/5649/603. **For the deploy:** migrations T439, T139 (destructive: drops `WindowMonths`, rewrites every
  completion), T438. **For review (Proposed):** T139 leave pushes completion only, 730-day cap, admins record leave;
  T438 semesters fixed, the date moves the sitting, April–September, Missed on the review day; T436 certificate frozen
  and a re-admitted trainee's old record reads live; T433 a half-filled form resets on its own menu item. T440 proposed.

- **The drain deployed (operator, 2026-12-04 10:17):** `5237bd69`; dump `/var/backups/wombat/pre-drain-20261204-1016.dump`;
  migrations T439, T139, T438 applied (no trainee profiles on production, so T139 rewrote nothing); PAED-010 lists
  `clinical_audit`; 23 types unchanged; health, smoke (12/12) and cookie checks pass. Mail still blocked (465/587/25 silent).

**Next:** T437 when the host replies (test 465 from the box, then a reset); the logbook for T170's form; T152 drop or
keep; a replay of 2.30 (leave), A.8.2 and act 6's retitle against these changes.
