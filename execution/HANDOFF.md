# Handoff — wombat

Cap: 80 lines. The most recent session only; `harness.py trim` archives the rest into `log/`.

## Session 2026-11-28 (Opus): T320 with flow 19 (T403) started; canvas made, the brief being restated

The operator asked "what is next?", then "do T320 together with flow 19".
- **Filed T403** (flow 19, emails) and started it with T320; T320's mail is designed in flow 19's rounds and built in
  its build. Master was level with origin.
- **Steps 3–4 done:** canvas "Wombat 19" https://claude.ai/artifact/QaSXYw3YpDBnJSvFn1XRub, design system v55, `tokens.css`
  by hand (scratchpad `c19`), the mark `/_blob/6cba61edbc803b05a36f87f3e67aadc3`.
- **Steps 1–2 done** (one Opus agent, `34d22463`; the mark and BRIEF § 8's row, `b2477f6b`): brief restated, 19
  templates, 37 steps; checks clean; mail baseline re-rendered; 44 captures staged; `design/flows/19-emails/round-1-ask.txt`.
- **Q1–Q6 taken as recommended** ("yes, push"); Q6 is **D58** (T320's recipients from the pinned workflow). The ask
  states them as settled.
- **Round 1 drawn** (A Letter, B Card, C Band; `66a17cf1`), without the baseline: it was never put in the canvas (flow 18
  did so at step 2). Now published into the canvas (version 7). Assessed (`4ad30318`): pick A with C's copy box and facts lines; M1–M4; Q14–Q15.
- **Pick A (with C's copy box and facts lines), Q8–Q10, Q13–Q15 taken as recommended** ("yes"). Round 2's ask
  written (`4f7bf24c`, ~133 boards, T1–T19 PROPOSED).
- **Round 2 drawn** ("done"; 135 boards; `4a432879`) and reviewed by three Sonnet agents (code, cast, ds), merged in
  `design/flows/19-emails/round-2-review.md`: M1–M2 (the reminder sender's role; a draft's date and EPA), S1–S19, Q16–Q20.
- **Q16–Q20 and T1–T19 taken as recommended** ("yes"); Q16 and Q17 refine D58 (EPA-PROGRAMME § 3). Round 3's canvas
  "Wombat 19 · Round 3" https://claude.ai/artifact/WhfADqi49cHd1r4xSUfBQb (v55, round 2 as `project/r2/*.ref.html`, the
  baseline, the mark `/_blob/48e51db9c80faa9cd1c2ab685384bf03`); round 3's ask written (`77005a88`, 641 lines, ~134 boards, 7 PROPOSED).
- **For review:** T404 proposed (the MSF report pages refuse a graduate; "file it").
- **Round 3 drawn** ("done"; 135 boards, `8452e64b`) and checked item by item (one Sonnet, `a63d2826`,
  `round-3-check.md`): 66 rows, done 63, partly 3 (K12/C9 the one- and two-list sentences missing from Spec § 13; A9
  twelve Steps rows cite R2 ids), not done 0; no regression; pixel figures not rendered.
- **"Yes to both":** no round 4 (K12/C9, A9 and the nits go into the build); round 3's 7 PROPOSED kept.
- **Build plan** (one Opus agent, `ed80e278`): § 0, lanes A (activity move, Q16), B (committee, Q18), C (reminders,
  jobs), D (one-off mails, MSF), W, two Sonnet reviews, one fix pass: nine agents.
- **P1 and P2 taken as recommended** ("yes"): the full help text; a create mails only the nominee.
- **§ 0 done** on `t403` (`a5a940e1`; migration `20261128142210_T403_ExpiryNoticeStage`; `build-s0-notes.md`).
- **Lanes A–D merged** into `t403` (A `88debace`, B `4043433e`, C `f9ef5b74` `352cc96e`, D `17bdc6ca` `497e4ede`; merges
  `e43ec823` `818ca024` `40c5587a` `d8a84e48`; `WrapHtml` deleted `fae99868`): suites 924/4896/1086/52/5011/547, 0 warnings.
  Sweep (`99a56b70` G03's cell, `sweep.md` `a49b3445`): 143 texts, 0 defects; 94 Chromium renders pass. Lane W
  (`dcd72953`, merged `ad411a2c`): 66 of 70 steps; verbatim 442/0; completeness 0; scenario 49/49. Reviews merged
  (`dd474ba2`, `build-review.md`): M1 = B2, S1–S5, 15 nits.
- **B1 and B2 taken as recommended** ("yes", 11-29). Fix pass (one Opus, `636f69c0`, `build-fix-notes.md`): every
  row fixed but code N6 and pages N5, N9 (reasons in the notes); B2's new line "Only a registrar in training can lodge an
  appeal." (contracts § 6 row 32) for the operator's glance. Banner `d6834b02`. **Squashed onto master `921a8c6c`**:
  suites 932/4911/1086/52/5016/547, 0 warnings. Next: step 7 (replay against an SMTP sink), 8 (re-sync), 9 (BRIEF § 11).
- **Step 7 started** ("proceed"): `replay-brief.md` (`ec594f32`; 74 changed steps, 60 mail checks, 35 states rows, 43
  captures; ten agents). Fresh `wombat_scenario_t403`, app on :5186 `smtp=keep`, the sink on :25 (scratchpad `g403\`,
  `sink.pid`). R1 (2.26 by clearing `SentOn`), R2 (accept Monday's digest), R3 (19 new names) taken as recommended.
  Acts (one Opus each): 1 28/31 `9b3e5cba`, 2 41/44 `e82abcc5`, 3 58/60 `96334682`, 4 48/50 `9a96744b`, 5 24/29
  `d652218d`, 6 42/42 `627c0a7d`, A 71/76 `79cda5d2`; sink 99 mails (+1 3.10, +1 A.2.8 correct, +2 Demo digests).
  Gaps: runbook-wrong under a sink (1.1, 1.5, 1.7, 2.2, 2.7, 2.26, 3.10, 3.37, A.1.1, A.2.8, A.6.2), known T365, T370,
  T382, T404, T286; **one regression, 4.32 "Outcome Deferred", fixed on master `cc4e35f9`**. F-4.27a (T320) closed.
  Mail pass: 43 captures, 0 defects; states passes 1–2 pass; runbook corrected `8d628798` (verbatim 442/0, Web 5016).
  **Step 7 done**; app and sink stopped. For review: T153 cites the deleted `5.22-4` capture. Next: steps 8 and 9 on the
  operator's word. **Pushed** to `dba0d69d` ("yes", 11-29).
- **Pushed** 2026-11-28 up to `cb44ed64` ("yes, push"); round 1 and its assessment since are not pushed. Ask first.

## Session 2026-11-11 to 12 (Opus): T400, flow 18, designed, built, replayed and synced; T400 done

The machine restarted at 22:31 on 11-11 while the session waited on F1; nothing was lost. The operator then said
"F1 - accepted recommendation" and "proceed" (twice: the fix pass and replay; then steps 8 and 9).
- **Design:** canvases "Wombat 18" https://claude.ai/artifact/FE7WSRNTmSp88bvS4dZRGV (rounds 1–2) and "Wombat 18 · Round 3"
  https://claude.ai/artifact/CWTWqELyB63LfwvP7cgyJV; Q1–Q18, T1–T24, P1, F1 taken as recommended; no round 4.
- **Built and squashed onto master `34b5077e`** (§ 0 with migration `20261111182215_T400_EmailOutcomes`, lanes A–C, the
  sweep, lane W, two Sonnet reviews, one fix pass): suites 907/4560/1039/52/4952/542, 0 warnings.
- **Step 7 done:** acts 1–6, A and both states passes on `wombat_scenario_t400`; four flow 18 faults fixed on master
  (`4454e915`, `565b978a`, `a7d14b19`); flows 01–07's pointers re-synced (`1c06aa31`); baseline missing 0. T402 proposed.
- **Steps 8 and 9 done:** the live system matched `edb4e5e2` but for CRLF; re-synced (`4e9862fb`, `66befdcc`: a
  "Platform operations" group of seven records, StatusDot retired); review `design/flows/18-platform-operations/
  resync-review.md` 0 must, 2 should, 7 nits, fixed but two (`24b6e812`, `65b72a7a`); published as **version 55**
  (1794474962-9c47; 53 was the type's). BRIEF § 11 "Flow 18", six lessons (`782c145f`). **T400 done.**
- **For review:** T402 (a failed registration's audit row stores Identity's code); not filed, in the system README's
  flow 18 known gaps: Institutions' 200-character name over 7 lines at 1280, the audit log's
  "TransitionActivityCommand" over two lines with failures, `audit-detail--subject` reachable only by a staged row
  (keep the states row?); app.css's older gendered comments and DESIGN.md's "Her institution's record" heading.
- **Next:** flow 19 (emails) on the operator's word, or a P2 (T320 the largest).
- **Environment:** the replay app on :5180 (`wombat_scenario_t400`, master `1c06aa31`) left running; scratch DBs
  `wombat_scenario_t400_{sweep,s10,s11,s20,s21,s22,s23,s515}` kept; dumps `recovery/scenario-t400-post-act{1..6,A}`.
- **Pushed** 2026-11-12 (`bdfd07f6`), the operator's "yes, push".
