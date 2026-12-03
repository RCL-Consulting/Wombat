# F21 The builder's editors: conditions, the workflow, the credit rules, a copy, Move to section and Repeat N times

**Who and why:** flow 17 (T398) rebuilt the activity-type builder and left its later features as "later, not built"
(T019-b to -g). The operator retired those six tasks on 2026-12-02 for this one flow (T420), on the adopted plan
`execution/knowledge/T019-builder-plan.md` and its audit `T019-builder-audit-2026-12.md`. Today an author can build a
form by its outline, but **cannot write a condition at all** (the builder has no show_if editor), **types the workflow
and the credit rules as JSON**, **moves a field to another section only by deleting it and adding it again**, writes
three PDSA cycles by hand as `qi_project` does, and **always starts a new type blank**. InstitutionalAdmin Prof Nolwazi
Mbatha (Kgosi Kgari Teaching Hospital, KGK) builds KGK Teaching Session Log in Act 1 (1.26–1.30) and reads the College's
instruments (1.24–1.25, 1.31); CollegeAdmin Dr Anton Kruger (CPSA) reads the list, opens the system-managed MSF type for
its words alone (T407) and drafts CPSA Case Presentation Log (6.14a); the appendix opens the builder at 390 px (A.7.9)
and checks Publish's contrast (A.7.14). A registrar meets the result on the filing page (flow 03): Dr Pieter du Plessis
logs a KGK teaching session (3.18).

This flow designs **four features and two affordances inside the builder flow 17 built**; it does not redesign the
builder's frame. The features (the plan's § 3.2): **A** a conditions editor on sections and fields, with **Move to
section…**; **B** a credit editor; **C** a workflow editor of forms and tables, with an optional diagram derived from
the workflow and never stored; **D** New from an existing type, with **Repeat this section N times**. Every one of them
is NEW to Wombat.

**What has changed since flow 17** (its brief is of 2026-11-09; its build `84bcffeb`, 2026-11-11):
- **T407** (`d1285c82`, 2026-12-02): a system-managed type (`msf_cpsa`, `learner_feedback_cpsa`) is no longer read-only to
  whoever its scope admits: its **words** can be edited (section titles, field labels, help text, option labels) under
  the notice "Written by the MSF release. Only its words can be changed here: …", every key, type, order and rule held
  by `SystemManagedWording` (`D/SystemManagedWording.cs`) and pinned by `ActivityTypeWordingTests`. Details, Workflow
  and Credit stay a reader's (DESIGN.md § Builder layout, "And its words"). Step 6.14a's Expect says so; its capture
  `6.14a-2` predates it.
- **T418** (`acaf2d6a`, 2026-12-02): "Who fills in this section" and "Who fills in this field", a free-text actor-grammar
  input (`ATE.razor:850–870`, `EditableByInput`) with the grammar as help, a read in words (`BuilderModels.cs`
  `EditableByWords`, over `ActorRuleWords`) and its refusals (`EditableByProblem`). It is a text input, not pickers. **A
  workflow state's `editable_by` still has no editor** (DESIGN.md: "A workflow state's editable_by stays in the Workflow
  JSON: the builder has no state editor"). Step 1.27's Expect says so; its captures predate it.
- **T416** (the same commit): an activity reads its **pinned** version's form and workflow, not the type's live one.
  **T417**: form values are stored in their field's type (a Number as a number), by `FormDataTypes.Normalize`, which walks
  the top-level keys only.
