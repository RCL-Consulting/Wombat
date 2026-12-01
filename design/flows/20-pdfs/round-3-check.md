# Flow 20 round 3: the check

Round 3 (canvas "Wombat 20", page "Round 3", saved flat in `round-3/project/`: 64 boards + `f20r3.css` + `canvas.json`) was checked item by item against `round-3-ask.txt`, 2026-12-01. The ask holds **132 rows**: M1-M6 (6), Q14-Q23 (10), T1-T27 (27, each its own row), cdS1-cdS14 (14), cdN1-cdN14 (14), csS1-csS17 (17), csN1-csN12 (12), dsS1-dsS6 (6), dsN1-dsN9 (9), A1-A10 (10), and seven rows for the board list, the DECLINED list, the PROPOSED list, the stylesheet, and the check, Spec and Steps boards. The designer's own check boards (R3-0-check, -check-2) were not trusted: each claim was re-derived from the board markup.

**Counts: 132 rows, done 123, partly 8, not done 1, regressions 4** (listed below; none changes a sheet value, a name, a date, a count or a pronoun).

**Not rendered, not measured.** This check rendered no board (the boards link `ds/wombat/` and a `support.js` that `round-3/project/` does not hold). Every pixel and pt figure on the boards ("328 pt of 509", "0 overflow", "677 pt of 702", "6 pt over", "Liberation Mono drew") is the canvas's own: not rendered. Recomputed from files: the colour ratios (12.63, 3.80, 3.84, 1.30), the lumas (83, 95, 89, 243, 130, 51), every text diff R2 to R3 (all 58 twins), the sheet-markup diff of every twin, the f20r3.css diff against f20r2.css, and the title, chip, footer, link, mark and bracket checks over all 64 files.

Method. Python stdlib scripts (python -I) in the session scratchpad: text extraction of every board and its R2 twin with a line diff; a sheet-markup tag diff; regex checks for links, mark, Consolas, gendered pronouns, retired phrases, chips by board, "Page n of m" and brackets in `id`/`for`/`aria-*`; a CSS diff; the Spec and Steps boards read whole.

## Verdict

Every sheet change in the 54 redrawn boards traces to an item, and the three new boards (X05b, X07d, G11) are as the ask draws them. The defects are in the Steps board, in the PROPOSED chips, and in the check board's own claims. **Not done:** cdN13. **Partly:** M5, csS7, csS8, dsS2, dsS3, and the PROPOSED, check and Steps rows. No gendered pronoun of the design's own (the only "her" are the stored rationale and an MSF comment on C02, C03, C05, G03, G05, G07, G08, G10, P03, P10), no invented value, no bracket filled from memory.

## Items

