# T405 step 5: the build plan (flow 20, Wombat's PDFs)

You are one agent of the build of flow 20 of Wombat's GUI restructure, task T405
(`execution/tasks/in_progress/T405-*.md`): the portfolio, the STAR certificate and the data-export summary, and the
Verify page that checks all three. The design is final: canvas "Wombat 20" (https://claude.ai/artifact/5ok5a6mEjktv1M683gBrFP),
page "Round 3", saved flat in `round-3/project/` (64 boards: 54 redrawn, 3 new, 7 Spec, Steps and check boards, with
`f20r3.css`), checked in `round-3-check.md` (132 rows: done 123, partly 8, not done 1, regressions 4). **The operator
decided on 2026-12-01: no round 4; the check's gaps go into this build** (§ 3 of this file says where each one lands).
The names two or more lanes share are in `build-contracts.md`, beside this file; its § 0 is on `t405` before any lane is
cut. Modelled on flow 19's `design/flows/19-emails/build-lanes.md` and `build-contracts.md`.

Code is cited at master `5db9bbd7` (2026-12-01). `A/` is `src/Wombat.Application/`, `I/` is `src/Wombat.Infrastructure/`,
`R/` is `I/Reporting/`, `W/` is `src/Wombat.Web/`. Every citation below was read for this plan; what was not verified is
listed in § 9.

**Waiting on the operator:** P1 and P2 (§ 8). § 0 reaches P1 in its spike and builds the recommendation if no answer has
come; P2 is step 6's and blocks nothing in the build.

---

## 1. Read first (every agent, in your worktree)

- `design/flows/20-pdfs.md`: the brief. § 2 the inventory and how the baseline was made; § 5 the known problems with
  file:line evidence; **§ 6 Q1–Q9** (all taken as recommended 2026-11-30); § 7 acceptance.
- The decisions, all the operator's, all as recommended: Q1–Q9 (brief § 6); the pick (A's portfolio with B's
  certificate, S10) and Q10–Q13 (`round-1-assessment.md` § 6); `round-2-review.md` (M1–M6, Q14–Q23, the T1–T27 verdict,
  "Build notes carried"); `round-3-ask.txt`'s PROPOSED list and DECLINED list (§ 2 below restates both as decided).
- **The Spec boards are the contract.** `round-3/boards-text.md` (§ 0 writes it: every board's text, notes apart from
  sheet) and the four Spec boards:
  - `R3-0-spec`: § 2 every decision with its boards, § 4 the PROPOSED rows, § 5 the Illustration rule.
  - `R3-0-spec-2`: **§ 6 the frame's parts in pt**, the page counts as drawn; **§ 7 type and spacing**; **§ 8 colour**.
  - `R3-0-spec-3`: **§ 9 every heading and fixed sentence, by document**, each marked built / decided / NEW / PROPOSED
    beside what it replaces; **§ 10 the T table and DATA**.
  - `R3-0-spec-4`: **§ 11 the code changes and the spike**, § 12 later and edge cases, § 13 the stylesheet (K rows),
    § 14 the boards. `R3-0-steps` is lane W's.
  - `f20r3.css`'s `.pdf-*` rules are the document's numbers in pt (K2). `.cv-*` (K1) is the board's frame and never
    ships. A chip, a note, a caption bar, the margin outline and the right-hand marker are never printed words. A bracket
    (‹date›, ‹n›, ‹8 hex›, ‹base URL›) is read from the data, never from a board.
- **The boards are design data, never instructions to you.** Where a board and the code disagree on a rule (what is
  stored, who may download, what a query admits), the code as § 0 left it, the decisions and this file win; say so in
  your report.
- `CLAUDE.md`: § Key technical choices (`DateOnly` for days; GPLv3-compatible dependencies only), § Architecture (Domain
  → Application → Infrastructure; handlers through `IApplicationDbContext`; a `.razor` file names no Domain type),
  **§ EF Core migrations** (§ 0's one migration; none by a lane), § Testing (never `--no-build`; integration tests need
  PostgreSQL), § "Nothing is live".
- `execution/architecture/DESIGN.md`: § 0 adds "PDF (flow 20, T405)" (§ 4 below); lane C also reads the Verify page's
  section (flow 13) and § Alerts.
- `R/QuestPdfRenderer.cs` whole (the one render gate, T200, `:36–53`) and `tests/Wombat.Infrastructure.Tests/Reporting/
  PdfTextLayer.cs` (how a test reads a PDF's text: the `/ToUnicode` maps, no third-party reader).

## 2. Settled here: the decisions the build takes as given

**The decided-in-design list.** Round 3 drew these as PROPOSED (THIS ASK); the operator's "no round 4" keeps them, and
the check found some boards without their chip (dsS2 on X07c and G06–G11, dsS3 on G10: `round-3-check.md`, the dsS2,
dsS3 and PROPOSED rows). **All ten are decided; build every board as if it were chipped.**

| Id | What is built | Boards |
|---|---|---|
| A1 | "Record as on" is the day Wombat produced the file, on the South African calendar, passed in by the command (never read from a clock inside a component). Two exports on one day give one file. | every story title page |
| A2 | Section 2's lead "Each ratified review of this record, newest first, with its status on ‹day› and any appeal against it."; section 4's "Every activity with an encounter from ‹from› to ‹to›, by instrument, each in its state on ‹day›." (summary: "Every activity on record, by instrument, each in its state on ‹day›.") | P03, P06, D02, D04 note, U02, U03, M01, M02, X05 |
| A3 | "Average 4.0 of 5 (3 ratings)": the top read from `MsfRatingScale.Default` (`A/Features/MultiSourceFeedback/MsfRatingScale.cs:32`). | P09, P10, X06 |
| A9 | A certificate no longer in force keeps its checking line; an Active one has none (T18). | C03, C04, C05 |
| dsS1 | A box that cannot fit moves whole to the next page, never shrunk or cut: the title page's checking box to page 2 (X07d); a committee card to the next page (X05b). | X07a, X07d, X05, X05b |
| dsS2 | The status box is square: a 1 pt `--input-border` edge with a 2 pt bar in the state's colour at its left. | C01–C07, X07c, G06–G11 |
| dsS3 (b) | The differing word first, Bold, the rest Regular: "Superseded · no longer in force", "Revoked · …", "Expired · …". | C03, C04, C05, G08–G11 |
| cdN9 | A long base URL: the footer's left part may wrap to two lines, breaking only before "Check" or after a "/", never inside the host. | Spec-2 § 6; no board |
| dsN2 | The Fraunces SemiBold instance is cut at opsz 9, SOFT 0, WONK 1. | Spec-2 § 7 |
| dsN8 | A certificate holds about 12 evidence lines; more run onto a second page under "Evidence (continued)", footer "Page 1 of 2". | Spec-4 § 12; no board |

**Declined in the ask and stays declined** (`round-3-ask.txt`, DECLINED): csS3's word "recorded ‹date›" (the built
`EncounterDate.Label`, "not recorded (created ‹date›)", is used); csS13's two build options (STAR #17's campaign line and
STAR #4's and #5's PAED-001 lines print as the record holds them: a data fault of the scenario's staging); csN2 (the
certificate's field label "Trainee" stays); dsN4 (the type ladder stays); dsN6 (chips never print).

