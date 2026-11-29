# Flow 19 build: the fix pass

One Opus agent, 2026-11-29, on `t403` after `build-review.md` (M1, S1–S5, code N1–N6, pages N1–N9) and the operator's B1
and B2 ("yes", 2026-11-29). One line per row: what was done and where, or why not.

## The operator's

- **B1** fixed: a holder of a trainee record without Trainee is offered My committee reviews beside My progress
  (`src/Wombat.Web/Navigation/NavItems.cs` `PersonalFor`: My progress, My committee reviews, Export portfolio, My data
  rights). A review of theirs is under it: `NavOwners.Lit` now lights the first owner the menu offers, and `MyReview`'s
  owners are My committee reviews then My progress, both naming no role (`NavOwners.cs`), so a Trainee acting as another
  role keeps Home › My progress › the review. DESIGN.md § The NavMenu: a "My committee reviews" personal-link row, the
  Export portfolio row trimmed, and the two pages' trail rows. Tests: `NavMenuAuthorizationTests` (the graduate's menu,
  the Coordinator's personal links, the graduate as Assessor, `AGraduate_OpensMyCommitteeReviewsAndHerReview_UnderMyCommitteeReviews`,
  `ATraineeActingAsAnotherRole_HasHerCommitteeReviewsUnderMyProgress`, the DESIGN.md table test). Runbook: 5.21, 5.28,
  A.1.6, A.4.6, A.7.4 and three `states.md` rows name the new link.
- **B2 = M1** fixed: the lodge block and its dialog are drawn only for a holder of the Trainee role
  (`src/Wombat.Web/Components/Pages/CommitteeDecisions/MyReview.razor` `MayLodge`; the counter script is not loaded
  without it); a former trainee reads "Only a registrar in training can lodge an appeal." (`AppealWords.OnlyInTraining`,
  `#appeal-trainees-only`). `DemandLodgesAppeals` is unchanged. Test:
  `MyReviewPageTests.AFormerTrainee_ReadsARatifiedReview_ButIsOfferedNoLodgeAppeal` (a `TraineeOrFormerTrainee` reader
  without Trainee: no `.lodge-block`, no `#lodge-appeal`, no "Lodge appeal" anywhere in the markup, no counter import).
  Step 5.22 now Views review 7 and expects no lodge block (its Route gains `/committee/my-reviews/{ReviewId:int}`).
  DESIGN.md's review page section says so.

## Should-fix

- **S1** fixed: one rule. `MsfInvitation.WillKeepAnEarlierLinkOnReplace()` (public) and `ReplaceLink` both read the
  private `ReplaceLeavesThePreviousLink`; the job's `KeepsEarlierLink` copy is deleted and the job calls the Domain
  (`src/Wombat.Domain/MultiSourceFeedback/MsfInvitation.cs`, `MsfInvitationExpiryReminderJob.cs`). Test:
  `MsfInvitationDeliveryTests.WhetherAReplaceKeepsAnEarlierLink_IsSaidBeforehand_ByReplaceLinksOwnRule` (eight states,
  the answer before equals `PreviousTokenSelector is not null` after).
- **S2** fixed: `CommitteeOutcomeMailTests.Lodge_WhoseAppealBodyReadThrows_StillLodges_MailsNobody_AndLogsTheReviewsId`
  (the directory's `ListUsersInRoleAsync` throws, via the new `FakeUserDirectory.FailingRoleLists()`): Under appeal,
  stored, nothing sent, one Error line naming the review and not the reason.
- **S3** (code S3, pages S2) fixed: one source for each. The sender is `ReminderSenderName.Of` (the directory's name,
  else "Someone", never an id; new `UserDisplayNames.NameOrNull`), used by the mail
  (`SendActivityReminderCommand.cs`) and by the page's query (`WaitingForAssessorsDto.SenderName`, read in the rows' one
  lookup in `WaitingForAssessorsReader.cs`); `ReminderAction` takes it as `SenderName` from both hosts
  (`WaitingForAssessors.razor`, `ProgrammeTraineeDetail.razor`) and no longer reads the circuit's claim. The item is
  `ReminderWords.MailItem` (= `AssessorPendingNudgeEmail.ItemName`) in the dialog, and the Sent result's "It named …"
  reads the command's new `SendActivityReminderResult.ItemName`. Tests: `ReminderWordsTests.ARequestWithNoEpaAndNoDeclaredDate_IsNamedAsTheMailNamesIt`,
  `ReminderActionTests.TheDialog_NamesTheSenderAsThePagesQueryReadThem_NotFromTheClaim`,
  `SendActivityReminderCommandTests.ASenderWithNoNameInTheDirectory_IsSomeone_NeverTheirId`.
- **S4** fixed: 1.1's Mail line and Note state the sink's reading (OK, "Nothing sent since …" / "Mail is sent. …") and
  give Not configured as the log sender's; 2.16's Delivery is "Sent" within seconds on the sink, "Being sent" then "Not
  delivered" with the log sender; 2.26 is marked the log sender's step (play it on a restart without `smtp=keep`, then
  back on the sink), its mail read in the log (subject and text, no address), its Note naming the sink. Actuals untouched.
