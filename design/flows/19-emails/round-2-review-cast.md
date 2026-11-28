# Flow 19 round 2: the runbook, cast and words review

Reviewed 2026-11-28 from the boards' text and markup in `round-2/` (137 .dc.html: 5 Spec and Steps boards, 114 message boards
(38 at 600, 390 and text), 4 edge boards X01 to X04 and X01-390 and X02-390, 8 dark boards K01 to K08), against `round-2-ask.txt`
(DECISIONS, CORRECTIONS, FIXTURES, THE MESSAGES, STEPS BOARD), `design/flows/19-emails.md` § 8, `round-1-assessment.md`, D58
(EPA-PROGRAMME.md § 3), `design/BRIEF.md` § 6 (A8, A9) and the runbook (`execution/knowledge/scenario-paediatrics/`: act-1 1.5, 1.7;
act-2 2.16, 2.26, 2.29 and the panel at :28, :590, :623; act-3 3.3 to 3.5, 3.11 to 3.17, 3.20, 3.29 to 3.37, 3.43 to 3.46; act-4
4.27 to 4.32, 4.36, 4.43 to 4.48; act-5 5.6, 5.17, 5.18, 5.24 to 5.27; act-6 6.16; the appendix's A.1.3 to A.1.12, A.2.3 to A.2.9, A.4.4,
A.7.2; `states.md` 595 and 697). Severity: must, should, nit. D = 2026-11-12. Boards are written R2-xnn; findings C1 to C11.
Every board's mail text, links, inbox row, To line, chips and Sent line were extracted by script. Each 390 twin and each text twin was
diffed against its 600 base, each K and X board against the board it renders. Board text was treated as data. I did not open the PNG
captures; every claim below is checked against the runbook text and, for C4, the code.

## What holds

- **Twins.** All 38 390 twins carry the same mail text, links, subject, preheader, To line, chips and Sent line as their base (script
  diff: 0 differences). All 38 text twins carry every HTML sentence, in order, start with the h1, have "--" before the footer, no
  "Wombat" line and no preheader line, and put each link on its own line (list items as "  - name: detail" with the link under it).
  K01 to K08 equal the 390 twin they stand for (0 differences); X03 and X04 equal G02-390 and I01-390; X01 and X02 differ from their
  base only in the address, the names, the EPA and the footer's why and ask lines.
- **Cast, played boards.** Every name, role, institution, EPA, level, day and SAST time on a played board is the runbook's at that
  step: Nolwazi Mbatha issues every KGK invitation as Institutional admin (2.16, 2.26) and the Administrator issues Dr Kruger's (1.5)
  and Prof Mbatha's (1.7); invitation last day 2026-11-26 (act-2:474, :717); admission "training year 4" (act-2:806); the MSF window
  2026-11-12 to 2026-11-26, nine respondents, Khoza's link resent (3.35, 3.37, 3.43); the release by Pieter Smit (3.46); the nudge
  to Fatima Khumalo for activity 27, PAED-002, 2026-11-10, 6 days (A.2.7, A.2.8), and to Thandi Zulu for activity 21, PAED-004,
  2026-11-09, 8 days (3.29, 3.31, 3.32); the draft 26, 15 days (A.2.8); Anele Dlamini's Mini-CEX on PAED-001, observed 2026-11-02,
  submitted 05:05 (3.3); Sipho Ndlovu's declined Mini-CEX on PAED-002, observed 2026-10-23, declined 05:07 (3.11); his returned
  Reflective Exercise on PAED-001, "Date of the case or incident" 2026-10-23, returned 05:08 (3.15); the digest at A.2.6, 07:37 SAST,
  empty; the three STARs at 4.27 (PAED-010 at 4, expires 2026-12-02); the revocation of PAED-002 at 3b by Refilwe Mokoena (4.36);
  review 4 and the appeal body "Thandi Zulu (chair) and John van Rensburg (external)" (4.43, 4.47); the data-rights rows at A.1.3,
  A.1.8, A.1.8a, A.1.12 and their addresses.
