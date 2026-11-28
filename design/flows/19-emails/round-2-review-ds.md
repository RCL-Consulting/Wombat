# Flow 19 round 2: the markup, accessibility, contrast and token review

Reviewed 2026-11-28 from the mail-markup and design-system side: the 90 mail boards in `round-2/` (the 38 messages at 600 and at 390, X01-X04, and K01-K08), the 38 `-txt` twins, the five Spec and two Steps boards, and `f19r2.css`,
against `design/flows/19-emails/round-2-ask.txt`, and `src/Wombat.Web/wwwroot/app.css` `:root`. Model:
`design/flows/18-platform-operations/round-2-review-ds.md`.

Method. **Static**, by script (Python `html.parser`, scripts in the session scratchpad, none in the repo) over each board's mail
(everything under `div.cv-mail`): every colour literal and `bgcolor`; tags and classes; `role`, `lang`, `dir`; heading order; every
`href`; the text pair of every text node (nearest `color` and nearest background) with WCAG relative luminance; the 600 and 390
mail markup diffed; each `-txt` twin against its HTML (every paragraph, list item and fact, every href, first line, the `--`
line, trailing spaces). **Rendered**: each mail's markup, with its own `<style>`, served alone and loaded in Chromium at 390 and
at 600 (41 mails x 2 widths): page overflow, any element past the viewport, the button's link and cell heights and widths, the
heights of in-text links, the side padding the media query gives. Chromium is not Outlook: Outlook and Gmail statements below are
**reasoning from the markup, marked inferred**, never rendered. Severity: must (a mail that would fail a reader or break in a
major client), should, nit.

## Tally: 0 must, 5 should, 8 nit

## What holds

- **Colours (M1).** Across all 90 mails there are 8 distinct colour values, every one a six-digit upper-case hex and every one an
  `app.css` `:root` token value: `#333333` (--text-color), `#FFFFFF` (--surface-color / --on-fill), `#686F77` (--muted-text),
  `#0B5CAB` (--link-color), `#DEE2E6` (--border-color), `#2D6CDF` (--secondary-color), `#2C3E50` (--primary-color), `#7B848D`
  (--input-border). 0 `rgb(`, 0 named colours, 0 short hex. `bgcolor` and `background-color` agree on every element (0
  mismatches); only `#FFFFFF` and `#2D6CDF` appear as a background. The Spec's bgcolor table lists exactly the boards that carry
  each (79 with the button, 11 white only): no board missing, none extra. The round-1 dictionary leak does not recur.
  `f19r2.css` holds 16 hex values, all tokens, no `@font-face`, no `url(`, no `@import`, every selector `.cv-*`.
- **Contrast, every pair actually used (computed).** `#333333` on `#FFFFFF` 12.63 (540 body runs, 90 h1, 42 h2, 21 link-lead
  lines); `#686F77` on `#FFFFFF` 5.09 (footers and labels, 440 runs); `#0B5CAB` on `#FFFFFF` 6.70 (links, 200 runs);
  `#2C3E50` wordmark 10.98; button label `#FFFFFF` on `#2D6CDF` 4.86 (79 buttons; the fill against white is also 4.86, over the 3:1
  line); copy box edge `#7B848D` 3.80 (not text, over 3:1); hairline `#DEE2E6` 1.30 (decoration only). No text pair below 4.5.
  Every figure the Spec states (Spec 2, the contrast table) is exact.
- **Dark-mode figures (R2-K).** The eight inverted pairs are right under `invert(1) hue-rotate(180deg)` (recomputed with the CSS
  hue-rotate matrix): `#CCCCCC`/`#000000` 13.08, `#8B929A` 6.68, `#69BAFF` 10.07, button `#000000` on `#5E9DFF` 7.74, wordmark
  `#B4C6D8` 12.01, copy box edge `#757E87` 5.09, hairline `#1A1E22` 1.25. All eight K boards carry the same eight-row table
  with identical figures.
- **No image, font, script or class dependence.** 0 `img`, `svg`, `script`, `link`, `form`, `mailto`, `target` inside any mail; 0
  `@font-face`; 0 CSS variables, flex or grid. The only classes in any mail are `w-pad`, `w-btn-t`, `w-btn`, `w-btn-a`, used only
  by the 480 px media query; every one of them has the same value inline (padding 24, a shrink-to-fit button table, a
  block-level link), so a client that strips `<style>` loses only the 16 px side padding and the full-width button. R2-X03 and X04
  show that, and rendered, X04 at 390 has no overflow.
