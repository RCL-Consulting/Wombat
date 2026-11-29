# ReminderEmails

The reminders and the jobs' mails to Wombat accounts (`Common/Email/Templates/AssessorPendingNudgeEmail.cs`,
`DraftNudgeEmail.cs`, `CoordinatorDigestEmail.cs`, `EntrustmentDecisionExpiringReminderEmail.cs`,
`EntrustmentDecisionExpiredEmail.cs`; sent by `Wombat.Infrastructure/Scheduling/Jobs/AssessorPendingNudgeJob.cs`,
`ActivityDraftNudgeJob.cs`, `WeeklyCoordinatorDigestJob.cs`, `EntrustmentDecisionExpiryJob.cs`, and a coordinator's
reminder by `Features/Programme/Commands/SendActivityReminder/SendActivityReminderCommand.cs` with its sender's name
`ReminderSenderName.cs`; the drafts' days `Common/Email/ReminderCadence.cs`; the notice stage
`Wombat.Domain/EntrustmentDecisions/ExpiryNotice.cs`): **what waits for a person, said on a schedule, and one person's
nudge about one request.** Flow 19 (T403, 2026-11-29, `921a8c6c`; boards R3-N01 to N05, G01 to G03, S03 to S05; Q20, K9,
K10, K12, K21, M1, M2; migration `20261128142210_T403_ExpiryNoticeStage`) redrew them. Until then the nudge and a
coordinator's reminder shared one subject, "Activities awaiting your assessment", the digest was "Your weekly Wombat
digest" with "No items requiring attention this week.", and the expiry notice was "Entrustment decision expiring soon:
‹code›", each in the old card.

## Who gets one

| Mail | To | When |
|---|---|---|
| The nudge (N01, N02) | an assessor named on requests waiting more than the setting's days (`DashboardThresholds.AssessorNudgeDays`, 5) | daily, 11:00 SAST |
| A coordinator's reminder (N03) | the one request's nominee | when staff press Send a reminder (ReminderAction), one a request a South African day |
| The draft reminder (N04, N05) | a registrar with a draft unchanged for `ReminderCadence.DraftUntouchedDays` (14) | daily, 09:00 SAST |
| The weekly digest (G01 to G03) | each Coordinator, per institution | Mondays, 10:00 SAST |
| The expiry notices (S03, S04) and expired (S05) | the STAR's holder | at 30 days and at 7 days before its last day, each once (the stage the T403 migration stores); and once after it |

The three periodic mails (nudge, drafts, digest) ask `ReminderRecipientPolicy`: a person who ticked "Stop the regular
reminder emails" on My data rights, or whose account is locked or deactivated, gets none, and their footer carries the
opt-out. A coordinator's reminder and the expiry notices are one-off mail: the opt-out does not reach them (F7, T389); the
expiry job skips a locked account (Q20), and a reminder refuses where `ReminderRecipientRules` says (ReminderAction). A job's send that fails is logged by the recipient's id and the run carries on, its log
line ending " Sends failed ‹n›." (K21).

## The mails

- **The nudge**: "1 request waits for you: Mini-CEX (Paediatrics) from Nomsa Mahlangu", "12 requests wait for you"; the
  preheader "Waiting 6 days. It is in your Activity inbox." or "The oldest has waited 8 days. They are in your Activity
  inbox."; heading "Requests waiting for you"; "Hi Fatima,"; "This request names you and has waited more than 5 days:"
  ("These requests … oldest first:"), a list of up to ten, each "Mini-CEX (Paediatrics) · PAED-004 · 2026-11-09" linked,
  "from Nomsa Mahlangu, waiting 8 days" after it; more than ten closes with "and 2 more in your Activity inbox."; **Open
  your Activity inbox**.
- **A coordinator's reminder**: "Pieter Smit sent you a reminder: Mini-CEX (Paediatrics) from Nomsa Mahlangu"
  (`ReminderSubject`, which the dialog quotes: ReminderAction); heading "A reminder from Pieter Smit"; "Pieter Smit,
  Coordinator at Kgosi Kgari Teaching Hospital, sent you a reminder about a request that waits for you: Mini-CEX
  (Paediatrics) · PAED-004 · 2026-11-26, from Nomsa Mahlangu, waiting 8 days." · "The reminder moves nothing: the request is
  still Requested."; **Open the request**; "Questions about it: ask Pieter Smit." A sender the directory cannot name is
  "Someone", with no ask line (M1).
- **The draft reminder**: "1 draft waits for you to submit or cancel it", "5 drafts wait for you to submit or cancel
  them"; "This draft has not changed for 14 days or more:", each "‹type› · ‹EPA› · ‹date›" linked, "draft for 15 days"
  after it, a missing EPA or date dropping its part (M2); "Submit it, or cancel it if you no longer need it."; **Open My
  activities**.
- **The weekly digest**: "Weekly digest: Kgosi Kgari Teaching Hospital, 2026-12-14", heading "Your week at Kgosi Kgari
  Teaching Hospital", "As read on 2026-12-14 at 10:00 SAST, three lists need a Coordinator at …"; then up to three lists,
  each an h2 with its count ("Nothing filed in 30 days (2)", "MSF reports to review and release (1)", "Committee reviews
  from 2026-12-14 to 2026-12-21 (1)"), its rule, its people by name, and its closing link ("Open Programme trainees", "Open
  MSF campaigns", "Open Committee reviews"). A long list shows ten and closes with "and 30 more on Programme trainees.",
  the words beside the link in its 44px cell (R3-G03). With nothing: one sentence, "… nothing needs a Coordinator at …: no
  registrar has gone 30 days without filing, no MSF report waits to be released, and no committee review is scheduled
  from … to …", and no action. The 30 days are `FilingMoments.WindowDays`.
- **The expiry notices**: "Your PAED-010 STAR expires on 2026-12-02"; "A STAR expires soon"; "Your STAR for PAED-010 at
  level 4 expires on 2026-12-02, 19 days from today. After that day it is no longer in force."; the facts EPA and Level;
  **Open My authorisations**; the footer "… expires within 30 days. Wombat sends this notice at 30 days and at 7 days
  before." **Expired**: "Your PAED-010 STAR has expired", "Its last day was 2026-12-02.", "My authorisations lists it under
  No longer in force." A STAR with no level label drops "at level ‹n›" and the Level line.
- **The periodic footer**: "You get this email each day at 11:00 SAST while a request that names you has waited more than
  5 days." (the drafts' and the digest's in kind), then the opt-out sentence with My data rights linked.

## Rules

- **Numbers from their rule, never a literal**: the nudge's days its setting, the drafts' 14 `ReminderCadence`, the
  digest's 30 `FilingMoments.WindowDays`, the notice's 30 and 7 `ExpiryNotices`.
- Every list item is the request or draft by the mail's own name (`AssessorPendingNudgeEmail.ItemName`, M2's rule), which
  the reminder dialog quotes too.

## Contrast

The shell's eight colours in its seven pairs (EmailShell).

## Known gaps

- The preview's values are the captures': R3-N05's last row, "draft for 1 day", is the board's value, drawn to show the
  singular, which the job never sends (a listed draft is 14 days old or more); R3-S03 says "19 days from today" under
  the 30-day caption, and S03, S04 and the digests were each captured on a different day (EmailShell).
- Met in the replay, not the mails': T382 (My activities says an undated activity was observed after the last day),
  proposed.
