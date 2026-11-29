# Act 1 — Day 0: institutional setup

**Scenario date:** Monday 12 January 2026. The date is narrative only: every date a step types or reads is relative to
the replay day `D` (README § The clock).

**Who acts:**
- The Administrator: the platform operator, signed in as `devadmin@wombat.local` on dev (T292). Elsewhere the bootstrap
  Administrator plays these steps.
- Dr Anton Kruger: the CPSA's CollegeAdmin, from Phase 1.C.
- Prof Nolwazi Mbatha: KGK's InstitutionalAdmin, from Phase 1.C.

**Why:** The College owns the catalogue (T091), and `PaediatricCatalogueSeeder` has already written the one it
published, v11.1 (T159). So nobody authors a catalogue here: the College checks it. An institution trains against the
catalogue only after it adopts a curriculum version. Only an Administrator can create an institution, and only an
Administrator can invite the first person to run a College or an institution. After those invitations, the College's
and KGK's own people do everything.

**Starting state:** a fresh database, started as README § How to play says. No earlier act has run. The seeders have
written:
- **The Demo world** (`DataSeeder`): the Demo College, the Demo Institution, their Internal Medicine catalogue, the
  five-level `O-R Scale` and ten generic activity types. It is ignored throughout.
- **The CPSA's catalogue** (`PaediatricCatalogueSeeder`): the College, the Paediatrics speciality and its Paediatrics
  sub-speciality, the six-rung ladder, PAED-001 to PAED-015, curriculum 11.1 with its 15 items, and the twelve `*_cpsa`
  instruments.
- **Eight dev accounts** (`DevUserSeeder`):
  - `trainee@`, `assessor@`, `committee@`, `committee2@`, `coordinator@` and `instadmin@wombat.local`, all at the Demo
    Institution;
  - `collegeadmin@wombat.local`, a CPSA CollegeAdmin that this runbook never uses;
  - `devadmin@wombat.local`, a global Administrator (T292).
- **The bootstrap Administrator**, but only where `AdminSeeder` is configured.

KGK does not exist yet. There are no invitations and no activities.

**Goal:** by the end of Day 0:
1. The Administrator has confirmed the seeded CPSA and its ladder, created KGK, and invited Dr Kruger and Prof Mbatha.
   Both have registered.
2. Dr Kruger has checked the CPSA's catalogue and changed nothing:
   - the Paediatrics speciality and its Paediatrics sub-speciality, which defaults to the ladder;
   - PAED-001 to PAED-015;
   - curriculum 11.1 and its 15 items.
3. KGK has adopted curriculum 11.1, so Act 2 can admit registrars into it.
4. Prof Mbatha has checked the twelve `*_cpsa` instruments and changed none. She has built one KGK type in the builder
   and published it: `KGK Teaching Session Log` (`kgk_teaching_log`).

## Phase 1.A — The Administrator confirms the College and its ladder

The catalogue's College-level records are the Administrator's pages: the Colleges list and the scale editor admit
nobody else.

### Step 1.1 — The Administrator signs in
Role: Administrator — the platform operator (`devadmin@wombat.local`)
Route: /account/login → /
Do: Sign in with `devadmin@wombat.local` and the dev password that `DevUserSeeder` gives it.
Expect: Home is headed "Home", with "Administrator · Semester N, YYYY" under it, naming the current semester, and its
  header offers no action. No switch is offered, in the sidebar or on Home, since devadmin holds one role. The dashboard
  has two cards (T400, R3-H02):
  - System health, three lines in this order, each its name and its state as a word on a badge, with no coloured dot
    and no task id: Database OK, "The database answers."; Mail, against the SMTP sink (README § Mail), OK, "Nothing
    sent since ‹the app's start, HH:mm SAST›; none waiting; none dropped in the last 24 hours." (once a mail has gone,
    "Mail is sent. Last sent ‹time›; …"), or with the log sender Not configured, "Mail is written to the log, not
    sent." and "To send mail, set Email__SmtpHost on the server and restart Wombat."; Scheduled jobs OK, "7 jobs last
    succeeded. weekly-coordinator-digest has not run yet: its first run is ‹next Monday› 10:00 SAST." Scheduled jobs
    is a button in the card's footer;
  - Accounts, which counts every account but an erased one: the seeded accounts, 8, or 9 where the bootstrap
    Administrator exists, over "Every account Wombat holds but an erased one." and "None is locked.", with Users a
    button in the card's footer.
  There is no Maintenance card: Curriculum progress is linked from the Curricula page's header (T335).
  The sidebar reads "Acting as Administrator", with no switch, over his menu, grouped: Home; Platform: Scheduled jobs,
  Audit log, SSO mappings, Data rights requests; Organisations: Institutions, Colleges; People: Users, Invitations;
  Catalogue: EPAs, Curricula, Activity types, Entrustment scales; Reviews: Decisions due, Committee reviews, Decision
  panels; then My data rights under a rule (DESIGN.md § The NavMenu). Home is lit. The top bar names him "Demo
  Administrator", with Sign out beside it.
Note: The sign-in page offers no institutional sign-in, because dev configures no SSO provider (appendix). The
  scheduler runs each job never run whose time fell in the last day at its first check, within 30 seconds of the first
  start, so by now seven jobs have run once; the weekly digest (Mondays at 10:00 SAST) has not, unless the replay
  starts on a Monday after 10:00 SAST or a Tuesday before it, and then the line reads "All 8 jobs last succeeded."
  The replay runs against the SMTP sink (README § Mail, T403), so Mail reads OK; Not configured is the log sender's
  line, read on a start without `smtp=keep` (Q18).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: sign-in landed on Home, tab "Home · Wombat",
  "Administrator · Semester 2, 2026", no header action, no switch; two cards (h2s System health, Accounts). System
  health, in order: Database "OK" (badge), "The database answers."; Mail "Not configured", "Mail is written to the
  log, not sent." and "To send mail, set Email__SmtpHost on the server and restart Wombat."; Scheduled jobs "OK", "7
  jobs last succeeded. weekly-coordinator-digest has not run yet: its first run is 2026-11-16 10:00 SAST."; no dot and
  no "(T0" drawn; Scheduled jobs (/admin/jobs) in the footer. Accounts "9" over "accounts" (the bootstrap
  admin@wombat.local exists), "Every account Wombat holds but an erased one.", "None is locked.", Users (/admin/users)
  in the footer. No Maintenance card. Sidebar "Acting as Administrator" over Home; Platform (Scheduled jobs, Audit
  log, SSO mappings, Data rights requests); Organisations (Institutions, Colleges); People (Users, Invitations);
  Catalogue (EPAs, Curricula, Activity types, Entrustment scales); Reviews (Decisions due, Committee reviews, Decision
  panels); My data rights; Home lit; top bar "Demo Administrator", Sign out. Sweep (900-1150 by 25, 1095-1120 each px,
  1151): one track at 900, two at 925-1099, three from 1100; the health list 544-743 px and wide to 1099, 471-479 px
  and narrow (badge beside the name over the sentences) at 1100-1112, wide from 1113 (480 px); every card's
  scrollWidth equal to its clientWidth, the page unscrolled at every width. At 390 (list 308 px), 641 (285) and 768
  (412) narrow, at 640 (558) wide, one track, nothing scrolls sideways; at 390 the footers' Scheduled jobs and Users
  are 44 px tall.
Gap: none (F-1.1a, T327 no longer occurs: three lines in words on badges, no stub, no dot, no task id; Accounts counts
  every account)

