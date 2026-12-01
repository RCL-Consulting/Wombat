# T405 § 0: the frame and the shared names (build notes)

One Opus agent, on `t405` (from master `d57e4c00`), 2026-12-01. Plan: `build-plan.md` § 4; names: `build-contracts.md` § 0.
Where this file departs from the contracts it says so (§ 5) and wins (contracts preamble).

## 1. The spike (build-plan § 4.1; Spec-4 § 11)

A throwaway console project in the agent's scratchpad (never committed), QuestPDF 2026.2.4, rendering through a copy of
`QuestPdfRenderer.cs`, the five faces registered with `UseEnvironmentFonts = false`. Its renders that a person should
look at are in `build-s0/` beside this file.

| Check | Result |
|---|---|
| Same bytes, Windows (a 6-page document: `Section`, `SectionLink`, `BeginPageNumberOfSection`, `Language = "en-ZA"`, a header with `SkipOnce`, `Decoration.Before` with `ShowOnce`/`SkipOnce`, the four faces) | **One SHA-256** `22897a19a6e3510ed228b715691404d2b93cbb94f4fc1d2a343f8447bb50fe97` twice in one process and once in each of two further processes. |
| Same bytes, Linux (P1) | Docker `mcr.microsoft.com/dotnet/sdk:10.0` (digest `sha256:8c6edfb2…658d`), the same project: **one SHA-256** `0dd47052ddffaf19c4dd29ad4b6510f64f0fc07cd1c97b5f0cca61092b708e0b` twice in one process and once in each of two processes. **Differs from Windows**, as P1 allowed: same text on every page (PyMuPDF), same page count, 119,891 vs 119,669 bytes (FreeType vs DirectWrite). Same bytes is per host. |
| Metadata | PyMuPDF reads `/Lang (en-ZA)` and the title "Lerato Molefe · Portfolio · Kgosi Kgari Teaching Hospital" (UTF-16BE). |
| Fonts | Every font in the file is one of the five subsets: `SourceSans3-Regular`, `-Semibold`, `-Bold`, `SourceCodePro-Regular`, `Fraunces-9ptSemiBold`. |
| Contents | `SectionLink` gives working links (page targets read by PyMuPDF); `BeginPageNumberOfSection` prints each section's first page. |
| "(continued)" | `Decoration.Before` with `ShowOnce` (heading) and `SkipOnce` ("… (continued)") repeats the heading on every later page; the table header repeats by itself. |
| The status box (Spec-2 § 6) | A 1 pt `InputBorder` edge on three sides and a 2 pt state-colour bar as the left edge, padding 9 / 12 (10 inside the bar), word line 14 / 18, lines 10 / 14 each 3 pt apart, width 495 pt. Measured heights (a `ContinuousSize` page): **Active without Q17's line 53 pt; Active with it 70 pt; Superseded 70 pt; Expired 70 pt; Revoked 87 pt.** The canvas said 51.5 / 65.5 / 79.5 (B9: the canvas's, unrendered); the build's are the record. Lane C: do not draw `Border(1)` all round and the bar inside it, or the grey 1 pt line paints over half of the bar: draw the top, right and bottom borders and the bar as the left edge (`status-*-300.png`). |
| The trail's end box (cdS8) | **The plan's form fails.** `EnsureSpace` on the first cell of the first of the last four rows does not move the row: for 81 trail lengths (30–110 rows) the end box landed alone on a page in 23 of them (e.g. 36 rows: rows 7–36 on page 5, the box alone on page 6). `EnsureSpace` on all three cells of that row: still 23. **What works (0 of 81 alone):** the trail's last row is one cell spanning every column (`ColumnSpan`), kept whole (`PreventPageBreak`), holding a nested table of the trail's last four rows (same column widths, same cell styles) and then the end box. It moves to a fresh page as one block; the outer table's header repeats above it and the section's "(continued)" heading too (`trail-036-p6-110.png`). It is still "one table whose last row is the end box"; lane B builds this form (§ 5, D1). |
| A card taller than a page (cdS9) | Under `PreventPageBreak`: it moves to a fresh page, then splits over the next (page 1 the content before it, pages 2–3 the card; `card-taller-than-a-page-p2-60.png`). Under `ShowEntire` the same card throws `DocumentLayoutException` ("conflicting size constraints"). So every "kept whole" is `PreventPageBreak` (`PdfParts.KeptWhole`). |
| The mark and "Wombat" at 10 pt (dsS4) | Rasterised at 300 dpi in colour and grey: `mark-300.png`, `mark-300-grey.png`. **For the integrator to look at.** Read by this agent: the disc, its gradient and the white ears read in both; the face's fine lines are faint at 10 pt but the disc and the word stay, which dsS4 accepts. |
| Source Sans 3's default digits tabular? (dsS6) | **Yes.** Every digit 0–9 has one advance in each weight (Regular 497, Semibold 513, Bold 528 units); the static TTFs have no `tnum` feature and need none. The contents' right-aligned page column lines up as is. |
| Fraunces's wordmark text layer | **A fault, fixed in the face.** The first instance (fontTools' instancer, WONK 1) kept WONK as an always-on `rvrn` lookup (h m n s & ñ → `.alt` glyphs) that no cmap entry reaches, so the PDF's `/ToUnicode` read "Wombat" as "Wo+bat". The PDF face folds the `rvrn` substitution into the cmap and drops the feature: the same glyphs are drawn and the text reads "Wombat" (`PdfFontsTests.TheWordmark_ReadsBackAsWombat`). |
| Text layer | Every glyph maps to its character (no U+0000, no U+FFFD), Windows and Linux. |