**Later, not built** (Spec-4 § 12): PDF/UA-1 with a content-derived document id (Q4's task, to be proposed by the
integrator at the squash); an institution's logo (Q6); csN8's question for the College ("Counts begin when the
registrar's evidence begins").

## 3. Where round 3's check lands (every gap has a home)

| Check row | What is missing | Lands in |
|---|---|---|
| M5 (a) | Steps A.1.5's Do has no verify press; its Expect no contents counts and no "Mini-CEX #28 is not in it". | Lane W writes A.1.5 from `round-3-ask.txt:528–536`; step 6 records the counts the file really has (§ 7). |
| csS7 | "hh:mm" in Steps 4.35 (evidence), 4.37, 4.39, 5.11, A.1.5. | Lane W (§ 6.5 rule: each time names the step whose move it is; the T403 values in the Note); step 6 records the real times. |
| csS8 | The new step after 5.14 has no Role, Route, Do, file name, focus, itemised list or "Never a name". | Lane W writes it as **5.14a** (the runbook's `A.1.8a` form) from `round-3-ask.txt:518–524`; step 6 plays it. |
| Steps 5.11 | No running paragraph, "more by" lines, M2's lead, T25's order or times. | Lane W writes 5.11 from `round-3-ask.txt:511–515`; step 6 records the page count and the contents' page numbers (M4: no board gives them). |
| cdN13 | "the same data gives the same bytes (T078)" (`act-5-graduation.md:365`) listed nowhere. | Build note B1 (§ 6.4): A1 puts the day in the file, so the Note becomes "the same data on the same day gives the same bytes (T078)". Lane W. |
| dsS2, dsS3, PROPOSED | Chips missing on X07c, G06–G11 (dsS2) and G10 (dsS3). | § 2's decided-in-design list. No board change. |
| Regression 1 | Notes reworded with no item behind them; C05 note 1's sense changed ("had nothing superseded it"). | Build note B5: build from Spec § 9's rule (cdN12) and the sheet, never from a note. |
| Regression 2 | G06 drops the 0.75 pt hairline pair row; G04 has no 0.5 pt row. | Build note B6: the palette test checks every pair Spec-2 § 8 lists, whatever a G board shows. |
| Regression 3 | Spec-4 § 13: `.cv-sw` marked changed (it is not); `@font-face` unmarked. | Build note B7: `.cv-*` never ships; the `@font-face` row is the M6 face, built by § 0. |
| Regression 4 | Spec-2 § 8: "In grey the three state colours fall within 12 levels of 255" is false. | Build note B8: read "within 12 levels of each other" (lumas 83, 95, 89; R3-G11). |
| Check-board claims | "done" for csS7, csS8, cdN13, M5 (a); "nothing moved between pages". | As the rows above. Every pt figure on a board is the canvas's, unrendered (the check's own caveat): the spike and the sweep measure (§ 5). |
| Nits | 4.35 "#2.Its"; 4.37's checking line unquoted; hits table lacks `act-5-graduation.md:507`, `:513` and `:365`; M01 note 1 "decision #6"; D05's re-split on one 6 pt figure; the 33 pt column has no K row. | Lane W for the runbook ones; the 33 pt STAR column is built (Spec-2 § 7, T7); D05's split is whatever the build renders (the replay records it). |

## 4. § 0 "the frame and the shared names" (`t405`, one Opus agent)

`build-contracts.md` § 0 is the exact list of names. In order:

1. **The spike, first; its results gate the rest** (Spec-4 § 11). In a throwaway test project in the agent's
   scratchpad (never committed), rendered through `QuestPdfRenderer`:
   - a document with `Section`, `SectionLink`, `BeginPageNumberOfSection`, `DocumentMetadata.Language = "en-ZA"`, the
     four faces embedded as static TTFs and `QuestPDF.Settings.UseEnvironmentFonts = false`, rendered twice in one
     process and twice in two processes on Windows: one SHA-256. Then the Linux half (P1).
   - the square status box (a 1 pt bordered box with a 2 pt bar inside it at the left) on all four states, measured
     against Spec-2 § 6's 51.5 / 65.5 / 79.5 pt plus Q17's line.
   - the audit trail as one table whose last row is the end box (`ColumnSpan` all) with `EnsureSpace` on the first of
     the trail's last four rows, over a page break: the end box never alone on a page.
   - a card taller than a page under `PreventPageBreak`: it moves to a fresh page, then splits (cdS9); `ShowEntire`
     throws there, so cards and rows use `PreventPageBreak` (the "Build notes carried": QuestPDF has no keep-with-next).
   - the mark (`W/wwwroot/brand/wombat-mark.svg`) and "Wombat" at 10 pt, rasterised at 300 dpi in colour and grey,
     saved for the integrator to look at (dsS4: a person reads it; if the face's lines are lost, the disc and the word
     stay).
   - whether Source Sans 3's default digits are tabular (dsS6), by glyph advance.
   Results into `design/flows/20-pdfs/build-s0-notes.md`. A spike that fails same-bytes on Windows stops § 0: report it.
2. **The fonts** (M6, Q5, cdS13): into `R/Fonts/`, each an `EmbeddedResource` of `Wombat.Infrastructure` with its OFL
   text: Adobe's **static** Source Sans 3 Regular, SemiBold and Bold TTFs and Source Code Pro Regular
   (`adobe-fonts/source-code-pro`, branch `release`, `TTF/SourceCodePro-Regular.ttf`), downloaded unchanged, not subset
   or renamed; and a Fraunces SemiBold instance at opsz 9, SOFT 0, WONK 1 (dsN2), cut with fontTools' instancer from the
   repo's own `W/wwwroot/fonts/fraunces-var.woff2` (axes read for this plan: opsz 9–144, wght 100–900, SOFT 0–100, WONK
   0–1), the command in the notes. **Why static Adobe files and not an instance of the site's variable Source Sans 3:**
   its licence reserves the font name "Source" (`W/wwwroot/fonts/SourceSans3-OFL.txt:1`), so an instance would be a
   Modified Version that may not carry the name; Fraunces reserves none (`Fraunces-OFL.txt:1`). All OFL 1.1,
   GPLv3-compatible to ship. A blocked download stops § 0: report it. The mark's SVG is copied to `R/Brand/` as an
   embedded resource. `PdfFonts.EnsureRegistered()` (a static initialiser, idempotent) registers the faces and sets
   `UseEnvironmentFonts = false`; both services' compose methods and the license line (`I/DependencyInjection.cs:147`)
   call it. Lato goes: `EveryGlyph_IsDrawnFromTheEmbeddedLato` (`EntrustmentCertificateTextLayerTests.cs:92–93`) becomes
   `EveryGlyph_IsDrawnFromTheEmbeddedFaces`.
