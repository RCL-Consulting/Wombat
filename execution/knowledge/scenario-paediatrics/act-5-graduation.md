# Act 5 — Year 4: graduation

**Actuals before T361.** An Actual dated before the T361 replay describes the review page with deferral, which D53
removed; the Expects are the page as built.

**Scenario date:** late December 2026, a fortnight after Act 4's sitting and in Dr Molefe's last month of training: her
programme ends on 14 January 2027, the expected completion Act 2 recorded. The date is narrative only (see "The clock"
below).

**Who acts:**
- **Mr Pieter Smit** (Coordinator) schedules the final review and reproduces the portfolio export.
- **Dr Thandi Zulu** (CommitteeMember, chair) sits the Paed Annual Review Panel with **Dr David Naidoo**, **Dr Sarah
  Botha** and **Dr John van Rensburg**. Dr Naidoo also rates one last assessment as an Assessor.
- **Dr Lerato Molefe** (Trainee, then a former trainee) graduates.
- **Prof Nolwazi Mbatha** (InstitutionalAdmin) exports the portfolio and records the end of two programmes.
- **Dr Pieter du Plessis** (Trainee) leaves the programme without completing it.
- **An anonymous verifier** checks the portfolio PDF. This is a credentialing officer at the hospital that will employ
  Dr Molefe, and has no Wombat account.

**Why:** a programme ends in one of two ways, and Wombat has to record both. At the end of year 4 the committee judges
Dr Molefe against the exit rule, decides that she graduates, and entrusts her with every EPA at its exit level. Her
portfolio is what she takes with her, so anyone who receives it must be able to check that Wombat produced it. After
her programme ends she keeps a read-only record. A registrar who leaves part-way is recorded as leaving. An encounter
after his last day counts towards nothing, including one that had already counted.

**Starting state (what Acts 1–4 left):**
- KGK has adopted `Paediatric EPA Curriculum` 11.1. The Paed Annual Review Panel has Dr Zulu as chair and Drs Naidoo,
  Botha and van Rensburg as members, all active CommitteeMembers at KGK. Dr Naidoo also holds Assessor.
- The five registrars are admitted and current. Their programmes started on `J−3y` (Molefe), `J−2y` (Dlamini), `J−1y`
  (du Plessis) and `J` (Mahlangu and Ndlovu), Act 2's anchor: 15 January 2023 to 2026 on a replay in 2026.
- From Act 3, Dr Molefe holds six completed WBAs, on PAED-001, 010 and 012, and the MSF campaign that Mr Smit
  released, which covers PAED-010 and 012.
- Act 4 sat a review for each registrar, recorded and ratified each decision, and resolved Dr Mahlangu's appeal. No
  review is left open. Dr Molefe holds the three STARs Act 4 issued: PAED-001 and PAED-012 at `5`, their exit level,
  with no expiry, and PAED-010 at `4`, expiring 20 days after Act 4's sitting. Her other twelve EPAs are undecided:
  Act 4 recorded each as "Not decided at this sitting" (D53), nine of them due there and PAED-008, 009 and 013
  optional.
- To start here, restore `recovery/scenario-post-act4.dump`.

**The clock:**
- Every typed date is relative to the replay day `D`. The committee sits for the period that holds `D`.
- `J` is the 15 January Act 2 admitted from: the latest 15 January on or before `D`, if none has passed since Act 2
  was replayed. Dr Molefe's programme started on `J−3y` (15 January 2023 on a replay in 2026), and every export and
  evidence window below starts there.
- The story's graduation day, her expected completion `J+1y−1d` (14 January 2027 on a replay in 2026), is typed only
  once, in Step 5.16, to show that it is refused: it is always after `D`. Her last day is recorded as `D`.
- Act 2 wrote every programme start from `J`, so Dr Molefe reads training year 4. If a 15 January has passed since Act
  2 was replayed, she reads year 5. The curriculum sets no level for year 5, so each EPA's exit level stands in
  as its target (T139).
- The standing is read on `D`; a committee review's subtitle reads the training year at the end of the review's
  period (T361, E6). The two agree on a replay in semester 2, whose period ends on 31 December, before the next 15
  January. On a replay in semester 1 between 1 and 14 January, the period ends on 30 June, after the 15 January, so the
  subtitle reads a year more than the standing.
- D49 exempts the period a programme ends in only when it ends before that period's last month: June for semester 1,
  December for semester 2 and for the academic year (`QuotaWindow`; December since T429, November before). If `D`, or
  Dr du Plessis's `D−2`, falls in June, the semester keeps its full target and the year does not; in December, both
  keep it. Steps 5.20 and 5.28 then read a target where they say "no target".

**Goal:**
1. Mr Smit schedules Dr Molefe's pre-graduation review, and the panel sits it, records the decision `Graduate` and
   ratifies it. She then holds an active STAR at its exit level on each of the 15 EPAs.
2. Dr Molefe, Prof Mbatha and Mr Smit each export her portfolio PDF, and the three files are identical byte for byte.
   An anonymous verifier can tell a genuine copy from a tampered one.
3. Her programme is marked complete on `D`. The Trainee role is removed and she is emailed. She keeps a read-only
   record and can still export it.
4. Dr du Plessis's programme ends on `D−2`, and an encounter he had after that day stops counting.

## Phase 5.A — The final review

### Step 5.1 — Mr Smit reads what Dr Molefe's committee still has to decide
Role: Coordinator — Mr Pieter Smit
Route: /committee/decisions-due
Do: Open Decisions due for the period holding `D`. Set Trainee to Dr Molefe and Status to "Every status", and press
  Show. Then set Trainee back to "Every trainee" and press Show.
Expect: The line above the list reads "No open review holds `<P>`." with Schedule a review: Act 4's review of her is
  ratified. There is one row for each EPA due for her in the period ("15 of 75 decisions due in `<P>` shown: Lerato
  Molefe, every status."), and each row gives its status in words:
  - an EPA that an Act 4 STAR decided reads Decided, and names the STAR and the review that issued it;
  - an EPA due at Act 4's sitting and left unstaged there reads Not decided (amber), "Not decided at review #N. A later
    sitting for … plans it again." (T361, D53, E3);
  - the others read Not scheduled, Due by year end or As opportunity allows: PAED-008, 009 and 013, recorded as not
    decided at Act 4 but optional, read As opportunity allows while their window `<Y>` is open (E3).
  Every row that is not yet decided offers Schedule. While the filter is set only her rows are listed; with Every
  trainee, KGK's other registrars are listed too, and nobody outside KGK is.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Act began 12:08 SAST (sink at 9). Decisions due (Mr Smit)
  opened on "2026 S2 · 1 Jul to 31 Dec 2026". Trainee Lerato Molefe, Status Every status, Show: "15 of 75 decisions due
  in 2026 S2 shown: Lerato Molefe, every status." and "No open review holds 2026 S2." with Schedule a review. Her 15
  rows: PAED-001, 010, 012 Decided, "STAR #1 [#2, #3], issued at review #1.", "Decided: nothing to schedule"; PAED-002
  to 007, 011, 014, 015 Not decided, "Not decided at review #1. A later sitting for 2026 S2 [or 2026] plans it again.",
  Schedule; PAED-008, 009, 013 As opportunity allows, "Decided as opportunity allows: optional, never missed.",
  Schedule. Every trainee, Show: "75 of 75 decisions due in 2026 S2 shown: every status.", focus on "Decisions, page 1
  of 4"; 75 rows over four pages, 15 each for KGK's five registrars, nobody else. No sideways scroll at 768 or 390 px.
  No mail (9 to 9).
Gap: none

### Step 5.2 — Mr Smit schedules Dr Molefe's pre-graduation review
Role: Coordinator — Mr Pieter Smit
Route: /committee/decisions-due → /committee/reviews/new → /committee/reviews/{ReviewId:int}
Do: Set Trainee to Dr Molefe again and press Show (Step 5.1 ended on Every trainee, where no trainee line shows). Press
  Schedule a review on Dr Molefe's line (or Schedule on one of her outstanding rows). Then complete the form:
  - review type: Pre-graduation review;
  - evidence window: From widened to her programme start, `J−3y`;
  - scheduled on: `D`.
  Create the review.
Expect: The form opens with the Paed Annual Review Panel, Dr Molefe and the period already filled in. Review type offers
  Annual progression review (chosen) and Pre-graduation review, then Formative check-in; Entrustment-only review is
  offered only in a semester-1 period. Pre-graduation review's help reads "The final review before the programme ends:
  it decides the trainee's progression, and whether they may graduate." (C1). The agenda preview lists the EPAs that
  are due and names those Act 4 decided. In the same semester-2 period as Act 4:
  - it reads "12 EPAs will be on the agenda for …", with the period's label;
  - it names the nine EPAs Act 4 did not decide that are due here: "PAED-002, PAED-003, PAED-004, PAED-005, PAED-006,
    PAED-007, PAED-011, PAED-014 and PAED-015 are due at this sitting." (T361, round 3 item 29);
  - it lists PAED-008, 009 and 013 as As opportunity allows;
  - it says "Already decided in this window, so not on the agenda: PAED-001, PAED-010 and PAED-012."
  The new review's h1 reads "Lerato Molefe · `<P>`", its subtitle "Pre-graduation review · Paed Annual Review Panel ·
  Training year 4", and its sitting bar Scheduled, "12 EPAs on the agenda" and "Summative · evidence `J−3y` to
  `<Y>`-12-31" (ISO dates). Mr Smit is offered Start review… in the bar, but leaves it to the chair.
Note: A second binding review for a period is refused only while the first one is open (scheduled, in progress or
  decided). Act 4's review of her has been ratified.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Trainee Molefe, Show; the line's "Schedule a review of Lerato
  Molefe for 2026 S2 before Paed Annual Review Panel" opened /committee/reviews/new with Paed Annual Review Panel,
  "Lerato Molefe · Training year 4", "2026 S2 · 1 Jul to 31 Dec 2026" filled (From 2026-01-01, To 2026-12-31, Scheduled
  on 2026-12-01). Review type: Annual progression review (chosen), Pre-graduation review, Formative check-in, no
  Entrustment-only; Pre-graduation's help "The final review before the programme ends: it decides the trainee's
  progression, and whether they may graduate." With Pre-graduation and From 2023-01-15: "12 EPAs will be on the agenda
  for 2026 S2.", "PAED-002, PAED-003, PAED-004, PAED-005, PAED-006, PAED-007, PAED-011, PAED-014 and PAED-015 are due
  at this sitting.", PAED-008, 009, 013 "· As opportunity allows", "Already decided in this window, so not on the
  agenda: PAED-001, PAED-010 and PAED-012." Create review (12:09 SAST) opened /committee/reviews/7: h1 "Lerato Molefe ·
  2026 S2", subtitle "Pre-graduation review · Paed Annual Review Panel · Training year 4" (with "Lerato Molefe's
  progress" and "Export Lerato Molefe's portfolio"), bar Scheduled, "12 EPAs on the agenda", "Summative · evidence
  2023-01-15 to 2026-12-31", "As of 12:09 SAST", Refresh, Start review… (left unpressed). No sideways scroll at 768 or
  390 px on the form. No mail (9 to 9).
Gap: none

### Step 5.3 — Dr Zulu starts the review and reads where Dr Molefe stands
Role: CommitteeMember — Dr Thandi Zulu (chair)
Route: /committee/reviews → /committee/reviews/{ReviewId:int}
Do: Open Dr Molefe's pre-graduation review from Committee reviews and start it through its dialog. Read the evidence
  snapshot, the agenda and "Entrustment against Annexure A".
Expect: Before Start, the h1 reads "Lerato Molefe · `<P>`" with "Pre-graduation review" in the subtitle, and the bar
  "Summative · evidence `J−3y` to `<Y>`-12-31" (round 3 item 28). The Start dialog counts "the [n] items observed from
  `J−3y` to `<Y>`-12-31 (…)". The page then says "Review started." atop the agenda and the review reads In progress.
  - Above the agenda's caption "12 EPAs for `<P>` · none staged", it says "Already decided in this window, so not on
    the agenda: PAED-001, PAED-010 and PAED-012." (round 3 item 25).
  - The snapshot freezes her evidence observed since `J−3y`, grouped by EPA, including the released MSF
    campaign.
  - The standing reads training year 4, and "2 at or above · 1 below · 12 with no decision, of 15 EPAs". Its exit rule
    reads "2 of 15 EPAs at their exit level by STAR decision (level 5: 2 of 9 · level 4: 0 of 6)", followed by "Not
    yet: …", which names every EPA but PAED-001 and PAED-012.
  - Under the rule: "For information only. Recording a Graduate decision or completing the programme does not check the
    exit rule."
  - Record decision… is held back only by the quorum (D53): unavailable, with the quorum line beside it, until a
    second member is ticked. It names no agenda line.
  - Sampling warnings may name EPAs rated by fewer than three assessors. They are warnings and refuse nothing.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Committee reviews (Dr Zulu) lists review 7, Pre-graduation,
  Scheduled, above the Ratified annual one. Before Start: h1 "Lerato Molefe · 2026 S2", subtitle "Pre-graduation review
  · Paed Annual Review Panel · Training year 4", bar "Summative · evidence 2023-01-15 to 2026-12-31". Start dialog:
  "Starting freezes the evidence: the 9 items observed from 2023-01-15 to 2026-12-31 (8 activities and the MSF campaign
  report) become this review's snapshot ...", focus on Not yet. Started 12:09:51 SAST: "Review started." (focused); bar
  In progress, "None staged", "Present: the chair · one more member needed". "Already decided in this window, so not on
  the agenda: PAED-001, PAED-010 and PAED-012." above the caption "12 EPAs for 2026 S2 · none staged". Snapshot "Frozen
  when the review started, 2026-12-01 · 9 items" by EPA (Multi-Source Feedback #22 under PAED-010, #23 under PAED-012)
  and the released campaign Default MSF #1. Standing "In training year 4 on 2026-12-01", "2 at or above · 1 below · 12
  with no decision, of 15 EPAs"; "2 of 15 EPAs at their exit level by STAR decision (level 5: 2 of 9 · level 4: 0 of
  6). Not yet: PAED-002, ... PAED-015." (all but 001 and 012), then "For information only. Recording a Graduate
  decision or completing the programme does not check the exit rule." Record decision… aria-disabled beside "Only the
  chair is ticked. A committee decision needs at least two panel members present: the chair and at least one other.",
  naming no agenda line. Sampling warnings on PAED-010 (1 assessor) and PAED-012 (2), refusing nothing. No sideways
  scroll at 390 px. No mail (9 to 9).
