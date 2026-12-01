# T405 render sweep (flow 20, the PDFs)

One Opus agent, on `t405` (from `6bf289ae`), 2026-12-01. Plan: `build-plan.md` § 5 "The render sweep", with the three
additions the interrupted sweep left (the SectionHeading fix, the contents' forward page numbers, R3-V03).

## 1. What was rendered, and how

- **Database:** `recovery/scenario-t403-post-actA.dump` restored into a new scratch `wombat_scenario_t405_sweep` (dev
  PostgreSQL 16); the app's migrations ran once against it (`MigrateAsync`, through `T405_ProducedDocumentKind`). Dropped
  at the end.
- **Renderer:** the brief's § 2 method: a throwaway xUnit test (never committed; copied into
  `tests/Wombat.Infrastructure.Tests` only to run, then deleted) on `ApplicationDbContext` over the sweep database, base
  URL `https://wombat.rcl.co.za`, record day `D` = 2026-11-29. Each document rendered twice.
- **Documents:** Dr Molefe's portfolio 2023-01-15 to `D`, completed, for her own principal and for Prof Mbatha's
  (InstitutionalAdmin, KGK), and in the running form (5.9 to 5.12: her profile un-ended inside a rolled-back
  transaction); Dr Dlamini's data-export summary (`AccessReportBuilder`, at 06:44:46 UTC); Dr du Plessis's portfolio,
  2025-01-15 to 2026-11-27, for Prof Mbatha; certificates #1, #2 (Superseded), #5 (Revoked), #18, and an Active #2 from
  #2's data with the status set Active and no successor (the fixture).
- **Checks:** PyMuPDF 1.27.2: text per page, `/Lang`, title, fonts, links, drawings; pages at 110 dpi in colour and
  grey; a word diff of each page against its board's sheet in `round-3/boards-text.md`, and of each whole document
  against its boards in order (running header, footer and "(continued)" lines removed).
- **Before and after:** `t405` as merged was rendered first, then with each fix; `sweep/before-*.png` keep two faults as
  found.

## 2. Faults found, and where they were fixed

| # | Fault (seen in) | Fixed in | Commit |
|---|---|---|---|
| F1 | A section's h2 and lead alone at a page's foot, its first block on the next page: Dr Molefe's section 4 (p6), Dr du Plessis's sections 4 (p4) and 5 (p5) (`sweep/before-portfolio-duplessis-withdrawn-p4.png`). Lane A's `EnsureSpace(240/170)` covered sections 2 and 5 only, by estimate. | § 0's `PdfParts.SectionHeading` (`EnsureSpace` of an upper bound of the heading and lead plus 36 pt of body, so the section moves when only its heading would print); lane A's two `EnsureSpace` calls removed. Test `PdfSectionLayoutTests.ASectionsHeading_NeverEndsAPage_WithoutItsFirstContent` (every filler height 300–720 pt). | `5ae79de6` |
| F2 | A section that runs on, or moves, started its later pages 24 pt lower than page 2 (the section gap was a padding, drawn atop each page). | `PortfolioPdfService.ComposeContent`: the 24 pt is the column's spacing. Test `ASectionThatRunsOn_StartsItsLaterPages_WhereTheFirstSectionStarts`. | `5ae79de6` |
| F3 | Section 4's cards shrank to their longest line (389 of 509 pt on Dr Molefe's p7). | `SectionHeading`'s content and lane B's instrument decoration `ExtendHorizontal`. Test `ActivitiesSectionTests.ACard_SpansTheColumn_HoweverShortItsLines`. | `5ae79de6` |
| F4 | Section 5 printed its lead ("This section holds aggregate reports only …") with no report under it; R3-D05 and U04 draw the line alone. | Lane A's `MsfSectionComponent`: no lead when none is released. | `5ae79de6` |
| F5 | The title page's programme line printed "Paediatric EPA Curriculum" and the College fact the bare name; R3-P01, D01, U01 draw "(11.1)" and "(CPSA)". | § 0's `PortfolioPdfService.Frame.cs` (`ProgrammeNameOf`, the College's short code). Test `PortfolioPdfServiceTests.TheFrame_NamesTheCurriculumWithItsVersion_AndTheCollegeWithItsShortCode`. | `e2a0134b` |
| F6 | Section 3's sentences printed "trainee's", "period's", "export's"; R3-P03 draws the typographic apostrophe. | Lane B's `EpaProgressSectionComponent`. | `e2a0134b` |
| F7 | **A table row split between its cells:** Dr du Plessis's PAED-003 code and title on page 2, its targets on page 3 (`sweep/before-portfolio-duplessis-withdrawn-p2.png`). QuestPDF's table draws a row when any cell partly fits; `TableCell` keeps each cell whole, not the row. Sections 1 and 6 share the exposure (a two-line title or instrument name). | § 0's `PdfParts.KeptRow` (one spanning cell kept whole, holding the row as a one-row table of the same columns: D1's form); used by lane A's section 1 (both tables), lane B's section 3 and the trail's rows. Test `PdfSectionLayoutTests.ATableRow_NeverSplitsBetweenItsCells` (fails with the keep removed: 47 of 56 heights split). | `76090447` |
| F8 | Every certificate printed "Paediatric EPA Curriculum (11.2)"; the boards and Dr Molefe's programme say 11.1. Act A publishes 11.2 effective `D`, the day every STAR is issued, and lane C's rule took the latest in force. | Lane C's `EntrustmentCertificatePdfService.CurriculumNameAsync`: among those in force on the issue day, one a profile of the trainee follows comes first (the issuer stays the panel's, T310). Test `TheCurriculum_IsTheTraineesOwn_WhenANewVersionTakesEffectOnTheIssueDay`. | `00152fc0` |

