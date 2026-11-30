# Flow 20 round 2: review from the design system and print

Reviewer: Sonnet, 2026-11-30. Scope: `f20r2.css` (`.pdf-*`), Spec 2 (frame, type, colour), every document board (P, D, U, M, X, C, G), the
Verify boards V01 to V04, against `execution/architecture/DESIGN.md`, `app.css` `:root`, BRIEF § 4.4 and § 5, and
`VerifyExport.razor`. Round 2's 48 sheets were rendered in a headless browser (Source Sans 3 and Fraunces from `design/system/fonts`;
a harness in the scratchpad, nothing in the repo touched). Every figure below was measured or computed, not read off the Spec.

Counts: **M 1, S 6, N 9, Q 3.**

## What holds

- **Colour is token-only.** Every `.pdf-*` colour is a `var(--token)`: text, muted-text, primary, success, warning, danger,
  input-border, border-color, header-bg. The boards add no colour on a sheet (the only literals are `a{color:#0B5CAB}` in the board
  `<helmet>`, which is `--link-color`, and K1's chips). No tint (`--*-bg`) is on a sheet.
- **Spec 2 § 8's figures are exact** (recomputed): text 12.63, muted 5.09, primary 10.98, success 5.88, warning 5.77, danger 5.95,
  input-border 3.80, border-color 1.30. Greys by luma 0.299/0.587/0.114: 12.63, 5.10, 11.20, 7.69, 6.39, 7.00, 3.84, 1.31. Every
  text pair is at least 4.5:1 in colour and in grey. Muted on `--header-bg` (4.57) is not used on a sheet (checked: no sheet puts muted
  text in a header cell).
- **Status words as colour are within the tokens' rule.** The rule bars semantic colour as words *on its own tint*. The status word is
  14 pt Bold on white (large text, needs 3:1, has 5.77 to 5.95), the same pairing `--danger-color` already has as validation text.
  The word is also the carrier, so colour is never alone. OK as drawn.
- **Fit.** All 48 sheets are 794 × 1123 px = 595.5 × 842 pt (A4); the portfolio body is 509.5 pt wide, the certificate's 495.5 pt.
  No cell, line or footer overflows horizontally (the footer's left text is 288 pt of a 495 pt line, with 50 pt for the brand; a 9 pt
  footer would be about 324 pt and still fit). The certificate has 150 to 217 pt spare in every state (C01 to C07), so it holds one page.
- **Space tokens map.** `--space-xs` to `--space-2xl` are 0.25, 0.5, 1, 1.5, 2, 3 rem = 3, 6, 12, 18, 24, 36 pt, exactly the Spec's
  use. The rule weights (0.75, 1, 2 pt) are consistent on every board.
- **Type ladder as rendered:** 8, 8.5 (mono), 9, 10, 11, 12, 14, 20, 26 pt; leadings 1.19 to 1.40; weights 400, 600, 700 only (Source
  Sans 3 ships all three as static instances; Fraunces 600 as a derived static). No sheet uses a size or weight the Spec does not list.
- **Verify boards use real classes.** All classes on V01 to V04 exist in `design/system/components/bundle.css`; V04 equals what
  `VerifyExport.razor` builds (First generated, Exported, Trainee, First exported by, Filter, File, the IdsNote). V01 to V03's new
  `dl` rows are the proposal and say so.

## Must-fix

| # | Board(s) | Defect | Fix |
|---|---|---|---|
| M1 | Spec 2 § 7, `.pdf-mono`, D01, P01, U01, X01 to X03, X07a, X07c | The commands box is `--font-mono` = `Consolas, "Courier New", monospace`. Consolas is not on the Ubuntu server and cannot be shipped; the Spec's "fonts shipped" list is Source Sans 3 and Fraunces only. QuestPDF would fall back to whatever the host has, so the box would differ per machine, break the byte-identical re-render (S11's spike), and change the wrapping of a command the reader must type. The boards render in Consolas only because the designer's machine has it. | Name and embed a mono face, OFL and GPLv3-compatible, with its licence beside the others (S12): recommend **Source Code Pro Regular, static** (Adobe, same family and licence handling as Source Sans 3). Say in Spec 2 § 7 that `.pdf-mono` is that font, and redraw the boards that carry the box (one rule: `f20r2.css` `.pdf-mono`). Add it to the spike. |

## Decisions for the operator (Q1 to Q3)

