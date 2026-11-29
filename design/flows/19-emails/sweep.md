# T403 render sweep (flow 19, the emails)

The integrator's done-when between the merge and lane W (`build-lanes.md` § "The render sweep"), run on `t403` at
`fae99868` (lanes A–D merged, `WrapHtml` deleted) and again after the one fix below. 2026-11-28.

## How it was run

- **Renders.** A throwaway console project in the integrator's scratchpad (deleted afterwards) referenced the freshly
  built `src/Wombat.Application/bin/x64/Release/net10.0/Wombat.Application.dll` and called each template's public `Build`
  with the board's own values (the story's; `https://wombat.rcl.co.za`; `PLACEHOLDER-TOKEN-` padded to the real token
  length; a bracketed board's brackets passed where a string can carry them, else the story's value). It wrote
  `R3-‹id›.html`, `R3-‹id›.txt` and `meta.json` (To, Subject) into **`design/flows/19-emails/build-render/`**, which is
  git-ignored (rule added to `.gitignore` beside `/design/baseline/`), with the Chromium captures under `chromium/` and the
  page captures under `pages/`. Regenerate with any copy of the lanes' board values (`ActivityMovedEmailTests`,
  `CommitteeEmailsTests`, `ReminderEmailsTests`, `OneOffEmailsTests` hold them all).
- **55 renders**: the 47 base mails (A01–A05, C01–C09, D01–D02, G01–G03, I01–I03, M01–M05, N01–N05, P01, R01–R05,
  S01–S05, X01–X04; X03 is G02's mail and X04 is I01's, both checked with `<style>` removed) and the 8 K boards, each the
  mail it names (K01 I01, K02 D01, K03 C01, K04 G02, K05 N01, K06 R05, K07 A03, K08 M01).
- **Words**, by a stdlib script (`python -I`) that reads each render with § 0's own extractor (`boards.py`'s `Text`, so a
  render and a board are read alike) and diffs it line by line against `round-3/boards-text.md` and `round-2/
  boards-text.md`: the To, Subject and Preheader lines, then every line of the mail (headings, sentences, list items,
  facts, links with their `[href=…]`). A bracketed value (‹…›) matches any text. A K board's dark-mode note and ratio
  table are the canvas's and were left out.
- **Chromium**: Playwright (`playwright-core`) driving the installed Chrome, each render at 600 and 390, and the
  board's `mail-markup/R3-‹id›.html` beside it at the same width.

## Counts

| Check | Compared | Passed | Differs |
|---|---|---|---|
| Words: 600 px boards | 47 | 47 | 0 beyond values (N05, P01: see below) |
| Words: 390 px boards | 45 (X03, X04 have none) | 45 | 0 beyond values |
| Words: R3 text twins | 23 | 23 | 0 beyond values |
| Words: standing R2 text twins | 20 | 20 | 0 |
| Words: K boards | 8 | 8 | 0 |
| **Words, all** | **143 board texts** | **143** | **5 differ, all values; 0 NEW words, 0 defects** |
| Chromium: `scrollWidth == clientWidth` | 94 (47 × 600, 390) | 94 | 0 |
| Chromium: action cells ≥ 44 px | 84 cells (42 mails × 2 widths: every mail but G01, G02, G03, X03 and R05, which have no action) | 84, each 44 | 0 |
| Chromium: digest closing-link cells ≥ 44 px | 18 (G02, G03, X03 × 3 × 2 widths) | 18, each 44 | 0 |
| Chromium: preheader not visible | 94 | 94 | 0 |
| Chromium: X03, X04 with `<style>` removed | 4 (× 600, 390): same words, same computed colour and background on every element, no overflow, cells 44 | 4 | 0 |
| Chromium: render against `mail-markup/`, pixel for pixel | 94 | 76 identical (38 mails at both widths) | 18: the 9 bracketed boards (below) |

**The words that differ**, every one a value:
- R3-N05, N05-390, N05-txt: the board draws every draft "draft for ‹n› days"; the render's fifth draft (one day old) reads
  "draft for 1 day", K19's singular (`build-lanes.md` § Never: no "1 days"). A value, not a word.
- R3-P01, P01-390: the board draws the reset's button and link with no `href` (dsS5: T340's route does not exist); the
  render carries the placeholder URL the template is given (`‹T340’s reset page›?token=…`). The template is uncalled
  (T340), and lane D's test compares it with the hrefs removed. A value.

**The lanes' NEW words** (each lane's notes, "Words shipped that no board draws", and `build-contracts.md` § 6 rows 1–9)
are all in shapes no board draws, so none appears in a board render; each lane's tests pin them. The sweep found no
board-drawn sentence reworded.

**The 9 boards that differ from their markup in pixels** are the boards drawn with bracketed values: A05 (‹id›, ‹hh:mm›,
‹YYYY-MM-DD›), C07 and C08 (‹YYYY-MM-DD›, ‹ReviewId›; the render's day 2026-06-30), G02 and X03 (‹CampaignId›,
‹ReviewId›, the campaign's window), G03 (‹Registrar›, ‹ProfileId›, ‹YYYY-MM-DD›), M02 (the window), N02 (‹id›, the
waiting phrases), N05 (‹id›, ‹n›). For each, the render and the markup have the **same element tree with the same
computed styles** (tag, class and 15 computed properties: font size, weight, line height and family, colour,
background, padding, three borders, text decoration, white-space, display, word-break, text-align; nowrap spans aside),
so the pixels differ only where the text does. Every other mail (38 of 47) is pixel-identical to its board at 600 and at
390.

## Faults

