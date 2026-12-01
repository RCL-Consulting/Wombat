# T405 step 6 — the replay brief (acts 4, 5 and A.1 with A.7.12, from act 3's dump, against an SMTP sink)

Adapted from `design/flows/19-emails/replay-brief.md` (T403), whose sections "The sink", "Every act's mail checks" and
"The jobs" each prompt carries whole. Flow 20's output is three documents (the portfolio, the STAR certificate, the
data-export summary) and the Verify page; the steps that produce them are all in acts 4, 5 and the appendix's A.1 and
A.7.12 (brief § 8, lane W). **Size P2** (build-plan § 8, the operator's "yes" 2026-12-01): `recovery/scenario-t403-post-
act3.dump`, the T403 replay's state after act 3 (played 2026-11-29), restored into `wombat_scenario_t405`; then act 4,
act 5, and the appendix's A.1 (all of it, A.1.1 to A.1.14) and A.7.12. Act 6 and the rest of the appendix are not
played. **Four agents:** three Opus, one per act, in order; then one Sonnet for `design/baseline/pdf/`.

## The integrator's setup (done 2026-12-01)

- `<G>` = `C:\Users\Renier\AppData\Local\Temp\claude\67560d182d14635f\30e0c4a9-8b2b-42ec-afae-717cb5bb63ce\scratchpad\g405`:
  `pw\` (flow 19's `lib.mjs` and playwright-core 1.56.1, copied), `sink\` (flow 19's `sink.mjs`, `mail.py`,
  `shot.mjs`, copied; a fresh `mail\` and index), `replay-pw.env` (**copied unread from the T403 replay's `g403`**: the
  cast's passwords as act 3 left them, since the database is that replay's; it is this replay's file from now on).
- The app: **port 5186** (the runbook's mail links name it), database **`wombat_scenario_t405`**, published from master
  `b9a05fae` (the squash `9eb68678` and two execution commits), started with `smtp=keep`; the migration
  `T405_ProducedDocumentKind` applied on start (read in `__EFMigrationsHistory`). Scratch apps: **port 5187**.
- The sink on `127.0.0.1:25` and `[::1]:25`, started before the app; **0 mails at the app's start**. Seq 1 (11:39 SAST,
  to Dr Patel, "1 request waits for you: Portfolio and Logbook Review (Paediatrics) from Pieter du Plessis") is the
  scheduler's catch-up run of `assessor-pending-nudge` on the first start (log: "AssessorPendingNudgeJob: assessors
  nudged 1"): no step caused it.
- Snapshots: `recovery/scenario-t405-post-act4.dump`, `-post-act5`, `-post-actA`. Kept, never touched:
  `wombat_scenario_t403` and its scratches, `wombat_scenario_t400*`, `wombat_scenario_t398`.

**The day.** D = the replay's date (2026-12-01, a Tuesday). Acts 1 to 3 were played on 2026-11-29, so their rows carry
that day: a date an Expect computes from D against a row act 3 wrote (an age, "updated", a programme day, a request
waiting n days) can differ by two days. That is an Actual to record, not a regression. The sink's counts start at 0 for
this replay: flow 19's "Sink after act 4: 79" reads as "act 4 adds 8", act 5 adds 4.

## What flow 20 changed, step by step

Flow 20 (T405, master `9eb68678`): the portfolio has a title page (the running sentence or the completed one, "Record as
on `D`", the facts, the contents with section page numbers) and a slim running header after it; sections 1 to 6 in
Spec-3's words; a section's heading kept with its first content and a table row kept whole; the end box; the footer's
verify line on `http://localhost:5186` (from `Wombat:BaseUrl`). The certificate is drawn by its state (Active, Active
with expiry, Superseded, Revoked, Expired), names the issuing panel's institution (T310) and the trainee's own
curriculum, and prints how to check it. Every download of a portfolio, a certificate or a summary is recorded, and
Verify answers for all three kinds with the certificate's status now and no name. The data export's zip is named on
South African time and holds `portfolio-summary.pdf`. Fonts: Source Sans 3 and Fraunces, embedded. PDF metadata:
`/Lang en-ZA` and a title.