| Item | Status | Boards checked | Evidence |
|---|---|---|---|
| M1 | Done | P01, D01, U01, X01-X03, X07a; P02, D02, X07b; P03, D02, U02, M01, M02, X05; Spec § 9 | "Record as on" + ISO day (X02/X03/X07a "‹YYYY-MM-DD›"); contents "(STARs) · 15 in force on 2026-11-29, 1 no longer in force"; "In force on 2026-11-29 (15)"; D01 "On 29 November 2026, Anele Dlamini is in training year 3 …"; M02 "has not decided it on 2026-11-29."; the added "A match shows the file is unchanged …" on all seven title pages (X07d for X07a); Spec § 9 rule line exact. |
| M2 | Done | P09, X06; Spec § 9 | "No respondent is named; comments are listed without attribution." on both; "no single response is shown" absent from every board. |
| M3 | Done | (a) P01, D01, U01, X01, X03, X07d; (b) V01-V04; (c) X02; Spec § 9 | (a) "Wombat’s Verify page names people by their user ids, not by name; …" (X03 keeps ‹institution›); (b) "… The institution that issued the document can say whose they are." on all four; (c) "… Ask the person who sent you this file whose they are." |
| M4 | Done | P01 note 1, P04 note 1; Spec-2 § 6 | P01 note 1 quotes both running lines; P04 note 1 gives the running paragraph and "; ‹n› more by 2026-11-30"; Spec-2 page-count line is the ask’s sentence word for word; Steps 5.11 gives no page figure. |
| M5 | **Partly** | D01 note 1, D03 note 3, D05 notes 1-2; Steps A.1.5 | (b) D01 note 1 carries every difference (contents "4 Activities · 5, in 3 instruments", "15 moves", PAED-002 "0 of 3 … 3 more by 2026-11-30", "Mini-CEX · 3", brackets for pages); D03 note 3 points to it. D05 note 2 says only the section-4 count and points to it; D05 note 1 is a layout note and does not. (a) NOT done: Steps A.1.5 Do is "downloads the ready export" (no verify press); its Expect has no contents counts and no "Mini-CEX #28 is not in it". |
| M6 | Done | f20r3.css; P01, D01, U01, X01-X03, X07d notes; Spec-2 § 7, Spec-4 § 11 | @font-face with src "ds/fonts/‹file›" (no font on the canvas); .pdf-mono "Source Code Pro", var(--font-mono) 9pt/12pt; fallback note on all eight box boards; Spec § 7 weights line and fonts shipped; § 11 spike line incl. UseEnvironmentFonts = false. Face that drew: Liberation Mono (check-2; not rendered here). |
| Q14 | Done | every document board; f20r3.css; Spec-2 § 6, § 7 | .pdf-foot 9pt/11pt, .pdf-foot-addr span on 54 boards; no inline font-size under 9pt anywhere; key labels .pdf-key-row b --text-color. One-line footer: markup is white-space:nowrap; widths not rendered. |
| Q15 | Done | every board with table/card/field table; G02, G03, G05; Spec-2 § 6-8 | .pdf-t td, .pdf-part, .pdf-cf td 0.5pt --input-border; th rule and header/footer hairlines unchanged; G02/G05 say the band prints as luma 243 (recomputed 242.6). |
| Q16 | Done | V01, V02 | V02: alert-success then alert-warning "<b>STAR #2 is no longer in force.</b> Superseded by STAR #18, issued 2026-11-29."; note 4 gives the other two forms; V01 "<b>STAR #1 is in force today.</b>". |
| Q17 | Done | C01, C02, C06, C07, X07c, G06, G07, G11 | "Later changes are not shown here; check the file to see its status now." as a third .pdf-status-l (10pt --text-color) in every Active box; Spec § 9. |
| Q18 | Done | Steps 5.9; Spec-3 § 9, Spec-4 § 11, § 12 | Sentence deleted from the Expect; § 11 names ExportWords.cs:56, its test and the runbook’s 5.9; § 12 "later" line gone; documents’ own sentences kept. |
| Q19 | Done | no board | "Issued by" kept on P01, D01, U01; no "Record held by" anywhere. |
| Q20 | Done | U01-U04; Spec § 5 | Titles end "· Illustration", Illustration chip with reason, 5.28 chip gone. |
| Q21 | Done | U02; Spec-3 § 9; Spec-4 § 11 | "A period that has not ended by 27 November 2026 shows its count so far."; § 11 test renders a completed record on two days and gets one file. |
| Q22 | Done | Spec-4 § 11 | "!IsFormative && (Ratified // UnderAppeal // (Final && an appeal))" (cdS3). |
| Q23 | Done | Spec-3 § 9, § 10; Spec-4 § 12 | Facts row names the default scale; one key per scale; DATA "levels by (scale, label) … SubSpeciality → Speciality → College"; § 12 "Two scales". |
| T1 | Done | P01-P11 | as drawn; chip "T1 · decided" class --step. |
| T2 | Done | P01, D01, U01, X01-X03, X07a, G01 | "(STARs)" and the day in the first contents line on all; du Plessis "none issued". |
| T3 | Done | P01, D01, U01, X01-X03, X07a, G01 | "Not limited by the period" (value unchanged); "Record as on" row; D01 running sentence with day; completed/withdrawn past tense unchanged. |
| T4 | Done | P02-P11, X07b, X07d | as drawn (running header unchanged in the diff). |
| T5 | Done | P01, D01, U01 | as drawn; note shortened only. |
| T6 | Done | P09, D05, U04 note; P02, P06, D02, U03, X05, X07b | Section 4 key "Levels (CPSA Paediatric Entrustment Scale v11.1)": P09 5 and 4, D05 4 and 3b; U04 note "Section 4 prints no key: no card prints a level"; labels --text-color. |
| T7 | Done | P02, D02, X05, X07b | Headers "STAR · EPA · Title · Level · Issued · Expires · Decided at" and "STAR · EPA · Level · Status · Since · What happened"; #1,#6,#7,#8,#9,#10,#11,#12,#13,#18,#14,#3,#15,#16,#17, #2; D02 #4, #5; X05 "#2"/"‹#›"; X07b "‹#›". |
| T8 | Done | C01-C07 | as drawn; chip "T8 · decided" (class --step); no sheet word changed other than by another item. |
| T9 | Done | P03, D02, U02, M01, M02, X05, X05b | as drawn; chip "T9 · decided" (class --step); no sheet word changed other than by another item. |
| T10 | Done | M01, M02 | as drawn; chip "T10 · decided" (class --step); no sheet word changed other than by another item. |
| T11 | Done | P03-P06, D02, D03, U02, U03 | as drawn; chip "T11 · decided" (class --step); no sheet word changed other than by another item. |
| T14 | Done | P10, P11, D05, U04 | as drawn; chip "T14 · decided" (class --step); no sheet word changed other than by another item. |
| T20 | Done | D01-D05 | as drawn; chip "T20 · decided" (class --step); no sheet word changed other than by another item. |
| T22 | Done | Spec-4 § 12 | as drawn; chip "T22 · decided" (class --step); no sheet word changed other than by another item. |
| T24 | Done | Spec-2 § 7 | as drawn; chip "T24 · decided" (class --step); no sheet word changed other than by another item. |
| T27 | Done | X02 | as drawn; chip "T27 · decided" (class --step); no sheet word changed other than by another item. |
| T12 | Done | P06-P09, D04, D05, U03, U04; Spec § 9 | U03 "Nothing recorded: the activity is Requested." twice; Spec two heading forms and "Nothing recorded." once finished; every drawn card keeps "encounter ‹date›"; "Nothing recorded yet" absent from every sheet. |
| T13 | Done | P09, P10, X06 | M2 lead; "Coordinator narrative"; "Average 4.0 of 5 (3 ratings)" / "4.3 of 5". |
| T15 | Done | P11, U04 | "This file has 11 pages." / "This file has 5 pages." |
| T16 | Done | P01, D01, U01, X01-X03, X07d | "can check that Wombat produced it" (D01 keeps "this data-export summary"); M1 clause; M3 note. |
| T17 | Done | C01-C07, X07c, G06-G11 | Q17 line, csS15 statement, ", its last day", "Superseded · no longer in force" order, square box. |
| T18 | Done | C01-C07, X07c | Active: .pdf-check and its spacer removed (C01, C02, C06, C07, X07c, G06, G07); not in force keeps it (A9). |
| T19 | Done | Spec-3 § 9 | "No activity is on record." / "No activity has an encounter in this period."; no board draws it. |
| T21 | Done | C01 note 1; Spec-3 § 9 | "Lerato Molefe · STAR #1 · PAED-001 at level 5", no status. |
| T23 | Done | by Q18 | Q18 row. |
| T25 | Done | P03, D02, U02, M01, M02, G03; Spec-3 § 10, Spec-4 § 11 | #7/#1 "Thandi Zulu (chair), David Naidoo, Sarah Botha, John van Rensburg (external)"; D02 review #2 "… David Naidoo, Sarah Botha"; #3/#4 unchanged; § 11 comparer and ThenBy rules. |
| T26 | Done | C01-C07; Spec-3 § 9, § 10 | Evidence rule in Spec § 9 and notes; every drawn evidence line keeps its date (sheet words unchanged). |
| cdS1 | Done | by Q18 | marked "done by Q18". |
| cdS2 | Done | by Q21 | marked; test line in § 11. |
| cdS3 | Done | by Q22 | marked. |
| cdS4 | Done | D01 note 4; Spec-3 § 9, § 10; Spec-4 § 11 | "the ‹Access / Export› request made ‹date› ‹HH:mm› SAST"; D01 draws Export; request passed through IAccessReportBuilder.BuildAsync. |
| cdS5 | Done | Spec-4 § 11 | OrdinalIgnoreCase then Ordinal; ThenBy(Id); RatifiedOn then Id; trail by moment then move id. |
| cdS6 | Done | by Q23 | marked. |
| cdS7 | Done | Spec-3 § 10; Spec-4 § 11, § 12 | Effective status at read, EntrustmentDecision.cs:146-165. |
| cdS8 | Done | P11 note, U04 note 7; Spec-4 § 11 | "one table whose last row is the end box (ColumnSpan all), with EnsureSpace on the first of the trail’s last four rows … Decoration.Before with ShowOnce/SkipOnce". |
| cdS9 | Done | X09 note 4; Spec-4 § 12 | "A card taller than a page moves to a fresh page, then splits; its heading repeats as … (continued) …"; § 12 cites R3-X09. |
| cdS10 | Done | Spec-4 § 11 | STAR words move from Wombat.Web StarWords.cs to Application; PDF adds ", at level n". |
| cdS11 | Done | with T12 | P06, U03; Spec § 9. |
| cdS12 | Done | Spec-3 § 10; Spec-4 § 11 | StartCommitteeReview.cs:334-352; South African day; 24 link rows regenerated; ReleasedByUserId. |
| cdS13 | Done | Spec-4 § 11 | three TTFs and OFL texts as EmbeddedResources; mark SVG copied; static initialiser; UseEnvironmentFonts = false; IOptions<WombatOptions>. |
| cdS14 | Done | Spec-4 § 11 | migration with Designer, EF configuration, three writers, ILogger, VerifyExportQueryHandler reads kind/status/request. |
| cdN1 | Done | Spec-3 § 10 | "EntrustmentDecision.IssuedByCommitteeReviewId". |
| cdN2 | Done | P09, X06 | "Coordinator narrative". |
| cdN3 | Done | Spec-3 § 9 | "No matching file found." on csS11’s row, marked "(cdN3: on this row)". |
| cdN4 | Done | P07 note 3 | "Card #13, whole. Today #16 splits across pages (p6/p7); #12 starts page 9 whole (cdN4)." |
| cdN5 | Done | Spec-4 § 11 | "Margins from 40 / 35 pt (:90–91) to 43 (cdN5)." |
| cdN6 | Done | by M3 | marked. |
| cdN7 | Done | Spec-3 § 10 | "not new: PortfolioPdfService.cs:145–157 …; only the Unknown fallbacks go (:397–398)". |
| cdN8 | Done | M01 note 5 | "AppealOutcomeLabel’s words with the moment inserted, built in part". |
| cdN9 | Done | Spec-2 § 6; Spec-4 § 12 | "One line, or two for a long base URL, breaking only before “Check” or after a “/”" PROPOSED; no board draws it. |
| cdN10 | Done | by csS2 | marked. |
| cdN11 | Done | by A8 | Steps title "A.1.5 Dr Dlamini downloads the export". |
| cdN12 | Done | C03 note 5; Spec-3 § 9 | "Would have expired" rule; C03 keeps its date with the reason. |
| cdN13 | **Not done** | Steps 5.9 and hits | "T078" appears on no board, Spec or Steps; the hits table lists only :359 and :369. The check board says "done". |
| cdN14 | Done | Spec-4 § 11 | "EmailWords.Day and Time … not a third helper". |
| csS1 | Done | with T7 | P02, D02, X05, X07b. |
| csS2 | Done | with T6 | P09, D05. |
| csS3 | Done | with T12 b, T26; DECLINED word | P06 note 4; Spec-3 § 9 ("encounter not recorded (created ‹date›)"). |
| csS4 | Done | with T12 a | U03. |
| csS5 | Done | by Q21 | marked. |
| csS6 | Done | M01, M02, X05 | M01 field "Standing decision  Satisfactory with Observations, from the appeal body, 2026-11-29"; M02/X05 lose "Until it does, …". |
| csS7 | **Partly** | Steps 4.35, 4.37, 4.39, 5.11, A.1.5 | Only 4.35’s Ratified carries a time ("07:33 SAST"). Still "hh:mm" in: 4.35 evidence lines, 4.37 "Revoked on `D` at hh:mm SAST", 4.39 evidence ("on the South African clock"), 5.11 "Ratified `D` at hh:mm SAST", A.1.5 "request made `D` hh:mm SAST" (the ask: 06:06, 07:17, 07:39, 08:02/07:33, 08:43). The check board says "done". |
| csS8 | **Partly** | Steps, new step after 5.14 | Row exists with R3-V02, the success alert and the warning, "then the list and the IdsNote (M3 b)". No Role (Anonymous), no Route, no Do, no file name (star-certificate-PAED-010-2-‹8 hex›.pdf), no "above the form and focused", list not itemised (Dr Molefe’s user id, First downloaded, Downloaded, File), no "Never a name". |
| csS9 | Done | Steps 5.9 | "until the record changes" only inside the Q18 row and the hits. |
| csS10 | Done | P01, P02, D01, D02, U01, U02, X01; Spec-3 § 9 | lead "Statements of Awarded Responsibility (STARs) are …"; contents "(STARs)". |
| csS11 | Done | Spec-3 § 9; Steps 5.14 | "No matching file found. This hash does not correspond to any PDF generated by this system. …". (Steps hits row for 5.14 gives no act-5-graduation.md:507/:513.) |
| csS12 | Done | by T21 | C01 note 1. |
| csS13 | Done | C07 note 10, C04 note 10; Spec-4 § 12 | "a data fault of the scenario’s staging, printed as the record holds it"; STAR #4/#5 lines about PAED-001. |
| csS14 | Done | with T19 | Spec-3 § 9. |
| csS15 | Done | C04, G09 | sentence exact, incl. "the committee’s decision to entrust" and ";" before "it was revoked". |
| csS16 | Done | with A3 | P09, P10. |
| csS17 | Done | with T25 | P03, D02. |
| csN1 | Done | with T3 | six title-page boards. |
| csN2 | Done | DECLINED | "Trainee" label kept on C01-C07 and X07c. |
| csN3 | Done | C01-C07, X07c, G06-G10 | "EPAs and entrustment scale"; the old label occurs on no board. |
| csN4 | Done | C01 note 1, C02 note 1 | C02: "The file does not change after that; Verify answers its status now (R3-V02)"; C01: "5.8 and 5.22 download this same file (observed); 4.39’s has the same name and size". |
| csN5 | Done | by csS9 | marked. |
| csN6 | Done | M01 note 6 | "The appeal body’s decision and those present at it." (note 1 still says "decision #6": nit). |
| csN7 | Done | with T16 | title pages. |
| csN8 | Done | not drawn | Spec-4 § 12 "Counts begin when the registrar’s evidence begins". |
| csN9 | Done | C02, C03, C05, G07, G08, G10 | ", its last day" on all; Expires field keeps the date. |
| csN10 | Done | X05 note 2, C05 note 5 | "Since is the page’s rule (the day after the expiry); the certificate prints no Since: it prints the expiry date." |
| csN11 | Done | D01 | "It is the data-export summary of the whole record, with no period, beside data-export.json in the same download." |
| csN12 | Done | M01 note 4 | "Every holder of the file reads the reason (csN12)." |
| dsS1 | Done | X07a, X07d, X05, X05b | X07a loses the box (note: moves to page 2), X07d draws it whole before "1 · Statements …"; X05 ends on the cards that fit, X05b "2 · Committee decisions (continued)" with the Closed card; PROPOSED chips present. 0-overflow figures are the canvas’s (not rendered here). |
| dsS2 | **Partly** | f20r3.css; C01-C07, X07c, G06-G11; Spec-2 § 6 | Done: .pdf-status border-radius 0, 2pt bar, § 6 heights 51.5/65.5/79.5. Chip missing: "PROPOSED · dsS2" is on C01-C07 but not on X07c, G06, G07, G08 (dsS3 only), G09 (dsS3 only), G10, G11 (dsS3 only). |
| dsS3 | **Partly** | G11; C03-C05, G08-G11; Spec-2 § 8 | (a) G11 draws the four boxes with lumas 83, 95, 89, 95 (recomputed 82.6, 95.4, 89.1); (b) "Superseded <span w2>· no longer in force</span>" in all; (c) Spec § 8 reads "within 12 levels of 255" (the ask’s slip; G11 and check-2 say "of each other"). No PROPOSED chip on G10 (the word order is shown, no chip). |
| dsS4 | Done | Spec-4 § 11 | "The mark and the word at 10 pt rendered at 300 dpi, in colour and in grey, read by a person …". |
| dsS5 | Done | V01-V04 | label "Content hash (SHA-256)" + aria-hidden "*" + visually-hidden "required"; no .required-mark; status sentence bold. |
| dsS6 | Done | Spec-2 § 7 | upper-cased in code (invariant culture); contents digits not font-variant-numeric. |
| dsN1 | Done | Spec-2 § 7 | "Italic is not embedded (dsN1)". |
| dsN2 | Done | Spec-2 § 7 | "opsz 9, SOFT 0, WONK 1 (PROPOSED dsN2)". |
| dsN3 | Done | Spec-2 § 7 | line present; the list reads "15, 24, 33, 96, 128, 132" (33 added for the STAR column, T7). |
| dsN4 | Done | DECLINED | marked. |
| dsN5 | Done | P01 note 12; Spec-2 § 6 | "Nothing is drawn inside it; 15 mm clears a desktop printer’s 5 mm unprintable edge". |
| dsN6 | Done | DECLINED | marked. |
| dsN7 | Done | f20r3.css | .pdf-body without overflow:hidden. |
| dsN8 | Done | Spec-4 § 12 | "about 12 lines … “Evidence (continued)”, “Page 1 of 2” (PROPOSED dsN8)". |
| dsN9 | Done | f20r3.css; P01 and every checking box | .pdf-cmds replaces style="color: var(--text-color)" (0 left in P01). |
| A1 | Done | every story title page; Spec-3 § 9, § 10 | "Record as on 2026-11-29" with PROPOSED A1 chip; DATA "passed to the document … never read from the clock inside a component". |
| A2 | Done | P03, P06, D02, U02, U03, M01, M02, X05, X05b; D04 note 1 | Leads exact on each; the summary’s section 4 lead falls on its page 5, which no board draws, so it is in D04 note 1 and Spec § 9; X05b is a continuation page with no lead. |
| A3 | Done | P09, P10 | "Average 4.0 of 5 (3 ratings)", "Average 4.3 of 5 (3 ratings)"; DATA MsfRatingScale.Default top. |
| A4 | Done | V01-V04; every Q8 chip | titles without "· PROPOSED"; "Q8 · verifies once built" in .cv-chip--step. |
| A5 | Done | P01-P11, D, U, X08, X09 | 11 pages, no R3-P12; every footer "Page n of m" and contents number agrees (script check on all boards); D05 re-split (13 trail rows, 5 on p9) on a 6 pt measure not rendered here. |
| A6 | Done | Spec § 5 | one rule and list; chip and "Illustration" in the title on M01, M02, U01-U04, X01-X07d, X05b, C05, G10, G11; X08/X09 real. |
| A7 | Done | every board | chips kept; no PROPOSED chip outside A1-A3, A9, dsS1-dsS3 (omissions: see dsS2, dsS3); notes drift listed under Regressions. |
| A8 | Done | Steps | every row cites an R3 id (no "R2-" in the Steps board); no pronoun in a step title. |
| A9 | Done | C03, C04, C05 | checking line kept on the three; PROPOSED A9 chip on each. |
| A10 | Done | every board | 0 brackets in id, for or aria-* (script check). |
| Board list | Done | canvas.json | 64 boards on page "Round 3" = 57 document/Verify (54 redrawn + X05b, X07d, G11) + 7 check/Spec/Steps; no R3-P12; canvas 141; every board links tokens.css, bundle.css, f20r3.css only. |
| DECLINED list | Done | check board; Spec | five declines marked: csS3 word, csS13 options, csN2, dsN4, dsN6. |
| PROPOSED list | **Partly** | chips; Spec-3 § 4 | Spec § 4 lists every PROPOSED row (A1-A3, A9, dsS1, dsS2, dsS3 b, cdN9, dsN2, dsN8). Chips missing for dsS2 (X07c, G06-G11) and dsS3 (G10); see those rows. |
| Stylesheet | Done | f20r3.css; Spec-4 § 13; check-2 § 3 | diff against f20r2.css: only the header, @font-face, .pdf-body, .pdf-foot, .pdf-foot-addr, .pdf-mono, .pdf-cmds, .pdf-part, .pdf-t td, .pdf-status, .pdf-status-w2, .pdf-cf td; all as THE STYLESHEET asks. |
| Check board | **Partly** | R3-0-check, -check-2 | Sources, face, per-id table, CSS, overflow/footer/mono/colour/grey/pages tables all present. Four rows claim "done" that are not (csS7, csS8, cdN13, M5 a); the measurements are the canvas’s own (not rendered here). |
| Spec board | Done | R3-0-spec to -spec-4 | § 1-14 present; § 9 has every listed sentence with Replaces; § 10 T table and DATA; § 11 spike and code; § 12; § 13 K rows (two mark errors, see Regressions); § 14. |
| Steps board | **Partly** | R3-0-steps | 4.35, 4.37, 4.39, 5.9, 5.13, 5.14, 5.23 as asked bar the times; 5.11 lacks the running paragraph, "more by" lines, M2 lead, T25 order and times; new step and A.1.5 incomplete; count line "9 change, 5 do not" and the hits table present (hits omit :365, :507, :513). |

