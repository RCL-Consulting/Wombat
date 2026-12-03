# F19 Wombat's emails: what each mail tells its reader, and where its link lands

**Who and why:** every person Wombat writes to outside the app. Invitees register from a one-time link (1.5, 1.7,
2.2–2.7, 2.16, 2.17, 2.26); registrars learn they are admitted (2.29), that a STAR was revoked (4.36), that an MSF report
was released (3.46), that a data-rights request was decided (A.1.3, A.1.8, A.1.8a, A.1.12) and that their programme is
complete (5.17, 5.18); MSF respondents, who have no account, are asked for feedback (3.37, 3.43); assessors are reminded of
waiting work (3.31, 3.32, A.2.8); the Coordinator gets a weekly digest (A.2.3–A.2.6). Nothing is mailed when an activity
moves or a committee decides (3.3, 3.5, 3.11, 4.27, 4.43, 4.47, A.2.7, A.7.2): T320, which this flow is done together
with, designs and builds those mails here. All 19 templates share one plain shell that predates the design system.

Restated 2026-11-28 for T403 (the brief of 2026-09-27 predates flows 01–18 and T311, T319, T367, T373, T379, T387 and
T400): it counted 15 templates, 19 since T367 (`EntrustmentDecisionRevokedEmail`), T369 (`MsfReportReleasedEmail`),
T373 (`AdmissionEmail`) and T387 (`DataRightsDecisionEmail`); its graduation mail's ratification sentence and missing link
are gone (T379, `5cc10c66`); the invitation's role code is gone (T373, `69a17c70`: "as College admin at College of
Paediatricians of South Africa"), and its link is now `/account/register/start?token=…`; the revocation and data-rights
mails it asked for are built (T367 `e9b29081`, T387 `e8eea1d2`), through the one-off notice path `AccountNotices`; the
Data rights help text no longer promises a mail on an activity move or a committee decision (T387); the expiry job
reads "today" on the South African calendar (T366); the opt-out is now "Stop the regular reminder emails" (T387, Q24), not
"Opt out of digest emails"; the 15-step list and its Acceptance predate T400's mail outcomes. It said "her" of
graduates generally; this brief follows the runbook's own pronouns for scenario characters and says "they" of anyone
else. Code is cited at `3d203c7b`; `A/` is `src/Wombat.Application/`, `I/` is `src/Wombat.Infrastructure/`, `T/` is
`A/Common/Email/Templates/`. Paths to captures are under `design/baseline/` (gitignored).

| | |
|---|---|
| Decision | **Restructure, with UX in scope** (W-008; BRIEF.md § 4), marked **W** in BRIEF § 8. Mail is not a page: the shell (header, title, body, action, link, facts, footer, the text twin) is the structural question, then each message in it. |
| Frequency and stakes | **Invitations and MSF requests** go once per person; high stakes: a mail that reads as spam, or does not say who is asking, stops onboarding or a campaign, and its link is a one-time secret. **One-off notices** (admission, revocation, release, data rights, graduation; and, with T320, moves, outcomes and appeals) go once per event. **Nudges** go daily and **the digest** weekly: low stakes each, but together the product's only voice outside the app. |
| Mode | **Wireframe first for the shell** (BRIEF § 2.3 step 4): 2–3 structures, each shown with `InvitationEmail` (one action, a one-time link) and the digest (lists, no single action), at 600 px, at 390 px and as plain text. Then the pick; then **fidelity for every message** in the chosen shell, HTML and text twin; one review round from the boards' text; the operator's decisions; one correction round. |
| Viewports | A 600 px desktop reading pane, a 390 px phone, and plain text. Also images off, a client that strips `<style>`, and a dark-mode client that inverts colours |
| Variations | 2–3 shells (wireframes); then every message at fidelity in the picked one |
| People | **Readers:** Dr Anton Kruger (CollegeAdmin, CPSA), Prof Nolwazi Mbatha (InstitutionalAdmin, Kgosi Kgari Teaching Hospital, KGK), the staff she invites (Mr Pieter Smit, Coordinator; Dr Thandi Zulu, Dr David Naidoo, Dr Sarah Botha, Dr John van Rensburg, committee members; Dr Mohammed Patel, Dr Fatima Khumalo, assessors; Dr Refilwe Mokoena, Dr Kabelo Sithole); the registrars Dr Lerato Molefe, Dr Anele Dlamini, Dr Pieter du Plessis, Dr Nomsa Mahlangu, Dr Sipho Ndlovu; the MSF respondents (Sister Grace Mokwena, Dr Kagiso Motsepe, Dr Lindiwe Khoza and six others), who have no account. **Causes:** devadmin and Prof Mbatha (invitations, admission, completion, withdrawal), Mr Smit (reminder, MSF, data rights), Dr Mokoena (revocation), the five mailing jobs, and with T320 every activity move, ratification and appeal. `D` is the replay day: 2026-11-12 in the T400 replay |
| Runbook steps | 37, pasted verbatim in § 8: 1.5, 1.7 (`act-1-setup.md`); 2.16, 2.17, 2.26, 2.29 (`act-2-onboarding.md`); 3.3, 3.5, 3.11, 3.12, 3.31, 3.32, 3.37, 3.43, 3.46 (`act-3-operations.md`); 4.27, 4.36, 4.43, 4.47, 4.48 (`act-4-annual-review.md`); 5.17, 5.18, 5.24, 5.27 (`act-5-graduation.md`); A.1.3, A.1.8, A.1.8a, A.1.12, A.2.3, A.2.4, A.2.6, A.2.7, A.2.8, A.2.9, A.4.4, A.5.15, A.7.2 (`appendix-cross-cutting.md`). Not pasted, but mail moments too: 2.2–2.7 (the staff invitations, as 1.7's), 3.36 (adding invitees; nothing is sent until 3.37), 4.44–4.46 (the appeal body; a refused remit) |
| Templates | `T/`: 19 `*Email.cs` and the shell `EmailTemplateBase.cs` (38 lines, unchanged since T012). § 2's inventory names each one's sender, moment, reader, subject and link. Sent by `IEmailSender` (`A/Common/Interfaces/`): `QueuedEmailSender` and `MailKitEmailSender` (`I/Email/`) when `Email:SmtpHost` is set, multipart/alternative, From `EmailSettings.FromName` ("Wombat") at `FromAddress`, no Reply-To, no List-Unsubscribe (`I/Email/MailKitEmailSender.cs:48–61`); else `LoggingEmailSender`, which writes a "Stub email" to the application log, naming no address (T282). Each outcome is recorded in `EmailOutcomes` since T400 (Home's Mail line) |
| Landing pages | `/account/register/start` (303 to `/account/register`, T373), `/msf/respond` (static), `/account/login`, `/portfolio/progress`, `/portfolio/authorisations`, `/msf/my-reports`, `/account/data-rights`; with T320, `/activities/{ActivityId:int}`, `/activities/inbox`, `/activities/mine`, `/committee/my-reviews/{ReviewId:int}`, `/committee/reviews/{ReviewId:int}`; the digest's lists: `/programme/trainees`, `/msf/campaigns/{CampaignId:int}`, `/committee/reviews`. Each is designed by its own flow; this flow designs only what the mail says about it |
| Held | None. Every one-time token in `mail/` is `PLACEHOLDER-TOKEN-` padded with x to the real length (43 characters for a registration link, 59 for an MSF link; observed: `grep token= design/baseline/mail/*` finds only placeholders, 2026-11-28). The screen captures attached show no link (opened 2026-11-28) |
| Depends on | Flow 01's tokens and wordmark (a mail has no stylesheet, so each token becomes a literal value); flow 02's sign-in and Forgotten password; flow 05's ISO dates; flow 10's MSF respondent page and its mark; flow 11's invitation words (role and scope by label, the register start path) and admission mail; flow 13's graduation mail (T379); flow 14's data-rights notice words and the opt-out's label; flow 18's SAST times and mail health. The design system is **version 55** |

**How to run this thread** (BRIEF.md § 2.3 step 4; § 11):
1. **Stage the upload set:** `pwsh design/tools/stage_upload.ps1 -Flow 19`. It keeps back in `design/upload/crop-first/`
   every file whose name holds invit, issued, resent, resend, reset or MsfExpiryReminder: here the `mail/InvitationEmail*`,
   `mail/MsfInvitationEmail*`, `mail/MsfExpiryReminderEmail.png` and `mail/PasswordResetEmail.png` captures and their
   twins. Open each: they carry only placeholders, so move them back. No screen capture here shows a link.
2. **The canvas** is "Wombat 19" on the Wombat design system **v55**, with `tokens.css` written by hand (§ 11, flow 09)
   and the mark copied in before round 1 (§ 2.3 step 4); its `/_blob/` URL goes where `round-1-ask.txt` reads
   `{{MARK_URL}}`.
3. **Captures reach the canvas only as its project files** (§ 11, flows 16 and 17): publish the staged files under
   `project/ref/baseline/`, keeping their paths. Then **send § 1 and § 8 as ONE message**
   (`design/flows/19-emails/round-1-ask.txt`). Read `project/canvas.json`'s version before and after: a send can draw
   nothing.
4. **Answer § 6's Q1–Q5 before round 1** (they change what every shell draws), and Q6 (T320) before round 2 (it decides
   which messages exist). Pick a shell and say why in a sentence.
5. **Review the fidelity round from the boards' text** (`Artifact read`): one reviewer on the code (each template's
   parameters: what a mail can say without new data), one on the cast and the runbook, one on the design system's
   tokens and contrast. Put the decisions to the operator, then ask for one correction round (its own canvas if over
   about 200 boards).
6. **Record every round** in `design/flows/19-emails/` before moving on.

---

## 1. The ask (paste this first, with § 8 in the same message)

