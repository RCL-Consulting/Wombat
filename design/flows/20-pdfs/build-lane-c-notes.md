# T405 lane C: the certificate and Verify (build notes)

One Opus agent, on `t405-c` (from `t405` at `238dda0a`), 2026-12-01. Plan: `build-plan.md` § 5 "Lane C"; names:
`build-contracts.md`; § 0's results: `build-s0-notes.md`. Two commits: the fonts first (§ 1), then the lane (§ 2–7).

## 1. The fonts as files beside the application (W-011; the operator's decision of 2026-12-01)

§ 0 compiled the five faces and their OFL texts into `Wombat.Infrastructure.dll` as embedded resources
(`build-s0-notes.md` § 2, "For the operator"). The operator chose W-011's letter. Now:

- `src/Wombat.Infrastructure/Wombat.Infrastructure.csproj`: `Reporting\Fonts\*` is `Content`, `CopyToOutputDirectory` and
  `CopyToPublishDirectory` `PreserveNewest`, as `Activities\Seeds` are. No face is an `EmbeddedResource` any more; the
  mark (`Reporting/Brand/wombat-mark.svg`, Wombat's own) stays embedded.
- `PdfFonts` reads each face from `PdfFonts.FontDirectory` = `AppContext.BaseDirectory/Reporting/Fonts`, by the same
  `FontManager.RegisterFontWithCustomName` under the same family names, so no other lane changes. `Faces` now names each
  face's licence file too.
- **A missing file stops the host.** Startup registers the faces (`DependencyInjection`, beside the QuestPDF licence
  line). A face or its licence absent from the directory throws `FileNotFoundException`: "The PDF font file ‹file› is
  missing from ‹directory›. Wombat's PDF faces ship as files beside the application (src/Wombat.Infrastructure/
  Reporting/Fonts, copied to Reporting/Fonts by the build and by dotnet publish), each with its OFL licence; restore the
  directory and start again."
- **Fraunces's cmap fix is kept** (same bytes, `4700b011…`). The cut instance is a Modified Version under the OFL; its new
  notice `Reporting/Fonts/NOTICE-Fraunces-SemiBold-opsz9.txt` says how it was cut, that it remains under the SIL OFL 1.1
  (`OFL-Fraunces.txt` beside it), that Fraunces reserves no font name, and that it ships as a separate file (W-011).
- `PdfFontsTests`: the five faces' pinned SHA-256s read from the output directory; **no face is a manifest resource**;
  each licence beside its face; the Fraunces notice says "Modified Version" and "remains under the SIL Open Font License
  1.1"; a missing face's message names the file, the directory and `dotnet publish`.
