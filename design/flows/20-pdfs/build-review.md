# Flow 20 — build review (T405)

Two Sonnet reviews of merged `t405` at `a3de7ef6` (after the render sweep `28a14cde` and lane W `4650ce5d`), 2026-12-01.
One round: neither found a must; no new defect of substance, so no second round (CLAUDE.md § Multi-agent workflows).

## Faults the render sweep fixed (integrator, before the reviews; `sweep.md`)

| Commit | Owning lane | Fault |
|---|---|---|
| `5ae79de6` | § 0 / A / B | An h2 alone at a page foot (Molefe p6, du Plessis p4–5): `PdfParts.SectionHeading` keeps the heading with its first content; lane A's `EnsureSpace(240/170)` removed; 24 pt section gap as column spacing; cards full column width (389 → 509 pt); section 5's lead omitted with no released report (R3-D05, U04) |
| `e2a0134b` | A | The frame's "Curriculum (11.1)" and "College … (CPSA)"; section 3's curly apostrophe |
| `76090447` | § 0 / A / B | A table row split between cells across a page (du Plessis PAED-003): `PdfParts.KeptRow` for sections 1, 3 and the trail |
| `00152fc0` | C | Every certificate named curriculum 11.2 (effective on D, the issue day): the trainee's own curriculum among those in force wins; the issuer stays the panel's (T310) |

## Code review (Sonnet): no must, no should

The 13 checklist items in build-plan § 5 pass: the migration (Designer, snapshot, `has-pending-model-changes` clean; its
PostgreSQL test read, run by the suite), no clock in `Reporting/`, one comparer, `PdfPalette` the only colour source, fonts
with OFL texts and `UseEnvironmentFonts = false`, the render gate, Q22's query, `EffectiveOn` in all three readers, the
writers after their render (the summary's only with a PDF), T310's read gone, no name logged, the STAR words in one place,
architecture 52/52. Verify reveals no name, reason or revoker. Download authorization and the South African day checked.

Nits:
- **CR-1** `VerifyExport.cs` `StarStatusNowAsync`: a stored Expired STAR with `ExpiresOn` null gives an empty "why"
  (unreachable through `MarkExpired`). **Fix:** fall back to "Expired."
- **CR-2** `EntrustmentCertificatePdfService.CurriculumNameAsync`: the last fallback ignores the trainee's own curriculum
  when none is in force on the issue day. **Fix:** prefer the trainee's own there too.
- CR-3 the portfolio's `GroupBy(ActivityType.Name)` merges two types sharing a name: pre-existing, left.
- CR-4 every summary row's `FileName` is `portfolio-summary.pdf`; the zip is in `ArchiveFileName`: as designed, left.
- CR-5 `AccessReport.SchemaVersion = 3`: already on the handoff's For review, left.

## Pages review (Sonnet): no must, no PDF wrong

Words and order checked against the boards for certificates #2 and #5 (and the other three states from `CertificateWords`),
Molefe pages 1–3, 6, 9–11, du Plessis p6, the summary p1, Verify's four answers at 1280 and 390, and lane W's Expects.

- **PR-1 (should, runbook)** `act-5-graduation.md` 5.11 section 1: the Expect names the level key once; R3-P02 and the
  render print a second key under "No longer in force". The section's lead and the "No longer in force" lead are also
  missing. **Fix:** add all three, words from the render and R3-P02.
- **PR-2 (nit, Verify)** `VerifyExport.razor`, the not-in-force branch: the list and the ids note sit inside the focused
  result in `mt-3` wrappers. R3-V02 puts only the two alerts there, 12 px apart, with the list and note below in
  `.verify-page`, 24 px apart. As built the alerts are 16 px apart (the handoff's For review item). **Fix:** follow
  R3-V02.
- **PR-3 (nit, Verify)** the ids note's class `verify-ids-note field-help` is never matched by
  `.verify-page .action-result .alert > .verify-ids-note` (`app.css` ~7179), so it takes `.field-help`'s style, not V01
  and V03's 0.875rem muted note. **Fix:** one rule that matches every branch.
- Cosmetic, left: the MSF prompt's stored straight apostrophe (data); the sweep kept no Active-certificate or
  running-form render, so 5.9's and 5.11's running-form Expects rest on code and the boards until the replay.

## The fix pass

One Opus agent: CR-1, CR-2, PR-1, PR-2, PR-3. It also appends the lanes' and the sweep's NEW words to
`build-contracts.md` § 6 and folds the lanes' departures into DESIGN.md's PDF section. Outcome below.

## Outcome

- **CR-1** fixed in `e6499b5c`: `StarWording.Why` says "Expired." for an Expired STAR with no expiry date, so Verify (and
  every surface sharing the words) never answers with an empty why. Tests: `StarWordingTests`, and
  `VerifyExportQueryHandlerTests.ACertificate_ExpiredWithNoExpiryDate_SaysExpired`.
- **CR-2** fixed in `6a284708`: with no curriculum in force on the issue day, the trainee's own that lists the EPA comes
  first, then the lowest id. Test `TheCurriculum_IsTheTraineesOwn_WhenNoneIsInForceOnTheIssueDay`.
- CR-3, CR-4, CR-5: left, as the reviews say.
- **PR-1** fixed in `ce832739`: 5.11's section 1 quotes its lead, the "No longer in force" lead and the second key (level
  4 only), words from R3-P02 and the sweep's render (identical). The verbatim steps re-synced (pointers only);
  `check_verbatim_steps.py` 446 steps, 0 problems; `check_flow_completeness.py` exit 0; `ScenarioRulesTests` and
  `ScenarioRunbookTests` 49/49.
- **PR-2** fixed in `f2acfcf3`: the focused result holds only the two alerts, 12px apart
  (`.verify-page .action-result .alert + .alert`); the list and the ids note follow it in `.verify-page`'s column, 24px
  apart; the `mt-3` wrappers are gone. The 390px rule (`.verify-page .detail-list`, one column) matches the list in the
  column as before. Test: V02 asserts the result's two children and the column's order.
- **PR-3** fixed in `f2acfcf3`: one rule, `.verify-page .verify-ids-note` (0.875rem, `--muted-text`, no margin), styles
  the note in every branch; the alert-only selector is removed and the in-alert 8px comes from
  `.verify-page .alert > .detail-list`'s margin. The note no longer carries `field-help`.
- **Contracts § 6 and DESIGN.md** in `d26790b7`: § 0's, the lanes', the sweep's and the fix pass's new words with what
  they replace; DESIGN.md's PDF section gains SectionHeading's keep, `KeptRow`, the recording's writers and the build's
  departures; its Verify section rewritten for the four kinds of answer. The flow 20 banner is left to the integrator.
- Cosmetic, left as listed: the MSF prompt's straight apostrophe; the running-form and Active-certificate Expects wait
  for the replay.