```text
FLOW 19 — Wombat's emails: every message a person gets from Wombat, as one family, in HTML and in plain text

This is flow 19 of a RESTRUCTURE with UX in scope (design/BRIEF.md § 4). Flows 01–18 designed and built every page a
  mail links to: the shell, sign-in, filing an activity, the assessor's inbox, progress, programme oversight, the
  review sitting, panels, STARs and appeals, MSF, onboarding, people, graduation, data rights, the catalogue, the
  builder and platform operations. No flow has designed a mail. All 19 templates share one plain shell written before
  the design system, and the five mails that were built since (admission, revocation, MSF release, data rights,
  graduation's rewrite) have words but no design.
  This round draws 2–3 STRUCTURES of the shared SHELL as WIREFRAMES, each shown with InvitationEmail and the weekly
  digest, at 600 px, at 390 px and as its plain-text twin, each with its reasoning. I pick before fidelity.
  The runbook steps follow below in this same message. The brand mark is at the URL on the next line: use it, never a
  drawn disc.
  {{MARK_URL}}
  Every person, institution, EPA, date and subject comes from this message and the steps below; invent none. Where a
  value is not given, write a bracket ‹…›.

THE SCREENSHOTS AND THE STYLESHEET:
  - The files listed under ATTACHED are this canvas's own PROJECT FILES, under project/ref/baseline/ (the same names as
    design/upload/baseline/, copies of design/baseline/); read them from there. Each mail is there as .png (its HTML at
    600 px), and some as .html and .txt. SAY ON YOUR SPEC BOARD, FIRST, BEFORE DRAWING, which of them you opened (list
    them) and which you could not read, said plainly. If any did not open, draw nothing from memory in its place: write
    a bracket. The words in them are today's mails and pages, defects included; they are not the target.
  - Write the round's shared stylesheet as a PROJECT FILE, project/f19r1.css (a file of the project, NOT an asset). The
    boards that show a page link ds/wombat/tokens.css, ds/wombat/components/bundle.css, then f19r1.css. A board that
    shows a MAIL is the mail itself: its styles inline on each element, as § CONSTRAINTS says, with f19r1.css only for
    the board's frame around it.

GOAL:
  Each mail tells its reader who is writing, why they are getting it, what happened or what is asked, and what to do
  next, with at most one action that lands on the page where it is done. It reads the same in a desktop client, on a
  phone, with images off and as plain text, and a one-time link is obvious and copyable.
  What is wrong today (the attached mails show each):
  - Every mail is the same plain card: no wordmark, no institution, an h1 repeating the subject, Arial, a bright blue
    button (#2563eb) that is not a Wombat colour, and one fixed footer, "This is an automated message from Wombat.
    Please do not reply to this email." (#888 on white, 3.5:1). Nothing says why the reader got it, and a periodic mail
    does not say how to stop it. The styles sit in a <style> block, so a client that strips it loses them all.
  - Three mails that ask the reader to act carry no link: the assessor's nudge and a coordinator's reminder ("Please
    log in to Wombat to complete them."), the draft reminder ("… to submit or discard them.") and the weekly digest.
    The two STAR expiry notices link nothing either.
  - The digest's section headings (h2) render larger than the mail's own title, and it names an MSF campaign by its
    questionnaire and id ("Default MSF (campaign #1)"), not by whose it is.
  - A resent invitation and a resent MSF link are word for word the first mail; neither says it replaces a link, though
    the old one stops working.
  - A coordinator's reminder (3.31) is the nightly nudge's mail one request long: it does not say that a person sent it.
  - The invitation does not say who invited the person. A mail never says who to ask.
  - Nothing is mailed when an activity moves (a request to assess, a completion, a decline, a return) or when a
    committee ratifies a review or an appeal is lodged or resolved (T320). Five dead templates were written for this
    and never sent; one of them still says "STAR reflection", a meaning retired in T296, and one prints a decline's
    note, which no mail may carry.
  - Each newer mail (admission, revocation, release, data rights) was worded in its own build, with "no board draws a
    mail": they agree on little but the shell.

AUDIENCE:
  - Invitees: a College registrar, a head of department, consultants, registrars. MSF respondents: nurses,
    physiotherapists, peer registrars and consultants, with no Wombat account, who may never have heard of it.
  - Assessors and committee members, busy consultants. The programme Coordinator. Registrars, and a graduate.
  - They read in a desktop client (a 600 px reading pane), on a phone (390 px), some with images blocked, some in a
    dark-mode client, some in plain text only.

THE RULES THE MAILS CARRY TODAY (real words and rules; they are the data to draw with):
  - How a mail is built: a C# string template per message, Build(...) returning To, Subject, HtmlBody, TextBody and
    Tags; sent as multipart/alternative from "Wombat" at a no-reply address, with no Reply-To. With no mail server
    configured (dev, and every replay) a mail is written to the application log as a "Stub email", never sent.
  - One-off notices go through one path: sent only after the action has saved (a refused action mails nobody), to the
    account's address, skipping a deactivated account (an administrator's lock, an erasure); a failed send never fails
    the action; never a free-text note, reason or form answer: the mail says what happened, when and by whom, and
    links to where it is read. The data-rights notice names no decider (My data rights does not). An erasure's
    confirmation goes to the address read before the erasure, with no link: the account is gone.
  - Periodic mails (the weekly digest, the draft reminder, the assessor's nudge) skip a deactivated account, one with no
    address, and anyone who ticked "Stop the regular reminder emails" on My data rights. A coordinator's reminder about
    one request, an MSF request, every one-off notice and the two STAR expiry notices are sent whatever that box says.
  - One-time links: a registration link (/account/register/start?token=…, 43 characters of token) works until the
    invitation's last day, D+14; Resend issues a new one and the old stops working. An MSF link (/msf/respond?token=…,
    59 characters) is the respondent's alone, used once, until their last day to respond; the reminder carries a new
    link and the first keeps working, "and between them take one response". A link appears only in its own recipient's
    mail, and every link is absolute on the configured base URL.
  - An MSF respondent is told whom the feedback is about; the trainee is never told who responded.
  - The schedule (South African time): the draft reminder daily 09:00, the nudge daily 11:00 (requests waiting more than
    5 days on a named assessor), the MSF reminder daily 10:00 (two days before a respondent's last day), the STAR expiry
    notices daily 05:30 (expired; or expiring within 30 days, once a day), the digest Mondays 10:00.

CONTENT (the T400 replay's values, D = 2026-11-12; links on http://localhost:5080 in the captures, the configured base
  URL in production):
  - Kgosi Kgari Teaching Hospital (KGK); the College of Paediatricians of South Africa (CPSA); the Paediatric EPA
    Curriculum (11.1). EPAs PAED-001 to PAED-015: PAED-001 "Providing paediatric emergency care to children", PAED-002
    "Managing common paediatric presentations", PAED-010 "Leading and operating within a clinical team", PAED-012
    "Communicating with and counselling patients, caregivers and healthcare teams".
  - Invitation: Dr Lerato Molefe, invited by Prof Nolwazi Mbatha "as Trainee in Paediatrics / Paediatrics at Kgosi
    Kgari Teaching Hospital", link works until 2026-11-26; Dr Anton Kruger "as College admin at College of
    Paediatricians of South Africa" (invited by the platform operator); Dr Pieter du Plessis's resent link (2.26).
  - Admission: Dr Molefe to the Paediatric EPA Curriculum (11.1), training year 4 (programme start 2023-01-15).
  - MSF: "Feedback request: Lerato Molefe (Default MSF, 2026-11-12 to 2026-11-26)" to Dr Kagiso Motsepe, a peer
    doctor; last day to respond 2026-11-26; nine respondents; Dr Lindiwe Khoza's link resent. The report released to Dr
    Molefe on 2026-11-12 by Pieter Smit.
  - Reminder and nudge: "Hi Thandi", Mini-CEX (Paediatrics) from Nomsa Mahlangu, waiting 8 days (Mr Smit's reminder,
    then the nightly nudge); "Hi Mohammed", Portfolio and Logbook Review (Paediatrics) from Pieter du Plessis, 8 days;
    "Hi Fatima", Mini-CEX (Paediatrics) from Nomsa Mahlangu, 6 days.
  - Draft reminder: "Hi Nomsa", Mini-CEX (Paediatrics), draft for 15 days.
  - Digest to Mr Pieter Smit: empty ("No items requiring attention this week."), or Sipho Ndlovu at risk, a campaign
    about Lerato Molefe under review, a review of Anele Dlamini this week.
  - Revocation: Dr Anele Dlamini's PAED-002 STAR at level 3b, revoked 2026-11-12 by Refilwe Mokoena.
  - STAR expiry: Dr Molefe's PAED-010 at level 4, expires 2026-12-02 (20 days).
  - Graduation: Dr Molefe, Paediatric EPA Curriculum, complete on 2026-11-12.
  - Data rights: Dr Dlamini's Export approved; Dr Mahlangu's Rectification rejected, then a second one approved and
    completed; Dr Sipho Ndlovu's Erasure approved and carried out, 2026-11-12.
  - With T320 (Q6): Dr Dlamini's Mini-CEX (Paediatrics) on PAED-001, observed 2026-11-02, requested of Dr David Naidoo
    (Draft → Requested), then completed (Requested → Completed); Dr Ndlovu's Mini-CEX on PAED-002 declined by Dr Fatima
    Khumalo; Dr Molefe's annual review ratified by Dr Thandi Zulu (chair), "Satisfactory Progress", STARs PAED-001 at 5,
    PAED-010 at 4 (expires 2026-12-02), PAED-012 at 5; Dr Mahlangu's appeal lodged (heard by Thandi Zulu (chair) and
    John van Rensburg (external)), then Remitted: "Satisfactory with Observations" replaces "Inadequate Progress —
    Additional Training".

WHAT FLOW 19 MAY CHANGE, AND WHAT IT MAY NOT:
  May not: the rules above (who is skipped, what a one-off notice may carry, one-time links in their own recipient's
    mail only, the respondent never named to the trainee); the pages the links land on (their own flows').
  May: the shell (header, title, preheader, body, action, link written out, facts, footer), every subject, every
    sentence, which mails carry a link and to where, the text twins, the colours and type within the tokens. Mark
    PROPOSED any rule change (a mail sent at a new moment or to a new reader, a new header such as Reply-To or
    List-Unsubscribe, data a template does not take today, marked DATA). The runbook's Expects change with the words.

SCREENS (the messages), in order:
  1. THE SHELL (WIREFRAMES, 2–3 structures): an inbox preheader; a header (the wordmark; the institution or College
     where there is one, per Q1); a title; the body; at most one primary action, with its link written out under it; an
     optional facts block (label: value); a footer that says why the reader got this mail and, on a periodic mail, how
     to stop it. Its plain-text twin in the same order. Each shown with InvitationEmail and the digest (the typical
     one), at 600 px, at 390 px, and as text; plus images off and <style> stripped for one of them.
  After the pick, at fidelity in the chosen shell:
  2. InvitationEmail: a registrar (Dr Molefe) and a staff role (Dr Kruger, College admin); a Resend that replaces the
     link (NEW words); the role and scope by label, the expiry, and who invited them (Q-subject to DATA).
  3. AdmissionEmail: in training year 4; before the programme starts ("Your programme starts on 2027-01-15.").
  4. MsfInvitationEmail: MSF; learner feedback ("feedback on the teaching of …"); the resent link (NEW words).
     MsfExpiryReminderEmail. MsfReportReleasedEmail.
  5. AssessorPendingNudgeEmail: the nudge with one item and with twelve, and a coordinator's reminder (one request,
     saying who sent it: NEW), each item linked. DraftNudgeEmail with one draft and with five.
  6. CoordinatorDigestEmail: empty, typical (three lists) and heavy (40 trainees at risk), each list linked to its page,
     the opt-out in the footer.
  7. GraduationEmail. The STAR notices: EntrustmentDecisionRevokedEmail, EntrustmentDecisionExpiringReminderEmail (20
     days left) and EntrustmentDecisionExpiredEmail, each linked to My authorisations.
  8. DataRightsDecisionEmail: approved (Export, ready to download), approved (a Rectification, being corrected),
     rejected, completed; the erasure's confirmation, with no link.
  9. NEW, the mails T320 adds (per Q6): one activity-move mail printing the pinned workflow's labels (a request to the
     named assessor; completed, declined or returned to the registrar); a review ratified (the outcome and each STAR by
     EPA and level) to the registrar; an appeal lodged, to the appeal body's chair; an appeal resolved (Dismissed or
     Remitted), to the registrar.
  10. PasswordResetEmail, as a marked future state for T340 (Q9).

STEPS: 1.5, 1.7, 2.16, 2.17, 2.26, 2.29, 3.3, 3.5, 3.11, 3.12, 3.31, 3.32, 3.37, 3.43, 3.46, 4.27, 4.36, 4.43, 4.47,
  4.48, 5.17, 5.18, 5.24, 5.27, A.1.3, A.1.8, A.1.8a, A.1.12, A.2.3, A.2.4, A.2.6, A.2.7, A.2.8, A.2.9, A.4.4, A.5.15,
  A.7.2 (37). Pasted verbatim below (Role / Route / Do / Expect). They are the moments a mail is sent, is not sent, or
  should be. D is the day the story is replayed. Where an Expect quotes a stub's words or says "No email is sent" /
  "Nobody is emailed" (3.3, 3.12, 5.24, A.2.7, A.7.2; 4.27's "says nothing about mail"), that is today's behaviour, not a
  requirement: T320 changes it (Q6). The steps say "he" and "she" of the cast as the runbook does.

STATES TO SHOW:
  Every message at 600 px and 390 px and as text; images off (the header and the action must stand without any image);
  a client that ignores <style> (inline styles carry the design); a dark-mode client that inverts colours; a long name
  and a long address that must wrap ("m2-long-address-for-wrapping-checks-at-narrow-widths@paediatric-teaching-
  hospital-department-of-child-health.example.test"); a long EPA title (PAED-012's); a link written out in full that
  must wrap at 390 without widening the mail. Data volumes: one item, typical, heavy (the nudge with twelve, the
  digest with 40 at risk). None of the T320 mails, the expiry notices, the MSF reminder or the reset is sent in a
  replay: label each "Illustration".

REQUIREMENTS FROM KNOWN DEFECTS:
  - T320: an activity move mails per Q6, the pinned workflow's state and move labels, never keys (DESIGN.md: "A workflow
    state or move is shown by its label", T220); a ratification names each STAR issued by EPA and level; an appeal mail
    in today's words (a STAR is a Statement of Awarded Responsibility, issued by ratification, never "declined"; an
    appeal is Dismissed or Remitted, D51). The four Assessment* templates and StarDecisionEmail go.
  - T101, T319, T320, T367, T387: no free text written about a person in any mail: no decline note, revocation reason,
    decision note, rationale, appeal reason or form answer. A mail names the event, the instrument, the EPA, the day and
    who acted (the data-rights notice excepted: no decider), and links to the page where the text is read.
  - T240, D50, T387: every periodic mail (digest, draft reminder, nudge) says in its footer that it can be stopped under
    My data rights, "Stop the regular reminder emails", and links there. A one-off mail does not offer it.
  - T324: roles, states, instruments and outcomes by their labels.
  - T325, flow 05, flow 18: dates on the South African calendar, ISO (2026-11-26) unless Q5 decides otherwise; a time
    carries its zone ("05:05 SAST").
  - T274, T389: a locked account is not sent the STAR expiry notices (they skip only a missing address today), and one
    failing recipient does not stop a mailing run; the footer's "why you got this" must be true of every reader.
  - Every mail that asks for an action links to the page where it is done; the digest's lists and the nudges' items
    each link to their page.
  - Contrast: body text 4.5:1, the footer too (it is 3.5:1 today), a button 3:1 against its surround and its label 4.5:1
    on its fill.

QUESTIONS THE DESIGN MUST ANSWER (my answers to 1–5 come with this message; 6 before round 2):
  1. (Mine) Whose voice: the Wombat wordmark alone, or the institution or College named in the header too?
  2. (Mine) Images: a text wordmark, or the mark as an image? Many clients block images until asked.
  3. (Mine) Reply and footer: keep "do not reply", or a Reply-To; and what the footer says of why the reader got it.
  4. (Mine) Type: may a mail name Source Sans 3 and Fraunces, with system fallbacks?
  5. (Mine) Dates and times in mail: ISO as on every screen, or "26 November 2026"?
  6. (Mine) T320: which activity moves and committee outcomes are mailed, and to whom.
  7. Subjects: what each carries for someone scanning an inbox.
  8. (Mine) Silent moments: a withdrawal (5.27 "is not emailed"), a locked account's expiry notice.
  9. (Mine) The password reset mail: design it now for T340, or leave it out.
  10. (Mine) The STAR expiry reminder's cadence: daily for 30 days today.
  11. The periodic mails' footer and the opt-out; a List-Unsubscribe header (PROPOSED).
  12. Links per item in the nudges and the digest, and the digest's words.
  13. (Mine) What the build folds in.

ASK:
  - Round 1: 2–3 SHELL STRUCTURES as wireframes, each with its reasoning, each shown with InvitationEmail and the
    typical digest at 600 px, at 390 px and as plain text, one of them also with images off and <style> stripped. With
    them, a Spec board (FIRST, which files you opened and which you could not; then the shell's parts in order, what
    each holds, the tokens it uses as literal values, NEW marked, PROPOSED and DATA listed). Stop and wait for my pick.
  - After the pick: every message in SCREENS 2–10 at full fidelity in the chosen shell, as email-client HTML with its
    plain-text twin, each at 600 and 390 and with images off, and a Spec board: a table of every colour used and the
    app.css token it came from, every subject, every sentence by message, every link and its page, every PROPOSED rule
    and DATA field.
  - Mark everything NEW to Wombat. Review each message for contrast, reading order and link text that says where it
    goes.
  - Ask me before assuming anything the steps leave open.

CONSTRAINTS:
WOMBAT CONSTRAINTS FOR EMAIL (this flow's own; design/BRIEF.md § 5.1 governs the screens, and only its Content and
  Accessibility lines carry over)
Built by: C# string templates, one static Build(...) per message returning an EmailMessage (To, Subject, HtmlBody,
  TextBody, Tags). No template engine and no Razor. MailKit sends the HTML and the text as multipart/alternative. A
  design comes back as HTML that Claude Code rewrites as a string template, with every value HTML-encoded.
HTML: email-client HTML, not web HTML. Layout in nested tables (role="presentation"), 600 px wide at most and fluid
  below it. Inline styles on every element; a <style> block may add a media query or a dark-mode hint, but nothing may
  depend on it. No web fonts loaded (@font-face or a font link), no remote images unless Q2 decides one, no scripts, no
  forms, no background images, no CSS variables, no flexbox or grid. A button is a table cell holding a link, with the
  same link written out under it.
Colours: literal values from app.css :root, each named by its token: --primary-color #2C3E50, --secondary-color
  #2D6CDF (the one action colour, 4.86:1 under --on-fill #FFFFFF), --text-color #333333, --muted-text #686F77,
  --link-color #0B5CAB, --border-color #DEE2E6 (hairlines only), --background-color #F8F9FA, --surface-color #FFFFFF,
  --header-bg #F1F3F5, --success-color #1A7340 / --success-bg #E8F5E9, --warning-color #9A5400 / --warning-bg #FFF8E1,
  --danger-color #B8322A / --danger-bg #FFF5F5, --info-bg #F3F8FF, the dark chrome's gradient #052767 to #3A0647. A new
  colour is a NEW token with its value.
Type: the design system's faces may be NAMED in a stack, never loaded: body "Source Sans 3", "Segoe UI", system-ui,
  -apple-system, Roboto, Helvetica, Arial, sans-serif; the word "Wombat" alone in "Fraunces", Georgia, "Times New
  Roman", serif (Q4). Most clients will show the fallback; design for it.
Plain text: every message has a text twin that carries everything the HTML does, in the same order: the same words,
  each link on its own line, lists as "  - ". Design it too. No hand wrapping inside a sentence.
Links: every link is absolute, built from the configured base URL (Wombat:BaseUrl; MSF links from Wombat:MsfRespondUrl,
  which must sit on that host). A registration, MSF or reset link is a one-time secret: it appears only in its own
  recipient's mail.
Content: people by name as stored, no titles; roles, states, outcomes and instruments by their labels; dates on the
  South African calendar; no free text written about a person; an MSF respondent is never named to the trainee, and the
  trainee is named to the respondent (T202). Sentence case.
Tone: plain and specific. One action per mail, no marketing, no exclamation marks. Say what happened, who did it, what
  to do and by when.
Accessibility: lang="en" on the html element; text 4.5:1, a button 3:1 against its surround; one h1, a heading order a
  screen reader can walk; layout tables role="presentation"; link text that says where it goes; readable with images
  off and as plain text.
Viewports: a 600 px desktop reading pane, a 390 px phone, and plain text.

ATTACHED (as project files under project/ref/baseline/): mail/InvitationEmail.png, mail/MsfInvitationEmail.png,
  mail/AssessorPendingNudgeEmail.png, mail/CoordinatorDigestEmail-items.png, mail/GraduationEmail.png,
  mail/EntrustmentDecisionRevokedEmail.png, mail/DataRightsDecisionEmail-erased.png, mail/AdmissionEmail.png,
  mail/AssessmentDeclinedEmail.png, mail/StarDecisionEmail.png, act-3/3.3-1-requested.png,
  act-4/4.27-1-zulu-ratified-stars-issued.png, act-A/A.2.3-1-smit-digest-opt-out.png (13 key); and the other mails
  (each template and variant as .png; InvitationEmail, CoordinatorDigestEmail-items, GraduationEmail and
  DataRightsDecisionEmail-erased also as .txt; InvitationEmail and CoordinatorDigestEmail-items as .html), and the
  screens act-3/3.11-3-declined.png, act-3/3.31-3-reminder-dialog.png, act-4/4.36-1-mokoena-revoke-reason-typed.png,
  act-5/5.27-1-mbatha-deactivate-dialog.png, act-A/A.1.12-1c-erasure-dialog.png, act-A/A.4.4-1-forgot-password-stub.png.
  The mails show today's templates, defects included; they are not the target. Their one-time links carry
  placeholders. The mails were rendered from the templates on 2026-09-27 (dates of that replay, D = 2026-09-26) or on
  2026-11-28 (D = 2026-11-12) where the template changed or is new; the screens are from the T400 replay (2026-11-12).
```

---

## 2. The journey

### The inventory

Every template in `T/`, checked against the code at `3d203c7b` (`grep '<Template>.Build'` over `src`). All 19 wrap
their body in `EmailTemplateBase.WrapHtml` and return a text twin. **In the story** is what the runbook's Expects (and
the T400 replay's Actuals, 2026-11-12, which logged every mail as a stub) say is written; no replay since T295 has used an
SMTP sink. **Capture** says when its `mail/` capture was made and whether it still matches the template.

| # | Template | Sent by | When | To | Subject today | Link | In the story | Capture |
|---|---|---|---|---|---|---|---|---|
| 1 | `InvitationEmail` | `A/Features/Invitations/IssueInvitation.cs:165`, `ResendInvitation.cs:164` | Issue invitation (`/admin/invitations/new`), Resend (`/admin/invitations`) | the invitee | "Your Wombat invitation" | `/account/register/start?token=…` (`InvitationLinks.cs:14–20`), until D+14 | 18: 1.5, 1.7, 2.2–2.7 (nine), 2.16 (five), 2.17, 2.26 | Re-rendered 2026-11-28 (T373 changed it): `mail/InvitationEmail.png` (Molefe), `mail/InvitationEmail-college.png` (Kruger) |
| 2 | `AdmissionEmail` (T373) | `A/Features/Trainees/AdmitTrainee.cs:193`, through `AccountNotices` | Admit on `/admin/trainees/…` | the registrar | "You are admitted in Wombat" | `/account/login` ("Sign in") | 4: 2.29 | New 2026-11-28: `mail/AdmissionEmail.png`, `mail/AdmissionEmail-before-start.png` |
| 3 | `MsfInvitationEmail` | `A/Features/MultiSourceFeedback/OpenMsfCampaign.cs:111`, `ResendMsfLinks.cs:133` | Open campaign; Resend links | each respondent (no account) | "Feedback request: Lerato Molefe (Default MSF, ‹opens› to ‹closes›)" | `/msf/respond?token=…` | 10: 3.37 (nine), 3.43 (one, resent) | 2026-09-27, unchanged but its dates: `mail/MsfInvitationEmail.png`, `-resent`, `-learner` |
| 4 | `MsfExpiryReminderEmail` | `I/Scheduling/Jobs/MsfInvitationExpiryReminderJob.cs:126` | Daily 08:00 UTC (10:00 SAST), two days before a respondent's last day | an unanswered respondent | "Reminder: feedback on Lerato Molefe (Default MSF) is due by ‹day›" | a new `/msf/respond` link; the first still works (T214) | 0: A.2.9 "no respondent is due a reminder" | 2026-09-27, unchanged but its dates |
| 5 | `MsfReportReleasedEmail` (T369) | `ReleaseMsfCampaign.cs:185`, through `AccountNotices`, only while the trainee is current | Release to trainee | the trainee | "MSF report released: Default MSF" | `/msf/my-reports` | 1: 3.46 | New 2026-11-28: `mail/MsfReportReleasedEmail.png` |
| 6 | `AssessorPendingNudgeEmail.Build` | `I/Scheduling/Jobs/AssessorPendingNudgeJob.cs:143` (whom: `AwaitingNominees`, T376) | Daily 09:00 UTC (11:00 SAST), work waiting more than 5 days on a `field:` nominee | the nominee | "Activities awaiting your assessment" | none | 4: 3.32 (two), A.2.8 (two) | 2026-09-27, unchanged but its dates: `mail/AssessorPendingNudgeEmail.png` |
| 6b | `AssessorPendingNudgeEmail.BuildReminder` (T358) | `A/Features/Programme/Commands/SendActivityReminder/SendActivityReminderCommand.cs:279` | Send a reminder on Waiting for assessors | the nominee | the same | none | 1: 3.31 (A.5.15: none to a locked or address-less assessor) | New 2026-11-28: `mail/AssessorPendingNudgeEmail-reminder.png` |
| 7 | `DraftNudgeEmail` | `I/Scheduling/Jobs/ActivityDraftNudgeJob.cs:98` | Daily 07:00 UTC (09:00 SAST), drafts untouched 14 days | the draft's subject | "You have draft activities waiting" | none | 1: A.2.8 | 2026-09-27, unchanged but its dates |
| 8 | `CoordinatorDigestEmail` | `I/Scheduling/Jobs/WeeklyCoordinatorDigestJob.cs:139` | Mondays 08:00 UTC (10:00 SAST), or Run now | each Coordinator but one opted out, deactivated, with no institution or holding Trainee | "Your weekly Wombat digest" | none | A.2.4: none to Mr Smit (opted out); A.2.6: one to him | 2026-09-27, unchanged: `mail/CoordinatorDigestEmail.png` (empty), `-items` |
| 9 | `GraduationEmail` (T379) | `A/Features/Trainees/CompleteTraineeProfile.cs:121`, **straight through `IEmailSender`**, not `AccountNotices` | Mark complete | the graduate | "Congratulations on completing Paediatric EPA Curriculum" | `/portfolio/progress` ("Open My progress") | 1: 5.17, 5.18 | Re-rendered 2026-11-28 (T379 changed it) |
| 10 | `EntrustmentDecisionRevokedEmail` (T367) | `A/Features/EntrustmentDecisions/RevokeEntrustmentDecision.cs:102`, through `AccountNotices` | Revoke the STAR | the trainee | "Entrustment decision revoked: PAED-002" | `/portfolio/authorisations` | 1: 4.36 | New 2026-11-28 |
| 11 | `EntrustmentDecisionExpiringReminderEmail` | `I/Scheduling/Jobs/EntrustmentDecisionExpiryJob.cs:96` | Daily 03:30 UTC (05:30 SAST), an active STAR within 30 days of expiry, once a day | the trainee (any account with an address) | "Entrustment decision expiring soon: PAED-010" | none | 0: A.2.9 "reminded 0" | 2026-09-27, unchanged but its dates |
| 12 | `EntrustmentDecisionExpiredEmail` | the same job, `:77` | Once a STAR is past its expiry | the trainee | "Entrustment decision expired: PAED-010" | none | 0 | 2026-09-27, unchanged but its dates |
| 13 | `DataRightsDecisionEmail` (T387) | `A/Features/DataRights/Commands/ApproveDataRightsRequest.cs:175` (erased, `SendToAddressAsync`), `:180`; `RejectDataRightsRequest.cs:85`; `CompleteRectificationRequest.cs:90` | Approve, Reject, Complete request, Approve and erase | the requester | "Your data rights request has been decided" (approved and rejected alike), "… is complete", "Your personal data has been erased from Wombat" | `/account/data-rights` ("Open My data rights"); none on the erasure | 5: A.1.3, A.1.8, A.1.8a (two), A.1.12 | New 2026-11-28: `mail/DataRightsDecisionEmail.png` (Export approved), `-rejected`, `-rectification-approved`, `-completed`, `-erased` |
| 14 | `PasswordResetEmail` | nothing; self-service reset is T340 (queued) | — | — | "Reset your Wombat password" | a reset link to a page that does not exist | — (A.4.4: "Wombat does not email it") | 2026-09-27, unchanged |
| 15–18 | `AssessmentRequestedEmail`, `AssessmentAcceptedEmail`, `AssessmentCompletedEmail`, `AssessmentDeclinedEmail` | nothing (T320) | would be Submit, (no CPSA state), Complete, Decline | — | "New assessment request", … | `/activities/{ActivityId:int}`; the decline none | — (3.3, 3.5, 3.11, A.2.7, A.7.2) | 2026-09-27, unchanged |
| 19 | `StarDecisionEmail` | nothing; "STAR reflection approved" (T296, T320) | would be Ratify | — | "STAR reflection approved" | none | — (4.27) | 2026-09-27, unchanged |

