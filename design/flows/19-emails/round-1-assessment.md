# Flow 19 round 1: assessment (T403 step 5)

Read-only, at HEAD `66a17cf1` (the boards are that commit). Canvas "Wombat 19". Boards:
`design/flows/19-emails/round-1/` (Main.dc.html, the spec; 19 `f19r1-*` boards; `f19r1.css`; `canvas.json`), every
board's text and markup read. Against the brief `design/flows/19-emails.md` and the ask sent, `round-1-ask.txt`. `A/` =
`src/Wombat.Application/`, `I/` = `src/Wombat.Infrastructure/`, `W/` = `src/Wombat.Web/Components/`, `T/` =
`A/Common/Email/Templates/`, `job` = `I/Scheduling/Jobs/WeeklyCoordinatorDigestJob.cs`. **Obs** = observed in the code,
a capture or the boards. **Inf** = inferred (a client's behaviour not rendered here, or a reading of code not run).

**Q1–Q6 are settled** (the operator, 2026-11-28; Q6 is D58). Unlike flows 17 and 18, the ask stated them as settled
(`round-1-ask.txt:183–197`), and no board contradicts one (§ 3).

## Summary

- **Pick A, the Letter, with two parts of C:** C's copy box for a one-time link (the registration, MSF and reset mails
  only), and C's facts as "Label: value" lines. No band, no tinted panel, no context line.
  - **Why A:** one white surface, so a dark-mode client that inverts colours has one ground and one text colour to
    turn. It has the fewest nested tables and `bgcolor`s for Outlook. At 390 it keeps the widest measure (342 px,
    against B's 308). Its lists are real `ul`/`li`. Its text twin is the HTML with the markup taken off. It needs no
    exception to Q1 for the admission mail, which names no institution (T373). It is the cheapest shell to write once
    as a C# string and fill per message.
  - **Why C's copy box:** the brief's goal says a one-time link is "obvious and copyable". C's box (white, a
    `--input-border` edge, monospace, `word-break:break-all`) does that best. A's link sits in 14 px muted running text
    under "If the button does not open…".
  - **Why C's facts lines:** "Invited by: Nolwazi Mbatha" is the same line in HTML and in text. A's label-over-value
    pairs take two lines a fact, and B's two-column table squeezes the label at 390.
  - **Not B:** its card is #FFFFFF on #F8F9FA, 1.05:1, with a 1.24:1 hairline (computed). It is barely a card in light
    mode and gone once a client inverts both surfaces. It uses more nesting, its lists are presentation tables, and its
    context line ("Kgosi Kgari Teaching Hospital · Invitation") would need an exception for the admission mail. Its one
    gain is facts before the action. That is better solved by putting the fact a reader needs before acting (the
    expiry) in the body sentence, as every board already does (S7).
  - **Not C whole:** it is the heaviest shell. Outlook ignores `max-width`, so its band spans the window. Its panel
    "says act" on mails with no action (the designer says so). Its text twin's `=` and `-` underlines need computed
    lengths. And its footer band is broken on every C board (M1).
- **Musts:** M1 C's footer colour is a leaked Python dict; M2 the digest invents a review time; M3 the digest's MSF rule
  is wrong against the job; M4 the typical digest's people cannot be in A.2.6's digest.
- **The canvas saw no capture** (spec § 1, said plainly as asked): `project/ref/baseline/` was not there when round 1
  was drawn. This is flow 16's lesson repeated (BRIEF § 11). § 5 says what it cost: little, but M2 is one.
- **Contrast:** every figure in the spec's § 4 is right (recomputed, § 2). The footer's 3.54:1 today becomes 5.09:1 in
  A.

## 1. What was drawn