| Q | Question | Recommendation |
|---|---|---|
| Q1 | **The print floor.** 8 pt footer and 9 pt muted text are the smallest text on the sheet. The footer carries the only machine address on every page ("Check this file at https://wombat.rcl.co.za/portfolio/verify") in `--muted-text` (5.09:1). Muted grey at 8 to 9 pt Regular passes on screen but thins on a 300 dpi laser (toner dither), and an 8 pt Source Sans x-height is about 3.6 pt. | **Footer 9 / 11 pt, still `--muted-text`** (fits: 324 pt of 495). Keep muted at 9 pt for labels, leads and keys (they are secondary), but print **the footer's address and the level key's labels in `--text-color`**. Nothing goes below 9 pt except the mono at 8.5, which the new font should match (set it to 9). |
| Q2 | **Hairlines and the header band vanish in black and white.** `--border-color` is 1.30:1 and `--header-bg` 1.11:1 (grey 1.31 and 1.11). On a photocopy or a 1-bit fax the row dividers, running-header and footer rules and the table header band can drop out. The design system says border-color is "hairlines only", so it is used as specified; but a printed table with no visible row rules is a worse table. The header row survives (SemiBold plus a 1 pt `--text-color` rule). | **Keep `--border-color` for the running header and footer rules; draw table row separators and the card's inner `.pdf-part` rule at 0.5 pt `--input-border`** (3.80:1, still a token, still light). Show the band on the boards as barely there, since it prints as nothing. If the operator wants the system's rule kept to the letter, accept the loss and say so on the Spec. |
| Q3 | **Verify says "Certificate verified" in a green success alert for a STAR that is superseded, revoked or expired** (V02, and the other forms in its note 4). The green edge and the Alert icon read "good" over the sentence "STAR #2 is no longer in force". The tokens say colour is an edge and an icon; here two edges (genuine, but dead) are one. The status sentence is also a plain `<p>`, where the built alert bolds its first sentence. | **Two alerts: the success alert says the file is genuine; below it a warning alert (`--warning-color` edge) carries the status, its first sentence bold** ("**STAR #2 is no longer in force.** Superseded by STAR #18, issued 2026-11-29."). For "in force today" keep one success alert with the sentence bold. Both are `Alert` kinds the component has. |

## Should-fix