## Regressions (a change no item asks for, or a wrong statement)

1. **Notes drift.** Many notes are reworded or dropped with no item behind them (no sheet word is affected). Examples: P02 loses "R2-X04 draws a table that breaks"; P03 notes 5-7 rewritten; P03 note 8 drops "(D40)"; U04 drops "The order is the moment, then the move's id"; C04 drops "Level 3b's description is the longest"; X03 drops "This shows the contents still fits on page 1"; C05 note 1 now reads "STAR #2 had nothing superseded it and 2026-12-19 passed" (was "if nothing had superseded it"), which changes the sense. A7 says notes keep round 2's words but where an item changes one.
2. **G06 drops a pair row that is still on its sheet.** G06 replaces its "0.75 pt --border-color hairline (1.30 / 1.31)" row with the 0.5 pt row; G07 to G10 keep both rows, and C01 still draws the 0.75 pt footer hairline. G04 (cards, whose inner rule is now 0.5 pt) gets no 0.5 pt row at all.
3. **Spec-4 § 13 K rows are wrong twice.** `.cv-sw` is marked "changed (R3)" but is identical in f20r2.css and f20r3.css; the new `@font-face` row carries no mark.
4. **Spec-2 § 8 states a falsehood.** "In grey the three state colours fall within 12 levels of 255" (the ask's own words): the lumas are 83, 95, 89, 95, far from 255. G11 and check-2 say "within 12 levels of each other", which is true; Spec § 8 should say that.

## Check-board claims that do not hold

R3-0-check says "done" for csS7 (Steps 4.35, 4.39, 5.11, A.1.5), csS8, cdN13 and M5 (Steps A.1.5). See those rows. Its A5 line "nothing moved between pages" is also not quite true: one trail row moved from R3-D05 to page 9 (D05 note 1 says so).

## Nits

- Steps 4.35 reads "STAR #2.Its status box" (missing space); 4.37 does not quote the checking line's words ("To check that Wombat produced this certificate, enter its SHA-256 at ‹base URL›/portfolio/verify, without an account.").
- Steps hits table: no act-5-graduation.md:507 and :513 for 5.14 (the ask gives them), and the :365 "T078" line missing (cdN13).
- M01 note 1 still says "decision #6" while csN6 removed "Decision #6" from the notes; read as note 6 only, so left as done.
- D05 note 1 does not point to D01 note 1 as the ask says; D05 note 2 does, and states only the section-4 count.
- `class="pdf-stmt "` has a trailing space on the statement boards (cosmetic).
- D04 and the Spec say the summary's section 4 lead is on page 5, which no board draws: A2 is met in words only for the summary.
- Spec-2 § 7 lists a 33 pt fixed column (the STAR column) beside the ask's "15, 24, 96, 128, 132"; a consequence of T7, but § 13 has no row for the inline `<col style="width: 33pt">`.
- Every measurement on the boards ("measured 677 pt of 702", "79 pt free", "328 pt of 509", "6 pt") is the canvas's; not rendered here, so not confirmed. R3-D05's re-split rests on one 6 pt figure.