| Shell | Boards | What each shows |
|---|---|---|
| A · Letter | Invitation 600, 390, text; Digest 600, 390, text | Wordmark on white, hairline, h1, body, button, link written out, facts stacked, footer under a hairline |
| B · Card on a ground | the same six, plus Invitation 390 "images off, `<style>` stripped" | Wordmark on #F8F9FA, white card (context line, h1, body, facts table, button, link), footer on the ground |
| C · Band and link panel | the same six | #052767 band with a white wordmark, institution over h1, button and copy box in an #F3F8FF panel, facts as lines, footer band |
| Spec (Main) | 1 | § 1 files (none opened), § 2 three structures, § 3 parts with literal values, § 4 contrast, § 5 subjects and preheaders, § 6 NEW/PROPOSED/DATA, § 7 questions |

- **The 390 boards are the 600 markup at 390.** The shells are fluid, so this is right (Obs: `diff` shows only the
  title, the width and the caption).
- **The images-off and `<style>`-stripped board** differs from B's 390 only in dropping the one media query (Obs). Under
  Q2 no mail holds an image, so "images off" shows nothing a 600 board does not (Q15).
- **Not drawn, as the spec says:** dark mode, the long name and address, PAED-012's title, heavy volumes. These are for
  round 2.

## 2. The shells against the brief

| Criterion (brief § 1) | A | B | C |
|---|---|---|---|
| Images off (Q2) | Equal: no image in any mail; the wordmark is text (Obs: no `<img>` inside any `f19-mail`) | Equal | Equal |
| `<style>` stripped | Equal: every element styled inline, every link coloured inline (Obs); only the button's full width under 480 px is lost | Equal | Equal |
| Dark-mode inversion (Inf: none drawn) | One ground, one text colour: inverts cleanly | Two surfaces at 1.05:1 become two near-blacks; the card is lost but for the hairline | The band may be re-coloured by Outlook.com and lightened by a full-invert client; the panel's edge is the action colour on two tints |
| Outlook (Inf) | Fewest tables and `bgcolor`s; needs S1–S3 like the others | One more nesting level and four `bgcolor`s | The most: band, panel, copy box, footer band |
| 390 px | 342 px measure | 308 px (ground 16 + card 24 a side); the facts table's 40% label wraps "Speciality / sub-speciality" | ~284 px inside the copy box: a production link breaks over about three lines, which is fine |
| Text-twin parity | The HTML without its markup | Hyphen rules: easy | `=`/`-` underlines need computed lengths in C# |
| One-time link copyable | Weakest: 14 px link under a muted line | As A | **Strongest:** a box that reads as a thing to copy |
| Accessibility | One h1, h2s smaller (18 px), lists `ul`/`li` | Lists as `role="presentation"` tables: no list semantics | As B |
| Cost as one C# shell | Lowest: header, title, body, optional action, optional facts, optional lists, footer | Medium | Highest; the band, panel and footer band each have a dark-mode and Outlook case |

**Contrast, recomputed** (WCAG relative luminance; Obs). These match the spec's § 4 to two places. #333333/#FFFFFF
12.63; #686F77 on #FFFFFF 5.09, on #F8F9FA 4.83, on #F1F3F5 4.57; #0B5CAB on #FFFFFF 6.70, on #F8F9FA 6.36, on #F1F3F5
6.03, on #F3F8FF 6.28; #FFFFFF on #2D6CDF 4.86; #2D6CDF against #FFFFFF 4.86, against #F3F8FF 4.55, against #F8F9FA
4.61; #FFFFFF on #052767 14.07; #2C3E50 on #FFFFFF 10.98, on #F8F9FA 10.42; #7B848D on #FFFFFF 3.80; today's #888888
3.54 and #2563EB 5.17. The spec does not list B's card (#FFFFFF on #F8F9FA 1.05; #DEE2E6 on #F8F9FA 1.24). These are
not text, but B's structure rests on them. **C's footer as drawn** is not #F1F3F5 (M1).

## 3. The settled decisions, and the rules

- **Q1 voice:** header is the wordmark alone in all three (Obs). B's and C's institution line sits in the body, which
  Q1 allows. It cannot be on every mail, though: the admission mail names no institution by decision (T373). With A
  there is no line to except.