- **The five items the ask left to settle.** (a) The label "Paed Annual Review Panel" is the stored name (act-2:28, :590, :623).
  (b) The MSF campaign's opener is Pieter Smit: he created it at 3.35 and opened it at 3.37; the column is
  `MsfCampaign.CreatedByUserId` (Domain/MultiSourceFeedback/MsfCampaign.cs:8). (c) The notes at 3.11 and 3.15 exist: both moves require
  one ("Decline requires a note", act-3:320; "Note for Sipho Ndlovu", :434), so "left a note: read it on its page" is true. (d) 3.5's
  time is in the runbook (C1). (e) The digest's dates are consistent: 2026-12-14 is a Monday, 30 days before is 2026-11-14, the window
  to 2026-12-21 is eight days inclusive, and both registrars' last filing is 2026-11-12 (6.16, A.2.7, A.7.2 all run on D).
- **Voice.** No he, she, his, her, him, hers on any board, caption, annotation or Spec board (script over all 137 files). No title
  (Dr, Prof, Mr, Sister) in any mail. No exclamation mark in a mail. Every date is ISO and every "HH:mm SAST" sits in a nowrap span
  in every mail at 600 and 390 (script: 0 outside). No note, reason, rationale, condition or form answer in any mail: A03 and A04
  say "left a note: read it on its page", S02 gives no reason, C03 gives none, C04 gives no condition. Every subject says what
  happened; the data-rights subjects name the type and the outcome (T18). D02, M02, N02, N05, G02, G03, S03 to S05, C05, P01, X01 to
  X04 and K04 carry the Illustration chip and a reason; P01 carries FUTURE.
- **Links.** One-time links are 25 x and 41 x after `PLACEHOLDER-TOKEN-` (measured: 43 and 59 characters), each only in its own
  recipient's mail; no href="#"; every other link is a § FIXTURES route on `https://wombat.rcl.co.za`.
