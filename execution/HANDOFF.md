# Handoff — wombat

Cap: 80 lines. The most recent session only; `harness.py trim` archives the rest into `log/`.

## Session 2026-12-02 (Opus): the second queue drain

The operator: T359 yes; T347, T352 accepted as built; T340's lockout clear kept and T414 filed; "promote all the
proposals"; "drain the queue again"; T388 institution wins; T374 admit an existing account (D61); T407 wording only;
T363 all four; T406 held back; drop the leaked test schemas. Triage (two Sonnet), then q10–q19, one Opus and one Sonnet
review each; squashed `7d690b79`, `81914646`, `03a5d6f4`, `dd648a95`, `3128c73c`, `d1285c82`, `edd4c2d4`, `f84a4909`,
`1206c409`, `d675ffd5`. 35 closed (T378, T384, T389, T393 found done). Migrations: T365_AgendaLineIsOpportunistic,
T359_ReminderPerAssessor. Final: 0 warnings; 975/5063/1294/58/5255/604. **Not pushed.**
- **For review (the operator's):** T411's mail wording, no mail on unlock, not listed on My data rights; T404 whether a
  graduate's menu shows MSF reports; T407 CollegeAdmin may edit words, name and description locked, a release discards
  a words draft; T374 the Admit link on every staff page, Trainee comes first; T377 a hand-removed role returns at SSO
  while the group grants it; T359 institutional admins and Administrators cannot reassign; T414 ten networks can send
  ten mails an hour; T411 one lock mail per lock cycle; adopted on recommendation: T386, T410.
- **For the deploy (T157):** two more migrations; forms open at the deploy are refused once (`__Host-Antiforgery`);
  `Email__SmtpHost` needed (lock mails). Possible follow-ups not filed: an admin's name change on an SSO account reverts.
- **T406 + T415 done (`b074155b`):** QuestPDF 2026.9.2 fixes the GC corruption (0 bad in 693 stressed renders); the no-GC
  workaround is gone; veraPDF 1.30.4 (C:\Users\Renier\tools\verapdf) passes all 11 PDFs on PDF/UA-1. Deploy: QuestPDF's
  native files were renamed. PDF baseline hashes stale.
- **Lesson:** parallel batches ran Integration at once on one dev DB: 2 h runs, 152 leaked `it_` schemas (dropped).
  Builders now skip Integration; it runs once on master (memory saved). `wombat_scenario_q19` left in PostgreSQL.
- **The next replay:** A.5.15a–b, A.8.1–2 new; many Expects carry "predates T…"; PDF and EPA-list screenshots stale.

**After:** T106 split and closed: item 1 done by T342, 5 into T019-c, T419 dropped (operator); T416-T418 built
(`acaf2d6a`, review must fixed): readers judge by the pin, typed form values (older rows retyped on their next move),
a Who fills in input. Suites 1030/5085/1314/58/5269/604.

**Then:** the College message (`knowledge/college-message-2026-12.md`, fifteen questions, ready to send); the T019 plan
adopted ("proceed", all five recommendations): T019-b..g dropped for T420 (flow 21) and T421 (F1, built `dd021f27`:
one show_if evaluator; equals on a multi-choice = includes, set = non-blank). Flow 21: brief and round 1 ask
(`4471f469`, answers `d109b1c8`), canvas "Wombat 21" https://claude.ai/artifact/EHjQK7VWHXYoqprGFwXj5d with the design
system, the mark and 32 references. Deploy (T157): also scan show_if operators (local DBs hold only not_equals).

**Flow 21 designed (T420):** round 1 (20 boards; pick: the hybrid on A, with C's Fill-with chips; `4fa0d235`),
round 2 (167; three Sonnet reviews; 73 findings merged, Q15-Q22 all as recommended; `1de98c56`, `01a15419`), round 3
(148, on page Round 3 of the same canvas; check `5f9dd696`: ready to build, 6 should residuals). Decisions in the
brief § 6 (T14 final-state moves refused, T18 duplicate names refused, T2 Scale/Likert compare, T13 "rule", Q14 values).
T422 and T423 proposed. Build notes: round-2-review.md § Build notes (the round 3 Spec lacks them; read the file).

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

**Next:** T157, the deploy (operator); the College follow-up (`knowledge/college-message-2026-12-followup.md`) to send.