Gap: none

### Step 5.4 — Dr Zulu stages a STAR at its exit level on every EPA not yet there
Role: CommitteeMember — Dr Thandi Zulu (chair)
Route: /committee/reviews/{ReviewId:int}
Do: For each EPA the standing names under "Not yet", stage a decision at its exit level. That is thirteen EPAs, every
  one but PAED-001 and PAED-012, which Act 4 decided at their exit level:
  - rung `5` on PAED-002 to 007 and PAED-010;
  - rung `4` on PAED-008, 009, 011, 013, 014 and 015.
  Use Stage on each of the twelve agenda lines (PAED-002 to 009, 011, 013, 014 and 015), each resting on Default MSF #1
  alone, since none of them has a line of its own. For PAED-010, which Act 4 decided in this window below its exit
  level, use "Stage a decision on an EPA not on this agenda" at the agenda's foot, choosing it in its EPA list and
  ticking its own two lines. Issue each decision on `D` with no expiry and write a rationale.
Expect: The level list offers only the six rungs of the CPSA Paediatric Entrustment Scale v11.1 (`1`, `2`, `3a`, `3b`,
  `4`, `5`). Stage pending decision stays unavailable, with "Name at least one item of the evidence snapshot." beside
  it, until a line is ticked. A decision on Default MSF #1 alone gets both hints, "Only one item is named. The College's
  rule is that an entrustment decision is never taken from a single form." and "None of the named items is about
  PAED-002." (and so on), and is staged anyway. After each staging:
  - "Pending entrustment decision staged." sits under the EPA's line, with the focus there;
  - the line reads Staged, with its decision in words ("Level 5 · issued `D` · no expiry.") and "Rests on 1 item of
    the snapshot: Default MSF #1." with the hints;
  - PAED-010 gains a chair's line, reading Staged with "Added by the chair." and, since Act 4's STAR still decides its
    window, "STAR #2 decided it at 4 in this window; this decision, level 5 · issued `D` · no expiry, decides it again."
    (T363) in place of the decision in words, on its two lines [the Direct Observation #n and the MSF record #n].
  Once all thirteen are staged, the caption reads "13 EPAs for `<P>` · 13 staged" and "Already decided in this window,
  so not on the agenda: PAED-001 and PAED-012." (round 3 item 25). Record decision… is held back only by the quorum.
Note: The exit levels are v11.1's final minima: nine EPAs at `5` and six at `4` (T166). T363: a chair's line names the STAR it decides again. The Actual below predates T363; the next replay records its own.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Staged 13 decisions on review 7, each issued 2026-12-01 (the
  default), no expiry, rationale "Entrusted at the exit level on the programme evidence; ready for unsupervised
  practice.": rung 5 on PAED-002 to 007 and 010, rung 4 on PAED-008, 009, 011, 013, 014, 015. Each line's form ("Stage
  a decision on PAED-002", "Year 4 target 5 · no STAR yet · 0 ratings in the review window · MSF: None released yet")
  offered Choose a rung…, 1, 2, 3a, 3b, 4, 5 ("Rungs of CPSA Paediatric Entrustment Scale v11.1, ..."); Stage pending
  decision aria-disabled with "Name at least one item of the evidence snapshot." until a line was ticked. The twelve on
  Default MSF #1 alone got "Only one item is named. The College's rule is that an entrustment decision is never taken
  from a single form." and "None of the named items is about PAED-002." (and so on), staged anyway: "Pending
  entrustment decision staged." (focused); "Staged", "Level 5 · issued 2026-12-01 · no expiry.", "Rests on 1 item of
  the snapshot: Default MSF #1." with the hints, Remove…. PAED-010 by the foot's "Stage a decision on an EPA not on
  this agenda", ticking Direct Observation (Paediatrics) #17 and Multi-Source Feedback (Paediatrics) #22 (no hints):
  "Staged Added by the chair. Level 5 · issued 2026-12-01 · no expiry. Rests on 2 items of the snapshot: Direct
  Observation (Paediatrics) #17; Multi-Source Feedback (Paediatrics) #22." Caption "13 EPAs for 2026 S2 · 13 staged"
  under "Already decided in this window, so not on the agenda: PAED-001 and PAED-012."; bar "13 staged"; Record
  decision… held back only by the quorum line. No sideways scroll at 390 px. No mail (9 to 9). The rationale is in no
  mail or log line (searched at the act's end).
Gap: none

### Step 5.5 — The panel records its decision: Graduate
Role: CommitteeMember — Dr Thandi Zulu (chair)
Route: /committee/reviews/{ReviewId:int}
Do: Choose Go to the decision and record the committee's decision, confirming in the dialog:
  - category: Graduate (programme complete);
  - rationale: every EPA is entrusted at its exit level, and the panel recommends completion;
  - About the EPAs not decided: nothing (every line is staged);
  - conditions: none;
  - present: Dr Zulu, Dr Naidoo, Dr Botha and Dr van Rensburg.
Expect: The category list opens with nothing chosen and offers Graduate (programme complete) among the progression
  outcomes. Dr Zulu is ticked as present and cannot be unticked. Beside the available Record decision…: "Recording fixes
  the 13 staged decisions." The dialog, "Record Graduate (programme complete) for Lerato Molefe?", reads "Fixes 13
  staged decisions: …" naming each EPA at its level, and records none as not decided: it has no "Records … as not
  decided" line (E1). The review then reads Decided (T250), with "Decision recorded." in the Decision section, now above
  the agenda. The decision is headed "Graduate (programme complete)" and names the four members present. The agenda
  says "Fixed when the committee's decision was recorded: ratifying issues exactly these." The foot form and every
  Remove… are gone, the bar reads "Graduate (programme complete) · 13 decisions to issue", and only Dr Zulu is offered
  Ratify…; Dr Naidoo's static bar reads "Only the panel's chair, Thandi Zulu, can ratify the committee's decision."
Note: Recording a Graduate decision checks nothing against the exit rule. T166 deferred that check until the College
  confirms the rule.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Go to the decision (focus on the Decision heading): Category on
  "Select a category…", offering Satisfactory Progress, Satisfactory with Observations, Inadequate Progress —
  Additional Training, Inadequate Progress — Repeat, Release from Training, Outcome Deferred and Graduate (programme
  complete); "Thandi Zulu (chair)" ticked and disabled. Rationale "Every EPA is entrusted at its exit level, and the
  panel recommends completion.", no undecided note, no conditions, the other three ticked: "4 present: the chair and 3
  others. The quorum is met." and "Recording fixes the 13 staged decisions." Dialog "Record Graduate (programme
  complete) for Lerato Molefe?": "Fixes 13 staged decisions: PAED-002 at 5, ..., PAED-010 at 5, PAED-011 at 4, PAED-013
  at 4, PAED-014 at 4, PAED-015 at 4.", "Present: Thandi Zulu (chair), Sarah Botha, David Naidoo, John van Rensburg
  (external)", no "Records ... as not decided" line; focus on Not yet. Recorded 12:11:34 SAST: "Decision recorded." in
  the Decision section, now above the Agenda; Graduate (programme complete), the rationale, the four present; "Fixed
  when the committee's decision was recorded: ratifying issues exactly these."; no foot form, no Remove…; bar Decided,
  "Graduate (programme complete) · 13 decisions to issue", Ratify… the only button. Dr Naidoo's bar: "Only the panel's
  chair, Thandi Zulu, can ratify the committee's decision.", "As of 12:11 SAST", Refresh. Rationale in no mail or log
  line (searched at the act's end). Present reads Botha before Naidoo, not the Expect's order. No mail (9 to 9).
Gap: T370 (Present lists Sarah Botha before David Naidoo; the order is not the Expect's). known-task.

### Step 5.6 — Dr Zulu ratifies
Role: CommitteeMember — Dr Thandi Zulu (chair)
Route: /committee/reviews/{ReviewId:int}
Do: Choose Ratify… and confirm in the dialog.
Expect: The dialog, "Ratify and issue 13 STARs to Lerato Molefe?", lists the thirteen ("PAED-002 at 5, issued `D`" and
  so on) and names no EPA as not decided; its confirm is "Ratify and issue 13 STARs". The page says "Decision
  ratified." under the bar, and the review reads Ratified, "Graduate (programme complete) · 13 STARs issued". Every
  staged decision is issued as a STAR in the same action, STARs #6 to #18 (which EPA holds which number is read at the
  replay: [#n] each):
  - each agenda line reads Decided with its STAR and level, "STAR #n. Level 5." or "STAR #n. Level 4." (T363);
  - under the decision's Present line, what ratifying issued (T363): "STAR #6 to #17 on PAED-002 to 009, 011, 013, 014
    and 015; STAR #18 on PAED-010, which supersedes STAR #2." [the numbers as the replay reads them];
  - the agenda says "Nothing is pending: ratifying the review issued what was staged as STARs, and the agenda names each
    one.";
  - Act 4's active STAR on PAED-010 [#2], re-decided today as [#18], is superseded.
  The standing's exit rule reads "15 of 15 EPAs at their exit level by STAR decision (level 5: 9 of 9 · level 4: 6 of
  6). Every EPA is at its exit level." Its year line reads "15 at or above · 0 below · 0 with no decision, of 15 EPAs".
  molefe@kgk.wombat.local is emailed "Your pre-graduation review is ratified: 13 STARs issued" (R3-C06): "Thandi Zulu,
  the chair, ratified your 2026 S2 pre-graduation review on `D`. Its outcome is Graduate (programme complete), and it
  issued 13 STARs:", the thirteen listed in EPA-code order, PAED-002 to PAED-015 without PAED-001 and PAED-012, each
  "‹code› — ‹title›: level ‹n›", none left out (T403, Q19); then "Read the decision on your review’s page. Each STAR is
  on My authorisations." and Read your review, linking `/committee/my-reviews/7`.
Note: Only the panel's chair ratifies. There is no Administrator bypass (D46, T165). T363: the decided lines' levels and the graduation summary. The Actual below predates T363; the next replay records its own.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Ratify…: "Ratify and issue 13 STARs to Lerato Molefe?" listing
  "PAED-002 at 5, issued 2026-12-01" ... "PAED-015 at 4, issued 2026-12-01", "Ratifying cannot be undone: nothing on
  this review can change afterwards.", Not yet (focused) and "Ratify and issue 13 STARs"; none named as not decided.
  Confirmed 12:11:49 SAST: "Decision ratified." under the bar; bar Ratified, "Graduate (programme complete) · 13 STARs
  issued". STARs PAED-002 #6, 003 #7, 004 #8, 005 #9, 006 #10, 007 #11, 008 #12, 009 #13, 011 #14, 013 #15, 014 #16,
  015 #17, 010 #18; each line "Decided STAR #n."; "Nothing is pending: ratifying the review issued what was staged as
  STARs, and the agenda names each one." Act 4's PAED-010 STAR #2 superseded (Step 5.7). Standing "15 at or above · 0
  below · 0 with no decision, of 15 EPAs", "15 of 15 EPAs at their exit level by STAR decision (level 5: 9 of 9 · level
  4: 6 of 6). Every EPA is at its exit level." Mail 10 → molefe@kgk.wombat.local, "Your pre-graduation review is
  ratified: 13 STARs issued", From Wombat <noreply@wombat.local>, no Reply-To, img 0, remote 0, h1 "Your review is
  ratified", preheader "Graduate (programme complete). 13 STARs issued, each on My authorisations."; "Thandi Zulu, the
  chair, ratified your 2026 S2 pre-graduation review on 2026-12-01. Its outcome is Graduate (programme complete), and
  it issued 13 STARs:", thirteen lines "PAED-002 — Managing common paediatric presentations: level 5" ... "PAED-015 —
  Teaching and applying evidence-based care responsibly and ethically in clinical decision-making and research: level
  4" in code order, PAED-001 and 012 not among them, none left out; "Read the decision on your review’s page. Each STAR
  is on My authorisations."; Read your review → http://localhost:5186/committee/my-reviews/7; footer "You got this
  email because a committee review of yours was ratified."; Links agree True, the text part the same facts (tags
  committee, review-ratified). The link, opened as Dr Molefe (5.8), lands on "2026 S2 pre-graduation review". The only
  mail in the window (9 to 10).
Gap: none

### Step 5.7 — Prof Mbatha reads Dr Molefe's STARs
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: / → /admin/entrustment-decisions
Do: Open Entrustment decisions from the menu. Filter by the trainee name "Molefe", first with the
  status Active and then with All, pressing Show each time.
Expect: There are fifteen Active rows, captioned "… · 15 shown", one for each EPA from PAED-001 to PAED-015. Each row:
  - is at its EPA's exit level;
  - was issued on `D`, except PAED-001's and PAED-012's, which Act 4 issued;
  - has no expiry;
  - offers Download and Revoke.
  Newest issued first, then by STAR number descending: review #7's thirteen come first (T366, F1). With All, sixteen
  ("… · 16 shown"): Act 4's PAED-010 STAR, which Step 5.6 superseded, reads Superseded, offers Download only, and
  carries the line "Superseded by STAR #18, issued `D`." (no supersession date is stored; S4). She revokes nothing.
Note: If PAED-010's Act 4 expiry passed and the expiry job ran before Step 5.6, that STAR reads Expired instead, and
  ratifying superseded none.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Home (Institutional admin · Semester 2, 2026) with Invite a
  person and People. Entrustment decisions from the menu (lit). Trainee "Molefe", Active, Show: "Issued STARs
  (entrustment decisions) · 15 shown", focus back on Show; PAED-001 to 015 at their exit levels, review #7's thirteen
  first (PAED-010 #18, then PAED-015 down to 002), then PAED-012 and PAED-001 at review #1; all issued 2026-12-01 (Act
  4 was played on D too), Expires "—", Active, Download and Revoke. All: "· 16 shown"; the extra PAED-010 at 4, review
  #1, Expires 2026-12-21, Superseded, Download only, "Superseded by STAR #18, issued 2026-12-01." Nothing revoked. No
  sideways scroll at 768 or 390 px.
Gap: none

### Step 5.8 — Dr Molefe reads her final review and keeps a STAR certificate
Role: Trainee — Dr Lerato Molefe
Route: /committee/my-reviews → /committee/my-reviews/{ReviewId:int} → / → /portfolio/authorisations
Do: Open My committee reviews and view the pre-graduation review. Then open My authorisations from her Home's card (its
  Open My authorisations), and download the certificate for PAED-001.
Expect: The pre-graduation review is listed above the Act 4 annual review (T366, F1), as Pre-graduation, Ratified,
  Graduate (programme complete). The two Views are named "View the `<P>` review before Paed Annual Review Panel,
  Pre-graduation" and "…, Annual progression" (M1). Her review's page, "`<P>` pre-graduation review", shows:
  - the review type, "Pre-graduation review";
  - the decision and its rationale;
  - who was present: "Present: Thandi Zulu (chair), David Naidoo, Sarah Botha, John van Rensburg (external)", and
    under it the same summary of what ratifying issued as Step 5.6's (T363);
  - an agenda in which each of its thirteen EPAs reads Decided, with its STAR number, #6 to #18.
  The lodge block is offered, and she lodges no appeal. My authorisations holds 15 cards, each with its level, Issued
  `D` and "No expiry", and no "No longer in force" section: a superseded STAR is not listed. The certificate downloads
  as `star-certificate-PAED-001-<id>-<8 hex digits>.pdf`.
Note: This is not the last point at which she can download a certificate: since T379 (flow 13, Q3) My
  authorisations admits a former trainee too (`TraineeOrFormerTrainee`), and after graduating she reaches it from
  Home's card, 2 presses (My authorisations, Download certificate for PAED-001) at 1280 and at 390 (Steps 5.21, 5.22). T363: the graduation summary. The Actual below predates T363; the next replay records its own.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Menu (Acting as Trainee): Home, Log an activity, My activities,
  MSF reports, My committee reviews, Export portfolio, My progress, My data rights. My committee reviews:
  Pre-graduation, Ratified, Graduate (programme complete) first, then Annual progression, Ratified, Satisfactory
  Progress; Views "View the 2026 S2 review before Paed Annual Review Panel, Pre-graduation" and "..., Annual
  progression". "2026 S2 pre-graduation review": Type "Pre-graduation review", Ratified, "Graduate (programme
  complete)", the rationale, "Present: Thandi Zulu (chair), Sarah Botha, David Naidoo, John van Rensburg (external)";
  the Appeal block with its reason box and Lodge appeal (not used); agenda of 13, each "Decided STAR #n." (#6 to #18).
  Home's "Open My authorisations": In force, 15 cards, each Issued 2026-12-01, "No expiry", no "No longer in force";
  PAED-001's certificate downloaded 12:13:30 SAST as star-certificate-PAED-001-1-fa2077ee.pdf (1 page, 73,298 bytes,
  SHA-256 fa2077ee10c7, the same bytes as 4.39's kept file): "Statement of Awarded Responsibility", "STAR #1", Active,
  "In force from 2026-12-01, with no expiry, as issued."; /Lang en-ZA, title "Lerato Molefe · STAR #1 · PAED-001 at
  level 5", fonts Source Sans 3 and Fraunces. No sideways scroll at 768 or 390 px. No mail (10 to 10).
Gap: T370 (Present reads Botha before Naidoo, not the Expect's order). known-task.

## Phase 5.B — The portfolio and its verification

### Step 5.9 — Dr Molefe exports her portfolio
Role: Trainee — Dr Lerato Molefe
Route: /portfolio/export
Do: Open Export portfolio from the menu. Check that the dates read her programme start, `J−3y`, and `D`, and export
  the PDF.
Expect: Export portfolio is lit in her menu and the page draws no trail (F4). It is headed "Export portfolio", under
  "A PDF of your portfolio for the dates you choose: your progress, your STARs, your committee's decisions and your
  activities.", and opens with the dates already set:
  - From date `J−3y`, with "Your programme started on `J−3y`.";
  - To date `D`, with "Today, on the South African calendar." (T325: never the server's date).
  Nothing under the dates says that the same dates give the same file (T405, Q18: the sentence is gone).
  After Export PDF the result stands above the form and takes the focus: "**Your portfolio exported:
  portfolio-<12 hex digits>.pdf.** The download should start automatically. Anyone holding the file can check it on
  Verify portfolio export.", where Verify portfolio export is a plain link to `/portfolio/verify`. The file downloads
  under that name. Its first page (R3-P01, the running form) reads "On <`D`>, Lerato Molefe is in training year 4 of
  the programme, which started on <`J−3y`>." (M1, the days written long), and "Record as on `D`" first in its facts
  (A1). Record it: Steps 5.10 and 5.12 must produce the same one.
Note: Every export in this phase is made on `D` with the same two dates. The PDF carries the record's day and no time,
  so the same data on the same day gives the same bytes (T078, B1). The journey is 2 presses and no field (Export
  portfolio, Export PDF). The Actual below is the T403 replay's, before flow 20 (T405), and quotes the sentence Q18
  removed; the next replay records its own.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Export portfolio from her menu (lit, no trail): headed "Export
  portfolio" under "A PDF of your portfolio for the dates you choose: your progress, your STARs, your committee's
  decisions and your activities.", From 2023-01-15 ("Your programme started on 2023-01-15.") and To 2026-12-01 ("Today,
  on the South African calendar."); no sentence about the same dates giving the same file. Export PDF at 12:15:58 SAST:
  the result above the form, focused: "Your portfolio exported: portfolio-63d73e400261.pdf. The download should start
  automatically. Anyone holding the file can check it on Verify portfolio export." (Verify portfolio export a plain
  link to /portfolio/verify). The file portfolio-63d73e400261.pdf (11 pages, 199,909 bytes, SHA-256 63d73e400261) kept
  for 5.10, 5.12, 5.13. Page 1: "On 1 December 2026, Lerato Molefe is in training year 4 of the programme, which
  started on 15 January 2023." and "Record as on 2026-12-01" first in its facts; metadata dates 2000-01-01, no time in
  the file (B1). No sideways scroll at 390 px. No mail (10 to 10).
Gap: none

### Step 5.10 — Prof Mbatha exports Dr Molefe's portfolio from her programme
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/trainees → /admin/trainees/edit → /portfolio/export/{TraineeUserId}
Do: Open Trainees and Dr Molefe's profile from Current trainees (its Edit, named "Edit Lerato Molefe's profile"). Press
  "Export Lerato Molefe's portfolio" in the page's header, and export with the dates the page opens on (`J−3y` and `D`).
Expect: The profile, "Lerato Molefe's programme", offers "Export Lerato Molefe's portfolio" in its header (F1). It
  opens the staff export, `/portfolio/export/<her user id>` (ExportTraineePortfolio), with Trainees lit:
  - the trail "Home › Trainees › Lerato Molefe's programme › Export portfolio", its third crumb a link back to her
    profile (M4);
  - the h1 and tab "Export Lerato Molefe's portfolio", under "Kgosi Kgari Teaching Hospital · Paediatric EPA
    Curriculum (11.1) · Training year 4";
  - From date `J−3y`, with "Lerato Molefe's programme started on `J−3y`.", and To date `D`, with "Today, on the South
    African calendar.".
  After Export PDF: "**Lerato Molefe's portfolio exported: portfolio-<12 hex digits>.pdf.** The download should start
  automatically. Anyone holding the file can check it on Verify portfolio export.", focused. The file has the same name
  as Dr Molefe's and is identical to it byte for byte. Compare the two with `fc /b`, or by their SHA-256.
Note: The journey is 4 presses and no field at 1280 (Trainees, Edit Lerato Molefe's profile, Export Lerato Molefe's
  portfolio, Export PDF), 5 at 390 with the menu first. Until T379 no page linked the staff export: the step took her
  user id from Users and typed the address, which named no trainee (F-5.10a, T314).
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Trainees, "Edit Lerato Molefe's profile"
  (/admin/trainees/edit?id=2): "Lerato Molefe's programme" (crumbs Home, Trainees); its header link "Export Lerato
  Molefe's portfolio" opened /portfolio/export/<her user id> with Trainees lit, the trail "Home › Trainees › Lerato
  Molefe's programme › Export portfolio" (the third crumb a link to /admin/trainees/edit?id=2), h1 and tab "Export
  Lerato Molefe's portfolio", "Kgosi Kgari Teaching Hospital · Paediatric EPA Curriculum (11.1) · Training year 4",
  From 2023-01-15 ("Lerato Molefe's programme started on 2023-01-15.") and To 2026-12-01 ("Today, on the South African
  calendar."). Export PDF at 12:16:02 SAST: "Lerato Molefe's portfolio exported: portfolio-63d73e400261.pdf. The
  download should start automatically. ...", focused; the same name, size (199,909 bytes) and SHA-256 (63d73e400261) as
  Dr Molefe's: one file. No sideways scroll at 768 or 390 px.
Gap: none

### Step 5.11 — Prof Mbatha reads the portfolio
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: n/a
Do: Open the PDF from Step 5.10 and read it through.
Expect: Page 1 is the title page (R3-P01, the running form), with no running header:
  - Kgosi Kgari Teaching Hospital, "PORTFOLIO", Lerato Molefe and "Paediatric EPA Curriculum (11.1) · Paediatrics /
    Paediatrics";
  - the running sentence "On <`D`>, Lerato Molefe is in training year 4 of the programme, which started on
    <`J−3y`>." (M1);
  - the facts, "Record as on `D`" first (A1), then Programme dates "From `J−3y` · Running · training year 4",
    Activities in this file "Encounters from `J−3y` to `D`", Not limited by the period "STARs, committee decisions and
    Multi-Source Feedback" (csN1), EPAs and entrustment scale "College of Paediatricians of South Africa (CPSA) · CPSA
    Paediatric Entrustment Scale v11.1", and Issued by Kgosi Kgari Teaching Hospital;
  - Contents, six sections, each with its count and its page: "1 Statements of Awarded Responsibility (STARs) · 15 in
    force on `D`, 1 no longer in force", "2 Committee decisions · 2 reviews", "3 Progress per EPA · 15 EPAs, as on `D`",
    "4 Activities · 9, in 6 instruments", "5 Multi-Source Feedback · 1 campaign, 8 responses" and "6 Audit trail · 25
    moves on the 9 activities, and who made each" (8, 5, 22 and 8 before T170's Step 3.17a);
  - "Checking this file", with the commands for Windows, macOS and Linux, "Every copy of this file checks the same way.
    A later export may be a different file, and checks on its own." and "Wombat's Verify page names people by their
    user ids, not by name; Kgosi Kgari Teaching Hospital can say whose they are." (M3 a).
  Every later page carries one running header, "Lerato Molefe · Portfolio · Kgosi Kgari Teaching Hospital", with
  "Activities `J−3y` to `D`" at its right. Every footer reads "Page n of m · Check this file at
  ‹base URL›/portfolio/verify with its SHA-256", with the Wombat mark and no generation time. The sections, in order:
  - "1 · Statements of Awarded Responsibility", its lead "Statements of Awarded Responsibility (STARs) are the
    committee's decisions about what the registrar is entrusted with. Each has its own certificate."; "In force on `D`
    (15)", a row per STAR (#1, #3 and #6 to #18) with its EPA, title, level by its label, Issued `D`, "No expiry" and
    "Decided at" review #1 or #7, then the key "Levels (CPSA Paediatric Entrustment Scale v11.1)" with levels 5 and 4;
    "No longer in force (1)", its lead "STARs that were superseded, revoked or passed their expiry stay on the record.
    None of them authorises anything.": STAR #2, PAED-010, 4, Superseded, since `D`, "Superseded by STAR #18, issued
    `D`, at level 5. Issued `D` at review #1; it would have expired on `D+20`.", then its own key "Levels (CPSA
    Paediatric Entrustment Scale v11.1)" with level 4 only.
  - "2 · Committee decisions", "Each ratified review of this record, newest first, with its status on `D` and any
    appeal against it." (A2): "Pre-graduation review · review #7", Ratified, "Graduate (programme complete)", its
    rationale, Panel, Review period, Scheduled, Present "Thandi Zulu (chair), David Naidoo, Sarah Botha, John van
    Rensburg (external)" (the chair, the members by name, the external member: T25), Self-assessment "Self-Assessment
    and Learning Plan (Paediatrics) #24 · Signed off · dated `D−1` · Mentor: Mohammed Patel" (T170), Ratified "`D` at hh:mm SAST by
    Thandi Zulu (chair)", the time of Step 5.6's ratification, and "STARs issued 13: STAR #6, #7, …, #18"; then
    "Annual progression review · review #1", Satisfactory Progress, the same Self-assessment and Present lines, Ratified "`D` at hh:mm SAST
    by Thandi Zulu (chair)", the time of Step 4.27's ratification, and "STARs issued 3: STAR #1, #2, #3".
  - "3 · Progress per EPA", its lead the running paragraph, "Targets as on the trainee's progress page on <`D`>
    (training year 4). Each period's count is every encounter credited in that whole semester or academic year, newest
    period first, back to the one containing <`J−3y`>, …"; each EPA with its target and its periods, newest first, a
    current period not yet met reading "… so far; ‹n› more by `<Y>`-12-31" (ISO, M4), December included (T429); the
    levels' key at the end.
  - "4 · Activities", "Every activity with an encounter from `J−3y` to `D`, by instrument, each in its state on `D`."
    (A2): each instrument "‹name› · ‹n›", each card "#n · Completed · encounter ‹date›" with its form's sections and
    people by name; the two MSF records one line each, "#22 · Recorded · encounter `D` · evidence for PAED-010 · the
    campaign's report is in section 5, page ‹p›" and #23 for PAED-012; the self-assessment's card, "#24 · Signed off ·
    encounter `D−1`" (T170); the levels' key at the end (T6).
  - "5 · Multi-Source Feedback", once: the lead "This section holds aggregate reports only. No respondent is named;
    comments are listed without attribution." (M2), "Default MSF · campaign #1" with its window, Closed, Released by
    Pieter Smit, Responses 8 and Evidence for PAED-010, PAED-012, the coordinator narrative, then Consultant and Nurse,
    each "Average ‹x› of 5 (3 ratings)" (A3), and "Respondent groups with fewer than 3 responses are not shown, to
    protect the respondents' anonymity."
  - "6 · Audit trail", "Every move on the activities in this file, in the order made, and who made it.": Activity, #,
    From, To, Action, By (a name) and When (`D` hh:mm SAST); then the end box, "End of the portfolio", "This is the
    portfolio of Lerato Molefe, issued by Kgosi Kgari Teaching Hospital: the activities with encounters from `J−3y` to
    `D`, and the whole record of STARs, committee decisions and Multi-Source Feedback. This file has ‹m› pages.",
    "Every copy of this file checks the same way at ‹base URL›/portfolio/verify." and "A later export may be a
    different file, and checks on its own."
  The replay records the page count and the contents' page numbers (M4): no board gives them.
Note: In "Progress per EPA", the periods before the scenario's evidence (which starts in Act 3) read short. That comes
  from the scenario's data and is not a gap. Each time is named by the move it records (csS7); the T403 replay's were
  08:02 (Step 5.6) and 07:33 (Step 4.27). T405's render sweep, on the T403 database, made this file 11 pages, its
  contents 2, 3, 3, 7, 10 and 10. The Actual below is the T403 replay's, before flow 20 (T405), and reads the old
  layout; the next replay records its own.
  The Actual below predates T429 (semester 2 and the year end on 31 December; no December notice); the next replay records its own.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): portfolio-63d73e400261.pdf read whole (PyMuPDF): 11 pages,
  /Lang en-ZA, title "Lerato Molefe · Portfolio · Kgosi Kgari Teaching Hospital", fonts Source Sans 3 (Regular,
  Semibold, Bold), Fraunces and Source Code Pro (the commands, as the build contracts set), no GUID. Page 1, no running
  header: Kgosi Kgari Teaching Hospital, PORTFOLIO, Lerato Molefe, "Paediatric EPA Curriculum (11.1) · Paediatrics /
  Paediatrics", "On 1 December 2026, Lerato Molefe is in training year 4 of the programme, which started on 15 January
  2023."; facts Record as on 2026-12-01, Programme dates "From 2023-01-15 · Running · training year 4", Activities in
  this file "Encounters from 2023-01-15 to 2026-12-01", Not limited by the period "STARs, committee decisions and
  Multi-Source Feedback", EPAs and entrustment scale "College of Paediatricians of South Africa (CPSA) · CPSA
  Paediatric Entrustment Scale v11.1", Issued by Kgosi Kgari Teaching Hospital; Contents "1 ... · 15 in force on
  2026-12-01, 1 no longer in force" 2, "2 Committee decisions · 2 reviews" 3, "3 Progress per EPA · 15 EPAs, as on
  2026-12-01" 3, "4 Activities · 8, in 5 instruments" 7, "5 Multi-Source Feedback · 1 campaign, 8 responses" 10, "6
  Audit trail · 22 moves on the 8 activities, and who made each" 10 (the sweep's 2, 3, 3, 7, 10, 10 and 11 pages);
  "Checking this file" with the Windows, macOS and Linux commands, "Every copy of this file checks the same way. A
  later export may be a different file, and checks on its own." and "Wombat’s Verify page names people by their user
  ids, not by name; Kgosi Kgari Teaching Hospital can say whose they are." Pages 2 to 11 each one header "Lerato Molefe
  · Portfolio · Kgosi Kgari Teaching Hospital" with "Activities 2023-01-15 to 2026-12-01" at its right; all 11 footers
  on one line "Page n of 11 · Check this file at http://localhost:5186/portfolio/verify with its SHA-256" with the
  Wombat mark, no time. Section 1: the lead as quoted; "In force on 2026-12-01 (15)", #1, #6 to #18 (PAED-010 #18) and
  #3, each Issued 2026-12-01, "No expiry", review #1 or #7; key levels 5 and 4; "No longer in force (1)" with its lead:
  #2, PAED-010, 4, Superseded, 2026-12-01, "Superseded by STAR #18, issued 2026-12-01, at level 5. Issued 2026-12-01 at
  review #1; it would have expired on 2026-12-21.", its key level 4 only. Section 2 (A2's lead): "Pre-graduation review
  · review #7", Ratified, Graduate (programme complete), the rationale, Panel, Review period 2023-01-15 to 2026-12-31,
  Scheduled 2026-12-01, Present "Thandi Zulu (chair), David Naidoo, Sarah Botha, John van Rensburg (external)",
  Ratified "2026-12-01 at 12:11 SAST by Thandi Zulu (chair)" (5.6), "13: STAR #6, #7, ..., #18"; then review #1,
  Satisfactory Progress, the same Present, "2026-12-01 at 11:46 SAST by Thandi Zulu (chair)" (4.27), "3: STAR #1, #2,
  #3". Section 3: "Targets as on the trainee’s progress page on 1 December 2026 (training year 4). ... back to the one
  containing 15 January 2023, ..."; eight periods per EPA, newest first; D is in December, so a current period not met
  reads D40's form "0 of 3 so far; 3 more, and encounters in December still count towards Semester 2, 2026", not "‹n›
  more by 2026-11-30"; the key at the end. Section 4: "Every activity with an encounter from 2023-01-15 to 2026-12-01,
  by instrument, each in its state on 2026-12-01."; Case-Based Discussion · 2, Direct Observation · 1, DOPS · 1,
  Mini-CEX · 2, each card "#n · Completed · encounter ‹date›" with Request, Entrustment, Feedback and people by name;
  Multi-Source Feedback · 2: "#22 · Recorded · encounter 2026-11-29 · evidence for PAED-010 · the campaign’s report is
  in section 5, page 10" and #23 for PAED-012 (act 3's day); the key. Section 5 once: the M2 lead, "Default MSF ·
  campaign #1", Window 2026-11-29 to 2026-12-13, Closed, Released "2026-11-29 07:17 SAST by Pieter Smit", Responses 8,
  Evidence for PAED-010, PAED-012, the narrative, Consultant "Average 4.0 of 5 (3 ratings)", Nurse "Average 4.3 of 5 (3
  ratings)", and the fewer-than-3 line. Section 6: its lead, Activity, #, From, To, Action, By, When, 22 rows (names,
  "2026-11-29 06:05 SAST" ...); the end box "End of the portfolio", "... This file has 11 pages.", "Every copy of this
  file checks the same way at http://localhost:5186/portfolio/verify." and "A later export may be a different file, and
  checks on its own." Seen at 110 dpi (pages 1, 2, 3, 9, 10, 11): footers one line, no heading alone at a page foot, no
  row split, the end box with the audit trail's last rows.
Gap: none (runbook-wrong in the replay: the Expect gave only "‹n› more by `<Y>`-11-30", and a December `D` prints
  D40's form; the Expect names both since, T405)

### Step 5.12 — Mr Smit reproduces the export
Role: Coordinator — Mr Pieter Smit
Route: /committee/reviews → /committee/reviews/{ReviewId:int} → /portfolio/export/{TraineeUserId}
Do: Open Committee reviews and Dr Molefe's pre-graduation review ("Lerato Molefe · 2026 S2", Pre-graduation). Press
  "Export Lerato Molefe's portfolio" in the review's header, and export with the dates the page opens on.
Expect: The review page offers "Export Lerato Molefe's portfolio" in its header, apart from "Lerato Molefe's progress"
  in its subtitle (F1), because a coordinator of her institution oversees her (T079, T101; the export command's own
  check, `MayExport`). The staff export opens with Programme trainees lit, the trail "Home › Programme trainees › Lerato
  Molefe › Export portfolio" (its third crumb her programme page, `/programme/trainees/<her profile id>`; M4, Q27), the
  h1 "Export Lerato Molefe's portfolio", the subtitle and dates as in Step 5.10. The result names the file as there: the
  same name as those from Steps 5.9 and 5.10, identical to both byte for byte.
Note: The journey is 4 presses and no field at 1280 (Committee reviews, the review, Export Lerato Molefe's portfolio,
  Export PDF), 5 at 390. Until T379 no page a coordinator could open linked the export, and he typed its address with
  her user id (F-5.10a, T314).
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Committee reviews, "Open the 2026 S2 review of Lerato Molefe
  before Paed Annual Review Panel, Pre-graduation": the header offers "Export Lerato Molefe's portfolio", apart from
  "Lerato Molefe's progress" (/programme/trainees/2) in the subtitle. It opened /portfolio/export/<her user id> with
  Programme trainees lit, the trail "Home › Programme trainees › Lerato Molefe › Export portfolio" (third crumb
  /programme/trainees/2), h1 "Export Lerato Molefe's portfolio", the subtitle and dates as in 5.10. Export PDF at
  12:16:06 SAST: "Lerato Molefe's portfolio exported: portfolio-63d73e400261.pdf. ...", focused; the same name, size
  and SHA-256 (63d73e400261) as 5.9 and 5.10: one file three times. No sideways scroll at 390 px.
Gap: none

### Step 5.13 — A verifier checks the genuine PDF
Role: Anonymous — a credentialing officer at Dr Molefe's new hospital
Route: /portfolio/verify
Do: In a private window, without signing in, open the verification page. Compute the SHA-256 of the PDF that Dr Molefe
  sent (`certutil -hashfile <file> SHA256`, or `sha256sum`, both of which print it in lower case), enter it and press
  Verify. Do the same for Mr Smit's copy. Then verify the same hash in upper case, as PowerShell's `Get-FileHash`
  prints it.
Expect: The page works signed out, as a static page, under the signed-out bar: the brand and Sign in, and no menu. It
  reads "Check whether a portfolio, a certificate or a data-export summary was produced by Wombat, without signing
  in." (Q12); its field, "Content hash (SHA-256)", has no
  placeholder and the help "The file's SHA-256: 64 hexadecimal digits, computed on your computer from the PDF you were
  sent. Upper or lower case, and spaces or line breaks in it, are accepted.", over the commands for Windows, macOS and
  Linux. Verifying loads the page's own address with the hash in it (`?hash=…&check=1`). The answer stands above the
  form and takes the focus: "**Export verified.** Wombat generated this PDF: its content is byte for byte an export
  Wombat recorded.", then:
  - First generated `D` hh:mm SAST, the time of Step 5.9's export on the South African clock, never UTC (T325);
  - Exported "3 times, the last on `D` hh:mm SAST" (Steps 5.9, 5.10 and 5.12 made the same file);
  - Trainee and First exported by, both Dr Molefe's user id, never a name (DESIGN: the anonymous page must not disclose
    a name), under "People are shown by their Wombat user ids, never by name. The institution that issued the
    document can say whose they are." (M3 b: one note for every kind);
  - Filter `J−3y` to `D`;
  - File, the name that all three downloads carry.
  Mr Smit's copy has the same SHA-256 and gets the same answer. So does the hash in upper case, kept in the field as
  typed (T313).
Note: The PDF prints no hash, and the field no longer says that it does (T287's verify item). The file name carries
  only the first 12 hex digits: those alone are refused under the field, "This is not a SHA-256 hash: it has 12
  characters, and a SHA-256 hash has 64 hexadecimal digits (0 to 9, a to f). The 12 in a file's name are only its
  start." (R3-V06). The check needs the file's whole SHA-256. Each check is 1 press and 2 fields. The Actual below is
  the T403 replay's, before flow 20's subtitle and note (T405); the next replay records its own.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Signed out, in a fresh context, /portfolio/verify under the
  signed-out bar (Wombat, Sign in, no menu): "Check whether a portfolio, a certificate or a data-export summary was
  produced by Wombat, without signing in."; field "Content hash (SHA-256)", no placeholder, help "The file's SHA-256:
  64 hexadecimal digits, computed on your computer from the PDF you were sent. Upper or lower case, and spaces or line
  breaks in it, are accepted." over the Windows, macOS and Linux commands. The lower-case hash of 5.9's file went to
  ?hash=…&check=1; the answer above the form, focused: "Export verified. Wombat generated this PDF: its content is byte
  for byte an export Wombat recorded."; First generated 2026-12-01 12:15 SAST; Exported "3 times, the last on
  2026-12-01 12:16 SAST"; Trainee and First exported by both her user id (fcbd1bec-…), never a name, under "People are
  shown by their Wombat user ids, never by name. The institution that issued the document can say whose they are.";
  Filter 2023-01-15 to 2026-12-01; File portfolio-63d73e400261.pdf. Mr Smit's copy (same hash) the same answer. The
  upper-case hash verified and stayed as typed (63D73E400261...); with a space every 8 characters, verified too. The 12
  digits alone: "This is not a SHA-256 hash: it has 12 characters, and a SHA-256 hash has 64 hexadecimal digits (0 to
  9, a to f). The 12 in a file's name are only its start." under the field, aria-invalid, focus on it. At 390 px
  nothing scrolls sideways and no control in main is under 44 px.
Gap: none

### Step 5.14 — The verifier checks a tampered copy
Role: Anonymous — a credentialing officer at Dr Molefe's new hospital
Route: /portfolio/verify
Do: Change one byte in a copy of the PDF, compute the copy's SHA-256 and verify it. Then press Verify with only spaces
  in the field.
Expect: The tampered copy gets, above the form and focused, "**No matching file found.** This hash does not
  correspond to any PDF generated by this system. One changed byte changes the whole hash: check that it was computed
  from the file you were sent." (csS11: the same words for every kind of file). The press with only spaces gets no
  answer: "Enter the content hash to check." stands under the field, which is marked invalid, names the refusal first
  and takes the focus (`autofocus`, N4, N15). Neither leads to an error page.
Note: The Actual below is the T403 replay's, before csS11 renamed the answer (T405, flow 20); the next replay records
  its own.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): A copy of 5.9's file with one byte changed (SHA-256
  e69619518c0d) went to ?hash=…&check=1: above the form, focused: "No matching file found. This hash does not
  correspond to any PDF generated by this system. One changed byte changes the whole hash: check that it was computed
  from the file you were sent." Five spaces: "Enter the content hash to check." under the field, aria-invalid true,
  aria-describedby naming the refusal first (hash-e), the focus on the field. Neither reached an error page; the page
  stayed signed out.
