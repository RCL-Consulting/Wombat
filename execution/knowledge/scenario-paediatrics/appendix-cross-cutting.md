# Appendix — cross-cutting

**The 2026-12-03 full replay played every step of this appendix**, in order, after acts 1 to 6 on the same day
(D = 2026-12-03, `wombat_scenario_r1203`, the SMTP sink); A.5.15, A.5.15a and A.5.15b on scratch copies, as their
Notes say. Every Actual below is that replay's.

**Actuals before T361.** An Actual dated before the T361 replay describes the review page with deferral, which D53
removed; the Expects are the page as built.

**Scenario date.** None of its own. The appendix is played on the replay day `D`, after Act 6, and every check in it
reads the real clock (README § The clock). In the story it is early 2027: Dr Molefe has graduated, Dr du Plessis has
left the programme, and the other three registrars are still in it.

**Who acts.** devadmin (the Administrator); Prof Mbatha (InstitutionalAdmin); Mr Smit (Coordinator); Dr Mokoena
(SpecialityAdmin); Dr Sithole (SubSpecialityAdmin); Dr Kruger (CollegeAdmin); Dr Zulu and Dr Botha (CommitteeMember and
Assessor); Dr Patel and Dr Khumalo (Assessor); Dr Dlamini, Dr Mahlangu and Dr Ndlovu (Trainee); Dr Molefe and Dr du
Plessis (former trainees); and anonymous visitors.

**Why.** Some of Wombat belongs to no act: a person's rights over their own data, the jobs that run on their own, the
institutional sign-in, each person's own account, the pages a wrong address or a wrong role lands on, the platform's own
pages, and whether all of it works on a phone, from a keyboard and through a screen reader. This appendix plays them.

**Starting state.** Everything Act 6 left (`recovery/scenario-post-act6.dump`):
- KGK and its cast, each with the roles the README gives, and no review left open (Act 4, Act 5).
- Dr Molefe is a former trainee: no role, and a trainee record (Act 5).
- Dr du Plessis left the programme in Act 5: his profile ended on that act's `D−2`, and he holds no role (T290).
- Dr Dlamini, Dr Mahlangu and Dr Ndlovu are current trainees, Dr Ndlovu on curriculum 11.2 since Act 6, each with the
  activities of Act 3 and the reviews Act 4 ratified.
- Dr Molefe's MSF campaign was released in Act 3, and her portfolio PDF exported and verified in Act 5.
- No data-rights request, no SSO provider and no SSO group mapping exists yet. All eight scheduled jobs are enabled.
  Only the scheduler has run them, but for Act 3's one run of `assessor-pending-nudge` by hand (Step 3.32).

The replay host needs:
- `Wombat__PseudonymSalt` set, for A.1's erasure;
- `Email:SmtpHost` empty, so each mail's body is written to the application log. `appsettings.Development.json` names
  `localhost`, so start the app with `--Email:SmtpHost=` (an empty environment variable does not survive on Windows);
- `Sso__Providers` empty.

Note the time the appendix starts, as `<appendix start>`, for the outcome state's SQL.

The replay itself needs a second browser (or a private window) for the steps where a session ends elsewhere, a screen
reader (NVDA, or Windows Narrator), and a browser's device mode at 390 × 844 px.

**Goal.** Every page and endpoint listed here is played, including each refusal and each empty state a person meets on
the way. The appendix ends with:
- one account erased;
- five data-rights requests, each in its final state;
- two passwords changed, both recorded in `pwd_DO_NOT_COMMIT.txt`;
- the few other changes the outcome state lists, and everything else as the appendix found it.

**Order.** The erasure (A.1.12) is destructive, and nothing after it needs Dr Ndlovu. A.6 locks Dr Patel out and
reactivates him before A.7 needs him.

## A.1 — Data rights

### Step A.1.1 — Dr Dlamini reads My data rights
Role: Trainee — Dr Anele Dlamini
Route: / → /account/data-rights
Do: Open My data rights, under the rule at the foot of the menu, and read the page. Save nothing (T387, Q28).
Expect: The menu item is lit and the tab reads "My data rights · Wombat"; under the h1 the subtitle "Ask for a copy of
  your data, a correction or erasure, and read the answers. Stop the regular reminder emails." The page is one column
  of three sections, in this order (T387, Q4, R3-M01):
  - Your requests: "No requests yet." over "You have not asked for your data, a correction or erasure. Make a request
    below."
  - Make a request: "Under data protection law you may ask for a copy of your personal data, its correction, or its
    erasure. Staff at Kgosi Kgari Teaching Hospital decide it; the answer shows under Your requests." Then Request type
    (marked required) as four described radios, none chosen: Access, Export, Rectification and Erasure, each with its
    sentence (Q20); Reason (required) with "0 of 4,000 characters" under it; "What happens next: staff at Kgosi Kgari
    Teaching Hospital read it and approve or reject it with a note, and you are emailed when it is decided. While it
    waits you can withdraw it under Your requests."; Submit request.
  - Reminder emails: its intro ("… You can stop its regular reminders."), one checkbox, "Stop the regular reminder
    emails", clear, and Save. Its help names only mail that is sent (T240; T403, P1): "Stops three regular reminders:
    the weekly coordinator digest, the reminder of drafts left untouched for 14 days, and the reminder of requests that
    have waited more than 5 days for you to assess. Email about one particular thing is still sent: an invitation, an
    admission, a request that names you, a move on an activity of yours, a coordinator's reminder, a committee's
    ratification or an appeal, a STAR revoked, about to expire or expired, a feedback request or report, a data rights
    decision, and the end of your programme."
  There is no optional-processing box (T318, Q6).
Actual (2026-12-03, full replay, wombat_scenario_r1203): D = 2026-12-03 (SAST; the appendix started 18:02:54, the app's
  start). The menu reads "Acting as Trainee": Home, Log an activity, My activities, MSF reports, My committee reviews,
  Export portfolio, My progress, My data rights. Opened, it is lit, tab "My data rights · Wombat", the subtitle as
  quoted. Three h2 sections in order: Your requests ("No requests yet." over "You have not asked for your data, a
  correction or erasure. Make a request below."); Make a request (the intro naming Kgosi Kgari Teaching Hospital;
  Request type * as four radios, none chosen, each with its sentence: Access, Export, Rectification, Erasure; Reason *
  with "0 of 4,000 characters"; "What happens next: ..."; Submit request); Reminder emails ("... You can stop its
  regular reminders.", one checkbox, clear, Save), its help word for word the Expect's. No optional-processing box.
  Nothing saved; 1280 in 1280. Captured A.1.1-0-my-data-rights-empty.png.
Gap: none

### Step A.1.2 — Dr Dlamini requests an export of her data
Role: Trainee — Dr Anele Dlamini
Route: /account/data-rights
Do: Choose the request type Export and press Submit request with no reason. Then type the reason "A copy of my
  training record for my own files." and press Submit request again.
Expect: With no reason the request is refused before anything is sent: "Please provide a reason for your request."
  under Reason, which is marked invalid and takes the focus, with Export still chosen (T387, R3-M02). No row is written.
  The second press: "Request submitted. You will be notified when it is reviewed." heads Your requests and takes the
  focus, and the form is cleared (R3-M03). Your requests lists it, its caption "Your data rights requests, newest
  first": Submitted at the minute it was sent, in SAST (2026-10-28 00:01 SAST on the T379 replay, never UTC: T325),
  Export, the badge Submitted, the answer "Waiting for a decision.", and Withdraw named "Withdraw the Export request
  made ‹that time›" (T239). No Download. The submission sends no mail; the decision will (A.1.3).
Actual (2026-12-03, full replay, wombat_scenario_r1203): Export with no reason: "Please provide a reason for your
  request." under Reason, which is aria-invalid and holds the focus, Export still chosen; Your requests still "No
  requests yet.". With the reason ("46 of 4,000 characters"): "Request submitted. You will be notified when it is
  reviewed." heads Your requests and took the focus (div.action-result); the form cleared. Your requests (caption "Your
  data rights requests, newest first"): "2026-12-03 18:03 SAST | Export | Submitted | Waiting for a decision." with
  Withdraw named "Withdraw the Export request made 2026-12-03 18:03 SAST"; no Download. No mail (the sink stayed at
  87). Captured A.1.2-1 and A.1.2-2.
Gap: none

### Step A.1.3 — Mr Smit approves the export from KGK's queue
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
Note: A Coordinator decides only their own institution's requests (T112), and never their own (F9, Q21).
Actual (2026-12-03, full replay, wombat_scenario_r1203): Smit: Data rights requests from the menu, lit; the subtitle as
  quoted. Type (All types, Access, Export, Rectification, Erasure) and Status (All statuses, Submitted, Approved,
  Completed, Rejected, Withdrawn) by label, then Show; no Clear filters at the defaults, no Apply filters; choosing
  Erasure alone left "Requests (1)". Arriving "Requests (1)": "2026-12-03 18:03 SAST | Anele Dlamini over
  dlamini@kgk.wombat.local | Export | Submitted | 01a23ca5-7c2e-7553-9319-6ae9ba4d992b", Review named "Review the
  Export request from Anele Dlamini, 2026-12-03 18:03 SAST"; no pager. Erasure, Show: the focus on "Requests (0)",
  Clear filters appears, "No requests match" / "No Erasure request at Kgosi Kgari Teaching Hospital. Clear filters to
  see every request." Export + Submitted, Show: "Requests (1)" took the focus, caption "... newest first: Export,
  Submitted". The request: tab and h1 "Export request from Anele Dlamini" under "Submitted 2026-12-03 18:03 SAST ·
  Kgosi Kgari Teaching Hospital", lit, trail Home › Data rights requests › the id; Request and Decide as the Expect
  words them. Approve with no note: "A decision note is required.", aria-invalid, focused. With the note: "Request
  approved. Anele Dlamini is emailed, and can download the export from My data rights." heads a new Decision section
  and took the focus; Status Completed; Decision Approved, Decided by "Pieter Smit" over
  962a36ac-a4f3-4d30-ae8e-654cc06aafb1, Decided on and Completed on 2026-12-03 18:03 SAST, the note; Decide gone. Mail
  88 (18:03:41) → dlamini@kgk.wombat.local, "Your Export request was approved", h1 the same: "Your Export request was
  approved on 2026-12-03." / "Read the answer, and download your data, on My data rights." / Open My data rights
  (/account/data-rights); From Wombat <noreply@wombat.local>, no Reply-To, img 0, links agree; no note, no decider. Its
  link, opened as Dr Dlamini, lands on My data rights.
Gap: none (the decider's id differs from the Expect's on this database)

### Step A.1.4 — Mr Smit cannot download what he approved
Role: Coordinator — Mr Pieter Smit
Route: /account/data-rights/download/{id:guid}
Do: Open the download address of the request he has just approved. Its id is in the detail page's address.
Expect: Page not found, with status 404. Nothing on the page says that the request exists. The reviewer approves; only
  the data subject, or a global Administrator, collects the bundle (T112).
Actual (2026-12-03, full replay, wombat_scenario_r1203): /account/data-rights/download/01a23ca5-... as Smit: 404 at the
  typed address, tab "Page not found · Wombat", "There is no page at this address.", "Check the address, or start again
  from Home." and Go to Home; nothing names the request.
Gap: none

### Step A.1.5 — Dr Dlamini downloads the export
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
Note: Since T277 the audit section is complete: every entry, the archive's too, where it once stopped at the newest
  500 without saying so. Each time is named by the move it records (csS7); the T403 replay's request was made at 08:43.
  The Actual below is the T403 replay's, before flow 20 (T405): its zip's name was on UTC, its JSON version 2, and it
  verified nothing. The Actual below predates T277; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): My data rights: "2026-12-03 18:03 SAST | Export | Completed"
  (badge-completed) with "Approved on 2026-12-03: “Identity confirmed; export released to the data subject.”", no
  decider, Download (a link) named "Download the export of the Export request made 2026-12-03 18:03 SAST"; no Withdraw.
  Download at 18:03:55 saved data-export-20261203-180354.zip (SAST; 150,295 bytes): data-export.json, schemaVersion 4
  (profile, 5 activities, 1 committee review, 0 MSF campaigns, 3 progress rows, 26 audit entries each with archived
  false, 1 file: star-certificate-PAED-002-5-69d68ad9.pdf, kind StarCertificate, 4.37's), valid against
  data-export.schema.json; and portfolio-summary.pdf (8 pages, SHA-256 b027ca4a34f0; /Lang en-ZA, title "Anele Dlamini
  · Portfolio · data export · Kgosi Kgari Teaching Hospital"; Source Sans 3, Source Code Pro and Fraunces, embedded; no
  GUID). Page 1: "PORTFOLIO · DATA EXPORT", Anele Dlamini, "On 3 December 2026, Anele Dlamini is in training year 3 of
  the programme, which started on 15 January 2024.", "Part of Anele Dlamini’s data export: the Export request made
  2026-12-03 18:03 SAST. It is the data-export summary of the whole record, with no period, beside data-export.json in
  the same download.", "Record as on 2026-12-03", "Every activity on record". Contents "4 Activities · 5, in 3
  instruments" p5 and "6 Audit trail · 15 moves on the 5 activities, and who made each" p8; act 6's #26 is in it,
  A.7.1's Mini-CEX (#29) is not. Verify, signed out in a fresh context: "Data-export summary verified. Wombat generated
  this PDF: its content is byte for byte a data-export summary Wombat recorded." (first sentence bold) took the focus,
  then Request 01a23ca5-..., Data subject 05eaa831-21f4-48e8-9379-99f6d4e65efd, Downloaded 2026-12-03 18:03 SAST, File
  "portfolio-summary.pdf, in data-export-20261203-180354.zip", and the user-ids sentence; no name. No mail on download
  (88 stays the last). Captured A.1.5-1 and A.1.5-2.
Gap: none

### Step A.1.6 — Dr du Plessis asks for access, then withdraws the request
Role: Former trainee (no role; a trainee record) — Dr Pieter du Plessis
Route: /account/data-rights
Do: Submit an Access request with the reason "Everything held about me." Then withdraw it from "Your requests".
Expect: Dr du Plessis signs in to Home with no role: the menu reads Home, My progress, My committee reviews, Export
  portfolio and My data rights (T403, B1), and Home is the former trainee's card as at Step 5.28, "Your programme ended on `D−2`." with the record's four
  rows, STARs plain text (T379, R3-H02). Submitted: "Request submitted. You will be notified when it is reviewed." heads
  Your requests and takes the focus; the row reads its time in SAST, Access, Submitted, "Waiting for a decision.", with
  Withdraw named "Withdraw the Access request made ‹its time›" (T387, R3-M05). Withdraw acts at once, with no dialog
  (Q14): "Request withdrawn." heads Your requests and takes the focus, and the row reads Withdrawn (the grey
  badge-withdrawn), "You withdrew it before a decision.", and offers nothing (R3-M06).
Actual (2026-12-03, full replay, wombat_scenario_r1203): He signs in to Home with no role: the menu reads Home, My
  progress, My committee reviews, Export portfolio, My data rights. Home: "Your training record", "Your programme ended
  on 2026-12-01." (D−2), "Your record is kept, read-only: no target applies to you any more.", then My progress, STARs
  as plain text ("No STAR was issued to you, so there is no certificate to download."), My activities, Export
  portfolio. Access, "Everything held about me.": "Request submitted. ..." took the focus; the row "2026-12-03 18:04
  SAST | Access | Submitted | Waiting for a decision." with "Withdraw the Access request made 2026-12-03 18:04 SAST".
  Withdraw acted at once, no dialog: "Request withdrawn." heads Your requests and took the focus; the row reads
  Withdrawn (badge-withdrawn), "You withdrew it before a decision.", its actions cell empty. No mail. Captured A.1.6-0
  to -2.
Gap: none

### Step A.1.7 — Dr Mahlangu asks for a correction
Role: Trainee — Dr Nomsa Mahlangu
Route: /account/data-rights
Do: Submit a Rectification request with the reason "My programme start is recorded as 15 January 2026; I started work
  on 19 January."
Expect: "Request submitted. You will be notified when it is reviewed." takes the focus, and the request lists as
  Submitted, its time in SAST, "Waiting for a decision.", with Withdraw named "Withdraw the Rectification request made
  ‹its time›" (T387, R3-M07).
Actual (2026-12-03, full replay, wombat_scenario_r1203): Mahlangu, Rectification with the reason: "Request submitted.
  You will be notified when it is reviewed." took the focus; the row "2026-12-03 18:04 SAST | Rectification | Submitted
  | Waiting for a decision." with "Withdraw the Rectification request made 2026-12-03 18:04 SAST". No mail.
Gap: none

### Step A.1.8 — Mr Smit reads the queue and rejects the correction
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
Note: A.1.8a carries an approved rectification through, which no page could before T387 (T112 § Still open).
Actual (2026-12-03, full replay, wombat_scenario_r1203): Smit, both filters at All, Show: "Requests (3)" took the
  focus; no Clear filters; newest first, each name over its address: Nomsa Mahlangu, Rectification, Submitted
  (badge-submitted); Pieter du Plessis, Access, Withdrawn (badge-withdrawn); Anele Dlamini, Export, Completed
  (badge-completed). "Access request from Pieter du Plessis": its Request section ends "Pieter du Plessis withdrew this
  request before it was decided. There is nothing to decide."; no Decision, no Decide, no button. Mahlangu's Decide:
  "Approving opens the Correction section: ... Nomsa Mahlangu is emailed at each step." Rejected with the note:
  "Request rejected. Nomsa Mahlangu is emailed, and reads your note on My data rights." (first sentence bold) heads a
  new Decision section and took the focus; badge-declined "Rejected"; Decision Rejected, Decided by Pieter Smit over
  his id, Decided on 2026-12-03 18:04 SAST, the note; no Correction, no Decide. Mail 89 (18:04:30) →
  mahlangu@kgk.wombat.local, "Your Rectification request was rejected": "Your Rectification request was rejected on
  2026-12-03." / "Read the answer on My data rights." / Open My data rights; no note, no decider; From, no Reply-To,
  img 0, links agree.
Gap: none

### Step A.1.8a — Dr Mahlangu has a misspelt last name corrected through a Rectification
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
Note: New in T387 (round 3's T1; F2, Q25, Q26). No staff page changes a name: the record says what was corrected and
  by whom, and the correction itself is the person's own save. The ids, the minutes and the request's time are the
  next replay's to pin (T6).
Actual (2026-12-03, full replay, wombat_scenario_r1203): Mahlangu, from "Nomsa Mahlangu" in the top bar: Last name
  "Mahlngu", Save name: "Name saved." took the focus, the top bar "Nomsa Mahlngu". Her second Rectification lists
  Submitted, "Waiting for a decision.", above A.1.7's Rejected one; no mail. Smit: "Requests (4)"; both Rectification
  rows read "Nomsa Mahlngu" over mahlangu@kgk.wombat.local, in the same minute, so N4 holds: their Review names carry
  seconds ("..., 2026-12-03 18:04:41 SAST" and "18:04:23 SAST"). h1 and tab "Rectification request from Nomsa Mahlngu".
  Approved: "Request approved. Nomsa Mahlngu is emailed. Record each correction below, then complete the request."
  heads Decision and took the focus; badge-accepted "Approved"; Decided by Pieter Smit. Mail 90 (18:04:45) → mahlangu@,
  "Your Rectification request was approved": "... was approved on 2026-12-03." / "It is being corrected. You will be
  emailed again when it is complete; read the answer on My data rights.". Correction: "Record each change as it is made
  on the page that holds the data." / "No correction is recorded yet."; Record * as the four described radios worded as
  quoted (naming Nomsa Mahlngu), Value before *, Value after *, Record correction, the completion sentence and Complete
  request. Complete request with nothing recorded: "Record at least one correction before completing the request.", the
  focus kept on Complete request, still Approved. Mahlangu's row: Approved (badge-accepted), "Approved on 2026-12-03:
  “Confirmed against the HPCSA register: the last name is Mahlangu.” Being corrected; it reads Completed once done.",
  no Withdraw, no Download; top bar "Nomsa Mahlngu". Corrective save "Name saved.", top bar "Nomsa Mahlangu". Smit
  reloaded: "Rectification request from Nomsa Mahlangu", each Record line names Nomsa Mahlangu. Recorded: "Correction
  recorded: Account › Last name." took the focus; "Corrections recorded on this request": Account › Last name, Mahlngu,
  Mahlangu, "Pieter Smit · 2026-12-03 18:04 SAST"; the form cleared. Completed: "Request completed. Nomsa Mahlangu is
  emailed, and reads it as Completed on My data rights." took the focus; badge-completed; Decision adds Completed on
  2026-12-03 18:04 SAST; the form and Complete request gone, the table kept. Mail 91 (18:04:54) → mahlangu@, "Your
  Rectification request is complete": "... was completed on 2026-12-03." / "Read what was corrected on My data
  rights.". Mahlangu's row: Completed, "Completed on 2026-12-03. Corrected: Account › Last name." Captured A.1.8a-1 to
  -8.
Gap: none

### Step A.1.9 — Dr Mahlangu reads the decision
Role: Trainee — Dr Nomsa Mahlangu
Route: /account/data-rights
Do: Reload My data rights and read both requests.
Expect: Your requests lists both Rectifications, newest first, and neither offers anything: no Withdraw, no Download
  (T387, R3-M09).
  - A.1.8a's reads Completed, "Completed on `D`. Corrected: Account › Last name."
  - A.1.7's reads Rejected, "Rejected on `D`: “The whole January 2026 intake is admitted on 15 January, the semester
    boundary (D42). Nothing to correct.”"
  - Each answer gives the decision, its day and its note, and never who decided (Q5). An email told Nomsa Mahlangu of
    each decision: the rejection at A.1.8, the approval and the completion at A.1.8a.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Reloaded, both Rectifications newest first, neither with an
  action: "2026-12-03 18:04 SAST | Rectification | Completed (badge-completed) | Completed on 2026-12-03. Corrected:
  Account › Last name." and "2026-12-03 18:04 SAST | Rectification | Rejected (badge-declined) | Rejected on
  2026-12-03: “The whole January 2026 intake ... Nothing to correct.”"; no decider named. Her three mails are 89, 90
  and 91. Captured A.1.9-1.
Gap: none

### Step A.1.10 — Mr Smit schedules a formative check-in for Dr Ndlovu
Role: Coordinator — Mr Pieter Smit
Route: /committee/reviews → /committee/reviews/new → /committee/reviews/{ReviewId:int} → /committee/decisions-due
Do: Press Schedule a review and schedule a review of Dr Ndlovu before the Paed Annual Review Panel for the period
  holding `D`, Scheduled on `D`, with Review type Formative check-in. Note the review's id from its address. Then open Decisions
  due, set Trainee to Dr Ndlovu and press Show.
Expect: The review opens as at Step 4.49: the subtitle "Formative check-in · Paed Annual Review Panel · Training year
  1", and the sitting bar Scheduled with "Formative: an interim check-in, no binding decision · evidence …" (T361). It
  is open, so the erasure at A.1.12 has a review to end. Decisions due's line reads "Formative check-in #N is open: it
  takes no seat." with Open check-in #N, as at Step 4.49.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Committee reviews → Schedule a review: Paed Annual Review
  Panel, Sipho Ndlovu, Period 2026 S2 · 1 Jul to 31 Dec 2026, Scheduled on 2026-12-03 (the default). Annual reads "16
  EPAs will be on the agenda for 2026 S2." (11.2, with PAED-016); Formative check-in: "A formative review carries no
  agenda: it decides no EPA." Create review opened review #8, "Sipho Ndlovu · 2026 S2", subtitle "Formative check-in ·
  Paed Annual Review Panel · Training year 1"; sitting bar Scheduled, "Formative: an interim check-in, no binding
  decision · evidence 2026-01-01 to 2026-12-31", "As of 18:05 SAST", Refresh, Start review…. Decisions due (Trainee
  Sipho Ndlovu, Show; the focus on "Decisions"): "16 of 46 decisions due in 2026 S2 shown: Sipho Ndlovu, outstanding.",
  and "Open check-in #8" (/committee/reviews/8). No mail. Harness: the first run pressed the label-covered Formative
  radio and timed out before Create review (nothing created); rerun by its label. Captured A.1.10-0 to -3.
Gap: none

### Step A.1.11 — Dr Ndlovu requests erasure
Role: Trainee — Dr Sipho Ndlovu
Route: /account/data-rights
Do: Submit an Erasure request with the reason "I am leaving the programme and want my personal data removed." Stay
  signed in in this browser.
Expect: The request is accepted although a review of Dr Ndlovu is scheduled: no review's state refuses an erasure
  request (T258). "Request submitted. You will be notified when it is reviewed." takes the focus, and it lists as
  Submitted, its time in SAST, "Waiting for a decision.", with Withdraw named "Withdraw the Erasure request made ‹its
  time›" (T387, R3-M10).
Actual (2026-12-03, full replay, wombat_scenario_r1203): Ndlovu, after review #8 was scheduled, Erasure with the
  reason: "Request submitted. ..." took the focus; the row "2026-12-03 18:05 SAST | Erasure | Submitted | Waiting for a
  decision." with "Withdraw the Erasure request made 2026-12-03 18:05 SAST". Accepted with a review scheduled (T258).
  No mail. His browser stayed signed in for A.1.13.
Gap: none

### Step A.1.12 — devadmin approves the erasure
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
Note: Without `Wombat__PseudonymSalt` the dialog's confirm is refused: "Nothing has been erased. Erasure is not set up
  on this server. The request is still Submitted. Ask whoever runs the server to set it up, then approve again." (N1,
  R3-D10), ready to approve again (T084). The SMTP sink shows the confirmation's address, so this step shows that it
  went to the address the account held before the erasure (F4); with the log sender, which never names an address
  (T282), `ApproveDataRightsRequestHandlerTests` and `ErasureEndsOpenRecordsPostgresTests` hold it. The activities
  clause is held by `ErasureLeftoversPostgresTests` and `DataRightsRequestPageTests`. The Actual below predates T413; the
  next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): devadmin: the subtitle "Requests from people at every
  institution about their personal data: ..."; columns Submitted, Requester, Institution, Type, Status, Request id,
  Actions; "Requests (5)", all KGK's, Ndlovu's first. Erasure, Show: "Requests (1)" took the focus. "Erasure request
  from Sipho Ndlovu". Decide: "Approving erases Sipho Ndlovu's personal data at once and cannot be undone. You are
  asked to confirm, with what it ends and keeps."; the note's help as quoted; Reject and Approve and erase…
  (btn-outline). The dialog "Erase Sipho Ndlovu's personal data?", the focus on Cancel: "This cannot be undone." /
  "Approving erases it now, in one step, and completes the request." / "It ends:" / the account line / "1 open
  committee review: Formative check-in #8, Paed Annual Review Panel, Scheduled. It is withdrawn, and nothing more is
  decided at it." / "No MSF campaign: none about Sipho Ndlovu is open." / "The programme, Paediatric EPA Curriculum
  (11.2), which ends today as Withdrawn." / "It keeps, under a pseudonym that names nobody: the ratified review #5,
  closed check-in #6, the activities, progress and audit entries, and this request." Cancel closed it, the focus on
  Approve and erase…, still Submitted. Erase and approve (18:06): "The personal data is erased. The request is approved
  and completed. 1 committee review was withdrawn and the programme ended today. The account is now
  deleted_user_82e3fade; its open session ends within a minute." (first sentence bold) took the focus; no activity of
  his was in progress, so none is counted. The standing notice "This person's personal data was erased on 2026-12-03,
  at this request. ..."; "Erasure request from deleted_user_82e3fade"; Requester over "Erased 2026-12-03", no Email;
  badge-completed; Reason "Erased with the person's data on 2026-12-03."; Decided by Demo Administrator over
  b98ef26a-...; Decided on and Completed on 2026-12-03 18:06 SAST; the note kept. Mail 92 (18:06:08) →
  ndlovu@kgk.wombat.local, "Your personal data has been erased from Wombat", h1 "Your personal data has been erased",
  the three sentences as quoted; no link. The queue from the trail: "Requests (5)", All types (the filter not kept),
  first row deleted_user_82e3fade over "Erased 2026-12-03", Completed, "Review the Erasure request from
  deleted_user_82e3fade, 2026-12-03 18:05 SAST".
