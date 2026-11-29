# CommitteeEmails

The committee's mails (`Common/Email/Templates/CommitteeReviewRatifiedEmail.cs`, `AppealLodgedEmail.cs`,
`AppealResolvedEmail.cs`; sent by `Features/CommitteeDecisions/RatifyCommitteeDecision.cs`, `LodgeAppeal.cs`,
`ResolveAppeal.cs`; the shared clauses `CommitteeDecisionWording.cs`): **a trainee is told their review was ratified and
what it issued, the appeal body is told an appeal waits for it, and the trainee is told how their appeal was
resolved.** Flow 19 (T403 with T320, 2026-11-29, `921a8c6c`, with `cc4e35f9`: a deferred review's outcome reads
"Deferred"; boards R3-C01 to C09; D58, Q17, Q18, Q19, K27) made them. Until then no committee outcome was mailed; the one
committee template, `StarDecisionEmail` ("STAR reflection approved"), was sent by nothing and is deleted (T320). Drawn in
the shell (EmailShell).

## Who gets one

- **A review ratified** (C01, C02, C06, C07): its trainee. The link opens their review, My committee reviews' page,
  which admits a former trainee too since flow 19 (`TraineeOrFormerTrainee`, Q18), so a pre-graduation review's mail works
  for a graduate (MyReview, MyCommitteeReviews).
- **An appeal lodged** (C03, C09): **one person**, the first member `PanelSeat.AppealBodyAt` returns, the Chair when the
  Chair may sit, else the first External member who may (Q17). The link opens the committee's page of the review. A
  lodged appeal nobody may hear sends nothing and logs one Information line by the review's id.
- **An appeal resolved** (C04, C05, C08): its trainee.
- Each after the save, through `AccountNotices`; one-off mail, so the reminder opt-out does not reach it.

## The mails

| Board | Subject | Heading | Body | Action |
|---|---|---|---|---|
| C01 | "Your annual progression review is ratified: 3 STARs issued" | "Your review is ratified" | "Thandi Zulu, the chair, ratified your 2026 S2 annual progression review on 2026-11-29. Its outcome is Satisfactory Progress, and it issued 3 STARs:", the STARs as a list, then "Read the decision on your review’s page. Each STAR is on My authorisations." | Read your review |
| C02 | "… ratified: no STAR issued" | | "… and it issued no STAR." · "Read the decision on your review’s page. You can lodge an appeal there." | |
| C06 | "Your pre-graduation review is ratified: 13 STARs issued" | | all thirteen listed | |
| C03 | "Appeal lodged: Nomsa Mahlangu’s annual progression review" | "An appeal waits for the appeal body" | "Nomsa Mahlangu lodged an appeal on 2026-11-29 against the decision of the 2026 S2 annual progression review, Inadequate Progress — Additional Training." · "You chair the appeal body of the Paed Annual Review Panel, with John van Rensburg (external). Read the appeal on the review’s page." | Open the review |
| C09 | the same | | "You sit on the appeal body of the Paed Annual Review Panel." | |
| C04 | "Your appeal is remitted: Satisfactory with Observations" | "Your appeal is resolved" | "Thandi Zulu resolved your appeal on 2026-11-29: Remitted. Satisfactory with Observations replaces Inadequate Progress — Additional Training, and it is final." · "Read the decision on your review’s page." | Read your review |
| C05 | "Your appeal is dismissed: Inadequate Progress — Additional Training stands" | | "… Dismissed. The decision, Inadequate Progress — Additional Training, stands, and it is final." | |
| C08 | "Your appeal is remitted: 2026 S1 entrustment-only review" | | "… Remitted. The appeal body’s decision replaces the committee’s, and it is final." | |

- **A STAR line** (a list item with no link): "PAED-010 — Leading and operating within a clinical team: level 4, expires
  2026-12-19", the level the College's label ("3b"), the expiry only when it has one; **never capped**, in EPA-code order
  whatever order the chair staged them in (Q19, K27). One STAR is "1 STAR" and its singular forms.
- **A review has a day, never a time.** The outcome by its label ("Entrustment decisions only" on an entrustment-only
  review; a deferred one "Deferred", `cc4e35f9`, where the pages keep the CPSA's "Outcome Deferred"); the appeal's
  outcome "Remitted" or "Dismissed" (D51).
- **The replacing clause** is `CommitteeDecisionWording.Replaces`, which the review page's words share (Q19), with the
  mail's curly apostrophes. **The dismissal's clause is the mail's own**, "The decision, ‹category›, stands, and it is
  final.", as R3-C05 draws it; the page says the same fact with `StaysInForce`, "‹category› stays in force."
  (ReviewAppeals).
- **Nobody to name**: "The chair", "A trainee", "The appeal body" (K15); no ask line on these mails.
- **No free text**: never the appeal's reason, a rationale, a condition or a decision note (T101, D58); the reader is
  sent to the page that holds them.
- **The footer**: "You got this email because a committee review of yours was ratified." · "… because you chair the
  appeal body of the Paed Annual Review Panel." · "… because your appeal was resolved."

## Contrast

The shell's eight colours in its seven pairs (EmailShell).

## Known gaps

- The preview leaves out R3-C07 (the entrustment-only ratification): its capture was rendered with the board's
  "‹level›" for each level. R3-C08's capture carries the board's "‹ReviewId›" in its link, a value, not a word.
- Met in the replay, not the mails': T365 (an agenda line's "Due by year end" at a semester 1 sitting) and T370 (the
  Present list's order), both proposed.