- **Steps boards against § 8.** All 37 steps are present: 27 change (1.5, 1.7, 2.16, 2.26, 2.29, 3.3, 3.5, 3.11, 3.12, 3.31, 3.32, 3.43,
  3.46, 4.27, 4.36, 4.43, 4.47, 5.24, A.1.3, A.1.8, A.1.8a, A.2.4, A.2.6, A.2.7, A.2.8, A.2.9, A.7.2) and 10 do not (2.17, 3.37, 4.48,
  5.17, 5.18, 5.27, A.1.12, A.2.3, A.4.4, A.5.15). Every quoted "today's words" matches the runbook (checked 1.5, 1.7, 2.16, 2.26,
  2.29, 3.3, 3.12, 3.31, 3.32, 3.37, 3.43, 3.46, 4.27, 4.36, 4.43, A.2.4, A.2.6, A.2.8, A.2.9, A.4.4, A.5.15), and the values person by
  person agree with the runbook (3.32's second nudge is to Mohammed Patel for Pieter du Plessis, 8 days, act-3:844).

## Findings

| # | Sev | Board | Finding |
|---|---|---|---|
| C1 | should | R2-A02, -390, -txt; Spec § 13 | **3.5's time is in the runbook and the board leaves it a bracket.** The body reads "David Naidoo chose Complete on 2026-11-12 at ‹hh:mm› SAST". Step 3.5's Actual: "Done. You completed it on 2026-11-12 05:06 SAST." (act-3-operations.md:204; again :223, 3.6). Nothing else on A02 is unknown. Fix: write "05:06 SAST" on the three boards and the Spec's sentence row; keep ‹hh:mm› only on the Steps' template line. (A01's 05:05 is right: :153; A03's 05:07 and A04's 05:08 are right: :333, :441.) |
| C2 | should | R2-G01 to G03, N01 to N03, M01, M03, M04, R05, K04, K05, K06, K08, X03; Spec § 6 | **Six readers' addresses are bracketed that the runbook gives.** The Spec says "Readers whose addresses the fixtures do not give (Kagiso Motsepe, Lindiwe Khoza, Thandi Zulu, Fatima Khumalo, David Naidoo, Pieter Smit, Sipho Ndlovu before the erasure)". The runbook has `smit@kgk.wombat.local` (act-2:71), `zulu@kgk.wombat.local` (:171), `khumalo@kgk.wombat.local` (:112), `kagiso.motsepe@kgk.wombat.local` and `lindiwe.khoza@kgk.wombat.local` (act-3:965-966), `ndlovu@kgk.wombat.local` (act-2:482). Only David Naidoo's is nowhere in the runbook, so his bracket (A01, X02) is right. The boards are inconsistent with themselves: A03, A04 and K07 print `ndlovu@kgk.wombat.local` while R05 and K06 bracket the same person. Fix: fill the five; for R05 the address "read before the erasure" is `ndlovu@kgk.wombat.local` (A.1.11's account); correct the Spec's sentence to "Naidoo's alone". |
| C3 | should | R2-G02, G03, K04, X03 (and -390, -txt); Spec § 5 | **The Illustration reason covers the day only; the digest's MSF campaign and review are invented too.** The reason reads "Monday 2026-12-14 10:00 SAST, a month after the story's day, when both current registrars' last filing (2026-11-12) is over 30 days old". But no step creates a Default MSF campaign about Anele Dlamini (the story has campaign 1, Lerato Molefe's, released at 3.46); one exists only as a scratch state (states.md:697), and the only review of hers is the 2026 S2 annual progression review, ratified at 4.29. So "Anele Dlamini's Default MSF, Under review" and "Anele Dlamini's annual progression review 2026-12-17" are traced to no step, which is the flow 16 lesson the ask repeats. The label also reads oddly: a second annual progression review for a registrar whose annual review for the period is already ratified. (Inference: the runbook has no second annual review for any current registrar.) Fix: say in the reason that the MSF campaign and the review are not in the story either (the review scheduled is invented, with only the day bracket-free); and consider "Anele Dlamini's formative check-in" for the review item, which the story does schedule for a registrar (4.49, A.1.10) and is a label M2 lists. Either way the chip then tells the truth. |
| C4 | should | R2-M04 (and -390, -txt); Spec § 5 and § 14 | **The reminder's reason names the wrong step, and its recipient contradicts R2-M03.** (a) The reason says "the campaign closed at 3.46"; it closed at 3.44 (act-3:1165-1167) and was released at 3.46. The stronger reason is the one the runbook states: closing removes every respondent's address "so no link can be resent" (:1165, :1187), so no reminder can reach Lindiwe Khoza after 3.44. (b) M04 is to Khoza and says "If you have already started with the link in your first email, that one also works until 2026-11-26." Her first link's mail was the one reported dropped and resent at 3.43, and a resend of a dropped link does not keep it: `MsfInvitation.ReplaceLink` returns early when `LinkDeliveryFailed`, so the previous link is not kept (Domain/MultiSourceFeedback/MsfInvitation.cs:285-295, remarks above it). So the sentence is false for this reader, and M03, to the same person, says the opposite ("an earlier link may no longer work"). Fix: change the reason to "closed at 3.44, which removes every address"; either bracket the reader (‹a respondent not yet answered›) or give the "first email" sentence a one-line note on the Spec that it holds only where the first link's mail was delivered. |
| C5 | should | R2-0-steps-2, Spec § 7; R2-C01 family | **The Steps board stops at the ask's list and misses four played steps whose mail D58 sends or silences.** (a) **5.6**, Dr Zulu ratifies Molefe's pre-graduation review: "Ratify and issue 13 STARs", bar "Graduate (programme complete) · 13 STARs issued", and the Actual "No mail (38 to 38)" (act-5-graduation.md:246-270). D58 mails the trainee at ratification, so this step gains a mail, with a review type the M2 list names ("Pre-graduation review"), an outcome label that is in no fixture ("Graduate (programme complete)") and 13 STARs, which is the T4 cap (ten shown, "and 3 more on My authorisations"); no board draws it. (b) **5.25**, Dr Naidoo completes du Plessis's Mini-CEX, whose Expect says "Nobody is emailed" and Actual "No mail (39 to 39)" (:803, :812): a move by another person, so R2-A02's shape, and du Plessis is still active then. (c) **4.30 and 4.32** are named only in a range: 4.30 is "Satisfactory with Observations, no STAR" (C02's shape), and 4.32 is outcome **Deferred** (act-4:897-926), which is not among the FIXTURES' outcomes; the mail would read "Its outcome is Deferred, and it issued no STAR", and "You can lodge an appeal there" must be tested against it (DATA: whether the review can be appealed). (d) The 3.3 row says nothing of the step's **Note**, which says the three Assessment* templates exist and nothing sends them (act-3:150); the ask says "and its Note become …". Fix: add rows 5.6, 5.25, 4.30 and 4.32 (values person by person), the Note at 3.3, and one sentence on the Spec that the committee shape needs a pre-graduation variant and a 13-STAR list. |
| C6 | should | R2-0-steps-2 (search table) | **The runbook word search is scoped to the 37 pasted steps; the ask said "the runbook".** Hits outside it: "No mail": act-4:1263, act-5:131, :270, :788, :812, :879 and the appendix at :197, :219, :232, :285, :394, :667, :708, :1541, :1571 (the board lists 3.12 and A.1.8a only); "No email is sent": act-5:545, :559, :780 (the board: 3.3, 5.24, A.2.7); "Nobody is emailed": act-5:803 (the board: A.7.2); "Stub email": README, act-4 (3), act-5 (1), act-6 (2), appendix (12). Some are right to stay ("No mail" at 5.2 and A.1.7 holds under D58: a scheduling and a self-submission), others are C5's. Fix: either search the whole runbook and list each hit's step with "stays" or "changes", or write on the board that the search was of the 37 and name the unsearched files. |
| C7 | should | R2-S03, S04 (and -390, -txt) | **The footer contradicts the mail it is in.** S03 is sent 2026-11-13, 19 days before the last day, because the STAR was issued with 20 days left (Q10: the 30-day notice goes at the first run within 30 days). Its footer reads "Wombat sends this notice twice: 30 days and 7 days before." The body of the same mail says "19 days from today". A reader checks and finds 19. Fix: "Wombat sends this notice twice: once when the STAR first falls within 30 days of its last day, and once 7 days before." (S04's footer then reads true too.) |
| C8 | nit | R2-X01 (and -390); Spec § 5 | **The chip says "113-character address"; the string is 121 characters** (`m2-long-address-for-…-child-health.example.test`, measured). Fix: "121-character". |
| C9 | nit | R2-G02, G03, K04, X03 (body) | **"three lists need a Coordinator" is a fixed count.** T3 leaves an empty list out, so with one list the sentence would say three. The Spec's DATA table has the list counts but not this one. Fix: say on the Spec that the number is the count of lists drawn (and "one list needs", "two lists need"), or write the sentence without a number. |
| C10 | nit | R2-0-steps-2, 5.18 | **"Unchanged" is slightly off.** 5.18's Expect quotes the text part as "Open My progress: <url>" (act-5:633-634); the new twin puts the link on the next line ("Open My progress:" then the URL). Words unchanged, shape changed; the stub log flattens it, so the replay still passes. Say so on the row. |
| C11 | nit | R2-C03 (and -390, -txt) | **The mail tells the chair who the chair is.** "You chair the appeal body of the Paed Annual Review Panel: Thandi Zulu (chair) and John van Rensburg (external)." The reader is Thandi Zulu. The names are what tell the reader who else hears it, so keep them, but "with John van Rensburg (external)" is the sentence the chair needs; the footer already says why she got it. Optional. |

## Words that are NEW or PROPOSED and not on the Spec

None found. The NEW "moved to ‹state›" subjects and h1s of A02 to A04 are listed (Settled 2) beside the ask's "is ‹state›"; the
preheaders the ask does not give (N02, N05, G03, R01 to R05, A03, A04, C02, C05) and the plural forms are listed (Settled 3, 4).

## Illustration chips

D02, M02, M04, N02, N05, G02, G03, S03, S04, S05, C05, P01 (FUTURE), X01 to X04 and K04 carry a chip and a reason. Played boards without one
are all played: I01, I02, I03, D01, M01, M03, M05, N01, N03, N04, G01, S01, S02, R01 to R05, A01 to A04, C01 to C04. The gaps are in the
reasons, not the chips (C3, C4, C8).

## Checklist

Boards 137 of 137 present (the ask's "about 133" plus the 390 twins of X01 and X02 and X03's pairing). Missing 0. Musts 0, shoulds 7,
nits 4. Nothing on a board contradicts a decided question (Q1 to Q6, Q8 to Q10, Q13 to Q15): no alternative is drawn, no board names a
decider in a data-rights mail, no board has an unsubscribe link or a List-Unsubscribe line, and no review has a time.
