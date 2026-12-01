---
id: T405
title: Flow 20, Wombat's PDFs, has not been through the redesign loop
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-11-30
started: 2026-11-30
completed: 2026-12-01
---

# T405 — Flow 20, Wombat's PDFs, has not been through the redesign loop

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Medium. Flow 20 is the twentieth and last flow of the restructure (W-008, BRIEF § 8): the three
documents that leave Wombat, read by a stranger with no account. A portfolio or certificate that misstates what a
registrar is entrusted with, or that a verifier cannot check, is the product's record failing outside the product.
**Surfaced:** 2026-11-30, after T403 (flow 19) closed; the operator said "Lets do flow 20".
**Model:** Opus. Design rounds, a review, a build and an acceptance replay, as T335–T403 needed.

## Symptom

The portfolio (`Infrastructure/Reporting/PortfolioPdfService.cs` and its section components), the STAR certificate
(`EntrustmentCertificatePdfService.cs`) and the data-export summary (`DataRights/AccessReportBuilder.cs`) predate the
design system: QuestPDF's Material palette and Lato, a cover block repeated on every page, a footer a verifier cannot
use, untagged PDFs. Brief: `design/flows/20-pdfs.md`, written 2026-09-27 before flows 01–19, so it must be restated
against what is there now (T312 and T313 are done; T310, T324 and T325 are queued and touch what the PDFs print).

## Root cause

Not a defect with one cause: the documents predate the design system and the brief's requirements.

## What to build

Run the loop as flow 19 ran it (T403; `design/flows/19-emails/`; BRIEF § 11):
1. **Restate the brief** in flow 19's layout, from read-only audits of the code and the baseline, including what
   T312, T313, T387 (flow 14), T379 (flow 13) and flows 01–19 already changed; put T310 and the PDF halves of T324 and
   T325 to the operator as questions (fold in or not); run `check_flow_completeness.py` and `check_verbatim_steps.py`.
   Re-capture `design/baseline/pdf/` where it is stale.
2. **Stage** (`stage_upload.ps1 -Flow 20`); one paste file for the ask.
3. **A new canvas** ("Wombat 20") on the Wombat design system (version 58), with `tokens.css` written by hand, the
   mark **and the baseline** copied in before round 1 (flow 19's lesson).
4. **Rounds:** wireframes of the portfolio's frame and the certificate first (the brief's Mode), then fidelity per
   section and per certificate state; pick; a review; the operator's decisions; one correction round; check it item
   by item.
5. **Build** in the QuestPDF components, review sized to the change, one fix pass, squash.
6. **Replay** the runbook's PDF steps (at least the brief's § Acceptance), re-capture `design/baseline/pdf/`.
7. **Re-sync the design system** (a PDF family) and republish.
8. **Lessons** into BRIEF § 11, only what is new.

## Verification

- [x] The brief is restated, and `check_flow_completeness.py` exits 0 — its commit. `daccbff5`, `ef796173`; exit 0
  again after the replay (`370d0488`, 333 steps, none missing; verbatim 446/0).
- [x] The canvas is created, with `tokens.css`, the mark and the baseline copied in before round 1 — its link.
  https://claude.ai/artifact/5ok5a6mEjktv1M683gBrFP (baseline at `project/ref/baseline/`, version 3, before the ask).
- [x] A chosen design with its states, reviewed, and the decisions recorded — `design/flows/20-pdfs/`: A's portfolio
  with B's certificate (S10); `round-1-assessment.md`, `round-2-review`, `round-3-check` (123/132); Q1–Q23, T1–T27, P1,
  P2 taken as recommended.
- [x] Built, all six suites green — the squash commit and counts. `9eb68678`: 940/4933/1253/52/5021/548, 0 warnings;
  `sweep.md`, `build-review.md` (no must).
