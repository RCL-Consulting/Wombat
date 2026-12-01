# State — wombat

Cap: 60 lines. `harness.py lint` enforces it; `harness.py trim` moves the overflow into `log/`.
This is a reset point, not a diary.

## Focus

Wombat is **deployed but not in service**: scenario data only. **The EPA v11.1 stream is built**, the runbook is a
replayed journey catalogue with a screenshot baseline, and **all twenty redesign flows are done**: 01 the shell (T335),
02 sign-in (T339), 03 filing an activity (T342), 04 an assessor's inbox (T350), 05 a registrar's progress (T355), 06
programme oversight (T358), 07 the review sitting (T361, D53), 08 the committee calendar (T364), 09 outcomes, STARs
and appeals (T366, with T367), 10 the MSF campaign (T369), 11 onboarding (T373), 12 people admin (T376), 13 graduation
and exit (T379), 14 data rights (T387), 15 an institution adopts the catalogue (T392), 16 the College keeps the
national catalogue (T394), 17 the activity-type builder (T398), 18 platform operations (T400), 19 the emails (T403
with T320), 20 the PDFs (T405 with T310, `9eb68678`), each designed, replayed and in the design system (version 62).
Left: the deploy, the College's, the P2s, P3 polish. On GitHub (RCL-Consulting/Wombat, public).

## Now

- **The runbook** (`knowledge/scenario-paediatrics/`): replayed whole against flow 19 and an SMTP sink (T403,
  2026-11-29); acts 4, 5, A.1 and A.7.12 against flow 20 (T405, `wombat_scenario_t405`, 2026-12-01): no regression.
- **Open: 63 queued; none in progress; 1 blocked; 26 proposed (see `tasks/proposed/`; T406, PDF/UA-1, new).**
  - **P1:** T157, the deploy, which waits for the operator.
  - **P2, before real users:** none left (2026-12-01: T341 built; T315, T329, T334 found done by flows 11, 03–17, 17).
  - **P3:** the presentation debt the redesign absorbs (BRIEF § 6–7), and polish.
- **Gated on the College or the operator:** T139, T170, T146, T152, T153, T171 (`knowledge/college-message-2026-09.md`).

## Blockers

- **T128:** the off-host backup destination: where the encrypted copy goes, and who holds the `age` private key.

## Next

- **T157, the deploy (operator).**
  - Take a `pg_dump` first. The migrations since the 16 September build are many, and T130, T219 and T281 empty the
    progress table for the bootstrapper to refill.
  - Check that production sets `Email__SmtpHost` (T157's note).
- Send the College the § 3F questions, and decide T128. The redesign is complete: the operator picks from the queue.

## Open questions

- **Defaults adopted on recommendation (the operator may overrule; EPA-PROGRAMME § 3):** D33 part 1, D34, D35, D38(a),
  D44–D52; T131's O1, O3–O8 (O2 overruled by D53); T237, T240, T258, T268, T273, T281, T284; flow 03's 3.10 (T342).
- **T305:** an archived record has no correction path yet (a start found wrong after graduation): open.
- **Dev database:** snapshots `recovery/pre-*.dump`; replays' `scenario-*post-act*.dump`. Dev PG 16, production 18 (T275).

## Files to open first

- `CLAUDE.md`: conventions, footguns, and the "nothing is live" section.
- `execution/knowledge/EPA-PROGRAMME.md`: § 2A (what is left), § 3 (decisions D1–D58), and § 3F (College asks).
- `execution/architecture/DESIGN.md`: mandatory before any Razor work.
- `design/BRIEF.md` and `execution/knowledge/scenario-paediatrics/coverage.md`: the redesign brief and the journeys.
- `deploy/verify/drift-check.sh`: run before trusting any claim about the server.

## Recent

- **2026-12-01:** T341, account outcomes in a one-time cookie (`27a1dfa2`); T315, T329, T334 closed as done.
- **2026-12-01:** T405, flow 20 (the PDFs), done with T310 (`9eb68678`; sweep eight faults; replay no regression;
  design system v62; BRIEF § 11; T406 proposed).
- **11-29 and before:** T403 (flow 19, v58), T398 (flow 17, v52), T394 (flow 16, v49), T400 (flow 18, v55), T392 (flow 15, v45), T387 (flow 14, v41), T312 and T379 (flow 13, design system v37), T376 (flow 12), T373 (flow 11), T369 (flow 10); T290 (D54, D55); T366 (flow 09), T364, T361, T358, T355, T350, T342, T339, T335 (flows 08 to 01); the repo moved to GitHub. Earlier: `git log`.