### Act 4
- **4.35** Prof Mbatha downloads Dr Molefe's PAED-010 certificate (Active at that moment): **keep the file** as
  `<G>\keep\star-certificate-PAED-010-2-<8 hex>.pdf` (5.14a verifies it). Read it whole against the Expect.
- **4.37** Dr Sithole downloads the revoked certificate (Dr Dlamini's PAED-002); **4.39** Dr Molefe downloads her
  PAED-001 certificate (Active), from My authorisations; **4.42** unchanged by lane W but replayed. Keep all three files. Each certificate: its words in order, its state box, the evidence lines
  (now regenerated, so no "updated … UTC": the T26 wording), the issuer line, the checking line, the footer.

### Act 5
- **5.8** unchanged (its old Actual quotes "This certifies": replaced as usual). **5.9** Dr Molefe's running portfolio:
  **keep the file**; page 1 as the Expect, and the Note's B1 (the record's day, no time: the same data on the same day
  gives the same bytes). **5.10, 5.12** the same export by another hand on `D`: one SHA-256 with 5.9's (say so).
  **5.11 read whole** (the build plan § 7): title page, the running header on every later page, every footer, sections
  1 to 6 in the Expect's words, the end box; the page count and the contents' page numbers recorded as the Actual.
  **5.13, 5.14** Verify (the new subtitle; "No matching file found."). **5.14a (new)** anonymous, in a fresh context,
  the kept 4.35 file's SHA-256: "Certificate verified.", the warning "STAR #2 is no longer in force. Superseded by STAR
  #18, issued `D`." (or as the state now is), the ids note, never a name; First downloaded and Downloaded as recorded.
  **5.22** unchanged. **5.23** the completed form: **keep the file** (A.7.12 verifies it).

### Appendix (A.1 whole, then A.7.12)
- **A.1.5** Dr Dlamini downloads her export: the verify press (M5 a), the zip's name on SAST, the JSON's schema version
  3, `portfolio-summary.pdf`'s first page, contents and its Verify answer (Details: Request, Data subject, Downloaded,
  "File portfolio-summary.pdf, in data-export-….zip"). **Keep the zip.** The Expect's bracketed counts (‹n› moves,
  "4 Activities · 5, in 3 instruments", "Mini-CEX #28 is not in it") are recorded from what the file shows.
- **A.1.1–A.1.4, A.1.6–A.1.14** played as written; mail as flow 19's checks.
- **A.7.12** at 390 px: the sign-in and forgot pages, then Verify of 5.23's file.
- Act 6 was not played: a step whose Expect relies on act 6's state is played as far as it can be, and the difference
  recorded as an Actual naming act 6, not a regression.

## The PDF checks (every document a step produces or verifies)