- [x] The PDF steps replay with no regression, and `design/baseline/pdf/` is re-captured — the Actual lines. Acts 4
  (`36aa84ff`), 5 (`4d03a313`, 5.11's Expect `06fc8995`), A.1 and A.7.12 (`370d0488`): no regression-t405; baseline
  `2d0dd1d9` (`replay-baseline.md`, missing 0).
- [x] The design system is re-synced and republished — its version number. **Version 62** (1796124042-b386):
  `49fc4ba1`, `5af18b5a`, review `7e659623` (0 must), `1ab02329`. Lessons: BRIEF § 11 "Flow 20" (`a2b1a517`).

## Related

T403 (flow 19), T387 (flow 14), T379 (flow 13), T310, T312, T313, T324, T325, T287; BRIEF § 4, § 6–8, § 11.

## Notes

- **2026-11-30.** Filed and started on the operator's word ("Lets do flow 20"). Master level with origin.
- **2026-11-30, steps 3–4 (ahead of step 1, as T400 and T403).** Canvas "Wombat 20":
  https://claude.ai/artifact/5ok5a6mEjktv1M683gBrFP, from the Design type, empty boards; design system v58
  (1795951673-927c) installed: `tokens.json`, `components/bundle.css` and the three fonts copied from the system,
  `tokens.css` by hand (app.css's `:root`, 54 properties, unchanged since v55; `--shadow-raised` resolved). The mark
  copied in as `/_blob/f29388da8410255fcfce6e7446d7e799`. Canvas scratch: this session's scratchpad `c20`. The
  baseline goes in at `project/ref/baseline/` once step 1 has re-captured it, before the ask is sent (flow 19's
  lesson). Steps 1–2 with one Opus agent.
- **2026-11-30, steps 1–2** (one Opus agent, `daccbff5`, `ef796173`): brief restated in flow 19's layout (14 steps;
  code at `edb81722`; values from the T403 replay); `round-1-ask.txt` 467 lines, 8 PENDING OPERATOR; completeness,
  verbatim (445/0) and baseline paths exit 0; 39 staged. Baseline re-rendered from `wombat_scenario_t403`, read-only,
  by a throwaway test (8 PDFs, 28 pages; new: Du Plessis withdrawn, PAED-010 active). Not traced: the render differs
  from the replay's two recorded Molefe files. QuestPDF 2026.2.4: PDF/UA-1 writes a random id per render (breaks
  same-bytes); `Language` alone is reproducible. The 39 staged files published into the canvas at
  `project/ref/baseline/` (version 3), read first. **Waiting:** Q5–Q8 before round 1; Q1–Q4, Q9 before the build.
- **2026-11-30, Q1–Q9 taken as recommended** ("ok"): Q1 T310 folded in (the issuing panel's institution); Q2 the
  audit trail's "By" column; Q3 T325's PDF half (SAST times, ISO dates in labels, the long date in sentences); Q4
  `en-ZA` and a title, no PDF/UA-1 yet (a task to propose); Q5 Source Sans 3 and Fraunces embedded, Lato goes; Q6 the
  institution heads, the College owns the EPAs and scale, Wombat small in the footer, no logo; Q7 the footer's verify
  line, no export code; Q8 certificates and the summary verify too, a failed summary logged; Q9 the build's scope as
  § 6 lists it. The ask states them as settled; checks exit 0. Next: the operator sends `round-1-ask.txt` in "Wombat 20".
- **2026-11-30, round 1** (19 boards: A title page + slim header, B record sheet, C margin rail; "done") saved to
  `design/flows/20-pdfs/round-1/`, assessed (one Opus agent, `1aba9fd5`, `round-1-assessment.md`): pick A's portfolio
  with B's certificate (S10); M1 the level labels invented (v11.1's are "5", "4", "3b"), M2 a recorded Active
  certificate still verifies once superseded or revoked, M3 "same file until the record changes" is false (render
  `cf3faf0c` vs the replay's `38b005f2`, data unchanged), M4 the evidence's "as of" is the activity's last change;
  14 shoulds, 7 nits; Q10–Q13; the board's six answered (`Wombat:BaseUrl`; no signature held: "Ratified … by Thandi
  Zulu (chair)"; the replay's movers). Round 2 ~50 boards. **Waiting:** the pick, Q10–Q13.
- **2026-11-30, the pick and Q10–Q13 taken as recommended** ("yes"): A's portfolio with B's certificate (S10); Q10 the
  level label as stored with a key of the scale's descriptions; Q11 Verify states a certificate's current status;
  Q12 "Verify portfolio export" kept, its subtitle changed (PROPOSED); Q13 greyscale boards once per element. The
  board's six as the assessment answers them. Round 2's ask: one Opus agent.
- **2026-11-30, round 2's ask** (one Opus agent, `cb07f178`; `round-2-ask.txt`, 870 lines): 54 boards (Spec 3, Steps 1,
  Molefe P01–P11, Dlamini summary D01–D04, Du Plessis U01–U03, Mahlangu's appeal M01–M02, edges X01–X09, certificates
  C01–C07, Verify V01–V04 PROPOSED, greyscale G01–G10); PROPOSED T1–T27; a note that no certificate has an appeal
  state (an appeal changes no STAR, read from `ResolveAppeal.cs`, not run). Not verified: X01's filtered counts, the pt
  ladder; download counts bracketed. Waiting: the operator sends it in "Wombat 20".
