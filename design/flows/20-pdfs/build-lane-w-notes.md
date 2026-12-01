# T405 lane W: the runbook (build notes)

One Opus agent, on `t405-w` (from `t405` at `28a14cde`, after the render sweep), 2026-12-01. Plan: `build-plan.md` § 5
"Lane W", § 6 (B1, § 6.5); sources, in order: `round-3/boards-text.md` § R3-0-steps completed by `round-3-ask.txt:490–554`,
the lanes' notes (`build-s0-notes.md`, `build-lane-{a,b,c,d}-notes.md`), `build-contracts.md` § 6, and `sweep.md` with
its renders in `sweep/` (read with `pdftotext -layout`), which are the record of what the PDFs print.

No Actual line was written. Each changed step keeps the T403 replay's Actual as recorded, and its one Note says so
("The Actual below is the T403 replay's, before flow 20 (T405) …; the next replay records its own."), as flow 19's lane
W did. The new step 5.14a has empty `Actual:` and `Gap:` (README § The step format).

## 1. Steps changed

| Step | File | What changed | Source |
|---|---|---|---|
| 4.35 | act-4 | Do keeps the PAED-010 file for 5.14a; the certificate bullet rewritten whole (file name, STAR #2, box with Q17's line, "As issued on …", every field, the two evidence lines, no checking line, footer, no old words, metadata title); a Note with csS7's times | R3-C02 sheet; R3-0-steps 4.35; csS8 (the kept file); sweep § 6 (title) |
| 4.37 | act-4 | The revoked-certificate bullet: STAR #5, the box's four lines, csS15's statement, Ratified, the checking line, no "REVOKED"; a Note with the times | R3-C04 sheet; sweep's `star-certificate-5-revoked.pdf` |
| 4.39 | act-4 | The PAED-001 certificate's sentence: STAR #1, the box, Ratified, the evidence lines' "last changed"; a Note | R3-C01; R3-0-steps 4.39 |
| 5.9 | act-5 | Q18's sentence deleted from the Expect (said absent); the file's page 1 (running sentence, "Record as on `D`"); Note per B1 | R3-0-steps 5.9; R3-P01 notes; build-plan § 6.1 |
| 5.11 | act-5 | Rewritten whole: the running-form title page, the running header, the footer, sections 1–6 in order with their leads and the end box; "the replay records the page count and the contents' page numbers"; Note adds csS7's times and the sweep's 11 pages / 2, 3, 3, 7, 10, 10 | R3-P01–P11 sheets; sweep §§ 3, 4; ask 511–515; code `EpaProgressSectionComponent` (the running paragraph) |
| 5.13 | act-5 | Subtitle (Q12) and the IdsNote (M3 b); Note extended | R3-V04; `VerifyExportWords` |
| 5.14 | act-5 | "No matching file found." (csS11); a Note | `VerifyExportWords.NotFound` |
| **5.14a** | act-5 | New: Anonymous, `/portfolio/verify`, verifies 4.35's PAED-010 file: "Certificate verified.", the warning "STAR #2 is no longer in force. Superseded by STAR #18, issued `D`.", STAR, Trainee, First downloaded, Downloaded, File, the IdsNote; never a name | csS8; R3-V02; `VerifyExport.razor` (the certificate's rows) |
| 5.23 | act-5 | The completed form's page 1 and section 3 sentence; no "more by" when ended; Note with the sweep's 11 pages / 2, 3, 3, 6, 9, 10 | R3-P01; sweep `portfolio-molefe-completed.pdf`; code |
| A.1.5 | appendix | Title "Dr Dlamini downloads the export" (cdN11); Route adds `/portfolio/verify`; Do adds the verify press (M5 a); zip name on the SA clock (Q3); JSON schema version 3 with kinds; the summary's first page, contents counts, Mini-CEX #28 absent (filed at A.7.1); Verify's R3-V03 answer; Note | ask 528–536; R3-D01; R3-V03; lane D notes § 1; sweep `data-export-dlamini-summary.pdf` |
| A.7.12 | appendix | The subtitle and the IdsNote; a Note | R3-0-steps A.7.12 |
| coverage.md | — | `/portfolio/verify` steps add 5.14a, A.1.5; the Not built row "Verifying a STAR certificate" replaced by the forms not played (V01, V02's revoked and expired); the Dlamini and Verifier journeys; a T405 paragraph (333 steps) | — |

Unchanged as the plan says: 4.42, 5.8, 5.10, 5.12, 5.22 (their Actuals still quote the old certificate, "This certifies",
at `act-5-graduation.md:343, 838`; the replay re-records them).

**Design files:** `design/flows/20-pdfs.md` § 8 gains the 5.14a block and a line on its intro; A.1.5's heading follows the
new title there and in `14-data-rights.md`. `sync_verbatim_steps.py` re-pasted 13 flow files (most only their line
pointers, which the new lines shifted; 13, 14 and 20 their changed fields).

## 2. csS7's times (build-plan § 6.5)

Every "hh:mm SAST" in a changed Expect names its move; each Note gives the T403 replay's value:

| Time | Its move | T403 |
|---|---|---|
| review #1 Ratified | Step 4.27's ratification | 07:33 |
| review #2 Ratified | Step 4.29's ratification | 07:35 |
| review #7 Ratified | Step 5.6's ratification | 08:02 |
| STAR #5 revoked | Step 4.36's revocation | 07:39 |
| DO #17, Mini-CEX #12, CBD #13 "last changed" | each activity's last move (Act 3) | 06:06 |
| MSF #22 "last changed" | the MSF record's last move, Step 3.46's release | 07:17 |
| the Export request | Step A.1.2's request | 08:43 |
| First downloaded (5.14a), Downloaded (A.1.5) | Step 4.35's download; this download | — |

## 3. Words, each with its source

All quoted words are from a board sheet, the sweep's renders or the built constants; none is new:
- Certificate: R3-C01, C02, C04 sheets, matched by the sweep's renders of #2 and #5 word for word but for the evidence
  lines (B10: stored text, regenerated by the replay); "EPAs and entrustment scale … (11.1)" per sweep F8.
- Portfolio: R3-P01–P11 sheets and the sweep's completed render; the running form's page 1 from R3-P01's notes; the
  running paragraph "Targets as on the trainee's progress page on <`D`> (training year 4)." from
  `EpaProgressSectionComponent` (its default arm), equal to the T403 Actual's wording.
- Summary: the sweep's render of R3-D01 (the request sentence, facts, contents).
- Verify: `VerifyExportWords` (Subtitle, CertificateVerified/Rest, SummaryVerified/Rest, IdsNote, NotFound/Rest,
  NoLongerInForce) and R3-V02, V03.
- The JSON's version 3 and `kind`: lane D notes § 1.

## 4. Not settled here (for the replay or the reviewers)

- **5.11's and 5.23's page counts and contents' page numbers** are left to the replay (M4); the Notes give the sweep's.
  Dr du Plessis's portfolio renders 6 pages (5 drawn), but no step exports it (5.28 presses nothing; R3-U are
  Illustrations), so the runbook carries no figure for it.
