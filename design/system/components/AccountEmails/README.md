# AccountEmails

The one-off mails about a person's account and record (`Common/Email/Templates/InvitationEmail.cs`, `AdmissionEmail.cs`,
`GraduationEmail.cs`, `EntrustmentDecisionRevokedEmail.cs`, `DataRightsDecisionEmail.cs`, `PasswordResetEmail.cs`; sent by
`Features/Invitations/IssueInvitation.cs` and `ResendInvitation.cs`, `Features/Trainees/AdmitTrainee.cs` and
`CompleteTraineeProfile.cs`, `Features/EntrustmentDecisions/RevokeEntrustmentDecision.cs`,
`Features/DataRights/Commands/ApproveDataRightsRequest.cs`, `RejectDataRightsRequest.cs` and
`CompleteRectificationRequest.cs`; the delivery rules `Common/Email/AccountNotices.cs`): **a person is told once, when
it happens, that they are invited, admitted, done with their programme, that a STAR of theirs was revoked, or how
their data rights request was decided.** Flow 19 (T403, 2026-11-29, `921a8c6c`; boards R3-I01 to I03, D01, D02, S01, S02,
R01 to R05, P01; Q13, Q14, K15) redrew them in the shell (EmailShell) and moved the graduation mail onto
`AccountNotices` (Q13). Their built sentences were kept (build-contracts § 5); the subjects, preheaders, headings and
footers are new.

## Who gets one

The person it is about, after the command's save, through `AccountNotices`: a missing, deactivated or address-less
account is skipped, the reminder opt-out is not read, and a failed send is logged by the user's id and fails nothing.
**The invitation** goes to the invited address, before any account exists; **the erasure** to the address the account
held, read before it was erased (`SendToAddressAsync`), and nothing is sent about that account after it.

## The mails

| Board | Subject | Heading | Body | Action |
|---|---|---|---|---|
| I01 | "Your Wombat invitation: Trainee at Kgosi Kgari Teaching Hospital" | "Register for Wombat" | "Nolwazi Mbatha invited you to Wombat as Trainee in Paediatrics / Paediatrics at Kgosi Kgari Teaching Hospital." · "Register with the link below. It is yours alone, and it works until 2026-12-13." | Register for Wombat, **the copy box** (a one-time link) |
| I02 (the College's) | "Your Wombat invitation: College admin at College of Paediatricians of South Africa" | | "You are invited to Wombat as College admin at …" (no inviter named) | |
| I03 (resent) | "Your new Wombat invitation link: …" | | "This is a new link. It replaces the link in the earlier email, which no longer works. …" | |
| D01 | "You are admitted: Paediatric EPA Curriculum (11.1)" | "You are admitted" | "You have been admitted to the Paediatric EPA Curriculum (11.1), in training year 4." · "If you were signed in to Wombat, you have been signed out once: sign in again to log activities and follow your progress." | Sign in to Wombat |
| D02 (before the start) | the same | | "… Your programme starts on 2027-01-15." | |
| S01 | "Congratulations on completing Paediatric EPA Curriculum" | "Your programme is complete" | "Dear Lerato Molefe," · "Congratulations on completing your training programme, Paediatric EPA Curriculum, as of 2026-11-29." · "Your record of the programme stays in Wombat, read-only. …"; after the action "We wish you every success in the next stage of your career." | Open My progress |
| S02 | "Your PAED-002 STAR was revoked" | "A STAR was revoked" | "Refilwe Mokoena revoked one of your STARs on 2026-11-29. It is no longer in force." · "My authorisations lists it under No longer in force, with the reason, and its certificate states it." · EPA and Level | Open My authorisations |
| R01 to R04 | "Your Export request was approved", "Your Rectification request was rejected", "… was approved", "… is complete" | the subject | "Your ‹type› request was ‹approved› on 2026-11-29." and where to read the answer: "Read the answer, and download your data, on My data rights.", "It is being corrected. You will be emailed again when it is complete; …", "Read what was corrected on My data rights." | Open My data rights |
| R05 (erasure) | "Your personal data has been erased from Wombat" | "Your personal data has been erased" | "Your Erasure request was approved on 2026-11-29, and your personal data has been erased from Wombat." · "Your account is closed, and you can no longer sign in. Your training records are kept under a name that identifies nobody." | none |
| P01 | "Reset your Wombat password" | "Choose a new password" | "Someone asked to reset the password of the Wombat account for ‹address›. If it was you, choose a new one with the link below. It works once, for 60 minutes." · "If you did not ask, ignore this email: your password stays as it is." | Choose a new password, the copy box |

- **The footers**: "You got this email because Nolwazi Mbatha invited ‹address› to Wombat. If you did not expect it,
  ignore it: nothing happens unless you register." with "Questions about this invitation: ask Nolwazi Mbatha." (the
  College's names nobody, K15); "… because your Wombat account was admitted to a training programme." with "Questions
  about your programme: ask your programme’s coordinator."; "… because your Erasure request was carried out. Wombat sends
  nothing more about this account."; the others one why sentence. None is periodic, so none has the opt-out.
- **The address** in a sentence breaks anywhere (R3-X01).
- **No free text**: never a revocation's reason, a request's reason or an answer's words (T101); the mail sends the reader
  to the page that holds them.
- The greeting only on the graduation ("Dear Lerato Molefe,", the built one), none for a blank name.

## Contrast

The shell's eight colours in its seven pairs (EmailShell); the copy box's edge 3.80:1, not text.

## Known gaps

- **The reset mail is sent by nothing** until T340 (self-service reset, queued); its preview's link is the capture's
  placeholder for T340's page.
- Met in the replay, not the mails': T286 (account leftovers: emails unique only by check), queued.