Gap: none (the pseudonym is deleted_user_82e3fade on this database)

### Step A.1.13 — Dr Ndlovu's open session ends, and he cannot sign in again
Role: Trainee — Dr Sipho Ndlovu (the browser left signed in at A.1.11)
Route: /account/session-ended → /account/login
Do: Wait on any page for up to a minute. Then sign in with his old address and password.
Expect: The tab leaves for the sign-in page by itself, which says "Your session has ended. Sign in again." (T279), an
  information notice. Signing in is refused in the words an unknown address gets, "Invalid email or password.", with
  no mention of an erasure (T156). The erasure's confirmation was sent at A.1.12; nothing more is sent.
  The address is the bare `/account/login` (only `returnUrl` follows it), the notice travelling in a one-time cookie
  (T341); a reload shows the plain page. The refusal's address carries no code either.
Note: The Actual below is the T405 replay's, before T341; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): His tab, left on My data rights, went by itself 48 s after the
  approval to the bare /account/login?returnUrl=%2Faccount%2Fdata-rights (T341): alert-info "Your session has ended.
  Sign in again." His old address and password: the same bare address, tab "Error: Sign in · Wombat", "Invalid email or
  password.", nothing of an erasure. No further mail.
Gap: none

### Step A.1.14 — What the erasure left, as KGK sees it
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/users → /admin/trainees → /committee/reviews → /committee/reviews/{ReviewId:int}
Do: Look for Dr Ndlovu among KGK's users, its trainees and its committee reviews. Open the check-in from A.1.10.
Expect: No Dr Ndlovu remains among KGK's users or current trainees, and no row names him (T026, T258).
  - Users reads "People 14", with no pseudonym among them. Dr du Plessis's and Dr Molefe's Roles cells read "No role"
    over "A completed or withdrawn registrar keeps an account and its records.", each with Scope Paediatrics /
    Paediatrics and Status Active (T376, S2, U07).
  - Committee reviews lists his reviews under a pseudonym, `deleted_user_…`, that names nobody: Act 4's ratified
    review as it was; the closed check-in, Type "Formative check-in", State Closed and Decision "—" (read as "None");
    and A.1.10's check-in, Type "Formative check-in", State Withdrawn and Decision "None: the review was withdrawn".
  - The check-in's sitting bar reads Withdrawn and "Withdrawn on `D`. Withdrawn because the trainee's personal data
    was erased at their request. Nothing more is decided at this review." (T258, T361), and the page offers no action:
    no Start, no Refresh.
  - Trainees' "Completed and closed" reads "3 ended" and lists his ended programme under the pseudonym, as Withdrawn
    on the erasure day (T379, F7, R3-C07): the latest end first, so his row (`deleted_user_…`, Paediatric EPA
    Curriculum (11.2) over Paediatrics, `J` to `D` over "Training year 1 when it ended", Withdrawn `D`, View named
    "View deleted_user_…'s record") stands first, before Lerato Molefe's (Completed `D`, the earlier profile) and
    Pieter du Plessis's (Withdrawn on Act 5's `D−2`). It shows no address, and no row names him.
  - His activities and progress stay under the same pseudonym; the account itself is checked in the outcome's SQL.
    Any activity of his that was still in its workflow is Cancelled, its history's last row the cancel with the note
    "Erased with the person's data on `D`." by devadmin (T276); one whose workflow gives its author no withdrawal from
    where it stood stays there, and any move or save on it is refused with "This activity's registrar has had their
    data erased, so it can no longer be changed or moved on." No activity's data names his user id as a nominee, and
    no invitation, to an account or to respond on another registrar's feedback campaign, holds his address.
Note: T276 ended what an erasure left open: his in-flight activities, the nominee ids in activity data, his address as
  a respondent and on invitations, and records created while the erasure ran (it now holds his account row). The
  Actual below predates T276; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Mbatha: Users "People 14", no Ndlovu, no pseudonym; du
  Plessis's and Molefe's Roles cells "No role" over "A completed or withdrawn registrar keeps an account and its
  records.", Paediatrics / Paediatrics, Active; nothing sideways at 901, 1000, 1100. Trainees: "Current trainees, 2
  current" (Dlamini, Mahlangu); "Completed and closed, 3 ended", latest first: deleted_user_82e3fade (Paediatric EPA
  Curriculum (11.2) over Paediatrics, "2026-01-15 to 2026-12-03 / Training year 1 when it ended", Withdrawn 2026-12-03,
  "View deleted_user_82e3fade's record"), Lerato Molefe (Completed 2026-12-03), Pieter du Plessis (Withdrawn
  2026-12-01); no address. Committee reviews: three deleted_user_82e3fade rows: #8 (Formative check-in, Withdrawn,
  "None: the review was withdrawn"), #6 (Formative check-in, Closed, "— None"), Act 4's (Annual progression, Ratified,
  "Outcome Deferred"). Review #8's bar: Withdrawn, "Withdrawn on 2026-12-03. Withdrawn because the trainee's personal
  data was erased at their request. Nothing more is decided at this review."; "No evidence was frozen: ..."; no button.
  SQL: his activities 2 (declined), 3 (completed), 4 (discussed) under the pseudonym, none in a workflow; no activity's
  data names his old id; no invitation or MSF invitation holds his address.
Gap: none

## A.2 — Scheduled jobs

### Step A.2.1 — devadmin reads the scheduled jobs
Role: Administrator — devadmin
Route: / → /admin/jobs
Do: Open Scheduled jobs from the menu and read every row.
Expect: The page is subtitled "The eight jobs Wombat runs on a schedule. Run one now, disable or enable one, or read
  every run in Run history." Its columns are Job, Schedule, Last run and Next run, then the actions; there is no
  Enabled column (T400, R3-J01). Each row shows the job's key over its description; its schedule in words in SAST
  with its cron under it ("Daily at 09:00 SAST" over "cron 0 7 * * *, UTC"); its last run in SAST with that run's
  status badge under it; and its next run in SAST. Each has Run now and Disable, both named for the job (T239). A job
  that has never run reads "Not run yet" for its last run. Run history is linked from the header.
  scheduled-job-run-retention reads "Deletes job run records and mail outcomes older than 90 days." (Q18). The eight
  jobs, by key (T379 retired `portfolio-export-cleanup` with its definition and runs, so a genuine PDF keeps
  verifying):
  - activity-draft-nudge
  - assessor-pending-nudge
  - audit-log-retention
  - entrustment-decision-expiry
  - msf-campaign-auto-close
  - msf-invitation-expiry-reminder
  - scheduled-job-run-retention
  - weekly-coordinator-digest
Actual (2026-12-03, full replay, wombat_scenario_r1203): Scheduled jobs from the Platform group, lit, tab "Scheduled
  jobs · Wombat"; the subtitle as quoted; Run history a header action. Columns Job, Schedule, Last run, Next run,
  Actions; no Enabled column. The eight keys in the runbook's order, each over its description;
  scheduled-job-run-retention "Deletes job run records and mail outcomes older than 90 days."; each schedule in words
  over its cron ("Daily at 09:00 SAST" over "cron 0 7 * * *, UTC"; "Hourly, on the hour" over "cron 0 * * * *, UTC";
  "Mondays at 10:00 SAST" over "cron 0 8 * * 1, UTC"); Last run in SAST over its Succeeded badge (the first start's
  14:35 for six, assessor-pending-nudge 16:45, Step 3.32's; msf-campaign-auto-close 18:00); weekly-coordinator-digest
  "Not run yet", next "2026-12-07 10:00 SAST"; Run now and Disable named "Run now: <key>" and "Disable <key>". No
  portfolio-export-cleanup. Captured A.2.1-1.
Gap: none

### Step A.2.2 — devadmin disables a job and enables it again
Role: Administrator — devadmin
Route: /admin/jobs
Do: Disable msf-campaign-auto-close, try to run it now, then enable it again.
Expect: Disabling says "Disabled msf-campaign-auto-close. The scheduler will not run it until you enable it." above
  the list, and it takes the focus (T400, R3-J02). The row then reads "None while disabled" for its next run, its
  toggle says Enable, and its Run now is unavailable, with "Enable it to run it." beside it: a press sends nothing.
  Once enabled again: "Enabled msf-campaign-auto-close. Its next run is ‹the next hour› SAST.", and the row's next run
  is the next hour (R3-J03). Enabled after an hour it missed while disabled, it reads "Enabled msf-campaign-auto-close.
  It runs at the next check, within 30 seconds." instead, with that as its next run (K5). The scheduler does not run a
  disabled job. The audit log records both changes.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Disable msf-campaign-auto-close: "Disabled
  msf-campaign-auto-close. The scheduler will not run it until you enable it." above the list took the focus. The row:
  Next run "None while disabled", the toggle "Enable", Run now aria-disabled="true", not disabled, tabindex 0,
  described by "Enable it to run it." under it; a press by mouse, then Enter and Space, sent nothing (the disable
  result still standing). Enable: "Enabled msf-campaign-auto-close. Its next run is 2026-12-03 19:00 SAST." took the
  focus; Next run 19:00 (the next hour), Run now and Disable again. (The audit rows are counted in the outcome state.)
Gap: none

### Step A.2.3 — Mr Smit opts out of digest emails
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
Actual (2026-12-03, full replay, wombat_scenario_r1203): Smit, My data rights from the menu: the box clear as the page
  opened; its help word for word the Expect's. Ticked, Save: "Reminder emails stopped." took the focus, the box stays
  ticked.
Gap: none

### Step A.2.4 — devadmin runs the weekly digest, and Mr Smit is skipped
Role: Administrator — devadmin
Route: /admin/jobs
Do: Run weekly-coordinator-digest now, then read the application log and the SMTP sink.
Expect: "Ran weekly-coordinator-digest: Succeeded at ‹YYYY-MM-DD hh:mm› SAST." above the list, focused, once the run
  has ended (T400, R3-J04); the row's last run is now, and it reads Succeeded. The log holds
  "WeeklyCoordinatorDigestJob: digests sent n; coordinators skipped: …", with at least one counted as "opted out of
  digest emails", and ending " Sends failed 0." (T403, T274). No "Weekly digest: Kgosi Kgari Teaching Hospital, …" mail
  reaches smit@kgk.wombat.local.
Note: Each mail is read in the SMTP sink by its address (README § Mail); the log names none (T282). The Demo
  Institution's dev coordinator may be sent a digest; ignore it.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Run now on weekly-coordinator-digest: "Ran
  weekly-coordinator-digest: Succeeded at 2026-12-03 18:07 SAST." above the list, focused, once the run ended; the
  row's last run 18:07, Succeeded. The log: "WeeklyCoordinatorDigestJob: digests sent 1; coordinators skipped:
  deactivated 0, opted out of digest emails 1, no email address 0, holds Trainee 0, no institution 0. Sends failed 0."
  Its one mail, 93 → coordinator@wombat.local, "Weekly digest: Demo Institution, 2026-12-03" (ignored); none to smit@.
Gap: none

### Step A.2.5 — Mr Smit opts back in
Role: Coordinator — Mr Pieter Smit
Route: /account/data-rights
Do: Open My data rights. Under Reminder emails, untick "Stop the regular reminder emails" and press Save.
Expect: The box is ticked as the page opens. Saved: "Reminder emails will be sent again." heads Reminder emails and
  takes the focus, and the box stays clear (T387, Q24; R3-M12).
Actual (2026-12-03, full replay, wombat_scenario_r1203): Smit: the box ticked as the page opened; unticked, Save:
  "Reminder emails will be sent again." took the focus, the box clear. Saved again unchanged: "Nothing changed:
  reminder emails are still sent." took the focus.
Gap: none

### Step A.2.6 — devadmin runs the digest again, and Mr Smit gets it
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
Note: A second log line accounts for the earlier run's mail. On an SMTP server (the sink), which reported A.2.4's run's
  mail sent, it reads "mail of the run started ‹time›: sent 1, not delivered 0."; with the log sender, where nothing
  reports a send, it counts that mail as "not reported before the job ran again" (T283).
Actual (2026-12-03, full replay, wombat_scenario_r1203): "Ran weekly-coordinator-digest: Succeeded at 2026-12-03 18:08
  SAST." above the list, focused. The log: "WeeklyCoordinatorDigestJob mail of the run started 2026-12-03 16:07:56Z:
  sent 1, not delivered 0." (the sink reported A.2.4's mail sent) and "digests sent 2; coordinators skipped:
  deactivated 0, opted out of digest emails 0, ... Sends failed 0." Mails 94 → coordinator@wombat.local (Demo, ignored)
  and 95 (18:08:03) → smit@kgk.wombat.local, "Weekly digest: Kgosi Kgari Teaching Hospital, 2026-12-03", h1 "Your week
  at Kgosi Kgari Teaching Hospital", "Hi Pieter,", nothing to list: "As read on 2026-12-03 at 18:08 SAST, nothing needs
  a Coordinator at Kgosi Kgari Teaching Hospital: no registrar has gone 30 days without filing, no MSF report waits to
  be released, and no committee review is scheduled from 2026-12-03 to 2026-12-10."; the footer "You get this digest on
  Mondays at 10:00 SAST because you are a Coordinator at Kgosi Kgari Teaching Hospital." and the opt-out sentence
  linking /account/data-rights; From, no Reply-To, img 0, links agree. Its link, opened as Mr Smit, lands on My data
  rights.
Gap: none

### Step A.2.7 — Dr Mahlangu leaves a draft and a request waiting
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
Actual (2026-12-03, full replay, wombat_scenario_r1203): Mahlangu: Log an activity, Mini-CEX (Paediatrics), its EPA
  list offering 9 (PAED-001 to 004, 006 to 008, 012, 013). Both with PAED-002, Fatima Khumalo, Ward, Moderate and a
  presenting problem; the button "Submit to Fatima Khumalo". Activity 27 (encounter 2026-11-30, D−3), Save draft:
  "Draft saved. It has not been submitted. It is in nobody's inbox until you submit it." took the focus. Activity 28
  (encounter 2026-12-01, D−2), Submit to Fatima Khumalo: "Submitted. It is now Requested. It is in Fatima Khumalo's
  Activity inbox." took the focus. My activities' Needs you (1) lists 27 alone, as Draft; 28 is under All activities
  (4) with Fatima Khumalo, Requested. Khumalo's inbox "2 waiting": du Plessis's CBD, then Mahlangu's Mini-CEX. One
  mail: 96 (18:08:45) → khumalo@kgk.wombat.local, "Nomsa Mahlangu asks you: Mini-CEX (Paediatrics) · PAED-002", h1 "A
  request waits for you", "Nomsa Mahlangu submitted a Mini-CEX (Paediatrics) on 2026-12-03 at 18:08 SAST and named you.
  ...", "Your moves on it: Complete or Decline.", "EPA: PAED-002 — ...", "Date observed: 2026-12-01", Open the Mini-CEX
  (Paediatrics) (/activities/28); From, no Reply-To, img 0, links agree. Opened as Dr Khumalo it lands on activity 28.
  The draft mailed nobody.
Gap: none

### Step A.2.8 — devadmin runs the two reminders against aged work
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
Note: This is a stand-in for elapsed time, since both jobs read the real clock. Run
  `tools\scenario-replay.ps1 age <db> 15 <the draft>` and `tools\scenario-replay.ps1 age <db> 6 <the request>`; both
  ids are in the activities' addresses. Each moves the activity's `UpdatedOn` and every one of its history rows'
  `OccurredOn` back together, in one statement, and prints what it moved (T337), so the history does not contradict
  the mail's "draft for 15 days" or "waiting 6 days". Never age with a bare `UPDATE "Activities"`: it leaves the
  history rows where they were (T409). The Actual below predates T409; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): `age wombat_scenario_r1203 15 27` (1 activity, 1 history row;
  UpdatedOn now 2026-11-18 16:08 UTC) and `age ... 6 28` (1 activity, 2 history rows; now 2026-11-27). Run now on each:
  "Ran activity-draft-nudge: Succeeded at 2026-12-03 18:09 SAST." and "Ran assessor-pending-nudge: Succeeded at
  2026-12-03 18:09 SAST.", focused. Mail 97 → mahlangu@, "1 draft waits for you to submit or cancel it", h1 "Drafts
  waiting for you", "Hi Nomsa,", "This draft has not changed for 14 days or more:", "Mini-CEX (Paediatrics) · PAED-002
  · 2026-11-30" linked to /activities/27, "draft for 15 days", "Submit it, or cancel it if you no longer need it.",
  Open My activities; no "discard". Mail 99 → khumalo@, "1 request waits for you: Mini-CEX (Paediatrics) from Nomsa
  Mahlangu", "Hi Fatima,", "This request names you and has waited more than 5 days:", "Mini-CEX (Paediatrics) ·
  PAED-002 · 2026-12-01" linked to /activities/28, "from Nomsa Mahlangu, waiting 6 days", Open your Activity inbox.
  Mail 98 → patel@, "1 request waits for you: Portfolio and Logbook Review (Paediatrics) from Pieter du Plessis", "Hi
  Mohammed,", "... PAED-015 · 2026-12-02" (/activities/10), "from Pieter du Plessis, waiting 8 days". Each carries the
  opt-out sentence linking My data rights; From, no Reply-To, img 0, links agree. Logs: "ActivityDraftNudgeJob:
  trainees reminded 1 (drafts 1); trainees skipped: ... Sends failed 0." and "AssessorPendingNudgeJob: assessors nudged
  2 (activities 2); nominees skipped: ... Sends failed 0." Opened after the ageing, 27's history reads Create
  2026-11-18 18:08 SAST, 28's Create and Submit 2026-11-27 18:08 SAST, its status card "With Fatima Khumalo since
  2026-11-27 18:08 SAST." (T409).
