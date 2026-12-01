# T405 lane A: the record's decisions (build notes)

One Opus agent, on `t405-a` (from `t405` at `238dda0a`), 2026-12-01. Plan: `build-plan.md` § 5 lane A; names:
`build-contracts.md` and `build-s0-notes.md` (§ 0 as built wins). Sections 1 (STARs), 2 (committee decisions) and 5
(Multi-Source Feedback) of the portfolio and the data-export summary.

## 1. What was built

- **Section 1** (`EntrustmentSummaryComponent.cs`, `PortfolioPdfService.Stars.cs`, `Sections/StarsSectionData.cs`). The
  loader reads every STAR of the trainee, whatever its status (was: Active only), and projects each to a `StarRow` with its
  status on the record day (`EffectiveStatusOn`, cdS7), its Since and its "What happened" (`StarWording`, cdS10), the
  revoker by name (`PortfolioPeople`), and the issuing review (`IssuedByCommitteeReviewId`, cdN1); the scales through
  `PortfolioLevels` (Q23). Two tables, "In force on ‹day› (n)" (STAR · EPA · Title · Level · Issued · Expires · Decided at)
  and "No longer in force (n)" (STAR · EPA · Level · Status · Since · What happened), R3-P02's column widths (the STAR
  column 33 pt, T7), each followed by one key per scale it prints, listing only its printed levels, highest first
  (`PdfParts.LevelKey`, Q14, Q23). Orders: in force by EPA code (`ReportOrder.Text`), issued, id; no longer in force by EPA
  code, id (T25). The contents line "15 in force on 2026-11-29, 1 no longer in force" (M1); "none issued"; the empty line
  (csS14).
- **Section 2** (`CommitteeSectionComponent.cs`, `PortfolioPdfService.Committee.cs`, `Sections/CommitteeSectionData.cs`).
  The query `!IsFormative && (Ratified || UnderAppeal || (Final && Appeals.Any()))` (Q22, cdS3). Each review projects to a
  `CommitteeReviewView`: the ratified decision (the one a remitted replacement supersedes, else the latest recorded by the
  ratification), the ratifier by name with "(chair)" when they sat as chair (S9), the STARs it issued by number (S4), the
  latest appeal and, when remitted, the appeal body's decision. One card per review, kept whole (`PdfParts.Card`); a review
  an appeal touched in three parts (`PdfParts.CardPart`): the committee's decision, the appeal, the appeal body's decision
  (T9, M01), with "Standing decision ‹x›, from the appeal body, ‹day›" under Status when remitted (csS6), "The appeal body
  has not decided it on ‹day›." while under appeal (M1, csS6), "Remitted ‹moment›: the appeal body replaces the decision."
  (cdN8), `CommitteeDecisionWording.Replaces` and "Resolved by ‹name›." `PresentLine`: chair, members by display name,
  external by display name, ties by user id (csS17, T25). The lead with the record day (A2). Empty line (csS14).
