# F20 Wombat's PDFs: the portfolio, the STAR certificate and the data-export summary

**Who and why:** the three documents that leave Wombat. A registrar's portfolio goes to her next employer or to a
committee (5.9–5.12, 5.23), and a credentialing officer with no account checks it on `/portfolio/verify` (5.13, 5.14). A
STAR certificate is the one document per EPA that records what she is entrusted with; the register, My authorisations
and a graduate's My authorisations hand it out (4.35, 4.37, 4.39, 4.42, 5.8, 5.22). A data-export summary
(`portfolio-summary.pdf`) answers a data-subject access request, beside `data-export.json` in the zip (A.1.5). A stranger
reads them, on paper or on screen, with nothing but the file. All three predate the design system: QuestPDF's Material
palette and its bundled Lato, a cover block repeated on every page, a footer a verifier cannot use, untagged files.

Restated 2026-11-30 for T405 (the brief of 2026-09-27 predates flows 01–19). What has changed in and around the PDFs since:
**T312** (`c9d6fe13`) keeps an ended programme's list, so the KGK-001 card on Dr Molefe's record is gone (observed,
`pdf/portfolio-molefe-p2.png` to `-p5.png`); **T366** (`49e7cf5e`) names the revoker on the certificate ("Revoked on
2026-11-29 by Refilwe Mokoena", the South African day, ISO), so T324's PDF line is done; **T369** (`68327c9d`) dropped the
".:" after an MSF prompt (T270's PDF line); **T379** (flow 13, `5cc10c66`) rebuilt Export portfolio and Verify around the
files (the result's "Anyone holding the file can check it on Verify portfolio export.", the verify field's help in
place of T287's placeholder, T313's upper case and every identical export found), and T311 gave a graduate her
certificates and her export; **T319**, **T367** and **T387** (flow 14) made a revoked STAR findable on My authorisations
("No longer in force", 4.42) and rebuilt My data rights around the download. The PDF code itself is unchanged since
T312 (`git log -- src/Wombat.Infrastructure/Reporting`). The scenario's values are the T403 replay's (D = 2026-11-29), and
the baseline is re-rendered from it (§ 2). Code is cited at `edb81722`; `A/` is `src/Wombat.Application/`, `I/` is
`src/Wombat.Infrastructure/`, `R/` is `I/Reporting/`, `W/` is `src/Wombat.Web/Components/Pages/`. Paths to captures are
under `design/baseline/` (gitignored).

| | |
|---|---|
| Decision | **Restructure, with UX in scope** (W-008; BRIEF.md § 4), marked **W** in BRIEF § 8. A PDF is not a page: the frame (first page, running header, footer, section order, how to verify) is the structural question, then each section and each certificate state in it. |
| Frequency and stakes | **Once or a few times per registrar, and very high stakes.** The portfolio and the certificates are the record that leaves Wombat (T310, citing `execution/knowledge/DOMAIN.md:78`: entrustment decisions carry "regulatory and medico-legal weight"). A certificate that reads as an authorisation after it was revoked, or a portfolio a verifier cannot check, fails outside the product, where nobody can ask. |
| Mode | **Wireframe first** for the portfolio's frame (its first page, an inner page with the running header, the last page, the footer, the section order) and for the certificate (Active, Superseded, Revoked), 2–3 variations (BRIEF § 2.3 step 4). Then the pick; then **fidelity for every section and every certificate state**, and the data-export summary; one review round from the boards' text; the operator's decisions; one correction round. |
| Format | A4 portrait (595 × 842 pt), printed (black and white too) or read on a screen. A board draws a page at 794 × 1123 px (1 pt = 1.333 px). |
| Variations | 2–3 frames and certificates (wireframes); then every section and state at fidelity in the picked one |
| People | **Readers:** a credentialing officer at Dr Lerato Molefe's next hospital (anonymous, no account); Prof Nolwazi Mbatha (InstitutionalAdmin, Kgosi Kgari Teaching Hospital, KGK), who reads the portfolio through (5.11); Dr Molefe, who keeps her copies; Dr Anele Dlamini, who holds a revoked certificate and her data export; Dr Kabelo Sithole (SubSpecialityAdmin), who downloads the revoked certificate (4.37); Dr Pieter du Plessis, whose programme was withdrawn. **Producers:** Dr Molefe (her own export, as a registrar and as a graduate), Prof Mbatha and Mr Pieter Smit (Coordinator; staff exports), the certificate's Download on the register and on My authorisations, and the data-rights download. `D` is the replay day: 2026-11-29 in the T403 replay. |
| Runbook steps | 14, pasted verbatim in § 8: 4.35, 4.37, 4.39, 4.42 (`act-4-annual-review.md`); 5.8, 5.9, 5.10, 5.11, 5.12, 5.13, 5.14, 5.22, 5.23 (`act-5-graduation.md`); A.1.5 (`appendix-cross-cutting.md`). Added since the old brief: 4.42 (the trainee's revoked certificate), 5.14 (a tampered copy), 5.22 (a graduate's certificate). Not pasted, but PDF moments too: 5.28 (Dr du Plessis's Export portfolio, offered and not pressed), A.7.12 (verify at 390, flow 13's) |
| Documents | **The portfolio:** `R/PortfolioPdfService.cs` (`ComposeDocument`, `:84–98`; the sections `:100–136`; the data `:139–417`) and its section components in `R/`. **The certificate:** `R/EntrustmentCertificatePdfService.cs` (one page, `:37–63`). **The data-export summary:** the portfolio again, with no dates and a principal holding only the subject's id, built by `I/DataRights/AccessReportBuilder.cs:163–184`. Every render goes through one gate, `R/QuestPdfRenderer.cs` (T200). |
| Pages around them | `/portfolio/export` (+`{TraineeUserId}`), `/portfolio/verify` (flow 13); `/portfolio/authorisations`, `/admin/entrustment-decisions` (flow 09; the graduate's, flow 13); `/account/data-rights` and `GET /account/data-rights/download/{id:guid}` (flow 14). Each is designed by its own flow; this flow designs what the document says, and marks PROPOSED any change it needs on Verify (Q7, Q8). |
| Held | None. The baseline was re-rendered 2026-11-30 from the current code (§ 2). No PDF holds a one-time link, a password or a user id (searched: no GUID in any page's text, 2026-11-30). |
| Depends on | Flow 01's tokens and type; flow 05's ISO dates and progress words (the per-EPA section reads what My progress reads); flow 09's STAR words (statuses, "No longer in force"); flow 13's Export and Verify (the result sentence, the verify help, `PortfolioExport` rows); flow 14's data-export download; flow 18's SAST times; flow 19's voice (Q1: the wordmark alone in mail, the institution named in the body). The design system is **version 58**. |
| Baseline | `design/baseline/pdf/`, gitignored: 8 PDFs and 28 page images (`<name>-p<N>.png`, 110 dpi). **Re-rendered 2026-11-30** from `wombat_scenario_t403` (the T403 replay after Act A, D = 2026-11-29), read-only: a throwaway Infrastructure test (in the session's scratchpad, never committed) called `PortfolioPdfService`, `EntrustmentCertificatePdfService` and `AccessReportBuilder` directly, with "today" pinned to 2026-11-29 10:00 SAST. The services only read; the export command, which records a `PortfolioExport` row, was not called, so no scratch database was needed and no row was written. Pages by PyMuPDF at 110 dpi; every page image opened, scenario names only. Details in § 2. |

**How to run this thread** (BRIEF.md § 2.3 step 4; § 11):
1. **Stage the upload set:** `pwsh design/tools/stage_upload.ps1 -Flow 20`. No file here holds a one-time link, so
   nothing goes to `crop-first/`. Open every staged image.
2. **The canvas** is "Wombat 20" (https://claude.ai/artifact/5ok5a6mEjktv1M683gBrFP) on the Wombat design system
   **v58**, with `tokens.css` written by hand (§ 11, flow 09), the mark copied in (`/_blob/f29388da8410255fcfce6e7446d7e799`)
   **and the baseline** published under `project/ref/baseline/`, keeping the staged paths, before round 1 (§ 11, flow 19).
   Do not send the ask until the canvas lists the baseline.
3. **Answer § 6's Q5–Q8 before round 1**, since they change the frame (Q5 the type, Q6 whose document, Q7 the footer, Q8
   what verifies); the ask carries them as PENDING OPERATOR until answered. Then **send § 1 and § 8 as ONE message**
   (`design/flows/20-pdfs/round-1-ask.txt`). Read `project/canvas.json`'s version before and after: a send can draw
   nothing.
4. **Pick a frame and a certificate,** and say why in a sentence. Then fidelity: every section in § 1's SCREENS 2, the
   states in SCREENS 3–5.
5. **Review the fidelity round from the boards' text** (`Artifact read`): one reviewer on the code (what each section can
   print from what is loaded, what is DATA), one on the cast, the runbook and the determinism rule, one on the tokens,
   contrast and greyscale. Put the decisions to the operator, then ask for one correction round.
6. **Record every round** in `design/flows/20-pdfs/` before moving on.

---

## 1. The ask (paste this first, with § 8 in the same message)

```text
FLOW 20 — Wombat's PDFs: a registrar's portfolio, her STAR certificates, and the summary in her data export

This is flow 20, the last flow of a RESTRUCTURE with UX in scope (design/BRIEF.md § 4). Flows 01–19 designed and built
  every page and every mail: the export and verify pages (flow 13), My authorisations and the STAR register (flow 09),
  the data-rights download (flow 14). No flow has designed a PDF. The three documents were written before the design
  system and print in QuestPDF's defaults: its Material colours and its bundled Lato.
  This round draws 2–3 STRUCTURES of the portfolio's FRAME and of the CERTIFICATE as WIREFRAMES, each with its
  reasoning. I pick before fidelity.
  The runbook steps follow below in this same message. The brand mark is at the URL on the next line: use it, never a
  drawn disc.
  {{MARK_URL}}
  Every person, institution, EPA, date and number comes from this message and the steps below; invent none. Where a
  value is not given, write a bracket ‹…›. Every question of mine below is answered (2026-11-30): draw
  the answer as settled.

THE SCREENSHOTS AND THE STYLESHEET:
  - The files listed under ATTACHED are this canvas's own PROJECT FILES, under project/ref/baseline/ (the same names as
    design/upload/baseline/, copies of design/baseline/); read them from there. Each PDF page is there as a .png at 110
    dpi; two whole PDFs are there too. SAY ON YOUR SPEC BOARD, FIRST, BEFORE DRAWING, which of them you opened (list
    them) and which you could not read, said plainly. If any did not open, draw nothing from memory in its place: write
    a bracket. The pages are today's documents, defects included; they are not the target.
  - Write the round's shared stylesheet as a PROJECT FILE, project/f20r1.css (a file of the project, NOT an asset).
    Every board links ds/wombat/tokens.css, ds/wombat/components/bundle.css, then f20r1.css. A board shows a PAGE: an
    A4 sheet, 794 × 1123 px (595 × 842 pt), white, with its margins drawn, on the board's ground.

GOAL:
  A stranger who receives one of these PDFs can tell, on paper or on screen and without an account: what it is, whose it
  is, who issued it, what it says she is entrusted with and since when, whether it is still in force, how complete it
  is, and how to check that Wombat produced this file. The registrar can read her whole record in it.
  What is wrong today (the attached pages show each):
  - The portfolio's cover block is its page header: institution, "Portfolio Export", name, curriculum, "Paediatrics —
    Paediatrics" and the period repeat on every one of the 11 pages, and the body starts about 38% down each page.
  - The footer reads "Page n of 11 | Generated by Wombat" in 7 pt grey (#9E9E9E, 2.7:1): nothing a verifier can use. A
    PDF cannot print its own SHA-256, and nothing says how to check it.
  - The data-export summary says "Generated by Wombat" too, but nothing records it, so /portfolio/verify answers "No
    matching export found. This hash does not correspond to any PDF generated by this system." for it.
  - Every certificate reads "This certifies that <name> is authorised to perform the following EPA", Superseded and
    Revoked alike. A superseded one does not say what replaced it. The status is its enum word in a colour (orange
    Superseded, 2.7:1). The footer is "Decision #n": no page count, nothing to verify. Its dates are "29 November
    2026" where every screen and mail prints 2026-11-29.
  - The certificate's institution comes from whichever of the trainee's programmes the database returns first, not
    from the panel that issued it (T310).
  - Times print in UTC, labelled or not: "updated 2026-11-29 04:06 UTC" in the certificate's evidence lines, "2026-11-29
    05:17" in the audit trail (07:17 SAST) (T325).
  - The audit trail names no one (who made each move is held and not printed), and opens every activity with a
    "Draft → Draft, Create" row.
  - The MSF prints twice: as two Multi-Source Feedback activities (one per EPA it evidences) and as the aggregate section,
    each naming the campaign "Default MSF (Campaign #1)".
  - The portfolio lists only Active STARs ("15 active entrustment decisions on record."): Dr Dlamini's revoked PAED-002
    and Dr Molefe's superseded PAED-010 appear nowhere in it. A review under appeal drops out (only Ratified or Final
    print).
  - Long rows split across pages with their EPA code left on the page before (PAED-007, PAED-012); an activity's card
    splits the same way.
  - The colours are QuestPDF's Material palette (blue headings, green "2 complete" at 4.1:1), and the type is Lato.
    The files declare no language and are untagged; their titles are "Portfolio Export" and "Statement of Awarded
    Responsibility", naming no one.

AUDIENCE:
  - A credentialing officer or employer, who knows medicine and not Wombat, reading on paper or a screen.
  - Dr Lerato Molefe, a graduate, keeping her record. Prof Nolwazi Mbatha and Mr Pieter Smit, exporting for a committee
    or a move. Dr Anele Dlamini, reading her own data. A committee member reading a registrar's record before a sitting.

THE RULES THE PDFs CARRY TODAY (real rules; the data to draw with):
  - Determinism (T078): the same data gives the same bytes. No "printed at" time, no random id, metadata dates fixed at
    2000-01-01. So Dr Molefe's, Prof Mbatha's and Mr Smit's exports of the same dates are one file, byte for byte
    (5.9, 5.10, 5.12), and verify says "Exported 3 times". A certificate re-downloaded is the same file too.
  - The file name carries the start of its SHA-256: portfolio-<12 hex>.pdf; star-certificate-<EPA>-<decision id>-<8
    hex>.pdf. The data export is data-export-<yyyyMMdd-HHmmss>.zip holding data-export.json and portfolio-summary.pdf.
  - Verification: /portfolio/verify takes a file's SHA-256 (upper or lower case), works signed out, and answers with
    ids, never names: "Export verified. Wombat generated this PDF: its content is byte for byte an export Wombat
    recorded." Only a portfolio export is recorded; a certificate and the summary are not.
  - The portfolio's period cuts activities by encounter date; the STARs, the committee decisions and the MSF are the
    whole record. The data-export summary has no period and reads the subject's own record only.
  - "Progress per EPA" reads My progress's targets: for an ended programme, the list it ended with (T312), with
    "(no longer in use)" after an EPA paused since; for a running one, today's.
  - People by name (the trainee, assessors, the chair, those present, the revoker). An MSF respondent is never named;
    a group under 3 responses is withheld, with one line saying so.
  - Statuses: a STAR is Active, Superseded (a later decision on the same EPA replaced it), Revoked or Expired. A review
    prints when Ratified or Final.

CONTENT (the T403 replay's values, D = 2026-11-29):
  - Kgosi Kgari Teaching Hospital (KGK); College of Paediatricians of South Africa (CPSA); Paediatric EPA Curriculum
    (11.1); Paediatrics / Paediatrics. Panel: Paed Annual Review Panel; chair Thandi Zulu.
  - Dr Lerato Molefe: programme 2023-01-15, completed 2026-11-29, training year 4. 15 active STARs, PAED-001 to PAED-015
    (nine at 5: 001–007, 010, 012; six at 4: 008, 009, 011, 013, 014, 015), each issued 2026-11-29, no expiry. 8
    activities: Case-Based Discussion (Paediatrics) 2, Direct Observation (Paediatrics) 1, DOPS (Paediatrics) 1,
    Mini-CEX (Paediatrics) 2, Multi-Source Feedback (Paediatrics) 2. 2 committee reviews, both ratified 2026-11-29:
    review #1, Annual progression review, Satisfactory Progress; review #7, Pre-graduation review, Graduate (programme
    complete). Present at both: Thandi Zulu (chair), Sarah Botha, David Naidoo, John van Rensburg (external). One MSF
    campaign, Default MSF (campaign #1), 8 responses, evidence for PAED-010 and PAED-012; Consultant 3 and Nurse 3
    shown, the rest withheld.
  - Her export: 2023-01-15 to 2026-11-29, 11 pages, portfolio-cf3faf0c6ce3.pdf (today's render). The staff export is
    byte for byte the same file.
  - Certificates: PAED-001 at 5, Active, no expiry (decision #1, review #1); PAED-010 at 4, Superseded, would have
    expired 2026-12-19 (decision #2, review #1), replaced by decision #18, PAED-010 at 5 (review #7); Dr Dlamini's
    PAED-002 at 3b, Revoked 2026-11-29 by Refilwe Mokoena, reason "Staged on evidence about PAED-001, not PAED-002; to
    be decided again." (decision #5, review #2).
  - Dr Anele Dlamini's data-export summary: programme 2024-01-15, running, training year 3; 6 activities; 1 active STAR
    (PAED-001 at 4); 1 committee review; 16 EPAs (PAED-001 to 015 and KGK's own KGK-001); 8 pages.
  - Dr Pieter du Plessis: programme 2025-01-15, ended without completion 2026-11-27, training year 2; 3 activities; 1
    review (Satisfactory with Observations, with a condition); no STAR; 5 pages.

WHAT FLOW 20 MAY CHANGE, AND WHAT IT MAY NOT:
  May not: determinism (same data, same bytes); who may export or download what; what verify reveals (ids, never
    names); the rules above about whose data a document holds; the pages around the documents (flows 09, 13, 14).
  May: every page's frame (a first page, a running header, a footer, a contents list), the section order, every
    heading and sentence, the certificate's statement per status, what a footer says about verification, the colours
    and type within the tokens, the document's title and language. Mark PROPOSED any rule change (something recorded
    or verified that is not today, a new value printed: DATA). The runbook's Expects change with the words.

SCREENS (the documents), in order:
  1. THE PORTFOLIO'S FRAME (WIREFRAMES, 2–3 structures): its first page (what it is, whose, who issued it, the period,
     the programme's state, how to verify, perhaps a contents list: NEW); an inner page with the running header after
     the first page; the last page; the footer on each (page n of m and what a verifier needs, Q7). The section order.
     Each drawn with Dr Molefe's export.
  2. THE CERTIFICATE (WIREFRAMES, the same 2–3 structures' certificate): Active (PAED-001), Superseded (PAED-010, with
     what replaced it: NEW) and Revoked (Dr Dlamini's PAED-002). A certificate no longer in force must not read as an
     authorisation.
  After the pick, at fidelity in the chosen frame:
  3. Every portfolio section: the summary; Statements of Awarded Responsibility, those in force and (NEW, T319) those
     no longer in force; Progress per EPA (15–16 EPAs, up to 8 periods each, an ended and a running programme);
     Committee decisions (with a review under appeal, NEW, T280); Activities, by type (each instrument's fields, as
     the activity page draws them); Multi-Source Feedback (aggregate only; once, not twice, if the design argues it);
     the audit trail.
  4. The portfolio's states: completed (Dr Molefe), running (Dr Dlamini), withdrawn (Dr du Plessis); a filtered period
     against the whole record; a trainee with no programme; a section with nothing in it.
  5. The certificate's states: Active with no expiry, Active with an expiry (PAED-010 at 4 before it was superseded,
     expiring 2026-12-19), Superseded, Revoked, Expired (no capture: draw it from the rule).
  6. The data-export summary: the same document, marked as part of a data-subject access request (Q8), and verifiable
     or plainly not.

STEPS: 4.35, 4.37, 4.39, 4.42, 5.8, 5.9, 5.10, 5.11, 5.12, 5.13, 5.14, 5.22, 5.23 and A.1.5 (14). Pasted verbatim
  below (Role / Route / Do / Expect). They are the moments a PDF is produced, read or checked. Where an Expect quotes
  today's header or footer (5.11) or the revoked certificate's lines (4.37), that is today's document, not a
  requirement: the design changes them, and the Expect with it. D is the day the story is replayed.

STATES TO SHOW:
  Printed in greyscale (every page of round 2 once in grey); a name, an EPA title (PAED-012's, PAED-015's) and a
  free-text answer long enough to wrap; a table that breaks across a page (its header row repeats; a row is not split
  from its EPA code); a card that would split; data volumes: 1 activity and 200; 1 STAR and 16; 1 committee review and
  8; an MSF section with every group withheld.

REQUIREMENTS FROM KNOWN DEFECTS (each is testable):
  - T310: the certificate names the institution of the panel that issued it (Q1).
  - T142, T324: every person on every PDF by name, never a user id; the audit trail names who made each move (Q2).
  - T312 (done): an ended record prints what it ended with; keep the "(no longer in use)" note.
  - T313, T287 (done on Verify): nothing on a PDF claims it prints its own hash. The footer says how to check the file
    (Q7), and only what /portfolio/verify does.
  - T325: dates on the South African calendar, one format (Q3); every time with its zone ("07:17 SAST"), in the audit
    trail and the certificate's evidence lines; the zip's name on the South African clock.
  - T319: a STAR no longer in force (revoked, superseded, expired) is findable in the portfolio, and its certificate
    says what happened and when, never "is authorised to perform".
  - T280: a review under appeal prints with its state.
  - Determinism (T078): two renders of the same data give the same bytes; no time of printing, no random id. The order of
    every list is fixed by the data, ties included.
  - Contrast: every text colour 4.5:1 on its background, in colour and in greyscale; a status is a word, never a colour
    alone.

QUESTIONS THE DESIGN MUST ANSWER (mine are answered, marked SETTLED):
  1. The frame: a real first page and a slim running header after it, or today's repeated block? Step 5.11 expects
     "every page carries the same header"; the design may change that, and the step's Expect changes with it.
  2. The section order, and whether a contents list earns its place on an 11-page document.
  3. (Mine, Q7) How a reader verifies: SETTLED (my answer, 2026-11-30): every footer reads "Page n of m · Check this
     file at ‹base URL›/portfolio/verify with its SHA-256", and the first page says it in a sentence; no export code.
  4. (Mine, Q8) Whether a certificate and the data-export summary verify too: SETTLED (my answer, 2026-11-30): yes,
     both, worded as the portfolio's (PROPOSED: each download is recorded).
  5. (Mine, Q6) Whose document it is: SETTLED (my answer, 2026-11-30): the institution issues it and heads the first
     page and the certificate; the College is named as whose EPAs and scale these are (DATA); the Wombat mark and
     word, small, in the footer as the system that produced and checks it; no institution logo.
  6. The certificate's statement per status: what an Active one says, and what a Superseded, Revoked or Expired one says
     instead; how a superseded one names what replaced it.
  7. The MSF: once (the aggregate, with the activities pointing to it) or twice as today.
  8. (Mine, Q8) The data-export summary: the portfolio marked "Part of a data-subject access request" with its
     request's day, or a readable rendering of everything in data-export.json. Recommendation: the portfolio, marked.
  9. (Mine, Q5) Type: SETTLED (my answer, 2026-11-30): Source Sans 3 for every word, embedded; Fraunces only for the
     word "Wombat" by the mark; Lato goes.
  10. (Mine, Q3) Dates: SETTLED (my answer, 2026-11-30): ISO (2026-11-29) in every label, table and on the certificate,
     as every screen and mail; a sentence keeps the long date My progress's sentence prints ("29 November 2026").
  11. (Mine, Q2) The audit trail: SETTLED (my answer, 2026-11-30): a "By" column naming who made each move; keep or
     drop the Create row as the design argues.

ASK:
  - Round 1: 2–3 STRUCTURES as wireframes, each with its reasoning: the portfolio's first page, one inner page, its last
    page, and the certificate Active, Superseded and Revoked, each sheet at 794 × 1123. With them, a Spec board
    (FIRST, which files you opened and which you could not; then each structure's frame in reading order, what each
    part holds, NEW marked, PROPOSED and DATA listed, the step Expects that change). Stop and wait for my pick.
  - After the pick: every section and state in SCREENS 3–6 at full fidelity in the chosen frame, and a Spec board: a
    table of every colour and type size used, with the app.css token each colour came from; every heading and fixed
    sentence by document; every PROPOSED rule and DATA field.
  - Mark everything NEW to Wombat. Review each page for contrast, in colour and in greyscale, and for reading order.
  - Ask me before assuming anything the steps leave open.

CONSTRAINTS:
WOMBAT CONSTRAINTS FOR PDF (this flow's own; design/BRIEF.md § 5.1 governs the screens, and only its Content and
  Accessibility lines carry over)
Built by: QuestPDF 2026.2.4 (Community licence) in C#. A fluent layout of pages, each with a header, content and a
  footer; the header and footer can differ on the first page. Inside: columns, rows, tables (a header row repeats on
  each page; a row can be kept whole), text spans, borders, padding, backgrounds, lines, images (an embedded SVG or
  PNG, never fetched) and internal links (a contents list can link its sections). No HTML or CSS: a design comes back
  as pictures and a spec that Claude Code rebuilds as QuestPDF code. Every render goes through one gate (T200).
Page: A4 portrait. Margins today: 40 × 35 pt (portfolio), 50 × 45 pt (certificate). Nothing essential in the outer
  10 mm (28 pt).
Determinism: the same data gives the same bytes (T078). No "printed at" time, no random id, no generation count;
  metadata dates fixed. A value that changes per download (who downloaded it, when) cannot be printed.
Verification: /portfolio/verify takes the file's SHA-256 and answers with ids, never names. A PDF cannot print its own
  hash.
Colours: literal values from app.css :root, each named by its token: --primary-color #2C3E50, --secondary-color
  #2D6CDF, --text-color #333333, --muted-text #686F77, --link-color #0B5CAB, --border-color #DEE2E6 (hairlines only),
  --background-color #F8F9FA, --surface-color #FFFFFF, --header-bg #F1F3F5, --success-color #1A7340 / --success-bg
  #E8F5E9, --warning-color #9A5400 / --warning-bg #FFF8E1, --danger-color #B8322A / --danger-bg #FFF5F5, --info-bg
  #F3F8FF, the dark chrome's gradient #052767 to #3A0647. A new colour is a NEW token with its value. Every text colour
  4.5:1 on its background; legible printed in greyscale; colour never the only signal.
Type: Source Sans 3 (body) and Fraunces (the word "Wombat" only), both OFL, as the design system ships them; embedded
  in the PDF if Q5 says so (else Lato, QuestPDF's default). No remote resources.
Content: people by name, never by user id; states, levels, outcomes and instruments by their labels; dates on the
  South African calendar, one format (Q3); times with their zone; an ended record as it ended; no MSF respondent named.
  Sentence case.
Accessibility: a reading order that follows the visual order; real text, never text as images; a document title that
  names the trainee and the document; the language declared; headings; tables with header rows. QuestPDF 2026.2.4 can
  tag a PDF (PDF/UA-1), but that writes a random document id per render, which breaks determinism (observed): Q4
  decides; draw nothing that depends on tags.

ATTACHED (as project files under project/ref/baseline/): pdf/portfolio-molefe-p1.png, pdf/portfolio-molefe-p2.png,
  pdf/portfolio-molefe-p6.png, pdf/portfolio-molefe-p10.png, pdf/portfolio-molefe-p11.png,
  pdf/star-certificate-molefe-paed001-active-p1.png, pdf/star-certificate-molefe-paed010-superseded-p1.png,
  pdf/star-certificate-dlamini-paed002-revoked-p1.png, pdf/data-export-dlamini-portfolio-summary-p1.png,
  pdf/portfolio-duplessis-withdrawn-p1.png, act-5/5.9-1-molefe-exported.png, act-5/5.13-1-verifier-genuine-verified.png
  (12 key); and the rest of each document's pages (pdf/portfolio-molefe-p3 to -p5, -p7 to -p9;
  pdf/data-export-dlamini-portfolio-summary-p2 to -p8; pdf/portfolio-duplessis-withdrawn-p2 to -p5;
  pdf/star-certificate-molefe-paed010-active-p1.png), two whole PDFs (pdf/portfolio-molefe-own.pdf,
  pdf/star-certificate-dlamini-paed002-revoked.pdf), and the pages around them: act-4/4.37-1-sithole-filter-revoked.png,
  act-4/4.42-1-dlamini-authorisations-after-revocation.png, act-5/5.14-1-verifier-tampered-no-match.png,
  act-5/5.22-8-molefe-authorisations-former-trainee.png, act-5/5.23-2-graduate-file-verified.png,
  act-A/A.1.5-1-dlamini-completed-download.png, states/my-authorisations--expired.png. The PDFs were rendered from the
  current code on 2026-11-30 from the T403 replay's database (D = 2026-11-29); the screens are from the T403 replay.
```

---

## 2. The journey

### The inventory

The three documents as built at `edb81722`, checked against the code and the re-rendered baseline. Each is A4 portrait.

| Document | Built by | Asked for from | Who may ask | File name | Recorded for `/portfolio/verify` | Baseline (`pdf/`) |
|---|---|---|---|---|---|---|
| **Portfolio** | `PortfolioPdfService.GenerateAsync` (`R/PortfolioPdfService.cs:65`); `ComposeDocument` (`:84`) | Export PDF on `/portfolio/export` (her own, a graduate's too, T311) and `/portfolio/export/{TraineeUserId}` (staff: the profile's and the review's "Export Lerato Molefe's portfolio", flow 13) | the trainee or former trainee, and staff who oversee her (`TraineeScopeResolver.MayReadAsync`; the command's `MayExport`) | `portfolio-<12 hex>.pdf` (`:74`) | **Yes.** `A/Features/Reporting/ExportPortfolio.cs:58` adds a `PortfolioExport` row (hash, trainee, exporter, filter, file name) per export | `portfolio-molefe-own.pdf` and `portfolio-molefe-staff.pdf` (one SHA-256, `cf3faf0c…`), pages `portfolio-molefe-p1.png` to `-p11.png`; `portfolio-duplessis-withdrawn.pdf` with `-p1.png` to `-p5.png` (NEW) |
| **STAR certificate** | `EntrustmentCertificatePdfService.GenerateAsync` (`R/EntrustmentCertificatePdfService.cs:37`) | Download on `/admin/entrustment-decisions` (staff, named "Download the certificate of Lerato Molefe's PAED-010 decision, issued `D`"); "Download certificate for PAED-001" on `/portfolio/authorisations`, in force and no longer in force (4.42), a graduate's too (5.22) | the trainee or former trainee, and staff whose scope holds her | `star-certificate-<EPA>-<decision id>-<8 hex>.pdf` (`:60`) | **No** (BRIEF § 7 B10) | `star-certificate-molefe-paed001-active.pdf` (`star-certificate-PAED-001-1-01a483e2.pdf`, the same file 5.22's Actual records), `-molefe-paed010-superseded.pdf`, `-molefe-paed010-active.pdf` (NEW, decision #18), `-dlamini-paed002-revoked.pdf`; one page each, `-p1.png` |
| **Data-export summary** | `AccessReportBuilder.BuildAsync` (`I/DataRights/AccessReportBuilder.cs:38`): the portfolio with no dates, for a principal holding only the subject's id (`:163–184`) | Download on `/account/data-rights`, served by `GET /account/data-rights/download/{id:guid}` (`src/Wombat.Web/Program.cs:900`) as `data-export-<UTC yyyyMMdd-HHmmss>.zip` (`:206`), beside `data-export.json` | the data subject (or a global Administrator), once her Export request is Completed | `portfolio-summary.pdf` inside the zip | **No.** Nothing records it (the builder adds no row), so verify calls it not Wombat's | `data-export-dlamini-portfolio-summary.pdf`, `-p1.png` to `-p8.png` |

**How the baseline was made** (2026-11-30, T405 steps 1–2):
- **The database:** `wombat_scenario_t403`, the T403 replay after Act A (D = 2026-11-29), read in place. The three
  services only read; `ExportPortfolio`, which writes the `PortfolioExport` row, was not called, so no copy of the
  database was needed and none of its rows changed.
- **The renderer:** a throwaway xUnit test in `tests/Wombat.Infrastructure.Tests` (kept in the session's scratchpad,
  never committed), built by `dotnet test` itself, which constructed `ApplicationDbContext` on the replay database and
  called `PortfolioPdfService.GenerateAsync`, `EntrustmentCertificatePdfService.GenerateAsync` and
  `AccessReportBuilder.BuildAsync`, with a `TimeProvider` pinned to 2026-11-29 08:00 UTC (10:00 SAST).
- **Dr Molefe's portfolio,** 2023-01-15 to 2026-11-29, rendered twice: for her own principal (her id only, as a former
  trainee) and for Prof Mbatha's (InstitutionalAdmin at KGK). The two SHA-256s are equal (`cf3faf0c…`), as 5.9–5.12
  require. It is **not** the replay's own file: 5.9–5.12 recorded `portfolio-38b005f270ff.pdf` and 5.23
  `portfolio-b4e542f13e60.pdf`, and none of her activities changed after 5.23 (their `UpdatedOn`, read by SQL). Why
  today's render differs is not traced (inferred: a later step changed something the PDF prints, or the two reviews'
  tied order, § 5).
- **Dr du Plessis's portfolio** (NEW), 2025-01-15 to 2026-11-27, for Prof Mbatha: the withdrawn state, captured for the
  first time.
- **The certificates** by decision id: #1 (PAED-001, Active), #2 (PAED-010 at 4, Superseded), #18 (PAED-010 at 5,
  Active; NEW), #5 (Dr Dlamini's PAED-002, Revoked). #1 is byte for byte the file 5.22's Actual downloaded
  (`star-certificate-PAED-001-1-01a483e2.pdf`).
- **The data export:** `BuildAsync` for Dr Dlamini; the zip held `data-export.json` and `portfolio-summary.pdf`, which
  was kept.
- **The page images:** PyMuPDF 1.27.2 at 110 dpi. Every page image was opened; each holds scenario names only, and no
  page's text holds a GUID. The old set's names are kept (`portfolio-molefe-p<N>.png`), so earlier citations still
  land on the same page of the same document.
- **Tagging (a spike in the same run):** a one-page document with semantic headings and `Language = "en-ZA"` rendered
  twice: without `PDFUA_Conformance` it was byte-identical and carried `/Lang`, but no structure tree; with
  `PDFUA_Conformance.PDFUA_1` it carried a structure tree and `/MarkInfo`, and the two renders differed (a random
  `xmpMM:DocumentID` and trailer `/ID`). QuestPDF's own documentation of the setting: "this setting makes the document
  non-reproducable". Q4.

**What every document shares:** no font set, so QuestPDF's bundled Lato (`EntrustmentCertificateTextLayerTests.
EveryGlyph_IsDrawnFromTheEmbeddedLato`); QuestPDF's `Colors.*` Material palette; fixed metadata (`R/PortfolioPdfService.cs:36–45`,
`R/EntrustmentCertificatePdfService.cs:19–28`): Title "Portfolio Export" or "Statement of Awarded Responsibility",
Author "Wombat", dates 2000-01-01; no `Language` (observed with PyMuPDF: no `/Lang`, no structure tree).

**The portfolio, as printed** (`R/PortfolioPdfService.cs:84–136`; observed, `pdf/portfolio-molefe-p*.png`):

| Part | Component | What it prints |
|---|---|---|
| Page header, every page | `R/CoverPageComponent.cs` | A 60 pt gap (`:13`); the institution (18 pt); "Portfolio Export" (22 pt, blue); the trainee; the curriculum's name (no version); "Paediatrics — Paediatrics"; "Period: 2023-01-15 to 2026-11-29" (left out with no dates); a 40 pt gap and a rule (`:71`). The body starts about 38% down every page |
| Summary | `R/SummaryPageComponent.cs` | Total activities; activities by type ("2 total, 2 complete", the complete count green when above 0, `:42`); committee reviews; MSF and learner-feedback report counts |
| STARs | `R/EntrustmentSummaryComponent.cs` | "15 active entrustment decisions on record." (`:23`); EPA, title, authorised level, issued, expires ("—"). Active only (`R/PortfolioPdfService.cs:322`); the header row repeats over a page break (observed p2) |
| Progress per EPA | `R/EpaProgressSectionComponent.cs` | A paragraph ("The trainee completed the programme on 29 November 2026. Targets as on 29 November 2026 (training year 4). …"; "was ended without being completed, on 27 November 2026" for Dr du Plessis); per EPA its target, each period ("0 of 3, 3 short", "3 of 3 so far, met; 2 at the minimum level when observed"), and its rated observations; "(no longer in use)" after a paused EPA (`:70–74`). A row splits over a page, its code on the page before (observed p3→p4 PAED-007, p4→p5 PAED-012) |
| Committee Decisions | `R/CommitteeSectionComponent.cs` | Per Ratified or Final review (`R/PortfolioPdfService.cs:293`): Review Period, Scheduled, Panel, Type, Status, Decision, Rationale, Conditions, Present (by name), Ratified. Ordered by the scheduled day alone (`:294`): both of Dr Molefe's are 2026-11-29, and the annual review prints first |
| Activities | `R/ActivitiesSectionComponent.cs` | By type, with a count: each activity's `#id`, "State: Completed", "Encounter date: …", and every schema field by its label, section by section (people, EPAs and campaigns named, T199). A card splits over a page (observed p6→p7) |
| Multi-Source Feedback | `R/MsfSectionComponent.cs` | "This section contains aggregate reports only. …"; per released campaign: "Default MSF (Campaign #1)" (`:61`), its kind, total responses, "Evidence for: PAED-010, PAED-012", the coordinator's narrative, each shown group's averages ("Rates the trainee's overall professional performance. Avg 4.0 (3 ratings)") and comments, and the withheld-groups line |
| Appendix — Audit Trail | `R/AuditAppendixComponent.cs` | Type, ID, From, To, Action, Date (`:35–45`): every recorded move, "Draft → Draft, Create" first for each activity, the time as stored UTC with no zone (`:63`). No actor, though each entry carries one (`R/PortfolioPdfService.cs:375`) |
| Footer, every page | `R/IntegrityFooterComponent.cs` | "Page n of m  \|  Generated by Wombat" (`:18`), 7 pt, `Colors.Grey.Medium` #9E9E9E (`:13`) |

**The certificate, as printed** (`R/EntrustmentCertificatePdfService.cs:65–214`; observed, the four `-p1.png`):
- **Header:** the institution (`:69`, from the trainee's first profile, `:248–256`, T310), "Statement of Awarded
  Responsibility" (22 pt blue), "Entrustment Decision", a rule.
- **The statement:** "This certifies that Anele Dlamini / is authorised to perform the following EPA" (`:87–94`), for
  every status.
- **A bordered box:** "PAED-002  Managing common paediatric presentations", "Authorised level: 3b" and the level's
  description in italics.
- **Three columns:** Issued on "29 November 2026", Expires on ("No expiry" or "19 December 2026"), Status: the enum word
  (`:134`) in green, red, orange or grey (`:136–139`).
- **The body:** Rationale; Evidence summary: each snapshot line, "Mini-CEX (Paediatrics) #1 — State: Completed; EPA
  PAED-001; Mini-CEX; rated 4; encounter 2026-11-19; updated 2026-11-29 03:54 UTC." (the text is written when the review
  is started, `A/Features/CommitteeDecisions/StartCommitteeReview.cs:341`); Issued by: "Panel: Paed Annual Review Panel",
  "Committee review: #2", "Chair: Thandi Zulu"; a rule over "Chair signature on file".
- **Revoked only:** a red box, "REVOKED", "Revoked on 2026-11-29 by Refilwe Mokoena" (`:192`, T366), "Reason: …".
- **Superseded:** nothing says it was replaced, or by what.
- **Footer:** "Decision #5" (`:202–214`): no page count, no verification line.

### The journey

One line per step, in play order. The full steps are in § 8.

| Step | Document | Who does what | What the document must let its reader see |
|---|---|---|---|
| 4.35 | Certificate (PAED-010 at 4, Active, expiring `D+20`) | Prof Mbatha downloads it from the register | The institution, the trainee, the EPA, the level, issued and expires, the rationale, the evidence, who issued it |
| 4.37 | Certificate (PAED-002, Revoked) | Dr Sithole downloads the revoked one | That it is no longer in force: when, by whom (by name) and why |
| 4.39 | Certificate (PAED-001, Active) | Dr Molefe downloads her own | As 4.35, with no expiry |
| 4.42 | Certificate (PAED-002, Revoked) | Dr Dlamini reads "No longer in force" and its Download | The same revoked certificate, from the trainee's side |
| 5.8 | Certificate | Dr Molefe keeps one before she graduates | A file she can hand on: `star-certificate-PAED-001-<id>-<8 hex>.pdf` |
| 5.9, 5.10, 5.12 | Portfolio | Dr Molefe, Prof Mbatha and Mr Smit export the same dates | The same file byte for byte, whoever exports it |
| 5.11 | Portfolio | Prof Mbatha reads it through | Today: the same header and footer on every page (Q1 of § 1 changes it); the sections in order |
| 5.13, 5.14 | Portfolio | A verifier checks the genuine file, its upper-case hash and a tampered copy | How to check the file, from the document itself (Q7) |
| 5.22 | Certificate | Dr Molefe, a graduate, downloads PAED-001 again | The same file as 5.8's |
| 5.23 | Portfolio | Dr Molefe exports as a graduate | That she completed the programme on `D`; a new file that verifies |
| A.1.5 | Data-export summary | Dr Dlamini downloads her data export | Her whole record, and what the document is (Q8) |

## 3. States to design

28 page images and 8 PDFs in `design/baseline/pdf/` (§ 2).

The table is the baseline before the build. Re-captured after it from the T405 replay (2026-12-01), with two new files
(`portfolio-molefe-running`, `star-certificate-molefe-paed010-2-active`): `20-pdfs/replay-baseline.md`.

| Capture | What it shows |
|---|---|
| `pdf/portfolio-molefe-p1.png` | The repeated header block, the Summary (green "n complete"), the STAR table's start |
| `pdf/portfolio-molefe-p2.png` | The STAR table's end (its header repeated); Progress per EPA's paragraph, "The trainee completed the programme on 29 November 2026"; PAED-001 and 002 (no KGK-001 card: T312) |
| `pdf/portfolio-molefe-p3.png` to `-p5.png` | Progress per EPA, eight periods each; rows split over the page; the Committee Decisions section starts at p5's foot |
| `pdf/portfolio-molefe-p6.png` | The annual review's decision and the pre-graduation review; Activities begins (a card split to p7) |
| `pdf/portfolio-molefe-p7.png` to `-p9.png` | Activities by type, each field by its label; the two MSF activities (p9) |
| `pdf/portfolio-molefe-p10.png` | The Multi-Source Feedback section (groups, comments, the withheld line); the audit trail begins |
| `pdf/portfolio-molefe-p11.png` | The audit trail: unlabelled UTC, no actor, a Create row per activity |
| `pdf/portfolio-duplessis-withdrawn-p1.png` to `-p5.png` | NEW. A withdrawn programme: "ended without being completed, on 27 November 2026", training year 2, no STAR section, a review with Conditions, a Requested activity with empty sections |
| `pdf/star-certificate-molefe-paed001-active-p1.png` | Active, level 5, no expiry |
| `pdf/star-certificate-molefe-paed010-active-p1.png` | NEW. Active, level 5, the decision that superseded #2 |
| `pdf/star-certificate-molefe-paed010-superseded-p1.png` | Superseded in orange, "Expires on 19 December 2026", still "is authorised to perform", nothing naming #18 |
| `pdf/star-certificate-dlamini-paed002-revoked-p1.png` | Revoked: the statement unchanged, the red box, "by Refilwe Mokoena", the reason; its evidence lines are about PAED-001 (the story's mis-staging) |
| `pdf/data-export-dlamini-portfolio-summary-p1.png` to `-p8.png` | A running programme (training year 3): no period, "Targets as on the trainee's progress page on 29 November 2026", counts "so far; 2 more by 30 November 2026", KGK-001, one active STAR (the revoked PAED-002 absent) |
| `act-5/5.11-1-portfolio-summary-stars.png`, `-2-portfolio-committee-decisions.png`, `-3-portfolio-pre-graduation.png` | A replay's own export at 5.11 (2026-11-05, the same code) |

Where the documents are produced and checked (screens, T403 replay): `act-5/5.9-1-molefe-exported.png` (the result
sentence), `act-5/5.13-1-verifier-genuine-verified.png`, `act-5/5.14-1-verifier-tampered-no-match.png`,
`act-5/5.23-2-graduate-file-verified.png`, `act-4/4.37-1-sithole-filter-revoked.png`,
`act-4/4.42-1-dlamini-authorisations-after-revocation.png` ("No longer in force", its Download),
`act-5/5.22-8-molefe-authorisations-former-trainee.png`, `act-A/A.1.5-1-dlamini-completed-download.png`,
`states/my-authorisations--expired.png` (an expired STAR's card, staged in an earlier states pass, its dates 2026-10-12 to -14).

Not captured, so design them from the requirements:
- **An expired certificate:** no STAR in the story reaches its expiry (PAED-010's was superseded first).
- **An Active certificate with an expiry:** PAED-010 at 4 was Active with "Expires on 19 December 2026" from 4.27 to 5.6;
  the baseline holds it only as Superseded.
- **A trainee with no programme,** and a period with no activities.
- **The STARs no longer in force** in the portfolio (T319); **a review under appeal** (T280); the MSF printed once.
- **Volume:** 200 activities, 8 reviews, every MSF group withheld.

## 4. Attach

Paths are relative to `design/baseline/`. Every file was opened for this brief on 2026-11-30: the PDFs' pages hold
scenario names only; the screens hold no password, token or one-time link (the verify answers show user ids by design,
flow 13).

**Key screenshots (attach these first, with § 1):**
1. `pdf/portfolio-molefe-p1.png`: the repeated header, the summary, the STAR table
2. `pdf/portfolio-molefe-p2.png`: an inner page: the same header, the STAR table's end, Progress per EPA
3. `pdf/portfolio-molefe-p6.png`: committee decisions and the first activity
4. `pdf/portfolio-molefe-p10.png`: the MSF section and the audit trail's start
5. `pdf/portfolio-molefe-p11.png`: the last page: the audit trail
6. `pdf/star-certificate-molefe-paed001-active-p1.png`: an Active certificate
7. `pdf/star-certificate-molefe-paed010-superseded-p1.png`: a Superseded one that still certifies
8. `pdf/star-certificate-dlamini-paed002-revoked-p1.png`: a Revoked one
9. `pdf/data-export-dlamini-portfolio-summary-p1.png`: the data-export summary's first page
10. `pdf/portfolio-duplessis-withdrawn-p1.png`: a withdrawn programme's first page
11. `act-5/5.9-1-molefe-exported.png`: the export's result, which promises verification
12. `act-5/5.13-1-verifier-genuine-verified.png`: what Verify answers

**As the chat asks:**
- The rest of the portfolio: `pdf/portfolio-molefe-p3.png`, `pdf/portfolio-molefe-p4.png`, `pdf/portfolio-molefe-p5.png`,
  `pdf/portfolio-molefe-p7.png`, `pdf/portfolio-molefe-p8.png`, `pdf/portfolio-molefe-p9.png`.
- The rest of the data-export summary: `pdf/data-export-dlamini-portfolio-summary-p2.png`,
  `pdf/data-export-dlamini-portfolio-summary-p3.png`, `pdf/data-export-dlamini-portfolio-summary-p4.png`,
  `pdf/data-export-dlamini-portfolio-summary-p5.png`, `pdf/data-export-dlamini-portfolio-summary-p6.png`,
  `pdf/data-export-dlamini-portfolio-summary-p7.png`, `pdf/data-export-dlamini-portfolio-summary-p8.png`.
- The rest of the withdrawn portfolio: `pdf/portfolio-duplessis-withdrawn-p2.png`, `pdf/portfolio-duplessis-withdrawn-p3.png`,
  `pdf/portfolio-duplessis-withdrawn-p4.png`, `pdf/portfolio-duplessis-withdrawn-p5.png`.
- The superseding certificate: `pdf/star-certificate-molefe-paed010-active-p1.png`.
- The whole PDFs, if it can read them: `pdf/portfolio-molefe-own.pdf`, `pdf/star-certificate-dlamini-paed002-revoked.pdf`.
- The pages around the documents (flows 09, 13, 14 designed them): `act-4/4.37-1-sithole-filter-revoked.png`,
  `act-4/4.42-1-dlamini-authorisations-after-revocation.png`, `act-5/5.14-1-verifier-tampered-no-match.png`,
  `act-5/5.22-8-molefe-authorisations-former-trainee.png`, `act-5/5.23-2-graduate-file-verified.png`,
  `act-A/A.1.5-1-dlamini-completed-download.png`, `states/my-authorisations--expired.png`.

That is 12 key files and 27 more: 39 (`stage_upload.ps1 -Flow 20` staged 39 on 2026-11-30, none to `crop-first/`).

**Do not attach:** `pdf/portfolio-molefe-staff.pdf` (byte for byte `pdf/portfolio-molefe-own.pdf`); the other three
certificates' and the summary's PDFs (their pages are attached); the 5.11 captures (`act-5/5.11-*`, the same code as
the re-rendered pages, from another replay's data).

## 5. Known problems this design must solve

"Observed" is seen in a capture or the re-rendered baseline; "code" is read in the source and not rendered; "inferred"
is neither. Code is cited at `edb81722`.

| Task | What it means for the design | Evidence |
|---|---|---|
| **T310** (P3, queued) | Q1. **Still true (code):** the certificate's institution is the trainee's first `TraineeProfile`, unordered, unfiltered (`R/EntrustmentCertificatePdfService.cs:248–256`); the issuing panel's (`DecisionPanel.InstitutionId`, `src/Wombat.Domain/CommitteeDecisions/DecisionPanel.cs:16`) is loaded (`:224–225`) and unused. Right in the scenario only because each trainee has one profile. | code; `pdf/star-certificate-*-p1.png` read KGK |
| **T324** (P3, queued; the PDF half) | Q2. **Fixed** for the certificate by T366 (`49e7cf5e`): "Revoked on 2026-11-29 by Refilwe Mokoena" (`:241–246`, `:280`). **Still true:** the audit trail names nobody (the actor is loaded, `R/PortfolioPdfService.cs:375`, and printed nowhere, `R/AuditAppendixComponent.cs:35–45`). | `pdf/star-certificate-dlamini-paed002-revoked-p1.png`; `pdf/portfolio-molefe-p11.png` |
| **T325** (P3, queued; the PDF half) | Q3. **Fixed:** the revocation's day, South African and ISO (T366, `:284–287`). **Still true:** the evidence lines' "updated 2026-11-29 04:06 UTC" (stored text, written at `A/Features/CommitteeDecisions/StartCommitteeReview.cs:341`); the audit trail's unlabelled UTC "2026-11-29 05:17" for 07:17 SAST (`R/AuditAppendixComponent.cs:63`); the zip's name on the UTC clock (`I/DataRights/AccessReportBuilder.cs:206`). The certificate's dates are "29 November 2026" (`:122`, `:127`) where the rest prints ISO. | `pdf/star-certificate-*-p1.png`, `pdf/portfolio-molefe-p11.png` |
| **T312** (done, `c9d6fe13`) | **Gone:** the KGK-001 card on Dr Molefe's record; an ended programme reads `EndedCurriculumJson`. Keep "(no longer in use)" (`R/EpaProgressSectionComponent.cs:70–74`). | `pdf/portfolio-molefe-p2.png` to `-p5.png` (no KGK-001) |
| **T313**, **T287** (done on Verify, flow 13 `5cc10c66`) | **Gone:** verify refused an upper-case hash and picked one of several identical exports; its placeholder promised a hash in the footer. The field's help now reads "The file's SHA-256: 64 hexadecimal digits, computed on your computer from the PDF you were sent. …" (`W/Portfolio/VerifyExportWords.cs:19–20`). **Still true:** the PDF's footer says nothing of verification (`R/IntegrityFooterComponent.cs:18`). | `act-5/5.13-1…`, `pdf/portfolio-molefe-p1.png` |
| **T319** (done for the pages and mail; T367, T387) | **Gone on the page:** My authorisations lists a revoked STAR under "No longer in force" with its certificate (4.42). **Still true in the PDF:** the portfolio lists Active STARs only (`R/PortfolioPdfService.cs:322`): Dr Dlamini's revoked PAED-002 is absent from her own summary, Dr Molefe's superseded PAED-010 from hers; and every certificate still "certifies" (`R/EntrustmentCertificatePdfService.cs:87–94`). | `pdf/data-export-dlamini-portfolio-summary-p1.png`, `pdf/star-certificate-*-superseded-p1.png` |
| **T280** (P3, queued; the PDF half) | **Still true (code):** a review under appeal drops out: only Ratified or Final print (`R/PortfolioPdfService.cs:293`). | code |
| **T270** (P3, queued; the PDF half done by T369) | **Gone:** "performance.: Avg" (`R/MsfSectionComponent.cs:155–165`, `Labelled`). | `pdf/portfolio-molefe-p10.png` |
| **T311** (done, T379) | **Gone:** a graduate could not download her certificates or export. 5.22 downloads PAED-001 as a graduate; 5.23 exports. | `act-5/5.22-8…`, `act-5/5.23-2…` |
| Not filed (still true; observed) | **The header block repeats on every page** and the body starts about 38% down each (`R/PortfolioPdfService.cs:94`; `R/CoverPageComponent.cs:13–71`). | every `pdf/portfolio-*-p*.png` |
| Not filed (still true) | **The data-export summary does not verify,** though its footer says "Generated by Wombat": `AccessReportBuilder` records no `PortfolioExport` row, so verify answers "No matching export found." (observed 2026-09-27; the code is unchanged, `I/DataRights/AccessReportBuilder.cs:163–184`). Q8. | `pdf/data-export-dlamini-portfolio-summary-p1.png` |
| Not filed (still true; code) | **A failed summary is dropped silently:** a bare `catch` (`I/DataRights/AccessReportBuilder.cs:181`) with no log; the zip then holds only the JSON, and the download says nothing (flow 14 left the PDF to this flow). | code |
| Not filed (still true; observed) | **A certificate no longer in force still certifies,** and a Superseded one does not say what replaced it (decision #18 at 5). | `pdf/star-certificate-molefe-paed010-superseded-p1.png` |
| Not filed (still true; observed) | **Contrast:** the footer's #9E9E9E is 2.7:1, "Superseded" in #F57C00 2.7:1, "n complete" in #388E3C 4.1:1, on white (computed). | `pdf/portfolio-molefe-p1.png`, `pdf/star-certificate-*-superseded-p1.png` |
| Not filed (still true; observed) | **Untagged, no language, a title naming no one** (`R/PortfolioPdfService.cs:38`, `R/EntrustmentCertificatePdfService.cs:21`; PyMuPDF: no `/Lang`, no `StructTreeRoot`). Q4. | the PDFs |
| Not filed (still true; code) | **The institution's brand is loaded and never drawn** (`R/PortfolioPdfService.cs:159–163`, `:403`; no component reads `PortfolioData.Brand`). Q6. | code |
| Not filed (still true; observed) | **The MSF prints twice:** two Multi-Source Feedback activities (one per EPA) and the aggregate section, both "Default MSF (Campaign #1)". | `pdf/portfolio-molefe-p9.png`, `-p10.png` |
| Not filed (still true; observed) | **The audit trail names no actor and opens each activity with "Draft → Draft, Create".** | `pdf/portfolio-molefe-p11.png` |
| New (observed) | **Rows and cards split from their heading:** a Progress per EPA row continues on the next page with its EPA code left behind (PAED-007, p3→p4; PAED-012, p4→p5); an activity's card splits (p6→p7). | `pdf/portfolio-molefe-p3.png` to `-p7.png` |
| New (code; inferred risk) | **An order with ties:** reviews are ordered by their scheduled day alone (`R/PortfolioPdfService.cs:294`); both of Dr Molefe's are 2026-11-29, so their order is the database's. Two exports of the same data could differ in bytes if a plan changes (inferred, not observed). Today's render of her export differs from both files the replay recorded, with no activity of hers changed since (observed; cause not traced). | `pdf/portfolio-molefe-p5.png`, `-p6.png` |
| New (observed) | **"So far" on an ended programme:** Dr Molefe's and Dr du Plessis's current semester reads "0 of 3 so far" and "3 of 3 so far, met" though the programme has ended; the paragraph's rule ("A period that has not ended by 29 November 2026 shows its count so far") is the reader's only clue. | `pdf/portfolio-molefe-p2.png`, `pdf/portfolio-duplessis-withdrawn-p1.png` |
| **Gone since the old brief** | The KGK-001 card (T312); the revoker's user id (T366); "performance.:" (T369); verify's upper case and placeholder (T313, T287 via flow 13); a graduate's certificates and export (T311). | — |

## 6. Questions for the operator

**Answered 2026-11-30: Q1–Q9 all taken as recommended ("ok").** The ask states them as settled.
**The pick and Q10–Q13 (round 1's assessment) taken as recommended, 2026-11-30 ("yes"):** A's portfolio (a title page,
a one-line running header from page 2) with B's certificate, the institution's sentence moved up under the status box
(S10); Q10 the level label as stored, with a key of the scale's descriptions under each table; Q11 Verify states a
certificate's status now; Q12 "Verify portfolio export" kept, only its subtitle changed (PROPOSED); Q13 greyscale once
per distinct element (about ten boards). The spec board's six answered as the assessment's § 6 does (`Wombat:BaseUrl`;
untagged with a title and `en-ZA`; Verify's answers drawn as PROPOSED boards; no signature held, "Ratified on … by Thandi
Zulu (chair)"; the replay's movers by name). Round 2's ask (`20-pdfs/round-2-ask.txt`) states them as settled.

Each with a recommendation. **Q5–Q8 are needed before round 1** (they change what every frame draws; the ask carries
them as PENDING OPERATOR until answered); Q1–Q4 and Q9 before the build. The canvas answers the rest (§ 1's
QUESTIONS 1, 2, 6, 7).

1. **Q1. (T310; fold in?)** *Recommendation:* yes. The certificate names the institution of the panel that issued it
   (`decision.IssuedByCommitteeReview.Panel.InstitutionId`), the `TraineeProfile` read goes, and the comment is
   corrected; T310's test (two profiles, either insertion order) comes with it. Nothing changes on the drawing for KGK.
2. **Q2. (T324's PDF half)** The certificate's revoker is already named (T366). *Recommendation:* close T324's PDF line,
   and fold in the rest of "every person named": the audit trail gains a "By" column with each move's actor by name
   (loaded today, never printed), the id only where no name is held. *Rejected:* leaving the actor out (the trail is the
   record of who did what).
3. **Q3. (T325's PDF half, and the date format)** *Recommendation:* fold in. Every time on the South African clock with
   "SAST" (the audit trail; the evidence lines, whose stored text is re-worded where `StartCommitteeReview` writes it,
   the scenario's rows regenerated by the replay, "nothing is live"); the zip's name on the South African clock. Dates
   ISO (2026-11-29) in every label, table and on the certificate, as every screen and mail (flow 05; flow 19's Q5),
   while a sentence keeps the long date My progress's sentence prints ("completed the programme on 29 November 2026",
   `QuotaText.LongDate`, shared with the page). *Rejected:* "29 November 2026" on the certificate (one document, two
   formats).
4. **Q4. (Tagging and language)** QuestPDF 2026.2.4 writes a structure tree only under `PDFUA_Conformance.PDFUA_1`, and
   that writes a random document id per render: the same data would no longer give the same bytes (observed, § 2), so
   5.10 and 5.12 ("identical byte for byte") and verify's "Exported 3 times" would break. *Recommendation:* now, declare
   the language (`Language = "en-ZA"`: reproducible, observed) and a title naming the trainee and the document, keep the
   reading order and real text, and tag nothing; propose a task to try PDF/UA-1 with the document id set from the content
   after rendering (untested). *Rejected:* PDF/UA-1 now (it breaks determinism, T078).
5. **Q5. (Type)** *Recommendation:* embed the design system's faces, both under the SIL Open Font License 1.1
   (`src/Wombat.Web/wwwroot/fonts/SourceSans3-OFL.txt`, `Fraunces-OFL.txt`), which permits embedding in documents and is
   GPLv3-compatible to ship: Source Sans 3 for every word, Fraunces for the word "Wombat" only. Vendored as static TTF
   instances with their OFL texts in Infrastructure, since the site's files are variable WOFF2 and whether QuestPDF
   2026.2.4 reads those is not checked; `EveryGlyph_IsDrawnFromTheEmbeddedLato` becomes the new faces' test.
   *Rejected:* keep Lato (a third face the product uses nowhere else).
6. **Q6. (Whose document)** *Recommendation:* the institution issues it: "Kgosi Kgari Teaching Hospital" heads the
   portfolio's first page and the certificate; the College is named as whose EPAs and scale these are ("EPAs and
   entrustment scale of the College of Paediatricians of South Africa", DATA: read through the curriculum); the Wombat
   mark (embedded, from `wwwroot/brand/wombat-mark.svg`) and the word "Wombat", small, in the footer as the system that
   produced it and checks it. `InstitutionBrand` stays undrawn, as on every screen and mail (flow 19's Q1). *Rejected:*
   the Wombat wordmark heading the document (it is the institution's record, not the software's).
7. **Q7. (How a reader verifies)** *Recommendation:* every footer reads "Page n of m · Check this file at
   ‹Wombat:BaseUrl›/portfolio/verify with its SHA-256" (DATA: the base URL reaches the PDF services), and the first page
   says in a sentence what the check proves; no export code. *Rejected:* a short code printed in the PDF (one tied to the
   export breaks same-bytes; one derived from the content cannot be printed inside it).
8. **Q8. (What verifies)** *Recommendation:* the certificate and the data-export summary verify as the portfolio does
   (PROPOSED, DATA: each download records its file's hash with its kind; verify answers "Certificate verified" or
   "Data-export summary verified", with ids), and their footers say so. The summary is the portfolio, marked on its first
   page "Part of Anele Dlamini's data export, Export request of ‹day›" (DATA: the request reaches the builder), and a
   failed summary is logged, not swallowed. *Rejected:* printing "not registered for verification" on the summary (a
   document Wombat produced that Wombat cannot vouch for).
9. **Q9. (What the build folds in)** *Recommendation:* Q1 (T310), Q2, Q3 (T325's PDF half), T280's PDF half (a review
   under appeal prints with its state), T319's portfolio half (the STARs no longer in force listed, each with its
   status and day), Q4's language and title, Q5's fonts, Q7 and Q8 (with Verify's words, flow 13's page, PROPOSED), a
   fixed order for every list (ties broken by id), rows kept with their heading. Leave PDF/UA-1 to its own task (Q4) and
   the institution's logo out (Q6).

## 7. Acceptance

A flow is done when BRIEF.md § 9's four checks hold. For this flow:

- **The tests pass** (all six suites, never with `--no-build`). They include `Reporting/PortfolioPdfServiceTests`,
  `EntrustmentCertificateTextLayerTests`, `PortfolioEpaProgressTests`, `CommitteeSectionDecisionLineTests`,
  `MsfSectionPromptColonTests`, the `ActivitiesSection*Tests` (the text layer); `ConcurrentPdfRenderingTests`
  (determinism under concurrency); `PdfRenderingTests` (Architecture: one render gate);
  `ExportPortfolioCommandHandlerTests`, `DownloadEntrustmentCertificateTests`, `DownloadAccessReportQueryHandlerTests`;
  `Portfolio/VerifyExportPageTests` (Web). **Added:** a text test per document and per certificate state that every
  person is named and no GUID prints, that the footer or first page says how to verify, that a certificate no longer in
  force does not say "authorised", and that two renders of the same data give the same bytes; T310's two-profile test;
  the colours used equal app.css's tokens (a `ContrastTests`-style check of every pair); the fonts' glyph test.
- **Replay the PDF steps** on a fresh database (`tools/scenario-replay.ps1 create|publish|start wombat_scenario_t405`):
  § 8's 14. Every Expect holds. **Rewrite the steps that change:** 5.11 (the header and footer), 4.35, 4.37, 4.39, 5.8
  (the certificate's words and dates), 5.13, 5.14, 5.23 and A.1.5 if Q7 or Q8 change verification, and A.1.5's zip name
  (Q3). Search the runbook for the words that change ("Portfolio Export", "Generated by Wombat", "This certifies",
  "Decision #", "Page n of m").
- **Checks the design adds:** each document opened at 100% and in greyscale; PyMuPDF reads its `/Lang` and title; two
  exports of the same dates are one file; every page's text holds no GUID.
- **Re-capture `design/baseline/pdf/`** by § 2's method, keeping every name in § 3; compare them with the chosen boards,
  in colour and in greyscale; `check_baseline_paths.py` at missing 0.

## 8. The runbook steps, verbatim (sent with § 1, in the same message)

These are pasted from `execution/knowledge/scenario-paediatrics/` (`act-4-annual-review.md`, `act-5-graduation.md`,
`appendix-cross-cutting.md`; Role, Route, Do and Expect only), as the T403 replay left them (2026-11-29). `D` is the
replay day and `J` the latest 15 January on or before it (README § How to play). Where a step quotes today's header,
footer or certificate lines, that is today's document (§ 1, STEPS). Since T405's lane W (2026-12-01) the Expects are as
built, re-pasted by `design/tools/sync_verbatim_steps.py`, and Step 5.14a is new; the Actual lines stay the T403
replay's until step 6.

```text
Step 4.35 — Prof Mbatha reads the issued STARs (act-4-annual-review.md:1036)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: / → /admin/entrustment-decisions
Do: Open Entrustment decisions from the menu, under Reviews. Download Dr Molefe's PAED-010 certificate, and keep the
  file: Step 5.14a verifies it. Filter by trainee "Molefe" and press Show.
Expect:
  - **The page:** lit in her menu, with no trail: a list her menu offers since T376 (flow 12, F10; Home's Quick links,
    its only way in until then, are gone). Its subtitle reads "Issued Statements of Awarded Responsibility across the
    programme."
  - **The list:** captioned "Issued STARs (entrustment decisions) · 5 shown"; five rows, all Active, issued `D`, newest
    issued first and then by STAR number, descending (one day's ties; T366, F1):
    - Dlamini: PAED-002 `3b`, PAED-001 `4`.
    - Molefe: PAED-012 `5`, PAED-010 `4` expiring `D+20`, PAED-001 `5`.
    - Each row is headed by its trainee (the row's header), its EPA in the next column. Every date is ISO.
    - Expires reads "—" where none was set.
    - Each Issued carries "review #n" under its date, a link to the review named "Open review #n" (T366, S7, M9).
    - Each row offers Download and Revoke, named by the decision: "Download the certificate of Lerato Molefe's PAED-010
      decision, issued `D`" (T239).
  - **The certificate PDF** (R3-C02, T405), `star-certificate-PAED-010-2-<8 hex digits>.pdf`, one page, reads Kgosi
    Kgari Teaching Hospital, "Statement of Awarded Responsibility" and "STAR #2" (never "Decision #"):
    - its status box first: "Active", "In force from `D` until `D+20`, its last day, as issued." and "Later changes are
      not shown here; check the file to see its status now." (Q17);
    - under "What this statement says": "As issued on `D`, Kgosi Kgari Teaching Hospital certifies that Lerato Molefe
      is entrusted with PAED-010, Leading and operating within a clinical team, at level 4, until `D+20`, its last
      day." (M2, csN9);
    - the fields: Trainee Lerato Molefe; EPA "PAED-010 · Leading and operating within a clinical team"; Level `4` with
      its description under it; "EPAs and entrustment scale" reading "College of Paediatricians of South Africa (CPSA)
      · Paediatric EPA Curriculum (11.1) · CPSA Paediatric Entrustment Scale v11.1" (csN3: her own curriculum);
      Issued `D`; Expires `D+20`; Issued by "Kgosi Kgari Teaching Hospital · Paed Annual Review Panel · committee
      review #1"; Ratified "`D` at hh:mm SAST by Thandi Zulu (chair)", the time of Step 4.27's ratification; the
      rationale as stored;
    - Evidence, two lines (T26): "Direct Observation (Paediatrics) #17 · Completed · EPA PAED-010 · rated 5 ·
      encounter `D−4` · last changed `D` hh:mm SAST", the time of Direct Observation #17's last move, and "Multi-Source
      Feedback (Paediatrics) #22 · Recorded · EPA PAED-010 · no rating recorded · encounter `D` · last changed `D`
      hh:mm SAST", the time of the MSF record's last move (Step 3.46's release);
    - no checking line under the fields (T18), and the footer "Page 1 of 1 · Check this file at
      ‹base URL›/portfolio/verify with its SHA-256" with the Wombat mark;
    - no "This certifies", no "is authorised to perform" and no "Chair signature on file". Its title in the file's
      properties is "Lerato Molefe · STAR #2 · PAED-010 at level 4" (T21).
  - **The filter** applies on Show (T366, F9) and leaves Molefe's three rows: the caption "… · 3 shown", a status line
    "3 shown" for a screen reader (S11), and Clear filters beside Show.

Step 4.37 — Dr Sithole reads the list and what must be decided again (act-4-annual-review.md:1155)
Role: SubSpecialityAdmin — Dr Kabelo Sithole
Route: /admin/entrustment-decisions → /committee/decisions-due
Do: Open Entrustment decisions from the menu. Set Status to Revoked and press Show, then to Active and press Show.
  Download the revoked certificate. Then open Decisions due, read the count, set Status to "Every status", press Show,
  and open By EPA.
Expect:
  - **The menu:** Entrustment decisions is lit on its page, with no trail (T358, R2-Menus m5).
  - **Filtered:** Revoked leaves Dlamini's PAED-002, with its line "Revoked `D` at hh:mm SAST by Refilwe Mokoena: …";
    Active leaves four rows.
  - **The revoked certificate** (R3-C04, T405), `star-certificate-PAED-002-5-<8 hex digits>.pdf`, reads "STAR #5",
    then its status box first: "Revoked · no longer in force" (the differing word first, dsS3 b), "Revoked on `D` at
    hh:mm SAST by Refilwe Mokoena." (the time of Step 4.36's revocation on the South African clock, T366 G6; who
    revoked it by name, T142, T324), "Reason: Staged on evidence about PAED-001, not PAED-002; to be decided again."
    and "This statement no longer authorises anything." Its statement reads "This statement recorded the committee's
    decision to entrust Anele Dlamini with PAED-002, Managing common paediatric presentations, at level 3b from `D`,
    with no expiry; it was revoked on `D` and no longer authorises anything." (csS15), never "authorised to perform".
    Ratified reads "`D` at hh:mm SAST by Thandi Zulu (chair)", the time of Step 4.29's ratification. Under the fields
    stands its checking line, "To check that Wombat produced this certificate, enter its SHA-256 at
    ‹base URL›/portfolio/verify, without an account." (A9). There is no "REVOKED" stamp.
  - **Decisions due:** Dlamini's PAED-002 reads "Revoked: re-decide". Its detail reads "STAR #n, issued for `<P>`, was
    revoked. Schedule a review to decide it again." Its one action is Schedule (C3).
  - **By EPA:** PAED-002 reads Decided 0, Not decided 4 and To schedule 1.
  - **Count, default filter:** "71 of 75 decisions due in `<P>` shown."

Step 4.39 — Dr Molefe reads her STARs and downloads a certificate (act-4-annual-review.md:1232)
Role: Trainee — Dr Lerato Molefe
Route: / → /portfolio/authorisations
Do: From her Home's My authorisations card, Open My authorisations. Download the PAED-001 certificate.
Expect: Home's My authorisations card reads "2 at or above · 1 below · 12 with no decision, of 15 EPAs" and lists one
  STAR, "PAED-010 — Leading and operating within a clinical team", a link to its EPA's page, with "4, below training
  year 4's level of 5 · expires `D+20`" under it; its footer is Open My authorisations (T355). My authorisations, under
  the trail Home › My progress › My authorisations, is subtitled "The Statements of Awarded Responsibility (STAR) the
  committee has issued you, and their certificates." In force holds three cards, by EPA code, each with its Authorised
  level, Issued `D` and the committee's rationale: PAED-001 and PAED-012 at `5`, and PAED-010 at `4`.
  - PAED-001 and 012 read "No expiry".
  - PAED-010 reads the date `D+20`, with the badge "Expires in 20 days", counted on the South African calendar (T325).
  Each Download certificate is named by its EPA: "Download certificate for PAED-001", "… PAED-010" and "… PAED-012"
  (F4). There is no "No longer in force" section. The PAED-001 certificate (R3-C01, T405) reads "STAR #1" and its
  status box "Active", "In force from `D`, with no expiry, as issued." and "Later changes are not shown here; check the
  file to see its status now."; Ratified "`D` at hh:mm SAST by Thandi Zulu (chair)", the time of Step 4.27's
  ratification; and its two evidence lines, Mini-CEX (Paediatrics) #12 and Case-Based Discussion (Paediatrics) #13,
  each "… · last changed `D` hh:mm SAST", the time of that activity's last move on the South African clock (T26).

Step 4.42 — Dr Dlamini reads what stands after the revocation (act-4-annual-review.md:1338)
Role: Trainee — Dr Anele Dlamini
Route: / → /portfolio/authorisations → /committee/my-reviews → /committee/my-reviews/{ReviewId:int}
Do: From her Home's My authorisations card, Open My authorisations. Then open My committee reviews and view her review.
Expect: In force holds one card, PAED-001 at `4`, "No expiry". No longer in force, a table, holds the revoked PAED-002
  (T366, F2; T367): Level `3b`, Status Revoked, Since `D`, Why "Revoked by Refilwe Mokoena: Staged on evidence about
  PAED-001, not PAED-002; to be decided again.", and Download, named "Download certificate for PAED-002 (revoked)"
  (F4). Her review's page reads Ratified, and its decision Satisfactory Progress with its rationale and "Present:
  Thandi Zulu (chair), David Naidoo, Sarah Botha". The agenda still reads Decided with "STAR #4." on PAED-001 and "STAR
  #5." on PAED-002, because it records what the sitting did.

Step 5.8 — Dr Molefe reads her final review and keeps a STAR certificate (act-5-graduation.md:319)
Role: Trainee — Dr Lerato Molefe
Route: /committee/my-reviews → /committee/my-reviews/{ReviewId:int} → / → /portfolio/authorisations
Do: Open My committee reviews and view the pre-graduation review. Then open My authorisations from her Home's card (its
  Open My authorisations), and download the certificate for PAED-001.
Expect: The pre-graduation review is listed above the Act 4 annual review (T366, F1), as Pre-graduation, Ratified,
  Graduate (programme complete). The two Views are named "View the `<P>` review before Paed Annual Review Panel,
  Pre-graduation" and "…, Annual progression" (M1). Her review's page, "`<P>` pre-graduation review", shows:
  - the review type, "Pre-graduation review";
  - the decision and its rationale;
  - who was present: "Present: Thandi Zulu (chair), David Naidoo, Sarah Botha, John van Rensburg (external)", and
    under it the same summary of what ratifying issued as Step 5.6's (T363);
  - an agenda in which each of its thirteen EPAs reads Decided, with its STAR number, #6 to #18.
  The lodge block is offered, and she lodges no appeal. My authorisations holds 15 cards, each with its level, Issued
  `D` and "No expiry", and no "No longer in force" section: a superseded STAR is not listed. The certificate downloads
  as `star-certificate-PAED-001-<id>-<8 hex digits>.pdf`.

Step 5.9 — Dr Molefe exports her portfolio (act-5-graduation.md:354)
Role: Trainee — Dr Lerato Molefe
Route: /portfolio/export
Do: Open Export portfolio from the menu. Check that the dates read her programme start, `J−3y`, and `D`, and export
  the PDF.
Expect: Export portfolio is lit in her menu and the page draws no trail (F4). It is headed "Export portfolio", under
  "A PDF of your portfolio for the dates you choose: your progress, your STARs, your committee's decisions and your
  activities.", and opens with the dates already set:
  - From date `J−3y`, with "Your programme started on `J−3y`.";
  - To date `D`, with "Today, on the South African calendar." (T325: never the server's date).
  Nothing under the dates says that the same dates give the same file (T405, Q18: the sentence is gone).
  After Export PDF the result stands above the form and takes the focus: "**Your portfolio exported:
  portfolio-<12 hex digits>.pdf.** The download should start automatically. Anyone holding the file can check it on
  Verify portfolio export.", where Verify portfolio export is a plain link to `/portfolio/verify`. The file downloads
  under that name. Its first page (R3-P01, the running form) reads "On <`D`>, Lerato Molefe is in training year 4 of
  the programme, which started on <`J−3y`>." (M1, the days written long), and "Record as on `D`" first in its facts
  (A1). Record it: Steps 5.10 and 5.12 must produce the same one.

Step 5.10 — Prof Mbatha exports Dr Molefe's portfolio from her programme (act-5-graduation.md:387)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/trainees → /admin/trainees/edit → /portfolio/export/{TraineeUserId}
Do: Open Trainees and Dr Molefe's profile from Current trainees (its Edit, named "Edit Lerato Molefe's profile"). Press
  "Export Lerato Molefe's portfolio" in the page's header, and export with the dates the page opens on (`J−3y` and `D`).
Expect: The profile, "Lerato Molefe's programme", offers "Export Lerato Molefe's portfolio" in its header (F1). It
  opens the staff export, `/portfolio/export/<her user id>` (ExportTraineePortfolio), with Trainees lit:
  - the trail "Home › Trainees › Lerato Molefe's programme › Export portfolio", its third crumb a link back to her
    profile (M4);
  - the h1 and tab "Export Lerato Molefe's portfolio", under "Kgosi Kgari Teaching Hospital · Paediatric EPA
    Curriculum (11.1) · Training year 4";
  - From date `J−3y`, with "Lerato Molefe's programme started on `J−3y`.", and To date `D`, with "Today, on the South
    African calendar.".
  After Export PDF: "**Lerato Molefe's portfolio exported: portfolio-<12 hex digits>.pdf.** The download should start
  automatically. Anyone holding the file can check it on Verify portfolio export.", focused. The file has the same name
  as Dr Molefe's and is identical to it byte for byte. Compare the two with `fc /b`, or by their SHA-256.

Step 5.11 — Prof Mbatha reads the portfolio (act-5-graduation.md:417)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: n/a
Do: Open the PDF from Step 5.10 and read it through.
Expect: Page 1 is the title page (R3-P01, the running form), with no running header:
  - Kgosi Kgari Teaching Hospital, "PORTFOLIO", Lerato Molefe and "Paediatric EPA Curriculum (11.1) · Paediatrics /
    Paediatrics";
  - the running sentence "On <`D`>, Lerato Molefe is in training year 4 of the programme, which started on
    <`J−3y`>." (M1);
  - the facts, "Record as on `D`" first (A1), then Programme dates "From `J−3y` · Running · training year 4",
    Activities in this file "Encounters from `J−3y` to `D`", Not limited by the period "STARs, committee decisions and
    Multi-Source Feedback" (csN1), EPAs and entrustment scale "College of Paediatricians of South Africa (CPSA) · CPSA
    Paediatric Entrustment Scale v11.1", and Issued by Kgosi Kgari Teaching Hospital;
  - Contents, six sections, each with its count and its page: "1 Statements of Awarded Responsibility (STARs) · 15 in
    force on `D`, 1 no longer in force", "2 Committee decisions · 2 reviews", "3 Progress per EPA · 15 EPAs, as on `D`",
    "4 Activities · 9, in 6 instruments", "5 Multi-Source Feedback · 1 campaign, 8 responses" and "6 Audit trail · 25
    moves on the 9 activities, and who made each" (8, 5, 22 and 8 before T170's Step 3.17a);
  - "Checking this file", with the commands for Windows, macOS and Linux, "Every copy of this file checks the same way.
    A later export may be a different file, and checks on its own." and "Wombat's Verify page names people by their
    user ids, not by name; Kgosi Kgari Teaching Hospital can say whose they are." (M3 a).
  Every later page carries one running header, "Lerato Molefe · Portfolio · Kgosi Kgari Teaching Hospital", with
  "Activities `J−3y` to `D`" at its right. Every footer reads "Page n of m · Check this file at
  ‹base URL›/portfolio/verify with its SHA-256", with the Wombat mark and no generation time. The sections, in order:
  - "1 · Statements of Awarded Responsibility", its lead "Statements of Awarded Responsibility (STARs) are the
    committee's decisions about what the registrar is entrusted with. Each has its own certificate."; "In force on `D`
    (15)", a row per STAR (#1, #3 and #6 to #18) with its EPA, title, level by its label, Issued `D`, "No expiry" and
    "Decided at" review #1 or #7, then the key "Levels (CPSA Paediatric Entrustment Scale v11.1)" with levels 5 and 4;
    "No longer in force (1)", its lead "STARs that were superseded, revoked or passed their expiry stay on the record.
    None of them authorises anything.": STAR #2, PAED-010, 4, Superseded, since `D`, "Superseded by STAR #18, issued
    `D`, at level 5. Issued `D` at review #1; it would have expired on `D+20`.", then its own key "Levels (CPSA
    Paediatric Entrustment Scale v11.1)" with level 4 only.
  - "2 · Committee decisions", "Each ratified review of this record, newest first, with its status on `D` and any
    appeal against it." (A2): "Pre-graduation review · review #7", Ratified, "Graduate (programme complete)", its
    rationale, Panel, Review period, Scheduled, Present "Thandi Zulu (chair), David Naidoo, Sarah Botha, John van
    Rensburg (external)" (the chair, the members by name, the external member: T25), Self-assessment "Self-Assessment
    and Learning Plan (Paediatrics) #24 · Signed off · dated `D−1` · Mentor: Mohammed Patel" (T170), Ratified "`D` at hh:mm SAST by
    Thandi Zulu (chair)", the time of Step 5.6's ratification, and "STARs issued 13: STAR #6, #7, …, #18"; then
    "Annual progression review · review #1", Satisfactory Progress, the same Self-assessment and Present lines, Ratified "`D` at hh:mm SAST
    by Thandi Zulu (chair)", the time of Step 4.27's ratification, and "STARs issued 3: STAR #1, #2, #3".
  - "3 · Progress per EPA", its lead the running paragraph, "Targets as on the trainee's progress page on <`D`>
    (training year 4). Each period's count is every encounter credited in that whole semester or academic year, newest
    period first, back to the one containing <`J−3y`>, …"; each EPA with its target and its periods, newest first, a
    current period not yet met reading "… so far; ‹n› more by `<Y>`-12-31" (ISO, M4), December included (T429); the
    levels' key at the end.
  - "4 · Activities", "Every activity with an encounter from `J−3y` to `D`, by instrument, each in its state on `D`."
    (A2): each instrument "‹name› · ‹n›", each card "#n · Completed · encounter ‹date›" with its form's sections and
    people by name; the two MSF records one line each, "#22 · Recorded · encounter `D` · evidence for PAED-010 · the
    campaign's report is in section 5, page ‹p›" and #23 for PAED-012; the self-assessment's card, "#24 · Signed off ·
    encounter `D−1`" (T170); the levels' key at the end (T6).
  - "5 · Multi-Source Feedback", once: the lead "This section holds aggregate reports only. No respondent is named;
    comments are listed without attribution." (M2), "Default MSF · campaign #1" with its window, Closed, Released by
    Pieter Smit, Responses 8 and Evidence for PAED-010, PAED-012, the coordinator narrative, then Consultant and Nurse,
    each "Average ‹x› of 5 (3 ratings)" (A3), and "Respondent groups with fewer than 3 responses are not shown, to
    protect the respondents' anonymity."
  - "6 · Audit trail", "Every move on the activities in this file, in the order made, and who made it.": Activity, #,
    From, To, Action, By (a name) and When (`D` hh:mm SAST); then the end box, "End of the portfolio", "This is the
    portfolio of Lerato Molefe, issued by Kgosi Kgari Teaching Hospital: the activities with encounters from `J−3y` to
    `D`, and the whole record of STARs, committee decisions and Multi-Source Feedback. This file has ‹m› pages.",
    "Every copy of this file checks the same way at ‹base URL›/portfolio/verify." and "A later export may be a
    different file, and checks on its own."
  The replay records the page count and the contents' page numbers (M4): no board gives them.

Step 5.12 — Mr Smit reproduces the export (act-5-graduation.md:527)
Role: Coordinator — Mr Pieter Smit
Route: /committee/reviews → /committee/reviews/{ReviewId:int} → /portfolio/export/{TraineeUserId}
Do: Open Committee reviews and Dr Molefe's pre-graduation review ("Lerato Molefe · 2026 S2", Pre-graduation). Press
  "Export Lerato Molefe's portfolio" in the review's header, and export with the dates the page opens on.
Expect: The review page offers "Export Lerato Molefe's portfolio" in its header, apart from "Lerato Molefe's progress"
  in its subtitle (F1), because a coordinator of her institution oversees her (T079, T101; the export command's own
  check, `MayExport`). The staff export opens with Programme trainees lit, the trail "Home › Programme trainees › Lerato
  Molefe › Export portfolio" (its third crumb her programme page, `/programme/trainees/<her profile id>`; M4, Q27), the
  h1 "Export Lerato Molefe's portfolio", the subtitle and dates as in Step 5.10. The result names the file as there: the
  same name as those from Steps 5.9 and 5.10, identical to both byte for byte.

Step 5.13 — A verifier checks the genuine PDF (act-5-graduation.md:550)
Role: Anonymous — a credentialing officer at Dr Molefe's new hospital
Route: /portfolio/verify
Do: In a private window, without signing in, open the verification page. Compute the SHA-256 of the PDF that Dr Molefe
  sent (`certutil -hashfile <file> SHA256`, or `sha256sum`, both of which print it in lower case), enter it and press
  Verify. Do the same for Mr Smit's copy. Then verify the same hash in upper case, as PowerShell's `Get-FileHash`
  prints it.
Expect: The page works signed out, as a static page, under the signed-out bar: the brand and Sign in, and no menu. It
  reads "Check whether a portfolio, a certificate or a data-export summary was produced by Wombat, without signing
  in." (Q12); its field, "Content hash (SHA-256)", has no
  placeholder and the help "The file's SHA-256: 64 hexadecimal digits, computed on your computer from the PDF you were
  sent. Upper or lower case, and spaces or line breaks in it, are accepted.", over the commands for Windows, macOS and
  Linux. Verifying loads the page's own address with the hash in it (`?hash=…&check=1`). The answer stands above the
  form and takes the focus: "**Export verified.** Wombat generated this PDF: its content is byte for byte an export
  Wombat recorded.", then:
  - First generated `D` hh:mm SAST, the time of Step 5.9's export on the South African clock, never UTC (T325);
  - Exported "3 times, the last on `D` hh:mm SAST" (Steps 5.9, 5.10 and 5.12 made the same file);
  - Trainee and First exported by, both Dr Molefe's user id, never a name (DESIGN: the anonymous page must not disclose
    a name), under "People are shown by their Wombat user ids, never by name. The institution that issued the
    document can say whose they are." (M3 b: one note for every kind);
  - Filter `J−3y` to `D`;
  - File, the name that all three downloads carry.
  Mr Smit's copy has the same SHA-256 and gets the same answer. So does the hash in upper case, kept in the field as
  typed (T313).

Step 5.14 — The verifier checks a tampered copy (act-5-graduation.md:595)
Role: Anonymous — a credentialing officer at Dr Molefe's new hospital
Route: /portfolio/verify
Do: Change one byte in a copy of the PDF, compute the copy's SHA-256 and verify it. Then press Verify with only spaces
  in the field.
Expect: The tampered copy gets, above the form and focused, "**No matching file found.** This hash does not
  correspond to any PDF generated by this system. One changed byte changes the whole hash: check that it was computed
  from the file you were sent." (csS11: the same words for every kind of file). The press with only spaces gets no
  answer: "Enter the content hash to check." stands under the field, which is marked invalid, names the refusal first
  and takes the focus (`autofocus`, N4, N15). Neither leads to an error page.

Step 5.14a — The verifier checks a STAR certificate that is no longer in force (act-5-graduation.md:615)
Role: Anonymous — the credentialing officer of Step 5.13
Route: /portfolio/verify
Do: In a private window, without signing in, compute the SHA-256 of the PAED-010 certificate that Prof Mbatha
  downloaded at Step 4.35 (`star-certificate-PAED-010-2-<8 hex digits>.pdf`, the file the replay keeps), enter it and
  press Verify.
Expect: The answer stands above the form and takes the focus: "**Certificate verified.** Wombat generated this PDF: its
  content is byte for byte a certificate Wombat recorded." Under it a warning alert: "**STAR #2 is no longer in
  force.** Superseded by STAR #18, issued `D`." (Q11, Q16: the file is genuine, and its STAR's status is today's, not
  the file's). Then:
  - STAR, "#2";
  - Trainee, Dr Molefe's user id;
  - First downloaded, `D` hh:mm SAST, the time of Step 4.35's download on the South African clock (T325);
  - Downloaded, "Once", or "‹n› times, the last on `D` hh:mm SAST" if a later step downloaded the same file (the
    replay records which);
  - File, `star-certificate-PAED-010-2-<8 hex digits>.pdf`;
  - under them, "People are shown by their Wombat user ids, never by name. The institution that issued the document can
    say whose they are." (M3 b).
  Never a name, and never a reason. The page's subtitle reads as in Step 5.13.

Step 5.22 — What a graduate can no longer open (act-5-graduation.md:875)
Role: Former trainee (no role; a trainee record) — Dr Lerato Molefe
Route: /committee/my-reviews → /committee/my-reviews/{ReviewId:int} → /portfolio/authorisations → /msf/my-reports → /access-denied → /activities/new → /access-denied
Do: Open My committee reviews from her menu, and View the pre-graduation review. Then type the addresses of My
  authorisations and MSF reports in turn, and then the address of the new-activity page.
Expect: My committee reviews opens (T403, Q18: its policy is `TraineeOrFormerTrainee`, as My progress's) from her menu,
  lit, with no trail (B1), listing Dr Molefe's two reviews newest first: the pre-graduation review, Ratified, Graduate
  (programme complete), then the annual progression review, Ratified, Satisfactory Progress, each with View. So the
  link in Step 5.6's mail still opens. The pre-graduation review opens under "Home › My committee reviews", Ratified,
  and its Appeal section offers no lodge block, no reason box and no Lodge appeal, only "Only a registrar in training
  can lodge an appeal." (T403, B2: lodging still needs the Trainee role). MSF reports opens (T404: its policy is
  `TraineeOrFormerTrainee`, as My progress's, so the link in the report-released mail still opens after graduation),
  under "Home › My progress" with My progress lit, listing the one released report of Step 3.47, Default MSF, with View;
  View opens it under "Home › My progress", as Step 3.47 showed it.
  My authorisations opens (T379, Q3: its policy is `TraineeOrFormerTrainee`, as My progress's), under "Home › My
  progress › My authorisations" with My progress lit: In force holds the 15 cards as in Step 5.8, each with "Download
  certificate" named for its EPA, and PAED-001's certificate downloads as it did there.
  Nothing offers Dr Molefe an activity to file: there is no menu link and no dashboard action, and the new-activity
  page reads the same "You cannot open this page" when its address is typed. Only a registrar whose programme is running
  files (D55); the create refuses anyone else too.

Step 5.23 — Dr Molefe exports her portfolio as a graduate (act-5-graduation.md:910)
Role: Former trainee (no role; a trainee record) — Dr Lerato Molefe
Route: / → /portfolio/export → /portfolio/verify
Do: Open Export portfolio from her menu (or Home's card), check that the dates read `J−3y` and `D`, and export. Then
  press the result's Verify portfolio export and verify the new file's SHA-256.
Expect: Export portfolio is in her menu and lit on the page, which draws no trail (Q2, F4). It admits her, because the
  portfolio is her own (`MayReadAsync`). From reads `J−3y` with "Your programme started on `J−3y`.", and To her last
  day, `D`, with "Your last day in the programme.". The result reads "**Your portfolio exported:
  portfolio-<12 hex digits>.pdf.** …" with a new name. Its first page (R3-P01, the completed form) reads "Lerato
  Molefe completed the programme on <`D`>, in training year 4.", with "Record as on `D`" and Programme dates "`J−3y`
  to `D` · Completed · training year 4" in its facts, and its "Progress per EPA" says "The trainee completed the
  programme on <`D`>.", so the content differs from Steps 5.9 to 5.12. The rest reads as in Step 5.11, but that a
  current period not met reads "… so far", with no "more by" (the programme has ended). The new
  file verifies: First generated `D` hh:mm SAST, Exported "Once", the same Trainee and First exported by (her user
  id), Filter `J−3y` to `D`, and its own file name. The earlier file still verifies too.

Step A.1.5 — Dr Dlamini downloads the export (appendix-cross-cutting.md:186)
Role: Trainee — Dr Anele Dlamini
Route: /account/data-rights → /account/data-rights/download/{id:guid} → /portfolio/verify
Do: Reload My data rights and download the completed request. Then, signed out in a private window, compute the
  SHA-256 of `portfolio-summary.pdf` from the zip and verify it at `/portfolio/verify`.
Expect: The row reads Completed (the badge green) with its answer, "Approved on `D`: “Identity confirmed; export
  released to the data subject.”", and nothing names who decided (Q5, T319; R3-M04). It offers Download, named
  "Download the export of the Export request made ‹its time›" (N12); Withdraw is gone.
  - The browser saves `data-export-<date>-<time>.zip`, its name on the South African clock (Q3).
  - It holds `data-export.json`: schema version 4, with her profile, every activity she is the subject or author of,
    her committee reviews, the MSF campaigns about her, her progress by semester, every audit entry of hers, live and
    archived, each saying whether it was archived (T277), and the files Wombat recorded about her, each with its kind
    (T405: a STAR certificate's download is recorded too, so Step 4.37's of her revoked PAED-002 certificate is listed
    as a StarCertificate). It validates against `src/Wombat.Infrastructure/DataRights/data-export.schema.json`.
  - It also holds `portfolio-summary.pdf` (R3-D01), whose first page reads "PORTFOLIO · DATA EXPORT", Anele Dlamini,
    "On <`D`>, Anele Dlamini is in training year 3 of the programme, which started on <`J−2y`>." and "Part of Anele
    Dlamini's data export: the Export request made `D` hh:mm SAST. It is the data-export summary of the whole record,
    with no period, beside data-export.json in the same download." (hh:mm the time of Step A.1.2's request), with
    "Record as on `D`" first in its facts and Activities in this file "Every activity on record". Its contents read "4
    Activities · 5, in 3 instruments" and "6 Audit trail · ‹n› moves on the 5 activities, and who made each" (the
    replay records the counts the file has, M5); Mini-CEX #28 is not in it (Dr Dlamini files it at Step A.7.1, after).
  - Verify portfolio export answers its hash, above the form and focused: "**Data-export summary verified.** Wombat
    generated this PDF: its content is byte for byte a data-export summary Wombat recorded." (Q8, R3-V03), then
    Request, the request's id; Data subject, Dr Dlamini's user id; Downloaded, `D` hh:mm SAST, the time of this
    download; File, "portfolio-summary.pdf, in data-export-<date>-<time>.zip"; and "People are shown by their Wombat
    user ids, never by name. The institution that issued the document can say whose they are." (M3 b). Never a name.
  - An email told Anele Dlamini of the decision at A.1.3; none is sent on download.
```