F1 to F6 are the interrupted sweep's edits (`t405-sweep-wip`, `3dbcc5a5`), read and rendered here before being taken; one
test followed F5 (`TheEpaSection_ReadsTheProgrammeTheCoverNames` now expects "Older programme (10.0)"). F7 and F8 are new.

## 3. The contents' forward page numbers (lane B's note)

Rendered in every portfolio and the summary: each contents entry's page equals the page that first prints its h2; every
footer's "of m" and the end box's "This file has n pages." equal the file's page count; the named destinations of the six
`SectionLink`s resolve to the same pages; the MSF lines' "section 5, page p" equal section 5's page. No section lost its
heading. Nothing to fix.

| Document | Contents (sections 1–6) | Pages |
|---|---|---|
| Dr Molefe, completed | 2, 3, 3, 6, 9, 10 | 11 |
| Dr Molefe, running | 2, 3, 3, 7, 10, 10 | 11 |
| Dr Dlamini's summary | 2, 2, 3, 5, 8, 8 | 9 |
| Dr du Plessis | 2, 2, 2, 4, 5, 5 | 6 |

## 4. Words against the boards

Whole-document and per-page word diffs; every difference left:

| Difference | Where | Kind |
|---|---|---|
| "PORTFOLIO", "PORTFOLIO · DATA EXPORT" for "Portfolio", "Portfolio · data export" | every title page | contracts § 6 (dsS6), upper-cased in code |
| "Rates the trainee's overall professional performance." (straight apostrophe) | P09, P10 | the MSF template's stored prompt, data; the board curls it |
| "end-of- life" | P06, U03 | the text layer's reading of a wrap after a hyphen in the 128 pt EPA column; not words |
| Evidence lines "State: Completed; EPA PAED-001; Mini-CEX; rated 5; …; updated … UTC." | C01–C06 | expected (build-plan): the stored text predates the build; the replay regenerates it |
| "5Supervises" (board) against "5 Supervises" | C01–C06 | the board text's extraction joining label and description |
| D02, D03, U02, U03's rows on other pages | the summary, du Plessis | pagination only (§ 5); the whole-document diff deletes nothing |

No lane's NEW word beyond `build-lane-{a,b,c,d}-notes.md` § 4–6 appeared in these renders.

## 5. Pages

At 110 dpi, colour and grey, beside the boards:
- **Frame (Spec-2 § 6), measured on Dr Molefe's pages 1–2:** issuer 14 pt SemiBold #2C3E50 at the 43 pt margin; eyebrow
  36 pt below, 9 pt SemiBold #686F77; h1 26 pt Bold; programme line 11 pt; sentence 18 pt below, 12 pt; facts 18 pt below,
  values at 43 + 132 + 12 pt, rows 17 pt apart (14 + 3); contents 24 pt below, page column right-aligned at 552 pt;
  running header 9 pt over a 0.75 pt #DEE2E6 hairline, the body 12 pt under it; footer 9 pt, its hairline 9 pt under the
  body, text 4.5 pt under that; table header rule 1 pt #333333, row rules 0.5 pt #7B848D; sections 24 pt apart. The
  certificate's margins 45 / 50 pt.
- **Footer on one line** on every page of every file. **Nothing inside the 43 pt margin**: the only hits are the page's
  white ground, the footer line's 11 pt line box (its descender metric reaches 799.9 pt; the glyphs do not), and the
  mark's lower band, whose unclipped path ends at 800.2 pt but is clipped by its disc at about 798.4 pt (looked at
  800 dpi).
- **Kept whole:** cards, rows (after F7) and the trail's last four rows with the end box; the end box is never alone.
  Section 3 of the summary now starts on page 3: page 2 has 169 pt left and its heading, lead, header and first row
  (KGK-001) need about 180 pt, so it moves whole rather than split the row.
- **Grey:** the status words carry the state; the 1 pt header rule carries the header row.
- **Page counts against "as drawn":** Dr Molefe 11 (11, every page matching its board), the summary 9 (9), a
  certificate 1 (1), **Dr du Plessis 6 (5)**. Left as rendered, not forced: page 5 has 198 pt under the trail's first two
  rows, and its last block (four rows and the end box) needs 211 pt. The summary's section 3 starts on page 3 where D02
  draws page 2 (above).