No spike result breaks a design decision; the trail's form (D1) is the mechanism the plan left to the spike ("the spike's
form", build-plan § 5 lane B).

## 2. The fonts (M6, Q5, cdS13)

All under the SIL Open Font License 1.1, GPLv3-compatible to ship; each an `EmbeddedResource` of `Wombat.Infrastructure`
(`Reporting/Fonts/`, logical names `Wombat.Reporting.Fonts.‹file›`) beside its licence. `PdfFontsTests` pins the SHA-256s.

| File | Source | SHA-256 |
|---|---|---|
| `SourceSans3-Regular.ttf` | github.com/adobe-fonts/source-sans release **3.052R** (latest, 2026-12-01), `TTF-source-sans-3.052R.zip`, `TTF/`, unchanged | `4644c81b86ec9caaa76b634889968ed3c4f4f52f054855933acc7c2b21e53b0f` |
| `SourceSans3-Semibold.ttf` | the same zip | `a3f4f8dcf343a8f24dc61951de93f3ba1558b15cd250ba24af8a40e957081b7d` |
| `SourceSans3-Bold.ttf` | the same zip | `9214b9d95e4231c609802815c2646c98174e2102d0d37f88978a7f8e71006e6a` |
| `SourceCodePro-Regular.ttf` | github.com/adobe-fonts/source-code-pro, branch `release` (commit `803b7e23ec97ae58b6232ea76519a76d428ba268`), `TTF/SourceCodePro-Regular.ttf`, unchanged | `74bd80d3e42a08517cd7e1108ba3d86f2da29ac0f3065be95e0357956ab9db37` |
| `Fraunces-SemiBold-opsz9.ttf` | cut from the repo's `src/Wombat.Web/wwwroot/fonts/fraunces-var.woff2` (§ 2.1) | `4700b011456c772a0c400c9192843d58b3161c95119435abc07253b6b0f969c2` |
| `OFL-SourceSans3.txt` | `LICENSE.md` of adobe-fonts/source-sans, branch `release` (commit `87b37a2daaed80fcb8e8ccb0085c4d72ddade12e`), whole: "Copyright 2010-2024 Adobe … Reserved Font Name 'Source'" (the release zip carries no licence; the site's copy at 3.052R says 2010-2022) | |
| `OFL-SourceCodePro.txt` | `LICENSE.md` of adobe-fonts/source-code-pro, branch `release` (`803b7e23…`), whole | |
| `OFL-Fraunces.txt` | a copy of `src/Wombat.Web/wwwroot/fonts/Fraunces-OFL.txt` (the Fraunces project's `OFL.txt`) | |

The mark: `Reporting/Brand/wombat-mark.svg`, a copy of `src/Wombat.Web/wwwroot/brand/wombat-mark.svg`, embedded.

### 2.1 The Fraunces command

```text
python design/tools/fraunces_pdf_instance.py src/Wombat.Web/wwwroot/fonts/fraunces-var.woff2 \
    src/Wombat.Infrastructure/Reporting/Fonts/Fraunces-SemiBold-opsz9.ttf
```

fontTools 4.62.1 (`varLib.instancer.instantiateVariableFont`, wght 600, opsz 9, SOFT 0, WONK 1, `static=True`,
`updateFontNames=True`), the `rvrn` fold (§ 1), saved as plain TrueType. Deterministic: two runs gave the same SHA-256.
Its names are the instancer's (family "Fraunces 9pt SemiBold", typographic family "Fraunces"); Fraunces reserves no
name, so a changed instance may keep it.

**For the operator (W-011).** W-011 accepted OFL fonts as files "served beside the application and never compiled into
it". The plan (§ 4.2) and the contracts (§ 0.1) chose `EmbeddedResource`, so these five are compiled into
`Wombat.Infrastructure.dll`. The OFL permits it ("bundled, embedded, redistributed and/or sold with any software", each
copy with the licence, which travels as an embedded resource too), and the plan states the licences as GPLv3-compatible
to ship; but it is a different arrangement from W-011's. Built as the plan says; if the operator wants W-011's letter,
the change is small: `Content` files copied to the output (as `Activities/Seeds` are) and `PdfFonts` reading them from
`AppContext.BaseDirectory`.

## 3. What § 0 built

- **Domain:** `ProducedDocumentKind`; `PortfolioExport` gains `Kind`, `EntrustmentDecisionId`, `DataRightsRequestId`,
  `ArchiveFileName`; `EntrustmentDecisionStatusRules.EffectiveOn` and `EntrustmentDecision.EffectiveStatusOn`.
- **Application:** `PortfolioExportRequest(…, DateOnly RecordDay, DataExportRequestRef? DataExportRequest = null)`,
  `DataExportRequestRef(Guid Id, DataRightsRequestType Type, DateTime RequestedOnUtc)`;
  `EntrustmentCertificateRequest(int DecisionId, DateOnly Today)`; `StarWording` (`Since`, `Why`, `Superseded(…, atLevel)`,
  `RowLine`), `StarWords` delegating with its signatures unchanged; `ExportPortfolioCommandHandler` takes an optional
  `TimeProvider`, passes `ProgrammeCalendar.DateOf(now)` and records `Kind = Portfolio` at that moment;
  `DownloadEntrustmentCertificateCommandHandler` takes an optional `TimeProvider` and passes `Today` (lane C adds its
  record).
- **Infrastructure:** `Reporting/Document/`: `PdfFonts`, `PdfPalette` and `PdfSpace` (one file, `PdfPalette.cs`),
  `PdfType`, `PdfParts`, `PdfMetadata`, `TitlePageComponent` (with `ContentsEntry`), `RunningHeaderComponent`,
  `PdfFooterComponent`, `CertificateFrame`, `PortfolioFrameData`, `PortfolioPeople`, `PortfolioLevels`
  (`PortfolioLevelScale`, `PortfolioLevelScales`), `ReportOrder`; `Reporting/Sections/*SectionData.cs`;
  `PortfolioData.cs`; `PortfolioPdfService` split into partials (`.Frame`, `.Stars`, `.Committee`, `.Msf`, `.Progress`,
  `.Activities`, `.Audit`), the code moved verbatim but where § 5 says; `CoverPageComponent`, `SummaryPageComponent` and
  `IntegrityFooterComponent` deleted. Each section component exposes `Number`, `Name`, `Heading`, `ContentsTitle`,
  `ContentsCount(data, frame)` (today's count, the lanes' to finish) and `Compose(container, data, frame)`; bodies
  unchanged but where `Colors.*` became `PdfPalette` and the primitives (`SectionHeading`, `TableHeaderCell`,
  `TableCell`, `Card`). Both PDF services take `IOptions<WombatOptions>` (optional, so tests construct them without);
  `PortfolioPdfService` lost its `TimeProvider`. `AccessReportBuilder` takes an optional `TimeProvider` and passes the
  record day (lane D completes it). `DependencyInjection` calls `PdfFonts.EnsureRegistered()` beside the licence line;
  `ComposeDocument`, the certificate's compose and `PdfType`'s static constructor call it too.
- **The certificate** composes its unchanged body into `CertificateFrame` (the portfolio's footer replaces "Decision #";
  its own header moved into the body); title per T21; colours through `PdfPalette` (Expired from grey to `Warning`,
  Spec-2 § 8); italics dropped (dsN1). Lane C rewrites it.
- **The migration** (§ 4), **`boards-text.md`** (`design/tools/extract_boards_text.py`, 64 boards), **DESIGN.md's "PDF
  (flow 20, T405)"**, and the tests (§ 6).

## 4. The migration `20261201064847_T405_ProducedDocumentKind`

Generated by `dotnet ef migrations add` (its own build), read whole, and edited in one place: `Kind`'s `defaultValue: 0`
became `1` (rows recorded before T405 are portfolios). `has-pending-model-changes` exits 0. Its Designer file and the
snapshot are EF's.

```csharp
migrationBuilder.AddColumn<string>(name: "ArchiveFileName", table: "PortfolioExports",
    type: "character varying(200)", maxLength: 200, nullable: true);
migrationBuilder.AddColumn<Guid>(name: "DataRightsRequestId", table: "PortfolioExports", type: "uuid", nullable: true);
migrationBuilder.AddColumn<int>(name: "EntrustmentDecisionId", table: "PortfolioExports", type: "integer", nullable: true);
// Every row recorded before T405 is a portfolio export (ProducedDocumentKind.Portfolio = 1), not 0.
migrationBuilder.AddColumn<int>(name: "Kind", table: "PortfolioExports", type: "integer", nullable: false, defaultValue: 1);
migrationBuilder.CreateIndex(name: "IX_PortfolioExports_ContentHash_Kind", table: "PortfolioExports",
    columns: new[] { "ContentHash", "Kind" });
// Down drops the index and the four columns.
```

`ProducedDocumentKindPostgresTests` (Integration): migrates a schema to `T403_ExpiryNoticeStage`, inserts a row, migrates
on; the row reads Kind 1, the three columns are nullable, the index exists, a certificate's and a summary's rows are
written and read back.

## 5. Departures from the contracts, and why

- **D1, the trail (cdS8).** Not `EnsureSpace` on a row: the last row is a `ColumnSpan` cell, kept whole, holding the last
  four rows as a nested table and then the end box (§ 1). Lane B's.
- **D2, `RegisterFontWithCustomName`, not `RegisterFont(Stream)`.** The static Semibold's legacy family is "Source Sans 3
  Semibold" and the Fraunces instance's "Fraunces 9pt SemiBold"; registering by a custom name makes the three weights one
  family and Fraunces "Fraunces" on every platform's font library, whichever name table it reads.
- **D3, `EpaProgressSectionComponent.Heading(row)` is now `RowHeading(row)`**, so the component's `const string Heading`
  (contracts § 0.4) can exist; its two test calls follow.
- **D4, each component also exposes `const int Number` and `const string ContentsTitle`.** The contents' title is not the
  h2 ("Statements of Awarded Responsibility (STARs)" against "1 · Statements of Awarded Responsibility"), and the number
  is the section's place (T1).
- **D5, `PdfSpace` lives in `PdfPalette.cs`**, and `PdfMetadata` is a § 0 file the contracts did not name (the three
  documents' metadata, T21, Q4). Both under `R/Document/`, so no lane edits them.
- **D6, the activities' order moved out of the shared query.** The shared read (`PortfolioActivityRead`, § 0's) loads
  the activities unordered; section 4's partial orders them in memory (type name by `ReportOrder.Text`, then encounter
  newest first), so lane B can add `ThenBy(Id)` (cdS5) without editing § 0's file. Today's order was the database's
  `OrderBy(ActivityType.Name)`.
- **D7, the frame's College and scale are read by id**, not through `Include`: the in-memory test databases hold no
  College row, and a required navigation's `Include` there drops the profile (every portfolio test went to "No training
  programme"). A missing row leaves the fact out.
- **D8, `SectionHeading` puts a zero-height item before the body.** QuestPDF drops a `Decoration` whose content is an
  empty column, heading and all (measured); every section must print (T19).
- **D9, the summary page went with its counts.** The title page replaces it (contracts § 0.4), so "MSF reports: n",
  "Learner feedback reports: n" and the per-type "N total, M complete" lines are printed nowhere now; the data
  (`ActivitiesSectionData.TypeSummaries`) stays. Three tests that read them were mended to assert the data
  (`PortfolioEpaProgressTests` two, `PortfolioPdfServiceTests` one). If a board needs the counts, lane B prints them.
- **D10, words § 0 printed that no board draws** (contracts § 6): a running programme before its first day, "On ‹long
  date›, ‹name›’s programme has not started; it starts on ‹long date›."; a completed or withdrawn programme with no
  recorded day, "‹name› completed the programme." / "‹name›’s programme was ended without being completed."; the header
  and facts with one end of the period, "Activities from ‹day›" / "Activities up to ‹day›" (X01's note gives the facts'
  "Encounters from …" / "… up to …"). The contents' stub counts ("none issued", "none ratified", "none", "none released")
  are the lanes' to finish.

## 6. Counts

| Suite | Master `d57e4c00` (before) | `t405` at `7803db22` (after § 0) |
|---|---|---|
| Domain | 932 | 940 |
| Application | 4912 | 4917 |
| Infrastructure | 1086 | 1131 |
| Architecture | 52 | 52 |
| Web | 5016 | 5016 |
| Integration | 547 | 548 |

All green, run one at a time, Integration last (the dev PostgreSQL through user secrets); `dotnet build Wombat.sln -c
Release`: 0 warnings, 0 errors. (Master's Application count is 4912, one more than T403's 4911 recorded in the plan.) § 0's new tests:
`EntrustmentDecisionStatusRulesTests` (Domain, 8), `StarWordingTests` and an `ExportPortfolioCommandHandlerTests` case
(Application, 5), `PdfPaletteTests` (21), `PdfFontsTests` (12), `PdfFrameTests` (9), `ReportOrderTests` (3)
(Infrastructure), `ProducedDocumentKindPostgresTests` (Integration, 1). Helpers: `PdfAssert`, `PortfolioDataFixture`.

## 7. What the lanes must know

- **Read the frame, never edit it.** `R/Document/*`, `PortfolioData.cs`, `PortfolioPdfService.cs`,
  `PortfolioPdfService.Frame.cs`, `PdfAssert.cs`, `PortfolioDataFixture.cs` are § 0's. A lane needing a change there
  stops and says so.
- **Every section prints**, whatever it holds; `SectionHeading` prints the h2 even for an empty body, and the empty line
  (T19) is the lane's.
- **The record day** is `frame.RecordDay`; section 3's `AsOf` is lane B's (Q21) and still reads `RecordDay` as "today"
  in `PortfolioPdfService.Progress.cs`.
- **Fonts:** draw only through `PdfType`'s styles (each names its family). A new style must name `PdfFonts.Body`,
  `Mono` or `Display`; italic is not embedded (QuestPDF would fake it from Regular).
- **Lane A** (`PortfolioPdfService.Stars.cs`) still loads Active STARs only; the effective status is
  `decision.EffectiveStatusOn(frame.RecordDay)`. `StarWording.Superseded(id, issuedOn, level)` gives the PDF's line.
  `CommitteeSectionData.AttendeeNames` comes from `PortfolioPeople` (an unnamed id maps to itself).
- **Lane B:** the trail's last-row form is D1's; activities arrive unordered at your partial (D6); the volume fixture can
  start from `PortfolioDataFixture.Activities(...)`.
- **Lane C:** the status box form and heights are § 1's; `CertificateFrame.Compose(document, baseUrl, body)`;
  `PdfMetadata.For(title, subject)`; the certificate service already takes `IOptions<WombatOptions>` and the request
  carries `Today`. `DownloadEntrustmentCertificateCommandHandler` already has its `TimeProvider`.
- **Lane D:** `AccessReportBuilder` already has an optional `TimeProvider` and passes `RecordDay`; pass the request ref.
- **Tests:** `PdfFrameTests.RenderAsync(data)` renders a fixture through the gate; `PdfAssert.SameBytes`, `NoGuid`,
  `FontsAre`, `Lang`, `Title`. The text layer (`PdfTextLayer`) splits a line at each span, so compare words, not spaces;
  for line breaks, the SVG render's text elements carry each line's baseline (as `ALongBaseUrl_…` reads them).

## 8. For the operator

- **P1 settled as recommended:** same bytes per host, measured on both (§ 1); cross-host bytes differ.
- **W-011** against the embedded fonts (§ 2): accept, or say "served files".
- **The mark at 10 pt** (dsS4): `build-s0/mark-300.png` and `-grey.png` for a person's look.
