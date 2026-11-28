# Flow 19 round 3: the check

Round 3 (canvas "Wombat 19 · Round 3", saved flat in `round-3/`: 135 boards + `f19r3.css` + `canvas.json`) was checked item by item against
`round-3-ask.txt`, 2026-11-28. The ask holds **66 rows**: M1-M2 (2), K3-K27 (25), C1-C11 (11), dsS1-dsS5 (5), dsN1-dsN8 (8), Q16-Q20 (5),
T1-T19 (counted as one row), A1-A9 (9). Its stylesheet block, the sweep, the boards list and the check-before-you-stop list add rows below.
The canvas's own check boards (R3-0-check, -check-2, -check-3) were not trusted: each claim was re-derived from the boards' markup and
words, and every figure that could be recomputed from files was.

Method. Python stdlib scripts (python -I, no network) in the session scratchpad `...\scratchpad\c19` (`lib.py` parser; `inv.py` inventory;
`reg.py` colours, forbidden markup, pronouns, titles, dates; `twin.py` text twins; `shell.py` the shell; `r2diff.py` R2 to R3 word diff;
`dark.py` contrast and the invert matrix; `i2.py`/`i3.py` item assertions; `sp.py`/`sp2.py` the Spec). Over all 135 files: the inventory
against the ask and against round 2's widths; every mail board's head, `<style>`, classes, hairline and spacer cells, buttons, preheader
against the frame's, h1 count, `href`s, brackets in `id`/`for`/`aria-*`; every pair of 600 and 390 mails; every K mail against its 390
source; every text twin against its base and each of the 20 standing R2 twins against its R3 HTML; every R3 board's words against its R2
file as a token diff (so a change is told from a regression); `f19r3.css` against `f19r2.css`; the Spec and Steps boards searched for each
item's words; the runbook opened for the values the round introduced.

**Not rendered, not measured.** This check rendered no board (no browser run; the boards link `ds/wombat/` and a `support.js` that
`round-3/` does not hold). Every pixel figure on R3-0-check-2 and -3 is the canvas's own and is marked "reported" below: the button
cell and link boxes (44 x 187.7 ... 358), the digest links' cell and own height (44, 22), the inline-link heights (16, 20, 22), the
scrollWidth table (600/390, 0 overflow, X01, X02, C06's 13-item list, the copy boxes), the style-removed render (16 px to 24 px,
358 px to 187.7 px), and the faces drawn (Source Sans 3 ExtraLight, Liberation Serif). Where a figure follows from the markup alone it
was re-derived and is said so (the 44 px: cell padding 12 + line-height 20 + 12 on every button and digest link; the spacer, hairline,
action and class counts; contrast; dark ratios; sizes in KB).

## Verdict

**66 rows: done 63, partly 3, not done 0.** The three partly rows are **K12** and **C9** (Spec § 13 has no row for the words "one list needs
a Coordinator" / "two lists need a Coordinator" and none for the preheader without an empty list's part; the boards, which keep "three
lists", are right) and **A9** (twelve Steps rows cite a board this round redraws by its R2 id: the ask's own new rows say "R2-A02's shape",
which contradicts A9). No board the ask lists is missing and none unlisted was drawn. **No regression of a round-2 must.** Five
non-item findings are listed under Nits: a stale 14 px line in Spec § 6, the 8 px spacers, no PROPOSED chip on seven K boards, X03 and
X04 keep a two-rule `<style>`, and the Spec's spacer list.

## Inventory

