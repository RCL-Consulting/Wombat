# Flow 19 build review: the mails, the pages and the runbook (T403 with T320)

Reviewed 2026-11-28, branch `t403` (merged at `ad411a2c`), worktree `C:\dev\Wombat\.claude\worktrees\t403`. Read-only: nothing committed, no source changed. Scripts are in the scratchpad (`words.py`, `markup.py`, `struct.py`, `cmp2.py`, `cmp3.py`, `shell.py`, `newwords.py`), run with `python -I`.

**Method.**
- Mail markup: each of the 47 renders in `build-render/` against its `round-3/mail-markup/` file, whitespace between tags removed.
- Mail words: the text of each render against the text of its markup, brackets (‹…›) as wildcards. Subject and To of the 55 renders (`meta.json`) against the boards' lines. Every text twin (`.txt`) against its R3 or R2 twin board, line by line. Preheaders.
- Shell rules over all 55 renders: eight palette literals only, no `img`/`script`/`link`/`@font-face`/`href="#"`, every coloured class has its colour inline, only absolute `https://wombat.rcl.co.za` links, and no gendered pronoun or title.
- Dark-mode overrides: the seven `[data-ogsb]`/`[data-ogsc]` rules, the 480 px rule and the `color-scheme` meta searched for in every render.
- Chromium: the sweep's 600/390 and style-stripped captures were not re-run (no Playwright here). X03's stripped capture and the graduate's review page were viewed.
- Code: every string literal of the 19 templates, `ReminderWords` and the move notices, checked for a fragment on no board.
- Runbook: `git diff d7e01f6b..t403 -- execution/knowledge/scenario-paediatrics`, each changed Expect against the renders and `R3-0-steps*`. The diff was also classified by block, to see whether any added line sits inside a dated `Actual`, `Gap` or `Replay check`.
- The two design checks: `check_verbatim_steps.py` exits 0 (442 steps) and `check_flow_completeness.py` exits 0 (332 steps, none unnamed).

**Counts: 1 must, 3 should, 9 nit. NEW words: 31 rows (below).**

## What holds

- **Markup.** 38 of 47 renders equal their `mail-markup/` file byte for byte once whitespace between tags is removed. The other 9 (A05, C07, C08, G02, G03, M02, N02, N05, X03) differ only by values put into brackets or wrapped in the shell's nowrap span. With those spans set aside, their tag, style, class and attribute sequences are identical (script `struct.py`).
  - P01 differs only by the `href` the board omits (T340).
  - X03 and X04 differ by the two-rule `<style>` the boards draw for the style-stripped check. The renders carry the full block, as the sweep said.
- **Words.** Text, preheaders, subjects and To lines agree with the boards. The only differences are three values: N05's "draft for 1 day" against "‹n› days" (K19's singular), and P01's button and link carrying the placeholder URL.
- **Twins.** All 23 R3 twins and all 20 R2 twins agree line by line. The one difference is N05's value.
- **Shell rules.** None of the 55 renders breaks any of them.
- **Dark mode.** All 55 renders carry the seven Outlook.com overrides, the 480 px rule and `color-scheme`/`supported-color-schemes`.
- **Pronouns and titles.** No gendered pronoun and no title in any render. The runbook diff adds none to the runbook. The four "his" in `design/flows/19-emails.md` are verbatim copies of existing step headings in the sync (5.24, 5.27, A.4.4, A.7.2).
- **No free text.** Reading the templates, no note, reason, rationale, condition or form answer reaches a subject, preheader or body. A note is only said to exist ("‹Actor› left a note: read it on its page.", where the move requires one).
- **P1.** `MyDataRightsWords.RemindersHelp` equals the operator's P1 text word for word, with the 14 from `ReminderCadence.DraftUntouchedDays` and the 5 from the setting. A.2.3's Expect quotes it exactly.
- **Q18 pages.** `MyReview.razor` and `MyReviews.razor` take `TraineeOrFormerTrainee`, as My progress does, and the handlers read by the caller's own id. `NavOwners`:
  - `MyReview` keeps the Trainee's row and gains the personal-link row.
  - `MyReviews` gains the personal-link row.
  - The page words (`ReviewWords.Replaces` and `StaysInForce`) return the moved clause plus "." — the same words as before, with the straight apostrophe kept for the page.