- **Shell.** 90 of 90: preheader div first (`display:none; max-height:0; overflow:hidden; font-size:1px; line-height:1px;
  color:#FFFFFF; opacity:0`) with exactly 60 `&zwnj;&nbsp;`; outer table `role="presentation" lang="en" dir="ltr" width="100%"
  bgcolor`; an `<!--[if mso]>` ghost table of 600 around a `width="600"` table with `width:100%;max-width:600px`; all 689 tables
  `role="presentation"` with `cellpadding`, `cellspacing` and `border` set; no margin on any table (S3); nesting 3 deep at most;
  one h1 each, h2s (18 px) only in the digests, no skipped level; lists are `ul/li` (30 lists, 84 items), 0 presentation-table
  lists (S8). The mail is 4.2 to 12.0 KB, far under Gmail's 102 KB clip.
- **Links.** 270 anchors, every one absolute on `https://wombat.rcl.co.za`; 0 `href="#"` (S4); every button label says where it
  goes ("Open My authorisations", "Read your review"); every written-out URL is also the anchor's own text; every in-list link is
  the item's name. Every written-out link carries `word-break:break-all` alone (N4). One-time links appear only in I01-I03, M01-M04,
  P01 and their twins and K01, K08, X01, X04, at the real length: 25 x after `PLACEHOLDER-TOKEN-` in every registration link
  (43-character token), 41 x in every MSF link (59), 0 deviations.
- **Dates and times.** 0 unwrapped `HH:mm SAST` and 0 unwrapped ISO date in any mail's text (every one in a
  `white-space:nowrap` span).
- **Touch target and fit, rendered.** The button is exactly 44 px tall in all 79 mails at both widths (cell 44, link 44), 358 px
  wide at 390 (16 px side padding from the media query), shrink-to-fit at 600. 0 horizontal overflow at 390 or at 600 in all 41
  mail shapes, including X02's two 100-character names, X01's 100-character address, and the copy box at 390. The media query
  gives 16 px side padding at 390 and 24 px at 600 as drawn.
- **The twins.** Every `-390` mail is byte-identical to its 600 mail (inside the mail), differing only in the frame width. In all
  38 text twins: the first line is the h1, `--` is the separator with no trailing space (0 trailing-space lines in any twin), every
  paragraph, list item and fact of the HTML is in the twin, every href is in the twin; the only HTML text the twins omit is the
  button's "Or copy your link ..." / "If the button does not open ..." lead-in lines, which are lines about the HTML button.

## Must

None. No mail was found that fails a reader or breaks in a major client on the evidence above. The five shoulds below are the
nearest.

## Should

- **S1. Outlook for Windows makes only the button's text a link, and the Spec says otherwise (every mail with an action, 79;
  Spec S2 and the Spec 1 row).** The button link is `display:block; margin:-12px -24px; padding:12px 24px` inside a cell that is
  itself padded 12/24. Gmail, Apple Mail and Outlook.com honour that (rendered here: link 44 x 358). The Word engine of Outlook
  desktop ignores `display:block`, `margin` and `padding` on `<a>` (inferred, not rendered), so the 44 px is the cell's and the
  link is the 16 px text line inside it: a tap or click on the padding does nothing. Spec 1's S2 row says "it fills the cell, and it
  is 44 px in Outlook too": the cell is, the link is not. Fix, either: wrap a VML `v:roundrect` in an `<!--[if mso]>` block carrying
  the same `href`, 44 px high, `fillcolor="#2D6CDF"` and the label `#FFFFFF`; or change the Spec's sentence to "the cell is 44 px;
  in Outlook desktop only the label is the link" and leave the markup.
- **S2. The 1 px hairlines and the 16 px spacers have no `mso-line-height-rule:exactly` (every mail: 450 `height:1px` cells, 409
  `font-size:0` cells, 0 occurrences of `mso-line-height-rule`).** Each is `<td style="height:16px;line-height:16px;font-size:0">&nbsp;</td>`
  or the 1 px version. Outlook desktop does not honour `font-size:0` and treats a `line-height` as a minimum unless the rule is
  `exactly` (inferred), so the cell holding `&nbsp;` grows to one text line: a 1 px hairline becomes a line with 15 to 20 px under
  it, and each 16 px spacer a little taller. Layout survives; the vertical rhythm of the Letter does not. Fix: add
  `mso-line-height-rule:exactly` to those two cell styles (and, on the hairline, `font-size:1px` rather than 0). Do it in the shell
  once; it touches no colour and no word.