- **S5** fixed: 3.25's six and 3.27's three request subjects and 3.26's six and 3.28's three completion subjects are
  written out from the Do lines and the seeded type names (`ActivityTypeSeedCatalogue`). A.2.7 and A.2.8 keep ‹EPA› and
  say why: neither step fixes the EPA (A.2.8's subjects name none).

## Code nits

- **N1** fixed: the create's nominees are worked out before the save, from the same inputs (`ActivityService.CreateDraftAsync`),
  so nothing that can fail runs between the save and the send.
- **N2** fixed: `InvitationRules.RoleAndScopeAsync`, with no caller, is deleted; `InvitationMailWords.ScopeAsync` is the one.
- **N3** fixed: `AdmitTrainee` (`MailRoutes.Login`), `CompleteRectificationRequest` (`MailRoutes.DataRights`),
  `RevokeEntrustmentDecision` (`MailRoutes.MyAuthorisations`) and `DataRightsDecisionRefusals.MyDataRightsPath`
  (`= MailRoutes.DataRights`).
- **N4** fixed: the digest's "30 days" (four places) is `EmailWords.Days(FilingMoments.WindowDays)`; the expiry notice's
  footer reads `ExpiryNotices.ThirtyDayThreshold`/`SevenDayThreshold`. Words unchanged; the board tests still pass.
- **N5** fixed: `WeeklyCoordinatorDigestJob` puts each coordinator's principal and digest reads under the per-send catch,
  so a failed read fails only that coordinator (counted in Sends failed, logged by id).
- **N6** not changed, on purpose: `MsfInvitationExpiryReminderJob`'s send has no catch because T206's order (send, then
  store the link) must stop on a throw rather than walk on and burn reminders against a dead sender; its comment says
  so. The two behaviours of the reminder family are a decision: the four K21 jobs keep a catch per send, this one stops.

## Pages nits

- **N1** fixed: 4.27 gains an undated Note: F-4.27a is closed by T403; the Gap below is the T400 replay's.
- **N2** fixed, as the operator asked in the fix pass's brief: the help text says "a STAR revoked, about to expire or
  expired" (`MyDataRightsWords.RemindersHelp`), with `DataRightsDigestOptOutTests` and A.2.3's Expect (and flow 19's
  quoted copy, by the sync).
- **N3** fixed: a mover with no name is `EmailWords.Unnamed` ("Someone"), and the request's footer then has no ask line
  (`ActivityMovedEmail.BuildRequest`); the reminder's footer does the same for an unnamed sender. Test:
  `ActivityMovedEmailTests.AnUnnamedMover_IsSomeone_AndTheFooterAsksNobody`.
- **N4** fixed: `ActivityMovedEmail.Article` says "an" before an initialism whose first letter's name begins with a vowel
  sound ("an MRI review", "an SBA", "a DOPS", "a UKCAT"); a word keeps the first-letter rule. Test:
  `ActivityMovedEmailTests.TheArticle_FollowsHowTheNameIsSaid`.
- **N5** accepted, as the review recommends: move labels mid-sentence keep their capitals ("chose Record discussion"),
  as the boards' "chose Complete" does.
- **N6** fixed: `EmailWords.Greeting` gives no greeting for a blank name; the graduation ("Dear"), both nudges, the
  reminder and the digest ("Hi") use it. Test: `OneOffEmailsTests.AGraduateWithNoName_IsGreetedByNoLine`.
- **N7** fixed: the appendix's end-state paragraph gives the T400 replay's sink contents, the move mails and what is never
  sent a sentence each. Act 5's line 974 ("the graduation email is in the SMTP sink") was checked and mixes nothing: left.
- **N8** fixed by S3: the dialog's name is the page's query's, read when the page reads its rows, not the circuit's claim.
- **N9** nothing to change: R3-P01's placeholder `href` is the uncalled template's (T340).

## Words, DESIGN.md and the checks

- `build-contracts.md` § 6: rows 10–31 from the pages review (11, 12 and 31 brought up to the fix pass) and rows 32–36
  for the fix pass's own words (the former trainee's appeal sentence, the help text, no greeting, the reminder's
  "Someone" and its one source, the windows from their constants).
- DESIGN.md § Email: the `Greeting` row, and a new "What the build settled beyond the boards" subsection folding the
  lanes' departures (A: verbs and "Someone"; B: curly apostrophes, the singular and unreachable shapes, the lodge's log;
  C: the closing link's lead and tail, "some time", the run lines; D: K15's and the reviser's fallbacks) and the fix
  pass's.
- `design/tools/sync_verbatim_steps.py` re-pasted 12 flows (pointers moved by the new lines; 13, 14 and 19 their quoted
  steps' new words); `check_verbatim_steps.py` 442 steps, 0 problems; `check_flow_completeness.py` 332 steps, none
  unnamed.

## Left open

- Nothing from the review. T404 (the MSF report pages refuse a graduate) stays the operator's separate proposed task.
