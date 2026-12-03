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

**Flow 21 built and replaying (2026-12-03):** squash `1bd18cf4`; replay "Acts 1-3 fresh + 3 checks" on `wombat_scenario_t420` (sink kept): act 1 `f7396ad0` (T424), act 2 `42adb9de`, act 3 `a2b0090a`, no flow 21 regression; T425 proposed (a hidden field's typed value is stored, by design; operator decides). Checks agent running: 6.14a, A.7.9, A.7.14, scratch state captures, dump post-actA. Then: design system v63, BRIEF § 11, close T420, STATE, push.

**Was next:** flow 21's build plan and lanes (§ 0 F2/F3, lanes A-D), reviews, render sweep, replay, design system re-sync
(v63); then T157 (the deploy).

## Session 2026-11-30 to 12-01 (Opus): T405, flow 20 (the PDFs), with T310: done

The operator said "Lets do flow 20"; every question was taken as recommended; "stop it safely" mid-sweep, then
"proceed" and "yes" (the replay). Twenty of twenty redesign flows are done.
- **Design:** canvas "Wombat 20" https://claude.ai/artifact/5ok5a6mEjktv1M683gBrFP; brief, rounds 1–3 and the build plan
  in `design/flows/20-pdfs/`. **Build:** § 0 and lanes A–D, the render sweep (eight faults fixed, `sweep.md`), lane W,
  two Sonnet reviews (no must), one fix pass (`build-review.md`); **squashed onto master `9eb68678`**, suites
  940/4933/1253/52/5021/548, 0 warnings.
- **Replay** (`replay-brief.md`; `wombat_scenario_t405` from `scenario-t403-post-act3`, a sink, D 2026-12-01): act 4
  49/50, act 5 26/30, A.1 and A.7.12 16/16; no flow 20 fault; 5.11's Expect corrected (`06fc8995`). PDF baseline
  re-captured (`replay-baseline.md`). **Design system version 62** (PDF group of four records; review 0 must).
  BRIEF § 11 "Flow 20", six lessons (`a2b1a517`). T406 (PDF/UA-1) proposed.
- **For review:** the PDF previews show `http://localhost:5186` in their footers (disclosed; the next document flow
  renders with production's address); lane D's JSON schema v3; the lanes' NEW words (`build-contracts.md` § 6);
  `PdfSpace.ColumnWhen` unused; CR-3 (two activity types sharing a name merge in the portfolio, pre-existing).
- **Environment:** cleaned 2026-12-01 ("cleanup"): the `t405*` worktrees and branches removed (all merged and squashed),
  `wombat_scenario_t405` dropped; the dumps `recovery/scenario-t405-post-act{4,5,A}` kept. Master ahead of origin.

**After T405:** "cleanup and then proceed": worktrees, branches and `wombat_scenario_t405` removed; the P2s closed
(T315, T329, T334 found done; T341 built `27a1dfa2`). T334's rule kept by the operator; T407 proposed.

**The queue drained** ("lets drain the queue and then publish"; scope: the fixes, not T019; publish = push). A read-only
triage (four Sonnet), then nine batches, each one Opus implementer in a worktree and one Sonnet review, squashed:
q4 `b8785b63`, q1 `8f2ad07d`, q2 `72f78172`, q3 `c044412f`, q9 `af894d17`, q5 `9a91b69f`, q8 `1c744c73`, q6
`f9f7c37b`, q7 `e802e599`. 44 tasks closed (21 found done by the flows), T116 dropped, T275 blocked (dev to PG 18).
Migrations: T286_UniqueNormalizedEmail, q6's three (xmin, the staged instrument, the MSF scale FK),
DropAuditSpecialityId. Final suites 958/4994/1266/58/5139/597, 0 warnings, no pending model changes.
- **For review (the operator's):** T359 decided yes (12-02); all proposals promoted (12-02); T347 and T352 accepted as built (12-02); was: T347 (nouns from the
  type name; a short-noun property would take the boards'); T352's heading inside summary; T340's choice that a reset
  clears a failed-password lockout, and that strangers can spend an address's three links an hour; the D59, D60 rows
  adopted on recommendation; the stuck erased activities kept out of every queue (T276).
- **For the deploy (T157):** `caddy validate` the new log filter (written from the docs, untested); the `__Host-`
  sign-in cookie signs everyone out once; five migrations. Safari will not sign in over http://localhost (Chrome does).
- **Proposed in the drain:** T408–T413. **Security note:** q4's agent printed scenario-only cast passwords into its
  own tool output (nothing committed); rotate them if wanted.
- **The next replay** records the Actuals of every step the drain changed (each Note says "predates T…").

**Next:** the operator's calls above, then T157.

## Session 2026-11-28 to 29 (Opus): T403, flow 19 (the emails), with T320: both done

Designed, built (squash `921a8c6c`), replayed against an SMTP sink (one regression fixed `cc4e35f9`), design system
re-synced as **version 58**, BRIEF § 11 lessons (`fbb926fc`). Pushed to `119a78b6`. Full record: that commit range's
`chore(execution)` commits and `design/flows/19-emails/`.
- **For review (still open):** T153's dead `5.22-4` citation; B2's line "Only a registrar in training can lodge an
  appeal."; N11, the no-STAR ratification mail's "You can lodge an appeal" for one who graduates first;
  `PasswordResetEmail` uncalled (T340's); T404 proposed.
- **Environment:** `wombat_scenario_t403` and the dumps `recovery/scenario-t403-post-act*` kept (flow 20's replay uses them).