- **Q2 images:** no `<img>` inside any mail (Obs). The mark appears only in the boards' caption bar.
- **Q3 reply:** no Reply-To. The footer says why ("You got this email because Nolwazi Mbatha invited this address to
  Wombat. If you did not expect it, ignore it: nothing happens unless you register.") and whom to ask in words ("ask
  Nolwazi Mbatha. Replies to this address are not read."). Both are true of every invitee Prof Mbatha invites. For Dr
  Kruger see Q14.
- **Q4 type:** both stacks are exactly Q4's on every element (Obs). Single quotes inside the `style` attribute; the C#
  raw string keeps them.
- **Q5 dates:** ISO days throughout. The one time drawn is invented (M2).
- **Free text:** none on any board (Obs).
- **The one-time link only in its own mail:** the registration link is only in the invitation (Obs).
- **`lang`:** the boards' `<html lang="en">` and today's shell (`T/EmailTemplateBase.cs:12`) both have it. Gmail drops
  the `html` element (Inf), so the shell's outer table should carry `lang="en"` too (N3).
- **Heading order:** one h1 per mail and h2s below it, sized smaller than the h1 (18 px; 17 px in B), which fixes
  today's digest (h2 over h1) (Obs).

## 4. Correctness against the code

**The registration link.** The boards' `/account/register/start?token=…` is right: `InvitationLinks.RegistrationUrl`,
`A/Features/Invitations/InvitationLinks.cs` (T373; the start path answers 303 to `/account/register`) (Obs).

**What the invitation knows** (`T/InvitationEmail.cs:24`): `toEmail`, `roleAndScope` (one composed string, "Trainee in
Paediatrics / Paediatrics at Kgosi Kgari Teaching Hospital"), `registrationUrl`, `expiresOn`, `deliveryKey`. No
inviter. The `Invitation` row stores `IssuedByUserId` and `IssuedAsRole` (`IssueInvitation.cs:149–153`), so the
inviter's name is DATA, as the spec says. The role, speciality and institution as separate facts are DATA too, which
the spec does not list: the template gets them composed. Resend rewrites only the token, the issue time, the expiry and
the delivery failure (`ResendInvitation.cs:150–155`). A resent mail's inviter is therefore the original issuer, not
whoever pressed Resend (Inf).

**The digest's three lists** (`job`, `DigestForAsync`):
- **Trainees at risk:** current registrars the Coordinator may read, at their institution, with nothing filed since the
  later of their admission and 30 South African days before the run. A registrar admitted under 30 days ago is not
  listed (`job` remarks; T358 E5). The job has each one's last filing (`FilingMoments.LastFiledAsync`), so the detail
  line can say when (S5). Home's card and Programme trainees' filter read **"Nothing filed in 30 days"**
  (`W/Shared/Programme/ProgrammeWords.cs:352`, `:372`), and the pages say "registrars".
- **MSF:** campaigns in state `UnderReview`, kept to those the recipient runs (`MsfCampaignRules.WhereRunBy`). For a
  Coordinator that is **every campaign about a registrar at their institution**, never one about themselves; for an
  Administrator, every campaign (`MsfCampaignRules.cs:516–521`). `UnderReview` is what `Close` sets, by a person or by
  the auto-close job (`MsfCampaign.cs:162–172`). The pages label it "Under review", and the action is "Review and
  release" (`W/Pages/MultiSourceFeedback/MsfCampaignText.cs:74`, `:521`), done on `/msf/reports/{CampaignId:int}`.
  So the spec's reading, "Your campaigns whose report waits on your review", is wrong in "your" (M3). Today the job
  passes only `"{Template.Name} (campaign #{Id})"`. The subject's name, the window and the id are DATA.
- **Committee reviews:** state `Scheduled`, `ScheduledOn` from the run's **UTC** date to seven days on (eight days
  inclusive), on a panel at the Coordinator's institution, readable by them (`job:198–199` window, `:230–236`, `:283–303`).
  `ScheduledOn` is a `DateOnly`: **a review has a day, not a time** (`src/Wombat.Domain/CommitteeDecisions/CommitteeReview.cs:59`)
  (M2). Its type reads `CommitteeDecisionWording.ReviewTypeLabel(type, isFormative)`: "Annual progression review",
  "Pre-graduation review", "Entrustment-only review" or "Formative check-in" (`A/Features/CommitteeDecisions/
  CommitteeDecisionWording.cs:171–200`). This is in Application, so the job can call it.
- **Schedule:** `"0 8 * * 1"` UTC, Mondays 10:00 SAST (`job:97`). That matches the footer. But Run now (A.2.4, A.2.6)
  and the host's catch-up after a restart (`I/Scheduling/ScheduledJobHost.cs:251`) run it at other times. So "As read
  on Monday ‹date› at 10:00 SAST" is false on every replay run (S6).

**The opt-out** (`W/Pages/Profile/MyDataRightsWords.cs:121`, capture `act-A/A.2.3-1`): a checkbox "Stop the regular
reminder emails" under the section **Reminder emails** on **My data rights**, then **Save**. The boards' "That also
stops the draft and assessor reminders" is true (`RemindersHelp`, `:133`) (Obs).

**The bracketed routes, filled** (`@page` in `src/Wombat.Web`, Obs):

| Bracket on the boards | Route | Page |
|---|---|---|
| ‹Sipho Ndlovu's progress page› | `/programme/trainees/{ProfileId:int}` (by trainee-profile id; DATA) | `ProgrammeTraineeDetail.razor`, headed by the registrar's name; Coordinator admitted |
| ‹Programme trainees page› | `/programme/trainees?filed=true` (`ProgrammeLinks.NothingFiled`) | Programme trainees filtered to Nothing filed in 30 days, as Home's card foot links it |
| ‹Committee reviews page› | `/committee/reviews` | `ReviewsSchedule.razor`, "Committee reviews" |
| `/msf/reports/‹CampaignId›` (drawn) | `/msf/reports/{CampaignId:int}`: right | `CampaignReport.razor`, "MSF report for Lerato Molefe", where Release is |
| `/committee/reviews/‹ReviewId›` (drawn) | `/committee/reviews/{ReviewId:int}`: right; Coordinator admitted | `ReviewDetail.razor` |

**The designer's § 7 questions, answered:**
- *Dr Kruger's inviter:* the code's precedent is flow 11's F3. An invitation issued **as Administrator** names no
  inviter: the pending registrar's Home shows no "Invited by" line for it (`IssueInvitation.cs:150–152`;
  `TraineeDashboardSummaryDto.cs:54–57`, which also drops the name once the issuer is deactivated or erased). The
  mail should follow the same rule. Q14 puts it to the operator, because it decides the footer's "whom to ask".
