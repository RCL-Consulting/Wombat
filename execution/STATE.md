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
with T320), 20 the PDFs (T405 with T310, `9eb68678`), each designed, replayed and in the design system; and **flow 21, the builder's
editors (T420, `1bd18cf4`; T019's features), done 2026-12-03, design system version 67**. Left: the deploy, the College's. On GitHub (RCL-Consulting/Wombat, public).

## Now

- **The runbook** (`knowledge/scenario-paediatrics/`): replayed whole against flow 19 and an SMTP sink (T403,
  2026-11-29); acts 4, 5, A.1 and A.7.12 against flow 20 (T405); acts 1-3 fresh against flow 21 (T420, 12-03): no regression.
- **Open: 13 queued (T157, the College-gated six; from flow 21 T422, T425 at P2 and T423, T424, T426, T427 at P3);
  none in progress; 2 blocked (T128, T275); 0 proposed. T425 decided: drop a hidden field's value at save.**
  - **Two drains** (2026-12-01, 12-02): 79 closed; then T106 split, T421 (F1), T420 (flow 21). T406, T415 done.
- **Gated on the College or the operator:** T139, T170, T146, T152, T153, T171 (`knowledge/college-message-2026-12.md`, ready to send).

## Blockers

- **T128:** the off-host backup destination: where the encrypted copy goes, and who holds the `age` private key.

## Next

- **T157, the deploy (operator).**
  - Take a `pg_dump` first. The migrations since the 16 September build are many, and T130, T219 and T281 empty the
    progress table for the bootstrapper to refill.
  - Check that production sets `Email__SmtpHost`; `caddy validate` the new log filter; the new cookie signs all out.
- Send the College the § 3F questions; decide T128 and T275 (dev to PG 18). Then the proposals, the operator's pick.

## Open questions

- **Defaults adopted on recommendation (the operator may overrule; EPA-PROGRAMME § 3):** D33 part 1, D34, D35, D38(a),
  D44–D52; T131's O1, O3–O8 (O2 overruled by D53); T237, T240, T258, T268, T273, T281, T284; flow 03's 3.10 (T342).
- **T305:** an archived record has no correction path yet (a start found wrong after graduation): open.
- **Dev database:** snapshots `recovery/pre-*.dump`; replays' `scenario-*post-act*.dump`. Dev PG 16, production 18 (T275).

## Files to open first

- `CLAUDE.md`: conventions, footguns, and the "nothing is live" section.
- `execution/knowledge/EPA-PROGRAMME.md`: § 2A (what is left), § 3 (decisions D1–D59), and § 3F (College asks).
- `execution/architecture/DESIGN.md`: mandatory before any Razor work.
- `design/BRIEF.md` and `execution/knowledge/scenario-paediatrics/coverage.md`: the redesign brief and the journeys.
- `deploy/verify/drift-check.sh`: run before trusting any claim about the server.

## Recent

- **2026-12-03:** T420, flow 21 built, replayed (acts 1–3 fresh + 6.14a, A.7.9, A.7.14; no flow 21 fault),
  design system version 67 (13 icons re-uploaded), BRIEF § 11; T424–T427 proposed.
- **2026-12-02:** the second drain: 35 closed in q10–q19 (`81914646` … `d675ffd5`), incl. T359 (reassign), T374
  (D61), T407, T414; suites 975/5063/1294/58/5255/604.
- **12-01 and before:** the first drain, T405 (flow 20) and flows 01–19; `git log`.
