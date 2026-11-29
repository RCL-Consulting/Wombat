# T403 step 7 — the replay brief (one agent per act, in order, against an SMTP sink)

Adapted from `design/flows/18-platform-operations/replay-brief.md` (T400), with flows 17's and 18's lessons (BRIEF § 11:
the app and now the sink started detached, no hand-back before the act's dump, the earlier flow's password file never
read, a flow that shows stored text reads it by SQL). Flow 19 is the first flow whose output is not a page: what each
act checks is mostly mail, read in an SMTP sink by its reader, subject, words, links and text twin.

**The whole runbook, in order, on a fresh database.** BRIEF § 9 says that for flows 19 and 20 "the steps replay" means
the steps that send the output, and that when a flow's steps span the acts the replay is the whole runbook in order.
Flow 19's steps do: mail is sent from Step 1.5 to Step A.7.2, in every act, and the build also changed pages in acts
3, 4, 5 and the appendix (the reminder dialog, the lodge block, the former trainee's menu, My data rights' help). A copy of a
`recovery/scenario-*-post-act*.dump` is not a fresh database; it serves only the scratch steps and the states pass 2.

**The run:** seven Opus agents in order, one per act (1, 2, 3, 4, 5, 6, A); then one agent for the mail baseline (the
mail pass); then two for the states (pass 1 the reads, pass 2 the scratch writes). **Ten agents**, at CLAUDE.md's
ceiling, and about a working day: flow 01's whole runbook took about five hours, and every act here adds the mail
checks. Each agent is handed one prompt file from `<G>` (below), written by `<G>\make_prompts.py` from this file:
`act-1.txt` … `act-6.txt`, `act-A.txt`, `mail.txt`, `states-1.txt`, `states-2.txt`. Re-run
`python -I <G>\make_prompts.py --date YYYY-MM-DD` if the replay starts on a day other than 2026-11-29, or after editing
this file.

- `<G>` = `C:\Users\Renier\AppData\Local\Temp\claude\67560d182d14635f\6089a628-e941-4def-906b-dc33595f56a3\scratchpad\g403`
  (this replay's own scratch: an empty `replay-pw.env`, `sink\`, `pw\`, the prompts).
- `<PW>` = `<G>\pw`: `lib.mjs` (launch, context, login, logout, waitBlazor, BASE), new for this replay. Flow 18's
  `pw` folder (`…\e81867ab-…\scratchpad\pw`) has lost its `lib.mjs` and its packages' `package.json` files (observed
  2026-11-29), so it is not used.
- The replay app: **port 5186**, database **`wombat_scenario_t403`**, published from master at `c992db54` or later.
  Scratch apps: **port 5187**. Neither 5180 (flow 18's replay) nor 5184 (flow 19's sweep) is used, so no stale process
  of theirs can be mistaken for this one; on 2026-11-29 nothing listened on 25, 5080, 5180–5188 or 5280 (observed).
- Snapshots: `recovery/scenario-t403-post-act<N>.dump`. Kept and never touched: `wombat_scenario_t403_sweep` (the
  build sweep's), `wombat_scenario_t400` and its scratches, `wombat_scenario_t398`.

## The integrator's setup (nothing of it is done yet)

1. **Ports.** `Get-NetTCPConnection -State Listen | ? LocalPort -in 25,5186,5187` returns nothing. If 25 is taken,
   stop: Development sends to `localhost:25` and nothing else may answer there.
2. **Playwright.** `npm install --prefix <G>\pw playwright-core@1.56.1` (the replay drives the machine's Chrome,
   `channel: 'chrome'`, so no browser is downloaded). Check: `node -e
   "import('file:///<G>/pw/lib.mjs').then(m=>console.log(m.BASE))"`.
3. **The database and the app's build.** `powershell -File tools\scenario-replay.ps1 create wombat_scenario_t403`, then
   `powershell -File tools\scenario-replay.ps1 publish` from master (`c992db54` or later).
4. **The sink, detached, before the app:** `Start-Process node -ArgumentList '<G>\sink\sink.mjs' -WindowStyle Hidden`;
   then `python -I <G>\sink\mail.py status` shows both `[127.0.0.1]:25` and `[::1]:25` answering
   "220 wombat-replay-sink ESMTP" and 0 mails stored.
5. **The app, detached, on the sink:** `Start-Process powershell -ArgumentList
   '-File','tools\scenario-replay.ps1','start','wombat_scenario_t403','5186','smtp=keep' -WindowStyle Hidden`; poll
   `http://localhost:5186/account/login` for 200.
6. Hand `act-1.txt` to the first agent. After each act: its dump exists, its Actual lines are written, `mail.py
   status` still answers; commit the act file (`docs(runbook): act N replayed against flow 19 (T403)`); hand on the
   next. After act A, read one 1280 capture of each page flow 19 changed (3.31's dialog, 4.43's lodge block, 5.21's
   menu, 5.22's review, A.2.3's help) before the mail pass, then the mail pass, then the states passes.
7. After the passes: `python -I design/tools/check_baseline_paths.py` reports `missing 0`; stop the app (by the id of
   the process listening on 5186, its command line read first) and the sink (`sink.pid`).

## The sink: how the app is pointed at it, and how a mail is read

**Pointing the app.** `tools/scenario-replay.ps1 start <db> <port> smtp=keep` leaves `appsettings.Development.json`'s
Email section in force: `SmtpHost` `localhost`, `SmtpPort` 25, `UseSsl` false, no `SmtpUser`, `FromAddress`
`noreply@wombat.local`, `TimeoutSeconds` 10. Without `smtp=keep` the tool passes `--Email:SmtpHost=` and every mail goes
to the log (the log sender, `Stub email` lines with no address). Wombat.Web's user secrets hold no `Email` key (read
2026-11-29, key names only: `ConnectionStrings:DefaultConnection`, `Wombat:PseudonymSalt`), so nothing outranks the
Development settings. `MailKitEmailSender` connects with `StartTlsWhenAvailable`; the sink offers no STARTTLS, so the
session is plain. Every mail is `multipart/alternative`: the text twin and the HTML. The worker tries three times (2 s
and 4 s apart), then drops the mail and records the drop: Home's Mail line then reads Failing for 24 hours. **So the
sink is started before the app and must stay up**: every act checks it first.

**The sink** (`<G>\sink\sink.mjs`, Node 22, no packages) listens on `127.0.0.1:25` and `[::1]:25` ("localhost" may
resolve to either), accepts every message and writes it as received to `<G>\sink\mail\NNNNN.eml` with a line in
`<G>\sink\index.jsonl` (seq, received UTC, envelope from and to, file). The numbering continues across restarts. An
address in `<G>\sink\refuse.txt` is answered 550 (for a states row that stages a refusal; no act uses it). Its own log,
`sink.log`, names no address.

**Reading a mail** (`<G>\sink\mail.py`, stdlib, `python -I`):
- `status`: whether both addresses answer, how many mails are stored.
- `list [--since N] [--to X]`: one line a mail: seq, received in SAST, To, Subject.
- `show N`: decodes mail N into `<G>\sink\parsed\N.html`, `N.txt` and `N.json` (To, From, Reply-To, Subject, every link
  of each part), and prints the To, From and Reply-To, the Subject, the preheader, the h1, the counts of `<style>`,
  `<img>` and remote resources, every link of the HTML and of the text with each one-time token masked, whether the
  two parts' links agree, and the text part. A long subject arrives folded; `show` unfolds it.
- `links N`: the links whole, as JSON, for a script to open. A token is never copied into the runbook or a tracked file.
- `search TEXT [--logs C:\dev\Wombat\.scenario-app]`: every mail whose subject, HTML text or text part holds TEXT
  (ignoring case and runs of spaces), and with `--logs` every line of the app's logs; exit 1 when none.