1. **Fixed: R3-G03's "and 30 more on Programme trainees." was a paragraph, not the closing-link cell** (lane C's
   departure 1, `build-lane-c-notes.md`). The shell's `EmailClosingLink` held only a label. Now
   `EmailClosingLink` has optional `Lead` and `Tail` (`src/Wombat.Application/Common/Email/EmailDocument.cs`), rendered
   as plain text inside the 44 px cell around the anchor, the link text alone the anchor (`EmailTemplateBase.cs`); the
   text twin writes the sentence without the action's colon ("and 30 more on Programme trainees." then the URL).
   `CoordinatorDigestEmail` builds `new EmailClosingLink("30 more on Programme trainees", filed) { Lead = "and ", Tail =
   "." }`. Test: `ReminderEmailsTests.G03_IsTheBoardsMarkup_WithItsBracketsPutBack` (G03's HTML **equals**
   `mail-markup/R3-G03.html` after the board's brackets are put back), and `G03_ShowsTenRegistrars_…` now pins the cell.
   Re-rendered: G03's three closing cells are 44 px at both widths, its tree equal to the markup's.
2. **Not fixed, for the integrator and the operator: a graduate is offered Lodge appeal and refused** (lane B's
   "Departures" 3, confirmed on the page). On `wombat_scenario_t403_sweep`, Lerato Molefe (graduated, no role) opens
   `/committee/my-reviews/1` (her 2026 S2 annual progression review, Ratified): the page shows the appeal block with the
   reason box and Lodge appeal; pressing it answers "Only trainees can lodge appeals." (`CommitteeDecisionAuthorization
   .DemandLodgesAppeals`). Q18 opened the page to `TraineeOrFormerTrainee`; the lodge rule was not widened. Either hide
   the lodge block from a caller who does not hold Trainee, or decide that a graduate may appeal: a product decision, not
   a sweep fix. Capture: `build-render/pages/graduate-lodge-1280.png`.

No other fault. Lane A's, B's and D's markup and twins are as their notes say (no difference beyond values).

## The three page touches (`wombat_scenario_t403_sweep`, this worktree's Web app on :5184)

The database is `recovery/scenario-t400-post-actA.dump` restored into a new `wombat_scenario_t403_sweep` (PostgreSQL 16,
the dev server; the T403 migration applied at start-up). Smit's and Molefe's password hashes were replaced, in that
database only, by the dev Coordinator's (the dev seeder's public password), so no credential file was read. The app ran
detached with `Email:SmtpHost` empty and `Wombat:BaseUrl` `http://localhost:5184`, and was stopped afterwards. The 5080
and 5180 apps and their databases were not touched.

- **The reminder dialog (3.31's, as Pieter Smit)**, at 1280 and 390: Waiting for assessors reads "3 waiting, 3 overdue" (the dump's
  rows, oldest first Pieter du Plessis's Portfolio and Logbook Review with Mohammed Patel, then Nomsa Mahlangu's Mini-CEX
  with Fatima Khumalo), each row with Send a reminder. The first row's dialog: "Send Mohammed Patel a reminder?", "Mohammed Patel gets one email, “Pieter Smit sent
  you a reminder: Portfolio and Logbook Review (Paediatrics) from Pieter du Plessis”, about this request: Portfolio and
  Logbook Review (Paediatrics) · PAED-015 · 2026-11-11, waiting 24 days. It moves nothing: the request stays Awaiting
  review, its wait is not restarted, and Pieter du Plessis is not told.", first focus on Don't send (§ 6 row 6). Sent at
  390: "Reminder sent to Mohammed Patel. It named Portfolio and Logbook Review (Paediatrics) · PAED-015 · 2026-11-11, from
  Pieter du Plessis, waiting 24 days. The request is still Awaiting review; its wait is unchanged." (row 7). The log's
  stub mail (tags reminder, assessor-reminder) has the quoted subject exactly and N03's first sentence ("Pieter Smit,
  Coordinator at Kgosi Kgari Teaching Hospital, sent you a reminder …"). No horizontal scroll at either width.
- **My data rights' Reminder emails help text**, as Pieter Smit: P1's words exactly, "Stops three regular reminders: the
  weekly coordinator digest, the reminder of drafts left untouched for 14 days, and the reminder of requests that have
  waited more than 5 days for you to assess. Email about one particular thing is still sent: an invitation, an
  admission, a request that names you, a move on an activity of yours, a coordinator's reminder, a committee's
  ratification or an appeal, a STAR revoked or about to expire, a feedback request or report, a data rights decision,
  and the end of your programme."
- **My committee reviews and a review, opened by the graduate (Lerato Molefe)**, at 1280 and 390: `/committee/my-reviews`
  200, "Home › My progress › My committee reviews" (390: the collapsed crumb "My progress"), her two reviews newest first
  (Pre-graduation, Ratified, Graduate (programme complete); Annual progression, Ratified, Satisfactory Progress), each
  with View. `/committee/my-reviews/1` 200 under "Home › My progress", the decision, the agenda and its STARs; fault 2's
  lodge block. No horizontal scroll at either width.

## Not checked

- Real mail clients (Outlook desktop's Word engine, Gmail's clipping, Apple Mail): Chromium is the only engine here; the
  boards' client notes (Spec § 9) are inferred, as they were.
- The K boards' dark-mode inversion was not re-rendered: their words were checked; the inversion is the canvas's filter,
  not the mail.
- Lane W's runbook Expects (lane W's job, after this sweep).

## Suites after the fix

Build 0 warnings. Domain 924 (not touched), Application 4897 (+1, the G03 markup test), Infrastructure 1086,
Architecture 52, Web 5011, Integration 547.