**How the captures were made.** On 2026-11-28 a throwaway renderer in the session's scratchpad (deleted afterwards)
loaded `Wombat.Application.dll` built fresh from `3d203c7b`, called each `Build` with the T400 story's values (D =
2026-11-12; links on `http://localhost:5080`; every one-time token `PLACEHOLDER-TOKEN-` padded with x to its real
length) and wrote `.html` and `.txt`; each `.png` is the HTML at 600 px, full page, in Chromium. It re-rendered every
template; only the ones whose words changed or that were missing were copied into `mail/` (13 files of each kind). The
others (12 captures) are the 2026-09-27 renders and sink mails (D = 2026-09-26): their words are today's, their dates
the earlier replay's. `act-5/5.18-1-graduation-email.png` (2026-11-05) is the log's stub, not a rendering.

**What every mail shares** (`T/EmailTemplateBase.cs`, unchanged since T012):
- **Structure.** `<div class="wrapper">`: max 600 px, white on #f4f4f4, radius 6 px, 32 px padding; an `<h1>` repeating
  the title (the subject, or "Multi-source feedback request" and the like); the body; the fixed footer.
- **Styles.** In a `<style>` block (`:17–24`): Arial; the title #1a1a2e at 1.25rem; `p` #333; `a.btn` #2563eb with white
  text; the footer #888 at 0.8rem. Lists and `h2` are unstyled. A client that strips `<style>` shows browser defaults.
- **Missing.** Tables, a preheader, an image or wordmark, an institution, a reason for the mail, an opt-out.

### The journey

One line per moment, in play order: who causes the mail, who reads it, and what it must let them see or do.

| Step | Mail | Cause → reader | What the reader must be able to see or do |
|---|---|---|---|
| 1.5, 1.7 (2.2–2.7) | `InvitationEmail` | the operator → Dr Kruger; Prof Mbatha's staff | Who invites them, to what (the role by label, the College or institution), the link, its last day |
| 2.16, 2.17 | `InvitationEmail` | Prof Mbatha → the registrars | The same, as Trainee in Paediatrics / Paediatrics at KGK; the mistyped address's link is revoked, and the right one gets its own mail |
| 2.26 | `InvitationEmail` (resent) | Prof Mbatha → Dr du Plessis | That this link replaces an earlier one, which no longer works. **Today word for word the first** |
| 2.29 | `AdmissionEmail` | Prof Mbatha → four registrars | The curriculum and the training year, that their session ended once, where to sign in |
| 3.3 | none today; T320's move mail | Dr Dlamini → Dr Naidoo | That Dr Dlamini asks him to assess a Mini-CEX on PAED-001 observed 2026-11-02, linked to it |
| 3.5, A.7.2 | none today; T320 | Dr Naidoo, Dr Patel → Dr Dlamini | That her Mini-CEX was completed, by whom, linked to read it |
| 3.11, 3.12 | none today; T320 | Dr Khumalo → Dr Ndlovu | That his Mini-CEX was declined and by whom, linked to read her note. **No note in the mail** |
| 3.31 | `AssessorPendingNudgeEmail` (reminder) | Mr Smit → Dr Zulu | One request, from whom, how long it waited, **that a person asked** |
| 3.32, A.2.8 | `AssessorPendingNudgeEmail`, `DraftNudgeEmail` | the jobs → Dr Zulu, Dr Patel, Dr Khumalo; Dr Mahlangu | What waits, from whom, how long, **each linked**; how to stop the reminders |
| 3.37, 3.43 | `MsfInvitationEmail` (and resent) | Mr Smit → nine colleagues; Dr Khoza | Whom the feedback is about, the questionnaire, the window, the last day, the one-time link, what the trainee will and will not see; for the resent, that it replaces the lost one |
| 3.46 | `MsfReportReleasedEmail` | Mr Smit → Dr Molefe | That a report was released, when, by whom, where to read it; none of the feedback |
| 4.27 | none today; T320 | Dr Zulu → Dr Molefe | That her review was ratified, the outcome, each STAR by EPA and level, linked |
| 4.36 | `EntrustmentDecisionRevokedEmail` | Dr Mokoena → Dr Dlamini | The EPA, the level, the day, who; not the reason; where to read it |
| 4.43 | none today; T320 | Dr Mahlangu → Dr Zulu (the appeal body's chair) | That an appeal was lodged against a review she chaired, linked; not the reason |
| 4.47, 4.48 | none today; T320 | Dr Zulu → Dr Mahlangu | That her appeal was resolved (Remitted), linked; not the rationale |
| 5.17, 5.18 | `GraduationEmail` | Prof Mbatha → Dr Molefe | Only what is true (T311, done), and where the record stays |
| 5.24, 5.27 | none | Dr du Plessis's move after his end; his withdrawal | 5.24 per Q6; 5.27 per Q8 ("No email is sent." on the page) |
| A.1.3, A.1.8, A.1.8a, A.1.12 | `DataRightsDecisionEmail` | Mr Smit, devadmin → Dr Dlamini, Dr Mahlangu, Dr Ndlovu | The request type, the day, the outcome, where to read the answer; the erasure's confirmation with no link |
| A.2.3–A.2.6 | `CoordinatorDigestEmail` | the job → Mr Smit | Opted out, nothing; back in, the week's lists, each linked, and how to stop again |
| A.2.9 | the STAR expiry notices, the MSF reminder | the jobs → nobody in the story | Designed from the requirements |
| A.4.4 | `PasswordResetEmail` (not sent) | — | Q9 |
| A.5.15 | none | Mr Smit's reminder to a locked or address-less assessor | Nothing is sent, and the page says so (flow 06's) |

## 3. States to design

Each capture is under `design/baseline/`. The mails' captures are renderings (§ 2), not screens; `states.md` has no
mail rows.

| Message | State | Capture | Source |
|---|---|---|---|
| `InvitationEmail` | A registrar; a College admin | `mail/InvitationEmail.png` (`.html`, `.txt`), `mail/InvitationEmail-college.png` | Rendered 2026-11-28 |
| `AdmissionEmail` | In year 4; before the start | `mail/AdmissionEmail.png`, `mail/AdmissionEmail-before-start.png` | Rendered 2026-11-28 |
| `MsfInvitationEmail` | MSF; the resent link (identical but for the token); learner feedback | `mail/MsfInvitationEmail.png`, `mail/MsfInvitationEmail-resent.png`, `mail/MsfInvitationEmail-learner.png` | 2026-09-27 |
| `MsfExpiryReminderEmail` | The reminder with a new link and the two-links sentence | `mail/MsfExpiryReminderEmail.png` | 2026-09-27 |
| `MsfReportReleasedEmail` | Released by Pieter Smit | `mail/MsfReportReleasedEmail.png` | Rendered 2026-11-28 |
| `AssessorPendingNudgeEmail` | The nudge, one item, no link; the reminder (the same body) | `mail/AssessorPendingNudgeEmail.png`, `mail/AssessorPendingNudgeEmail-reminder.png` | 2026-09-27; 2026-11-28 |
| `DraftNudgeEmail` | One draft, no link | `mail/DraftNudgeEmail.png` | 2026-09-27 |
| `CoordinatorDigestEmail` | Empty; three lists (their h2 larger than the h1) | `mail/CoordinatorDigestEmail.png`, `mail/CoordinatorDigestEmail-items.png` (`.html`, `.txt`) | 2026-09-27 |
| `GraduationEmail` | T379's words, linked to My progress | `mail/GraduationEmail.png` (`.txt`); the log's stub `act-5/5.18-1-graduation-email.png` | Rendered 2026-11-28 |
| `EntrustmentDecisionRevokedEmail` | PAED-002, 3b, by Refilwe Mokoena | `mail/EntrustmentDecisionRevokedEmail.png` | Rendered 2026-11-28 |
| `EntrustmentDecisionExpiringReminderEmail`, `…ExpiredEmail` | PAED-010, 20 days; expired | `mail/EntrustmentDecisionExpiringReminderEmail.png`, `mail/EntrustmentDecisionExpiredEmail.png` | 2026-09-27 |
| `DataRightsDecisionEmail` | Export approved; Rectification rejected, approved, completed; the erasure | `mail/DataRightsDecisionEmail.png`, `mail/DataRightsDecisionEmail-rejected.png`, `mail/DataRightsDecisionEmail-rectification-approved.png`, `mail/DataRightsDecisionEmail-completed.png`, `mail/DataRightsDecisionEmail-erased.png` (`.txt`) | Rendered 2026-11-28 |
| `PasswordResetEmail` | A reset link to a page that does not exist | `mail/PasswordResetEmail.png` | 2026-09-27 |
| The dead five (T320) | Requested; Accepted (no CPSA state); Completed; Declined, carrying the note as "Reason:"; "STAR reflection approved" | `mail/AssessmentRequestedEmail.png`, `mail/AssessmentAcceptedEmail.png`, `mail/AssessmentCompletedEmail.png`, `mail/AssessmentDeclinedEmail.png`, `mail/StarDecisionEmail.png` | 2026-09-27 |

Where mails are caused or promised (screens, T400 replay, 2026-11-12): `act-3/3.3-1-requested.png` (submitted; no mail),
`act-3/3.11-3-declined.png` (the note the mail must not carry), `act-3/3.31-3-reminder-dialog.png` (the reminder's
promise: "Thandi Zulu gets one email …"), `act-4/4.27-1-zulu-ratified-stars-issued.png` (three STARs issued; no mail),
`act-4/4.36-1-mokoena-revoke-reason-typed.png` (the revocation's promise), `act-5/5.27-1-mbatha-deactivate-dialog.png`
("A withdrawal: … No email is sent."), `act-A/A.1.12-1c-erasure-dialog.png`, `act-A/A.2.3-1-smit-digest-opt-out.png`
(the opt-out and its help text), `act-A/A.4.4-1-forgot-password-stub.png`.

Not captured, so design them from the requirements:
- **The T320 mails** (Q6): a request to assess, completed, declined, returned; a review ratified; an appeal lodged; an
  appeal resolved (Dismissed, Remitted). Nothing sends them yet.
- **A resent invitation and a resent MSF link that say so** (NEW words; the template has no such parameter: DATA).
- **Volume:** the nudge with twelve items, the draft reminder with five, the digest with 40 at risk.
- **Every message at 390 px, with images off, with `<style>` stripped, and in a dark-mode client.**
- **Delivery** ("Being sent", "Sent", "Not delivered") is the invitations list's and the campaign page's (flows 10, 11),
  and Home's Mail line (flow 18), not the mail's.

## 4. Attach

Paths are relative to `design/baseline/`. The mail captures were made by the renderer (§ 2) and every one was checked for
tokens (2026-11-28: placeholders only). The screens were opened for this brief on 2026-11-28; none shows a password, a
token or a one-time link.

**Key screenshots (attach these first, with § 1):**
1. `mail/InvitationEmail.png`: today's shell, an invitation, the link written out (crop-first by name; placeholder only)
2. `mail/MsfInvitationEmail.png`: an MSF request (crop-first by name; placeholder only)
3. `mail/AssessorPendingNudgeEmail.png`: a nudge with no link
4. `mail/CoordinatorDigestEmail-items.png`: the digest's three lists, h2 over h1
5. `mail/GraduationEmail.png`: T379's graduation mail
6. `mail/EntrustmentDecisionRevokedEmail.png`: a one-off notice through `AccountNotices`
7. `mail/DataRightsDecisionEmail-erased.png`: a notice with no link
8. `mail/AdmissionEmail.png`: the admission
9. `mail/AssessmentDeclinedEmail.png`: a dead template carrying a note (what no mail may do)
10. `mail/StarDecisionEmail.png`: the retired "STAR reflection"
11. `act-3/3.3-1-requested.png`: a request submitted, and nobody mailed
12. `act-4/4.27-1-zulu-ratified-stars-issued.png`: STARs issued, and nobody mailed
13. `act-A/A.2.3-1-smit-digest-opt-out.png`: the opt-out and what its help text says is still sent

**As the chat asks:**
- The other mails: `mail/InvitationEmail-college.png`, `mail/MsfInvitationEmail-resent.png`,
  `mail/MsfInvitationEmail-learner.png`, `mail/MsfExpiryReminderEmail.png`, `mail/MsfReportReleasedEmail.png`,
  `mail/AdmissionEmail-before-start.png`, `mail/AssessorPendingNudgeEmail-reminder.png`, `mail/DraftNudgeEmail.png`,
  `mail/CoordinatorDigestEmail.png`, `mail/EntrustmentDecisionExpiringReminderEmail.png`,
  `mail/EntrustmentDecisionExpiredEmail.png`, `mail/DataRightsDecisionEmail.png`,
  `mail/DataRightsDecisionEmail-rejected.png`, `mail/DataRightsDecisionEmail-rectification-approved.png`,
  `mail/DataRightsDecisionEmail-completed.png`, `mail/PasswordResetEmail.png`, `mail/AssessmentRequestedEmail.png`,
  `mail/AssessmentCompletedEmail.png`, `mail/AssessmentAcceptedEmail.png`.
- The text twins: `mail/InvitationEmail.txt`, `mail/CoordinatorDigestEmail-items.txt`, `mail/GraduationEmail.txt`,
  `mail/DataRightsDecisionEmail-erased.txt`.
- The HTML: `mail/InvitationEmail.html`, `mail/CoordinatorDigestEmail-items.html`.
- Where mails are caused or promised: `act-3/3.11-3-declined.png`, `act-3/3.31-3-reminder-dialog.png`,
  `act-4/4.36-1-mokoena-revoke-reason-typed.png`, `act-5/5.27-1-mbatha-deactivate-dialog.png`,
  `act-A/A.1.12-1c-erasure-dialog.png`, `act-A/A.4.4-1-forgot-password-stub.png`.

That is 13 key files and 31 more: 44.

**Do not attach:** the invitations list just after Issue or Resend (`act-1/1.5-2-kruger-invited.png`,
`act-1/1.7-1-mbatha-invited.png`, `act-2/2.26-2-duplessis-resent.png`, `states/invitations-list--not-delivered.png`
and the other `states/invitations-list--*` captures): each may show a live registration link (BRIEF § 3.3), and the
mails show what they need. `act-3/3.43-2-link-resent.png` and `act-2/2.16-1-registrars-invited.png` are not needed for
the same reason. `act-5/5.18-1-graduation-email.png` is the log's text, which `mail/GraduationEmail.txt` shows better.

## 5. Known problems this design must solve

"Observed" is seen in a capture or a replay's Actual; "code" is read in the source and not replayed; "inferred" is
neither. Code is cited at `3d203c7b`.

| Task | What it means for the design | Evidence |
|---|---|---|
| **T320** (P2, in progress with this flow) | Q6. **Still true:** no activity move and no committee outcome mails anyone (`I/Activities/ActivityService.cs` has no sender; `RatifyCommitteeDecision`, `LodgeAppeal`, `ResolveAppeal` save and return; observed 3.3, 3.12, 4.27, A.2.7, A.7.2: "No email is sent", "Nobody is emailed"). Five dead templates, `StarDecisionEmail` in the retired sense, `AssessmentDeclinedEmail` carrying the note (observed in the captures). **Gone:** its help-text promise; T387 rewrote it (`src/Wombat.Web/Components/Pages/Profile/MyDataRightsWords.cs:124–138`, `e8eea1d2`). **Half done:** its "move the nudge onto the shared resolver": the nudge reads `AwaitingNominees` (`A/Features/Activities/Services/AwaitingNominees.cs:99–107`, T376), which the move notice should reuse. **Still true:** `coverage.md:227` reads "Undecided" (was :116). | `mail/AssessmentDeclinedEmail.png`, `mail/StarDecisionEmail.png`, `act-3/3.3-1-requested.png`, `act-4/4.27-1-zulu-ratified-stars-issued.png` |
| **T311** (done, T379 `5cc10c66`) | **Gone:** the ratification sentence; the graduation mail links My progress. Keep the words of `GraduationEmail.RecordKept`. | `mail/GraduationEmail.png` |
| **T319** (done; T367 `e9b29081`, T387 `e8eea1d2`) | **Gone:** the revocation and data-rights mails are sent, through `AccountNotices`, without reason or note; the erasure's confirmation has no link. Their words were written without a design ("no board draws a mail"): this flow designs them. | `mail/EntrustmentDecisionRevokedEmail.png`, `mail/DataRightsDecisionEmail-*.png` |
| **T324** (P3, queued; the mail half) | **Gone in mail:** the invitation's role code (T373, `T/InvitationEmail.cs:11–16`). Keep labels in every new mail. | `mail/InvitationEmail.png` |
| **T325** (P3, queued; the mail half) | **Gone:** the expiry job's UTC "today" (`I/Scheduling/Jobs/EntrustmentDecisionExpiryJob.cs:36`, `ProgrammeCalendar.DateOf`). **Still true (code):** the digest's week starts on the UTC day (`WeeklyCoordinatorDigestJob.cs:198`); a run before 02:00 SAST reads yesterday's week (inferred). | — (code) |
| **T274** (P3, queued) and **T389** (proposed) | Q8. **Still true (code):** the expiry job mails any account with an address, a locked one included, and sends in a loop with no catch, so one throwing send stops the run (`EntrustmentDecisionExpiryJob.cs:70–103`). The footer's "why you got this" must be true of every reader. | — (code) |
| **T240, D50, T387** (done) | Q11. **Still true:** the digest, both nudges and the draft reminder honour "Stop the regular reminder emails"; no mail says so, and none links to My data rights. The help text names only some one-off mails ("an invitation to give feedback, a coordinator's reminder about one activity, or a notice that an entrustment decision is about to expire or has expired"), not the admission, revocation, release, data-rights or graduation mails (`MyDataRightsWords.cs:133–138`); T320 item 4 rewrites it. | `act-A/A.2.3-1-smit-digest-opt-out.png` |
| **T340** (P3, queued) | Q9. **Still true:** `PasswordResetEmail` has no caller; `/account/forgot-password` tells the reader to ask an administrator ("Wombat does not email it", observed A.4.4). T340 says "The email is flow 19's to design". | `act-A/A.4.4-1-forgot-password-stub.png` |
| **T315** (P2, queued) | The register link's token leaves the address bar by `/account/register/start`'s 303 (T373). Not the mail's; the mail's link must keep that path. | — |
| Not filed (still true) | **Mails that ask for action and link nothing:** the nudge, the reminder, the draft reminder ("Please log in to Wombat …", `T/AssessorPendingNudgeEmail.cs:56`, `T/DraftNudgeEmail.cs:18`), the digest, both expiry notices. **Gone:** the graduation mail's (T379). | `mail/AssessorPendingNudgeEmail.png`, `mail/DraftNudgeEmail.png` |
| Not filed (still true) | **The digest** names a campaign "Default MSF (campaign #1)" (`WeeklyCoordinatorDigestJob.cs:286`), heads a list "Trainees at risk (no activities in 30 days)" where Home's card says "Filed nothing in 30 days" (T358, E5; the class's own remarks), and its `<h2>`s render larger than the `<h1>` (the shell styles `h1` and `p` only, `EmailTemplateBase.cs:20–21`). | `mail/CoordinatorDigestEmail-items.png` |
| Not filed (still true) | **A resend is word for word the first mail**, for an invitation (`ResendInvitation.cs:164` calls the same `Build`) and an MSF link (`ResendMsfLinks.cs:133`), though the old link stops working (2.26's page says so). | `mail/MsfInvitationEmail-resent.png` |
| Not filed (still true; code) | **The STAR expiry reminder repeats daily** for 30 days (`EntrustmentDecisionExpiryJob.cs:57`, `LastExpiryReminderSentOn < today`). Q10. | — (code) |
| Not filed (still true; code) | **A link is relative when `Wombat:BaseUrl` is unset**: the invitation (`InvitationLinks.cs:19–20`), every `AccountNotices` link (`A/Common/Email/AccountNotices.cs:48`) and the graduation mail's (`CompleteTraineeProfile.cs:125`); an MSF open is refused instead (`WombatOptionsExtensions.cs:35`). Production sets it (inferred from T157's notes). | — (code) |
| Not filed (still true) | **The footer fails contrast:** #888 on white, 3.5:1 (computed), at 0.8rem. | `mail/InvitationEmail.png` |
| New (observed) | **The coordinator's reminder does not say a person sent it:** `BuildReminder` is the nudge's body one request long (`T/AssessorPendingNudgeEmail.cs:29–30`), tags apart; 3.31's dialog promises "one email, "Activities awaiting your assessment"". | `mail/AssessorPendingNudgeEmail-reminder.png`, `act-3/3.31-3-reminder-dialog.png` |
| New (code) | **The graduation mail bypasses `AccountNotices`:** it calls `IEmailSender` with the command's token after the commit (`CompleteTraineeProfile.cs:118–128`), so a throwing send would surface as a failure of an end already recorded (inferred: the queued sender only enqueues, so unlikely). Fold onto `AccountNotices` (Q13). | — (code) |
| New (code) | **One subject for opposite outcomes:** a data-rights approval and a rejection both read "Your data rights request has been decided" (`T/DataRightsDecisionEmail.cs:34`). Q7. | `mail/DataRightsDecisionEmail-rejected.png` |
| New (code) | **The admission mail names no institution by decision** (T373, R3-0-spec-2: "not the institution's or the admitter's name"); Q1 decides whether the shell's header may. | `mail/AdmissionEmail.png` |
| New (code) | **No Reply-To, no List-Unsubscribe header** on any mail (`MailKitEmailSender.cs:48–61`; `EmailMessage` carries Cc only). Large mailbox providers ask bulk senders for a one-click unsubscribe on periodic mail (inferred; not checked against their current rules). Q3, Q11. | — (code) |
| **Gone since the old brief** | 15 templates (19 now); the graduation mail's sentence and missing link (T379); the invitation's role code (T373); the revocation and data-rights mails (T367, T387); the help-text promise (T387); the expiry job's UTC today (T366); "Opt out of digest emails" (now "Stop the regular reminder emails", T387); the graduation text's hand-wrapped sentence (T379, raw strings). | — |