Gap: none

### Step 5.14a — The verifier checks a STAR certificate that is no longer in force
Role: Anonymous — the credentialing officer of Step 5.13
Route: /portfolio/verify
Do: In a private window, without signing in, compute the SHA-256 of the PAED-010 certificate that Prof Mbatha
  downloaded at Step 4.35 (`star-certificate-PAED-010-2-<8 hex digits>.pdf`, the file the replay keeps), enter it and
  press Verify.
Expect: The answer stands above the form and takes the focus: "**Certificate verified.** Wombat generated this PDF: its
  content is byte for byte a certificate Wombat recorded." Under it a warning alert: "**STAR #2 is no longer in
  force.** Superseded by STAR #18, issued `D`." (Q11, Q16: the file is genuine, and its STAR's status is today's, not
  the file's). Then:
  - STAR, "#2";
  - Trainee, Dr Molefe's user id;
  - First downloaded, `D` hh:mm SAST, the time of Step 4.35's download on the South African clock (T325);
  - Downloaded, "Once", or "‹n› times, the last on `D` hh:mm SAST" if a later step downloaded the same file (the
    replay records which);
  - File, `star-certificate-PAED-010-2-<8 hex digits>.pdf`;
  - under them, "People are shown by their Wombat user ids, never by name. The institution that issued the document can
    say whose they are." (M3 b).
  Never a name, and never a reason. The page's subtitle reads as in Step 5.13.
