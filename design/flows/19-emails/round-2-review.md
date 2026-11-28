# Flow 19 round 2: the review

Round 2 (`round-2/`, 135 boards plus `f19r2.css` and `canvas.json`: Spec 0 to 5, Steps 1 to 2, 38 messages at 600 with their
390 and text twins, dark K01 to K08, edge X01 to X04) drew structure A (the Letter, with C's copy box for one-time links and its
"Label: value" facts lines) for every one of the 19 templates and T320's new mails.

Reviewed 2026-11-28 from three sides, each a Sonnet agent: **the code** (`round-2-review-code.md`: K1 to K2 must, K3 to K16
should, K17 to K27 nit, and a T1 to T19 cost table), **the cast and words** (`round-2-review-cast.md`: 0 must, C1 to C7 should, C8
to C11 nit) and **the design system** (`round-2-review-ds.md`: 0 must, S1 to S5 should, N1 to N8 nit). The three files stay as they
are; this one merges them. Each must below was checked by the integrator in the code before it was carried. Severity: M must, S
should, N nit.

## What holds

- **Twins:** all 38 pairs of 600 and 390 boards have byte-identical mail markup. All 38 text twins start at the h1, have one `--` line,
  and carry every sentence, fact and link (all three reviews, by script). K01 to K08 and X03 to X04 equal the boards they stand for.
- **Markup:** 8 colour values, every one an `app.css` `:root` token. Every text pair is at least 4.5:1 and every contrast figure on the
  Spec is exact. No img, font, script or class dependence. Presentation tables, `lang` and `dir`, the preheader and the ghost table are all
  present. All 79 buttons are 44px at 390 and 600. No overflow at 390, edge boards included (ds). Round 1's M1 does not recur.
- **Code:** every route exists with its parameter and policy. Token lengths are 43 and 59. All five job times are the cron plus two hours.
  The opt-out label holds, and so do the three jobs it stops. `AccountNotices`' skip rules hold, and so do the inviter (Q14) and the
  resend facts. Appeals resolve as Dismissed or Remitted (D51). `ScheduledOn` is a `DateOnly` and the digest's window is inclusive. The
  five dead templates have no caller. **No board contradicts D58** (code).
- **Cast:** every name, role, institution, EPA, level, day and SAST time on a played board is the runbook's at its step.
- **Voice:** no gendered word, title, exclamation mark or free text. All dates are ISO, and every time is SAST in a nowrap span (cast).
- **Steps:** the Steps board holds all 37 steps, 27 that change and 10 that do not, and its quoted words match (cast, code).
- **The five open items are settled:**
  - "Paed Annual Review Panel" is the stored name.
  - Pieter Smit created the MSF campaign and opened it (`MsfCampaign.CreatedByUserId`).
  - Both notes, at 3.11 and 3.15, exist.
  - 3.5's time is 05:06 SAST (C1).
  - The digest's dates are consistent.

## Must-fix

| # | From | Defect | Checked | Fix |
|---|---|---|---|---|
| M1 | code K1 | R2-N03, the coordinator's reminder, says "Pieter Smit, a Coordinator at …" as fixed words. A Speciality admin or a Sub-speciality admin may send the same reminder, and the DATA table supplies no role. | `ProgrammeScope.cs:85-90` (`WaitingRoles` is three roles); `SendActivityReminderCommand.cs:155` (`ActingRole`) | Add the acting role's label to DATA. The sentence becomes "‹name›, ‹role label› at ‹institution›". An Administrator cannot send, so there is no case without a role. |
| M2 | code K2 | The item line "type · EPA · encounter date" on N01, N02, N04, N05 and N03's item would print a false date and EPA for a draft. `ObservedOn` is non-nullable and falls back to `CreatedOn`, and `EpaId` may be null. The draft job reads neither. | `Activity.cs:67-70` (`ObservedOn`, `ObservedOnSource`); `ActivityDraftNudgeJob.cs:70-78` (type name and age only) | State the rule on the Spec: the date only when `ObservedOnSource == Declared`, the EPA only when `EpaId` is set, and the type alone otherwise. Add that item to N05 as an Illustration. List the job's new reads in § 15. |

