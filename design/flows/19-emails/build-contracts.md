# T403 build contracts (flow 19, with T320)

The names two or more lanes share, and the ones each lane provides. Use them exactly; a lane that must differ says so in
its report. Each name says whether it exists (a path, at master `0d3c89bf` before § 0) or is new (on `t403`, written by
§ 0, or by the lane named). Lanes A, B, C and D run side by side in one wave (`build-lanes.md`); the runbook lane W
follows the merge and the sweep.

Flow 19 is not a page: it is every mail Wombat sends, one shell and 19 templates (14 kept, 5 deleted, 4 new), with T320's
two new senders (an activity's move, a committee's outcome). So its lanes are cut by **who causes the mail**, each lane
taking its templates, their senders and their tests whole: A the activity's move (the activity platform's transition
path), B the committee (ratify, lodge, resolve, and Q18's two pages), C the reminders and the jobs whose readers are Wombat
accounts (the nudge, the coordinator's reminder, the draft reminder, the digest, the STAR expiry notices), D the other
one-off mails (invitation, admission, the three MSF mails, data rights, revocation, graduation, the reset). What would
otherwise cross (the shell, the words every mail prints a day or a time with, the routes, the 14 days, the expiry stage
column, the committee's running-text words) is § 0's. **No template, content record or DTO crosses a lane.**

## § 0: on `t403` before any lane is cut, written by one Opus agent

- **The boards' text and markup**, design data read by every lane:
  - `design/flows/19-emails/round-3/boards-text.md`: the 135 R3 boards (Spec, Steps, check, then A, C, D, G, I, K, M, N, P,
    R, S, X, each at 600 then 390 then `-txt`), one heading per board (`######## BOARD file`), the caption bar's lines
    first (id, title, chips), then the inbox row (From, To, subject, preheader), then the mail; style, script, svg and
    head stripped; hrefs kept as `[href=…]`; a table row one `| a | b |` line. `round-2/boards-text.md`: the 20 standing
    R2 text twins only (Spec § 1 lists them).
  - `design/flows/19-emails/round-3/mail-markup/R3-‹id›.html`: for each of the 47 base mails at 600 (A01–A05, C01–C09,
    D01–D02, G01–G03, I01–I03, M01–M05, N01–N05, P01, R01–R05, S01–S05, X01–X04), the inner markup of its `.cv-mail`
    element with the board's `<style>` block put back before it, byte for byte. The lanes diff their render against it;
    a bracketed value (‹…›) and a placeholder token are the only differences allowed.
  - A stdlib script in the integrator's scratchpad, run with `python -I` (flow 18's way), never committed.
- **The shell (Spec § 8, § 9, § 10; dsS1–dsS5, N1–N7, S1–S11):** `src/Wombat.Application/Common/Email/Templates/
  EmailTemplateBase.cs` gains `internal static EmailBodies Render(EmailDocument document)` beside today's `WrapHtml`
  (kept until every template has moved: the integrator deletes it after the merge, with a grep for callers at 0). NEW
  `src/Wombat.Application/Common/Email/EmailDocument.cs`, public records, each value already plain text (the shell
  HTML-encodes every one):
  - `EmailDocument(string Subject, string Preheader, string Heading, string? Greeting, IReadOnlyList<EmailBlock> Body,
    EmailAction? Action, IReadOnlyList<EmailBlock> AfterAction, EmailFooter Footer)`; `EmailBodies(string Html, string
    Text)`.
  - Blocks: `EmailParagraph(IReadOnlyList<EmailRun> Runs)` (and a `params EmailRun[]` factory); `EmailFacts(IReadOnlyList<
    EmailFact> Lines)` with `EmailFact(string Label, string Value)`; `EmailList(string? Heading, string? Rule,
    IReadOnlyList<EmailListItem> Items, EmailBlock? After)` with `EmailListItem(string Name, string? Url, string?
    Detail)`; `EmailClosingLink(string Label, string Url)` (the digest's list action, a 16 px link in a cell padded
    `12px 0`, dsS4).
  - Runs: `EmailText(string)`, `EmailNoWrap(string)` (a day, a time, "‹day› at ‹HH:mm› SAST": one `white-space:nowrap`
    span), `EmailLink(string Label, string Url)` (inline, #0B5CAB underlined), `EmailAddress(string)` (an address in
    running text, `word-break:break-all`, X01).
  - `EmailAction(string Label, string Url, bool OneTime)`: at most one; the 44 px button cell (#2D6CDF, `12px 24px`, the
    link 16 px 600 #FFFFFF, `display:block`, `margin:-12px -24px`; no VML), then the link written out ("If the button does
    not open, copy this link into your browser:") or, when `OneTime`, the copy box ("Or copy your link into your
    browser:", 1 px #7B848D, radius 6, the link in Consolas, "Courier New", monospace, `break-all`).
  - `EmailFooter(EmailParagraph Why, EmailParagraph? Ask, string? OptOutUrl)`: the hairline with 24 px above; 14 px
    #686F77, `p` 8 px apart; the why sentence; the ask line; when `OptOutUrl` is set (a periodic mail), N2's sentence with
    "My data rights" linked, "On My data rights, under Reminder emails, tick “Stop the regular reminder emails” and press
    Save. That also stops the other regular reminder emails." (curly quotes, as the boards draw them); last on every
    mail, "Replies to this address are not read."
  - **The HTML** is Spec § 8 in order, as `mail-markup/` writes it: the doctype; `<html lang="en" dir="ltr">`; charset,
    viewport, `<title>` = the subject, `color-scheme` and `supported-color-schemes` light (T14), `format-detection`
    (dsN3); one `<style>` holding exactly `body{margin:0;background-color:#FFFFFF}`, `a{color:#0B5CAB}`, the 480 px query
    (`w-pad` 16 px sides, the button full width) and the seven Outlook.com overrides of Spec § 9 (`[data-ogsb] .w-bg`,
    `[data-ogsc] .w-t`, `.w-m`, `.w-a`, `.w-wm`, `[data-ogsb] .w-btn`, `[data-ogsc] .w-btn-a`), no `a:hover` (dsN1);
    `body` margin 0 #FFFFFF; the preheader first in the body (`display:none;max-height:0;overflow:hidden;font-size:1px;
    line-height:1px;color:#FFFFFF;opacity:0`, its sentence then `&zwnj;&nbsp;` × 60, N1); the outer table
    (`role="presentation"`, `lang`, `dir`, `width="100%"`, `bgcolor="#FFFFFF"`, class `w-bg`), the Outlook ghost table of
    600, the frame `width="600"` with `width:100%;max-width:600px` (S1); the wordmark "Wombat" as text, Fraunces, Georgia,
    "Times New Roman", serif, 24 px 600 #2C3E50, class `w-wm`; the hairline cell
    `border-top:1px solid #DEE2E6;height:1px;line-height:1px;font-size:1px;mso-line-height-rule:exactly`; spacer cells
    `height:Hpx;line-height:Hpx;font-size:Hpx;mso-line-height-rule:exactly` for H = 8, 16 or 24 (dsS2; the digests' 8 px
    spacers are the round-3 check's nit 2, allowed); the h1 24 px 600 1.25 #333333; the greeting; `p` 16 px / 1.5
    #333333 `word-break:break-word`; a list `ul/li` (S8), the name as the link and its detail after a `<br>` (Spec § 6),
    the h2 18 px 600, the rule 14 px #686F77; facts `p` per line, the label #686F77 and the value #333333; the action; the
    footer. Body stack `'Source Sans 3','Segoe UI',system-ui,-apple-system,Roboto,Helvetica,Arial,sans-serif` on every
    text element (Q4). **Every colour is inline on its element** and its class repeats it (`w-t` #333333, `w-m` #686F77,
    `w-a` #0B5CAB, `w-wm`, `w-btn`, `w-btn-a`), so a client that strips `<style>` loses nothing (X03, X04). No `<img>`,
    `<link>`, `@font-face`, `<script>`, `href="#"` or margin on a table (S3, S4). Only the eight literals of § 9.
  - **The text twin** (Spec § 8 "Text twin", S11, N5): the h1; a blank line; the greeting; each paragraph (an inline
    link's URL on its own line after its sentence); a list's h2, its rule, each item ` - ‹name›: ‹detail›` and its URL on
    the next line indented four spaces; the facts lines with no blank line between them; the action as "‹Label›:" and the
    URL on its own line; the after-action paragraphs; `--` with no trailing space; each footer sentence a paragraph, the
    opt-out's URL on its own line. No "Wombat" line, no preheader line, no hand wrapping, `\n` line ends.
  - `EmailMessage` (`Common/Email/EmailMessage.cs`) is **unchanged**: each `Build` still returns it with its `Tags` and
    its `DeliveryKey` (K22); the worker reports and the jobs count by them.
- **The palette (Spec § 9):** NEW `src/Wombat.Application/Common/Email/EmailPalette.cs`, `public static class
  EmailPalette` with the eight literals and their tokens: `Text` "#333333" (`--text-color`), `Muted` "#686F77"
  (`--muted-text`), `Link` "#0B5CAB" (`--link-color`), `Ground` "#FFFFFF" (`--on-fill`, `--surface-color`), `Button`
  "#2D6CDF" (`--secondary-color`), `Wordmark` "#2C3E50" (`--primary-color`), `CopyBoxEdge` "#7B848D" (`--input-border`),
  `Hairline` "#DEE2E6" (`--border-color`); `IReadOnlyDictionary<string, string> Tokens` (literal → token). The shell
  reads it; nothing else writes a colour.
- **The words every mail prints with** (Q5, K19): NEW `src/Wombat.Application/Common/Email/EmailWords.cs`, `public static`:
  `Day(DateOnly)` "2026-11-12"; `Time(DateTime utc)` "05:05 SAST" (UTC+2, no daylight saving); `DayAtTime(DateTime utc)`
  "2026-11-12 at 05:05 SAST", the day by `ProgrammeCalendar.DateOf` so the two never disagree (22:30 UTC is "2026-11-13
  at 00:30 SAST"); `Count(int n, string one, string many)` ("1 STAR", "3 STARs", "no STAR" is the caller's); `Days(int)`
  ("1 day", "8 days"); `OrList(IReadOnlyList<string>)` ("Complete", "Complete or Decline", "Accept, Decline or Cancel");
  `Epa(string code, string title)` "PAED-001 — Providing paediatric emergency care to children"; `Name(string? first,
  string? last)` trimmed "First Last". Web's `SastTime` is not used by mail (Application cannot see Web); the two agree
  by test.
- **The routes and the absolute links** (T17, Spec § 12): NEW `src/Wombat.Application/Common/Email/MailRoutes.cs`,
  `public static`: `Register(token)` is `InvitationLinks`' (unchanged); `Login` `/account/login`; `Activity(int id)`
  `/activities/{id}`; `ActivityInbox` `/activities/inbox`; `MyActivities` `/activities/mine`; `MyReview(int id)`
  `/committee/my-reviews/{id}`; `Review(int id)` `/committee/reviews/{id}`; `CommitteeReviews` `/committee/reviews`;
  `MyAuthorisations` `/portfolio/authorisations`; `MyProgress` `/portfolio/progress`; `DataRights` `/account/data-rights`;
  `MyMsfReport(int campaignId)` `/msf/my-reports/{id}`; `MsfReport(int campaignId)` `/msf/reports/{id}`; `MsfCampaigns`
  `/msf/campaigns`; `ProgrammeTrainee(int profileId)` `/programme/trainees/{id}`; `ProgrammeTraineesNothingFiled`
  `/programme/trainees?filed=true` (`ProgrammeLinks.FiledKey`); and `Absolute(string? baseUrl, string path)`, the one join
  (`AccountNotices.LinkTo` calls it; a job reads `IOptions<WombatOptions>.BaseUrl` from its scope and calls it).
- **The 14 days** (K10): NEW `src/Wombat.Application/Common/Email/ReminderCadence.cs`, `public const int
  DraftUntouchedDays = 14`, read by `ActivityDraftNudgeJob` (lane C, in place of its `AddDays(-14)`), `DraftNudgeEmail`
  (lane C) and `MyDataRightsWords.RemindersHelp` (lane D). The nudge's days stay `DashboardThresholds.AssessorNudgeDays`.
- **The five dead templates deleted** (Q13, T320 § 3): `AssessmentRequestedEmail.cs`, `AssessmentAcceptedEmail.cs`,
  `AssessmentCompletedEmail.cs`, `AssessmentDeclinedEmail.cs`, `StarDecisionEmail.cs`. Their replacements' base (the
  shell) exists in the same commit, and nothing references them (`grep` over `src` and `tests` at `0d3c89bf`: their own
  files only), so they go before any lane is cut and no lane edits them. Their `design/baseline/mail/` captures stay until
  step 7's re-capture.
- **The expiry stage (Q10, Q20, T12): the build's one migration.**
  - NEW `src/Wombat.Domain/EntrustmentDecisions/ExpiryNotice.cs`: `enum ExpiryNotice { None = 0, ThirtyDays = 1,
    SevenDays = 2 }` and `static class ExpiryNotices` with `ThirtyDayThreshold = 30`, `SevenDayThreshold = 7`,
    `Due(DateOnly expiresOn, DateOnly today) → ExpiryNotice` (`SevenDays` when 0 ≤ days left ≤ 7, `ThirtyDays` when
    8 ≤ days ≤ 30, else `None`), the one rule.
  - `src/Wombat.Domain/EntrustmentDecisions/EntrustmentDecision.cs`: `LastExpiryReminderSentOn` and
    `RecordExpiryReminderSent` **removed** (nothing is live); NEW `ExpiryNotice ExpiryNoticeSent { get; private set; }`
    and `RecordExpiryNotice(ExpiryNotice stage)`, refusing `None` and a stage not above the one stored.
  - `src/Wombat.Infrastructure/Persistence/Configurations/EntrustmentDecisions/EntrustmentDecisionConfiguration.cs`: the
    column as the project's other enums are stored (read `EmailOutcomeConfiguration`'s `Kind`: an integer), not null,
    default 0; the old column's line goes.
  - The migration `‹timestamp›_T403_ExpiryNoticeStage` **generated** with `dotnet ef migrations add T403_ExpiryNoticeStage
    --project src/Wombat.Infrastructure --startup-project src/Wombat.Web` (never `--no-build`; CLAUDE.md § EF Core
    migrations: the stale output writes an empty migration), then **read before it is trusted**: it drops
    `LastExpiryReminderSentOn` and adds `ExpiryNoticeSent` (integer, not null, default 0) on `EntrustmentDecisions`, and
    nothing else; its `.Designer.cs` is beside it; the snapshot agrees. If the tool cannot run, hand-write all three (the
    Designer copied from `20261111182215_T400_EmailOutcomes.Designer.cs`) and say so. `dotnet ef migrations
    has-pending-model-changes` (same projects) exits 0.
  - `EntrustmentDecisionExpiryJob.cs`: § 0 changes only what the removal breaks (the query's
    `LastExpiryReminderSentOn` clause becomes `ExpiryNotices.Due(...) > d.ExpiryNoticeSent` read in memory, the call
    `RecordExpiryNotice(due)`), so the build compiles and the job's tests stay green; lane C rewrites the job.
  - Tests: `Domain.Tests/EntrustmentDecisions/ExpiryNoticeTests` (`Due` at 31, 30, 8, 7, 1, 0 and −1 days; a STAR issued
    with 19 days left is due `ThirtyDays`, one with 5 `SevenDays`; `RecordExpiryNotice` refuses `None`, an equal and a lower
    stage); **`Integration.Tests/EntrustmentDecisions/ExpiryNoticePostgresTests`** (through `MigrateAsync` on its own
    schema, as `EmailOutcomePostgresTests` does: the column there, the old one gone, a stage written and read back).
- **The committee's running-text words** (Q19, K6; lanes B and C both print a review's kind): in
  `src/Wombat.Application/Features/CommitteeDecisions/CommitteeDecisionWording.cs`, NEW:
  - `ReviewInSentence(CommitteeReviewType type, bool isFormative)`: "annual progression review", "pre-graduation
    review", "entrustment-only review", "formative check-in" (C3): `ReviewTypeLabel`'s words with the first letter in
    lower case.
  - `Replaces(CommitteeDecisionCategory? replacement, CommitteeDecisionCategory? current)`: "Satisfactory with
    Observations replaces Inadequate Progress — Additional Training", or "The appeal body's decision replaces the
    committee's" when either is null; and `StaysInForce(CommitteeDecisionCategory? current)`: "‹label› stays in force" /
    "The committee's decision stays in force". **No full stop**: the mail continues the clause (", and it is final.").
    Moved from `src/Wombat.Web/Components/Pages/CommitteeDecisions/Review/ReviewWords.cs:807–816` (Q19), whose two methods
    stay with their signatures and return the moved clause plus "." (the page's words unchanged, `ReviewDetail.razor:1668`,
    `:1678` untouched).
  - Tests: `Application.Tests/Features/CommitteeDecisions/CommitteeDecisionWordingTests` (each form; formative over
    type); the Web tests that pin the page's sentences green unchanged.
- **A shared test helper**: NEW `tests/Shared/MailAssert.cs`, linked into the four test projects' csproj as
  `TestSupport/MailAssert.cs` (as `TestNotices.cs` is): `Shell(EmailMessage)` (the HTML's fixed parts above, the eight
  literals only, every coloured element inline, no `<img>`/`<script>`/`@font-face`/`href="#"`); `TwinsAgree(EmailMessage)`
  (every sentence of the HTML, tags stripped and entities decoded, appears in the text in the same order, and every href
  appears in the text as a URL on its own line); `LinksAbsolute(EmailMessage, string baseUrl)`; `HoldsNone(EmailMessage,
  params string[] freeTexts)` (in the subject, both bodies and the preheader); `WithoutStyle(string html)` (the HTML with
  its `<style>` removed, for X03/X04 checks); `Preheader(string html)`.
- **§ 0's own tests**: `Application.Tests/Email/EmailShellTests` (a document with every block kind renders Spec § 8's
  markup: diffed, after normalising whitespace, against `mail-markup/R3-N02.html` and `R3-I01.html` built from the
  boards' values with the tokens left as placeholders; the preheader's 60 pairs; a 121-character address and a
  100-character name wrap by their rules; the twin's every rule; `MailAssert.Shell` and `TwinsAgree` on both);
  `Application.Tests/Email/EmailWordsTests` (22:30 UTC on 2026-11-12 is "2026-11-13 at 00:30 SAST"; `OrList` at 1, 2, 3;
  `Count` and `Days` at 1 and 2); **`Web.Tests/Email/EmailPaletteTokensTests`** (each literal equals its token resolved
  from `app.css`'s `:root`, as `ContrastTests` reads them; the pairs of Spec § 9 at their ratios: 12.63, 5.09, 6.70,
  4.86, 4.86, 10.98, 3.80); **`Web.Tests/Email/MailRoutesTests`** (each route's template is a page's `@page`, read through
  `RouteAttribute` on the Web assembly; the filed key is `ProgrammeLinks.FiledKey`); **`Web.Tests/Email/EmailTimeAgreesTests`**
  (`EmailWords.DayAtTime` and `SastTime.Minute` print the same day and clock for a dozen instants).
- **DESIGN.md**: NEW section "## Email (flow 19, T403)" before "## app.css section order": the shell's parts and literal
  values (Spec § 8), the palette table with its tokens, the type stacks and sizes (§ 10), the action's 44 px cell and the
  copy box (one-time links only), the footer's kinds and its last line, the text twin's rules, the dark-mode overrides
  (dsS3) and what a partial recolour does (Spec § 9's figures, inferred), "no image, no loaded font, no colour only in
  `<style>`", "a day ISO, a time HH:mm SAST, both unbreakable", "no free text written about a person". The integrator adds
  flow 19 to the banner at the squash.
- **The baseline counts**: § 0 runs the six suites at master first and on `t403` after its commit, and writes both in
  `build-lanes.md` § "§ 0's counts", with what the lanes must know in `design/flows/19-emails/build-s0-notes.md` (the
  migration quoted, as flow 18's).

## § 1: lane A (an activity's move, T320's first half) provides

- NEW `src/Wombat.Application/Features/Activities/Services/MoveRecipients.cs`, `public static class MoveRecipients`, pure
  (no I/O), the one implementation of D58's activity rule:
  `IReadOnlyList<MoveRecipient> For(Workflow workflow, string toState, string dataJsonAfter, string subjectUserId, string
  actorUserId)` with `MoveRecipient(string UserId, MoveRecipientKind Kind)` and `enum MoveRecipientKind { Nominee,
  Subject }`:
  1. the nominee is `AwaitingNominees.NomineeOf(workflow, toState, dataJsonAfter)` (`AwaitingNominees.cs:90–103`, the
     nudge's own reading, so the nudge and the notice cannot name different people); mailed as `Nominee` when it is set,
     is not the actor and is not the subject;
  2. the subject, as `Subject`, when the actor is not the subject;
  3. nobody else: a `role:` or `scope:` actor is never a recipient (NomineeOf reads `field:` arms only), and **the actor
     is never mailed about their own move** (Settled here 3).
  The create (Q16) calls it with `workflow.InitialState`, the created data, and only the `Nominee` it returns.
- The hook in `ActivityService` (`TransitionAsync`, `CreateDraftAsync`), NEW `src/Wombat.Infrastructure/Activities/
  ActivityMoveNotices.cs` (the after-commit half: names, labels, "Your moves", the send) and NEW
  `src/Wombat.Application/Common/Email/Templates/ActivityMovedEmail.cs` (`BuildRequest` for a nominee, A01/A05;
  `BuildMoved` for the subject, A02–A04). Read by no other lane.

## § 2: lane B (the committee) provides

- NEW `Templates/CommitteeReviewRatifiedEmail.cs`, `AppealLodgedEmail.cs`, `AppealResolvedEmail.cs`; the three handlers'
  sends; My committee reviews and a trainee's review open to `TraineeOrFormerTrainee` (Q18). Read by no other lane.

## § 3: lane C (the reminders and the jobs) provides

- `AssessorPendingNudgeEmail.ReminderSubject(string senderName, string activityTypeName, string subjectName)` ("Pieter
  Smit sent you a reminder: Mini-CEX (Paediatrics) from Nomsa Mahlangu"), public, read by its own `ReminderWords` (Web) and
  nothing else; `AssessorPendingNudgeEmail.Subject` (the constant) goes.
- The four looping jobs catching per send (T274's mail half, K21): a failed send logged with the recipient's id, the run
  carrying on; counted in the run's log line.

## § 4: lane D (the one-off mails) provides

- `MyDataRightsWords.RemindersHelp` naming the mails still sent (P1), pinned by `DataRightsDigestOptOutTests`.
- The graduation mail through `AccountNotices` (Q13). Read by no other lane.

## § 5: words and constants already built and kept (lanes use them, do not reword)

- Every sentence marked "built" in `R3-0-spec-3` and `-4` § 13 (the admission's two, the MSF anonymity sentences, the
  release's two, the graduation's three and its "Dear Lerato Molefe,", the revocation's "My authorisations lists it …",
  the data-rights lines, the erasure's two), and the built subjects (MSF request and reminder, graduation, erasure, reset;
  Spec § 11 "built").
- `AssessorPendingNudgeEmail.WaitingPhrase` ("waiting less than a day", "waiting 1 day", "waiting 8 days").
- `InvitationLinks` (the register path, T373), `InvitationScopeWords.RoleAndScope`'s labels, `WombatRoleLabels.For`
  ("Coordinator", "Speciality admin", "Sub-speciality admin", "Institutional admin", "College admin").
- `AccountNotices`' rules (after the save; a missing, deactivated or address-less account skipped, the opt-out not read;
  a failed send logged, never failing the command; no free text; `SendToAddressAsync` for the erasure) and its log lines;
  `ReminderRecipientPolicy` (the periodic mails' skips, the opt-out read) and `ReminderRecipientRules` (the reminder's
  refusals, A.5.15).
- `CommitteeDecisionWording.CategoryLabel`, `OutcomeLabel` ("Entrustment decisions only"), `AppealOutcomeName`
  ("Dismissed", "Remitted"); `Workflow.StateLabel`, `Workflow.TransitionLabel`, `WorkflowTransition.LabelFor` (T220: a
  state or move by its label, never its key).
- `ScheduledJobMailTally` (`mail.Keyed`, `HandedOver`, `Close`) and each job's one log line (lanes add their new counts at
  the end of it, never reword the rest: the runbook's A.2.x Actuals quote them).

## Across lanes

- **After the save, never before** (T201): a mail is sent only once the command's save (and, for a move, both credit
  holds) has committed; every read that can throw before it is a read the command already made. Anything a lane reads
  **after** the save to choose or word a mail runs inside `AccountNotices`' build delegate, or inside a `try` that logs
  (by id, never an address) and returns: the command has committed and nothing may fail it now.
- **No free text in any mail** (T101, D58): no note, decline reason, rationale, condition, appeal reason, revocation
  reason, decision note or form answer, in the subject, the preheader, either body or a log line. "‹Actor› left a note:
  read it on its page." only where the move `requires_note`.
- **Labels, never keys** (T220, T324): a state, a move, a role, a review type, an outcome, a request type each by its
  label; the pinned workflow's for an activity.
- **Names**: a person by "First Last" from the directory; no title, no pronoun (the boards hold none); a greeting only
  where the template takes a first name today (T15).
- **Days and times**: `EmailWords` only; a review has a day, never a time (M2); "now" is `TimeProvider`'s where the
  sender has one (the jobs' `context.UtcNow`, `ActivityService`'s clock), else the instant the command already stamps.
- **Links**: `MailRoutes.Absolute` on `Wombat:BaseUrl`, `https://wombat.rcl.co.za` in production (T17); a one-time link
  only in its own recipient's mail.
- **Twins**: every `Build` renders through `EmailTemplateBase.Render`; its HTML and text carry the same sentences and links
  (`MailAssert.TwinsAgree`), and every template has a test that says so.
- **No page change but these**: lane B's two committee pages' policy (Q18) and its nav row; lane C's reminder dialog words
  (`ReminderWords`, K9); lane D's Reminder emails help text (P1). Each Web word change lists its runbook Expect.

## § 6: words on no board, and the NEW sentences beside what they replace

Rows 1–9 are the build's settlements (`build-lanes.md` § "Settled here"); the fix pass appends the words the lanes ship
that no board draws (rows 10 on), from the lanes' reports and the mails review, as flow 18's § 5 did.

| # | Words | Where | Replaces |
|---|---|---|---|
| 1 | "As read on ‹day› at ‹HH:mm› SAST, one list needs a Coordinator at ‹institution›." and "… two lists need …" (K12 a, C9) | lane C, the digest's lead | R3-G02's "three lists need" at one and two lists |
| 2 | The digest's preheader parts, joined by " · " in list order, an empty list's part left out: "1 registrar with nothing filed in 30 days" / "‹n› registrars with nothing filed in 30 days"; "1 MSF report to release" / "‹n› MSF reports to release"; "1 committee review from ‹day›" / "‹n› committee reviews from ‹day›" (K12 a) | lane C, the digest's preheader | N7's three-part form (R3-G02, G03) |
| 3 | "‹State label›. It is in your Activity inbox." (a request mail whose reader has no move of their own in the new state) | lane A, the nominee mail's preheader | R3-A01's "Requested. It is in your Activity inbox: Complete or Decline." |
| 4 | "‹Actor› chose ‹Move› on ‹day› at ‹HH:mm› SAST and named you. It is now ‹State›, in your Activity inbox." (a nominee mailed by a move whose key is not `submit`; none in the seeds) | lane A, the nominee mail's first sentence | R3-A01's "‹Actor› submitted a ‹type› on … and named you." |
| 5 | The nominee mail's facts with neither EPA nor date: no facts lines at all; with one, that line alone (M2's rule applied to A01) | lane A | R3-A01's two facts lines |
| 6 | `‹Assessor› gets one email, “‹Sender› sent you a reminder: ‹type› from ‹subject›”, about this request: ‹item›, ‹waiting phrase›.` (the dialog quotes the new subject, the sender's name from the signed-in person's `DisplayName` claim; K9, Steps 3.31) | lane C, `ReminderWords.DialogMail` | `… gets one email, "Activities awaiting your assessment", listing this request: …` |
| 7 | "It named ‹item›, from ‹subject›, ‹waiting phrase›. The request is still ‹State›; its wait is unchanged." | lane C, `ReminderWords.Detail` (Sent) | "It lists ‹item›, from …" |
| 8 | "Expires STARs past their last day, and mails each trainee a notice at 30 days and at 7 days before, and once when it expires." (the job's description, on Scheduled jobs; flow 18's T15 form) | lane C, `EntrustmentDecisionExpiryJob.Description` | "Expires entrustment decisions past their expiry date and sends 30-day expiry reminders." |
| 9 | The Reminder emails help text (P1's recommendation, or the operator's words) | lane D, `MyDataRightsWords.RemindersHelp` | `MyDataRightsWords.cs:133–138` |
| 10 | "‹Actor› asks you: ‹type›" and "Your ‹type› moved to ‹State›", no " · ‹EPA›" | lane A, subjects of an activity with no EPA | R3-A01's and A02's subjects |
| 11 | "an ‹type›" before a vowel sound: a word by its first letter ("an ACAT"), an initialism by its letter's name ("an MRI review", "an SBA"; "a DOPS", "a UKCAT"); fix pass, pages N4, `ActivityMovedEmail.Article` | lane A, request's first sentence | "a ‹type›" |
| 12 | "Someone" for a mover with no name (`EmailWords.Unnamed`), and then no "Questions about it: ask …" line (fix pass, pages N3) | lane A | the actor's name |
| 13 | "Your move on it: ‹X›." (one move) | lane A, body and preheader | "Your moves on it: …" at one move (K19) |
| 14 | "The chair ratified your ‹period› ‹kind› on ‹day›…" | lane B, ratification with no chair name | R3-C01's "‹Chair›, the chair, ratified …" |
| 15 | "A trainee lodged an appeal on ‹day› …"; subject "Appeal lodged: a trainee’s ‹kind›" | lane B | R3-C03's named forms |
| 16 | "The appeal body resolved your appeal on ‹day›: …" | lane B, resolver with no name | R3-C04's "‹Resolver› resolved …" |
| 17 | ", with ‹A› (external) and ‹B› (external)" / "‹A›, ‹B› and ‹C›" | lane B, more than one other member | R3-C03's one member |
| 18 | "…, and it issued 1 STAR:"; subject "… ratified: 1 STAR issued"; preheader "‹outcome›. ‹code› at ‹level›." | lane B, one STAR | R3-C01's plural forms |
| 19 | "…, and it issued no STAR."; preheader "Entrustment decisions only. You can lodge an appeal on its page." | lane B, unreachable (E4) | R3-C07's STAR shape |
| 20 | "The appeal body’s decision replaces the committee’s" (curly) | lane B | `CommitteeDecisionWording.Replaces`' straight fallback, kept for the page |
| 21 | "Waiting less than a day. It is in your Activity inbox."; "The oldest has waited less than a day."; "It has waited less than a day for you." | lane C, preheaders under a day | nothing drawn |
| 22 | "has waited some time" | lane C, a nudge setting below one day | "more than 0 days" |
| 23 | "Your STAR for ‹code›" with no "at level ‹n›", and no "Level:" line | lane C, S03–S05, and lane D, S02 | the board's two-line facts |
| 24 | "A coordinator asks for your feedback on ‹trainee› by ‹day›." / "A coordinator asked for your feedback …" / "A coordinator asks for your …" | lane D, K15 fallback (M01 preheader, M04 first sentence, M01's body) | "Pieter Smit asks …" |
| 25 | "It was revoked on ‹day›. It is no longer in force." / "One of your STARs was revoked on ‹day›. It is no longer in force." | lane D, S02 with no reviser | "‹Reviser› revoked it / one of your STARs on …" |
| 26 | "Your ‹Objection or Erasure› request was approved" / "Approved on ‹day›. Read the answer on My data rights." | lane D, a type with nothing to download | none (reached only by a caller passing it) |
| 27 | "The link works for ‹n› minutes, once." / "It works once, for ‹n› minutes." | lane D, P01 with other than 60 | the 60 of the board |
| 28 | The curly "learners’", "programme’s" | lane D, M01–M04 anonymity sentence and D01/D02 | the straight ones |
| 29 | " Sends failed ‹n›." and " Trainees skipped ‹n›." at the end of four run lines and the expiry line (log text, shown on Scheduled jobs' run detail) | lane C | the old run lines |
| 30 | "The appeal lodged on committee review ‹id› was not mailed: nobody on its appeal body may sit at it now." (Information log line) | lane B | none |
| 31 | "‹Job›: the ‹mail› to user ‹id› could not be sent." (Error log line, id only, never an address); since the fix pass (code N5) the digest's line also covers a failed read of that coordinator's principal or digest | lane C | none |
| 32 | "Only a registrar in training can lodge an appeal." (muted, `#appeal-trainees-only`, `AppealWords.OnlyInTraining`) | fix pass, B2: a Ratified review read by a former trainee, in the lodge block's place | the lodge block (What happens next, the reason, Lodge appeal) |
| 33 | "… a STAR revoked, about to expire or expired, …" | fix pass, pages N2: `MyDataRightsWords.RemindersHelp` (row 9) | "a STAR revoked or about to expire" |
| 34 | No greeting line where there is no name (`EmailWords.Greeting`: "Dear ‹name›," and "Hi ‹first›," only with a name) | fix pass, pages N6: graduation, both nudges, the reminder, the digest | "Dear ," / "Hi ," |
| 35 | "Someone sent you a reminder: ‹type› from ‹subject›" (`ReminderSenderName.Unnamed`), with no "Questions about it: ask …" line; and row 6's ‹Sender› is the page query's `WaitingForAssessorsDto.SenderName`, read by the same rule, and its ‹item› the mail's (`AssessorPendingNudgeEmail.ItemName`) | fix pass, code S3 and pages S2: the reminder's mail and dialog, and row 7's ‹item› | "‹user id› sent you a reminder: …"; row 6's claim-read sender and the page's display name ("· no EPA yet · no date") |
| 36 | "…expires within 30 days. Wombat sends this notice at 30 days and at 7 days before." and the digest's "30 days", each read from its constant (`ExpiryNotices`, `FilingMoments.WindowDays`) | fix pass, code N4 | the same words as literals |