Note: Since T405 (flow 20, Q8) each certificate download records its file's hash and kind, which is what this step
  checks. The file itself still reads Active, as issued; its box sends the reader here for its status now (Q17).
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Signed out, in a fresh context, the kept 4.35 file
  star-certificate-PAED-010-2-1379c444.pdf (SHA-256 1379c4449d50, as kept) entered in lower case; subtitle as in 5.13.
  The answer above the form, focused: "Certificate verified. Wombat generated this PDF: its content is byte for byte a
  certificate Wombat recorded." (alert-success), then the warning alert "STAR #2 is no longer in force. Superseded by
  STAR #18, issued 2026-12-01."; under them STAR "#2", Trainee her user id (fcbd1bec-…), First downloaded "2026-12-01
  11:52 SAST" (4.35's download, 11:52:11), Downloaded "Once" (no later step downloaded that file), File
  star-certificate-PAED-010-2-1379c444.pdf, then "People are shown by their Wombat user ids, never by name. The
  institution that issued the document can say whose they are." No name, no reason. No sideways scroll at 390 px. No
  mail (10 to 10).
Gap: none

## Phase 5.C — The programme ends

### Step 5.15 — Dr Molefe leaves My progress open
Role: Trainee — Dr Lerato Molefe
Route: /account/login → /account/login/submit → / → /portfolio/progress
Do: In her own browser, sign in and open My progress. Leave the tab open through Step 5.19.
Expect: The page shows her programme as still running:
  - "This period", with "1 of 10" over "EPAs met this semester" and "0 of 5" over "EPAs met in 2026";
  - Your EPAs, each EPA's count for the window containing `D` with its bar, and every STAR "At or above", at 5 or 4;
  - "Entrustment against Annexure A", "15 at or above · 0 below · 0 with no decision, of 15 EPAs", with the exit rule
    met as in Step 5.6: "15 of 15 EPAs at their exit level by STAR decision (level 5: 9 of 9 · level 4: 6 of 6). Every
    EPA is at its exit level.";
  - the period before each window, and her rating trajectories, on each EPA's page (T355), not on My progress.
  Nothing says that her programme has ended.