- *The MSF list's state:* `UnderReview`, closed and not yet released (above).
- *The routes:* above.
- *The baseline files:* now in the canvas at `project/ref/baseline/` (§ 5).

## 5. What the missing captures changed

The ask listed 44 files under `project/ref/baseline/`. The canvas had none, and its spec says so first, as asked. It
drew today's defects from the ask's words. The files are there now (locally `design/upload/baseline/`: 35 in `mail/`,
nine screens). What they would have changed:
- **M2.** `mail/CoordinatorDigestEmail-items.txt` reads "Anele Dlamini on 2026-12-07": a day, no time. It would have
  stopped the invented `hh:mm`.
- **The opt-out's place** (N2). `act-A/A.2.3-1` shows the box under "Reminder emails" with a Save button.
- **Little else.** The routes were not in any capture (none shows an address bar). They are in the brief's header row
  "Landing pages", which the ask does not carry. Round 2's ask should carry that row. The digest's campaign naming,
  the opt-out's label and the menu's page names came through the ask's own words, rightly. Round 1 rewrote today's
  sentences on purpose ("You are invited to Wombat as …" becomes "Nolwazi Mbatha invited you to Wombat as …"). That
  is design, not a slip.
- **For BRIEF § 11:** the stage step (brief "How to run" 1–3) was done after the send, not before. Round 2's spec must
  list the files it opened.