| # | Board(s) | Defect | Fix |
|---|---|---|---|
| S1 | X07a, X05 | `.pdf-body{overflow:hidden}` hides content on two boards. **X07a** (100 + 100-character name): the checking box runs 35 pt past the body, so its last lines (the "Every copy" sentence and the IdsNote) are cut and the board shows a page that will not exist. **X05**: the second committee card (Closed) is cut 42 pt from its end, though the Spec says a card is kept whole (it would move to the next page). No other board clips (measured: 46 others have slack of 23 pt or more, 0 clipped). | Draw what the build does. X07a: say whether the box moves to page 2 (then page 1 is not "nothing else", and the title page is a Spec exception) or the contents shrink; draw page 1 and the spill. X05: end the board on the card that fits and note that the next card starts the next page. Add a build test that no `.pdf-body` child ends below its box. |
| S2 | C01 to C05, G06 to G10; Spec 2 § 6 "Status box" | The status box is a 1 pt rounded box with a 2 pt left rule in the state's colour, radius 4 pt. QuestPDF's Border and CornerRadius are uniform; a different left thickness and colour on a rounded box is not one call (it needs a 2 pt bar inside a rounded box, which CSS does not draw: the browser curves the rule with the corner). Also "the same box in all states" holds for its parts, not its size: 51.5 pt (Active), 65.5 (Superseded, Expired), 79.5 (Revoked, with its reason line). | Say how it is built: a 1 pt rounded box with a 2 pt square bar drawn in it, and redraw the boards that way; or give the status box square corners. Say that the box grows by lines and that the structure (word, then lines) is what is shared. Put it in the spike. |
| S3 | G06 to G10 | The greyscale boards prove text contrast, not that states can be told apart. In grey the three state colours are 83 (success), 95 (warning), 89 (danger) of 255: a 12-level spread, so the rule bar and the word look the same for Active, Revoked and Superseded, and Superseded and Expired are one colour in colour as well. Only the words differ, and "No longer in force · " is the same first three words on three states. | Keep the word as the carrier (S8), but (a) add one board with the C01, C03, C04 and C05 status boxes side by side in grey, (b) put the differing word first or on its own line ("**Superseded** · no longer in force"), and (c) state on Spec § 8 that the colour is redundant in print. |
| S4 | Spec 2 § 7, Footer | The mark is 10 × 10 pt. Its smallest documented use is 28 px (21 pt). At 10 pt the face's burrow and cross are about 0.5 pt (3.3 units of 64), thin at 300 dpi; the gradient and the clip path must also survive QuestPDF's SVG. | Add to the spike: the mark and wordmark at 10 pt rendered at 300 dpi, in colour and in grey, read by a person, and one SHA-256 across two renders. If the face is lost, keep the disc and the word. |
| S5 | V01 to V04 | The proposed `dl` rows and the verified sentence are not what the built Alert makes: the built first sentence is `<strong>`; V01 to V03's "STAR #1 is in force today." is a plain `<p>`, though it is the fact the reader came for. Also V01 to V04's label uses `<span class="required-mark">*</span>`; the built page writes `<span aria-hidden="true">*</span><span class="visually-hidden">required</span>`. | Bold the status sentence (see Q3); draw the label as built so the build is not asked to change a flow 13 control. |
| S6 | Spec 2 § 7, `.pdf-eyebrow`, `.pdf-toc-row` | Two CSS-only effects have no QuestPDF equivalent as written: `text-transform: uppercase` (the string must be upper-cased in code, and the stored word "Portfolio" is the board's) and `font-variant-numeric: tabular-nums` on the contents' page numbers. | Say on Spec 2: eyebrow is upper-cased in code (invariant culture); page numbers rely on Source Sans 3's default tabular digits (check in the spike) or the column width, not the feature. |

## Nits

| # | Board(s) | Note |
|---|---|---|
| N1 | Spec 2 § 7 | "Italic 400 is shipped, unused": do not embed it; it adds size and a second font to the determinism check. |
| N2 | Spec 2 § 7 | Fraunces SemiBold static instance: state the `opsz` it is cut at. CSS auto sets about 12 at 9 pt; a 9 pt cut is sturdier at 10 pt of mark. |
| N3 | `f20r2.css` | Off-scale spacing: 4.5, 9, 1.5 pt (6, 12, 2 px) and 15, 24, 96, 128, 132 pt columns are not `--space-*`. Spec 2's table lists the scale, not these. Add one line: "box padding 9/12 and the half steps are print-only" so the next reader does not map them. |
| N4 | Spec 2 § 7 | 10, 11 and 12 pt are three neighbouring sizes (body, h3 and statement, programme sentence). h3 at 11 pt Bold over 10 pt body relies on weight. Fine; consider 11 for both the statement and the programme sentence. |
| N5 | R2-P01 note 9 and Spec § 6 | "Nothing essential sits in the outer 28 pt" is unclear: the margin is 43 pt and nothing is drawn in it. Say "nothing is drawn inside the margin; the 15 mm margin clears every desktop printer's 5 mm unprintable edge". |
| N6 | `.cv-*` | K1 uses literal `rgb()` for chips and the margin line, not tokens. Board scaffolding, not shipped; fine, but the chip text colours are not contrast-checked. |
| N7 | `.pdf-sheet` | `overflow:hidden` on the sheet and the body makes S1 invisible. Consider `outline: 1px solid` red on any board whose body overflows, so a clipped board is obvious in review. |
| N8 | Certificate, X boards | One page, evidence one line each, unbounded: the Spec gives 150 to 217 pt spare for two evidence lines. State the cap (12 rows fit about 150 pt) or say what a 20-activity STAR does. |
| N9 | `.pdf-key`, `.pdf-lead` | The title page's commands block overrides `.pdf-lead` with an inline `color: var(--text-color)` (P01). Give it its own class so the rule is in the CSS the build reads. |

## Items checked with no finding

- Margins: 43 pt portfolio and 45 / 50 pt certificate are drawn correctly on the dashed guide; the footer sits inside the bottom margin.
- Weights: 600 appears only for labels, codes, the running header's name, issuer and wordmark; no sheet uses 500 or 800.
- DESIGN.md non-negotiables: no Bootstrap class, no Bootstrap icon, no inline `<style>` on a page (the boards' `<helmet>` is board
  scaffolding), no raw hex on a sheet. The Verify boards stay on flow 13's classes.
- Greyscale boards G01 to G05 (running pages) are legible: the only grey-dependent device is the header band, covered by Q2.
