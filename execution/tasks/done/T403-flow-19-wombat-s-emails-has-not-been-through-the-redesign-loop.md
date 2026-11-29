---
id: T403
title: Flow 19, Wombat's emails, has not been through the redesign loop
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-11-28
started: 2026-11-28
completed: 2026-11-29
---

# T403 — Flow 19, Wombat's emails, has not been through the redesign loop

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Medium. Flow 19 is the nineteenth flow of the restructure (W-008, BRIEF § 8) and the first that is not a
screen: every message Wombat sends. Mail is the product's only voice outside the app, and an invitation or an MSF request
that reads as spam stops onboarding or a campaign. Done together with T320 (activity-move and committee-outcome mail), on
the operator's word: the flow designs the mails T320 sends.
**Surfaced:** 2026-11-28, after T400 (flow 18) closed; the operator said "do T320 together with flow 19".
**Model:** Opus. Design rounds, a review, a build and an acceptance replay, as T335–T400 needed.

## Symptom

The templates in `src/Wombat.Application/Common/Email/Templates/` (19 on 2026-11-28, against the brief's 15: T319, T367 and
others added `AdmissionEmail`, `DataRightsDecisionEmail`, `EntrustmentDecisionRevokedEmail`, `MsfReportReleasedEmail`)
share one plain shell that predates the design system. Brief: `design/flows/19-emails.md`, written 2026-09-27 before
flows 01–18, so it must be restated against what is there now. T320's five dead templates and its missing senders are
designed and built here.

## Root cause

Not a defect with one cause: the shell and the messages predate the design system and the brief's requirements.

## What to build

Run the loop as flow 18 ran it (T400; `design/flows/18-platform-operations/`; BRIEF § 11):
1. **Restate the brief** in flow 18's layout, from read-only audits of the code and the captures, including what T311,
   T319, T367 and flows 01–18 already changed; fold T320's decision (its § What to build 1) in as a question for the
   operator; run `check_flow_completeness.py` and `check_verbatim_steps.py`. Re-capture `design/baseline/mail/` where it
   is stale.