## 6. Corrections for round 2

Severity: **M** must (round 2 cannot go out without it), **S** should, **N** nit.

| # | Board(s), line | Correction | Sev |
|---|---|---|---|
| M1 | C-Invitation-600, C-Invitation-390, C-Digest-600, C-Digest-390: the footer `<td bgcolor="{'InvitationEmail': {600: 1150, …}}" style="background-color:{…}">` | **The footer band's colour is a leaked Python dict** (the generator's board heights), not #F1F3F5. The CSS declaration is invalid, so the `bgcolor` attribute's legacy colour parse applies. Computed, that is #39E001 (bright green), under #686F77 text at **2.87:1** (Inf for the render; Obs for the markup). The spec's 4.57:1 is for a band that is not drawn. Whatever is picked: round 2's spec lists every `bgcolor` and `background-color` it uses, and the review greps the boards for a non-hex colour. | M |
| M2 | A/B/C Digest 600, 390, text: "Anele Dlamini's ‹review type› · ‹YYYY-MM-DD hh:mm› SAST" | **A review has no time.** `CommitteeReview.ScheduledOn` is a `DateOnly`. Draw the day and the type by its label: "Anele Dlamini's annual progression review · 2026-11-19" (or "Formative check-in"). The type and the review id are DATA. | M |
| M3 | A/B/C Digest: "MSF campaigns waiting on their review (1)" / "Your campaigns whose report waits on your review." | **The rule is wrong in "your".** The list is every campaign about a registrar at the Coordinator's institution (an Administrator's: every one) that has closed and is Under review, waiting for its report to be reviewed and released. Proposed words: heading "MSF reports to review and release (1)", rule "Campaigns at Kgosi Kgari Teaching Hospital that have closed and wait for their report to be released." The item links `/msf/reports/{CampaignId:int}` as drawn. | M |
| M4 | A/B/C Digest (the typical digest); from the ask's CONTENT, `round-1-ask.txt:161–162` | **These people cannot be in A.2.6's digest.** Dr Ndlovu is erased at A.1.12. Dr Molefe's campaign was released at 3.46 and her programme completed at 5.17. A.2.6's Expect says "never Dr Molefe or Dr du Plessis … or Dr Ndlovu". The ask's CONTENT is the source, so correct it there. In round 2, label the typical and heavy digests "Illustration" and name a current registrar at risk (Dr Nomsa Mahlangu or Dr Anele Dlamini). | M |
| S1 | Every mail board: `<table … width="100%" style="width:100%;max-width:600px">` | **Outlook ignores `max-width`** (Inf), so the mail runs the window's width in desktop Outlook. Use a 600 px ghost table for Outlook, or a `width="600"` attribute with a fluid style override. | S |
| S2 | Every button: the padding is on the `<a>` (`display:inline-block;padding:12px 24px`), and the `td` has none | **Outlook drops padding on a link** (Inf), so the button shrinks to its text, about 20 px tall, under the 44 px target. Pad the cell, keep the link's padding for other clients, and make the whole cell the link where possible. | S |
| S3 | A's button table `margin:0 0 12px 0`; B's facts table `margin:0 0 24px 0`; C's panel and each digest item table | **No margin on tables** (Outlook, Inf). Space with cell padding or a spacer row. | S |
| S4 | All digests: `href="#"` on "Sipho Ndlovu's progress", "Open Programme trainees", "Open Committee reviews" | Fill from § 4's table: `/programme/trainees/{ProfileId:int}`, `/programme/trainees?filed=true`, `/committee/reviews`. | S |
| S5 | All digests: "Trainees at risk (1)", "Current trainees who have filed nothing in the last 30 days.", detail "Nothing filed in the last 30 days" | **The pages' words:** heading "Nothing filed in 30 days" (Home's card, the filter) and "registrars" (flow 06). Say the admission rule once ("A registrar admitted less than 30 days ago is not listed."). Make the detail line the last filing's day, which the job already reads ("Last filed 2026-10-02"; "Nothing filed since admission"). This is Q12's "as Home does", not yet drawn. | S |
| S6 | All digests: "As read on Monday ‹YYYY-MM-DD› at 10:00 SAST, three things need a Coordinator." and "Committee reviews this week" / "Reviews scheduled in the coming week." | **Say the run's real moment and window:** "As read on 2026-11-16 at 10:00 SAST" from the run (DATA), true of Run now and of a catch-up. Reviews "scheduled from 2026-11-16 to 2026-11-23", the job's eight days, with T325's South African day folded in (Q13). | S |
| S7 | A/B/C Invitation: the body ("Nolwazi Mbatha invited you … as Trainee in Paediatrics / Paediatrics at Kgosi Kgari Teaching Hospital." "… it works until 2026-11-26.") then five facts repeating each value | **Each value once.** The invitation's sentence carries role, scope, inviter and last day, so its facts block repeats all five. Rule for the family: a fact the reader needs before acting goes in the body; the facts block holds what the sentence does not (the revocation's EPA and level, a ratification's STARs, the MSF window and last day). Drop the invitation's facts, or keep only "Link works until". | S |
| S8 | B and C Digest: each list a `role="presentation"` table | **Lists are lists:** `ul`/`li`, as A draws, so a screen reader says "list, 1 item". This applies to any part taken from B or C. | S |
| S9 | Spec § 6 DATA | **DATA the spec misses:** the invitation's role, speciality and institution apart (the template gets one string); the inviter's rule (Q14); the digest's institution name (subject, h1, footer; the job has only the id); each at-risk registrar's profile id and last filing; each campaign's subject name, window and id; each review's type, formative flag, day and id; the run's moment. | S |
| S10 | Every invitation board: `token=‹43-character token›` (20 characters) | **Draw the real length:** `PLACEHOLDER-TOKEN-` padded with x to 43, as the captures do, and a production-length base URL, so the wrap at 390 (and in the copy box) is tested. | S |
| S11 | Every text board: the twin starts "Wombat" (A, B with a rule; C "Wombat · Kgosi Kgari Teaching Hospital") | **A text-only client previews the first line** (Inf). Start the twin with the title, or with the preheader's sentence, then "Wombat" or nothing. The brand is in the From. | S |
| S12 | Spec § 2 A "Dark mode inverts it cleanly"; B "must invert two surfaces" | **Asserted, not drawn.** Round 2 draws an inverted rendering of each distinct shape (Q15) and checks the button's label, the copy box's edge and the hairlines in it. | S |
| N1 | Every board: the hidden preheader `div` | Pad it with `&zwnj;&nbsp;` filler after the sentence so a client does not pull "Wombat Register for Wombat …" into the preview after it. | N |
| N2 | All digest footers: "To stop it, tick 'Stop the regular reminder emails' on My data rights." | The page's own path: "On My data rights, under Reminder emails, tick 'Stop the regular reminder emails' and press Save." | N |
| N3 | Every mail: `lang` only on the board's `html` | Put `lang="en" dir="ltr"` on the shell's outer table too: webmail drops `html` (Inf). | N |
| N4 | Every link written out: `word-break:break-all;overflow-wrap:anywhere` | Rely on `word-break:break-all`. Some clients drop `overflow-wrap:anywhere` (Inf). | N |
| N5 | A text twins: the `--` line before the footer | Keep it without a trailing space. `-- ` (dash dash space) is a signature delimiter, and some clients fold everything after it. | N |
| N6 | B Invitation 390 "images off, `<style>` stripped" | Say on the board that "images off" changes nothing here (Q2), so the board shows only the stripped media query. | N |
| N7 | A/B/C Digest preheader "1 trainee at risk · 1 MSF campaign waiting on its review · 1 committee review this week" | Follow S5 and M3's words ("1 nothing filed in 30 days · 1 MSF report to release · 1 review from 2026-11-16"). | N |

