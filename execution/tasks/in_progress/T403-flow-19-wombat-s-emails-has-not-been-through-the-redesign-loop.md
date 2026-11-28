---
id: T403
title: Flow 19, Wombat's emails, has not been through the redesign loop
status: in_progress
priority: P2
owner: agent
depends_on: []
created: 2026-11-28
started: 2026-11-28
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

## Verification

- [ ] The brief is restated, and `check_flow_completeness.py` exits 0 — its commit.
- [ ] The canvas is created, with `tokens.css` and the mark copied in before round 1 — its link.
- [ ] A chosen design with its states, reviewed, and the decisions recorded — `design/flows/19-emails/`.
- [ ] Built with T320, all six suites green — the squash commit and counts.
- [ ] The mail-sending steps replay against a sink with no regression, and `design/baseline/mail/` is re-captured — the
  Actual lines.
- [ ] The design system is re-synced and republished — its version number.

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
