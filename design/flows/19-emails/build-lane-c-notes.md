# T403 lane C: the reminders and the jobs (what the integrator and the reviews must know)

Lane C is on `t403-c`, cut from `t403` at `620ecb78` (§ 0). It built R3-N01–N05, G01–G03, S03–S05 (with X03 and K04,
which are G02's), their senders, the reminder dialog's words, and T274's mail half in the four looping jobs. No
migration; no § 0 file touched.

## What each mail is built from

| Mail | Template (public shape) | Sender |
|---|---|---|
| N01, N02 | `AssessorPendingNudgeEmail.Build(to, firstName, IReadOnlyList<PendingRequestItem>, int nudgeDays, string? baseUrl)` | `AssessorPendingNudgeJob` |
| N03 | `AssessorPendingNudgeEmail.BuildReminder(to, AssessorReminderContent, string? baseUrl)`; `ReminderSubject(sender, type, subject)` | `SendActivityReminderCommandHandler` |
| N04, N05 | `DraftNudgeEmail.Build(to, firstName, IReadOnlyList<StaleDraftItem>, string? baseUrl)` | `ActivityDraftNudgeJob` |
| G01–G03 | `CoordinatorDigestEmail.Build(to, CoordinatorDigestContent, string? baseUrl)` with `DigestRegistrar`, `DigestCampaign`, `DigestReview` | `WeeklyCoordinatorDigestJob` |
| S03, S04 | `EntrustmentDecisionExpiringReminderEmail.Build(to, epaCode, epaTitle, levelLabel?, expiresOn, today, baseUrl?)` | `EntrustmentDecisionExpiryJob` |
| S05 | `EntrustmentDecisionExpiredEmail.Build(to, epaCode, epaTitle, levelLabel?, expiredOn, baseUrl?)` | the same |

- M2's item line is one function, `AssessorPendingNudgeEmail.ItemName(type, epaCode?, declaredOn?)`, read by the nudge,
  the reminder and the draft reminder. The senders pass the EPA code only when `EpaId` is set and the date only when
  `ObservedOnSource == Declared`.
- `AssessorPendingNudgeEmail.Subject` (the constant) is gone (`build-contracts.md` § 3). `MaxListed` (10) is public on the
  nudge and the digest.
- Every job reads `IOptions<WombatOptions>` from its scope with `GetService` (null in a test host that registers none:
  links are then relative, as `MailRoutes.Absolute` leaves them). The reminder handler takes it as an optional last
  constructor parameter, so the constructions in `ProgrammeWaitingFixture` and `WaitingForAssessorsPostgresTests` compile
  unchanged; the container injects it.
- The clocks in the footers are the default crons on the South African clock, written as constants in each template
  ("each day at 11:00 SAST", "each day at 09:00 SAST", "on Mondays at 10:00 SAST"): a changed cron does not change them.

## The jobs

- **Nudge**: oldest first by `UpdatedOn`; the EPA codes read in one query; `DashboardThresholds.AssessorNudgeDays` in the
  lead and the footer (K10).
- **Draft reminder**: cutoff `ReminderCadence.DraftUntouchedDays`; oldest first; the EPA code by a subquery in the one
  select. Uncapped (no board caps it).
- **Digest**: the week is the South African day plus seven (`DateOnly.FromDateTime(utcNow)` was the UTC day: a run at
  23:30 UTC on a Sunday read Sunday's week; now Monday's). Nothing filed ordered as `ProgrammeRosterReader.Order`'s
  NothingFiled branch (never filed first, oldest last filing, then surname, first name, id; restated, since
  `ThenBySurname` is internal to Application). The institution's name is read once per run; **a coordinator whose
  institution claim names no institution row is now skipped and counted under "no institution"** (it was mailed). A
  campaign's registrar who no longer holds Trainee is named from the directory. A review's kind is
  `CommitteeDecisionWording.ReviewInSentence`. Only the first list is capped at ten (G03); the campaigns and reviews are
  not (no board draws a long one).
- **Expiry**: rewritten on § 0's stage. `Due(...) > ExpiryNoticeSent` chooses; the stage is recorded only once its notice
  was handed over; a skipped (missing, deactivated by `UserDeactivation.IsDeactivated`, address-less) or failed stage is
  not recorded. The expired notice is sent on the run that marks the STAR expired, or never. The level is
  `EntrustmentLevel.Label` read by id; with none, "at level" and the Level fact are left out.
- **T274's mail half**: each send is in a `try`, `catch (Exception) when not OperationCanceledException`, logged at Error
  as "‹Job›: the ‹mail› to user {UserId} could not be sent." (an id, never an address), counted, and the run goes on.
- **The run lines** keep their words and gain " Sends failed {FailedCount}." at the end; the expiry job's also gains
  " Trainees skipped {SkippedCount}." before it. The runbook's Actuals (A.2.4, A.2.6, A.2.8, A.2.9, 3.32) quote them.

## Departures from the boards and the contracts

1. **R3-G03's "and 30 more on Programme trainees."** is drawn by the board inside the closing-link cell (`padding:12px
   0`, 44 px, then the 8 px spacer). § 0's `EmailClosingLink(Label, Url)` holds a label only, so lane C draws it as an
   `EmailParagraph` with the link inline (as N02's "and 2 more"): the words and the twin are the board's, the cell is a
   `<p>` 16 px / 1.5, not 44 px, and the link carries no `font-size:16px;line-height:20px`. To match: give
   `EmailClosingLink` an optional lead and tail (`"and "`, `"."`) in § 0's shell, and lane C's one line becomes
   `new EmailClosingLink($"{more} more on Programme trainees", filed) { Lead = "and ", Tail = "." }`. The integrator's call.
2. **Possessives take ’** ("Anele Dlamini’s Default MSF", "… formative check-in") as the boards and `EmailShellTests`
   draw them.
3. **A nudge setting below one day** (only tests set one) reads "has waited some time" rather than "more than 0 days".

## Words no board draws (for `build-contracts.md` § 6)

- "Waiting less than a day. It is in your Activity inbox." and "The oldest has waited less than a day." (the preheaders at
  under a day; replace nothing drawn).
- "It has waited less than a day for you." (N03's preheader under a day).
- "has waited some time" (a nudge setting below one day; replaces "more than 0 days").
- "Your STAR for ‹code›" with no "at level ‹n›", and no "Level:" fact, when the STAR's level has no label (none in the
  seeds).
- Rows 1, 2, 6, 7 and 8 of § 6 are built as written.

## The `mail-markup/` diffs

`ReminderEmailsTests` asserts the HTML of N01, N03, N04, G01, S03, S04 and S05 **equal** to `mail-markup/R3-‹id›.html`
after whitespace between tags is removed, and their twins equal the boards' (S05's is R2-S05-txt). N02, N05, G02 and G03
are drawn with bracketed values that an int or a `DateOnly` cannot carry (‹id›, ‹YYYY-MM-DD›, ‹CampaignId›); they render
with the story's values and are checked sentence by sentence; G02's shape is `EmailShellTests`' exact G02. G03 differs
beyond values by departure 1 only.