## 7. Questions for the operator before round 2

Q1–Q6 are settled. Q7–Q13 stay as the brief asks them. Round 1 informs these:
- **Q7, subjects:** two drafts ("Your Wombat invitation: Trainee at Kgosi Kgari Teaching Hospital"; "Your weekly
  Wombat digest: 3 items at Kgosi Kgari Teaching Hospital"). Both differ from the brief's recommendation ("Weekly
  digest: Kgosi Kgari Teaching Hospital, week of 2026-11-16").
- **Q11, the periodic footer:** drawn as the brief recommends, linked to My data rights, with List-Unsubscribe only
  listed.
- **Q12, links per item:** drawn. The campaign is named by its trainee, but the at-risk heading is not yet Home's words
  (S5).

Round 1 does not inform Q8, Q9, Q10 or Q13; their messages are round 2's.

14. **Q14. Who invited Dr Kruger, and whom does the mail say to ask?** The platform operator issued it as
    Administrator. Flow 11's F3 rule names no Administrator issuer: Home's "Invited by" line appears only for an
    invitation issued as Institutional admin by an issuer still active (`TraineeDashboardSummaryDto.cs:54–57`). The
    alternative, the account's stored name, is "Demo Administrator" in the story (A.1.12).
    *Recommend:* the mail follows F3. With an Institutional admin issuer who is active, it says "Nolwazi Mbatha invited
    you …" and "Questions about this invitation: ask Nolwazi Mbatha." Otherwise it says "You are invited to Wombat as
    College admin at College of Paediatricians of South Africa." with the footer "You got this email because this
    address was invited to Wombat. If you did not expect it, ignore it: nothing happens unless you register." and no
    "ask" line. A resent link names the original issuer, as Home does.
15. **Q15. Drop "images off" per message, and draw dark mode instead.** Under Q2 no mail carries an image, so an
    images-off board is identical to its 600 board. Round 1's only one shows this (N6). The ask's STATES ask for it on
    every message (a quarter of round 2's boards), and dark mode is asked once.
    *Recommend:* say once on the spec that no mail holds an image. Instead, draw an inverted dark-mode rendering of
    each distinct shape: one action, one-time link, facts, lists, no action, erasure (about eight boards).

## 8. Round 2's ask

Round 2 draws every message in SCREENS 2–10 at fidelity in the picked shell (A with C's copy box and facts lines),
each as HTML at 600 and 390 with its text twin. That is 36 messages and variants:
- Invitation ×3: Molefe, Kruger, a resend.
- Admission ×2.
- MSF ×3 (MSF, learner feedback, resent), MSF reminder, report released.
- Nudge ×3 (one item, twelve items, a coordinator's reminder) and draft reminder ×2.
- Digest ×3: empty, typical, heavy.
- Graduation and the three STAR notices.
- Data rights ×5.
- The T320 mails ×8: request, completed, declined, returned, ratified, appeal lodged, Dismissed, Remitted.
- Reset ×1.

At three renderings each that is about 108 boards. Add about 8 dark-mode boards (Q15), about 8 for the long name,
long address, PAED-012's title and the 390 wrap of a full link, and two spec boards: **about 125**. Keeping images off
per message as the ask has it adds 36 (about 160). Either fits one canvas, under flow 16's ceiling of about 200.

The ask carries:
- the pick;
- Q1–Q6 as settled and the answers to Q7–Q15;
- M1–M4 and S1–S12;
- § 4's routes and digest rules as given, so the canvas need not ask again;
- the brief's "Landing pages" row;
- the corrected CONTENT (M4);
- the instruction to list the captures it opened from `project/ref/baseline/` first.
