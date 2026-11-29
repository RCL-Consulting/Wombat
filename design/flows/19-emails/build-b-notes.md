# T403 lane B ("the committee"): what the integrator and the other lanes must know

Branch `t403-b`, cut from `t403` at `620ecb78`. T320's committee half (D58), with Q17, Q18 and Q19. No migration; no
change to § 0's files.

## What was built

- **Templates** (`src/Wombat.Application/Common/Email/Templates/`):
  - `CommitteeReviewRatifiedEmail.Build(toEmail, chairName?, periodLabel, reviewType, isFormative, category?, ratifiedOn,
    stars, reviewUrl)` with the content record `RatifiedStar(EpaCode, EpaTitle, LevelLabel, ExpiresOn?)`. R3-C01, C02, C06,
    C07. The template orders the STARs by EPA code (ordinal) itself, so the order is one place (Q19, K27); uncapped. The
    entrustment-only shape is chosen by `category is null`. Tags `["committee", "review-ratified"]`.
  - `AppealLodgedEmail.Build(toEmail, traineeName?, periodLabel, reviewType, isFormative, appealedCategory?, lodgedOn,
    panelName, readerChairs, otherMemberNames, reviewUrl)`. R3-C03, C09. Each other member is printed "‹Name›
    (external)": `AppealBodyAt` holds only the Chair and External members, and the Chair is always first when seated, so
    whoever follows the reader is External. Tags `["committee", "appeal-lodged"]`.
  - `AppealResolvedEmail.Build(toEmail, resolverName?, resolvedOn, outcome, periodLabel, reviewType, isFormative,
    appealedCategory?, replacementCategory?, reviewUrl)`. R3-C04, C05, C08, and Spec § 13 Q19's entrustment-only
    dismissal. Tags `["committee", "appeal-resolved"]`.
  - No `DeliveryKey` on any of the three.