## Decisions for the operator (Q16 to Q20)

| Q | From | Question | Recommendation |
|---|---|---|---|
| Q16 | code K4 | Four seeded generic types (`mini_cex`, `dops`, `cbd`, `acat`) are born Requested. Their filing is a create, not a move, so D58's "a move into a state awaiting a `field:` actor mails the nominee" never fires for them. | **Apply the same rule on create:** the initial state's nominee is mailed after the create's save, with the same A01 mail. Otherwise the request mail depends on how a type is authored. |
| Q17 | code K7 | D58 mails a lodged appeal to the appeal body's chair. `AppealBodyAt` lists only members who may sit now, so a locked or moved chair is absent and the first entry is the External member. | **Mail the first member `AppealBodyAt` returns.** The sentence reads "You chair …" only when that member holds the Chair seat, and "You sit on …" otherwise. With nobody seated, send no mail and write a log line. |
| Q18 | code K8 | The ratification and remit mails link to `/committee/my-reviews/{id}`, which is open to `Trainee,Administrator` only. A registrar who graduates after a pre-graduation ratification (5.6) gets a refusal. | **Widen My reviews and the review page to `TraineeOrFormerTrainee`**, as My progress and My authorisations already are. That changes a flow 07 page, listed in § 15. |
| Q19 | cast C5, code K6 | 5.6's ratification issues 13 STARs, over T4's cap of ten items. An entrustment-only review has no outcome to print. | **The ratification mail's STAR list is not capped** (it is the record of what was issued, at most one per EPA), in EPA-code order (K27). Draw 5.6's mail ("Graduate (programme complete) · 13 STARs") and the entrustment-only shape, using `ReviewWords.Replaces`' fallback for a remit. |
| Q20 | code K14, cast C7 | A STAR issued with fewer than 30 or 7 days left passes several thresholds at once. The footer "sends this notice twice" is then false (S03 goes 19 days before). | **One notice per run: the highest stage passed and not yet sent.** The footer reads "Wombat sends this notice at 30 days and at 7 days before". Add the "tomorrow" and "today" forms. |

**T1 to T19 (PROPOSED in the ask):** the code supports all of them (code's table). The cost sits in T10 (the move template and hook:
high), T11 (committee: medium to high) and T12 (expiry: medium, a migration). The rest are low or trivial. **Recommend accepting all
nineteen**, with the corrections below.

## Should-fix (round 3 corrects these)

