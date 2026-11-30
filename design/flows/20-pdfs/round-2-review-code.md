# Flow 20 round 2: code feasibility and data truth

Reviewed 2026-11-30 against `wombat_scenario_t403` (read-only; local Postgres 16, nothing written), the baseline PDFs' text in
`design/baseline/pdf/` (PyMuPDF), the code under `src/Wombat.Infrastructure/Reporting/`, `EntrustmentCertificatePdfService`,
`AccessReportBuilder`, `VerifyExport` and QuestPDF 2026.2.4. Inputs: the ask, the brief, round 1's assessment and the 58 boards
(text extracted from every `.dc.html`, sheet and notes). Severity: M must (wrong value, unbuildable or untrue claim), S should,
N nit, Q a question for the operator with a recommendation.

**Result: 1 M, 14 S, 14 N, 3 Q.** Every value printed on the boards that comes from the record is right. The one must is a claim about
the code and the layout, not a number.

## What holds (checked)

- **People, ids, moments.** Every name, STAR number, level label, review number, SAST time (stored UTC + 2 h) and id on P, D, U, M, X, C,
  V and the Steps board matches the database or the baseline text: the 18 STARs (statuses, levels, issue days, expiry 2026-12-19, #2
  superseded by #18, #5 revoked 07:39:10 by Refilwe Mokoena, reasons and rationales as stored); reviews #1 to #4 and #7 (periods,
  ratified 07:33, 07:35, 07:35, 07:36, 08:02 by Thandi Zulu; present lists with chair first, external last); review #4's appeal
  (lodged 07:43:26 by Nomsa Mahlangu, resolved 07:43:57 by Thandi Zulu, Remitted, decision #6 replacing #4, the review Final = "Closed";
  31 seconds Under appeal); the 22, 18 and 6 audit moves with their movers and the `(moment, id)` order of #22/#23 (ids 60, 62, 61,
  63); the MSF campaign (window 2026-11-29 to 2026-12-13, closed 07:16, released 07:17, `ReviewedByUserId` Pieter Smit, 8 responses =
  3 + 3 + 1 + 1, two groups withheld); `PortfolioExports` 1 to 3 (hash 38b005f2…, 08:05) and 4 (b4e542f1…, 08:10); Dr Dlamini's request
  `01a2260b-…` (Type Export, 08:43:58, completed 08:44:26) and user ids.