- **Reminder dialog (3.31).** The subject quoted is `AssessorPendingNudgeEmail.ReminderSubject`, in curly quotes. The sender is the claim's display name; the mail's sender is the directory's name for the caller. The two agree for any person with a name.
- **Runbook edits.** Every changed Expect names the right reader, subject and link against the renders:
  - 1.5, 1.7, 2.2–2.7, 2.16, 2.26, 2.29
  - 3.3, 3.5, 3.11–3.17, 3.21–3.29, 3.31, 3.32, 3.33, 3.37, 3.43, 3.46
  - 4.27, 4.29–4.32, 4.36, 4.43, 4.46, 4.47
  - 5.6, 5.17, 5.18, 5.22, 5.24, 5.25
  - 6.16, 6.18
  - A.1.3, A.1.8, A.1.8a, A.1.12, A.2.3, A.2.4, A.2.6, A.2.8, A.2.9, A.7.1, A.7.2
  - `coverage.md:227` is now D58.
  - The R3 board is read for each R2-cited row (A9). The run-line words (" Sends failed n.", " Trainees skipped n.") match the jobs' log templates.
- **Dated lines.** No added line sits inside an `Actual`, `Gap` or `Replay check` result. Two paragraphs of end-of-act state are reworded (act-5:974, appendix:2049–2053); see N7.

## Must

### M1. A graduate who opens the review the ratification mail links to is offered Lodge appeal and refused
- Evidence:
  - `MyReview.razor` draws the lodge block from the review's state alone (Ratified).
  - `CommitteeDecisionAuthorization.DemandLodgesAppeals` (`:1136`) demands the Trainee role.
  - The sweep (fault 2, `build-render/pages/graduate-lodge-1280.png`, viewed) shows Lerato Molefe pressing Lodge appeal on `/committee/my-reviews/1` and getting "Only trainees can lodge appeals." under "What happens next" and a filled reason box.
  - R3-C06 (Step 5.6) sends her to `/committee/my-reviews/7` at graduation, so the path is built into this flow. Q18 is what opened it, so the build caused it, and it was left open in the sweep.
  - An Administrator can no longer reach the page at all, which is intended.
- Fix: draw the lodge block (reason, dialog, Lodge appeal) only when the caller holds the Trainee role. For a former trainee draw no block, or one sentence of the page's own ("Appeals are lodged by a registrar in training."). Add a bUnit test: a former trainee on a Ratified review sees no Lodge appeal.
- Also: `DemandLodgesAppeals` stays as it is. Add one sentence to Step 5.22's Expect so the replay checks that review 7 shows no lodge block.
- The alternative, that a graduate may appeal, is a product decision (a Domain rule and D-numbered) and is not recommended inside this fix pass.

## Should

### S1. Steps 1.1, 2.16 and 2.26 expect log-sender states under a sink, and 2.26's Expect also expects the sink's mail
- Evidence: README § Mail now says the replay runs against an SMTP sink only with `smtp=keep`, and otherwise at the log sender. Lane W wrote the mail Expects as read in the sink. Three Expects were left at log-sender states:
  - **1.1's Note** (act-1:75): "The replay sets no mail server, so Mail reads Not configured throughout." With a sink set, `GetAdministratorDashboardSummaryQuery` reads `IEmailHealth.IsConfigured` as true, and Home's Mail line reads "OK", "Mail is sent. Last sent …; none dropped in the last 24 hours." (`AdministratorHomeWords.Mail`). The line "Mail is written to the log, not sent." appears only with `Email:SmtpHost` empty.
  - **2.16's Expect** says Delivery reads "Being sent". With a sink, `EmailWorker` reports the send, `AccountInvitationDeliveryRecorder` sets `SentOn`, and `Invitation.DeliveryOf` returns Sent within seconds.
  - **2.26.** Its Expect says Delivery "Not delivered" with the warning icon and the Resend button, and also expects the new link's mail (R3-I03) at duplessis@. Resend is offered only for NotDelivered (`ResendInvitation.cs:126`), which the sink never produces; its own Note says it "needs the log sender". Under the log sender the mail has no address (T282), so "duplessis@kgk… is emailed" cannot be read.
- What the build sends at 2.26 is R3-I03 exactly: subject "Your new Wombat invitation link: Trainee at Kgosi Kgari Teaching Hospital", naming Nolwazi Mbatha, the original issuer.
- Fix: mark each Expect with its sender, e.g. "(log sender)" on 1.1's Mail line, 2.16's Delivery "Being sent" and 2.26's Delivery and Resend. Say at 2.26 that the mail is read in the log (subject and text, no address) and that the sink replay reads it by playing 2.26 on a restart with the log sender, or accepts a Gap. Leave the Actuals untouched.

