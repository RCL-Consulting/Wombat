# PdfFrame

The PDF frame (`src/Wombat.Infrastructure/Reporting/Document/`: the colours `PdfPalette.cs` with the spacing `PdfSpace`, the
type `PdfType.cs`, the faces `PdfFonts.cs`, the shared parts `PdfParts.cs`, the title page `TitlePageComponent.cs`, the
running header `RunningHeaderComponent.cs`, the footer `PdfFooterComponent.cs`, the certificate's page
`CertificateFrame.cs`, the metadata `PdfMetadata.cs`, the one comparer `ReportOrder.cs`; the one render gate
`Reporting/QuestPdfRenderer.cs`; the frame's data `PortfolioFrameData.cs`, read by `PortfolioPdfService.Frame.cs`):
**the page every Wombat PDF is drawn on, and the parts its sections share.** Flow 20 (T405 with T310, 2026-12-01,
`9eb68678`; the Spec boards R3-0-spec to -spec-4, R3-P01, U01, D01; build-plan § 0, `design/flows/20-pdfs/build-s0-notes.md`;
the render sweep, `sweep.md`) built it. Until then the portfolio opened on a summary page of per-type counts, in Lato,
in colours no token held, with the footer's hash text and no title, language or fixed metadata.

**A PDF is not a page.** None of app.css's classes, tokens or components reach it, and app.css is never edited for a PDF;
QuestPDF draws it in points. The record is here so a design for a PDF starts from what ships. The three documents are
recorded beside it: PortfolioSections (the portfolio's six sections), StarCertificate, DataExportSummary.

## The documents it frames

| Document | Built by | Pages | Recorded as (`ProducedDocumentKind`) |
|---|---|---|---|
| The portfolio | `PortfolioPdfService` and its six section components, from Export portfolio (ExportPortfolio) | A4, the title page, then the sections under the running header | Portfolio (1) |
| The data-export summary | the same service with `IsSummary`, inside an Access or Export download (`AccessReportBuilder`; MyDataRights) | as the portfolio, with every activity on record | DataExportSummary (3) |
| A STAR's certificate | `EntrustmentCertificatePdfService` in `CertificateFrame` (MyAuthorisations, StarRegister) | A4, one page (a long evidence list runs onto a second) | StarCertificate (2) |

## Colour (`PdfPalette`)

Ten of app.css's `:root` tokens, as hex constants; **every colour a PDF draws goes through `PdfPalette`**.
`PdfPaletteTests` holds each equal to its token, each pair below to its contrast in colour and in grey, and fails on a
QuestPDF `Colors.*` or a hex literal anywhere else under `Reporting/`.

| Constant | Token | Value | What it paints |
|---|---|---|---|
| `Text` | `--text-color` | #333333 | body, tables, the footer's address, the key's level labels |
| `Muted` | `--muted-text` | #686F77 | labels, leads, a key's text, the running header, the footer, the eyebrow |
| `Primary` | `--primary-color` | #2C3E50 | the issuer, the name, every h2, the certificate's title, "Wombat" |
| `Success` | `--success-color` | #1A7340 | a certificate's "Active" and its bar |
| `Warning` | `--warning-color` | #9A5400 | "Superseded" and "Expired" and their bar |
| `Danger` | `--danger-color` | #B8322A | "Revoked" and its bar |
| `InputBorder` | `--input-border` | #7B848D | the 0.5 pt row and part rules, the 1 pt edges of a box, a card and the status box |
| `Hairline` | `--border-color` | #DEE2E6 | the running header's and the footer's 0.75 pt rules only |
| `HeaderBand` | `--header-bg` | #F1F3F5 | a table's header row |
| `Surface` | `--surface-color` | #FFFFFF | the sheet |

## Type (`PdfType`, `PdfFonts`)

Size / leading in pt, Source Sans 3 unless named: `Body` 10/14; `Small` 9/12; `SmallMuted`; `Label` 9/12 600; `Footer`
9/11 muted, its address `FooterAddress` in `Text`; `Mono` 9/12 Source Code Pro (the hash commands); `Issuer` 14/18 600
primary; `Eyebrow` 9/12 600 muted, 0.08 em, upper-cased in code ("PORTFOLIO", "PORTFOLIO · DATA EXPORT"); `TitleName`
26/31 700 primary; `ProgrammeLine` 11/15; `ProgrammeSentence` 12/16; `H2` 14/18 700 primary; `H3` 11/14 700; `H4` 10/14
700; `CertTitle` 20/24 700 primary; `CertStar` 10/14 muted; `StatusWord` 14/18 700 and `StatusWordRest` 400 in the
state's colour; `Statement` 11/15; `Wordmark` Fraunces 9/10 600 primary. No italic is embedded. Source Sans 3's digits
are tabular in all three weights, so a right-aligned figure column needs no feature.

**The faces are files beside the application** (W-011), under `Reporting/Fonts/` with their OFL texts:
`SourceSans3-Regular.ttf`, `-Semibold.ttf`, `-Bold.ttf` (Adobe's 3.052R static files, unchanged: the licence reserves
the name "Source", so an instance of the site's variable face could not carry it), `SourceCodePro-Regular.ttf`, and
`Fraunces-SemiBold-opsz9.ttf`, cut from the site's `fraunces-var.woff2` by `design/tools/fraunces_pdf_instance.py`
(wght 600, opsz 9, SOFT 0, WONK 1; a Modified Version under the OFL, `NOTICE-Fraunces-SemiBold-opsz9.txt`).
`PdfFonts.EnsureRegistered()` registers the five once per process by family name and sets
`QuestPDF.Settings.UseEnvironmentFonts = false`: no glyph comes from a host font. A missing face or licence stops
startup naming it; `PdfFontsTests` pins each file's SHA-256. The mark is an embedded copy of `wwwroot/brand/wombat-mark.svg`
(`Reporting/Brand/`). The site's faces (the Fonts group here) are not the PDF's files.

## Space (`PdfSpace`)

3, 6, 12, 18, 24, 36 pt: the `--space-*` scale at 1 rem = 12 pt. Print-only, not tokens: the half steps 1.5 and 4.5 pt,
a box's and a card's padding 9 × 12 pt, the fixed columns 15 (a number), 24 (a contents page), 33 (a STAR), 96 (a field
label), 132 pt (a fact's label). Section 3's EPA column (128 pt) and the trail's columns (27, 54, 54, 46, 80, 96 pt)
are their sections' own constants; `PdfSpace.ColumnWhen` (128) is unused. Margins: the portfolio and the summary 43 pt every side;
the certificate 45 pt top and bottom, 50 pt at the sides.

## The shared parts (`PdfParts`)

- **`SectionHeading`**: the section's anchor (the contents' link and page number), its h2 "n · Heading" and its lead on
  its first page, "‹Heading› (continued)" atop each later page. **A heading never ends a page alone**: the section starts
  with room for its h2, its lead and three body lines, or moves whole. A section with nothing in it still prints its
  heading and its one line.
- **`TableHeaderCell`, `TableCell`**: the header row SemiBold on `HeaderBand` over a 1 pt `Text` rule, repeated on each
  page; body cells 9/12 over a 0.5 pt `InputBorder` rule, 3 / 4.5 pt padding.
- **`KeptRow`**: one table row kept whole (QuestPDF keeps cells, not rows); sections 1, 3 and 6 use it, and the trail's
  last row holds its last four rows and the end box.
- **`KeptWhole`**: moves to the next page when it does not fit, splitting only when taller than a page.
- **`Card`, `CardPart`**: 12 pt apart, a 1 pt `InputBorder` edge, radius 4, padding 9 × 12, kept whole; a part 9 pt
  under the one before, over a 0.5 pt rule. **`Box`**: the same edge and padding (the request box, "Checking this file",
  the end box).
- **`FieldTable`**: the certificate's label column (muted) and 10/14 values, rows 4.5 pt over 0.5 pt rules.
- **`LevelKey`**: "Levels (‹scale›)" 4.5 pt under its table, one row per level printed, highest first, the label
  SemiBold in 15 pt, its description muted; one key per scale a section prints.

## The frame (the preview's pages)

- **The title page** (page 1, no running header): the issuer (the preferred profile's institution; none with no
  programme), 36 pt, the eyebrow, the name (a long word wraps), the programme line "Paediatric EPA Curriculum (11.1) ·
  Paediatrics / Paediatrics", 18 pt, **the programme sentence**, one of: "On 1 December 2026, Lerato Molefe is in training
  year 4 of the programme, which started on 15 January 2023." (running); "Lerato Molefe completed the programme on 1
  December 2026, in training year 4." (completed); "Pieter du Plessis’s programme was ended without being completed on 29
  November 2026, in training year 2." (withdrawn); "No training programme is on record for ‹name›." Then the summary's
  request box (DataExportSummary), the **facts** in a 132 pt muted label column (Record as on, Programme dates "2023-01-15
  to 2026-12-01 · Completed · training year 4", Activities in this file "Encounters from … to …" or "Every activity on
  record", Not limited by the period "STARs, committee decisions and Multi-Source Feedback", EPAs and entrustment scale
  "College of Paediatricians of South Africa (CPSA) · CPSA Paediatric Entrustment Scale v11.1", Issued by), 24 pt,
  **Contents**: number, title and its muted count ("15 in force on 2026-12-01, 1 no longer in force", "2 reviews", "15
  EPAs, as on 2026-12-01", "8, in 5 instruments", "1 campaign, 8 responses", "22 moves on the 8 activities, and who made
  each"; "none issued", "none ratified", "none released", "none"), the page right-aligned, each line a link. Last, **Checking this file**
  at the body's foot, kept whole (it moves whole to page 2 when it cannot fit): "Anyone holding this file can check that
  Wombat produced it, without an account: compute the file’s SHA-256 on your computer and enter it at ‹base URL›/portfolio/verify.
  One changed byte changes the whole hash, and no match is found. A match shows the file is unchanged since Wombat
  produced it; it does not show that anything in it is still current.", the commands in Source Code Pro (certutil and
  Get-FileHash, shasum, sha256sum), "Every copy of this file checks the same way. A later export may be a different file,
  and checks on its own.", and the muted ids line "Wombat’s Verify page names people by their user ids, not by name;
  ‹institution› can say whose they are." (with no institution: "Ask the person who sent you this file whose they are.").
- **The running header** (page 2 on): the name SemiBold in `Text`, " · Portfolio[ · data export] · ‹institution›" muted;
  at the right the period, never wrapping: "Activities 2023-01-15 to 2026-12-01", one end alone, or "Every activity on
  record"; over a 0.75 pt hairline, 12 pt above the body.
- **The footer** (every page, the certificate's too): "Page n of m · Check this file at ‹base URL›/portfolio/verify with
  its SHA-256", 9/11 muted with the address in `Text`, over a 0.75 pt hairline; the mark at 10 × 10 pt and "Wombat" in
  Fraunces at the right. The address is one span: it wraps only after a "/", never inside the host; the words around it wrap
  at spaces. With no `Wombat:BaseUrl` it names
  "Wombat’s Verify portfolio export page (/portfolio/verify)".
- **The sections**, 24 pt apart, in their order, each printed whatever it holds (PortfolioSections).

## Words

Days ISO in every fact, table and line ("2026-12-01"), through `EmailWords.Day`; the programme sentence and section 3's
introduction keep the long form ("1 December 2026", `QuotaText.LongDate`). A time is "HH:mm SAST", never UTC. A person
by name; the typographic apostrophe in every sentence the PDF writes. Counts through `EmailWords.Count`.

## Determinism and metadata

The same data on the same day gives the same bytes: no component reads a clock (the record day is the command's, the
South African day it ran); every list is ordered in memory by `ReportOrder.Text`, ties by id; the metadata is
`PdfMetadata.For`: Author, Creator and Producer "Wombat", `Language` en-ZA, fixed 2000-01-01 dates, and a title
("Lerato Molefe · Portfolio · Kgosi Kgari Teaching Hospital", "… · Portfolio · data export · …", "Lerato Molefe · STAR
#2 · PAED-010 at level 4"). Same bytes per host, not across hosts: Windows and Linux shape text differently, each
stably, and a file checks against the hash its own host recorded. Every render passes one gate (`QuestPdfRenderer`,
T200). No PDF/UA conformance is claimed.

## Recording

Every PDF a person downloads is recorded in `PortfolioExports` by its SHA-256 and its kind, after its render, by the
command (never a builder): the export, a certificate's download (with its STAR), a data-export download (with its
request and zip, only when a summary was made). Verify reads it by hash (VerifyExport).

## The preview

Page 1 of the three portfolios the replay produced (`design/baseline/pdf/`, git-ignored, re-captured at step 6 from the
replay's database and rendered at 110 dpi; `design/flows/20-pdfs/replay-baseline.md`), reduced to 256 colours, so each
is the build's own output: Lerato Molefe's completed and running forms and Pieter du Plessis's withdrawn one, with a
palette strip drawn in the tokens. The footer and the checking box show the replay's local base URL; production prints
`https://wombat.rcl.co.za/portfolio/verify`. The dates are the replay's day, 2026-12-01.

## Contrast

On the sheet: `Text` 12.63:1 (11.36 on `HeaderBand`), `Muted` 5.09, `Primary` 10.98, `Success` 5.88, `Warning` 5.77,
`Danger` 5.95, `InputBorder` 3.80, the hairline 1.30 (a rule, never an edge). In grey the three state colours fall within
12 luma levels of each other (83, 95, 89), so the words carry the state, never the colour alone (`PdfPaletteTests`).

## Known gaps

- Same bytes are per host (P1): a file made on the Windows development box does not hash as the Linux server's would.
- The portfolio's `GroupBy(ActivityType.Name)` merges two types that share a name (build review CR-3, pre-existing, left).
- `.export-note` and the old summary page's words have no PDF use; `.export-note` is still in app.css with no page using
  it (ExportPortfolio).
