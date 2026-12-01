# Handoff — wombat

Cap: 80 lines. The most recent session only; `harness.py trim` archives the rest into `log/`.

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

**After T405 ("cleanup and then proceed"):** worktrees, branches and `wombat_scenario_t405` removed. The four P2s:
T315, T329, T334 found done by flows 11, 03–17 and 17, closed with their evidence (DESIGN.md's stale T315 line fixed;
two New activity tests added, `811946cb`). **T341 built** (`27a1dfa2`): account outcomes in a one-time cookie, one
Opus implementer and one Sonnet review (no must; one should fixed); suites 940/4933/1253/52/5059/561.
- **Settled 2026-12-01:** T334's rule kept (system-managed types change only with a release; discard of a leftover
  draft allowed, F1); option 3, safe wording edits, proposed as T407.
- **For review:**
  the 13 runbook steps T341 changed await a replay; `ReminderActionTests` timed out once (passed on rerun).

**Draining the queue** (operator, 2026-12-01: "lets drain the queue and then publish"; scope: the fixes, not T019's six
features, nor the College/operator-gated T139, T146, T152, T153, T170, T171, T157; publish = push to GitHub). Step 1, a
read-only triage of the 50 others by four Sonnet agents (brief and results in this session's scratchpad `triage\`):
DONE / PARTLY / OPEN / OBSOLETE / GATED with sizes. Then close the DONE with evidence, build the rest in batches (one
implementer, one review each), then `git push`.
  - **Triage result:** 12 DONE and closed after a Sonnet check (T260 T264 T270 T299 T310 T314 T317 T318 T326 T327 T328
    T346); three not quite (T306 item 2, the profile page's training year; T308 item 5, its EPA-PROGRAMME § 3 row; T301
    item 3, a test) go in a small batch q9, T116 dropped (obsolete, D55), T359 GATED (the operator: may staff reassign a waiting request?), T106 kept
    (a holding file, like T019). Batches (brief `triage\implement-brief.md`), worktrees `C:\dev\Wombat-q<n>`:
    q1 T345 T347 T348 T349 T354; q2 T351 T352; q3 T280 T323 T324 T325 T338 T357 T360; q4 T337 T353 T242 T275 (running);
    q4 squashed `b8785b63` (T337, T353, T242 done; T275 blocked on the operator: dev to PG 18; T408, T409 proposed;
    q4's agent printed scenario-only cast passwords into its own tool output, nothing committed). q1 `8f2ad07d`, q2 `72f78172`, q3 `c044412f` squashed and closed
    (merged tree 947/4942/1253/57/5108/562; for review: T347's kept words, T352's heading inside summary);
    q9 `af894d17` (T306, T308 as D60, T301) and q5 `9a91b69f` (T286, T287, T115, T291; migration
    T286_UniqueNormalizedEmail; __Host- sign-in cookie, a deploy signs everyone out once) squashed and closed; T410
    proposed. **Running:** q6 (migrations) and q8 (T340, no migration). Left: q7. Original plan, one at a time: q5 T286 T287 T115 T291; q6 T179 T271 T272 T343 T344; q7 T114 T274 T277 T276; q8 T340.

## Session 2026-11-28 to 29 (Opus): T403, flow 19 (the emails), with T320: both done

Designed, built (squash `921a8c6c`), replayed against an SMTP sink (one regression fixed `cc4e35f9`), design system
re-synced as **version 58**, BRIEF § 11 lessons (`fbb926fc`). Pushed to `119a78b6`. Full record: that commit range's
`chore(execution)` commits and `design/flows/19-emails/`.
- **For review (still open):** T153's dead `5.22-4` citation; B2's line "Only a registrar in training can lodge an
  appeal."; N11, the no-STAR ratification mail's "You can lodge an appeal" for one who graduates first;
  `PasswordResetEmail` uncalled (T340's); T404 proposed.
- **Environment:** `wombat_scenario_t403` and the dumps `recovery/scenario-t403-post-act*` kept (flow 20's replay uses them).