| # | From | Board(s) | Fix |
|---|---|---|---|
| S1 | code K3 | Spec § 15 | The nominee is `NomineeOf(workflow, transition.To, mergedDataJson)`, computed before the first change. The mail is sent after both holds commit, inside `AccountNotices`' try. |
| S2 | code K5 | A02 to A04, Spec 3 | Use "Read it on its page." for any move without a note, and keep the note sentence only for `requires_note`. § 15 says how the recipient's principal is built, and that `role:` and `scope:` moves are left out of "Your moves". |
| S3 | code K9 | Spec § 15 | List `ReminderWords.DialogMail` and `Detail`, their tests, and the runbook's 3.31 Expect as changes of this build. |
| S4 | code K10, K24 | N01 to N05, G footers | Add the nudge days to DATA as a setting. The 14 days become a shared constant. Footers name only the jobs that reader gets ("the other regular reminders"). Keep the cron clock times, with a note on the Spec that they are the defaults. |
| S5 | code K11 | N04, N05 | Change "submit or discard it" to "submit or cancel it". |
| S6 | code K12, cast C9 | G01 to G03 | Draw or settle the one-list and two-list sentences and the preheader. Order the mail's list as Programme trainees orders it: never filed first, then oldest last filing. |
| S7 | code K13 | R01, Spec 4 | Give the download sentence to Access and Export only. Give Objection its approved and rejected lines. List the five request types under T18. |
| S8 | code K15, cast C4 | M01 to M04 | Every MSF mail names `CreatedByUserId`. With no institution there is no "at …". With a blank or deactivated creator, the mail says "A coordinator asks…" and has no ask line. M04's reason: the campaign closed at 3.44, which removed the addresses. The first-link sentence in M04 must agree with M03 and with `MsfInvitation.cs:285`: a resend does not keep the old link. |
| S9 | code K16 | R05 footer | Change it to "Wombat sends nothing more about this account." |
| S10 | cast C1 | A02 | Write 05:06 SAST. |
| S11 | cast C2 | G, N, M, R05, K, X03; Spec § 6 | Print the addresses the runbook gives: smit@, zulu@, khumalo@, ndlovu@, and the two MSF respondents. Correct the Spec's sentence. |
| S12 | cast C3 | G02, G03, K04, X03 | Widen the Illustration reason to the invented MSF campaign and review, or use a label for the review that is not an annual progression review. |
| S13 | cast C5, C6 | Steps 2 | Add 5.6, 5.25 (a completion by another person, now mailed), 4.30 and 4.32 by name (4.32's outcome is "Deferred", the progression category, not D53's deferral) and 3.3's note. Run the word search over the whole runbook. |
| S14 | ds S1 | Spec S2 | In Outlook desktop only the label is the link. Reword "44 px in Outlook too" so it is about the cell. No VML. |
| S15 | ds S2 | all | Add `mso-line-height-rule:exactly` (with font-size and line-height) to the hairline and spacer cells. |
| S16 | ds S3 | K boards, Spec | Say on the Spec what a partial recolour does: a dark label on #2D6CDF at about 3.3:1, and #333333 on #121212. Add `[data-ogsc]` overrides for the button and body text. |
| S17 | ds S4 | G01 to G03 | Put the digest's "Open …" links in padded cells at 44px. |
| S18 | ds S5 | P01, G, N | Mark the hrefs with ‹…› brackets and the empty P01 hrefs as Illustration on the Spec, so the build does not copy them. |
| S19 | code K21, K22 | Spec § 15 | List the three other jobs under T274 (a catch per send). The shell builds the bodies only, and `Build` still returns the `EmailMessage` with its `Tags` and `DeliveryKey`. |

## Nits (one list, round 3 takes them)

- **The Spec and the counts:**
  - code K20: the Spec gives the board count as 133. It is 135, with 5 Spec boards.
  - cast C8: X01 calls its address 113 characters. It is 121.
  - ds N7: the size line leaves out two uses of 14px.
- **Words:**
  - code K17: M04's "built" words are not the built words.
  - code K18: write "no answer is recorded".
  - code K19: add the singular forms: "1 STAR", "1 day", "Your move on it: X.".
  - cast C11: C03 should say "with John van Rensburg (external)".
  - code K26: drop the per-item "Under review", and call the list "Reviews still to sit".
- **For the build:**
  - code K23: T340's token lifespan must equal the mail's 60 minutes.
  - cast C10: the row for 5.18 should note that the link now sits on its own line.
  - code K25: an assessor's request mail goes stale when the subject cancels. D58 stays as decided; note it as a known gap.
- **Markup:**
  - ds N1: drop the `a:hover` rule.
  - ds N2: drop the unused `.w-btn`.
  - ds N3: add a `format-detection` meta.
  - ds N4: Outlook's list indent.
  - ds N5: inline links are 19–21px tall at 390. Accept this for links in running text.
  - ds N6: the written-out URL is read aloud letter by letter. Accept.
  - ds N8: Outlook ignores `break-all`. Accept, because the copy box wraps.

## Result

Two musts, both facts the code cannot supply as drawn (M1 the reminder sender's role, M2 a draft's date and EPA), five decisions
(Q16 to Q20), and 19 shoulds. None needs a new structure. Round 3 is a correction round on the same canvas, followed by an item-by-item
check, as flow 18's was.
