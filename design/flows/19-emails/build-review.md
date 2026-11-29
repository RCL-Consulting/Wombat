# Flow 19 build: the review

The merged `t403` (§ 0, lanes A–D, the render sweep `sweep.md`, lane W; at `ad411a2c`) reviewed 2026-11-28 by two
Sonnet agents: **the code** (`build-review-code.md`: 0 must, S1–S3, N1–N6; `has-pending-model-changes` clean,
Architecture 52/52, the mail PostgreSQL tests 18/18) and **the mails, pages and runbook** (`build-review-pages.md`: M1,
S1–S3, 9 nits, 31 NEW-word rows). The two files stay as they are; this one merges them. Severity: M must, S should, N nit.

## What holds

- The migration, its Designer and snapshot; the hook in `ActivityService` (recipients pure, before the first mutation;
  the send after both holds commit, inside `AccountNotices`' try; gates, holds and credit plan untouched; every D58 case
  tested); the committee handlers, Q17–Q19; the four jobs (Q20, the locked-account skip, a catch per send, K12, M2, K10);
  lane D (Q14, K15, graduation on `AccountNotices`, every tag and DeliveryKey); no free text and no address in a log line.
- Every mail's words, links, twins, subjects and To lines match the boards; 38 of 47 renders equal `mail-markup/`, the
  other 9 differ only by bracketed values; eight colours; the dark-mode overrides present; no pronoun or title anywhere.

## Must-fix

| # | From | Defect | Fix |
|---|---|---|---|
| M1 | pages M1 (lane B departure 3; confirmed by the sweep on `wombat_scenario_t403_sweep`) | A graduate opening a Ratified review (the C06 mail's link) is offered Lodge appeal and refused: "Only trainees can lodge appeals." | **The operator's B2.** Recommended: draw the lodge block only for someone holding Trainee, with a test. |

## Should-fix

| # | From | Defect | Fix |
|---|---|---|---|
| S1 | code S1 | `KeepsEarlierLink` (`MsfInvitationExpiryReminderJob.cs:207`) copies `MsfInvitation`'s private link-replace rule. | One public Domain member, used by both. |
| S2 | code S2 | The lodge's after-save catch (`LodgeAppeal.cs:127-165`) has no test. | A test with `PanelSeat.EligibleAsync` throwing: the appeal stands, nothing sent, a log line. |
| S3 | code S3, pages S2 | The reminder dialog quotes a sender name from the circuit's claim and an item line from the page's display name; the mail uses `NameOf(callerUserId)` (falling back to the id) and `ItemName`. | One source for each: the dialog uses `ItemName` and the same name read as the mail; never a user id. |
| S4 | pages S1 | Steps 1.1, 2.16, 2.26 expect log-sender states (Mail "Not configured", Delivery "Being sent"/"Not delivered", Resend) beside the sink's mail. | State the sender per Expect: the replay runs against an SMTP sink (Sent, no Resend); 2.26's resend is played with the sink refusing, or noted as the log-sender path. |
| S5 | pages S3 | 3.25–3.28, A.2.7, A.2.8 give subjects as "‹type› · ‹EPA›". | Write the exact subjects the build sends ("‹Actor› asks you: ‹type› · ‹EPA›" with the Do lines' values). |

## Nits

Code N1–N6 (`build-review-code.md`) and pages N1–N9 (`build-review-pages.md`), taken as one list by the fix pass,
including P1's help text omitting the "STAR expired" mail, and the "Someone" and "Dear ," fallbacks.

## For the operator

- **B1** (lane B departure 2): a graduate's menu does not list My committee reviews. Recommended: add it to their
  personal links beside My progress (`NavItems.PersonalFor`, a DESIGN.md row).
- **B2** = M1 above.