### S2. The reminder dialog's item line is not always the mail's item line
- Evidence: `ReminderWords.DialogMail` uses `ActivityListWords.NameOf(item)`, the page's display name (`ActivityDisplayNames.Compose`: "Type · PAED-004 · 2026-10-01", but "Type · no EPA yet · no date" and a nominee suffix on a name collision). The mail uses `AssessorPendingNudgeEmail.ItemName` (type, EPA code only when set, date only when declared), which leaves those segments out. The result text "It named …" (`Detail`) uses `result.ActivityName`, which is also the display name.
- Both agree for every activity in the replay (type, EPA and a declared date). They differ for a request with no EPA or no date, or on a collision, where the dialog and the result would quote words the mail does not contain, against the dialog's own claim of saying "exactly what the assessor will read".
- Fix: build the dialog's item and the Sent detail with `ItemName(type, epaCode, declaredOn)`. The query already reads the EPA code and the date, and the command already passes them to the mail. Add one test for a request with no EPA.

### S3. Steps 3.25, 3.27, 3.28, A.2.7 and A.2.8 expect subjects as placeholders: "‹type› · ‹EPA›"
- What the build sends: "‹Actor› asks you: ‹type's full name› · ‹EPA code›", from the pinned type's name and the EPA's code alone (no title), or "‹Actor› asks you: ‹type›" if the activity has no EPA. "Your ‹type› · ‹EPA› moved to ‹State›" likewise.
- All the values are in the steps' Do lines, so the Expects can be exact. Fix: 3.25's six subjects are
  - "Lerato Molefe asks you: Mini-CEX (Paediatrics) · PAED-001" (Zulu);
  - "… Case-Based Discussion (Paediatrics) · PAED-001" (Naidoo);
  - "… DOPS (Paediatrics) · PAED-001" (Patel);
  - "… Mini-CEX (Paediatrics) · PAED-012" (Botha);
  - "… Case-Based Discussion (Paediatrics) · PAED-012" (Khumalo);
  - "… Direct Observation (Paediatrics) · PAED-010" (Zulu).
  Do the same for 3.26's six completions and for 3.27 and 3.28. A.2.7 and A.2.8 keep "‹EPA›" only where the step does not fix the EPA; say so.
- 3.17 ("chose Record discussion"): the build sends "Sarah Botha chose Record discussion on ‹day› at ‹hh:mm› SAST: Awaiting discussion → Discussed." The move's label is `WorkflowTransition.LabelFor("record_discussion")`, and the Expect is right. See N5.

## Nit

- **N1. 4.27's `Gap:` line** ("F-4.27a, T320 (still: … no mail is written)") is a dated result and was left as recorded, correctly. The build closes it (Lerato Molefe is mailed R3-C01). Add an undated `Note:` "F-4.27a is closed by T403: the mail is sent" so the next replay does not re-record the old gap. Lane B's notes say the same.
- **N2. P1's text** names "a STAR revoked or about to expire" but not "has expired", which S05 sends. The text is the operator's, so say so in the handoff. If kept, no change.
- **N3. "Someone"**: a mover with no name reads "Someone named you … Questions about it: ask Someone." Drop the ask line for the fallback, as K15 does for an unnamed coordinator. Never happens in practice, since the mover is signed in.
- **N4. Article by first letter** ("a"/"an" in `ActivityMovedEmail.Article`): right for every seeded type ("an ACAT", "a DOPS", "a Mini-CEX"), wrong for a builder-authored "MRI review" or "SBA" ("a MRI"). Accept, or say "filed ‹type›" with no article.
- **N5. Move labels read mid-sentence** capitalised ("chose Record discussion", "chose Sign off"), as the boards' "chose Complete" does. Consistent; accept.
- **N6. `GraduationEmail`** greets "Dear {name}," and would read "Dear ," for an account with no name (`EmailWords.Name` returns empty). Fall back to no greeting.
- **N7. Two state paragraphs** (act-5:974 and appendix-cross-cutting:2049–2053) mix a dated T400 replay fact ("since the app's restart in Act 6, the three digests …") with the new move mails in the present tense. Give the move mails their own sentence.
- **N8. Reminder dialog sender**: the dialog's name is the sign-in claim (read once at `OnInitializedAsync`), the mail's the directory's, so a rename mid-session shows the old name in the dialog. Accept.
- **N9. R3-P01's render** carries the placeholder `href` "‹T340’s reset page›?token=…". The template is uncalled (T340); nothing to change.

## The NEW words (for `build-contracts.md` § 6, rows 10 on)

All 31 rows below were read for plain English, no gendered pronoun, no title and no free text: all pass unless the last column says otherwise. Rows 1 to 9 are already in § 6; the dialog's rows 6 and 7 and the help text (row 9) were checked above and read well.

