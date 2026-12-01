# State — wombat

Cap: 60 lines. `harness.py lint` enforces it; `harness.py trim` moves the overflow into `log/`.
This is a reset point, not a diary.

## Focus

Wombat is **deployed but not in service**: scenario data only. **The EPA v11.1 stream is built**, the runbook is a
replayed journey catalogue with a screenshot baseline, and **nineteen redesign flows are done**: 01 the shell (T335),
02 sign-in (T339), 03 filing an activity (T342), 04 an assessor's inbox (T350), 05 a registrar's progress (T355), 06
programme oversight (T358), 07 the review sitting (T361, D53), 08 the committee calendar (T364), 09 outcomes, STARs
and appeals (T366, with T367), 10 the MSF campaign (T369), 11 onboarding (T373), 12 people admin (T376), 13 graduation and exit (T379), 14 data rights (T387, `e8eea1d2`) and 15 an institution adopts the catalogue (T392, `c931d56f`), 16 the College keeps the national catalogue (T394, `de4cc718`), 17 the activity-type builder (T398, `84bcffeb`), 18 platform operations (T400, `34b5077e`), 19 the emails (T403 with T320, `921a8c6c`),
each designed, replayed and in the design system (version 58). Left: flow 20, the deploy, the College's, the P2s, P3 polish. On GitHub (RCL-Consulting/Wombat, public).

## Now

- **The runbook** (`knowledge/scenario-paediatrics/`): replayed whole against flow 19 and an SMTP sink (T403, `wombat_scenario_t403`, 2026-11-29: no regression left).
- **Open: 67 queued; 1 in progress (T405); 1 blocked; 25 proposed (see `tasks/proposed/`).**
  - **P1:** T157, the deploy, which waits for the operator.
  - **P2, before real users:** T315, T329, T334, T341 (T320 closed 2026-11-29 by flow 19) (T316, T319 closed 2026-11-02: flow 14 did their work).
  - **P3:** the presentation debt the redesign absorbs (BRIEF § 6–7), and polish.
- **Gated on the College or the operator:** T139, T170, T146, T152, T153, T171 (`knowledge/college-message-2026-09.md`).

## Blockers

- **T128:** the off-host backup destination: where the encrypted copy goes, and who holds the `age` private key.

## Next

- **T157, the deploy (operator).**
  - Take a `pg_dump` first. The migrations since the 16 September build are many, and T130, T219 and T281 empty the
    progress table for the bootstrapper to refill.
  - Check that production sets `Email__SmtpHost` (T157's note).
- Send the College the § 3F questions, and decide T128.
- **The redesign:** T405, flow 20 (the PDFs), built on branch `t405`, stopped mid-sweep for a restart: resume from
  HANDOFF's "Resume here".

## Open questions

- **Defaults adopted on recommendation (the operator may overrule).** All are in EPA-PROGRAMME § 3:
  - D33 part 1, D34, D35, D38(a), D44–D52 (D51: appeals are Dismissed or Remitted; D52: the College authors its types);
  - T131's O1 and O3–O8 (O2 overruled by the operator's D53, 2026-10-12: no deferral), T237 (no Trainee in any panel seat), T240 (the draft reminder is a digest);
  - T258 (erasure may be requested whatever the reviews' state), T268 (a locked account is not current);
  - T273, T281 (no credit after the last day), T284 (opening a draft is new work); flow 03's 3.10 (T342);
  - T305: an archived record has no correction path yet (a start found wrong after graduation): open.
- **Dev database:** snapshots `recovery/pre-*.dump`; replays' `scenario-*post-act*.dump`. Dev PG 16, production 18 (T275).

## Files to open first

- `CLAUDE.md`: conventions, footguns, and the "nothing is live" section.
- `execution/knowledge/EPA-PROGRAMME.md`: § 2A (what is left), § 3 (decisions D1–D58), and § 3F (College asks).
- `execution/architecture/DESIGN.md`: mandatory before any Razor work.
- `design/BRIEF.md` and `execution/knowledge/scenario-paediatrics/coverage.md`: the redesign brief and the journeys.
- `deploy/verify/drift-check.sh`: run before trusting any claim about the server.

## Recent

- **2026-11-29:** T403, flow 19 (the emails), done with T320 (`921a8c6c`; replay fault `cc4e35f9`; D58; design system v58; BRIEF § 11).
- **2026-11-11:** T398, flow 17, done (`84bcffeb`; replay three flow 17 faults fixed, `c9742a18`, `277e4a78`; design system v52; BRIEF § 11).
- **2026-11-09:** T394, flow 16, done (`de4cc718`; replay 332 steps, five column-width fixes; design system v49; BRIEF § 11).
- **11-12 and before:** T400 (flow 18, v55), T392 (flow 15, v45), T387 (flow 14, v41), T312 and T379 (flow 13, design system v37), T376 (flow 12), T373 (flow 11), T369 (flow 10); T290 (D54, D55); T366 (flow 09), T364, T361, T358, T355, T350, T342, T339, T335 (flows 08 to 01); the repo moved to GitHub. Earlier: `git log`.