- **S3. Dark mode is drawn for one client behaviour, and the Spec names Outlook and Gmail clients as if they all did it (R2-K01-K08,
  Spec 2 "same pairs inverted").** The note says Outlook.com, Outlook for iOS/Android and Gmail for iOS "recolour a light mail". The
  filter is a full invert to pure black. A client that only darkens the grounds and leaves a mid-tone fill alone gives other
  pairs: the button label flipped dark on the kept `#2D6CDF` is 3.31:1 (`#202124`) to 3.86:1 (`#121212`), under 4.5; text left
  `#333333` on a `#121212` ground is 1.48:1, the wordmark `#2C3E50` 1.71:1, links `#0B5CAB` 2.80:1. Whether any client does that
  is unverified here; the meta `color-scheme: light` (T14) is what protects Apple Mail, and nothing protects the rest but the
  explicit `bgcolor` on every layer. Fix: say on the Spec that the K boards show the best case (a full invert) and list the
  partial-recolour figures above as the known risk, or add Outlook.com's `[data-ogsc]`/`[data-ogsb]` overrides to the one
  `<style>` block (a dark-mode hint is allowed by § CONSTRAINTS); do not claim all three clients invert.
- **S4. The digest's only actions are 14 px text links 19 px tall (R2-G02, G03, X03, K04; and the "Open ..." lines in their
  twins).** "Open Programme trainees", "Open MSF campaigns" and "Open Committee reviews" are bare 14 px `#0B5CAB` links alone in a
  paragraph (rendered at 390: 19 px tall, 21 px for the first two). The ask's rule is touch targets of at least 44 px at 390,
  and these are the digest's one action each (it has no button by design), standing alone, so the inline-text exemption does not
  cover them. The 8 px item gap passes WCAG 2.5.8's 24 px spacing, but not the ask's rule. Fix: set these three at 16 px and put them
  in a one-cell table padded 12 px top and bottom (a text-link row, no fill, so the digest keeps its no-button decision), which
  gives 44 px in every client including Outlook, since it is cell padding.
- **S5. Two Illustration mails carry hrefs that are not URLs (R2-P01 and its twin; R2-G02, G03, N02, N05, K04, X03 and
  twins).** R2-P01's button and copy-box links are `<a>` elements with no `href` at all (rendered as plain text colour, no
  underline in Gmail, nothing to tap), and its twin prints the bracket. The digest and nudge lists use hrefs such as
  `.../msf/reports/‹CampaignId›`, `.../committee/reviews/‹ReviewId›`, `.../programme/trainees/‹ProfileId›` and
  `.../activities/‹id›` (non-ASCII U+2039/U+203A in a URL). Both are the ask's own rule (a bracket where a value is not given),
  and the boards are chipped Illustration or FUTURE, so nothing is wrong on the canvas. The risk is the build: a string template
  written from these boards copies a dead anchor and an unencodable href. Fix: add a line to the Spec's code-changes list that
  every bracket in an `href` is a template value (`{CampaignId}`), and R2-P01's missing `href` is T340's route; do not copy the
  markup literally.

## Nit