| # | Words | Where | Replaces |
|---|---|---|---|
| 10 | "‹Actor› asks you: ‹type›" and "Your ‹type› moved to ‹State›", no " · ‹EPA›" | lane A, subjects of an activity with no EPA | R3-A01's and A02's subjects |
| 11 | "an ‹type›" before a vowel letter | lane A, request's first sentence | "a ‹type›" (N4) |
| 12 | "Someone" for a mover with no name | lane A | the actor's name (N3) |
| 13 | "Your move on it: ‹X›." (one move) | lane A, body and preheader | "Your moves on it: …" at one move (K19) |
| 14 | "The chair ratified your ‹period› ‹kind› on ‹day›…" | lane B, ratification with no chair name | R3-C01's "‹Chair›, the chair, ratified …" |
| 15 | "A trainee lodged an appeal on ‹day› …"; subject "Appeal lodged: a trainee’s ‹kind›" | lane B | R3-C03's named forms |
| 16 | "The appeal body resolved your appeal on ‹day›: …" | lane B, resolver with no name | R3-C04's "‹Resolver› resolved …" |
| 17 | ", with ‹A› (external) and ‹B› (external)" / "‹A›, ‹B› and ‹C›" | lane B, more than one other member | R3-C03's one member |
| 18 | "…, and it issued 1 STAR:"; subject "… ratified: 1 STAR issued"; preheader "‹outcome›. ‹code› at ‹level›." | lane B, one STAR | R3-C01's plural forms |
| 19 | "…, and it issued no STAR."; preheader "Entrustment decisions only. You can lodge an appeal on its page." | lane B, unreachable (E4) | R3-C07's STAR shape |
| 20 | "The appeal body’s decision replaces the committee’s" (curly) | lane B | `CommitteeDecisionWording.Replaces`' straight fallback, kept for the page |
| 21 | "Waiting less than a day. It is in your Activity inbox."; "The oldest has waited less than a day."; "It has waited less than a day for you." | lane C, preheaders under a day | nothing drawn |
| 22 | "has waited some time" | lane C, a nudge setting below one day | "more than 0 days" |
| 23 | "Your STAR for ‹code›" with no "at level ‹n›", and no "Level:" line | lane C, S03–S05, and lane D, S02 | the board's two-line facts |
| 24 | "A coordinator asks for your feedback on ‹trainee› by ‹day›." / "A coordinator asked for your feedback …" / "A coordinator asks for your …" | lane D, K15 fallback (M01 preheader, M04 first sentence, M01's body) | "Pieter Smit asks …" |
| 25 | "It was revoked on ‹day›. It is no longer in force." / "One of your STARs was revoked on ‹day›. It is no longer in force." | lane D, S02 with no reviser | "‹Reviser› revoked it / one of your STARs on …" |
| 26 | "Your ‹Objection or Erasure› request was approved" / "Approved on ‹day›. Read the answer on My data rights." | lane D, a type with nothing to download | none (reached only by a caller passing it) |
| 27 | "The link works for ‹n› minutes, once." / "It works once, for ‹n› minutes." | lane D, P01 with other than 60 | the 60 of the board |
| 28 | The curly "learners’", "programme’s" | lane D, M01–M04 anonymity sentence and D01/D02 | the straight ones |
| 29 | " Sends failed ‹n›." and " Trainees skipped ‹n›." at the end of four run lines and the expiry line (log text, shown on Scheduled jobs' run detail) | lane C | the old run lines |
| 30 | "The appeal lodged on committee review ‹id› was not mailed: nobody on its appeal body may sit at it now." (Information log line) | lane B | none |
| 31 | "‹Job›: the ‹mail› to user ‹id› could not be sent." (Error log line, id only, never an address) | lane C | none |

Rows 29 to 31 are log text, not mail words, and are listed because § 6 is "words on no board". Check for the fix pass: nothing above names a person's title or pronoun, and no row quotes free text.

## Lane W's open items: what the build actually sends

1. **2.26's resend under a sink**: see S1. The mail is R3-I03, naming the original issuer; the page cannot offer Resend on a row the sink marked Sent.
2. **The Delivery column**: see S1. With the sink: "Sent" within seconds of the issue; with the log sender: "Being sent" for an hour, then "Not delivered".
3. **1.1's Note**: see S1. With the sink, Home's Mail line reads "OK … Mail is sent. Last sent …"; "Not configured" only with the log sender.
4. **4.27's Gap**: see N1. The build now sends R3-C01 to Lerato Molefe.
5. **"‹type› · ‹EPA›" subjects for 3.25–3.28 and A.2.7/A.2.8**: see S3. The subject is "‹Actor› asks you: ‹type's full name› · ‹EPA code›", with the EPA left out only when the activity has none. The Do lines of 3.25 to 3.28 fix every value.
6. **"chose Record discussion" at 3.17**: see S3 and N5. The sent line is "Sarah Botha chose Record discussion on ‹day› at ‹hh:mm› SAST: Awaiting discussion → Discussed.", with no move listed.
