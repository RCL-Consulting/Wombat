# Handoff — wombat

Cap: 80 lines. The most recent session only; `harness.py trim` archives the rest into `log/`.

## Session 2026-11-30 to 12-01 (Opus): T405, flow 20 (the PDFs), designed and built; stopped for a restart

The operator asked "what is next", then "Lets do flow 20"; every question since was taken as recommended.
- **Design done:** canvas "Wombat 20" https://claude.ai/artifact/5ok5a6mEjktv1M683gBrFP (design system v58). Brief
  restated (`design/flows/20-pdfs.md`, Q1–Q9); rounds 1–3 in `design/flows/20-pdfs/` (round-1-assessment, round-2-review
  Q14–Q23 and T1–T27, round-3-ask, round-3-check: 123/132, no round 4). The task file's Notes hold every step.
- **Build plan** `design/flows/20-pdfs/build-plan.md` + `build-contracts.md` (P1: same bytes per host only; P2: replay from
  `scenario-t403-post-act3.dump`, acts 4, 5, A.1). W-011 honoured: fonts ship as files beside the app with OFL texts.
- **Branch `t405`** (worktree `C:\dev\Wombat-t405`, HEAD `6bf289ae`, clean): § 0 + lanes A–D merged; build 0 warnings;
  suites 940/4932/1245/52/5021/548. Notes: `build-s0-notes.md`, `build-lane-{a,b,c,d}-notes.md` (on `t405`).
- **Stopped mid-sweep** (operator: "stop it safely", restart pending). The render sweep agent was killed; its half-done
  edits are saved unreviewed and untested on branch **`t405-sweep-wip`** (`3dbcc5a5`): § 0's `SectionHeading`
  keep-with-first fix (an h2 alone at a page foot, lanes A and B), removal of lane A's `EnsureSpace(240/170)`, two new
  test files. No `sweep.md` was written.

**Resume here:**
1. ~~Drop the leftover scratch DB~~: done 2026-12-01 (it existed, 0 connections, dropped).
2. **Done 2026-12-01:** sweep on `t405` → `28a14cde` (`sweep.md`; 8 faults fixed; suites 940/4932/1252/52/5021/548);
   `t405-sweep-wip` deleted. Lane W done (`4650ce5d`), merged into `t405` (`a3de7ef6`). Reviews (no must) and the fix pass
   done; **squashed onto master `9eb68678`** (suites 940/4933/1253/52/5021/548). T406 proposed (PDF/UA-1).
   **Step 6 replay running** (operator: "yes"): brief `design/flows/20-pdfs/replay-brief.md` (`74b25b72`); app :5186
   on `wombat_scenario_t405` (from `scenario-t403-post-act3`), `smtp=keep`; sink and prompts in this session's
   scratchpad `g405` (`make_prompts.py`). Acts 4 → 5 → A (A.1, A.7.12), one Opus each; then a Sonnet baseline.
   Acts done, no regression-t405 (task notes); app and sink stopped. **Baseline agent running** (Sonnet,
   `g405g405/baseline.txt`; writes `design/flows/20-pdfs/replay-baseline.md`). Then steps 7, 8.
   Was: rerun the render sweep (build-plan § 5 "The render sweep") on `t405` with one Opus agent, also: the SectionHeading
   fix (may reuse `t405-sweep-wip`'s diff after reading it), the contents' forward page numbers (lane B), and Verify of a
   real recorded summary row (R3-V03; lane C tested seeded rows only). Then delete `t405-sweep-wip`.
3. Then lane W (runbook, § 5), two Sonnet reviews, one fix pass, squash onto master; step 6 replay (P2), step 7 design
   system re-sync, step 8 BRIEF § 11; T405 done.
- **For review:** Verify's alerts 16 px apart (no lane edits `app.css`); DESIGN.md's Verify section stale; `.export-note`
  unused; lane D's JSON schema v3; lanes' words no board draws (each lane's notes § 4).
- **Environment:** worktrees `C:\dev\Wombat-t405{,-a,-b,-c,-d}` (lane ones removable after the squash). Master ~32 commits
  ahead of origin, not pushed; the `t405*` branches are local only.

## Session 2026-11-28 to 29 (Opus): T403, flow 19 (the emails), with T320: both done

Designed, built (squash `921a8c6c`), replayed against an SMTP sink (one regression fixed `cc4e35f9`), design system
re-synced as **version 58**, BRIEF § 11 lessons (`fbb926fc`). Pushed to `119a78b6`. Full record: that commit range's
`chore(execution)` commits and `design/flows/19-emails/`.
- **For review (still open):** T153's dead `5.22-4` citation; B2's line "Only a registrar in training can lodge an
  appeal."; N11, the no-STAR ratification mail's "You can lodge an appeal" for one who graduates first;
  `PasswordResetEmail` uncalled (T340's); T404 proposed.
- **Environment:** `wombat_scenario_t403` and the dumps `recovery/scenario-t403-post-act*` kept (flow 20's replay uses them).
