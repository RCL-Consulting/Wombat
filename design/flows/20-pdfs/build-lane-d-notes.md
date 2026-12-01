# T405 lane D: the data-export summary (build notes)

One Opus agent, on `t405-d` (from `t405` at `238dda0a`), 2026-12-01. Plan: `build-plan.md` § 5 "Lane D"; names:
`build-contracts.md`; § 0's results: `build-s0-notes.md`.

## 1. Built

- **The request reaches the summary (cdS4, csN11).** `IAccessReportBuilder.BuildAsync(userId, DataExportRequestRef
  request, ct)`; the download command passes `new DataExportRequestRef(entity.Id, entity.Type, entity.RequestedOn)`, and
  the builder passes it into `PortfolioExportRequest.DataExportRequest`. § 0's `TitlePageComponent.RequestSentence`
  then prints "the Access request" or "the Export request" from the request's own type.
- **One moment per download.** `AccessReportBuilder` reads its `TimeProvider` once: the JSON's `generatedOn` (was
  `DateTime.UtcNow`), the summary's record day (`ProgrammeCalendar.DateOf`, A1), the zip's name, and the moment the
  command records.
- **The zip's name on the South African clock (Q3):** `AccessReportBuilder.ArchiveFileName(utc)`,
  `data-export-yyyyMMdd-HHmmss.zip` at UTC+2 (was UTC). 22:30 UTC on 29 November is `data-export-20261130-003000.zip`.
- **A summary that could not be made is logged (brief § 5, Q8).** The bare `catch` became `catch (Exception) when (not
  OperationCanceledException)` with an `ILogger<AccessReportBuilder>` (optional; `NullLogger` when not given). It logs at
  Error the request id and the exception's full type name, never the exception object or its message (a message can
  carry a name). The zip still holds `data-export.json`. A cancelled download now propagates instead of being swallowed.
- **Recording (Q8).** `AccessExportResult` gains `ProducedOnUtc` and `SummaryContentHash` (null when there is no
  summary), and the constants `SummaryFileName` ("portfolio-summary.pdf") and `JsonFileName`. The command adds one
  `PortfolioExport` row when the summary was made: `Kind = DataExportSummary`, `TraineeUserId` = the requester (the data
  subject), `ExportedByUserId` = whoever downloaded, `ExportedOn` = the build's moment, `ContentHash`, `FileName`
  "portfolio-summary.pdf", `DataRightsRequestId`, `ArchiveFileName` = the zip's name; no filter dates. No summary, no row.
- **Download made a command.** `Queries/DownloadAccessReport.cs` → `Commands/DownloadAccessReport.cs`:
  `DownloadAccessReportCommand`, its validator and handler. Authorisation and state checks are unchanged and run first.
  Its one caller, `W/Program.cs` `/account/data-rights/download/{id}`, follows.
- **The JSON (schema version 3).** `portfolioExports[].kind` ("Portfolio", "StarCertificate", "DataExportSummary"). The
  version moves from 2 to 3 because the list's meaning changed with § 0's writers: it now holds every kind, so a reader
  counting portfolios must read `kind`.

## 2. Boards → code

| Board / item | Code |
|---|---|
| R3-D01 request box ("the ‹Access \| Export› request made ‹date› ‹HH:mm› SAST") | § 0's `TitlePageComponent.RequestSentence`, fed by the request this lane passes |
| R3-D01 facts ("Record as on", "Every activity on record") | § 0's `TitlePageComponent.Facts`; the record day is the download's South African day (this lane) |
| R3-V03 "Request", "Data subject", "Downloaded", "File … in data-export-20261129-084446.zip" | the row this lane writes: `DataRightsRequestId`, `TraineeUserId`, `ExportedOn`, `FileName` + `ArchiveFileName` (lane C reads them) |
| Q3 the zip's name | `AccessReportBuilder.ArchiveFileName` |
| Q8 the summary's half | `DownloadAccessReportCommandHandler`'s row; `AccessExportResult.SummaryContentHash` |
| brief § 5 "a failed summary is dropped silently" | the builder's logged catch |
| M5 (b)'s data | the request box and record day as rendered (the counts are lanes A and B's sections) |

## 3. Tests

- `tests/Wombat.Application.Tests/DataRights/DownloadAccessReportCommandHandlerTests.cs` (renamed from
  `…QueryHandlerTests`, 5 → 10): the five old cases on the command; the request passed with its own type (Access and
  Export, a theory); the row and every field of it; two downloads two rows; no summary no row; a refused caller builds and
  records nothing.