Note: The Actual below predates T429 (semester 2 and the year end on 31 December; no December notice); the next replay records its own.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Dr Molefe signed in in her own browser context and opened My
  progress from the menu; the script kept the tab open through Step 5.19. "Training year 4 · Semester 2, 2026", under
  "The 2026 academic year ended on 2026-11-30. Encounters observed in December still count towards semester 2, 2026 and
  your 2026 yearly targets. Semester 1, 2027 starts on 2027-01-01." (D is in December); This period "1 of 10" "EPAs met
  this semester", "0 of 5" "EPAs met in 2026"; Your EPAs: 15 rows, each with its count for the window holding D ("3 of
  3 this semester" / "Target met for Semester 2, 2026." on PAED-001, "3 more; encounters in December still count
  towards Semester 2, 2026." and the like on the others), every STAR "At or above 5" or "At or above 4". "Entrustment
  against Annexure A": "15 at or above · 0 below · 0 with no decision, of 15 EPAs" and "15 of 15 EPAs at their exit
  level by STAR decision (level 5: 9 of 9 · level 4: 6 of 6). Every EPA is at its exit level." No trajectory and no
  period before on My progress. Nothing says her programme has ended.
Gap: none

### Step 5.16 — Prof Mbatha tries to record the story's graduation day
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/trainees → /admin/trainees/edit
Do: Open Dr Molefe's profile from Current trainees (Edit Lerato Molefe's profile). Set the last day in the programme to
  the story's graduation day, `J+1y−1d`, and press Mark complete….
Expect: The page is "Lerato Molefe's programme" (h1, tab and last crumb, under Trainees), with "Update curriculum and
  completion details for this trainee." under it and "Export Lerato Molefe's portfolio" in its header; there is no
  Back to trainees (Q7). Its summary reads Status Active, Training year "Training year 4" (T306) and Email
  molefe@kgk.wombat.local, with no "Name:" row; then Profile details with Save profile; then the section "End this
  programme":
  - "The last committee decision: Graduate (programme complete), Pre-graduation review, ratified `D`." (Q13; it gates
    nothing);
  - "Last day in the programme", required, opening on `D`, with the help "The graduation day, or the last day of a
    registrar who leaves without completing. It cannot be after today, and it cannot be changed afterwards. The period
    it falls in holds no target unless the day is in that period's last month, and encounters observed after it count
    towards nothing in this programme, even those already counted.";
  - "A graduation: archives the profile, removes the Trainee role and sends Lerato Molefe a graduation email." beside
    Mark complete…, and "A withdrawal: archives the profile and removes the Trainee role. No email is sent." beside
    Deactivate….
  Mark complete… with `J+1y−1d` opens no dialog (Q21): "The last day cannot be after today (`D`)." (`D` as yyyy-MM-dd)
  stands under the field, read at once (`role="alert"`), the field marked invalid with the focus in it and
  `J+1y−1d` kept. Nothing is sent; the profile is still Active.
Note: The summary's Training year is T306's, in Current trainees' words. The Actual below predates T306; the next
  replay records its own.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Trainees: "Waiting to be admitted" ("Nobody is waiting to be
  admitted.") and "Current trainees", "5 current"; "Completed and closed": "No programme has ended yet." "Edit Lerato
  Molefe's profile" (/admin/trainees/edit?id=2): h1 and tab "Lerato Molefe's programme", crumbs Home, Trainees, Lerato
  Molefe's programme, Trainees lit; "Update curriculum and completion details for this trainee."; header link "Export
  Lerato Molefe's portfolio"; no Back to trainees; Status Active, Email molefe@kgk.wombat.local, no "Name:" row;
  Profile details with Save profile; "End this programme": "The last committee decision: Graduate (programme complete),
  Pre-graduation review, ratified 2026-12-01."; "Last day in the programme *" (required) opening on 2026-12-01 with the
  help as the Expect quotes; "A graduation: archives the profile, removes the Trainee role and sends Lerato Molefe a
  graduation email." beside Mark complete…; "A withdrawal: archives the profile and removes the Trainee role. No email
  is sent." beside Deactivate…. With 2027-01-14, Mark complete… opened no dialog: "The last day cannot be after today
  (2026-12-01)." under the field (role="alert"), aria-invalid true, aria-describedby naming the refusal first, the
  focus in the field, 2027-01-14 kept; Status still Active; no mail (10 to 10). No sideways scroll at 768 or 390 px; no
  control in main under 44 px at 390.
Gap: none

### Step 5.17 — Prof Mbatha marks Dr Molefe's programme complete on `D`
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/trainees/edit → /admin/trainees → /admin/users → /admin/users/{UserId}
Do: Set the last day to `D`, press Mark complete… and, in its dialog, Mark complete. Then open Trainees from the menu,
  and open Dr Molefe in Users. On her page, press Add a role…, read it and press Cancel.
Expect: The dialog, "Mark Lerato Molefe's programme complete?", opens on Cancel and reads "Record `D` as Lerato
  Molefe's graduation day? The profile is archived, the Trainee role is removed and a graduation email is sent to
  molefe@kgk.wombat.local.", "Encounters observed after that day will count towards nothing in this programme,
  including any already counted. Lerato Molefe keeps the record, read-only, and can still export the portfolio." (no
  count: nothing of hers is observed after `D`) and "The day cannot be changed afterwards, and this cannot be
  undone.", with Mark complete as its primary. Confirmed:
  - "**Trainee marked complete.** The Trainee role has been removed and a graduation email sent." stands at the top
    and takes the focus, with no count sentence, since nothing was taken back (M2).
  - The page keeps its h1, "Lerato Molefe's programme", and its header action; its subtitle reads "The record of a
    programme that has ended.". The summary has one Status row, the badge Completed and `D`, then Training year
    "Training year 4 when it ended" (T306), then Email; no "Name:" row and no "Trainee summary" heading (T6).
  - End this programme is gone. Profile details read as a list under "This programme has ended, so its record is
    archived and cannot be changed.": Curriculum Paediatric EPA Curriculum (11.1), Programme start date `J−3y`,
    Expected completion date `J+1y−1d`. There are no inputs, no Save profile and no Back to trainees (T305).
  - "The account" reads "Lerato Molefe holds no role now, and can still sign in to read the record, export the
    portfolio and download the STAR certificates.", with "Open Lerato Molefe's user page".
  - On Trainees she is no longer under Current trainees ("4 current"). "Completed and closed", "1 ended", under
    "Programmes that have ended, the latest end first. An ended record is read-only.", lists her row: Lerato Molefe;
    Paediatric EPA Curriculum (11.1) over Paediatrics; `J−3y` to `D` over "Training year 4 when it ended"; Completed
    `D`; and View, named "View Lerato Molefe's record", which opens her ended record (no Edit).
  - Her user page's Roles and scope says "**Lerato Molefe holds no role: they completed the programme on `D`.** They can
    still sign in to read their training record (My progress) and their data rights." (T376, S2, Q13; D54), and its Add
    a role… offers the six staff roles and no Trainee (T303). Under it, an outline "Admit to a programme…", named "Admit
    Lerato Molefe to a programme", links to Admit Lerato Molefe (D61, T374): she has no running programme now. On Users
    her Roles cell reads "No role" over "A completed or withdrawn registrar keeps an account and its records."
  - No credit is taken back, because nothing of hers is observed after `D` (T281; Step 5.27 shows a take-back).
Note: The completion runs under the trainee credit lock (T281), so any completion of hers that is in flight is waited
  for first. The Actual below predates T306; the next replay records its own. The Actual below predates T374; the next
  replay records its own. Marking complete is 4 presses and no field at 1280 (Trainees, Edit Lerato Molefe's profile, Mark
  complete…, Mark complete), 5 at 390.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Last day 2026-12-01, Mark complete…: "Mark Lerato Molefe's
  programme complete?": "Record 2026-12-01 as Lerato Molefe's graduation day? The profile is archived, the Trainee role
  is removed and a graduation email is sent to molefe@kgk.wombat.local.", "Encounters observed after that day will
  count towards nothing in this programme, including any already counted. Lerato Molefe keeps the record, read-only,
  and can still export the portfolio." (no count), "The day cannot be changed afterwards, and this cannot be undone.";
  Cancel focused, Mark complete primary. Confirmed 12:19:30 SAST: "Trainee marked complete. The Trainee role has been
  removed and a graduation email sent." at the top, focused, no count sentence; h1 kept, subtitle "The record of a
  programme that has ended.", Export in the header; Status "Completed 2026-12-01", Email; no "Name:" row or "Trainee
  summary"; "This programme has ended, so its record is archived and cannot be changed." over Curriculum Paediatric EPA
  Curriculum (11.1), Programme start date 2023-01-15, Expected completion date 2027-01-14, as text; no input, no Save
  profile; "The account": "Lerato Molefe holds no role now, and can still sign in to read the record, export the
  portfolio and download the STAR certificates." with "Open Lerato Molefe's user page". Trainees: "4 current";
  "Completed and closed", "1 ended", "Programmes that have ended, the latest end first. An ended record is read-only.",
  row Lerato Molefe, Paediatric EPA Curriculum (11.1) over Paediatrics, "2023-01-15 to 2026-12-01" over "Training year
  4 when it ended", "Completed 2026-12-01", View named "View Lerato Molefe's record" (opens her ended record, no input,
  no Edit). Users: Roles "No role" over "A completed or withdrawn registrar keeps an account and its records." Her
  page: "Lerato Molefe holds no role: they completed the programme on 2026-12-01. They can still sign in to read their
  training record (My progress) and their data rights."; Add a role… offers Institutional admin, Speciality admin,
  Sub-speciality admin, Coordinator, Committee member, Assessor, and "Trainee is not offered: a registrar becomes a
  trainee only when admitted, from Trainees with 'Admit…'."; Cancel (focus back on Add a role…). Nothing of hers is
  observed after D: nothing taken back.
