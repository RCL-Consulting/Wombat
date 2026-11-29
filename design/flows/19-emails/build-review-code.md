# T403 (flow 19) build: code review of § 0 and lanes A to D (Application, Infrastructure, Web)

Reviewed: `git diff d7e01f6b..t403 -- src tests` at `ad411a2c` (merged `t403`; 64 files in `src`, 144 with the tests). Read against
CLAUDE.md, `build-lanes.md` ("Settled here" 1 to 12 and "Reviews and the fix pass", the Code bullet followed item by item),
`build-contracts.md`, `build-s0-notes.md`, the lane notes, and D58 (`execution/knowledge/EPA-PROGRAMME.md` § 3). Line numbers are
the worktree's files at that head.

**Counts: 0 must, 3 should, 6 nit.**

Run (observed), no `--no-build`: `dotnet ef migrations has-pending-model-changes` (own build): "No changes have been made to the
model since the last migration", exit 0. `Wombat.Architecture.Tests`: 52 passed, 0 failed. Integration, against the real
PostgreSQL, filtered to the mail's tests (`ActivityMoveNoticePostgres`, `ExpiryNoticePostgres`, `EntrustmentDecisionExpiryPostgres`,
`AccountInvitationDeliveryPostgres`): 18 passed, 0 failed. I did not re-run the Domain, Application, Infrastructure or Web suites
(§ 0 and the lanes record them green); everything below about them is read from the code and the test names.

## What holds (checked, no finding)

- **Migration `20261128142210_T403_ExpiryNoticeStage`.** Read whole. `Up` drops `LastExpiryReminderSentOn` and adds
  `ExpiryNoticeSent integer NOT NULL DEFAULT 0`; `Down` reverses both (the date column nullable, as it was). The Designer is the
  T400 Designer with only the `[Migration]`/class name and the one property moved (diffed: `ExpiryNoticeSent` added after
  `ExpiresOn`, `LastExpiryReminderSentOn` removed); the snapshot diff is the same two hunks; the configuration maps the enum
  `HasConversion<int>().IsRequired()`. `ExpiryNoticePostgresTests` reaches it through `MigrateAsync` (so a missing Designer would
  fail it), asserts `integer|NO|0`, the dropped column, the stored number (2 for SevenDays) and a query on the enum. No other
  reference to the old property or `RecordExpiryReminderSent` remains in `src` or `tests` but the test's comment.
  `RecordExpiryNotice` refuses `None`, an undefined value and a stage not above the stored one.
