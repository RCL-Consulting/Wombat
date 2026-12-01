# T405 lane B: the evidence (sections 3, 4 and 6)

One Opus agent, on `t405-b` (from `t405` at `238dda0a`), 2026-12-01. Plan: `build-plan.md` § 5 lane B; names:
`build-contracts.md` § 0 as `build-s0-notes.md` left them (D1, D6 are this lane's).

## 1. What was built

- **Section 3, progress per EPA** (`EpaProgressSectionComponent.cs`, `PortfolioEpaProgress.cs`,
  `PortfolioPdfService.Progress.cs`). Read and printed against `AsOf`, the export's last day (Q21, cdS2): the loader
  passes `AsOf` as the day a period is judged running or closed, so the paragraph's two days are one ("Targets as on
  ‹AsOf›" and "A period that has not ended by ‹AsOf›", Spec-3 § 9) and a completed record reads alike on any record day
  (B2). The paragraph is the section's lead. "; ‹n› more by ‹day›" is ISO (`EmailWords.Day`, M4, R3-D02/D03); long dates
  stay in the paragraph. The EPA column is 128 pt (R3-P04), rows kept whole (the § 0 `TableCell`), the line labels
  SemiBold 9 / 12. "(no longer in use)" kept (T312). The table ends with one key per scale (Q23) listing exactly the
  levels it prints: each item's minimum on its pinned scale (`CurriculumItem.ScaleId`, read by the loader) and each
  latest rating on the trajectory's scale unless off-ladder. Rated-evidence rows with no target are ordered by
  `ReportOrder`, then id (cdS5).
- **Section 4, activities** (`ActivitiesSectionComponent.cs`, `PortfolioFieldReferences.cs`,
  `PortfolioPdfService.Activities.cs`, `Sections/ActivitiesSectionData.cs`). Ordered by instrument (`ReportOrder`),
  newest encounter, then id (cdS5, D6). The lead (A2), with its one-end and no-period forms; the empty lines (T19,
  csS14). Each instrument "‹name› · ‹n›" (h3), repeated "… (continued)" atop a page its cards run onto. The card
  "#n · ‹state› · encounter ‹date›", or "encounter not recorded (created ‹date›)" (T12 b, cdS11, the built
  `EncounterDate.Label`), its heading repeated "(continued)" when a card taller than a page splits (cdS9); each form
  section's title (h4) and "Label: value" with the label SemiBold; an empty section "Nothing recorded: the activity is
  ‹state›." while unfinished, "Nothing recorded." once in a terminal state of its pinned workflow (T12 a, csS4). An EPA
  field prints "PAED-012 · ‹title›". A campaign's evidence record (`msf_cpsa`, `learner_feedback_cpsa`) is one line,
  "#22 · Recorded · encounter 2026-11-29 · evidence for PAED-010 · the campaign’s report is in section 5, page 9", the
  page read from section 5's anchor (Q7, R3-P09). The section closes with one key per scale for the levels its cards
  print (T6, Q23, csS2); an evidence record's level is not printed, so not keyed.
- **Section 6, the audit trail** (`AuditAppendixComponent.cs`, `PortfolioPdfService.Audit.cs`,
  `Sections/AuditSectionData.cs`). The lead; Activity · # · From · To · Action · By · When; By by name from
  `PortfolioPeople` (Q2), the id where no name is held; When "2026-11-29 06:05 SAST" (`EmailWords.Day` of
  `ProgrammeCalendar.DateOf` and `EmailWords.Time`, Q3) with no-break spaces so it never wraps; Create's From "—"
  (R3-P10); ordered by moment, then the move's id (cdS5). **The end is D1's form**: the table's last row is one
  `ColumnSpan(7)` cell, kept whole, holding the trail's last four rows (a nested table of the same columns and cells) and
  then the end box ("End of the portfolio", the summary sentence, "This file has ‹n› pages." from `TotalPages`, the two
  M3 sentences; T15, S15).
- **Tests.** New: `ActivitiesSectionTests` (10: R3-P06 in order, T12's four forms, the MSF line and its page, two scales
  two keys, the empty lines, the leads, a card taller than a page, the heading moving with its first card, same bytes and
  no GUID), `AuditAppendixTests` (8: R3-P10/P11 in order, no cell breaks inside a word, When at 22:30 UTC, the loader's
  names and order, the end box never alone for trail lengths 30 to 110 with the page count, the empty trail, the
  summary's end, 200 activities), `PdfPaletteTests.G04.cs` (G04's five pairs, a partial of § 0's class so § 0's file is
  untouched), and in `PortfolioEpaProgressTests` B2 (two record days, section 3 equal, files differ), the key, ISO "more
  by". Mended: the `ActivitiesSection*Tests` and progress tests that quoted the old words.

## 2. Boards → code

| Board | What lane B draws there | Where |
|---|---|---|
| R3-P03 (section 3 part), P04, P05, P06 (section 3), D02 (section 3), D03, U03 (section 3), X08 | the paragraph as lead, rows, ISO "more by", the key | `EpaProgressSectionComponent.Compose`, `PeriodLine`, `PortfolioEpaProgress.Keys` |
| R3-P06 (section 4), P07, P08, P09 (section 4 part), D04, D05 (section 4), U03 (section 4), U04 (section 4), X09 | lead, instrument headings and "(continued)", cards, MSF lines, key | `ActivitiesSectionComponent` |
| R3-P10 (section 6), P11, D05 (section 6), U04 (section 6), X04 | trail, end box | `AuditAppendixComponent` |
| R3-X01, X03 (contents counts) | "6, in 5 instruments", "‹n› moves on the ‹m› activities, and who made each" | `ContentsCount` (§ 0's stubs, kept: they already read as the boards) |
| R3-G04 | its pairs | `PdfPaletteTests.G04.cs` |

**Text diff against `boards-text.md`.** R3-P06's section 4 part (lead to the key) and R3-P10/P11's trail and end box are
asserted word for word in order by `ActivitiesSectionTests.TheSection_ReadsAsR3P06_InOrder` and
`AuditAppendixTests.TheTrail_AndItsEnd_ReadAsR3P10AndP11`, from fixtures holding the boards' values: no difference
beyond values. Page breaks were not compared (B9: the sweep's).

## 3. Deviations, and why

1. **The MSF line's page number is formatted explicitly** (`.Format(SectionPage)`). QuestPDF lays a document out twice
   and knows no later section's page on the first pass; with its default placeholder, a section-page number pointing
   forward broke the layout (measured: sections 5 and 6 lost their headings, one page read "Page 6 of 6" while the
   others read "of 5"). Formatting the unknown page as "0" fixed it. **For the integrator:** § 0's contents use
   `BeginPageNumberOfSection` forward too, unformatted, and render correctly in every test seen; worth one look.
2. **An instrument's heading and its first card are `ShowEntire`, not `PreventPageBreak`.** `PreventPageBreak` moves its
   content by reporting an empty render on the page it leaves, so the group's decoration counted that page: the heading
   was left alone at the foot, or (with the heading inside the kept block) "(continued)" printed over the first heading
   on the next page (both measured). `ShowEntire` reports a true wrap and moves the group, decoration and all. It throws
   on content taller than a page (§ 0's spike), so a first card whose upper-bound height (40 characters a line, each
   stored line break counted) exceeds 540 pt is kept whole with `PreventPageBreak` instead and may leave its heading at a
   foot. Every other card is § 0's `Card` (kept whole), which behaves as cdS9 asks.
3. **The trail's # column is 27 pt and From 54 pt** (R3-P10 draws 18 and 48). At 18 pt "100" broke inside the number;
   at 48 pt "Requested" broke inside the word (measured). The Activity column keeps the longest instrument names of the
   story on one line.
4. **The MSF lines' rule is 0.5 pt `--input-border`** (R3-P09 draws 0.75 pt `--border-color`): Q15 and `PdfPalette`'s rule
   keep the hairline for the running header and the footer only.
5. **An EPA field prints "PAED-012 · ‹title›"** (R3-P06), so `PortfolioFieldReferences` names EPAs with its own
   `EpaLabel` rather than the pages' `EpaOptionLabel.For` ("PAED-012 — ‹title›"); it also carries the EPA codes the MSF
   line names (`EpaCodes`, optional, so § 0's fixture still builds).
6. **`PortfolioEpaProgress.Today` stays** (the § 0 fixture builds the record with it) and the loader sets it to `AsOf`;
   the component reads `AsOf`. A graduate whose last period was held to its target now reads "2 of 3 so far" rather than
   "1 short" (R3-P03's note: "so far" stays on the ended programme's current period); the test says so.
7. **Section 3's key holds the latest ratings too**, not only the minimums: R3-D03's note lists 4, 3b and 3a, and 3b is a
   latest rating there. A latest rating off the item's ladder, or of an EPA the curriculum holds no item for, is not
   keyed (its scale is not the key's).
8. **No cell, card or line carries a colour but `PdfPalette`'s**; every day and time through `EmailWords`.

## 4. Words no board draws (contracts § 6, for the fix pass to merge)

| Words | Where | Replaces |
|---|---|---|
| "No activity is in this file, so no move is listed." | section 6 with no move | — (section 6 printed an empty table) |
| "End of the data-export summary"; "This is the data-export summary of ‹name›, issued by ‹institution›: every activity on record, and the whole record of STARs, committee decisions and Multi-Source Feedback. This file has ‹n› pages." | the summary's end box (D01–D05 draw no last page) | — |
| "… the activities with encounters from ‹day›" / "… up to ‹day›" / "… every activity on record" | the end box with one end of the period, or none | — |
| no ", issued by ‹institution›" | the end box with no programme (X02's case) | — |
| "Every activity with an encounter from ‹day›, …" / "… up to ‹day›, …"; "Every activity on record, …" on a portfolio with no period | section 4's lead | — |
| "#n · ‹state› · encounter ‹date› · the campaign’s report is in section 5, page ‹p›" (no "evidence for") | an evidence record with no EPA | — |

## 5. For reviewers

- **A section's heading can stand alone at a page's foot.** § 0's `SectionHeading` puts a zero-height item first in the
  content (D8), which always fits, so the h2 is drawn even when the first block moves to the next page; that page then
  opens "‹heading› (continued)" (seen with an empty trail's line and end box). Lane B did not edit § 0's primitive.
- `PreventPageBreak` reports an empty render on the page it leaves (deviation 2). Any `Decoration` whose content's first
  block is kept whole counts that page; lane A's cards may meet the same.
- The 200-activity fixture (600 moves) rendered in 1,356 ms (688,178 bytes) on the development machine; the test's bound
  is 30 s.
- The end box's page count is `TotalPages`, the file's own, so it holds however the layout falls; the 30 to 110 row sweep
  checks it against the pages the text layer reads.
- `PortfolioPdfServiceTests` (shared with lane A) changed in two activities-section tests only: the state now in the card's
  heading, the EPA separator, and the MSF record as one line.

## 6. Counts

`dotnet build Wombat.sln -c Release`: 0 warnings, 0 errors. Suites one at a time, Integration last (the dev PostgreSQL
through user secrets): Domain 940, Application 4917, Infrastructure 1158 (§ 0's 1131 + 27), Architecture 52, Web 5016,
Integration 548; all green.
