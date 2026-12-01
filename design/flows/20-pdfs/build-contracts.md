# T405 build contracts (flow 20, the PDFs)

The names two or more lanes share. § 0 writes them on `t405` before any lane is cut; a lane uses them as written and
never edits a § 0 file. Where § 0 has to depart from a name here, `build-s0-notes.md` says so and wins. Paths: `A/` is
`src/Wombat.Application/`, `D/` is `src/Wombat.Domain/`, `I/` is `src/Wombat.Infrastructure/`, `R/` is `I/Reporting/`,
`W/` is `src/Wombat.Web/`, `T/` is `tests/Wombat.Infrastructure.Tests/`.

## § 0: on `t405` before any lane is cut (one Opus agent)

### § 0.1 Fonts and the mark

- `R/Fonts/SourceSans3-Regular.ttf`, `SourceSans3-Semibold.ttf`, `SourceSans3-Bold.ttf` (Adobe's static release files,
  unchanged), `SourceCodePro-Regular.ttf` (`adobe-fonts/source-code-pro`, branch `release`, `TTF/`, unchanged),
  `Fraunces-SemiBold-opsz9.ttf` (instanced from `W/wwwroot/fonts/fraunces-var.woff2` at wght 600, opsz 9, SOFT 0, WONK 1;
  the command in `build-s0-notes.md`), with `OFL-SourceSans3.txt`, `OFL-SourceCodePro.txt`, `OFL-Fraunces.txt`; all
  `EmbeddedResource` in `Wombat.Infrastructure.csproj`. `R/Brand/wombat-mark.svg` (a copy of `W/wwwroot/brand/
  wombat-mark.svg`), embedded.
- `R/Document/PdfFonts.cs`: `internal static class PdfFonts` with `const string Body = "Source Sans 3"`, `Display =
  "Fraunces"`, `Mono = "Source Code Pro"`, `static void EnsureRegistered()` (idempotent; registers the five files by
  `FontManager.RegisterFont(Stream)`; sets `QuestPDF.Settings.UseEnvironmentFonts = false`), and `static string MarkSvg`.

### § 0.2 The theme and the primitives (`R/Document/`)