- **N1. `a:hover{color:#0B5CAB}` is a no-op (all 90 mails' `<style>`).** It sets the link colour to its resting colour. The system
  has `--link-hover` `#084A8A` (app.css:61) if a hover is wanted, but it would be a ninth colour and the mail has no hover
  elsewhere. Delete the rule.
- **N2. `class="w-btn"` on the button cell is unused (79 mails).** The media query names `.w-btn-t` (table) and `.w-btn-a` (link)
  only. Drop the class, or the Spec's "classes" line is wrong by one.
- **N3. No `format-detection` or `x-apple-disable-message-reformatting` meta in the shell (Spec 2 "Document").** Apple Mail and
  iOS may autolink "10:00 SAST" or a bare date as an event, in the system blue and underline, inside the nowrap spans (inferred).
  Add `<meta name="format-detection" content="telephone=no, date=no, address=no, email=no">`; it is not a colour, a font or an image.
- **N4. `ul` indent and `li` spacing rely on `padding-left` and `margin-bottom` that Outlook desktop may not apply (30 lists).** The
  list is `padding:0 0 0 24px`, each `li` `margin:0 0 8px 0`. Word indents lists from margin and may drop the li's bottom margin
  (inferred): the 24 px indent becomes its default and the 8 px item gap may collapse. Nothing breaks. If the 8 px matters
  in Outlook, put `padding-bottom:8px` on a wrapper or use the spacer; otherwise say on the Spec that Outlook list spacing is
  approximate.
- **N5. In-list links and the footer's "My data rights" are 19 to 21 px tall at 390 (rendered).** N01, N04, C01, G02 items: 19, 21,
  or 40 to 45 when the item wraps. They are inline or in a list with an 8 px gap, so WCAG 2.5.8 AA holds by spacing; the ask's 44 px
  holds only for the button (S4 is the one place it is the only action). Say on the Spec that the 44 px rule is for actions.
- **N6. The written-out link is the raw URL as its link text, 98 to 102 characters.** A screen reader reads it letter by letter
  after the button already said where it goes. Standard for a fallback link and unavoidable for a copy box; if wanted, put
  `aria-hidden="true"` on the fallback line's anchor only where the button above it is present (not the copy box, which is the
  text a person copies). Inferred benefit; the boards are not wrong.
- **N7. The Spec's size line omits two uses.** Spec 2 lists 14 px for "footer, rules, the written-out link, the copy box"; the
  copy box's and the written-out link's lead-in sentences (14 px `#333333`, 79 mails) and the digest's three "Open ..." links (14 px
  `#333333` paragraph, link `#0B5CAB`) are 14 px too. `#333333` at 14 px is already in the contrast table (12.63), so only the
  line needs the words.
- **N8. Copy box wrap in Outlook desktop (inferred).** The copy box relies on `word-break:break-all`, which Word ignores. The longest
  link is the MSF one (about 102 characters, a 59-character unbroken token): at Consolas 14 px (about 7.7 px a character) the
  token is about 454 px against a 528 px cell at 600, so it fits at 600 without a break. At 390 Outlook desktop is not a client.
  No fix; noted so the claim "the link breaks inside 390" is not read as true for Outlook at a narrow window.

## The ask's checks

| Check | Result | Evidence |
|---|---|---|
| Every colour a six-digit token hex (M1) | Done | 8 values in 90 mails, 0 other; `bgcolor` = `background-color` on every element |
| Spec bgcolor table complete | Done | the table's two rows list exactly the 79 and 11 boards found |
| Contrast of every pair used | Done, all computed | 12.63, 5.09, 6.70, 4.86, 10.98 above 4.5; edge 3.80 over 3; Spec figures exact |
| Dark-mode figures | Done, with S3 | 8 pairs recomputed with the CSS matrix: exact |
| No img / font / script / class dependence | Done | 0 img, 0 `@font-face`, 0 script; 4 classes, all with inline equivalents |
| Tables `role="presentation"`, `lang`, `dir` | Done | 689 of 689 tables; 90 of 90 outer tables |
| Preheader | Done | 90 of 90, filler 60 |
| One h1, heading order | Done | 90 h1, h2 18 px only in 3 digests |
| Lists ul/li | Done | 30 `ul`, 0 table lists |
| Bulletproof button, padded cell | Done in browsers; S1 in Outlook | 44 x 358 at 390 in 79 of 79 |
| 44 px at 390 | Done for the button; S4 for the digest's actions, N5 for inline links | rendered |
| Nothing wider than 600, no overflow at 390 | Done | 0 overflow at 390 and 600 in 41 shapes, X01, X02, X04 included |
| `<style>` removed (X03, X04) | Done | rendered: padding 24, button shrink-to-fit, no overflow |
| 390 and 600 identical in markup | Done | 0 differences inside the mail in all 38 pairs |
| Text twin carries every link and fact, starts at the h1, `--` | Done | 38 of 38 |
| Outlook and Gmail survivability | S1, S2, N4, N8 (all inferred) | the ghost table and `max-width` fallback are present |
| Link text alone | Done | every action says its destination |
