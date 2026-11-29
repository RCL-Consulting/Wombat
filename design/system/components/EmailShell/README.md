# EmailShell

The mail shell (`EmailTemplateBase.Render`, `src/Wombat.Application/Common/Email/Templates/EmailTemplateBase.cs`; the
document a template fills `Common/Email/EmailDocument.cs`; the eight colours `Common/Email/EmailPalette.cs`; the words
every mail prints a day, a time, a count or a name with `Common/Email/EmailWords.cs`; the links `Common/Email/MailRoutes.cs`):
**the one renderer every mail Wombat sends goes through, an HTML body and its plain-text twin from one document a
template builds out of plain text.** A template writes no markup and no colour; the shell encodes every value and owns
every literal. Flow 19 (T403 with T320, 2026-11-29, `921a8c6c`, with `cc4e35f9`; Spec § 8–12, boards R3-N02, I01, A01 and
G02 held exactly by `EmailShellTests`, the K boards for dark mode, R3-X01 to X04 for the cross-cutting rules; Q2–Q5, Q11,
T5, T14, T15, S1, S11, N1, N5, dsS2–dsS4, dsN1, dsN3) made it. Until then `WrapHtml` put each template's own markup in a white
card on a #f4f4f4 ground, in Arial, with colours in a `<style>` block alone (#2563eb, #1a1a2e, #888) that no token held, a
footer of "This is an automated message from Wombat. Please do not reply to this email.", and no preheader.

**A mail is not a page.** None of app.css's classes, tokens or components reach it, and `app.css` is never edited for a
mail; the record is here so a design for a mail starts from what ships. The mails themselves are recorded by family:
ActivityMoveEmails, CommitteeEmails, ReminderEmails, AccountEmails, MsfEmails.

## The document (`EmailDocument`)