- **2026-11-30, round 2** (58 boards on the canvas's "Round 2" page; "done"; `f7f3670d`) reviewed by three Sonnet
  agents (code 1/14/14/3, cast 5/17/12/5, ds 1/6/9/3), merged `076821a4` (`round-2-review.md`): M1–M6, Q14–Q23,
  T1–T27 verdict (13 accepted, 14 changed). Round 1's M3 traced: Molefe completed at 08:07:29, after 5.9–5.12, so the
  render differs because the record changed; same-bytes holds. **Waiting:** Q14–Q23 and T1–T27.
- **2026-12-01, Q14–Q23 and the T1–T27 verdict taken as recommended** ("yes"), recorded in `round-2-review.md`.
  Round 3's ask: one Opus agent.
- **2026-12-01, round 3's ask** (one Opus agent, `3a73198f`; `round-3-ask.txt`, 674 lines): on "Wombat 20" page "Round 3";
  54 redrawn (Q14/Q15 touch every footer and rule), 3 new (X05b, X07d, G11; P12 if needed), ~8 Spec/Steps/check; canvas
  ~142 boards. 10 PROPOSED (A1, A2, A3, A9, dsS1, dsS2, dsS3b, cdN9, dsN2, dsN8); declined csS3's date, csS13, csN2, dsN4,
  dsN6. Source Code Pro not on the canvas: fallback mono unless copied in. Checks exit 0. Waiting: the operator draws it.
- **2026-12-01, round 3 drawn** ("done"; 64 boards on "Round 3", canvas 141; saved `5183837c`). No R3-P12; Source Code
  Pro drawn in a fallback mono. Item-by-item check: one Sonnet (running).
- **2026-12-01, round 3 checked** (one Sonnet, `7256a1ce`, `round-3-check.md`): 132 rows, done 123, partly 8, not done 1
  (cdN13, T078 nowhere); regressions 4, all in notes, Spec or Steps boards (no printed word changed). Partly: M5 and csS7/csS8
  (Steps A.1.5, hh:mm, the new 5.14 step), chips missing on X07c, G06–G11. Recommend no round 4: carry them into the build.
- **2026-12-01, no round 4** ("yes"): the check's gaps go into the build. Build plan: one Opus agent (running).
- **2026-12-01, build plan** (one Opus agent, `20544efb`; `build-plan.md` 491 lines, `build-contracts.md`): § 0 (spike,
  fonts, theme, frame, STAR words to Application, migration `T405_ProducedDocumentKind`), lanes A (sections 1, 2, 5), B (3, 4,
  6), C (certificate, T310, Verify), D (summary), W; two Sonnet reviews, one fix: nine agents. Every check gap placed (§ 3).
  **Waiting:** P1 (cross-host bytes may differ) and P2 (replay from post-act3 dump, four agents).
- **2026-12-01, P1 and P2 taken as recommended** ("yes", `d57e4c00`). § 0: one Opus agent in worktree `../Wombat-t405`,
  branch `t405` (running).
- **2026-12-01, § 0 done** on `t405` (`7803db22`, `238dda0a`; `build-s0-notes.md`): spike passes (one hash per host:
  Windows `22897a19…`, Linux `0dd47052…`, P1 allows); EnsureSpace in a table fails, the trail's end box is a kept-whole
  last row (D1); Fraunces's WONK cmap fixed; migration `20261201064847_T405_ProducedDocumentKind`; suites
  940/4917/1131/52/5016/548, 0 warnings; D1–D10. Mark and status boxes at 300 dpi looked at: fine. **Waiting:** fonts
  embedded in the DLL against W-011 (served files, never compiled in).
- **2026-12-01, W-011 honoured** ("yes"): fonts ship as files beside the app with their OFL texts, loaded at startup;
  done first in lane C. Lanes A–D started (four Opus agents, worktrees `t405-a`…`t405-d` from `t405`).
- **2026-12-01, lanes D, A, C merged** into `t405` (D `1185545d`→`4025e051`; A `d392174d`→`bfc1b605`; C fonts `d5205023`,
  `6a106418`→`0c244067`, one test conflict resolved): fonts now files in `Reporting/Fonts` with OFL texts, publish carries
  them, missing file stops startup. Build 0 warnings; Infrastructure 1218 on the merge. Lane B running.
- **2026-12-01, lane B merged** (`8bcdeadf`→`6bf289ae`): all four lanes in `t405`; suites 940/4932/1245/52/5021/548, 0
  warnings. Render sweep with one Opus agent (running), with § 0's SectionHeading fix and Verify of a real summary row.
- **2026-12-01, stopped for a restart** (operator: "stop it safely"). The render sweep agent was killed mid-way; its
  unreviewed, untested edits saved on `t405-sweep-wip` (`3dbcc5a5`); `t405` left clean at `6bf289ae`. The scratch DB
  `wombat_scenario_t405_sweep` may exist (not checked). Resume per HANDOFF's "Resume here".
- **2026-12-01, the render sweep** (one Opus agent, rerun after the restart; `t405` `6bf289ae`→`28a14cde`; `sweep.md`):
  eight faults fixed in four commits: the h2 kept with its first content (the wip diff read and render-verified,
  `5ae79de6`), the frame's "Curriculum (11.1)" and "(CPSA)" (`e2a0134b`), table rows kept whole (`PdfParts.KeptRow`,
  `76090447`), certificates naming the trainee's own curriculum, not 11.2 (`00152fc0`). The contents' forward page
  numbers are correct, with no fix needed. R3-V03 passes on a real recorded row. Deterministic: one SHA-256 per document.
  Pages: Molefe 11, the summary 9 and a certificate 1, as drawn; du Plessis 6 against 5 drawn (the trail's end block
  needs 211 pt, and 198 pt are left), listed, not forced. Suites 940/4932/1252/52/5021/548, 0 warnings. Scratch DB dropped,
  `t405-sweep-wip` deleted. Next: lane W.