2. **Stage** (`stage_upload.ps1 -Flow 19`); one paste file for the ask.
3. **A new canvas** ("Wombat 19") on the Wombat design system (version 55), with `tokens.css` written by hand.
4. **Copy the mark** into it before round 1.
5. **Rounds:** wireframes of the shell first (the brief's Mode), then fidelity per message; pick; a review; the
   operator's decisions; one correction round; check it item by item.
6. **Build** with T320's wiring, review sized to the change, one fix pass, squash.
7. **Replay** the runbook against an SMTP sink, at least the brief's § Acceptance steps; re-capture the baseline mails.
8. **Re-sync the design system** (an email family) and republish.
9. **Lessons** into BRIEF § 11, only what is new.

- **2026-11-29, build fixed and squashed.** B1, B2 taken as recommended ("yes"). Fix pass `636f69c0`; banner
  `d6834b02`; **squashed onto master `921a8c6c`** (932/4911/1086/52/5016/547, 0 warnings). Pushed to `1b7f78b9` ("push").
- **2026-11-29, step 7 done** ("proceed"). `replay-brief.md` `ec594f32`; R1–R3 taken as recommended ("yes"). Fresh
  `wombat_scenario_t403`, app :5186 `smtp=keep`, a Node sink on :25 (scratchpad `g403\`). Acts (one Opus each): 1 28/31,
  2 41/44, 3 58/60, 4 48/50, 5 24/29, 6 42/42, A 71/76; 99 mails (+1 3.10, +1 A.2.8, both correct; +2 Demo digests).
  One regression, 4.32's "Outcome Deferred", fixed `cc4e35f9`; F-4.27a (T320) closed; known T365, T370, T382, T404,
  T286. Mail pass: 43 captures (27 sink, 16 rendered), 0 defects, every token in its own mail only, 73 free texts in no
  mail or log. States passes 1 (29 rows) and 2 (6 staged) pass, row wording corrected. Runbook `8d628798`: verbatim
  442/0, completeness 0, Web 5016. Scratch DBs `wombat_scenario_t403_{st1,st2,st3,s515}` kept; app and sink stopped.
  T153 cites the deleted `5.22-4` capture (for review). Next: steps 8 and 9.
- **2026-11-29, steps 8 and 9** ("proceed"). Step 8 (one Opus, one Sonnet review): the live system (v55,
  1795848284-11ba) matched HEAD in all 280 `project/` files but for CRLF; re-synced (`7b29f746`, `89a91368`: a new
  "Email" group of six records, EmailShell, ActivityMoveEmails, CommitteeEmails, ReminderEmails, AccountEmails,
  MsfEmails, their previews the captured mails; ReminderAction, MyReview, MyCommitteeReviews, NavMenu, MyDataRights,
  FormerTraineeHome and four more revised; no token, icon or CSS changed). Review `resync-review.md`: 0 must, 3 should,
  8 nits, fixed in `5ad6d146`. Published: files as version 57, the index alone as **version 58** (1795951673-927c).
  Step 9: BRIEF § 11 "Flow 19", six lessons. For the operator: N11, the no-STAR ratification mail says "You can lodge
  an appeal" while MyReview says only a registrar in training can, for a registrar who graduates before lodging.

## Verification

- [x] The brief is restated, and `check_flow_completeness.py` exits 0 — its commit. `34d22463`; exit 0 again after the
  replay (`8d628798`).
- [x] The canvas is created, with `tokens.css` and the mark copied in before round 1 — its link.
  https://claude.ai/artifact/QaSXYw3YpDBnJSvFn1XRub (round 3: https://claude.ai/artifact/WhfADqi49cHd1r4xSUfBQb).
- [x] A chosen design with its states, reviewed, and the decisions recorded — `design/flows/19-emails/`. Rounds 1–3,
  `round-2-review.md`, `round-3-check.md`; Q1–Q20, T1–T19, P1, P2, B1, B2, R1–R3; D58 (EPA-PROGRAMME § 3).
- [x] Built with T320, all six suites green — the squash commit and counts. `921a8c6c`: 932/4911/1086/52/5016/547, 0
  warnings; replay fix `cc4e35f9` (Application 4912).
- [x] The mail-sending steps replay against a sink with no regression, and `design/baseline/mail/` is re-captured — the
  Actual lines. `9b3e5cba`…`79cda5d2` (one regression, 4.32, fixed `cc4e35f9`); 43 mail captures, 0 defects; states
  passes 1–2; runbook corrected `8d628798`; baseline missing 0.
- [x] The design system is re-synced and republished — its version number. **Version 58** (1795951673-927c; files
  as 57): `7b29f746`, `89a91368`, review `resync-review.md` 0 must, 3 should, 8 nits, fixed but N6, N7 (disclosed), N11
  (for the operator) in `5ad6d146`.

## Related

T320 (built here), T311, T319, T367, T324, T325, T274, T240, D50; T400 (flow 18); BRIEF § 4, § 6–8, § 11.

## Notes

- **2026-11-28.** Filed and started on the operator's word ("do T320 together with flow 19"). Master level with origin.
- **2026-11-28, steps 3–4 (ahead of step 1, as T400).** Canvas "Wombat 19": https://claude.ai/artifact/QaSXYw3YpDBnJSvFn1XRub,
  created from the Design type, empty boards; design system v55 (1794474962-9c47) installed: `tokens.json`,
  `components/bundle.css` and the three fonts copied from the system, `tokens.css` by hand (app.css's `:root`, 54
  properties, `--shadow-raised` resolved; fonts pointed at `fonts/`). The mark copied in as
  `/_blob/6cba61edbc803b05a36f87f3e67aadc3`. Canvas scratch: this session's scratchpad `c19`. Steps 1–2 with one Opus agent.
- **2026-11-28, steps 1–2** (one Opus agent, `34d22463`; mark and BRIEF § 8 row here, `b2477f6b`): brief restated in
  flow 18's layout, 19 templates, § 8 37 steps; completeness exit 0, verbatim 442/0, baseline missing 0. Mail baseline
  re-rendered where stale (Invitation, Graduation) and new captures added (87 files, placeholders only). Staged 44
  captures, crop-first emptied after opening all ten. One-off path is `AccountNotices`; the nudge already resolves
  nominees through `AwaitingNominees`. `round-1-ask.txt` 980 lines. **Waiting:** the operator's Q1–Q5 (before round 1)
  and Q6 (T320's decision, before round 2).
- **2026-11-28, Q1–Q6 taken as recommended ("yes, push"):** Q1 the wordmark alone, the institution named in the body;
  Q2 no image in any mail; Q3 no-reply, no Reply-To, the footer says why and whom to ask in words; Q4 Source Sans 3 and
  Fraunces named with fallbacks, never loaded; Q5 ISO days and SAST times; Q6 T320's recipients from the pinned
  workflow, recorded as **D58** in EPA-PROGRAMME § 3. `round-1-ask.txt` states them as settled. Next: the operator
  sends the ask in "Wombat 19" and says "done".
- **2026-11-28, round 1** (20 boards, `f19r1.css` and `canvas.json` in `round-1/`, `66a17cf1`; the operator sent the ask
  and said "Done"): A Letter, B Card on a ground, C Band and link panel, each with the invitation and the digest at 600,
  390 and plain text (B also images off and <style> stripped). **Slip:** the canvas had no `project/ref/baseline/` when
  round 1 drew, so its spec says it read none of the attachments (flow 18 published them at step 2; this flow did not).
  Published now, the 44 staged files (version 7). Assessment: one Opus agent.
- **2026-11-28, round 1 assessed** (one Opus agent, `4ad30318`, `round-1-assessment.md`): pick A (Letter) with C's copy
  box for one-time links only and C's "Label: value" facts; M1 C's footer colour a leaked dict (#39E001, 2.87:1), M2 a
  review has a day, not a time (`ScheduledOn` is `DateOnly`), M3 the MSF list is every Under-review campaign at the
  institution, M4 the typical digest's people cannot be in A.2.6's digest (the ask's CONTENT; round 2 labels it
  Illustration); 12 shoulds, 7 nits; routes found. Q14 (the inviter, flow 11's F3), Q15 (dark-mode boards in place of
  per-message images-off). Round 2 ~125 boards, one canvas. **Waiting:** the pick, Q14–Q15, and Q8–Q10, Q13.
- **2026-11-28, the pick and Q8–Q10, Q13–Q15 taken as recommended ("yes"):** A (Letter) with C's copy box for one-time
  links only (registration, MSF, reset) and C's "Label: value" facts; no band, panel or context line. Q8 a withdrawal
  unmailed, a locked account no expiry notice, a refused move mails nobody; Q9 the reset mail designed now, marked
  future, its sender T340's; Q10 the STAR expiry reminder at 30 and 7 days, the expired notice once; Q13 the build folds
  in T320, every template, the resend words, links per item, the reminder's sender, the data-rights subjects, the
  graduation mail onto `AccountNotices`, T389, T274's mail half, Q10, the digest's SAST week (T340, T157,
  List-Unsubscribe stay out); Q14 the inviter named only for an InstitutionalAdmin issuer still active (flow 11's F3),
  else no inviter and no "ask" line, a resend names the original issuer; Q15 no per-message images-off boards, about
  eight dark-mode boards instead. Round 2's ask: one Opus agent.
- **2026-11-28, round 2's ask** (one Opus agent, `4f7bf24c`; `round-2-ask.txt`, 869 lines): ~133 boards (38 messages
  × 600/390/text, 6 edge states, 8 dark mode, 5 Spec and Steps); every decision settled; PROPOSED T1–T19 (subjects,
  footers, links per item, at most ten items then "and n more", h1s, resend words, the move mail's generic sentences,
  committee words, expiry words, `color-scheme` light-only, `https://wombat.rcl.co.za` in drawn links, data-rights
  subjects); Steps: 27 of § 8's 37 change, plus the unpasted steps that now send mail. Not verified: 3.5's time, the
  illustrative digest's dates, 3.11/3.15's notes, the appeal body's label, the campaign's opener. Noted: the expiry
  boards are illustrations (PAED-010 superseded at 5.6); a subject's cancel of a Requested activity mails nobody, the
  assessor included (D58 as written). Waiting: the operator sends it.
- **2026-11-28, round 2 reviewed** (three Sonnet agents; `8dd104d3`, `round-2-review.md`): M1 the reminder sender's role
  (`WaitingRoles`), M2 a draft's date and EPA (`ObservedOnSource`, `EpaId`); S1–S19; Q16–Q20. **Q16–Q20 and T1–T19 taken
  as recommended** ("yes"; Q16, Q17 refine D58; `dbf74931`). Round 3's canvas "Wombat 19 · Round 3"
  https://claude.ai/artifact/WhfADqi49cHd1r4xSUfBQb (v55, R2 as `project/r2/*.ref.html`, baseline, mark
  `/_blob/48e51db9c80faa9cd1c2ab685384bf03`). Round 3's ask (one Opus agent, `77005a88`): ~134 boards (108 redrawn, 15 new:
  A05, C06 for 5.6, C07–C08 entrustment-only, C09), 7 PROPOSED (THIS ASK). Known gap, not filed: the MSF release link
  `/msf/my-reports/{id}` refuses a graduate, like K8 (A6).