1. **Keep** each file the step names under `<G>\keep\` (never in the repo); record its name and SHA-256.
2. **Read it** with PyMuPDF (`python -I`, `import fitz`; install with `pip install pymupdf` if missing, and say so):
   every page's text against the Expect's quoted words, in order; page count; `/Lang` = `en-ZA` and the title from the
   metadata; every font one of the embedded faces (Source Sans 3, Fraunces); no GUID in any page's text.
3. **See it:** render each page at 110 dpi to PNG under `<G>\<DIR>\out\` and look at page 1 and every page whose layout
   the Expect describes: the footer on one line, no heading alone at a page foot, no row split across a page, the end
   box not alone.
4. **Same bytes:** where the Expect says two downloads are one file, compare SHA-256s.
5. **Verify** a file by the hash computed from the kept bytes, as the step's Do says (upper case, spaces where asked).

## Rules carried over

As flow 19's brief § "Rules carried over", with these changes: the Gap classes read **regression-t405** (the flow 20
build made it wrong: the three documents, their downloads' records, Verify's page and answers, the runbook steps lane
W wrote), **known-task**, **runbook-wrong**, **new-defect**, **not-played**, **harness**. A mail regression is still
reported, as `regression-t405` only if flow 20 could have caused it; else `new-defect`. This replay's password file is
`<G>\replay-pw.env`; no other is read. Mails are not captured (flow 19's mail pass is not repeated).

## The PDF baseline re-capture (the fourth agent, Sonnet)

After the appendix: re-capture `design/baseline/pdf/` by brief § 2's method (`design/flows/20-pdfs.md`) from the
replay's end state (a restore of `scenario-t405-post-actA` into a scratch database `wombat_scenario_t405_base`, the
throwaway render test in `<G>\baseline\`, never committed), every file name brief § 3 lists kept, the certificate set
adding the Active #2 from 4.35's kept file. Compare each page at 110 dpi, colour and greyscale, with the chosen boards
(`design/flows/20-pdfs/round-3*` and `sweep/`), and list differences. `python -I design/tools/check_baseline_paths.py`
reports missing 0. Drop the scratch database at the end.

<!-- prompt:act -->
```text
You are playing part of T405 step 6: the acceptance replay of the Wombat scenario runbook's PDF steps, for flow 20 of the
restructure (the PDFs: the portfolio, the STAR certificate, the data-export summary, and the Verify page), squashed onto
master as 9eb68678. The database was restored from the T403 replay's state after act 3 (played 2026-11-29); you play
one act (or the appendix's A.1 and A.7.12) of acts 4, 5, A in order. The app also sends mail, read in an SMTP sink as
flow 19 built it, and every mail Expect is checked as before.
- The repo is C:\dev\Wombat on branch master. Do not switch branches, do not commit, do not push.

The replay app and the SMTP sink are ALREADY RUNNING.
- The app is at http://localhost:<PORT>, on database <DB>, published from master b9a05fae, started with
  tools\scenario-replay.ps1 ... smtp=keep. Its log, C:\dev\Wombat\.scenario-app\<DB>.log, holds the mail worker's and
  the jobs' lines, no mail bodies.
- The sink is <G>\sink\sink.mjs. Read mail ONLY with python -I <G>\sink\mail.py (status, list, show, links, search,
  capture). Begin with: python -I <G>\sink\mail.py status; both addresses must answer "220 wombat-replay-sink ESMTP".
  If neither does, start it DETACHED, once: Start-Process node -ArgumentList '<G>\sink\sink.mjs' -WindowStyle Hidden,
  check again, and say so. If the sink was down while the app sent, stop and report blocking.
- The acts before yours have been played on the app, so its state and the sink's contents are theirs.
- If the app has died, restart it DETACHED, ON THE SINK, once:
  Start-Process powershell -ArgumentList '-File','tools\scenario-replay.ps1','start','<DB>','<PORT>','smtp=keep' -WindowStyle Hidden
  then poll http://localhost:<PORT>/account/login for 200. To stop it, read the command line of the process listening
  on the port and stop that process by its id.
- Never publish again, never create or drop a database (but a scratch one a step prescribes, <DB>_s<step>, on port
  <SPORT> WITHOUT smtp=keep, dropped when done), never touch port 5080 or its database, nor wombat_scenario_t403* ,
  wombat_scenario_t400* or wombat_scenario_t398.

Read first:
- execution/knowledge/scenario-paediatrics/README.md: How to play (Mail above all), The step format, Screenshots.
- design/flows/20-pdfs/replay-brief.md (this replay's brief) and your act file, in full.

Browser:
- Playwright (playwright-core 1.56.1) at <PW>\node_modules; helpers in <PW>\lib.mjs (launch, context 1280x800 with the
  clipboard granted, login, logout, waitBlazor; BASE http://localhost:<PORT>). Import by absolute file URL, e.g.
  import { launch, context, login, waitBlazor } from '<PWURL>/lib.mjs'; If a helper does not hold, mend it in place and
  say so. Launch Chrome with channel 'chrome', headless. Wait for the Blazor circuit before acting. 390 px = 390x844.
- Downloads: take each file through Playwright's download event (page.waitForEvent('download'), then saveAs) into
  <G>\keep\ or <G>\<DIR>\out\; the README's Downloads note applies.
- Write your scripts under <G>\<DIR>\, one file a phase or a step.

Accounts and passwords:
- Dev accounts: their dev-only passwords are constants in src/Wombat.Infrastructure/Identity/DevUserSeeder.cs. Read
  them in your script; never print them.
- Cast accounts: their passwords are in <G>\replay-pw.env as WB_PW_<SURNAME>=... lines (the T403 replay's, carried
  over). Load them into your scripts' environment; never print them, never write one into a tracked file. A step that
  changes a cast password first copies the old to WB_PW_<SURNAME>_<ACT>, then sets WB_PW_<SURNAME>. Never open
  pwd_DO_NOT_COMMIT.txt or recovery\, nor any other replay's password file.
- Registration and MSF links come from the mails in the sink. Never write a token into a tracked file.

The clock: D is the replay's date, given in this prompt's header. Record it in your Actual lines and compute every date
from it. Rows from acts 1-3 carry 2026-11-29 (the T403 replay's D): a date that differs for that reason is an Actual,
not a finding. Times are South African (SAST, UTC+2; the machine clock is UTC): quote them as printed. If your act runs
past 00:00 SAST, say which steps read which D.

SQL checks: write a .sql file under your act dir and run powershell -File tools\scenario-replay.ps1 sql <DB> <file.sql>.
If a step's Note prescribes an UPDATE (ageing a row, a stand-in) and the session refuses it, mark the step not-played
citing T337 and play on. A stored jsonb is never compared with page text as a string: parse both sides.

A step that waits a real hour waits in short background waits, playing read-only steps meanwhile; never one long wait,
and never hand back during it: your act ends with its dump, and only then do you report.

Write your Actual and Gap lines into the act file as you go, at the end of each phase. Every script writes what it saw
to <G>\<DIR>\out\ as it goes. If your act file already holds "T405 replay" Actual lines when you start, an earlier run
was interrupted: do not replay those steps; write any step the out\ files show as played from those files; read the
database and the sink to find where the state stands; play on from the first step not yet played.

Your remit is EVERY step of your act (for the appendix: A.1.1 to A.1.14, then A.7.12), setup included.

For EVERY step in your remit, in order:
1. Play its Role, Route and Do as written.
2. Check every clause of its Expect against what the app shows, the sink for every mail (the mail checks below), the
   PDF checks below for every document, and the log or SQL where the Expect says so.
3. Replace the step's Actual line (and its continuation lines) with ONE new Actual:
     Actual (<D>, T405 replay, <DB>): <what you saw, concise; quote on-screen, mail and PDF words where the Expect does;
       each mail by its seq, To and Subject; each PDF by file name, pages and SHA-256 (first 12 hex)>
   Replace its Gap line with "Gap: none" or the finding.
   - If the Expect fails because of a still-open task the old Gap cites, keep citing it. If it is now fixed, write
     "Gap: none (T<n> no longer occurs: ...)". Still open: T404, T340, T157, T286's other half, T274's other half, T114
     items 2-3, T399, T390, T396, T401, T402, T406 (PDF/UA-1), the other halves of T323, T324, T325, T326.
   - A bracket in an Expect ([#n], ‹n›, hh:mm, `<Y>`) is filled from what the app, mail or PDF shows; not a failure.
   - For a new finding write "Gap: new: <one sentence>". Lines under 120 characters, continuations indented two spaces.
   - A step whose Note says its Actual is the T403 replay's and awaits the next replay: write the new Actual; leave the
     Note.
4. Do NOT edit Role, Route, Do, Expect or Note lines. If a step cannot be played as written, or its Expect disagrees
   with what the built page, mail or PDF does, record that ("Gap: runbook: ...") and play on.
   - Verify: type or paste hashes exactly as the step says (upper case, spaces); quote the answer's dates and counts;
     never expect a name in an answer.
   - Data rights (flow 14): every decision sends a mail; erasure is confirmed in a dialog ("Approve and erase..." opens
     it, "Erase and approve" confirms); a correction from the Correction section's fixed list, then Complete.
   - The end of a programme: Mark complete... and Deactivate... check the last day on the press, before any dialog.
   - Find things by code, key, name or short code, never by a remembered id.
5. Capture the step's outcome screenshot(s) to design\baseline\<DIR>\, keeping the file names that already exist for
   the step when the state is the same (list the folder first); a new file only for a new state; full page from the top.
   PDFs are not captured here (the baseline agent takes design\baseline\pdf\).

Edit no file but your act file's Actual and Gap lines, your act dir and <G>\keep\ under <G>, <G>\replay-pw.env and the
baseline images. Write SQL, scripts and scratch files under your act dir, never in the repo. Re-run only a read.

At the end of your act:
- Check its outcome state (the act file's closing SQL, if any) and the sink's count.
- Snapshot it: powershell -File tools\scenario-replay.ps1 dump <DB> scenario-t405-post-act<ACT>
- Leave the app and the sink running for the next act.

Classify each Gap: regression-t405, known-task, runbook-wrong, new-defect, not-played, harness (the brief's Rules).
Report blocking only if the app, the sink or the database is broken so that the next act cannot run.

YOUR ACT: <ACT>. Your file: execution/knowledge/scenario-paediatrics/<FILE>. Your act dir: <DIR>.
- Screenshots go in design\baseline\<DIR>, scripts in <G>\<DIR>, kept files in <G>\keep\.
- Your snapshot name: scenario-t405-post-act<ACT>.

Return, as your final message: the act; steps_total; steps_passed (Gap: none); every Gap as step / kind / task /
one-line summary; the dump name; blocking yes or no; the sink's count at your start and end, every mail your act caused
as seq / step / To / Subject, and every mail no step caused with the run that sent it; every PDF kept (name, SHA-256,
pages); and notes for the next act (by name only), and anything you could not check.
```

<!-- prompt:baseline -->
```text
You are the baseline agent of T405 step 6 (flow 20, Wombat's PDFs): the replay of acts 4, 5 and A.1/A.7.12 is played,
and its end state is recovery/scenario-t405-post-actA.dump. Your job is the section "The PDF baseline re-capture" of
design/flows/20-pdfs/replay-brief.md, which you read first, with design/flows/20-pdfs.md § 2 (the method) and § 3 (the
file names), and design/flows/20-pdfs/sweep.md (how the render sweep rendered and compared, the closest precedent).
- The repo is C:\dev\Wombat on master. Do not commit, push, or edit any tracked file but design\baseline\pdf\ (local,
  gitignored) and the notes file below.
- Restore with powershell -File tools\scenario-replay.ps1 restore scenario-t405-post-actA wombat_scenario_t405_base.
  Never touch wombat_scenario_t405 (the replay's) or any other database. Drop wombat_scenario_t405_base at the end.
- The throwaway render test lives in <G>\baseline\ and is never committed; the kept files the acts saved are in
  <G>\keep\ (4.35's certificate is the Active #2).
- Write your findings to design/flows/20-pdfs/replay-baseline.md (uncommitted; the integrator commits it): each file
  re-captured with its pages and SHA-256 (first 12 hex), each comparison with the boards in colour and grey, every
  difference as a defect, a known item (du Plessis 6 pages against 5; the summary's section 3 on page 3; the MSF
  prompt's straight apostrophe) or a board's drawing, and check_baseline_paths.py's result.
Return under 300 words: files re-captured, differences found, defects (if any), the check's result.
```
