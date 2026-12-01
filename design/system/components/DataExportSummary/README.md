# DataExportSummary

The data-export summary (`portfolio-summary.pdf`, built by `PortfolioPdfService` with `PortfolioFrameData.IsSummary`
inside `src/Wombat.Infrastructure/DataRights/AccessReportBuilder.cs`; the download
`Wombat.Application/Features/DataRights/Commands/DownloadAccessReport.cs`, `DownloadAccessReportCommand`; its result
`AccessExportResult` in `Features/DataRights/DataRightsDtos.cs`; the request box `TitlePageComponent.RequestSentence`): **the
readable half of an Access or Export download: the whole record, as the portfolio prints it, beside data-export.json.**
Flow 20 (T405, 2026-12-01, `9eb68678`; boards R3-D01 to D05, V03; Q8, cdS4, csN11) redrew it on the portfolio's frame and
made the download a command that records it. Until then the download was a query that recorded
nothing, so Verify could not answer for the summary, and the zip was named on the UTC clock.

## Where it comes from

A Completed Access or Export request's **Download** on My data rights (MyDataRights), a GET to
`/account/data-rights/download/{id}` that runs `DownloadAccessReportCommand`: the requester, or an Administrator, each
authorised before any state is read. The zip is `data-export-‹yyyyMMdd-HHmmss›.zip`, named on the South African clock
("data-export-20261201-123412.zip"), holding `data-export.json` (access report schema v3, whose `kind` values are
`ProducedDocumentKind`'s names) and `portfolio-summary.pdf`. **The summary is recorded** in `PortfolioExports` (kind
DataExportSummary, the request, the zip's name, the data subject, the downloader) only when it was made: a summary that
fails to render is logged by the request id and the exception's type alone, never its message, and the zip holds the
JSON alone. Verify answers "Data-export summary verified." for it (VerifyExport).

## What differs from the portfolio

Everything else is PdfFrame's and PortfolioSections'. The summary:

- has **no period**: "Activities in this file: Every activity on record", the running header's right part "Every activity
  on record", section 4's lead "Every activity on record, by instrument, …", and section 3's periods back to the start of
  the programme;
- calls itself a data export: the eyebrow "PORTFOLIO · DATA EXPORT", the running header "‹name› · Portfolio · data export ·
  ‹institution›", the metadata title "‹name› · Portfolio · data export · ‹institution›", the checking box's "… check that
  Wombat produced this data-export summary, …", the end box "End of the data-export summary" and "This is the data-export
  summary of ‹name›, issued by ‹institution›: every activity on record, and the whole record of STARs, committee decisions
  and Multi-Source Feedback.";
- carries **the request box** on page 1 (a `Box` between the programme sentence and the facts): "Part of Anele
  Dlamini’s data export: the Export request made 2026-12-01 12:33 SAST. It is the data-export summary of the whole record,
  with no period, beside data-export.json in the same download." ("the Access request" for an Access).

## The preview

Pages 1, 7 and 8 of Anele Dlamini's summary as the replay downloaded it (the bytes equal the replay's zip and its
recorded row; `design/baseline/pdf/`, git-ignored; 110 dpi, 256 colours): the title page with the request box and a
running programme, section 5 empty ("No Multi-Source Feedback report has been released about Anele Dlamini.", with no
lead), and the end box. The footer shows the replay's local base URL.

## Contrast

As PdfFrame's.

## Known gaps

- Every summary row's `FileName` is `portfolio-summary.pdf`; the zip that holds it is `ArchiveFileName` (build review
  CR-4, as designed).
- The download is a GET, so a link from elsewhere could add a row; it records a file Wombat really produced for its
  owner's session and only adds to Verify's count (build-plan B3).