Kept: `sweep/portfolio-molefe-completed.pdf`, `portfolio-duplessis-withdrawn.pdf`, `data-export-dlamini-summary.pdf`,
`star-certificate-2-superseded.pdf`, `star-certificate-5-revoked.pdf`; pages `portfolio-duplessis-withdrawn-p2.png`,
`-p3.png` (F7 fixed), `data-export-dlamini-summary-p2.png`, `star-certificate-5-revoked-p1-grey.png`; and as found,
`before-portfolio-duplessis-withdrawn-p2.png` (F7) and `-p4.png` (F1).

## 6. Determinism

Every file rendered twice gave one SHA-256 (Windows host; P1: per host). PyMuPDF reads `/Lang (en-ZA)` in each, the titles
"Lerato Molefe · Portfolio · Kgosi Kgari Teaching Hospital", "Anele Dlamini · Portfolio · data export · Kgosi Kgari
Teaching Hospital", "Pieter du Plessis · Portfolio · Kgosi Kgari Teaching Hospital", "Lerato Molefe · STAR #1 · PAED-001
at level 5" and so on; no page holds a GUID; the only fonts are the embedded subsets SourceSans3-Regular, -Semibold,
-Bold, SourceCodePro-Regular (portfolios only) and Fraunces-9ptSemiBold. Dr Molefe's two principals give one file.

| File | SHA-256 |
|---|---|
| portfolio-molefe-completed (her own and Prof Mbatha's) | `90310e659a8a1483a21bf00c68dbe2938cfe9877e9d1fc1b3976b8f826f550fd` |
| portfolio-molefe-running | `ee256664970ab272a9b23abfcb087d084b8161e85ef37c3b28ce2662bb055d11` |
| portfolio-duplessis-withdrawn | `ddb8d6c2347912a31aafcb5cf969486f093cc4f0090a242945aa0a033e92b3e0` |
| data-export-dlamini-summary | `2c0789d8640ed21839bbe456b0f4487b8647bf0ca6245f772dc46d0469754b79` |
| star-certificate #1 (Active) | `c29f82c76f4a7fcceabc83a3d95c1a324dd190587c935d8116b7e6b12b24d8cb` |
| star-certificate #2 (Superseded) | `4747f304f55381f3899cfd30b71549f3c9f3565f23566bc681316de93e90fd11` |
| star-certificate #5 (Revoked) | `923917d156311eaea700206926184e557bf5c0fffe1066cb0bb012c502ddb3fe` |
| star-certificate #18 (Active) | `9030836e5f8187e3a9db31f78685c888fd17bc163e18ebdb5470fc92632e9e46` |
| star-certificate #2 as Active (fixture) | `a13f566077d426d1c4a76bd75cf1e44df8587c8baa6ebca9c04ff1ce894539b0` |

## 7. R3-V03 on a real row

Dr Dlamini's export (request `01a2260b-…`) downloaded once through lane D's `DownloadAccessReportCommandHandler` at
06:44:46 UTC: the zip `data-export-20261129-084446.zip`; one `PortfolioExports` row, Kind 3, trainee and downloader her
id, `ExportedOn` 08:44:46 SAST, `portfolio-summary.pdf`, the archive's name, the request id, and the hash `2c0789d8…`,
equal to the SHA-256 of the PDF in the zip. `VerifyExportQueryHandler` with that hash in upper case answered Kind
DataExportSummary, count 1. `VerifyExport.razor` (bUnit, the answer injected) printed, word for word as R3-V03:
the success alert "Data-export summary verified. Wombat generated this PDF: its content is byte for byte a data-export
summary Wombat recorded.", Request `01a2260b-d271-7f6c-bf65-c3fac7e704e8`, Data subject
`7a1e4089-f5ab-4bf4-aef7-081ac53396a2`, Downloaded "2026-11-29 08:44 SAST", File "portfolio-summary.pdf, in
data-export-20261129-084446.zip", the IdsNote and the subtitle.

## 8. Open, for the reviewers

- Dr du Plessis's six pages and the summary's section 3 on page 3 (§ 5): layout, not forced; lane W's Expects take the
  replay's numbers.
- `SectionHeading`'s bound over-counts the lead's lines (90 characters a line, about 120 fit), so a section may start on
  the next page with a little more than three lines of room; by design.
- A table row taller than a page splits by `PreventPageBreak`'s rule (cdS9); no row in the story comes near.
- The certificate's field table keeps rows per cell; it only runs onto a second page through its evidence row, by design
  (dsN8), so it was left.

## 9. Counts

`dotnet build Wombat.sln -c Release`: 0 warnings, 0 errors. Suites one at a time, Integration last (dev PostgreSQL through
user secrets), all green:

| Suite | `t405` at `6bf289ae` | after the sweep |
|---|---|---|
| Domain | 940 | 940 |
| Application | 4932 | 4932 |
| Infrastructure | 1245 | 1252 |
| Architecture | 52 | 52 |
| Web | 5021 | 5021 |
| Integration | 548 | 548 |