- **Section 5** (`MsfSectionComponent.cs`, `PortfolioPdfService.Msf.cs`, `Sections/MsfSectionData.cs`;
  `A/Features/MultiSourceFeedback/MsfDtos.cs` and `MsfAggregationService.cs`). The report DTO gains `ReleasedByUserId`
  (= `MsfCampaign.ReviewedByUserId`, once released) and `ReleasedByName` (filled by the portfolio's loader through
  `PortfolioPeople`; cdS12). M2's lead; each campaign "‹template› · campaign #n" and its facts (Window, Closed, Released
  ‹moment› by ‹name›, Responses, Evidence for), "Coordinator narrative" (cdN2), each group "Consultant · 3 responses" as a
  part, "‹prompt› **Average 4.0 of 5** (3 ratings)" (A3: the top is `MsfRatingScale.Default`'s), comments under the bold
  prompt, the withheld line. Campaigns newest release first, then id (T25). Blocks kept whole, so the section splits only
  between them.
- **Shared within the lane:** `Sections/RecordFields.cs`, the `.pdf-fields` grid (96 pt muted label, 9 pt gap, 9 / 12, rows
  3 pt apart) for the committee card and the campaign's facts.

## 2. Boards → code

| Board | Where | Test |
|---|---|---|
| R3-P02 | section 1, both tables, keys | `StarsSectionTests.DrMolefesSection_PrintsR3P02_WordForWord` |
| R3-D02 | sections 1 and 2 of the summary (revoked STAR #5, review #2) | `StarsSectionTests.ARevokedStar_…_R3D02`, `CommitteeSectionTests.DrDlaminisReview_…_R3D02` |
| R3-U02 | empty section 1; review #3 with Conditions | `StarsSectionTests.ARecordWithNoStar_…_R3U02`, `CommitteeSectionTests.AReviewWithConditionsAndNoStar_PrintsR3U02` |
| R3-P03 | section 2, reviews #7 and #1 | `CommitteeSectionTests.DrMolefesSection_PrintsR3P03_WordForWord` |
| R3-M01, M02 | remitted; under appeal | `CommitteeSectionTests.ARemittedAppeal_…_R3M01`, `AnAppealNotYetDecided_…_R3M02` |
| R3-X05, X05b | every STAR status; a dismissed appeal | `StarsSectionTests.EveryStatus_…`, `CommitteeSectionTests.ADismissedAppeal_…_R3X05b` |
| R3-P09 (section 5), P10 | campaign #1, both groups, the withheld line | `MsfSectionTests.DrMolefesCampaign_PrintsR3P09AndP10_WordForWord` |
| R3-X06 | every group withheld | `MsfSectionTests.ACampaignWithEveryGroupWithheld_…_R3X06` |
| R3-X07b | PAED-015's title wraps in the Title column; the row stays whole | rendered (TableCell is kept whole); no assertion of the wrap |
| R3-G02, G03, G05 | their pairs | `PdfPaletteTests.TheRecordSectionsBoards_EachPair_HoldsItsContrast` (21 rows) |

**The done check.** The "WordForWord" tests read `design/flows/20-pdfs/round-3/boards-text.md` itself
(`RecordSectionBoards.Sheet`), take the board's section lines, and assert that the rendered PDF's text layer (running
header, footer and "(continued)" headings removed, every space removed) holds them as one unbroken run followed by the next
section's heading: equality but for whitespace, in order, nothing added inside. Values come from a story database seeded
through the domain with the boards' ids and moments, read by the portfolio's own loader. **Beyond values, no board text
differs** for P02, P03, D02 (sections 1–2), U02 (sections 1–2), M01, M02, and P09 + P10 (section 5). A deliberate one-word
mutation ("In force at") fails the P02 test with the place it parts. The sections also give one SHA-256 twice
(`PdfAssert.SameBytes`), print no GUID, and draw only the embedded faces.

## 3. Deviations, and why

- **D1, the review order.** Built as round 2's S3 / round-3-ask T25 / R3-P03's note: newest first by **scheduled day**,
  then ratification moment, then id. The plan's § 5 line "newest first by `RatifiedOn` then id" is the short form of Spec-4
  § 11's "reviews ThenByDescending(RatifiedOn), then ThenByDescending(Id)", which follows the scheduled day.
- **D2, the sections' data are projections, not entities.** `StarsSectionData(IReadOnlyList<StarRow>, PortfolioLevelScales?)`
  and `CommitteeSectionData(IReadOnlyList<CommitteeReviewView>, names)`, same arity as § 0's, so `PortfolioDataFixture`
  compiles unchanged. The loader decides (status on the day, which decision was ratified, who is "(chair)"); the
  component only words it. `CommitteeSectionComponent.PresentLine(CommitteeReview, names)` is kept for its tests and gains
  an overload on attendees.
- **D3, headings kept with their first block (EnsureSpace).** § 0's `SectionHeading` prints its heading over a zero-height
  first item (build-s0 D8), which always fits, so a first card kept whole moved on and left section 2's heading and lead
  alone at a page's foot (rendered; R3-P02's note wants them on page 3 with review #7's card). Sections 2 and 5 wrap
  `SectionHeading` in `EnsureSpace(240)` / `EnsureSpace(170)` pt when they have a card or campaign. An approximation, not a
  measure: **for the integrator / fix pass**, a keep-with-first-item inside `SectionHeading` (§ 0's file) would serve every
  section; lane B's section 4 has the same exposure.
- **D4, a dismissed appeal prints no moment and no resolver** ("Dismissed: the decision stands.", R3-X05b), while a remitted
  one prints both (M01). Built as drawn; **for the reviewers**: the asymmetry is the boards', and the data is held.
- **D5, X05 and X05b are abbreviated illustrations.** Their cards omit Rationale, Present and STARs issued in the committee's
  part. Built as M01 and M02 draw the same parts (with them): one card form for every appealed review.
- **D6, "(chair)"** follows the ratifier's or resolver's name when they sat as chair of the decision ratified, or of the
  appeal body's decision; otherwise the name alone.
- **D7, the MSF groups' order** stays the aggregation service's (by respondent category, `MsfRespondentCategory`'s order:
  Consultant before Nurse, as P09 and P10 draw); fixed on every render, not alphabetical.
- **D8, the scale's top** is always `MsfRatingScale.Default`'s (5), as A3 says. A question naming an entrustment scale
  (`MsfQuestion.ScaleId`) would print "of 5" too; no question the product creates names one (T205).
- **D9, the teaching contexts' label** is "Teaching contexts" (was "Teaching contexts that responded:"): the longer label
  wraps in the 96 pt column. Learner feedback only; no board draws it.

## 4. Words printed that no board draws (for contracts § 6)

| Words | When | Replaces |
|---|---|---|
| "In force on ‹day› (0)", no table under it | STARs on record, none in force | — |
| Contents "0 in force on ‹day›, ‹n› no longer in force" | the same | — |
| "Issued ‹date› at review #n." (no expiry clause) | a superseded STAR with no expiry, or one whose successor was issued after its last day | — |
| "Superseded." and Since "—" | a superseded STAR whose successor is not on record (a data fault) | — |
| "Learner feedback" (muted, under the campaign's heading) | a learner-feedback campaign | the built kind line, printed for every campaign before |
| "Teaching contexts" ‹n› | a learner-feedback campaign | "Teaching contexts that responded: ‹n›" |
| Section 5's h2 "Learner Feedback" / "Multi-Source and Learner Feedback" | learner feedback only / both (built, T164) | — |
| "Released ‹moment›" with no "by", "Ratified ‹moment›" with no "by" | no releaser or ratifier on record | — |
| The Closed fact left out | a campaign with no close moment | — |

## 5. Outside the lane's files

- `src/Wombat.Application/Features/MultiSourceFeedback/MsfDtos.cs`, `MsfAggregationService.cs`: the plan names them for
  cdS12 (two init properties; the service sets `ReleasedByUserId` once released). Nothing reads them but the portfolio.
- `tests/Wombat.Infrastructure.Tests/Reporting/PortfolioPdfServiceTests.cs`: mended, not extended: three committee
  assertions read the views (`Decision.Present`, `AppealBodyDecision.Present`, `Decision.Category`); the status regex lost
  its colon; four MSF assertions read the new words ("Peer doctor · 2 responses", "Responses 9", "Average 4.0 of 5",
  "Teaching contexts 2", the curly apostrophe). Lane B may touch this file in other hunks.
- New test files, lane A's only: `StarsSectionTests`, `CommitteeSectionTests`, `MsfSectionTests`,
  `PdfPaletteTests.RecordSections.cs` (a partial of § 0's class: no edit to its file), `RecordSectionBoards` (board reader),
  `RecordSectionsStory` (the story's record).
- No § 0 file, no migration, no package, no `app.css`, no clock in `R/`.

## 6. For the reviewers

- D3's EnsureSpace constants, and whether `SectionHeading` should keep its heading with its first item instead.
- D4: a dismissed appeal's missing moment and resolver.
- The superseded row's second sentence when there is no expiry (§ 4, row 3).
- `ReleasedByName` is filled only by the portfolio's loader; the campaign report page and MyMsfReport do not read it.

## 7. Counts

| Suite | `t405` at `238dda0a` | `t405-a` (lane A) |
|---|---|---|
| Domain | 940 | 940 |
| Application | 4917 | 4917 |
| Infrastructure | 1131 | 1180 |
| Architecture | 52 | 52 |
| Web | 5016 | 5016 |
| Integration | 548 | 548 |

All green, run one at a time, Integration last (the dev PostgreSQL through user secrets); `dotnet build Wombat.sln -c
Release`: 0 warnings, 0 errors. Lane A's 49 new tests: `StarsSectionTests` 7, `CommitteeSectionTests` 11,
`MsfSectionTests` 10, `PdfPaletteTests.TheRecordSectionsBoards_EachPair_HoldsItsContrast` 21.