| Part | What it is |
|---|---|
| `Subject` | The subject; also the HTML's `<title>`. |
| `Preheader` | The inbox's preview line, one or two sentences that add to the subject ("Waiting 6 days. It is in your Activity inbox."): first in the body, hidden, never in the twin. |
| `Heading` | The one h1, as a rule not the subject repeated (T5): "A request waits for you", "Your review is ratified". Two families keep the subject's words: a data rights decision's h1 is its subject ("Your Export request was approved", R01 to R04; the erasure's is shorter, R05), and a moved activity's is its subject less " · ‹EPA›" ("Your Mini-CEX (Paediatrics) moved to Completed", A02 to A04). |
| `Greeting` | "Hi Thandi," only where a template took a first name before flow 19 (the nudge, the draft reminder, the digest; T15), and the graduation's "Dear Lerato Molefe,"; through `EmailWords.Greeting`, which gives none for a blank name. |
| `Body`, `AfterAction` | Blocks above and below the action: `EmailParagraph` (runs of `EmailText`, `EmailNoWrap`, `EmailLink`, `EmailAddress`), `EmailFacts` (`EmailFact(Label, Value)`; the shell writes the colon), `EmailList` (an optional h2, its muted rule, `EmailListItem(Name, Url, Detail)`, and what closes it), `EmailClosingLink` (with an optional `Lead` and `Tail`). |
| `Action` | At most one `EmailAction(Label, Url, OneTime)`; none on the digest and the erasure. |
| `Footer` | `EmailFooter(Why, Ask, OptOutUrl)`. |

## The parts, in order (the preview's first four mails)

- **The preheader**: a hidden `div` (`display:none`, 1px, white, `opacity:0`), its sentence, then `&zwnj;&nbsp;` sixty times
  so a client's preview stops there (N1).
- **The frame**: a 100% table on #FFFFFF (`w-bg`), Outlook's ghost table of 600 in a conditional comment, the frame
  `width="600"` styled `width:100%;max-width:600px` (S1); 24px sides, 16px under 480px (`.w-pad`).
- **The header**: "Wombat" as text, never a link or an image, in Fraunces, Georgia, "Times New Roman", serif, 24px 600,
  #2C3E50 (`w-wm`); the hairline under it, 16px above and 24px below. A hairline is a bordered 1px cell; a spacer a cell of
  8, 16 or 24px, `mso-line-height-rule:exactly` on both (dsS2).
- **The content**: the h1 (24px 600, 1.25, #333333) and a 16px spacer; the greeting; paragraphs 16px / 1.5 #333333, 16px
  apart, breaking at a word; **facts lines** 4px apart, the label #686F77 with its colon, the value #333333, a 16px spacer
  after the last ("EPA: PAED-010 — Leading and operating within a clinical team", "Level: 4"); **a list**'s h2 18px 600, its
  rule 14px #686F77, the `ul` indented 24px, each item 16px and 8px apart, its name the link and its detail after a
  `<br>`, or "‹name›: ‹detail›" when it has no link; **a closing link** alone in a cell padded `12px 0`, a 44px target
  (dsS4), with words around it as text in the same cell ("and 30 more on Programme trainees.", R3-G03).
- **The action**: one 44px button cell, #2D6CDF, radius 6, padded `12px 24px`, the link filling it (16px 600 #FFFFFF,
  `display:block`, `margin:-12px -24px`), no VML. Then, for an ordinary link, the link written out in 14px #686F77: "If the
  button does not open, copy this link into your browser: ‹url›", the URL breaking anywhere. For a link that works once
  (the invitation, an MSF request, the reset: `OneTime`), **the copy box** instead: "Or copy your link into your
  browser:" (14px #333333), then the URL in a box with a 1px #7B848D edge, radius 6, padded `10px 12px`, in Consolas,
  "Courier New", monospace, 14px.
- **The footer**: the hairline, a 16px spacer, then 14px #686F77 paragraphs 8px apart: **the why** ("You got this email
  because …", one, always); **the ask line**, only where a person can be named ("Questions about this invitation: ask
  Nolwazi Mbatha."); on a periodic mail **the opt-out**, "On My data rights, under Reminder emails, tick “Stop the regular
  reminder emails” and press Save. That also stops the other regular reminder emails.", My data rights the link; and last
  on every mail "Replies to this address are not read." No unsubscribe link, no `List-Unsubscribe` header, no Reply-To
  (Q3, Q11).
- **Under 480px** (the preview's fifth mail): the sides 16px and the button the column's width, its label centred.

## The text twin (the preview's last block)

The h1; then each block one blank line apart: the greeting; each paragraph, an inline link's URL on its own line after
it; a list's h2, its rule and its items with no blank line between them, each "  - ‹name›: ‹detail›" over its URL
indented four spaces; facts lines together; the action as "‹Label›:" over its URL; a closing link the same way. Then
`--` and each footer sentence a paragraph, the opt-out's URL on its own line. No "Wombat" line, no preheader, no hand
wrapping, `\n` line ends. `MailAssert.TwinsAgree` holds every sentence and link of the HTML to it, in order.

## Words (`EmailWords`)

- **A day ISO, a time HH:mm SAST, both unbreakable**: "2026-11-12", "05:05 SAST", "2026-11-29 at 05:53 SAST", the day by
  `ProgrammeCalendar.DateOf`; the shell keeps every such run it finds, in any value, in one `white-space:nowrap` span.
  `EmailTimeAgreesTests` holds them to the pages' `SastTime`.
- Counts by `Count` and `Days` ("1 day", "8 days", "less than a day"); a list of moves by `OrList` ("Complete or
  Decline"); an EPA by `Epa` ("PAED-001 — Providing paediatric emergency care to children"); a person by `Name`, no title,
  no pronoun; nobody to name is `EmailWords.Unnamed`, "Someone", and that mail has no ask line.
- An address in running text (`EmailAddress`) may break anywhere (R3-X01).
- **No free text written about a person** anywhere in a mail or a log line: no note, reason, rationale, condition,
  decision note or form answer (T101, D58). `MailAssert.HoldsNone` asserts it.
- Every link absolute on `Wombat:BaseUrl` through `MailRoutes.Absolute`, each a page's `@page` (`MailRoutesTests`); a
  one-time link only in its own recipient's mail. The previews show the production base, `https://wombat.rcl.co.za`.

## Colours (Spec § 9; `EmailPalette`, held to app.css's `:root` by `EmailPaletteTokensTests`)

| Literal | Token | Where | On #FFFFFF |
|---|---|---|---|
| #333333 | `text-color` | body, h1, h2, values, the copy box's lead | 12.63:1 |
| #686F77 | `muted-text` | footer, fact labels, a list's rule, the written-out link's lead | 5.09:1 |
| #0B5CAB | `link-color` | every link | 6.70:1 |
| #FFFFFF | `on-fill`, `surface-color` | the ground, the copy box, the preheader; the button's label | 4.86:1 on #2D6CDF |
| #2D6CDF | `secondary-color` | the button cell | 4.86:1 |
| #2C3E50 | `primary-color` | the wordmark | 10.98:1 |
| #7B848D | `input-border` | the copy box's edge, never text | 3.80:1 |
| #DEE2E6 | `border-color` | hairlines only | 1.30:1 |

**Every colour is inline on its element**, so a client that strips `<style>` loses nothing (R3-X03, X04); the `<style>`
holds `body`, `a`, the 480px query and Outlook.com's seven `[data-ogsb]`/`[data-ogsc]` overrides, each repeating an
inline value (dsS3). The metas say light (`color-scheme`, `supported-color-schemes`). A client that inverts the whole
mail keeps every pair legible (13.08:1 body, 6.68:1 footer, 10.07:1 links, 7.74:1 the button); one that recolours part of
it is the known risk (inferred: a dark label on the kept button 3.31:1).

## Type

`'Source Sans 3','Segoe UI',system-ui,-apple-system,Roboto,Helvetica,Arial,sans-serif` on every text element; Fraunces for
the word Wombat alone; Consolas for the copy box. **None is loaded**: no `@font-face`, no `<link>`. 24px the wordmark and
the h1, 18px an h2, 16px the body, lists, facts, the button and closing links, 14px the footer and the link's lead.

## Never in a mail

No `<img>` (Q2), no loaded font, no `<link>`, no `<script>`, no tracking, no `href="#"`, no margin on a table, no colour
but the eight, no colour only in `<style>`. `MailAssert.Shell` checks each, and every template's test calls it.

## The preview

Each mail in the Email group's previews is the body the build rendered (`design/baseline/mail/`, T403 step 7: 27 from the
replay's SMTP sink, 16 rendered from the templates with the boards' values; the folder is git-ignored, so a clone has
neither the captures nor the previews' source, and the captures are retaken by a replay's step 7), inline styles and all, with the base URL
put to production's; the caption over it is the inbox's line, the subject in bold and the preheader after it. The
`<head>`'s `<style>` is left out: its `body` and `a` rules would be the preview's, its overrides match nothing in a
browser, and the 480px query is repeated under `.pv-mail--390`. These previews are the only ones in the system with
literal colours, because a mail's colours are literals. They are drawn in the system page's loaded Source Sans 3 and
Fraunces; a mail loads no font, so a client falls back along the mail's own stack (Segoe UI, Georgia, …) and its line
breaks will differ from the preview's.

The values are the captures': each was taken on its own day (the replay's, or the boards' for a rendered one), so the
previews do not share one "today".

## Known gaps

- Real mail clients are not rendered (Outlook desktop's Word engine, Gmail's clipping, Apple Mail): Chromium is the only
  engine the build and the replay had; Spec § 9's client notes are inferred.
- No unsubscribe link or `List-Unsubscribe` header (Q11, later).
