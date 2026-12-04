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
editors (T420, `1bd18cf4`; T019's features), done 2026-12-03, design system version 67**. **Deployed to production 2026-12-04 (T157)**; left: the College's, and mail on production (T437). On GitHub (RCL-Consulting/Wombat, public).

## Now

- **The runbook** (`knowledge/scenario-paediatrics/`): **replayed whole on 2026-12-03** against master, PG 18 and a sink
  (`design/replays/2026-12-03-full/`): 342 steps, no regression; earlier: T403 (2026-11-29); acts 4, 5, A.1 and A.7.12 against flow 20 (T405); acts 1-3 fresh against flow 21 (T420, 12-03): no regression.
- **Open: queue empty; none in progress; 1 blocked (T128); 1 proposed (T437 production's mail); T440 done.** 2026-12-04: T146 (D62),
  T153 (D63), T171 (D64) done; T152 dropped (the College). Not yet deployed: migration T153_MsfCampaignInstitution.
  From the College's answers: T429, T430, T431, T170 and T432 done 2026-12-03. T275 done: dev on PG 18.
  - **Two drains** (2026-12-01, 12-02): 79 closed; then T106 split, T421 (F1), T420 (flow 21). T406, T415 done.
- **The College answered the follow-up (2026-12-04, § 3F):** built the same day: T139 (4 years plus leave), T438 (review date per institution), T439 (audit on EPA 10); with T433–T436; the logbook (self-assessment form) not yet received; T152 is the operator's to drop or keep.

## Blockers

- **T128:** the off-host backup destination: where the encrypted copy goes, and who holds the `age` private key.

## Next

- **T437:** the mail host (rs62.cphost.co.za) blocks production's IP; ticket raised 2026-12-04. When lifted: test 465
  from the box, then a password reset.
- Decide T128; the logbook for T170's form; T152 drop or keep. The drain is deployed (2026-12-04 10:17, `5237bd69`); T153's migration is not.

## Open questions

- **Defaults adopted on recommendation (the operator may overrule; EPA-PROGRAMME § 3):** D33 part 1, D34, D35, D38(a),
  D44–D52; T131's O1, O3–O8 (O2 overruled by D53); T237, T240, T258, T268, T273, T281, T284; flow 03's 3.10 (T342).
- **T305:** an archived record has no correction path yet (a start found wrong after graduation): open.
- **Dev database:** snapshots `recovery/pre-*.dump`; replays' `scenario-*post-act*.dump`. Dev PG 18.3 (port 5433) since T275, production 18.

## Files to open first

- `CLAUDE.md`: conventions, footguns, and the "nothing is live" section.
- `execution/knowledge/EPA-PROGRAMME.md`: § 2A (what is left), § 3 (decisions D1–D59), and § 3F (College asks).
- `execution/architecture/DESIGN.md`: mandatory before any Razor work.
- `design/BRIEF.md` and `execution/knowledge/scenario-paediatrics/coverage.md`: the redesign brief and the journeys.
- `deploy/verify/drift-check.sh`: run before trusting any claim about the server.

## Recent

- **2026-12-03 (last):** the College's answers built: T429 `28ed134b`, T430 `200f1de4`, T170 `81b4cfd9`, T431 `74b61827`;
  migrations T430, T431; suites 1212/5136/1368/58/5622/595 (Integration on PG 18).
- **12-02 and 12-03:** T420 (flow 21, design system 67); drains two and three (q10–q24); T275 (dev on PG 18).
- **12-01 and before:** the first drain, T405 (flow 20) and flows 01–19; `git log`.