Gap: none

### Step 5.18 — Dr Molefe is emailed
Role: System — the graduation email sent by Mark complete
Route: n/a
Do: Read the SMTP sink for the mail sent in Step 5.17.
Expect: There is one email to `molefe@kgk.wombat.local` with the subject "Congratulations on completing Paediatric EPA
  Curriculum" (R3-S01), sent through the account notices, so a deactivated account would get none (T403, Q13). It
  reads "Dear Lerato Molefe," and "Congratulations on completing your training programme, Paediatric EPA Curriculum, as
  of `D`.", then
  reads "Your record of the programme stays in Wombat, read-only. Sign in to read it on My progress, to export your
  portfolio, and to download the certificate of any STAR issued to you.", with "Open My progress" linking
  `/portfolio/progress` under the configured base URL (in the text part, "Open My progress:" with the link on its own
  line under it). It does not say that the committee has ratified the final entrustment decisions, which Mark complete
  never checks (Q12, Q13).
Actual (2026-12-01, T405 replay, wombat_scenario_t405): One mail in the window (10 to 11): 11 →
  molefe@kgk.wombat.local, "Congratulations on completing Paediatric EPA Curriculum", 12:19:29 SAST (tags: graduation),
  sent through the account notices (CompleteTraineeProfile's _notices.SendAsync); From Wombat <noreply@wombat.local>,
  no Reply-To, img 0, remote 0; h1 "Your programme is complete", preheader "Your record stays in Wombat, read-only.";
  "Dear Lerato Molefe,", "Congratulations on completing your training programme, Paediatric EPA Curriculum, as of
  2026-12-01.", "Your record of the programme stays in Wombat, read-only. Sign in to read it on My progress, to export
  your portfolio, and to download the certificate of any STAR issued to you.", Open My progress →
  http://localhost:5186/portfolio/progress, "We wish you every success in the next stage of your career.", footer "You
  got this email because your programme in Wombat was marked complete."; the text part "Open My progress:" with the
  link on its own line; Links agree True. Nothing about the committee ratifying. Where it lands: opened signed in as
  her (5.20), /portfolio/progress, her ended record.
Gap: none

### Step 5.19 — Dr Molefe's open session ends
Role: Former trainee (no role; a trainee record) — Dr Lerato Molefe
Route: /portfolio/progress → /account/session-ended → /account/login
Do: Go back to the tab left open at Step 5.15 and wait up to a minute.
Expect: Removing her role changed her account's security stamp. The session check, which runs once a minute, ends the
  session: the tab reloads to the sign-in page, which says "Your session has ended. Sign in again.", an information
  notice. Nothing she had open still acts as a Trainee.
  The address is the bare `/account/login` (only `returnUrl` follows it), the notice travelling in a one-time cookie
  (T341); a reload shows the plain page.
Note: The Actual below is the T405 replay's, before T341; the next replay records its own.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): The tab held open since Step 5.15 went to
  /account/login?error=SessionEnded&returnUrl=%2Fportfolio%2Fprogress at 12:20:22 SAST, 51 s after Mark complete,
  reading "Your session has ended. Sign in again." (alert-info) above the sign-in form; nothing of the Trainee page
  remained.
Gap: none

## Phase 5.D — The graduate's record

### Step 5.20 — Dr Molefe signs in again and reads her record
Role: Former trainee (no role; a trainee record) — Dr Lerato Molefe
Route: /account/login → /account/login/submit → /portfolio/progress
Do: Sign in from the page that Step 5.19 left her on. She is returned to My progress. Read it.
Expect: Her trainee record admits her to the page (T252, `TraineeOrFormerTrainee`).
  - Its subtitle reads "Your record of the programme you ended: what your curriculum held you to in each period.".
    Under the notice, the line "Your record:" links My authorisations and My activities, her record's other pages
    (T379, S8; My authorisations because a STAR was issued to her).
  - An information notice reads "You completed your programme on `D`. This page is your record of it and is read-only:
    no target applies to you any more.", followed by D49's rule. Every date on the page is ISO, `YYYY-MM-DD` (T355, D1).
  - A "Your programme" card gives her start date, Completed `D`, and training year 4 as the year the programme ended.
  - Each EPA's card, its code a link to its page, lists its periods, newest first. The period holding `D` reads "no
    target (your programme ended part-way through) · n recorded", and the earlier periods read as met or short.
  - There are no progress bars.
  - The standing reads the year her programme ended in, "You completed your programme on `D`, in training year 4 …",
    with the exit rule met.
  - Her trajectories are on each EPA's page, which reads as her record does: every period listed, and no "n more by"
    (T355). PAED-001's Entrustment now offers Open My authorisations to her too (Q2, R3-R03).
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Signing in on the session-ended page returned her to
  /portfolio/progress (My progress lit, no trail). Subtitle "Your record of the programme you ended: what your
  curriculum held you to in each period."; the information notice "You completed your programme on 2026-12-01. This
  page is your record of it and is read-only: no target applies to you any more. A period your programme ended in
  before that period's last month has no target, and no period after it is listed."; then "Your record:" linking My
  authorisations and My activities. "Your programme": Started 2023-01-15, Completed 2026-12-01, "4 when your programme
  ended". Each EPA card's code links to its page; periods newest first. D is in December, in Semester 2's window after
  its last month (the act's clock note, D49), so the period holding D keeps its target: "Semester 2, 2026 3 of 3 so
  far, met; 2 at the minimum level when observed" (PAED-001; "0 of 3 so far" on most others), earlier periods "0 of 3,
  3 short". No progress bar; every date ISO. Standing: "You completed your programme on 2026-12-01, in training year 4,
  so the targets shown are that year's. ...", "15 at or above · 0 below · 0 with no decision, of 15 EPAs", "15 of 15
  EPAs ... Every EPA is at its exit level." PAED-001's page: eight periods the same way, "Training year 4: level 5, the
  minimum each encounter is judged against and your STAR's target.", Entrustment 5 "At or above", Issued 2026-12-01,
  "Exit level 5 · reached", "Open My authorisations", the trajectory; no "more by". 5.18's mail link, opened as her,
  lands on My progress. No sideways scroll at 390 or 768 px.
Gap: none (the period holding D reads its target because D is in that period's December: the act's clock note)

### Step 5.21 — What her home page and menu offer a graduate
Role: Former trainee (no role; a trainee record) — Dr Lerato Molefe
Route: /
Do: Open Home and read the menu.
Expect: The sidebar has no "Acting as" head, since she holds no role, and the menu offers Home, then My progress,
  My committee reviews, Export portfolio and My data rights under the rule, and nothing else (DESIGN § The NavMenu, D8,
  T252; Q2; T403 B1). The top
  bar names her, "Lerato Molefe", with Sign out. Home has no subtitle and one emphasised card, "Your training record"
  (dates ISO, T355):
  - "You completed your programme on `D`." and "Your record is kept, read-only: no target applies to you any more.";
  - then the record's four pages, each its title as the link with a line under it: My progress, "Every period of your
    programme, to training year 4, and your standing against Annexure A."; My authorisations, "Your 15 STARs in force,
    each with its certificate to download."; My activities, "Every activity you filed or that was filed about you,
    read-only."; Export portfolio, "A PDF of your record. Anyone holding it can check it on Verify portfolio export.".
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Home: no "Acting as" head; the sidebar holds Home, then My
  progress, My committee reviews, Export portfolio and My data rights, nothing else; the top bar reads "Lerato Molefe"
  with Sign out. No subtitle; one emphasised card (detail-card--emphasis), "Your training record": "You completed your
  programme on 2026-12-01." and "Your record is kept, read-only: no target applies to you any more.", then four links,
  each with its line: My progress "Every period of your programme, to training year 4, and your standing against
  Annexure A."; My authorisations "Your 15 STARs in force, each with its certificate to download."; My activities
  "Every activity you filed or that was filed about you, read-only."; Export portfolio "A PDF of your record. Anyone
  holding it can check it on Verify portfolio export." At 390 px the bar reads Wombat and Menu, nothing scrolls
  sideways and no control in main is under 44 px.
Gap: none

### Step 5.22 — What a graduate can no longer open
Role: Former trainee (no role; a trainee record) — Dr Lerato Molefe
Route: /committee/my-reviews → /committee/my-reviews/{ReviewId:int} → /portfolio/authorisations → /msf/my-reports → /access-denied → /activities/new → /access-denied
Do: Open My committee reviews from her menu, and View the pre-graduation review. Then type the addresses of My
  authorisations and MSF reports in turn, and then the address of the new-activity page.
Expect: My committee reviews opens (T403, Q18: its policy is `TraineeOrFormerTrainee`, as My progress's) from her menu,
  lit, with no trail (B1), listing Dr Molefe's two reviews newest first: the pre-graduation review, Ratified, Graduate
  (programme complete), then the annual progression review, Ratified, Satisfactory Progress, each with View. So the
  link in Step 5.6's mail still opens. The pre-graduation review opens under "Home › My committee reviews", Ratified,
  and its Appeal section offers no lodge block, no reason box and no Lodge appeal, only "Only a registrar in training
  can lodge an appeal." (T403, B2: lodging still needs the Trainee role). MSF reports opens (T404: its policy is
  `TraineeOrFormerTrainee`, as My progress's, so the link in the report-released mail still opens after graduation),
  under "Home › My progress" with My progress lit, listing the one released report of Step 3.47, Default MSF, with View;
  View opens it under "Home › My progress", as Step 3.47 showed it.
  My authorisations opens (T379, Q3: its policy is `TraineeOrFormerTrainee`, as My progress's), under "Home › My
  progress › My authorisations" with My progress lit: In force holds the 15 cards as in Step 5.8, each with "Download
  certificate" named for its EPA, and PAED-001's certificate downloads as it did there.
  Nothing offers Dr Molefe an activity to file: there is no menu link and no dashboard action, and the new-activity
  page reads the same "You cannot open this page" when its address is typed. Only a registrar whose programme is running
  files (D55); the create refuses anyone else too.
Note: The Actual below predates T404; the next replay records its own.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): My committee reviews from her menu opened (lit, no trail):
  "Your committee reviews, newest first": Pre-graduation, Ratified, Graduate (programme complete), then Annual
  progression, Ratified, Satisfactory Progress, each with View; so 5.6's link (/committee/my-reviews/7) still opens.
  The pre-graduation review under "Home › My committee reviews" (My committee reviews lit): its Appeal section reads
  only "Only a registrar in training can lodge an appeal.": no reason box, no Lodge appeal (0 controls); at 390 px
  nothing sideways, no control under 44 px. Typed /portfolio/authorisations: opened under "Home › My progress › My
  authorisations" with My progress lit; In force, 15 cards, each "No expiry", 15 "Download certificate for PAED-0nn",
  no "No longer in force"; PAED-001's certificate downloaded 12:22:51 SAST as star-certificate-PAED-001-1-fa2077ee.pdf
  (73,298 bytes, SHA-256 fa2077ee10c7), the same file as in 5.8; no sideways scroll at 390 px. Typed /msf/my-reports
  and /activities/new: each went to /access-denied?ReturnUrl=..., "You cannot open this page", "Your account holds no
  role that opens this page." and "If you need it for your work, ask your institution's Wombat administrator.", with Go
  to Home. Neither the menu nor Home offers an activity (no link to Log an activity or /activities/new).
Gap: T404 (MSF reports still refuse a graduate). known-task.

### Step 5.23 — Dr Molefe exports her portfolio as a graduate
Role: Former trainee (no role; a trainee record) — Dr Lerato Molefe
Route: / → /portfolio/export → /portfolio/verify
Do: Open Export portfolio from her menu (or Home's card), check that the dates read `J−3y` and `D`, and export. Then
  press the result's Verify portfolio export and verify the new file's SHA-256.
Expect: Export portfolio is in her menu and lit on the page, which draws no trail (Q2, F4). It admits her, because the
  portfolio is her own (`MayReadAsync`). From reads `J−3y` with "Your programme started on `J−3y`.", and To her last
  day, `D`, with "Your last day in the programme.". The result reads "**Your portfolio exported:
  portfolio-<12 hex digits>.pdf.** …" with a new name. Its first page (R3-P01, the completed form) reads "Lerato
  Molefe completed the programme on <`D`>, in training year 4.", with "Record as on `D`" and Programme dates "`J−3y`
  to `D` · Completed · training year 4" in its facts, and its "Progress per EPA" says "The trainee completed the
  programme on <`D`>.", so the content differs from Steps 5.9 to 5.12. The rest reads as in Step 5.11, but that a
  current period not met reads "… so far", with no "more by" (the programme has ended). The new
  file verifies: First generated `D` hh:mm SAST, Exported "Once", the same Trainee and First exported by (her user
  id), Filter `J−3y` to `D`, and its own file name. The earlier file still verifies too.
Note: Her export is 2 presses and no field (Export portfolio, Export PDF), from the menu at 1280 or from Home's card
  at 390; 3 by the menu at 390. T405's render sweep, on the T403 database, made this file 11 pages, its contents 2, 3,
  3, 6, 9 and 10. The Actual below is the T403 replay's, before flow 20 (T405); the next replay records its own.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): From Home's card at 390 px (2 presses): Export portfolio, lit,
  no trail, nothing sideways, no control under 44 px. At 1280 from her menu: From 2023-01-15 ("Your programme started
  on 2023-01-15.") and To 2026-12-01 ("Your last day in the programme."). Export PDF at 12:22:58 SAST: "Your portfolio
  exported: portfolio-0610b2a4ee97.pdf. The download should start automatically. Anyone holding the file can check it
  on Verify portfolio export.", focused; a new name. The file (kept; 11 pages, 199,394 bytes, SHA-256 0610b2a4ee97;
  /Lang en-ZA, the same title and faces as 5.11, no GUID): page 1 "Lerato Molefe completed the programme on 1 December
  2026, in training year 4.", Record as on 2026-12-01, Programme dates "2023-01-15 to 2026-12-01 · Completed · training
  year 4"; contents 2, 3, 3, 6, 9, 10 (the sweep's); Progress per EPA "The trainee completed the programme on 1
  December 2026. Targets as on 1 December 2026 (training year 4). ..."; a current period not met reads "0 of 3 so far",
  no "more", no December line; the rest as 5.11, the end box "This file has 11 pages.". Seen at 110 dpi (pages 1, 9,
  11): footers one line, no heading alone at a foot, no row split. The result's Verify portfolio export opened
  /portfolio/verify; the new hash verified: First generated 2026-12-01 12:22 SAST, Exported "Once", the same Trainee
  and First exported by (her user id), Filter 2023-01-15 to 2026-12-01, File portfolio-0610b2a4ee97.pdf. The earlier
  file still verifies (12:15 SAST, "3 times, the last on 2026-12-01 12:16 SAST"). No sideways scroll at 390 px on
  Verify. No mail (11 to 11).
Gap: none

## Phase 5.E — A registrar leaves

### Step 5.24 — Dr du Plessis asks for a Mini-CEX on a shift after his post ended
Role: Trainee — Dr Pieter du Plessis
Route: /activities/new → /activities/new?type=mini_cex_cpsa → /activities/{ActivityId:int}
Do: File a Mini-CEX (Paediatrics) on PAED-002 with:
  - encounter date `D−1`;
  - Dr Naidoo as the assessor;
  - a clinical setting, a presenting problem and a case complexity.
  Submit it.
Expect: The EPA list offers PAED-002, because its tool list includes the Mini-CEX. There is no late-filing warning.
  Submit to David Naidoo reads "Submitted. It is now Requested. It is in David Naidoo's Activity inbox.", and the
  activity is in Dr Naidoo's inbox. naidoo@kgk.wombat.local is emailed the request, "Pieter du Plessis asks you:
  Mini-CEX (Paediatrics) · PAED-002" (R3-A01's shape), linking the activity (`/activities/24` in the T400 replay's
  numbering; T320, D58).
Note: In the story, his registrar post ended on `D−2` when he resigned to move provinces, but HR tells Prof Mbatha only
  today. He worked `D−1` as a locum shift.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Log an activity, Mini-CEX (Paediatrics)
  (/activities/new?type=mini_cex_cpsa): the EPA list offered PAED-001, 002, 003, 004, 006, 007, 008, 012 and 013. With
  PAED-002, David Naidoo, date observed 2026-11-30 (D−1), Ward, "Fever and a petechial rash in a toddler" and Moderate,
  no late-filing notice; the moves Submit to David Naidoo and Save draft. Submit (12:25 SAST) went to /activities/24:
  "Submitted. It is now Requested. It is in David Naidoo's Activity inbox." (focused); "With David Naidoo since
  2026-12-01 12:25 SAST.", Cancel request…, Credit "None until it is completed". Mail 12 → naidoo@kgk.wombat.local,
  "Pieter du Plessis asks you: Mini-CEX (Paediatrics) · PAED-002" (tags activity, activity-request), the only mail in
  the window (11 to 12): h1 "A request waits for you", preheader "Requested. It is in your Activity inbox: Complete or
  Decline."; "Pieter du Plessis submitted a Mini-CEX (Paediatrics) on 2026-12-01 at 12:25 SAST and named you. It is now
  Requested, in your Activity inbox.", "Your moves on it: Complete or Decline.", EPA: PAED-002 — Managing common
  paediatric presentations, Date observed: 2026-11-30, Open the Mini-CEX (Paediatrics) →
  http://localhost:5186/activities/24, footer "You got this email because Pieter du Plessis named you on this request."
  and "Questions about it: ask Pieter du Plessis."; From Wombat <noreply@wombat.local>, no Reply-To, img 0, remote 0,
  Links agree True, the text part the same facts. Opened as Dr Naidoo, the link lands on the Mini-CEX's page. The
  presenting problem is in no mail or log line. (Dr du Plessis signs in with replay-pw.env's act-3 value: see the act's
  notes.)
Gap: none

### Step 5.25 — Dr Naidoo rates it
Role: Assessor — Dr David Naidoo
Route: /dashboard/switch/{role} → / → /activities/inbox → /activities/{ActivityId:int} → /dashboard/switch/{role} → /
Do: Dr Naidoo has acted as a Committee member since Step 4.5: choose Switch to Assessor in the sidebar, then open Dr du
  Plessis's Mini-CEX from Activity inbox and rate it `3b`, PAED-002's minimum in training year 2. Write what was done
  well, what to develop and the agreed plan, and complete it. Then choose Switch to Committee member in the sidebar.
Expect: Before the switch, Dr Naidoo's Committee member's Home carries, under the header, the line "1 activity waits for you
  in the Activity inbox: Mini-CEX (Paediatrics) · PAED-002 · `D−1`, from Pieter du Plessis, waiting less than a day.",
  with Open it (T350). After it, Home's "Waiting for you" is badged "1 waiting", and the inbox lists the Mini-CEX as
  "Mini-CEX (Paediatrics) · PAED-002 · `D−1`", from Pieter du Plessis, Requested. Dr Naidoo rates it on the rung
  picker. After
  Complete the result reads "Completed. Nothing else waits for you.", with Go to Home. The activity reads Completed and
  is read-only to both of them. It credits PAED-002 in the semester that holds `D−1` (checked in Step 5.26), and My
  activities reads it credited "1 item". duplessis@kgk.wombat.local is emailed "Your Mini-CEX (Paediatrics) · PAED-002
  moved to Completed" (R3-A02's shape): "David Naidoo chose Complete on `D` at hh:mm SAST: Requested → Completed.",
  linking the activity (T320, D58).
Actual (2026-12-01, T405 replay, wombat_scenario_t405): His Committee member Home: "1 activity waits for you in the
  Activity inbox: Mini-CEX (Paediatrics) · PAED-002 · 2026-11-30, from Pieter du Plessis, waiting less than a day."
  with Open it. Switch to Assessor: "You are now acting as Assessor."; "Waiting for you" "1 waiting". Inbox: "Mini-CEX
  (Paediatrics) · PAED-002 · 2026-11-30", from Pieter du Plessis, Requested, "Less than a day", "since 2026-12-01 12:25
  SAST". Rated 3b on the rung picker with the three feedback fields; Complete (12:25:54 SAST): "Completed. Nothing else
  waits for you.", Go to Home; "Done. You completed it on 2026-12-01 12:25 SAST.", "Rated 3b. Credited 1 item to
  PAED-002."; Credit "1 item"; no move left to him. Switched back: "You are now acting as Committee member." My
  activities (Dr du Plessis): "Done Completed 1 item". Mail 13 → duplessis@kgk.wombat.local, "Your Mini-CEX
  (Paediatrics) · PAED-002 moved to Completed" (tags activity, activity-moved), the only mail in the window (12 to 13;
  the mover is not mailed): h1 "Your Mini-CEX (Paediatrics) moved to Completed", preheader "David Naidoo chose
  Complete. Read it on its page."; "David Naidoo chose Complete on 2026-12-01 at 12:25 SAST: Requested → Completed.",
  "Read it on its page.", EPA and Date observed facts, Open the Mini-CEX (Paediatrics) →
  http://localhost:5186/activities/24, footer "You got this email because David Naidoo moved an activity of yours.";
  From, no Reply-To, img 0, remote 0, Links agree True. Opened as Dr du Plessis it lands on the activity: "Rated 3b.
  Credited 1 item to PAED-002. PAED-002: 1 of 3 this semester." with Open My progress. The feedback texts are in no
  mail or log line.
Gap: none

### Step 5.26 — Dr du Plessis sees it counted
Role: Trainee — Dr Pieter du Plessis
Route: /portfolio/progress → /portfolio/progress/{EpaId:int}
Do: Open My progress, then PAED-002 from its index, and read its count for this period.
Expect: This period's count for PAED-002 includes the `D−1` Mini-CEX: its row reads "n of 3 this semester", and its page
  the same count, with "Last encounter `D−1`" and "Training year 2: level 3b, the minimum each encounter is judged
  against and your STAR's target." Record the count as n.
Note: The Actual below predates T429 (semester 2 and the year end on 31 December; no December notice); the next replay records its own.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): My progress ("Training year 2 · Semester 2, 2026", under the
  December line): PAED-002 "1 of 3 this semester", "2 more; encounters in December still count towards Semester 2,
  2026.". PAED-002's page: "1 of 3 this semester", the same December line, "At the minimum level when observed: 1 of
  1", "Last encounter 2026-11-30", "Semester 1, 2026: 0 of 3, 3 short", "Training year 2: level 3b, the minimum each
  encounter is judged against and your STAR's target."; the trajectory (1 rating, at the minimum); Activities on this
  EPA lists the Mini-CEX, Completed, 1 item. SQL: his PAED-002 progress 2026 S2 reads 1, and he holds Trainee. So n =
  1.
Gap: none

### Step 5.27 — Prof Mbatha records his withdrawal
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/trainees → /admin/trainees/edit → /admin/trainees
Do: Open Dr du Plessis's profile from Current trainees (Edit Pieter du Plessis's profile) and set the last day in the
  programme to `D−2`. Press Deactivate… and, in its dialog, Deactivate. Then open Trainees from the menu.
