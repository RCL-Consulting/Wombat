# VerifyExport

Verify portfolio export (`/portfolio/verify`, `Pages/Portfolio/VerifyExport.razor`; its words `VerifyExportWords.cs`; its read `Wombat.Application/Features/Reporting/VerifyExport.cs`, `VerifyExportQuery`, its typed `VerifyExportRefusal`, the file's kind `VerifiedDocumentKind` and a STAR's status now `StarStatusNowDto`): **whoever holds a Wombat PDF (a portfolio, a STAR's certificate or a data-export summary) checks here whether Wombat produced it, signed in or not, and for a certificate whether its STAR is still in force.** Flow 13 (T379, 2026-10-27, 5cc10c66; boards R3-V01 to V10; F9, S10, S20, S21, N4, N15, Q6) rebuilt it. Until then it told a verifier that a genuine PDF was not Wombat's once its export was 90 days old or when its hash was typed in upper case (T313), printed its answer in UTC (T325), and used an `h3` and an inline style (T280). Flow 20 (T405, 2026-12-01, `9eb68678`; its boards R3-V01 to V04; Q8, Q11, Q12, Q16, M3, dsS5; the fix pass's PR-2 and PR-3, `f2acfcf3`) made it answer for all three kinds of PDF: until then it knew portfolios only, and a certificate or a summary was "not found".

## Who reads it

Everyone: `[AllowAnonymous]`, **static HTML for every visitor** (`[ExcludeFromInteractiveRouting]`), in the shell for a signed-in person and under the signed-out bar for anyone else. The form is a plain GET (`/portfolio/verify?hash=…&check=1`), so it needs no circuit; the check is made as the page renders. It is linked from the export's result (ExportPortfolio) and named in every PDF: the title page's Checking this file, each page's footer, a certificate no longer in force (PdfFrame, StarCertificate); the former trainee's Home card names it in plain text, with no link (FormerTraineeHome).

## The page

The header "Verify portfolio export", "Check whether a portfolio, a certificate or a data-export summary was produced by Wombat, without signing in." (Q12), no trail, no action. Then `.verify-page`, a flex column 24px apart at most 44rem: the answer when there is one, then `form.form-container` (`method="get"`):

- One `.form-group`: the label **Content hash (SHA-256) \*** (the `*` hidden, "required" said); `input#hash.form-control.hash-value` (monospace 0.875rem, breaking anywhere; `required`, `autocomplete="off"`, `spellcheck="false"`), what was typed kept; the refusal when there is one; `p.field-help#hash-h` "The file's SHA-256: 64 hexadecimal digits, computed on your computer from the PDF you were sent. Upper or lower case, and spaces or line breaks in it, are accepted."; then `ul.cmd-list#hash-cmds` (Q6, muted 0.9rem, one tool a line, each command a `code` on `header-bg`): "Windows: `certutil -hashfile <file> SHA256`, or in PowerShell `Get-FileHash <file>`", "macOS: `shasum -a 256 <file>`", "Linux: `sha256sum <file>`".
- `.form-actions`: **Verify** (`btn-primary`, `shield-check`, `name="check" value="1"`), so the page can tell a press from a link.

The query drops every whitespace character (U+200B and U+FEFF too) and the case before it looks, so Get-FileHash's upper case and certutil's spaced form verify (T313, S10). It reads `PortfolioExports` by the hash; one file is one kind, the first row's.

## The answer (F9, S20, S21; flow 20's Q8, Q11, Q16)

An `ActionResult` above the form, each alert's first sentence bold, **naming the file's kind**. **After a press of Verify** it takes the focus as the page loads (`FocusOnLoad`, `autofocus`); **from a link** (`?hash=` alone) it leaves the focus alone (V10). Times are SAST, `yyyy-MM-dd HH:mm`, never UTC (T325). **People are ids, never names**, and no reason or revoker is ever shown; `p.verify-ids-note` (0.875rem, `muted-text`, no margin of its own, one rule for every branch) reads "People are shown by their Wombat user ids, never by name. The institution that issued the document can say whose they are." (M3).

- **A portfolio** (success, `role="status"`): "**Export verified.** Wombat generated this PDF: its content is byte for byte an export Wombat recorded." Then `dl.detail-list` (8px under it, 8px over the note; its value column `minmax(0, 1fr)`, each `dd` breaking anywhere): **First generated** "2026-12-01 12:15 SAST"; **Exported** "Once" or "3 times, the last on 2026-12-01 12:16 SAST"; **Trainee** and **First exported by**, ids in `.hash-value`; **Filter** "2023-01-15 to 2026-12-01" ("From …", "Up to …"; only when the export was filtered); **File** "portfolio-63d73e400261.pdf"; then the ids note, in the alert.
- **A STAR's certificate whose STAR is in force today** (R3-V01, dsS5): one success alert, "**Certificate verified.** Wombat generated this PDF: its content is byte for byte a certificate Wombat recorded.", then "**STAR #1 is in force today.**", the list (**STAR** "#1", **Trainee** as an id, **First downloaded**, **Downloaded** "Once" or "n times, the last on …", **File** "star-certificate-PAED-001-1-fa2077ee.pdf") and the ids note. A certificate whose STAR is no longer held prints no status sentence and no STAR row.
- **A certificate whose STAR is no longer in force** (R3-V02, Q16): the focused result holds **only two alerts, 12px apart** (`.verify-page .action-result .alert + .alert`): the success alert above (the file is genuine), then a warning alert, "**STAR #2 is no longer in force.** ‹why›", the why one of "Superseded by STAR #18, issued 2026-12-01.", "Revoked on 2026-12-01 at 11:52 SAST." (or "Revoked."), "Its expiry date, 2026-12-19, passed." (or "Expired."). The status is the effective one on the South African day: an Active STAR past its expiry reads expired before the expiry job marks it. **The list and the ids note follow the result in `.verify-page`'s column**, 24px apart, outside the focused region.
- **A data-export summary** (R3-V03): one success alert, "**Data-export summary verified.** Wombat generated this PDF: its content is byte for byte a data-export summary Wombat recorded.", the list (**Request** and **Data subject** as ids, **Downloaded** "2026-12-01 12:34 SAST", or **First downloaded** and **Downloaded** when there were several, **File** "portfolio-summary.pdf, in data-export-20261201-123412.zip") and the ids note.
- **Not found** (R3-V04; danger, `role="alert"`): "**No matching file found.** This hash does not correspond to any PDF generated by this system. One changed byte changes the whole hash: check that it was computed from the file you were sent."
- **The check failed** (danger): "**The export could not be checked just now.** Try again in a few minutes."; the cause to the log, never the error page (T265).

## What is not a hash (S10, N4, N15)

Refused under the field, `div.validation-message#hash-e`, from the query's typed reason: only spaces, "Enter the content hash to check."; a character that is no hexadecimal digit, named: "This is not a SHA-256 hash: “z” is not a hexadecimal digit (0 to 9, a to f)."; the 12 digits a file's name carries: "This is not a SHA-256 hash: it has 12 characters, and a SHA-256 hash has 64 hexadecimal digits (0 to 9, a to f). The 12 in a file's name are only its start."; any other length: "… it has 63 characters, and …". The input is then `aria-invalid` and `.input-validation-error`, keeps what was typed, is described by the refusal first (`aria-describedby="hash-e hash-h hash-cmds"`) and carries `autofocus` after a press, so a static page puts the focus in it with no script. No answer is drawn.

## Narrow widths

Below 641px, inside `.verify-page`: the details list is one column, each term over its value, in an alert or in the column; the field and Verify are 44px and Verify is the row's width; the field is 1rem, so iOS does not zoom the page on focus (P8), while the answer's ids keep `.hash-value`'s 0.875rem. A 64-digit hash stays on one line in its field and wraps in the answer. Measured on flow 13's replay at 1280 and 390, and captured again on flow 20's (A.7.12 at 390, signed out: the form, the empty and short refusals, an unknown hash, a first PDF verified): no sideways scroll, every control 44px at 390.

## Contrast

No new colour token. The help, the command list and the ids note `muted-text`, 5.09:1 on the surface (and on the page's background in the column); a command's `code` in `text-color` on `header-bg`; the answer's words on `success-bg`, `warning-bg` and `danger-bg` as Alert's.

## Known gaps

- The not-in-force branch's list and note were drawn by R3-V02 and built by the fix pass; the replay's 5.14a shows the superseded form, and the revoked and expired forms rest on `VerifyExportQueryHandlerTests` and `VerifyExportPageTests`.
- The query matches a hash's first row; two kinds can never share a hash in practice, and Verify answers for the first.