## 6. Questions for the operator

**Q1–Q6 decided by the operator 2026-11-28, as recommended ("yes"); Q6 is D58.** Round 1's ask states them as settled.
Q8–Q10 and Q13–Q15 (round 1's assessment) and **Q16–Q20 with T1–T19 (round 2's review, `round-2-review.md`) taken as
recommended**, 2026-11-28 ("yes"); Q16 and Q17 refine D58.

Each with a recommendation. **Q1–Q5 are answered before round 1** (they change what every shell draws); **Q6 before
round 2** (it decides which messages exist); Q8–Q10 and Q13 are the operator's; Q7, Q11 and Q12 the canvas proposes.
Dropped from the old brief: its question 5's admission (mailed since T373, flow 11's Q7) and its return for more
detail (Q6's rule covers it).

1. **Q1. (The operator's; the old brief's question 1; before round 1) Whose voice?** Today: no wordmark, no institution;
   `InstitutionBrand` (a logo and two colours) exists and no page or mail draws it; flow 11 kept the admission mail free
   of the institution's name. *Recommendation:* the header is the Wombat wordmark alone, as on the signed-out pages;
   the institution or College is named in the body where the mail is about it (the invitation's role and scope already
   does: "as Trainee in Paediatrics / Paediatrics at Kgosi Kgari Teaching Hospital"). `InstitutionBrand` stays
   undrawn: its logo would be a remote image (Q2), and no screen draws it either. *Rejected:* "Kgosi Kgari Teaching
   Hospital, via Wombat" as the sender, which needs a per-institution From and the brand drawn everywhere first.
2. **Q2. (The operator's; before round 1) Images.** *Recommendation:* no image: the wordmark as styled text ("Wombat" in
   Fraunces named, Georgia shown), so it reads with images off and needs no public asset route. *Rejected:* a hosted
   PNG of the mark (blocked until allowed, and a new public, cacheable route under the CSP's site); an embedded (CID)
   image (DATA: a new attachment path in `MailKitEmailSender`).
3. **Q3. (The operator's; the old brief's question 3; before round 1) Reply and footer.** *Recommendation:* keep the
   no-reply sender and no Reply-To; the footer says in one sentence why the reader got the mail ("You are getting this
   because Prof Nolwazi Mbatha invited you to Wombat." / "… because you are an assessor at Kgosi Kgari Teaching
   Hospital.") and, where a person can help, names whom to ask in words ("Questions about this invitation: ask the
   person who invited you."), never an address. *Rejected:* a Reply-To the inviter or the coordinator: it puts staff
   addresses in mail and needs DATA on every template.
4. **Q4. (The operator's; before round 1) Type.** The design system's faces are Source Sans 3 (body) and Fraunces (the
   word "Wombat" only), self-hosted WOFF2 under the OFL. *Recommendation:* a mail names them first in a stack with
   system fallbacks, and never loads them: body `"Source Sans 3", "Segoe UI", system-ui, -apple-system, Roboto,
   Helvetica, Arial, sans-serif`; the wordmark `Fraunces, Georgia, "Times New Roman", serif`. Most clients will draw
   the fallback; a reader who has Source Sans 3 installed sees it. *Rejected:* `@font-face` from the base URL (most
   webmail ignores it, and it is a remote fetch the mail need not make).
5. **Q5. (The operator's; the old brief's question 6; before round 1) Dates and times.** *Recommendation:* as every
   screen (flow 05, BRIEF § 5.1): ISO days ("2026-11-26"), a time with its zone ("05:05 SAST", flow 18's Q7), in the body,
   the facts and the subject. *Rejected:* "26 November 2026" (the certificate's, flow 20's to decide for PDFs).
6. **Q6. (The operator's; T320's decision, recorded as a D-number in EPA-PROGRAMME § 3; before round 2) Which activity
   moves and committee outcomes are mailed, and to whom.** *Recommendation (T320 § What to build 1):* recipients derived
   from the pinned workflow, with no new DSL property:
   - a move into a state whose outgoing transitions have a `field:` actor mails the person that field names (Submit,
     Draft → Requested, mails the assessor in `assessor_user_id`), resolved through the same reading the nudge uses
     (`AwaitingNominees`);
   - a move made by someone other than the subject mails the subject (complete, decline, return, sign-off);
   - a move the subject makes (submit, cancel) does not mail the subject;
   - `role:` and `scope:` actors are never mailed (a role is many people; the inbox and the nudge serve them);
   - committee: ratification mails the trainee (the review's outcome, and each STAR issued by EPA and level); a lodged
     appeal mails the appeal body's chair (`PanelSeat.AppealBodyAt`); a resolved appeal (Dismissed or Remitted, D51)
     mails the trainee; scheduling a review is not a decision and is not mailed;
   - all through `AccountNotices`: after the save, a deactivated account skipped (not the opt-out), a failed send never
     failing the move, no free text.
   *Rejected alternative:* a per-transition `notify` property in the workflow DSL: it gives an institution control, but
   needs Parse and Serialize, a `SeedRoundTripTests` case, builder UI and re-authored seeds (CLAUDE.md, "Parse is not
   enough"). Choose it only if institutions must tune notifications. With the recommendation, 5.24 (a move after the
   trainee's end) mails the assessor as any request does.
7. **Q7. (Canvas; the old brief's question 4) Subjects.** *Recommendation:* each subject names the event and its object,
   with the person where the reader needs them: "Assess Anele Dlamini's Mini-CEX (Paediatrics) · PAED-001", "Your
   Mini-CEX (Paediatrics) was declined", "Your review was ratified: 3 STARs issued", "Your data rights request was
   rejected" (not "has been decided" for both outcomes), "2 activities wait for your assessment", "Weekly digest:
   Kgosi Kgari Teaching Hospital, week of 2026-11-16". The MSF subjects keep T202's trainee, questionnaire and window.
   No subject carries free text.
8. **Q8. (The operator's; the old brief's question 5) Silent moments.** *Recommendation:* a withdrawal stays unmailed
   (flow 13's page says "No email is sent.", 5.27; a withdrawal is arranged in person); a locked account gets no STAR
   expiry notice (fold T389 in); a refused move mails nobody (T201). Open: the operator may want the withdrawal mailed
   with the graduation's record-kept sentence.
9. **Q9. (The operator's; the old brief's question 7) Password reset.** Flow 02 chose an administrator's reset for now
   and queued self-service as T340, which says its email is flow 19's to design. *Recommendation:* design the reset mail
   in the family now, marked future (a one-time link, its expiry in minutes, "If you did not ask, ignore this email."),
   keep the template, and leave its sender to T340.
10. **Q10. (The operator's; code) The STAR expiry reminder's cadence.** Today daily for the last 30 days.
    *Recommendation:* twice, at 30 days and at 7 days (PROPOSED; DATA: the job records which it sent), each saying how
    many days are left and linking My authorisations; the expired notice once.
11. **Q11. (Canvas; T240, D50, T387) The periodic mails' footer and opt-out.** *Recommendation:* every periodic mail's
    footer: "You get this [weekly / daily while work waits]. To stop the regular reminder emails, untick them on My data
    rights." linking `/account/data-rights`; one-off mails say why they were sent and offer no opt-out. A
    List-Unsubscribe header (PROPOSED, the operator's: a header and a signed one-click endpoint, DATA) is left out
    unless the operator wants it.
12. **Q12. (Canvas) Links per item, and the digest's words.** *Recommendation:* each item in the nudges and the draft
    reminder links its activity (`/activities/{ActivityId:int}`; DATA: the job passes ids), with one action to the inbox
    or My activities; the digest's three lists each link their page and name a campaign by its trainee ("Lerato
    Molefe's Default MSF, under review"; DATA), and its at-risk heading says "Filed nothing in 30 days" as Home does.
13. **Q13. (The operator's) What the build folds in.** *Recommendation:* T320 whole (Q6, its templates, the help text,
    the runbook and `coverage.md:227`); the shell and every template restyled; the resend words (DATA); the links per
    item (DATA); the reminder saying who sent it; the data-rights subjects; the graduation mail onto `AccountNotices`;
    T389 (a locked account's expiry notice); T274's mail half (one failure never stops a run); Q10's cadence; T325's
    digest week on the South African calendar. Leave T340 (the reset's sender), T157 (the deploy's mail server) and
    List-Unsubscribe as their own.

## 7. Acceptance

A flow is done when BRIEF.md § 9's four checks hold. For this flow:

- **Replay the mail steps against an SMTP sink** (`tools/scenario-replay.ps1 start <db> <port> smtp=keep`, with a sink
  on port 25), at least § 8's 37 and 2.2–2.7: every Expect holds. **Rewrite the steps that change:** 3.3, 3.5, 3.11,
  3.12, 5.24, A.2.7, A.7.2 (the move mails), 4.27, 4.43, 4.47, 4.48 (the committee mails), 1.5, 1.7, 2.2–2.7, 2.16, 2.26
  (the invitation's words and resend), 2.29, 3.31, 3.32, 3.37, 3.43, 3.46, 4.36, 5.18, A.1.3, A.1.8, A.1.8a, A.1.12,
  A.2.6, A.2.8 (each mail's words), A.2.9 (Q10), and `coverage.md:227`. Search the runbook (BRIEF § 9 item 7) for the
  words that change ("Stub email", "No email is sent", "Nobody is emailed", "mails nobody", "Your Wombat invitation",
  "Activities awaiting your assessment", "Your weekly Wombat digest", "has been decided").
- **Checks the design adds:** each mail opened from the sink in a desktop client at 600 px, at 390 px, with images off
  and as text; no `<style>`-only styling (strip the block and re-check); no one-time link outside its own recipient's
  mail; no free text (the decline's note, the revocation's reason, a decision note, an appeal's reason) in any mail or
  log line, searched in the sink's files; a refused move, ratify or remit mails nobody (4.46's refused remit, 3.11's
  empty decline).
- **The tests pass** (all six suites, never with `--no-build`). They include: a test per template that its HTML and text
  carry the same facts and the same links, absolute on the configured base URL, and no free-text field; the colours in
  the shell equal app.css's tokens (a `ContrastTests`-style check of every pair used); `AccountNotices` tests for each
  new notice (after the save, skips a deactivated account, a throwing sender does not fail the action); T320's
  Infrastructure and Application tests (its Verification); the jobs' tests (`ActivityDraftNudgeJobTests`,
  `AssessorPendingNudgeJobTests`, `MsfInvitationExpiryReminderJobTests`, `WeeklyCoordinatorDigestJobTests`, and the
  expiry job's, which has none today); `DataRightsDigestOptOutTests` pinning the help text to mail that is sent.
- **Re-capture `design/baseline/mail/`** from the sink where the story sends a mail and rendered otherwise (§ 2's
  method), keeping every name in § 3 and adding the T320 mails; `check_baseline_paths.py` at missing 0. Compare them
  with the chosen boards.

## 8. The runbook steps, verbatim (sent with § 1, in the same message)

These are pasted from `execution/knowledge/scenario-paediatrics/` (`act-1-setup.md`, `act-2-onboarding.md`,
`act-3-operations.md`, `act-4-annual-review.md`, `act-5-graduation.md`, `appendix-cross-cutting.md`; Role, Route, Do
and Expect only), as the T400 replay left them (2026-11-12). `D` is the replay day (README § How to play). Where a step
says a mail is not sent, that is today's behaviour (§ 1, STEPS).

```text
Step 1.5 — Invite Dr Kruger as the CPSA's CollegeAdmin (act-1-setup.md:159)
Role: Administrator — the platform operator
Route: /admin/invitations → /admin/invitations/new → /admin/invitations
Do: Open Invitations and press Invite a person. Enter `kruger@cmsa.wombat.local` and choose College admin. Press Issue
  invitation before choosing a College. Then choose `College of Paediatricians of South Africa` and issue the
  invitation. Copy the link, then press Open Invitations.
Expect:
  - **The list:** "Invitations", "Invitations not yet used, with the state of each one's email.", with Invite a person
    in its header; Active invitations reads "No active invitations" / "Issue an invitation to create the first
    onboarding link.".
  - **Invite a person** is a page of its own (its tab too), under Home › Invitations › Invite a person with Invitations
    lit (T373, Q1): "One person, one role. The registration link is shown here once, and emailed to them.", then "*
    marks a field you must fill in.". Email is starred. Role is a group of eight radios by label, each with its
    description and none chosen: College admin, Institutional admin, Speciality admin, Sub-speciality admin,
    Coordinator, Committee member, Assessor and Trainee; never Administrator. No scope field is drawn before a role is.
  - **College admin** draws College alone, starred, at "Choose a College", offering the Demo College and the CPSA. No
    Institution, Speciality or Sub-speciality field is drawn, disabled or otherwise (S15).
  - **The first press** is refused under College: "A college is required for a college administrator.", the field
    marked and focused. Nothing is issued and no link is shown.
  - **The second press** puts the result above the form, focused: "**Invitation issued for kruger@cmsa.wombat.local.**
    Its email is being sent. Copy the link below — it is shown only once." Under it, "Registration link for
    kruger@cmsa.wombat.local" labels the link (a `/account/register/start?token=…` address) in a read-only field, with
    Copy link beside it, and "It works until `D+14`. It is shown here until your next action, then never again. If the
    email is not delivered, share this link another way, or resend it from Invitations, which emails a new link in place
    of this one.", then Open Invitations. Copy link says "Link copied." under the field, and the button reads "Copied"
    (or, where the browser refuses the clipboard, "Could not copy. Select the link and copy it yourself."). The form is
    drawn again, empty, under "Invite the next person".
  - **The row** (L03): "Active invitations" "1 active", captioned "Every institution and College. Not delivered first,
    then newest first. A used or revoked invitation leaves this list."; Invitee kruger@cmsa.wombat.local; Role and
    scope "College admin" over "College of Paediatricians of South Africa"; Issued `D` over its time, "hh:mm SAST";
    Last day `D+14`; Delivery "Sent", within seconds on an SMTP server (the sink), as the list lands and after a reload;
    Revoke…. No Expired, not used section. With the log sender it reads "Being sent" until it reads "Not delivered".
  - **The mail** (R3-I02): kruger@cmsa.wombat.local is emailed "Your Wombat invitation: College admin at College of
    Paediatricians of South Africa", tagged `invitation` and nothing else (T373, S12: the role left the tags), headed
    "Register for Wombat". It reads "You are invited to Wombat as College admin at College of Paediatricians of South
    Africa." and "Register with the link below. It is yours alone, and it works until `D+14`.", then Register for
    Wombat and the same link (`/account/register/start?token=…`). It names no inviter and has no "Questions about this
    invitation" line: the Administrator issued it (T403, Q14).

Step 1.7 — Invite Prof Mbatha as KGK's InstitutionalAdmin (act-1-setup.md:250)
Role: Administrator — the platform operator
Route: /admin/invitations → /admin/invitations/new → /admin/invitations
Do: Press Invite a person. Invite `mbatha@kgk.wombat.local` as Institutional admin at `Kgosi Kgari Teaching Hospital`.
  Copy the link, then press Open Invitations.
Expect: No role is chosen until one is picked: Institutional admin is chosen here, not a default. It draws Institution
  alone, starred, at "Choose an institution", offering the Demo Institution and KGK; no Speciality or Sub-speciality
  field is drawn. The result and the link read as in Step 1.5, for mbatha@kgk.wombat.local. Active invitations reads
  "2 active": Mbatha's row first (newest first), "Institutional admin" over "Kgosi Kgari Teaching Hospital", Delivery
  "Sent" within seconds on an SMTP server (the log sender's "Being sent" is not seen), then Kruger's.
  mbatha@kgk.wombat.local is emailed "Your Wombat invitation: Institutional admin at Kgosi Kgari Teaching Hospital"
  (R3-I02's shape), tagged `invitation`, reading "You are invited to Wombat as Institutional admin at Kgosi
  Kgari Teaching Hospital."; it names no inviter (issued by the Administrator, T403, Q14).

Step 2.16 — Mbatha invites the five registrars, one to a mistyped address (act-2-onboarding.md:469)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/invitations → /admin/invitations/new → /admin/invitations
Do: From Invitations, press Invite a person. Invite `molefe@`, `dlamini@`, `duplessis@` and `mahlangu@kgk.wombat.local`
  as Trainee at KGK, Paediatrics / Paediatrics. Copy each link. For Dr Ndlovu, type `ndlvou@kgk.wombat.local`.
  Then press Open Invitations.
Expect: A Trainee invitation needs both speciality and sub-speciality: Speciality is starred, and Sub-speciality is
  drawn, starred, once Paediatrics is chosen. Each registrar is emailed "Your Wombat invitation: Trainee at Kgosi
  Kgari Teaching Hospital" (R3-I01), headed "Register for Wombat": "Nolwazi Mbatha invited you to Wombat as Trainee in
  Paediatrics / Paediatrics at Kgosi Kgari Teaching Hospital.", "Register with the link below. It is yours alone, and
  it works until `D+14`.", Register for Wombat and the link, then "You got this email because Nolwazi Mbatha invited
  ‹address› to Wombat." and "Questions about this invitation: ask Nolwazi Mbatha." (T403, Q14). Active invitations reads "5 active": five rows "Trainee" over
  "Paediatrics / Paediatrics", newest first (`ndlvou@` first), each Issued `D` over its time in SAST, Last day `D+14`
  and Delivery "Sent" within seconds against the SMTP sink, the mail worker having reported each send (README § Mail);
  with the log sender, "Being sent" for an hour, then "Not delivered" (Step 2.26).

Step 2.17 — Mbatha revokes the mistyped invitation and issues the right one (act-2-onboarding.md:497)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/invitations → /admin/invitations/new → /account/register/start → /account/register
Do: Press Revoke… on the `ndlvou@` row and confirm. From the result, press Invite another address as Trainee,
  Paediatrics / Paediatrics, enter `ndlovu@kgk.wombat.local`, issue it and copy the link. Then open the revoked link,
  as anyone holding it could.
Expect:
  - **Revoke…** is an outline button named "Revoke the Trainee invitation to ndlvou@kgk.wombat.local" (T239). It opens
    "Revoke this invitation?": "Revoke the Trainee invitation to **ndlvou@kgk.wombat.local** (Paediatrics /
    Paediatrics)?", then "The registration link already emailed to that address stops working at once: nobody can
    register from it." and "The invitation leaves this list. An address is never corrected in place: to invite the
    right one, issue a new invitation.", then "Revoking cannot be undone.", with Keep the invitation and Revoke
    invitation (T264). At 390 px the two are stacked, 44 px each, Keep the invitation last.
  - **Revoke invitation:** the result, focused: "**Invitation revoked.** The link sent to ndlvou@kgk.wombat.local no
    longer works: nobody can register from it.", with "Invite another address as Trainee, Paediatrics / Paediatrics".
    No registration link is on the page. The row is gone: "4 active".
  - **Invite another address** opens Invite a person with "Role and scope filled from the revoked invitation to
    ndlvou@kgk.wombat.local. Type the right address.", Trainee, Paediatrics and Paediatrics chosen, and Email empty and
    focused. The issue reads as Step 2.2's, for ndlovu@kgk.wombat.local.
  - **The revoked link:** "Invitation revoked" (its tab too): "This invitation has been revoked." and "Ask the person
    who invited you for a new invitation."; no form.

Step 2.26 — Mbatha resends Dr du Plessis's invitation (act-2-onboarding.md:719)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/invitations
Do: At least an hour after Step 2.16, open Invitations and press Resend on du Plessis's row. Copy the new link.
Expect: Dr du Plessis's is the only row left. Its Delivery reads "Not delivered", with the warning icon, and a note row under it
  reads "Resend emails a new link in place of the current one, which then stops working." The row offers Resend
  (named "Resend the Trainee invitation to duplessis@kgk.wombat.local", described by the note) before Revoke….
  Afterwards the result, focused: "**A new invitation link is being emailed to duplessis@kgk.wombat.local.** The link
  it replaces no longer works. Copy the new link below — it is shown only once.", then the link with Copy link and "It
  works until `D+14`. It is shown here until your next action, then never again." The row reads Issued `D` over the
  resend's time in SAST, with no "Resent" mark (F2), Last day `D+14` and "Being sent" as the result lands, "Sent" after
  a reload on an SMTP server (the log sender's stays "Being sent"); it has no note row and offers only Revoke…. Dr du
  Plessis is emailed (in the log sender's log, the subject and text with no address, T282) "Your new Wombat
  invitation link: Trainee at Kgosi Kgari Teaching Hospital" (R3-I03): "Nolwazi
  Mbatha invited you to Wombat as Trainee in Paediatrics / Paediatrics at Kgosi Kgari Teaching Hospital." and "This is
  a new link. It replaces the link in the earlier email, which no longer works. It is yours alone, and it works until
  `D+14`.", with the new link. It names Nolwazi Mbatha, the original issuer, never the presser (T403, Q14).

Step 2.29 — Mbatha admits four registrars (act-2-onboarding.md:818)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/trainees → /admin/trainees/admit → /admin/trainees
Do: Admit each from its Admit…, with its programme start and expected completion. Molefe starts `J−3y` and completes
  `J+1y−1d`. Dlamini starts `J−2y` and completes `J+2y−1d`. Du Plessis starts `J−1y` and completes `J+3y−1d`.
  Mahlangu starts `J` and completes `J+4y−1d`.
Expect:
  - **Admit ‹name›** is a page of its own: "Admit Lerato Molefe" (its tab too), under Home › Trainees › Admit Lerato
    Molefe with Trainees lit, and "Admit a registrar who is waiting into the institution's curriculum.". "Who is being
    admitted" reads Email, Institution "Kgosi Kgari Teaching Hospital", Invited as "Paediatrics / Paediatrics" and
    Registered `D`.
  - **Programme:** "* marks a field you must fill in."; Curriculum is read out, not offered: "Paediatric EPA
    Curriculum (11.1)", with "Adopted at Kgosi Kgari Teaching Hospital for Paediatrics / Paediatrics, the invited
    sub-speciality." (KGK's adopted version, T091). Programme start is starred and pre-filled with today. Beside it,
    Training year is an output of the start, not a field (S18, T306): "Training year 1" for today, "Training year 4"
    once `J−3y` is entered, with "Training years turn every 365 days from the programme start, counted to `D`. It
    follows the date when you change it." Expected completion's help is "Leave this empty to derive it from the
    curriculum window."; once a start is typed, while the field is empty, the help says what it would be. Where that
    date has passed the help is replaced by "Left empty, it would be ‹`J−2y`›, which has passed. Enter the expected
    completion." (Molefe's start; Dlamini's and du Plessis's too); otherwise it adds "Left empty, it will be ‹date›." to the first
    sentence.
  - **"When you admit:"** "Lerato Molefe becomes a Trainee on the Paediatric EPA Curriculum (11.1), in training year
    4.", "Any session Lerato Molefe has open ends once, and Lerato Molefe signs in again as a Trainee." and "An email
    tells Lerato Molefe so."; then Cancel and "Admit Lerato Molefe".
  - **The result:** each admission lands on Trainees with, focused, directly above the Waiting table, "**Lerato Molefe
    admitted to the Paediatric EPA Curriculum (11.1), training year 4, from `J−3y`.**" (S8); Waiting then reads "4
    waiting", Dlamini's Admit… first. After the four, Waiting reads "1 waiting", and "Current trainees" "4 current",
    captioned "Admitted to a curriculum, by surname. Training years turn every 365 days from the programme start.",
    lists each with "Paediatric EPA Curriculum (11.1)" over "Paediatrics", the programme start over "Training year N"
    (Dlamini 3, du Plessis 2, Mahlangu 1, Molefe 4), the completion entered, and Edit named "Edit ‹name›'s profile".
  - **The mail** (R3-D01): each registrar is emailed "You are admitted: Paediatric EPA Curriculum (11.1)", tagged
    `trainee, admitted`, headed "You are admitted": "You have been admitted to the Paediatric EPA Curriculum (11.1), in
    training year 4." (Molefe's) and "If you were signed in to Wombat, you have been signed out once: sign in again to
    log activities and follow your progress.", with Sign in to Wombat and the sign-in link (`/account/login`).

Step 3.3 — Dr Dlamini completes the request and submits it (act-3-operations.md:139)
Role: Trainee — Dr Anele Dlamini
Route: /activities/{ActivityId:int}
Do: Type the presenting problem "Two-year-old with bronchiolitis and rising work of breathing" and submit.
Expect: The focused result reads "Submitted. It is now Requested. It is in David Naidoo's Activity inbox." The status
  card, badged Requested, reads "With David Naidoo since …" and "Nothing for you to do. You can cancel the request until
  David Naidoo acts on it.", and its one action is Cancel request…, quiet. The page is read-only to Dr Dlamini: Request
  reads "Filled in by Anele Dlamini, `D`", and Entrustment and Feedback are locked, "David Naidoo fills this in". The
  history adds Submit, Draft → Requested. It carries no lateness note, because ten days is on time (D15).
  - **The mail** (R3-A01), sent once the move is saved: naidoo@kgk.wombat.local is emailed "Anele Dlamini asks you:
    Mini-CEX (Paediatrics) · PAED-001", headed "A request waits for you": "Anele Dlamini submitted a Mini-CEX
    (Paediatrics) on `D` at hh:mm SAST and named you. It is now Requested, in your Activity inbox.", "Your moves on it:
    Complete or Decline.", EPA "PAED-001 — Providing paediatric emergency care to children", Date observed `D−10`, and
    Open the Mini-CEX (Paediatrics), linking `/activities/1`; then "You got this email because Anele Dlamini named you
    on this request." and "Questions about it: ask Anele Dlamini." Dr Dlamini, the mover, is not emailed (T320, D58).

Step 3.5 — Dr Naidoo rates the Mini-CEX and completes it (act-3-operations.md:184)
Role: Assessor — Dr David Naidoo
Route: /dashboard/switch/{role} → / → /activities/inbox → /activities/{ActivityId:int}
Do: Choose Switch to Assessor in the sidebar, then open Activity inbox from the menu and Dr Dlamini's Mini-CEX in it.
  Rate the supervision the encounter required at rung 4, write what was done well, the areas for development and the
  agreed plan, and complete it.
Expect: The inbox's row is its own link, "Mini-CEX (Paediatrics) · PAED-001 · `D−10`" with "from Anele Dlamini" under
  it; the EPA cell "PAED-001 — Providing paediatric emergency care to children"; Requested; Waiting "Less than a day"
  over "since … SAST". The row has no Open button, and the table no Subject, Encounter date or Updated column (T350).
  On the page, the status card reads "Your move. Anele Dlamini asked you on …" and "Complete it, or decline it with a
  note Anele Dlamini will read." Request is read-only, "Filled in by Anele Dlamini, `D`", and its Assessor reads "David
  Naidoo", with no email; only Entrustment and Feedback can be filled in. The actions are Complete, Discard changes
  (greyed, "Nothing to discard yet." beside it) and Decline. The rating is the rung picker: six radios labelled by the
  College's rungs, 1, 2, 3a, 3b, 4 and 5 (D32), with "What each rung means" open under them; choosing 4 marks it
  "chosen" and puts its descriptor, "Unsupervised practice. …", under the row (T350). After Complete, the focused
  result reads "Completed. Nothing else waits for you.", with Go to Home after it; the status card reads "Done. You
  completed it on …" and "Rated 4. Credited 1 item to PAED-001.", and the page is read-only. The history's Complete row
  reads Requested → Completed, by David Naidoo, credited "1 item". Year 3's minimum on PAED-001 is rung 4, so the
  encounter counts at the minimum; nothing on the page says the minimum (Q7), so that is the tester's check.
  dlamini@kgk.wombat.local is emailed "Your Mini-CEX (Paediatrics) · PAED-001 moved to Completed" (R3-A02): "David
  Naidoo chose Complete on `D` at hh:mm SAST: Requested → Completed." and "Read it on its page.", the EPA and Date
  observed, and Open the Mini-CEX (Paediatrics), linking `/activities/1`; "You got this email because David Naidoo
  moved an activity of yours." It lists no move: Completed has none (T320, D58).

Step 3.11 — Dr Khumalo declines the request, with a reason (act-3-operations.md:342)
Role: Assessor — Dr Fatima Khumalo
Route: /activities/inbox → /activities/{ActivityId:int}
Do: Open Dr Ndlovu's Mini-CEX. Press Decline and send it with the reason left empty. Then send it with the reason "I was
  not on the ward that day; Dr Botha observed this encounter. Please send it to her."
Expect: The status card reads "Your move. Sipho Ndlovu asked you on …". Decline opens the note panel under the actions,
  "Decline this request", and moves the focus into "Note for Sipho Ndlovu", marked required, with "Sipho Ndlovu reads
  it on the activity's page. It is kept with the activity's history." under it. Sent empty with Decline with this note,
  it is refused: the panel stays open, with the note as typed, and its summary reads "Not declined. It is still
  Requested." and "Note for Sipho Ndlovu: Decline requires a note."; the activity stays Requested (T350). Keep the
  request would close the panel and hand the focus back to Decline. Sent with the reason, the result reads "Declined.
  Nothing else waits for you.", with Go to Home after it. The status card, badged Declined, reads "Closed. You declined
  it on …", quotes her reason, and reads "It credits nothing, and nothing more can happen to it." The page is
  read-only, with no move left. The history's Decline row, Requested → Declined, is credited "—", with her note on a
  row of its own under it. Dr Khumalo's inbox's Waiting for you reads "Inbox clear", and Decided by you ("1 decision")
  holds the request, Declined, decided "… SAST", Credit "—". ndlovu@kgk.wombat.local is emailed "Your Mini-CEX
  (Paediatrics) · PAED-002 moved to Declined" (R3-A03): "Fatima Khumalo chose Decline on `D` at hh:mm SAST: Requested →
  Declined." and "Fatima Khumalo left a note: read it on its page.", linking the activity; it carries no word of the
  note (T101, D58). The empty decline, refused, mails nobody.

Step 3.12 — Dr Ndlovu reads the decline and files the encounter again, naming Dr Botha (act-3-operations.md:375)
Role: Trainee — Dr Sipho Ndlovu
Route: / → /activities/{ActivityId:int} → /activities/new?from={ActivityId} → /activities/{ActivityId:int} → /
Do: Open the declined Mini-CEX from Home's Recent decisions. Then file the same encounter again from its page, File it
  again, to someone else, naming Dr Sarah Botha, and submit. Then read Home again.
Expect: Home's Recent decisions holds one row: the link "Mini-CEX (Paediatrics) · PAED-002 · `D−20`", "to Fatima
  Khumalo" on its second line, a red Declined badge and `D`, and under it "File it again, to someone else", a link of
  its own named "File it again, to someone else: Mini-CEX (Paediatrics) · PAED-002 · `D−20`" (T355, E5). No card is one
  link around its rows (T280). Home's Needs you card reads "Nothing needs you. Requests you have filed are in My
  activities.": a declined request has no move left (T297). The decline's mail (Step 3.11) and Recent decisions both
  tell Sipho Ndlovu. Its page's status card, badged Declined, reads "Closed. Fatima Khumalo
  declined it on …", quotes her reason, and reads "It credits nothing, and nothing more can happen to it. To be assessed
  on this encounter, file it again and name someone else.", with File it again, to someone else. That opens Log an
  activity on the Mini-CEX, under the notice "Copied from your request to Fatima Khumalo, which was declined. The EPA,
  date and request are as you filed them. Name someone else, then submit it or save a draft. Nothing is saved until you
  do." (T349: Save draft on the same form saves too.) Everything is
  copied but the assessor, which is empty, and the date field shows at once "This encounter was 20 days ago. It can
  still be filed, but a filing more than 14 days after the encounter is recorded as late." The button reads Submit until
  Dr Botha is named, then Submit to Sarah Botha. The re-filing is a new activity: "Submitted. It is now Requested. It is
  in Sarah Botha's Activity inbox." Its own Submit row records "Filed 20 days after the encounter". The two now share
  type, EPA and date, so each name adds its assessor: "Mini-CEX (Paediatrics) · PAED-002 · `D−20` · Fatima Khumalo" and
  "… · Sarah Botha" (E7). Needs you lists neither: the new request is with Dr Botha, and Dr Ndlovu may cancel it from
  its page. botha@kgk.wombat.local is emailed "Sipho Ndlovu asks you: Mini-CEX (Paediatrics) · PAED-002" (R3-A01's
  shape), linking the new activity; Dr Ndlovu is not.
  Back on Home, Recent decisions still lists only the Declined row: the new request is Requested, which is no decision,
  until Step 3.13 completes it. Your targets' Furthest short reads PAED-001 to PAED-005, each "0 of 3 this semester · 3
  more by 2026-11-30".

Step 3.31 — Mr Smit sends Dr Zulu a reminder from Waiting for assessors (act-3-operations.md:947)
Role: Coordinator — Mr Pieter Smit
Route: / → /programme/waiting → /not-found
Do: Open Waiting for assessors from the menu. On the Mini-CEX's row choose Send a reminder, read the dialog, then choose
  Send the reminder. Then type the address the menu once linked, `/placeholder/stalled-activities`.
Expect: The menu reads Home, Programme trainees, Waiting for assessors, Decisions due, MSF campaigns, Committee reviews,
  Decision panels and Data rights requests, then My data rights, and Waiting for assessors is lit on its page (T358,
  Q7). The page is headed "Waiting for assessors", its subtitle "Requests at Kgosi Kgari Teaching Hospital whose next
  move names an assessor, supervisor or reviewer, read as Coordinator. Your own requests are not listed." (E4), over the
  filters Waiting (All) and With (Anyone), and Show. The list's heading reads "3 waiting, 2 overdue", its rule line
  "Oldest first. Overdue once it has waited 7 days. Its assessor is emailed after 5. Waiting counts from the last move,
  not the last save.", and the table's columns are Activity, With, State and Waiting: Step 3.30's three rows in its
  order, each Waiting cell "8 days" or "Less than a day" over "since … SAST", then Send a reminder.
  On the Mini-CEX's row Send a reminder opens a dialog titled "Send Thandi Zulu a reminder?", which says "Thandi Zulu
  gets one email, “Pieter Smit sent you a reminder: Mini-CEX (Paediatrics) from Nomsa Mahlangu”, about this request:
  Mini-CEX (Paediatrics) · PAED-004 · `D−10`, waiting 8 days. It moves nothing: the request stays Requested, its wait is
  not restarted, and Nomsa Mahlangu is not told." and opens on Don't send (C4; T403, K9). After Send the reminder,
  above the table and with the focus: "Reminder sent to Thandi Zulu. It named Mini-CEX (Paediatrics) · PAED-004 · `D−10`,
  from Nomsa Mahlangu, waiting 8 days. The request is still Requested; its wait is unchanged." The list is read again: the Mini-CEX's row reads
  "Reminded `D` by Pieter Smit" where its button was, still Requested, Overdue and "8 days"; the other two keep their
  buttons.
  zulu@kgk.wombat.local is emailed "Pieter Smit sent you a reminder: Mini-CEX (Paediatrics) from Nomsa Mahlangu"
  (R3-N03; tags reminder, assessor-reminder), headed "A reminder from Pieter Smit": "Hi Thandi,", "Pieter Smit,
  Coordinator at Kgosi Kgari Teaching Hospital, sent you a reminder about a request that waits for you: Mini-CEX
  (Paediatrics) · PAED-004 · `D−10`, from Nomsa Mahlangu, waiting 8 days." and "The reminder moves nothing: the request
  is still Requested.", then Open the request, linking the Mini-CEX (`/activities/21` in the T400 replay's numbering),
  and "Questions about it: ask Pieter Smit." Nomsa Mahlangu is sent nothing. Each row's Waiting cell also offers
  Reassign…, after Send a reminder (T359; played at Step A.5.15a), not used here. The old address is "Page not found" with status 404: the placeholder page went with the stubs (T335,
  flow 01).

Step 3.32 — The daily nudge reminds the assessors (act-3-operations.md:1002)
Role: Administrator — devadmin@wombat.local
Route: /admin/jobs
Do: Run `assessor-pending-nudge` now.
Expect: The job's last run updates. Beside Step 3.31's reminder (R3-N03), the nudge sends two mails (R3-N01's shape;
  tags nudge, assessor-pending), each headed "Requests waiting for you", greeting its assessor by first name, its item
  linked to the activity, with Open your Activity inbox and the footer "You get this email each day at 11:00 SAST while
  a request that names you has waited more than 5 days.":
  - zulu@kgk.wombat.local, "1 request waits for you: Mini-CEX (Paediatrics) from Nomsa Mahlangu", "Hi Thandi,", the
    item "Mini-CEX (Paediatrics) · PAED-004 · `D−10`" from Nomsa Mahlangu, waiting 8 days;
  - patel@kgk.wombat.local, "1 request waits for you: Portfolio and Logbook Review (Paediatrics) from Pieter du
    Plessis", "Hi Mohammed,", the item "Portfolio and Logbook Review (Paediatrics) · PAED-015 · `D−1`" from Pieter du
    Plessis, waiting 8 days.
  The nudge still mails a request reminded today: a reminder moves nothing (T358, C4). The run's summary line reads
  "assessors nudged 2 (activities 2)" and skips nobody. Nothing else has waited five days, so nobody else is nudged: Dr
  du Plessis's CBD has waited less than a day.

Step 3.37 — Mr Smit opens the campaign (act-3-operations.md:1191)
Role: Coordinator — Mr Pieter Smit
Route: /msf/campaigns/{CampaignId:int}
Do: Open the campaign.
Expect: The page reads "Campaign opened; links are being sent.", focused. The status card reads Open and "0 of 9
  invitees have responded." Its note names `D+14` as the respondents' last day, says the campaign closes by itself once
  that day has passed, and that Close campaign on its report closes it sooner. Under "Invitees by respondent group" the
  invitees are now counted only, with a Responded column reading 0, and no address is listed (T217, T247). On an SMTP
  server (the sink) every link is reported sent within the second, so no Links part is drawn; while links are still
  unsent (the log sender, which never reports a send), the Links part reads "9 links are still being sent. Reload this
  page to see whether they were delivered." The actions are View report and Withdraw campaign…. Each of the nine respondents is emailed "Feedback request: Lerato
  Molefe (Default MSF, `D` to `D+14`)" (R3-M01), headed "Give feedback on Lerato Molefe": "Pieter Smit at Kgosi Kgari
  Teaching Hospital asks for your multi-source feedback on Lerato Molefe, a trainee you have worked with.", "The link
  below is yours alone and takes one response. The last day to respond is `D+14`.", Questionnaire Default MSF, Feedback
  window `D` to `D+14`, Give feedback with its own `/msf/respond` link, and "Questions about this request: ask Pieter
  Smit at Kgosi Kgari Teaching Hospital." (T403, K15).

Step 3.43 — Mr Smit resends the undelivered link (act-3-operations.md:1325)
Role: Coordinator — Mr Pieter Smit
Route: /msf/campaigns/{CampaignId:int}
Do: At least an hour after the open, open the campaign and resend.
Expect: The status card reads "8 of 9 invitees have responded." The counts read Invited and Responded: Peer doctor 2
  and 1, Consultant 3 and 3, Nurse 3 and 3, Allied health professional 1 and 1, and All groups 9 and 8. In the Links
  part, a warning reads "1 link was not delivered. Resend sends each of these respondents a new link; this page never
  says who they are.", with the "Resend 1 link" button inside it, and "A link nothing was heard of for an hour counts as
  not delivered." under it. After the resend, the Links part reads "1 new link is being sent.", focused, and "1 link is
  still being sent. Reload this page to see whether it was delivered.", and the warning is gone. On an SMTP server a
  reload seconds later draws no Links part at all, the new link reported sent (the log sender's stays "being sent").
  lindiwe.khoza@kgk.wombat.local, the only link not answered, is emailed "New feedback link: Lerato Molefe (Default
  MSF), due by `D+14`" (R3-M03), with "This is a new link to the same request. Use this one: an earlier link may no
  longer work." and the new `/msf/respond` link.

Step 3.46 — Mr Smit releases the report to Dr Molefe (act-3-operations.md:1416)
Role: Coordinator — Mr Pieter Smit
Route: /msf/reports/{CampaignId:int} → /msf/campaigns
Do: Write the narrative "Consistently strong feedback from nursing and consultant colleagues; keep documenting
  escalation decisions". Leave the supervision level Not stated, since he is not a clinician. Press Release to
  trainee… and confirm.
Expect:
  - **The counter** reads "106 of 4,000 characters" once the narrative is typed.
  - **The dialog** (A5): "Release this report to Lerato Molefe?": she can read it on MSF reports, the narrative and the
    ratings and comments of the Consultant and Nurse groups, nothing of the other groups; "2 evidence records are
    written to Lerato Molefe's portfolio: PAED-010 and PAED-012."; "Supervision level: Not stated."; "Lerato Molefe is
    sent an email saying a report has been released, with a link to MSF reports. The email holds none of the
    feedback."; and that releasing cannot be undone. Its buttons are Not yet and Release to Lerato Molefe.
  - **Released:** "Report released to Lerato Molefe.", focused. The status card reads Released, "The report has been
    released to the trainee.", and one line: "`D` hh:mm SAST · 8 responses, with 5 needed · 2 respondent groups
    reporting, with 2 needed" (T325). "Evidence for" lists PAED-010 and PAED-012, "Recorded on the portfolio: `D` hh:mm
    SAST". The groups read "As Lerato Molefe reads it.", the Consultant card first, and the suppressed line without its
    last sentence. "As released" shows the narrative and Supervision level "Not stated" as stored, with no form (T246).
  - **The mail** (R3-M05): molefe@kgk.wombat.local is emailed "Your MSF report is released: Default MSF", headed "Your
    MSF report is released": "Your multi-source feedback report, Default MSF, was released to you on `D` by Pieter
    Smit." and "Read it on MSF reports. This email holds none of the feedback.", with Read your MSF report, linking
    `/msf/my-reports/1`, the report itself (T369, Q8; T403, T13).
  - **The list:** the row reads Released, Invitations 9, Responses 8, with "View campaign" and "View report" and no
    Withdraw.

Step 4.27 — Dr Zulu ratifies, and the STARs are issued (act-4-annual-review.md:742)
Role: CommitteeMember (chair) — Dr Thandi Zulu
Route: /committee/reviews/{ReviewId:int}
Do: Choose Ratify… in the sitting bar, read the dialog, and confirm.
Expect:
  - **The dialog** is titled "Ratify and issue 3 STARs to Lerato Molefe?". It lists "PAED-001 at 5, issued `D`",
    "PAED-010 at 4, issued `D`, expires `D+20`" and "PAED-012 at 5, issued `D`", then "PAED-002 and 11 others were not
    decided at this sitting." (E1) and "Ratifying cannot be undone: nothing on this review can change afterwards." It
    says nothing about mail (whether it should is flow 07's, unchanged by T403). The focus is on "Not yet"; the confirm is "Ratify and issue 3 STARs".
  - **Ratified:** "Decision ratified." under the bar, with the focus there. The bar reads Ratified and "Satisfactory
    Progress · 3 STARs issued", and Ratify… is gone.
  - **Agenda:** "Nothing is pending: ratifying the review issued what was staged as STARs, and the agenda names each
    one." above it (T212).
    - PAED-001, 010 and 012 read Decided, each with its STAR and the level it was decided at (T363): PAED-001 and 012
      "STAR #n. Level 5.", PAED-010 "STAR #n. Level 4, expires `D+20`.";
    - the other twelve, due and optional alike, read "Not decided at this sitting" with "To be decided at her final
      review." (E1).
  - **Standing:** "2 at or above · 1 below · 12 with no decision, of 15 EPAs". PAED-001 and 012 at `5` meet year 4's
    target of `5`, and PAED-010 at `4` is below it. The exit rule reads "2 of 15 EPAs at their exit level by STAR
    decision".
  - **What ratifying locks:** nothing on the review can now be staged, removed or recorded.
  - **The mail** (R3-C01), once the ratification is saved: molefe@kgk.wombat.local is emailed "Your annual progression
    review is ratified: 3 STARs issued", headed "Your review is ratified": "Thandi Zulu, the chair, ratified your 2026
    S2 annual progression review on `D`. Its outcome is Satisfactory Progress, and it issued 3 STARs:", then
    "PAED-001 — Providing paediatric emergency care to children: level 5", "PAED-010 — Leading and operating within a
    clinical team: level 4, expires `D+20`" and "PAED-012 — Communicating with and counselling patients, caregivers and
    healthcare teams: level 5", in EPA-code order; "Read the decision on your review’s page. Each STAR is on My
    authorisations."; Read your review, linking `/committee/my-reviews/1`. It holds no rationale (T101, D58).

Step 4.36 — Dr Mokoena revokes one of Dr Dlamini's STARs (act-4-annual-review.md:1097)
Role: SpecialityAdmin — Dr Refilwe Mokoena
Route: /admin/entrustment-decisions
Do: Open Entrustment decisions from the menu. Choose Revoke on Dr Dlamini's PAED-002 decision. Press Revoke the STAR
  once with the reason blank. Then give the reason "Staged on evidence about PAED-001, not PAED-002; to be decided
  again." and press Revoke the STAR.
Expect:
  - **The menu:** Entrustment decisions is lit on its page, with no trail: a list her menu offers (T358, R2-Menus m5;
    as Step A.7.7).
  - **The list:** the same five rows as Step 4.35, since all five registrars are in her speciality.
  - **The dialog** is titled "Revoke Anele Dlamini's PAED-002 STAR?". It names the EPA, level `3b` and issued `D`, and
    says "Revocation is immediate and cannot be undone." It says Anele Dlamini is sent an email saying the STAR was
    revoked and by whom, "unless Anele Dlamini's account is deactivated", and that the reason is not in the email
    (T367; nothing claims delivery, S6). The focus is in Revocation reason, and Revoke the STAR, beside Cancel, is
    enabled from the start (T260).
  - **Pressed blank:** "Give a reason for the revocation." under the box; the dialog stays open, with the focus in the
    box, and nothing is sent (F3).
  - **After revoking:** "Anele Dlamini's PAED-002 STAR is revoked." above the table, with the focus. The row reads
    Revoked, offers Download only, and carries the line "Revoked `D` at hh:mm SAST by Refilwe Mokoena: Staged on
    evidence about PAED-001, not PAED-002; to be decided again.", hh:mm the stored RevokedOn on the South African clock
    (S4, C22).
  - **Dr Dlamini is emailed** (R3-S02): dlamini@kgk.wombat.local gets "Your PAED-002 STAR was revoked", headed "A STAR
    was revoked": "Refilwe Mokoena revoked one of your STARs on `D`. It is no longer in force." and "My authorisations
    lists it under No longer in force, with the reason, and its certificate states it.", EPA "PAED-002 — Managing common
    paediatric presentations", Level 3b, and Open My authorisations (`/portfolio/authorisations`), without the reason
    (T367). The blank press mails nobody.

Step 4.43 — Dr Mahlangu lodges an appeal (act-4-annual-review.md:1349)
Role: Trainee — Dr Nomsa Mahlangu
Route: /committee/my-reviews → /committee/my-reviews/{ReviewId:int} → /committee/my-reviews
Do: View her ratified review and read it. Press Lodge appeal with the reason blank. Then give the reason "The single
  DOPS reflects the start of the year, and the Mini-CEX waited eight days on the assessor's side before it was rated. I
  ask for reconsideration.", press Lodge appeal, and lodge it in the dialog. Then go back to My committee reviews.
Expect:
  - **Before lodging:**
    - the decision reads "Inadequate Progress — Additional Training", with its rationale and "Present: Thandi Zulu
      (chair), Sarah Botha, John van Rensburg (external)";
    - the agenda shows all fifteen lines "Not decided at this sitting", each with "Not enough observed evidence yet
      this year." (T361, D53, E1);
    - the Appeal section offers the lodge block: What happens next, naming the appeal body ("Your appeal is heard by the
      panel's appeal body: today, Thandi Zulu (chair) and John van Rensburg (external).") and every reader of the
      reason; then Why you are appealing, with "Up to 4,000 characters." and a counter; and Lodge appeal.
  - **Pressed blank:** "Give your reason for appealing." under the field, which takes the focus; no dialog opens and
    nothing is sent.
  - **The dialog** is titled "Lodge your appeal?", against "the `<P>` annual progression review's decision, Inadequate
    Progress — Additional Training", with the focus on Keep editing. Keep editing would close it and return the focus
    to Lodge appeal, the reason kept (F6).
  - **After lodging:** "Appeal lodged." heads the Appeal section, with the focus. The state reads Under appeal. Her
    entry, "Your appeal", reads Open, "Lodged `D`" and "Heard by Thandi Zulu (chair) and John van Rensburg
    (external).", with her reason. The form is gone and the agenda stays in view.
  - **The list:** Dr Mahlangu's row reads Under appeal (T308).
  - **The mail** (R3-C03), once the appeal is saved: zulu@kgk.wombat.local, the first member the appeal body returns
    and its Chair, is emailed "Appeal lodged: Nomsa Mahlangu’s annual progression review", headed "An appeal waits for
    the appeal body": "Nomsa Mahlangu lodged an appeal on `D` against the decision of the 2026 S2 annual progression
    review, Inadequate Progress — Additional Training." and "You chair the appeal body of the Paed Annual Review Panel,
    with John van Rensburg (external). Read the appeal on the review’s page.", with Open the review, linking
    `/committee/reviews/4`. It carries no word of the reason (T403, Q17; T101). Nobody else is emailed; the blank
    press mails nobody.

Step 4.47 — Dr Zulu remits the decision (act-4-annual-review.md:1470)
Role: CommitteeMember (chair) — Dr Thandi Zulu
Route: /committee/reviews/{ReviewId:int}
Do: Keep Remitted, Satisfactory with Observations, and the rationale "The stalled Mini-CEX was the assessor's delay;
  progress is adequate, with observed assessments to follow." Write the Replacement conditions "Two observed Mini-CEX
  and one DOPS before the next review." Tick Sarah Botha as present, press Resolve appeal, and remit it in the dialog.
Expect:
  - **The dialog** is titled "Remit Nomsa Mahlangu's appeal?" and reads "Satisfactory with Observations replaces
    Inadequate Progress — Additional Training.", "Present: Thandi Zulu (chair), Sarah Botha" and "This closes the
    `<P>` review. Nothing reopens it, and no STAR changes.", with the focus on Go back (F6). Its confirm is Remit the
    appeal.
  - **Remitted:** "Appeal resolved." heads the Appeals section, with the focus. The state reads Closed (T250).
  - **Decision:** the replacement heads it, "Satisfactory with Observations" with "About the EPAs not decided: Not
    enough observed evidence yet this year." (carried from the first decision, T361, E5), "Conditions: Two observed
    Mini-CEX and one DOPS before the next review." (T307) and "Present: Thandi Zulu (chair), Sarah Botha". The first
    decision stays below it, marked "Replaced on appeal by the decision above.".
  - **Appeals:** the entry reads Remitted, "Lodged `D` · Resolved `D` by Thandi Zulu" and "Remitted: the appeal body
    replaced the decision. The replacement decision is above."; no form.
  - **No STAR changed:** the review issued none.
  - **The mail** (R3-C04): mahlangu@kgk.wombat.local is emailed "Your appeal is remitted: Satisfactory with
    Observations", headed "Your appeal is resolved": "Thandi Zulu resolved your appeal on `D`: Remitted. Satisfactory
    with Observations replaces Inadequate Progress — Additional Training, and it is final." and "Read the decision on
    your review’s page.", with Read your review, linking `/committee/my-reviews/4`. It holds neither the rationale nor
    the conditions (T101, D58).

Step 4.48 — Dr Mahlangu reads the outcome (act-4-annual-review.md:1512)
Role: Trainee — Dr Nomsa Mahlangu
Route: /committee/my-reviews → /committee/my-reviews/{ReviewId:int}
Do: Open My committee reviews and view the review.
Expect: The row reads State Closed and Decision Satisfactory with Observations, the outcome Step 4.47's mail named.
  The review's page reads Closed, and its
  Decisions holds both decisions, newest first (T308):
  - the replacement, "Satisfactory with Observations", with its rationale, "About the EPAs not decided: Not enough
    observed evidence yet this year.", "Conditions: Two observed Mini-CEX and one DOPS before the next review." and
    "Present: Thandi Zulu (chair), Sarah Botha";
  - the first, "Inadequate Progress — Additional Training", marked "Replaced on appeal by the decision above.", with
    its rationale and "Present: Thandi Zulu (chair), Sarah Botha, John van Rensburg (external)".
  The Appeal section holds "Your appeal", Remitted, "Lodged `D` · Resolved `D` by Thandi Zulu", "Remitted: the appeal
  body replaced the decision. The decision above is theirs, and it is final." and her reason, then "This review is
  closed and cannot be appealed again." No appeal form is offered. The agenda's fifteen lines still read "Not decided at
  this sitting" with "Not enough observed evidence yet this year.": the replacement carries the first decision's
  sentence (T361, E5).

Step 5.17 — Prof Mbatha marks Dr Molefe's programme complete on `D` (act-5-graduation.md:709)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/trainees/edit → /admin/trainees → /admin/users → /admin/users/{UserId}
Do: Set the last day to `D`, press Mark complete… and, in its dialog, Mark complete. Then open Trainees from the menu,
  and open Dr Molefe in Users. On her page, press Add a role…, read it and press Cancel.
Expect: The dialog, "Mark Lerato Molefe's programme complete?", opens on Cancel and reads "Record `D` as Lerato
  Molefe's graduation day? The profile is archived, the Trainee role is removed and a graduation email is sent to
  molefe@kgk.wombat.local.", "Encounters observed after that day will count towards nothing in this programme,
  including any already counted. Lerato Molefe keeps the record, read-only, and can still export the portfolio." (no
  count: nothing of hers is observed after `D`) and "The day cannot be changed afterwards, and this cannot be
  undone.", with Mark complete as its primary. Confirmed:
  - "**Trainee marked complete.** The Trainee role has been removed and a graduation email sent." stands at the top
    and takes the focus, with no count sentence, since nothing was taken back (M2).
  - The page keeps its h1, "Lerato Molefe's programme", and its header action; its subtitle reads "The record of a
    programme that has ended.". The summary has one Status row, the badge Completed and `D`, then Training year
    "Training year 4 when it ended" (T306), then Email; no "Name:" row and no "Trainee summary" heading (T6).
  - End this programme is gone. Profile details read as a list under "This programme has ended, so its record is
    archived and cannot be changed.": Curriculum Paediatric EPA Curriculum (11.1), Programme start date `J−3y`,
    Expected completion date `J+1y−1d`. There are no inputs, no Save profile and no Back to trainees (T305).
  - "The account" reads "Lerato Molefe holds no role now, and can still sign in to read the record, export the
    portfolio and download the STAR certificates.", with "Open Lerato Molefe's user page".
  - On Trainees she is no longer under Current trainees ("4 current"). "Completed and closed", "1 ended", under
    "Programmes that have ended, the latest end first. An ended record is read-only.", lists her row: Lerato Molefe;
    Paediatric EPA Curriculum (11.1) over Paediatrics; `J−3y` to `D` over "Training year 4 when it ended"; Completed
    `D`; and View, named "View Lerato Molefe's record", which opens her ended record (no Edit).
  - Her user page's Roles and scope says "**Lerato Molefe holds no role: they completed the programme on `D`.** They can
    still sign in to read their training record (My progress) and their data rights." (T376, S2, Q13; D54), and its Add
    a role… offers the six staff roles and no Trainee (T303). Under it, an outline "Admit to a programme…", named "Admit
    Lerato Molefe to a programme", links to Admit Lerato Molefe (D61, T374): she has no running programme now. On Users
    her Roles cell reads "No role" over "A completed or withdrawn registrar keeps an account and its records."
  - No credit is taken back, because nothing of hers is observed after `D` (T281; Step 5.27 shows a take-back).

Step 5.18 — Dr Molefe is emailed (act-5-graduation.md:767)
Role: System — the graduation email sent by Mark complete
Route: n/a
Do: Read the SMTP sink for the mail sent in Step 5.17.
Expect: There is one email to `molefe@kgk.wombat.local` with the subject "Congratulations on completing Paediatric EPA
  Curriculum" (R3-S01), sent through the account notices, so a deactivated account would get none (T403, Q13). It
  reads "Dear Lerato Molefe," and "Congratulations on completing your training programme, Paediatric EPA Curriculum, as
  of `D`.", then
  reads "Your record of the programme stays in Wombat, read-only. Sign in to read it on My progress, to export your
  portfolio, and to download the certificate of any STAR issued to you.", with "Open My progress" linking
  `/portfolio/progress` under the configured base URL (in the text part, "Open My progress:" with the link on its own
  line under it). It does not say that the committee has ratified the final entrustment decisions, which Mark complete
  never checks (Q12, Q13).

Step 5.24 — Dr du Plessis asks for a Mini-CEX on a shift after his post ended (act-5-graduation.md:943)
Role: Trainee — Dr Pieter du Plessis
Route: /activities/new → /activities/new?type=mini_cex_cpsa → /activities/{ActivityId:int}
Do: File a Mini-CEX (Paediatrics) on PAED-002 with:
  - encounter date `D−1`;
  - Dr Naidoo as the assessor;
  - a clinical setting, a presenting problem and a case complexity.
  Submit it.
Expect: The EPA list offers PAED-002, because its tool list includes the Mini-CEX. There is no late-filing warning.
  Submit to David Naidoo reads "Submitted. It is now Requested. It is in David Naidoo's Activity inbox.", and the
  activity is in Dr Naidoo's inbox. naidoo@kgk.wombat.local is emailed the request, "Pieter du Plessis asks you:
  Mini-CEX (Paediatrics) · PAED-002" (R3-A01's shape), linking the activity (`/activities/24` in the T400 replay's
  numbering; T320, D58).

Step 5.27 — Prof Mbatha records his withdrawal (act-5-graduation.md:1026)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/trainees → /admin/trainees/edit → /admin/trainees
Do: Open Dr du Plessis's profile from Current trainees (Edit Pieter du Plessis's profile) and set the last day in the
  programme to `D−2`. Press Deactivate… and, in its dialog, Deactivate. Then open Trainees from the menu.
Expect: The page, "Pieter du Plessis's programme", reads in End this programme "The last committee decision:
  Satisfactory with Observations, Annual progression review, ratified `D`." The dialog, "Deactivate Pieter
  du Plessis's profile?", opens on Cancel and reads "Deactivate Pieter du Plessis's profile, with `D−2` as their last
  day in the programme? The Trainee role is removed; they keep their own record, read-only.", "Encounters observed
  after that day will count towards nothing in this programme, including any already counted: 1 activity, observed
  `D−1`, will stop counting." (the forecast, M2) and "The day cannot be changed afterwards, and a deactivated profile
  cannot be made active again. This cannot be undone.", with Deactivate a filled danger button. After confirming:
  - "**Trainee profile deactivated.** The last day in the programme is recorded as `D−2`, and the Trainee role has
    been removed. 1 activity observed after that day no longer counts." stands at the top, focused (built from the
    command's count, T9);
  - the summary's Status reads the grey badge Inactive and "Left the programme: `D−2`", then his Email; the profile's
    details read-only, as on Step 5.17, with no Save profile and no End this programme (T305);
  - "The account" reads "Pieter du Plessis holds no role now, and can still sign in to read the record and export the
    portfolio." (no STAR clause: none was issued to him), with "Open Pieter du Plessis's user page";
  - on Trainees, "Current trainees" reads "3 current", and "Completed and closed", "2 ended", lists the latest end
    first: Lerato Molefe, Completed `D`; then Pieter du Plessis, Paediatric EPA Curriculum (11.1) over Paediatrics,
    `J−1y` to `D−2` over "Training year 2 when it ended", Withdrawn `D−2` (grey), and View named "View Pieter du
    Plessis's record";
  - in the same save, the credit from the `D−1` Mini-CEX is taken back (T281);
  - the Trainee role is taken away, as a completion takes it (T290), and he is not emailed.

Step A.1.3 — Mr Smit approves the export from KGK's queue (appendix-cross-cutting.md:113)
Role: Coordinator — Mr Pieter Smit
Route: /admin/data-rights → /admin/data-rights/{Id:guid}
Do: Open Data rights requests from the menu. Choose type Erasure and press Show. Then choose type Export and status
  Submitted, press Show, and review Dr Dlamini's request. Press Approve with no decision note. Then approve it with the
  note "Identity confirmed; export released to the data subject."
Expect: The queue holds only KGK's requests (T112): the subtitle "Requests from people at Kgosi Kgari Teaching Hospital
  about their personal data: decide each, and carry an approved correction through." (T387, R3-Q01).
  - The filter bar offers Type (All types, Access, Export, Rectification, Erasure) and Status (All statuses, Submitted,
    Approved, Completed, Rejected, Withdrawn) by their labels, never "UnderReview" or "Objection" (T324, Q8), and Show.
    A choice changes nothing until Show; Clear filters appears only once a filter is applied; there is no Apply filters
    in the header (T328).
  - Arriving: "Requests (1)", one row: Submitted in SAST, the Requester "Anele Dlamini" over dlamini@kgk.wombat.local
    (F1), Export, the badge Submitted, the request's id, and Review named "Review the Export request from Anele Dlamini,
    ‹its time›" (T239). No pager (one page).
  - Erasure, Show: "Requests (0)" takes the focus, then "No requests match" and "No Erasure request at Kgosi Kgari
    Teaching Hospital. Clear filters to see every request." (R3-Q02). Export and Submitted, Show: "Requests (1)" takes
    the focus, the caption ending ": Export, Submitted" (R3-Q03).
  - On the request's page Data rights requests stays lit, the trail reads Home › Data rights requests › the request's
    id, and the h1 and tab read "Export request from Anele Dlamini" under "Submitted ‹its time› · Kgosi Kgari Teaching
    Hospital" (Q12, R3-D01). One column of sections: Request (Requester, Email, User id, Request id, Type, Status
    Submitted, Reason), then Decide: "Approving makes the export ready at once: Anele Dlamini downloads it from My data
    rights, and it is built at that moment. You cannot download it yourself.", Decision note (required) with "Anele
    Dlamini reads this note with the decision on My data rights, and is emailed that it was decided. Who decided is not
    shown.", Reject and Approve.
  - Approve with no note is refused before anything is sent: "A decision note is required." under the note, which
    takes the focus (R3-D02).
  - With the note: "Request approved. Anele Dlamini is emailed, and can download the export from My data rights." heads
    a new Decision section and takes the focus, its first sentence bold (R3-D03). The request reads Completed at once,
    because an export is built when it is downloaded. Decision reads Approved; Decided by "Pieter Smit" over the
    decider's id (43ad0cb7-5ce6-46d7-8595-7117d130c7dc); Decided on and Completed on in SAST; the note. Decide is gone.
  - **The mail** (R3-R01), after the approval (T319, Q5): dlamini@kgk.wombat.local is emailed "Your Export request was
    approved", headed the same: "Your Export request was approved on `D`." and "Read the answer, and download your
    data, on My data rights.", with Open My data rights (`/account/data-rights`). It names neither the note nor the
    decider (T403, T18).

Step A.1.8 — Mr Smit reads the queue and rejects the correction (appendix-cross-cutting.md:279)
Role: Coordinator — Mr Pieter Smit
Route: /admin/data-rights → /admin/data-rights/{Id:guid} → /admin/data-rights/{Id:guid}
Do: Open Data rights requests from the menu, set both filters to All and press Show. Open Dr du Plessis's withdrawn
  request, then Dr Mahlangu's. Reject Dr Mahlangu's with the note "The whole January 2026 intake is admitted on 15
  January, the semester boundary (D42). Nothing to correct."
Expect: "Requests (3)" takes the focus, with no Clear filters (no filter is applied), and lists all three KGK requests,
  newest first, each name over its address and each with its status badge (T387, Q22; R3-Q04): Nomsa Mahlangu,
  Rectification, Submitted (blue); Pieter du Plessis, Access, Withdrawn (grey, badge-withdrawn); Anele Dlamini, Export,
  Completed (green).
  - The withdrawn request's page, "Access request from Pieter du Plessis", shows its Request section and in it "Pieter
    du Plessis withdrew this request before it was decided. There is nothing to decide."; no Decision, no Decide
    (R3-D04).
  - Dr Mahlangu's Decide reads "Approving opens the Correction section: record each correction as it is made, then
    complete the request. Nomsa Mahlangu is emailed at each step." Rejected: "Request rejected. Nomsa Mahlangu is
    emailed, and reads your note on My data rights." heads a new Decision section and takes the focus (R3-D05); the
    badge Rejected (red); Decision reads Rejected, Decided by Pieter Smit over the decider's id, Decided on in SAST, and
    the note. No Correction section and no Decide.
  - **The mail** (R3-R02), after the rejection: mahlangu@kgk.wombat.local is emailed "Your Rectification request was
    rejected": "Your Rectification request was rejected on `D`." and "Read the answer on My data rights.", with Open My
    data rights; no note, no decider.

Step A.1.8a — Dr Mahlangu has a misspelt last name corrected through a Rectification (appendix-cross-cutting.md:316)
Role: Trainee and Coordinator — Dr Nomsa Mahlangu and Mr Pieter Smit
Route: /account/profile → /account/profile/submit → /account/data-rights → /admin/data-rights → /admin/data-rights/{Id:guid} → /account/data-rights → /account/profile → /account/profile/submit → /admin/data-rights/{Id:guid} → /account/data-rights
Do: Dr Mahlangu opens My account from the name in the top bar, sets Last name to "Mahlngu" and presses Save name.
  Then, on My data rights, Dr Mahlangu submits a Rectification with the reason "My last name is recorded as Mahlngu. It
  is Mahlangu."
  - Mr Smit opens Data rights requests from the menu, reviews the new request and approves it with the note "Confirmed
    against the HPCSA register: the last name is Mahlangu.", reads the Correction section, and presses Complete request
    with nothing recorded.
  - Dr Mahlangu reloads My data rights and reads the row; then, on My account, sets Last name to "Mahlangu" and presses
    Save name.
  - Mr Smit reloads the request, chooses the record Account › Last name, types Value before "Mahlngu" and Value after
    "Mahlangu", and presses Record correction; then presses Complete request.
  - Dr Mahlangu reloads My data rights and reads both requests (A.1.9 reads them again).
Expect: The misspelling is saved: "Name saved." takes the focus and the top bar names "Nomsa Mahlngu" (as at A.4.1).
  The Rectification lists as Submitted, "Waiting for a decision.", above A.1.7's Rejected one. No mail.
  - The queue reads "Requests (4)". Both Rectification rows read "Nomsa Mahlngu" over mahlangu@kgk.wombat.local: a
    request names the person as the account reads now (T387, F1). Two of one type in one minute carry the second in
    their Review names (N4).
  - The request's h1 and tab read "Rectification request from Nomsa Mahlngu". Approved: "Request approved. Nomsa
    Mahlngu is emailed. Record each correction below, then complete the request." heads Decision and takes the focus;
    the badge Approved (amber); Decision names Pieter Smit (R3-C01). mahlangu@kgk.wombat.local is emailed "Your
    Rectification request was approved" (R3-R03): "Your Rectification request was approved on `D`." and "It is being
    corrected. You will be emailed again when it is complete; read the answer on My data rights."
  - The Correction section (R3-C02): "Record each change as it is made on the page that holds the data." and "No
    correction is recorded yet." Record (required) offers four described radios: Account › First name and Account ›
    Last name, each "Changed by Nomsa Mahlngu on My account. No staff page changes a name."; Trainee profile ›
    Programme start, "Changed on Nomsa Mahlngu's programme page, which an Institutional admin at Kgosi Kgari Teaching
    Hospital opens; you cannot."; and Other, "Name the record in the field under it." Then Value before and Value
    after (each required), Record correction, "Once every correction is made and recorded, complete the request. It
    then reads Completed here and on Nomsa Mahlngu's My data rights." and Complete request.
  - Complete request with nothing recorded is refused before anything is sent: "Record at least one correction before
    completing the request." above Complete request, which keeps the focus (T316, R3-C03). The request stays Approved.
  - Dr Mahlangu's row reads Approved (amber), "Approved on `D`: “Confirmed against the HPCSA register: the last name is
    Mahlangu.” Being corrected; it reads Completed once done.", with no Withdraw and no Download; the top bar still
    names "Nomsa Mahlngu" (R3-M08). The corrective save: "Name saved.", and the top bar names "Nomsa Mahlangu".
  - Reloaded, the request reads "Rectification request from Nomsa Mahlangu", and each line of Record names Nomsa
    Mahlangu. Recorded: "Correction recorded: Account › Last name." heads Correction and takes the focus; the table
    "Corrections recorded on this request" reads Account › Last name, Mahlngu, Mahlangu, "Pieter Smit · ‹its time›"; the
    form is cleared (R3-C05).
  - Completed: "Request completed. Nomsa Mahlangu is emailed, and reads it as Completed on My data rights." heads
    Correction and takes the focus; the badge Completed (green); Decision adds Completed on in SAST; the form and
    Complete request are gone, the table stays (R3-C06). mahlangu@kgk.wombat.local is emailed "Your Rectification
    request is complete" (R3-R04): "Your Rectification request was completed on `D`." and "Read what was corrected on My
    data rights."
  - Dr Mahlangu's row reads Completed (green), "Completed on `D`. Corrected: Account › Last name." (R3-M09).

Step A.1.12 — devadmin approves the erasure (appendix-cross-cutting.md:449)
Role: Administrator — devadmin
Route: /admin/data-rights → /admin/data-rights/{Id:guid} → /admin/data-rights
Do: Open Data rights requests, choose type Erasure and press Show, and review Dr Ndlovu's request. Type the note
  "Identity confirmed. Programme records are kept under a pseudonym." and press Approve and erase…; read the dialog
  and press Cancel. Press Approve and erase… again and confirm with Erase and approve. Then open Data rights requests
  from the trail.
Expect: The Administrator's queue holds every institution's requests: the subtitle "Requests from people at every
  institution about their personal data: …", an Institution column, and "Requests (5)" (KGK's are the only ones),
  newest first (T387, Q23; R3-Q05). Erasure, Show: "Requests (1)", Dr Ndlovu's row (R3-Q06).
  - The request reads "Erasure request from Sipho Ndlovu". Decide: "Approving erases Sipho Ndlovu's personal data at
    once and cannot be undone. You are asked to confirm, with what it ends and keeps."; the note's help "Kept with the
    request. Sipho Ndlovu will not read it: approving ends the account."; Reject, and Approve and erase…, an outline
    button (Q19; R3-D06).
  - Approve and erase… opens "Erase Sipho Ndlovu's personal data?" with the focus on Cancel (R3-D07): "This cannot be
    undone.", "Approving erases it now, in one step, and completes the request.", then "It ends:" the account and its
    sign-in ("Sipho Ndlovu can no longer sign in, and an open session ends within a minute."); "1 open committee
    review: Formative check-in #N, Paed Annual Review Panel, Scheduled. It is withdrawn, and nothing more is decided at
    it." (A.1.10's #N); "No MSF campaign: none about Sipho Ndlovu is open."; "The programme, Paediatric EPA Curriculum
    (11.2), which ends today as Withdrawn." Then "It keeps, under a pseudonym that names nobody: the ratified review
    #5, closed check-in #6, the activities, progress and audit entries, and this request." (Q3, F5). Cancel closes it,
    the focus back on Approve and erase…, and nothing has changed (R3-D08).
  - Erase and approve: "The personal data is erased. The request is approved and completed. 1 committee review was
    withdrawn and the programme ended today. The account is now deleted_user_0ae1d64b; its open session ends within a
    minute." heads Decision and takes the focus, its first sentence bold (S6; R3-D09). Any activity of his still in its
    workflow is withdrawn by its author's move (T276) and counted first: "1 activity in progress was withdrawn, 1
    committee review was withdrawn and …" (T413). The approval and the erasure are one transaction (T258).
  - The page now reads "Erasure request from deleted_user_0ae1d64b", with the standing notice "This person's personal
    data was erased on `D`, at this request. The request is kept as the record of it, under the pseudonym."; Requester
    deleted_user_0ae1d64b over "Erased `D`", no Email; the badge Completed; the Reason "Erased with the person's data on
    `D`." in place of the one Dr Ndlovu typed (review S1, the operator's decision of 2026-10-30), the decision note kept; Decided
    by Demo Administrator over the decider's id; Decided on and Completed on in SAST (F3, Q11).
  - **The mail** (R3-R05), after the approval, the erasure's confirmation with no link, to the address the account held
    before the erasure, ndlovu@kgk.wombat.local: "Your personal data has been erased from Wombat", headed "Your personal
    data has been erased": "Your Erasure request was approved on `D`, and your personal data has been erased from
    Wombat." and "Your account is closed, and you can no longer sign in. Your training records are kept under a name
    that identifies nobody.", then "You got this email because your Erasure request was carried out. Wombat sends
    nothing more about this account." (F4; T403, K16).
  - The queue's row reads deleted_user_0ae1d64b over "Erased `D`", Completed, with Review named "Review the Erasure
    request from deleted_user_0ae1d64b, ‹its time›" (N5, R3-Q07). The filter is not kept across pages, so all five rows
    show.

Step A.2.3 — Mr Smit opts out of digest emails (appendix-cross-cutting.md:643)
Role: Coordinator — Mr Pieter Smit
Route: /account/data-rights
Do: Open My data rights from the menu. Under Reminder emails, tick "Stop the regular reminder emails" and press Save.
Expect: The box is clear as the page opens. Its help names only mail that is sent (T403, P1; T320 item 4): "Stops
  three regular reminders: the weekly coordinator digest, the reminder of drafts left untouched for 14 days, and the
  reminder of requests that have waited more than 5 days for you to assess. Email about one particular thing is still
  sent: an invitation, an admission, a request that names you, a move on an activity of yours, a coordinator's
  reminder, a committee's ratification or an appeal, a STAR revoked, about to expire or expired, a feedback request or report, a
  data rights decision, and the end of your programme." Saved: "Reminder emails stopped." heads Reminder emails and takes the focus,
  and the box stays ticked (T387, Q24; R3-M11). Saving it again unchanged would say "Nothing changed: reminder emails
  are still stopped." (N3).

Step A.2.4 — devadmin runs the weekly digest, and Mr Smit is skipped (appendix-cross-cutting.md:668)
Role: Administrator — devadmin
Route: /admin/jobs
Do: Run weekly-coordinator-digest now, then read the application log and the SMTP sink.
Expect: "Ran weekly-coordinator-digest: Succeeded at ‹YYYY-MM-DD hh:mm› SAST." above the list, focused, once the run
  has ended (T400, R3-J04); the row's last run is now, and it reads Succeeded. The log holds
  "WeeklyCoordinatorDigestJob: digests sent n; coordinators skipped: …", with at least one counted as "opted out of
  digest emails", and ending " Sends failed 0." (T403, T274). No "Weekly digest: Kgosi Kgari Teaching Hospital, …" mail
  reaches smit@kgk.wombat.local.

Step A.2.6 — devadmin runs the digest again, and Mr Smit gets it (appendix-cross-cutting.md:699)
Role: Administrator — devadmin
Route: /admin/jobs
Do: Run weekly-coordinator-digest now, then read the log.
Expect: smit@kgk.wombat.local is emailed "Weekly digest: Kgosi Kgari Teaching Hospital, `D`" (R3-G01), headed "Your
  week at Kgosi Kgari Teaching Hospital", beginning "Hi Pieter,". It covers KGK only (T117). With nothing to list it
  says "As read on `D` at hh:mm SAST, nothing needs a Coordinator at Kgosi Kgari Teaching Hospital: no registrar has
  gone 30 days without filing, no MSF report waits to be released, and no committee review is scheduled from `D` to
  `D+7`." Otherwise it lists (R3-G02's shape):
  - under "Nothing filed in 30 days", any current KGK trainee who has filed nothing in the last 30 days by the real
    clock (T284): a draft is not a filing, and a registrar admitted less than 30 days ago is not listed (T358, E5);
    never Dr Molefe or Dr du Plessis, whose programmes have ended, or Dr Ndlovu, who has been erased;
  - under "MSF reports to review and release", any MSF campaign of Mr Smit's waiting on its review;
  - under "Committee reviews from `D` to `D+7`", any committee review scheduled in the coming week.
  Its footer reads "You get this digest on Mondays at 10:00 SAST because you are a Coordinator at Kgosi Kgari Teaching
  Hospital." and the opt-out sentence linking My data rights.

Step A.2.7 — Dr Mahlangu leaves a draft and a request waiting (appendix-cross-cutting.md:735)
Role: Trainee — Dr Nomsa Mahlangu
Route: /activities/new → /activities/new?type=mini_cex_cpsa → /activities/{ActivityId:int} → /activities/new →
  /activities/new?type=mini_cex_cpsa → /activities/{ActivityId:int} → /activities/mine
Do: File two Mini-CEX (Paediatrics) activities, each with every request field filled, an EPA the list offers, and Dr
  Khumalo as assessor. Then open My activities.
  - The first: the encounter on `D−3`, then Save draft.
  - The second: the encounter on `D−2`, then Submit to Fatima Khumalo.
Expect: The first reads "Draft saved. It has not been submitted. It is in nobody's inbox until you submit it." The
  second reads "Submitted. It is now Requested. It is in Fatima Khumalo's Activity inbox." My activities' Needs you
  lists the first and not the second. khumalo@kgk.wombat.local is emailed the second, "Nomsa Mahlangu asks you:
  Mini-CEX (Paediatrics) · ‹EPA›" (R3-A01's shape), linking it (T320, D58), where ‹EPA› is the code of the EPA chosen,
  which this step leaves to the replay (no title); the draft mails nobody.

Step A.2.8 — devadmin runs the two reminders against aged work (appendix-cross-cutting.md:766)
Role: Administrator — devadmin
Route: /admin/jobs
Do: Age the draft by 15 days and the request by 6 (see the Note). Then run activity-draft-nudge and
  assessor-pending-nudge now, and read the log.
Expect: mahlangu@kgk.wombat.local is emailed "1 draft waits for you to submit or cancel it" (R3-N04), headed "Drafts
  waiting for you", beginning "Hi Nomsa,": "This draft has not changed for 14 days or more:", the item "Mini-CEX
  (Paediatrics) · ‹EPA› · `D−3`" linked to the draft, "draft for 15 days", then "Submit it, or cancel it if you no
  longer need it." and Open My activities (K11: cancel, never discard). khumalo@kgk.wombat.local is emailed "1 request
  waits for you: Mini-CEX (Paediatrics) from Nomsa Mahlangu" (R3-N01), beginning "Hi Fatima,": "This request names
  you and has waited more than 5 days:", the item "Mini-CEX (Paediatrics) · ‹EPA› · `D−2`" linked to it, "from Nomsa
  Mahlangu, waiting 6 days", and Open your Activity inbox. patel@kgk.wombat.local is emailed the same shape, "1
  request waits for you: Portfolio and Logbook Review (Paediatrics) from Pieter du Plessis", beginning "Hi Mohammed,",
  the item "Portfolio and Logbook Review (Paediatrics) · PAED-015 · ‹its date›" linked to it, "from Pieter du Plessis,
  waiting ‹n› days": Dr du Plessis's request still waits (Step A.5.10), so it is due. Each carries the opt-out
  sentence linking My data rights. ‹EPA› is the code of Step A.2.7's chosen EPA, which neither step fixes; the
  subjects name none. Each job logs one line counting whom it reminded and whom it skipped, and why (T151, T240),
  ending " Sends failed 0." (T274); assessor-pending-nudge's counts "assessors nudged 2 (activities 2)". Opened after
  the ageing, each aged activity's history agrees with its mail: every row of the draft's history is dated 15 days
  back, and every row of the request's 6 days back, as is its status card's "asked you on …" (T409).

Step A.2.9 — devadmin runs the other five jobs (appendix-cross-cutting.md:818)
Role: Administrator — devadmin
Route: /admin/jobs
Do: Run each of the remaining jobs now, one at a time, and read each one's log line.
Expect: Each run reads Succeeded, and each job logs one line:
  - entrustment-decision-expiry: how many decisions it expired and how many expiring within 30 days it reminded, then
    " Trainees skipped n. Sends failed n." (T403, T274). A notice is "Your PAED-0nn STAR expires on ‹day›" (R3-S03,
    S04): one notice per run, the highest stage passed and not yet sent, at 30 days and at 7 days before; and once,
    when it expires, "Your PAED-0nn STAR has expired" (R3-S05). None goes to a locked account (T403, Q20, Q10;
    T389).
  - msf-campaign-auto-close: "no expired campaigns found.", since Act 3's campaign was closed and released.
  - msf-invitation-expiry-reminder: "no respondent is due a reminder."
  - audit-log-retention: "complete. Total archived: 0.", since nothing is two years old.
  - scheduled-job-run-retention: "no old runs or mail outcomes to delete."

Step A.4.4 — Dr du Plessis has forgotten his password (appendix-cross-cutting.md:1042)
Role: Anonymous — Dr Pieter du Plessis
Route: /account/login → /account/forgot-password → /account/reset-password/start → /account/reset-password → /account/login
Do: Follow "Forgotten your password?" from the sign-in page. Type his address and press Send reset link. Open the
  "Reset your Wombat password" mail in the mail sink and follow its "Choose a new password" link. Type a password of 10
  characters in both fields and press Set password, then one that meets every rule. Record the second in
  `pwd_DO_NOT_COMMIT.txt` (WB_PW_DUPLESSIS_EMAILSET). Then type the address of nobody in the cast on the forgotten-password
  page and press Send reset link.
Expect: "Reset your password" (h1 and tab): "Enter the email you sign in with. If it has a Wombat password, we will
  email it a link to choose a new one.", Email (focused), Send reset link, and Back to sign in. Sent, the page reads
  "Check your email": "If an account with a Wombat password uses ‹his address›, it will receive a link in the next few
  minutes. The link works once, for 60 minutes." and, bold in the same notice, "No email within a few minutes? Check the
  address, or ask your Wombat administrator to set a new password for you."; the address bar holds only /account/forgot-password, and a reload shows the form.
  - **The mail** (flow 19's `PasswordResetEmail`): to his own address, subject "Reset your Wombat password", "The link
    works for 60 minutes, once.", its button "Choose a new password".
  - **The link** goes to /account/reset-password with no query (the code leaves the address bar by a 303, T315):
    "Choose a new password", "This link sets the password of the Wombat account d•••@kgk.wombat.local.", New password
    with the six rules under it, Confirm new password and Set password.
  - **The 10-character password** comes back in the card above Set password: "**Your password was not reset.** The new
    password needs:" and the rules it breaks; New password is marked "The new password does not meet the rules
    below." Both fields are empty.
  - **The second** lands on the sign-in page with the notice "Your password was reset. Sign in with your new password."
    (information, not an error). Opening the mail's link again shows "Reset link expired": "This link has expired or has
    already been used.", with Ask for a new link.
  - **The unknown address** gets the same "Check your email" page, word for word but the address, after as long, and
    the sink receives nothing.
  - The audit log holds RequestPasswordResetCommand twice (the first naming Pieter du Plessis, the second nobody) and
    ResetPasswordWithLinkCommand once false and once true, each naming him: never his address, the link's code or a
    password.

Step A.5.15 — A reminder Wombat cannot send (appendix-cross-cutting.md:1385)
Role: Coordinator and Administrator — Mr Pieter Smit and devadmin
Route: /programme/waiting → /admin/users/{UserId} → /programme/waiting → /admin/users/{UserId} → /programme/waiting
Do: On a scratch database (the Note), Mr Smit opens Waiting for assessors and leaves it open. devadmin locks Dr Khumalo
  out on Dr Khumalo's account page (Lock out…, then Lock out Fatima Khumalo in its dialog). Mr Smit, on the list as
  read before the lock, chooses Send a reminder on Dr du Plessis's CBD, then Send the reminder.
  devadmin then reactivates Dr Khumalo (Reactivate user), and Dr Patel's email address is cleared (the Note). Mr Smit,
  on the list as read before, chooses Send a reminder on the portfolio review, then Send the reminder.
Expect: The first answer stands above the table and takes the focus: "Not sent. Fatima Khumalo's account is deactivated,
  so Wombat sends Fatima Khumalo no email. The request still waits." The list is read again, and both of Dr Khumalo's
  rows read "No reminder: Fatima Khumalo's account is deactivated." where the button was (E3).
  The second, in the same place and with the focus: "Not sent. Mohammed Patel has no email address in Wombat. Ask your
  institutional admin to add one.", and the portfolio review's row then reads "No reminder: Mohammed Patel has no email
  address in Wombat.".
  Neither request moves: each keeps its state and its wait, and no "Reminded …" line is recorded. The log gains no
  reminder mail. A reminder is never refused because an assessor opted out of digest emails (E1).

Step A.7.2 — Dr Patel completes it on his phone (appendix-cross-cutting.md:1778)
Role: Assessor — Dr Mohammed Patel
Route: /activities/inbox → /activities/{ActivityId:int}
Do: At 390 px, open Dr Dlamini's Mini-CEX from Activity inbox. Rate the supervision at `3b`, write the three
  feedback fields, and complete it.
Expect: Home's "Waiting for you" is badged "2 waiting, 1 overdue". The inbox's rows stack, nothing scrolling sideways:
  the review first, then "Mini-CEX (Paediatrics) · PAED-002 · `D−20`", from Anele Dlamini, each row its own link named
  for it, with no Open button (T350). On the activity, Dr Dlamini's request is read-only to Dr Patel and folded: "Request", "Filled in
  by Anele Dlamini, `D`" and Show, reading Hide while open. Entrustment comes first, the rung picker's six radios
  abreast, then the three feedback fields, all fitting the width. Complete, Discard changes and Decline stack, each 44
  px tall, reachable without scrolling sideways, and About sits under them. The history folds into "All N moves", the
  same moves as stacked blocks (A7). Once completed, the result reads "Completed. 1 more waits for you.", with the
  review's row, Open the next and Back to Activity inbox; the completed page folds nothing, and it is read-only to both
  of them. dlamini@kgk.wombat.local is emailed "Your Mini-CEX (Paediatrics) · PAED-002 moved to Completed" (R3-A02's
  shape), "Mohammed Patel chose Complete on …", linking the activity (T320, D58).
```