Expect: The page, "Pieter du Plessis's programme", reads in End this programme "The last committee decision:
  Satisfactory with Observations, Annual progression review, ratified `D`." The dialog, "Deactivate Pieter
  du Plessis's profile?", opens on Cancel and reads "Deactivate Pieter du Plessis's profile, with `D−2` as their last
  day in the programme? The Trainee role is removed; they keep their own record, read-only.", "Encounters observed
  after that day will count towards nothing in this programme, including any already counted: 1 activity, observed
  `D−1`, will stop counting." (the forecast, M2) and "The day cannot be changed afterwards, and a deactivated profile
  cannot be made active again. This cannot be undone.", with Deactivate a filled danger button. After confirming:
  - "**Trainee profile deactivated.** The last day in the programme is recorded as `D−2`, and the Trainee role has
    been removed. 1 activity observed after that day no longer counts." stands at the top, focused (built from the
    command's count, T9);
  - the summary's Status reads the grey badge Inactive and "Left the programme: `D−2`", then his Email; the profile's
    details read-only, as on Step 5.17, with no Save profile and no End this programme (T305);
  - "The account" reads "Pieter du Plessis holds no role now, and can still sign in to read the record and export the
    portfolio." (no STAR clause: none was issued to him), with "Open Pieter du Plessis's user page";
  - on Trainees, "Current trainees" reads "3 current", and "Completed and closed", "2 ended", lists the latest end
    first: Lerato Molefe, Completed `D`; then Pieter du Plessis, Paediatric EPA Curriculum (11.1) over Paediatrics,
    `J−1y` to `D−2` over "Training year 2 when it ended", Withdrawn `D−2` (grey), and View named "View Pieter du
    Plessis's record";
  - in the same save, the credit from the `D−1` Mini-CEX is taken back (T281);
  - the Trainee role is taken away, as a completion takes it (T290), and he is not emailed.
Note: A withdrawal is 4 presses and 1 field at 1280 (Trainees, Edit Pieter du Plessis's profile, the day, Deactivate…,
  Deactivate), 5 and 1 at 390.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Trainees, "Edit Pieter du Plessis's profile"
  (/admin/trainees/edit?id=4): "Pieter du Plessis's programme"; "The last committee decision: Satisfactory with
  Observations, Annual progression review, ratified 2026-12-01." With 2026-11-29 (D−2), Deactivate…: "Deactivate Pieter
  du Plessis's profile?" on Cancel (focused): "Deactivate Pieter du Plessis's profile, with 2026-11-29 as their last
  day in the programme? The Trainee role is removed; they keep their own record, read-only.", "Encounters observed
  after that day will count towards nothing in this programme, including any already counted: 1 activity, observed
  2026-11-30, will stop counting.", "The day cannot be changed afterwards, and a deactivated profile cannot be made
  active again. This cannot be undone."; Cancel (outline), Deactivate (btn-danger). Confirmed 12:26:55 SAST: "Trainee
  profile deactivated. The last day in the programme is recorded as 2026-11-29, and the Trainee role has been removed.
  1 activity observed after that day no longer counts." (focused); Status the badge Inactive (badge-withdrawn), "Left
  the programme: 2026-11-29", Email; details as text, no Save profile, no End this programme; "The account": "Pieter du
  Plessis holds no role now, and can still sign in to read the record and export the portfolio." with "Open Pieter du
  Plessis's user page". Trainees: "3 current" (Dlamini, Mahlangu, Ndlovu); "Completed and closed" "2 ended": Lerato
  Molefe "Completed 2026-12-01", then Pieter du Plessis, Paediatric EPA Curriculum (11.1) over Paediatrics, "2025-01-15
  to 2026-11-29" over "Training year 2 when it ended", "Withdrawn 2026-11-29" (badge-withdrawn), Views "View Lerato
  Molefe's record" and "View Pieter du Plessis's record". No sideways scroll at 390, 768 or 901 px. Users: "No role";
  his page "Pieter du Plessis holds no role: they left the programme on 2026-11-29. ..." SQL: before, PAED-002 2026 S2
  read 1 and he held Trainee; after, no progress row (taken back in the same save) and no role. No mail (13 to 13).