- **Counts.** 15 in force + 1 not (Molefe), 1 + 1 (Dlamini), none (du Plessis); 8 activities in 5 instruments, 6 in 3, 3 in 2 (du Plessis's
  filter 2025-01-15 to 2026-11-27 leaves out #7, #8, #10, #24); X01's 6 activities in 5 instruments and 16 moves; 15 / 16 / 15 EPAs
  (Molefe's and du Plessis's ended lists hold 15 items, no KGK-001; Dlamini's live curriculum 16); training years 4, 3, 2.
- **Evidence lines** (C01 to C07): label, state, EPA, rating, encounter and "last changed" match `EntrustmentEvidenceLinks.SourceRecordedOn`
  (= the activity's `UpdatedOn` at review start) on the SAST clock; STAR #4 and #5 share #1 and #19; #17 is the campaign line.
- **Page arithmetic.** P: 11 pages, contents 2, 3, 3, 6, 9, 10 agree with P02 to P11 and the footers; D: 9 pages (2, 2, 2, 5, 8, 8); U: 5
  pages (2, 2, 2, 4, 5, 5). X04's "about 34 rows" holds (about 703 pt body ÷ 18.75 pt per row). G01 to G10 are text-identical to the
  boards they copy (only the marker numbers differ).
- **Colours.** All 11 contrast pairs recomputed (WCAG luminance and luma grey): every figure on Spec 2 is exact. `app.css` tokens
  match; `--space-*` 0.25 to 3 rem = 3 to 36 pt at 12 pt. `f20r2.css`: no size under 8 pt, no hex outside tokens.
- **Words claimed "built"** that are: Closed (`CommitteeDecisionWording.StateLabel`), `Replaces`, the category labels, `PresentLine`,
  "Dismissed: the decision stands", "(no longer in use)" (`EpaOptionLabel.NoLongerInUse`), ISO "more by" (`QuotaText.Iso`, the page's
  `ProgressWords.cs:85`), the withheld line, Verify's labels (First generated, Exported, Trainee, First exported by, Filter, File).
- **QuestPDF 2026.2.4 spike** (scratchpad `spike\`, not in the repo; default fonts): `DocumentMetadata.Language` exists and writes
  `/Lang (en-ZA)`; the PDF is untagged (no `StructTreeRoot`); `Header().SkipOnce()` draws nothing and takes no space on page 1; `Section` +
  `PageNumberOfLocation`/`BeginPageNumberOfSection` print a later page's number on page 1 correctly; two renders give the same SHA-256;
  table rows with `ShowEntire` on every cell stay whole (40 lines = 4 rows of 10 on each page); `PreventPageBreak` on a card taller than a
  page moves it to a new page and then splits it, no exception; `Decoration.Before` repeats on each page and
  `ShowOnce`/`SkipOnce` give "CARD HEADING" then "CARD HEADING (continued)". There is no keep-with-next element (the type list holds
  EnsureSpace, PreventPageBreak, ShowEntire, ShowOnce, SkipOnce, ShowIf, StopPaging, none of them keeps a row with what follows).
- **Notes the ask requires and the boards carry:** the NOTE after T27 (no appeal on a certificate) holds: `ResolveAppeal.cs` names no
  entrustment type.

## Must

| # | Board(s) | Finding | Evidence | Fix |
|---|---|---|---|---|
| M1 | Spec 2 "Page counts as drawn" (last line); R2-P01 note 1 | "The 5.9 to 5.12 file has the same 11 pages: only page 1's programme sentence and facts row differ" is untrue, and R2-P04's own note contradicts it ("the paragraph above the table read as the running programme's"). While the programme runs, section 3 differs in its paragraph (`EpaProgressSectionComponent.Introduction`, `:77`: the `_ =>` arm, "Targets as on the trainee's progress page on …", no end-rule sentences) and in every unmet current-period line, which gains "; n more by <day>" (`Standing`, `:222-243`, taken when `Programme.IsActive`); D03 draws exactly those lines. Line lengths and so page breaks can move, and the contents numbers with them. The completion at 08:07:29 (`CompleteTraineeProfileCommand`) falls between 5.9 to 5.12 (08:05) and 5.23 (08:10). | Say: the running file's page 1 and section 3 differ, its page count and contents numbers are its own, and the build renders it from the running state. Do not give 5.11's Expect a page count. |

## Should

| # | Board(s) / task | Finding | Fix (files and lines) |
|---|---|---|---|
| S1 | M3, T23, T25 | **The trace premise is wrong.** The ask and round 1 say 5.9 to 5.12's file differs from today's render "though none of Dr Molefe's data changed". But the programme's completion is data the PDF prints (paragraph, "so far" lines, facts), and it changed at 08:07:29, after the three exports at 08:05. 38b005f2… is the running form, cf3faf0c… the completed form: they must differ. No Reporting or Quota change since 2026-10-27 (`git log`), so a release is not the cause either. The pair to trace is b4e542f1… (5.23, completed, 08:10) against cf3faf0c… (same state, pinned 10:00 SAST). Remaining candidates there: tied order. Reviews #1 and #7 tie on `ScheduledOn` (`PortfolioPdfService.cs:294`); activities #22 and #23 tie on type and `ObservedOn` (`:194-196`), and their moves share a microsecond (ids 60, 62). Postgres returns ties in plan order. | T23's first branch is then already true for 38b005f2 to cf3faf0c ("the record changed"), so flow 13's sentence "until the record changes" was not shown false by that pair. Re-aim T23's trace at b4e542f1 vs cf3faf0c; T25's total order (S7) is the likely fix. |
| S2 | P03, D03, U02; T11, T24 | **The render day is printed and steers wording.** `Introduction` prints `progress.Today` in "A period that has not ended by 29 November 2026" (`EpaProgressSectionComponent.cs:119`) and `Standing`/`HasClosedBy(today)` flips "so far" to "met/short" once a period closes (`:226`). A completed record's bytes therefore change on the day a period closes (31 December 2026 for semester 2) and on any day the paragraph's date moves. Not a falsehood on the boards, but "same bytes" (T078) and S18's deliberate "so far" hold only on the render day. | Q1. Either way, list it beside M3's candidates, and add the test "completed record rendered on two days". |
| S3 | R2-P03/D02 lead, M01, X05; T9 | **"Final" is not "closed after an appeal".** The query `State == Ratified or Final` (`PortfolioPdfService.cs:293`, T280 adds UnderAppeal) also returns formative check-ins: `CommitteeReview.Close` sets `State = Final`, `RatifiedOn` and `RatifiedByUserId` (`CommitteeReview.cs:506-520`), so the card would say "Ratified … by … (chair)" for something never ratified, under a lead that says otherwise. None exists in the scenario (all five reviews `IsFormative = false`). | Q2; build: `!IsFormative && (Ratified or UnderAppeal or (Final and Appeals.Any()))`. |
| S4 | D01, V03; Q8, T20 | **"the Export request made …" is wrong for an Access request.** `DownloadAccessReportQueryHandler` serves `Access` and `Export` requests alike (`DownloadAccessReport.cs:~40-50`); the summary box must name the request's own type ("Access request" or "Export request"). The type is on the entity the handler already holds. | Pass the request (id, type, `RequestedOn`) through `IAccessReportBuilder.BuildAsync(userId)` (`IAccessReportBuilder.cs`, `DownloadAccessReport.cs:50`, `AccessReportBuilder.cs:~160-175`) into `PortfolioExportRequest`/`PortfolioData`. |
| S5 | Spec 3 § 9 and 11; T12, T25 | **Lists are ordered by the database or the culture, not totally.** `OrderBy(ActivityType.Name)` runs in Postgres (`PortfolioPdfService.cs:194`; collation-dependent: "Direct Observation" sorts before "DOPS" under en_US, after under C), the contents' `TypeSummaries` sort in memory with the default comparer (`:280`), the section in memory again (`ActivitiesSectionComponent.cs:43`): three orderings that can disagree between Windows, the Ubuntu box and a `C` cluster. STARs `OrderBy(Epa.Code)` (`:323`) and the progress rows (`TraineeQuotaProgress.cs:361`) are DB-ordered too. Activities have no id tie-break; `AuditEntry` (`:525`) has no move id to break the audit's ties on. | Order in memory with one explicit comparer (`StringComparer.OrdinalIgnoreCase`, then Ordinal); add `ThenBy(Id)` on activities, `ThenByDescending(RatifiedOn)` then `ThenByDescending(Id)` on reviews, the transition `Id` on `AuditEntry` and `ThenBy(Id)` on the trail. Put "ties by id" in the Spec's T25 row. |
| S6 | P01/D01/U01 facts, every key; Q6, T6 | **"The scale" is not one thing.** A curriculum has no scale: each item pins `ScaleId` (null falls back to `SubSpeciality.DefaultEntrustmentScaleId`), and a STAR's level belongs to its own scale. "EPAs and entrustment scale  … · CPSA Paediatric Entrustment Scale v11.1" and "Levels (CPSA Paediatric Entrustment Scale v11.1)" hold only when every printed level shares it. The scenario does (items all `ScaleId` 2); a local item on another scale breaks both, and "3b" on one scale is not "3b" on another. DATA's "Curriculum → College" is also a three-step chain (`SubSpeciality → Speciality.CollegeId`). `TraineeCurriculumProgressDto` and `EntrustmentRungLookup` carry labels only: the keys need level descriptions by (scale, label), a new read. | Q3. Build: one key per scale the table's levels belong to, titled by that scale; the facts row names the sub-speciality's default scale. |
| S7 | R2-V01, V02, C01 to C07, P02; Q11, M2 | **"in force today" is wrong for an Active STAR past its expiry that the expiry job has not swept.** `MarkExpired` runs from a job and refuses before the day after `ExpiresOn` (`EntrustmentDecision.cs:146-165`); until it runs the row is `Active` with `ExpiresOn` in the past. Verify would answer "STAR #2 is in force today", the portfolio would count it in "In force (n)", the contents count with it. The certificate's "as issued" wording is safe. | Compute the effective status at read: `Active and ExpiresOn < ProgrammeCalendar.DateOf(now)` is Expired, in Verify, the portfolio queries (`PortfolioPdfService.cs:322`) and the contents counts. |
| S8 | P11, U04, Spec 3 § 11 "ShowEntire on the end box with the trail's last rows" | **Not buildable as worded.** There is no keep-with-next in QuestPDF (spike), so `ShowEntire` on the box alone leaves the box alone on a page, which T15 forbids. | Build the trail as one table whose last row is the box (`ColumnSpan` all), with `EnsureSpace(height of the last four rows + box)` on the first of the last four rows: the header repeats by itself and "(continued)" comes from a `Decoration.Before` with `ShowOnce`/`SkipOnce` (both verified). Add this case to the S11 spike; it is the one the Spec lists no code for. |
| S9 | Spec 3 § 12, X08, X09 | The Spec's "A card taller than a page … (R2-X08's notes)" cites a note neither X08 nor X09 carries, and the ask required both boards to name PreventPageBreak and the over-tall card. The behaviour is real and verified (moves to a fresh page, then splits; the repeated heading is `Decoration.Before` + `ShowOnce`/`SkipOnce`). | Add one note line on X09 saying so. |
| S10 | T7, T17; Spec 3 § 11 | The words for "Superseded by STAR #18, issued …", "Revoked by …: …", "Its expiry date, …, passed." and "Since" live in `Wombat.Web/Components/Shared/StarWords.cs` (`Since`, `Why`, `RowLine`, `:50-105`). Infrastructure cannot reference Web (architecture tests). | Move them to `Wombat.Application` (as `CommitteeDecisionWording` is) and have `StarWords` call them; the PDF adds ", at level 5". |
| S11 | T12 | **"Nothing recorded yet: the activity is ‹state›." is wrong for a finished activity.** `RenderDataFromSchema` prints every section title even when empty (`ActivitiesSectionComponent.cs:162`): an optional section left blank on a Completed activity would read "Nothing recorded yet: the activity is Completed." And the heading "#16 · Completed · encounter 2026-11-24" drops `EncounterDate.Label`'s "not recorded (created …)" for an undated activity (T161, D28; today's `EncounterDateText`, `:127`). | "Nothing recorded yet: the activity is ‹state›." only when the state is not a finished state of the pinned workflow (`ActivityCompletion.FinishedStates`, already computed at `PortfolioPdfService.cs:~268`); else "Nothing recorded." Use `EncounterDate.Label` in the heading. |
| S12 | T26, T13 | **Evidence wording and the MSF report's releaser.** (a) `StartCommitteeReview.cs:334-352` writes `CommitteeEvidence.Summary`, also shown on the review page and in `CommitteeDecisionDtos`; changing it changes those too (and today's UTC "updated … UTC"). The certificate prints `link.Summary` verbatim (`EntrustmentCertificatePdfService.cs:~140`), so only the writer changes; the scenario's 24 link rows need regenerating. The campaign line's "closed {ClosedOn:yyyy-MM-dd}" (`:205`) formats the UTC date, not the SAST day. (b) `MsfCampaignAggregateReportDto` has the window, `ClosedOn` and `ReleasedOn` but no releaser (`MsfAggregationService.cs:140-146`): add `ReleasedByUserId = campaign.ReviewedByUserId` (`MsfCampaign.cs:61,199`) and a name. | Do both; use `ProgrammeCalendar.DateOf` for the campaign's day. |
| S13 | Q4, Q5, T21, T22 | **Fonts and the mark are not where the Spec assumes.** The repo holds only variable woff2 (`Wombat.Web/wwwroot/fonts`); static Source Sans 3 and Fraunces TTFs and their OFL texts must be added to `Wombat.Infrastructure` (EmbeddedResource; `.csproj:26-29` has Content entries only for seeds). The mark SVG is only at `Wombat.Web/wwwroot/brand/wombat-mark.svg`: embed a copy. Registration must be a static initialiser reachable from `ComposeDocument` and the certificate service, because tests render `ComposeDocument` as SVG without `QuestPdfRenderer` (`ActivitiesSectionEncounterDateTests`). Set `Settings.UseEnvironmentFonts = false` so a Windows and an Ubuntu render share glyphs (T200's own remark on DirectWrite). `PortfolioPdfService` and `EntrustmentCertificatePdfService` take no `IOptions<WombatOptions>` yet (`:~46`, `:~29`): every test that constructs them changes. | Add to the S11 spike: fonts registered, `UseEnvironmentFonts = false`, SVG in the footer. |
| S14 | Q8; Spec 3 § 10 "Verify" | The recording is more than a column. `PortfolioExport` has no kind, decision or request id (`Domain/Reporting/PortfolioExport.cs`): a migration (with Designer, per CLAUDE.md), an EF configuration, and three writers: `ExportPortfolioCommandHandler` (`ExportPortfolio.cs:~62`), `DownloadEntrustmentCertificateCommandHandler` (`:78`, today a read that returns the result; `EntrustmentCertificateResult.ContentHash` is already there) and `AccessReportBuilder` (`:~195`, which also needs an `ILogger` in its constructor, `:32`, for the swallowed catch at `:181`). `VerifyExportQueryHandler` (`:104-118`) groups rows by hash and answers one export: it must read the kind and resolve the decision's status now (S7) and the summary's request. | As listed; cost is in the table below. |

## Nit

| # | Board(s) | Finding |
|---|---|---|
| N1 | Spec 3 § 10 DATA | "EntrustmentDecision.CommitteeReviewId" is `IssuedByCommitteeReviewId`. |
| N2 | Spec 3 § 9 | "Coordinator's narrative … built": the built label is "Coordinator narrative:" (`MsfSectionComponent.cs:99`). |
| N3 | Spec 3 § 9, Verify rows | "Replaces: No matching export found." sits on the summary line; that sentence is not replaced (5.14 unchanged). |
| N4 | R2-P07 note 3 | "Today #16 splits … and #12 too (p8/p9)": in the baseline #12 starts page 9 whole; only #16 splits. |
| N5 | Spec 1 / Spec 2 | Margins go from 40/35 pt (`PortfolioPdfService.cs:90-91`) to 43; not in the Spec's list of code changes. |
| N6 | P01 etc., Spec 3 § 9 | The IdsNote is called "built, unchanged" in the ask but reworded ("The page names people by their Wombat user ids…"). In a PDF "the page" reads as the PDF itself; say "The Verify page". |
| N7 | Spec 3 § 10 DATA | "the issuer (S2)" is not new data: `PortfolioPdfService.cs:145-157` already reads the preferred profile's institution; only the "Unknown Institution/Programme" fallbacks (`:397-398`) go. |
| N8 | M01 | "Remitted 2026-11-29 at 07:43 SAST: the appeal body replaces the decision" is not `AppealOutcomeLabel`'s output (it inserts the moment inside it): "built" is partly true. |
| N9 | Footer, all | "The address is never broken" cannot hold for a long `Wombat:BaseUrl`; QuestPDF wraps a word wider than the line. Validate its length at startup or allow two lines. |
| N10 | P06 to P09, D04, D05 | Cards print levels ("Supervision required for this encounter: 3b") with no key near them; Q10 covers tables only. Say so or add a key at the section's end. |
| N11 | Steps A.1.5 | "downloads her export" is the step's title but a pronoun in a design board (S15). |
| N12 | C03, C05 | "Would have expired …" for a Superseded STAR needs the supersession day, which is not stored: use the successor's `IssuedOn <= ExpiresOn`, else print the date plainly. |
| N13 | Runbook | act-5-graduation.md's 5.9 Note "the same data gives the same bytes (T078)" is a stale sentence beside T23; list it with the hits. |
| N14 | Shared helper | `EmailWords.Day`/`Time` (`Application/Common/Email/EmailWords.cs:17-22`) already format ISO day and "HH:mm SAST"; reuse, or the PDF adds a third helper beside it and Web's `ActivityMoments.When`. |

## Questions for the operator

| Q | Question | Recommendation |
|---|---|---|
| Q1 (S2) | For an ended programme or a bounded export, should Progress per EPA read "closed" and print its date against the export's `AsOf` (the last day) instead of the render day? | **Yes.** "Targets as on <asOf>" then says one day throughout, a completed record is a function of the record, and T23's sentence can be tested honestly. Counts stay "as they stand now" (S18). An open-ended running export (Dr Dlamini's) keeps today, correctly. |
| Q2 (S3) | Do formative check-ins belong in section 2? | **No.** They decide nothing and carry a "ratified" stamp they never had; leave them to the review pages. If wanted, print them as "Formative check-in · Closed" with no ratification line. |
| Q3 (S6) | Which scale does the title page name when a curriculum's items pin different scales? | **The sub-speciality's default scale in the facts row; one key per scale actually printed**, each titled by its own scale. |

## Cost of T1 to T27 (what each needs, where)

| T | Cost | Files and lines |
|---|---|---|
| T1 order | low | `PortfolioPdfService.ComposeContent` `:100-137`: reorder, remove the five `Count > 0` guards (T19). |
| T2 contents | medium | New title-page component replacing `CoverPageComponent.cs` and `SummaryPageComponent.cs`; `Section` around each section, `SectionLink` + `BeginPageNumberOfSection`; counts from `PortfolioData` (needs all-status STARs, S7). Verified by spike. |
| T3 / T27 | low | `PortfolioProgramme` (`PortfolioEpaProgress.cs:~122`) + `Targets.TraineeStage`; no-programme arm replaces `:397-398`. |
| T4 | low | `:94` `page.Header().SkipOnce()`; verified. |
| T5 | trivial | Already `:145-157`. |
| T6 | medium | New read of levels by (scale, label) with description (S6); STAR `AuthorisedLevel` already carries it. |
| T7 | medium | Load non-Active STARs, successor (`SupersededByDecisionId`), `RevokedByUserId` names (`:321-323`); words to Application (S10). |
| T8 | trivial | Certificate footer `:202-212`, headings. |
| T9 / T10 | medium to high | `.Include(Appeals)`; both decisions of a remitted review (`Decisions`, current vs superseded); `PresentLine` (`CommitteeSectionComponent.cs:~41`) takes only the current decision, so a per-decision overload; ratifier name added to the attendee-name read (`:~300-310`); filter (S3). |
| T11 | trivial | `EpaProgressSectionComponent.cs:243` `QuotaText.LongDate` to `QuotaText.Iso`. |
| T12 | medium | `ActivitiesSectionComponent.cs:~83-190`: heading, empty-section line (S11), `PreventPageBreak` per card, group heading with `Decoration`; MSF one-liners with `SectionLink` to the campaign section; MSF activity identified by `ActivityType.Key`. |
| T13 | low to medium | `MsfSectionComponent.cs`; DTO releaser (S12b). |
| T14 | medium | `AuditAppendixComponent.cs` (By, SAST via helper N14, "—" for Create); `AuditEntry` gains `Id`; names map. |
| T15 | medium | End box as the trail's last row with `EnsureSpace` (S8). |
| T16 | low | Static text plus `WombatOptions.BaseUrl`. |
| T17 / T18 | medium | `EntrustmentCertificatePdfService.cs:42-200` rewrite; loads the successor, panel institution (`:251-260`), ratifier, `RevokedOn` (already loaded); state words from Application (S10). |
| T19 | trivial | Remove the guards. |
| T20 | medium | S4 plus box component. |
| T21 | low | Per-document `DocumentMetadata` (today `static`, `PortfolioPdfService.cs:36`, certificate `:~22`); `Language = "en-ZA"` exists. |
| T22 | low | `IOptions<WombatOptions>` in both services (tests change); `drift-check.sh:137-150` prints, does not judge: make it fail in production. |
| T23 | low | `Wombat.Web/Components/Pages/Portfolio/ExportWords.cs:56`; trace per S1. |
| T24 | low | Constants; fonts per S13. |
| T25 | low to medium | S5. |
| T26 | medium | S12a, a migration or regeneration of the scenario. |
| Q8 recording, Verify | high | S14 (migration, three writers, handler, words `VerifyExportWords.cs`, the new step in the runbook). |
| S11 spike | low | Extend with S8, S9, S13; the QuestPDF items in the Spec's list all pass today. |

Nothing outside `design/flows/20-pdfs/round-2-review-code.md` was written; the database was read only; the spike lives in the session's
scratchpad.