- `tests/Wombat.Infrastructure.Tests/DataRights/DataExportSummaryTests.cs` (new, 9): the zip's name at 06:44:46 UTC
  ("…-084446"); at 22:30 UTC both the name and the record day are tomorrow's; the request reaches the summary whole; a
  throwing summary is logged (Error, request id, exception type, no name, no exception object) and the zip holds the JSON
  alone; a cancelled download is not swallowed; the JSON's `schemaVersion` 3, `generatedOn` and each row's `kind`;
  **R3-D01 rendered through the builder and the real `PortfolioPdfService`** for an Export and an Access request (title
  page in reading order through "Checking this file", the other type's word absent, no GUID on any page, the result's
  hash is the PDF's SHA-256); two downloads at one moment give the same summary bytes (`PdfAssert.SameBytes`).
- Mended for the new signature: `AccessReportProfileTests`, `AccessReportAuditEntriesTests` (kept, now pass
  `PortfolioDataFixture.SummaryRequest`), `PortfolioPdfServiceTests` (two call lines), `ConcurrentPdfRenderingTests`
  (one call line, and see § 5), `AuditEntryOrderPostgresTests` (Integration, one call).

**The rendered D01 against `boards-text.md`**, beyond values (Dlamini seeded with no College, scale or activities):
"Paediatric EPA Curriculum · Paediatrics / Paediatrics" without "(11.1)" (the fixture's curriculum name; the frame prints
`Curriculum.Name`, § 0's); no "EPAs and entrustment scale" fact (no College row, D7); the contents' counts are § 0's
stubs ("none issued", "0 EPAs, as on 2026-11-29", …), lanes A and B's to finish. The request box, the facts present and
the checking box match the board word for word.

## 4. Deviations, and why

- **The row is written by the command, not the builder.** The plan (§ 5) and Spec-4 § 11 name `AccessReportBuilder` as
  the writer; the plan also makes the download a command *because* it writes a row, and asks the handler's tests to
  check "the row" with a stub builder. So the builder returns the summary's hash and the moment, and the handler (through
  `IApplicationDbContext`, CLAUDE.md § Architecture) records it. One writer, one save, in the command.
- **`ExportedByUserId` is the downloader**, who may be an Administrator (`DataRightsAuthorization.DemandExportAccess`);
  `TraineeUserId` is the data subject. V03 prints only the subject and the request, so nothing visible depends on it.
- **The log line carries the type, not the exception.** The plan says "the request id and the exception type, never a
  name"; passing the exception to `ILogger` would print its message and stack, which can carry a name. The cost is no
  stack trace in the log; the type and the request id let an operator reproduce it.
- **Cancellation is no longer swallowed** (a cancelled caller is gone; building their zip anyway was waste).
- **`AccessExportResult` grew** (`ProducedOnUtc`, `SummaryContentHash`, two name constants): the contracts name no
  shape for it; it is lane D's alone.

## 5. Files outside the lane's own

- `tests/Wombat.Infrastructure.Tests/Reporting/ConcurrentPdfRenderingTests.cs`: it asserted the access report's PDF
  **equals** the portfolio's, byte for byte. With the request passed, the summary is the data-export form (its eyebrow and
  request box), so it now asserts the summary's own text ("PORTFOLIO · DATA EXPORT", the name, the EPA) and compares each
  concurrent access report with the access report rendered alone. Minimal mend of a break this lane's change causes
  (contracts § "Across lanes").
- `tests/Wombat.Infrastructure.Tests/Reporting/PortfolioPdfServiceTests.cs`: two `BuildAsync(…)` call lines gain the
  request argument. Lane B may edit this file; the change is line-local.
- No § 0 file, no `app.css`, no migration, no package, no Razor.

## 6. Words no board draws (for contracts § 6)

- The log line (contracts § 6 already lists it): "The data-export summary for data-rights request {RequestId} could not
  be made ({ExceptionType}); the download holds data-export.json alone." Printed in no document.
- The JSON's `kind` values are the enum's names: `Portfolio`, `StarCertificate`, `DataExportSummary`.

## 7. For the reviewers and the integrator

- **V03 (the integrator, in the sweep):** lane C's `VerifyExportQueryHandler` reads this lane's row; check that "File"
  reads "portfolio-summary.pdf, in ‹ArchiveFileName›" and "Downloaded" the South African clock of `ExportedOn`.
- **B3:** the route stays a GET, so a cross-site link can add a row (accepted in the plan, named in the command's remarks).
- **Same bytes across the summary and the portfolio:** none is claimed; the summary differs from a whole-record portfolio
  of the same day by its eyebrow, request box and checking sentence, so the two hash differently and Verify tells them
  apart by kind.
- **Code commit:** `1185545d`.
- **From lanes A and B:** nothing needed; the summary uses the sections as they compose them. The contents' counts on
  D01 are theirs.

## 8. Counts

`dotnet build Wombat.sln -c Release`: 0 warnings, 0 errors. Suites, one at a time, Integration last (the dev PostgreSQL
through user secrets):

| Suite | `t405` after § 0 | `t405-d` |
|---|---|---|
| Domain | 940 | 940 |
| Application | 4917 | 4922 |
| Infrastructure | 1131 | 1140 |
| Architecture | 52 | 52 |
| Web | 5016 | 5016 |
| Integration | 548 | 548 |