Gap: none

### Step 5.28 — Dr du Plessis's record after he left
Role: Former trainee (no role; a trainee record) — Dr Pieter du Plessis
Route: /account/login → /account/login/submit → / → /portfolio/progress → /activities/mine
Do: Sign in, then read Home, My progress and My activities.
Expect: Each page records that his programme ended on `D−2`, every date ISO (T355, D1):
  - He holds no role (T290: withdrawal takes Trainee away, as completion does), so the phone bar shows no "Acting as"
    and the menu holds Home, My progress, My committee reviews, Export portfolio and My data rights (T403, B1). Home's
    card, "Your training record",
    reads "Your programme ended on `D−2`." and "Your record is kept, read-only: no target applies to you any more.";
    then My progress, "Every period of your programme, to training year 2, and your standing against Annexure A.";
    "STARs" as plain text, no link, with "No STAR was issued to you, so there is no certificate to download." (F6);
    My activities and Export portfolio, each with its line as on Dr Molefe's at Step 5.21.
  - My progress opens with "Your record:" linking My activities alone (no STAR), then "Your programme ended on `D−2`.
    This page is your record of it and is read-only…". Its "Your programme" card reads Ended `D−2`. PAED-002's period
    holding `D−2` reads "no target (your programme ended part-way through) · n−1 recorded".
  - My activities, from Home's card or that line, sits under "Home › My progress › My activities" with My progress
    lit, and offers no Log an activity. Its subtitle adds "Read-only: your programme ended on `D−2`, so nothing new
    can be filed.", and its table carries the caption "Every activity filed by you or about you, with who has it now
    and its credit.". It still lists the `D−1` Mini-CEX as Completed, its Credit now "None": the take-back's replay
    re-stamped its completion (`ProgrammeEndCredit`). The filing is kept, but it counts towards nothing. A note row
    stands under every activity with an encounter date after his last day, whatever its state: the Mini-CEX (`D−1`)
    and the submitted Portfolio and Logbook Review (`D−1`), each reading
    "Observed after your last day in the programme, `D−2`, so it counts towards nothing." The cancelled DOPS (listed
    "no date": it has no encounter date, and its stored day is only the day it was created) carries none (T382), nor
    do the Case-Based Discussion (`D−5`) and the Teaching Session Logs.
Note: The note row reads the encounter date the row shows, never an undated activity's creation day (T382). The Actual
  below predates T382; the next replay records its own. It also predates T429: its `D−2` (2026-11-29) was in
  Semester 2's last month then; since T429 November is not, so that period reads "no target" as the Expect says.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Signed in: Home, no "Acting as" (at 390 the bar reads Wombat
  and Menu; nothing sideways, no control under 44 px); menu Home, My progress, My committee reviews, Export portfolio
  and My data rights (B1). Home's card "Your training record": "Your programme ended on 2026-11-29." and "Your record
  is kept, read-only: no target applies to you any more."; My progress "Every period of your programme, to training
  year 2, and your standing against Annexure A."; "STARs" as plain text with "No STAR was issued to you, so there is no
  certificate to download."; My activities and Export portfolio with their lines. My progress: "Your programme ended on
  2026-11-29. This page is your record of it and is read-only: ..."; "Your record:" linking My activities alone; "Your
  programme" Started 2025-01-15, Ended 2026-11-29, "2 when your programme ended". D−2 is in November, Semester 2's last
  month, so (the act's clock note, D49) PAED-002's period holding it keeps its target: "Semester 2, 2026 0 of 3 so far"
  (n−1 = 0), not "no target ...". My activities (Home's card) under "Home › My progress › My activities", My progress
  lit, no Log an activity; subtitle "Everything you have filed or logged, newest encounter first. Read-only: your
  programme ended on 2026-11-29, so nothing new can be filed."; caption "Every activity filed by you or about you, with
  who has it now and its credit."; "All activities (7)". The Mini-CEX · PAED-002 · 2026-11-30: Done, Completed, Credit
  "None"; its page "Rated 3b. It counted towards no curriculum requirement." "Observed after your last day in the
  programme, 2026-11-29, so it counts towards nothing." under the Mini-CEX only: act 3's rows carry 2026-11-29 (the
  T403 replay's D), so the cancelled DOPS (listed "no date", stored on its creation day 2026-11-29) and the Portfolio
  and Logbook Review (2026-11-28) are not after D−2 here, and carry none; none under the Case-Based Discussion
  (2026-11-24) or the Teaching Session Logs. No sideways scroll at 390, 768 or 901 px. Typed /activities/new: "You
  cannot open this page".
Gap: none (T382's undated DOPS cannot show here: its stored day, 2026-11-29, is D−2 on this replay, not after it)

### Step 5.29 — Neither ended programme can be put before the panel
Role: Coordinator — Mr Pieter Smit
Route: /committee/reviews → /committee/reviews/new → /committee/reviews
Do: Press Schedule a review, choose the Paed Annual Review Panel and read the Trainee list. Then Cancel.
Expect: The list offers only Dr Dlamini, Dr Mahlangu and Dr Ndlovu, each with the training year. A graduate and a
  registrar who has withdrawn are not current trainees (T238). Cancel returns to Committee reviews; nothing is
  scheduled.
Actual (2026-12-01, T405 replay, wombat_scenario_t405): Committee reviews → Schedule a review → /committee/reviews/new
  → Paed Annual Review Panel: the Trainee list offers only "Anele Dlamini · Training year 3", "Nomsa Mahlangu ·
  Training year 1" and "Sipho Ndlovu · Training year 1". Cancel returned to /committee/reviews; still 7 reviews,
  nothing scheduled. No sideways scroll at 390 px. No mail (13 to 13).
Gap: none

## Act 5 outcome state

Replay check (2026-11-12, T400 replay, wombat_scenario_t400): match on every query below. Molefe false, 2026-11-12,
  null; du Plessis false, null, 2026-11-10. Neither holds a role (one row each, Name null). The current trainees are
  dlamini, mahlangu and ndlovu. 15 active STARs, nine at 5 and six at 4, each Order at or above MinimumLevelOrder
  (5/6/6 and 4/5/5). Review 7 reads 2, 4, 7, 4, with nothing left staged (0). The exports are
  portfolio-c998198854cb.pdf x3, then portfolio-9304a1f5143b.pdf x1. After the last day: #24 only (completed,
  2026-11-11, 2026-11-10). His PAED-002 progress has no row (n-1 = 0). The act wrote one mail, the graduation email
  (stub count 38 to 39). Snapshot: scenario-t400-post-act5.

- **Dr Molefe** is a former trainee:
  - her pre-graduation review is ratified with the decision Graduate;
  - she holds 15 active STARs, one for each EPA, each at its exit level;
  - her profile is completed on `D` and is inactive;
  - she holds no role, and sign-in still gives her the trainee record;
  - the graduation email is in the SMTP sink, to molefe@kgk.wombat.local;
  - four exports cover `J−3y` to `D`: three identical ones, before completion, by her, Prof Mbatha and Mr Smit, and
    one she made after completion.
- **Dr du Plessis** has withdrawn:
  - his profile is deactivated with the last day `D−2`;
  - he holds no role, and sign-in still gives him the trainee record (T290);
  - his `D−1` Mini-CEX is completed and credits nothing.
- **Current KGK trainees:** Dr Dlamini, Dr Mahlangu and Dr Ndlovu.

Substitute the replay's dates for `D` in the comments.

```sql
-- Both programmes have ended: Molefe completed on D, du Plessis withdrawn on D−2.
SELECT u."Email", p."IsActive", p."CompletedOn", p."DeactivatedOn"
FROM "TraineeProfiles" p JOIN "AspNetUsers" u ON u."Id" = p."UserId"
WHERE u."Email" IN ('molefe@kgk.wombat.local', 'duplessis@kgk.wombat.local');
-- molefe: false, D, null · duplessis: false, null, D−2

-- Neither holds a role: withdrawal takes Trainee away, as completion does (T290).
SELECT u."Email", r."Name"
FROM "AspNetUsers" u
LEFT JOIN "AspNetUserRoles" ur ON ur."UserId" = u."Id"
LEFT JOIN "AspNetRoles" r ON r."Id" = ur."RoleId"
WHERE u."Email" IN ('molefe@kgk.wombat.local', 'duplessis@kgk.wombat.local');
-- molefe: one row, Name null · duplessis: one row, Name null

-- The current KGK trainees.
SELECT u."Email" FROM "TraineeProfiles" p JOIN "AspNetUsers" u ON u."Id" = p."UserId"
WHERE p."IsActive" AND u."Email" LIKE '%@kgk.wombat.local' ORDER BY 1;
-- dlamini, mahlangu, ndlovu

-- 15 active STARs (Status 1), one per EPA, each at or above its exit level.
SELECT e."Code", l."Label", l."Order", ci."MinimumLevelOrder"
FROM "EntrustmentDecisions" d
JOIN "AspNetUsers" u ON u."Id" = d."TraineeUserId"
JOIN "Epas" e ON e."Id" = d."EpaId"
JOIN "EntrustmentLevels" l ON l."Id" = d."AuthorisedLevelId"
JOIN "TraineeProfiles" p ON p."UserId" = u."Id"
JOIN "CurriculumItems" ci ON ci."CurriculumId" = p."CurriculumId" AND ci."EpaId" = d."EpaId"
  AND ci."OwningInstitutionId" IS NULL
WHERE u."Email" = 'molefe@kgk.wombat.local' AND d."Status" = 1
ORDER BY e."Code";
-- 15 rows, PAED-001 to PAED-015; "Order" >= "MinimumLevelOrder" on every row (label 5 on nine, 4 on six)

-- The final review: pre-graduation (ReviewType 2), Ratified (State 4), Graduate (Category 7), four present.
SELECT r."Id", r."ReviewType", r."State", c."Category", count(a."Id") AS present
FROM "CommitteeReviews" r
JOIN "AspNetUsers" u ON u."Id" = r."TraineeUserId"
JOIN "CommitteeDecisions" c ON c."ReviewId" = r."Id"
LEFT JOIN "CommitteeDecisionAttendees" a ON a."DecisionId" = c."Id"
WHERE u."Email" = 'molefe@kgk.wombat.local' AND r."ReviewType" = 2
GROUP BY r."Id", r."ReviewType", r."State", c."Category";
-- one row: 2, 4, 7, 4. Nothing is left staged on it:
-- SELECT count(*) FROM "PendingEntrustmentDecisions" WHERE "ReviewId" = <that id>;  -- 0

-- The Act 5 exports: one file three times, then the graduate's own.
SELECT e."FileName", count(*) AS exports, min(e."ExportedOn") AS first
FROM "PortfolioExports" e JOIN "AspNetUsers" u ON u."Id" = e."TraineeUserId"
WHERE u."Email" = 'molefe@kgk.wombat.local' AND e."FilterFromDate" = DATE '<J−3y>'   -- 2023-01-15 on a replay in 2026
GROUP BY e."FileName" ORDER BY first;
-- two rows: the pre-completion file, 3 exports · the graduate's file, 1 export

-- du Plessis: the D−1 Mini-CEX is kept after his last day, and credits nothing.
SELECT a."Id", a."CurrentState", a."ObservedOn", p."DeactivatedOn"
FROM "Activities" a
JOIN "AspNetUsers" u ON u."Id" = a."SubjectUserId"
JOIN "TraineeProfiles" p ON p."UserId" = u."Id"
WHERE u."Email" = 'duplessis@kgk.wombat.local' AND a."ObservedOn" > p."DeactivatedOn"
  AND a."CurrentState" = 'completed';
-- one row: completed, D−1, D−2. Without the state filter, Act 3's cancelled DOPS (dated D, the day it was created)
-- and his submitted Portfolio and Logbook Review (D−1) are listed too: both are after D−2, and neither credits.
SELECT pr."AcademicYear", pr."Semester", pr."CountsSoFar"
FROM "CurriculumItemProgresses" pr
JOIN "CurriculumItems" ci ON ci."Id" = pr."CurriculumItemId"
JOIN "Epas" e ON e."Id" = ci."EpaId"
JOIN "AspNetUsers" u ON u."Id" = pr."TraineeUserId"
WHERE u."Email" = 'duplessis@kgk.wombat.local' AND e."Code" = 'PAED-002'
ORDER BY 1 DESC, 2 DESC;
-- the period holding D−1: n−1, the count before Step 5.24; with n−1 = 0, as in a replay where the Mini-CEX is his
-- only PAED-002 credit, the period has no row at all
```

## Handoff to Act 6

- Dump the database: `pg_dump -Fc` to `recovery/scenario-post-act5.dump`.
- **Act 6 starts with three current trainees** (Dlamini, Mahlangu and Ndlovu) and two ended programmes. Dr du Plessis's
  profile is inactive, so its record is archived and cannot be edited (T305), and any count of "active trainees on 11.1"
  leaves him out. Their records must survive the catalogue's maintenance:
  - Pausing an EPA must leave Dr Molefe's STAR on it standing, labelled as no longer in use.
  - The progress rebuild must reproduce what this act recorded: Dr Molefe's ended periods, and Dr du Plessis's `D−1`
    encounter crediting nothing.
- **Nothing later may schedule, credit or run an MSF campaign for Dr Molefe or Dr du Plessis**, because neither is a
  current trainee.
- **The appendix:**
  - Dr Molefe and Dr du Plessis, both with no role, keep Data Rights in their menus.
  - Dr Ndlovu is the account erased there.