- `PdfPalette` (`internal static class`, hex strings, each equal to `W/wwwroot/app.css`'s `:root`, `:48–68`): `Text`
  #333333, `Muted` #686F77, `Primary` #2C3E50, `Success` #1A7340, `Warning` #9A5400, `Danger` #B8322A, `InputBorder`
  #7B848D, `Hairline` #DEE2E6 (`--border-color`; the running header's and footer's 0.75 pt rules only), `HeaderBand`
  #F1F3F5, `Surface` #FFFFFF. Nothing else in `R/` names a colour.
- `PdfType`: one `TextStyle` per row of Spec-2 § 7 (size and leading in pt, weight, colour): `Body` 10/14, `Small` 9/12,
  `SmallMuted`, `Label` 9/12 600, `Footer` 9/11 muted, `FooterAddress` 9/11 text, `Mono` 9/12, `Issuer` 14/18 600 primary,
  `Eyebrow` 9/12 600 muted 0.08 em, `TitleName` 26/31 700 primary, `ProgrammeLine` 11/15, `ProgrammeSentence` 12/16,
  `H2` 14/18 700 primary, `H3` 11/14 700, `H4` 10/14 700, `CertTitle` 20/24 700 primary, `CertStar` 10/14 muted,
  `StatusWord(colour)` 14/18 700 and `StatusWordRest` 400, `Statement` 11/15, `Wordmark` Fraunces 9/10 600 primary.
- `PdfSpace`: 3, 6, 12, 18, 24, 36 pt; the print-only 1.5, 4.5, the box padding 9 × 12; the columns 15, 24, 33, 96, 128,
  132 pt (dsN3).
- `PdfParts` (static methods on `IContainer`): `SectionHeading(name, heading, lead)` (the h2, the lead, "(continued)" by
  `Decoration.Before` with `ShowOnce`/`SkipOnce`, and `Section(name)` for the contents' link); `TableHeaderCell`,
  `TableCell` (3 / 4.5 pt, the 0.5 pt `InputBorder` rule); `KeptWhole` (= `PreventPageBreak`, build-plan B4); `Card`
  (1 pt `InputBorder`, radius 4, padding 9 × 12, 12 pt apart, kept whole) and `CardPart` (above a 0.5 pt rule); `Box`;
  `FieldTable(labelWidth)`; `LevelKey(PortfolioLevelScale)` ("Levels (‹scale›)", one row per level: label SemiBold in
  `Text`, description `Muted`).

### § 0.3 Requests

- `A/Features/Reporting/PortfolioExportDtos.cs`: `PortfolioExportRequest(string TraineeUserId, DateOnly? FromDate,
  DateOnly? ToDate, ClaimsPrincipal Principal, DateOnly RecordDay, DataExportRequestRef? DataExportRequest = null)`;
  `DataExportRequestRef(Guid Id, DataRightsRequestType Type, DateTime RequestedOnUtc)`. `RecordDay` is the South African
  day the command ran (A1). Nothing under `R/` reads a clock.
- `A/Features/EntrustmentDecisions/EntrustmentCertificateDtos.cs`: `EntrustmentCertificateRequest(int DecisionId, DateOnly
  Today)` (the effective status, cdS7).
- Both PDF services take `IOptions<WombatOptions>`; the footer's address is `MailRoutes.Absolute(BaseUrl,
  "/portfolio/verify")` (`A/Common/Email/MailRoutes.cs`), or the T22 fallback when `BaseUrl` is empty.

### § 0.4 The portfolio's data, split by section (who owns each file)

`R/PortfolioData.cs` (§ 0): `PortfolioData(PortfolioFrameData Frame, StarsSectionData Stars, CommitteeSectionData
Committee, PortfolioEpaProgress Progress, ActivitiesSectionData Activities, MsfSectionData Msf, AuditSectionData Audit)`.

| File | Owner | Holds at § 0 (moved verbatim from `R/PortfolioPdfService.cs:139–417`) |
|---|---|---|
| `R/PortfolioPdfService.cs` | § 0 | `GenerateAsync`, `ComposeDocument`, `ComposeContent` (the order 1–6, T1), and the shared activities read (`:168–245`, `:256–276`: the query, schemas, rung labels, pinned workflows, finished states) as `PortfolioActivityRead` |
| `R/PortfolioPdfService.Frame.cs`, `R/Document/PortfolioFrameData.cs` | § 0 | `:145–163`, `:381–393`: trainee, institution, programme, College and default scale, record day, period, the request ref, base URL, the programme's state for the sentence |
| `R/PortfolioPdfService.Stars.cs`, `R/Sections/StarsSectionData.cs` | lane A | `:317–324` |
| `R/PortfolioPdfService.Committee.cs`, `R/Sections/CommitteeSectionData.cs` | lane A | `:286–313` |
| `R/PortfolioPdfService.Msf.cs`, `R/Sections/MsfSectionData.cs` | lane A | `:326–362` |
| `R/PortfolioPdfService.Progress.cs` (with `R/PortfolioEpaProgress.cs`) | lane B | `:446–496` |
| `R/PortfolioPdfService.Activities.cs`, `R/Sections/ActivitiesSectionData.cs` | lane B | `:247–254`, `:278–282` (references, groups, type summaries) |
| `R/PortfolioPdfService.Audit.cs`, `R/Sections/AuditSectionData.cs` | lane B | `:364–379` |

Each section component keeps its file and exposes `const string Name` (the `Section` id), `const string Heading`,
`static string ContentsCount(XSectionData, PortfolioFrameData)` (the contents line's part after the heading; § 0's stub
prints today's count) and `static void Compose(IContainer, XSectionData, PortfolioFrameData)`. Lanes change only their
components' bodies and their data files. `CoverPageComponent.cs`, `SummaryPageComponent.cs` and `IntegrityFooterComponent.cs`
are § 0's (replaced by `R/Document/TitlePageComponent.cs`, `RunningHeaderComponent.cs`, `PdfFooterComponent.cs`,
`CertificateFrame.cs`).

`R/Document/PortfolioPeople.cs` (§ 0): `LoadNamesAsync(db, ids)` → a map of user id to display name; a missing name falls
back to the id (an erased mover's pseudonym, Spec-4 § 12). Lanes A (attendees, ratifiers, releasers, revokers) and B
(movers) both call it; neither writes another name query.

### § 0.5 STAR words and the effective status

- `D/EntrustmentDecisions/EntrustmentDecisionStatusRules.cs`: `static EntrustmentDecisionStatus EffectiveOn(status,
  DateOnly? expiresOn, DateOnly today)`: Active with `expiresOn < today` is Expired (the rule `MarkExpired` applies,
  `D/EntrustmentDecisions/EntrustmentDecision.cs:146–165`); and `EntrustmentDecision.EffectiveStatusOn(DateOnly today)`.
  Lane A's section 1, lane C's certificate and Verify call it; nothing else re-derives it.
- `A/Features/EntrustmentDecisions/StarWording.cs` (moved from `W/Components/Shared/StarWords.cs:52–105`, taking
  primitives): `Since(status, DateTime? revokedOnUtc, DateOnly? expiresOn)`, `Why(status, string? revokedByName, string?
  reason, DateOnly? expiresOn)`, `Superseded(int successorId, DateOnly? successorIssuedOn, string? atLevel = null)` ("…,
  at level ‹l›." only when `atLevel` is given: the PDF's, cdS10), `RowLine(...)`. `StarWords` keeps its signatures and
  delegates; its tests stay green unchanged.

### § 0.6 Levels and order

- `R/Document/PortfolioLevels.cs`: `LoadAsync(db, IEnumerable<int> scaleIds, int? subSpecialityId)` →
  `PortfolioLevelScales` (each `PortfolioLevelScale(int Id, string Name, IReadOnlyList<(string Label, string?
  Description)> Levels)` in the scale's order, and `Default`, the sub-speciality's `DefaultEntrustmentScaleId`,
  `D/Institutions/SubSpeciality.cs:24–27`). Q23: one key per scale a section prints.
- `R/Document/ReportOrder.cs`: `ReportOrder.Text`, an `IComparer<string>` (`StringComparer.OrdinalIgnoreCase`, then
  `Ordinal`). Every list in `R/` is ordered in memory with it, ties broken by id (cdS5); never the database's or the
  culture's collation.
- Days and times: `EmailWords.Day`, `EmailWords.Time`, `EmailWords.DayAtTime` (`A/Common/Email/EmailWords.cs:18, 21–22,
  28`); a long date in a sentence: `QuotaText.LongDate` (`A/Features/Curricula/Quota/QuotaProgress.cs:214`). No third
  helper (cdN14).

### § 0.7 Recording (the build's one migration)

- `D/Reporting/ProducedDocumentKind.cs`: `Portfolio = 1, StarCertificate = 2, DataExportSummary = 3`.
- `D/Reporting/PortfolioExport.cs` gains `Kind` (default Portfolio), `int? EntrustmentDecisionId`, `Guid?
  DataRightsRequestId`, `string? ArchiveFileName`; the configuration (`I/Persistence/Configurations/
  PortfolioExportConfiguration.cs`) maps them (`ArchiveFileName` max 200) and adds the index `(ContentHash, Kind)`.
- Migration `T405_ProducedDocumentKind` with its Designer file and the snapshot, generated by `dotnet ef` (never
  `--no-build`) and read; its PostgreSQL test through `MigrateAsync`.
- Writers: `ExportPortfolioCommandHandler` (Portfolio; § 0 sets `Kind` explicitly), lane C's certificate download, lane
  D's summary. The reader: lane C's `VerifyExportQueryHandler`.

### § 0.8 Tests and helpers § 0 adds

- `T/Reporting/PdfAssert.cs`: `SameBytes(Func<Task<byte[]>> render)` (two renders, one SHA-256), `NoGuid(pages)`,
  `FontsAre(pdf, PdfFonts …)`, `Lang(pdf)`, `Title(pdf)`; `T/Reporting/PortfolioDataFixture.cs`: a minimal
  `PortfolioData` (Dr Molefe's frame, record day 2026-11-29, empty sections) that lane tests extend with `with`.
- `PdfPaletteTests` (each constant equals its app.css token; every pair of Spec-2 § 8 at its ratio, colour and grey),
  `PdfFontsTests` (every glyph from the four embedded faces; no Lato; `UseEnvironmentFonts` false), `PdfFrameTests`
  (the title page's parts in order; no running header on page 1 and one on page 2; the footer's words with a base URL,
  with an empty one, and a long one broken only before "Check" or after a "/"; Title and `/Lang en-ZA`; same bytes),
  `EntrustmentDecisionStatusRulesTests` (Domain), `ReportOrderTests`, the migration's PostgreSQL test.

## Across lanes

- **Merge order** A, B, C, D. Lanes A and B touch disjoint partial files and components; C and D share no file. A compile
  break your change causes in another lane's test is yours to mend, minimally, and named in your report.
- **What crosses:** only § 0's names. Lane A and lane C both print STAR words (`StarWording`) and both read the effective
  status; lanes A and B both print level keys (`PortfolioLevels`, `PdfParts.LevelKey`) and names (`PortfolioPeople`); lane
  C's Verify reads the rows lane D writes (kind DataExportSummary, `DataRightsRequestId`, `ArchiveFileName`): lane C
  tests them with rows it seeds, and the integrator checks R3-V03 on the merged branch.
- **No lane** edits `app.css`, `R/QuestPdfRenderer.cs`, `R/Document/*`, `R/PortfolioData.cs`, `R/PortfolioPdfService.cs`,
  `R/PortfolioPdfService.Frame.cs`, `PortfolioExport` or its configuration, the migration, `StarWording.cs`,
  `EntrustmentDecisionStatusRules.cs`, `PdfAssert.cs`, `PortfolioDataFixture.cs`, or DESIGN.md. A lane that needs a change
  to one stops and says so.

## § 6: words on no board, and NEW words beside what they replace

Empty at § 0 but for these, which § 0 writes:
- The eyebrow is "PORTFOLIO" or "PORTFOLIO · DATA EXPORT", upper-cased in code from Spec-3 § 9's "Portfolio" and
  "Portfolio · data export" (dsS6).
- A failed summary's log line (lane D): a message template naming the request id and the exception's type; it prints in no
  document.

Lanes append each word they ship that no board draws, with what it replaces; the fix pass merges them here.

Merged by the fix pass (2026-12-01) from `build-lane-{a,b,c,d,w}-notes.md` § 4–6, `sweep.md` § 4 and the fix pass's own.
"—" in Replaces means the case printed nothing, or nothing distinct, before.

**§ 0 (the frame; `build-s0-notes.md` § 5 D10):** a running programme before its first day, "On ‹long date›, ‹name›’s
programme has not started; it starts on ‹long date›."; a completed or withdrawn programme with no recorded day,
"‹name› completed the programme." / "‹name›’s programme was ended without being completed."; the header and facts with
one end of the period, "Activities from ‹day›" / "Activities up to ‹day›" (and the facts' "Encounters from …" / "… up
to …", X01's note). None replaces a word: the title page is new.

**Lane A (the portfolio's sections 1, 2, 5; the frame):**

| Words | When | Replaces |
|---|---|---|
| "In force on ‹day› (0)", no table under it | STARs on record, none in force | — |
| Contents "0 in force on ‹day›, ‹n› no longer in force" | the same | — |
| "Issued ‹date› at review #n." (no expiry clause) | a superseded STAR with no expiry, or whose successor was issued after its last day | — |
| "Superseded." and Since "—" | a superseded STAR whose successor is not on record (a data fault) | — |
| "Learner feedback" (muted, under the campaign's heading) | a learner-feedback campaign | the built kind line, printed for every campaign |
| "Teaching contexts" ‹n› | a learner-feedback campaign | "Teaching contexts that responded: ‹n›" |
| Section 5's h2 "Learner Feedback" / "Multi-Source and Learner Feedback" | learner feedback only / both (built, T164) | — |
| "Released ‹moment›" / "Ratified ‹moment›" with no "by" | no releaser or ratifier on record | — |
| The Closed fact left out | a campaign with no close moment | — |

**Lane B (sections 3, 4, 6; the end box):**

| Words | When | Replaces |
|---|---|---|
| "No activity is in this file, so no move is listed." | section 6 with no move | an empty table |
| "End of the data-export summary"; "This is the data-export summary of ‹name›, issued by ‹institution›: every activity on record, and the whole record of STARs, committee decisions and Multi-Source Feedback. This file has ‹n› pages." | the summary's end box (D01–D05 draw no last page) | — |
| "… the activities with encounters from ‹day›" / "… up to ‹day›" / "… every activity on record" | the end box with one end of the period, or none | — |
| no ", issued by ‹institution›" | the end box with no programme (X02's case) | — |
| "Every activity with an encounter from ‹day›, …" / "… up to ‹day›, …"; "Every activity on record, …" | section 4's lead with one end of the period, or none | — |
| "#n · ‹state› · encounter ‹date› · the campaign’s report is in section 5, page ‹p›" (no "evidence for") | an evidence record with no EPA | — |

**Lane C (the certificate; Verify):**

| Words | When | Replaces |
|---|---|---|
| "Superseded by a later STAR." | a superseded STAR whose successor is not held | — |
| "Revoked by ‹name›." / "Revoked." | a revoked STAR with no recorded moment | — |
| "… at level ‹l› from ‹date›, with no expiry. It was superseded and …" | a superseded STAR with no expiry | — |
| "… from ‹date› until ‹date›, its last day; it was revoked on ‹date› and …" | a revoked STAR with an expiry | — |
| "Chair · ‹name›" (field row) | a STAR whose review records no ratification | "Ratified" |
| "Learner feedback · Released · ‹n› responses from ‹k› teaching contexts · …" | a learner-feedback campaign's evidence line | "Learner feedback. State: Released; responses …" |
| "declared but not recorded: A and B"; "names no EPA, so it recorded no evidence"; "1 response"; "about no EPA"; "unrated" | evidence lines | the sentence forms ("Declared but not recorded: …." etc.) |
| Verify: "Downloaded · Once" | a certificate downloaded once | — |
| Verify: "First downloaded" + "Downloaded · ‹n› times, the last on …" | a summary downloaded more than once | — |
| Verify: no status sentence and no STAR row | a certificate whose STAR is no longer held | — |

**Lane D (the data-export summary):** the log line above, "The data-export summary for data-rights request {RequestId}
could not be made ({ExceptionType}); the download holds data-export.json alone." (no document prints it); and the JSON's
`kind` values, the enum's names `Portfolio`, `StarCertificate`, `DataExportSummary` (they replace nothing: new in
schema v3).

**Lane W (the runbook):** none; its step wording is the runbook's description, not product text.

**The render sweep (`sweep.md` § 4):** no new word. Two removals: section 5's lead is left out when no report is released
(R3-D05, U04 draw the line alone; it was printed with nothing under it); and the stored MSF prompt's straight apostrophe
stays (data, not a word the build writes).

**The fix pass:**

| Words | When | Replaces |
|---|---|---|
| "Expired." (Verify's status "why", and wherever `StarWording.Why` prints: My authorisations, the register, the portfolio's "What happened", the certificate's status lines) | an Expired STAR with no expiry date held (CR-1; `MarkExpired` never makes one) | "" (an empty why) |