- **2026-12-01, lane W, the reviews, the fix pass and the squash.** Lane W (one Opus agent, `4650ce5d`): the runbook's PDF
  steps as built, 5.14a new; the checks exit 0 (446 steps); 49 scenario tests green. Two Sonnet reviews of merged `t405`
  found no must. The code review passed its 13 checks; the pages review found one should (5.11's Expect lacked section
  1's leads and second key), and four nits came between them. One Opus fix pass (`e6499b5c`..`901db378`) fixed the five
  it took; the rest were left as `build-review.md` records. DESIGN.md's banner lists flow 20. T406 (PDF/UA-1, Q4) is
  proposed. **Squashed onto master as `9eb68678`; suites 940/4933/1253/52/5021/548, 0 warnings.** Next: step 6, the
  replay at P2's size (four agents), on the operator's word.
- **2026-12-01, step 6 replay** (operator: "yes"; P2's size; brief `replay-brief.md` `74b25b72`; `wombat_scenario_t405`
  from `scenario-t403-post-act3`, app :5186 on a sink, D 2026-12-01). Act 4 49/50 (T365 known), 8 mails (`36aa84ff`).
  Act 5 26/30 (T370 ×2, T404 known; 5.11 runbook-wrong, the December form, Expect corrected `06fc8995`), 4 mails, 5.9 =
  5.10 = 5.12 one SHA-256, 11 pages each, 5.14a "Certificate verified." with the superseded warning and no name
  (`4d03a313`). A.1 + A.7.12 16/16, 5 mails, the summary 8 pages (no act 6: 4 activities), verified with no name
  (`370d0488`). **No regression-t405.** Dumps `scenario-t405-post-act{4,5,A}`; app and sink stopped. Cast passwords
  carried over from g403 (two stale values corrected by act 5). Baseline re-capture: one Sonnet agent.
- **2026-12-01, step 6 done.** Baseline re-captured (one Sonnet agent, `2d0dd1d9`, `replay-baseline.md`): 10 PDFs, no
  defect, `check_baseline_paths.py` missing 0; differences are D, BaseUrl, act 6 not played (PAED-006's title, the
  summary 8 pages, not the sweep's 9), and the known items. Step 7 started: one Opus re-sync, then a Sonnet review.
- **2026-12-01, step 7 and 8 done.** Re-sync (one Opus agent): a PDF group (PdfFrame, PortfolioSections,
  StarCertificate, DataExportSummary) with the build's own pages, five records revised, the bundle re-copied; live
  system matched HEAD but for line endings. Sonnet review 0 must, 2 should (S2, the previews' localhost footer,
  accepted as disclosed), 9 nits; fixed `7e659623`; published as versions 60–62. BRIEF § 11 "Flow 20", six lessons.
  T405 done. Left for the operator: the worktrees `C:\dev\Wombat-t405{,-a,-b,-c,-d,-w}` and their local branches.