- **2026-11-28, round 3** (135 boards on "Wombat 19 · Round 3", `8452e64b`; "done") checked item by item (one Sonnet,
  `a63d2826`): 66 rows, done 63, partly 3 (K12 and C9: Spec § 13 lacks the one- and two-list sentences and the preheader
  without an empty list; A9: twelve Steps rows cite R2 ids), not done 0. No regression (twins identical, eight token hexes,
  no pronoun or title, f19r3.css = f19r2.css but comments). Nits: Spec § 6's 14 px vs 16 px link; 8 px spacers; K boards'
  PROPOSED notes without a chip. Pixel figures not rendered. Waiting: the operator (no round 4; the PROPOSED kept).
- **2026-11-28, round 3 decisions** ("yes to both"): no round 4 (K12/C9's Spec sentences, A9's R2 ids and the nits go into
  the build); round 3's seven PROPOSED settlements kept (Outlook.com dark-mode overrides with `.w-btn`; "formative
  check-in"; M04's earlier-link sentence; "filed" on create; the STAR preheader; entrustment-only words; the appeal
  sentence only with no STAR). Next: step 6, the build plan (one Opus agent).
- **2026-11-28, build plan** (one Opus agent, `ed80e278`: `build-lanes.md`, `build-contracts.md`): § 0 (shell, words,
  routes, migration `T403_ExpiryNoticeStage`, five dead templates deleted, `ReviewWords`' rules to Application), lanes A
  (activity move, Q16), B (committee, Q17–Q19), C (reminders and jobs, Q20), D (one-off and MSF mails), render sweep, W,
  two Sonnet reviews, one fix pass: nine agents. **P1 and P2 taken as recommended** ("yes"): the full data-rights help
  text; a create by someone other than the subject mails only the nominee. Next: § 0 on `t403`.