| What | Ask | Found |
|---|---|---|
| Redrawn, 76 mail boards (38 x 600 and 390) | 76 | 76 (every id of the ask's list, both widths) |
| Redrawn text twins | 18 | 18 (A01, A02, C03, G01-G03, M01-M04, N01-N05, R05, S03, S04) |
| Redrawn dark and edge | 14 | 14 (K01-K08, X01, X01-390, X02, X02-390, X03, X04) |
| New, five messages at 600, 390 and as text | 15 | 15 (A05, C06, C07, C08, C09) |
| Check, Spec, Steps | about 11 | 12 (check x3, spec x6, steps x3) |
| Total | about 134 | 135; no missing, no extra, by name; `canvas.json` lists exactly these 135 on one page |
| Widths | as round 2 drew each | every R3 base has R2's width; each -390 is 390, each -txt 600; new boards 600/390/600 |
| Standing on "Wombat 19" | 20 text twins | 20 (A03, A04, C01, C02, C04, C05, D01, D02, I01-I03, M05, P01, R01-R04, S01, S02, S05); Spec § 20 names them |
| Spec § 20 | 108 + 15 + 20 | 108 listed ids = the 108 redrawn boards on disk, no difference either way |
| `f19r3.css`, `canvas.json` | project file | both present |

Over all 135: the mark on every first Spec/check/Steps board and every mail board is `/_blob/48e51db9c80faa9cd1c2ab685384bf03` (0 of round
2's `6cba61ed...`); no mail has `img`, `script`, `@font-face`, `link`, `url(`, `var(--`, flex or grid; one `h1` and at most one button in every
mail (89 buttons in 100 mails); no `id` or `for` in a mail; the hidden preheader equals the frame's preheader on every mail board; every
`a` has an `href` but R3-P01's two (dsS5); no table carries a margin; every mail board's head links `f19r3.css` alone (0 with `f19r2` or
`ds/wombat/`) and every Spec/Steps/check board links `ds/wombat/tokens.css` then `f19r3.css`; no bracket in any `id`, `for` or `aria-*`.
The frame (To, subject, preheader, notes, chips) of every -390 and -txt is identical to its base's.

## Must fixes

| Item | Verdict | Evidence |
|---|---|---|
| M1 | Done | R3-N03, -390, -txt: "Pieter Smit, Coordinator at Kgosi Kgari Teaching Hospital, sent you a reminder about a request that waits for you: Mini-CEX (Paediatrics) · PAED-004 · 2026-11-09, from Nomsa Mahlangu, waiting 8 days." (exact; "a Coordinator at" absent from all three). Spec § 13 row NEW beside the old sentence; § 11 `‹name›, ‹role label› at ‹institution›`; § 16 BuildReminder's acting-role label (WombatRoleLabels, ActingRole, SendActivityReminderCommand.cs:79, :155) all present. |
| M2 | Done | R3-N05 (+390, -txt): item 2 "DOPS (Paediatrics)", 3 "Case-Based Discussion (Paediatrics) · ‹PAED-0nn›", 4 "Clinical Case Analysis (Paediatrics) · ‹YYYY-MM-DD›", items 1 and 5 as drawn, each "draft for ‹n› days"; the note names the rule and which item has which shape. R3-N01-N04 notes say each is true by the rule (activity 27, 21, 21, 26; runbook appendix-cross-cutting.md:660-664 and act-3, 3.29). Spec § 13 row, § 15 (ActivityDraftNudgeJob.cs:70-78, AssessorPendingNudgeJob.cs:72-77 gain ObservedOn, ObservedOnSource, EpaId; SendActivityReminderCommand :196-198) and § 16. |

## K items

| Item | Verdict | Evidence |
|---|---|---|
| K3 | Done | Spec § 15: AwaitingNominees.NomineeOf computed among the reads before ApplyTransition (ActivityService.cs:398-420), "never from activity.CurrentState", sent after both holds commit inside AccountNotices' try. |
| K4 | Done by Q16 | R3-A05 and twins. |
| K5 | Done | R3-A02 (+390, -txt): "Read it on its page." in the body; "Read the feedback on its page." absent from all three; R3-A03, A04 unchanged (the note sentence stays where the move requires a note). Spec § 15 (ActorRuleMatcher, AccountNotices.cs:55-75, role: or scope: left out) and the § 13 NEW row. |
| K6, K7, K8 | Done by Q19, Q17, Q18 | as those rows. |
| K9 | Done | Spec § 15 (ReminderWords.DialogMail and Detail, ReminderWords.cs:72-73, :113, with their tests and the 3.31 Expect); Steps 3.31 says the dialog's quote becomes R3-N03's subject "in this build"; round 2's "flow 06's to change" note is gone. |
| K10 | Done | "That also stops the other regular reminder emails." exact on N01, N02, N04, N05, G01, G02, G03 (each at 600, 390, -txt) and R3-K04, K05, X03; the three old tails absent from every one. Drawn words kept ("more than 5 days", "14 days"). Spec § 16 (DashboardThresholds.AssessorNudgeDays, the shared 14) and § 8 (clock times are the jobs' default crons; CronExpression stored and editable). |
| K11 | Done | R3-N04: subject "1 draft waits for you to submit or cancel it", body "Submit it, or cancel it if you no longer need it."; R3-N05: "5 drafts wait for you to submit or cancel them", "Submit each, or cancel it if you no longer need it."; same on -390 and -txt. "discard" occurs on no board and only inside the Spec's "replaces" cells. Steps A.2.8 carries the subject. |
| K12 | **Partly** | (b) done: R3-G03 first ten = three "‹Registrar›" "Nothing filed since admission" then seven "‹Registrar›" "Last filed ‹YYYY-MM-DD›", "and 30 more on Programme trainees." (50-char link cell), note says Anele Dlamini and Nomsa Mahlangu are among the 30 more (inferred); R3-G02 keeps Anele Dlamini then Nomsa Mahlangu with the tie in the note; Spec § 15 cites WeeklyCoordinatorDigestJob.cs:275-277. (a) boards: "three lists need a Coordinator" kept on G02, G03, K04, X03. **Not drawn:** Spec § 13 has no row for "one list needs a Coordinator" / "two lists need a Coordinator" (NEW, first two words) and none for the preheader without an empty list's part ("1 MSF report to release · 1 committee review from 2026-12-14"); § 15 says only "the count sentence in words; the preheader leaves out an empty list". |
| K13 | Done | Spec § 11 table "K13: the data-rights types and outcomes": Approved Access/Export, Approved Objection (both NEW lines), Rejected any type, Rectification approved / complete, Erasure approved (= R3-R05), Erasure rejected; § 13 row; T18's row says "K13 (the five types)". R3-R01 unchanged. |
| K14 | Done by Q20 | R3-S03, S04. |
| K15 | Done | (a) Spec § 13/16: creator rule, no-institution fallback, blank-or-deactivated fallback ("A coordinator asks for ...", the why sentence, no ask line), OpenMsfCampaign/ResendMsfLinks/MsfInvitationExpiryReminderJob. (b) R3-M04 Illustration reason exact: "A.2.9 finds no respondent due one, and the campaign closed at 3.44, which removed every respondent’s address (act-3-operations.md:1165), so no reminder can be sent after it." (c) R3-M04 + twins: "Use this link. If you have already started with the link in an earlier email, that one also works until 2026-11-26. Both links are yours alone, and between them take one response." exact; chip PROPOSED; note gives the ReplaceLink condition; Spec row "PROPOSED, NEW" with the built words beside. Runbook act-3:1165 opened and holds. |
| K16 | Done | R3-R05 (+390, -txt) and R3-K06: "You got this email because your Erasure request was carried out. Wombat sends nothing more about this account." exact. |
| K17 | Done with K15 | R3-M04 and twins, Spec row has the built words. |
| K18 | Done | "... If you did not expect it, ignore it: no answer is recorded unless you respond." on M01-M04 (+390, -txt) and K08; Spec rows beside the old words. |
| K19 | Done | Spec § 13: "1 STAR issued", "and it issued 1 STAR:", "draft for 1 day", "waiting 1 day", "Your move on it: ‹X›." |
| K20 | Done | Spec § 20: "round 2 drew 135 boards: 114 messages, 6 X, 8 K, 5 Spec and 2 Steps, not 133". |
| K21, K22 | Done | Spec § 15: the four looping jobs with WeeklyCoordinatorDigestJob.cs:139-150, AssessorPendingNudgeJob.cs:143-147, ActivityDraftNudgeJob.cs:98-101; Tags and DeliveryKey (InvitationEmail.cs:50-51, MsfInvitationEmail.cs:68-70). |
| K23, K25 | Done | Spec § 17: TokenLifespan at 60 minutes; the cancel-from-requested known gap, "D58 stands as decided". |
| K24 | Done with K10 | as K10. |
| K26 | Done | G02, G03, X03, K04 (+twins): "Anele Dlamini’s Default MSF" "‹YYYY-MM-DD› to ‹YYYY-MM-DD›" with no ", Under review"; "Reviews still to sit at Kgosi Kgari Teaching Hospital in these eight days." (exact); Spec § 12/13 row says an Administrator with no institution gets no digest and "an Administrator’s: every campaign" goes (absent from the Spec but in that parenthesis). |
| K27 | Done by Q19 | R3-C06 in EPA-code order, no cap. |

## C items

| Item | Verdict | Evidence |
|---|---|---|
| C1 | Done | R3-A02 (+390, -txt): "David Naidoo chose Complete on 2026-11-12 at 05:06 SAST: Requested → Completed." (one nowrap span, date and time). act-3-operations.md:204 "You completed it on 2026-11-12 05:06 SAST" opened. Spec § 13 row; Steps 3.5. |
| C2 | Done | To lines (checked on every board and twin): G01-G03 smit@, N01 khumalo@, N02/N03 zulu@, M01/K08 kagiso.motsepe@, M03/M04 lindiwe.khoza@, R05/K06 ndlovu@, A01/X02 naidoo@, C03 zulu@, K04/X03 smit@, K05 khumalo@, plus the new boards. Runbook: act-2:71, :112, :171, :482, :96; act-3:965-966; README:142 all opened and hold. R3-M02's learner and R3-D02's registrar stay bracketed; Spec § 6 line exact. |
| C3 | Done | G02, G03, X03, K04 (+twins): "Anele Dlamini’s formative check-in" "2026-12-17", /committee/reviews/‹ReviewId›; preheader "1 committee review from 2026-12-14" kept; Illustration reason exact to the ask; G03 adds "And KGK has two current registrars, not forty."; PROPOSED chip on all four. |
| C4 | Done with K15 | |
| C5 | Done | Steps rows 3.3 (Note removed, quoted from act-3:150), 4.29-4.32 by name and shape (4.32 "Deferred" the progression category), 5.6, 5.25. Values opened in the runbook: 5.25 act-5:803, :809, :812; 5.24 act-5:780, :786-788; 4.30 act-4:834. |
| C6 | Done | R3-0-steps-3 reproduces the ask's search table: the 53 file:line runs are identical to the ask's, and the first line of each of 69 hits opened in the runbook holds its phrase (0 misses). |
| C7 | Done by Q20 | |
| C8 | Done | R3-X01, X01-390 note: "a 121-character address" (the To address measures 121); Spec § 5 "a 121-character address (measured)"; "113-character" occurs nowhere. |
| C9 | **Partly** (with K12) | see K12. |
| C10 | Done | Steps 5.18: "Words unchanged; the text twin now puts the link on its own line under “Open My progress:” (the stub log flattens it, so the replay still passes)." exact. |
| C11 | Done by Q17 | R3-C03 and twins. |

## Design-system items

| Item | Verdict | Evidence |
|---|---|---|
| dsS1 | Done | Spec § 8 holds the ask's sentence verbatim ("The cell is 44 px. In Outlook desktop only the label is the link (inferred: Word ignores display, margin and padding on a link). No VML."); "44 px in Outlook too" absent. Every button (89 in 100 mails): cell `padding:12px 24px`, link `display:block;margin:-12px -24px;padding:12px 24px;line-height:20px;font-size:16px` = 44 px by markup. Link box widths are the canvas's render (reported). |
| dsS2 | Done | 200 hairline cells, all `border-top:1px solid #DEE2E6;height:1px;line-height:1px;font-size:1px;mso-line-height-rule:exactly` (200 with the mso rule, 0 with font-size:0); 269 spacer cells, all `height:Hpx;line-height:Hpx;font-size:Hpx;mso-line-height-rule:exactly` (269 with the rule, font = height on all). The check-2 per-board counts match mine for all 47 base mails (0 mismatches). Nit: the heights drawn are 16 (138 cells) and 8 (12 cells, the digests), not the ask's "16, 24 or 12"; Spec § 8 says "8, 16 or 24". |
| dsS3 | Done | `<style>` byte-identical on all 98 mails but X03, X04 (body, a, 480 px query, the seven [data-ogsb]/[data-ogsc] rules, each value the inline one); classes w-bg, w-t, w-m, w-a, w-wm, w-btn, w-btn-a on exactly the elements whose inline colour they repeat (0 mismatches over 100 mails: no #333333 element without w-t, etc.). K01-K08: the note reads as the ask's text with the four figures; every table figure and the partial-recolour figures recomputed here (below). Spec § 9 holds the overrides and figures. Nit: the notes say "PROPOSED" but only K04 carries the chip. |
| dsS4 | Done | R3-G02, G03, X03, K04 (+390s): each closing link is a 16 px link alone in a one-cell table, cell `padding:12px 0`, line-height 20 = 44 px; G03's "and 30 more on Programme trainees." the same, in place of its list's link; G01 has none (0 of 0). 3 per digest. Spec § 10 gives 16 px; § 12 says "its list’s one action". Cell heights 44 and link heights 22 are the canvas's render (reported). |
| dsS5 | Done | Spec § 15: brackets in an href are template values ({CampaignId}), R2-P01's no-href is T340's route. R3-P01: two links with no `href`, note explains. |
| dsN1 | Done | `a:hover` on no board (0 of 100 mails, X03 and X04 included). |
| dsN2 | Done | settled by dsS3; Spec § 8's class line names w-pad, w-btn-t, w-btn, w-btn-a, w-bg, w-t, w-m, w-a, w-wm. |
| dsN3 | Done | the format-detection meta after the color-scheme metas on all 100 mails. |
| dsN4, dsN8 | Done | Spec § 8, both sentences verbatim (the latter "about 454 px in Consolas 14 px ... 528 px cell"). |
| dsN5 | Done | Spec § 12 verbatim; check-2 counts actions and inline links apart: 51 actions measured at 390, 0 under 44 (the 47-mail table; my markup count is 49 mails with the two X -390 twins, same set). |
| dsN6 | Done | Spec § 12 "read aloud letter by letter". |
| dsN7 | Done | Spec § 10: "16 px for the body, lists, facts, the button and the digests’ closing links (dsS4); 14 px for the footer, rules, the written-out link and its lead, the copy box and its lead (dsN7)". |

## Q items and T1-T19

| Item | Verdict | Evidence |
|---|---|---|
| Q16 | Done | R3-A05 (+390, -txt): to naidoo@kgk.wombat.local; subject "Anele Dlamini asks you: Mini-CEX · ‹PAED-0nn›"; preheader "Requested. It is in your Activity inbox: Accept, Decline or Cancel."; h1 "A request waits for you" (per the frame; mail h1 checked by script against the twin); body "Anele Dlamini filed a Mini-CEX on ‹YYYY-MM-DD› at ‹hh:mm› SAST and named you. It is now Requested, in your Activity inbox." and "Your moves on it: Accept, Decline or Cancel."; facts "EPA: ‹PAED-0nn — title›", "Date observed: ‹YYYY-MM-DD›"; action "Open the Mini-CEX" to /activities/‹id›; footer as R2-A01's. Chips Illustration + NEW template + PROPOSED ("filed"). Illustration reason exact. Runbook act-1-setup.md:1118 opened. Spec § 14 row, § 15 (CreateDraftAsync, ActivityService.cs:113, :185, NomineeOf(workflow, workflow.InitialState, ...)); Steps says it adds no played step. |
| Q17 | Done | R3-C03 (+390, -txt): "You chair the appeal body of the Paed Annual Review Panel, with John van Rensburg (external). Read the appeal on the review’s page." exact; preheader and footer unchanged. R3-C09 (+390, -txt): to vanrensburg@sun.wombat.local; preheader "You sit on the appeal body. The review is Under appeal."; body R2-C03's first sentence then "You sit on the appeal body of the Paed Annual Review Panel. Read the appeal on the review’s page."; footer "You got this email because you sit on the appeal body of the Paed Annual Review Panel."; replies line; Illustration reason exact. Spec § 14, § 15 (PanelSeat.AppealBodyAt, LodgeAppeal.cs:44-49, IUserAdministrationService), § 7 "a log line". |
| Q18 | Done | Spec § 15: MyReview, MyReviews open to TraineeOrFormerTrainee (MyReview.razor:2, MyProgress.razor:4, MyAuthorisations.razor:4) with tests; not in § 17; Steps 5.22 changes (new row); R3-C06's note says the link opens after 5.17; A6's gap in § 17. |
| Q19 | Done | R3-C06: to molefe@; subject, preheader ("Graduate (programme complete). 13 STARs issued, each on My authorisations."), body and closing sentence exact; 13 items in EPA-code order (002-011, 013-015), levels exactly the ask's (5 on 002-007 and 010; 4 on 008, 009, 011, 013, 014, 015), each "‹code› — ‹title›: level ‹n›" with no expiry clause and no "and n more"; action "Read your review" to /committee/my-reviews/7. Titles for 003, 005-009, 011, 013-015 match the ask's fixtures. Runbook act-5:197-199 (13 decisions, same levels), :127 (/committee/reviews/7) opened. Chips NEW + PROPOSED, no Illustration. R3-C07: subject, preheader "Entrustment decisions only. PAED-004 at ‹level›, PAED-005 at ‹level›.", body, two lines, action all exact. R3-C08: subject "Your appeal is remitted: 2026 S1 entrustment-only review", body "Thandi Zulu resolved your appeal on ‹YYYY-MM-DD›: Remitted. The appeal body’s decision replaces the committee’s, and it is final." + "Read the decision on your review’s page."; preheader as R2-C04's. Dismissal words in Spec § 13; ReviewWords rule moved to Application in § 15 (ReviewWords.cs, CommitteeDecisionWording). |
| Q20 | Done | R3-S03, S04 (+390, -txt): footer "... Wombat sends this notice at 30 days and at 7 days before." exact; R3-S03's note states the rule. Spec § 13 both new forms verbatim ("expires tomorrow, 2026-12-02. After that day ..."; "expires today, ... After today ..."; preheaders "Tomorrow. Then it is no longer in force." / "Today is its last day."; never "1 days"/"0 days"); § 15 (stored stage, migration), § 18, Steps A.2.9. |
| T1-T19 | Done | Spec § 2 "Decided 2026-11-28" on T rows with boards and the change (T18: "K13 (the five types)"; T3: "K12 (the order, the count sentence), K26"). No board argues against a decision (the R2-to-R3 word diff shows only item changes). |

## A items

| Item | Verdict | Evidence |
|---|---|---|
| A1 | Done | R3-A01 and twins and R3-X02 (+390) print naidoo@kgk.wombat.local; runbook act-2:96 and README:142 hold. |
| A2 | Done | The Illustration chip and the "Illustration:" note are on exactly D02, M02, M04, N02, N05, G02, G03, S03, S04, S05, C05, C07, C08, C09, A05, P01 (also FUTURE chip), X01, X01-390, X02, X02-390, X03, X04, K04, with twins (0 boards with the chip and no note or the reverse); R3-C06 and K01-K03, K05-K08 carry none. Spec § 5 lists them and the K rule. |
| A3 | Done | Every board's caption bar: mark, R3 id, template and view; "Sent:" on every mail board (new boards name a step or "Illustration"); no board links f19r2.css. |
| A4 | Done | **45 of 45 -390 mails are byte-identical to their 600 mail (0 differences)**; the 8 K mails are byte-identical to their 390 sources (I01, D01, C01, G02, N01, R05, A03, M01); 23 -txt twins carry every block and link of their HTML in its order. |
| A5 | Done | "You can lodge an appeal there." only on R3-C02 (and 4.30-4.32 on the Steps), never on C01, C06, C07; C02 carries the PROPOSED chip and the note; Spec § 4 and § 16 (A5's row removed; CommitteeReview.cs:622-636 not cited in the Spec, which gives the reason in words). |
| A6 | Done | Steps 5.22 new row and the Actual's typed /committee/my-reviews; Spec § 17: R2-M05's /msf/my-reports/1 lands on "You cannot open this page" after graduation. |
| A7 | Done | 0 brackets in any `id`, `for` or `aria-*` on any board; no `id`/`for` inside a mail at all. |
| A8 | Done | Spec § 20 names the 20 standing text twins; each diffed against its R3 HTML, 0 differences. |
| A9 | **Partly** | Rows that cite a redrawn board take R3 ids for 1.5, 3.3, 3.5, 3.11, 3.31, 3.32 (R3-N03), 4.27, 4.29-4.32, 4.36, 4.43, 5.6, 5.17, A.1.*, A.2.6 (R3-G01) and others. Twelve rows still cite a board this round redraws by its R2 id: 1.7 (R2-I02), 2.2-2.7 (R2-I01), 3.12 and 5.24 and A.2.7 and A.7.1 (R2-A01), 3.32 (R2-N01), 3.33 and 5.25 and A.7.2 (R2-A02), A.2.6 ("R2-G01's", "R2-G02"), A.4.4 ("R2-P01 is FUTURE"). The ask's own text writes "R2-A02's shape" for 5.25 and "R2-A01's shape" for A.7.1, so the canvas followed one sentence of the ask against A9's rule; a row citing a standing text twin may keep R2, but these cite the redrawn HTML boards. |

## The shell and the sweep, re-derived

| Check | Result |
|---|---|
| 600 vs 390 | 45 pairs, 0 differences inside the mail; K mails equal their 390 source (8 of 8). |
| Text twins | 23 R3 twins: first line = h1, one "--" line, no trailing space, every block and every link of the HTML in its order (0 missing). 20 standing R2 twins against the R3 HTML: 0 differences. The "Open ‹Label›:" then link-on-its-own-line shape replaces the written-out lead, as the check board says. |
| Colours | Eight literals in every mail (#0B5CAB, #2C3E50, #2D6CDF, #333333, #686F77, #7B848D, #DEE2E6, #FFFFFF), each a six-digit hex of app.css `:root` (resolved from the `rgb()` tokens: --link-color, --primary-color, --secondary-color, --text-color, --muted-text, --input-border, --border-color, --on-fill/--surface-color); no other hex in any mail or `<style>`. |
| Contrast, recomputed | 12.63, 5.09, 6.70, 4.86 (label), 4.86 (button against white), 10.98, 3.80 (copy-box edge), 1.30 (hairline) = the check board's. No new pair. |
| Dark, recomputed from the CSS matrix | 13.08, 6.68, 10.07, 7.74, 7.74, 12.01, 5.09, 1.25 on every K board (equal to round 2's); partial-recolour 3.31 (#202124), 3.86 (#121212), 1.48, 1.71, 2.80 = the ask's. |
| Classes | only w-pad, w-btn-t, w-btn, w-btn-a, w-bg, w-t, w-m, w-a, w-wm in a mail; each repeats the inline value (0 mismatches over 100 mails). The canvas's "w-t 262 of 262 ..." is the 47 base mails' count. |
| Dates and times | Every ISO date and every "HH:mm SAST" outside a bracket sits in a `white-space:nowrap` span (0 outside; a few spans hold "date at HH:mm SAST" together, as round 2 drew them); no non-ISO date or am/pm form. |
| Pronouns, titles | 0 gendered pronouns on any of the 135 boards (he, she, his, her, him, hers, himself, herself, notes and canvas included); 0 Dr/Prof/Mr/Ms/Mrs/Sister inside a mail. |
| Round-2 musts | The reminder's sender role (M1) and "a draft's date and EPA only when set" (M2) hold. |
| Size | Largest R3-G03: 13.5 KB for the mail alone (the canvas's 14.5 KB adds the head); X03 10.5, X04 6.4, X02 6.9, C06 9.0: far under 102 KB. |
| 44 px, by markup | 53 actions at 390 by my count (the X01, X02 600 boards double-count their -390 twins; the canvas's 51 lists 47 mails): every one cell 12 + line 20 + 12 = 44; 0 under 44. Pixel heights, link boxes, inline-link heights, scrollWidth and the style-removed render: **not measured here**. |
| Style removed | X03 and X04 keep a two-rule `<style>` (`body`, `a`), as round 2's X03 did; the markup is otherwise identical to G02 and I01 at 390. The claim "the [data-og…] rules carried no value the inline style lacks" holds by markup (0 mismatches). |

## The stylesheet

`f19r3.css` against `f19r2.css`: identical except the two comment lines at the top ("round 2" to "round 3", "(R2-K)" to "(R3-K)"); no rule changed
(42 rules, 42 K rows in Spec § 19, each beside its selector).

## Nits and notes (not item rows)

1. Spec § 6 still reads "A list’s “Open ‹page›” link is 14 px, under the list." against dsS4 and Spec § 10 (16 px, 44 px cell). The § 6 settled lines were to be amended where an item says.
2. The digests use 8 px spacer cells (12 of 269), outside the ask's "16, 24 or 12"; Spec § 8 says "8, 16 or 24". The form (font-size = height, mso rule) holds. No 24 or 12 spacer is drawn.
3. K01-K03 and K05-K08 notes say "(PROPOSED, inferred)" with no PROPOSED chip; only K04 has one.
4. X03 and X04 keep `body{...}a{...}` in their `<style>`; the "removed" state is the base rules only (round 2's shape).
5. The check boards report "Check, Spec and Steps: about 11 / 12"; 12 boards on disk. Fine.

## Counts

Boards: redrawn 108, new 15, standing 20 (the ask's counts), plus 12 check, Spec and Steps: 135 on disk. Rows: **66; done 63, partly 3 (K12, C9, A9), not done 0.**