- **"more by `<Y>`-11-30"** (5.11) is R3-P01's note's date for the current semester's nominal end; on a replay day after
  30 November the line takes the other form ("… and encounters in December still count …"). The replay records it.
- **A.1.5's counts**: "4 Activities · 5, in 3 instruments" is the ask's (5 from the T403 Actual); the moves are written
  ‹n› (the ask's 15 was inferred, M5). The sweep's render (post-act-A, so Mini-CEX #28 included) reads 6 and 18, as
  expected. The JSON's list of recorded files: Step 4.37's certificate download is named as one row; others may exist
  (the replay records them).
- **5.14a's Downloaded** is written "Once", or "‹n› times …" if a later step downloads the same bytes; no step does today.
- **4.35's encounter `D−4`** for Direct Observation #17 is act 3's (`act-3-operations.md:718`); the sweep's render printed
  stored text, so the new evidence line is from R3-C02 and lane C's T26 wording, not seen rendered.

## 5. Words no board draws

None in the runbook beyond the boards' and the code's. The step wording around them ("Nothing under the dates says that
the same dates give the same file", "There is no "REVOKED" stamp", "Never a name, and never a reason") is the runbook's
own description, not product text.

## 6. Checks

- `python design/tools/check_verbatim_steps.py`: 446 verbatim steps; 0 problems.
- `python design/tools/check_flow_completeness.py`: every ASK ok; runbook steps 333; not named in any flow: [].
- `dotnet test tests/Wombat.Web.Tests/Wombat.Web.Tests.csproj --filter "FullyQualifiedName~ScenarioRulesTests|FullyQualifiedName~ScenarioRunbookTests"`:
  49 passed, 0 failed.
