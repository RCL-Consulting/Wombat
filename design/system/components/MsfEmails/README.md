# MsfEmails

The MSF mails (`Common/Email/Templates/MsfInvitationEmail.cs`, `MsfExpiryReminderEmail.cs`, `MsfReportReleasedEmail.cs`;
sent by `Features/MultiSourceFeedback/OpenMsfCampaign.cs` and `ResendMsfLinks.cs`,
`Wombat.Infrastructure/Scheduling/Jobs/MsfInvitationExpiryReminderJob.cs` and `Features/MultiSourceFeedback/
ReleaseMsfCampaign.cs`; who asks `MsfCampaignRequester.cs`): **a respondent is asked for feedback on a trainee by a link
of their own, reminded before the last day, and the trainee is told when their report is released.** Flow 19 (T403,
2026-11-29, `921a8c6c`; boards R3-M01 to M05; K15, K12) redrew them in the shell (EmailShell); the anonymity sentences and
the release's two were built before it and kept (build-contracts § 5). The campaign's pages are the MSF group's
(MsfCampaignPage, MsfReport, MyMsfReports, MsfRespond).

## Who gets one

- **The request** (M01, M02) and **a new link** (M03): each respondent's address, with or without a Wombat account, when a coordinator opens the campaign or resends its links. Only that respondent's mail carries
  their link.
- **The reminder** (M04): a respondent who has not answered, before the last day, from the daily job. It keeps the earlier
  link working and says so.
- **The report released** (M05): the trainee, through `AccountNotices`.
- **Who asks** is the campaign's creator with their institution ("Pieter Smit at Kgosi Kgari Teaching Hospital"), never
  who pressed Open or Resend nor the job (`MsfCampaignRequester`, K15), so the three mails a respondent may get name the
  same person; with no name, "A coordinator".

## The mails

| Board | Subject | Heading | Body | Action |
|---|---|---|---|---|
| M01 | "Feedback request: Lerato Molefe (Default MSF, 2026-11-29 to 2026-12-13)" | "Give feedback on Lerato Molefe" | "Pieter Smit at Kgosi Kgari Teaching Hospital asks for your multi-source feedback on Lerato Molefe, a trainee you have worked with." · "The link below is yours alone and takes one response. The last day to respond is 2026-12-13." · Questionnaire and Feedback window; after the action, the anonymity sentence | Give feedback, **the copy box** (a one-time link) |
| M02 (learners) | "Feedback request: Pieter du Plessis (Learner feedback (interim questionnaire), …)" | | "… asks for your feedback on the teaching of Pieter du Plessis, a trainee who has taught you." · "… together with the other learners’ feedback." | |
| M03 (a new link) | "New feedback link: Lerato Molefe (Default MSF), due by 2026-12-13" | | adds "This is a new link to the same request. Use this one: an earlier link may no longer work." | |
| M04 | "Reminder: feedback on Lerato Molefe (Default MSF) is due by 2026-11-26" | "Your feedback on Lerato Molefe is due" | "Pieter Smit asked for your feedback on Lerato Molefe, and your response has not been received yet. The last day to respond is 2026-11-26." · after the action "Use this link. If you have already started with the link in an earlier email, that one also works until 2026-11-26. Both links are yours alone, and between them take one response." | |
| M05 | "Your MSF report is released: Default MSF" | "Your MSF report is released" | "Your multi-source feedback report, Default MSF, was released to you on 2026-11-29 by Pieter Smit." · "Read it on MSF reports. This email holds none of the feedback." | Read your MSF report |

- **The anonymity sentence**, after the action on a respondent's mail: "Your name and email address are never shown to
  Lerato Molefe. They see the feedback only after the campaign has closed and a coordinator has reviewed and released it,
  grouped by respondent role."
- **A respondent's footer**: "You got this email because Pieter Smit added this address to a feedback request about
  Lerato Molefe. If you did not expect it, ignore it: no answer is recorded unless you respond." and "Questions about this
  request: ask Pieter Smit at Kgosi Kgari Teaching Hospital."; the trainee's: "… because a feedback report about you was
  released in Wombat."
- **No feedback in a mail**: the release mail holds none of it, and says so.

## Contrast

The shell's eight colours in its seven pairs (EmailShell); the copy box's edge 3.80:1, not text.

## Known gaps

- **T404** (proposed): the release mail's link opens My MSF reports, which refuses anyone no longer a Trainee, so a
  graduate whose report is released after the end reads a refusal.
