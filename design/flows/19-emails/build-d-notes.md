# T403 lane D: the one-off mails, as built

Lane D of flow 19's build (`build-lanes.md` § "Lane D"), on `t403-d` cut from `t403` at `620ecb78`. What the integrator,
the reviews and lane W need beyond the contracts.

## What was built

- **Templates**, each in § 0's shell (`EmailTemplateBase.Render`), Tags and `DeliveryKey` kept: `InvitationEmail`,
  `AdmissionEmail`, `MsfInvitationEmail` (with its content record and the new `MsfRequester`), `MsfExpiryReminderEmail`,
  `MsfReportReleasedEmail`, `DataRightsDecisionEmail`, `EntrustmentDecisionRevokedEmail`, `GraduationEmail`,
  `PasswordResetEmail` (FUTURE, still uncalled). None calls `WrapHtml` any more.
- **Q14** (`InvitationMailWords` in `IssueInvitation.cs`, internal, read by the issue and the resend): the inviter is
  named only when the invitation was issued as Institutional admin by an issuer whose account is found, not deactivated
  and named. A resend names the original issuer (`Invitation.IssuedByUserId`, `IssuedAsRole`), never the presser.
  `ResendInvitationCommandHandler` gains `IUserAdministrationService` (fourth parameter, before the options).
- **K15** (NEW file `Features/MultiSourceFeedback/MsfCampaignRequester.cs`, `MsfCampaignRequester.ReadAsync`): the
  campaign's creator by name with their institution's name, read alike by `OpenMsfCampaign`, `ResendMsfLinks` and
  `MsfInvitationExpiryReminderJob` (per campaign, cached in the run). Missing, deactivated or nameless: `MsfRequester.Unnamed`
  ("A coordinator …", no ask line). No institution: no "at …".
- **K15 c**: `MsfInvitationExpiryReminderJob.KeepsEarlierLink` (internal static) predicts, before the send, whether
  `MsfInvitation.ReplaceLink` will keep a previous link (the private `PreviousLinkDeliveredOverUnreported` restated from
  public members). Only then does M04 print its links sentence.
- **T13**: the release mail links `MailRoutes.MyMsfReport(campaign.Id)`. `ReleaseMsfCampaignCommandHandler.MyReportsPath`
  is kept (a Web test pins it to `MsfLinks.MyReports`); the mail no longer uses it.
- **T18, K13**: `DataRightsDecisionEmail.Subject(type, outcome)` and `Preheader(type, outcome, day)` replace the constants
  `DecidedSubject` and `CompletedSubject` (deleted); `ErasedSubject` stays. Download words only for an approved Access or
  Export; any other approval but Rectification reads "Read the answer on My data rights."
- **Q13**: `CompleteTraineeProfileCommandHandler` takes `AccountNotices` in place of `IEmailSender`, and no longer takes
  `IOptions<WombatOptions>` (the link is `AccountNotices.LinkTo(MailRoutes.MyProgress)`). The name is
  `EmailWords.Name(first, last)` of the account `AccountNotices` reads.
- **P1**: `MyDataRightsWords.RemindersHelp` is the operator's full text, the 14 from `ReminderCadence.DraftUntouchedDays`,
  the nudge's days from the setting.

## Exactness

`OneOffEmailsTests` renders I01, I02, I03, X01, D01, D02, M01, M03, M04, M05, S01, S02, R01–R05 through their templates'
own `Build` with the boards' values and asserts the HTML equals `round-3/mail-markup/R3-‹id›.html` after
`EmailShellTests`' whitespace normalising: **all 17 equal, nothing differs beyond values**. P01 equals its markup once the
`href` attributes are removed from both (the board has none: T340's route, dsS5). M02's values are brackets and is checked
by words. Each text twin equals the board's (R3's own for M01, M03, M04, R05; the standing R2 twin for I01–I03, D01, D02,
M05, R01–R04, S01, S02, P01), and every subject and preheader equals the board's inbox row.