- **T421, F1** (in progress, its own worktree; lands before this flow's build): **one show_if evaluator** in Domain
  with one canonical operator set (recommended: `equals`, `not_equals`, `is_set`, `is_not_set`, `greater_than`,
  `less_than`), refused at parse when unknown. Today the server (`I/SchemaValidator.cs:242–262`) and the form
  (`ActivityForm.razor:1122–1142`) know different operators and both treat an unknown one as "visible"; only `equals`
  and `not_equals` agree. The conditions editor offers exactly F1's set.
- **The design system lags the code.** It was last re-synced at flow 20 (**version 62**). The two queue drains since
  (T401's Status sections on the College records, T390's pager, T418's "Who fills in" input, T407's wording-only builder
  mode, T385's whole dates) changed the code after it, and the builder's own records in the design system
  (`ActivityTypeBuilder`, `ActivityTypeOutline`) **predate T407 and T418**. Where a board and the code disagree on those,
  the code (and DESIGN.md § Builder layout) is right.

Code is cited at `1fb7707b` (no source change since the audit's `33b92bc6`). `W/` is
`src/Wombat.Web/Components/Pages/Admin/ActivityTypes/`; `ATE` is `W/ActivityTypeEdit.razor` (1,068 lines) with its
`.razor.cs` (1,522); `D/` is `src/Wombat.Domain/Activities/`; `A/` is `src/Wombat.Application/Features/Activities/`;
`I/` is `src/Wombat.Infrastructure/Activities/`. Paths to captures are under `design/baseline/` (gitignored).

| | |
|---|---|
| Decision | **Restructure, with UX in scope** (W-008; BRIEF.md § 4), inside flow 17's builder: its header, result region, version strip, tabs pattern (Details, Form, Workflow, Credit, Publish), outline with editors in place, and the read in words are a given. Marked **W** in BRIEF § 8: how a condition, a state, a move and a credit directive are edited, where the JSON goes, and how a copy starts are structural. |
| Frequency and stakes | **Rare and high.** A type is built once and republished seldom; every form a registrar files and every move an assessor makes is drawn from it. A wrong condition hides a required field on the page and leaves it required on the server, or the reverse (T421's defect); a wrong "who" on a move lets the wrong person complete an assessment; a wrong credit directive credits the wrong curriculum item. Activities already filed stay on their version (T416), so a fault reaches every activity filed after the publish. |
| Mode | **Wireframe first** (BRIEF § 2.3 step 4; § 2.4). Round 1 draws 2–3 STRUCTURES as wireframes for the four features and two affordances (§ 1's SCREENS 1–6), each with its reasoning and step counts. Then the pick; then **fidelity with every state**; one review round from the boards' text; the operator's decisions; one correction round (its own canvas if over about 200 boards, § 11 flow 16). Seed JSON is supplied (§ 4: nine seed files). |
| Viewports | Desktop 1280×800 and phone 390×844; the build is also checked at 768, and every new table and the Form tab's two columns swept from 900 to 1100 px against their container (§ 11, flows 06, 15) and from 390 to 1440 (flow 16's rule) |
| Variations | 2–3 structures (wireframes); the chosen one at fidelity after the pick |
| People | **Authors:** InstitutionalAdmin Prof Nolwazi Mbatha (Kgosi Kgari Teaching Hospital, KGK), who writes KGK's types and reads the College's and the Demo College's; CollegeAdmin Dr Anton Kruger (College of Paediatricians of South Africa, CPSA), who writes the College's Speciality and Sub-speciality types and the two system-managed types' words; Administrator `devadmin` ("Demo Administrator"), who writes every type and the Global ones alone. **Seen through the result** (flow 03's page): Dr Pieter du Plessis (Trainee), who logs a KGK teaching session (3.18). `D` is the replay day: 2026-11-29 in the T403 replay, whose Actuals these steps carry. No other person appears in these steps; none is invented. |
| Runbook steps | 12, pasted verbatim in § 8: 1.24–1.31 (`act-1-setup.md`), 6.14a (`act-6-catalogue.md`), A.7.9 and A.7.14 (`appendix-cross-cutting.md`), and 3.18 (`act-3-operations.md`), the filing of the type 1.26–1.30 build. **No step files a procedure log**, so none exercises `procedure_log`'s one condition (`complication_details`, shown when Complication is not None): no CPSA instrument is a procedure log, and the Demo speciality's `procedure_log` is filed by nobody in the story (`act-3-operations.md:573`'s Note; `coverage.md:245`). **No step writes a condition, a copy or a repeat**: those steps are new (§ 7). A.7.9 walks five other flows' pages before the builder and A.7.14 checks contrast across several pages: only their builder parts are this flow's |
| Pages (`coverage.md` templates) | The same two components and three templates as flow 17: `/admin/activity-types` (`W/ActivityTypesList.razor`, 215 lines; one header action, New activity type, `:62–66`, `CatalogueLinks.NewActivityType`), `/admin/activity-types/new` and `/admin/activity-types/{ActivityTypeId:int}` (`ATE`, routes `:1–2`). Each tab is a `RenderFragment` in `ATE.razor`: `FormPanel` `:412`, `FormSettings` `:600`, `SectionEditor` `:652`, `FieldEditor` `:712`, `EditableByInput` `:850`, `WordingFieldEditor` `:885`, `WorkflowPanel` `:919`, `CreditPanel` `:938`, `JsonEditor` `:959`, `PublishPanel` `:977`. The schema model is `W/BuilderModels.cs` (580); refusals are placed by `W/BuilderRefusal.cs` (372); the words are `W/ActivityTypeEditWords.cs`, `ActivityTypeWords.cs`, `ActivityTypeReadWords.cs`; the reads `W/WorkflowReadout.razor`, `W/CreditReadout.razor`, `W/VersionsTable.razor`. **Any new route is PROPOSED** (a copy's address, § 1 Q9). |
| Menus | Unchanged since flow 17: Activity types in the Administrator's Catalogue, the institution's Curriculum and the College admin's one group; the builder lights it (`Nav/NavOwners.cs`, `CatalogueAuthors`). |
| Held | None for the code. **Two step captures predate a change:** every Act 1 builder capture is from the T403 replay (2026-11-29), before T418, so 1.27's show no "Who fills in" input (the step's Note says so); `act-6/6.14a-2-kruger-msf-cpsa-open.png` predates T407 and shows the MSF type read-only under the release's notice. The `states/activity-type*` captures are from flow 17's states pass (2026-11-10), on the builder as built, before T407 and T418. |
| Depends on | **Flow 17** (`84bcffeb`, with `c9742a18`, `277e4a78`): the tabs pattern, the outline and its editors in place (Edit becomes Done, `aria-expanded`), Up/Down natively `disabled` at the ends, Delete asking nothing, the read in words above the JSON, refusals placed at their tab and row with `RefusalSummary` and the tab's count, the version strip, Publish's reason as text. **T407** (wording-only mode), **T418** (the actor input), **T416**, **T417**. **T421 (F1)**, which lands first. Flow 03's `ActivityForm`, which the preview draws and which this flow may not redraw. Flow 12's rule: a destructive action asks first, its trigger an outline button. Flow 14's `ConfirmDialog` opening on Cancel. The design system is **version 62**, lagging the code as said above. |
| Canvas | "Wombat 21", https://claude.ai/artifact/EHjQK7VWHXYoqprGFwXj5d, with the Wombat design system installed (version `1796124042-b386`, namespace `wombat`: `ds/wombat/tokens.css`, `components/bundle.css`, fonts) and the mark copied in at `/_blob/b03bc47d27dd2148ccc3a7bd2f501717`. |

**How to run this thread** (BRIEF.md § 2.3 step 4; § 11):
1. **Stage the upload set:** `pwsh design/tools/stage_upload.ps1 -Flow 21` (it empties and writes `design/upload/` only,
   and refuses a brief not yet committed). Then copy the nine seed files of § 4 (tracked) into
   `design/upload/seeds/<folder>/` by hand (BRIEF § 3.1: the script does not stage seeds). **Open every staged image.**
   No capture listed here is an invitation, issued, resent or reset capture (so nothing goes to `crop-first/`); none was
   opened for this brief.
2. **The canvas** is "Wombat 21" (above). Publish the baseline into it under `project/ref/baseline/` and the seeds
   under `project/ref/seeds/`, keeping the staged paths, before round 1 (§ 11, flows 16 and 19). **Do not send the ask
   until the canvas lists them.** `round-1-ask.txt` carries the mark's URL already.
3. **Answer § 6's Q1, Q2, Q9 and Q10 before round 1** (they decide what the structures draw: where the JSON goes, the
   diagram, what a copy is, and what Repeat writes). **Answered 2026-12-02, each as recommended
   (Repeat's maximum N is 10); the ask carries the answers.** Then **send § 1 and § 8 as ONE message**
   (`design/flows/21-builder-editors/round-1-ask.txt`). Read `project/canvas.json`'s version before and after: a send
   can draw nothing.
4. **Pick a structure** and say why in a sentence. Then fidelity with every state. **Picked 2026-12-02: the hybrid
   on A's frame, with B's copy dialog and kept-as-written rule and C's "Fill with" chips (§ 6, "Round 1 decided").**
5. **Review the fidelity round from the boards' text** (`Artifact read`): one reviewer on the code and the ask (what
   each editor can write in today's grammar; what is DATA or a rule change; the T133 trap), one on the cast and the
   runbook, one on the design system. Trace every drawn state to the step or command that produces it (§ 11, flow 18).
   Put the decisions to the operator, then ask for one correction round.
6. **Record every round** in `design/flows/21-builder-editors/` before moving on.

---

## 1. The ask (paste this first, with § 8 in the same message)

```text
FLOW 21 — The builder's editors: a condition on a section or field, the workflow and the credit rules edited as forms,
  a new type copied from an existing one, a field moved to another section, a section repeated N times

This is flow 21 of a RESTRUCTURE with UX in scope (design/BRIEF.md § 4). Flows 01–20 designed and built every page,
  mail and PDF. Flow 17 designed and built the activity-type builder this flow works in: its header and owner line, one
  result region, the version strip, five tabs (Details, Form, Workflow, Credit, Publish) as a real tabs pattern, the
  Form tab's outline of sections and fields with each editor opened in place under its row, the live preview beside it
  (flow 03's form renderer), the workflow and the credit rules read in words above a JSON editor, and refusals placed
  at their tab and row. Keep all of it. This flow designs what flow 17 left "later, not built".
  This round draws 2–3 STRUCTURES as WIREFRAMES for SCREENS 1–6 below, each with its reasoning and its step counts.
  I pick before fidelity.
  The runbook steps follow below in this same message. The brand mark is at the URL on the next line: use it, never a
  drawn disc.
  {{MARK_URL}}
  Every person, institution, College, type, key, label, state, move, version, count and id comes from this message,
  the seed files and the steps below; invent none. Where a value is not given, write a bracket ‹…›. Questions marked
  "Mine" are decided; draw them as decided.

THE SCREENSHOTS, THE SEED FILES AND THE STYLESHEET:
  - The files listed under ATTACHED are this canvas's own PROJECT FILES: the captures under project/ref/baseline/ (the
    same names as design/upload/baseline/), the nine seed files under project/ref/seeds/. SAY ON YOUR SPEC BOARD, FIRST,
    BEFORE DRAWING, which of them you opened (list them) and which you could not read, said plainly. If any did not
    open, draw nothing from memory in its place: write a bracket. The captures are today's pages, defects included;
    they are not the target.
  - Two captures are older than the code: the Act 1 builder captures (2026-11-29) predate T418, so the field and
    section editors show no "Who fills in" input, which they now have; 6.14a-2 predates T407, so it shows the MSF type
    read-only, where it now opens for its words alone. The words in this message and in the steps are right.
  - The seed files are three real types, each schema.json (the form), workflow.json (states and moves) and credit.json
    (credit directives): mini_cex_cpsa (Mini-CEX (Paediatrics): 3 sections, 10 fields, 5 states, 4 moves, 1 credit
    directive), procedure_log (the Demo College's Procedure Log: 1 section, 9 fields, the only seeded condition,
    1 state, no move, credits nothing) and qi_project (the Demo College's QI Project: 5 sections, 18 fields, three PDSA
    cycles written out by hand, 3 states, 2 moves, credits nothing). Draw from them, not from invented JSON.
  - Write the round's shared stylesheet as a PROJECT FILE, project/f21r1.css (a file of the project, NOT an asset).
    Every board links ds/wombat/tokens.css, ds/wombat/components/bundle.css, then f21r1.css, in that order, and no
    /_blob/ stylesheet; a board's <style> holds body{margin:0} at most. Each NEW rule in f21r1.css names its row on the
    Spec's class table.
  - The design system installed here is version 62. The code has moved past it in five places (T401's Status
    sections, T390's pager, T418's "Who fills in" input, T407's wording-only builder mode, T385's whole dates), and its
    ActivityTypeBuilder and ActivityTypeOutline records predate T407 and T418. Where they disagree, this message wins.

GOAL:
  An author (Prof Mbatha for KGK; Dr Kruger for the College; devadmin for anything) must be able to:
    - make a section or a field show only when another field holds a value: one condition, or several joined by "all
      of" or "any of", read back in words, and see the preview obey it;
    - move a field to another section in one action, from the keyboard, without retyping it;
    - write a section once and have Wombat repeat it N times (PDSA cycle 1, 2, 3), each copy an ordinary section with
      its own numbered keys;
    - edit the workflow as states and moves, in forms and tables, never typing JSON: each state's label, which one a
      new activity starts in, which are final, who may write the form in it; each move's label, from, to, who makes it,
      whether it needs a note, which fields it needs, and how much of the form it checks; read the whole back in words;
    - edit the credit rules as a short form: whether the type credits anything; for each directive, the amount, the EPA
      field it matches through, and the field whose rating is judged against the curriculum item's level;
    - start a new type from an existing one she may read, its published version copied into a new draft in a scope she
      may write, and be asked, not surprised, about what is not copied;
    - be told each refusal at the condition, move, state or directive that caused it, with nothing typed lost.
  What is wrong today (the attached captures and the code show each):
  - There is no condition editor at all. A condition exists only in seed JSON (procedure_log's), and survives a builder
    save only because the builder's model carries it as three strings it never shows (BuilderModels.cs:55–57,
    75–77). Two evaluators disagree on the operators (T421 fixes that first).
  - Moving a field to another section is Delete and Add field: its key, label, type, options and rule retyped. Up and
    Down move it only within its section.
  - qi_project's three PDSA cycles are three sections of four fields each, written by hand (pdsa_1_plan … pdsa_3_act);
    the builder offers no way to repeat one.
  - The workflow and the credit rules are typed as JSON in a monospace box under their read in words (1.28-1, 1.28-2,
    1.29-1). Step 1.28 replaces the whole workflow by pasting JSON; a `field:` slip is refused at its move only after
    Save draft.
  - A workflow state's "who may write the form" has no input at all: it is JSON or nothing (DESIGN.md).
  - Nothing cross-checks a reference: a move's "fields required", a condition's field, the credit's rating field or
    item field may name a field that no longer exists, and is silently ignored.
  - New activity type always starts from the same default draft: one section, Details, with a required Title; a
    workflow from Draft to Submitted; no credit (1.26-1).

AUDIENCE:
  - InstitutionalAdmin: Prof Nolwazi Mbatha, Kgosi Kgari Teaching Hospital (KGK). At ease with forms, not with JSON or
    the actor grammar; builds a type once and republishes it seldom; high stakes.
  - CollegeAdmin: Dr Anton Kruger, College of Paediatricians of South Africa (CPSA). Writes the College's instruments;
    may change only the words of the two system-managed types.
  - Administrator: devadmin ("Demo Administrator"). Writes every type; a Global type is the Administrator's alone.
  - Seen through the result: Dr Pieter du Plessis (Trainee), filing a KGK teaching log on flow 03's page (3.18).
  - Desktop 1280×800 and phone 390×844.

THE RULES THE EDITORS WRITE (real grammar; the data to draw with; the editors may not widen it):
  - The form (one level deep). Sections (key, title, a condition, who fills it in, fields); fields (key, label, type,
    help text, required, options, catalogue, entrustment scale, "Names a" role, a condition, who fills it in). Field
    keys are unique across the WHOLE form, not per section, and the stored data is one flat object keyed by field key.
    The 13 field types: Text, Long text, Number, Date, Choice, Multi-choice, Scale, User, EPA, Likert, Procedure
    reference, File, Signature.
  - A condition ("show_if"): today one field, one operator, one value, on a section or a field. The operators, after
    T421: equals, not equals, is set, is not set, greater than, less than (the last two on numbers). NEW in this flow:
    a group, "all of" or "any of" several conditions; the editor writes one level of groups, the grammar holds up to
    three. A hidden field is not checked and not required; a value already typed into it is kept. A condition may name
    any field of the form, before or after it: order does not matter. procedure_log's: Complication details (a Long
    text) is shown when Complication is not None ("not equals" "none"; Complication is a Choice of None, Minor, Major).
  - The workflow. A version, the state a new activity starts in, the states (key, label, final or not, who may write
    the form in it), and the moves (key, from one state or several, to, who, a note required or not, fields required,
    and how much of the form it checks: the whole form (all, the default), the mover's own fields (owned), or formats
    only (draft)). Every state a move names must be declared, and every state must be reachable from the first; the
    save refuses otherwise. A move's label on the activity page is made from its key ("return_to_a" reads "Return to
    a").
  - Who (the actor grammar; T418's input writes it for a section and a field): subject (the registrar), creator
    (whoever filed it), role:<Role> (anyone holding it), scope:<global|institution|speciality|subspeciality>,
    field:<a User field> (the person that field names), joined by | (either) and + (both). Read in words: "The
    registrar, or whoever filed it", "The person Assessor names", "A Speciality admin of the activity's speciality" (and
    "Wombat cannot put this rule in words; it is saved as written." where it cannot). A `field:` rule must name a User
    field: "Transition 'cancel' actor names 'field:topic', but 'topic' is not a User field; a field: rule must name a
    User field." Blank means the usual: "The registrar, or whoever filed it (the usual)." for a section, "Whoever fills
    in its section (the usual)." for a field.
  - The credit rules. counts_for: a list of directives; an empty list credits nothing ("Credits nothing." / "An activity
    of this type counts towards no curriculum item, and its encounter date may not be after today."). A directive:
    an amount (a whole number), a match (through the EPA field, or a curriculum-item field, or one literal curriculum
    item), and a level: the field holding the rating (a Scale field), or a fixed rating, or none. The level is NOT the
    author's threshold: Wombat compares the rating with the curriculum item's own required level for the registrar's
    stage. A directive's EPA field must be the form's own "EPA field" setting. Read in words: "Counts 1 towards the
    curriculum item for the EPA in EPA, at the level Supervision required for this encounter records." No "for each",
    no tags, no proportional amount: the engine has none, and this flow does not add them.
  - Versions. Save draft keeps a draft beside the published version; Publish makes version n+1; activities already
    filed stay on the version they were filed under. Nothing here changes that.
  - Who writes what (T300, D52, T407): an Administrator every type, a Global one alone; an institution's admin her
    institution's; a College's admin his College's Speciality and Sub-speciality types. Everyone else reads a published,
    active type and is offered View: the read in words, no JSON, no editor. A system-managed type (msf_cpsa,
    learner_feedback_cpsa) offers only its words, to whoever its scope admits: section titles, field labels, help text,
    option labels; never a condition, a move, a repeat or a credit change.
  - A builder save keeps only what its model carries: a property the model does not carry is erased by the first save.
    So every property an editor cannot show must still be kept, and shown as such (Q12).

CONTENT (real values; the T403 replay's, D = 2026-11-29; ids change on every replay: draw them as given):
  - KGK Teaching Session Log (kgk_teaching_log, id 23), as 1.27–1.29 leave it: one section, Teaching session (session),
    with Topic (topic, Text, required), EPA (epa_id, EPA, required), Date delivered (delivered_on, Date, required),
    Audience (audience, Choice, required: Interns, Medical students, Nursing staff, Registrars), Learning objectives
    (objectives, Long text, required), Supervising consultant (supervisor_user_id, User, Names an Assessor, optional);
    form settings Encounter date "Date delivered (delivered_on)", no entrustment rating, EPA "EPA (epa_id)"; no "who
    fills in" set. States Draft (where a new one starts), Logged (final), Cancelled; moves Log (log, Draft to Logged,
    subject|creator, the whole form) and Cancel (cancel, Draft to Cancelled, subject|creator, formats only); credits
    nothing. Published as version 1 at 1.30.
  - Mini-CEX (Paediatrics) (mini_cex_cpsa, id 11), CPSA's, read-only to Prof Mbatha: sections Request, Entrustment,
    Feedback; states Draft, Requested, Completed (final), Declined, Cancelled; moves Submit (Draft to Requested, "The
    registrar, or whoever filed it", the mover's own fields), Complete (Requested to Completed, "The person Assessor
    names", the whole form), Decline (Requested to Declined, "The person Assessor names", formats only, note required),
    Cancel (Draft or Requested to Cancelled, "The registrar, or whoever filed it", formats only); one directive: counts
    1, through EPA (epa_id), at the level Supervision required for this encounter (overall_level) records.
  - Procedure Log (procedure_log) and QI Project (qi_project): the Demo College's, View to Prof Mbatha and Dr Kruger,
    as their seed files hold them. In QI Project, PDSA cycle 1's four fields are required and cycles 2 and 3's are not.
  - Multi-Source Feedback (Paediatrics) (msf_cpsa, id 21), system-managed, written by the MSF release.
  - CPSA Case Presentation Log (cpsa_case_presentation_log, id 24), Dr Kruger's unpublished draft (6.14a).
  - A new type's default draft: one section Details (details) with a required Title text field (title); a workflow
    Draft to Submitted (submit, subject, the whole form); counts_for empty.
  - The list as Prof Mbatha reads it at 1.31: 23 rows, hers (Edit) first; the twelve CPSA instruments and the ten Demo
    types, View. As Dr Kruger reads it at 6.14a: 22 rows, then 23 with his draft.

WHAT FLOW 21 MAY CHANGE, AND WHAT IT MAY NOT:
  May not: the shell and menus (flow 01); flow 17's frame (the header, the result region, the strip, the five tabs and
    their pattern, the outline and its editors in place, Publish); the preview, which is flow 03's ActivityForm and must
    look exactly as the filing page does (place it, never redraw it); the grammars above (no new operator beyond F1's
    six, no new credit construct, no nested or repeatable data); who writes what; activities staying on their version;
    the wording-only mode's limits.
  May: the field and section editors' new parts (a condition, Move to section…, Repeat N times); the Workflow and Credit
    tabs' bodies (forms and tables in place of typing JSON; where the JSON goes, Q1; a derived diagram, Q2); the list's
    and the new page's way to start from an existing type; the refusals' places and words for the new cross-checks; the
    reads in words. Mark PROPOSED any rule change (a new refusal, a new route, a new action, a new confirmation, data a
    page does not read today): those are mine. The runbook's Expects change with the words.
  Say which of these each structure changes, and why.

SCREENS, in order (draw each in every structure):
  1. Form tab — A CONDITION: KGK Teaching Session Log's Supervising consultant field opened in place, with a condition
     being added ("Show this field only when ‹field› ‹operator› ‹value›"; values from the form, e.g. Audience is
     Registrars, as a sample marked SAMPLE); the same with two conditions joined by all of, then any of; a condition on
     a section; the rule read in words in the editor and on the closed row; the preview obeying it. procedure_log's
     condition read by a reader (View): "Shown when Complication is not None" (PROPOSED words).
  2. Form tab — MOVE TO SECTION…: a field of a two-section form moved to the other section; where it lands; the focus
     after; at 390.
  3. Form tab — REPEAT THIS SECTION N TIMES: a section "PDSA cycle" of four Long-text fields (Plan, Do, Study, Act)
     repeated 3 times: what the author is asked (N; the titles and keys it will write; whether the copies after the
     first are required, Q10), and the outline after: three ordinary sections, PDSA cycle 1–3, keys pdsa_1 … pdsa_3,
     fields pdsa_1_plan … pdsa_3_act, as qi_project holds them.
  4. Workflow tab — THE WORKFLOW EDITOR: KGK Teaching Session Log's three states and two moves as tables, a state and a
     move each opened for editing in place; "who" on a move written with T418's input (subject|creator; a `field:`
     rule naming Supervising consultant; a role and scope, as qi_project's Review move: role:SpecialityAdmin
     +scope:speciality); a state's "who may write the form in it" (NEW input, the same component); fields required
     picked by label; checks as three choices; adding a state and a move; deleting a state a move names; Mini-CEX's
     five states and four moves as the heavy case. Where the JSON goes (Q1) and the derived diagram, if any (Q2).
  5. Credit tab — THE CREDIT EDITOR: KGK's "Credits nothing."; Mini-CEX's one directive (counts 1, EPA field EPA,
     level from Supervision required for this encounter) as the form writes it, read back as its sentence; adding a
     directive to a type whose form has no EPA field setting (refused, or not offered, Q11); a directive the form cannot
     show (a literal curriculum item; a fixed rating) shown as kept (Q12).
  6. THE LIST AND A NEW TYPE — NEW FROM AN EXISTING TYPE: where the author starts it (the list's header, a type's own
     page, the new type's Details, Q9); choosing Mini-CEX (Paediatrics) as Prof Mbatha; what the new draft holds and
     what it asks (a new key, the name, the scope she may write, the instrument, Q9); the first Save draft; a
     system-managed type not offered.
  States for each, after the pick (STATES TO SHOW below).

STEPS: 1.24, 1.25, 1.26, 1.27, 1.28, 1.29, 1.30, 1.31, 6.14a, A.7.9, A.7.14 and 3.18 (12). Pasted verbatim below (Role /
  Route / Do / Expect). D is the day the story is replayed. Where an Expect quotes today's JSON editor (1.28, 1.29) or
  today's default draft (1.26), that is today's page, not a requirement: the design changes it, and the Expect with it.
  No step writes a condition, moves a field between sections, repeats a section or copies a type, and no step files a
  procedure log: those steps are new, written after the pick. A.7.9 and A.7.14 cover other flows' pages: only their
  builder parts apply. 3.18 is the registrar's side: the form a published type draws.

STATES TO SHOW:
  - A reader (Prof Mbatha on Mini-CEX (Paediatrics); anyone on a Demo type): every new part read in words, no editor,
    no JSON; a condition read on its row and in the field's View.
  - Wording-only (Dr Kruger on Multi-Source Feedback (Paediatrics), T407): no condition editor, no Move, no Repeat;
    Workflow and Credit a reader's; conditions it holds read as text.
  - Refusals placed at their row, with RefusalSummary's line naming tab and row, nothing typed lost, the tab's count
    ("Workflow 1 problem"): a condition naming a field that was deleted; a condition comparing "greater than" on a
    Choice; a move's fields required naming a deleted field; a move to a state not declared; a state no move reaches;
    a `field:` rule naming a non-User field (today's words, at the move); a credit rating field that is not a Scale
    field; a credit EPA field that is not the form's EPA field setting; Repeat writing a key that already exists.
  - Something the editor cannot express, kept and shown as such (Q12): a three-level condition group from a seed; a
    literal curriculum item in a credit directive; an unknown future property.
  - Unsaved edits (Publish says "Save draft to see what publishing changes."); "Draft saved." after an editor save;
    Publish's warnings naming a moved field or a removed state.
  - The copy: the chooser empty (nothing published to copy), the copy's first save, a copy whose name or key collides.
  - Loading, a load error and Unavailable are flow 17's: reuse them.
  - 390 px for every screen, nothing sideways, every control 44 px; the tables of states and moves stacked.
  - Data volumes: none (a new type's default draft: 1 state pair, 1 move, no credit); typical (KGK: 3 states, 2 moves,
    no credit; one condition); heavy (Mini-CEX: 5 states, 4 moves, 1 directive; a 12-state, 20-move workflow; a field
    with four conditions; a form of 6 sections and 40 fields where the condition's field picker is long).

REQUIREMENTS FROM KNOWN DEFECTS (each is testable):
  - T421 (F1, lands first): the condition editor offers exactly the canonical operators; the preview and the server
    agree on visible and hidden for every one.
  - F2 (this flow's § 0, NEW refusals, PROPOSED words): a save refuses a condition, a move's fields required, a credit
    rating field or item field that names no field, or a field of the wrong type, placed at its tab and row.
  - The T133 trap: every property an editor writes survives a builder save and a reload, and every property it cannot
    write is kept verbatim and said so; nothing is dropped silently.
  - T418's input is the one way to write "who": the same component, its read and its refusals, for a move and for a
    state.
  - T407: wording-only mode offers none of the new editors.
  - T324: fields, roles, states and types by label everywhere a picker or a read shows them; a key only as a monospace
    detail.
  - T352 item 4 (open): a move's label is made from its key today; if the editor shows a label input, it is PROPOSED
    (the grammar has no label for a move).
  - Accessibility: every row action named for its row ("Edit move Log", "Delete state Cancelled", "Remove condition 2
    of Supervising consultant"); focus after every add, delete, move and repeat; a refusal tied to its input; targets
    44 px at 390; no drag, no per-keystroke behaviour.

QUESTIONS THE DESIGN MUST ANSWER (mine were decided on 2026-12-02, each as recommended):
  1. (Mine, DECIDED: behind an "Edit as JSON" disclosure, closed by default) The JSON on Workflow and Credit: the forms and tables become the writer's editor and the
     JSON moves behind an "Edit as JSON" disclosure (one source at a time: an edit in either is the draft), or the JSON
     stays beside the forms? Recommendation: behind the disclosure, closed by default; a reader still gets no JSON.
  2. (Mine, DECIDED: one structure only, read-only, under the tables) A derived diagram of the workflow (drawn by Wombat from the states and moves, never stored,
     no layout to save, no dragging): none, read-only under the tables, or a reader's too? Recommendation: draw it in
     one structure only, read-only under the tables, so I can judge it against the tables; flow 17 chose words.
  3. Where a condition sits in the field and section editors, and how it reads when closed (on the row, in words).
  4. How "all of" and "any of" read in words, and how one level of groups in the editor shows a two- or three-level
     group from the grammar (Q12).
  5. The value input per field type: a Choice's options as a picker (stored value, shown label); a Number for greater
     and less than; is set and is not set with no value; which operators each type offers.
  6. Move to section…: in the field's editor (a section picker) or as a row action; where the field lands (the end of
     the chosen section?); where the focus goes; what a condition or form setting naming it does (nothing: keys are
     global).
  7. A move's "who" with T418's input: the text input as it is, or the input with a few common rules offered as choices
     that fill it ("The registrar, or whoever filed it", "The person ‹User field› names")? Draw the input as built and,
     if you add choices, mark them NEW.
  8. The workflow editor's shape: tables with editors in place (as the outline), or a list beside an editor panel, or
     another; how a move's "from several states" is chosen; how the start state and final states are marked; what a
     state's delete does when a move names it (refused at save, placed).
  9. (Mine, DECIDED: as written) New from an existing type: offered on the list's header beside New activity type, and as
     "Copy to a new type" on a type's own page; copies the PUBLISHED version only (form, workflow, credit) into a new
     draft at a PROPOSED address (/admin/activity-types/new?from=‹id›), not saved until Save draft; the key blank, the
     name "‹source name› (copy)" (PROPOSED), the scope the caller's first writable one; "This tool is" (the instrument)
     NOT copied but asked, required, with the source's named in its help; a system-managed type not offered and never
     copied as one; only types the caller may read. Recommendation: as written.
  10. (Mine, DECIDED: as written, N from 2 to 10) Repeat this section N times: a one-shot action in the section's editor that writes N
     ordinary sections (title "‹title› 1…N", keys "‹key›_1…N", field keys "‹key›_‹n›_‹field›"), the first keeping
     Required and the rest optional, as qi_project holds them; afterwards each copy is independent (nothing remembers
     they were repeated; editing one changes none of the others); N from 2 to 10; a key collision refused before
     anything is written; conditions inside the section that name its own fields renumbered per copy.
     Decided: as written, at most 10.
  11. The credit editor: one directive a row or card; the EPA field fixed to the form's EPA field setting (not a
     choice), and a directive not offered until that setting is set; the rating field picks Scale fields only, or
     "no level"; the amount a whole number from 1.
  12. "Set in JSON": how a construct the editors cannot express reads (a three-level condition group, a literal
     curriculum item, a fixed rating, a property Wombat may add later): kept as written, its words where Wombat has
     them, and editable only in the JSON view. The Form tab has no JSON view at all today: what does a writer do with a
     condition the editor cannot show?
  13. The refusals' words and places for F2's cross-checks, in RefusalSummary's form ("Form, field ‹label›: …",
     "Workflow, move ‹label›: …", "Credit, directive ‹n›: …").

ASK:
  - Round 1: 2–3 STRUCTURES as wireframes, each covering SCREENS 1–6 in order, at 1280 and at 390, each with its
    reasoning and its step counts (presses + fields typed) for: adding one condition; adding a second joined by any of;
    moving a field to another section; repeating a section 3 times; writing KGK's workflow (Step 1.28's) through the
    editor; adding Mini-CEX's credit directive; copying Mini-CEX (Paediatrics) to a new KGK type and saving it. With
    them, two boards of their own: a Spec board (FIRST, which files you opened and which you could not; then every
    component each structure uses, NEW marked; the DESIGN.md rules each changes; everything PROPOSED; the data a page
    would need that it does not read today, marked DATA) and a Steps board (each structure's counts, and which of the
    12 Expects it changes). Stop and wait for my pick.
  - After the pick: the chosen structure at full fidelity with every state above, at 1280 and 390, every
    confirmation, and where the focus lands after each action, with a Spec board (every NEW and changed component,
    its classes, the DESIGN.md text each changes, the tokens, the DATA, every message by kind with its words) and a
    Steps board.
  - Name every design-system component you use, and mark anything else NEW. Say which DESIGN.md rule a structure
    changes (§ Builder layout: the outline, Who fills it in, Workflow and Credit, the wording-only mode; § Form
    system's refusals; § Table system's stacking; § Button system).
  - The live preview is flow 03's ActivityForm: place it, never redraw it.
  - Flag edge cases: a condition naming the field it sits on; a condition naming a field in a section that is itself
    hidden; two conditions that can never both hold; a section repeated whose fields are a form setting (the encounter
    date, the rating, the EPA field: single keys, so a copy cannot be one); a move from a final state; a workflow with
    one state and no move (procedure_log's); a copy of a type whose credit names a literal curriculum item of another
    curriculum; a copy made by the College of an institution's type (it cannot read one); Move to section on a
    one-section form.
  - Run an accessibility review against WCAG 2.1 AA: one h1, headings in order, every table captioned, every row action
    named, focus after every action, refusals tied to their inputs (aria-describedby), targets ≥ 24 px (44 at 390).
  - Ask me before assuming anything the steps leave open.

CONSTRAINTS:
WOMBAT CONSTRAINTS (from design/BRIEF.md § 5; restated after the flow 01 pilot, 2026-09-27)
Stack: Blazor Server (.NET 10), Razor components. Signed-in pages are interactive: every click is a server round trip
  over SignalR, so prefer explicit actions and flag any per-keystroke behaviour (typeahead, drag, live filtering).
Static pages: sign-in, register, forgot-password, reset-password, link account, access denied and not found for a signed-out visitor,
  the error page, /msf/respond and /portfolio/verify are plain server-rendered HTML with form posts. No client-side
  behaviour beyond a small script module; no live validation; the phone menu is CSS-only.
Security policy (CSP): fonts, scripts, styles and images from this site only (images may be data: URIs). No Google
  Fonts, no CDN, no Tailwind CDN, no jQuery, no inline scripts or onclick attributes, no third-party calls or avatars.
  A new typeface must be a self-hosted woff2 with a GPLv3-compatible licence (Source Sans 3 and Fraunces, OFL, ship).
No CSS framework: no Bootstrap, Tailwind, MudBlazor or Radzen classes. Every class is defined in app.css. Name every
  colour as an existing token (the design system's tokens.json) or a NEW token with its value; prefer the spacing scale
  xs 4, sm 8, md 16, lg 24, xl 32, 2xl 48 px.
Icons: Lucide line icons only, named by their Lucide name.
The shell is designed and built (flow 01): design the page body inside it, not a new frame. The sidebar shows the
  acting role's navigation (one role at a time; access is the union of the roles held), grouped above eight links, with
  My progress and My data rights under a rule; the top bar holds the person's name and Sign out; below 641 px a phone
  bar with a CSS-only menu. A new page names its owning list (its nav item lights, its breadcrumb follows it) and its
  title "<Page> · Wombat", the same words as its h1 and its nav label, in sentence case.
Components (compose from these; mark anything else NEW): PageHeader (the page's one h1, subtitle, the trail from the
  owning list, an optional icon, header actions), DataTable (.clinic-table in .table-container, PagerControls),
  FormField / FormActions (.form-container, .form-grid, .form-actions), DashboardCard (.detail-card in .dashboard-grid,
  loading and load error), StatePanel (loading / empty / error), Skeleton, Alert (success / info / warning / danger,
  text on the tint), ActionResult, ConfirmDialog (native <dialog>), badges (five tints), Icon, TrajectoryChart
  (hand-drawn SVG, no chart library), ReferenceBlock.
  Since flow 02 also: the auth card, PasswordField with its Show toggle and PasswordRules. Since flow 03:
  RefusalSummary, DataTable's stacked rows (Stack). Since flow 05: ISO dates, the training year's wording, the ended
  record (R5). Since flow 06: the role Homes; filters applied with Show. Since flow 07: the container-query stack.
  Since flow 08: one action a row, a choice of a few kinds as radios (choice-group), a form page of its own, the
  pager's focus on the list's heading. Since flow 09: a page of its own per list row; a dialog with a field. Since flow
  10: a create page of its own reached from Home's header action. Since flow 11: the list is the page and its create
  form a page of its own; DataTable's StackWide (stacked from 900 px down); a role chosen from described radios; the
  required mark; only the chosen role's fields drawn; refusals under their field, focused. Since flow 12: a detail
  page in one column of <h2> sections with no details-grid (the user page); a form in a note panel opened in place
  (Add a role…); a destructive action confirmed, its trigger an outline button. Since flow 13: a record card naming
  an end and linking the record (FormerTraineeRecordCard); a page's header action named for the person; an Alert with
  its first sentence bold over a details list (Verify's answer); an end section of its own apart from Save. Since
  flow 14: a ConfirmDialog in action mode opens with the focus on Cancel; a page's own Unavailable state for a record
  that does not exist or is not the caller's; a textarea's character counter; the refusal first in aria-describedby.
  Since flow 15: the owner mark in words under a title (.muted .text-sm); "Set by the College." where a row offers no
  change; a one-shot result token that survives a page change and leaves the address; a list stacked to 1024 px when
  its columns need it; an item's page of its own with its record view; "Open" / "Held back".
  Since flow 16: a College's tree on one page, an <h2> per speciality over its table; no Back link beside the trail;
  Deactivate… asking first, naming its target and saying only what it does; Remove on an unsaved rung an outline
  button that asks nothing; Unavailable for a list or record typed with another's id; a list stacked to 1150 px with
  one-word columns kept whole (.col-fit--wide).
  Since flow 17: a real tabs pattern (role "tab", aria-selected, arrow keys); a search applied with Show and Clear, its
  count line ("12 of 22 … match …") taking the focus; the caller's own rows first; a version strip; an editor opened in
  place under its row; rules read in words above the JSON that stays their editor, the JSON laid out by Wombat one
  property a line; an action unavailable with aria-disabled and its reason as text beside it.
  Built since the design system's version 62, not yet in it: T418's "Who fills in" input (an actor-grammar text
  input, its grammar as help, its read in words, its refusal first in aria-describedby); T407's wording-only builder
  mode (Edit alone on each row, only the words as inputs, under its standing notice).
Already designed by flow 01, reuse them: the active nav item, the acting-role switch and its result alert, access
  denied, not found, the error page, the reconnect dialog and the in-app error bar. Designed by flow 02: session ended.
  Still to design where a flow meets them: field validation (invalid border plus a stripe, not colour alone; message
  under the field; the summary).
Content: sentence case everywhere; people by name as stored (no titles); states and types by label; times in South
  African time with the zone shown; an out-of-scope record is "not found", never "forbidden".
Accessibility: WCAG 2.1 AA; text 4.5:1, control borders and focus ring 3:1 (the sidebar's white ring included); targets
  ≥ 24 px, 44 px on a phone; focus moves to an action's result; every page works at 390 px with no sideways scroll;
  reduced motion honoured.
Viewports: 1280×800 and 390×844.
Also: each page has exactly one h1, and its headings are in order. A confirmation is flow 01's native <dialog>
  ConfirmDialog. A date is ISO (YYYY-MM-DD) on every screen. An EPA is written "PAED-001 — Title" everywhere. No drag
  and drop, no canvas, no JS library: reordering is Up and Down, and moving between sections is an action.

ATTACHED (as project files under project/ref/baseline/ and project/ref/seeds/; the captures from the T403 replay,
  2026-11-29, on the builder as flow 17 built it, before T407 and T418, unless marked): act-1/1.27-2-form-saved-preview.png,
  act-1/1.27-1-duplicate-key-refused.png, act-1/1.25-5-overall-level-field-editor.png, act-1/1.28-1-field-rule-refused.png,
  act-1/1.28-2-workflow-saved.png, act-1/1.25-3-mini-cex-workflow.png, act-1/1.29-1-credit-tab.png,
  act-1/1.25-4-mini-cex-credit.png, act-1/1.26-1-new-type-default.png, act-1/1.31-1-types-all.png,
  act-6/6.14a-1-kruger-activity-types.png, act-6/6.14a-2-kruger-msf-cpsa-open.png, act-A/A.7.9-6-builder-390.png,
  act-1/1.31-4-types-390.png, act-3/3.18-1-teaching-log-form.png (15 key); and act-1/1.25-1-mini-cex-form.png,
  act-1/1.26-3-metadata-filled.png, act-1/1.30-3-publish-tab.png, act-6/6.14a-3-new-type-scope.png,
  act-6/6.14a-5-draft-saved.png, act-A/A.7.14-6-builder-publish.png, states/activity-type-edit--section-refused.png
  and states/activity-type-edit--release-draft.png (2026-11-10). The nine seed files: seeds/mini_cex_cpsa/,
  seeds/procedure_log/, seeds/qi_project/, each schema.json, workflow.json and credit.json. No attached capture shows a
  password or a one-time link.
```

---

## 2. The journey

| Step | Page | Who does | They must be able to see (**today's faults this flow answers**) |
|---|---|---|---|
| 1.24 | `/admin/activity-types` | Prof Mbatha | the twelve CPSA instruments, each View; the two system-managed rows' release line. **One way to start a type: New activity type, blank (`W/ActivityTypesList.razor:62–66`)** |
| 1.25 | `/admin/activity-types/{ActivityTypeId:int}` | Prof Mbatha | Mini-CEX (Paediatrics) read: its workflow in words (states, Moves, as saved), its credit sentence. **A reader's whole view of a workflow and a credit rule is the read; a condition, where a type has one, is read nowhere (the field's View lists no show_if)** |
| 1.26 | `/admin/activity-types` → `/new` → `/{ActivityTypeId:int}` | Prof Mbatha | the default draft; Scope a read-out; the first save. **Every new type starts from `GetActivityTypeEditorQuery.DefaultSchemaJson`, `DefaultWorkflowJson`, `DefaultCreditRulesJson` (`A/Queries/GetActivityTypeEditor/GetActivityTypeEditorQuery.cs:41`, `:61`, `:75`; `NewTypeAsync` `:122–163`)** |
| 1.27 | same | Prof Mbatha | the form built by its outline, a duplicate key refused at both fields, Who fills in. **No condition input in the field editor (`ATE.razor:712–846`); a field moves only within its section (`MoveField`, `ATE.razor.cs:795–808`)** |
| 1.28 | same | Prof Mbatha | the workflow replaced by pasting JSON; a `field:` slip refused at its move after Save draft. **JSON only (`JsonEditor`, `ATE.razor:959–975`); no state editor; nothing checks `requires_fields` against the form** |
| 1.29 | same | Prof Mbatha | "Credits nothing." over `{"counts_for": []}`. **JSON only; nothing checks `minimum_level_field` or `curriculum_item_field` against the form** |
| 1.30 | same | Prof Mbatha | "Published version 1."; the Publish tab. Unchanged by this flow, but its warnings must name what the new editors change |
| 1.31 | `/admin/activity-types` | Prof Mbatha | 23 rows, hers first; `KGK` leaves hers |
| 6.14a | list → `/{ActivityTypeId:int}` → list → `/new` → `/{ActivityTypeId:int}` → list | Dr Kruger | the MSF type open for its words alone (T407); the College's Scope; his draft. **The wording-only mode must offer none of the new editors** |
| A.7.9 | `/admin/activity-types/{ActivityTypeId:int}` at 390 px | Prof Mbatha | five tabs in one row, the preview one press away, 44 px controls. **Every new table and editor must hold that** |
| A.7.14 | `/admin/activity-types/{ActivityTypeId:int}` | Prof Mbatha | Publish's contrast and its reason as text |
| 3.18 | `/activities/new` → `/activities/new?type=kgk_teaching_log` → `/activities/{ActivityId:int}` | Dr du Plessis | the form KGK's published type draws: one section, six fields. **Where a condition authored at 1.27 would show and hide on the filing page (a new step)** |

## 3. States to design

Each capture is under `design/baseline/`. How each is reached is in
`execution/knowledge/scenario-paediatrics/states.md` and the step's own Actual. The act captures are from the T403
replay (2026-11-29), the `states/` ones from flow 17's states pass (2026-11-10); both predate T407 and T418.

| Page | State | Capture | Who |
|---|---|---|---|
| `/admin/activity-types/{ActivityTypeId:int}` | The Form tab: outline, a field editor in place, the preview | `act-1/1.27-2-form-saved-preview.png` | Prof Mbatha |
| same | A refusal placed at two rows, the summary, the tab's count | `act-1/1.27-1-duplicate-key-refused.png` | Prof Mbatha |
| same | A refusal at a section (the section's head carries its words) | `states/activity-type-edit--section-refused.png` | Prof Mbatha |
| same | A reader's field settings (View) | `act-1/1.25-5-overall-level-field-editor.png` | Prof Mbatha |
| same | The workflow JSON and a refusal at its move | `act-1/1.28-1-field-rule-refused.png` | Prof Mbatha |
| same | The workflow saved: the read in words above the JSON | `act-1/1.28-2-workflow-saved.png` | Prof Mbatha |
| same | A reader's workflow and credit, in words | `act-1/1.25-3-mini-cex-workflow.png`, `act-1/1.25-4-mini-cex-credit.png` | Prof Mbatha |
| same | Credits nothing | `act-1/1.29-1-credit-tab.png` | Prof Mbatha |
| `/admin/activity-types/new` | The default draft; Details filled | `act-1/1.26-1-new-type-default.png`, `act-1/1.26-3-metadata-filled.png` | Prof Mbatha |
| same | The College's Scope; the first save | `act-6/6.14a-3-new-type-scope.png`, `act-6/6.14a-5-draft-saved.png` | Dr Kruger |
| `/admin/activity-types` | The list, 23 rows; at 390 | `act-1/1.31-1-types-all.png`, `act-1/1.31-4-types-390.png` | Prof Mbatha |
| same | The College's list | `act-6/6.14a-1-kruger-activity-types.png` | Dr Kruger |
| `/admin/activity-types/{ActivityTypeId:int}` | A system-managed type (**before T407: read-only**); one holding a draft from before T334 | `act-6/6.14a-2-kruger-msf-cpsa-open.png`, `states/activity-type-edit--release-draft.png` | Dr Kruger |
| same | The builder at 390; the Publish tab; Publish not pressed | `act-A/A.7.9-6-builder-390.png`, `act-1/1.30-3-publish-tab.png`, `act-A/A.7.14-6-builder-publish.png` | Prof Mbatha |
| `/activities/new?type=kgk_teaching_log` | The filing form the type draws | `act-3/3.18-1-teaching-log-form.png` | Dr du Plessis |

**Not captured, so drawn from the rule:** every NEW editor (none exists); the wording-only mode as T407 built it (no
capture since T407; DESIGN.md § Builder layout's text and 6.14a's Expect are the record); T418's input (likewise);
`procedure_log`'s condition read by anyone (no step opens the Demo Procedure Log); a three-level condition group (no
seed has one); a literal curriculum item in a credit directive (no seed has one; `CreditRulesParser.cs:80–120` allows
it); a workflow refused for an unreachable state (`WorkflowParser.cs:152–175`; no step plays it).

## 4. Attach

Paths are relative to `design/baseline/`. **None was opened for this brief**; open each at staging (BRIEF § 3.3).
None is an invitation, issued, resent or reset capture.

**Key captures (attach these first, with § 1):**
1. `act-1/1.27-2-form-saved-preview.png`: the Form tab, where the condition, Move and Repeat go
2. `act-1/1.27-1-duplicate-key-refused.png`: how a refusal is placed at its rows today
3. `act-1/1.25-5-overall-level-field-editor.png`: a reader's field settings
4. `act-1/1.28-1-field-rule-refused.png`: the workflow JSON and its refusal at the move
5. `act-1/1.28-2-workflow-saved.png`: the workflow's read above the JSON
6. `act-1/1.25-3-mini-cex-workflow.png`: the heavy workflow, read
7. `act-1/1.29-1-credit-tab.png`: credits nothing
8. `act-1/1.25-4-mini-cex-credit.png`: a credit sentence
9. `act-1/1.26-1-new-type-default.png`: the default draft a copy would replace
10. `act-1/1.31-1-types-all.png`: the list's header, where a copy may start
11. `act-6/6.14a-1-kruger-activity-types.png`: the College's list
12. `act-6/6.14a-2-kruger-msf-cpsa-open.png`: a system-managed type (before T407)
13. `act-A/A.7.9-6-builder-390.png`: the builder at 390
14. `act-1/1.31-4-types-390.png`: the list at 390
15. `act-3/3.18-1-teaching-log-form.png`: the filing form a type draws

**As the chat asks:** `act-1/1.25-1-mini-cex-form.png`, `act-1/1.26-3-metadata-filled.png`,
`act-1/1.30-3-publish-tab.png`, `act-6/6.14a-3-new-type-scope.png`, `act-6/6.14a-5-draft-saved.png`,
`act-A/A.7.14-6-builder-publish.png`, `states/activity-type-edit--section-refused.png`,
`states/activity-type-edit--release-draft.png`.

That is 15 key captures and 8 more: 23. With them, as text, the nine seed files (tracked) under
`src/Wombat.Infrastructure/Activities/Seeds/`: `mini_cex_cpsa/`, `procedure_log/` and `qi_project/`, each
`schema.json`, `workflow.json` and `credit.json`, copied by hand to `design/upload/seeds/` (BRIEF § 3.1).

**Do not attach:** other flows' pages walked by A.7.9 and A.7.14 (`act-A/A.7.9-1-home-390.png` to
`act-A/A.7.9-5d-deactivate-dialog-390.png`, `act-A/A.7.14-1-login.png` to `act-A/A.7.14-5-danger-button.png`,
`act-A/A.7.14-7-review-7-badges.png` to `act-A/A.7.14-9-decisions-due-badges.png`); the list's own states, which this
flow does not change (`states/activity-types-list--loading.png` and its kin); the builder's loading, load-error and
Unavailable states, which flow 17 designed (`states/activity-type-edit--loading.png`, `--load-error.png`,
`--not-found.png`, `--unavailable.png`).

## 5. Known problems this design must solve

"Observed" is seen in a capture or a replay's Actual; "code" is read in the source and not replayed; "inferred" is
neither. The audit (`execution/knowledge/T019-builder-audit-2026-12.md`) holds the full evidence.

| Task | What it means for the design | Evidence |
|---|---|---|
| **T421 (F1)** (P2, in progress) | Two evaluators, two operator sets: the server's `equals`/`eq`/`==`, `not_equals`, `exists`, `not_exists`, `truthy`, `falsy` (`I/SchemaValidator.cs:242–262`) and the form's `equals`, `not_equals`, `is_set`, `is_not_set`, `greater_than`, `less_than` (`ActivityForm.razor:1122–1142`); an unknown operator is "visible" to both; the parser accepts any operator string (`D/Schema/FormSchemaParser.cs`, `ParseOptionalVisibilityCondition`, called at `:333` and `:370`). F1 makes one evaluator and one canonical set. **The editor offers F1's set and nothing else.** `ActivityService.ActorCanHide` and `RatedEvidence.IsRequiredOnArrival` read a condition's one field (audit § 0.2): a group must give them every field it names. | code |
| **No condition editor** (T019-f; plan § 3.2 A) | The field editor offers key, label, type, help text, options or Names a, catalogue, scale, Who fills in and Required (`ATE.razor:712–846`), and nothing for show_if. The model carries a condition as three strings so a save keeps it (`BuilderModels.cs:55–57`, `:75–77`, `:537–539`, `:571–573`; written back by `BuildVisibility`, `:131`, `:148`). **A group is a new shape** (`D/Schema/VisibilityCondition.cs` is one flat record): it needs the model, `ToJson`, Parse and Serialize in one change, or the first builder save erases it (the T133 lesson, `BuilderModels.cs:19–26`). | code |
| **No cross-section move** (T019-b replaced) | Up and Down swap within a list (`MoveSection` `ATE.razor.cs:778–791`, `MoveField` `:795–808`); a field changes section only by Delete and Add. Keys are unique across the whole form (`ActorFieldRules.PublishProblems`, `:229–260`), so a move changes no key and breaks no reference. Drag is dropped (the plan § 3.3): Up/Down are the keyboard path and meet 44 px. | code |
| **No repeat** (T019-c replaced) | `qi_project` writes three PDSA cycles by hand: sections `pdsa_1..3`, fields `pdsa_N_plan/do/study/act`, cycle 1 required, 2 and 3 not (`Seeds/qi_project/schema.json`). True nested or repeatable data touches about twenty readers, erasure among them (audit § 0.3); **not built**. "Repeat N times" writes N flat sections, so nothing downstream changes. | code |
| **The workflow is typed** (T019-d; plan § 3.2 C) | Workflow and Credit are a read in words above a JSON `textarea` (`WorkflowPanel` `ATE.razor:919`, `CreditPanel` `:938`, `JsonEditor` `:959–975`); the words come from `ActivityTypeReadout.Workflow` and `.Credit` (`A/Queries/GetActivityTypeEditor/ActivityTypeReadout.cs:22`, `:70`), so a `.razor` never parses a DSL. The grammar: root `version, initial_state, states, transitions` (`D/Workflow/WorkflowParser.cs:121`); a state `key, label, terminal, editable_by` (`:196`); a move `key, from, to, actor, requires_note, requires_fields, validation` (`:229–231`). The parser refuses an undeclared state (`:136–150`) and an unreachable one (`:152–175`), at Save draft only. **No canvas** (the operator, 2026-12-02): a canvas needs pointer JS, a stored layout column and a migration. A model over the workflow (F3) is written back through `WorkflowParser.Serialize`, so `HasUnsavedEdits`' canonical compare keeps working (`ATE.razor.cs:911–960`). | code; `act-1/1.28-1…`, `1.28-2…` |
| **A state's "who may write" has no input** (T418's remainder) | T418 gave sections and fields an input; a state's `editable_by` "stays in the Workflow JSON" (DESIGN.md § Builder layout). The workflow editor gives it the same input. A move's actor is checked for `field:` names (`ActorFieldRules.PublishProblems`), but not for unknown roles and scopes, which T418 checks only on sections and fields (audit § 0.5). | code |
| **The credit rules are typed** (T019-e; plan § 3.2 B) | Seven properties: a directive's `curriculum_item_match`, `amount`, `minimum_level_field`, `minimum_level_fixed`; a match's `epa_field`, `curriculum_item_id`, `curriculum_item_field` (`D/Credit/CreditRulesParser.cs:80–120`). **The level is not a threshold:** `minimum_level_field` names the field holding the rating, compared with the curriculum item's own stage-aware level (`I/CreditApplier.cs:361–395`). A directive's `epa_field` must be the form's `evidence_epa_field` (`D/EvidenceEpa.cs:63–76`). A literal `curriculum_item_id` needs a curriculum lookup the page does not have: "set in JSON" in v1 (the plan). | code; `act-1/1.29-1…`, `1.25-4…` |
| **F2: nothing cross-checks a reference** (plan § 3.1) | `requires_fields` naming a removed field is silently ignored (`SchemaValidator` loops the form's fields); `minimum_level_field`, `curriculum_item_field` and a condition's field are checked against nothing (audit § 0.4, § 0.5). F2 adds refusals at save, placed by `BuilderRefusal` (which places by flat section key, `BuilderRefusal.cs:350–356`), with new refusal kinds and Words tests: **NEW words, PROPOSED**. | code |
| **A new type is always blank** (T019-g item 1; plan § 3.2 D) | One header action, New activity type (`W/ActivityTypesList.razor:62–66`); the editor query already opens any readable type's payloads, so a copy is one more way to fill the new draft (audit § 0.7). Not copied: `SystemManaged` (per type) and the instrument (`WbaToolKey`, which governs the EPA→tool allow-list, D20, D21): the copy asks. | code; `act-1/1.26-1…` |
| **T407's wording-only mode** (done) | `CanEditWording` with `CanWrite` false; Edit alone on each row (`WordingFieldEditor`, `ATE.razor:885`); `SystemManagedWording` compares sections and fields by position and keeps every other property (`D/SystemManagedWording.cs`, `FormProblems` `:125–170`). **Every new editor is a writer's only**; a condition on a system-managed type is read as text. | code; 6.14a's Expect |
| **T352 item 4** (open) | A move's label is derived from its key (`return_to_A` reads "Return to a"). The grammar has no move label: a label input is a DSL change (PROPOSED), or the editor shows the derived label beside the key. | code |
| **T324** (keep) | Fields, roles, states and types by label in every picker and read; a key as a monospace detail. | flow 17 |

**Dropped by the operator** (2026-12-02; refile only on a concrete ask): drag-and-drop, the template library, drawn
signatures. True nested or repeatable data is not built.

## 6. Questions for the operator

Each with a recommendation, copied into the ask. **Q1, Q2, Q9 and Q10 are answered before round 1**; the canvas answers
the rest in its structures, and the operator picks.

**Round 1 decided (the operator, 2026-12-02), on round 1's assessment (`21-builder-editors/round-1-assessment.md`):**
1. **The hybrid on A's frame**, as the assessment recommends: A's condition part in the field's and section's editor
   (Always / Only when…, a row a condition, the join as radios, the read line in the editor and on the closed row); A's
   "Section" picker for Move to section inside the field's editor; A's Repeat as a note panel in the section's editor,
   with its refusals; A's Workflow as captioned States and Moves tables with each editor in place; A's credit cards, Add
   unavailable with its reason until the form has an EPA field setting (Q11); and A's derived diagram, read-only, under
   the tables, **drawn properly** (a real diagram, not A4's pill row that repeats the start state; S5). From B: the copy
   chooser as a **dialog with a field** on the list's header (no second new route; S6), and **B's kept-as-written rule**
   on Form with "Edit this rule as JSON" and "Replace it" (Q12; S1). B's fifth row action, list and panel, and delete
   that asks are dropped; C's dialogs, Replace-only and Start from on Details are dropped.
2. **C's "Fill with" chips** under a move's "who" input: a few common rules that fill T418's input in one press; the
   input stays for anything else; marked NEW (Q7).
3. **Every one of the assessment's § 8 corrections (13) applies, and its must and should findings are fixed** (M1's
   Scope select is moot with C's page dropped, but the copy's Scope is still the read-out of the caller's one writable
   scope, per 1.26 and Q9; S1 to S12). The operators each field type offers follow T421's closed set as
   `D/Schema/ShowIf.cs` evaluates it (`equals` on a multi-choice means "the chosen values include it"; "set" means
   present, not blank and not an empty list; `greater_than` and `less_than` only on numbers).
4. **Round 2's open choices, decided (the operator, 2026-12-02, all as recommended):** T14, a save **refuses** a move
   from a final state, placed at the move (a WorkflowParser rule; the editor also offers no final state in From); T18,
   a save **refuses** a name that another type the caller can read already holds, its words naming that type by key and
   owner (fixes flow 20's CR-3); T2, Scale and Likert **do** offer "is more than" / "is less than" (stored as numbers,
   T417); T13, the credit editor says **"rule"** ("Rule 1", "Credit, rule 1:").
5. **Q14, the new steps' values** (from the scenario): **1.27b**, on KGK Teaching Session Log, Supervising consultant is
   shown only when Audience equals `Registrars` (1.27 types the options one per line, so the stored value is the
   label); **1.27c**, Prof Mbatha's draft KGK QI Project (`kgk_qi_project`), a section PDSA cycle (`pdsa`) of four
   required Long text fields Plan, Do, Study, Act repeated 3 times into qi_project's shape (`pdsa_1`…`pdsa_3`,
   `pdsa_N_plan/do/study/act`, cycle 1 required); **1.32**, Prof Mbatha copies KGK Teaching Session Log to
   `kgk_case_presentation_log`, "KGK Case Presentation Log", Not a WBA instrument; **3.18b**, the condition on the
   filing page. Move to section, a credit rule written through the editor and a College copy stay Illustrations.
Round 2's ask (`21-builder-editors/round-2-ask.txt`) states these as settled; nothing in it is SAMPLE or pending.

1. **Q1. (The operator's; before round 1) Where the JSON goes.** *Recommendation:* the forms and tables are the
   writer's editor; the JSON moves behind an "Edit as JSON" disclosure on Workflow and Credit, closed by default, one
   source at a time (an edit in either is the draft; switching re-reads the other from the canonical JSON); a reader
   gets no JSON, as today. F3's models write through the DSLs' own Serialize.
2. **Q2. (The operator's; before round 1) A derived diagram.** *Recommendation:* draw it in one structure only, read-only
   under the tables, drawn by Wombat from the states and moves (hand-drawn SVG, as TrajectoryChart), never stored, no
   layout; decide after round 1. Flow 17's Q2 chose words over a diagram.
3. **Q3. (Canvas) The condition's place** in the field and section editors, and its read on the closed row.
4. **Q4. (Canvas) All of / any of in words**, and how a deeper group from the grammar shows (Q12).
5. **Q5. (Canvas) The value input per field type**, and which operators each type offers (`greater_than` and
   `less_than` on Number; the rest on all).
6. **Q6. (Canvas) Move to section…:** in the editor or as a row action; where it lands; the focus.
7. **Q7. (Canvas) A move's "who"** with T418's input, as built, or with common rules offered as choices that fill it
   (NEW).
8. **Q8. (Canvas) The workflow editor's shape:** tables with editors in place, or a list beside a panel; "from several
   states"; the start and final marks; a state's delete.
9. **Q9. (The operator's; before round 1) What a copy is.** *Recommendation:* "New from an existing type" on the list's
   header and "Copy to a new type" on a type's own page; the **published** version only, into a new unsaved draft at
   `/admin/activity-types/new?from={id}` (PROPOSED route); key blank, name "‹source› (copy)" (PROPOSED), the caller's
   first writable scope; the instrument asked, required, never copied; a system-managed type not offered; only types
   the caller may read. Audit § 0.7 and T019-g item 1.
10. **Q10. (The operator's; before round 1) What Repeat writes.** *Recommendation:* a one-shot action writing N ordinary
    sections, "‹title› n", `‹key›_n`, `‹key›_n_‹field›`, the first copy keeping Required and the rest optional (as
    `qi_project`); nothing remembers the repeat; a collision refused before anything is written; conditions inside
    renumbered per copy; N from 2 to a maximum the canvas proposes.
11. **Q11. (Canvas, with a rule) The credit editor.** *Recommendation:* the EPA field fixed to the form's EPA field
    setting, a directive not offered until it is set (today `EvidenceEpa.EnsureCreditAgrees` refuses at save); the
    rating field a Scale field or "no level"; `minimum_level_fixed` and a literal item "set in JSON" in v1.
12. **Q12. (The operator's) "Set in JSON".** The Form tab has no JSON view (audit § 0.8: "there is no JSON view of the
    Form"). *Recommendation:* a construct the editors cannot express is kept verbatim and shown read-only on its row
    with its words, "Kept as written; change it in the JSON" on Workflow and Credit; on Form, "Kept as written: this
    builder edits one level of conditions" with Remove as the only action (PROPOSED). The alternative, a Form JSON view,
    is a larger change.
13. **Q13. (The operator's) F2's words and places**, from the canvas's proposal (PROPOSED words; Words tests).
14. **Q14. (The operator's) New runbook steps.** *Recommendation:* lane W writes, after the pick: a condition on KGK's
    log (after 1.27, its field and value chosen by the operator) and its effect at 3.18's filing; Move to section and
    Repeat on a scratch type of Prof Mbatha's; 1.28 and 1.29 rewritten as editor interactions; a copy of Mini-CEX
    (Paediatrics) into KGK (after 1.31) or by Dr Kruger (6.14a). Values from the operator, never the canvas.

## 7. Acceptance

A flow is done when BRIEF.md § 9's four checks hold. For this flow (T420's Verification):

- **Built in lanes after § 0** (F2 and F3): lane A conditions and Move to section; lane B credit; lane C workflow; lane
  D copy and Repeat (the plan § 4). Lanes A and C, which touch a DSL, get two Sonnet reviews; the integration suite runs
  once on master after the merge. `SeedRoundTripTests` gains the condition group; `procedure_log` stays the regression
  anchor; `ActivityTypeWordingTests` holds every new editor off the wording-only mode; `BuilderPreviewParityTests`
  holds preview = filing form.
- **Replay** 1.24–1.31, 6.14a, A.7.9, A.7.14 and 3.18 with the new steps (§ 6 Q14); rewrite 1.26 (a copy offered beside
  New activity type), 1.27 (the editor's new parts; the Actual since T418), 1.28 and 1.29 (editor interactions in place
  of pasted JSON), 6.14a (the wording-only mode offers none of it), A.7.9 (the new tables at 390); refresh `states.md`'s
  `activity-type-edit--*` and `activity-types-list--*` captures, keeping their names; `check_baseline_paths.py` at
  missing 0.
- **Checks the design adds:** a condition authored in the builder hides and shows the same field in the preview, on the
  filing page and on the server; every property survives a save and a reload; nothing a model cannot express is
  dropped; a moved field keeps its key and its conditions; Repeat writes exactly `qi_project`'s shape; a copy carries
  no `SystemManaged` and no instrument unless chosen; 390 and 768 with nothing sideways, every control 44 px at 390.
- **Design system re-synced** from the code (and caught up on T401, T390, T418, T407, T385); CUSTOMIZATION.md § Builder
  scope rewritten from the plan; DESIGN.md § Builder layout amended with its banner; BRIEF § 11 lessons.

## 8. The runbook steps, verbatim (sent with § 1, in the same message)

These are pasted from `execution/knowledge/scenario-paediatrics/` (`act-1-setup.md`, `act-3-operations.md`,
`act-6-catalogue.md`, `appendix-cross-cutting.md`; Role, Route, Do and Expect only), as they stand on 2026-12-02 (the
Expects of 1.27 and 6.14a already carry T418 and T407; their Actuals, not pasted, are the T403 replay's). `D` is the
replay day (README § How to play). Step 1.24 points to a table of the twelve instruments under it, not pasted. Step
1.28's workflow follows it.

```text
Step 1.24 — The thirteen CPSA instruments are published (act-1-setup.md:712)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types
Do: Open Activity types, search `cpsa`, press Show and read the list. Then press Clear.
Expect: The page is subtitled "The forms registrars file and assessors complete. You can change the types you set; the
  College sets its instruments." (T398, Q12). The search applies only on Show (Q7): "13 of 23 activity types match
  “cpsa”." above the table takes the focus, and the table holds the thirteen. Each is set by the College, its Set by
  reading "CPSA" over "Speciality · Paediatrics", Published "Version 1", Draft "None" and Status Active, and each offers
  View, named for its row ("View Mini-CEX (Paediatrics)"), not Edit: the College's instruments are the College's, and
  she may not write them (T300, D52; T239 names each row's action). Clear empties the search and puts the focus back in
  it: "23 activity types." and 23 rows, these thirteen and the ten Demo types, by name. The Demo types also offer View,
  and their Set by reads the Demo College's short code, "DEMO-C", over "Speciality · General Medicine" (T291 item 5).
  New activity type is still offered, since she may create a type in her own institution, and beside it "New from an
  existing type…", a button with aria-haspopup "dialog" whose dialog Step 1.32 plays (T420, R3-F01).
  Two of the thirteen are system-managed (T162, T164): `msf_cpsa` and `learner_feedback_cpsa`. A released MSF or
  learner-feedback campaign writes them, and nobody is offered them when filing an activity. Each row says so between
  its name and its key: "Written by the MSF release." and "Written by the learner-feedback release." (Q9).

Step 1.25 — A College instrument is read-only to KGK (act-1-setup.md:756)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types/{ActivityTypeId:int}
Do: Open `Mini-CEX (Paediatrics)` from its View and read each tab, opening the `overall_level` field to read its
  settings. Change nothing, save nothing, and leave by the trail's Activity types.
Expect: The page is headed "Mini-CEX (Paediatrics)", not "Edit …", and the browser tab reads "Mini-CEX (Paediatrics) ·
  Wombat" (T190). Under the subtitle "What a registrar fills in, who moves it on, and what it counts towards." its
  owner line reads "CPSA · Speciality · Paediatrics" (T398, Q12). Its header offers one action, "Copy to a new type", a
  link drawn as an outline button: a reader may copy a published type into a new type of her own, and it changes nothing
  here; no step presses it (T420, R3-F10). It opens on the Form tab, one of four (Details, Form,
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
    (T271). Each View's settings end with "Shown", read as text, "Always": no Mini-CEX field or section carries a
    condition. A reader is offered no Shown part to change and no Section (T420, R3-A18).
  - **The live preview's** EPA picker offers the fifteen PAED EPAs ("PAED-001 — …"), not the Demo `EPA-001` (S8), and
    under the Assessor field: "In the preview this offers nobody: it offers an active Assessor at the registrar's
    institution, never the registrar."
  - **Details**, as text: Key `mini_cex_cpsa`, Name, Set by "CPSA · Speciality · Paediatrics", This tool is `Mini-CEX`,
    the description, and Status Active; then Versions, one row: 1, `D`, Wombat's catalogue, and "Activities filed under
    a version stay on it." (Q3).
  - **Workflow**, in words, with no JSON, no editor and no diagram (Q2): "Draft, where a new one starts · Requested ·
    Completed, final · Declined · Cancelled", then the table "States, as saved" (State, Kind, "Who may write the form in
    it"), each row header the state's label over its key (T420, T20, R2-D19): Draft `draft`, "Where a new one starts",
    "The registrar, or whoever filed it (the usual)."; Requested `requested`, "—", "The person Assessor names";
    Completed `completed`, "Final", "Nobody: it is final."; Declined `declined` and Cancelled `cancelled`, "—", "Nobody:
    no move leaves it.". Then the table "Moves, as saved" (Move, From, To, Who moves it, Checks, Note), each row header
    the move's label over its key: Submit `submit`, Draft to Requested, "The registrar, or whoever filed it", "The mover's
    own fields", No; Complete `complete`, Requested to Completed, "The person Assessor names", "The whole form", No;
    Decline `decline`, Requested to Declined, "The person Assessor names", "Formats only", Required; Cancel `cancel`,
    "Draft or Requested" to Cancelled, "The registrar, or whoever filed it", "Formats only", No.
  - **Credit**, in words, with no JSON: "Counts 1 towards the curriculum item for the EPA in EPA, at the level
    Supervision required for this encounter records."
  She is offered nothing that would change the type: no Save draft, Discard draft… or Publish, no Add, Up, Down,
  Delete or Edit, no Add a credit rule, and no Edit as JSON. The College's instruments are the College's (T211's rule; T300, D52). Any save or publish she sent
  would be refused by `ActivityTypeScopeGuard`: "You do not have permission to modify activity types in that
  speciality."

Step 1.26 — Start KGK's teaching log (act-1-setup.md:820)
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
Expect: The list's header offers New activity type and, beside it, New from an existing type… (T420, R3-F01); she
  presses the first. The builder opens on the Details tab (T398, Q1), headed "New activity type", with the browser tab reading "New
  activity type · Wombat" (T300, T190). Its owner line reads "Kgosi Kgari Teaching Hospital · Institution", and the
  strip Published "Not published", Draft "None". Details opens with "Saved with Save draft, not with Publish: a change
  here reaches everyone when you save." and "* marks a field you must fill in." (Q14, M1); Key and Name are starred.
  The type starts with a default draft:
  - on Form, one Details section holding a required Title text field;
  - on Workflow, a workflow from Draft to Submitted, its one move, Submit, made by the registrar, as Step 1.28's tables
    show it;
  - on Credit, "Credits nothing.", its JSON (behind Edit as JSON, closed) an empty `counts_for`.
  Scope is a read-out, "Institution · Kgosi Kgari Teaching Hospital" over "The one scope you can write in.": she may
  save in KGK alone, and a new type starts there, never Global (T300, D52; DESIGN.md: a picker offers exactly what its
  command accepts). So the first Save draft is accepted with no scope chosen. This tool is offers `Not a WBA
  instrument` and the thirteen instruments.
  Save draft moves the page to the type's own address, /admin/activity-types/`{ActivityTypeId}`, still on Details, and
  "Draft saved." takes the focus above the tabs (T291 item 3); the address carries no token. The page is then headed
  "Edit KGK Teaching Session Log", and the browser tab says the same: "Edit KGK Teaching Session Log · Wombat" (T190).
  The strip reads Published "Not published", Draft "Saved `D` by Nolwazi Mbatha", and the header offers Save draft,
  Publish and Discard draft….

Step 1.27 — The form, and a duplicate key refused (act-1-setup.md:865)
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
  - **Who fills it in** (T418): the section's editor offers "Who fills in this section" and each field's "Who fills in
    this field", each blank, with the grammar under it and the read "The registrar, or whoever filed it (the usual)."
    for the section, "Whoever fills in its section (the usual)." for a field. All are left blank, and the saved draft
    carries no `editable_by`.
  - **Shown, Section and Repeat** (T420, R3-A01, B03, C01): a field's editor ends, after Who fills in this field and
    Required, with Shown (Always chosen, read "Shown always.") and then Section, which on this one-section form reads
    "This form has one section, so ‹the field's label› cannot move. Add a section to move it." with no select. The
    section's editor ends, after Who fills in this section, with Shown (Always, "Shown always.") and then "Repeat this
    section…". Nothing here touches them: the saved draft carries no `show_if`.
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

Step 1.28 — The workflow, and a `field:` rule refused (act-1-setup.md:1020)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types/{ActivityTypeId:int}
Do: Open the Workflow tab, which holds the default draft. Press Edit state Submitted; type the key `logged` and the label
  `Logged`, leaving Final ticked. Press Add state; type the key `cancelled` and the label `Cancelled`. Press Edit move
  Submit; type the key `log`, and press the chip "The registrar, or whoever filed it". Press Add move; type the key
  `cancel`, tick Draft under From, choose Cancelled under To, type `subject|field:topic` under Who moves it (the slip),
  and choose "Formats only". Press Save draft. Then, from the summary's line, press the chip "The registrar, or whoever
  filed it" in Cancel's editor, and press Save draft again. Edit as JSON is not opened.
Expect: The Workflow tab opens on the default draft as two tables (R3-D01): "Draft, where a new one starts · Submitted,
  final", the select "A new activity starts in" on Draft; h3 States over the table captioned States (State, Kind, "Who
  may write the form in it"): Draft "Where a new one starts", "The registrar, or whoever filed it (the usual).";
  Submitted "Final", "Nobody: it is final."; h3 Moves over the table captioned Moves: Submit, Draft, Submitted, "The
  registrar", "The whole form", No, "—"; each row's Edit and Delete named for it ("Edit state Draft"); under h3 "Drawn
  from the tables" the diagram, named "Workflow: Draft to Submitted", and "Drawn by Wombat from the states and moves
  above, and never saved. The tables are the same workflow in words."; Edit as JSON closed (Q1).
  - **Edit state Submitted** opens its editor in place under its row, Key focused, "* marks a field you must fill in."
    (R3-D02). Final is ticked, so it offers no "Who may write the form in this state" (T8). The key `logged` renames
    Submitted in Submit's To and in the start select (T9).
  - **Add state** adds "New state" (`state_1`), not final, its editor open and Key focused, the other editor closed (one
    at a time, N12); its row reads "Nobody: no move leaves it." (T19, R3-D03). Its "Who may write the form in this
    state" is blank, read "The registrar, or whoever filed it (the usual).", its help ending "Each section's and field's
    own rule still applies: a person must meet both."
  - **Submit's editor** (R3-D04): From offers Draft and Cancelled, not Logged, with "A final state is not offered:
    nothing moves on from it." (T14). Under Who moves it, "Fill with" offers "The registrar, or whoever filed it", "The
    registrar" and "The person Supervising consultant names"; its help does not end "The workflow's state can narrow it
    further." (Q19). The chip fills the input with `subject|creator`, the focus on it, and reads "Reads: The registrar, or
    whoever filed it. It replaced: subject." (T6). The key `log` names the row Log.
  - **Add move** adds "Move 1" (`move_1`), its editor open and Key focused (T19); filled, its row reads Cancel, Draft,
    Cancelled, "Formats only".
  - **The first save** is refused, nothing saved and everything typed kept: the summary, "Nothing was saved." and
    "Everything you typed is kept.", takes the focus, its one line "Workflow, move Cancel: Transition 'cancel' actor
    names 'field:topic', but 'topic' is not a User field; a field: rule must name a User field." (T102); the tab reads
    "Workflow 1 problem" (T398, Q6, M2). The line opens Cancel's editor with Who moves it focused and aria-invalid, its
    words first in its description: "Move Cancel cannot be read: 'topic' (Topic) is not a User field, so it names
    nobody." The same words stand in Cancel's row, which with its editor row carries the refused stripe (R3-D06, S35);
    its Who cell reads "Wombat cannot put this rule in words; it is saved as written." over `subject|field:topic`.
  - **The chip** replaces the slip: the input holds `subject|creator`, read "Reads: The registrar, or whoever filed it.
    It replaced: subject|field:topic." (R3-D09).
  - **The second save** reads "Draft saved.", focused, on the Workflow tab; the summary, the count and every editor gone
    (R3-D07). States: Draft (where a new one starts; "The registrar, or whoever filed it (the usual).": Draft's Who read
    as the usual), Logged (Final; "Nobody: it is final."), Cancelled ("—"; "Nobody: no move leaves it."). Moves: Log,
    Draft to Logged, "The registrar, or whoever filed it", "The whole form", No; Cancel, Draft to Cancelled, "The
    registrar, or whoever filed it", "Formats only", No. The diagram, "Workflow: Draft to Logged or Cancelled", draws
    Draft (start) to Logged (final) by Log and to Cancelled by Cancel. The saved workflow is the one below. So the
    registrar, or whoever filed the log for them, either logs the session or cancels the draft; logging checks the
    whole form (`validation: all`), and cancelling checks formats only (`draft`, T105).

The workflow Step 1.28 types (act-1-setup.md, under the step):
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

Step 1.29 — The credit rules (act-1-setup.md:1109)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types/{ActivityTypeId:int}
Do: Open the Credit tab. Add no credit rule, and leave Edit as JSON closed.
Expect: The Credit tab reads "Credits nothing." and "An activity of this type counts towards no curriculum item, and
  its encounter date may not be after today." (T398, Q2). Under them "Add a credit rule" is offered, with its plus icon
  and no reason beside it: KGK has an EPA field setting, EPA (Step 1.27), and a rule credits through it (Q11, R2-E01).
  Under that, "Edit as JSON" is closed, as the tab opens (Q1): the Credit rules JSON is only behind it, and this step
  does not open it. The type credits nothing. The save accepts an EPA field with no credit
  directive (T137, `EvidenceEpa.EnsureCreditAgrees`). Each log is stamped with its EPA, which activity lists show.
  A type that credits nothing is held to one encounter-date rule only: the date may not be after today (T160). It is
  not held to the programme start, and it gets no 14-day late-filing warning (`EncounterDatePolicy.CanCredit`, D15).

Step 1.30 — Publish version 1 (act-1-setup.md:1129)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types/{ActivityTypeId:int}
Do: Press Publish, from the Credit tab, where Step 1.29 leaves it. Then open Details, and then the Publish tab.
Expect: "Published version 1." takes the focus above the tabs, and Credit stays selected: a publish keeps the tab it was
  pressed from (T398, Q20). Discard draft… is gone, and Publish is unavailable (aria-disabled, so it keeps its place in
  the tab order) with its reason beside it as text: "Save a draft to publish." (S5). The strip reads Published "Version
  1, `D`, Nolwazi Mbatha" and Draft "None". There are no publish warnings and no question, since there is no earlier
  version to compare against (Q16). Version 1 is the draft as Steps 1.27 to 1.29 saved it, with Step 1.27b's condition:
  Supervising consultant is shown only when Audience is Registrars, and its row on the Form tab still reads "Shown when
  Audience is Registrars." (T420).
  - **Details:** the Key is a read-out, `kgk_teaching_log` over "Fixed: version 1 is published.", and the result still
    reads in its region: a tab press does not clear it.
  - **The Publish tab:** "There is no draft to publish: version 1 is what registrars file. Save a draft to publish.";
    Versions, one row: 1, `D`, Nolwazi Mbatha, and "Activities filed under a version stay on it."; Publish version 2
    unavailable, with "Save a draft to publish." under it.

Step 1.31 — KGK's type in the list (act-1-setup.md:1156)
Role: InstitutionalAdmin — Prof Nolwazi Mbatha
Route: /admin/activity-types
Do: Press Activity types in the trail and read the list. Then search `KGK` and press Show.
Expect: "26 activity types." above the table, 25 rows, and no two share a name. Her own two types come first, by name,
  then the others by name in one run, interleaved, not grouped (T398, Q11: "Mini-CEX" and "Mini-CEX (Paediatrics)" are
  neighbours); the groups below are for reading, not the page's order:
  - `KGK QI Project`, set by "Kgosi Kgari Teaching Hospital" over "Institution", Published "Not published", Draft
    "Saved `D`", Active, and Edit ("Edit KGK QI Project"), from Step 1.27c;
  - `KGK Teaching Session Log`, set by "Kgosi Kgari Teaching Hospital" over "Institution", Published "Version 1", Draft
    "None", Active, and Edit, named for its row ("Edit KGK Teaching Session Log");
  - the thirteen `*_cpsa` types, set by "CPSA" over "Speciality · Paediatrics", the two system-managed ones with their
    release's line;
  - the ten Demo types, set by "DEMO-C" over "Speciality · General Medicine" (T291 item 5).
  Her own types' rows offer Edit, and every other row View (T300). The header offers New activity type and, beside it,
  New from an existing type… (T420, R3-F01). The search leaves her two rows only, under "2 of 25 activity types match
  “KGK”.", which takes the focus. Which of these types a KGK registrar is offered is checked in Act 2.

Step 6.14a — Dr Kruger drafts a College activity type (act-6-catalogue.md:427)
Role: CollegeAdmin — Dr Anton Kruger
Route: /admin/activity-types → /admin/activity-types/{ActivityTypeId:int} → /admin/activity-types → /admin/activity-types/new → /admin/activity-types/{ActivityTypeId:int} → /admin/activity-types
Do: Open Activity types from his menu and read the list. Press New from an existing type…, read what "Copy which type?"
  offers, and press Cancel. Open `Multi-Source Feedback (Paediatrics)` and change nothing.
  Back in the list by the trail, press New activity type and read what Scope offers, choosing Sub-speciality to read
  its list too. Then enter:
  - Key `cpsa_case_presentation_log` and Name `CPSA Case Presentation Log`;
  - Scope Speciality, with `Paediatrics`;
  - This tool is `Not a WBA instrument`;
  - Description `A registrar's log of a case they presented at a departmental meeting. Not rated, and credits
    nothing.`;
  - Active on.
  Press Save draft, publish nothing, and go back to the list by the trail.
Expect:
  - **The list.** Activity types is in his menu, and lit (T300, D52). It is subtitled "The forms registrars file and
    assessors complete. You can change the types the College of Paediatricians of South Africa sets; the others you
    can read." (T398, Q12; "the" since T420, Q21, N26). "23 activity types.": the thirteen `*_cpsa` instruments and the
    ten Demo types (Act 1's 22; KGK's own types are not his to read). His own come first, then the rest in one run by
    name, interleaved, not grouped
    (Q11): the thirteen `*_cpsa` rows, each offering Edit, named for its row ("Edit Mini-CEX (Paediatrics)"); eleven the
    College writes, and `msf_cpsa` and `learner_feedback_cpsa`, whose words alone it may change (T407): the MSF and
    learner-feedback releases write them, and each row says so, "Written by the MSF release." and "Written by the
    learner-feedback release." (T334, Q9). The Demo types belong to
    the Demo College, so they offer View, set by "DEMO-C". The College's rows are set by "CPSA" over "Speciality ·
    Paediatrics". KGK's three types are not listed, because each is an institution's own type. New activity type is
    offered, and beside it New from an existing type… (T420, R3-F11).
  - **The copy dialog.** "New from an existing type", its body "Its published version is copied into a new draft in the
    College of Paediatricians of South Africa: the form, the workflow and the credit rules. Nothing is saved until you
    press Save draft." (Q21). "Copy which type?" is required and focused, on "Choose a type", and offers 20 types in two
    groups, his own first: CPSA, the ten the College writes, and DEMO-C, the ten Demo types, each by name; never the two
    a release writes (Q18). Cancel closes it with nothing chosen and gives the focus back to the trigger.
  - **A system-managed type.** Multi-Source Feedback (Paediatrics) opens for its words alone (T407, the operator's
    "wording only"), headed "Edit Multi-Source Feedback (Paediatrics)", under the standing notice "Written by the MSF
    release. Only its words can be changed here: field labels, help text, section titles and option labels. When the
    MSF release next changes this form, its words replace yours. Nobody is offered it when filing an activity." Save
    draft and Publish are offered (Publish unavailable, with no draft), Discard draft… is not. Details, Workflow and
    Credit read as a reader's (Credit "Credits nothing." and its line alone: no Add a credit rule and no Edit as JSON,
    R2-E11b, T420; Workflow "States, as saved" over "Moves, as saved", no editor, diagram or JSON, R3-D20); on Form the
    settings read as text, no section or field may be added, moved or deleted, and each offers Edit alone: a section's
    editor its title, a field's its label, help text and, where it has options, their labels, the keys as text, and
    "Shown" read as text, "Always", with no Shown part and no Section (R3-A18). Its header offers no Copy to a new type: a
    release writes it (Q18). A save that changes anything else would be refused at its tab, "Its sections and
    fields stay as its release wrote them, in the same order: only their words can change here." and the like; to Prof
    Mbatha, whose scope it is not, any save is refused: "Nothing was saved. Multi-Source Feedback (Paediatrics) is
    written by the MSF release, so it cannot be changed here." (N10).
  - **The new type.** It opens headed "New activity type", on Details, with the default draft on Form. Scope is a
    required radio group offering Speciality and Sub-speciality only, never Global or Institution (M1). It starts on
    Speciality, read out as `Paediatrics`, the College's one speciality; CNSA's Neurology is not offered. Sub-speciality
    offers a required select of `Paediatrics / Neonatology` (Step 6.12) and `Paediatrics / Paediatrics`. The owner line
    follows the scope chosen: "CPSA · Speciality · Paediatrics".
  - **The save.** Save draft is accepted. The page moves to the type's own address, headed "Edit CPSA Case
    Presentation Log", still on Details, and "Draft saved." takes the focus (T291 item 3); the strip reads Published
    "Not published", Draft "Saved `D` by Anton Kruger". In the list, "24 activity types.", the type is among his own
    rows, set by "CPSA" over "Speciality · Paediatrics", Published "Not published", Draft "Saved `D`", Active and Edit.
  - **Who sees the draft.** It is unpublished, so no registrar is offered it. Prof Mbatha's list leaves it out, still
    "26 activity types." (Step 1.32's), and its address reads "Activity type unavailable" (the h1 and the tab) and "This
    activity type does not exist, or you cannot open it.", with Go to Activity types, Activity types lit in her menu and
    no id shown: a type she may neither write nor open is not listed (T300, T211, R2-B09).

Step A.7.9 — Prof Mbatha on her phone (appendix-cross-cutting.md:1995)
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

Step A.7.14 — Prof Mbatha's pages, checked for contrast (appendix-cross-cutting.md:2169)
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

Step 3.18 — Dr du Plessis logs a teaching session (act-3-operations.md:586)
Role: Trainee — Dr Pieter du Plessis
Route: /activities/new → /activities/new?type=kgk_teaching_log → /activities/{ActivityId:int}
Do: Choose KGK Teaching Session Log, under Logged by you. Fill in the topic "Recognising the sick child: a triage
  refresher", the EPA PAED-015, the date delivered `D−6`, the audience Interns and the learning objectives. Log it.
Expect: The form is Act 1's: one section, Teaching session, with five fields, a sixth, Supervising consultant, shown
  only for Registrars (Step 1.27b): absent while Audience is blank and once Interns is chosen. The five are required,
  Supervising consultant optional, and there is no rating. The EPA picker offers all 15 PAED EPAs: the type is not a College instrument, so
  no tool list binds it (D21). The primary button reads Log, since the Supervising consultant receives nothing, with
  Save draft after it, above them "When you log it: it is Logged at once, and credits nothing. Nobody else acts on
  it.", and under them "Save draft keeps it in My activities. Nothing happens to it until you log it." (T348: the
  move's own word, never "submit"). The result reads "Logged." The status card, badged Logged, reads "Done. Logged on …" and "A KGK teaching session
  log credits nothing, and nobody else acts on it." The history's Log row reads Draft → Logged, credited "—", and no
  lateness is recorded.
```
