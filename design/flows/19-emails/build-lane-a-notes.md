# T403 lane A: an activity's move (T320's first half, D58 with Q16 and P2)

Branch `t403-a`, cut from `t403` at `620ecb78` (after § 0). What lane A built, and what the integrator and the later lanes
must know beyond `build-contracts.md` § 1.

## What is built

- `src/Wombat.Application/Features/Activities/Services/MoveRecipients.cs`: `MoveRecipients.For(Workflow, string toState,
  string dataJsonAfter, string subjectUserId, string actorUserId)` returning `MoveRecipient(UserId, MoveRecipientKind)`,
  `MoveRecipientKind { Nominee, Subject }`, exactly as § 1 names them. Pure; the nominee is
  `AwaitingNominees.NomineeOf(workflow, toState, data)`, kept when it is neither the mover nor the subject; the subject
  when the mover is not the subject. Nominee first, then subject, when both.
- `src/Wombat.Application/Common/Email/Templates/ActivityMovedEmail.cs`: `BuildRequest(toEmail, ActivityMoveEmailContent,
  ActivityRequestKind, activityUrl)` (R3-A01, A05, X02) and `BuildMoved(toEmail, ActivityMoveEmailContent, activityUrl)`
  (R3-A02 to A04). `ActivityMoveEmailContent` is a public record of plain values (type name, EPA code and title, the
  encounter date's label and day, the actor's name, the instant, the move's and both states' labels, `RequiresNote`, the
  reader's moves); `ActivityRequestKind { Submitted, Filed, Chose }`. Tags `["activity", "activity-request"]` and
  `["activity", "activity-moved"]`; no `DeliveryKey`.
- `src/Wombat.Infrastructure/Activities/ActivityMoveNotices.cs` (`internal sealed`), with `internal sealed record
  ActivityMove(TransitionKey?, FromState, ToState, RequiresNote, ActorUserId, OccurredOnUtc)` (a null key is a create).
  One `AccountNotices.SendAsync` per recipient, kinds "activity request" and "activity move". The build delegate reads,
  once for all recipients of a move: the mover's name (`WombatIdentityUser`), the EPA (`Activity.EpaId`), the type's name,
  the pinned schema's observation field label when `ObservedOnSource` is `Declared`. "Your moves" is
  `ActivityMoveNotices.ReaderMoves`: the moves out of the new state whose actor rule has no `role:` and no `scope:` arm,
  asked of `ActorRuleMatcher.Matches` with a principal of the reader's `NameIdentifier` and `Role` claims, against the
  activity as saved, labelled by the pinned workflow.
- `src/Wombat.Infrastructure/Activities/ActivityService.cs`: the constructor's last argument `AccountNotices? notices =
  null` (after `traineeCreditLock`), and `internal bool SendsMoveNotices` for the wiring test. `TransitionAsync` computes
  `MoveRecipients.For(workflow, transition.To, mergedDataJson, activity.SubjectUserId, input.ActorUserId)` and the from
  state after `EvidenceEpaResolver.ResolveAsync`, the last read, immediately before `StampObservedOn` (the first
  mutation), and sends after `traineeHold.CommitAsync`. `CreateDraftAsync` sends after its `SaveChangesAsync`, to the
  `Nominee` only (P2), with `workflow.InitialState`, `activity.DataJson` and the create's instant. Nothing else in either
  method moved. `SaveDraftAsync` and `StageCompletedAsync` are untouched and send nothing.

## Departures and settlements

- None from § 1's names. `ActivityMoveEmailContent`, `ActivityRequestKind`, `ActivityMove` and `ReaderMoves` are new
  names, read by no other lane.
- The request's first sentence chooses its verb by the move's key: `submit` "submitted", a create "filed", any other key
  § 6 row 4's "chose ‹Move›". The kind is decided in `ActivityMoveNotices`, not in `MoveRecipients`.
- The mover's name falls back to "Someone" when the directory row has no name (never in practice: the mover is signed in).

## Words shipped that no board draws (for `build-contracts.md` § 6)

| Words | Where | Replaces |
|---|---|---|
| "‹Actor› asks you: ‹type›" (no " · ‹EPA›") | the request's subject, an activity with no EPA | R3-A01's "… · PAED-001" |
| "Your ‹type› moved to ‹State›" (no " · ‹EPA›") | the moved mail's subject, an activity with no EPA | R3-A02's "Your ‹type› · PAED-001 moved to …" |
| "an ‹type›" when the type's name begins with a vowel letter ("an ACAT") | the request's first sentence | R3-A01's "a ‹type›" |
| "Someone" for a mover with no name on record | every move mail | the actor's name |
| "Your move on it: ‹X›." (K19), in the body and the preheader's tail | both mails | "Your moves on it: …" at one move |
| § 6 rows 3, 4 and 5 as written | the request mail | R3-A01's preheader, first sentence and facts |

## The markup

`ActivityMovedEmailTests` rebuilds R3-A01, A02, A03, A04, A05 and X02 from their boards' values: each one's HTML equals
`round-3/mail-markup/R3-‹id›.html` exactly after whitespace between tags is removed (A05 after its rendered values are put
back to the board's brackets), and A01, A02, A05 equal their R3 twins and A03, A04 the standing R2 twins line for line.
No difference beyond values.

## Runbook lines whose Expect this changes (lane W)

3.3 (David Naidoo mailed "Anele Dlamini asks you: Mini-CEX (Paediatrics) · PAED-001", `/activities/1`; the Note about the
unsent templates goes), 3.5 (Anele Dlamini mailed "… moved to Completed"), 3.11 (Sipho Ndlovu mailed "… PAED-002 moved to
Declined", no word of the note; the empty decline is refused and mails nobody), 3.12, 3.13–3.17 (3.15's Return mails Sipho
Ndlovu R3-A04's shape, "Your moves on it: Submit or Cancel."), 3.20–3.29, 3.33, 5.24, 5.25, 6.16, 6.18, A.2.7, A.7.1,
A.7.2, README:50's example step 3.4, `coverage.md:227` ("Undecided" to D58). Beyond the Steps boards: a creator who is not
the subject submitting for a registrar mails the nominee and the registrar ("Your ‹type› moved to Requested", with "Your
move on it: Cancel."); a generic Mini-CEX's `accept` mails the registrar ("… moved to Accepted", "Your move on it:
Cancel."); a registrar's cancel mails nobody (K25).

## Tests

- Application: `Activities/MoveRecipientsTests` (15, every D58 case on the shipped workflows), `Email/ActivityMovedEmailTests`
  (29, the boards and the edge forms); the comment at `Features/Dashboards/TraineeDashboardQueryTests.cs:187` corrected.
- Infrastructure: `Activities/ActivityMoveNoticeTests` (23, T320's Verification against `ActivityService` with a recording
  sender: after the save, each refusal, a deactivated nominee, a throwing sender, the creates, the silent paths, the pinned
  version), `Activities/MoveNomineeSeedCatalogueTests` (22, one per seeded type, and a guard that at least ten states name a
  nominee), `Activities/ActivityMoveNoticeWiringTests` (the container's service mails).
- Integration: `Activities/ActivityMoveNoticePostgresTests` (2: each mail finds its move committed on a second connection,
  with both holds; a `NomineeGate` refusal mails nobody and writes nothing). Checked by hand that it fails when the send is
  moved before the holds' commit.