- **The shell.** `EmailTemplateBase.Render` produces the parts in Spec § 8's order (preheader first and hidden with 60 pad pairs,
  the 600 ghost table, wordmark as text, hairline, h1, greeting, body, action, after-action, footer with the opt-out then "Replies to
  this address are not read." last); every value goes through `Encode` (`& < > "`, correct for double-quoted attributes and `<title>`)
  or `Text`; days and times are kept unbreakable; the text twin has the specified blocks. Palette comes from `EmailPalette` only.
  I did not run `MailAssert` or the `mail-markup/` diff (the Mails and pages review owns the renders).
- **The hook in `ActivityService`** (`TransitionAsync`, `:556-604`; `CreateDraftAsync`, `:181-198`). The diff to the file is additive
  only: the gates, `NomineeGate`, the credit plan, both holds and `ApplyTransition` are untouched and in their old order.
  - Recipients are `MoveRecipients.For(workflow, transition.To, mergedDataJson, activity.SubjectUserId, input.ActorUserId)` at
    `:563`, among the reads, before `StampObservedOn` (`:578`) and `ApplyTransition`, from the target state and the merged data,
    never from `CurrentState` or `DataJson`. `MoveRecipients` is pure (it calls `AwaitingNominees.NomineeOf`, which reads the
    workflow and a parsed string and catches `JsonException`); it reads nothing.
  - `fromState` is captured before the mutation (`:564`). Nothing else is read for the mail before the save.
  - The send is after `SaveChangesAsync` and both `CommitAsync` calls (`:591-602`). Names, EPA, type, labels and the reader's moves
    are read inside `AccountNotices.SendAsync`'s build delegate (`ActivityMoveNotices.cs:67-86`), under its try; the shared `Facts()`
    task is created inside the first delegate. A throwing sender and a deactivated nominee are tested not to fail the move.
  - The actor is never mailed (`MoveRecipients.cs:49-61`); nominee and subject are independent; the nominee is not the subject.
  - `SaveDraftAsync` and `StageCompletedAsync` are not in the diff and call neither `MoveRecipients` nor `ActivityMoveNotices`
    (tested: `SavingADraft_MailsNobody`, `TheStagedSystemPath_MailsNobody`).
  - Every D58 case has a test in `ActivityMoveNoticeTests` (submit to the nominee; complete and decline to the subject; the subject's
    cancel to nobody; a `role:` actor never; an assessor's accept mails only the subject; a creator's submit for another mails both
    once; the nominee read from the submit's own patch; a reflection's return; each gate's refusal mails nobody; create born
    requested; create by another mails only the nominee; draft-born create mails nobody; pinned labels), plus the PostgreSQL test that
    each mail finds the move committed on a second connection and that a nominee-gate refusal leaves nothing written. The seed
    catalogue's reach is `MoveNomineeSeedCatalogueTests`; the wiring is `ActivityMoveNoticeWiringTests`. The create is the only
    `CreateDraftAsync` caller (`CreateActivityCommand`), so no seeder or bulk path mails.
- **`AccountNotices`.** Only `LinkTo` changed (to `MailRoutes.Absolute`); the try, the deactivated/no-address skip and the
  no-address-in-the-log rule are as before.
- **The committee.** `RatifyCommitteeDecision` (`:172-213`): the mail is after the save; the STARs are read by the ids the save gave,
  inside the build delegate, so a failed read is `AccountNotices`' to log; the day is `ProgrammeCalendar.DateOf` of the same `utcNow`
  that is stamped (Settled here 8); the STAR list is ordered by `EpaCode` ordinal, uncapped, in the template, whatever the read order
  (Q19). `ResolveAppeal` reads `appealedCategory` from memory before the resolve and the replacement after; nothing free text
  (rationale, conditions, attendance) reaches the mail. `LodgeAppeal` (`:118-165`): after the save; `PanelSeat.EligibleAsync` then
  `AppealBodyAt`'s first member inside a `try` that logs by review id and returns; "You chair" only for the Chair seat; nobody seated
  mails nobody and writes one Information line (tested, and the line does not contain the reason). Refused ratify, lodge and resolve
  each have a "mails nobody" test; a throwing sender and a deactivated trainee each have a "stands" test. Q18: `MyReview`/`MyReviews`
  take `TraineeOrFormerTrainee`; `GetMyCommitteeReview.IsHersToRead` and `ListReviewsForTrainee` (via
  `TraineeScopeResolver.MayReadAsync`'s `isSelf`) read by the caller's own id, so nothing wider is read; `NavOwners` follows.
- **The jobs.**
  - Q20: `ExpiryNotices.Due` is the one rule (SevenDays from 7 left to the last day, ThirtyDays from 30 to 8, else None); the job
    sends when `Due > ExpiryNoticeSent`, records only the stage actually sent (`RecordExpiryNotice(stage)`), and so a STAR issued with
    5 days left gets the 7-day notice alone. A failed send leaves the stage unrecorded (retried next run).
  - T389: `AddressOf` skips missing, `UserDeactivation.IsDeactivated(LockoutEnd)` (an administrator's lock or an erasure, not a
    sign-in lockout) and no address; a skipped reminder stage is unrecorded, a skipped expired notice is not re-sent.
  - T274 (K21): a catch per send in all four (`WeeklyCoordinatorDigestJob.cs`, `AssessorPendingNudgeJob.cs` `NudgeAsync`,
    `ActivityDraftNudgeJob.cs`, `EntrustmentDecisionExpiryJob.TrySendAsync`), each logging the recipient's id (never an address),
    counting `Failed` into the run's line, `OperationCanceledException` excluded, and `HandedOver()` only after a handed-over send.
  - K12: the digest's one- and two-list words are the template's; the roster is ordered never-filed first (`DateOnly.MinValue`), then
    the oldest last filing, then surname, first name, id. M2: the EPA only when set and the date only when
    `ObservedOnSource == Declared`, in the move mail, the nudge, the draft nudge and the staff reminder alike. K10: the 14 days are
    `ReminderCadence.DraftUntouchedDays` (cutoff, mail, job description, My data rights help), the assessor's days the
    `AssessorNudgeDays` setting read once in the constructor and used for both cutoff and mail.
- **Lane D.** Q14: `InvitationMailWords.InviterAsync` names the issuer only when `IssuedAsRole` is InstitutionalAdmin and the
  account is active and named; a resend reads the invitation's own `IssuedByUserId`/`IssuedAsRole`, never who pressed Resend; both
  read before anything is stored. K15: `MsfCampaignRequester.ReadAsync` is the one reader of the campaign's creator, called by
  `OpenMsfCampaign`, `ResendMsfLinks` and `MsfInvitationExpiryReminderJob` (once per campaign). Graduation is on `AccountNotices`
  (after the commit, deactivated skipped, a throw logged, link `MailRoutes.MyProgress`; `CompleteTraineeProfileCommandHandlerTests`
  changed with it). Every tag is as before the diff (compared template by template against `d7e01f6b`: invitation, msf-invite,
  msf/released, nudge+msf-expiry, trainee/admitted, graduation, data-rights, entrustment expired/expiring/revoked, draft-reminder,
  coordinator-weekly, password-reset; the assessor nudge's pair of tag sets unchanged) and every `DeliveryKey` is still passed on the
  three mails that had one (`InvitationEmail:103`, `MsfInvitationEmail:83`, `MsfExpiryReminderEmail:68`).
- **No free text.** I searched the changed `src` for log calls carrying an email, address, note, reason or rationale: none. No
  template takes a note, reason, rationale or answer as a parameter; the revoke mail takes no reason; the move mail says only that a
  note exists. Log lines carry user, review and campaign ids and kinds.
- **`TimeProvider`.** Where the sender has one it is used (`ActivityService.UtcNow()`, `ResendInvitation`,
  `CompleteTraineeProfile`, `SendActivityReminder`'s `_clock`; the jobs take `context.UtcNow`). The three committee handlers keep
  `DateTime.UtcNow` into a local, which "Not in this build" names.
- **Layering.** Application files use `IApplicationDbContext`, `IUserAdministrationService` and `AccountNotices`; none names an EF
  context or entity configuration type (`Microsoft.EntityFrameworkCore` is only the async query extensions, as elsewhere). The
  architecture tests pass.

## Findings

### Must

None.

### Should

**S1. `KeepsEarlierLink` copies a private domain rule into the job; the two can drift.**
`MsfInvitationExpiryReminderJob.cs:207-217` restates `MsfInvitation.PreviousLinkDeliveredOverUnreported` (private, `MsfInvitation.cs:443-447`)
and the `LinkDeliveryFailed || PreviousLinkDeliveredOverUnreported` branch of `ReplaceLink` (`:290-303`) to say, before the store,
whether the earlier link will survive. I checked it equals the domain today (observed by reading both: the "kept" arm is
`TokenSelector is not null`, the other arm `PreviousTokenSelector is not null`), but the mail's sentence "the earlier email's link
still works" (R3-M04, a promise to a respondent) then rests on two copies of a T251 rule that its own comment says was already
amended once in a review. Fix: put one public method on `MsfInvitation` (for instance `bool WillKeepEarlierLinkOnReplace()`),
have `ReplaceLink` branch on it and the job call it, and add a case to the existing `MsfLinkSelectorPostgresTests`/domain tests for
the three states.

**S2. The lodge's own after-save catch is untested.**
`LodgeAppeal.cs:127-165`: `PanelSeat.EligibleAsync` (a user-store read) and `AppealBodyAt` run inside the handler's own
`try/catch` (`:129`, `:160-164`), which is what keeps a failed read from failing a committed lodge. `Lodge_WhoseSendThrows_StillLodges`
(`CommitteeOutcomeMailTests.cs:278`) makes the *sender* throw, which `AccountNotices`' own try already catches, so it does not reach
this catch; no test makes `ListUsersInRoleAsync` or `GetDisplayNamesAsync` throw. The checklist names "the lodge's after-save reads
caught". Fix: add `Lodge_WhoseDirectoryReadThrows_StillLodges` with a directory fake that throws from `ListUsersInRoleAsync`, asserting
`UnderAppeal`, no mail, and one Error line naming the review id (and not the reason).

**S3. The reminder dialog can quote a different subject from the one the mail carries.**
`ReminderAction.razor:74` takes the sender's name from the signed-in claim (`GetDisplayName()`: the circuit-frozen display-name claim,
else the sign-in name, i.e. an email address, else empty), but the mail's name is `names.NameOf(callerUserId)`
(`SendActivityReminderCommand.cs:271`) from the directory, which returns the **user id** when the directory has no name
(`UserDisplayNames.cs:56-57`). So after a rename within a circuit the dialog quotes the old name, and for an account with no name the
dialog shows an email or " sent you a reminder: …" while the mail says "‹guid› sent you a reminder: …". K9's point is that the
dialog says exactly what the assessor will read. (Inferred for the rename case from "claims are frozen for a circuit", CLAUDE.md /
`PanelSeat` remarks; the GUID fallback is observed in `NameOf`.) Fix: give the sender's name one source, the directory:
`SendActivityReminderCommand` returns it (or a query gives it) and the dialog quotes that; and word the mail's subject from a name
that is blank-checked ("Someone" as `ActivityMoveNotices` does), never a user id.

### Nit

**N1.** The create's hook computes `MoveRecipients.For(...)` after the commit outside any `try` (`ActivityService.cs:188-198`), where
CLAUDE.md's rule is that nothing that can fail runs after the mutation. It is pure and I could find no throw (`NomineeOf` catches the
JSON error; a null workflow cannot reach it), so this is a margin, not a defect. Wrap the pair in the same catch-and-log, or compute
the nominees before the save from the same inputs (the `activity` is built by then).

**N2.** `InvitationRules.RoleAndScopeAsync` (`InvitationRules.cs:152`) has no caller now, and `InvitationMailWords.ScopeAsync`
(`IssueInvitation.cs:254-278`) is a copy of its four lookups. Delete the old one, or have it call the new.

**N3.** Four senders still write route literals that `MailRoutes` holds: `AdmitTrainee.cs:199` ("/account/login"),
`CompleteRectificationRequest.cs:95` ("/account/data-rights"), `RevokeEntrustmentDecision.cs:109` ("/portfolio/authorisations"), and
the two data-rights decisions' `DataRightsDecisionRefusals.MyDataRightsPath`. `MailRoutesTests` holds the table to the pages, not
the senders to the table, so a renamed page would break these silently. Use `MailRoutes.Login`, `DataRights`, `MyAuthorisations`.

**N4.** Windows written in two places: the digest says "30 days" in four literals (`CoordinatorDigestEmail.cs:88-144`) while the job
reads `FilingMoments.WindowDays` (`FilingMoments.cs:42`); the expiry reminder's footer says "30 days … 30 days and at 7 days"
(`EntrustmentDecisionExpiringReminderEmail.cs:47`) while the job reads `ExpiryNotices.ThirtyDayThreshold`/`SevenDayThreshold`. K10's
rule for the 14 and the 5 is that the mail cannot name a different day from the job; the same holds for these. Interpolate the
constants (and the digest's `FilingMoments` is in Application, so reachable).

**N5.** `WeeklyCoordinatorDigestJob.cs:112-133`: one coordinator's *read* (`claimsFactory.CreateAsync`, `DigestForAsync`) is outside the
per-send catch, so a failing read stops the run for every later coordinator, though K21's catch covers the send. Pre-existing
behaviour and not what K21 asks; consider moving the whole per-coordinator body under the catch.

**N6.** `MsfInvitationExpiryReminderJob.cs:134-150` sends without a catch (the T206 comment documents "the run stops"), outside K21's
four, and `MsfCampaignRequester.ReadAsync` now adds a read before the first send there. Unchanged semantics; noted so the
reminder-job family's two behaviours are a decision, not an accident.