- DESIGN.md "The faces" and the `DependencyInjection` comment say "shipped beside the application" (the operator asked
  for this change, so the edit to DESIGN.md and to § 0's `PdfFonts.cs` is outside the lane rule by instruction).

**The publish check (2026-12-01, Windows, the command `deploy/deploy.sh` runs and INFRASTRUCTURE.md's deploy steps give):**
`dotnet publish src/Wombat.Web/Wombat.Web.csproj -c Release -o ‹scratch›` put `Reporting/Fonts/` in the publish
directory with all nine files (five `.ttf`, three `OFL-*.txt`, the notice); the five faces' SHA-256s match the pinned
ones; `Wombat.Infrastructure.dll`'s only manifest resource is `Wombat.Reporting.Brand.wombat-mark.svg`. With
`SourceSans3-Bold.ttf` deleted from the publish, `dotnet Wombat.Web.dll` exited at once with the
`FileNotFoundException` above (no request served). The deploy rsyncs the whole publish directory to `/opt/wombat/app/`,
where `AppContext.BaseDirectory` is, so the faces arrive at `/opt/wombat/app/Reporting/Fonts/`. Not run on Linux here
(the path is built with `Path.Combine`, and the seeds already ship the same way).

## 2. What lane C built

- **The certificate** (`R/EntrustmentCertificatePdfService.cs`, rewritten whole): the issuing panel's institution (Q1,
  T310; the trainee-profile read is gone); "STAR #n" (T8); the square status box (dsS2: top, right and bottom 1 pt
  `InputBorder` and a 2 pt state-colour bar as the left edge, § 0's measured form, kept whole), the word line in two
  weights (dsS3 b), Q17's line on an Active box, "This statement no longer authorises anything." on the rest (T17); the
  statement by state (csN9, csS15; M2's present tense only while Active); the fields (Trainee SemiBold, EPA, Level with its
  description, "EPAs and entrustment scale" csN3, Issued, Expires with cdN12's "Would have expired", Issued by
  "‹institution› · ‹panel› · committee review #n", Ratified "‹date› at ‹HH:mm› SAST by ‹name› (chair)", Rationale); the
  evidence as the field table's last row, ordered by source kind then line id, each line kept whole, a second page under
  "Evidence (continued)" (dsN8); the checking line only when not in force, at the foot of the body (T18, A9). The status
  is `EffectiveStatusOn(request.Today)` (cdS7). "This certifies", "is authorised to perform", "Chair signature on file",
  "Entrustment Decision", "Decision #" and the "REVOKED" box are gone. Words are `CertificateWords` (same file); the data is
  `CertificateData`, so tests render a board's values without a database (`RenderAsync`).
- **The evidence wording at its source** (`A/Features/CommitteeDecisions/StartCommitteeReview.cs`): an activity's summary
  is "‹state› · EPA ‹code› · rated ‹label› · encounter ‹date› · last changed ‹date› ‹HH:mm› SAST" (T26), the instrument no
  longer repeated (the source label names the type), the time on the South African clock; a campaign's is "Released ·
  ‹n› responses · closed ‹SA day› · evidence recorded for A and B, one activity each" (R3-C07). The certificate prints
  "‹label› · ‹summary›"; the review page already prints "‹label› · ‹summary›" for its across-EPA lines.
- **The certificate's record** (`DownloadEntrustmentCertificate.cs`): after the render, a `PortfolioExport` of kind
  `StarCertificate` (trainee, downloader, moment, hash, file name, the STAR's id); a refused download records nothing.
  Callers unchanged.
- **Verify** (`VerifyExport.cs`, `PortfolioExportDtos.cs`, `VerifyExport.razor`, `VerifyExportWords.cs`):
  `PortfolioExportRecordDto` gains `Kind` (`VerifiedDocumentKind`, an Application enum so the page names no Domain type),
  `Star` (`StarStatusNowDto(DecisionId, InForce, Why)`), `DataRightsRequestId`, `ArchiveFileName`; the handler takes a
  `TimeProvider` and reads the STAR's effective status on the South African day (Expired before the job). The page answers
  per kind (R3-V01–V04), the subtitle (Q12), the IdsNote (M3 b), "No matching file found." (csS11).
- **Q18:** `ExportWords.SameFileNote` and its line in `ExportPortfolioForm.razor` are deleted; the page test asserts it is
  gone.

## 3. Boards → code

| Board | Code | Test |
|---|---|---|
| R3-C01, C06 (Active, no expiry) | `CertificateWords.BoxLines`/`Statement`, `Fields` | `C01_Active_NoExpiry` (every sheet line in order, footer included) |
| R3-C02 (Active, expiry) | the same | `C02_Active_WithAnExpiry` |
| R3-C03 (Superseded) | `BoxLines` successor line, `Expires` cdN12 | `C03_Superseded`, `ASupersededStar_NamesItsSuccessor` (read) |
| R3-C04 (Revoked) | `BoxLines` revoked lines, csS15 statement | `C04_Revoked`, `ARevokedStar_NamesItsReviser_OnTheSouthAfricanClock` |
| R3-C05 (Expired) | `StarWording.Why` | `C05_Expired`, `AnActiveStarPastItsExpiry_ReadsExpired_BeforeTheJob` |
| R3-C07, X07c | wrapping text, one page | `C07_TheLongestTitle_AndACampaign`, `X07c_ALongName_WrapsAndStaysOnOnePage` |
| G06–G11 | `CertificateWords.Colour`, `WordLine` | `EachState_HasItsColour_AndItsWordFirst`; the pairs are § 0's `PdfPaletteTests` rows (all seven per board present) |
| Spec-4 § 12 dsN8 | `Evidence` decoration | `ThirteenEvidenceLines_RunOntoASecondPage` |
| T21, M6, T078 | `MetadataTitle`, `PdfMetadata` | `EveryState_NoGuid_TheEmbeddedFaces_TheSameBytes_AndItsTitle` |
| Q1/T310 | `LoadCertificateDataAsync` | `TheIssuer_IsTheIssuingPanelsInstitution_NotTheTraineesProfile` (both insertion orders), `…WhenTheTraineeHasMovedAway` |
| R3-V01 | `VerifyExport.razor` in-force branch | `V01_ACertificateInForce_SaysSo_InTheSuccessAlert`; `ACertificate_IsAnsweredWithItsStar_InForceToday` |
| R3-V02 (three forms) | not-in-force branch | `V02_…` (theory of three); `ACertificate_PastItsExpiry…`, `…Revoked_SaysWhen_NotWhyNorWho`, `…Superseded_NamesItsSuccessor` |
| R3-V03 | `Details` summary case | `V03_ADataExportSummary_…`; `ADataExportSummary_IsAnsweredWithItsRequest` (rows seeded as lane D writes them) |
| R3-V04 | unchanged list, new subtitle and IdsNote | the existing page tests, words updated |

**One board's text against `boards-text.md`:** R3-C01's sheet, every line, is the in-order list `C01_Active_NoExpiry`
asserts on the render; nothing differs beyond values. (The board text's "5Supervises others" is the extraction joining
the label and its description; the PDF prints them on two lines.)

## 4. Deviations, and why

1. **Verify's two-alert layout spaces with `mt-3`.** No lane edits `app.css`, and `.verify-page .action-result .alert`
   sets every alert's margin to 0, so two alerts in the answer would touch. The warning alert and the list-with-note after
   it are each wrapped in `<div class="mt-3">` (an existing utility, 16 px; the board's gap is 12 px). The ids note outside
   an alert takes `.field-help` as R3-V02 draws (its own rule only styles it inside an alert). **For the integrator:** a
   `.verify-page .action-result > * + *` gap rule would replace the wrappers.
2. **`.pdf-nb` (no break inside "2026-11-29 at 07:33 SAST") is not built.** QuestPDF has no no-wrap span; a non-breaking
   space would change the text layer the tests and Verify's readers copy. At 10 pt in the 399 pt value column none of the
   boards' values wraps there.
3. **The checking line sits at the foot of the body** by `ExtendVertical().AlignBottom()` (the board's flex spacer), at
   least 12 pt under the fields; on a two-page certificate it closes page 2.
4. **The campaign line drops "Multi-source feedback."** as R3-C07 draws; learner feedback keeps its kind first, since its
   label alone may not say it is learner feedback.
5. **The curriculum in "EPAs and entrustment scale"** is the one that lists the STAR's EPA and was in force on its issue day
   (else the lowest id): the certificate no longer reads the trainee's profile (T310). The scale is the STAR's level's scale.
6. **"Ratified … by ‹name› (chair)"** names the review's `RatifiedByUserId` (the chair who ratified), falling back to the
   issuing chair.
7. **Status box heights were not re-measured**: the box is § 0's measured form (53/70/87 pt), drawn as § 0 said.

## 5. Words no board draws (contracts § 6)

| Words | Where | Replaces |
|---|---|---|
| "Superseded by a later STAR." | a superseded STAR whose successor is not held | — |
| "Revoked by ‹name›." / "Revoked." | a revoked STAR with no recorded moment | — |
| "… at level ‹l› from ‹date›, with no expiry. It was superseded and …" | a superseded STAR with no expiry | — |
| "… from ‹date› until ‹date›, its last day; it was revoked on ‹date› and …" | a revoked STAR with an expiry | — |
| "Chair · ‹name›" (field row) | a STAR whose review records no ratification | "Ratified" |
| "Learner feedback · Released · ‹n› responses from ‹k› teaching contexts · …" | a learner-feedback campaign line | "Learner feedback. State: Released; responses …" |
| "declared but not recorded: A and B"; "names no EPA, so it recorded no evidence"; "1 response"; "about no EPA"; "unrated" | evidence lines | the sentence forms "Declared but not recorded: …." etc. |
| Verify: "Downloaded · Once" | a certificate downloaded once | — |
| Verify: "First downloaded" + "Downloaded · ‹n› times, the last on …" | a summary downloaded more than once | — |
| Verify: no status sentence and no STAR row | a certificate whose STAR is no longer held | — |

## 6. Files outside the lane

- The font change (by the operator's instruction): `R/Document/PdfFonts.cs` (§ 0's), `Wombat.Infrastructure.csproj`,
  `DependencyInjection.cs` (a comment), `execution/architecture/DESIGN.md` ("The faces"), `PdfFontsTests.cs`.
- `tests/Wombat.Infrastructure.Tests/Reporting/ConcurrentPdfRenderingTests.cs`: one assertion quoted the old certificate
  ("This certifies that", "Chair: Thandi Nkosi"); now "certifies that", "Thandi Nkosi". Mended minimally.
- `CommitteeDecisionHandlersTests`, `CommitteeEvidenceSnapshotTests` (Application): their quotes of the evidence wording
  follow T26 (the plan names this).

## 7. For the reviewers

- **DESIGN.md's Verify section** (flow 13, "Check whether a PDF was produced by Wombat …", "No matching export found",
  the single-alert answer) is now stale; lanes do not edit DESIGN.md, so the integrator or the fix pass updates it.
- **`.export-note` in `app.css`** has no user since Q18; the integrator may delete the rule.
- **Stored evidence rows keep their old words** (B10): the dev database's certificates print "State: …; updated … UTC"
  until the replay regenerates them.
- `StarStatusNowDto.Why` for an unknown status prints "‹Status›." (unreachable today).

## 8. Counts

| Suite | `t405` (§ 0) | `t405-c` |
|---|---|---|
| Domain | 940 | 940 |
| Application | 4917 | 4927 |
| Infrastructure | 1131 | 1160 |
| Architecture | 52 | 52 |
| Web | 5016 | 5021 |
| Integration | 548 | 548 |

`dotnet build Wombat.sln -c Release`: 0 warnings, 0 errors. Suites run one at a time, Integration last (the dev PostgreSQL
through user secrets).