### Step 1.2 — The CPSA is among the Colleges
Role: Administrator — the platform operator
Route: /admin/colleges
Do: Open Colleges from the nav and read the list. Create nothing.
Expect: Under the subtitle "The national Colleges. Each College's admin keeps its specialities, EPAs and curricula; you
  keep the Colleges themselves." (T394, S15), the table, captioned "Every College", has two rows, each headed by the
  College's name, Active, its Created the South African day in ISO form (N2), and each offering Edit and Specialities
  named for its row ("Edit College of Paediatricians of South Africa", "Specialities of College of Paediatricians of
  South Africa"):
  - `College of Paediatricians of South Africa` (`CPSA`), described as "Constituent College of the Colleges of Medicine
    of South Africa; owns the national Paediatric EPA catalogue.";
  - `Demo College` (`DEMO-C`).
  Create college sits beside the h1 (Q20). No College is named "College of Paediatricians" alone.
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: Colleges from the nav (lit), the quoted subtitle;
  caption "Every College"; columns Name, Short code, Description, Status, Created, Actions; two rows headed (th) by
  name: College of Paediatricians of South Africa (CPSA, the description word for word, Active, 2026-11-12) and Demo
  College (DEMO-C, Active, 2026-11-12), each with Edit and Specialities named "Edit College of Paediatricians of South
  Africa" and "Specialities of College of Paediatricians of South Africa" (and Demo College's). No College named
  "College of Paediatricians" alone. Create college beside the h1 at 1024 and 1280 (no overlap, no clip). Sweep
  900-1100 by 25: the table's smallest spare 0 px, the page never scrolls sideways.
Gap: none

### Step 1.3 — The CPSA's own record
Role: Administrator — the platform operator
Route: /admin/colleges → /admin/colleges/{Id:int}
Do: Open the CPSA's Edit and read the record. Leave by Cancel without saving. Record the CPSA's id as `{CollegeId}`.
Expect: The page is "College of Paediatricians of South Africa", and so is its tab, "College of Paediatricians of South
  Africa · Wombat" (T394, S11). It is subtitled "CPSA · Active", under the trail Home › Colleges › College of
  Paediatricians of South Africa, with no Back to colleges (Q9). Under "* marks a field you must fill in.", Name, Short
  code and Description hold Step 1.2's values. Status has Active ticked, with the help "An inactive College cannot be
  named by a new invitation. Nothing else reads it: its specialities, EPAs and curricula, and every institution that has
  adopted one of its curricula, carry on as they are." (D56). Cancel, Deactivate… (an outline button that asks first)
  and Save are offered. Leaving saves nothing, and the list is unchanged.
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: Edit opened /admin/colleges/2, h1 and tab
  "College of Paediatricians of South Africa" ("… · Wombat"), subtitled "CPSA · Active", trail Home › Colleges ›
  College of Paediatricians of South Africa, Colleges lit, no Back to colleges. Under "* marks a field you must fill
  in.": Name, Short code and Description hold Step 1.2's values; Status Active ticked with the D56 help word for word.
  Cancel, Deactivate… (aria-haspopup="dialog") and Save. Cancel returned to /admin/colleges, the list unchanged.
  {CollegeId} = 2.
Gap: none

### Step 1.4 — The CPSA ladder has six rungs
Role: Administrator — the platform operator
Route: /admin/entrustment-scales → /admin/entrustment-scales/{Id:int}
Do: Open Entrustment scales and read the list. Then open Edit on `CPSA Paediatric Entrustment Scale v11.1` and read its
  levels. Leave by Cancel without saving. Record the scale's id as `{ScaleId}`.
Expect: The list has two scales: `CPSA Paediatric Entrustment Scale v11.1` at 6 levels and the Demo `O-R Scale` at 5.
  The Administrator is offered Create scale, and Edit and Delete… on each row (T394, Q11).
  The ladder's page is "CPSA Paediatric Entrustment Scale v11.1" (its tab too), subtitled "A ladder shared by every
  College and institution.", with Details and Levels as its h2s (T394, T1). Its levels, in order 1 to 6, are labelled
  `1`, `2`, `3a`, `3b`, `4` and `5`, each with its descriptor (from "Not entrusted to act…" to "Supervises others…").
  Level 3 is split, so a rung's label is not its rank: `4` is the fifth rung and `5` is the sixth. Everything that
  compares levels uses the rank. This page is the only place that shows the rank, each row headed by its Order (D32,
  S5).
  The ladder is in use (the Paediatrics sub-speciality's default, and 11.1's items), so no rung offers Up, Down or
  Remove: "Rungs can be reordered or removed only while nothing uses this scale." sits above Add level (T395, Q16).
Note: Scales are platform records (T057). Only an Administrator opens one. An InstitutionalAdmin (Step 1.22) and a
  CollegeAdmin (Step 1.15) read the list, and only an Administrator opens a scale's page (D57).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: Entrustment scales (lit), caption "Entrustment
  scales, by name", two rows, CPSA Paediatric Entrustment Scale v11.1 at 6 and O-R Scale at 5; Create scale beside the
  h1 at 1024 and 1280; on each row Edit and Delete… (aria-haspopup="dialog", named "Delete CPSA Paediatric Entrustment
  Scale v11.1"). Sweep 900-1100: smallest spare 0 px, no sideways scroll. Edit opened /admin/entrustment-scales/2, h1
  and tab "CPSA Paediatric Entrustment Scale v11.1", subtitled "A ladder shared by every College and institution.",
  h2s Details and Levels; Order 1-6 labelled 1, 2, 3a, 3b, 4, 5, from "Not entrusted to act..." to "Supervises
  others..."; no Up, Down or Remove, and "Rungs can be reordered or removed only while nothing uses this scale." above
  Add level. Cancel returned to the list unsaved. {ScaleId} = 2.
Gap: none

### Step 1.5 — Invite Dr Kruger as the CPSA's CollegeAdmin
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
    Last day `D+14`; Delivery "Being sent"; Revoke…. No Expired, not used section.
  - **The mail** (R3-I02): kruger@cmsa.wombat.local is emailed "Your Wombat invitation: College admin at College of
    Paediatricians of South Africa", tagged `invitation` and nothing else (T373, S12: the role left the tags), headed
    "Register for Wombat". It reads "You are invited to Wombat as College admin at College of Paediatricians of South
    Africa." and "Register with the link below. It is yours alone, and it works until `D+14`.", then Register for
    Wombat and the same link (`/account/register/start?token=…`). It names no inviter and has no "Questions about this
    invitation" line: the Administrator issued it (T403, Q14).
Note: Only an Administrator is offered College admin (T093). With `Email__SmtpHost` unset (the log sender), nothing ever
  reports the mail as sent. After an hour the row reads "Not delivered", with a note row under it, and offers Resend (T283). That state
  belongs to `states.md`.
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected. The list: "Invitations", the quoted subtitle,
  Invite a person beside the h1 at 1024 and 1280, "No active invitations" / "Issue an invitation to create the first
  onboarding link.". Invite a person: tab "Invite a person · Wombat", trail Home › Invitations › Invite a person,
  Invitations lit, the two quoted lines; Email starred; Role eight radios with descriptions, none chosen, no
  Administrator; no select before a role. College admin draws College alone ("College *", "Choose a College", CPSA and
  Demo College). First press: "A college is required for a college administrator." under College, the select
  aria-invalid and focused; no link. Second press: the result took the focus (#invitation-result), the quoted lead,
  "Registration link for kruger@cmsa.wombat.local", Copy link, "It works until 2026-11-26. It is shown here until your
  next action, ...", Open Invitations, the form again under "Invite the next person"; Copy link read "Link copied."
  and "Copied", the clipboard equal to the /account/register/start?token=… link. At 390 the result page does not
  scroll sideways. The row: "1 active", the quoted caption, kruger@cmsa.wombat.local, "College admin" over CPSA,
  2026-11-12 over "03:36 SAST", Last day 2026-11-26 (D+14), "Being sent", Revoke…; no Expired section. At 390 the list
  does not scroll sideways and Invite a person is 44 px tall. The log: the replay's first stub email, "(tags:
  invitation)", "Your Wombat invitation", "You are invited to Wombat as College admin at College of Paediatricians of
  South Africa.", "Register with this link; it works until 2026-11-26.", the link; no address. Of 1.5-0 to 1.5-5, only
  1.5-2 shows a registration link.
Gap: none

## Phase 1.B — The Administrator creates KGK and invites Prof Mbatha

### Step 1.6 — Create Kgosi Kgari Teaching Hospital
Role: Administrator — the platform operator
Route: /admin/institutions → /admin/institutions/new → /admin/institutions/{Id:int}
Do: Open Institutions and read the list. Then press Create institution and enter:
  - Name `Kgosi Kgari Teaching Hospital`;
  - Short code `KGK`;
  - Contact email `paeds-admin@kgk.wombat.local`.
  Save. Record KGK's id as `{InstitutionId}`.
Expect: The list, subtitled "The institutions that hold Wombat's people and records.", holds one row, the `Demo
  Institution` (`DEMO`), Active, offering Edit only. The create form, subtitled "A new institution is active from the
  moment it is saved, so its people can be invited.", reads "* marks a field you must fill in." and asks for Name *
  ("Up to 200 characters."), Short code * ("Up to 32 characters.") and Contact email ("Optional."); it has no Status
  field. An empty Save reads "Type the institution's name. The record was not saved." under Name and "Type a short
  code. The record was not saved." under Short code, each field marked and described by its refusal, and Name takes the
  focus. Save lands on KGK's own record, headed "Kgosi Kgari Teaching Hospital", with the browser tab reading "Kgosi
  Kgari Teaching Hospital · Wombat" and "KGK · Active" under the heading; "Kgosi Kgari Teaching Hospital created." above
  the form takes the focus (T400, R3-I11). There, Status reads Active, "A new invitation can name it.", with
  Deactivate… offered in a section of its own. Back on the list (the trail's Institutions), KGK is a second row: Active,
  and created today, a day with no time.
Note: This step used to be an SQL stand-in (T159). Played through the page, the save now writes KGK's audit row, which
  the stand-in never did. Since T376 the create form refuses in Wombat's words (InstitutionCreate.razor, the record's
  own refusals), so F-1.6b is expected closed.
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected. Institutions (lit) subtitled "The institutions
  that hold Wombat's people and records.", Create institution beside the h1 at 1024 and 1280, caption "Institutions",
  one row headed (th) Demo Institution, DEMO, admin@demo.local, Active, 2026-11-12, Edit (named "Edit Demo
  Institution"). Create institution (/new, tab "Create institution · Wombat", trail Home › Institutions › Create
  institution): "A new institution is active from the moment it is saved, so its people can be invited.", "* marks a
  field you must fill in.", Name * ("Up to 200 characters."), Short code * ("Up to 32 characters."), Contact email
  ("Optional."), aria-required on the two, no maxlength, no Status; Cancel and Save. The empty Save: "Type the
  institution's name. The record was not saved." under Name and "Type a short code. The record was not saved." under
  Short code, each input aria-invalid with aria-describedby naming its refusal first, then its help; Name focused.
  States capture: the name, KGK and `paeds-admin@` then Save read "Enter a valid email address, for example
  name@example.org." under Contact email only, the field aria-invalid, described by the refusal then "Optional.",
  focused, Name and Short code as typed; no KGK row by SQL (0); captured as
  states/institution-create--email-malformed.png, which matches its states.md row. Corrected to
  paeds-admin@kgk.wombat.local, Save landed on /admin/institutions/2?created, which the page replaced with
  /admin/institutions/2: h1 and tab "Kgosi Kgari Teaching Hospital" ("… · Wombat"), "KGK · Active" under it, trail
  Home › Institutions › Kgosi Kgari Teaching Hospital, Institutions lit, no Back; "Kgosi Kgari Teaching Hospital
  created." above the form, focused (#institution-result); Name, Short code, Contact email as typed, no Active box;
  Cancel and Save; a Status section (h2 "Status"): "Active" (badge) "A new invitation can name it.", Deactivate…
  (aria-haspopup="dialog"). A reload kept the address, the result gone, the focus on the h1. The trail's Institutions:
  KGK a second row, KGK, paeds-admin@kgk.wombat.local, Active, Created 2026-11-12 (no time), Edit named "Edit Kgosi
  Kgari Teaching Hospital". {InstitutionId} = 2. Sweep (900-1150 by 25, 1151): stacked to 1150, a table at 1151, every
  width's table equal to its container and the page unscrolled; the smallest spare 180 px at 1151. Every column at
  1280 (972 in 972): Name 279, Short code 116, Contact email 279, Status 95, Created 115, Actions 87; every cell one
  line, the smallest band beside a widest line 41 px (Created).
Gap: none (F-1.6a, T326's institutions half no longer occurs: the subtitle promises no drill-down; the record is
  named, with no Active box and no created time)

### Step 1.7 — Invite Prof Mbatha as KGK's InstitutionalAdmin
Role: Administrator — the platform operator
Route: /admin/invitations → /admin/invitations/new → /admin/invitations
Do: Press Invite a person. Invite `mbatha@kgk.wombat.local` as Institutional admin at `Kgosi Kgari Teaching Hospital`.
  Copy the link, then press Open Invitations.
Expect: No role is chosen until one is picked: Institutional admin is chosen here, not a default. It draws Institution
  alone, starred, at "Choose an institution", offering the Demo Institution and KGK; no Speciality or Sub-speciality
  field is drawn. The result and the link read as in Step 1.5, for mbatha@kgk.wombat.local. Active invitations reads
  "2 active": Mbatha's row first (newest first), "Institutional admin" over "Kgosi Kgari Teaching Hospital", then
  Kruger's. mbatha@kgk.wombat.local is emailed "Your Wombat invitation: Institutional admin at Kgosi Kgari Teaching
  Hospital" (R3-I02's shape), tagged `invitation`, reading "You are invited to Wombat as Institutional admin at Kgosi
  Kgari Teaching Hospital."; it names no inviter (issued by the Administrator, T403, Q14).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): Invite a person opened with no role chosen and no select;
  Institutional admin draws "Institution *" alone, "Choose an institution", Demo Institution and Kgosi Kgari Teaching
  Hospital; no Speciality or Sub-speciality. Issue invitation was pressed once; the script then stopped on its own
  fault (a variable it never declared) before reading the page, so the result's words, its focus and Copy link were
  not seen (1.7-1 is T398's capture, not retaken). Read afterwards: Active invitations "2 active": Mbatha first,
  "Institutional admin" over Kgosi Kgari Teaching Hospital, 2026-11-12 03:37 SAST, 2026-11-26, Being sent, then
  Kruger. The second stub email, tagged invitation only, "Your Wombat invitation", reads "You are invited to Wombat as
  Institutional admin at Kgosi Kgari Teaching Hospital." and "Register with this link; it works until 2026-11-26.".
  1.7-2 shows no link.
Gap: none (the result, its focus and Copy link not seen in this replay: a script fault; Step 1.5 read the same page's
  result as expected)

## Phase 1.C — Dr Kruger and Prof Mbatha register

### Step 1.8 — Dr Kruger registers
Role: Anonymous — Dr Anton Kruger, invited
Route: /account/register/start → /account/register → /
Do: In a fresh browser session, open the link from Dr Kruger's invitation email in the SMTP sink (the link Step
  1.5 showed). Enter:
  - First name `Anton` and Last name `Kruger`;
  - a password, twice, that meets the policy: at least 12 characters, with an upper-case and a lower-case letter, a
    digit and a symbol.
  Press Register. Write the password to `pwd_DO_NOT_COMMIT.txt`.
Expect: The link answers with a redirect to `/account/register`, so the address bar never holds the token (T315; S2).
  The page is "Complete registration" (its tab too), under the Wombat lockup, and reads "This invitation is for
  kruger@cmsa.wombat.local, as College admin at College of Paediatricians of South Africa." Email holds the address,
  read-only, with "The address this invitation is for. It cannot be changed here."; then First name, Last name, Password
  with the six rules under it, Confirm password, and Register. Under the form: "Not expecting this invitation? Ignore
  it: its link works until `D+14`." Register signs Kruger in and lands on Home, with "College admin · Semester N, YYYY"
  under its heading. The dashboard has one card, National catalogue: "Your College's specialities, EPAs, curricula and
  activity types. An institution can adopt a curriculum version once you open it.", with Specialities, EPAs, Curricula
  and Activity types (T394, Q12, Q17). The sidebar reads "Acting as College admin" over Home, Specialities, EPAs,
  Curricula, Activity types and Entrustment scales, then My data rights: the College writes its disciplines' activity
  types in the builder (T300, D52), and reads the scales (D57). The top bar names him "Anton Kruger".
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: the mail's link answered 303 to
  /account/register; the address bar reads /account/register with no query and the page source holds no token.
  "Complete registration" (tab too) under the Wombat lockup: "This invitation is for kruger@cmsa.wombat.local, as
  College admin at College of Paediatricians of South Africa."; Email read-only (the address, with the quoted help);
  First name, Last name, Password with the six rules, Confirm password, Register; "Not expecting this invitation?
  Ignore it: its link works until 2026-11-26." Register landed on Home, "College admin · Semester 2, 2026", one
  National catalogue card with the quoted sentence and Specialities, EPAs, Curricula and Activity types
  (/admin/activity-types); the sidebar reads "Acting as College admin" over Home, Specialities, EPAs, Curricula,
  Activity types, Entrustment scales, then My data rights; Home lit; top bar "Anton Kruger". The password is in this
  replay's own untracked file (WB_PW_KRUGER). Neither 1.8-1 nor 1.8-2 shows a registration link or token.
Gap: none

### Step 1.9 — A used link is refused
Role: Anonymous — anyone who holds Kruger's link
Route: /account/register/start → /account/register
Do: In another fresh session, open Kruger's link again.
Expect: The page is "Invitation already used" (its tab too): "This invitation has already been used: an account was
  registered from it." and "If it was yours, sign in with that account.", with Sign in and "Forgotten your password?".
  It offers no form. The page refuses up front whatever no input could put right (T285).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: in a fresh session the link redirected to
  /account/register, "Invitation already used" (tab too), "This invitation has already been used: an account was
  registered from it.", "If it was yours, sign in with that account.", Sign in (/account/login) and "Forgotten your
  password?" (/account/forgot-password); no input at all.
Gap: none

### Step 1.10 — Prof Mbatha registers
Role: Anonymous — Prof Nolwazi Mbatha, invited
Route: /account/register/start → /account/register → /
Do: Register as in Step 1.8, from Prof Mbatha's invitation email in the SMTP sink, with First name `Nolwazi` and Last name
  `Mbatha`. Write her password to `pwd_DO_NOT_COMMIT.txt`.
Expect: The page reads "This invitation is for mbatha@kgk.wombat.local, as Institutional admin at Kgosi Kgari Teaching
  Hospital." Register lands her on Home, with "Institutional admin · Semester N, YYYY" under its heading and "Invite a
  person" in its header, which opens Invite a person (`/admin/invitations/new`), not the list (T373, Q1). No waiting
  line stands above the cards: nobody waits to be admitted (T376, Q8). The dashboard has three cards and no Quick links
  (T376, Q7):
  - **People:** "1" over "Institutional admin", a link to Users filtered by that role (its name "1 Institutional
    admin"); then "1 account: yours." and Open Users;
  - **Curriculum:** "0" over "specialities adopted" and "0" over "sub-specialities adopted", because KGK has adopted
    nothing yet (T291 item 4); "Nothing is adopted yet. Adopt the College's curriculum to set up a programme."; Open
    Curricula, where she adopts (T392, S4);
  - **Your institution:** Name Kgosi Kgari Teaching Hospital, Short code KGK, Contact email
    paeds-admin@kgk.wombat.local, Status "Active" over "Set by a Wombat administrator.", and Open Kgosi Kgari Teaching
    Hospital.
  The sidebar reads "Acting as Institutional admin" over her menu, grouped: Home; People: Invitations, Trainees,
  Assessors, Users; Curriculum: Curricula, EPAs, Activity types, Entrustment scales (no Curriculum adoptions: T392,
  Q1); Reviews: Decisions due, Committee reviews, Decision panels, Entrustment decisions (T376, F10); Access and
  audit: SSO mappings, Audit log; then My data rights.
Note: Until T376 (flow 12) the specialities card counted the whole national catalogue, 2 and 2 (T291 item 4, F-1.10a),
  and Entrustment decisions was reached only from Home's Quick links. The build counts KGK's adoptions, for the replay
  to confirm.
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: the link redirected (303) to /account/register
  with no token in the address or source; the page reads "This invitation is for mbatha@kgk.wombat.local, as
  Institutional admin at Kgosi Kgari Teaching Hospital." Register landed her on Home, "Institutional admin · Semester
  2, 2026", with "Invite a person" (/admin/invitations/new). No waiting line and no Quick links. Three cards: People
  "1" over "Institutional admin" (a link named "1 Institutional admin" to /admin/users?role=InstitutionalAdmin), "1
  account: yours.", Open Users; Curriculum "0" over "specialities adopted" and "0" over "sub-specialities adopted",
  "Nothing is adopted yet. Adopt the College's curriculum to set up a programme.", Open Curricula (/admin/curricula);
  Your institution (Kgosi Kgari Teaching Hospital, KGK, paeds-admin@kgk.wombat.local, Status "Active" over "Set by a
  Wombat administrator.", Open Kgosi Kgari Teaching Hospital to /admin/institutions/2). The sidebar reads "Acting as
  Institutional admin" over Home; People (Invitations, Trainees, Assessors, Users); Curriculum (Curricula, EPAs,
  Activity types, Entrustment scales: no Curriculum adoptions); Reviews (Decisions due, Committee reviews, Decision
  panels, Entrustment decisions); Access and audit (SSO mappings, Audit log); then My data rights; Home lit; top bar
  "Nolwazi Mbatha". The password is in this replay's own untracked file (WB_PW_MBATHA).
Gap: none

### Step 1.11 — Both invitations are spent
Role: Administrator — the platform operator
Route: /admin/invitations → /
Do: Reload the invitations list, then go Home.
Expect: Active invitations reads "No active invitations", because a used invitation leaves the list. Home's Accounts
  reads two higher than in Step 1.1: 11 where Step 1.1 read 9, Dr Kruger's and Prof Mbatha's accounts added (Steps 1.8,
  1.10).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: the reloaded list reads "No active invitations";
  Home's Accounts reads "11" over "accounts" (9 in Step 1.1), System health unchanged.
Gap: none

## Phase 1.D — Dr Kruger checks the national catalogue

The College governs the catalogue, and institutions adopt it. A CollegeAdmin reads and edits only his own College's
records (T091, T093). Kruger saves nothing in this phase.

### Step 1.12 — The Paediatrics speciality
Role: CollegeAdmin — Dr Anton Kruger
Route: /admin/specialities → /admin/colleges/{CollegeId:int}/specialities
Do: Open Specialities from the nav and read the page. Record the Paediatrics speciality's id as `{SpecialityId}`, from
  its Edit link.
Expect: He is redirected to his own College's tree, `/admin/colleges/{CollegeId}/specialities`, headed "Specialities"
  and subtitled "College of Paediatricians of South Africa (CPSA): its specialities, their sub-specialities and the
  ladder each uses." (T394, Q1, S9).
  - It has one section, the speciality `Paediatrics` as its h2, with the line "Specialist training in Paediatrics. ·
    Active" under it, and Edit and Create sub-speciality beside it, named "Edit the speciality Paediatrics" and "Create
    sub-speciality of Paediatrics" (M5).
  - The section's table, captioned "Sub-specialities of Paediatrics", has one row, the sub-speciality `Paediatrics`
    (Step 1.13).
  - The Demo College's speciality is not listed. The header offers Create speciality.
  It offers no Back to colleges and no other link to the Colleges list, which does not admit him (T291 item 2, Q9). His
  menu's Specialities stays lit on it (T331), and the trail above the header reads Home › Specialities › College of
  Paediatricians of South Africa.
Actual (2026-11-12, T400 replay, wombat_scenario_t400): Specialities in the nav went to /admin/specialities and on to
  /admin/colleges/2/specialities, h1 and tab "Specialities", subtitled "College of Paediatricians of South Africa
  (CPSA): its specialities, their sub-specialities and the ladder each uses.", trail Home › Specialities › College of
  Paediatricians of South Africa, Specialities lit. One section (#speciality-2), h2 "Paediatrics", the line
  "Specialist training in Paediatrics. · Active", Edit ("Edit the speciality Paediatrics",
  /admin/colleges/2/specialities/2) and Create sub-speciality ("Create sub-speciality of Paediatrics"); the table
  captioned "Sub-specialities of Paediatrics" (Sub-speciality, Description, Default scale, Status, Actions) has one
  row, Paediatrics. No Demo speciality. Create speciality beside the h1 at 1024 and 1280. No Back to colleges and no
  link to /admin/colleges anywhere. Sweep 900-1100: smallest spare 0 px, no sideways scroll. {SpecialityId} = 2.
Gap: none

### Step 1.13 — The Paediatrics sub-speciality
Role: CollegeAdmin — Dr Anton Kruger
Route: /admin/specialities/{SpecialityId:int}/sub-specialities → /admin/colleges/{CollegeId:int}/specialities
Do: Type the old address of the speciality's sub-specialities, `/admin/specialities/{SpecialityId}/sub-specialities`.
  Then read the Paediatrics section's table, and record the sub-speciality's id as `{SubSpecialityId}`, from its Edit
  link.
Expect: The old address sends him, in place, to the tree at the Paediatrics section,
  `/admin/colleges/{CollegeId}/specialities#speciality-{SpecialityId}` (T394, T291 item 2). The section's one row is
  headed `Paediatrics`, with "General paediatric specialist training programme.", Default scale `CPSA Paediatric
  Entrustment Scale v11.1`, Active, and Edit, named "Edit the sub-speciality Paediatrics". There is no "Speciality:
  Paediatrics" and no Back to specialities. The sub-speciality shares its speciality's name, and there is no "General
  Paediatrics".
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: typed /admin/specialities/2/sub-specialities
  landed on /admin/colleges/2/specialities#speciality-2 (tab "Specialities · Wombat", Specialities lit). The section's
  one row is headed (th) Paediatrics, "General paediatric specialist training programme.", Default scale "CPSA
  Paediatric Entrustment Scale v11.1", Active, Edit named "Edit the sub-speciality Paediatrics"
  (/admin/specialities/2/sub-specialities/2). No "Speciality: Paediatrics", no Back to specialities, no "General
  Paediatrics". (The page is short, so the section sits in view without a scroll.) {SubSpecialityId} = 2.
Gap: none

### Step 1.14 — The sub-speciality defaults to the CPSA ladder
Role: CollegeAdmin — Dr Anton Kruger
Route: /admin/colleges/{CollegeId:int}/specialities → /admin/specialities/{SpecialityId:int}/sub-specialities/{Id:int} → /admin/colleges/{CollegeId:int}/specialities
Do: On the tree, open Edit on the Paediatrics sub-speciality and read it. Leave by Cancel without saving.
Expect: The page is "Paediatrics" (its tab too), subtitled "Sub-speciality of Paediatrics", under the trail Home ›
  Specialities › College of Paediatricians of South Africa › Paediatrics (T394, S11). Under "* marks a field you must
  fill in.":
  - Default entrustment scale is set to `CPSA Paediatric Entrustment Scale v11.1`. The other choices are "No default —
    offer every scale" and `O-R Scale`.
  - The field's help reads "Committee STARs for this programme's trainees are limited to this scale's levels."
  - Status has Active ticked, with the help "An inactive sub-speciality cannot be named by a new invitation, and an
    institution can no longer give anyone a role for it. Nothing else reads it: its EPAs and curricula, and the
    registrars on them, carry on." (D56).
  - Cancel, Deactivate… (an outline button that asks first) and Save are offered. Cancel returns to the tree, at the
    Paediatrics section.
  The seeder set this default when it created the sub-speciality, and never resets it (T187). So Act 4's STAR picker
  offers the six rungs only (T076).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: Edit opened
  /admin/specialities/2/sub-specialities/2, h1 and tab "Paediatrics" ("Paediatrics · Wombat"), subtitled
  "Sub-speciality of Paediatrics", trail Home › Specialities › College of Paediatricians of South Africa ›
  Paediatrics, Specialities lit. Under "* marks a field you must fill in.": Name Paediatrics, the description; Default
  entrustment scale on "CPSA Paediatric Entrustment Scale v11.1", the other choices "No default — offer every scale"
  and "O-R Scale"; the help "Committee STARs for this programme's trainees are limited to this scale's levels.";
  Status Active ticked with the D56 help word for word. Cancel, Deactivate… (aria-haspopup="dialog", not pressed) and
  Save; no Back link. Cancel returned to /admin/colleges/2/specialities#speciality-2, nothing saved.
Gap: none

### Step 1.15 — The College reads the scales
Role: CollegeAdmin — Dr Anton Kruger
Route: /admin/entrustment-scales
Do: Open Entrustment scales from the menu and read the list. Change nothing.
Expect: Entrustment scales is lit. Under the subtitle "The rating ladders that assessment forms and committee reviews
  use. A Wombat administrator sets them; they are shown here for reference." (T394, D57), the table, captioned
  "Entrustment scales, by name", lists two scales, each headed by its name, with their level counts: `CPSA Paediatric
  Entrustment Scale v11.1` at 6 and the Demo `O-R Scale` at 5. There is no Create scale, no column of actions and no
  link to a scale's page, which stays the Administrator's (Step 6.10).
Note: D57: the College reads the ladders its sub-specialities and items name, as an institution's administrator does
  (Step 1.22). He chooses a sub-speciality's default from them (Step 1.14), and each item's Minimum level names its
  ladder (Step 1.18).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: Entrustment scales from his menu opened
  /admin/entrustment-scales (tab "Entrustment scales · Wombat"), lit. Subtitled "The rating ladders that assessment
  forms and committee reviews use. A Wombat administrator sets them; they are shown here for reference."; caption
  "Entrustment scales, by name"; columns Name, Description, Levels; two rows headed (th) by name, CPSA Paediatric
  Entrustment Scale v11.1 at 6 and O-R Scale at 5, with descriptions. No Create scale, no Actions column, and no link
  or button anywhere in main. Capture 1.15-2-kruger-scales-list.png; 1.15-1 (the old Access denied) is stale.
Gap: none

### Step 1.16 — The 15 v11.1 EPAs
Role: CollegeAdmin — Dr Anton Kruger
Route: /admin/epas
Do: Open EPAs and read the list. Create nothing.
Expect: Under the subtitle "College of Paediatricians of South Africa's EPAs. A change to one is read at once wherever
  it is named, in every institution that has adopted a curriculum that holds it." (T394, S15), the table, captioned
  "College of Paediatricians of South Africa's EPAs", has exactly 15 rows, PAED-001 to PAED-015, with the titles in the
  table below. It has no College column, since every row is his College's (T3). Every row reads:
  - Sub-speciality `Paediatrics / Paediatrics`;
  - Active, with Edit named by the EPA's full label ("Edit PAED-001 — Providing paediatric emergency care to children",
    N3).
  The Demo `EPA-001` is not listed, because a CollegeAdmin reads only his own College's EPAs. Create EPA sits in the
  header (beside the h1 from 1024 px, Q20).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: subtitled "College of Paediatricians of South
  Africa's EPAs. A change to one is read at once wherever it is named, in every institution that has adopted a
  curriculum that holds it."; caption "College of Paediatricians of South Africa's EPAs"; columns EPA, Sub-speciality,
  Status, Actions (no College column); exactly 15 rows, PAED-001 to PAED-015, each a link "PAED-nnn — title" matching
  the table (compared by script, 0 mismatches), "Paediatrics / Paediatrics", Active, Edit named by the full label
  ("Edit PAED-001 — Providing paediatric emergency care to children"); no EPA-001. Create EPA beside the h1 at 1024
  and 1280. Sweep 900-1100: smallest spare 0 px, no sideways scroll.
Gap: none

**The 15 EPAs** (`src/Wombat.Infrastructure/Persistence/Seeds/paediatric-epa-v11.1.json`; the list does not show the
domain, which is given here for reference):

| Code | Title | Domain |
|---|---|---|
| PAED-001 | Providing paediatric emergency care to children | Ambulatory, Emergency and Critical Care in Children |
| PAED-002 | Managing common paediatric presentations | Ambulatory, Emergency and Critical Care in Children |
| PAED-003 | Providing intensive care to children | Ambulatory, Emergency and Critical Care in Children |
| PAED-004 | Managing common neonatal conditions | Care for the Newborn |
| PAED-005 | Providing neonatal care in intensive and high-care settings | Care for the Newborn |
| PAED-006 | Managing long-term health conditions (LTHCs) | Chronic, Developmental and Preventive Care |
| PAED-007 | Maintaining and promoting the health and well-being of children | Chronic, Developmental and Preventive Care |
| PAED-008 | Evaluating and managing neurodevelopmental and behavioural presentations in children | Chronic, Developmental and Preventive Care |
| PAED-009 | Providing care for an adolescent patient | Chronic, Developmental and Preventive Care |
| PAED-010 | Leading and operating within a clinical team | Leadership, Population and Systems Health |
| PAED-011 | Managing population health challenges | Leadership, Population and Systems Health |
| PAED-012 | Communicating with and counselling patients, caregivers and healthcare teams | Ethics, Communication, Education and Palliative Care |
| PAED-013 | Managing child protection, legal and ethical aspects of children at risk | Ethics, Communication, Education and Palliative Care |
| PAED-014 | Providing palliative and end-of-life care | Ethics, Communication, Education and Palliative Care |
| PAED-015 | Teaching and applying evidence-based care responsibly and ethically in clinical decision-making and research | Ethics, Communication, Education and Palliative Care |

### Step 1.17 — Curriculum 11.1
Role: CollegeAdmin — Dr Anton Kruger
Route: /admin/curricula
Do: Open Curricula and read the list. Record the curriculum's id as `{CurriculumId}`.
Expect: Under the subtitle "College of Paediatricians of South Africa's curriculum versions. A new version starts held
  back; an institution can adopt one once you open it." (T394, S15), the list is captioned "College of Paediatricians of
  South Africa's curriculum versions", with no section heading and no College column (T392, R3-A12). It has one row:
  `Paediatric EPA Curriculum (11.1)`, Discipline `Paediatrics / Paediatrics`, effective `2026-01-01`, Items 15, Status
  Open (the College has released it for adoption, T9), offering Edit and Items. The header offers Create curriculum. The
  Demo `IM Core Curriculum` is not listed.
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: subtitled "College of Paediatricians of South
  Africa's curriculum versions. A new version starts held back; an institution can adopt one once you open it.";
  caption "College of Paediatricians of South Africa's curriculum versions", no h2, columns Curriculum, Discipline,
  Effective, Items, Status, Actions (no College); one row, Paediatric EPA Curriculum (11.1), Paediatrics /
  Paediatrics, 2026-01-01, 15, Open, Edit ("Edit Paediatric EPA Curriculum (11.1)", /admin/curricula/2) and Items;
  Create curriculum beside the h1 at 1024 and 1280; no IM Core Curriculum. Sweep 900-1100 and 1101, 1125, 1150:
  smallest spare 0 px, no sideways scroll. {CurriculumId} = 2.
Gap: none

### Step 1.18 — The 15 items and their targets
Role: CollegeAdmin — Dr Anton Kruger
Route: /admin/curricula/{Id:int}/items
Do: Open Items on the curriculum's row. Read the items table against the table below. Add, edit and remove nothing.
Expect: The page is "Items of Paediatric EPA Curriculum (11.1)" (its h1 and tab), under the trail Home › Curricula ›
  Items of Paediatric EPA Curriculum (11.1), with no Back links (T392, T5). Its subtitle reads "College of
  Paediatricians of South Africa · Paediatrics / Paediatrics · effective 2026-01-01". The header offers Edit this
  version, named "Edit this version of Paediatric EPA Curriculum (11.1)", to the curriculum's own page (T394, T4, M5).
  - A warning opens, in bold, "No institution has adopted this version yet." (T394, Q2: KGK adopts it at Step 1.20). It
    then says that a target and its period are read live, in every institution that has adopted the curriculum,
    including periods that have already closed, and that a tool list is checked when an activity is filed and submitted,
    and never takes back credit already earned.
  - Under "Items (15)", the table, captioned "Paediatric EPA Curriculum (11.1)'s items, in EPA order", has 15 rows,
    which match the table below. Its columns are EPA, Target and decision, Minimum level, Minimum by training year and
    Tools: an item's completion window and weight are on its own page (T392, decision 1). Every row's Minimum level
    reads its rung over `CPSA Paediatric Entrustment Scale v11.1`, and every row offers Edit and Remove…, each named for
    its EPA ("Edit PAED-001").
  - Target and decision holds the target above the decision, for example "3 per semester" above "Decided each semester".
  - There is no Add item: in its place, "Every national EPA of Paediatrics is already on this curriculum, …", which
    explains how an EPA would be freed (T392, F3).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: /admin/curricula/2/items, h1 and tab "Items of
  Paediatric EPA Curriculum (11.1)", trail Home › Curricula › Items of Paediatric EPA Curriculum (11.1), no Back
  links; subtitle "College of Paediatricians of South Africa · Paediatrics / Paediatrics · effective 2026-01-01"; Edit
  this version (named "Edit this version of Paediatric EPA Curriculum (11.1)", /admin/curricula/2) beside the h1 at
  1024 and 1280. The warning opens in bold "No institution has adopted this version yet.", then the live-target and
  tool-list sentences. "Items (15)", caption "Paediatric EPA Curriculum (11.1)'s items, in EPA order", columns EPA,
  Target and decision, Minimum level, Minimum by training year, Tools, Actions; 15 rows matching the table cell by
  cell (compared by script, 0 differences), each Edit and Remove… named "Edit PAED-001", "Remove PAED-001". No Add
  item: "Every national EPA of Paediatrics is already on this curriculum, …" with how to free one. Sweep 900-1100 and
  1101, 1125, 1150: smallest spare 0 px, no sideways scroll.
Gap: none

**The 15 curriculum items.** The targets are from Annexure B (T130, D39), the minima and tools from Annexure A (T122),
and the decisions from T131:

| EPA | Target | Decision | Minimum level | Minimum by training year (1 / 2 / 3 / 4) | Tools |
|---|---|---|---|---|---|
| PAED-001 | 3 per semester | Decided each semester | 5 | 3a / 3b / 4 / 5 | CBD, CCA, Clinical audit, DOPS, Mini-CEX, MSF, RCA, Reflective exercise |
| PAED-002 | 3 per semester | Decided each semester | 5 | 3a / 3b / 4 / 5 | CBD, CCA, Chart-stimulated recall, Clinical audit, Direct observation, DOPS, Mini-CEX, MSF, RCA |
| PAED-003 | 3 per semester | Decided each academic year | 5 | 3a / 3b / 4 / 5 | CBD, CCA, Clinical audit, DOPS, Mini-CEX, MSF, RCA, Reflective exercise |
| PAED-004 | 3 per semester | Decided each semester, by the Neonatal team Clinical Competency Committee | 5 | 3a / 3b / 4 / 5 | CBD, CCA, Direct observation, DOPS, Mini-CEX, MSF |
| PAED-005 | 3 per semester | Decided each semester, by the Neonatal team Clinical Competency Committee | 5 | 3a / 3b / 4 / 5 | CBD, DOPS, MSF |
| PAED-006 | 2 per semester | Decided each academic year | 5 | 3a / 3b / 4 / 5 | CCA, Direct observation, DOPS, Mini-CEX, MSF |
| PAED-007 | 1 per semester | Decided each academic year | 5 | 3a / 3b / 4 / 5 | Direct observation, DOPS, Mini-CEX, MSF |
| PAED-008 | 1 per academic year | Decided each academic year, as opportunity allows | 4 | 2 / 3a / 3b / 4 | CBD, DOPS, Mini-CEX, MSF, Reflective exercise |
| PAED-009 | 1 per academic year | Decided each academic year, as opportunity allows | 4 | 2 / 3a / 3b / 4 | CBD, Direct observation, MSF |
| PAED-010 | 3 per semester | Decided each semester | 5 | 3a / 3b / 4 / 5 | Direct observation, MSF |
| PAED-011 | 1 per academic year | Decided each academic year | 4 | 2 / 3a / 3b / 4 | CBD, Direct observation, MSF |
| PAED-012 | 3 per semester | Decided each semester | 5 | 3a / 3b / 4 / 5 | CBD, Chart-stimulated recall, Mini-CEX, MSF |
| PAED-013 | 1 per academic year | Decided each academic year, as opportunity allows | 4 | 2 / 3a / 3b / 4 | CBD, Direct observation, Mini-CEX, MSF |
| PAED-014 | 1 per academic year | Decided each academic year | 4 | 2 / 3a / 3b / 4 | CBD, MSF, Reflective exercise |
| PAED-015 | 1 per semester | Decided each academic year | 4 | 2 / 3a / 3b / 4 | CBD, Direct observation, Learner feedback, MSF, Portfolio and logbook review |

How to read the table:
- **The periods.** Ten EPAs carry a target per semester, 25 observations a semester in all (Annexure B's own total).
  The other five carry a target of one per academic year.
- **Targets count in their current period only.** A registrar's dashboard reads "1 of 3 this semester" (or "in
  2026" for a yearly target), and a target never counts over the whole programme (T130).
- **Reaching the level.** An encounter at or above the training year's minimum counts as reached, and every encounter
  counts towards the target (T071, T073).
- **Labels and ranks.** A rung is written as the College prints it. The minima are stored as ranks, so `4` is stored
  as 5.
- **Tools.** The tool list decides which instruments may be filed against the EPA (T122, D20).

## Phase 1.E — KGK adopts curriculum 11.1

This phase is the T091 hinge. Until KGK adopts a curriculum version, its admins read no catalogue, its invitation form
offers no speciality, and nobody can be admitted (T092).

### Step 1.19 — Before the adoption, KGK reads no catalogue
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/curricula → /admin/epas
Do: Open Curricula, then EPAs, before adopting anything.
Expect: Curricula is subtitled "The College curricula Kgosi Kgari Teaching Hospital trains against, and the versions
  open to it." and offers no Create curriculum (T211). It has two sections (T392, Q1, R3-A01):
  - **Curricula you train against:** the empty state "No curricula yet": "Your institution has not adopted a curriculum
    yet. Adopt one below before admitting trainees."
  - **Open for adoption:** the notice "Adopting a version makes it the one that new admissions to its discipline join.
    …", then two rows, each with Adopt: `Paediatric EPA Curriculum (11.1)` (College of Paediatricians of South Africa,
    Paediatrics / Paediatrics, 2026-01-01, 15 items) over "Your institution has adopted no Paediatrics / Paediatrics
    version yet.", and the Demo `IM Core Curriculum (2026.1)` over "Your institution has adopted no General Medicine /
    General Internal Medicine version yet."
  EPAs shows "No EPAs yet": "Your institution has not adopted a curriculum yet, so there is no discipline to add an EPA
  to. Adopt one under Curricula.", with Go to Curricula, and offers no Create EPA (T392, Q12). An InstitutionalAdmin
  reads the national EPAs of the disciplines her institution has adopted, plus its own EPAs, and there are none of
  either.
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: Curricula subtitled "The College curricula Kgosi
  Kgari Teaching Hospital trains against, and the versions open to it.", no Create curriculum; "Curricula you train
  against": "No curricula yet" / "Your institution has not adopted a curriculum yet. Adopt one below before admitting
  trainees."; "Open for adoption": the quoted notice, then Paediatric EPA Curriculum (11.1) (CPSA, Paediatrics /
  Paediatrics, 2026-01-01, 15) over "Your institution has adopted no Paediatrics / Paediatrics version yet." and IM
  Core Curriculum (2026.1) over "Your institution has adopted no General Medicine / General Internal Medicine version
  yet.", each with Adopt ("Adopt Paediatric EPA Curriculum (11.1)"). EPAs: "No EPAs yet", "Your institution has not
  adopted a curriculum yet, so there is no discipline to add an EPA to. Adopt one under Curricula.", Go to Curricula;
  no Create EPA. (Typed, /admin/epas/new still draws the form with an empty Sub-speciality picker; nothing offers it.)
Gap: none

### Step 1.20 — Adopt curriculum 11.1 for KGK
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/curricula → /admin/adoptions → /admin/curricula
Do: Open Curricula. Under Open for adoption, press Adopt on Paediatric EPA Curriculum (11.1). Type /admin/adoptions
  and read where it lands.
Expect: Adopt asks nothing: a first adoption of a discipline supersedes nothing (T392, Q6). "Paediatric EPA Curriculum
  (11.1) adopted. New admissions to Paediatrics / Paediatrics join it." heads the page, its first sentence bold, and
  takes the focus (R3-A02). The page has no institution picker, because hers is KGK.
  - **Curricula you train against** holds 11.1: College of Paediatricians of South Africa, Paediatrics / Paediatrics,
    2026-01-01, Items "15 national · 0 your own", For your institution "Adopted on `D`", with Items.
  - **Open for adoption** now lists only the Demo `IM Core Curriculum (2026.1)`, which she does not adopt: a version
    her institution has adopted is not offered again (Q7), so it cannot be adopted twice.
  - **The old address.** `/admin/adoptions` lands on Curricula (`/admin/curricula`), and her menu has no Curriculum
    adoptions (T392, Q1, S21).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: Adopt on Paediatric EPA Curriculum (11.1) opened
  no dialog; "Paediatric EPA Curriculum (11.1) adopted. New admissions to Paediatrics / Paediatrics join it." heads
  the page, its first sentence bold, and holds the focus (the result div); no institution picker. Curricula you train
  against: 11.1, College of Paediatricians of South Africa, Paediatrics / Paediatrics, 2026-01-01, "15 national · 0
  your own", "Adopted on 2026-11-12", Items. Open for adoption lists only IM Core Curriculum (2026.1), not adopted.
  Typed, /admin/adoptions lands on /admin/curricula (tab "Curricula · Wombat"), and her menu has no Curriculum
  adoptions. 1.20-3 is the redirect; 1.20-2 (an old refusal) is stale.
Gap: none

### Step 1.21 — What the adoption opens to KGK
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/epas → /admin/curricula → /admin/curricula/{Id:int}/items → /admin/curricula/{Id:int}/items/{ItemId:int} → /admin/curricula/{Id:int}/items → /
Do: Read each page again. On the items page press View on PAED-001, read its record, and leave it by Back to Items of
  Paediatric EPA Curriculum (11.1). Then go Home. Change nothing.
Expect: Each page now shows the adopted catalogue:
  - **EPAs** is subtitled "The EPAs of the curricula Kgosi Kgari Teaching Hospital has adopted. The College's are read
    only; your institution's own are yours to change." It lists the 15 PAED EPAs and nothing else, each a link to its
    page, under the caption "EPAs your institution reads". Every row reads "Set by the College." where Edit would be,
    because a national EPA is the College's to change: `UpdateEpa` refuses her (T291 item 1, T392). The header offers
    Create EPA, for an EPA of KGK's own.
  - **Curricula** has the one row, "Adopted on `D`", which offers Items but no Edit. The header offers no Create
    curriculum.
  - **The items page**, "Items of Paediatric EPA Curriculum (11.1)", is subtitled "College of Paediatricians of South
    Africa · Paediatrics / Paediatrics · effective 2026-01-01 · adopted by your institution on `D`". Its notice says
    that the College sets the curriculum's national items, so they are read only here, and that KGK's own items apply
    only to KGK's trainees. Its 15 rows match Step 1.18, and each offers View beside "Set by the College.": View opens
    the item's record, read only (T392, P2).
  - **PAED-001's record** is titled "PAED-001 — Providing paediatric emergency care to children" and subtitled "A
    national item on Paediatric EPA Curriculum (11.1). The College sets it, so it is read only here." It lists EPA,
    Target and decision, Minimum level, Minimum by training year, Completion window, Weight and Tools, with no form and
    no Save. "Back to Items of Paediatric EPA Curriculum (11.1)" returns to the list with PAED-001's View focused
    (T392, P2; build review N12).
  - "Items (15)" offers no add. In its place: every EPA KGK could add is already on the curriculum, so to add an item of
    its own, KGK must first create a local EPA of Paediatrics.
  - Home's Curriculum card reads "1" over "speciality adopted" and "1" over "sub-speciality adopted", with "Paediatrics
    / Paediatrics, from the CPSA's Paediatric EPA Curriculum (11.1)." (T291 item 4, T376), and Open Curricula.
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected. EPAs: the quoted subtitle, Create EPA, caption
  "EPAs your institution reads", the 15 PAED EPAs only, each a link to /admin/epas/{id}, every row "Set by the
  College." and no Edit anywhere; PAED-001's page (/admin/epas/2) is a record, "PAED-001 — Providing paediatric
  emergency care to children" (tab too), "College of Paediatricians of South Africa · Paediatrics / Paediatrics · Set
  by the College, so read only here", no field and no action. Curricula: one row, "Adopted on 2026-11-12", Items only,
  no Edit, no Create curriculum. Items: "Items of Paediatric EPA Curriculum (11.1)", subtitled "… · effective
  2026-01-01 · adopted by your institution on 2026-11-12", the College-sets-national-items notice; 15 rows matching
  Step 1.18 (compared by script, 0 differences), each View ("View PAED-001") beside "Set by the College."; "Items
  (15)" offers no add: "Every EPA your institution could add is already on this curriculum: … To add an item of your
  own, first create a local EPA of Paediatrics." At 1280 nothing scrolls sideways. View PAED-001 opened
  /admin/curricula/2/items/2, titled "PAED-001 — Providing paediatric emergency care to children", subtitled as
  quoted; EPA, Target and decision, Minimum level (5), Minimum by training year (Year 1: 3a … Year 4: 5), Completion
  window 12 months, Weight —, Tools; no input, no Save. Back went to …/items?back=2, which the page stripped to
  …/items, with the focus on "View PAED-001" (Tab moved it to "View PAED-002"); a reload put the focus on the h1 and
  nothing else. Home's Curriculum card reads "1" over "speciality adopted" and "1" over "sub-speciality adopted",
  "Paediatrics / Paediatrics, from the CPSA's Paediatric EPA Curriculum (11.1).", Open Curricula.
Gap: none

### Step 1.22 — The ladder, read-only to KGK
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/entrustment-scales
Do: Open Entrustment scales and read the list.
Expect: The page is subtitled "The rating ladders that assessment forms and committee reviews use. A Wombat
  administrator sets them; they are shown here for reference." (T392, Q13, T326). The list, captioned "Entrustment
  scales, by name", shows `CPSA Paediatric Entrustment Scale v11.1` at 6 levels and `O-R Scale` at 5, each with its
  description. It offers no Create scale and has no actions column, because only an Administrator changes a scale
  (T057, T239).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: subtitled "The rating ladders that assessment
  forms and committee reviews use. A Wombat administrator sets them; they are shown here for reference."; caption
  "Entrustment scales, by name"; two rows headed by name (CPSA ladder 6, O-R Scale 5) with descriptions; no Create
  scale, no Actions column (columns Name, Description, Levels), no link in main.
Gap: none

### Step 1.23 — KGK's own record
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: / → /admin/institutions/{Id:int} → /admin/institutions/new → /access-denied → /admin/institutions/{Id:int}
Do: From Home, press Open Kgosi Kgari Teaching Hospital on the Your institution card. Read the record and change
  nothing. Then type `/admin/institutions/new`, and the Demo Institution's id at `/admin/institutions/{Id}`.
Expect: KGK's record opens at `/admin/institutions/{InstitutionId}`, titled by its name: the heading and the tab read
  "Kgosi Kgari Teaching Hospital", under the trail Home › Kgosi Kgari Teaching Hospital, with nothing lit in her menu
  (T376, Q3). Its subtitle reads "Your institution's name, short code and contact email.", then "* marks a field you
  must fill in.":
  - Name * (KGK's name), Short code * (`KGK`) and Contact email (`paeds-admin@kgk.wombat.local`);
  - Status read out, not a field: "Active" over "Set by a Wombat administrator." (M8);
  - Cancel, to Home, and Save changes. There is no Back link beside the heading.
  She is offered nothing that would deactivate KGK, neither a Deactivate nor an Active she can untick, and no link
  to the Institutions list: deactivating an institution and listing them belong to an Administrator alone
  (`DeactivateInstitutionCommand`; DESIGN.md § Table system, T211).
  `/admin/institutions/new` is "You cannot open this page" ("Your role (Institutional admin) does not open this page."),
  not a Create institution form: creating an institution is the Administrator's alone (T376, S12; T291 item 8).
  The Demo Institution's id stays at its address and shows "Institution unavailable", in the heading and the tab, with
  "This institution does not exist, or you cannot open it." and Go to Home, under the trail Home › Institution
  unavailable; never "You cannot open this page" (T400, Q17, R2-I20). The product never confirms that a record outside
  her institution exists (CLAUDE.md § InstitutionalAdmin scope-aware powers): an unknown id reads the same.
Note: Until T376 nothing in her nav or Home led to the record, which was headed "Edit institution", and `/new` drew a
  Create institution form that `CreateInstitutionCommand` always refused her (F-1.23c). Until T400 the Demo
  Institution's id sent her to Page not found. Correcting the contact email is
  2 presses and 1 field from Home (Open Kgosi Kgari Teaching Hospital, the email, Save changes), at 1280 and at 390.
Actual (2026-11-12, T400 replay, wombat_scenario_t400): As expected: from Home, Open Kgosi Kgari Teaching Hospital
  opened /admin/institutions/2: heading and tab "Kgosi Kgari Teaching Hospital", trail Home › Kgosi Kgari Teaching
  Hospital, nothing lit in her menu; the subtitle "Your institution's name, short code and contact email.", then "*
  marks a field you must fill in."; Name *, Short code * (KGK) and Contact email (paeds-admin@kgk.wombat.local);
  Status "Active" over "Set by a Wombat administrator." as text; Cancel (to /) and Save changes; no Back link, no
  Status section, no Deactivate, no Active box, no link to the Institutions list. Nothing was saved. At 390 px nothing
  scrolls sideways and Home, Cancel and Save changes are 44 px tall. Typed, /admin/institutions/new reads "You cannot
  open this page" / "Your role (Institutional admin) does not open this page." with Go to Home, no form.
  /admin/institutions/1 stays at its address: h1 and tab "Institution unavailable", "This institution does not exist,
  or you cannot open it.", Go to Home, trail Home › Institution unavailable, no id named, nothing lit;
  /admin/institutions/99999 reads the same. New captures 1.23-5-demo-unavailable.png and
  1.23-6-unknown-unavailable.png; 1.23-3 (Page not found) is stale.
Gap: none (the Demo Institution's id no longer lands on Page not found)

## Phase 1.F — The College's instruments, and one KGK type from the builder

Each activity type bundles three things: a form schema, a workflow and credit rules (CUSTOMIZATION.md). The College's
instruments are seeded as the twelve `*_cpsa` types, scoped to the Paediatrics speciality. Prof Mbatha reads them and
changes none: they open read-only to her, because the College writes them (T300, D52; Dr Kruger does so in Step
6.14a). KGK's own type is built in the builder, whose tabs are Details, Form, Workflow, Credit and Publish; a reader's
are the first four (T398, Q1).

### Step 1.24 — The twelve CPSA instruments are published
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types
Do: Open Activity types, search `cpsa`, press Show and read the list. Then press Clear.
Expect: The page is subtitled "The forms registrars file and assessors complete. You can change the types you set; the
  College sets its instruments." (T398, Q12). The search applies only on Show (Q7): "12 of 22 activity types match
  “cpsa”." above the table takes the focus, and the table holds the twelve. Each is set by the College, its Set by
  reading "CPSA" over "Speciality · Paediatrics", Published "Version 1", Draft "None" and Status Active, and each offers
  View, named for its row ("View Mini-CEX (Paediatrics)"), not Edit: the College's instruments are the College's, and
  she may not write them (T300, D52; T239 names each row's action). Clear empties the search and puts the focus back in
  it: "22 activity types." and 22 rows, these twelve and the ten Demo types, by name. The Demo types also offer View,
  and their Set by reads the Demo College's short code, "DEMO-C", over "Speciality · General Medicine" (T291 item 5).
  New activity type is still offered, since she may create a type in her own institution.
  Two of the twelve are system-managed (T162, T164): `msf_cpsa` and `learner_feedback_cpsa`. A released MSF or
  learner-feedback campaign writes them, and nobody is offered them when filing an activity. Each row says so between
  its name and its key: "Written by the MSF release." and "Written by the learner-feedback release." (Q9).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): Activity types from her menu (lit) opened
  /admin/activity-types, subtitled "The forms registrars file and assessors complete. You can change the types you
  set; the College sets its instruments.", New activity type beside the h1 at 1024 and 1280; "22 activity types.";
  columns Name, Set by, Published, Draft, Status and a visually hidden Actions. Typing `cpsa` alone changed nothing
  (22 rows, the count line unchanged). Show: "12 of 22 activity types match “cpsa”." took the focus (p#types-count),
  caption "Activity types matching “cpsa”", the twelve rows, each Set by "CPSA" over "Speciality · Paediatrics",
  Published "Version 1", Draft "None", Active and View named for its row ("View Mini-CEX (Paediatrics)"). Learner
  Feedback (Paediatrics) and Multi-Source Feedback (Paediatrics) carry "Written by the learner-feedback release." and
  "Written by the MSF release." between name and key. Clear emptied the search and put the focus in it
  (input#types-q), "22 activity types.", 22 rows by name, all View, none Edit; the ten Demo rows "DEMO-C" over
  "Speciality · General Medicine"; Clear is gone until the next Show. Ids: mini_cex_cpsa 11, dops_cpsa 12, cbd_cpsa
  13, direct_observation_cpsa 14, cca_cpsa 15, rca_cpsa 16, chart_stimulated_recall_cpsa 17, reflective_exercise_cpsa
  18, clinical_audit_cpsa 19, portfolio_review_cpsa 20, msf_cpsa 21, learner_feedback_cpsa 22. The sweep (22 rows,
  900-1100 by 25, 1024, 1125-1200): stacked to 1150 (since 277e4a78), a table from 1151, every width's table equal to
  its container and the page unscrolled; the narrowest spare 186 px at 1151 (210 at 1175). Every column at 1280 (972
  in 972): Name 389, Set by 242, Published 101, Draft 68, Status 75, Actions 97 px; every name one line (two with the
  key, three with a release line), Set by's two pieces one line each, the rest one line; no one-word piece; the
  smallest band beside a widest line 32 px.
Gap: none (the list now stacks to 1150, as 277e4a78 set it, where the T398 Actual read a table from 1025)

The twelve instruments come from `ActivityTypeSeedCatalogue`, which sets each one's key, name and instrument. No two
seeded types share a name: the ten Demo types are named without "(Paediatrics)".

| Key | Name | Instrument | Rating |
|---|---|---|---|
| `mini_cex_cpsa` | Mini-CEX (Paediatrics) | Mini-CEX | `overall_level`, on the v11.1 ladder |
| `dops_cpsa` | DOPS (Paediatrics) | DOPS | the same |
| `cbd_cpsa` | Case-Based Discussion (Paediatrics) | CBD | the same |
| `direct_observation_cpsa` | Direct Observation (Paediatrics) | Direct observation | the same |
| `cca_cpsa` | Clinical Case Analysis (Paediatrics) | CCA | the same |
| `rca_cpsa` | Random Case Analysis (Paediatrics) | RCA | the same |
| `chart_stimulated_recall_cpsa` | Chart-Stimulated Recall (Paediatrics) | Chart-stimulated recall | the same |
| `reflective_exercise_cpsa` | Reflective Exercise (Paediatrics) | Reflective exercise | unrated; credits nothing (D6, D7) |
| `clinical_audit_cpsa` | Clinical Audit (Paediatrics) | Clinical audit | unrated; credits nothing |
| `portfolio_review_cpsa` | Portfolio and Logbook Review (Paediatrics) | Portfolio and logbook review | unrated; credits nothing |
| `msf_cpsa` | Multi-Source Feedback (Paediatrics) | MSF | system-managed; credits nothing (D8) |
| `learner_feedback_cpsa` | Learner Feedback (Paediatrics) | Learner feedback | system-managed; credits nothing (D35) |

### Step 1.25 — A College instrument is read-only to KGK
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types/{ActivityTypeId:int}
Do: Open `Mini-CEX (Paediatrics)` from its View and read each tab, opening the `overall_level` field to read its
  settings. Change nothing, save nothing, and leave by the trail's Activity types.
Expect: The page is headed "Mini-CEX (Paediatrics)", not "Edit …", and the browser tab reads "Mini-CEX (Paediatrics) ·
  Wombat" (T190). Under the subtitle "What a registrar fills in, who moves it on, and what it counts towards." its
  owner line reads "CPSA · Speciality · Paediatrics" (T398, Q12). It opens on the Form tab, one of four (Details, Form,
  Workflow, Credit), under a standing information notice that is there on every visit (no alert role): "Set by the
  College that owns Paediatrics. You can read this activity type here, but not change it." (T300; the wording is a
  product decision.) The Versions strip reads Published "Version 1, `D`, Wombat's catalogue" and Draft "None" (Q3).
  - **Form settings** read, as text and by label, Encounter date field "Date observed (observed_on)", Entrustment rating
    field "Supervision required for this encounter (overall_level)" and EPA field "EPA (epa_id)" (T398, T19).
  - **Sections.** Request holds the EPA, the Assessor (a User field), the date observed, the clinical setting, the
    presenting problem and the case complexity. Entrustment holds the `overall_level` rating. Feedback holds three
    long-text fields. Each row names its type by label ("EPA", "Long text", "User · Names an Assessor"), never an enum
    name (T324). Each section and field offers View, named for it, which opens its settings as text under its row;
    `overall_level`'s Entrustment scale reads `CPSA Paediatric Entrustment Scale v11.1`, the ladder its seed key binds
    (T271).
  - **The live preview's** EPA picker offers the fifteen PAED EPAs ("PAED-001 — …"), not the Demo `EPA-001` (S8), and
    under the Assessor field: "In the preview this offers nobody: it offers an active Assessor at the registrar's
    institution, never the registrar."
  - **Details**, as text: Key `mini_cex_cpsa`, Name, Set by "CPSA · Speciality · Paediatrics", This tool is `Mini-CEX`,
    the description, and Status Active; then Versions, one row: 1, `D`, Wombat's catalogue, and "Activities filed under
    a version stay on it." (Q3).
  - **Workflow**, in words, with no JSON (Q2): "Draft, where a new one starts · Requested · Completed, final · Declined ·
    Cancelled", then the table "Moves, as saved" (Move, From, To, Who moves it, Checks, Note): Submit, Draft to
    Requested, "The registrar, or whoever filed it", "The mover's own fields", No; Complete, Requested to Completed, "The
    person Assessor names", "The whole form", No; Decline, Requested to Declined, "The person Assessor names", "Formats
    only", Required; Cancel, "Draft or Requested" to Cancelled, "The registrar, or whoever filed it", "Formats only",
    No.
  - **Credit**, in words, with no JSON: "Counts 1 towards the curriculum item for the EPA in EPA, at the level
    Supervision required for this encounter records."
  She is offered nothing that would change the type: no Save draft, Discard draft… or Publish, and no Add, Up, Down,
  Delete or Edit. The College's instruments are the College's (T211's rule; T300, D52). Any save or publish she sent
  would be refused by `ActivityTypeScopeGuard`: "You do not have permission to modify activity types in that
  speciality."
Note: Do not save a draft on a seeded type, even as an Administrator or the College (D52): a seeded type with an
  operator's draft stops receiving seed updates (T103).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): View opened /admin/activity-types/11, h1 and tab "Mini-CEX
  (Paediatrics)" ("… · Wombat"), trail Home › Activity types › Mini-CEX (Paediatrics), Activity types lit; the owner
  line "CPSA · Speciality · Paediatrics"; the notice "Set by the College that owns Paediatrics. You can read this
  activity type here, but not change it." (alert-info, no role); the strip Published "Version 1, 2026-11-12, Wombat's
  catalogue", Draft "None". Four tabs in a tablist "Parts of this activity type" (Details, Form, Workflow, Credit),
  Form selected (aria-selected, tabindex 0, aria-controls panel-form, which exists); ArrowRight, ArrowLeft, Home and
  End moved the focus between the tabs (Enter selects: a manual tablist); Tab from the selected tab left for the
  panel, Shift+Tab came back. Form settings as text: "Date observed (observed_on)", "Supervision required for this
  encounter (overall_level)", "EPA (epa_id)". Sections Request (EPA, Assessor, Date observed, Clinical setting,
  Presenting problem, Case complexity), Entrustment (overall_level), Feedback (three long texts); rows by label ("EPA
  · epa_id · Required", "User · Names an Assessor · assessor_user_id · Required", "Long text · strengths · Required");
  each section and field offers View named for it ("View section Request", "View field EPA"). overall_level's View
  opened its settings as text under its row (the button became Close, focused): Type Scale, Required Yes, Entrustment
  scale "CPSA Paediatric Entrustment Scale v11.1" (no "seed:"). The preview's EPA picker offers Select… and the 15
  PAED EPAs, no EPA-001; under the Assessor "In the preview this offers nobody: it offers an active Assessor at the
  registrar's institution, never the registrar." Details as text: Key mini_cex_cpsa, Name, Set by "CPSA · Speciality ·
  Paediatrics", This tool is "Mini-CEX", the description, Status Active; Versions ("Published versions") one row 1,
  2026-11-12, Wombat's catalogue; "Activities filed under a version stay on it." Workflow, no JSON: "Draft, where a
  new one starts · Requested · Completed, final · Declined · Cancelled", "Moves, as saved" exactly the four moves the
  step lists. Credit, no JSON: "Counts 1 towards the curriculum item for the EPA in EPA, at the level Supervision
  required for this encounter records." No Save draft, Discard, Publish, Add, Up, Down, Delete or Edit anywhere; no
  Back to list; the trail's Activity types returned to the list. The builder's sweep (900-1150 by 25, 1115, 1116) on
  all four tabs: the panel and the tables never wider than their box, one row of tabs, the page unscrolled, every
  field row's buttons on one line under a one-line label; the moves table stacked at 900-1000 and its narrowest spare
  89 px at 1025, the versions table 284 px at 925 (stacked at 900).
Gap: none

### Step 1.26 — Start KGK's teaching log
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types → /admin/activity-types/new → /admin/activity-types/{ActivityTypeId:int}
Do: Press New activity type and enter, on Details:
  - Key `kgk_teaching_log` and Name `KGK Teaching Session Log`;
  - Scope: it reads Institution · Kgosi Kgari Teaching Hospital, the one scope she can write in, so there is nothing to
    choose;
  - This tool is `Not a WBA instrument`, which is how it opens: leave it untouched;
  - Description `A registrar's log of a teaching session they delivered at KGK. Not rated, and credits nothing.`;
  - Active on, which is how it opens.
  Press Save draft. Record the type's id as `{ActivityTypeId}`.
Expect: The builder opens on the Details tab (T398, Q1), headed "New activity type", with the browser tab reading "New
  activity type · Wombat" (T300, T190). Its owner line reads "Kgosi Kgari Teaching Hospital · Institution", and the
  strip Published "Not published", Draft "None". Details opens with "Saved with Save draft, not with Publish: a change
  here reaches everyone when you save." and "* marks a field you must fill in." (Q14, M1); Key and Name are starred.
  The type starts with a default draft:
  - on Form, one Details section holding a required Title text field;
  - on Workflow, a workflow from Draft to Submitted, its one move, Submit, made by the registrar;
  - on Credit, "Credits nothing.", its JSON an empty `counts_for`.
  Scope is a read-out, "Institution · Kgosi Kgari Teaching Hospital" over "The one scope you can write in.": she may
  save in KGK alone, and a new type starts there, never Global (T300, D52; DESIGN.md: a picker offers exactly what its
  command accepts). So the first Save draft is accepted with no scope chosen. This tool is offers `Not a WBA
  instrument` and the twelve instruments.
  Save draft moves the page to the type's own address, /admin/activity-types/`{ActivityTypeId}`, still on Details, and
  "Draft saved." takes the focus above the tabs (T291 item 3); the address carries no token. The page is then headed
  "Edit KGK Teaching Session Log", and the browser tab says the same: "Edit KGK Teaching Session Log · Wombat" (T190).
  The strip reads Published "Not published", Draft "Saved `D` by Nolwazi Mbatha", and the header offers Save draft,
  Publish and Discard draft….
Note: The key and name cannot collide with a seed, since every seeded key is a bare family or ends `_cpsa`. The type
  has no instrument key, so no tool list restricts which EPA it is filed against (D21, D45).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): New activity type (beside the h1) opened
  /admin/activity-types/new on Details (selected, of five tabs: Details, Form, Workflow, Credit, Publish), h1 and tab
  "New activity type" ("… · Wombat"), Activity types lit; the owner line "Kgosi Kgari Teaching Hospital ·
  Institution"; the strip Published "Not published", Draft "None". Details opens with "Saved with Save draft, not with
  Publish: a change here reaches everyone when you save." and "* marks a field you must fill in."; Key* ("Fixed once
  published.") and Name* starred and aria-required; Scope a read-out, "Institution · Kgosi Kgari Teaching Hospital"
  over "The one scope you can write in." (no radio); This tool is on "Not a WBA instrument", offering it and the
  twelve instruments; Description "0 of 2,000 characters"; Active ticked. The default draft: Form one section Details
  (details) holding "Title · Text · title · Required"; Workflow "Draft, where a new one starts · Submitted, final",
  one move Submit, Draft to Submitted, "The registrar", "The whole form", its JSON one property a line; Credit
  "Credits nothing." and "An activity of this type counts towards no curriculum item, and its encounter date may not
  be after today." over `{` / `"counts_for": []` / `}`. With Key, Name and Description typed, Save draft moved to
  /admin/activity-types/23 (no token) still on Details; "Draft saved." held the focus at 150 ms, 450 ms, 0.9 s and 1.5
  s. Headed and tabbed "Edit KGK Teaching Session Log"; the strip Published "Not published", Draft "Saved 2026-11-12
  by Nolwazi Mbatha"; the header offers Save draft, Publish and Discard draft… (aria-haspopup="dialog"). Re-opened,
  the type opens on Form. {ActivityTypeId} = 23.
Gap: none

### Step 1.27 — The form, and a duplicate key refused
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types/{ActivityTypeId:int}
Do: On the Form tab, edit the Details section through its Edit: key `session`, title `Teaching session`. Edit its
  Title field through its Edit: key `topic`, label `Topic`, type Text, required. Then add five fields to the section with
  its Add field, each opening its own editor:
  - `epa_id`, labelled `EPA`, type EPA, required;
  - `delivered_on`, labelled `Date delivered`, type Date, required;
  - `audience`, labelled `Audience`, type Choice, required, with the options `Interns`, `Medical students`, `Nursing
    staff` and `Registrars`, one per line;
  - `objectives`, labelled `Learning objectives`, type Long text, required;
  - `supervisor_user_id`, labelled `Supervising consultant`, type User, not required, leaving Names a on its default.
  Give Audience the key `topic` by mistake, and press Save draft. Then correct its key to `audience`, reaching it from
  the refusal's line in the summary. Under Form settings, choose Encounter date field `delivered_on`, Entrustment rating
  field "None — this form asserts no entrustment level" (how it opens) and EPA field `epa_id`. Press Save draft again.
Expect: Each Edit opens its editor in place, under its row, its key focused; Add field adds a row "New field" and opens
  its editor under it, Field key focused, so no Edit is pressed for a new field (T398, Q4, S13). The editors open with
  "* marks a field you must fill in." (M1). The field types offered are Text, Long text, Number, Date, Choice,
  Multi-choice, Scale, User, EPA, Likert, Procedure reference, File and Signature, and each row names its type by the
  same label ("EPA", "Long text"), never an enum name (T324).
  - **The User field** shows Names a in place of Options. It defaults to "Assessor (default)", and also offers
    Institutional admin, Coordinator, Committee member and Trainee, by label (T324). Its row reads "User · Names an
    Assessor". The people it offers come from the directory (T102).
  - **The mistaken save** is refused, nothing saved and everything typed kept: the summary above the tabs, "Nothing was
    saved." and "Everything you typed is kept.", takes the focus. Its one line names both fields, after "Form:": "Field
    key 'topic' is used by 2 fields ('Topic' in 'Teaching session', 'Audience' in 'Teaching session'); give each field
    its own key." At each field: "Key 'topic' is also the key of Audience. Give each field its own key." at Topic, and
    "Key 'topic' is also the key of Topic. Give each field its own key." at Audience. The Form tab reads "Form 1
    problem" (Q6, M2).
  - **The summary's line** opens Audience's editor, its Field key focused.
  - **The corrected save** reads "Draft saved.", focused, on the Form tab; the summary and the tab's count are gone. The
    Form settings pickers offer only fields of the matching type, by label with the key after: Encounter date field
    "Date delivered (delivered_on)", EPA field "EPA (epa_id)" (T19).
  - **The live preview** shows one section, Teaching session, with six inputs: a text box, an EPA picker, a date
    input, a choice of four, a long-text box and a person picker. The first five are required.
  - **The EPA picker** offers the 15 PAED EPAs and not the Demo `EPA-001`: an institution's type previews the EPAs of
    the curricula it adopted (S8; T291 item 6; KGK adopted 11.1 at Step 1.20).
  - **The person picker** offers nobody in the preview, and says so under it: "In the preview this offers nobody: it
    offers an active Assessor at the registrar's institution, never the registrar." Whom it offers depends on the
    registrar filing it.
Actual (2026-11-12, T400 replay, wombat_scenario_t400): Each Edit opened its editor in place under its row, its key
  focused (Section key "details", Field key "title"); each opens with "* marks a field you must fill in.". Type offers
  Text, Long text, Number, Date, Choice, Multi-choice, Scale, User, EPA, Likert, Procedure reference, File and
  Signature. Each Add field added a row "New field" and opened its editor under it, Field key ("field_1") focused. The
  User field shows Names a in place of Options: "Assessor (default)" chosen, then Institutional admin, Coordinator,
  Committee member, Trainee; its row "User · Names an Assessor · supervisor_user_id". The mistaken save was refused:
  the summary (role alert, #refusal-summary) took the focus, "Nothing was saved. Everything you typed is kept.", its
  one line "Form: Field key 'topic' is used by 2 fields ('Topic' in 'Teaching session', 'Audience' in 'Teaching
  session'); give each field its own key."; at Topic "Key 'topic' is also the key of Audience. Give each field its own
  key.", at Audience "Key 'topic' is also the key of Topic. Give each field its own key."; the tab named "Form 1
  problem" (at 1280 the badge reads "1 problem", with its space). The line opened Audience's editor, Field key
  ("topic") focused, aria-invalid and described by its words; Topic's the same with its own. Form settings offer
  Encounter date "Date delivered (delivered_on)", Entrustment rating only "None — this form asserts no entrustment
  level", EPA field "EPA (epa_id)". The corrected save read "Draft saved.", focused, on Form; the summary and the
  count gone, the key no longer aria-invalid. Rows: Topic (Text), EPA, Date delivered, Audience (Choice · audience),
  Learning objectives (Long text), Supervising consultant (User · Names an Assessor), five Required. The preview: one
  section, Teaching session, a text box, an EPA picker (Select… and the 15 PAED EPAs, no EPA-001), a date input, a
  choice of the four, a long-text box and a person picker (Select… alone), the first five required, and under it "In
  the preview this offers nobody: it offers an active Assessor at the registrar's institution, never the registrar."
  The sweep with "Form 1 problem" standing (641, 768, 900-1150 by 25, 1115, 1116): the panel never wider than its box,
  one row of tabs, the page unscrolled, every field row's buttons on one line under its label. The mistaken save was
  played once.
Gap: none (T398's "1problem" with no space no longer occurs, fixed by c9742a18)

### Step 1.28 — The workflow, and a `field:` rule refused
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types/{ActivityTypeId:int}
Do: On the Workflow tab, replace the Workflow JSON with the workflow below, but with the cancel transition's actor
  written as `subject|field:topic`. Press Save draft. Then restore the actor to `subject|creator` and press Save draft
  again.
Expect: The first save is refused, nothing saved and the JSON kept as typed: the summary, "Nothing was saved." and
  "Everything you typed is kept.", takes the focus, its one line "Workflow, move Cancel: Transition 'cancel' actor names
  'field:topic', but 'topic' is not a User field; a field: rule must name a User field." (T102). Under the Workflow
  JSON, its words at the place: "Move Cancel cannot be read: 'topic' (Topic) is not a User field, so it names
  nobody.", and the tab reads "Workflow 1 problem" (T398, Q6, M2).
  The second save reads "Draft saved.", focused, on the Workflow tab. The JSON editor holds the JSON as typed until the
  save, then as saved, laid out by Wombat one property a line, in the parser's order ("After each save this shows the
  rules as they were saved, laid out by Wombat, one property a line.", Q13).
  Above it, the saved workflow in words (Q2): "Draft, where a new one starts · Logged, final · Cancelled", and "Moves,
  as saved": Log, Draft to Logged, "The registrar, or whoever filed it", "The whole form", Note No; Cancel, Draft to
  Cancelled, "The registrar, or whoever filed it", "Formats only", No. So the registrar, or whoever filed the log for
  them, either logs the session or cancels the draft; logging checks the whole form (`validation: all`), and
  cancelling checks formats only (`draft`, T105).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): The first save, with the cancel actor `subject|field:topic`,
  was refused: the summary took the focus, "Nothing was saved. Everything you typed is kept.", its line "Workflow,
  move Cancel: Transition 'cancel' actor names 'field:topic', but 'topic' is not a User field; a field: rule must name
  a User field."; under the Workflow JSON "Move Cancel cannot be read: 'topic' (Topic) is not a User field, so it
  names nobody.", the JSON aria-invalid and described by those words then the help; the JSON kept exactly as typed;
  the tab "Workflow 1 problem". The summary's line focused the JSON. Restored to `subject|creator`, the second save
  read "Draft saved.", focused, on Workflow, the summary, the count and aria-invalid gone. The JSON now laid out one
  property a line under "After each save this shows the rules as they were saved, laid out by Wombat, one property a
  line." Above it: "Draft, where a new one starts · Logged, final · Cancelled", and "Moves, as saved": Log, Draft,
  Logged, "The registrar, or whoever filed it", "The whole form", No; Cancel, Draft, Cancelled, "The registrar, or
  whoever filed it", "Formats only", No. The sweep with "Workflow 1 problem" standing (641, 768, 900-1150): nothing
  wider than its box, one row of tabs, page unscrolled; the moves table stacked to 1000 and its narrowest spare 181 px
  at 1025.
Gap: none

The workflow for Step 1.28. The DSL, including `editable_by` and the actor grammar (`subject`, `creator`, `role:`,
`scope:`, `field:`), is described in CUSTOMIZATION.md:

```json
{
  "version": 1,
  "initial_state": "draft",
  "states": [
    { "key": "draft", "label": "Draft" },
    { "key": "logged", "label": "Logged", "terminal": true },
    { "key": "cancelled", "label": "Cancelled" }
  ],
  "transitions": [
    { "key": "log", "from": "draft", "to": "logged", "actor": "subject|creator", "validation": "all" },
    { "key": "cancel", "from": "draft", "to": "cancelled", "actor": "subject|creator", "validation": "draft" }
  ]
}
```

### Step 1.29 — The credit rules
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types/{ActivityTypeId:int}
Do: Open the Credit tab. Leave the Credit rules JSON as `{"counts_for": []}`.
Expect: The Credit tab reads "Credits nothing." and "An activity of this type counts towards no curriculum item, and
  its encounter date may not be after today." above the Credit rules JSON, which is laid out as saved: `{`, then
  `"counts_for": []`, then `}` (T398, Q2, Q13). The type credits nothing. The save accepts an EPA field with no credit
  directive (T137, `EvidenceEpa.EnsureCreditAgrees`). Each log is stamped with its EPA, which activity lists show.
  A type that credits nothing is held to one encounter-date rule only: the date may not be after today (T160). It is
  not held to the programme start, and it gets no 14-day late-filing warning (`EncounterDatePolicy.CanCredit`, D15).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): The Credit tab reads "Credits nothing." and "An activity of
  this type counts towards no curriculum item, and its encounter date may not be after today." above the Credit rules
  JSON, laid out as saved: `{`, `"counts_for": []`, `}`, under the help "After each save this shows the rules as they
  were saved, laid out by Wombat, one property a line."; left unchanged. The saves of Steps 1.27 and 1.28 were
  accepted with the EPA field set and no credit directive. The builder's sweep on Credit (900-1150, 1115, 1116):
  nothing wider than its box, one row of tabs, page unscrolled. States capture: in a second page,
  /admin/activity-types read "23 activity types." with the KGK row first, Set by "Kgosi Kgari Teaching Hospital" over
  "Institution", Published "Not published", Draft "Saved 2026-11-12", Edit; captured as
  states/activity-types-list--draft.png.
Gap: none

### Step 1.30 — Publish version 1
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types/{ActivityTypeId:int}
Do: Press Publish, from the Credit tab, where Step 1.29 leaves it. Then open Details, and then the Publish tab.
Expect: "Published version 1." takes the focus above the tabs, and Credit stays selected: a publish keeps the tab it was
  pressed from (T398, Q20). Discard draft… is gone, and Publish is unavailable (aria-disabled, so it keeps its place in
  the tab order) with its reason beside it as text: "Save a draft to publish." (S5). The strip reads Published "Version
  1, `D`, Nolwazi Mbatha" and Draft "None". There are no publish warnings and no question, since there is no earlier
  version to compare against (Q16).
  - **Details:** the Key is a read-out, `kgk_teaching_log` over "Fixed: version 1 is published.", and the result still
    reads in its region: a tab press does not clear it.
  - **The Publish tab:** "There is no draft to publish: version 1 is what registrars file. Save a draft to publish.";
    Versions, one row: 1, `D`, Nolwazi Mbatha, and "Activities filed under a version stay on it."; Publish version 2
    unavailable, with "Save a draft to publish." under it.
Actual (2026-11-12, T400 replay, wombat_scenario_t400): Publish, pressed from Credit, asked nothing (no dialog, no
  warnings): "Published version 1." took the focus above the tabs, Credit stayed selected, the address kept no token.
  Discard draft… is gone; Publish is aria-disabled="true" (not disabled, aria-describedby publish-reason), still in
  the tab order (Tab from Save draft reaches it), with "Save a draft to publish." beside it as text; Enter on it does
  nothing (the result unchanged, no dialog). The strip reads Published "Version 1, 2026-11-12, Nolwazi Mbatha", Draft
  "None". Details pressed: the result still reads "Published version 1."; Key a read-out, `kgk_teaching_log` over
  "Fixed: version 1 is published." (no input). The Publish tab: "There is no draft to publish: version 1 is what
  registrars file. Save a draft to publish."; Versions ("Published versions") one row 1, 2026-11-12, Nolwazi Mbatha;
  "Activities filed under a version stay on it."; Publish version 2 aria-disabled with "Save a draft to publish."
  under it. The sweep (900-1150, 1115, 1116) on Details and Publish: nothing wider than its box, one row of tabs, page
  unscrolled; the versions table stacked at 900, its narrowest spare 298 px at 925 (398 at 1025).
Gap: none (the result's survival across a tab press, not seen by T398, is seen here)

### Step 1.31 — KGK's type in the list
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types
Do: Press Activity types in the trail and read the list. Then search `KGK` and press Show.
Expect: "23 activity types." above the table, 23 rows, and no two share a name. Her own type comes first, then the
  others by name in one run, interleaved, not grouped (T398, Q11: "Mini-CEX" and "Mini-CEX (Paediatrics)" are
  neighbours); the groups below are for reading, not the page's order:
  - `KGK Teaching Session Log`, set by "Kgosi Kgari Teaching Hospital" over "Institution", Published "Version 1", Draft
    "None", Active, and Edit, named for its row ("Edit KGK Teaching Session Log");
  - the twelve `*_cpsa` types, set by "CPSA" over "Speciality · Paediatrics", the two system-managed ones with their
    release's line;
  - the ten Demo types, set by "DEMO-C" over "Speciality · General Medicine" (T291 item 5).
  Her own type's row offers Edit, and every other row View (T300). The search leaves that first row only, under "1 of
  23 activity types match “KGK”.", which takes the focus. Which of these types a KGK registrar is offered is checked
  in Act 2.
Note: The no-match state is read here too (states.md): searched for `zzz`, the page reads 'No activity types match
  "zzz".' and "The search is kept above. Clear it to see all 23.", with Clear the search, not the empty catalogue's
  words (T326).
Actual (2026-11-12, T400 replay, wombat_scenario_t400): No Back to list on the builder; the trail's Activity types
  opened the list: "23 activity types.", 23 rows, 23 distinct names. Her own row first: KGK Teaching Session Log, Set
  by "Kgosi Kgari Teaching Hospital" over "Institution", Published "Version 1", Draft "None", Active, Edit ("Edit KGK
  Teaching Session Log"); then the other 22 in one run by name ("Mini-CEX" and "Mini-CEX (Paediatrics)" neighbours),
  each View, the CPSA rows "CPSA" over "Speciality · Paediatrics" with the two release lines, the Demo rows "DEMO-C"
  over "Speciality · General Medicine". `KGK` and Show: "1 of 23 activity types match “KGK”." focused, that row alone.
  `zzz` and Show: "No activity types match "zzz".", "The search is kept above. Clear it to see all 23." and Clear the
  search, the panel focused, `zzz` kept, no table; Clear the search put the focus in the emptied search, "23 activity
  types.". At 390 the page is 390 px wide, no sideways scroll, no control under 44 px. The sweep (23 rows, 900-1100,
  1024, 1125-1175): stacked to 1150, a table from 1151, never wider than its container, page unscrolled; the narrowest
  spare 172 px at 1151 (196 at 1175). Every column at 1280 (972 in 972): Name 374, Set by 261, Published 101, Draft
  68, Status 75, Actions 94 px; every name one line (with its key and release line up to three), Set by's two pieces
  one line each, the rest one line; no one-word piece; the smallest band beside a widest line 32 px.
Gap: none (the list stacks to 1150 since 277e4a78; the T398 Actual read a table from 1025)

## Act 1 outcome state

Replay check (2026-11-12, T400 replay, wombat_scenario_t400): every query matches, with 3 successful Save drafts and 2
refusals (Step 1.27's duplicate key and Step 1.28's field: rule were each played once). The audit holds no failed
AdoptCurriculumCommand. The three failed rows store the refusals' own words ("A college is required for a college
administrator.", and Steps 1.27's and 1.28's summary lines without their "Form:" and "Workflow, move Cancel:").

Beside the ignored Demo College, Demo Institution and their catalogue, the database now holds:
- **The CPSA's seeded catalogue, unchanged:**
  - the College (`CPSA`, seed key `cpsa`);
  - the Paediatrics speciality and its Paediatrics sub-speciality, which defaults to the v11.1 ladder;
  - the ladder itself: `1`, `2`, `3a`, `3b`, `4`, `5`, at ranks 1 to 6;
  - 15 national EPAs;
  - curriculum 11.1, effective 2026-01-01, with 15 national items.
- **KGK** (`Kgosi Kgari Teaching Hospital`), active, created by the Administrator, with no seed key.
- **Two new accounts:** Dr Kruger, CollegeAdmin of the CPSA, and Prof Mbatha, InstitutionalAdmin of KGK, and KGK's only
  user. Both of their invitations are used.
- **One adoption:** KGK adopted `Paediatric EPA Curriculum` 11.1, and the adoption is active.
- **13 activity types in KGK's reach:**
  - the twelve `*_cpsa` types, scoped to the Paediatrics speciality, two of them system-managed;
  - `kgk_teaching_log`, scoped to KGK, at version 1, with no draft.

There are still no activities, no trainee or assessor profiles and no committee panel: those need the people Act 2
invites.

Run these queries with psql against the replay's database. The comment under each query is the expected result.

```sql
SELECT "Name", "ShortCode", "IsActive" FROM "Colleges" WHERE "SeedKey" = 'cpsa';
  -- College of Paediatricians of South Africa | CPSA | t
SELECT s."Name", e."Name" AS default_scale FROM "SubSpecialities" s
  LEFT JOIN "EntrustmentScales" e ON e."Id" = s."DefaultEntrustmentScaleId"
  WHERE s."SeedKey" = 'cpsa:paediatrics:paediatrics';
  -- Paediatrics | CPSA Paediatric Entrustment Scale v11.1
SELECT string_agg(l."Label", ' ' ORDER BY l."Order") FROM "EntrustmentLevels" l
  JOIN "EntrustmentScales" e ON e."Id" = l."ScaleId" WHERE e."SeedKey" = 'cpsa:scale:v11.1';
  -- 1 2 3a 3b 4 5
SELECT count(*) FROM "Epas"
  WHERE "SeedKey" LIKE 'cpsa:paediatrics:epa:%' AND "OwningInstitutionId" IS NULL AND "IsActive";
  -- 15
SELECT i."QuotaPeriod", i."RequiredCount", count(*) FROM "CurriculumItems" i
  JOIN "Curricula" c ON c."Id" = i."CurriculumId"
  WHERE c."SeedKey" = 'cpsa:paediatrics:curriculum:v11.1' AND i."OwningInstitutionId" IS NULL
  GROUP BY 1, 2 ORDER BY 1, 2;
  -- 0 | 1 | 5   (0 = per academic year)
  -- 1 | 1 | 2   (1 = per semester)
  -- 1 | 2 | 1
  -- 1 | 3 | 7
SELECT "Name", "ShortCode", "ContactEmail", "IsActive", "SeedKey" IS NULL AS unseeded
  FROM "Institutions" WHERE "ShortCode" = 'KGK';
  -- Kgosi Kgari Teaching Hospital | KGK | paeds-admin@kgk.wombat.local | t | t
SELECT u."Email", u."FirstName", u."LastName", r."Name" AS role, i."ShortCode" AS institution, c."ShortCode" AS college
  FROM "AspNetUsers" u
  JOIN "AspNetUserRoles" ur ON ur."UserId" = u."Id"
  JOIN "AspNetRoles" r ON r."Id" = ur."RoleId"
  LEFT JOIN "Institutions" i ON i."Id" = u."InstitutionId"
  LEFT JOIN "Colleges" c ON c."Id" = u."CollegeId"
  WHERE u."Email" IN ('kruger@cmsa.wombat.local', 'mbatha@kgk.wombat.local') ORDER BY u."Email";
  -- kruger@cmsa.wombat.local | Anton | Kruger | CollegeAdmin | (null) | CPSA
  -- mbatha@kgk.wombat.local | Nolwazi | Mbatha | InstitutionalAdmin | KGK | (null)
SELECT count(*) FROM "AspNetUsers" u JOIN "Institutions" i ON i."Id" = u."InstitutionId" WHERE i."ShortCode" = 'KGK';
  -- 1
SELECT "Email", "TargetRole", "UsedOn" IS NOT NULL AS used, "RevokedOn" IS NULL AS not_revoked
  FROM "Invitations" ORDER BY "Id";
  -- kruger@cmsa.wombat.local | CollegeAdmin | t | t
  -- mbatha@kgk.wombat.local | InstitutionalAdmin | t | t
SELECT i."ShortCode", c."Name", c."Version", a."AdoptedOn" = CURRENT_DATE AS today, a."IsActive"
  FROM "InstitutionCurriculumAdoptions" a
  JOIN "Institutions" i ON i."Id" = a."InstitutionId" JOIN "Curricula" c ON c."Id" = a."CurriculumId";
  -- KGK | Paediatric EPA Curriculum | 11.1 | t | t   (one row; AdoptedOn is the UTC date of Step 1.20)
SELECT "Key", "Scope", "SystemManaged", "WbaToolKey", "Version", "StagingSchemaJson" IS NULL AS no_draft
  FROM "ActivityTypes" WHERE right("Key", 5) = '_cpsa' OR "Key" = 'kgk_teaching_log' ORDER BY "Key";
  -- 13 rows, all Version 1 with no draft. Scope is 2 (Speciality) on the twelve seeded types and 1 (Institution) on
  -- kgk_teaching_log. SystemManaged is set on msf_cpsa and learner_feedback_cpsa only, and WbaToolKey is null on
  -- kgk_teaching_log only.
SELECT count(*) FROM "ActivityTypes";
  -- 23
SELECT t."ScopeId" = i."Id" AS at_kgk,
       t."SchemaJson"->>'observation_date_field' AS date_field,
       t."SchemaJson"->>'evidence_epa_field' AS epa_field,
       t."SchemaJson"->>'rated_level_field' IS NULL AS unrated,
       jsonb_array_length(t."SchemaJson"->'sections'->0->'fields') AS fields,
       t."CreditRulesJson"->'counts_for' AS counts_for,
       (SELECT count(*) FROM "ActivityTypeVersions" v WHERE v."ActivityTypeId" = t."Id") AS versions
  FROM "ActivityTypes" t, "Institutions" i WHERE t."Key" = 'kgk_teaching_log' AND i."ShortCode" = 'KGK';
  -- t | delivered_on | epa_id | t | 6 | [] | 1
SELECT "Action", "Success", count(*) FROM "AuditEntries"
  WHERE "Action" IN ('IssueInvitationCommand', 'CreateInstitutionCommand', 'AcceptInvitationCommand',
                     'AdoptCurriculumCommand', 'SaveActivityTypeDraftCommand', 'PublishActivityTypeDraftCommand')
  GROUP BY 1, 2 ORDER BY 1, 2;
  -- AcceptInvitationCommand | t | 2
  -- AdoptCurriculumCommand | t | 1
  -- CreateInstitutionCommand | t | 1
  -- IssueInvitationCommand | f | 1          (Step 1.5's first press)
  -- IssueInvitationCommand | t | 2
  -- PublishActivityTypeDraftCommand | t | 1
  -- SaveActivityTypeDraftCommand | f | 2    (Steps 1.27 and 1.28's refusals)
  -- SaveActivityTypeDraftCommand | t | n    (one per successful Save draft: at least 3)
```

After the queries, `pg_dump -Fc` the database to `recovery/scenario-post-act1.dump`.

## Handoff to Act 2

Act 2 runs on Prof Mbatha's account and the accounts she invites. It needs no Administrator and no CollegeAdmin. From
Act 1 it needs:
- **Mbatha's account** at KGK. She issues every Act 2 invitation.
- **KGK's active adoption of 11.1.** Because of it, her invitation form offers the Paediatrics speciality and
  sub-speciality (T092), and admission offers curriculum 11.1.
- **The ids this act recorded:**

  | Id | Is | Recorded in |
  |---|---|---|
  | `{CollegeId}` | the CPSA | Step 1.3 |
  | `{ScaleId}` | `CPSA Paediatric Entrustment Scale v11.1`, which the STAR and rating pickers keep to | Step 1.4 |
  | `{InstitutionId}` | KGK | Step 1.6 |
  | `{SpecialityId}` | Paediatrics, the speciality | Step 1.12 |
  | `{SubSpecialityId}` | Paediatrics, the sub-speciality | Step 1.13 |
  | `{CurriculumId}` | `Paediatric EPA Curriculum` 11.1 | Step 1.17 |
  | `{ActivityTypeId}` | `kgk_teaching_log` | Step 1.26 |

  Also record the ids of the ten `*_cpsa` types a registrar files, for Act 3. The list's Edit links carry them.
- **What the teaching log asks for.** Its Supervising consultant field is optional, and it names an active Assessor at
  the registrar's institution. From Act 2 on, a KGK registrar's log may name one of the consultants Act 2 creates, or
  leave the field blank.

Kruger returns in Act 6 to maintain the catalogue. The Administrator returns in Act 6 and the appendix.
