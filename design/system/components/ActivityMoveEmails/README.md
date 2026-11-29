# ActivityMoveEmails

The mails an activity's move sends (`Common/Email/Templates/ActivityMovedEmail.cs`, `BuildRequest` and `BuildMoved`; whom
they go to `Features/Activities/Services/MoveRecipients.cs`; the after-commit half, names, labels and the send
`Wombat.Infrastructure/Activities/ActivityMoveNotices.cs`, called from `ActivityService`): **the person a move hands an
activity to is told it waits for them, and its registrar is told when someone else moved it.** Flow 19 (T403 with
T320, 2026-11-29, `921a8c6c`; boards R3-A01 to A05, X02; D58, Q16, P2, K19, M2) made them. Until then four fixed mails
(`AssessmentRequestedEmail`, `…AcceptedEmail`, `…CompletedEmail`, `…DeclinedEmail`) were written and sent by nothing; no
move mailed anyone (T320). Drawn in the shell (EmailShell).

## Who gets one (D58, `MoveRecipients.For`, pure)

- **The nominee** of the state the move enters (`AwaitingNominees.NomineeOf`, the daily nudge's own reading, so the two
  cannot name different people), when set, not the mover and not the subject: `BuildRequest`.
- **The subject** (the registrar), when the mover is not the subject: `BuildMoved`.
- **Nobody else.** A `role:` or `scope:` actor is never mailed; **the mover is never mailed about their own move**. A
  create that is itself the filing mails **only its nominee** (Q16, P2).
- After the save and both credit holds commit, through `AccountNotices` (a missing, deactivated or address-less account
  skipped; the reminder opt-out not read: this is one-off mail). A send that fails is logged by the recipient's id and
  fails nothing.

## The mails

| Board | Subject | Heading | Body | Action |
|---|---|---|---|---|
| A01 (a move into a nominee's state) | "Anele Dlamini asks you: Mini-CEX (Paediatrics) · PAED-001" | "A request waits for you" | "Anele Dlamini submitted a Mini-CEX (Paediatrics) on 2026-11-29 at 05:53 SAST and named you. It is now Requested, in your Activity inbox." · "Your moves on it: Complete or Decline." · the facts | Open the Mini-CEX (Paediatrics) |
| A05 (a create) | "Anele Dlamini asks you: Mini-CEX · PAED-001" | the same | the same, the moves the new state offers ("Accept, Decline or Cancel") | the same |
| A02 | "Your Mini-CEX (Paediatrics) · PAED-001 moved to Completed" | "Your Mini-CEX (Paediatrics) moved to Completed" | "David Naidoo chose Complete on 2026-11-29 at 05:54 SAST: Requested → Completed." · "Read it on its page." · the facts | the same |
| A03 (a move that requires a note) | "… moved to Declined" | | "Fatima Khumalo chose Decline on …" · "Fatima Khumalo left a note: read it on its page." | |
| A04 | "Your Reflective Exercise (Paediatrics) · PAED-001 moved to Draft" | | "Sarah Botha chose Return on …" | |

- **The preheader** adds to the subject: "Requested. It is in your Activity inbox: Complete or Decline.", "David Naidoo
  chose Complete. Read it on its page."
- **The facts** (M2): "EPA: PAED-001 — Providing paediatric emergency care to children" only when the activity has an
  EPA, "Date observed: 2026-11-19" only when someone stated the date; neither, no facts. With no EPA the subject drops
  " · ‹EPA›".
- **Your moves on it** by `OrList`, the moves the reader may take in the new state ("Your move on it: Accept." for one;
  none, no line, K19). Every state and move by the pinned workflow's label, never its key (T220).
- **"a" or "an"** by how the type's name is said (`ActivityMovedEmail.Article`: "an MRI review", "a DOPS").
- **The footer**: "You got this email because Anele Dlamini named you on this request." with "Questions about it: ask
  Anele Dlamini."; "You got this email because David Naidoo moved an activity of yours." with no ask line. A mover the
  directory cannot name is "Someone", and the mail then has no ask line.
- **No free text**: never the note, a decline's or return's reason or a form answer; only that a note was left.

## Rules

- One action, the activity's page (`MailRoutes.Activity`); the written-out link under it, since it is no one-time link.
- Not periodic: no opt-out line; the reminder opt-out does not reach it (My data rights' help says so, P1).

## Contrast

The shell's eight colours in its seven pairs (EmailShell); nothing of its own.

## Known gaps

- None the replay met (acts 3 and A, 3.25–3.28, A.2.7, A.2.8).