Gap: none

### Step A.2.9 — devadmin runs the other five jobs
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
Actual (2026-12-03, full replay, wombat_scenario_r1203): The five remaining jobs, one at a time, each "Ran <key>:
  Succeeded at 2026-12-03 18:09 SAST." above the list, focused, and one log line each: "EntrustmentDecisionExpiryJob:
  expired 0 decisions (sent 0), reminded 0 expiring soon (sent 0). Trainees skipped 0. Sends failed 0.";
  "MsfCampaignAutoCloseJob: no expired campaigns found."; "MsfInvitationExpiryReminderJob: no respondent is due a
  reminder."; "AuditLogRetentionJob: complete. Total archived: 0."; "ScheduledJobRunRetentionJob: no old runs or mail
  outcomes to delete." No mail (99 stays the last).
Gap: none

### Step A.2.10 — devadmin reads the run history
Role: Administrator — devadmin
Route: /admin/jobs → /admin/jobs/runs
Do: On Scheduled jobs (A.2.9's page) press Run history. Then:
  - choose weekly-coordinator-digest in Job and press Show;
  - choose All jobs in Job and Failed in Status, and press Show;
  - choose All in Status, set From to today, and press Show.
Expect: Run history, subtitled "Every run of the eight jobs, newest first, kept for 90 days.", under the trail Home ›
  Scheduled jobs › Run history, filters by Job (a select of the eight keys, All jobs first), Status, From and To (each
  "a South African day"), then Show (T400, R3-R01). The runs are listed newest first, each with its job, its start in
  SAST, its duration, its status badge (a failed run's error under it) and who ran it. A run by hand names the person
  who ran it, devadmin, by name ("Demo Administrator"), never by user id (DESIGN.md § Page shapes, T142); one the
  scheduler ran reads "Scheduler". Nothing filters until Show is pressed, and Show moves the focus to the count line.
  - Unfiltered, the count line reads "‹n› runs." and the pager "Showing 1–‹n› of ‹n›": the 10 runs by hand (Step
    3.32's one, A.2.4's, A.2.6's, A.2.8's two and A.2.9's five) and the scheduler's (the seven jobs it ran at the first
    start, then msf-campaign-auto-close each hour since: 11 in the T398 replay's hours, so 21).
  - weekly-coordinator-digest shows "2 runs.", the two by hand, and no other job's; Clear filters is offered (R3-R02).
  - Failed shows "No runs match these filters.", then "No runs match", "The filters are kept above. Clear them to see
    all ‹n›." and Clear the filters (R2-R03).
  - From today shows today's runs, those of this appendix among them (R3-R04). The day is a South African day.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Run history from the jobs header: tab and h1 "Run history",
  subtitle "Every run of the eight jobs, newest first, kept for 90 days.", trail Home › Scheduled jobs › Run history.
  Filters Job (All jobs, then the eight keys), Status (All, Running, Succeeded, Failed), "From (a South African day)",
  "To (a South African day)", Show. Unfiltered "21 runs." and "Showing 1–21 of 21": newest first, each job, its start
  ("2026-12-03 18:09:34 SAST"), duration, badge and Ran by "Demo Administrator" (10: Step 3.32's, A.2.4's, A.2.6's,
  A.2.8's two, A.2.9's five) or "Scheduler" (11: the seven at the first start 14:35 and msf-campaign-auto-close at
  15:00, 16:07, 17:00 and 18:00); no user id. Choosing the digest alone changed nothing; Show: "2 runs." took the focus
  (?job=weekly-coordinator-digest), Clear filters offered. All jobs and Failed: "No runs match these filters." took the
  focus, "No runs match" / "The filters are kept above. Clear them to see all 21." / Clear the filters. All and From
  2026-12-03: "21 runs." took the focus, every run today's.
Gap: none (21 runs for the Expect's example count: this replay's hours)

## A.3 — Institutional sign-in (SSO)

### Step A.3.1 — Prof Mbatha opens SSO mappings with no provider configured
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/sso/group-mappings
Do: Open SSO mappings from the menu.
Expect: "SSO mappings", subtitled "Which of your institution's sign-in groups give which Wombat role. A change applies at
  each person's next sign-in." One card, headed "Institutional sign-in is not set up", reads "Institutional sign-in is
  not set up for Kgosi Kgari Teaching Hospital. A Wombat administrator sets it up; ask them if your hospital signs
  staff in through its own system." and "Until then, your people sign in with an email and a password, and there is
  nothing to change on this page." It names no setting and no restart (T326, Q11). There is no form, no Wombat role
  select, no list of mappings and no Delete…: nothing on the page can be changed, and nothing on it offers Trainee or
  Pending trainee (T333). At 390 px nothing scrolls sideways.
Note: The form is drawn only once a provider is set up for KGK, which the replay never has. T333's browser check, that
  the Wombat role select offers neither Trainee nor Pending trainee (nor, to her, Institutional admin, Q19), is played
  on a scratch instance with a provider (`states.md`, `group-mappings--provider-form`): its options are Speciality
  admin, Sub-speciality admin, Coordinator, Committee member and Assessor, under "Staff roles only. Trainee and Pending
  trainee are never mapped: a registrar becomes a trainee only when admitted.". T288 (a mapping only for the
  provider's own institution) is the handlers' and unit-tested.
Actual (2026-12-03, full replay, wombat_scenario_r1203): SSO mappings from "Access and audit", lit. "SSO mappings", the
  subtitle as quoted, and one card "Institutional sign-in is not set up" with both sentences as quoted; no setting or
  restart named; no form, select, table or button in main; nothing offers Trainee or Pending trainee. At 390 px nothing
  scrolls sideways (390 in 390).
Gap: none

### Step A.3.2 — The sign-in page offers no institutional sign-in
Role: Anonymous — a KGK consultant
Route: /account/login → /account/sso-challenge/{providerKey} → /account/login
Do: Look for an institutional sign-in button. Sign in with a wrong password. Then open the challenge address for a
  provider called `kgk`.
Expect: Under the line "Work-based assessment for specialist training." and the heading "Sign in", the page offers an
  email, a password with its Show toggle, Remember me and the "Forgotten your password?" link. There is no "or"
  divider and no "Sign in with …" button. The wrong password reads "Invalid email or password.", which takes the
  focus, and points to no institutional button (T156); the tab's title starts "Error:". The challenge for a provider
  that is not configured returns to the sign-in page, which says "That institution's sign-in is not set up in Wombat.
  Sign in with your email and password."
  Each answer's address is the bare `/account/login`, the code travelling in a one-time cookie; a typed
  `/account/login?error=Refused` shows the plain page (T341).
Note: The Actual below is the T403 replay's, before T341; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Signed out: "Work-based assessment for specialist training.",
  "Sign in", Email, Password with Show, Remember me, Sign in and "Forgotten your password?"; no "or", no "Sign in with
  ..." button. A wrong password for zulu@: the bare /account/login (T341), tab "Error: Sign in · Wombat", "Invalid
  email or password." (#login-error, alert-danger) took the focus. /account/sso-challenge/kgk returned to the bare
  /account/login: "That institution's sign-in is not set up in Wombat. Sign in with your email and password."; a reload
  shows the plain page, and a typed ?error=Refused shows the plain page (tab "Sign in · Wombat").
Gap: none

### Step A.3.3 — The callback and link pages with no institutional sign-in in progress
Role: Anonymous — a KGK consultant
Route: /account/sso-callback → /account/login → /account/link-external
Do: Open the callback address, then the link-your-account page, directly.
Expect: The callback, with no institutional sign-in in progress, returns to the plain sign-in page, the bare
  `/account/login`, with no notice: no sign-in was attempted (T341; "Your institution's sign-in did not complete." follows
  only a callback an institution's round trip reached). The link page is
  headed "Institutional sign-in expired" and says "Your institutional sign-in has expired. Start again from the
  sign-in page." It offers Back to sign in and no password field (T149).
Note: The Actual below is the T403 replay's, before T341; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): /account/sso-callback returned to the bare /account/login with
  no notice (T341). /account/link-external: tab and heading "Institutional sign-in expired", "Your institutional
  sign-in has expired. Start again from the sign-in page." and only Back to sign in, no password field. At 390 px 390
  in 390.
Gap: none

## A.4 — Account self-service

### Step A.4.1 — Dr Botha reviews and edits her account
Role: CommitteeMember — Dr Sarah Botha
Route: / → /account/profile → /account/profile/submit → /account/profile → /account/profile/submit → /account/profile
Do: Open My account from her name in the top bar. Clear her last name and save. Then type a single space as her last
  name and save. Then put "Botha" back and save.
Expect: On My account her name in the top bar is the current page (underlined), and nothing in the menu is lit. The
  Account card shows her address as text, her institution (Kgosi Kgari Teaching Hospital) and both her roles, one per
  line ("Committee member", "Assessor"); How you sign in shows Password with Change password. The cleared last name is
  stopped by the browser's own required-field check, and nothing is sent. The space is sent and refused: the page
  reloads with "Your name was not saved. Enter your last name." in the Your name card, which takes the focus. Last
  name is marked, empty, and names its own message, "Enter your last name."; First name reads "Sarah"; the tab reads
  "Error: My account · Wombat"; nothing is saved. Restored, Save name reloads the page with "Name saved.", which takes
  the focus (T234), and the top bar's account row names her as saved, "Sarah Botha".
  Each reload is to the bare `/account/profile`, with no `?error=` or `?status=` (T341); a typed
  `/account/profile?error=LastNameMissing` shows the plain page.
Note: The Actual below is the T403 replay's, before T341; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): My account from "Sarah Botha" in the top bar: the name carries
  aria-current="page" and is the only lit link; Account: botha@kgk.wombat.local as text, Kgosi Kgari Teaching Hospital,
  Roles "Committee member" and "Assessor" one per line; How you sign in: Password, Change password. Last name cleared:
  the browser's own check ("Please fill out this field."), nothing posted. A space: the bare /account/profile, tab
  "Error: My account · Wombat", "Your name was not saved. Enter your last name." took the focus; Last name
  aria-invalid, empty, naming "Enter your last name."; First name Sarah. "Botha": the bare /account/profile, "Name
  saved." took the focus; the top bar names "Sarah Botha". A reload, and a typed ?error=LastNameMissing, show the plain
  page.
Gap: none

### Step A.4.2 — Dr Khumalo changes her password, getting it wrong first
Role: Assessor — Dr Fatima Khumalo
Route: /account/profile → /account/change-password → /account/profile
Do: Open My account (the name in the top bar), then its Change password. Try four times, and record the password (d)
  sets in `pwd_DO_NOT_COMMIT.txt`:
  - (a) a wrong current password;
  - (b) the right current password, with a new password and a confirmation that differ;
  - (c) the right current password, with a new one of 8 different lower-case letters;
  - (d) the right current password, with a new one that meets every rule.
Expect: The page, "Change password" with "Choose a new password for signing in to Wombat.", lists the six rules under
  New password before anything is typed (Step 2.9's), and each field has its Show toggle: "Show current password",
  "Show new password", "Show confirm new password". Each refusal reloads the page with empty fields. The tab's title
  starts "Error:", and "Your password was not changed." and the reason stand in the form's card above its buttons,
  taking the focus; the field the refusal concerns is marked and names it (T265, T193).
  - (a) reads "Incorrect password."; Current password is marked.
  - (b) reads "The password confirmation does not match."; Confirm new password is marked.
  - (c) reads "The new password needs:" and "At least 12 characters.", "A digit (0 to 9).", "An upper-case letter.",
    "A symbol, such as ! or #.", in the six rules' order. It says nothing of lower-case letters, a rule it keeps. New
    password says "The new password does not meet the rules below."
  - (d) lands on My account with "Password updated." under its header, which takes the focus, and she stays signed in
    in this browser.
  Each refusal reloads the bare `/account/change-password`, and (d) lands on the bare `/account/profile`: the codes
  travel in a one-time cookie (T341), so a typed `?error=PasswordMismatch` shows the plain form, and a reload after a
  result shows the plain page.
  Each try writes an Authentication audit row (T286), named "Fatima Khumalo", never by her address, and stamped with
  KGK: (a), (b) and (c) each a failed `ChangePasswordFailed`, whose error is the page's words for the refusal (T402):
  "Your password was not changed. Incorrect password."; "Your password was not changed. The password confirmation does
  not match."; "Your password was not changed. The new password needs: At least 12 characters. A digit (0 to 9). An
  upper-case letter. A symbol, such as ! or #."; never a code and never a password; (d) a successful `ChangePassword`.
Note: Before this step, sign Dr Khumalo in on a second browser and leave it on her Activity inbox. Five wrong current
  passwords in a row would lock the account for 15 minutes and sign her out: the sign-in page would say "Your current
  password was entered incorrectly too many times, so your account is locked for 15 minutes and you have been signed
  out. Wait 15 minutes, then sign in again." (states.md, Account and sign-in). The Actual below is the T403 replay's,
  before T341; the next replay records its own. The Actual below predates T286; the next replay records its own.
  Until T402 each failed row named the refusal's codes. The Actual below predates T402; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): A second browser was first signed in as Khumalo on her
  Activity inbox. Change password from My account (trail Home › My account › Change password): "Choose a new password
  for signing in to Wombat.", the six rules under New password, toggles "Show current password", "Show new password",
  "Show confirm new password". Each refusal came back to the bare /account/change-password by a full load, fields
  empty, tab "Error: Change password · Wombat", the card's "Your password was not changed." and reason with the focus
  (#change-password-error). (a) "Incorrect password.", Current password marked. (b) "The password confirmation does not
  match.", Confirm marked. (c) "The new password needs:" "At least 12 characters.", "A digit (0 to 9).", "An upper-case
  letter.", "A symbol, such as ! or #."; nothing on lower case; New password names "The new password does not meet the
  rules below." (d) the bare /account/profile, "Password updated." took the focus; she stays signed in. A reload, and a
  typed ?error=PasswordMismatch, show the plain page. Audit: three ChangePasswordFailed (false) and one ChangePassword
  (true), each "Fatima Khumalo", institution 2, the errors word for word the Expect's (T402). Recorded in the replay's
  password file (WB_PW_KHUMALO the new, WB_PW_KHUMALO_A the old). Harness: the first script read the profile before its
  navigation ended and stopped; nothing was changed by it.
Gap: none (T286 holds: each try writes its row)

### Step A.4.3 — Dr Khumalo's other session ends
Role: Assessor — Dr Fatima Khumalo (the second browser)
Route: /activities/inbox → /account/session-ended → /account/login → /activities/inbox
Do: Go back to the second browser and wait up to a minute. Sign in with the old password, then with the new one.
Expect: The tab leaves for the sign-in page by a full page load, which says "Your session has ended. Sign in again."
  (T279), an information notice. The old password is refused, and "Invalid email or password." takes the notice's
  place. The new one brings her back to her Activity inbox: the return address survives the refusal.
  The address is the bare `/account/login` (only `returnUrl` follows it), the notice travelling in a one-time cookie
  (T341); a reload shows the plain page.
Note: The Actual below is the T403 replay's, before T341; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): The second browser's inbox left 53 s after the change, by a
  full load, for the bare /account/login?returnUrl=%2Factivities%2Finbox: alert-info "Your session has ended. Sign in
  again." The old password: "Invalid email or password." in its place, the return address kept. The new one brought her
  back to /activities/inbox (Mahlangu's Mini-CEX, "6 days since 2026-11-27 18:08 SAST", then du Plessis's CBD).
Gap: none

### Step A.4.4 — Dr du Plessis has forgotten his password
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
Note: The reset by emailed link is T340 (flow 02's option B). A.4.5 then plays the administrator's reset, the other way
  back, over this one, and A.4.6 signs in with the password it sets. The Actual below predates T340; the next replay
  records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): "Forgotten your password?" led to /account/forgot-password:
  tab and h1 "Reset your password", "Enter the email you sign in with. If it has a Wombat password, we will email it a
  link to choose a new one.", Email (focused), Send reset link, Back to sign in. His address: "Check your email": "If
  an account with a Wombat password uses duplessis@kgk.wombat.local, it will receive a link in the next few minutes.
  The link works once, for 60 minutes." and, bold, "No email within a few minutes? Check the address, or ask your
  Wombat administrator to set a new password for you."; the address bar /account/forgot-password; a reload shows the
  form. Mail 100 (18:12:32) → duplessis@, "Reset your Wombat password", preheader "The link works for 60 minutes,
  once.", h1 "Choose a new password", its button "Choose a new password". The link landed on /account/reset-password
  with no query: "Choose a new password", "This link sets the password of the Wombat account d•••@kgk.wombat.local.",
  New password (focused) with the six rules, Confirm new password, Set password. Ten characters: tab "Error: ...",
  "Your password was not reset. The new password needs:" "At least 12 characters." (first sentence bold); New password
  marked "The new password does not meet the rules below."; both fields empty. One meeting every rule: /account/login
  with alert-info "Your password was reset. Sign in with your new password." (recorded, WB_PW_DUPLESSIS_EMAILSET). The
  link again: "Reset link expired", "This link has expired or has already been used.", Ask for a new link. An unknown
  address: the same "Check your email" page but the address, after as long (556 ms against 562), and the sink received
  nothing. Audit: RequestPasswordResetCommand twice (the first "Pieter du Plessis", the second nobody),
  ResetPasswordWithLinkCommand false then true, each naming him, every value [REDACTED].
Gap: none

### Step A.4.5 — Prof Mbatha resets his password
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/users → /admin/users/{UserId}
Do: Open Dr du Plessis's account. Under Sign-in and access, in Password, set a new password of 10 characters, then one
  that meets every rule. Record the second in `pwd_DO_NOT_COMMIT.txt`, as the password to give him out of band.
Expect: Roles and scope reads "**Pieter du Plessis holds no role: they left the programme on `D−2`.** They can still sign
  in to read their training record (My progress) and their data rights." (T376, S2, Q13; D54), in place of "This user
  has no roles.". His Lockout lists only "They are sent no activity reminders or weekly digests.".
  - **Password** says "Sets a new password directly. The user is not emailed; share the password securely
    out-of-band." Its field has the Show toggle ("Show new password") and the six rules under it. Reset password is
    always offered, never disabled.
  - **The 10-character password** is refused in Password, under its heading, not at the page's top: "The password was
    not reset. The new password needs:" and the rules it breaks, in the six rules' order. The field is marked "The new
    password does not meet the rules below." and cleared.
  - **The second** is accepted. In Password, focused: "**Password reset for Pieter du Plessis.** Share the new password
    with Pieter du Plessis out-of-band." The field is cleared.
  - The audit log records the reset with the password redacted (T101).
Note: Resetting a password is 1 press and 1 field (the password, Reset password), at 1280 and at 390.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Users → "Manage Pieter du Plessis". Roles and scope: "Pieter
  du Plessis holds no role: they left the programme on 2026-12-01. They can still sign in to read their training record
  (My progress) and their data rights.", with Add a role… and Admit to a programme… (D61). His Lockout lists only "They
  are sent no activity reminders or weekly digests." and the records sentence. Password: "Sets a new password directly.
  The user is not emailed; share the password securely out-of-band.", the field with Show and the six rules; Reset
  password enabled while empty. Ten characters: in Password, "The password was not reset. The new password needs: At
  least 12 characters." took the focus; the field emptied, aria-invalid, naming "The new password does not meet the
  rules below." A password meeting every rule: "Password reset for Pieter du Plessis. Share the new password with
  Pieter du Plessis out-of-band." (first sentence bold) took the focus; the field cleared. Audit:
  ResetUserPasswordCommand false and true, newPassword "[REDACTED]". Recorded (WB_PW_DUPLESSIS_ADMINSET). At 390 px
  nothing sideways, nothing in main under 44 px. No mail.
Gap: none

### Step A.4.6 — Dr du Plessis signs in with it and chooses his own
Role: Former trainee (no role; a trainee record) — Dr Pieter du Plessis
Route: /account/login → / → /account/profile → /account/change-password → /account/profile
Do: Sign in with the password Prof Mbatha set. Then change it, from My account (the name in the top bar), to one of
  his own. Record it in `pwd_DO_NOT_COMMIT.txt`.
Expect: He lands on Home, with the former trainee's card "Your training record" as at Step 5.28 (T290: he holds no
  role; T379, R3-H02): "Your programme ended on `D−2`.", My progress, STARs as plain text with "No STAR was issued to
  you, so there is no certificate to download.", My activities and Export portfolio; his menu reads Home, My progress,
  My committee reviews, Export portfolio and My data rights (T403, B1). The change lands on My account with "Password updated."
  The change lands on the bare `/account/profile`, with no `?status=` (T341).
Note: The Actual below is the T403 replay's, before T341; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): With the password Prof Mbatha set he lands on /, no role: the
  menu reads Home, My progress, My committee reviews, Export portfolio, My data rights. Home's card "Your training
  record": "Your programme ended on 2026-12-01.", My progress, STARs as plain text ("No STAR was issued to you, ..."),
  My activities, Export portfolio. My account → Change password to his own: the bare /account/profile, "Password
  updated." took the focus. Recorded (WB_PW_DUPLESSIS).
Gap: none

### Step A.4.7 — Mr Smit signs out through the confirmation page
Role: Coordinator — Mr Pieter Smit
Route: /account/logout-confirm → / → /account/logout → / → /account/logout-confirm → /account/logout/submit → /account/login → /msf/campaigns → /account/login → /msf/campaigns
Do: Open the sign-out confirmation by its address and press Cancel. Type `/account/logout` and press Cancel. Open the
  confirmation again and sign out. Then open MSF campaigns by its address.
Expect: A "Sign out" page, with no nav: "You are signed in as Pieter Smit (smit@kgk.wombat.local). Signing out ends
  your session in this browser.", with Cancel and Sign out. Cancel returns him to his dashboard, still signed in. A
  typed GET /account/logout draws the same page and signs nobody out (T317). Sign out lands on the sign-in page with
  "You have signed out." MSF campaigns then asks him to sign in, and after signing in he is brought back to it, the
  list as Step 3.46 left it (Pieter du Plessis's Withdrawn, Dr Molefe's Released). The audit log records a Logout.
  The sign-in page's address is the bare `/account/login` (T341).
Note: Only the error page links to the confirmation page: its account row's Sign out is a link there, since a form drawn
  on the error page could carry a refused token. Everywhere else the account row's Sign out, in the top bar or the phone
  menu's foot, is a form that signs out at once. The Actual below is the T403 replay's, before T341; the next replay
  records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): /account/logout-confirm, tab "Sign out · Wombat", no nav: "You
  are signed in as Pieter Smit (smit@kgk.wombat.local). Signing out ends your session in this browser.", Cancel and
  Sign out. Cancel returned him to Home, signed in. A typed /account/logout drew the same page (200); its Cancel
  returned him to /, signed in. Sign out: the bare /account/login, alert-info "You have signed out." /msf/campaigns
  then went to /account/login?ReturnUrl=%2Fmsf%2Fcampaigns, and signing in brought him back to MSF campaigns (lit):
  Pieter du Plessis Withdrawn twice (closing 2026-12-17; act 3's harness campaign 3 is the second), then Lerato Molefe
  Released, 9, 8, with View campaign and View report. One Logout (Pieter Smit) in the audit since the appendix's start.
Gap: none (the second Withdrawn row is act 3's harness campaign, as act 3 recorded)

## A.5 — System pages

### Step A.5.1 — A registrar opens an administrator's pages
Role: Trainee — Dr Anele Dlamini
Route: /admin/users → /access-denied → /admin/jobs → /access-denied
Do: Type the address of the Users page, then that of Scheduled jobs.
Expect: Each time, "You cannot open this page": "Your role (Trainee) does not open this page." and "If you need it for
  your work, ask your institution's Wombat administrator.", with Go to Home, which takes her home. Nothing of the page
  she asked for is shown or named, and no switch of role is offered (T335, D6).
Actual (2026-12-03, full replay, wombat_scenario_r1203): /admin/users went to
  /access-denied?ReturnUrl=%2Fadmin%2Fusers, tab "You cannot open this page · Wombat": "Your role (Trainee) does not
  open this page.", "If you need it for your work, ask your institution's Wombat administrator." and Go to Home, which
  took her to /. /admin/jobs gave the same. Nothing of either page named, no switch offered, nothing lit; at 390 px 390
  in 390.
Gap: none

### Step A.5.2 — Prof Mbatha opens the Administrator's own pages
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/institutions → /access-denied → /admin/jobs → /access-denied
Do: Type the address of the Institutions list, then that of Scheduled jobs.
Expect: For both, "You cannot open this page": "Your role (Institutional admin) does not open this page." and "If you
  need it for your work, ask the platform administrator.", with Go to Home. They are the Administrator's alone, her menu
  offers neither, and nothing in it is lit on the refusal.
Note: Since T392 (flow 15, Q1) her menu's Curriculum group is Curricula, EPAs, Activity types and Entrustment scales:
  Curriculum adoptions is gone, and its address lands on Curricula. The menu the Actual below lists predates it.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Her menu: Home; People: Invitations, Trainees, Assessors,
  Users; Curriculum: Curricula, EPAs, Activity types, Entrustment scales; Reviews: Decisions due, Committee reviews,
  Decision panels, Entrustment decisions; Access and audit: SSO mappings, Audit log; My data rights.
  /admin/institutions and /admin/jobs each went to /access-denied: "Your role (Institutional admin) does not open this
  page.", "If you need it for your work, ask the platform administrator." and Go to Home; nothing lit. /admin/adoptions
  typed landed on /admin/curricula, Curricula lit.
Gap: none

### Step A.5.3 — A forged dashboard switch
Role: Trainee — Dr Anele Dlamini
Route: /dashboard/switch/{role} → /
Do: Open `/dashboard/switch/Administrator`.
Expect: She is back on her own dashboard, still acting as a Trainee. A switch to a role she does not hold changes
  nothing and says nothing (no "You are now acting as" alert), and the sidebar offers her no switch: she holds one role.
Actual (2026-12-03, full replay, wombat_scenario_r1203): /dashboard/switch/Administrator redirected to /, "Trainee ·
  Semester 2, 2026", Home lit; no "You are now acting as" alert, and the menu ("Acting as Trainee": Home to My data
  rights) offers no switch.
Gap: none

### Step A.5.4 — Addresses that do not exist
Role: Trainee — Dr Anele Dlamini
Route: /not-found → /not-found → /account/login → /not-found
Do: Type the following addresses:
  - `/portfolio/cv`;
  - `/placeholder/recent-activities`, which the Assessor's menu once linked;
  - then, signed out, `/portfolio/cv` again.
Expect: For each, the "Page not found" page: "There is no page at this address." and "Check the address, or start
  again from Home.", with Go to Home; the page does not repeat the address (T335). The address stays as typed, and the
  status is 404 (the browser's network panel) (T233).
  - `/placeholder/recent-activities` is Page not found too: the placeholder page went with the stubs (T335, flow 01).
  - Signed out, the unknown address first asks her to sign in, then shows Page not found.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Signed in, /portfolio/cv and /placeholder/recent-activities
  each answered 404 at the typed address, tab "Page not found · Wombat": "There is no page at this address.", "Check
  the address, or start again from Home." and Go to Home; no address repeated, nothing lit; 390 in 390. Signed out,
  /portfolio/cv went to /account/login?ReturnUrl=%2Fportfolio%2Fcv; signing in gave Page not found at /portfolio/cv,
  404.
Gap: none

### Step A.5.5 — Another institution's records, by id
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/institutions/{Id:int} → /admin/users/{UserId}
Do: Open the Demo Institution's page by its id. Then open the page of the dev trainee `trainee@wombat.local` by that
  account's id.
Expect: The institution stays at its address and shows "Institution unavailable", in the heading and the tab, with
  "This institution does not exist, or you cannot open it." and Go to Home, under the trail Home › Institution
  unavailable; never "You cannot open this page" (T400, Q17, R2-I20). An unknown id reads the same. The user shows
  "User unavailable" ("The user could not be found or is outside your scope."), headed and tabbed "User", under Home ›
  Users › User, with Go to Users and no Back to users (T376, P23). Neither page confirms that the record exists
  (CLAUDE.md: 404, not 403).
Note: The Demo Institution stands in for another institution only here. Its ids come from
  `SELECT "Id" FROM "Institutions" WHERE "Name" = 'Demo Institution'` and from `"AspNetUsers"`. On a host without the
  dev accounts, play the institution half only.
Actual (2026-12-03, full replay, wombat_scenario_r1203): As Prof Mbatha, /admin/institutions/1 (the Demo Institution)
  stays at its address, tab and h1 "Institution unavailable", trail Home › Institution unavailable, "This institution
  does not exist, or you cannot open it." and Go to Home; /admin/institutions/999 the same word for word. The dev
  trainee's /admin/users/cff6645e-... stays at its address, tab "User · Wombat", trail Home › Users › User (Users lit):
  "User unavailable", "The user could not be found or is outside your scope." and Go to Users, no Back to users; an
  unknown id reads the same.
Gap: none

### Step A.5.6 — Another registrar's activity, by id
Role: Trainee — Dr Anele Dlamini
Route: /activities/{ActivityId:int}
Do: Open the address of Dr Mahlangu's submitted Mini-CEX from A.2.7.
Expect: The page is headed "Activity unavailable" and reads "This activity does not exist, or you cannot open it.", with
  Go to My activities: the same page an id that does not exist shows, so nothing of the activity is shown and nothing
  tells her it exists (T101, C7).
Actual (2026-12-03, full replay, wombat_scenario_r1203): /activities/28 (Dr Mahlangu's requested Mini-CEX of A.2.7)
  stays at its address, tab "Activity unavailable · Wombat", trail Home › My activities › Activity unavailable (My
  activities lit): "This activity does not exist, or you cannot open it." and Go to My activities. /activities/99999
  reads word for word the same.
Gap: none

### Step A.5.7 — A data-rights request that is not his, by id
Role: Coordinator — Mr Pieter Smit
Route: /admin/data-rights/{Id:guid}
Do: Open the address of Dr Mahlangu's rejected request (A.1.8) with its last digit changed.
Expect: The page "Request unavailable": the tab "Request unavailable · Wombat", the trail Home › Data rights requests ›
  Request unavailable, and "This data rights request does not exist, or you cannot open it." with Go to Data rights
  requests. No alert, no "Not found", no Back to list; Data rights requests stays lit (T387, Q13, Q17; R3-U01). An
  unknown id and another institution's request read the same, word for word, so the page does not tell them apart
  (T112, S14; R3-U02).
Actual (2026-12-03, full replay, wombat_scenario_r1203): Mahlangu's rejected request (01a23ca6-5730-...-698f663f0416,
  which opens for Smit) with its last digit changed to e: tab "Request unavailable · Wombat", trail Home › Data rights
  requests › Request unavailable, "This data rights request does not exist, or you cannot open it." with Go to Data
  rights requests; no alert, no "Not found", no Back to list; Data rights requests lit. A second unknown id (d) reads
  the same. No other institution holds a request.
Gap: none

### Step A.5.8 — The error page
Role: Trainee — Dr Anele Dlamini
Route: /Error
Do: Type `/Error`.
Expect: Typed, no request failed: "Nothing went wrong" and "This is Wombat's error page, opened directly. No request
  failed, so there is nothing to report.", with Go to Home, no reference and no Try again. Signed out it reads the same,
  with no sign-in first: the page is open to everyone, and static (T321, T335).
Note: Outside Development a failed page load is answered here with status 500 (T321): "Something went wrong", "Wombat
  could not finish this request. Try again. If it keeps happening, send this reference to your institution's Wombat
  administrator." (signed out: "… to whoever sent you the link, or to your Wombat administrator."), the reference (the
  request's 32-character trace id, also in the log with the failure) and the time in SAST, then Try again (the failed
  address) and Go to Home. On dev the developer exception page shows instead, and a failure inside a page shows the
  error bar ("This page no longer responds; …"); `Hosting/ErrorPageFlowTests` plays the failure (states.md § System
  pages).
Actual (2026-12-03, full replay, wombat_scenario_r1203): Signed in, /Error: 200, tab "Nothing went wrong · Wombat",
  "This is Wombat's error page, opened directly. No request failed, so there is nothing to report." and Go to Home; no
  reference, no Try again. Signed out it reads the same under the signed-out bar, with no sign-in first. 390 in 390.
Gap: none

### Step A.5.9 — Dr Patel's menu offers nothing unbuilt
Role: Assessor — Dr Mohammed Patel
Route: /
Do: Read the menu.
Expect: Home and Activity inbox, then My data rights. There is no Recent activities: the flow 01 pick dropped it, and
  the nav links to no page that is not built (DESIGN.md § The NavMenu).
Actual (2026-12-03, full replay, wombat_scenario_r1203): "Acting as Assessor"; Home and Activity inbox, then My data
  rights. No Recent activities.
Gap: none

### Step A.5.10 — Mr Smit reads what waits for an assessor
Role: Coordinator — Mr Pieter Smit
Route: / → /programme/waiting
Do: Read the dashboard's "Waiting for assessors" card, then open Waiting for assessors from its foot.
Expect: The card, in the warning stripe, is badged "3 waiting, 1 overdue", and lists, oldest first, each row a link to
  its activity's page (T297):
  - Dr du Plessis's portfolio review, Awaiting review, Overdue, "With Mohammed Patel", "Waiting 8 days": Dr du Plessis
    withdrew at Step 5.27, and the request still waits (round-3-check, r6);
  - Dr Mahlangu's Mini-CEX of Step A.2.7, encounter `D−2`, Requested, not overdue, "With Fatima Khumalo", "Waiting 6
    days" (aged at Step A.2.8);
  - Dr du Plessis's CBD of Step 3.21, Requested, "With Fatima Khumalo".
  Waiting for assessors lists the same three in that order under "3 waiting, 1 overdue", each with Send a reminder and
  Reassign… (T359; neither is used here: Step A.5.15a plays Reassign… on a scratch copy).
Note: Dr Mahlangu's request from A.2.7 has waited 6 days, under the 7 that make a request overdue, so it is listed
  without Overdue. The Actual below predates T359; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Home's "Waiting for assessors" (detail-card--warning) badged
  "3 waiting, 1 overdue": "Portfolio and Logbook Review (Paediatrics) · PAED-015 · 2026-12-02, from Pieter du Plessis"
  (/activities/10), Awaiting review, Overdue, "With Mohammed Patel", "Waiting 8 days"; "Mini-CEX (Paediatrics) ·
  PAED-002 · 2026-12-01, from Nomsa Mahlangu" (/activities/28; encounter D−2), Requested, no Overdue, "With Fatima
  Khumalo", "Waiting 6 days"; "Case-Based Discussion (Paediatrics) · PAED-002 · 2026-11-28, from Pieter du Plessis"
  (/activities/9), Requested, "With Fatima Khumalo", "Waiting less than a day". Open Waiting for assessors opened
  /programme/waiting (lit), "3 waiting, 1 overdue" over the same three in that order, each with Send a reminder ("Send
  Mohammed Patel a reminder about ...") and Reassign… ("Reassign ..., now with Mohammed Patel"); none used. No mail.
Gap: none

### Step A.5.11 — Dr Botha's menu offers Programme trainees
Role: CommitteeMember — Dr Sarah Botha
Route: /
Do: Read the menu.
Expect: "Acting as Committee member", with "Switch to Assessor" under it, over Home, Programme trainees, Committee
  reviews and Decision panels, then My data rights. There is no Waiting for assessors: chasing work is not a Committee
  member's (T358, Q7).
Actual (2026-12-03, full replay, wombat_scenario_r1203): "Acting as Committee member", "Switch to Assessor" under it,
  over Home, Programme trainees, Committee reviews and Decision panels, then My data rights. No Waiting for assessors.
Gap: none

### Step A.5.12 — Dr Mokoena's menu offers no STAR review queue
Role: SpecialityAdmin — Dr Refilwe Mokoena
Route: /
Do: Read the menu.
Expect: Home, Programme trainees, Waiting for assessors, Decisions due, Committee reviews, Decision panels and
  Entrustment decisions, then My data rights (T358, R2-Menus). The STAR review queue is not restored: Entrustment
  decisions, the programme's register of STARs, takes its place (DESIGN.md § The NavMenu).
Actual (2026-12-03, full replay, wombat_scenario_r1203): "Acting as Speciality admin", no switch, over Home, Programme
  trainees, Waiting for assessors, Decisions due, Committee reviews, Decision panels and Entrustment decisions, then My
  data rights. No STAR review queue.
Gap: none

### Step A.5.13 — devadmin's menu has no System page
Role: Administrator — devadmin
Route: /
Do: Read the menu.
Expect: The grouped menu of Step 1.1, with no System item: the flow 01 pick dropped it, with its placeholder.
Actual (2026-12-03, full replay, wombat_scenario_r1203): "Acting as Administrator" over Home; Platform: Scheduled jobs,
  Audit log, SSO mappings, Data rights requests; Organisations: Institutions, Colleges; People: Users, Invitations;
  Catalogue: EPAs, Curricula, Activity types, Entrustment scales; Reviews: Decisions due, Committee reviews, Decision
  panels; My data rights. No System item.
Gap: none

### Step A.5.14 — Registrar pages Dr Zulu may not read, by address
Role: CommitteeMember — Dr Thandi Zulu
Route: /programme/trainees/{ProfileId:int} → /programme/trainees/{ProfileId:int}
Do: Type the registrar page's address with the trainee profile id of the dev trainee `trainee@wombat.local`, at the Demo
  Institution; then with Dr Ndlovu's, whose account was erased in § A.1.
Expect: Each is flow 01's Page not found, word for word: the h1 "Page not found", the tab "Page not found · Wombat",
  "There is no page at this address.", "Check the address, or start again from Home." and Go to Home, with no trail and
  nothing in the menu lit. Neither page confirms that the profile exists (T358, C2; CLAUDE.md: 404, not 403), and
  nothing of either registrar is read.
Note: The ids: `SELECT p."Id" FROM "TraineeProfiles" p JOIN "AspNetUsers" u ON u."Id" = p."UserId" WHERE u."Email" =
  'trainee@wombat.local';` and, for the erased account's profile, which no account holds, `SELECT p."Id" FROM
  "TraineeProfiles" p LEFT JOIN "AspNetUsers" u ON u."Id" = p."UserId" WHERE u."Id" IS NULL;`. On a host without the dev
  accounts, play the erased half only. The corpus holds no earlier profile of a current registrar, so a profile that is
  not the registrar's current one is covered by `GetProgrammeTraineeQueryTests` instead (round-3-check 3).
Actual (2026-12-03, full replay, wombat_scenario_r1203): By the Note's SQL the dev trainee's profile is 1 and the
  erased account's 6. /programme/trainees/1 and /6 each stay at the typed address with flow 01's page: tab "Page not
  found · Wombat", h1 "Page not found", "There is no page at this address.", "Check the address, or start again from
  Home." and Go to Home; no trail, nothing lit. For contrast /programme/trainees/3 opens Anele Dlamini's page,
  Programme trainees lit.
Gap: none

### Step A.5.15 — A reminder Wombat cannot send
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
Note: Scratch only: a lock and a cleared address are changes the story does not make (states.md § Three ways a state is
  reached, 3), on a copy of the replay's database as it stands here. No page edits an account's address, so clear Dr
  Patel's after Mr Smit's list has been read: `UPDATE "AspNetUsers" SET "Email" = NULL, "NormalizedEmail" = NULL WHERE
  "Email" = 'patel@kgk.wombat.local';`. The flow 06 boards play the second refusal on Dr Zulu's Mini-CEX, which Step
  3.33 completed; the portfolio review is the request still with a named assessor whose address can be cleared.
Actual (2026-12-03, full replay, scratch wombat_scenario_r1203_s1): The state after A.5.14 dumped as
  scenario-r1203-pre-a515, restored into wombat_scenario_r1203_s1, on :5187 with the log sender (dropped after). Smit's
  Waiting for assessors read first (three rows). devadmin's Lock out… on Dr Khumalo: "Lock out Fatima Khumalo?" naming
  her 2 waiting requests, the oldest since 2026-11-27 18:08 SAST; Lock out Fatima Khumalo. On the stale list, Send a
  reminder on du Plessis's CBD opened "Send Fatima Khumalo a reminder?" (focus on Don't send), quoting "Pieter Smit
  sent you a reminder: Case-Based Discussion (Paediatrics) from Pieter du Plessis"; Send the reminder: "Not sent.
  Fatima Khumalo's account is deactivated, so Wombat sends Fatima Khumalo no email. The request still waits." above the
  table, focused; re-read, both Khumalo rows read "No reminder: Fatima Khumalo's account is deactivated.". Reactivate
  user; Patel's address cleared by the Note's UPDATE (1 row). The portfolio review, Send the reminder: "Not sent.
  Mohammed Patel has no email address in Wombat. Ask your institutional admin to add one." in the same place, focused;
  that row then reads "No reminder: Mohammed Patel has no email address in Wombat.", and Khumalo's rows offer Send a
  reminder again. ActivityReminders still 1 row; activities 9, 10 and 28 keep their UpdatedOn; the scratch log holds no
  reminder mail (its one Stub email is Khumalo's lock mail).
Gap: none (E1 not exercised: nobody here opted out)

### Step A.5.15a — Dr Mokoena reassigns Dr Mahlangu's Mini-CEX to Dr Zulu
Role: SpecialityAdmin and Assessor — Dr Refilwe Mokoena and Dr Thandi Zulu
Route: /programme/waiting → /activities/{ActivityId:int} → /activities/inbox
Note: Scratch only, as A.5.15: the story keeps the request with Dr Khumalo. A choice the nominee gate refuses (a
  person locked out after the picker was read) is refused in the dialog in the gate's words; `ActivityMoveNoticeTests`
  (T359) holds it, with the history row and the three mails. The wait restarts from the reassignment
  (CUSTOMIZATION.md § Reassigning a waiting request).
Do: On a scratch database (A.5.15's Note, a fresh copy), Dr Mokoena opens Waiting for assessors and chooses Reassign…
  on Dr Mahlangu's Mini-CEX of Step A.2.7. She presses Reassign with nobody chosen; then chooses Thandi Zulu, types the
  note "Dr Khumalo is on leave until February." and presses Reassign. She opens the Mini-CEX from its row and reads its
  history. Dr Zulu, acting as Assessor, opens her Activity inbox.
Expect: Each row's Waiting cell ends with Send a reminder, then Reassign… (an outline button, named "Reassign ‹the row's
  link›, now with ‹assessor›"). On the Mini-CEX, Reassign… opens "Reassign this request from Fatima Khumalo?": "Mini-CEX
  (Paediatrics) · PAED-002 · `D−2` from Nomsa Mahlangu waits for Fatima Khumalo. Whoever you choose has it in their
  Activity inbox, and its wait starts again. Fatima Khumalo and Nomsa Mahlangu are emailed too." The focus is on the
  Assessor picker (Choose…, then KGK's active assessors by surname, Fatima Khumalo left out). Under it is Note
  (optional), "Kept in the request's history, which the registrar reads. Not in any email.", then Keep it with Fatima
  Khumalo and Reassign (T359).
  - Reassign with nobody chosen: "Choose who has it instead." under the picker, the dialog open, nothing sent.
  - Reassign with Thandi Zulu: the dialog closes, and above the table, with the focus: "Reassigned. It is now with
    Thandi Zulu, in their Activity inbox, and its wait starts again. Fatima Khumalo is no longer named on it." The list
    is read again: the Mini-CEX's row reads "With Thandi Zulu", "Less than a day", with no "Reminded …" line and Send a
    reminder offered; the heading still counts 3 waiting.
  - The Mini-CEX's status card names Thandi Zulu. Its history ends with Reassign, "Fatima Khumalo → Thandi Zulu",
    Refilwe Mokoena and the time, then the note row "Note: Dr Khumalo is on leave until February."
  - Three mails (tags activity), none quoting the note: zulu@kgk.wombat.local, "Refilwe Mokoena asks you: Mini-CEX
    (Paediatrics) · PAED-002", "Refilwe Mokoena reassigned a Mini-CEX (Paediatrics) to you on `D` at ‹time› SAST. It is
    Requested, in your Activity inbox.", with "Your moves on it: Complete or Decline."; khumalo@kgk.wombat.local,
    "Mini-CEX (Paediatrics) · PAED-002 is no longer with you", with no link; mahlangu@kgk.wombat.local, "Your Mini-CEX
    (Paediatrics) · PAED-002 is now with Thandi Zulu", linking the Mini-CEX.
  - Dr Zulu's Activity inbox lists the Mini-CEX from Nomsa Mahlangu, waiting less than a day.
Actual (2026-12-03, full replay, scratch wombat_scenario_r1203_s2): A fresh copy of scenario-r1203-pre-a515 on :5187
  (the log sender; dropped after). Each Waiting cell ends with Send a reminder, then Reassign… (btn-outline, named
  "Reassign Mini-CEX (Paediatrics) · PAED-002 · 2026-12-01, from Nomsa Mahlangu, now with Fatima Khumalo"). The dialog
  "Reassign this request from Fatima Khumalo?": "Mini-CEX (Paediatrics) · PAED-002 · 2026-12-01 from Nomsa Mahlangu
  waits for Fatima Khumalo. Whoever you choose has it in their Activity inbox, and its wait starts again. Fatima
  Khumalo and Nomsa Mahlangu are emailed too."; the focus on the Assessor picker (Choose…, Sarah Botha, David Naidoo,
  Mohammed Patel, Thandi Zulu; no Fatima Khumalo); Note (optional) "Kept in the request's history, which the registrar
  reads. Not in any email."; Keep it with Fatima Khumalo and Reassign. Nobody chosen: "Choose who has it instead."
  under the picker, the dialog open. Thandi Zulu with the note: the dialog closed, "Reassigned. It is now with Thandi
  Zulu, in their Activity inbox, and its wait starts again. Fatima Khumalo is no longer named on it." above the table,
  focused; the row now "Thandi Zulu", "Less than a day", Send a reminder offered, no "Reminded …"; still "3 waiting, 1
  overdue". The Mini-CEX: "With Thandi Zulu since 2026-12-03 18:30 SAST."; history ends "Reassign | Fatima Khumalo →
  Thandi Zulu | Refilwe Mokoena | 2026-12-03 18:30 SAST" then "Note: Dr Khumalo is on leave until February.". Three
  Stub emails in the log: "Refilwe Mokoena asks you: Mini-CEX (Paediatrics) · PAED-002" (activity-request), "Mini-CEX
  (Paediatrics) · PAED-002 is no longer with you" and "Your Mini-CEX (Paediatrics) · PAED-002 is now with Thandi Zulu"
  (activity-reassigned); the note in no log line (the log sender names no address, so the readers are the subjects').
  Dr Zulu's inbox (as Assessor): the Mini-CEX from Nomsa Mahlangu, "Less than a day".
Gap: none

### Step A.5.15b — Dr Mahlangu names another assessor once hers is locked out
Role: Trainee and Administrator — Dr Nomsa Mahlangu and devadmin
Route: /activities/{ActivityId:int} → /admin/users/{UserId} → /activities/{ActivityId:int} → /admin/users/{UserId}
Note: Scratch only. An erased assessor is the case T412 was filed for. The erasure renames the nominee to the
  pseudonym, which NomineeDirectory never lists, so the card reads "Someone no longer in Wombat can no longer be named …".
  `ActivityMoveNoticeTests` (T412) holds the author's two cases.
Do: On A.5.15a's scratch database, Dr Mahlangu opens the Mini-CEX. devadmin locks Dr Zulu out (Lock out…, then Lock out
  Thandi Zulu). Dr Mahlangu reloads the Mini-CEX, chooses Fatima Khumalo under Name another assessor and presses
  Reassign. devadmin then reactivates Dr Zulu (Reactivate user).
Expect: Before the lock the page offers Dr Mahlangu no way to name anyone else: Thandi Zulu can still be named, so only
  staff can reassign it, and she can cancel it (T412). After the lock, under the status card, a card "Name another
  assessor": "Thandi Zulu can no longer be named as assessor on this request. Choose someone else; they have it in their
  Activity inbox at once.", the Assessor picker (Thandi Zulu not offered), Note (optional) and Reassign. Reassign with
  Fatima Khumalo: at the top of the page, with the focus, "Reassigned. It is now with Fatima Khumalo, in their Activity
  inbox, and its wait starts again. Thandi Zulu is no longer named on it." The card is gone, the status card names
  Fatima Khumalo, and the history ends with Reassign, "Thandi Zulu → Fatima Khumalo", Nomsa Mahlangu. One mail:
  khumalo@kgk.wombat.local, "Nomsa Mahlangu asks you: Mini-CEX (Paediatrics) · PAED-002", "Nomsa Mahlangu reassigned a
  Mini-CEX (Paediatrics) to you on `D` …". Dr Zulu is locked out, so she is not mailed, and Dr Mahlangu made the change.
Actual (2026-12-03, full replay, scratch wombat_scenario_r1203_s2): On A.5.15a's scratch. Before the lock Dr Mahlangu's
  Mini-CEX reads "With Thandi Zulu since ..." and "Nothing for you to do. You can cancel the request until Thandi Zulu
  acts on it.", only Cancel request…; no Name another assessor. devadmin locked Dr Zulu. Reloaded: "Name another
  assessor": "Thandi Zulu can no longer be named as assessor on this request. Choose someone else; they have it in
  their Activity inbox at once.", the Assessor picker (Botha, Khumalo, Naidoo, Patel; no Zulu), Note (optional),
  Reassign. Fatima Khumalo, Reassign: "Reassigned. It is now with Fatima Khumalo, in their Activity inbox, and its wait
  starts again. Thandi Zulu is no longer named on it." at the top, focused; the card gone; "With Fatima Khumalo since
  2026-12-03 18:31 SAST."; history ends "Reassign | Thandi Zulu → Fatima Khumalo | Nomsa Mahlangu". One Stub email,
  "Nomsa Mahlangu asks you: Mini-CEX (Paediatrics) · PAED-002". devadmin then reactivated Dr Zulu.
Gap: none

### Step A.5.16 — Mr Smit looks for registrars with nothing filed
Role: Coordinator — Mr Pieter Smit
Route: / → /programme/trainees
Do: On Home, choose Open in Programme trainees under "Nothing filed in 30 days".
Expect: Home's "Nothing filed in 30 days" reads "Every current registrar has filed something in the last 30 days.": the
  two current registrars, Dr Dlamini and Dr Mahlangu, were admitted in this sitting, and a registrar admitted less than
  30 days ago is not listed (E5). Programme trainees opens with Nothing filed in 30 days ticked and Programme trainees lit. Nobody
  matches, so the heading reads "0 of 2 current registrars", and under it "No registrar matches these filters.",
  "Nothing filed in 30 days." and Clear filters (review 33).
  A registrar is listed only once admitted at least 30 days before and with nothing filed since `D−30`: a draft is not
  filed, and a recorded MSF is. The heading then takes the count's own form, singular or plural: "1 of 2 current
  registrars has filed nothing in 30 days", "2 of 2 current registrars have filed nothing in 30 days" (D9).
Note: Dr Molefe has completed, Dr du Plessis has withdrawn and Dr Ndlovu has been erased, so two registrars are current.
  A replay played over more than 30 days lists those with nothing filed since `D−30`, and its heading reads the count's
  form above.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Home's "Nothing filed in 30 days" reads "Every current
  registrar has filed something in the last 30 days." Open in Programme trainees opened /programme/trainees?filed=true,
  Programme trainees lit, "Nothing filed in 30 days" ticked; "0 of 2 current registrars" (focused), "No registrar
  matches these filters.", "Nothing filed in 30 days." and Clear filters.
Gap: none

## A.6 — Platform operations

### Step A.6.1 — devadmin maintains the institution record
Role: Administrator — devadmin
Route: / → /admin/institutions → /admin/institutions/{Id:int}
Do: Open Institutions from the nav. Read the list, open KGK, set its contact email to
  `paediatrics@kgk.wombat.local`, and save.
Expect: The list, subtitled "The institutions that hold Wombat's people and records.", holds the Demo Institution and
  Kgosi Kgari Teaching Hospital. Each row shows its short code, contact email, status (Active) and the day it was
  created, with an Edit named for it; Create institution heads the page. KGK's record is headed and tabbed by its name,
  with "KGK · Active" under the heading and no Back link: the trail Home › Institutions › Kgosi Kgari Teaching Hospital
  is the way back (T400, R2-I02, R3-I12). It offers Name, Short code and Contact email, then Cancel and Save. Saving
  says "Kgosi Kgari Teaching Hospital saved. Its contact email is now paediatrics@kgk.wombat.local.", which takes the
  focus. Status reads Active, "A new invitation can name it.", with Deactivate…, in a section of its own; there is no
  Active box.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Institutions from Organisations, lit; subtitle "The
  institutions that hold Wombat's people and records."; Create institution in the header; columns Name, Short code,
  Contact email, Status, Created, Actions: Demo Institution (DEMO, admin@demo.local, Active, 2026-12-03) and Kgosi
  Kgari Teaching Hospital (KGK, paeds-admin@kgk.wombat.local, Active, 2026-12-03), each Edit named for it. KGK's: tab
  and h1 the name, "KGK · Active", trail Home › Institutions › Kgosi Kgari Teaching Hospital, no Back link, no
  checkbox; Name *, Short code *, Contact email ("Optional."), Cancel and Save; Status: Active, "A new invitation can
  name it.", Deactivate…. Its dialog "Deactivate Kgosi Kgari Teaching Hospital?" (focus on Cancel) closed by Escape and
  by Cancel, the focus back on Deactivate…; never confirmed. Saved: "Kgosi Kgari Teaching Hospital saved. Its contact
  email is now paediatrics@kgk.wombat.local." took the focus; still Active. 390 in 390 (nothing in main under 44 px)
  and 768 in 768.
Gap: none

### Step A.6.2 — devadmin reads the system health card
Role: Administrator — devadmin
Route: /
Do: Read Home's System health and Accounts cards.
Expect: System health's three lines, in this order, each its state as a word on a badge, with no coloured dot and no
  task id (T400, R3-H01): Database reads OK, "The database answers."; Mail reads OK, "Mail is sent. Last sent
  ‹YYYY-MM-DD hh:mm› SAST; none waiting; none dropped in the last 24 hours." on an SMTP server (the sink; with the log
  sender, Not configured, "Mail is written to the log, not sent."); Scheduled jobs reads OK, "All 8 jobs last succeeded." (A.2.4 ran the weekly digest, the last
  never run). Accounts reads 24, every account but an erased one: Step 1.11's 11 and the fourteen people Act 2
  registered, 25, less Dr Ndlovu's, erased in A.1.12. Under it, "Every account Wombat holds but an erased one." and
  "None is locked.". Scheduled jobs and Users are buttons in the cards' footers.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Home's System health in order, each its word on a badge
  (badge-completed), no dot, no task id: Database OK, "The database answers."; Mail OK, "Mail is sent. Last sent
  2026-12-03 18:12 SAST; none waiting; none dropped in the last 24 hours." (the sink); Scheduled jobs OK, "All 8 jobs
  last succeeded.". Accounts "24 accounts", "Every account Wombat holds but an erased one.", "None is locked.";
  Scheduled jobs and Users are outline buttons in the footers.
Gap: none

### Step A.6.3 — Prof Mbatha edits her own institution
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: / → /admin/institutions/{Id:int} → /
Do: From Home, press Open Kgosi Kgari Teaching Hospital. Set its contact email to `hod.paediatrics@kgk.wombat.local`
  and press Save changes. Read Status, then press Cancel.
Expect: The contact email starts at `paediatrics@kgk.wombat.local`, A.6.1's save. Above the form, focused: "**Kgosi Kgari
  Teaching Hospital saved.** Its contact email is now hod.paediatrics@kgk.wombat.local." (T376, I02). Status reads
  "Active", read out, over "Set by a Wombat administrator.": there is no Active box and no Deactivate, because an
  institution's state is the Administrator's alone (T302). There is no Back link; Cancel leads to `/`, whose Your
  institution card reads Contact email hod.paediatrics@kgk.wombat.local. SQL:
  `SELECT "Id","ContactEmail","IsActive" FROM "Institutions" WHERE "ShortCode"='KGK'` gives
  `2|hod.paediatrics@kgk.wombat.local|t`.
Note: Correcting the contact email is 2 presses and 1 field from Home (Open Kgosi Kgari Teaching Hospital, the email,
  Save changes), at 1280 and at 390.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Home's "Your institution" card (Contact email
  paediatrics@kgk.wombat.local, Status "Active" over "Set by a Wombat administrator.") ends with Open Kgosi Kgari
  Teaching Hospital. Its page: trail Home › Kgosi Kgari Teaching Hospital, the email starting at A.6.1's, Status as
  text, Cancel and Save changes; no box, no Deactivate, no Back link. Saved hod.paediatrics@kgk.wombat.local: "Kgosi
  Kgari Teaching Hospital saved. Its contact email is now hod.paediatrics@kgk.wombat.local." (first sentence bold) took
  the focus. At 390 nothing sideways, nothing in main under 44 px. Cancel led to /, whose card reads
  hod.paediatrics@kgk.wombat.local. (SQL in the outcome state.)
Gap: none

### Step A.6.4 — Prof Mbatha locks Dr Patel out
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/users → /admin/users/{UserId}
Do: With Dr Patel signed in on another browser, open his account and read Lockout, under Sign-in and access. Press
  Lock out…, read the dialog and press Keep access. Then press Lock out… again and Lock out Mohammed Patel.
Expect: Before the lock, Lockout reads "Locking out the user prevents sign-in immediately. Until they are reactivated:",
  then only what applies to him, an Assessor (T376, Q17):
  - "They are sent no activity reminders or weekly digests.";
  - "They cannot be named as an activity's assessor.";
  then "Their records stay as they are, and a review or feedback campaign already under way can still be finished.
  Reactivating clears the lockout." (T284), and an outline Lock out…, named "Lock out Mohammed Patel". There is no
  Pending invitations card.
  - **The dialog** (T264, Q5), "Lock out Mohammed Patel?": "Mohammed Patel can no longer sign in, and any open session
    ends within a minute. Until they are reactivated:", the same two lines, then a warning: "**1 request is waiting for
    Mohammed Patel**, since `D−8` hh:mm SAST. It stays with them; it does not move to anyone else, and no reminder is
    sent about it.", over its row "Pieter du Plessis · Portfolio and Logbook Review (Paediatrics) · PAED-015 · waiting
    since `D−8` hh:mm SAST · overdue" (F6); then the records sentence. Keep access, which has the focus, and Lock out
    Mohammed Patel.
  - **Keep access** closes it and locks nothing; the focus returns to Lock out….
  - **Once locked**, in Lockout, focused: "**Mohammed Patel is locked out.** Any open session ends within a minute." His
    Status reads the Locked out badge, with its lock icon; Lockout reads "This user is currently locked out and cannot
    sign in." and offers Reactivate user. On Users his Status reads Locked out.
  - **The mail** (T411): patel@kgk.wombat.local is emailed once, at the lock (Keep access sends nothing), "Your Wombat
    account is locked": "An administrator locked the Wombat account for patel@kgk.wombat.local on `D`. You cannot sign in
    until an administrator unlocks it, and every session you had open has ended." and "Your records are kept as they
    are. If you think this is a mistake, ask your Wombat administrator.", with no button and no reason; tags account,
    locked. Reactivating (A.6.7) sends nothing.
Note: Locking out and reactivating is 3 presses (Lock out…, Lock out Mohammed Patel, Reactivate user), at 1280 and at 390.
  The Actual below predates T411; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Dr Patel first signed in on a second browser, on his inbox.
  "Manage Mohammed Patel": Lockout "Locking out the user prevents sign-in immediately. Until they are reactivated:",
  only "They are sent no activity reminders or weekly digests." and "They cannot be named as an activity's assessor.",
  the records sentence, an outline Lock out… named "Lock out Mohammed Patel"; h2s Roles and scope, Assessor training,
  Sign-in and access (no Pending invitations). The dialog "Lock out Mohammed Patel?": the opening sentence, the two
  lines, "1 request is waiting for Mohammed Patel, since 2026-11-25 16:34 SAST. It stays with them; ..." (bold first
  part) over "Pieter du Plessis · Portfolio and Logbook Review (Paediatrics) · PAED-015 · waiting since 2026-11-25
  16:34 SAST · overdue", the records sentence, Keep access (focused) and Lock out Mohammed Patel (btn-danger). Keep
  access locked nothing, sent nothing, the focus back on Lock out…. Locked: "Mohammed Patel is locked out. Any open
  session ends within a minute." (first sentence bold) took the focus; Status the Locked out badge with its icon; "This
  user is currently locked out and cannot sign in." with Reactivate user. Mail 101 (18:16:09) → patel@, "Your Wombat
  account is locked": "An administrator locked the Wombat account for patel@kgk.wombat.local on 2026-12-03. You cannot
  sign in until an administrator unlocks it, and every session you had open has ended." / "Your records are kept as
  they are. If you think this is a mistake, ask your Wombat administrator."; no button, no reason. Harness: the script
  then stopped on an ambiguous Users locator and closed Dr Patel's browser, so for A.6.5 he was reactivated, signed in
  again and locked once more (mail 102, the second lock cycle's; two more SetUserLockout rows). Users then reads his
  Status "Locked out".
Gap: none

### Step A.6.5 — Dr Patel's session ends, and he cannot sign in
Role: Assessor — Dr Mohammed Patel
Route: /account/session-ended → /account/login
Do: Wait up to a minute on the page he had open, then sign in.
Expect: The tab leaves for the sign-in page, which says "Your session has ended. Sign in again.", an information
  notice. Signing in is refused: "Invalid email or password." (T287).
  The address is the bare `/account/login` (only `returnUrl` follows it), the notice travelling in a one-time cookie
  (T341); a reload shows the plain page.
Note: A locked account, locked by an administrator or by wrong passwords, is refused in a wrong password's words, so the
  page says nothing about which accounts are locked (T287, in T339). The Actual below is the T403 replay's, before T341;
  the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): The second browser's inbox left 57 s after the (second) lock
  for the bare /account/login?returnUrl=%2Factivities%2Finbox: alert-info "Your session has ended. Sign in again."; a
  reload shows the plain page. His password: tab "Error: Sign in · Wombat", "Invalid email or password.", nothing about
  a lock.
Gap: none

### Step A.6.6 — Dr Patel cannot be named as an assessor while locked
Role: Trainee — Dr Anele Dlamini
Route: /activities/new → /activities/new?type=mini_cex_cpsa
Do: Start a Mini-CEX (Paediatrics) and open its assessor list. Then leave without saving.
Expect: KGK's other assessors are listed (Dr Zulu, Dr Naidoo, Dr Botha and Dr Khumalo), but not Dr Patel, and never
  herself (T102). Nothing is saved.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Mini-CEX (Paediatrics): the Assessor list offers Sarah Botha,
  Fatima Khumalo, David Naidoo and Thandi Zulu (each with the address), not Dr Patel, not herself. Left by Home;
  nothing written.
Gap: none

### Step A.6.7 — Prof Mbatha reactivates Dr Patel
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/users/{UserId}
Do: Press Reactivate user.
Expect: One press, no dialog (Q5). In Lockout, focused: "Mohammed Patel is reactivated and can sign in again." His Status
  reads Active, and Lockout lists his two lines again with Lock out…. Roles and scope lists Assessor with Remove….
Actual (2026-12-03, full replay, wombat_scenario_r1203): Reactivate user, one press, no dialog: "Mohammed Patel is
  reactivated and can sign in again." took the focus, in Lockout; Status Active; Lockout lists his two lines with Lock
  out…; Roles and scope lists Assessor with Remove…. No mail (102 stays the last).
Gap: none

### Step A.6.8 — Dr Patel signs in again
Role: Assessor — Dr Mohammed Patel
Route: /account/login → /
Do: Sign in with his own password.
Expect: He lands on his Assessor dashboard. "Waiting for you", in the warning stripe, is badged "1 waiting, 1 overdue"
  and lists Dr du Plessis's Portfolio and Logbook Review, from Pieter du Plessis, Awaiting review with Overdue beside
  it, "Waiting 8 days", as his inbox lists it, "8 days" over "since `D−8` … SAST" (T297, T335, T350). Recent decisions
  lists the four he decided on `D`, the self-assessment's sign-off among them (Step 3.17a, T170). Dr Dlamini's
  assessor list names him again (checked at A.7.1).
Actual (2026-12-03, full replay, wombat_scenario_r1203): Signed in he lands on /, "Assessor · Semester 2, 2026".
  "Waiting for you" "1 waiting, 1 overdue": "Portfolio and Logbook Review (Paediatrics) · PAED-015 · 2026-12-02", from
  Pieter du Plessis, Awaiting review, Overdue, "Waiting 8 days", Open Activity inbox; the inbox lists it "8 days" over
  "since 2026-11-25 16:34 SAST". Recent decisions: Dr Dlamini's Mini-CEX (PAED-012), Dr Molefe's Self-Assessment and
  Learning Plan (Signed off), Dr Molefe's DOPS (PAED-001), Dr Mahlangu's DOPS (PAED-002), each 2026-12-03, with All
  your decisions.
Gap: runbook-wrong (T170), fixed in the appendix's commit: the Expect counted three decisions; Step 3.17a's sign-off of
  the self-assessment makes four

### Step A.6.9 — devadmin opens his own account
Role: Administrator — devadmin
Route: /admin/users → /admin/users/{UserId}
Do: Find his own account in Users (type "devadmin" in Name or email and press Show) and open it.
Expect: The page's subtitle reads "Your own account: your roles and how you sign in." A note says it is his own
  account, so he cannot change its roles, lockout or password here, and another administrator can change his roles or
  lockout. It links to Change password on his own account. No Remove…, Add a role…, Password or Lockout is offered
  (T278), and no Pending invitations card (T376, Q9). Sign-in and access holds only Institutional sign-in: "No
  institutional sign-in is linked. Demo Administrator signs in with an email and a password." On Users his row reads Institution "Global (no institution)",
  Roles Administrator and Scope "—" (U14).
Actual (2026-12-03, full replay, wombat_scenario_r1203): Users, "devadmin", Show: "Demo Administrator
  devadmin@wombat.local | Global (no institution) | Administrator | — | Active | Manage". Manage: "Demo Administrator",
  subtitle "Your own account: your roles and how you sign in.", the note "This is your own account, so you cannot
  change its roles, lockout or password here. Another administrator can change your roles or lockout. Change your
  password from your account." with "Change your password"; Roles and scope lists Administrator with no Remove… or Add
  a role…; Sign-in and access holds only Institutional sign-in: "No institutional sign-in is linked. Demo Administrator
  signs in with an email and a password." No Password, Lockout or Pending invitations card.
Gap: none

### Step A.6.10 — The health endpoint
Role: Anonymous — the uptime monitor
Route: /health
Do: Request `/health` without signing in.
Expect: Status 200 with the body "Healthy". The check includes the database (T097), and the body stays terse because
  the endpoint is public.
Actual (2026-12-03, full replay, wombat_scenario_r1203): Without cookies: HTTP 200, text/plain, body "Healthy",
  Cache-Control "no-store, no-cache", with the CSP and nosniff headers.
Gap: none

## A.7 — Narrow viewports and accessibility

At 390 × 844 px, every page meets the rules of DESIGN.md § Layout grid and § Table system:
- The phone bar shows the brand, "Acting as" and the role (none without a role), and Menu. Menu opens the menu over the
  page: the role head and its switch, the list with 44px rows, and at its foot the person's name and Sign out. Close
  folds it, and following a link folds it too.
- A page under a list shows its trail as one 44px link back to its parent.
- The page keeps a 16px gutter and never scrolls sideways; a wide table scrolls inside its own container.
- Cards and dashboard tiles stack in one column, and forms stack their fields.
- Every button and link is at least 24px tall (T086).

Each step below names only what is particular to its pages.

### Step A.7.1 — Dr Dlamini files a Mini-CEX with the keyboard alone
Role: Trainee — Dr Anele Dlamini
Route: /activities/new → /activities/new?type=mini_cex_cpsa → /activities/{ActivityId:int}
Do: At desktop width, using only Tab, Shift+Tab, the arrow keys, Space and Enter, file a Mini-CEX (Paediatrics):
  - choose the type in the picker and press Submit with the form empty;
  - on the draft that opens, choose an EPA the list offers, Dr Patel as assessor, the encounter on `D−20`, the setting
    Ward, a presenting problem and the complexity Moderate;
  - then submit it.
Expect: Focus follows the page's order. On the picker, Tab reaches Mini-CEX (Paediatrics) under Rated by an assessor,
  and Enter opens its form. There the order is the seed's: EPA, Assessor, Date observed, Clinical setting, Presenting
  problem, Case complexity, then Submit and Save draft. Each control is labelled, and says it is required. Its help text
  is read with it (T193).
  - The focus ring is visible on every control, and never on the page heading (T048).
  - Only EPAs whose tool list names the Mini-CEX are offered (T122).
  - The empty Submit keeps the activity as a draft and opens it: the summary "Saved as a draft, but not submitted.
    Fix the 6 fields below and submit again." takes the focus, each of its lines a link to its field. The fields it
    names are marked (T127, T263, C8), and the focus is never left on the page body (T234).
  - The button reads Submit until Dr Patel is named, then Submit to Mohammed Patel.
  - Typing `D−20` announces the late-filing warning ("This encounter was 20 days ago. It can still be filed, …") from
    its live region (D15, T160), and on the draft the line above the actions adds "Filed today, 20 days after the
    encounter: it will be recorded as late."
  - Submitted, it reads "Submitted. It is now Requested. It is in Mohammed Patel's Activity inbox.", and its history
    records the filing as 20 days after the encounter.
  - patel@kgk.wombat.local is emailed the request, "Anele Dlamini asks you: Mini-CEX (Paediatrics) · PAED-002"
    (R3-A01's shape), Date observed `D−20`, linking the activity (T320, D58).
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 1280 px, keyboard only (18:18 SAST). Log an activity from
  the menu by Tab and Enter: the picker, the focus on the h1 "Log an activity" with no ring; Tab walks the "Rated by an
  assessor" links (CBD, CSR, CCA, Direct Observation, DOPS) to Mini-CEX (Paediatrics), each with the 2px rgb(45, 108,
  223) ring; Enter opened /activities/new?type=mini_cex_cpsa, the focus on the h1, no ring. Tab: "Choose another type",
  then EPA, Assessor, Date observed (three segments with the ring, then Chrome's picker button), Clinical setting,
  Presenting problem, Case complexity, Submit, Save draft; each labelled "<label> *" and aria-required, Assessor's and
  Date observed's help in aria-describedby. The EPA list offers 9 (PAED-001 to 004, 006 to 008, 012, 013). The empty
  Submit opened activity 29 as a Draft: "Saved as a draft, but not submitted. Fix the 6 fields below and submit again."
  took the focus (#refusal-summary), its six lines links to their fields; the six fields aria-invalid. On the draft, by
  keyboard from the summary's first link: PAED-002; the button read Submit until Dr Patel was named, then "Submit to
  Mohammed Patel"; 2026-11-13 typed (year, Right arrow, month, day) put "This encounter was 20 days ago. It can still
  be filed, but a filing more than 14 days after the encounter is recorded as late." in its live region
  (#observed_on-filing-notice, role status; also on a fresh form); Ward, a presenting problem, Moderate; the line above
  the actions "Filed today, 20 days after the encounter: it will be recorded as late." Submit to Mohammed Patel:
  "Submitted. It is now Requested. It is in Mohammed Patel's Activity inbox." took the focus; history "Submit Draft →
  Requested ... Filed 20 days after the encounter". Mail 103 (18:18:43) → patel@, "Anele Dlamini asks you: Mini-CEX
  (Paediatrics) · PAED-002", h1 "A request waits for you", "Date observed: 2026-11-13" (D−20), Open the Mini-CEX
  (Paediatrics) (/activities/29); From, no Reply-To, img 0, links agree; the only mail. Harness: keyboard typing into
  the presenting problem dropped characters ("A nimp for three days" stored); free text only.
Gap: none

### Step A.7.2 — Dr Patel completes it on his phone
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
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 390 px. The bar: Wombat, "Acting as Assessor", Menu (56
  px); the menu opens Home, Activity inbox, My data rights (44 px rows); following a link folds it. Home: "Waiting for
  you" "2 waiting, 1 overdue". The inbox: 390 in 390; rows stack (links 33 to 357), the review first, then "Mini-CEX
  (Paediatrics) · PAED-002 · 2026-11-13, from Anele Dlamini", each one link named for it (45 px and up), no Open
  button. Activity 29: the trail one "Activity inbox" link; "Your move. Anele Dlamini asked you on 2026-12-03 18:18
  SAST."; "Filed 20 days after the encounter: recorded as late."; her request read-only and folded ("Request", Show,
  "Filled in by Anele Dlamini, 2026-12-03"), reading Hide while open. Entrustment next: six rung radios abreast (33 to
  357); the three feedback fields. Complete, Discard changes, Decline stack full width (16 to 374), 44 px each; About
  under them. History folds into "All 2 moves". Rated 3b, three feedback fields, Complete: "Completed. 1 more waits for
  you." took the focus, then the review's row (Overdue, "Waiting 8 days, since 2026-11-25 16:34 SAST."), Open the next
  and Back to Activity inbox (16 to 374, 44 px); the completed page "Done. You completed it on 2026-12-03 18:19 SAST."
  and "Rated 3b. Credited 1 item to PAED-002.", folds nothing, no enabled control left. 390 in 390. Mail 104 (18:19:30)
  → dlamini@, "Your Mini-CEX (Paediatrics) · PAED-002 moved to Completed": "Mohammed Patel chose Complete on 2026-12-03
  at 18:19 SAST: Requested → Completed.", "Date observed: 2026-11-13", Open the Mini-CEX (Paediatrics)
  (/activities/29); none to Dr Patel.
Gap: none

### Step A.7.3 — Dr Dlamini on her phone
Role: Trainee — Dr Anele Dlamini
Route: / → /portfolio/progress → /portfolio/progress/{EpaId:int} → /activities/mine → /account/data-rights
Do: At 390 px, sign in and open her dashboard, My progress and one EPA's page from its index, My activities and My data
  rights from the menu.
Expect: The dashboard's cards stack, each Furthest short row's figure under its name. On My progress, This period, the
  index and the Entrustment panel stack: each EPA's link is a 44 px block, every cell but the link labelled by its
  column, and each Latest rating link in the panel is 44 px tall (T328); nothing scrolls sideways. The EPA's page draws
  its chart at 322 px, never scaled, with its table stacked under it (T355, T323). My activities' rows stack, each cell
  but the link and the state labelled by its column (T342), its Credit link 44 px tall. On My data rights Your requests
  stacks, each row a block with every text cell but Submitted labelled by its column (the Actions cell has none: its button is named for its row) and nothing scrolling inside it, and
  the row's Download is 44 px tall and the row's width (T387, R3-M04 at 390); each row's link or action stays
  reachable.
Note: The Actual below predates T429 (semester 2 and the year end on 31 December; no December notice); the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 390 px. The bar "Acting as Trainee" (56 px); the menu's
  rows 44 px. Home's cards stack; each Furthest short row's figure under its name ("PAED-003 — ..." over "0 of 3 this
  semester · 3 more by 2026-12-31", T429; no December notice), each name a 48 px link. My progress: This period
  ("Semester 2, 2026 ends on 2026-12-31."), "Each semester · 10 EPAs", "Once a year · 6 EPAs" and the Entrustment panel
  stack as grid rows, 356 in 356, each EPA link a 48 px block, the other cells labelled ("Semester 2, 2026", "Committee
  decides", "STAR against training year 3", "Year 3 target", "Latest rating" ...). PAED-001's page: the chart drawn at
  322 px (viewBox 0 0 322 288; the 900-wide one not drawn), never scaled, its table stacked under it (322 in 322). My
  activities: grid blocks, 356 in 356, each Credit link ("1 item") 44 px. My data rights: Your requests a grid block
  per row (306 in 306), "Type", "Status", "Answer" labelled, Submitted not, the Actions cell unlabelled, its link
  "Download the export of the Export request made 2026-12-03 18:03 SAST" 44 px and the cell's width (58 to 332).
  Nothing under 44 px in main, 390 in 390 on every page. Retaken states/data-rights--narrow.png.
Gap: none

### Step A.7.4 — Dr Molefe's record on her phone
Role: Former trainee (no role; a trainee record) — Dr Lerato Molefe
Route: / → /portfolio/progress
Do: At 390 px, sign in, read Home, and open My progress from the menu.
Expect: Home's card says that she completed her programme on `D` and links the record's four pages, as at Step 5.21
  (T252, T379), fitting the width. The phone bar shows no "Acting as", since she holds no role, and the menu holds
  Home, My progress, My committee reviews, Export portfolio and My data rights (T403, B1), then her name and Sign out at
  its foot (R3-H08). My progress
  shows her read-only record of past periods (T252), its cards fitting the width; her charts are on each EPA's page,
  not on My progress (T355).
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 390 px, as Dr Molefe (completed 2026-12-03). The bar:
  Wombat and Menu, no "Acting as" (56 px). Menu: Home, My progress, My committee reviews, Export portfolio, My data
  rights (44 px rows), then "Lerato Molefe" and Sign out at its foot; retaken
  states/home--narrow-former-trainee-menu.png. Home's one card "Your training record": "You completed your programme on
  2026-12-03.", the record's four pages as links (My progress, My authorisations "Your 15 STARs in force, ...", My
  activities, Export portfolio), nothing under 44 px, 390 in 390. My progress: "Your record of the programme you ended:
  ...", the read-only sentence, its programme card and periods, the Annexure A panel stacked (356 in 356); no chart;
  nothing under 44 px; nothing sideways.
Gap: none

### Step A.7.5 — Mr Smit on his phone
Role: Coordinator — Mr Pieter Smit
Route: / → /msf/campaigns → /msf/campaigns/{CampaignId:int} → /committee/decisions-due → /admin/data-rights
Do: At 390 px, open his dashboard, Dr Molefe's released campaign, Decisions due and the data-rights queue. On Decisions
  due, set Status to "Every status", press Show, and open By EPA.
Expect: Home's header action, Start an MSF campaign, is a row of its own below the header's rule, 44px tall and the page's
  width, and the cards stack in one column, each row's link a 44px block (T358, R2-Home k6). MSF campaigns stacks its rows
  (T323): Pieter du Plessis's first, then Dr Molefe's, each a block with every field shown under its column's name, each
  action a 44px block; nothing scrolls sideways. The campaign page keeps its gutter (T226), and its invitee table (counts by
  respondent group: the page never lists an address) fits its card. Decisions due's filters stack, with Show and Clear
  filters each 44px tall; By EPA's fold summary is 44px, and opened it reads one block per EPA; each decision is a block, its
  one action a 44px button the block's width; the pager's buttons are 44px (T364). The data-rights queue (T387, R3-Q13):
  Type and Status stack, each select 44px tall, with Show 44px under them; no Clear filters at the defaults and no
  Apply filters in the header (T328); "Requests (5)" over the five KGK rows, stacked (the queue stacks from 1100px),
  each a block with every field under its column's name and its Review 44px; no pager; nothing scrolls sideways.
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 390 px. The bar "Acting as Coordinator" (56 px). Home's
  Start an MSF campaign a row of its own (16 to 374, y155, 44 px); the cards stack (Waiting for assessors, Nothing
  filed in 30 days, Invitations nearing expiry); nothing under 44 px. MSF campaigns: grid blocks (356 in 356), du
  Plessis's Withdrawn rows first (two: act 3's harness campaign), then Lerato Molefe Released, 9, 8, each field
  labelled, each action 44 px. Campaign 1 keeps its gutter (h1 16 to 374); its invitee table counts by group (319 in
  319); no "@" on the page. Decisions due, Status "Every status", Show: the focus on "Decisions, page 1 of 2"; filters
  stack 44 px, Show 44 px; "Counts for the 15 EPAs due in 2026 S2" a 44 px fold, opened one 330 px grid block per EPA;
  each decision a grid block (356); the "review #n" links 27 px (the only controls under 44, over the 24 px floor). The
  data-rights queue: Type (y263) and Status (y363) 44 px, Show 44 px (y431); no Clear filters, no Apply filters;
  "Requests (5)" over five grid blocks (356 in 356), labelled, each Review 44 px; no pager. 390 in 390 throughout.
Gap: none

### Step A.7.6 — Dr Zulu on her phone
Role: CommitteeMember — Dr Thandi Zulu
Route: / → /committee/reviews → /committee/reviews/{ReviewId:int}
Do: At 390 px, open Committee reviews and Dr Molefe's final review.
Expect: Home's Registrars and Targets by EPA cards are one column: each registrar's name a 44px block with the training
  year and the figures under it, each EPA's name a 44px block with its cadence and its "n of 2" under it (T358, round 3
  item 21). Committee reviews stacks, a block per review, as at Step A.7.8. The review's cards stack. The evidence
  tables scroll inside their containers. Each EPA's trajectory chart is a card of its own (its section is not a card
  around it), drawn at 322 px, never scaled, its rungs and months 12 px, and fits its named region, "Rating chart for PAED-001" and the like (E1), with its table stacked under it. Nothing
  scrolls sideways (T166, T355).
  Review #7, Dr Molefe's pre-graduation review, ratified (T361, round 3): the sitting bar under the title, static
  below 641 px; the decision above the agenda; the agenda as stacked lines (a container query on its container, below
  760 px), each keeping its table roles and each cell labelled by its column; "Lerato Molefe's progress" under the
  title a 44 px target (round 3 item 20; a line's "Rating chart for …" and the chart's "Back to …'s line", the other
  links item 20 sizes, are drawn only while a line is open, so the Note checks them with the review in progress);
  the charts at 322 px. Nothing scrolls sideways. Checked at 768 px as well: the agenda still stacks, and nothing
  scrolls sideways.
Note: The board R2-Steps also draws 44 px row actions and dialogs at the foot of the screen at 390: those belong to a
  review in progress, which review #7 no longer is. states.md's "Narrow, in progress" row checks them at Steps
  4.16–4.19 and 4.24–4.25, with the chart links.
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 390 px. "Acting as Committee member" wraps, the bar 59 px.
  Home: Registrars and Targets by EPA one column, each registrar's name and each EPA's a 44/48 px block, nothing under
  44 px, 390 in 390. Committee reviews: 356 in 356, a grid block per review. Review #7: "Lerato Molefe's progress" a 44
  px target under the h1; the sitting bar static; Decision (y985) above Agenda (y1311); the agenda stacked lines (rows
  display block, role table kept, 13 rows); the other tables grid blocks (306) but the curriculum-by-semester table
  (784), which scrolls in its 306 px container; each chart at 322 px (viewBox 322), never scaled, in "Rating chart for
  PAED-001", "... PAED-010" and "... PAED-012". Nothing under 44 px, nothing sideways. At 768 the agenda still stacks
  (rows block, 410 in 410), 768 in 768, the wider tables scrolling in their 410 px containers. (At 768 the snapshot's
  self-assessment link, T170, is a 21 px text link; the Expect does not ask.)
Gap: none

### Step A.7.7 — Dr Mokoena on her phone
Role: SpecialityAdmin — Dr Refilwe Mokoena
Route: / → /committee/panels → /committee/decisions-due → /admin/entrustment-decisions
Do: At 390 px, open the dashboard, then Decision panels, Decisions due and Entrustment decisions from the menu.
Expect: Home stacks Waiting for assessors, badged "3 waiting, 1 overdue", Registrars, badged "2 registrars", and Targets
  by EPA, KGK-001 first among the EPAs neither registrar has met, by code (T358). Decision panels' list stacks, a
  block per panel (T364; T431 took Who decides each EPA away), and Decisions due reads as at Step A.7.5.
  Entrustment decisions is in the menu, lit on its page, with no trail: it is a list the menu offers (R2-Menus m5).
  It is captioned "Issued STARs (entrustment decisions) · 18 shown" (M10), and its eighteen rows stack, each a block:
  the trainee, then EPA, Level, Issued with its "review #n" link (44 px), Expires, Status and its actions (44 px). The
  revoked and superseded rows' lines wrap under them, never cut (C22). Nothing scrolls sideways.
Note: Until T358 no menu item led to Entrustment decisions for a speciality admin, and the page lit nothing, under the
  trail Home › Entrustment decisions. The Actual below predates T431; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 390 px. The bar "Acting as Speciality admin" (56 px). Home
  stacks Waiting for assessors ("3 waiting, 1 overdue"), Registrars ("2 registrars") and Targets by EPA, KGK-001 first
  ("0 of 2 registrars met in 2026", "Kgosi Kgari Teaching Hospital's own"), then PAED-002 ...; nothing under 44 px. The
  menu: Home, Programme trainees, Waiting for assessors, Decisions due, Committee reviews, Decision panels, Entrustment
  decisions, My data rights (44 px). Decision panels: one table, a grid block per panel (356 in 356): Paed Annual
  Review Panel, Speciality · Paediatrics, "4: Thandi Zulu (chair), David Naidoo, Sarah Botha, John van Rensburg
  (external)", Edit; no Who decides each EPA (T431). Decisions due reads as at A.7.5 ("review #n" 27 px). Entrustment
  decisions: lit, no trail; caption "Issued STARs (entrustment decisions) · 18 shown"; grid blocks (356 in 356), each
  "review #n" link and action 44 px; the revoked row's line ("Revoked 2026-12-03 at 17:15 SAST by Refilwe Mokoena:
  Staged on evidence about PAED-001, not PAED-002; to be decided again.") and "Superseded by STAR #18, issued
  2026-12-03." wrap under their rows (scrollWidth = clientWidth, 324). 390 in 390. (Its Trainee search field is 38 px,
  over the floor; the Expect does not ask.)
Gap: none

### Step A.7.8 — Dr Sithole on his phone
Role: SubSpecialityAdmin — Dr Kabelo Sithole
Route: / → /committee/reviews → /committee/decisions-due
Do: At 390 px, open his dashboard, then Committee reviews and Decisions due from the menu.
Expect: As for Dr Mokoena, scoped to Dr Sithole's sub-speciality: Home stacks the same three cards. The folded bar reads
  "Acting as" over "Sub-speciality admin", in two lines: the bar grows, and the role is never cut. Dr Sithole's menu
  reads as Dr Mokoena's (A.5.12), each row 44px. Committee reviews: Schedule a review is a 44px row of its own under the
  header, and each review a block (the trainee, then Panel, Period over its window, Type, State, Decision, and Open
  44px). Decisions due reads as at Step A.7.5.
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 390 px. The folded bar "Acting as" over "Sub-speciality
  admin" on two lines, the bar 59 px; nothing cut. Home stacks Waiting for assessors, Registrars, Targets by EPA;
  nothing under 44 px. His menu reads as Dr Mokoena's, 44 px rows. Committee reviews: Schedule a review a 44 px row (16
  to 374); a grid block per review (first deleted_user_82e3fade: the trainee, Panel, Period over its window, Type,
  State, Decision "None: the review was withdrawn", Open). Decisions due as at A.7.5. Nothing sideways.
Gap: none

### Step A.7.8a — Programme trainees, a registrar's page and Waiting for assessors on a phone and a tablet
Role: CommitteeMember and Coordinator — Dr Thandi Zulu and Mr Pieter Smit
Route: /programme/trainees → /programme/trainees/{ProfileId:int} → /programme/waiting → /
Do: At 390 px, Dr Zulu opens Programme trainees from the menu, then Dr Mahlangu's page; Mr Smit opens Waiting for
  assessors from the menu. Then each opens the same pages, and Home, at 768 px.
Expect: At 390 px both lists' tables stack, a block per row: each registrar's name and each activity's link a 44px
  block, every other cell under its column's name. The filter bar's fields stack, and Show and Clear filters are each
  44px tall and the row's width; so is each Send a reminder (round 3 items 22, 25). On Dr Mahlangu's page the sections
  stack, the trail is one 44px link back to Programme trainees, the header's "Export Nomsa Mahlangu's portfolio" is a
  44px row (T379), Dr Mahlangu's Mini-CEX of Step A.2.7 is listed under
  Waiting for assessors with no Send a reminder for Dr Zulu, and each trajectory chart is drawn at 322 px, never scaled,
  in its own named region.
  At 768 px Home's Registrars and Targets by EPA rows are one column for Dr Zulu, each figure under its name, and Mr
  Smit's cards stack in one column (round 3 item 21; the grid has one track at 900 px and below). Nothing scrolls
  sideways at either width.
Note: The flow 06 boards number this step A.7.9; Prof Mbatha's phone step already holds that number, so it is A.7.8a,
  after the speciality admins' (as Step 6.14a was placed).
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 390 px. Dr Zulu's Programme trainees: the filters stack,
  Show 308 x 44; a grid block per row, each name a 44 px link; labelled cells. Dr Mahlangu's page
  (/programme/trainees/5): the trail one link back, "Export Nomsa Mahlangu's portfolio" 358 x 44; the sections stack,
  nothing under 44 px; Waiting for assessors lists her Mini-CEX (PAED-002, 2026-12-01, "With Fatima Khumalo", "Waiting
  6 days") with no Send a reminder; her two charts at 322 px, never scaled, in "Rating chart for PAED-002" and "...
  PAED-004". Mr Smit's Waiting for assessors: the filters stack, Show 44 px; each row a grid block, each Send a
  reminder and Reassign… 44 px and the row's width (33 to 357). At 768: both lists stack in a 460 px container; Dr
  Zulu's Home (Registrars, Targets by EPA, 307 to 719) and Mr Smit's three cards in one track (307 to 719). Nothing
  scrolls sideways at either width.
Gap: none

### Step A.7.9 — Prof Mbatha on her phone
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: / → /admin/users → /admin/users/{UserId} → /admin/trainees → /admin/trainees/edit → /admin/activity-types/{ActivityTypeId:int}
Do: At 390 px, read Home, then open Users and Dr Dlamini's account, Trainees and Dr Dlamini's profile, then the KGK
  Teaching Session Log in the builder, from the menu's Activity types and its Edit, choose Preview on its Form tab, then
  Edit the form, and open its Workflow tab.
Expect: Nothing scrolls sideways on any of them (T323).
  - **Home's** three cards stack; People's counts and each card's footer link are 44 px tall, and a long contact address
    wraps (M7).
  - **Users** stacks: the filter's fields one under another, Show and Clear full width; People a block per person, the
    name over the address, then Roles, Scope, Status and Manage, 44 px (T376; until T376 the table scrolled 807 px
    in its box).
  - **Dr Dlamini's account** stacks its account line and sections: Roles and scope reads "Trainee" and "System-managed"
    apart (F-2.28b), with Add a role…; Sign-in and access's Password, Institutional sign-in and Lockout one under another,
    the password field's Show toggle 44 px tall, its buttons wrapping rather than overflowing. Her Lockout lists two
    lines: the trainee line and the reminders line. There is no Back to users.
  - **Trainees:** Current trainees is stacked, a block per row with its Edit 44 px, and does not scroll sideways (T373,
    S16); Completed and closed is stacked too, a block per ended programme, the latest end first, with its View 44 px
    (T379, T323).
  - **Dr Dlamini's profile**, "Anele Dlamini's programme", has no Back to trainees and offers "Export Anele Dlamini's
    portfolio" in its header (T379). It stacks three fields plus the last day and two triggers: Curriculum, Programme
    start date and Expected completion date, then End this programme's last day with Mark complete… and Deactivate….
  - **The builder's** five tabs sit in one row, the selected one exposed (role "tab", aria-selected; T398, Q1, T280).
    Its Form tab offers the choice of two under Show, "Edit the form" and "Preview", so the live preview is one press
    away, at the top of the page, not scrolled to (Q5); every control is 44 px. On Edit the form the outline's rows are
    as before, each with its four actions (Edit, Up, Down, Delete), but for Supervising consultant's, which reads "Shown
    when Audience is Registrars." under its meta line (Step 1.27b; T420, R2-A06).
  - **The builder's Workflow tab** (T420, R3-G03): the States and Moves tables stacked, a block a row, the row header
    the label over its key and each cell labelled ("Kind:", "Who may write the form in it:", "From:", "To:"), every
    Edit, Delete, Add state and Add move 44 px; under them "Drawn from the tables" draws the workflow top to bottom,
    since its two columns do not fit the card at 1:1, neither scaled nor scrolled; Edit as JSON closed.
Note: Since T392 (flow 15, Q1) her menu has no Curriculum adoptions, and Home's Curriculum card ends in Open Curricula;
  the menu the Actual below lists predates it. The Actual below predates T420; the next replay records its own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 390 px (390 inside: this headless Chrome draws no
  scrollbar, where the T420 replay's drew 15 px): nothing scrolls sideways on Home, Users, the user page, Trainees, the
  profile, or the builder on Form, Preview, Edit the form and Workflow, and nothing in main is under 44 px. Home: the
  three cards stacked; Invite a person, Open Users, Open Curricula and Open Kgosi Kgari Teaching Hospital 44 px,
  People's counts 58. Users: Name or email, Role and Status stacked (41 to 349, 44 px), Show and Clear full width, a
  block per person (Roles, Scope, Status labelled). Dr Dlamini's account: Roles and scope "Trainee" and
  "System-managed" apart, Add a role…; Password, Institutional sign-in and Lockout one under another, Show 44 px;
  Lockout's trainee line and the reminders line; no Back to users. Trainees: Current trainees a block per row (Dlamini,
  Mahlangu) with Edit 44 px; Completed and closed three blocks, the latest end first (deleted_user_82e3fade, Lerato
  Molefe, Pieter du Plessis), each View 44 px. Her profile (/admin/trainees/edit?id=3), "Anele Dlamini's programme", no
  Back to trainees, "Export Anele Dlamini's portfolio" in its header; Curriculum (with the superseded-11.1 line),
  Programme start date, Expected completion date, then End this programme's last day with Mark complete… and
  Deactivate…. The builder (Activity types → "Edit KGK Teaching Session Log", /admin/activity-types/24): five tabs in
  one row at y537, 44 px, Form role "tab" aria-selected true; Show offers "Edit the form" and "Preview" (44 px);
  Preview put "Live preview" at y786, the page unscrolled. Edit the form: each row's Edit, Up, Down and Delete;
  Supervising consultant's reads "Shown when Audience is Registrars.". Workflow: States and Moves stacked, a block per
  row, the label over its key ("Draft / draft"), cells labelled "Kind:", "Who may write the form in it:", "From:",
  "To:", "Who moves it:", "Checks:", "Note:", "Fields required:"; every Edit, Delete, Add state, Add move 44 px; under
  them "Drawn from the tables", drawn from the start at the top (296 x 232 at 1:1 in its 308 px card: Draft over Logged
  and Cancelled, the two end states side by side; the 530 px left-to-right and the 222 px one-column drawings hidden),
  not scaled or scrolled; Edit as JSON closed. Retaken states/activity-type-edit--workflow-narrow.png.
Gap: none (with no page scrollbar the card is 308 px, so the 296 px drawing fits and is drawn; the T420 replay's 293 px
  card drew the 222 px one)

### Step A.7.10 — Dr Kruger on his phone
Role: CollegeAdmin — Dr Anton Kruger
Route: / → /admin/epas → /admin/curricula → /admin/curricula/{Id:int}/items → /admin/curricula/{Id:int}/items/{ItemId:int} → /admin/curricula/{Id:int}/items → /admin/curricula/{Id:int} → /admin/curricula
Do: At 390 px, read Home, then open EPAs, then Curricula and the items of Paediatric EPA Curriculum 11.2. Press Edit
  PAED-001 and read its page, then leave it by Cancel. Then open Edit this version on 11.2's items, read the
  curriculum's page, and leave it by Cancel.
Expect: Nothing scrolls sideways on any of them (T323; T392, S16; T394).
  - **Home's** National catalogue card reads "Your College's specialities, EPAs, curricula and activity types. An
    institution can adopt a curriculum version once you open it.", with Specialities, EPAs, Curricula and Activity
    types, each 44 px tall (T394, Q12, Q17).
  - **EPAs, Curricula and the items** stack, a block per row, each text cell labelled, and each row's actions 44 px tall
    and named for the row ("Edit PAED-001 — Providing paediatric emergency care to children" on EPAs, "Edit PAED-001"
    and "Remove PAED-001" on the items). The EPAs carry no College cell (T394, T3). The items carry no window or weight:
    those are on an item's own page (T392, decision 1).
  - **PAED-001's page**, "Edit PAED-001 — Providing paediatric emergency care to children", subtitled "On Paediatric EPA
    Curriculum (11.2). It applies to every institution that has adopted it. Adopted by 1 institution, Kgosi Kgari
    Teaching Hospital; no registrar in training on it." (T394, Q2), sets one field a row, each control 44 px, with Save
    item on top of Cancel (T392, Q14, R3-B24 at 390). Cancel returns to the list with PAED-001's Edit focused (R3-B11).
  - **11.2's page**, "Paediatric EPA Curriculum (11.2)", reached by the items' Edit this version (T394, T4), sets one
    field a row. Its Sub-speciality is a read-out, "Paediatrics / Paediatrics" (Q19); the Open for adoption row is 44 px
    tall, with the reach "Adopted by 1 institution, Kgosi Kgari Teaching Hospital; no registrar in training on it." under
    it; and Save sits on top of Cancel. Cancel returns to Curricula.
Note: Not this step's to check: Dr Kruger's link reads "Add item". Round 3 measured the Institutional admin's "Add your
  institution's own item" beside "Items (n)" at 36 px at 390; below 641 px the build sets it at 44 px (T392, decision 2).
  No step reaches it on her phone yet; a later replay that does checks it there.
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 390 px; nothing sideways and nothing under 44 px in main on
  any page. The bar "Acting as College admin". Home's National catalogue card: "Your College's specialities, EPAs,
  curricula and activity types. An institution can adopt a curriculum version once you open it." with Specialities,
  EPAs, Curricula and Activity types, each 44 px. EPAs: grid blocks (356 in 356), columns EPA, Sub-speciality, Status,
  Actions, no College cell; each row's link named "PAED-001 — Providing paediatric emergency care to children" (45 px).
  Curricula: three blocks (Neonatology EPA Curriculum (1.0) Held back, 11.2 Open, 11.1 Open). The items
  (/admin/curricula/4/items): columns EPA, Target and decision, Minimum level, Minimum by training year, Tools,
  Actions, no window or weight; "Edit PAED-001" and "Remove PAED-001" 44 px. Edit PAED-001
  (/admin/curricula/4/items/18): "Edit PAED-001 — Providing paediatric emergency care to children", the subtitle word
  for word the Expect's; one field a row; Save item (y3346) on top of Cancel (y3414), 44 px. Cancel returned to the
  items with the focus on its Edit (#item-18-open). Edit this version (/admin/curricula/4): "Paediatric EPA Curriculum
  (11.2)"; Sub-speciality a read-out "Paediatrics / Paediatrics"; Open for adoption with its help and "Adopted by 1
  institution, Kgosi Kgari Teaching Hospital; no registrar in training on it." under it; Save (y1275) over Hold back…
  and Cancel (y1387), 44 px. Cancel returned to Curricula.
Gap: none

### Step A.7.11 — devadmin on his phone
Role: Administrator — devadmin
Route: / → /admin/jobs → /admin/jobs/runs → /admin/institutions
Do: At 390 px, open Scheduled jobs, Run history and Institutions.
Expect: Each job is a stacked block, its state, next run, Run now and Disable in view, each button 44 px (T400,
  R3-J01-390). The run-history filters stack, and its runs stack likewise, under "‹n› runs." (A.2.10's, plus each
  msf-campaign-auto-close the scheduler has run since: 22 in the T398 replay's hours; R3-R05). Institutions' rows
  stack too, KGK's contact hod.paediatrics@kgk.wombat.local (A.6.3). Nothing scrolls sideways.
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 390 px. The bar "Acting as Administrator"; Home nothing
  under 44 px. Scheduled jobs: each job a grid block (356 in 356), Schedule, Last run, Next run labelled, Run now (33
  to 106) and Disable (114 to 179), 44 px each, in view. Run history: the filters stack, Show 44 px; "21 runs." over
  grid blocks. Institutions: two grid blocks, KGK's "Kgosi Kgari Teaching Hospital KGK hod.paediatrics@kgk.wombat.local
  Active 2026-12-03 Edit". 390 in 390 on each.
Gap: none

### Step A.7.12 — The anonymous pages on a phone
Role: Anonymous — a verifier
Route: /account/login → /account/forgot-password → /portfolio/verify
Do: At 390 px, open the sign-in page and the forgot-password page. Then verify Dr Molefe's second portfolio PDF, the
  file from Step 5.23, by its hash.
Expect: The sign-in card fits the width. Every field, toggle, button and link on the sign-in and forgot pages is
  44 px tall; Sign in is full width; the h1 is 1.5rem. The verify page reads "Check whether a portfolio, a certificate
  or a data-export summary was produced by Wombat, without signing in." (T405, Q12). Its answer for Dr Molefe's newest
  export (Step 5.23) fits the width (T379, R3-V07 at 390): "Export verified." over its details in one column, First
  generated `D` hh:mm SAST, the Trainee and First exported by ids wrapping in the answer, then "People are shown by
  their Wombat user ids, never by name. The institution that issued the document can say whose they are." (M3 b), the
  hash kept on one line in its field (a text field scrolls; it does not wrap).
Note: The Actual below is the T403 replay's, before flow 20's subtitle and note (T405); the next replay records its
  own.
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 390 px, signed out. Sign-in: the email and password fields,
  Show, Sign in and "Forgotten your password?" each 44 px (41 to 349; Remember me's box 20 px, its label 44 px); Sign
  in full width; the h1 24 px (1.5rem); the card 0 to 390, 390 in 390. Forgotten password: the field, Send reset link
  and Back to sign in 44 px; h1 24 px; 390 in 390. Verify: the subtitle as quoted. Dr Molefe's newest export (Step
  5.23's kept portfolio-38538cbaac97.pdf, SHA-256 recomputed from the bytes), typed in upper case with a space after
  every 8 digits (one line in its 44 px field, scrolling, 625 in 266): "Export verified. Wombat generated this PDF: its
  content is byte for byte an export Wombat recorded." took the focus, above the form, over its details in one column:
  First generated 2026-12-03 17:35 SAST, Exported "Once", Trainee and First exported by (her user id each), Filter
  2023-01-15 to 2026-12-03, File portfolio-38538cbaac97.pdf, and the user-ids sentence; no name; the answer 16 to 374,
  358 in 358. Captured A.7.12-1 to -3.
Gap: none

### Step A.7.13 — Dr Zulu hears a populated review with a screen reader
Role: CommitteeMember — Dr Thandi Zulu
Route: /committee/reviews/{ReviewId:int}
Do: With NVDA (or Narrator) on, open Dr Molefe's final review (review #7). Walk it by headings, then by tables, then by
  regions.
Expect: The h1, "Lerato Molefe · `<P>`", is announced on arrival. The sections are h2s, in the page's order: "The
  sitting" (visually hidden), "Before the committee decides", "Decision" (above the agenda, the review being ratified),
  "Agenda", "Entrustment against Annexure A", "Multi-source feedback by EPA", "Evidence snapshot", "Rating trajectory by
  EPA" and "Appeals" (T361, T280). Below them, h3s: "Sampling concentration warnings", the decision's "Graduate
  (programme complete)", the snapshot's "The registrar's self-assessment and learning plan" (T170), each EPA group of
  the snapshot and "Not about a single EPA", and each EPA's chart.
  - Every section is a region named by its heading.
  - Each trajectory chart is announced by its EPA, and a table follows it that a screen reader reads, with one row per
    observation (T085).
  - The agenda and the evidence tables announce their column headers (stacked lines keep their table roles), and every
    row action is named for its row (T239).
  - Every badge is read as its words.
  - Nothing announces itself on arrival: on this page only a result, the decision form's quorum line and Refresh's
    status are live (round 3 item 21), and a ratified review shows none of them. Nothing is dismissible, and no
    control is unnamed (no "×", T280).
Actual (2026-12-03, full replay, wombat_scenario_r1203): No screen reader can be driven here; the DOM and roles of
  review 7 were read at 1280 px as Dr Zulu. The focus arrives on the h1 "Lerato Molefe · 2026 S2". h2s in order: "The
  sitting" (visually hidden), "Before the committee decides", "Decision", "Agenda", "Entrustment against Annexure A",
  "Multi-source feedback by EPA", "Evidence snapshot", "Rating trajectory by EPA", "Appeals", each a region named by
  it. h3s: Sampling concentration warnings, "Graduate (programme complete)", "The registrar's self-assessment and
  learning plan" (T170), each snapshot EPA group (PAED-001, 010, 012), "Not about a single EPA", each EPA's chart, each
  chart in a region "Rating chart for PAED-001" (010, 012) with its "The ratings, oldest first" table. Every table has
  column headers and row headers (the agenda "13 EPAs for 2026 S2": 4 columns, 13 row headers). No unnamed link or
  button, no "×". Badges plain words (Ratified, Decided, At or above). Nothing announces on arrival (no live region
  holds text).
Gap: runbook-wrong (T170), fixed in the appendix's commit: the Expect's h3s lacked the snapshot's self-assessment
  heading

### Step A.7.14 — Prof Mbatha's pages, checked for contrast
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /account/login → / → /account/profile → /account/profile/submit → /account/profile → /account/change-password → /admin/users/{UserId} → /admin/activity-types/{ActivityTypeId:int} → /committee/reviews → /committee/reviews/{ReviewId:int}
Do: With a contrast checker (axe, or the browser's accessibility audit), check each pair below:
  - the sign-in card;
  - the nav on its gradient, and its current item (white on the .32 fill);
  - muted text on the page background;
  - the status badges on Committee reviews (each state a badge since T364, Scheduled grey there and on Decisions due)
    and on a committee review opened from it (Dr Molefe's review 7);
  - a success alert (save My account's name, from the name in the top bar, unchanged: "Name saved.") and a danger
    alert (Change password with a confirmation that differs, which checks no password and changes nothing);
  - a password field's Show toggle, pressed (white on the action blue, 4.86:1);
  - white on the primary, danger (the dialog's Lock out Mohammed Patel: open Lock out… on Dr Patel's page, read it,
    then Keep access; T376, S22) and success (Publish in the builder, not pressed; with no draft it is unavailable,
    aria-disabled, and exempt, T398, S5) buttons, and Publish's reason beside it, "Save a draft to publish.";
  - the focus ring on white and on the page background;
  - an input's border.
Expect: Every pair meets WCAG 2.1 AA: text 4.5:1, large text 3:1, and 3:1 for a control's boundary and the focus
  ring. Muted text passes on the page background since T086, and so Publish's reason, muted text, meets 4.5:1; white on
  Publish is 5.88:1.
Note: Since 2026-09-27 (T335, flow 01; T322), `Design/ContrastTests` computes every pair from app.css's tokens, and
  DESIGN.md § Design tokens lists them. The badges and the alerts are body text on their tints (11.2:1 or more), with
  the state's colour on the edge. White (`--on-fill`) is 5.95:1 on the danger button and 5.88:1 on the success one. The
  focus ring is 4.61:1 on the page background, and an input's border 3.60:1 there. The nav's controls take
  `--nav-focus-ring`, 14.07:1 on the gradient's start.
Actual (2026-12-03, full replay, wombat_scenario_r1203): At 1280 px, ratios computed from the rendered colours (no axe
  here). Sign-in: #333 on white 12.63; Sign in white on #2D6CDF 4.86; the input border 3.80; Show pressed (aria-pressed
  true) 4.86. The nav gradient (#052767 to #3A0647): items 9.78 and 11.25; the current item white on the .32 fill 5.27
  and 6.08. Muted #686F77 on #F8F9FA 4.83. Committee reviews' badges, now present (act 4 to A.1 made them): Withdrawn
  (badge-declined) #333 on #FFF5F5 11.81, edge #B8322A; Ratified and Closed (badge-completed) #333 on #E8F5E9 11.23,
  edge #1A7340; no review is Scheduled, so no grey badge there. Review 7: Ratified, Decided, At or above, 11.23.
  Decisions due: "Revoked: re-decide" 11.81, "Not decided" 11.89, "As opportunity allows" (grey) 11.36. "Name saved."
  (My account, saved unchanged) #333 on #E8F5E9 11.23, edge #1A7340; "Your password was not changed. The password
  confirmation does not match." #333 on #FFF5F5 11.81, edge #B8322A; the invalid input's border 5.95; nothing changed.
  Lock out Mohammed Patel (btn-danger) white on #B8322A 5.95, Keep access 4.86, then Keep access: Dr Patel still
  Active. The builder (KGK Teaching Session Log, no draft): Publish btn-success, aria-disabled true, not disabled,
  white on #1A7340 5.88; "Save a draft to publish." 4.83; Save draft (primary) 4.86. Focus ring 2px #2D6CDF: 4.86 on
  white, 4.61 on the page. Every pair meets WCAG 2.1 AA.
Gap: none (the T420 replay's not-played badges are read; a grey Scheduled badge on Committee reviews has no row to
  show)

## A.8 — Back into training

A former trainee starts a second programme (D61, T374): staff admit an existing account with no running programme, which
takes the Trainee role and a new profile and keeps any other role and the ended record. Played last, because it makes
Dr du Plessis a trainee again.

### Step A.8.1 — Prof Mbatha admits Dr du Plessis to a second programme
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/users → /admin/users/{UserId} → /admin/trainees/admit → /admin/trainees
Do: Open Dr du Plessis in Users and press Admit to a programme…. Choose one of the curricula KGK has adopted, leave
  Programme start at today and Expected completion empty, and press Admit Pieter du Plessis.
Expect: His page's Roles and scope reads "Pieter du Plessis holds no role: they left the programme on …", then an
  outline "Admit to a programme…", named "Admit Pieter du Plessis to a programme" (D61). It opens Admit Pieter du
  Plessis with the subtitle "Admit an existing account into the institution's curriculum. Its other roles stay.".
  - **Who is being admitted** reads Email, Institution Kgosi Kgari Teaching Hospital, Scope (his old programme's,
    Paediatrics / Paediatrics), Roles "None" and Registered.
  - **Programme** offers Curriculum as a select starting "Choose a curriculum", over "This account holds no role, so
    choose from the curricula Kgosi Kgari Teaching Hospital has adopted. Admitting sets its scope from it.". "When you
    admit:" adds a fourth line, "Any earlier training record of Pieter du Plessis's stays as it is, readable beside the
    new one.".
  - **Admitted**, Trainees says "Pieter du Plessis admitted to the ‹curriculum›, training year 1, from `D`." He is under
    Current trainees; "Completed and closed" still lists his ended row, whose View opens the ended record unchanged.
  - **His page** now lists Trainee, "System-managed", and no Admit to a programme…. He is emailed the admission.
  - Before the admission, the same page for Dr Molefe offers it too; for Dr Dlamini (a trainee) and for Prof Mbatha's
    own account it is not offered. Typing `/admin/trainees/admit?userId=` with Dr Dlamini's id shows "Registrar not
    found".
Note: An existing account that holds other roles keeps them and its scope, and is offered only the curricula inside that
  scope (D61). Admission also takes away a Pending trainee role an institutional sign-in recorded (T377).
Actual (2026-12-03, full replay, wombat_scenario_r1203): Before the admission Dr Molefe's page offers "Admit Lerato
  Molefe to a programme"; Dr Dlamini's and Prof Mbatha's own offer none; /admin/trainees/admit?userId=<Dlamini's id>
  reads "Registrar not found" ("No registrar waiting for admission has this link.", Go to Trainees). Dr du Plessis's
  page: Roles and scope "Pieter du Plessis holds no role: they left the programme on 2026-12-01. ..." then an outline
  "Admit to a programme…" (a link, btn-outline) named "Admit Pieter du Plessis to a programme". It opened "Admit Pieter
  du Plessis", "Admit an existing account into the institution's curriculum. Its other roles stay."; Who is being
  admitted: Email, Institution Kgosi Kgari Teaching Hospital, Scope Paediatrics / Paediatrics, Roles "None", Registered
  2026-12-03; Programme: Curriculum "Choose a curriculum", "Paediatric EPA Curriculum (11.2)" (11.1 is superseded),
  over "This account holds no role, so choose from the curricula Kgosi Kgari Teaching Hospital has adopted. Admitting
  sets its scope from it."; Programme start 2026-12-03, Expected completion empty; "When you admit:" lists four lines,
  the fourth "Any earlier training record of Pieter du Plessis's stays as it is, readable beside the new one.". Admit
  Pieter du Plessis: /admin/trainees, "Pieter du Plessis admitted to the Paediatric EPA Curriculum (11.2), training
  year 1, from 2026-12-03. Expected completion 2027-12-03, derived from the curriculum window: change it under Edit."
  focused; he is under Current trainees (3 current); Completed and closed still lists his ended row, whose View opens
  the record unchanged (11.1, "Left the programme: 2026-12-01", archived). His page lists Trainee, "System-managed", no
  Admit. Mail 105 (18:27:37) → duplessis@, "You are admitted: Paediatric EPA Curriculum (11.2)": "... in training year
  1." / "If you were signed in to Wombat, you have been signed out once: ...", Sign in to Wombat.
Gap: none

### Step A.8.2 — Dr du Plessis signs in as a trainee again
Role: Trainee — Dr Pieter du Plessis
Route: /account/login → /account/login/submit → / → /portfolio/progress
Do: Sign in, then read Home and My progress.
Expect: The admission ended his open session (T279); he signs in as a Trainee. His menu is a trainee's again, with Log
  an activity, and Home and My progress read the new programme, training year 1, with nothing filed in it. The record
  of the programme he left in Act 5 is kept: its activities, reviews and profile are unchanged, and staff still read it
  from Trainees' "Completed and closed".
Actual (2026-12-03, full replay, wombat_scenario_r1203): His session, open on Home before the admission, left 48 s
  after it for /account/login?returnUrl=%2F, "Your session has ended. Sign in again." (T279). Signed in: "Acting as
  Trainee", the menu Home, Log an activity, My activities, MSF reports, My committee reviews, Export portfolio, My
  progress, My data rights. Home: "Trainee · Semester 2, 2026", "Training year 1", no target this semester or year
  ("you started part-way through it", targets from Semester 1, 2027), Needs you empty; but Recent decisions lists the
  ended programme's Mini-CEX #25 ("PAED-002 · 2026-12-02, to David Naidoo, Completed, 2026-12-03, Credits nothing"). My
  progress: "Training year 1 · Semester 2, 2026", "You started the programme on 2026-12-03. ..." and "none apply yet".
  The ended record is unchanged (A.8.1).
Gap: new-defect: a re-admitted registrar's Home lists the ended programme's activity under Recent decisions (#25,
  "Credits nothing"); the Expect reads the new programme with nothing in it. Not fixed (D61/T374's Home, not today's
  work)

## Outcome state

Replay check (2026-12-03, full replay, wombat_scenario_r1203): match. With <appendix start> = 2026-12-03 18:02:54+02:
  the five KGK requests (0,5,1) (1,3,1) (1,4,1) (2,4,1) (4,4,1); one correction (Account.LastName, Mahlngu to Mahlangu,
  by smit@kgk.wombat.local), Mahlangu reading Nomsa Mahlangu; one erasure (pseudonym equal to the user name, no email,
  name or password, no institution, lockout infinity) with 0 roles, 0 logins and 0 activities on the original id, its
  Reason "Erased with the person's data on 2026-12-03." and the note kept; the profile inactive since 2026-12-03;
  reviews (false,4,false) (true,6,false) (true,7,true); eight jobs enabled, each run once by devadmin and the digest
  twice, 0 failed today; 0 SSO mappings; du Plessis (false,true) (true,false); nobody opted out, Patel not locked; KGK
  hod.paediatrics@kgk.wombat.local and active; 0 unredacted submits. Audit: Submit 5, Withdraw 1, Approve 3, Reject 1,
  ApplyRectification 1, CompleteRectificationRequest 1, ResetUserPassword one false and one true, RunScheduledJobNow 9,
  SetUserLockout 4. Mahlangu has draft 27 and requested 28 (encounters D−3 and D−2); Dlamini's 29 is completed. The
  sink: mails 88 to 105 (18 in the appendix; two lock mails at A.6.4, the harness's re-lock). Snapshot
  recovery/scenario-r1203-post-actA.dump.

The appendix changed shared state as follows:
- Dr Ndlovu's account is erased, and the formative check-in scheduled for him at A.1.10 is withdrawn.
- KGK has five data-rights requests, each in its final state, and one correction recorded (A.1.8a).
- Dr Mahlangu's last name was saved twice (A.1.8a), and reads "Mahlangu" as before.
- Dr Mahlangu has one draft and one waiting Mini-CEX, aged by A.2.8.
- Dr Dlamini has one more completed Mini-CEX, filed 20 days after its encounter.
- Dr Khumalo's and Dr du Plessis's passwords have changed (recorded in `pwd_DO_NOT_COMMIT.txt`).
- KGK's contact email is Prof Mbatha's choice.
- Dr du Plessis is a trainee again (A.8): the Trainee role and a second, active profile beside the one he ended in Act 5.

Everything else is as the appendix found it: every job enabled, Dr Patel active, Mr Smit sent the reminder emails again,
KGK active, and no SSO mapping. Replace `<appendix start>` with the time noted before A.1.1.

The SMTP sink holds, since the app's restart in Act 6, the three digests, the three nudges, and the five data-rights
notices, one each at A.1.3 (approved), A.1.8 (rejected) and A.1.12 (erased), and two at A.1.8a (approved, completed).
Since T411 it also holds Dr Patel's lock mail from A.6.4, "Your Wombat account is locked".

It also holds the move mails (T320, D58): Step 6.16's request and 6.18's completion, A.2.7's request, A.7.1's request
and A.7.2's completion.

None is sent at a data-rights submission, a withdrawal, a download, a reminder save or a saved draft.

```sql
-- The five KGK requests. Type: 0 Access, 1 Rectification, 2 Export, 4 Erasure.
-- Status: 3 Rejected, 4 Completed, 5 Withdrawn.
SELECT "Type", "Status", count(*)
FROM "DataRightsRequests"
WHERE "InstitutionId" = (SELECT "Id" FROM "Institutions" WHERE "Name" = 'Kgosi Kgari Teaching Hospital')
GROUP BY "Type", "Status" ORDER BY 1, 2;
-- Expect (0, 5, 1), (1, 3, 1), (1, 4, 1), (2, 4, 1), (4, 4, 1).

-- A.1.8a's one correction, recorded by Mr Smit; the values are jsonb strings, read back as text.
SELECT r."TargetType", r."FromValueJson" #>> '{}' AS before, r."ToValueJson" #>> '{}' AS after, u."Email"
FROM "DataRightsRectifications" r JOIN "AspNetUsers" u ON u."Id" = r."AppliedByUserId";
-- Expect one row: 'Account.LastName', 'Mahlngu', 'Mahlangu', 'smit@kgk.wombat.local'.
SELECT "FirstName", "LastName" FROM "AspNetUsers" WHERE "Email" = 'mahlangu@kgk.wombat.local';  -- 'Nomsa', 'Mahlangu'

-- One erasure. The account keeps its id under the pseudonym, and nothing on it names him or signs him in.
SELECT e."Pseudonym" = u."UserName" AS same_pseudonym, u."Email", u."FirstName", u."LastName",
       u."PasswordHash" IS NULL AS no_password, u."InstitutionId", u."LockoutEnd"
FROM "DataRightsErasureRecords" e JOIN "AspNetUsers" u ON u."Id" = e."UserId";
-- Expect one row: true, null, '', '', true, null, and the far-future lockout.
SELECT r."Reason", r."DecisionNote" FROM "DataRightsRequests" r JOIN "DataRightsErasureRecords" e ON e."RequestId" = r."Id";
-- Expect one row: 'Erased with the person''s data on D.' (his reason scrubbed, review S1) and A.1.12's note, kept.
SELECT count(*) FROM "AspNetUserRoles" r JOIN "DataRightsErasureRecords" e ON e."UserId" = r."UserId";   -- 0
SELECT count(*) FROM "AspNetUserLogins" l JOIN "DataRightsErasureRecords" e ON e."UserId" = l."UserId";  -- 0

-- Nothing refers to his original id; his profile ended on the erasure day, under the pseudonym.
SELECT count(*) FROM "Activities" a JOIN "DataRightsErasureRecords" e
  ON a."SubjectUserId" = e."UserId" OR a."CreatedByUserId" = e."UserId";                                -- 0
SELECT p."IsActive", p."DeactivatedOn"
FROM "TraineeProfiles" p JOIN "DataRightsErasureRecords" e ON p."UserId" = e."Pseudonym";              -- false, D

-- His reviews under the pseudonym. State: 4 Ratified, 6 Final (Act 4's closed check-in), 7 Withdrawn.
SELECT r."IsFormative", r."State", r."WithdrawalReason" IS NOT NULL AS has_reason
FROM "CommitteeReviews" r JOIN "DataRightsErasureRecords" e ON r."TraineeUserId" = e."Pseudonym"
ORDER BY r."Id";
-- Act 4's annual review (false, 4) and check-in (true, 6), then A.1.10's check-in (true, 7, true).

-- Every job enabled, each run by hand in the appendix, and none failed today.
SELECT "Key", "IsEnabled" FROM "ScheduledJobDefinitions" ORDER BY "Key";                             -- eight, all true
SELECT r."Key", count(*) FROM "ScheduledJobRuns" r JOIN "AspNetUsers" u ON u."Id" = r."TriggeredBy"
WHERE u."Email" = 'devadmin@wombat.local' AND r."StartedAt" >= '<appendix start>'
GROUP BY r."Key" ORDER BY 1;                                                   -- eight keys; the digest twice
SELECT count(*) FROM "ScheduledJobRuns" WHERE "Status" = 2 AND "StartedAt" >= current_date;            -- 0

SELECT count(*) FROM "SsoGroupRoleMappings";                                                           -- 0

-- A.8: Dr du Plessis's two profiles, the one he left in Act 5 and the one he was admitted to again (D61).
SELECT p."IsActive", p."DeactivatedOn" IS NOT NULL AS ended
FROM "TraineeProfiles" p JOIN "AspNetUsers" u ON u."Id" = p."UserId"
WHERE u."Email" = 'duplessis@kgk.wombat.local' ORDER BY p."Id";                      -- (false, true), (true, false)

-- OptOutOfOptionalProcessing is gone (T387, T318): naming it is an error.
SELECT "Email", "LockoutEnd", "OptOutOfDigestEmails" FROM "AspNetUsers"
WHERE "Email" IN ('dlamini@kgk.wombat.local', 'patel@kgk.wombat.local', 'smit@kgk.wombat.local') ORDER BY 1;
-- dlamini: not opted out; patel: no lockout; smit: not opted out of the reminder emails.
SELECT "ContactEmail", "IsActive" FROM "Institutions" WHERE "Name" = 'Kgosi Kgari Teaching Hospital';
-- 'hod.paediatrics@kgk.wombat.local', true

-- The audit trail of the appendix's commands, with the data subjects' own words redacted. Earlier acts ran some of
-- these commands too (Step 3.32 ran a job by hand), so only the appendix's rows are counted.
SELECT "Action", "Success", count(*) FROM "AuditEntries"
WHERE "OccurredAt" >= '<appendix start>'
  AND "Action" IN ('SubmitDataRightsRequestCommand', 'WithdrawDataRightsRequestCommand',
    'ApproveDataRightsRequestCommand', 'RejectDataRightsRequestCommand', 'ApplyRectificationCommand',
    'CompleteRectificationRequestCommand', 'RunScheduledJobNowCommand', 'SetUserLockoutCommand',
    'ResetUserPasswordCommand')
GROUP BY 1, 2 ORDER BY 1, 2;
-- Submit 5, Withdraw 1, Approve 3, Reject 1, ApplyRectification 1, CompleteRectificationRequest 1 (the refused
-- Complete is refused on the page, before anything is sent, so it writes no row), RunScheduledJobNow 9,
-- SetUserLockout 4 (all true);
-- ResetUserPassword one false (the 10-character password) and one true.
SELECT count(*) FROM "AuditEntries"
WHERE "Action" = 'SubmitDataRightsRequestCommand' AND "SummaryJson"::text NOT LIKE '%[REDACTED]%';     -- 0
```

## Handoff

Nothing follows the appendix. Snapshot the database to `recovery/scenario-post-appendix.dump`. That snapshot, with the
screenshots under `design/baseline/appendix/`, is the end state of a full replay (T295). `coverage.md` lists what this
appendix could not play:
- the institutional sign-in against a real identity provider;
- linking an account to it;
- adding and deleting SSO group mappings, and T288's cross-institution mapping, which need a configured provider;

- the error page as a failure reaches it, which it does outside Development only;
- the five features the nav once linked as "Coming soon".