## Words shipped that no board draws (for `build-contracts.md` § 6)

| Words | Where | Replaces |
|---|---|---|
| "A coordinator asks for your feedback on ‹trainee› by ‹day›." | M01's preheader, K15 fallback | R3-M01's "Pieter Smit asks …" |
| "A coordinator asked for your feedback on ‹trainee›, and your response has not been received yet. …" | M04's first sentence, K15 fallback | R3-M04's "Pieter Smit asked …" |
| "It was revoked on ‹day›. It is no longer in force." | S02's preheader with no reviser (Spec § 18) | R3-S02's "Refilwe Mokoena revoked it on …" |
| "One of your STARs was revoked on ‹day›. It is no longer in force." | S02's first sentence with no reviser | Spec § 18 gives the first clause; the second is the board's |
| "Your ‹Objection or Erasure› request was approved" / "Approved on ‹day›. Read the answer on My data rights." | an approval of a type with nothing to download (K13 gives Objection; Erasure approved is always the erased shape, so this is reached only by a caller passing it) | none |
| S02's "Level:" line left out when the level has no label | the revocation's facts | R3-S02's two lines |
| "The link works for ‹n› minutes, once." / "It works once, for ‹n› minutes." | P01 with an `expiryMinutes` other than 60 | the 60 of the board |

The anonymity sentence's "learners’" and D01/D02's "programme’s" are curly, as the boards draw them (until T403 the
learners' sentence was straight).

## Not done, or for the integrator

- No migration, no `app.css`, no § 0 file, no DESIGN.md line (the data-rights page's section quotes no help text).
- `WrapHtml`: lane D's nine templates no longer call it.
- Files touched outside the lane's list, all mending constructions or quoted words: `CreditAfterProgrammeEndTests`,
  `FormerTraineeHomeQueryTests`, `EndedCurriculumListTests`, `InvitationDeliveryTests`, `InvitationTraineeFirstTests`,
  `MsfLinkDeliveryTests` (one new resend test), `PortfolioEpaProgressTests` (Infrastructure),
  `AccountInvitationDeliveryPostgresTests` (one new resend test: the in-memory provider cannot run the resend's
  `ExecuteUpdate`).
- `EmailLogLineTests:292`'s hand-built subject loses its "Dr" (a title) and gains the built form's window.

## Runbook Expects this changes (lane W)

Each "stub" line below becomes a mail by its reader, subject and link (the boards' Steps rows):
`act-1-setup.md:194, 214, 279, 287` (1.5, 1.7: R3-I02, "Your Wombat invitation: College admin at College of
Paediatricians of South Africa", no inviter); `act-2-onboarding.md:88` (2.16: R3-I01, Nolwazi Mbatha named), `:706`
(2.26: R3-I03, "Your new Wombat invitation link: …"), `:815` (2.29: R3-D01, "You are admitted: Paediatric EPA
Curriculum (11.1)"); `act-3-operations.md:1012, 1019` (3.37: R3-M01, Pieter Smit at Kgosi Kgari Teaching Hospital asks),
`:1139, 1154` (3.43: R3-M03, "New feedback link: Lerato Molefe (Default MSF), due by 2026-11-26"), `:1232–1234, 1246–1248`
(3.46: R3-M05, "Your MSF report is released: Default MSF", linking `/msf/my-reports/1`); `act-4-annual-review.md:1034,
1051, 1491` (4.36: R3-S02, "Your PAED-002 STAR was revoked"); `act-5-graduation.md:629–637` (5.17, 5.18: R3-S01, words
unchanged, now in the shell, through AccountNotices); `appendix-cross-cutting.md:69` (A.2.3: the help text, P1),
`:140, 163` (A.1.3: "Your Export request was approved"), `:253` (A.1.8: "Your Rectification request was rejected"),
`:312, 325, 340` (A.1.8a: "… was approved", "… is complete"); A.1.12 (R3-R05, subject unchanged, K16's footer);
A.4.4 unchanged (the reset is still sent by nothing).