- `capture N OUTBASE`: `OUTBASE.html` and `OUTBASE.txt`, each token replaced by `PLACEHOLDER-TOKEN-` padded with x to
  its own length (design/baseline/mail/'s rule since T336). The PNG is `node <G>\sink\shot.mjs OUTBASE.html OUTBASE.png
  600`, which also prints the page's `scrollWidth` and `clientWidth`, the shortest link cell and whether the preheader
  shows; `--strip-style` drops every `<style>` block first.

**Tags** are not in the mail: the worker logs them, "Email ‹ref› (tags: …) sent on attempt 1.", in
`.scenario-app\wombat_scenario_t403.log`. Match a mail to its line by order and time (the log names no address).

**What changes against the T400 replay's reading:** links come from the sink (the registration and MSF links, Steps 1.8,
1.10, 2.8, 2.10, 2.18, 2.27 and 3.39 to 3.42) with each mail addressed to its reader, so 3.39's Note (match each link
to its invitee by `TokenSelector`) is the log sender's and not needed; no `Stub email` lines are written.

## The sink-mode items lane W left (each is `runbook-wrong (sink)` where it fails, never a regression)

Lane W wrote the mail Expects as read in the sink, and the fix pass (build review S4) marked 1.1, 2.16 and 2.26. These
still read the log sender's way or are otherwise not reachable as written:
- **1.1** Mail's OK sentence is "Nothing sent since ‹time› SAST; none waiting; none dropped in the last 24 hours.",
  where the time is the mail outcomes' window start, **now less 90 days**
  (`AdministratorDashboardSummaryDto.WindowStart`), not "the app's start" as the Expect says.
- **1.5, 1.7, 2.2, 2.7** expect Delivery "Being sent" on the row. With the sink the worker reports each send within
  seconds: read the row as the result lands, and again after a reload 10 s later, and quote both.
- **2.26** cannot be played as its Note says. Its invitation went out at 2.16 against the sink and was reported sent
  (`SentOn` set), and a restart without `smtp=keep` does not unset it, so the row would read "Sent" and offer no Resend
  (`ResendInvitation.cs:126`). **Played with a stand-in, as 3.43's Note does for the MSF link** (operator's decision
  R1, recommended): at least an hour after 2.16, `UPDATE "Invitations" SET "SentOn" = NULL WHERE "Email" =
  'duplessis@kgk.wombat.local' AND "UsedOn" IS NULL AND "RevokedOn" IS NULL;` (one row; read it first). The row then
  reads "Not delivered" exactly as the log sender's would (nothing heard for an hour, `Invitation.DeliveryOf`), with no
  "Check the address" (no failure counted). The app stays on the sink; the resend's mail (R3-I03) is read in the sink
  with its address. After the resend the row reads "Sent" within seconds, not "Being sent". If the session refuses the
  UPDATE, mark 2.26 not-played citing T337 and play on.
- **3.37** "9 links are still being sent." may read as delivered by the first reload: quote what is shown.
- **3.43** plays its prescribed stand-in; after the resend, "1 link is still being sent." may already read delivered.
- **A.2.6's Note** ("On dev, where no mail worker reports, it counts that mail as 'not reported before the job ran
  again'") is the log sender's: against the sink the earlier run's mail is counted sent.
- **A.6.2** expects Mail "Not configured", "Mail is written to the log, not sent." (lane W left it). Against the sink it
  reads OK, "Mail is sent. Last sent ‹YYYY-MM-DD hh:mm› SAST; none waiting; none dropped in the last 24 hours."
- **The outcome-state paragraphs** dated by the T400 replay (log counts, "Stub emails", act 5's and the appendix's
  sink contents) are records, not steps: no agent edits them; each act gives its sink counts in its notes. Every
  "Stub email" or "stub" in a dated T400 Actual goes when the replay replaces that Actual; none is left in a Do,
  Expect or Note line (lane W's search).
- **`coverage.md:173–174`** still give My committee reviews' and a review's roles as "Trainee, Administrator"; since
  T403 (Q18) both are `TraineeOrFormerTrainee`. Not a step: the integrator's, after the replay.
- **`states.md:141`** (`home--administrator`, Mail Not configured "At Step 1.1") is the log sender's and is not reached
  in this replay; its T400 capture stands (Home is unchanged by flow 19).

## The jobs, and how the replay triggers them

Every job reads the real clock. A step runs one with **Run now** on `/admin/jobs` as devadmin, which answers "Ran
‹key›: Succeeded at ‹YYYY-MM-DD hh:mm› SAST." above the list, focused, and adds a Run history row Ran by "Demo
Administrator". The scheduler also runs each job at its own time (SAST; cron in UTC): `entrustment-decision-expiry`
05:30, `audit-log-retention` 05:00, `scheduled-job-run-retention` 06:00, `activity-draft-nudge` 09:00,
`msf-invitation-expiry-reminder` 10:00, `assessor-pending-nudge` 11:00, `weekly-coordinator-digest` Mondays 10:00,
`msf-campaign-auto-close` hourly; and at the first start, within 30 seconds, every job never run whose time fell in the
last day.

| Job | Mails | Run now at | The story expects |
|---|---|---|---|
| `assessor-pending-nudge` | R3-N01's shape to each nominee with a request waiting more than 5 days | 3.32 (after 3.30's ageing), A.2.8 | 3.32: Dr Zulu and Dr Patel, one each; A.2.8: Dr Khumalo, and Dr Patel for du Plessis's portfolio review, which still waits |
| `activity-draft-nudge` | R3-N04 to a draft's subject, drafts untouched 14 days | A.2.8 (after its ageing) | Dr Mahlangu, one |
| `weekly-coordinator-digest` | R3-G01 or G02's shape to each Coordinator not opted out | A.2.4, A.2.6 | A.2.4: none to Mr Smit (opted out at A.2.3); A.2.6: one to him. The Demo Institution's dev coordinator gets one each run: ignored |
| `entrustment-decision-expiry` | R3-S03/S04 at 30 and 7 days before a STAR's expiry (one notice a run, the highest stage passed and not yet sent), R3-S05 once when it expires (Q20, Q10); none to a locked account (T389) | A.2.9 | Whatever the story's STARs reach: PAED-010 at level 4 is issued at 4.27 expiring `D+20`, inside 30 days, until 5.6's pre-graduation STARs replace it (inferred from the boards' note). Any expiry notice in the sink is traced to its run and its STAR |
| `msf-invitation-expiry-reminder` | R3-M04 two days before a respondent's last day | A.2.9 | None: the campaign's last day is `D+14`, and it is closed at 3.44 |
| the other three | nothing | A.2.9 | as A.2.9's Expect |

**A scheduled run inside the replay can mail.** Acts 3 and A age rows for the nudges; if 09:00 or 11:00 SAST passes
after an ageing and before its Run now, the scheduler sends first, and a replay started on a Sunday (D = 2026-11-29)
and running past Monday 10:00 SAST gets a scheduled weekly digest. Every mail no step caused is traced to its run (Run
history, Ran by "Scheduler") and named in the act's notes; it is not counted as a step's mail, and a count it moves
(A.2.4's skip line, A.2.10's "2 runs.") is traced to it before it is called a finding.

## What flow 19 changed, step by step

Lane W (`dcd72953`) and the fix pass rewrote 74 steps: act 1 five, act 2 nine (and its head), act 3 twenty-six, act 4
ten, act 5 seven (and its outcome), act 6 two, the appendix fifteen (and its outcome), with README § Mail and its
example 3.4. Their Actuals are T400's (2026-11-12, the log sender) and predate T403: each is replaced as usual.
Unchanged steps that send mail are played and read the same way: 2.17 (the right address's invitation), 2.30 (Dr
Ndlovu's admission), 5.17 (the graduation mail, read at 5.18). **The mail checks below are what each act's prompt
carries; "mails nobody" checks are marked (none).** Board ids are round 3's (`design/flows/19-emails/round-3/`; A9: a
step citing "R2-…" means the R3 board of that id). Every link is absolute on `http://localhost:5186`.

### Act 1
- **1.1** Home's Mail line against the sink: OK, "Nothing sent since ‹D−90 days hh:mm› SAST; none waiting; none dropped
  in the last 24 hours." (sink-mode item: the Expect's "the app's start" is the window start). Capture it also as
  `design\baseline\states\home--administrator-mail-idle.png` (1280, from the top) if it reads as that `states.md` row.
- **1.5** R3-I02 → kruger@cmsa.wombat.local, "Your Wombat invitation: College admin at College of Paediatricians of
  South Africa", tags `invitation` only (the log); h1 "Register for Wombat"; "You are invited to Wombat as College admin
  at College of Paediatricians of South Africa." and "Register with the link below. It is yours alone, and it works
  until `D+14`."; Register for Wombat, `/account/register/start?token=…`; no inviter, no "Questions about this
  invitation" line (Q14: the Administrator issued it). The row's Delivery: sink-mode item.
- **1.7** R3-I02's shape → mbatha@kgk.wombat.local, "Your Wombat invitation: Institutional admin at Kgosi Kgari Teaching
  Hospital", "You are invited to Wombat as Institutional admin at Kgosi Kgari Teaching Hospital."; no inviter.
- **1.8, 1.10** open Dr Kruger's and Prof Mbatha's links from their mails in the sink.
- Sink after act 1: **2 mails**.

### Act 2
- **2.2** R3-I01's shape → smit@kgk.wombat.local, "Your Wombat invitation: Coordinator at Kgosi Kgari Teaching
  Hospital": "Nolwazi Mbatha invited you to Wombat as Coordinator at Kgosi Kgari Teaching Hospital." and "Questions
  about this invitation: ask Nolwazi Mbatha." (Q14: an active InstitutionalAdmin issuer is named).
- **2.3** three, "Your Wombat invitation: Committee member at Kgosi Kgari Teaching Hospital", "… as Committee member in
  Paediatrics at Kgosi Kgari Teaching Hospital." (zulu@, naidoo@, botha@). **2.4** two, "… Assessor at …", "… as
  Assessor in Paediatrics / Paediatrics at …" (patel@, khumalo@). **2.5** vanrensburg@sun.wombat.local, "… as Committee
  member at Kgosi Kgari Teaching Hospital." (no speciality). **2.6** mokoena@, "… Speciality admin …", "… in
  Paediatrics …"; the refused first press mails nobody. **2.7** sithole@, "… Sub-speciality admin …", naming Nolwazi
  Mbatha; the refused first mails nobody; the sink holds 11 invitation mails, each tagged `invitation`.
- **2.16** five R3-I01 → molefe@, dlamini@, duplessis@, mahlangu@ and ndlvou@kgk.wombat.local, "Your Wombat invitation:
  Trainee at Kgosi Kgari Teaching Hospital": "Nolwazi Mbatha invited you to Wombat as Trainee in Paediatrics /
  Paediatrics at Kgosi Kgari Teaching Hospital.", "Register with the link below. It is yours alone, and it works until
  `D+14`.", Register for Wombat, then "You got this email because Nolwazi Mbatha invited ‹address› to Wombat." and
  "Questions about this invitation: ask Nolwazi Mbatha."; each row Delivery "Sent" within seconds. States:
  `invitations-list--sent` (after a reload once the rows read Sent).
- **2.17** the revoke mails nobody (no new mail to ndlvou@); the right address, ndlovu@, gets R3-I01's shape.
- **2.26** (the stand-in, sink-mode item) R3-I03 → duplessis@, "Your new Wombat invitation link: Trainee at Kgosi Kgari
  Teaching Hospital": "Nolwazi Mbatha invited you to Wombat as Trainee in Paediatrics / Paediatrics at Kgosi Kgari
  Teaching Hospital." and "This is a new link. It replaces the link in the earlier email, which no longer works. It is
  yours alone, and it works until `D+14`.", the new link; names Nolwazi Mbatha, the original issuer, never the presser
  (Q14). States: `invitations-list--not-delivered` (before Resend), `invitations-list--resent` (after). 2.27's old
  link is refused.
- **2.29** four R3-D01 → molefe@, dlamini@, duplessis@, mahlangu@, "You are admitted: Paediatric EPA Curriculum (11.1)",
  tags `trainee, admitted`, h1 "You are admitted": "You have been admitted to the Paediatric EPA Curriculum (11.1), in
  training year ‹4, 3, 2, 1›." and "If you were signed in to Wombat, you have been signed out once: sign in again to log
  activities and follow your progress.", Sign in to Wombat, `/account/login`. **2.30** ndlovu@'s, year 1 (unchanged
  step).