- **Senders** (`src/Wombat.Application/Features/CommitteeDecisions/`):
  - `RatifyCommitteeDecisionCommandHandler(db, users, AccountNotices)`: after the save, `AccountNotices.SendAsync(trainee,
    "review ratified", …)`; the build reads the issued STARs by the ids the save gave them (EPA code, title, level label,
    expiry), the chair's name, the current decision's category. The day is `ProgrammeCalendar.DateOf(utcNow)`, the
    instant `review.Ratify` stamps (Settled here 8).
  - `LodgeAppealCommandHandler(db, users, AccountNotices, ILogger<LodgeAppealCommandHandler>)`: after the save, in a
    `try` that logs by review id and returns: `PanelSeat.EligibleAsync` then `AppealBodyAt`; nobody seated: one
    Information line ("The appeal lodged on committee review {ReviewId} was not mailed: nobody on its appeal body may sit
    at it now."), no mail; else one `SendAsync(first member, "appeal lodged", …)`, "You chair" only when that member's
    seat is `Chair`. The lodge's stamp and the mail's day share one `utcNow`.
  - `ResolveAppealCommandHandler(db, users, AccountNotices)`: the appealed category read from memory before
    `ResolveAppeal`, one `utcNow` for the stamp and the day; after the save, `SendAsync(trainee, "appeal resolved", …)`
    with the replacement's category on a remit.
  - Every refusal throws before the save, so none mails anybody; a deactivated reader is skipped by `AccountNotices`; a
    throwing sender is logged and the command stands.
- **Q18**: `MyReview.razor` and `MyReviews.razor` take `[Authorize(Policy = "TraineeOrFormerTrainee")]`. `NavOwners`:
  `MyReview` keeps the Trainee's row (My committee reviews) and gains `UnderAPersonalLink → My progress`; `MyReviews`
  gains `UnderAPersonalLink → My progress` (a Trainee's menu offers it, so for her it still lights itself). So a former
  trainee opens both under Home › My progress. DESIGN.md: the personal links table's Export portfolio row and the
  owner table's "A trainee's review" row, plus a new "My committee reviews" row.

## Departures and decisions the design left open

1. **Apostrophes are the boards' curly ones** in these mails' words ("review’s page", "Nomsa Mahlangu’s", "the
   committee’s decision"): every C board draws ’, and `mail-markup/` holds it byte for byte. `CommitteeDecisionWording
   .Replaces`' fallback (§ 0's, shared with the page) has a straight apostrophe; `AppealResolvedEmail` turns it typographic
   for the mail only (R3-C08), and the page's words are unchanged.
2. **No `NavItems.cs` change.** The plan's "the nav item follows its page's policy" is met by the owner table, not the
   menu: a former trainee is not offered My committee reviews as a menu link (NavItems is not lane B's), and reaches it
   from the ratification mail's link or by its address, under My progress as My activities is. If the integrator wants it
   in the graduate's personal links (`NavItems.PersonalFor`), that is a one-line change there and a row in DESIGN.md's
   personal links table.
3. **Known gap, not built (a page change):** a graduate who opens a review still Ratified (R3-C06's review 7 after 5.17)
   sees the lodge block, but `LodgeAppealCommand` demands the Trainee role (`CommitteeDecisionAuthorization
   .DemandLodgesAppeals`), so Lodge appeal is refused. The no-STAR mail's "You can lodge an appeal there." is never sent
   to a graduate in the story (C02 goes to a trainee at 4.31), but the page offers what the command refuses. Proposal for
   the integrator: hide the lodge block when the caller does not hold Trainee, or decide that a graduate may appeal.
4. An entrustment-only review always stages at least one STAR (`CommitteeReview.NothingStagedRefusal`, T361 E4), so the
   template's entrustment-only no-STAR shape is unreachable from the handler; the template still words it.
5. The lodge's log line on a failed read or send is Error with the review id (never an address or the reason).

## Words shipped that no board draws (for `build-contracts.md` § 6)

| Words | Where | Replaces |
|---|---|---|
| "The chair ratified your ‹period› ‹kind› on ‹day›…" | ratification, the chair has no name on record | R3-C01's "‹Chair›, the chair, ratified …" |
| "A trainee lodged an appeal on ‹day› …"; subject "Appeal lodged: a trainee’s ‹kind›" | lodged appeal, the trainee has no name | R3-C03's "‹Trainee› lodged …", "Appeal lodged: ‹Trainee›’s ‹kind›" |
| "The appeal body resolved your appeal on ‹day›: …" | resolved appeal, the resolver has no name | R3-C04's "‹Resolver› resolved …" |
| ", with ‹A› (external) and ‹B› (external)" / "‹A›, ‹B› and ‹C›" | lodged appeal, more than one other member seated | R3-C03's ", with John van Rensburg (external)" |
| "…, and it issued 1 STAR:"; subject "… ratified: 1 STAR issued"; preheader "‹outcome›. ‹code› at ‹level›." | ratification, one STAR | R3-C01's plural forms (Spec § 11's rule, singular) |
| "…, and it issued no STAR."; preheader "Entrustment decisions only. You can lodge an appeal on its page." | entrustment-only ratification with no STAR (unreachable, item 4) | R3-C07's STAR shape |
| "The appeal body’s decision replaces the committee’s" (typographic) | R3-C08's sentence | `CommitteeDecisionWording.Replaces`' straight-apostrophe fallback |

## `mail-markup/` diffs

`Email/CommitteeEmailsTests.TheHtml_IsTheBoardsMarkup` asserts each of R3-C01 to C09 **equals** its `mail-markup/` file
after whitespace between tags is removed, as `EmailShellTests` does. C07 and C08 are drawn with "‹YYYY-MM-DD›", which a
`DateOnly` cannot carry: the expected markup takes the test's day there, wrapped in the shell's nowrap span; their
"‹level›" and "‹ReviewId›" are passed as they are. Nothing differs beyond those values. The twins equal R3-C03, C06–C09's
and the standing R2-C01, C02, C04, C05's line for line.

## Tests

- Application: NEW `Email/CommitteeEmailsTests` (42: the nine boards' markup, twin, inbox row and shell checks; one STAR;
  EPA-code order with four STARs; entrustment-only no STAR; the unnamed chair; two other members and the unnamed trainee;
  the entrustment-only dismissal). NEW `Features/CommitteeDecisions/CommitteeOutcomeMailTests` (22: ratify with 13 STARs
  staged in reverse, uncapped and ordered; an expiry; no STAR; pre-graduation Graduate; entrustment-only; refused as not
  the chair and as not decided; a deactivated trainee; a throwing sender; lodge to the chair with the external named; the
  chair locked, moved or given Trainee, to the External member; nobody seated, no mail and one Information line; a
  throwing sender; a refused lodge; resolve remitted, dismissed, both on an entrustment-only review; a remit refused for no
  quorum; a deactivated trainee; a throwing sender; `HoldsNone` with the rationale, conditions, undecided note, staged
  rationale, appeal reason and remit's rationale and conditions). `MyCommitteeReviewTests` +1 (a former trainee holding
  only the record claim reads her own review and list, and another's nothing).
- Web: `MyReviewPageTests` +1, `MyReviewsListTests` +1 (graduate and Trainee admitted, Administrator and Assessor
  without a record refused), `NavMenuAuthorizationTests` +2 (a graduate opens both under My progress; the Trainee's own
  lighting unchanged).
- Constructions mended (`TestNotices.None(users)`; the lodge with `FakeUserDirectory.Empty` and `NullLogger`): 13
  Application test files and 4 Integration test files.

## Runbook steps whose Expect this changes (lane W)

4.27 (F-4.27a closes: Lerato Molefe is mailed R3-C01), 4.29 (Anele Dlamini's ratification mailed), 4.30–4.32 (each
trainee mailed, the shape by what the sitting issued: a sitting with no STAR is R3-C02's, as 4.31 is), 4.43 (Thandi Zulu
mailed R3-C03), 4.46 (the refused remit mails nobody), 4.47 (Nomsa Mahlangu mailed R3-C04), 4.48 (she reads the outcome
the mail named), 5.6 (Lerato Molefe mailed R3-C06, 13 STARs), 5.22 (My committee reviews now opens for the graduate,
under "Home › My progress › My committee reviews", listing her reviews; MSF reports still refuses, T404).
