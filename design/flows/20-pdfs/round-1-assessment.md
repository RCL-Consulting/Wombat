# Flow 20 round 1: assessment (T405)

Read-only, at HEAD `17f36bf6`; the boards are `design/flows/20-pdfs/round-1/project/` (Main.dc.html, the spec; 18
boards A1–C6; `f20r1.css`; `canvas.json`). Every board's markup was read in full. They were checked against the brief
`design/flows/20-pdfs.md`, the ask `round-1-ask.txt`, the code, the baseline PDFs' text (PyMuPDF, `design/baseline/pdf/`)
and the replayed database `wombat_scenario_t403`, which was read through a read-only session
(`default_transaction_read_only=on`) and never written. `R/` = `src/Wombat.Infrastructure/Reporting/`, `A/` =
`src/Wombat.Application/`, `D/` = `src/Wombat.Domain/`. **Obs** = observed in the code, the database, a PDF or the
boards. **Inf** = inferred (QuestPDF behaviour not run here, or a reading of code not run).

**Q1–Q9 are settled** (the operator, 2026-11-30). The ask stated them as settled (`round-1-ask.txt` QUESTIONS 3, 4, 5,
9, 10, 11), and no board contradicts one (§ 3).

## Summary

- **Pick A's portfolio (title page and a slim running header) with B's certificate (status first, then a field
  table).** Two changes go with the pick: the statement sentence moves up under the status box (S10), and A's checking
  box and end box lose the sentence M3 names.
  - **Why A's portfolio:** the credentialing officer gets every identity and completeness answer on page 1: whose,
    issued by, programme state, period, what is the whole record, contents with counts and pages, and how to check.
    The registrar's record then starts at the top of page 2, not 38% down every page. The page it costs is repaid
    many times: today's repeated block costs about 4 of Molefe's 11 pages (Inf: 38% of each page's height). An
    estimate for Molefe is about 8 pages in A, about 7 in B and about 9 in C (Inf: C's main column is about 78% as
    wide, so text wraps more). A is the cheapest to build. `page.Header().SkipOnce()` and a one-line row are all it
    needs, and the contents are `SectionLink` plus `BeginPageNumberOfSection` (§ 5).
  - **Why B's certificate:** a certificate is checked field by field. B puts the status first on all three states,
    in the same place, worded with its day and what happened. A's Active certificate shows its status only as a pill
    in a three-column row halfway down (A4), so the place of the in-force answer differs by state. C's headline does
    the job best, but it repeats the statement twice on C4 (headline, then main column), and its rail squeezes the
    facts into 99 pt.
  - **Not B's portfolio:** page 1 packs identity, a state box, a contents table and the checking box above the
    start of section 1. The summary then competes with the record (the designer says so). Its contents table puts
    "Page 1" on section 1, so the contents point at the page you are already on.
  - **Not C:** the rail's running identity (C2, C3) takes four lines in a 99 pt column, with the main column empty
    beside it. That is a header band in all but name, about 60 px tall against A's one line. The rail also keeps a
    code with its row no better than a kept-whole table row does (§ 5). And grouping the audit trail by activity
    (C3) loses the trail's one virtue, the order of time.
- **Musts:** M1, the level "labels" are invented: "5 · Supervises others" and "4 · Unsupervised practice" are not the
  v11.1 scale's labels. M2, a certificate that verifies must not vouch for a decision no longer in force. M3, "the same
  file, byte for byte, until the record changes" is false, and the scenario already shows it. M4, the evidence lines'
  "as of" misstates what the stored time is.
- **Values:** every other value on every board was checked against the database and the PDFs, and is right (§ 2). That
  includes the decisions and their reviews, the 13 decisions #6–#18, review #7's period 2023-01-15 to 2026-12-31, the
  four present, the revocation at 07:39 SAST, PAED-010's 2026-12-19, the 8 MSF responses, the audit trail's tied order,
  and the College's name. Nothing else is invented.
- **Feasibility:** QuestPDF 2026.2.4 has every part A and B need (§ 5). Same-bytes (T078) holds for all of it. It
  needs one spike: links and page references across two renders.

## 1. What was drawn

| Structure | Boards | What each shows |
|---|---|---|
| A · Title page and slim running header | A1 first, A2 inner (p2), A3 last; A4 Active, A5 Superseded, A6 Revoked | A1: issuer, eyebrow "Portfolio", the name as h1, the programme sentence, a fact list, contents with counts and ‹p›, a "Checking this file" box. A2: the one-line header, STARs in force (continued), "No longer in force", review #7's card. A3: the audit trail with By, an "End of the portfolio" box. Certificates: a banner when not in force, a centred title, the statement, the EPA box, three facts, rationale, evidence, Issued by |
| B · Record sheet | B1–B6 | B1: identity in the top 40%, a "Programme: Completed" box, "This portfolio holds" as contents, the checking box, then section 1 starts. Certificates: title, then a Status field, a labelled field table, and "What this statement says" last |
| C · Margin rail | C1–C6 | C1: contents in the rail. C2/C3: the identity in the rail's head, codes in the rail, the audit trail grouped by activity. Certificates: an "In force" / "Not in force" headline box, then a rail of facts beside the statement |
| Spec (Main) | 1 | § 1 files opened (all 39; the two PDFs read with pdfinfo/pdffonts), § 2 shared parts, § 3 the three structures, § 4 PROPOSED and DATA, § 5 Expects that change, § 6 six questions |

- **The spec said first what it opened, as asked** (flow 19's lesson held). Its five extra observations are right
  (Obs): review #1 split p5/p6; #16 split p6/p7; du Plessis's empty "Entrustment" and "Feedback" headings; no period
  on the summary; the long date inside list lines.
- **The audit trail's mover is drawn as ‹name› on every row, as the ask's rule required.** The names are in § 6, for
  round 2.

## 2. The values, checked

Every value below is on a board and was checked against the database (`wombat_scenario_t403`) or the baseline PDFs.

| Value on the boards | Source | Verdict |
|---|---|---|
| STARs in force 15, no longer in force 1 (PAED-010 at 4) | `EntrustmentDecisions`: 18 rows; Molefe 1–3, 6–18; #2 `Status` 4 (Superseded), `SupersededByDecisionId` 18 | Right |
| "Decided at" per STAR: PAED-001 and PAED-012 review #1, the rest review #7 | `IssuedByCommitteeReviewId`: #1 and #3 → 1; #6–#18 → 7 | Right |
| "STARs issued 13, decisions #6 to #18" (A2, B2, C2) | #6–#18 at review 7 | Right; DATA not marked (S4) |
| Review #7: Pre-graduation review, Graduate (programme complete), its rationale, period 2023-01-15 to 2026-12-31, scheduled 2026-11-29 | `CommitteeReviews` 7 (`ReviewType` 2), `CommitteeDecisions` 7 (`Category` 7) | Right |
| Present: Thandi Zulu (chair), Sarah Botha, David Naidoo, John van Rensburg (external) | `CommitteeDecisionAttendees` for decisions 1 and 7 (roles 1, 2, 2, 3) | Right |
| Rationales of #1, #2, #5 | `EntrustmentDecisions.Rationale` | Right, verbatim |
| PAED-010 at 4: issued 2026-11-29 at review #1, would have expired 2026-12-19, superseded 2026-11-29 by #18 at 5, review #7 | #2 `ExpiresOn` 2026-12-19; #18 `IssuedOn` 2026-11-29. "Superseded on" is #18's issue day: no column holds it (DATA, marked) | Right |
| Revoked "on 2026-11-29 at 07:39 SAST by Refilwe Mokoena", the reason | #5 `RevokedOn` 2026-11-29 07:39:10+02, `RevokedByUserId` → Refilwe Mokoena | Right. The time is new on the certificate (T366 printed the day). It agrees with the register's line (4.37) |
| Evidence times 06:06, 05:54, 06:07, 07:17 SAST | The stored lines read 04:06, 03:54, 04:07, 05:17 UTC (PyMuPDF) | Right conversion; the wording is M4 |
| The audit rows' order, including MSF #22 create, #23 create, #22 record, #23 record | `ActivityTransitions` 60 and 62 share 07:17:04.467418; 61 is .467918 | Right: time, then id, as the note says |
| Audit actions and states (Create, Submit, Complete, Record; Draft, Requested, Completed, Recorded) | `TransitionKey`, `FromState`, `ToState` | Right |
| 8 activities in 5 instruments; 1 campaign, 8 responses; 15 EPAs | Activities 12–17, 22, 23; `MsfResponses` for campaign 1: 8; `EndedCurriculumJson` 15 items | Right |
| College of Paediatricians of South Africa (CPSA); Paediatric EPA Curriculum (11.1) | `Colleges` 2; `Curricula` 2 | Right |
| Programme 2023-01-15 to 2026-11-29, Completed, training year 4 | `TraineeProfiles` 2: start 2023-01-15, `CompletedOn` 2026-11-29 | Right |
| **"5 · Supervises others", "4 · Unsupervised practice", "3b · Indirect supervision, reviewed on the trainee's initiative"** | `EntrustmentLevels` scale 2 (CPSA Paediatric Entrustment Scale v11.1): the labels are **"5", "4", "3b"**. The words are the first sentence of each `Description`. "Unsupervised practice" and "Supervises others" are the *labels* of another scale (scale 3, CNSA Neurology, levels 16 and 17) | **Invented as labels (M1)** |
| "Paediatrics, sub-speciality Paediatrics" | Today "Paediatrics — Paediatrics"; flow 19's invitation "Paediatrics / Paediatrics" | A new form (N2) |

## 3. The settled decisions and the rules

- **Q1 (T310):** every certificate names the panel's institution, marked DATA (Obs). Panel 1's `InstitutionId` is 2
  (KGK), so the drawing is right. The code still reads the trainee's first profile
  (`R/EntrustmentCertificatePdfService.cs:248–256`).
- **Q2:** By column on A3, B3, C3 (Obs).
- **Q3:** ISO in labels and on the certificate; the long date in a sentence ("completed the programme on 29 November
  2026"); SAST on every time (Obs).
- **Q4:** nothing drawn depends on tags. The spec proposes titles ("Lerato Molefe · Portfolio · Kgosi Kgari Teaching
  Hospital"), and they name the trainee and the document, as Q4 asks.
- **Q5:** the boards use `--font-body` and Fraunces for the word only (Obs). Two build notes follow in S12.
- **Q6:** the institution heads the document, the College is named for the EPAs and scale (DATA), and the mark and
  word sit small in the footer. No logo (Obs).
- **Q7:** the footer's words are exactly the settled line on every board (Obs). The first page says what the check
  proves, in a sentence and with the three commands. Those match Verify's list
  (`src/Wombat.Web/Components/Pages/Portfolio/VerifyExport.razor:83–85`; it also gives `Get-FileHash`, N4).
- **Q8:** the certificate's footer is marked PROPOSED (Obs). The summary is deferred to round 2, as the spec says.
- **Q9:** the build's scope is not drawn in round 1; § 7 carries it.
- **What verify reveals is unchanged** (ids, never names). The checking sentence says so and echoes Verify's
  `IdsNote` (Obs).
- **The section order** (STARs, committee decisions, progress, activities, MSF, audit trail) puts the answer before
  the evidence. That is right for the credentialing officer. It is PROPOSED and changes 5.11's Expect, which the spec's
  § 5 lists.

## 4. Correctness against the code

- **The level (M1).** `CertificateData` carries `AuthorisedLevelLabel` ("5") and `AuthorisedLevelDescription` ("Supervises
  others. The trainee carries…") apart (`R/EntrustmentCertificatePdfService.cs:262–264`). Today the certificate prints
  "Authorised level: 5" over the description, and the portfolio's table prints "5". A "label beside its number" is
  therefore a value no field holds. The spec's DATA row says "as the certificate prints it today", which is wrong.
- **No chair signature is held.** The only "signature" in the code is the activity-form field type
  (`D/Activities/Schema/FieldType.cs:21`). The certificate's "Chair signature on file" (`R/EntrustmentCertificatePdfService.cs:183`)
  is a constant string, a claim nothing backs. What *is* held: `CommitteeReviews.RatifiedByUserId` and `RatifiedOn`.
  Review #1 was ratified 2026-11-29 07:33 SAST and review #7 08:02, both by Thandi Zulu, and the decision's
  `IssuedByChairUserId` is Thandi Zulu (Obs). The boards dropped the line, rightly.
- **A superseded STAR's replacement** is `SupersededByDecisionId`. The certificate's query does not load it today
  (`:217–226`), so it is DATA, marked.
- **The evidence lines are stored text** (`EntrustmentEvidenceLinks.Summary`, written at
  `A/Features/CommitteeDecisions/StartCommitteeReview.cs:341`): "State: Completed; EPA PAED-001; Mini-CEX; rated 5;
  encounter 2026-11-17; updated 2026-11-29 04:06 UTC." The boards reword it: "State:" goes, the tool's short name
  ("Mini-CEX", "CBD", "Direct observation", "MSF", "CCA") goes, and "updated" becomes "as of". Q3 settled the
  rewording at the writer, with the scenario regenerated. "As of" changes the meaning, though (M4).
- **The base URL** is `WombatOptions.BaseUrl` (`A/Common/Options/WombatOptions.cs:8`), joined by `MailRoutes.Absolute`
  (`A/Common/Email/MailRoutes.cs`; "`https://wombat.rcl.co.za` in production"). It is `http://localhost:5080` in
  `appsettings.Development.json` and empty in `appsettings.json`, and the deploy sets `Wombat__BaseUrl`
  (`deploy/README.md:88`; `deploy/verify/drift-check.sh:143` prints it). § 6 Q2 answers what this means.
- **Review states** (`D/CommitteeDecisions/CommitteeReviewState.cs`): Ratified 4, UnderAppeal 5, Final 6, Withdrawn 7.
  Appeal outcomes are Dismissed 2 and Remitted 3 (D51). The replay holds **one real appeal**: Dr Nomsa Mahlangu's
  review #4 was decided Inadequate progress (decision #4), appealed by her on 2026-11-29 07:43 SAST, Remitted 07:43
  SAST, and replaced by decision #6, "Satisfactory with observations", with conditions. The review is now Final. No
  review is UnderAppeal at D, so round 2 draws that state from the rule and the remitted one from Mahlangu's record.
- **The two reviews' order.** Both of Molefe's reviews are scheduled 2026-11-29. "Newest first" needs a tie-break,
  and the brief's own rule says ties are fixed by the data (S3).
- **The data-export summary** is the portfolio with no dates, for a principal holding only the subject's id
  (`I/DataRights/AccessReportBuilder.cs:169–180`), built at download. It prints "Targets as on the trainee's progress
  page on 29 November 2026", so its bytes depend on the download's day (Obs, PyMuPDF). That is why Q8 must record each
  download's hash, not one per request.

## 5. Feasibility in QuestPDF 2026.2.4

Read from the package's own API documentation (`~/.nuget/packages/questpdf/2026.2.4/lib/net10.0/QuestPDF.xml`, Obs).
Rendering behaviour is Inf unless said.

| Need | API | Verdict |
|---|---|---|
| Running header from page 2 (A, B) | `page.Header().SkipOnce()…`; the footer on every page | Yes |
| Page n of m | `TextDescriptor.CurrentPageNumber()`, `TotalPages()` | Yes (today's footer) |
| Contents with page numbers | `TextDescriptor.BeginPageNumberOfSection(name)` against `.Section(name)` on each section's start | Yes |
| Contents entries as links | `.SectionLink(name)` / `TextDescriptor.SectionLink(text, name)` | Yes. Spike: two renders give the same bytes with links and destinations (S11) |
| "(continued)" headings | A `Decoration` whose `Before()` holds a `ShowOnce()` heading and a `SkipOnce()` "(continued)" heading | Yes (Inf) |
| A repeating table header | `Table.Header(…)`, which repeats over a break (observed today, p2) | Yes |
| A row or card kept whole | `PreventPageBreak()`: it moves the element to the next page and still splits it when it is taller than a page. `ShowEntire()` throws `DocumentLayoutException` on an element taller than a page. `EnsureSpace(h)` | Use `PreventPageBreak` for cards (a long free-text answer or 200-word rationale can exceed a page) and for each table row. In a `Table`, keeping a row whole means every cell in it; if that proves awkward, build the list as a `Column` of rows under a `Decoration` header (Inf) |
| C's rail | A `Row` with a `ConstantItem(99)`; the rail head inside the page header | Feasible; no benefit over a table column (§ Summary) |
| Embedded fonts, the mark | `FontManager.RegisterFont` with static TTFs; `Svg(…)` for `wombat-mark.svg` | Yes (S12) |
| Title and language | `DocumentMetadata.Title`; `Language` (en-ZA): reproducible in the brief's spike | Yes |

**Same bytes (T078).** Nothing drawn varies per render. The section page numbers are resolved in layout. The base URL
is configuration (§ 6 Q2). The internal links' destination names are strings Wombat chooses. The spike in S11 shows
it.

## 6. The spec board's six questions, answered

1. **Which structure:** A's portfolio with B's certificate, with S10 (§ Summary).
2. **‹base URL›:** take it from configuration, `Wombat:BaseUrl`, the one value flow 19's mail links already join on
   (`MailRoutes.Absolute`). In production it is `https://wombat.rcl.co.za`, so the footer reads "Check this file at
   https://wombat.rcl.co.za/portfolio/verify with its SHA-256". It is the same in every render, so same-bytes holds.
   Three consequences:
   - the scenario renders must pin it, as the replay app's own value;
   - a change of host changes every later file, though every recorded file still verifies (M3 words this honestly);
   - when it is empty, the PDF should print "Wombat's Verify portfolio export page (/portfolio/verify)" rather than
     a bare path. In production an empty value is a deploy fault: `drift-check.sh` prints the value but does not
     judge it, so the build should make it judge.
   The PDF services need `IOptions<WombatOptions>` (DATA).
3. **Tagging:** settled (Q4). Untagged, with the title and `en-ZA`. A task to propose for PDF/UA-1 with a
   content-derived document id. Nothing drawn depends on tags.
4. **Verify's words for a certificate:** flow 13 does not reopen. The brief's rule covers it: this flow marks
   PROPOSED any change it needs on Verify (brief, header row "Pages around them"; Q8). Round 2 draws Verify's answers
   as PROPOSED boards, each with ids only:
   - **"Certificate verified.** Wombat generated this PDF: its content is byte for byte a certificate Wombat
     recorded." with decision #, trainee id, and downloaded n times;
   - **"Data-export summary verified."** with the request's id;
   - **the certificate's status now** (M2).
   The page's title stays "Verify portfolio export" unless the operator says otherwise (Q12).
5. **"Chair signature on file":** Wombat holds no signature (§ 4). Drop the line, as the boards did, and print what
   is held: "Ratified on 2026-11-29 at 07:33 SAST by Thandi Zulu (chair)" (`RatifiedOn`, `RatifiedByUserId`; DATA).
6. **The audit trail's movers** (Molefe's, from `ActivityTransitions.ActorUserId`; times SAST):

   | Moves | By |
   |---|---|
   | Create and Submit on #12–#17 (06:05–06:06) | Lerato Molefe |
   | Complete #12 (Mini-CEX) and #17 (Direct Observation) | Thandi Zulu |
   | Complete #13 (CBD) | David Naidoo |
   | Complete #14 (DOPS) | Mohammed Patel |
   | Complete #15 (Mini-CEX) | Sarah Botha |
   | Complete #16 (CBD) | Fatima Khumalo |
   | Create and Record on #22, #23 (MSF, 07:17) | Pieter Smit |

   For a person who is erased, the pseudonym shows, and the id only where no name is held (Q2's rule).

## 7. Corrections for round 2

Severity: **M** must (round 2 cannot go out without it), **S** should, **N** nit.

| # | Board(s) | Correction | Sev |
|---|---|---|---|
| M1 | A2, A4–A6, B1, B2, B4–B6, C2, C4–C6; spec § 4 DATA "The level's label beside its number" | **The v11.1 scale's labels are "5", "4", "3b".** "Supervises others", "Unsupervised practice" and "Indirect supervision, reviewed on the trainee's initiative" are the first sentences of the College's descriptions (`EntrustmentLevels` 9–11). "Unsupervised practice" and "Supervises others" are also *labels* on another College's scale (CNSA, levels 16–17), so the compound reads as a second scale. Print the label as stored. On the certificate, print the label and the full description, as today ("Level 5" over "Supervises others. The trainee carries…"). In the portfolio's tables, print the label, with one key under the table per scale used: each level's description, once (Q10). | M |
| M2 | A4/B4/C4 footer and checking line; spec § 4 PROPOSED "Each certificate download is recorded and verifies" | **A verified certificate must not vouch for a decision no longer in force.** Under Q8, the Active PAED-010-at-4 certificate downloaded at 4.35 is a recorded file. After 5.6 it would still answer "verified", though decision #2 was superseded. A certificate, unlike a dated portfolio, states a standing authorisation. PROPOSED: Verify's answer for a certificate also states the decision's status now ("Decision #2 is no longer in force: superseded on 2026-11-29 by decision #18"), by id. The Active certificate's checking line says so: "To check that it is still in force, enter its SHA-256 at ‹base URL›/portfolio/verify." Its statement is in the present tense only together with "as issued on 2026-11-29". Same-bytes forbids printing a download day. | M |
| M3 | A3 and C3 end box ("Exporting the same dates again gives this same file, byte for byte, until the record changes"); B3 "The same file again" row | **False as worded, and the scenario shows it.** The bytes also change with a Wombat release (fonts, layout) or a new base URL. Today's render of Molefe's export (`cf3faf0c…`) differs from the three files the replay recorded (`38b005f2…`, `PortfolioExports` 1–3), with none of her data changed. Drop the sentence, or say only what holds: "Every copy of this file checks the same way. A later export may be a different file, and checks on its own." | M |
| M4 | Every certificate's evidence lines: "… · as of 2026-11-29 06:06 SAST" | **The stored time is the activity's last change when the review was started** ("updated …", `StartCommitteeReview.cs:341`), not the moment of the snapshot. "As of" reads as the snapshot's time. Say "last changed 2026-11-29 06:06 SAST". Keep the rest of the rewording (Q3). It is made at the writer, with the evidence lines regenerated by the replay. | M |
| S1 | A1 "Activities in this file: Encounters from …"; A2 header "Activities 2023-01-15 to 2026-11-29" | **The variants are not drawn:** the data-export summary (no period: "Every activity on record"), a filtered staff export (one end only), and the running and withdrawn programmes' sentences ("is in training year 3"; "The programme was ended without being completed on 27 November 2026"). Round 2 draws each. | S |
| S2 | A1, B1 "Issued by Kgosi Kgari Teaching Hospital" (the portfolio) | **Say which institution issues a portfolio.** It is the same file whoever exports it (5.9–5.12), so not the exporter's. Recommend the institution of the profile whose curriculum is printed (the one the progress section reads). DATA; a trainee with two programmes is a state to name in the spec. | S |
| S3 | A2, B2 "newest first"; C2 "newest first" | **A tie-break.** Both of Molefe's reviews are scheduled 2026-11-29. Order by `ScheduledOn` descending, then `RatifiedOn` descending, then id, so #7 (08:02) precedes #1 (07:33) on every render (brief: "the order of every list is fixed by the data, ties included"). Say the same for STARs (EPA code, then issued, then decision id) and activities. | S |
| S4 | A2, B2, C2 "STARs issued 13, decisions #6 to #18"; the STAR tables' "Decided at review #n" | **DATA not marked.** Both are newly printed. "#6 to #18" assumes a run, so list the decisions or print the count only. | S |
| S5 | A2, B2, C2 "No longer in force" | **Draw the revoked and expired rows too** (Dlamini's PAED-002: "Revoked 2026-11-29 by Refilwe Mokoena"; an expired one from the rule). Give "What happened" one sentence form per status. "Since" for a superseded STAR is the superseding decision's issue day (DATA, as marked). | S |
| S6 | A2 "under appeal (T280)" note; C2 rail note | **Draw the appeal states from the record.** Mahlangu's review #4 has decision #4 appealed (lodged 2026-11-29 07:43 SAST by Nomsa Mahlangu) and Remitted, replaced by decision #6 "Satisfactory with observations" with its conditions. Draw UnderAppeal (none at D) from the rule. Show the appellant by name and the outcome by its D51 word. | S |
| S7 | A1 "Checking this file" box; certificates' checking line marked NEW only | **Mark the certificate's and the summary's verification PROPOSED** wherever it is claimed, not only in the footer: it is true only once Q8 is built. | S |
| S8 | A4–A6 certificate (if any part of A's certificate survives) | **The status's place must not move by state.** A shows it in a banner when not in force but as a mid-page pill when Active. B's field is the fix, and the pick takes it. | S |
| S9 | A2 card, B2 table per review | **The review's ratification by name** ("Ratified 2026-11-29 07:33 SAST by Thandi Zulu"), as on the certificate (§ 6 Q5). It is held and not printed. | S |
| S10 | B4–B6 "What this statement says" last | **Put the institution's sentence directly under the status box.** It is the certifying act. Last, it reads as an afterthought under the evidence. The field table follows it. | S |
| S11 | Spec § 2 "Each entry is an internal link" | **Spike before the build:** a document with `Section`, `SectionLink`, `BeginPageNumberOfSection`, `Language` and the embedded fonts, rendered twice, gives the same SHA-256. | S |
| S12 | Spec § 2 type | **Fonts for the build.** Source Sans 3's OFL reserves the name "Source", so an instance cut from the site's variable WOFF2 is a Modified Version that may not carry the name. Vendor Adobe's published static TTFs unchanged. Fraunces reserves no name, so a static instance at the boards' settings (SemiBold, `SOFT` 0, `WONK` 1) may be cut; keep its OFL text beside it. | S |
| S13 | Spec § 3 C | **If C's rail is kept anywhere,** its running identity in a 99 pt column costs four lines. Do not carry it into A. | S |
| S14 | A3, B3 the audit trail | **Fill By from § 6's table.** Say the rule for an erased person (the pseudonym), and drop "Create" as From "—" only if the operator agrees: the row stays, as drawn, because it records who opened the activity. | S |
| N1 | Spec § 2 "MSF printed once (Q7)"; "Section order (Q2)"; "Statement per status (Q6)" | The spec reuses Q-numbers from the ask's QUESTIONS list, where the operator's Q7 is the footer. Cite the ask's numbers as "ask Q7" or the brief's as "Q7". | N |
| N2 | A1, B1, C1 "Paediatrics, sub-speciality Paediatrics" | A third form of the same pair. Use the product's "Paediatrics / Paediatrics" (flow 19's invitation), or decide one form for all documents. | N |
| N3 | B1 contents "Page 1" for section 1 | It points at the page the reader is on (moot under the pick). | N |
| N4 | A1, C1 commands | Verify also lists PowerShell's `Get-FileHash <file>`. Match the list, or say "the commands are on the page". | N |
| N5 | C4 | The statement prints twice (headline and main column). | N |
| N6 | A4 "Active · in force"; B5 "Not in force · Superseded" | One status word per state, the same word as My authorisations and the register ("Active"; "No longer in force", flow 09), then the detail. | N |
| N7 | A3 last-page note "the mover is held … but not given in this brief" | Moot once § 6's names are used. | N |

## 8. Questions for the operator before round 2

Q1–Q9 are settled. Round 1 raises these:

10. **Q10. How a level reads (M1).** The v11.1 labels are "5", "4", "3b". The words are the College's descriptions.
    *Recommend:* print the label as stored. The certificate prints the full description under it, as today. Each
    portfolio table carries a key under it with one line per level used ("5: Supervises others. The trainee carries
    the responsibility and can supervise juniors in the activity."), drawn from the scale, so nothing is derived.
    *Rejected:* the description's first sentence as a "label" (a rule over the College's free text, and it collides
    with CNSA's real labels). *Rejected:* a new short-name field on `EntrustmentLevel` (College-authored work for a
    print gloss).
11. **Q11. Verify tells a certificate's status now (M2).** *Recommend:* yes, PROPOSED on Verify, by id: "Certificate
    verified. … Decision #2 is no longer in force: superseded on 2026-11-29 by decision #18." Each certificate's
    checking line points to it. *Rejected:* leaving verify silent on status (a superseded or revoked authorisation
    would check as genuine with no warning).
12. **Q12. Verify's title once it checks three kinds.** *Recommend:* keep "Verify portfolio export" and its route.
    Change only the subtitle, PROPOSED: "Check whether a portfolio, a certificate or a data-export summary was produced
    by Wombat, without signing in." Flow 13's page otherwise stands.
13. **Q13. Greyscale.** The ask's STATES ask for every round-2 page once in grey, which would double the round.
    *Recommend:* grey once per distinct element (the title page, a table page, a card page, the five certificate
    states: about 10 boards). The build adds a test that every text colour passes 4.5:1 in luminance.

## 9. Round 2's ask

Fidelity in the pick (A's portfolio frame, B's certificate with S10), with M1–M4, S1–S14, § 6's answers, the
movers' names, and Q10–Q13 as answered. Boards, roughly:

- **Dr Molefe's portfolio, every page** (completed, about 8 pages):
  - the title page with contents and page numbers;
  - STARs in force with the level key, and no longer in force;
  - Progress per EPA, an ended programme over a page break with a row kept whole;
  - committee decisions;
  - activities by type, each instrument's fields: CBD, Direct Observation, DOPS, Mini-CEX, and the MSF activity as
    the one line that points to the section;
  - the MSF section, once;
  - the audit trail with By;
  - the last page.
  About **9**.
- **States** (about **18**):
  - Dr Dlamini running (title page, the running "so far" lines, the revoked PAED-002 under "No longer in force"): 3;
  - Dr du Plessis withdrawn (title page, "No STARs on record" instead of a missing section, a review with
    conditions, a Requested activity whose empty sections say so): 3;
  - Dr Mahlangu's committee section, remitted on appeal, and an UnderAppeal review from the rule: 2;
  - a filtered period against the whole record: 1;
  - a trainee with no programme: 1;
  - an empty section's line: 1;
  - volumes: 1 activity and 200 (contents and an audit page), 16 STARs, 8 reviews, an MSF with every group withheld: 5;
  - a long name and PAED-015's title wrapping, in the header and a table: 1;
  - a row and a card kept whole across a break: 1.
- **The data-export summary** (about **2**): Dr Dlamini's title page marked "Part of Anele Dlamini's data export, Export
  request of ‹day›" (Q8, DATA), and an inner page with its header ("Every activity on record").
- **Certificates** (about **6**): Active with no expiry (PAED-001), Active with an expiry (PAED-010 at 4,
  until 2026-12-19, as at 4.35), Superseded (PAED-010 at 4, replaced by #18), Revoked (PAED-002), Expired (from the
  rule), and a long EPA title (PAED-015) at 3b with its long description.
- **Verify, PROPOSED** (about **3**): a certificate verified and still in force; one verified and no longer in force
  (M2, Q11); a data-export summary verified.
- **Greyscale** (about **10**, Q13).
- **Spec boards** (**2**):
  - the colour and type table, with each colour's token;
  - every heading and fixed sentence by document;
  - every PROPOSED rule and DATA field;
  - the Expects that change, with the files it opened listed first.

**About 50 boards.** It fits one canvas well under flow 16's ceiling of about 200. Drawing every page in grey, as the
ask has it, adds about 30 (about 80).

The ask carries:
- the pick;
- Q1–Q9 as settled, and Q10–Q13 as answered;
- M1–M4 and S1–S14;
- § 2's checked values;
- the movers' names (§ 6);
- the real level labels and their descriptions (`EntrustmentLevels` 6–11);
- Mahlangu's appeal facts (§ 4);
- the base URL's value and its empty-value rule;
- the instruction to list the files it opened from `project/ref/baseline/` first.