- Sink after act 2: **23** (act 2 adds 21: 16 invitations, 5 admissions).

### Act 3
Move mails (R3-A01 to A04's shapes; D58, Q16, P2): the reader is the nominee the new state names, and the subject when
someone else moved it; **never the mover**; a draft, a save, or a subject's cancel mails nobody. Each links
`/activities/{ActivityId}`. Request: "‹Mover› asks you: ‹type› · ‹EPA›", h1 "A request waits for you", "‹Mover›
submitted a ‹type› on `D` at hh:mm SAST and named you. It is now ‹State›, in your Activity inbox.", "Your moves on it:
‹…›.", EPA, the date line, Open the ‹type›, "You got this email because ‹Mover› named you on this request." and
"Questions about it: ask ‹Mover›." Moved: "Your ‹type› · ‹EPA› moved to ‹State›", "‹Mover› chose ‹Move› on `D` at hh:mm
SAST: ‹From› → ‹To›.", "Read it on its page." (or "‹Mover› left a note: read it on its page."), "You got this email
because ‹Mover› moved an activity of yours."; the moves left to the reader, or none.
- **3.3** R3-A01 → naidoo@, "Anele Dlamini asks you: Mini-CEX (Paediatrics) · PAED-001", "Your moves on it: Complete or
  Decline.", EPA "PAED-001 — Providing paediatric emergency care to children", Date observed `D−10`, `/activities/1` in
  the T400 numbering; Dr Dlamini not mailed.
- **3.5** R3-A02 → dlamini@, "Your Mini-CEX (Paediatrics) · PAED-001 moved to Completed", "David Naidoo chose Complete
  on `D` at hh:mm SAST: Requested → Completed.", no move listed.
- **3.10** R3-A01's shape → khumalo@, "Sipho Ndlovu asks you: Mini-CEX (Paediatrics) · PAED-002", Date observed
  `D−20`; Dr Ndlovu not mailed (added after the replay, which found it unlisted: Step 3.10's Gap).
- **3.11** R3-A03 → ndlovu@, "Your Mini-CEX (Paediatrics) · PAED-002 moved to Declined", "Fatima Khumalo chose Decline
  …: Requested → Declined." and "Fatima Khumalo left a note: read it on its page."; **no word of the note** (search it);
  (none) the empty decline, refused.
- **3.12** botha@, "Sipho Ndlovu asks you: Mini-CEX (Paediatrics) · PAED-002"; Dr Ndlovu not mailed.
- **3.13** ndlovu@, "Your Mini-CEX (Paediatrics) · PAED-002 moved to Completed", "Sarah Botha chose Complete on …".
- **3.14** botha@, "Sipho Ndlovu asks you: Reflective Exercise (Paediatrics) · PAED-001".
- **3.15** R3-A04 → ndlovu@, "Your Reflective Exercise (Paediatrics) · PAED-001 moved to Draft", "Sarah Botha chose
  Return … : Awaiting discussion → Draft.", "Sarah Botha left a note: read it on its page.", "Your moves on it: Submit
  or Cancel.", Date of the case or incident `D−20`; no word of the note.
- **3.16** botha@ again, "Sipho Ndlovu asks you: Reflective Exercise (Paediatrics) · PAED-001".
- **3.17** ndlovu@, "Your Reflective Exercise (Paediatrics) · PAED-001 moved to Discussed", "Sarah Botha chose Record
  discussion on …: Awaiting discussion → Discussed.", no move listed.
- **3.20** (none) the draft and its cancel by Dr du Plessis.
- **3.21** khumalo@, "Pieter du Plessis asks you: Case-Based Discussion (Paediatrics) · PAED-002". **3.22** patel@,
  "Pieter du Plessis asks you: Portfolio and Logbook Review (Paediatrics) · PAED-015". **3.23** patel@, "Nomsa Mahlangu
  asks you: DOPS (Paediatrics) · PAED-002". **3.24** mahlangu@, "Your DOPS (Paediatrics) · PAED-002 moved to Completed".
- **3.25** six requests from "Lerato Molefe asks you: …": Dr Zulu "Mini-CEX (Paediatrics) · PAED-001" and "Direct
  Observation (Paediatrics) · PAED-010", Dr Naidoo "Case-Based Discussion (Paediatrics) · PAED-001", Dr Patel "DOPS
  (Paediatrics) · PAED-001", Dr Botha "Mini-CEX (Paediatrics) · PAED-012", Dr Khumalo "Case-Based Discussion
  (Paediatrics) · PAED-012". **3.26** six to molefe@, "Your ‹the same six› moved to Completed", each naming its
  assessor.
- **3.27** three from "Anele Dlamini asks you: …": Dr Zulu "Case-Based Discussion (Paediatrics) · PAED-001", Dr Botha
  "Clinical Case Analysis (Paediatrics) · PAED-001", Dr Khumalo "Mini-CEX (Paediatrics) · PAED-004". **3.28** three to
  dlamini@, each "moved to Completed".
- **3.29** zulu@, "Nomsa Mahlangu asks you: Mini-CEX (Paediatrics) · PAED-004".
- **3.31** the reminder dialog: "Send Thandi Zulu a reminder?", "Thandi Zulu gets one email, “Pieter Smit sent you a
  reminder: Mini-CEX (Paediatrics) from Nomsa Mahlangu”, about this request: Mini-CEX (Paediatrics) · PAED-004 · `D−3`,
  waiting 8 days. It moves nothing: …", the focus on Don't send; the result "Reminder sent to Thandi Zulu. It named …".
  R3-N03 → zulu@, "Pieter Smit sent you a reminder: Mini-CEX (Paediatrics) from Nomsa Mahlangu", tags `reminder,
  assessor-reminder`, h1 "A reminder from Pieter Smit", "Hi Thandi,", "Pieter Smit, Coordinator at Kgosi Kgari Teaching
  Hospital, sent you a reminder about a request that waits for you: …, waiting 8 days.", "The reminder moves nothing:
  the request is still Requested.", Open the request, "Questions about it: ask Pieter Smit."; (none) to Dr Mahlangu.
  States: `waiting-for-assessors--dialog`, `waiting-for-assessors--sent`.
- **3.32** Run now on `assessor-pending-nudge`: two R3-N01's shape (tags `nudge, assessor-pending`), h1 "Requests
  waiting for you", the footer "You get this email each day at 11:00 SAST while a request that names you has waited
  more than 5 days.": zulu@ "1 request waits for you: Mini-CEX (Paediatrics) from Nomsa Mahlangu", "Hi Thandi,", the
  item linked; patel@ "1 request waits for you: Portfolio and Logbook Review (Paediatrics) from Pieter du Plessis".
- **3.33** mahlangu@, "Your Mini-CEX (Paediatrics) · PAED-004 moved to Completed", "Thandi Zulu chose Complete on …".
- **3.37** nine R3-M01 (no account), "Feedback request: Lerato Molefe (Default MSF, `D` to `D+14`)", h1 "Give feedback
  on Lerato Molefe": "Pieter Smit at Kgosi Kgari Teaching Hospital asks for your multi-source feedback on Lerato Molefe,
  a trainee you have worked with.", "The link below is yours alone and takes one response. The last day to respond is
  `D+14`.", Questionnaire, Feedback window, Give feedback with its own `/msf/respond?token=…`, "Questions about this
  request: ask Pieter Smit at Kgosi Kgari Teaching Hospital." (K15). **3.39–3.42** each respondent opens their own.
- **3.43** (3.43's stand-in) R3-M03 → lindiwe.khoza@kgk.wombat.local, "New feedback link: Lerato Molefe (Default MSF),
  due by `D+14`", "This is a new link to the same request. Use this one: an earlier link may no longer work.".
- **3.46** R3-M05 → molefe@, "Your MSF report is released: Default MSF": "Your multi-source feedback report, Default
  MSF, was released to you on `D` by Pieter Smit." and "Read it on MSF reports. This email holds none of the feedback.",
  Read your MSF report, `/msf/my-reports/1`; no word of the narrative (search it).
- Sink after act 3: **71** (act 3 adds 48, 3.10's request included).

### Act 4
- **4.27** R3-C01 → molefe@, "Your annual progression review is ratified: 3 STARs issued", h1 "Your review is ratified":
  "Thandi Zulu, the chair, ratified your 2026 S2 annual progression review on `D`. Its outcome is Satisfactory Progress,
  and it issued 3 STARs:", the three in EPA-code order ("PAED-010 — …: level 4, expires `D+20`"), "Read the decision on
  your review’s page. Each STAR is on My authorisations.", Read your review, `/committee/my-reviews/1`; no rationale.
  F-4.27a (T320) closes: write "Gap: none (T320 no longer occurs: …)".
- **4.29** dlamini@, "… ratified: 2 STARs issued" (PAED-001 level 4, PAED-002 level 3b). **4.30** duplessis@, "…
  ratified: no STAR issued", "Its outcome is Satisfactory with Observations, and it issued no STAR.", "Read the decision
  on your review’s page. You can lodge an appeal there."; no condition. **4.31** R3-C02 → mahlangu@, "… no STAR issued",
  Inadequate Progress — Additional Training, `/committee/my-reviews/4`. **4.32** ndlovu@, "Its outcome is Deferred, and
  it issued no STAR.".
- **4.36** R3-S02 → dlamini@, "Your PAED-002 STAR was revoked", h1 "A STAR was revoked": "Refilwe Mokoena revoked one of
  your STARs on `D`. It is no longer in force." and "My authorisations lists it under No longer in force, with the
  reason, and its certificate states it.", EPA, Level 3b, Open My authorisations, `/portfolio/authorisations`; no word
  of the reason; (none) the blank press.
- **4.41, 4.43** Dr Molefe and Dr Mahlangu still hold Trainee: the lodge block is offered (B2 must not hide it from a
  Trainee).
- **4.43** R3-C03 → zulu@ (the appeal body's first member and Chair), "Appeal lodged: Nomsa Mahlangu’s annual
  progression review", h1 "An appeal waits for the appeal body": "Nomsa Mahlangu lodged an appeal on `D` against the
  decision of the 2026 S2 annual progression review, Inadequate Progress — Additional Training." and "You chair the
  appeal body of the Paed Annual Review Panel, with John van Rensburg (external). Read the appeal on the review’s
  page.", Open the review, `/committee/reviews/4`; no word of the reason; nobody else mailed (Q17); (none) the blank
  press.
- **4.46** (none) the refused remit.
- **4.47** R3-C04 → mahlangu@, "Your appeal is remitted: Satisfactory with Observations", h1 "Your appeal is resolved":
  "Thandi Zulu resolved your appeal on `D`: Remitted. Satisfactory with Observations replaces Inadequate Progress —
  Additional Training, and it is final." and "Read the decision on your review’s page.", `/committee/my-reviews/4`; no
  rationale, no condition.
- **4.48** reads the outcome the mail named.
- Sink after act 4: **79** (act 4 adds 8).

### Act 5
- **5.6** R3-C06 → molefe@, "Your pre-graduation review is ratified: 13 STARs issued": "Thandi Zulu, the chair, ratified
  your 2026 S2 pre-graduation review on `D`. Its outcome is Graduate (programme complete), and it issued 13 STARs:",
  thirteen lines in EPA-code order, PAED-002 to PAED-015 without PAED-001 and PAED-012, none left out (Q19),
  `/committee/my-reviews/7`.
- **5.17, 5.18** R3-S01 → molefe@, "Congratulations on completing Paediatric EPA Curriculum", "Dear Lerato Molefe,",
  "Congratulations on completing your training programme, Paediatric EPA Curriculum, as of `D`.", Open My progress,
  `/portfolio/progress` (the text part's "Open My progress:" with the link on its own line); through `AccountNotices`
  (Q13); nothing about the committee ratifying.
- **5.21** her menu: Home, My progress, My committee reviews, Export portfolio, My data rights (B1). States:
  `shell--no-role`, `home--no-role`.
- **5.22** My committee reviews from her menu, lit, no trail; the pre-graduation review (7) under "Home › My committee
  reviews", Ratified, **no lodge block**, "Only a registrar in training can lodge an appeal." (B2): so 5.6's link still
  opens. MSF reports still refused (T404: cite it). States: `my-authorisations--former-trainee`.
- **5.20, 5.23** states: `my-progress--completed`, `epa-progress--ended` (5.20), `export-portfolio--graduate`,
  `export-portfolio--graduate-exported` (5.23): the sidebar's menu now holds My committee reviews.
- **5.24** naidoo@, "Pieter du Plessis asks you: Mini-CEX (Paediatrics) · PAED-002". **5.25** duplessis@, "Your Mini-CEX
  (Paediatrics) · PAED-002 moved to Completed", "David Naidoo chose Complete on …".
- **5.27** (none): "No email is sent." for the withdrawal. **5.28** his menu (B1). States:
  `home--former-trainee-withdrawn`.
- Sink after act 5: **83** (act 5 adds 4).

### Act 6
- The restart after 6.14a keeps `smtp=keep` (the app's command line), and the sink must answer before it.
- **6.16** patel@, "Anele Dlamini asks you: Mini-CEX (Paediatrics) · PAED-012". **6.18** dlamini@, "Your Mini-CEX
  (Paediatrics) · PAED-012 moved to Completed", "Mohammed Patel chose Complete on …"; nothing of the credit.
- Sink after act 6: **85** (act 6 adds 2).

### Appendix
- **A.1.1–A.1.9** My data rights' Reminder emails help (P1 with N2) on every capture of the page. States, each at its
  step, 1280 from the top unless the row says 390: `data-rights--empty` (A.1.1), `--reason-missing` and `--submitted`
  (A.1.2), `--completed` (A.1.5), `--withdrawn` (A.1.6), `--being-corrected` (A.1.8a), `--rejected` (A.1.9),
  `--saved` and `--one-result` (A.2.3), `--reminders-on` and `--saved-unchanged` (A.2.5), `--narrow` (A.7.3).
- **A.1.3** R3-R01 → dlamini@, "Your Export request was approved": "Your Export request was approved on `D`." and "Read
  the answer, and download your data, on My data rights.", Open My data rights, `/account/data-rights`; no note, no
  decider.
- **A.1.6** (none) the withdrawal; du Plessis's menu (B1).
- **A.1.8** R3-R02 → mahlangu@, "Your Rectification request was rejected": "… was rejected on `D`." and "Read the answer
  on My data rights.".
- **A.1.8a** R3-R03 → mahlangu@, "Your Rectification request was approved": "… approved on `D`." and "It is being
  corrected. You will be emailed again when it is complete; read the answer on My data rights."; then R3-R04, "Your
  Rectification request is complete": "… was completed on `D`." and "Read what was corrected on My data rights.". The
  name the mails greet or name is the one held when each was built (read it; no step quotes a greeting).
- **A.1.12** R3-R05 → ndlovu@kgk.wombat.local (the address before the erasure), "Your personal data has been erased from
  Wombat", h1 "Your personal data has been erased", "Your Erasure request was approved on `D`, and your personal data
  has been erased from …", "You got this email because your Erasure request was carried out. Wombat sends nothing more
  about this account."; **no link**.
- **A.2.3** the help text word for word (P1, N2: "…, a STAR revoked, about to expire or expired, …").
- **A.2.4** (none) to smit@; the log's skip line counts him "opted out of digest emails" and ends " Sends failed 0.".
- **A.2.6** smit@, "Weekly digest: Kgosi Kgari Teaching Hospital, `D`" (R3-G01 with nothing to list, else R3-G02's
  shape), h1 "Your week at Kgosi Kgari Teaching Hospital", "Hi Pieter,", the footer "You get this digest on Mondays at
  10:00 SAST because you are a Coordinator at Kgosi Kgari Teaching Hospital." and the opt-out sentence linking My data
  rights. Say which shape it is, and each list's members: they decide the mail pass's capture name.
- **A.2.7** khumalo@, "Nomsa Mahlangu asks you: Mini-CEX (Paediatrics) · ‹the EPA chosen›"; (none) the draft.
- **A.2.8** R3-N04 → mahlangu@, "1 draft waits for you to submit or cancel it", h1 "Drafts waiting for you", "Hi
  Nomsa,", "This draft has not changed for 14 days or more:", the item linked to the draft, "draft for 15 days",
  "Submit it, or cancel it if you no longer need it.", Open My activities (never "discard", K11); R3-N01 → khumalo@,
  "1 request waits for you: Mini-CEX (Paediatrics) from Nomsa Mahlangu", "Hi Fatima,", "This request names you and has
  waited more than 5 days:", the item, "from Nomsa Mahlangu, waiting 6 days", Open your Activity inbox; R3-N01's shape →
  patel@, "1 request waits for you: Portfolio and Logbook Review (Paediatrics) from Pieter du Plessis" (his request
  still waits; added after the replay); each the opt-out sentence; each job's line ending " Sends failed 0.".
- **A.2.9** each job's line; the expiry line's " Trainees skipped n. Sends failed n."; any expiry notice traced (above).
- **A.4.6** du Plessis's menu (B1).
- **A.5.15** (none): on the scratch app (5187, the log sender), the refused reminders send nothing.
- **A.6.2** Mail OK against the sink (sink-mode item). States: `home--administrator-mail-ok`.
- **A.7.1** patel@, "Anele Dlamini asks you: Mini-CEX (Paediatrics) · PAED-002", Date observed `D−20`. **A.7.2**
  dlamini@, "Your Mini-CEX (Paediatrics) · PAED-002 moved to Completed", "Mohammed Patel chose Complete on …".
- **A.7.4** at 390, Menu pressed: My committee reviews listed (B1). States: `home--narrow-former-trainee-menu`.
- Sink after the appendix: **97** KGK mails (it adds 12, A.2.8's nudge to Dr Patel included), plus the Demo
  Institution's dev coordinator's digests (A.2.4, A.2.6) and anything a scheduled run sent, each named.

**Counts.** 74 steps changed; **61 steps check a mail sent** (act 1 two, act 2 eleven, act 3 twenty-five, act 4 eight,
act 5 four, act 6 two, the appendix nine) for **97 mails** to the cast (3.10's request and A.2.8's nudge to Dr Patel
added after the replay), and **13 check that nothing is sent** (3.11's
empty decline, 3.20, 3.31 to Dr Mahlangu, 4.36's and 4.43's blank presses, 4.46, 5.27, A.1.6, A.2.4, A.2.7's draft,
A.2.9's MSF reminder, A.5.15, 2.17's revoke).

## Every act's mail checks

For each step whose Expect says someone is emailed, or that nobody is:
1. **Find the mail** by To and Subject among those received from the step's first action to its last (`mail.py list
   --since <the seq before the step>`), and record its seq.
2. **Who:** the To is the reader the Expect names, one mail per reader per action, and **no other mail in the window**
   but those the Expect names: the mover is never mailed about their own move (D58), a create by someone other than
   the subject mails only the nominee (P2), the appeal's mail goes to one member (Q17). A "(none)" step's window holds
   no mail to anyone the step concerns.
3. **What:** with `mail.py show`: the Subject exactly; the h1; every quoted sentence and fact line, in order; From
   `Wombat <noreply@wombat.local>` and no Reply-To (Q3); `<img>` 0 and remote resources 0 (Q2); each link absolute on
   `http://localhost:5186` with the path the Expect gives; "Links agree" True and the text part carrying the same facts
   (the twin). A word that differs from the Expect is quoted exactly in the Actual.
4. **Where it lands:** for the first mail of each shape in the act (an invitation, an admission, a request, a moved
   mail, a reminder, a nudge, a ratification, the lodge, the resolve, the revocation, the release, a data-rights
   decision, the graduation, the digest), open its main link signed in as its reader (or signed in as nobody for an
   invitation or an MSF link) and say where it lands.
5. **No free text:** each free text the act types into a note, reason, rationale, condition, comment, answer or
   narrative (the Do lines' quoted values, and what your scripts type) is searched with `mail.py search "<text>"
   --logs C:\dev\Wombat\.scenario-app`: it may be in no mail and no log line. Say so in the Actual of the step that
   typed it ("free text in no mail or log line"); a hit is a finding.
6. **No address in a log line:** at the act's end, search the act's part of the app log for the cast's addresses
   (`@kgk.wombat.local`, `@cmsa.wombat.local`, `@sun.wombat.local`); report any line found by its category and step,
   never quoting the address.
7. **Tags** where the Expect gives them, from the log's "sent on attempt" line.
8. **No capture of a mail in the act:** the mail pass takes the baseline from the sink. Each act's notes list every mail
   its steps checked: seq, step, board, To, Subject.

## Flow 19's states to re-take

`states.md` has no mail rows (mails are `design/baseline/mail/`); these rows show what flow 19 changed on a page: the
words about mail (Home's Mail line under a sink, the invitations' Delivery, the reminder dialog and its result, the
data-rights help text), and the former trainee's menu (B1), drawn in every 1280 capture of a former trainee's page.
**35 rows: 28 taken in the acts at their steps** (listed in each act above), checked by pass 1, which takes one more
read-only; **6 on scratch copies in pass 2**. Mail-related 23, B1 12. Not re-taken, on purpose: `home--administrator`
(the log sender's, `states.md:141`), `home--administrator-mail-failing` and `-all-failing` (flow 18's, unchanged),
`invitations-list--being-sent` (seconds long against a sink; T400's stands), the MSF campaign's delivery rows (the page
is unchanged), `data-rights--loading` and `--load-error` (skeletons, no help text).

### Pass 1 (29 rows; read-only on the replay app after the appendix, and the acts' captures)
- Check each of the acts' 28 captures against its `states.md` row (full page from the top, the row's width, the state
  exact): Home `home--administrator-mail-idle` (1.1), `home--administrator-mail-ok` (A.6.2); invitations `--sent`,
  `--not-delivered`, `--resent` (2.16, 2.26); `waiting-for-assessors--dialog`, `--sent` (3.31); `shell--no-role`,
  `home--no-role` (5.21), `my-progress--completed`, `epa-progress--ended` (5.20), `my-authorisations--former-trainee`
  (5.22), `export-portfolio--graduate`, `--graduate-exported` (5.23), `home--former-trainee-withdrawn` (5.28),
  `home--narrow-former-trainee-menu` (A.7.4); the twelve `data-rights--*` of the appendix.
- Take `my-authorisations--former-trainee-none` (Dr du Plessis, after 5.28, typed) read-only on :5186.
- A row an act missed, or took in the wrong state, is re-taken read-only on :5186 where its state still holds after the
  appendix (the former trainee's pages do: Dr Molefe's and Dr du Plessis's records are frozen), or else on a scratch
  copy of the snapshot before its step, played up to the state (the act's `post-act(N−1)`; a scratch app on 5187 with
  the log sender). Never write on wombat_scenario_t403.

### Pass 2 (6 rows; scratch copies, port 5187, the log sender)
- `programme-trainee-detail--reminded` (post-appendix: Send a reminder from Programme trainees › Nomsa Mahlangu, then
  Send the reminder: "Reminder sent to Fatima Khumalo. …", the T403 result words; the mail goes to the scratch's log).
- `data-rights--submit-failed` (post-act6, a held read), `data-rights--long` and `data-rights--no-institution`
  (post-appendix), as their rows say.
- `home--former-trainee-loading` and `--load-error` (post-appendix, Dr Molefe, a held read; 35 s for the error).

## The mail baseline re-capture (the mail pass)

`design/baseline/mail/` (gitignored) holds 29 templates' captures, each `<Name>.png` (the HTML at 600 px, full page),
`.html` and `.txt`. The pass re-takes **43 captures, one for each round 3 board but the four X edge cases**: 27 from the
sink (the story sends them) and 16 rendered from master's build (nothing in the story sends them), keeping every name
the flow brief's § 3 cites and adding 19. The five templates T403 deleted keep their files on disk untouched, as the
record of the dead mails (`AssessmentRequested`, `AssessmentAccepted`, `AssessmentCompleted`, `AssessmentDeclined`,
`StarDecisionEmail`; § 3 cites them). New names are proposed here (operator's R3).

| Capture (`mail/…`) | Board | From |
|---|---|---|
| `InvitationEmail` | R3-I01 | sink, 2.16, molefe@ |
| `InvitationEmail-college` | R3-I02 | sink, 1.5, kruger@ |
| `InvitationEmail-resent` (new) | R3-I03 | sink, 2.26, duplessis@ |
| `AdmissionEmail` | R3-D01 | sink, 2.29, molefe@ |
| `AdmissionEmail-before-start` | R3-D02 | rendered (no admission before its start in the story) |
| `MsfInvitationEmail` | R3-M01 | sink, 3.37, kagiso.motsepe@ |
| `MsfInvitationEmail-resent` | R3-M03 | sink, 3.43, lindiwe.khoza@ |
| `MsfInvitationEmail-learner` | R3-M02 | rendered |
| `MsfExpiryReminderEmail` | R3-M04 | rendered (A.2.9 sends none) |
| `MsfReportReleasedEmail` | R3-M05 | sink, 3.46, molefe@ |
| `AssessorPendingNudgeEmail` | R3-N01 | sink, A.2.8, khumalo@ |
| `AssessorPendingNudgeEmail-many` (new) | R3-N02 | rendered (12 requests) |
| `AssessorPendingNudgeEmail-reminder` | R3-N03 | sink, 3.31, zulu@ |
| `DraftNudgeEmail` | R3-N04 | sink, A.2.8, mahlangu@ |
| `DraftNudgeEmail-many` (new) | R3-N05 | rendered (5 drafts) |
| `CoordinatorDigestEmail` | R3-G01 | sink, A.2.6, smit@, if it lists nothing; else rendered |
| `CoordinatorDigestEmail-items` | R3-G02 | sink, A.2.6, if it lists something; else rendered |
| `CoordinatorDigestEmail-many` (new) | R3-G03 | rendered (40 registrars, "and 30 more") |
| `GraduationEmail` | R3-S01 | sink, 5.17, molefe@ |
| `EntrustmentDecisionRevokedEmail` | R3-S02 | sink, 4.36, dlamini@ |
| `EntrustmentDecisionExpiringReminderEmail` | R3-S03 | rendered, unless the story's run sent a 30-day notice |
| `EntrustmentDecisionExpiringReminderEmail-7-days` (new) | R3-S04 | rendered, unless the story sent one |
| `EntrustmentDecisionExpiredEmail` | R3-S05 | rendered, unless the story sent one |
| `DataRightsDecisionEmail` | R3-R01 | sink, A.1.3, dlamini@ |
| `DataRightsDecisionEmail-rejected` | R3-R02 | sink, A.1.8, mahlangu@ |
| `DataRightsDecisionEmail-rectification-approved` | R3-R03 | sink, A.1.8a |
| `DataRightsDecisionEmail-completed` | R3-R04 | sink, A.1.8a |
| `DataRightsDecisionEmail-erased` | R3-R05 | sink, A.1.12, ndlovu@ |
| `PasswordResetEmail` | R3-P01 | rendered (no sender: T340) |
| `ActivityMovedEmail-request` (new) | R3-A01 | sink, 3.3, naidoo@ |
| `ActivityMovedEmail-completed` (new) | R3-A02 | sink, 3.5, dlamini@ |
| `ActivityMovedEmail-declined` (new) | R3-A03 | sink, 3.11, ndlovu@ |
| `ActivityMovedEmail-returned` (new) | R3-A04 | sink, 3.15, ndlovu@ |
| `ActivityMovedEmail-filed` (new) | R3-A05 | rendered (no type in the story is filed at create) |
| `CommitteeReviewRatifiedEmail` (new) | R3-C01 | sink, 4.27, molefe@ |
| `CommitteeReviewRatifiedEmail-no-star` (new) | R3-C02 | sink, 4.31, mahlangu@ |
| `CommitteeReviewRatifiedEmail-pre-graduation` (new) | R3-C06 | sink, 5.6, molefe@ |
| `CommitteeReviewRatifiedEmail-entrustment-only` (new) | R3-C07 | rendered |
| `AppealLodgedEmail` (new) | R3-C03 | sink, 4.43, zulu@ |
| `AppealLodgedEmail-member` (new) | R3-C09 | rendered |
| `AppealResolvedEmail-remitted` (new) | R3-C04 | sink, 4.47, mahlangu@ |
| `AppealResolvedEmail-dismissed` (new) | R3-C05 | rendered |
| `AppealResolvedEmail-entrustment-only` (new) | R3-C08 | rendered |

**How each is made.** From the sink: `mail.py capture <seq> design\baseline\mail\<Name>` (tokens masked), then `node
<G>\sink\shot.mjs design\baseline\mail\<Name>.html design\baseline\mail\<Name>.png 600`. Rendered: the brief § 2's
method, as the sweep ran it (`sweep.md` § How it was run): a throwaway console project under `<G>\mail\render`
referencing `src\Wombat.Application\bin\x64\Release\net10.0\Wombat.Application.dll`, built fresh by `dotnet build
src\Wombat.Application\Wombat.Application.csproj -c Release` (never `--no-build`), calling each template's `Build` with
the board's own values (the lanes' tests hold them all: `ActivityMovedEmailTests`, `CommitteeEmailsTests`,
`ReminderEmailsTests`, `OneOffEmailsTests`), the base URL `http://localhost:5186` so every capture reads one base, and
every token `PLACEHOLDER-TOKEN-` padded with x to its real length; then the PNG as above. The sweep's renders
(`.claude\worktrees\t403\design\flows\19-emails\build-render\`) predate the fix pass (N3, N4, N6 changed fallbacks), so
they are not copied.

**How each is compared with round 3's boards** (`design/flows/19-emails/round-3/`):
- **Words:** the capture's subject, preheader, h1, every sentence, fact line and link, in order, against the board's
  section of `round-3/boards-text.md` (§ 11 subjects and preheaders, § 12 links, § 13 sentences), and the text part
  against the board's `-txt` twin where it has one. A bracket (‹…›) matches anything; the story's names, days, ids,
  counts, base URL and tokens are values. Every other difference is listed, each traced to `build-contracts.md` § 6 (a
  NEW word the build settled) or reported as a defect.
- **Markup:** the capture's element tree and computed styles against `round-3/mail-markup/R3-‹id›.html` at 600 and 390
  (`sweep.md`'s 15 properties: font size, weight, line height and family, colour, background, padding, three borders,
  text decoration, white-space, display, word-break, text-align): the same tree, the pixels differing only where the
  text does.
- **In Chrome** (`shot.mjs`): at 600 and 390, `scrollWidth` equal to `clientWidth`, every action and closing-link cell
  44 px or more, the preheader not shown; with `--strip-style` at 600 the same words, colours and widths.
- **Across the sink:** every `token=` value in the sink is in exactly one mail, its own recipient's (no one-time link
  in another's mail).

## For the operator

- **R1. Step 2.26 under the sink** (recommended: the stand-in above). Its Note says to play it on a restart without
  `smtp=keep`; that cannot reach "Not delivered", since the sink already reported the 2.16 mail sent. The stand-in
  clears that one invitation's `SentOn`, as 3.43's Note does for the MSF link, and keeps the whole replay on the sink,
  so the resent mail is read with its address. Say "log sender" to play it as written instead (a restart without
  `smtp=keep` and back): 2.26 is then recorded runbook-wrong (sink), and R3-I03's capture is rendered.
- **R2. The replay's day.** 2026-11-29 is a Sunday; a whole-runbook replay started today likely runs past Monday
  10:00 SAST, when the scheduler sends the weekly digest on its own (to Mr Smit, unless he has opted out by then). It
  is traced, not a finding, but it moves A.2.4's and A.2.10's counts. Start after Monday 10:00 SAST to avoid it, or
  accept it (recommended: accept; the prompts trace it).
- **R3. The 19 new capture names** in the table above (`InvitationEmail-resent`, `ActivityMovedEmail-request`, …).
  Recommended as listed; the flow brief's § 3 cites them once they exist.
- Not asked, recorded: the 12 B1 rows are not mail but are in this replay's states, because flow 19's build changed
  every capture of a former trainee's page; `coverage.md:173–174` is the integrator's to correct after the replay.

## Rules carried over

- An agent edits only the Actual and Gap lines of its act's steps (and its own scratch and the baseline images); never a
  Role, Route, Do, Expect or Note line, never another act's file, never `design/flows/*.md`, never code.
- Gap classes: **regression-t403** (the flow 19 build made it wrong), **known-task** (an open task the Gap cites still
  fails), **runbook-wrong** (the code is right by the design; `runbook-wrong (sink)` for the items above),
  **new-defect**, **not-played** (say why); and **harness** (the sink, a helper or the machine failed, not Wombat).
- The app and the sink are started detached and stopped by the id of the process listening (its command line read
  first). Start each once: two apps lock `.scenario-app\bin`; two sinks cannot share port 25.
- No prompt reads or copies an earlier flow's password file (`g400`'s, `g398`'s, `g394`'s or older); this replay's is
  `<G>\replay-pw.env`, empty at the start.
- An act ends with its dump, and only then reports; a wait is played in short background waits, never one long one, and
  never handed back (BRIEF § 11, flow 17).
- Lines written as each phase ends; scripts write what they saw to `out\` as they go; an interrupted act resumes from
  the act file and `out\` (BRIEF § 11, flow 15).
- Stored text (an audit row's SummaryJson, a stored refusal) is read by SQL and parsed, never compared as a string
  (CLAUDE.md; BRIEF § 11, flow 18).
- Captures keep their file names; full page from the top.

## The prompts

The text below is what each act's agent is given, with `<ACT>`, `<FILE>`, `<DIR>`, `<G>`, `<PW>`, `<PWURL>` and the
date filled in, the integrator's header line above it, and after it this file's own sections for that agent: its act's
part of "What flow 19 changed, step by step", "Every act's mail checks", "The sink-mode items" and "The jobs". The mail
pass gets its own text with "The mail baseline re-capture"; the states passes theirs with "Flow 19's states to re-take".

<!-- prompt:act -->
```text
You are playing part of T403 step 7: the acceptance replay of Wombat's whole scenario runbook on a fresh database,
against an SMTP sink. It is played against flow 19 of the restructure, the emails, built with T320 (master 921a8c6c, the
squash; HEAD c992db54): one mail shell for every message (an h1, a preheader, the words, "Label: value" facts, one
action button, a copy box for one-time links only, a footer saying why the reader got it and whom to ask, no image, no
Reply-To), each with its plain-text twin carrying the same facts and links; an activity's move mails the person the
pinned workflow now waits on and the registrar when someone else moves it, never the mover, while a draft, a save or a
registrar's cancel mails nobody (D58, Q16; a create by someone other than the subject mails only the nominee, P2); a
ratified review mails its trainee, a lodged appeal the appeal body's first member, a resolved appeal its trainee
(Q17-Q19); the reminder dialog quotes the mail's subject and its result names the item; the nudges, the draft reminder
("submit or cancel"), the weekly digest and the STAR expiry notices (30 and 7 days before, and once expired; migration
T403_ExpiryNoticeStage) restyled; the graduation mail through the account notices; My data rights' Reminder emails help
naming every mail that is sent (P1); a former trainee's menu listing My committee reviews (B1), and the lodge block
drawn only for a holder of the Trainee role (B2). Flows 01-18 and T312 landed earlier (b347e11c, f50dffb2, 725237ee,
06aa51d7, b020c942, 85d5a508, 44de180b, 622c5ad1, 49e7cf5e, 68327c9d, 69a17c70, e53d4ae7, c9d6fe13, 5cc10c66, e8eea1d2,
c931d56f, de4cc718, 84bcffeb, 34b5077e with its replay fixes 4454e915, 565b978a and a7d14b19).
- The repo is C:\dev\Wombat on branch master. Do not switch branches, do not commit, do not push (the repo has a GitHub
  remote; the integrator commits and pushes).

The replay app and the SMTP sink are ALREADY RUNNING.
- The app is at http://localhost:<PORT>, on database <DB>, published from master at c992db54 or later, started with
  tools\scenario-replay.ps1 ... smtp=keep: it sends every mail to an SMTP server on localhost:25, and emailed links
  point at :<PORT>. Its log, C:\dev\Wombat\.scenario-app\<DB>.log, holds the mail worker's lines ("Email ... (tags: ...)
  sent on attempt 1.") and the jobs' lines, and no mail bodies.
- The sink is <G>\sink\sink.mjs (node), on 127.0.0.1:25 and [::1]:25. It stores each mail as <G>\sink\mail\NNNNN.eml
  with a line in <G>\sink\index.jsonl. Read mail ONLY with python -I <G>\sink\mail.py (status, list, show, links,
  search, capture; its docstring says how). Begin your act with: python -I <G>\sink\mail.py status. Both addresses must
  answer "220 wombat-replay-sink ESMTP". If neither does, start it DETACHED, once:
  Start-Process node -ArgumentList '<G>\sink\sink.mjs' -WindowStyle Hidden
  and check again; say so in your notes. If the sink was down while the app sent, the worker dropped those mails after
  three tries (Home's Mail line reads Failing): stop and report blocking.
- The acts before yours have been played on the app, so its state and the sink's contents are theirs.
- If the app has died (no answer on :<PORT>), restart it DETACHED, ON THE SINK, so it does not die with your shell
  (BRIEF § 11, flow 17):
  Start-Process powershell -ArgumentList '-File','tools\scenario-replay.ps1','start','<DB>','<PORT>','smtp=keep' -WindowStyle Hidden
  then poll http://localhost:<PORT>/account/login for 200. Every restart a step asks for (act 6's after 6.14a) is this
  command, with smtp=keep: without it mail goes to the log, not the sink. Start it once: two instances lock
  .scenario-app\bin. To stop one, read the command line of the process listening on the port and stop that process by
  its id; if the tool's stop prints "Nothing listens on <PORT>" while the app answers, do the same (BRIEF § 11, flow
  14).
- Never publish again, never create or drop a database, never touch port 5080 (the dev app) or its database, nor
  wombat_scenario_t403_sweep, wombat_scenario_t400 (and its scratches) or wombat_scenario_t398 (kept), and never stop
  or restart the sink but as above.
  One exception: Step A.5.15 plays on a scratch database. Restore the current state into it with
  powershell -File tools\scenario-replay.ps1 restore <your dump> <DB>_s515, start it detached on port <SPORT> WITHOUT
  smtp=keep (the log sender, so nothing it sends reaches the sink):
  Start-Process powershell -ArgumentList '-File','tools\scenario-replay.ps1','start','<DB>_s515','<SPORT>' -WindowStyle Hidden
  play the step there, then stop <SPORT>; never change <DB> for that step.

Read first:
- execution/knowledge/scenario-paediatrics/README.md: How to play (Mail above all), The step format, and the
  Screenshots rule.
- Then your act file, in full.

Browser:
- Playwright (playwright-core 1.56.1) is installed at <PW>\node_modules. Its helpers are in <PW>\lib.mjs: launch,
  context (1280x800 with the clipboard granted), login, logout and waitBlazor; BASE is http://localhost:<PORT> unless
  WB_BASE is set. lib.mjs is new for this replay: if a helper does not hold on your first use, mend it in place and say
  so in your notes.
- Write your scripts under <G>\<DIR>\ and import by absolute file URL, e.g.
  import { launch, context, login, waitBlazor } from '<PWURL>/lib.mjs';
- Launch Chrome with channel 'chrome', headless.
- Signed-in pages are Blazor Interactive Server: wait for the circuit before acting (waitBlazor).
- The sign-in, sign-out, link, forgotten-password and change-password pages are static (form posts).
- The default viewport is 1280x800; a step that says 390 px uses 390x844, 768 px 768x844.
- There are no earlier act scripts to copy: flow 18's are gone. Write your own, one file a phase or a step.

Accounts and passwords:
- Dev accounts (devadmin@wombat.local and the others): their dev-only passwords are constants in
  src/Wombat.Infrastructure/Identity/DevUserSeeder.cs. Read them in your script; never print them.
- Cast accounts registered during this replay:
  - Choose a strong password at replay time: 12+ characters, 4+ different characters, a digit, an upper-case and a
    lower-case letter, and a symbol.
  - Keep it ONLY in <G>\replay-pw.env as KEY=value lines (WB_PW_<SURNAME>=...), which later acts read into their
    scripts' environment. This is a new, empty file for this replay; never read or copy any other replay's password
    file (g400's, g398's, g394's or older).
  - A step that changes a cast member's password loses no value: it first copies the old one to
    WB_PW_<SURNAME>_<ACT> (the act that changed it), then sets WB_PW_<SURNAME> to the new one, so WB_PW_<SURNAME> is
    always current and the earlier snapshots can still be signed in to (BRIEF § 11, flow 03).
  - Never print a password to the console or into your reply, and never write one into the runbook or any tracked file.
  - Never open pwd_DO_NOT_COMMIT.txt or recovery\.
- Registration and MSF links come from the mails in the sink (mail.py links N), each addressed to its invitee. Never
  write a token into the runbook or a tracked file.

The clock: D is the replay's date, given in this prompt's header. Record it in your Actual lines and compute every date
from it. J is the latest 15 January on or before D. Dates in steps are relative. Every time the pages and the mails
print is South African (SAST, UTC+2; the machine clock is UTC): quote them as printed. If your act runs past 00:00 SAST,
keep the header's D for what you typed before it, and say in your notes which steps were played after midnight and what
D they read (BRIEF § 11, flow 13).

SQL checks:
- Write a .sql file under your act dir and run:
  powershell -File tools\scenario-replay.ps1 sql <DB> <file.sql>
- If a step's Note prescribes an UPDATE (ageing a row, a stand-in) and the session refuses to run it, mark that step
  not-played, citing T337, and play on. This prompt prescribes one more, at 2.26 (below).
- A stored jsonb (an audit row's SummaryJson) is never compared with a page's text as a string: Postgres re-renders it
  (CLAUDE.md). Parse both sides.

A step that waits a real hour (acts 2 and 3) waits in short background waits (a few minutes each), playing read-only
steps meanwhile and saying so; never one long wait. Do not hand back during a wait: your act ends with its dump, and
only then do you report (BRIEF § 11, flow 17).

Write your Actual and Gap lines into the act file as you go, at the end of each phase, not only at the end of the act:
a replay can be killed part-way (BRIEF § 11, flow 03), and the lines already written are what survives. Every script
writes what it saw to a file under <G>\<DIR>\out\ as it goes (one file a step: the words, the focus, the measures, the
mails' seqs). If your act file already holds "T403 replay" Actual lines when you start, an earlier run was interrupted:
do not replay those steps. Write any step the out\ files show as played but the act file lacks from those files,
without playing it again; read the database and the sink to find where the state stands; and play on from the first
step not yet played. Record what only the lost run saw as not seen (BRIEF § 11, flow 15).

Your remit is EVERY step of your act, setup included: a step named elsewhere in this prompt is the flow's step inside
your act, never a limit (BRIEF § 11, flows 08 and 09).

For EVERY step in your act, in order:
1. Play its Role, Route and Do as written.
2. Check every clause of its Expect against what the app shows, against the sink for every mail (the mail checks
   below), and against the log or SQL where the Expect says so.
3. Replace the step's Actual line (and its continuation lines) with ONE new Actual:
     Actual (<D>, T403 replay, <DB>): <what you saw, concise; quote on-screen and mail words where the Expect does;
       each mail by its seq, To and Subject>
   Replace its Gap line with "Gap: none" or the finding.
   - If the Expect fails because of a still-open task the old Gap line cites, keep citing that task.
   - If a task the old Gap line cites is now fixed by what you see, write "Gap: none (T<n> no longer occurs: ...)".
     Flow 19 should close F-4.27a (T320: the ratification now mails Dr Molefe). Still open, keep citing them where they
     still fail: T404 (the MSF report pages refuse a graduate), T340 (no self-service reset; A.4.4), T157, T286's other
     half (F-A.4.2a), T274's other half, T114 items 2-3, T399, T390, T396, T401, T402, and the other halves of T323,
     T324, T325 and T326.
   - Where a step's Expect carries a bracket ([#n], [n] items, ‹n›, hh:mm, ‹the EPA chosen›), fill it from what the app
     or the mail shows; a bracket is not a failure. A count the Expect gives from the T400 replay (log stubs, 23 stubs,
     166 actions, 21 runs) is that replay's: give yours and trace any difference to the steps that set it (a scheduled
     run more or less, a mail to the Demo Institution's dev accounts) before calling it a finding.
   - For a new finding write "Gap: new: <one sentence>".
   - Keep the file's style: lines under 120 characters, continuations indented two spaces.
   - Play every claim, restarts included: a restart keeps the old log beside the new one, and the sink keeps every mail.
4. Do NOT edit Role, Route, Do, Expect or Note lines. The runbook was rewritten for flow 19 from the build (lane W,
   dcd72953, and the fix pass), and no replay has seen it yet; the changed steps' Actuals are T400's, written against
   the log sender ("Stub email"), and are replaced as usual.
   - Flow 11's to 18's habits still hold: the mail's registration link is
     http://localhost:<PORT>/account/register/start?token=... (open THAT; never /account/register?token=...); every
     invitation is tagged `invitation` only; each admission sends a mail; Copy link needs the context's permissions
     ['clipboard-read', 'clipboard-write'] for http://localhost:<PORT> (lib.mjs's context grants them). Role changes and
     the lock go through a note panel or a dialog.
   - The end of a programme: Mark complete... and Deactivate... check the last day on the press, before any dialog; play
     the refusal the step names, then the dialog, and quote the forecast and the result's count as the page prints them.
   - Verify: type and paste hashes exactly as the step says (upper case, spaces); quote the answer's dates and counts.
   - Data rights (flow 14): every decision sends a mail (now read in the sink by its address and subject). The erasure
     is confirmed in a dialog ("Approve and erase..." opens it, "Erase and approve" confirms). A correction is recorded
     from the Correction section's fixed list, then Complete.
   - The catalogue (flows 15 and 16): adoption is on Curricula (Open for adoption; a superseding Adopt... asks first).
     A save, an add or a create returns with a one-shot token (?added=, ?saved=, ?back=, ?created, ?created=...,
     ?cloned=): quote the result, say where the focus is, check the page took the token out of the address, then reload
     and say the result is gone. Every confirmation dialog opens with the focus on Cancel (or its named keep button):
     say so. Find Colleges by short code, specialities, sub-specialities and scales by name, EPAs, curricula and items
     by code and version, never by a remembered id.
   - The activity types (flow 17): find a type by its Key or Name (SQL: "ActivityTypes"."Key").
   - The operator's pages (flow 18): find an institution by its short code, a job by its key, a run by its job and
     start, an audit entry by its action, person and time, never by a remembered id. Run history and the audit log
     filter on Show only. Run now's result ("Ran <key>: Succeeded at ... SAST.") sits above the list and takes the
     focus. Home's System health: quote each line's name, its badge's word and its sentences in order.
   - Every page with header actions keeps them beside the h1 from 1024 px.
   - If a step cannot be played as written, or its Expect disagrees with what the built page or mail does, record that
     in its Gap ("Gap: runbook: ...") and play on as far as you sensibly can.
5. Capture the step's outcome screenshot(s) to design\baseline\<DIR>\.
   - KEEP THE FILE NAMES THAT ALREADY EXIST for the step when the state is the same (list the folder first:
     <step>-<n>-<slug>.png). Design briefs cite them by name.
   - Add a new file only for a state the step did not capture before.
   - Full page, taken from the top: scroll to (0, 0) first (the focus stays put).
   - The states rows your act's part below names are captured at their steps into design\baseline\states\ under the
     row's own file name, at the row's width, from the top, and checked against the row (say so in the step's Actual).
   - Mails are NOT captured in the act: the mail pass takes design\baseline\mail\ from the sink.
   - The folder is gitignored and local only. Say in your notes which captures show a registration link.

Edit no file but your act file, your act dir under <G>, <G>\replay-pw.env and the baseline images.
Write SQL, scripts and scratch files under your act dir, never in the repo. A script re-run after its step has changed
the state is refused but still leaves audit rows, mails and overwritten captures: re-run only a read, and say so.

At the end of your act:
- Check its outcome state (the act file's closing SQL, if any) and the sink's count against your part below.
- Snapshot it:
  powershell -File tools\scenario-replay.ps1 dump <DB> scenario-t403-post-act<ACT>
- Leave the app and the sink running for the next act.

Classify each Gap for the integrator:
- regression-t403: the flow 19 build made it wrong. Flow 19 covers every mail Wombat sends (its reader, its subject,
  preheader, h1, words, facts, links and twin; a mail sent that should not be, or not sent); the reminder dialog and
  its result on Waiting for assessors and on a trainee's page; My data rights' Reminder emails help; My committee
  reviews and a review opened by a former trainee, and the lodge block (offered to a Trainee, never to a former
  trainee); a former trainee's menu; the jobs' log lines (" Sends failed n.", " Trainees skipped n.").
- known-task: an open task the Gap already cites still fails.
- runbook-wrong: the code is right by the design, and the runbook line is wrong; "runbook-wrong (sink)" for the
  sink-mode items below.
- new-defect: a defect not from T403 and not already filed.
- not-played: you could not play it (say why).
- harness: the sink, a helper or the machine failed, not Wombat (say what, and what you did).
Wherever your act plays a page flow 19 changed at 390 px, also check that nothing scrolls sideways and that every
visible control in main is 44 px or more, and say so in that step's Actual.
Report blocking only if the app, the sink or the database is broken so that the next act cannot run.

YOUR ACT: <ACT>. Your file: execution/knowledge/scenario-paediatrics/<FILE>. Your act dir: <DIR>.
- Screenshots go in design\baseline\<DIR>, and scripts in <G>\<DIR>.
- Your snapshot name: scenario-t403-post-act<ACT>.

Return, as your final message: the act; steps_total; steps_passed (Gap: none); every Gap as step / kind / task /
one-line summary; the dump name; blocking yes or no; the sink: its count at your start and end, and every mail your act
caused as seq / step / board / To / Subject, and every mail no step caused with the run that sent it; and notes. The
notes cover anything the next act must know (ids, password keys added or changed, by name only), which captures show a
registration link, the states captures taken, the free texts searched and their result, the measures your act's checks
asked for, and anything you could not check.
```

<!-- prompt:mail -->
```text
You are taking T403 step 7's mail baseline: flow 19 (Wombat's emails, with T320; master c992db54) has been replayed act
by act on <DB> against an SMTP sink, and every mail the story sends is in the sink. Your job is design\baseline\mail\:
re-take 43 captures (27 from the sink, 16 rendered from master's build), keep every existing file name, add 19, and
compare each with round 3's boards. You change no runbook line and no tracked file.
- The repo is C:\dev\Wombat on branch master. Do not switch branches, do not commit, do not push.
- The replay app is on http://localhost:<PORT> (<DB>) and the sink on localhost:25; leave both running and change
  nothing on either. Never touch port 5080 or any database.
- Read mail only with python -I <G>\sink\mail.py (its docstring); take PNGs with node <G>\sink\shot.mjs (Chrome,
  headless; it also measures). Playwright is at <PW>\node_modules.
- The acts' reports (the integrator pastes their mail lists below the sections) give each mail's seq, step, board, To
  and Subject. Where they are missing, find the mail by To and Subject with mail.py list.
- Never print or write a token: capture masks each; never open pwd_DO_NOT_COMMIT.txt, recovery\ or any replay-pw.env.
- Rendering: a throwaway console project under <G>\mail\render (deleted when you are done), built against
  src\Wombat.Application\bin\x64\Release\net10.0\Wombat.Application.dll after
  dotnet build src\Wombat.Application\Wombat.Application.csproj -c Release (never --no-build). If the build fails on a
  locked file, stop and report. The board values are in the lanes' tests (tests\Wombat.Application.Tests:
  ActivityMovedEmailTests, CommitteeEmailsTests, ReminderEmailsTests, OneOffEmailsTests); the base URL
  http://localhost:<PORT>; every token PLACEHOLDER-TOKEN- padded with x to its real length.
- Before writing a file in design\baseline\mail\, list the folder: an existing name is overwritten only by the capture
  the table gives it. The five deleted templates' files (Assessment*Email, StarDecisionEmail) are left as they are.
- Then the cross-sink check: every token= value in the sink is in exactly one mail, its own recipient's.
- Then the free-text sweep: the acts' notes list the free texts each typed; search each across the whole sink and the
  app's logs (mail.py search "<text>" --logs C:\dev\Wombat\.scenario-app): none may hit.
- Finally run python -I design\tools\check_baseline_paths.py from C:\dev\Wombat: it must report missing 0.

Return, as your final message: each capture (name, board, sink seq or "rendered"), whether its words, markup and Chrome
checks passed, and every difference beyond values with its class (NEW word in build-contracts.md § 6, or defect);
the cross-sink and free-text results; check_baseline_paths' result; and what you could not check.
```

<!-- prompt:states -->
```text
You are taking part of T403 step 7's states: flow 19 (Wombat's emails, with T320; master c992db54) has been replayed
act by act on <DB> against an SMTP sink, and the acts took most of flow 19's states rows at their steps. Your pass is
<PASS>. You re-take states captures into design\baseline\states\ under each row's own file name. You change no
runbook line and no tracked file: you report, and the integrator edits states.md.
- The repo is C:\dev\Wombat on branch master. Do not switch branches, do not commit, do not push.
- The replay app is on http://localhost:<PORT> (<DB>, the appendix's end state) and the sink on localhost:25. On them
  you only read: never write on <DB>, never stop the sink or the app.
- A scratch app: restore a snapshot into a new database named <DB>_st<n> (powershell -File tools\scenario-replay.ps1
  restore <dump> <DB>_st<n>), start it DETACHED on port <SPORT> WITHOUT smtp=keep (the log sender, so nothing reaches
  the sink):
  Start-Process powershell -ArgumentList '-File','tools\scenario-replay.ps1','start','<DB>_st<n>','<SPORT>' -WindowStyle Hidden
  poll /account/login for 200, play the row, then stop it by the id of the process listening on <SPORT> (its command
  line read first). One scratch app at a time. Never touch port 5080, wombat_scenario_t403_sweep, wombat_scenario_t400*
  or wombat_scenario_t398.
- Rows: execution/knowledge/scenario-paediatrics/states.md (§ How to capture, § Holding a read). Each capture is full
  page from the top at the row's width, the state exact; check it against the row's words and say where it differs.
- Browser: Playwright at <PW>\node_modules, helpers in <PW>\lib.mjs (BASE from WB_BASE: set it to
  http://localhost:<SPORT> for a scratch). Chrome, channel 'chrome', headless.
- Passwords: the cast's are in <G>\replay-pw.env (read into your scripts' environment, never printed); dev accounts' are
  constants in src/Wombat.Infrastructure/Identity/DevUserSeeder.cs. Never read another replay's password file, never
  open pwd_DO_NOT_COMMIT.txt or recovery\ (the restore tool reads recovery\ for you).
- Scripts and SQL under <G>\states-<PASS>\, each writing what it saw to out\ as it goes.
- A held read is on a scratch database only, under two minutes, ROLLBACK after (states.md § Holding a read).

Return, as your final message: each row (file, done / differs / not reached), what you saw where it differs from the
row's words, which snapshot or app each came from, and what you could not take.
```