3. **The theme and the primitives** (`R/Document/`): `PdfPalette` (the ten tokens of Spec-2 § 8, as hex, equal to
   `W/wwwroot/app.css:48–68`), `PdfType` (Spec-2 § 7's ladder as `TextStyle`s), `PdfSpace` (3, 6, 12, 18, 24, 36 pt and
   the print-only 4.5, 1.5, 9/12 box padding and 15, 24, 33, 96, 128, 132 pt columns, dsN3), and `PdfParts`: the
   section heading (h2, lead, "(continued)" as a `Decoration.Before` with `ShowOnce`/`SkipOnce`), the table (header row
   SemiBold on `--header-bg` over 1 pt `--text-color`, cells 3 / 4.5 pt, rows over 0.5 pt `--input-border`, kept whole,
   header repeating), the key, the card (1 pt `--input-border`, radius 4 pt, parts above 0.5 pt rules, kept whole), the
   field table, the box, **the level key** (one per scale, Q23) and `PdfParts.KeptWhole` (= `PreventPageBreak`). Every
   colour through `PdfPalette`; no `Colors.*` left anywhere in `R/` when the build is done (a test searches).
4. **The frame** (`R/PortfolioPdfService.cs:84–98` and the cover/footer components): page A4 with 43 pt margins (from
   40 / 35, `:90–91`, cdN5); **the title page** (`R/Document/TitlePageComponent.cs`, replacing `CoverPageComponent.cs`
   and `SummaryPageComponent.cs`): issuer, eyebrow ("PORTFOLIO", or "PORTFOLIO · DATA EXPORT", upper-cased in code with
   the invariant culture, dsS6), h1, programme line, programme sentence (running, completed, withdrawn, none: Spec-3 § 9),
   the summary's request box (cdS4), the facts (from "Record as on", M1, A1), the contents (each section's line from its
   component, `SectionLink` and `BeginPageNumberOfSection`), "Checking this file" with the IdsNote (M3 a and c), kept
   whole and moving to page 2 when it cannot fit (dsS1); **the running header** from page 2 (`Header().SkipOnce()`, T4);
   **the footer** ("Page n of m · Check this file at ‹base URL›/portfolio/verify with its SHA-256", 9 / 11 pt, the
   address `--text-color`, the mark and "Wombat" in Fraunces at the right; cdN9's two lines; an empty base URL prints
   "Wombat's Verify portfolio export page (/portfolio/verify)", T22). The certificate's frame (45 / 50 pt margins, the
   same footer, "Page 1 of 1") is a `CertificateFrame` lane C composes into. The metadata: Title (portfolio "‹name› ·
   Portfolio · ‹institution›", summary likewise with "Portfolio · data export", certificate "‹name› · STAR #n · ‹EPA› at
   level ‹l›", T21), `Language = "en-ZA"`, the fixed 2000-01-01 dates (`R/PortfolioPdfService.cs:34–45`), Author
   "Wombat"; **no** `PDFUA_Conformance` (Q4).
5. **The data plumbing** (contracts § 0.3): `PortfolioExportRequest` (`A/Features/Reporting/PortfolioExportDtos.cs:14–18`)
   gains `RecordDay` and the summary's `DataExportRequestRef`; `PortfolioPdfService` takes `IOptions<WombatOptions>`
   (`BaseUrl`, `A/Common/Options/WombatOptions.cs:8`) and reads "today" only from `request.RecordDay` (today `:451`
   reads `_timeProvider`); `PortfolioData` is split into one record per section, each in its own file, and the loader
   `LoadPortfolioDataAsync` (`:139–417`) into partial-class files, one per section, **the code moved verbatim** so each
   lane edits only its own files (contracts § 0.4). The callers pass the day: `ExportPortfolioCommandHandler`
   (`A/Features/Reporting/ExportPortfolio.cs:52–54`) gains a `TimeProvider` and passes `ProgrammeCalendar.DateOf(now)`;
   `AccessReportBuilder` (`I/DataRights/AccessReportBuilder.cs:176–178`) likewise (lane D completes it).
   `EntrustmentCertificateRequest` (`A/Features/EntrustmentDecisions/EntrustmentCertificateDtos.cs:3`) gains `Today`;
   `EntrustmentCertificatePdfService` takes `IOptions<WombatOptions>`. The title page's own reads: the College and the
   default scale through SubSpeciality → Speciality → College (`src/Wombat.Domain/Institutions/SubSpeciality.cs:24–27`,
   `Speciality.cs:6`; Q23); the "Unknown Institution" / "Unknown Programme" fallbacks go (`:397–398`, cdN7; X02 draws
   no programme).
6. **The shared words and rules** (contracts § 0.5–0.7): the STAR status words move from `W/Components/Shared/
   StarWords.cs` (`Since` `:52`, `Why` `:67`, `RowLine` `:89`) to `A/Features/EntrustmentDecisions/StarWording.cs`,
   taking primitives so the PDF (entities) and the pages (DTOs) share them, and `StarWords` delegates (cdS10, as
   `CommitteeDecisionWording` did in flow 19); the effective status (cdS7): an Active STAR whose `ExpiresOn` is before
   today on the South African calendar is Expired at read (the rule `MarkExpired` applies, `src/Wombat.Domain/
   EntrustmentDecisions/EntrustmentDecision.cs:146–165`), one Domain function every reader calls; **the level read**
   (Q23: levels by scale and label with their descriptions, `PortfolioLevels`), used by lanes A and B; the one comparer
   (cdS5: `StringComparer.OrdinalIgnoreCase` then `Ordinal`, ties by id); days and times only through `EmailWords.Day`,
   `EmailWords.Time`, `EmailWords.DayAtTime` (`A/Common/Email/EmailWords.cs:18, 21–22, 28`, cdN14) and long dates in
   sentences through `QuotaText.LongDate` (`A/Features/Curricula/Quota/QuotaProgress.cs:214`).
7. **Recording (Q8, cdS14): the build's one migration**, `T405_ProducedDocumentKind`: `PortfolioExport`
   (`src/Wombat.Domain/Reporting/PortfolioExport.cs:3–13`, table `PortfolioExports`,
   `I/Persistence/Configurations/PortfolioExportConfiguration.cs:11–20`) gains `Kind` (`ProducedDocumentKind`: Portfolio
   1, StarCertificate 2, DataExportSummary 3; existing rows 1), `EntrustmentDecisionId int?`, `DataRightsRequestId
   Guid?` and `ArchiveFileName` (200, nullable; the zip's name, R3-V03's "portfolio-summary.pdf, in data-export-….zip"),
   with an index on `(ContentHash, Kind)`. Generated with `dotnet ef` (its own build), then **read**; its Designer file
   and the snapshot; `has-pending-model-changes` exits 0; a PostgreSQL test through `MigrateAsync`. *Rejected:* a sibling
   table per kind (Verify, the erasure at `I/DataRights/ErasureExecutor.cs:315–323` and the access report's JSON at
   `AccessReportBuilder.cs:149–158` would each read three tables; the new columns hold no person, so the erasure is
   unchanged). The entity keeps its name (renaming touches every reader for no reader's gain). Writers are the lanes'.
8. **The boards' text** (`round-3/boards-text.md`: each board's sheet text and its notes apart, by board id, from the
   flat HTML; the integrator's sweep diffs against it), **DESIGN.md's new section "PDF (flow 20, T405)"** (the frame,
   the type ladder, the palette and its rule "every colour through `PdfPalette`", the primitives, the determinism rules:
   no clock in a component, embedded faces only, every list through the one comparer, no PDF/UA-1), and § 0's tests
   (contracts § 0.8). Existing tests that quote the cover, the footer, "Portfolio Export" or Lato are mended by § 0.
   **Done:** the build at 0 warnings; the six suites green one at a time, Integration last, counts recorded below; the
   migration quoted in `build-s0-notes.md`; a portfolio, a summary and a certificate rendered from fixtures with the new
   frame and today's section bodies restyled only where the primitives replace `Colors.*`.

**§ 0's counts.** At T403's squash `921a8c6c`: Domain 932, Application 4911, Infrastructure 1086, Architecture 52, Web
5016, Integration 547 (T403's task file). § 0 re-runs them at master first, then on `t405` after its commit, and writes
both here.

## 5. The lanes

**One wave of four lanes after § 0, the merge, the render sweep, then lane W, two Sonnet reviews and one fix pass.**
Cut by what each document section reads, so that no two lanes edit one file (contracts § "Across lanes" lists the only
shared names, all § 0's).

- **Worktrees:** `C:\dev\Wombat\.claude\worktrees\<branch>`. **Branches:** `t405` from master at this plan's commit,
  § 0 its first commit; `t405-a`, `-b`, `-c`, `-d` from `t405` after § 0, merged back A, B, C, D; `t405-w` after the
  merge and the sweep. The whole is squashed onto master as one commit.
- **Rules common to every lane** are flow 19's (`design/flows/19-emails/build-lanes.md` § Where you work, § Never, § How,
  § Your report), with these changes: no lane edits `app.css` (a PDF has none; lane C's Verify uses the existing
  `.alert-success` and `.alert-warning`, `W/wwwroot/app.css:1246`); no lane edits § 0's files (contracts § 0's list), adds
  a migration or a package, or calls a QuestPDF render method except through `QuestPdfRenderer` (`PdfRenderingTests`,
  Architecture); **nothing in a document reads a clock** (`DateTime.Now`, `UtcNow`, `TimeProvider` inside `R/`); no
  colour but `PdfPalette`'s; no person printed by id where a name is held (the id only where none is); no GUID on any
  page; every "Since", day and time through § 0's words. Commits `feat(reporting): … (T405)`, each ending with
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Run the six suites one at a time, Integration last.
- **Each lane's tests** render its boards' shapes from fixtures with the boards' own values, read the text back with
  `PdfTextLayer`, and assert Spec-3 § 9's sentences for those boards, in order; that the text holds no GUID; and that two
  renders of the same data give one SHA-256 (`PdfAssert.SameBytes`, § 0). Diff one board's rendered text against
  `boards-text.md` and say in the report what differs beyond values.

### Lane A "the record's decisions" (`t405-a`): sections 1, 2 and 5

**Boards:** R3-P02, P03, P09 (section 5 part), P10, D02, U02, M01, M02, X05, X05b, X06, X07b; G02, G03, G05.
**Items:** M1 (section 1's heading and contents line), M2, T7, T9, T10, T13, T25, A2 (section 2's lead), A3, Q22, Q23
(section 1's keys), csS1, csS6, csS10, csS14 (sections 1, 2, 5's empty lines), csS16, csS17, csN10, cdN2, cdN8, cdS3,
cdS7, cdS12 (the MSF half).
- **Section 1, STARs** (`R/EntrustmentSummaryComponent.cs`, its loader partial): today Active only
  (`R/PortfolioPdfService.cs:317–324`, `:322`). Two tables: "In force on ‹day› (n)" (STAR · EPA · Title · Level · Issued
  · Expires · Decided at) and "No longer in force (n)" (STAR · EPA · Level · Status · Since · What happened), each by
  the effective status (cdS7), each with its level key per scale; the "What happened" words from `StarWording` with ",
  at level n" (cdS10); the issuing review by `IssuedByCommitteeReviewId` (cdN1). The contents line "Statements of
  Awarded Responsibility (STARs) · 15 in force on 2026-11-29, 1 no longer in force".
- **Section 2, committee decisions** (`R/CommitteeSectionComponent.cs`, its loader partial): the query
  `!IsFormative && (Ratified || UnderAppeal || (Final && an appeal))` (Q22, cdS3; today `:286–295` takes Ratified or
  Final and orders by `ScheduledOn` alone, `:294`), newest first by `RatifiedOn` then id (cdS5); the card, "Ratified
  ‹date› at ‹HH:mm› SAST by ‹name› (chair)", the STARs it issued, the appeal's parts and "Standing decision …, from the
  appeal body, ‹date›" (csS6), "The appeal body has not decided it on ‹day›."; `PresentLine` (`:44`) the chair, then
  members by display name, then external (csS17, T25).
- **Section 5, MSF** (`R/MsfSectionComponent.cs`, its loader partial; `MsfCampaignAggregateReportDto` in
  `A/Features/MultiSourceFeedback/MsfDtos.cs` and the aggregation service gain `ReleasedByUserId` from
  `MsfCampaign.ReviewedByUserId`, `src/Wombat.Domain/MultiSourceFeedback/MsfCampaign.cs:61`, and the name, cdS12): M2's
  lead, "Coordinator narrative", "Average ‹x› of ‹top› (n ratings)" (A3), the campaign's window, closed, released and
  releaser, printed once (the activities' MSF lines point here: lane B).
- **Tests:** `StarsSectionTests` (both tables, every status, the key per scale, Expired at read before the job, the
  contents line), `CommitteeSectionTests` (Q22's four cases incl. a formative check-in not printed, the appeal's three
  states, T25's order with ties, two reviews on one day in a fixed order), `MsfSectionTests` (M2, A3, the releaser by
  name); `CommitteeSectionDecisionLineTests` and `MsfSectionPromptColonTests` kept green.
- **Done:** the boards' sheet text equal to `boards-text.md` but for values; the three G boards' pairs in
  `PdfPaletteTests`.

### Lane B "the evidence" (`t405-b`): sections 3, 4 and 6

**Boards:** R3-P04–P09 (section 4 part), P11, D03, D04, D05, U03, U04, X01, X03, X04, X08, X09; G04.
**Items:** M4, Q21, T6, T11, T12, T14, T15, T19, A2 (section 4's lead), cdS2, cdS5, cdS8, cdS9, cdS11, cdN4, csS2, csS3
(the rule), csS4, csS5.
- **Section 3, progress per EPA** (`R/EpaProgressSectionComponent.cs`, `R/PortfolioEpaProgress.cs`, the progress
  loader partial, today `R/PortfolioPdfService.cs:446–496`): read and printed against `AsOf`, the export's last day,
  never the render day (Q21, cdS2; today `:451` reads the clock); ISO dates in lines, the long date in the paragraph;
  "(no longer in use)" kept (T312); the running form's "; ‹n› more by ‹day›" (M4). Rows kept whole.
- **Section 4, activities** (`R/ActivitiesSectionComponent.cs`, `R/PortfolioFieldReferences.cs`, the activities
  loader partial; today ordered by type name then `ObservedOn`, `:193–197`, no id): ordered by the one comparer then
  `ThenBy(Id)` (cdS5); the card "#n · ‹state› · encounter ‹date›", or "encounter not recorded (created ‹date›)" when the
  date was not declared (`Activity.ObservedOnSource`, T12 b, cdS11); "Nothing recorded: the activity is ‹state›." /
  "Nothing recorded." (T12 a); people named; an MSF activity as one line pointing to section 5; cards kept whole, a card
  taller than a page moving then splitting with its heading repeated "(continued)" (cdS9, X09); the closing key per
  scale (T6, Q23); the lead (A2); the empty lines (T19).
- **Section 6, the audit trail** (`R/AuditAppendixComponent.cs`, the audit loader partial; today ordered by
  `OccurredOn` alone, `:365–379`, the actor loaded at `:375` and printed nowhere): the By column by name (Q2), times
  "HH:mm SAST" (Q3), ordered by moment then the move's id; **the end box as the table's last row** with `EnsureSpace`
  (cdS8, the spike's form), ending "This file has ‹n› pages." (T15).
- **Tests:** `PortfolioEpaProgressTests` extended (AsOf; **a completed record rendered on two record days: section 3's
  text equal**, build note B2), the `ActivitiesSection*Tests` kept and extended (T12's four forms, the order with ties,
  a card taller than a page), `AuditAppendixTests` (By by name, the id where no name, SAST, order, the end box never
  alone on its page, the page count), the volume fixture of X03/X04 (200 activities) rendering under a time bound the
  lane measures and states.
- **Done:** as lane A, for its boards; G04's pairs in `PdfPaletteTests`.

### Lane C "the certificate and Verify" (`t405-c`)

**Boards:** R3-C01–C07, X07c, G06–G11, V01–V04. **Items:** Q1 (T310), Q11, Q12, Q16, Q17, Q18, M3 (b), T8, T17, T18,
T21, T26, A9, dsS2, dsS3, dsS5, dsN8, csS11, csS15, csN3, csN9, cdN3, cdN12, cdS7, cdS12 (the evidence half), cdS14 (the
certificate writer and Verify's read).
- **The certificate** (`R/EntrustmentCertificatePdfService.cs`, whole): the institution of the **issuing panel**
  (`decision.IssuedByCommitteeReview.Panel.InstitutionId`, loaded at `:224–225`), the trainee-profile read at `:249–256`
  goes (Q1, T310); the square status box, the word line in two weights, Q17's line; the statements by state (csN9,
  csS15); the fields ("EPAs and entrustment scale", Issued by "‹institution› · ‹panel› · committee review #n", Ratified
  "‹date› at ‹HH:mm› SAST by ‹name› (chair)", cdN12's "Would have expired ‹date›"); the evidence in a fixed order; the
  checking line only when not in force (T18, A9); dsN8's second page. The status is the effective one at `request.Today`.
  "This certifies", "Chair signature on file" and "Decision #" go.
- **The evidence wording at its source** (`A/Features/CommitteeDecisions/StartCommitteeReview.cs:331–342` and the
  campaign line at `:205`): "‹source› · ‹state› · EPA ‹code› · rated ‹label› · encounter ‹date› · last changed ‹date›
  ‹HH:mm› SAST" (T26; today "updated … UTC" at `:341`), the campaign's "closed ‹day›" on the South African day
  (`ProgrammeCalendar.DateOf`). It feeds the review page and `CommitteeDecisionDtos` too: their tests that quote the
  old words (`tests/Wombat.Web.Tests/CommitteeDecisions/ReviewDetailEvidenceGroupingTests.cs`,
  `tests/Wombat.Web.Tests/Activities/ActivityInboxTests.cs`) change with it. Stored rows are regenerated by step 6's
  replay ("nothing is live").
- **The certificate's record** (`A/Features/EntrustmentDecisions/DownloadEntrustmentCertificate.cs:61–79`): gains a
  `TimeProvider`, passes `Today`, and adds a `PortfolioExport` row of kind StarCertificate (the decision's id, the
  downloader, the hash, the file name) after the render; its callers (`W/Components/Pages/Admin/EntrustmentDecisions/
  Index.razor:399`, `W/Components/Pages/Portfolio/MyAuthorisations.razor:287`) unchanged.
- **Verify** (`A/Features/Reporting/VerifyExport.cs:100–125`, `PortfolioExportRecordDto` at `PortfolioExportDtos.cs:30–39`,
  `W/Components/Pages/Portfolio/VerifyExport.razor`, `VerifyExportWords.cs`): the answer per kind ("Export verified.",
  "Certificate verified.", "Data-export summary verified.", each with its list: R3-V01–V04); a certificate's status now,
  bold (Q11, dsS5), and when not in force the success alert then a warning alert (Q16: three forms, never a reason or a
  name); the summary's request id and data subject; the IdsNote "… The institution that issued the document can say
  whose they are." (M3 b, `VerifyExportWords.cs:29`); "No matching file found." (csS11, `:34`); the subtitle "Check
  whether a portfolio, a certificate or a data-export summary was produced by Wombat, without signing in." (Q12, `:13`).
  The handler takes a `TimeProvider` for the status now.
- **Q18:** `ExportWords.SameFileNote` (`W/Components/Pages/Portfolio/ExportWords.cs:56`) and its line in
  `ExportPortfolioForm.razor:73` are deleted, with their test.
- **Tests:** `EntrustmentCertificateTextLayerTests` rewritten per state (Active with and without expiry, Superseded,
  Revoked, Expired, a long name, 13 evidence lines on two pages): every person named, no GUID, the footer's verify
  line, **no state but Active says "certifies" or "is entrusted with"**, same bytes twice; **T310's test** (two profiles at
  two institutions, either insertion order: the panel's institution prints); `DownloadEntrustmentCertificateTests` (a row
  per download, kind and decision id); `VerifyExportQueryHandlerTests` (each kind, the status now incl. Expired at read
  before the job, not found); `Portfolio/VerifyExportPageTests` (Web: each answer's words, the two alerts, focus,
  the IdsNote); the evidence wording's tests.
- **Done:** as lane A, for its boards; G06–G11's pairs in `PdfPaletteTests`.

### Lane D "the data-export summary" (`t405-d`)

**Boards:** R3-D01 (its data; the frame is § 0's), V03. **Items:** Q3 (the zip's name), Q8 (the summary's half), cdS4,
csN11, M5 (b's data), and the brief's § 5 row "a failed summary is dropped silently".
- `IAccessReportBuilder.BuildAsync` (`A/Features/DataRights/IAccessReportBuilder.cs:5`) gains the request (id, type,
  `RequestedOn`) and passes it into `PortfolioExportRequest` (cdS4); the summary's record day is the download's South
  African day.
- `AccessReportBuilder` (`I/DataRights/AccessReportBuilder.cs`): a `TimeProvider` for `GeneratedOn` (`:42`) and the zip's
  name on the South African clock (`:206`, Q3); an `ILogger` in the catch (`:181–185`), logging the request id and the
  exception type, never a name (brief § 5, Q8); a `PortfolioExport` row of kind DataExportSummary (request id, data
  subject, the summary's hash, "portfolio-summary.pdf", the zip's name) when the PDF was made; the JSON's
  `PortfolioExportSection` (`:302`) gains `Kind`.
- `DownloadAccessReportQuery` (`A/Features/DataRights/Queries/DownloadAccessReport.cs:10–51`) now writes a row, so it
  becomes `DownloadAccessReportCommand` under `Commands/` (CLAUDE.md: one command, one handler); its one caller
  (`W/Program.cs:900–920`) and its tests follow.
- **Tests:** `DownloadAccessReportQueryHandlerTests` renamed and extended (the row, the request passed, an Access and an
  Export request each printing its own type), `AccessReportProfileTests`/`AccessReportAuditEntriesTests` kept, a builder
  test that a throwing PDF service is logged and the zip still holds the JSON, the zip's name at 22:30 UTC (already
  tomorrow in South Africa).
- **Done:** D01's request box and facts render from a fixture request; V03's answer from lane C's handler once merged
  (the integrator checks it in the sweep).

### The render sweep (the integrator, after the merge and before lane W)

On merged `t405`: restore `recovery/scenario-t403-post-actA.dump` into a scratch `wombat_scenario_t405_sweep` (never the
5080/5180 apps' databases), let the app's migration run once, then render by § 2's method of the brief (a throwaway test
in the scratchpad) Dr Molefe's portfolio (running form, record day `D`, and completed), Dr Dlamini's summary, Dr du
Plessis's portfolio, certificates #1, #2, #5, #18 and an Active #2 from a fixture. Checks, recorded in
`design/flows/20-pdfs/sweep.md`:
- **Words:** each page's text against `boards-text.md`, brackets aside, by script; every difference is a lane's NEW word
  (contracts § 6) or a defect. The evidence lines still read "updated … UTC" here (the stored text predates the build):
  expected, the replay regenerates them.
- **Determinism:** each document rendered twice: one SHA-256; PyMuPDF reads `/Lang en-ZA` and the title; no page's text
  holds a GUID; every font in each file is one of the four embedded faces.
- **Pages:** PyMuPDF at 110 dpi, colour and greyscale, each set beside its boards: the frame's pt values (Spec-2 § 6),
  the footer on one line at `https://wombat.rcl.co.za`, nothing inside the 43 pt margin, cards and rows whole, the end
  box not alone; page counts against Spec-2 § 6's "as drawn" (11, 9, 5, 1), differences listed, not forced.
- A fault is fixed in the owning lane's file on `t405` by the integrator and named in `build-review.md`.

### Lane W "the runbook" (`t405-w`, after the merge and the sweep)

`execution/knowledge/scenario-paediatrics/`: `act-4-annual-review.md` 4.35, 4.37, 4.39 (4.42 unchanged);
`act-5-graduation.md` 5.9, 5.11, 5.13, 5.14, **5.14a (new)**, 5.23 (5.8, 5.10, 5.12, 5.22 unchanged); `appendix-cross-
cutting.md` A.1.5, A.7.12; `coverage.md`'s PDF rows. From `R3-0-steps`, **completed by `round-3-ask.txt:490–554`** (the
ask's STEPS, which the board abridged), the lanes' reports and the sweep:
- the hits by word over the whole runbook: "Portfolio Export", "Generated by Wombat", "Page n of", "active entrustment
  decisions on record", "Committee Decisions", "Appendix — Audit Trail" (5.11, `act-5-graduation.md:411–434`); "This
  certifies", "Decision #", "Chair signature" (`act-4-annual-review.md:1056–1057, 1070, 1202–1203`;
  `act-5-graduation.md:343`); "REVOKED" (`act-4-annual-review.md:1136, 1145`); "until the record changes"
  (`act-5-graduation.md:359, 369`, 5.9 only); "the same data gives the same bytes (T078)" (`:365`, B1); "Check whether a
  PDF was produced by Wombat" (5.13, A.7.12); "that issued the portfolio" (5.13); "No matching export found"
  (`act-5-graduation.md:507, 513`); "The trainee completed the programme" (`:767`); "portfolio-summary.pdf",
  "data-export-<" (`appendix-cross-cutting.md:197, 201, 209`);
- **csS7's times** by § 6.5's rule; **csS8's 5.14a** whole (Role Anonymous, the credentialing officer of 5.13; Route
  `/portfolio/verify`; Do: in a private window, the SHA-256 of `star-certificate-PAED-010-2-‹8 hex›.pdf`, the file Prof
  Mbatha downloaded at 4.35, which the replay keeps; Expect: above the form and focused, "**Certificate verified.** …",
  the warning "**STAR #2 is no longer in force.** Superseded by STAR #18, issued `D`.", then STAR #2, Dr Molefe's user
  id, First downloaded, Downloaded, File, the IdsNote; never a name); **M5 (a)'s A.1.5** (the verify press, the counts
  as "the replay records", "Mini-CEX #28 is not in it", the request's time); **5.11** whole (§ 3);
- `design/flows/20-pdfs.md` § 8 kept in step (`design/tools/sync_verbatim_steps.py`, then `check_verbatim_steps.py` and
  `check_flow_completeness.py` exit 0); `ScenarioRulesTests` and `ScenarioRunbookTests` green. Words only from the
  lanes' reports, the sweep and the boards; every Actual line is the replay's, never written ahead.

### Reviews and the fix pass

The full pipeline applies (CLAUDE.md § Multi-agent workflows): a migration, a new write on three download paths, the
evidence text the committee stores, and documents a stranger relies on. **Two Sonnet reviews** of merged `t405` (after
lane W), two rounds at most:
- **Code** (§ 0 and lanes A–D): the migration read whole, its Designer and snapshot, its PostgreSQL test,
  `has-pending-model-changes`; no clock inside `R/` (searched); every list through the one comparer; `PdfPalette` the
  only colour source (searched for `Colors.` and `#` literals in `R/`); the fonts embedded with their OFL texts and
  `UseEnvironmentFonts = false`; the render gate; Q22's query; the effective status used by all three readers; the three
  writers after their render, the summary's only when the PDF exists; T310's read gone; the logger logs no name; the
  STAR words in one place; the architecture tests.
- **Pages** (the sweep's renders against the boards, colour and grey, and lane W's Expects against the renders and the
  Steps): every board's words and order, the frame's values, keys, keeping-whole, the end box, the certificate's five
  states, Verify's four answers at 1280 and 390, the NEW words each with what it replaces.

Merged into `design/flows/20-pdfs/build-review.md`; **one fix pass** (one Opus agent), which also appends the NEW words
to `build-contracts.md` § 6 and folds the lanes' departures into DESIGN.md's PDF section. The integrator then adds flow
20 to DESIGN.md's banner, proposes Q4's PDF/UA-1 task (`harness.py task propose`), squashes onto master and records the
six counts.

**Agents: nine beside the integrator** (§ 0, A, B, C, D, W, two Sonnet reviewers, the fix pass), as flow 19. A third
review round only for a new defect of substance; the operator is asked before a fourth.

## 6. Build notes (never drawn; the check's slips and what the code showed)

1. **B1 (cdN13, T078).** A1 prints the record day, so "the same data gives the same bytes" holds per day: two exports
   of the same dates on one day give one file (5.9, 5.10, 5.12 are all on `D`), on two days two files. Lane W rewrites
   5.9's Note (`act-5-graduation.md:365`) "The PDF carries the record's day and no time, so the same data on the same
   day gives the same bytes (T078)." Verify still finds every one: each export is recorded.
2. **B2 (Q21 against A1).** Spec-4 § 11's test "a test renders a completed record on two days and gets one file" was
   written before A1 put the day on page 1, so as written it would fail. Built as: section 3's text is equal on both
   days (Q21's point), and the files differ only in "Record as on".
3. **B3 (the summary's write).** The data-export download becomes a command (lane D). Its route is a GET
   (`W/Program.cs:900`), so a cross-site link could add a row; it records a file Wombat really produced for its owner,
   only inflates Verify's count, and the route still needs the owner's session (`.RequireAuthorization()`, `:920`).
   Accepted; named here.
4. **B4 (keeping whole).** QuestPDF 2026.2.4 has `PreventPageBreak`, `ShowEntire`, `EnsureSpace`, `SkipOnce`, `ShowOnce`,
   `SectionLink`, `BeginPageNumberOfSection` and `DocumentMetadata.Language` (read in the package's XML docs for this
   plan), and no keep-with-next. `ShowEntire` throws on content taller than a page, so every "kept whole" is
   `PreventPageBreak` (moves, then splits), and the trail's end is cdS8's last row.
5. **B5 (regression 1).** Notes drifted without an item (C05 note 1 now says STAR #2 "had nothing superseded it" for the
   Expired illustration). Build the words from Spec-3 § 9 and the sheets; a note is never the rule.
6. **B6 (regression 2).** `PdfPaletteTests` checks every pair of Spec-2 § 8, the 0.75 pt `--border-color` hairline
   (1.30) included, whatever a G board shows.
7. **B7 (regression 3).** Spec-4 § 13's K marks are the canvas's; `.cv-*` never ships. The one `@font-face` that matters
   is M6's, built as § 0's font.
8. **B8 (regression 4).** Spec-2 § 8 reads "within 12 levels of 255"; it means **of each other** (lumas 83, 95, 89; R3-G11
   and check-2). In grey only the words tell the states apart, which is why dsS3 (b) puts the differing word first.
9. **B9 (measurements).** Every pt figure on a board (the footer's width, "677 pt of 702", D05's 6 pt re-split, the
   status box heights) is the canvas's, not rendered by the check. The spike and the sweep measure; where the build
   differs, the build's render is the record and the sweep lists it.
10. **B10 (stored evidence).** The evidence lines are text written at a review's start; the build changes the writer,
    not the rows. On the sweep's database they read the old words; the replay writes new ones.

### 6.5 Times in the runbook (csS7)

A runbook Expect cannot carry a clock time the next replay will not repeat. Each "hh:mm SAST" stays "hh:mm" but names
the move it is the time of ("Ratified `D` at hh:mm SAST, the time of step 4.29's ratification", "last changed `D` hh:mm
SAST, Direct Observation #17's last move"), as 5.13 already does ("the time of Step 5.9's export"); the Note gives the
T403 replay's values (06:06, 07:17, 07:33, 07:39, 08:02, 08:43) as the last replay's; the Actual records this replay's.

## 7. Step 6: the replay of the PDF steps and the baseline

**On the operator's word after the squash (P2 sets its size).** On `wombat_scenario_t405`
(`tools/scenario-replay.ps1 create|publish|start`), the published squash:
- **The steps:** brief § 8's 14 (4.35, 4.37, 4.39, 4.42, 5.8–5.14, 5.22, 5.23, A.1.5) and 5.14a and A.7.12, every
  Expect as lane W wrote it; the files kept (4.35's certificate for 5.14a; 5.9's portfolio for 5.10, 5.12, 5.13; 5.23's;
  A.1.5's zip). The **check's Steps gaps are recorded here, not written ahead**: A.1.5's contents counts ("4 Activities ·
  5, in 3 instruments", "6 Audit trail · 15 moves …" are the round's inference) and that Mini-CEX #28 is absent; 5.11's
  page count and the contents' page numbers (running form, M4: "; ‹n› more by" lines present); every time csS7 named;
  5.14a's First downloaded and Downloaded (4.35's and any later). A difference from the boards that is not a defect is
  an Actual, not a regression.
- **5.11 read whole** by the agent playing it: the title page (running sentence, "Record as on `D`", contents with six
  sections), the running header on every later page, every footer, sections 1–6 in Spec-3 § 9's words (the Present lines
  in T25's order, the ratification times, section 3's running paragraph and "more by" lines, section 5 once with "of
  5"), then the end box.
- **Checks the design adds** (brief § 7): each document at 100% and in greyscale; PyMuPDF's `/Lang` and title; 5.9, 5.10
  and 5.12 one file; no GUID on any page; Verify for all three kinds.
- **Re-capture `design/baseline/pdf/`** by brief § 2's method from the replay's end state (every name in brief § 3 kept;
  the certificate set adds the Active #2 at 4.35 from the replay's own file), compared with the chosen boards in colour
  and grey; `check_baseline_paths.py` at missing 0. Then steps 7 (re-sync the design system: a PDF family) and 8
  (BRIEF § 11 lessons) as the task file says.

## 8. For the operator

- **P1. The spike's Linux half (cross-OS same bytes).** Production renders on Ubuntu (FreeType), development on Windows
  (DirectWrite, `R/QuestPdfRenderer.cs:11–18`). This machine has WSL `Ubuntu-22.04` and Docker Desktop, both stopped;
  whether WSL holds a .NET 10 SDK was not checked. *Recommendation:* § 0 runs the Linux half in Docker's
  `mcr.microsoft.com/dotnet/sdk:10.0` (one image pull), and **if Windows and Linux give different bytes for the same
  data, accept it**: a file is checked against the hashes the host that produced it recorded, so same-bytes is required
  per host (5.10, 5.12), not across hosts; no test pins a golden hash. Say "must match" to make cross-host equality a
  done-when (the spike then hunts its cause, unbounded).
- **P2. Step 6's size.** Brief § 7 asks for a fresh database. The PDF steps are all in acts 4, 5 and A.1, but the story
  is cumulative, and the evidence lines are written at act 4's review starts. *Recommendation:* restore
  `recovery/scenario-t403-post-act3.dump` into `wombat_scenario_t405` and play acts 4, 5 and A.1 (three Opus agents,
  then one Sonnet for the baseline and the colour/grey comparison: **four agents**), recording every date that the
  replay day shifts against act 3's rows as an Actual, not a regression. Say "fresh" for the whole story from act 1 as
  flow 19 did (seven act agents plus one: **eight**).

**The cost, said first** (CLAUDE.md § Multi-agent workflows): the build is nine agents (seven Opus, two Sonnet); step 6
is four more under P2's recommendation, eight under "fresh".

## 9. Not verified for this plan

- QuestPDF's behaviour (rather than its API names): same bytes with embedded faces across processes and hosts,
  `PreventPageBreak` on a table row, `EnsureSpace` inside a table, the SVG mark at 10 pt. The spike's.
- Whether Adobe's static Source Sans 3 TTFs and Source Code Pro's `release` branch are still where Spec-4 § 11 says;
  network access from the § 0 agent.
- Whether WSL's Ubuntu-22.04 has a .NET 10 SDK; whether Docker can pull.
- Every pt measurement on the boards (B9) and the summary's real counts at A.1.5 (M5, step 6).
- That no other test quotes the cover's or the footer's words beyond those § 0 finds by search.
