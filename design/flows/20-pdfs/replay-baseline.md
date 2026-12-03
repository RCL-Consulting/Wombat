# T405 step 6: the PDF baseline re-capture (replay-baseline)

Sonnet baseline agent, 2026-12-01 (D). Method: `design/flows/20-pdfs.md` § 2; the render sweep (`sweep.md`) as precedent.

## 1. How it was made

- **Database:** `recovery/scenario-t405-post-actA.dump` restored into `wombat_scenario_t405_base` (dev PostgreSQL 16);
  dropped at the end (only `wombat_scenario_t405` remains). The replay's own database was not touched.
- **Renderer:** a throwaway xUnit test (`<G>\baseline\BaselineRender.cs`; copied into `tests/Wombat.Infrastructure.Tests`
  only to run through `dotnet test`, then deleted; `git status` clean) on `ApplicationDbContext` over the scratch database.
  `PortfolioPdfService`, `EntrustmentCertificatePdfService` and `AccessReportBuilder` with `Wombat:BaseUrl` =
  `http://localhost:5186` (the replay's), record day `D` = 2026-12-01; the summary's clock pinned to the replay's download
  (10:34:12 UTC, the zip `data-export-20261201-123412.zip`). Molefe's portfolio 2023-01-15 to `D` for her own principal
  and Prof Mbatha's (InstitutionalAdmin, KGK); du Plessis 2025-01-15 to 2026-11-27 for Prof Mbatha.
- **Pages:** PyMuPDF at 110 dpi (colour into `design/baseline/pdf/`, greyscale beside the boards under `<G>\baseline\out\`).
  The boards (`round-3/project/R3-*.dc.html`) were screenshot at the same scale (`.pdf-sheet`, 794 x 1123 CSS px, so
  910 x 1287 px) and set beside the pages. Note: opened from `file://` the boards fall back to a serif face (the faces are
  not loaded there), so glyph shapes were not compared; geometry and words were.
- **Checks on every file:** `/Lang` = `en-ZA`; a title; fonts only SourceSans3 (Regular, Semibold, Bold), SourceCodePro
  (portfolios) and Fraunces-9ptSemiBold, all embedded subsets; no GUID in any page's text; nothing inside the 42 pt margin;
  the footer on one line; no heading, row or end box alone or split at a page foot (read from the pages and the text
  blocks' positions). Each file rendered twice (du Plessis) or twice per principal (Molefe): one SHA-256.

## 2. Files re-captured (design/baseline/pdf/)

**Predates T429:** these hashes were rendered before semester 2 ended on 31 December: a running period's Progress per EPA line printed the December wording, and du Plessis's semester 2 and 2026 year held a target; since T429 they read "‹n› more by 2026-12-31" and "no target (the programme ended part-way through)". The next PDF replay re-captures them.

| File | Pages | SHA-256 (12) | Note |
|---|---|---|---|
| `portfolio-molefe-own.pdf`, `portfolio-molefe-staff.pdf` | 11 | `0610b2a4ee97` | the same bytes for both principals; **equals the replay's 5.23 download** (`portfolio-0610b2a4ee97.pdf`, kept) |
| `portfolio-molefe-running.pdf` (NEW name) | 11 | `63d73e400261` | the replay's 5.9 file, copied from `<G>\keep\` (running programme, which cannot be re-rendered: she has since graduated) |
| `portfolio-duplessis-withdrawn.pdf` | 6 | `bef9a293b13b` | |
| `data-export-dlamini-portfolio-summary.pdf` | 8 | `a60647486b5e` | **equals** the `portfolio-summary.pdf` in the kept zip and the `PortfolioExports` row 10 |
| `star-certificate-molefe-paed001-active.pdf` (#1) | 1 | `fa2077ee10c7` | equals the kept 4.39 / 5.8 / 5.22 file |
| `star-certificate-molefe-paed010-2-active.pdf` (#2, Active, NEW name) | 1 | `1379c4449d50` | 4.35's kept file, as the Active #2 at download |
| `star-certificate-molefe-paed010-superseded.pdf` (#2 now) | 1 | `88f70b5dbc8c` | |
| `star-certificate-molefe-paed010-active.pdf` (#18) | 1 | `1bb8b72d22cc` | |
| `star-certificate-dlamini-paed002-revoked.pdf` (#5) | 1 | `1e57bd555b10` | equals the kept 4.37 file |

Page images: `portfolio-molefe-p1..11.png`, `portfolio-molefe-running-p1..11.png`, `portfolio-duplessis-withdrawn-p1..6.png`
(p6 is new), `data-export-dlamini-portfolio-summary-p1..8.png`, and `star-certificate-*-p1.png` for the five certificates.
Every name § 3 lists is kept; the two new names are the Active #2 and the running portfolio.

Four of the nine files are byte-for-byte what the replay's apps downloaded, so the baseline renderer and the app agree.

## 3. Comparison with the boards (colour and grey)

Per page: a word diff against the board's sheet in `round-3/boards-text.md` and a side-by-side image. Boards used:
P01-P11 (Molefe completed), C01 (#1), C02 (#2 Active), C03 (#2 Superseded), C04 (#5), C06 (#18), D01-D05 (summary), U01-U04
(du Plessis). C05 (Expired) and C07 (longest title) are illustrations with no replay data.

- **Dr Molefe (P01-P11), certificates C01-C04 and C06, summary p1 (D01), du Plessis p1 (U01):** every page matches its
  board's geometry and words. The only differences are listed below as data or known items. Layout per page equals the
  boards: title page with the checking box at its foot, contents page numbers 2, 3, 3, 6, 9, 10, the end box with the last
  four trail rows on p11, the revoked box in red with its words in grey as well as colour.
- **Grey:** the status words (Active, Revoked, Superseded) and the 1 pt header rule carry the state without colour.

### Differences, each classified

| Difference | Where | Class |
|---|---|---|
| Dates `2026-12-01`, "1 December 2026", `11:46` etc. for the boards' `2026-11-29`, `07:33`; the expiry `2026-12-21` for `2026-12-19`; `http://localhost:5186/portfolio/verify` for `https://wombat.rcl.co.za/...` | every page | the replay's day and `Wombat:BaseUrl` (brief header: D is 2026-12-01; acts 1-3 were 11-29, so the stamped rows differ by the date they were made); not a defect |
| du Plessis "ended ... on **29** November 2026" (board 27) | U01, p1 and p2 | data: the runbook's last day is `D-2`, which is 11-29 with D = 12-01 (act 5, line 66); the section 3 targets "as on 27 November" is the export's range end |
| du Plessis **6 pages** against 5 | pages 2-6 vs U02-U04 | known item (sweep § 5): page 5 has 198 pt under the trail's first two rows and its last block needs 211 pt, so the trail's last four rows and the end box go to page 6; the render is not forced |
| Summary's **section 3 starts on page 3** (D02 draws it on p2) | summary p2-p3 | known item (page 2 has about 169 pt left, the heading, lead, header and first row need about 180) |
| Summary **8 pages**, the sweep's **9** | summary | cause: the sweep rendered `scenario-t403-post-actA`, which includes act 6; this database has not played act 6, so Dr Dlamini has **4 activities, not 5** (the Mini-CEX #25 card and its trail rows are absent, 12 moves not 18, the contents' counts "4, in 3 instruments", "12 moves on the 4 activities"), which saves a page. Section 5 now starts on p7 and section 6 on p8 (the sweep: 8 and 8) |
| PAED-006's title "Managing long-term health conditions (LTHCs)" without "in children" | Molefe p4, summary p4, du Plessis p3 (EPA column) | data: act 6 (not played) corrects the title; the database still holds the original |
| Dr Ndlovu's record erased at A.1.12 (curriculum 11.1) | not in any baseline file | noted by the integrator; not a defect |
| "Rates the trainee's overall professional performance." with a straight apostrophe | Molefe p9, p10 | known item: the MSF template's stored prompt is data; the board curls it |
| "end-of- life" (a wrap after a hyphen in the 128 pt EPA column) | Molefe p6 | known (sweep § 4): the text layer's reading, not words |
| "5Supervises", "4Unsupervised", "3bIndirect" joined in the boards' text | certificate boards | the board text's extraction joining label and description; the render prints them apart |
| Evidence "last changed ... SAST" lines (the T26 wording) | certificates | expected; the boards draw the same |
| Boards drawn in a serif face | all, in this harness | the boards' faces do not load from `file://`; the PDFs carry only the embedded faces |

**Defects: none.** Nothing was found that flow 20's build made wrong: no word differs from a board but through the
replay's day, its base URL and its unplayed act 6.

## 4. check_baseline_paths.py

`python -I design/tools/check_baseline_paths.py`: "checked 3440 path mentions in 21 files; missing 0; named but never taken
(BRIEF § 10) 7; bare state names: 3; missing 0."

## 5. For the integrator

- `design/baseline/pdf/` is local and gitignored; nothing under `execution/`, `src/` or `tests/` changed (`git status` clean
  apart from this file).
- `design/flows/20-pdfs.md` § 3 lists the old counts (11 / 5 / 8 pages, "28 page images and 8 PDFs"): now du Plessis has 6
  pages and the directory also holds `portfolio-molefe-running` and `star-certificate-molefe-paed010-2-active`.
- PyMuPDF was already installed in the user site-packages (loaded as in act 4's `pdf.py`); PIL 12.1.1 likewise.

## 6. Re-captured by the 2026-12-03 full replay, act 5 (after T429, T170, T423, T425)

The act's own downloads (`wombat_scenario_r1203`, D = 2026-12-03, PDFs on QuestPDF 2026.9.2), copied over the § 2 names
with their page images re-rendered at 110 dpi. The differences from § 2 are expected: T429 (a running period reads
"‹n› more by 2026-12-31"), T170 (the self-assessment #24: "9, in 6 instruments", "25 moves", a Self-assessment row on
each review), and the larger files of the PDF/UA build.

| File | Pages | SHA-256 (12) | Source |
|---|---|---|---|
| `portfolio-molefe-running.pdf` | 11 | `8d6e355f2c35` | 5.9 = 5.10 = 5.12; contents 2, 3, 3, 6, 10, 10; 325,898 bytes |
| `portfolio-molefe-own.pdf` | 11 | `38538cbaac97` | 5.23 (completed); contents 2, 3, 4, 7, 10, 11; 323,351 bytes |
| `star-certificate-molefe-paed001-active.pdf` (#1) | 1 | `a80fa5987745` | 4.39 = 5.8 = 5.22 |
| `star-certificate-molefe-paed010-2-active.pdf` (#2, Active) | 1 | `cd4f6aea5f65` | 4.35 (kept) |
| `star-certificate-dlamini-paed002-revoked.pdf` (#5) | 1 | `69d68ad9cd87` | 4.37 (kept) |

**Not re-captured (still § 2's, predating T429 and T170):** `portfolio-molefe-staff.pdf`, `portfolio-duplessis-withdrawn.pdf`,
`star-certificate-molefe-paed010-superseded.pdf`, `star-certificate-molefe-paed010-active.pdf` and
`data-export-dlamini-portfolio-summary.pdf`. No act-5 step makes them, and making them on the replay's database would add
export or download rows that the outcome queries and the appendix's checks count; render them with § 1's throwaway test on
a scratch copy of a later dump.

**The other five, re-captured by the appendix (2026-12-03, after A.8).** Downloaded from the app on scratch copies on
:5187 with `Wombat:BaseUrl` set to the replay's `http://localhost:5186` (so the footers match the five above), page images
re-rendered at 110 dpi; each file has /Lang en-ZA, a title, only the embedded Source Sans 3, Source Code Pro (portfolios)
and Fraunces faces, and no GUID. The scratch databases were dropped.

| File | Pages | SHA-256 (12) | Source |
|---|---|---|---|
| `portfolio-molefe-staff.pdf` | 11 | `48d8bd568cf4` | Prof Mbatha's export of Dr Molefe's record, 2023-01-15 to 2026-12-03, on a copy of `post-actA`; 323,390 bytes. Not the own file's bytes any more: act 6 renamed PAED-006 ("... in children"), which pages 2 and 5 print; its page images are still the own file's (`portfolio-molefe-p*.png`) |
| `portfolio-duplessis-withdrawn.pdf` | 6 | `be160bb6b51b` | Prof Mbatha's export of the ended record, 2025-01-15 to 2026-12-01, on a copy of `scenario-r1203-pre-a515` (before A.8 re-admits him: on `post-actA` the export page offers only his new programme); "3, in 2 instruments", "6 moves"; 175,507 bytes |
| `star-certificate-molefe-paed010-superseded.pdf` (#2) | 1 | `faa46ff9cfed` | Entrustment decisions' Download, `post-actA` copy |
| `star-certificate-molefe-paed010-active.pdf` (#18) | 1 | `6829ed80bae8` | the same |
| `data-export-dlamini-portfolio-summary.pdf` | 8 | `b027ca4a34f0` | the appendix's own A.1.5 download (zip `data-export-20261203-180354.zip`); "5, in 3 instruments", "15 moves"; 237,383 bytes |

Every file in this directory is now this replay's.

