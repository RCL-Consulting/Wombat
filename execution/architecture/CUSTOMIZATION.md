# No-code customization — the Activity platform

This document exists because the rewrite plan initially drifted away from a core Wombat intent: that admins should be able to add new activity types (research outputs, teaching sessions, quality improvement projects, audits, course attendance, journal club, anything) without involving a developer. The original Wombat's `Option`/`OptionSet`/`OptionCriterion`/`OptionCriterionResponse` abstraction was reaching for a generic form builder. The first draft of the rewrite replaced that with hardcoded aggregates per activity type (`Assessment`, `StarReflection`, etc.), which is the opposite of what's wanted.

This document defines the schema-driven model that puts the customization back. It supersedes the "one aggregate per feature" assumption that `DOMAIN.md` and T007–T009 were built on.

## What "no-code customizable" actually means

It does **not** mean every part of the system can be changed by an admin. It does mean:

- Admins can define new **activity types** (Mini-CEX, DOPS, Research Publication, Teaching Session, QI Project, Audit, Morbidity & Mortality discussion, External Course — whatever).
- For each activity type, admins define the **form schema**: which fields, what types, validation, help text, layout.
- Admins define the **workflow**: who creates, who approves, what states exist, who can move between them.
- Admins define how the activity contributes to **curriculum progress**: counts toward a CurriculumItem, evidences an EPA at a minimum level, etc.
- Admins do **not** change: identity, role definitions, scope claims, audit log format, or legally sensitive workflows (MSF anonymity, committee decisions, data subject rights).

The dividing line: if a feature could be confused with "code", it stays in code. If it's a form and a workflow on top of a form, it's data.

## The Activity model

Three entities replace most of the per-feature aggregates:

### `ActivityType`

Admin-defined catalogue entry.

- `Id`
- `Key` — stable short code (`mini_cex`, `dops`, `reflective_note`, `research_output`). Immutable once used.
- `Name`, `Description`
- `Scope` — global / institution / speciality / sub-speciality. Determines who sees it in their pickers, and who may
  change it (`ActivityTypeAdminScope`, T300): a Global type only an Administrator; an Institution type that
  institution's InstitutionalAdmin; a Speciality or SubSpeciality type the CollegeAdmin of the College that owns the
  discipline (T091); an Administrator every type. The builder's commands refuse by it (`ActivityTypeScopeGuard`), and
  its pages offer by it: Edit or View on the list, a read-only builder, and a Scope picker listing only what the caller
  may save in.
- `FormSchema` — jsonb. The form definition (see below).
- `Workflow` — jsonb. The state machine definition (see below).
- `CreditRules` — jsonb. How a completed activity contributes to curriculum progress.
- `Version` — integer, bumped on every schema change. Old activities keep their original schema version so historical data stays readable.
- `IsActive`
- `OwnerUserId` — who created this type, for audit.
- `WbaToolKey` — which College-named instrument the type *is* (`mini_cex`, `dops`, `cbd`, `msf`, …), a key into the
  `WbaTools` vocabulary, or null for "not a recognised instrument" (T122). **Staged with the draft and versioned**
  (T179), like the payloads: the builder's save stages it (`StagingWbaToolKey`), a publish makes it the type's and copies
  it into the new `ActivityTypeVersion.WbaToolKey`, and discarding the draft drops it. The type's key is therefore always
  the newest version's, which a new filing pins to (the type picker, a new filing's EPA picker, "file again"). An
  existing activity is judged and labelled by its **pinned** version's key: the tool gate, its page's EPA picker, its
  evidence category (`RatedActivityTypes.LoadSourceBucketsAsync`) and the committee snapshot's instrument. So a saved
  draft changes nothing anyone reads, and a published change of instrument changes only what is filed on the new
  version. The seed refresher stages the type's own key with each republish and never changes it. On a seeded type, a
  builder save parks a draft, and the seed refresher skips a type with a draft in flight until it is published or
  discarded. See "Which instruments may credit an EPA" below.
- `SystemManaged` — only the system writes this type's activities (T162). `msf_cpsa` is the one such type: a released
  MSF campaign writes one row per EPA it covers (`ActivityService.StageCompletedAsync`). A system-managed type is **not
  on the type picker** (`ListActivityTypesQuery`) and **a hand-made create is refused** (`ActivityService.CreateDraftAsync`,
  before anything is written); the system's own path does not read the flag. It is owned by the seed catalogue, like
  `WbaToolKey`: declared on the `ActivityTypeSeedEntry` (required, so every seed says), written on create and never
  refreshed, and stamped on existing databases once by the T162 migration. So a catalogue change to a type an existing
  database already holds reaches it only through a **new** migration (a new seed needs none: it is created flagged);
  until then the seeders warn at startup and never repair. T162's migration and its key list are frozen. The builder
  neither shows nor writes it, so a builder-made type is never system-managed and a builder save keeps the flag a type
  already has.

#### A system-managed type's words (T407)

The operator's decision of 2026-12-02: "wording only". In the builder a system-managed type (`msf_cpsa`,
`learner_feedback_cpsa`) takes a change of its **words** and nothing else; its release still writes everything else, and
the next release that changes it writes over the words.

- **What counts as words.** A field's `label` and `help_text`, a section's `title`, and an option's `label` (never its
  `value`). Nothing else: field and section keys, their order, types, `required`, `validation`, `show_if`,
  `editable_by`, `scale_key`, `catalogue_key`, `role`, option values, the three form pointers, the workflow (its labels
  included), the credit rules, the display fields, the instrument, and the type's name, description, scope and Active.
- **Who.** Whoever the type's scope admits to write it were it not system-managed (`ActivityTypeAdminScope`'s scope
  rule): an Administrator, and for a College's Speciality type that College's CollegeAdmin, the College being the
  author of its disciplines' instruments (T300). `ActivityTypeAdminScope.MayEditWording` is that rule, and the editor's
  `CanEditWording` carries it. `CanWrite` stays false on a system-managed type for everyone, so every control that is
  not a word stays a reader's.
- **Enforced on the server, canonical to canonical.** `ActivityTypeScopeGuard` answers `WordingOnly` for such a caller
  (it refused every save and publish before T407). Save draft and Publish then hold the draft to the **published**
  version by `SystemManagedWording.Problems` (Domain): each schema is parsed, its words replaced by fixed stand-ins
  (`WithoutWording`: a label and a title become the key, help text none, an option's label its value), re-serialised and
  compared as text; the workflow and the credit rules are compared as their parsers serialise them; the name,
  description, scope, Active and instrument as stored. Any difference is refused before anything is staged, at its tab,
  every problem at once (`ActivityTypeDraftRefusedException`). The display fields are not the caller's to send: the
  save stages the published ones. Publish asks the same question of the staged draft, so a draft saved before a release
  republished the type cannot publish the old structure back over the release's.
- **Versioning and pinning.** A words-only publish is an ordinary publish: version N+1, published by the person. A row
  the release writes afterwards pins to N+1 and reads its words; every activity already written stays pinned to its own
  version and keeps the words it was written under. Nothing a release writes or reads changes: the release fills fields
  by key (`ReleaseMsfCampaign.BuildEvidenceDataJson`), and validation, workflow and credit read only what a words-only
  change cannot touch.
- **The refresher still applies the release's changes** (`ActivityTypeSeedRefresher`). On a system-managed type it does
  not stop at a version someone else published, as it does for a seeded type an administrator has customised. It
  compares the seed folder with the newest version **the seeder** published: equal means the release has nothing new,
  so the person's words stay (outcome `KeptWording`); different means the release changed the type, so it publishes the
  seed over the words, discarding a draft in flight first with a warning naming who saved it (outcome `Republished`).
  With the refresh switched off it only reports, and discards nothing.

### `Activity`

One instance of an activity type. This is what trainees, assessors, and admins actually create.

- `Id`
- `ActivityTypeId`, `SchemaVersion` — pinned at creation; a later schema change does not retroactively invalidate old activities.
- `SubjectUserId` — the trainee the activity is about.
- `CreatedByUserId` — the person who initiated it.
- `CurrentState` — one of the states defined in the workflow.
- `Data` — jsonb. All field values. Keyed by field key from the schema.
- `CreatedOn`, `UpdatedOn` — UTC.
- Optional `EpaId`, `CurriculumItemId` when the activity type requires linking to an EPA or curriculum.

### `ActivityTransition`

An audit of every state change on an activity.

- `Id`
- `ActivityId`
- `FromState`, `ToState`
- `TransitionKey` — the command name from the workflow (`submit`, `accept`, `decline`, `complete`).
- `ActorUserId`
- `OccurredOn` — UTC.
- `Note` — free text.
- `Snapshot` — jsonb. The Data field at the moment of the transition. Enables "show me what the form looked like when they submitted" queries.

### Who may do what

There is no permission table. Who may take a transition, who may write a field and who may be named in a field are
actor rules (`subject`, `creator`, `role:`, `scope:`, `field:`) declared in the type's own workflow and schema JSON, and
enforced by one matcher (`ActorRuleMatcher`); see "Field ownership" below. The `ActivityPermissionRule` entity planned
here was mapped but never read, and T162 dropped its table. Whether a person may create the type at all is the one
flag above, `SystemManaged`.

## Schema format

Form schemas are JSON documents with a stable shape. An admin edits them through the Activity Builder UI; the JSON is the underlying storage. A minimal schema:

```json
{
  "version": 1,
  "sections": [
    {
      "key": "context",
      "title": "Clinical context",
      "fields": [
        { "key": "setting", "type": "choice", "label": "Setting", "options": ["Ward", "Clinic", "ED", "Theatre"], "required": true },
        { "key": "presenting_complaint", "type": "text", "label": "Presenting complaint", "required": true },
        { "key": "case_complexity", "type": "choice", "label": "Complexity", "options": ["Low", "Medium", "High"], "required": true }
      ]
    },
    {
      "key": "rating",
      "title": "Assessment",
      "fields": [
        { "key": "history", "type": "scale", "label": "History taking", "scale_key": "seed:demo:scale:o-r", "required": true },
        { "key": "exam", "type": "scale", "label": "Physical examination", "scale_key": "seed:demo:scale:o-r", "required": true },
        { "key": "reasoning", "type": "scale", "label": "Clinical reasoning", "scale_key": "seed:demo:scale:o-r", "required": true }
      ]
    },
    {
      "key": "feedback",
      "title": "Feedback",
      "fields": [
        { "key": "strengths", "type": "longtext", "label": "What went well", "required": true },
        { "key": "improvements", "type": "longtext", "label": "What to improve", "required": true },
        { "key": "plan", "type": "longtext", "label": "Plan for next time", "required": false }
      ]
    }
  ]
}
```

Supported field types in v1 (exactly ten — the T019 contract):

- `text` — short single-line.
- `longtext` — multi-line.
- `number` — numeric with min / max / step / integer-only / unit suffix.
- `date` — date picker.
- `choice` — single-select (dropdown or radio).
- `multichoice` — checkbox group with min/max selections.
- `likert` — rating scale referencing an `EntrustmentScale` or a named scale defined in the schema.
- `procedure_ref` — picker tied to the procedure catalogue seeded in T020.
- `file` — upload with mime allowlist and size limit; up to 5 files.
- `signature` — captures the submitter's name, role, and UTC timestamp at submit time.

Types added since v1 include `epa`, `scale`, `rating`, `markdown`, `datetime`, `checkbox` and `user`. The one with
rules of its own is **`user`**, which names a person (T102). It offers, and the server accepts, only active users at the
activity's institution who hold its `role` (default `Assessor`; or InstitutionalAdmin, Coordinator, CommitteeMember or
Trainee — the roles whose authority is not bounded by a speciality), and never the subject. Only the institution is
matched, never the nominee's speciality: an assessor from another discipline at the same institution can be named (D23). It takes no `options` or `catalogue`: its people come from the directory. See
rule 3 under field permissions.

**Each type is stored in its own JSON type (T417)**, as `FormDataTypes` (Domain) states: `number`, `rating`, `scale` and
`likert` as a JSON number; `epa` and `procedure_ref` as a JSON integer (the id); `checkbox` as a boolean; `multichoice`
as an array of strings; everything else (a date as `yyyy-MM-dd`, a person as their user id, a choice as its option
value) as a string. The form writes each value in its type. Every write path (create, a move's merged data, a save,
both sides of a merge's "unchanged" comparison) first rewrites a string into the number or boolean its field asks for
when it reads as one without loss (`"6"` → `6`, `"7"` → `7`, `"true"` → `true`), and nothing else: nothing is ever
rewritten into a string. `SchemaValidator` then requires the stored type, so text that does not read as a number, and a
number in a person, choice or text field, is refused on the field, in words. A row written before T417 is
retyped lazily: every move and save normalises the stored data with the patch (so an echoed "7" is not a change), and
what a move would need is judged on the normalised data too. The credit and trajectory readers still accept a numeric
string; the validator does not, and is never handed one.

**`file` is not wired**: it renders a placeholder and nothing stores an upload. Until attachments are their own task, a
document is a `text` field holding a link, held to `http(s)` by
`"validation": { "regex": "^(?i:https?)://\\S+\\z" }` (D34; `clinical_audit_cpsa.report_link`, T154). The
regex refuses a note in place of a link and a `javascript:` URL. It anchors with `\z`, not `$`: the validator is .NET's
`Regex.IsMatch`, where `$` also matches before a final newline. The link is shown as text, not as a clickable link.

**Root pointers** name, at the schema's top level, which field plays a role the platform reads without knowing the
form:

- `observed_on_field`: the encounter date (T119).
- `rated_level_field`: the entrustment rating (T126).
- `evidence_epa_field`: the EPA this activity is evidence for (T137). It must name an `epa`-typed field.

`evidence_epa_field` is what stamps `Activity.EpaId`, at create, on every transition, and on the system-written MSF
path, by `EvidenceEpaResolver`. The lists and the committee read that stamp.

So the list and credit can never name different EPAs, publish enforces exactly one of two shapes
(`EvidenceEpa.EnsureCreditAgrees`, run by `SaveDraft` and `PublishDraft` before anything is assigned):

- **one EPA:** the pointer is declared, every credit directive's `epa_field` equals it, and no directive targets a
  curriculum item directly (`curriculum_item_id` or `curriculum_item_field`); or
- **no single EPA:** no pointer, and no directive reads an `epa_field`. Crediting a fixed item or an item field still
  works (journal club).

Every pointer needs both a Parse half and a Serialize half, plus a `SeedRoundTripTests` fixture (CLAUDE.md § Editing a
seed folder).

**`scale_key`** binds a `scale` field to the entrustment ladder it is rated on (T109, T253). It is one string in one of
three forms, told apart by the string alone (`ScaleBinding`, Domain):

- `seed:` and the scale's `SeedKey`: what every seed writes (`seed:cpsa:scale:v11.1`, `seed:demo:scale:o-r`). No
  command writes a seed key, so an administrator's rename of the ladder unbinds nothing. `SeedScaleKeyTests` holds
  every seed to this form and to a key a seeder stamps.
- digits alone: the scale's id, what the activity-type builder writes.
- anything else: the scale's exact name. No seed and no builder writes one, and the T253 migration rewrote every stored
  one (in published versions, each type's current copy and its draft) to the same scale's seed key, or its id when it
  has none. A name that bound no scale was left as it was. So only a hand-made schema can still bind by name.

A scale's name may be neither of the first two forms: the create and update validators refuse digits alone and a
`seed:` prefix, so a key binds at most one scale. Every reader goes through one resolver,
`EntrustmentScaleBindings.ResolveAsync`: `CreditApplier`, the rung picker, the rung labels on every page and the PDF,
and the type picker's ladder filter. A key that binds nothing is read as "no ladder": credit compares bare ordinals, and
the form offers the field's own options, or asks for a bare number. Three rules keep a published version from binding
nothing:

- The scale's **delete** is refused while any published version, current or not, binds it in any form, naming each type
  and its versions: a published version never changes and an activity stays on its version, so no later publish can
  take a binding back. The refusal says to leave the scale in place, not to rename it, because a rename unbinds a form
  that binds by name.
- The activity-type **publish** is refused while a field of the draft has a `scale_key` that binds no scale, naming each
  field (`EntrustmentScaleBindings.ThrowIfAFieldBindsNoScaleAsync`). A draft may bind a scale deleted since it was
  saved, because the delete asks only about published versions. A field with no `scale_key` is not asked about. The
  seeders publish without it; `SeedScaleKeyTests` holds the seeds to keys a seeder stamps.
- The scale's **rename** refuses nothing, and warns, naming each type, when a published version binds the old name.
  The save asks every check before it assigns anything (the audit trap), so a refused save commits no rename.

A delete and a publish that race are not serialised: each checks, then writes, with no lock between them.

The references the database does hold, a sub-speciality's default, a curriculum item's pin, a scored progress row and a
decision on one of the scale's levels, are ON DELETE RESTRICT, so a delete that races one of them is refused by the
foreign key rather than committed. The delete then asks its checks again on a fresh read and throws the first that now
applies, in the words it would have used before the save; a scale another delete removed first is "not found". The
checks ask about the levels stored now, so a level another save added after the load is asked about too. A level
another save removed after the load makes EF refuse the whole save as a concurrency conflict; with no check applying,
that is reported as the scale having changed, and a second attempt reads it afresh. The database's refusal stays
underneath, so the audit pipeline discards the refused removal (T201). Any other refusal no check explains, and any
refusal whose read-back itself fails, is rethrown as the database gave it, never replaced by the read-back's exception,
which would not carry it (T254).

New field types are new tasks, not T019 drive-bys. Every field type is a renderer, a builder editor, a validator, a JSON serialization, and a PDF renderer in T023 — the marginal cost is real.

Conditional visibility (`show_if`) is supported on sections and fields. A rule is a condition (one field, one operator, one value) or a group, `{ "all_of": [ … ] }` or `{ "any_of": [ … ] }`, around conditions and groups (flow 21, T420): at most three group levels (`ShowIf.MaxGroupLevels`; `MaxDepth` 4, a condition counting one). The parser refuses a node that is both a condition and a group or holds both joins, an empty group, and a rule deeper than that; a group of one is read as its member. A condition's `value` is read exactly as written, never trimmed (whitespace alone is no value). The operators are a closed set (T421): `equals` and `not_equals` need a `value` (a multi-choice equals a value when it is among those chosen); `is_set` and `is_not_set` take none (set means present, not blank, not an empty choice); `greater_than` and `less_than` need a number and read the field's stored value as one, hiding the element when it is not a number. The parser refuses any other operator (no aliases), a missing value and a stray one, at the section or field that holds it, and Serialize writes the canonical name. One evaluator, `ShowIf` in `Wombat.Domain/Activities/Schema`, answers for `SchemaValidator` (what is required), the form (what is shown), `ActivityService` (`ShowIf.FieldsRead`: could a mover hide a flagged field) and `RatedEvidence` (`ShowIf.CanHide`), so the page and the server cannot disagree. What each means, as `ShowIf.Holds` reads the stored data: `equals` holds when the field's value is the value (text compared exactly, case and spaces counting; a multi-choice when the value is among those chosen; a value stored as a number compared as a number, so `3` and `3.0` are one); `not_equals` when it is not, **including when the field is blank** (the builder reads it "is not X, or is blank", Q17); `is_set` when the field is present and not blank (a checkbox's `false` is set); `is_not_set` when it is absent or blank; `greater_than` and `less_than` when the stored value is a number on that side of the value, and never when it is not a number. **A hidden field's value is dropped at the save, and decides nothing** (T425, the operator 2026-12-03). Every save, the create (`BuildDraftActivityAsync`, so the system-written MSF path too), a draft save and a move, with or without a patch, stores `ShowIf.DropHidden`'s data: the data without the value of any field whose own condition or whose section's does not hold. It runs on what the save would store (the creator's writable keys; the merged data), after the merge and before the subject-as-actor check, `SchemaValidator`, the three gates, the stamps, credit and the move's mails, so a hidden value is never stored, never reaches a PDF or an export, and no gate judges it. Which fields are hidden is `ShowIf.HiddenFields`, settled to a fixed point: a condition reads a hidden field as blank, whatever it still holds, so with "Supervising consultant when the audience is Registrars" and "the consultant's note when the consultant is set", choosing Medical students hides both, and a field shown "when the consultant is not set" shows and keeps its value. Each round reads the data with the last round's hidden fields blanked, until a round finds the set it read with; the save refuses a field's condition leading back to itself, so that ends within the longest chain. A circle through a section's condition, which that check does not follow, settles by hiding after more rounds than there are fields. The form reads visibility the same way and keeps every typed value until the save, so an answer changed back shows the field with its value; `SchemaValidator` and the builder's preview line settle it alike. **No drop is silent** (the operator: "Drop, but record it"): a create's and a move's history row keeps each dropped key and its value before the drop (`ActivityTransition.DroppedJson`, jsonb, null when nothing dropped; migration `T425_TransitionDroppedJson`), and the history names the fields ("Removed when hidden: ‹labels›"); a draft save that drops something writes a history row of its own for it, in the same save: the reserved key `Workflow.DraftSaveTransitionKey` (`#save-draft`, "Saved as a draft"), from its state to itself, its `DroppedJson` the values. It is no move: `LeftInitialStateLeadingOn` never matches it, and the readers of moves leave it out (`Workflow.IsDraftSave`): the wait clock, the newest move of every list, the status card and the page's attributions, the decisions (`DecidedByYou`, `DecidedOnYours`), file-again's decline, the read rule for one who moved an activity, "only the author has acted", credit's dedupe key and replay order, and the portfolio's trail. Readers of `CreditedItemCount` need nothing, as the row never carries one. The audit log names a draft save's drop (`ActivityHiddenValuesDropped`: the activity's institution, its id, state, each field's key and label), never the values: it redacts a draft's data, its institution's administrators read it without the activity's read rules, and erasure does not reach it. So the values stay with the activity, where an administrator can see what was removed and put it back. Erasure renames a nominee in `DroppedJson` as in a snapshot, and, as there, only a nominee field's id: a free-text value is left as written. The data-rights access report leaves out `DroppedJson` as it leaves out `SnapshotJson` (both history; one rule). A `user` field no `field:` rule names (a nominee who decides nothing) may still be hidden, and its value dropped and recorded. The drop is the form's, not the mover's write: `MergeWritableKeys` judges the patch against the stored data first, so a mover may empty a field they could not write, but only by writing, within their own rights, a field its condition reads. A field a `field:` rule names (a move's actor, a state's, a section's or a field's `editable_by`) may carry no condition, nor sit in a section that does: the save refuses it (`RefusalKind.ShowIfHidesActorField`, at the Shown part), so a drop never removes the person an activity waits on. Whether a mover's own move could hide a required field it cannot write (`ActivityService.ActorCanHide`, which keeps T107's disabled reason honest) follows the conditions' reads transitively, each field's own and its section's. Rows stored before T425 keep hidden values until their next save, and a credit replay reads stored data as it is (nothing is live). Repeat's copies are ordinary sections with their own keys and renamed conditions, so they need nothing of their own. Which operators a field's type may take is `ShowIf.OperatorsFor`, and a save refuses any other (flow 21): all six on Number, Scale, Likert and Rating; `equals`, `not_equals`, `is_set`, `is_not_set` on Text, Long text, Date, Choice, Multi-choice and EPA, and on a Checkbox with the value `true` (ticked) or `false` (unticked) only; `is_set` and `is_not_set` alone on User, Procedure reference, File, Signature, DateTime and Markdown. A save also refuses a condition naming no field of the form, a field's condition reading itself, a section's reading one of its own fields (it would never open), and conditions that lead back to themselves. Covers the real cases: "show site when procedure = central line", "show escalation note when complication = yes", "show the supervisor when the audience is registrars".

Sections are one level deep. No nested sections and no repeatable data: a repeated section is N ordinary numbered sections, which the builder's "Repeat this section N times" writes (flow 21; `qi_project`'s `pdsa_1` to `pdsa_3` are its shape). Validation rules beyond `required` live inside the field type options (`max`, `min`, `regex`, `length`) rather than as a separate expression language.

## Workflow format

A workflow is a state machine defined as data. Minimum viable shape:

```json
{
  "version": 1,
  "initial_state": "requested",
  "states": [
    { "key": "requested", "label": "Requested" },
    { "key": "accepted", "label": "Accepted", "editable_by": "field:assessor_user_id" },
    { "key": "declined", "label": "Declined" },
    { "key": "cancelled", "label": "Cancelled" },
    { "key": "completed", "label": "Completed", "terminal": true }
  ],
  "transitions": [
    { "key": "accept",   "from": "requested", "to": "accepted",  "actor": "field:assessor_user_id", "validation": "draft" },
    { "key": "decline",  "from": "requested", "to": "declined",  "actor": "field:assessor_user_id", "requires_note": true, "validation": "draft" },
    { "key": "cancel",   "from": ["requested","accepted"], "to": "cancelled", "actor": "subject|field:assessor_user_id", "validation": "draft" },
    { "key": "complete", "from": "accepted",  "to": "completed", "actor": "field:assessor_user_id", "validation": "all" }
  ]
}
```

Workflows can also be simpler — a Research Output might just be `draft → submitted → approved` with the subject trainee submitting and a SpecialityAdmin approving. Each activity type picks its own shape.

**What a save refuses** (flow 21, T420; `WorkflowParser.ParseWorkflow` collects them into one refusal, each placed at its state or move): a state or move with no key, and a key two states or two moves share; a move with no `from` or no `to`, from or to a state the workflow does not declare, or **from a final (`terminal`) state** (nothing moves on from one); an `initial_state` that is no declared state; a state no move reaches from the start; a `requires_fields` entry naming no field of the form; and an actor or `editable_by` rule naming an unknown role or scope, or a `field:` that is not a User field. The builder's editor refuses before sending a key with anything but ASCII letters, digits and `_`, and writes a blank move actor as `subject|creator`.

### Keys are for logic, labels are for people (T189, T220)

A state's `label` is the only name a person sees for it, read from the activity's **pinned** version: a submitted
`clinical_audit_cpsa` is "Awaiting supervisor" on its page, in the lists, on the dashboards, in a committee's evidence
snapshot (frozen there as `CommitteeEvidence.SourceStateLabel`) and in the portfolio PDF, as it is in every refusal and
notice. A transition declares no label; it is named from its key in words, in sentence case
(`WorkflowTransition.LabelFor`: `sign_off` is "Sign off", T350), on its button, in a refusal and in the history. The
history's create row, which no workflow declares, is "Create". The DTOs carry both (`CurrentState` and `CurrentStateLabel`, and each history row's `FromStateLabel`,
`ToStateLabel` and `TransitionLabel`); `PinnedWorkflows` resolves them. The stored key is shown only where the pinned
version cannot name it: a state or move it does not declare, or a type with no workflow that parses. A key never reaches
a page otherwise, except as a badge's colour class. The subject-access report's JSON keeps the stored key, as it keeps
`DataJson` raw.

### What a state means is read from the workflow, never from its key (T203, T297)

Each type names its own states, so no reader decides anything by comparing `CurrentState` with a literal. What a state
means comes from the activity's **pinned** workflow, through two shared readers in `Features/Activities/Services`:

- `ActivityCompletion`: finished is a terminal state (D44). `completed`, `discussed`, `signed_off`, `recorded` and a
  teaching session's `accepted` are all finished; `declined` and `cancelled` are dead ends, not finished work.
- `ActivityWaiting`: **actionable by the caller** is a state with a move out that the act gate lets the caller make
  (`LoadActionableAsync`): the Activity Inbox's rows, which the Assessor's and the Trainee's dashboard cards list too.
  **Awaiting a reviewer** is a non-terminal state with a move whose actor has a `field:` or `role:` arm, someone other
  than the author (`AwaitsReviewer`): the Coordinator's stalled card, the programme admins' pending tile, and the
  assessor nudge, which adds only its need for a nominee in a field to mail. A pin resolves to its published version's
  row, the version a move is judged against, so a pin without one waits on nobody.

`DashboardStateLiteralTests` fails on a literal state comparison under `Features/Dashboards`, where the class came back
three times (T074, T203, T297).

A field is the same (T172, T263). A refusal of an activity's data names each field by its label ("Presenting problem: A
value is required."), and carries the fields' schema keys beside the message: `ActivityFieldsRefusedException`
(Application, `Features/Activities/Services`), an `InvalidOperationException`, so every catch and the audit row are
unchanged. `FieldKeys` lists each field the refusal is about once, in the order the message names it. It is thrown by
`ActivityService`'s validation refusal (the schema validator and `EncounterDateGate`), by the self-nomination guard, by
the refusal of a patched field the actor may not change, by `NomineeGate`, and by `ToolPermissionGate` (the field each
refused match came from; a literal `curriculum_item_id` names none). The tool gate's message names at most three refused
items and counts the rest, but its keys carry the field of every one, the uncounted ones last, so every field that
stopped the write is marked. A refusal about no field (a move the state does not offer, a missing
note) stays a plain `InvalidOperationException`. The key is never shown: the page uses it to mark the control whose id it
is (DESIGN.md § Form system).

### `validation` — how much of the form a move insists on (T105)

Every transition checks formats. Which `required` fields count is the transition's `validation`:

| Value | Counts | Use it for |
|---|---|---|
| `all` (default) | every visible `required` field in the schema | a move into a terminal state: completion must find the whole form |
| `owned` | only the `required` fields the mover may write in the state they are leaving | a hand-on: the trainee's submit must not wait for fields only the assessor can write |
| `draft` | none | a way out or back: cancel, decline, recall. A half-filled draft must be disposable |

`requires_fields` adds fields under every value; it means "additionally required for this step", never "the only
place requiredness lives". So the schema says what is mandatory — the CPSA seeds mark the assessor's rating and three
feedback fields `required` — and the workflow says when each move checks. The default is the strict value, so a
transition that declares nothing is checked more, never less; the serialiser always writes the value out. Before T105
every transition validated the whole schema, which made cancel and decline unusable on a half-filled form and forced
the seeds to hide the assessor's fields from the validator.

### `terminal` means "credit fires here"

Only mark a state terminal if reaching it should **count**. `CreditApplier` runs on any transition into
a terminal state, and an abandoned request still carries a filled-in `epa_id` — so a terminal `declined`
or `cancelled` awards curriculum credit for an assessment that was refused or withdrawn. Dead-end states
that are not achievements simply declare no outgoing transitions; that is enough to end the activity.
`SeedParseTests.NoSeededWorkflow_MarksAnAbandonmentStateTerminal` enforces this across every seed.

## Field ownership — `editable_by` (T070)

Who may *take* a transition is `actor`. Who may *write* a given field is `editable_by`, and it is declared
in three places, all optional:

```json
// workflow.json — the state gate
{ "key": "requested", "label": "Requested", "editable_by": "field:assessor_user_id" }
```

```json
// schema.json — the section gate, with a per-field override
{
  "key": "assessment",
  "title": "Entrustment",
  "editable_by": "field:assessor_user_id",
  "fields": [
    { "key": "overall_level", "type": "scale", "label": "Overall level" },
    { "key": "trainee_comment", "type": "longtext", "label": "Trainee's reflection", "editable_by": "subject" }
  ]
}
```

The builder's Form tab edits the section's and the field's rule ("Who fills in this section", "Who fills in this field",
T418), as written in this grammar, read back in words, and refused before saving when it does not parse or names a role,
a scope or a person field that does not exist. The state's rule is edited in the Workflow JSON.

Both take the same actor grammar as `actor` (`subject`, `creator`, `role:X`, `scope:X`,
`field:<key>`, combined with `|` for any and `+` for all).

**The effective rule is a conjunction:** the actor must satisfy the **state** rule *and* the field's own
rule, where a field falls back to its section's rule. Field beats section beats the default.

**The default is `subject|creator`**, which reproduces the pre-T070 `CanEditDraft` test exactly — so every
`ActivityTypeVersion` already published keeps its existing behaviour without a republish. Declaring nothing
changes nothing.

Four rules worth knowing before you author a type:

1. **A terminal state, or any state with no outgoing transitions, is writable by nobody.** A transition is
   the only save channel, so a form nobody can submit is a form that loses work.
2. **At creation the state gate is ignored** (`procedure_log` and `journal_club` have a terminal initial
   state and would otherwise be uncreatable), and the field rules are evaluated against **empty** data. A
   `field:` rule reads its answer out of `DataJson`; evaluating it against what the caller just submitted
   would let the caller name themself and unlock the fields the rule protects.
3. **A nominee field may name only an eligible person (T102).** A nominee field is every `user` field plus every
   field a `field:` rule names. Its value must be the exact id of a user who holds every role the field requires
   (`role`, default `Assessor`), belongs to the activity's stamped institution (the subject's, never the caller's;
   there is no Administrator bypass), is not deactivated (an administrator's lock or an erasure; a brute-force lockout
   does not count), and is not the activity's subject. A **changed** value is judged on every write, whoever makes it,
   including a withdrawal. An **unchanged** one is judged only when the author hands the activity on while still able
   to change it — the D20 clause the EPA→tool gate uses (T122) — so an assessor's own completion is never refused
   because they have since lost the role. The picker lists exactly the accepted set (`NomineeDirectory`). Enforced in
   `ActivityService` by `ThrowIfActorFieldNamesSubject` (the subject case, with its own message) and `NomineeGate`.
4. **Save and publish refuse an ambiguous nominee** (`ActorFieldRules.EnsurePublishable`): a section or field key
   declared twice, a `field:` rule naming no field or a field that is not `user`, and `options` or a `catalogue` on a
   `user` field. The check is not in the parser, so a stored version that predates it still loads.

**There is no hard-coded assessor-note field.** Assessor narrative is an ordinary schema field the admin
marks assessor-owned (`strengths` / `improvements` / `plan` on the CPSA seeds). That is distinct from
`ActivityTransition.Note`, which is a workflow annotation: it is what `requires_note` demands, it is shown
in the activity history, and it is invisible to credit and to reports.

**The builder has no editor for `editable_by` yet.** It round-trips through the visual builder unharmed. A state's
`editable_by` can be written in the Workflow tab's JSON; a section's or field's cannot be written by an operator at
all today, because the Form tab has no raw editor, so it comes only from a seed.

## Reassigning a waiting request (T359, T412)

While a request waits on its assessor, nobody may write the assessor field. The waiting state's `editable_by` names
the assessor and the field's own rule names the author, so the conjunction (rule 3 above) admits no one. A request
whose assessor is away, locked out or erased could only be cancelled and filed again. Reassigning hands it to someone
else in place.

**A platform action, not a workflow move.** `IActivityService.ReassignAsync` writes the nominee outside the DSL, for
every type alike. Two designs were rejected:

- A `reassign` transition (a self-move with a staff actor) declared in each seed. It would change twenty seed folders,
  and every type an institution builds would need one. Its actor grammar cannot say "only while the named person can no
  longer be named" (T412). It would also need the field-ownership conjunction loosened for staff.
- A staff write through `editable_by`, for the same reasons.

- **Which activities.** One whose current state waits on one named person, where `ActivityHolders.Resolve` answers
  `Person`. Every arm of the moves that lead on, other than the author's, is a `field:` arm, and all of them name the
  same user. The fields written are exactly those arms' fields (`ActivityHolders.HolderFields`), so the new person
  holds every move the old one held. Never reassigned:
  - a draft, which the author holds;
  - a finished or closed activity;
  - one waiting on a role;
  - one whose subject was erased (`ActivityFilingRules.SubjectErased`).
- **Who.**
  - **Programme staff**, as one of `ProgrammeScope.WaitingRoles` (Speciality admin, Sub-speciality admin,
    Coordinator), when the scope of that role reaches the activity. That is the reach of Waiting for assessors and of
    Send a reminder: `ProgrammeScope.Activities` plus the read rule. Never on a request of their own. The Institutional
    admin and the Administrator do not read that list and send no reminder, so they do not reassign either.
  - **The author** (subject or creator), only while the person named can no longer be named (T412). That is when
    `NomineeDirectory` no longer lists them: they were erased, are deactivated, lost the role or moved institution.
  - Never the assessor, who declines instead.
- **The new person** passes `NomineeGate` for every field written: an active holder of the field's roles at the
  activity's stamped institution, and never the subject. A refusal uses the gate's own sentence. The new person cannot be
  the one already named.
- **Concurrency.** The command carries the state and `UpdatedOn` the page read. A request that moved or was saved since
  is refused as moved meanwhile. A race past that check meets the activity's `xmin` token.
- **History.**
  - One `ActivityTransition` row with the reserved key `reassign` (`Workflow.ReassignTransitionKey`), from the current
    state to itself. It records who reassigned the request and their optional note. Its snapshot is the data that names
    the new person.
  - The history calls the move "Reassign". Its From → to column names the two people, read from the previous row's
    snapshot and this one.
  - No name is kept in free text, because erasure renames ids inside snapshots.
  - A reassignment never counts as a decision (Decided by you, Decided on yours), a filing, a return or a credit
    evaluation.
- **The wait restarts.** The reassignment row is the newest move, and `ActivityWaitClock` counts from it. The wait is how
  long the current holder has had the request. The overdue badge, the nightly nudge and a reminder's "waited N days" are
  about them. The history keeps the registrar's whole wait.
- **Reminders follow the holder.** A reminder already records whom it went to (`ActivityReminder.AssessorUserId`). The
  same-day block and the "Reminded … by …" line count only reminders sent to the current holder. The unique index is
  (activity, assessor, South African day).
- **Who is told.** The mails go after the commit, through `AccountNotices`, so a failed mail never fails the
  reassignment. They carry no free text, not even the note.
  - The new person gets the request mail ("‹mover› reassigned a Mini-CEX to you").
  - The former person gets "no longer with you" when they can still be mailed. The notice skips an erased or
    deactivated account.
  - The subject is told whom it is with now, unless the subject made the change.
- **Where.**
  - Waiting for assessors: "Reassign…" in the row, beside Send a reminder. It opens a dialog with the picker and an
    optional note.
  - The activity page, for its author while the named person can no longer be named: "Name another assessor".

## Credit rules

How a completed activity contributes toward curriculum progress is also data:

```json
{
  "counts_for": [
    { "curriculum_item_match": { "epa_field": "epa_id" }, "amount": 1, "minimum_level_field": "reasoning" }
  ]
}
```

That reads as: "when this activity is completed, it counts once toward the CurriculumItem matching the EPA chosen in the `epa_id` field, provided the `reasoning` field is at or above the CurriculumItem's minimum level." Different activity types have different credit rules; research outputs might not count toward EPAs at all but toward a separate "research portfolio" requirement.

### Which instruments may credit an EPA (T122)

A credit rule says *how* an activity credits; the curriculum item says *which instruments may*. Each
`CurriculumItem.PermittedToolsJson` is a sorted JSON array of `WbaTools` keys (Annexure A's tools column for the CPSA
catalogue), or null for "any instrument". It is checked against the instrument the activity's pinned version was
published as (`ActivityTypeVersion.WbaToolKey`, T179; for a create, the type's published key, which is the version it
pins):

- **Where:** on the write path, never at credit (D20), and per credit directive. Every target is checked at create. A
  changed target (a draft update or a transition patch that alters it) is checked wherever credit can still follow. An
  unchanged target is re-checked only when the author hands it on while still able to correct it: the mover is the
  subject or the creator, nobody else has acted yet, the mover can write that directive's field in the current state,
  and the move hands it on (credit can follow without coming back through where it started, `Workflow.CanReachTerminal`,
  or the mover loses write access to the field). A move from which credit cannot be reached (`cancel`, `decline` into
  a state nothing leaves) is never checked. So an assessor's completion (even one allowed to correct the EPA), a sign-off
  after assessment and a resubmission after a decline are never refused for an unchanged target. `CreditApplier` and
  the rebuild never read the list, so editing one never takes back credit already earned.
- **The picker agrees:** the EPA picker drops EPAs whose item forbids this type's instrument, using the same
  predicate (`ToolPermission.Evaluate`). If a keyed instrument may credit none of the subject's EPAs, the picker falls
  back to the unrestricted creditable set rather than emptying, and the write path's refusal names the instruments
  the curriculum accepts.
- **An unrated instrument is gated by its evidence EPA (T154):** a type that credits nothing (`"counts_for": []`) is
  judged on the field its schema names as `evidence_epa_field`, as if that were an `epa_field` directive
  (`ToolPermissionGate.GatedTargets`). The reflective exercise, the clinical audit and the portfolio review credit
  nothing (D7), but each is stamped as evidence for its EPA (T137) and the committee reads that, and a list names the
  instruments that are evidence for its EPA. So each is held to the lists by the same predicate, at the same moments
  (create, a changed target, the author's hand-on) and with the same message as a rated tool, and its picker narrows
  that field (`CreditRuleFields.ResolveNarrowedEpaFieldKeys`). A type that credits is judged on its directives alone:
  one crediting by EPA must credit through the pointer (`EvidenceEpa.EnsureCreditAgrees`), so the two are one target.
  Only an instrument is narrowed: a type with no key (a reflective note) keeps the claims filter (D21). The MSF
  release writes `msf_cpsa` rows through the staged path, which is not gated: a release covers every EPA the
  campaign declared (T121), and every v11.1 list names MSF anyway.
- **The self-assessment names no EPA (T170):** `self_assessment_cpsa`, page 8's fourth information source, credits
  nothing and declares no `evidence_epa_field`: it is the registrar's reflection on their milestones across every EPA.
  So no list binds it and no picker narrows for it, though it is an instrument (`self_assessment`, in the vocabulary
  and on no EPA's list). The committee snapshot finds it by that key, never by the type's: an institution's own form
  declared as this instrument takes the same slot (`SelfAssessmentEvidence`), its sign-off named by that form's own
  label for the field (`FinishingNominee`). **Known limits:** `period_from` after `period_to` is not refused (the DSL
  has no cross-field rule; the fields' help says "From the first day of the six months to the last", and
  `SelfAssessmentTests` pins the current behaviour); and a draft cannot be saved before `period_to`'s day, since the
  encounter-date gate refuses a future date at every write. That is kept: `period_to` is what places it in the right
  committee window, and the type's description says to write it on or after that day.
- **Permissive by default (D21):** a type with no key, an item with no list (or an unparseable one), a subject with no
  trainee profile and an EPA with no item are all unrestricted. An institution's own types are therefore unrestricted
  until someone picks an instrument for them in the builder ("This tool is").
- **One resolver:** the gate asks `CreditTargetResolver`, the credit engine's own item resolution, so it can never
  refuse or pass a different item from the one credit lands on. It asks for every item a target names, in force or not
  (D48, T196): a deactivated EPA's credit is paused, not cancelled, so its item is where the credit lands once the EPA
  is reactivated. Not being in force is never itself a refusal.
- **Seeds:** the catalogue stamps lists and seeded types' keys on CREATE only. An existing database got them from the
  T122 migration; afterwards, a difference from the catalogue is logged as a startup warning, never written.

### A deactivated EPA pauses credit (T158, T196, D48)

Deactivating an EPA takes its curriculum items out of force: the pickers stop offering it and no running programme's
progress page lists it as a target (`CurriculumItemsInForce.InForce`). An ended programme's record is not read from the
catalogue at all: it reads the list it ended with, kept on the profile when the end was recorded (`ProgrammeItems`,
T312), so an EPA paused after the end stays on it, marked "(no longer in use)". It does not refuse filing, and it does not cancel credit:

- **Credit is judged at the moment of credit**, the time of the transition credit is recorded against (the newest, the
  one `CreditApplier` builds its dedupe key from). An item is in force at that moment when its EPA is active, or the
  moment falls before `Epa.DeactivatedOn` (`CurriculumItemsInForce.InForceAt`, `Epa.InForceAt`). A completion while the
  EPA is inactive credits nothing and is stamped `CreditedItemCount = 0`, so the T108 warning explains it.
- **The rebuild judges each completion at its own moment** (`CreditSubject.Of`), so a rebuild while an EPA is inactive
  keeps the credit earned while it was in force and credits nothing completed since. It is the completion's moment, not
  the encounter's, because that is what the live path judged: a rebuild must reproduce it. Only the pause is judged as
  of that moment: which items the curriculum holds, their targets and their scale pins are today's, which is what makes
  the rebuild the repair after a curriculum edit.
- **Reactivating credits what was filed during the pause** (`UpdateEpaCommandHandler`, `ResumedEpaCredit`), for whoever
  may reactivate the EPA (a CollegeAdmin for a national EPA, the owning InstitutionalAdmin for a local one), with no
  Administrator rebuild. It credits the reactivated EPA's items only, adds to each completion's stamp, and writes what a
  rebuild would. Every read happens before the first mutation. It reads only completions that could credit: pinned to a
  version whose rules declare `counts_for`, in a state such a version ends in, and moved since the pause began
  (`ResumedEpaCredit.LoadCandidatesAsync`). A unique-index refusal at its save is told apart by reading back: a duplicate
  code says so, and anything else is a progress row another save opened first ("Save again").
- **A completion and its EPA's deactivation or reactivation are serialised on the EPA's row** (T230, `IEpaCreditLock`,
  `EpaCreditLock`), so each race ends with the credit a rebuild would write. The live completion
  (`ActivityService.TransitionAsync`) holds the EPAs its credit judges `FOR SHARE`, from before the plan reads whether
  they are in force until its save commits (`CreditTargetResolver.EpasJudgedAsync` names them: every item the
  directives match, in force or not). `DeactivateEpaCommandHandler` and `UpdateEpaCommandHandler` hold the EPA
  `FOR NO KEY UPDATE` before they read it, take the deactivation's moment under it, and commit with it. Whichever comes
  second waits and then runs on what the first committed. A reactivation that waited for a completion finds it among its
  candidates; a completion that waited for a reactivation reads the EPA as active; a deactivation that waited takes a
  moment after the completion's; a completion that waited for a deactivation reads the pause, and judges its own moment
  against it (a moment taken before the deactivation's still credits). Completions never wait for one another (shared
  locks). An optimistic token on the EPA row was rejected: a completion would have had to write the row, so every two
  completions on one national EPA would have conflicted. Not `FOR UPDATE` either: it also conflicts with the
  `FOR KEY SHARE` a foreign-key check takes, so every insert naming the EPA (a curriculum item, an entrustment decision,
  a pending one, an MSF campaign's EPA) would wait while a reactivation plans its paused completions. The hold is a
  `READ COMMITTED` transaction on the request's own context, and does nothing on any provider but PostgreSQL.
  `EpaCreditRacePostgresTests` drives each race from two connections.
- **A completion and the recording of its trainee's programme end are serialised on the profile's row** (T281 review,
  `ITraineeCreditLock`, `TraineeCreditLock`), the same way. Credit holds every profile of its trainee `FOR SHARE` from
  before the plan reads the end until its save commits: the live completion, after its EPAs and in the same transaction,
  and an EPA's reactivation, for every trainee among its paused completions, inside its change hold.
  `CompleteTraineeProfileCommandHandler` and `DeactivateTraineeProfileCommandHandler` hold the ended profile
  `FOR NO KEY UPDATE` before they read it, and commit with their save. An end that waited for a completion reads its
  credit and takes it back when the encounter is after the last day; a completion or a reactivation that waited for an
  end reads it and credits nothing after it. Without the hold an end could save alone while a completion credited an
  encounter after it, or its replay could miss a progress row a completion opened meanwhile, which neither the rows'
  `xmin` tokens nor the replay's mid-rebuild check can see. Completions never wait for one another; a second end of the
  same profile waits and is then refused (no longer active). The busy messages are `TraineeCreditLock.CreditBusy` and
  `EndBusy`. `ProgrammeEndCreditRacePostgresTests` drives the races, and `ProgrammeEndWritePathTests` fails a caller of
  `TraineeProfile.Complete` or `Deactivate` that takes no hold. The shared plumbing (open, join, give up, release) is
  `CreditHolds`: a hold taken while another's transaction is open joins it, and the owner's commit releases both.
- **A wait is bounded by the command timeout** (Npgsql's 30 seconds; nothing in Wombat sets another, nor a
  `lock_timeout`). A hold that gives up refuses the request with a busy message (`EpaCreditLock.CreditBusy` on a
  completion, `ChangeBusy` on the EPA's edit page) instead of Npgsql's "Exception while reading from stream". Nothing
  was changed, because every caller takes its hold before its first mutation, so the audit pipeline's catch commits only
  its own row. A server `lock_timeout` or `statement_timeout`, if an operator sets one, is refused the same way.
- **What the hold does not cover.** The Administrator rebuild takes no hold: one racing a reactivation, or an end's
  replay, meets it on the progress rows' `xmin` token or unique index, and one of the two is refused ("run again" /
  "Save again"). A rebuild that overlaps an end which takes nothing back (and so saves alone) judges the end as stored
  when it read it; it can credit an encounter after the end only if that encounter's credit changed since the last
  rebuild (a curriculum edit), and the next rebuild takes it out. An item
  added to the curriculum between `EpasJudgedAsync` and the plan is judged without a hold; a curriculum edit already
  calls for a rebuild. A deactivation or reactivation waits for every completion on its EPA that is in flight when it
  arrives, and longer if more keep arriving, up to the command timeout above. And the ordering rests on one clock: a
  completion takes its moment before it holds the EPA and a deactivation after, so two application servers would need
  clocks that agree to within a request.
- **One timestamp is the whole history.** Every earlier pause was closed by a reactivation that credited it, so only the
  current pause holds anything back. Deactivating an EPA that is already inactive keeps the moment its pause began.
  `CK_Epas_DeactivatedOn` keeps `IsActive` and `DeactivatedOn` in step; change them through `Epa.Deactivate` and
  `Epa.Reactivate`, and only under `IEpaCreditLock.HoldForChangeAsync`, taken before the EPA is read and committed with
  the save, with the deactivation's moment read once it is held (`EpaPauseWritePathTests` fails a caller that takes no
  hold). `IsActive` is init-only, so a stored EPA's flag cannot be set any other way.
- **An activity already filed against it keeps its EPA**, shown as "(no longer in use)" in its option list
  (`EpaOptionLabel`), because the pickers offer only EPAs in force. My activities and the Inbox mark it the same way
  (T231): `ActivitySummaryDto.EpaInForce` carries the flag the picker reads (`Epa.IsActive`, judged now), and
  `ActivityEpaLabel` prints `EpaOptionLabel.NoLongerInUse` after the title. So do the EPA's own page under My progress
  (its h1, tab and crumb) and its rating trajectory heading, the committee review page's trajectory headings
  (`EpaTrajectoryDto.EpaInForce`), which still chart the EPA's ratings, My progress's "No longer in use" group (My
  progress itself draws no trajectory since T355), and the admin's entrustment decisions list and My authorisations
  (`EntrustmentDecisionDto.EpaInForce`, filled by the shared `ToDto`), whose STARs deactivation leaves standing (T255).
  Each prints it through the shared `EpaLabel`, as `span.paused-mark` (T355, C13). The entrustment standing panel needs
  no mark: it reads only items in force (`.InForce()`).

## Rendering

One generic Blazor component tree takes a schema and an `Activity` and produces a form. One generic list view takes an `ActivityType` and a query, returns a table. One generic detail view renders the activity's data against its pinned schema version.

This means the Blazor code for "a Mini-CEX form" and "a research output form" is the *same* code. The only per-type code is the small amount of workflow-specific UI (buttons, state badges), which is also driven by the schema.

A trainee creating a new activity: picker of `ActivityType` → dynamic form from its schema → submit → landed in workflow initial state. No per-type Blazor pages.

An admin defining a new activity type: the form builder (with conditions, Move to section… and Repeat) → the workflow editor (two tables and a derived diagram) → the credit editor (a card a rule) → publish, each with its JSON behind Edit as JSON; or a copy of a published type to start from. No developer involvement. See "Builder scope" below for what is built and what is later.

## Builder scope — what is built, and what is later

The old Wombat shipped a builder that could limp through real institutional use; the replacement does better, and does
not chase polish that would never ship. T019 built the visual form editor with JSON editors for the workflow and the
credit rules, and flow 17 (T398) redesigned it. T019-b to -g were then replanned as one design flow
(`execution/knowledge/T019-builder-plan.md`, adopted 2026-12-02): F1, one `show_if` evaluator, landed first (T421), and
**flow 21 (T420)** built the rest on two foundations, cross-checked references (F2) and a model over the workflow and
the credit rules (F3). DESIGN.md § Builder layout is the page's contract.

**Built:**

- **The form editor** (T019, T398): a section list, a field list a section, the editor in place under its row, the live
  preview (the same `ActivityForm` registrars file with), Up/Down within a section, Form settings, `display_fields`.
- **Conditions** (flow 21, feature A): on a section or a field, "Shown: Always / Only when…", one condition a row (a
  field, a test, a value), several joined by "all of these hold" or "any of these hold", read back in words on the row
  and under the rows, with the preview saying what it hides now. The DSL holds groups (`all_of`, `any_of`) three group
  levels deep (§ Schema format); the editor writes one level, and keeps a deeper rule exactly as written, with its own JSON
  box ("kept as written"). The tests it offers are `ShowIf.OperatorsFor` the field's type, so it cannot write a
  condition the save would refuse.
- **Move to section…** (in place of drag-and-drop's cross-section move): a field moves to the end of another section,
  keeping its key and conditions; a section whose own condition reads the field is not offered. Publish says "Field 'X'
  moves from 'A' to 'B'.", never "removed": the warnings match a field by key across sections.
- **Repeat this section N times** (in place of repeatable sections): it writes N ordinary, numbered sections in the
  section's place (`‹key›_n`, `‹key›_n_‹field›`, "‹title› n"; the first copy keeps Required, the others are optional; a
  condition or `field:` rule inside the section names its copy's field), so the stored data stays flat and nothing
  downstream changes: `qi_project`'s three PDSA sections are exactly what Repeat 3 times writes. It refuses before
  writing, never repoints: a form setting in the section, a reference from outside the section to a field it would
  rekey, a key the form already holds. Nothing remembers that sections were repeated.
- **The workflow editor** (feature C, structured, not a canvas): the states and moves as two tables, each row edited in
  place (a state's key, label, Final and who may write the form in it; a move's key, From, To, who moves it with "Fill
  with" chips, how much of the form it checks, whether it needs a note, the fields it requires), and a diagram Wombat
  draws from them, never stored. It gives a state the "who may write" input T418 left out. The T018 engine is unchanged.
- **The credit editor** (feature B): a card a rule over today's grammar, Counts, Matches through (the form's EPA field
  setting) and Level from (a Scale field, or none), the rule read back in the same sentence a reader sees. A rule it
  cannot hold (a fixed level, a literal curriculum item, `curriculum_item_field`) is kept as written and changed under
  Edit as JSON. No `for_each`, tags or proportional amounts: the engine has none.
- **Edit as JSON**: on Workflow and Credit the JSON stays available to writers behind a disclosure, closed as the tab
  opens; open, it is the one source. The models round-trip through each DSL's own `Serialize`, so `HasUnsavedEdits`
  compares canonical to canonical, and anything a model cannot express is kept verbatim.
- **New from an existing type** (feature D): a published type the caller's list shows, not system-managed, copied into
  a new draft (`/admin/activity-types/new?from=‹id›`) with a new key, in a scope the caller may write. Its published form,
  workflow and credit rules are copied, never its draft; `SystemManaged` never; the instrument (`WbaToolKey`) is asked
  for, not copied. A new type's name may not be one another type on the caller's list holds.
- **Cross-checked references** (F2): a save refuses a `show_if` naming no field or a test its field's type cannot take,
  a condition that reads itself or makes a cycle, a `requires_fields` entry, a `minimum_level_field` or a
  `curriculum_item_field` naming no field (or a level field that is not a Scale), and the workflow's structural faults
  (§ Workflow format), each placed at its tab, row and control.
- The draft/publish lifecycle: published versions immutable, activities pinned to theirs, publish warnings.

**Later, filed only on a concrete ask** (the plan's § 3.3, the operator's 2026-12-02):

- **Drag-and-drop** reordering (was T019-b): Up/Down are the keyboard path and meet the 44px rule; Move to section…
  covers the one thing they could not do. Dropped.
- **Nested and repeatable data** (was T019-c): a true nested shape touches about twenty readers, erasure and credit
  keys. Repeat N times covers PDSA cycles and logbook rows with flat keys. Filed for the day a form needs an unbounded
  list.
- **The template library** (T019-g item 2): copy-from-existing plus the seeded types cover it. Dropped.
- **Drawn signatures** (T019-g item 3): they need a file store, erasure, export and PDF handling. Dropped; refile with
  file uploads.
- **A canvas workflow editor** with a stored layout (T019-d as written), a move label input (T352 item 4), and
  repointing references on Repeat (Q15's alternative): not built.

## What stays in code (and why)

Not everything survives the pivot to schema-driven. These stay hardcoded because the cost of making them data-driven exceeds the benefit:

1. **Identity, roles, and scope claims.** These are the foundation everything else checks against. Making them data means "who can edit the data that decides who can edit" — recursive and dangerous.
2. **Multi-source feedback.** Anonymity requires specific implementation: respondent tokens, aggregated views that don't allow de-anonymisation by counting, carefully audited viewing. Cannot be expressed as "a form with a workflow". Response links and respondent emails are short-lived operational data; on close, withdrawal or auto-close the implementation nulls the raw address and keeps nothing derived from it (T207 dropped the unsalted hash), so the released report cannot be traced back to a person through the application data model. A respondent is never named on an audit row (T205). Whoever runs a campaign sees its invitees' addresses only while it is a draft, listed so that one added by mistake can be removed (T247): a draft's invitees hold no working link and have given no response, so the list says nothing about anyone's answers. "Whoever runs it" is any coordinator at the trainee's institution and any Administrator, not only the one who typed the addresses; that is accepted, since each of them may add to the campaign, open it and read its report, but it means a second coordinator also knows who a one-person group is (T247 review). Removing one is refused once the campaign has opened, and its audit row names the invitation by id, never by address. From the open on, the campaign page counts invitees by respondent group only (T217). It also counts the links that did not reach their respondents, and its Resend sends each of those a new link, without ever saying whose (T251). What became of a link's mail is recorded on its invitation by the link it concerns, keyed in the mail by a key that is never a tag and never logged beside the address, and anonymising clears it. It is not nothing about the respondent: until T282 the worker logged the address it mailed at the moment it records, and that moment still ties the invitation to a line in any log kept from before then, so every save of an anonymised invitation writes the outcome cleared, whatever that save read, and a report that lands between a close's read and its save cannot survive on the erased row (`ApplicationDbContext`, T251 review). Whoever runs a campaign may withdraw it in any state before release (`MsfCampaignRules.IsWithdrawable`). They are the people who may release it, by the same caller rule. Withdrawing a campaign that has closed is the decision never to release its report, so it never becomes evidence and a committee review stops calling it awaiting release (T199). The command carries the state the coordinator's page showed, and refuses a withdraw confirmed on a draft or open campaign that has closed since, so that decision is never taken in the words of a different one (T199 review). A release and a withdraw both save under the campaign's `xmin`, so whichever saves second is refused and stores nothing, the release's staged evidence included. Creating a campaign, adding an invitee to a draft and opening it are new work, so each asks for a current trainee (an active profile, on an account that still holds Trainee and that no administrator has locked): a draft about a trainee who has since left or been locked cannot be opened, and so mails nobody (`MsfCampaignRules.EnsureCampaignTakesNewWorkAsync`, T284). A campaign already open carries on: its reminders and its Resend reach only people the open already asked.
3. **Committee decisions.** These are legally consequential (appeals, regulatory scrutiny) and their shape is determined by external rules, not the institution. They need dedicated domain code with strict invariants.
4. **Audit log.** The audit log must be append-only, tamper-evident, and cannot itself be editable by admins. Making it customizable would defeat its purpose. Important interactions with other hardcoded features:
   - **Data-subject deletion (T026) must not delete audit entries.** An audit entry records that an *action occurred*; the subject's identity is a foreign key but the record of the action is legally and operationally independent. POPIA/GDPR allows retention of audit data for accountability purposes even after a deletion request. T026's deletion path must null or pseudonymise the `ActorDisplayName` field but leave the entry itself intact.
   - **Retention window is configurable per deployment.** The `AuditLogRetentionJob` uses a 2-year active window (entries older than 2 years are moved to `AuditEntryArchives`). An institution whose governing body specifies a different active period can adjust this window via configuration; the 7-year total retention (2 active + 5 archive) before cold-storage export is the default, not a hard limit. See `INFRASTRUCTURE.md` for the full lifecycle table.
5. **Data subject rights.** POPIA/GDPR compliance is a regulatory obligation; it must be predictable and testable. Hardcoded.
   - **Erasure ends what is open about the person and keeps what is settled (T258).** `ErasureExecutor` moves every
     reference to the person to a pseudonym no account holds, and then:
     - **Profiles.** Every trainee profile moves, not only the first. One still active is deactivated with the erasure day
       as its last day (`TraineeProfile.Erase`: `DeactivatedOn`, `IsActive` false; D49 reads it). One that had already
       ended keeps its recorded end. Every assessor profile moves too. An assessor profile has no active state: it is a
       directory entry, and the assessor list drops one whose account is gone.
     - **Committee reviews.** A review still open (Scheduled, InProgress or Decided: `CommitteeReview.OpenStates`) is
       withdrawn with a recorded reason (`CommitteeReview.Withdraw`, state `Withdrawn`, `WithdrawnOn` and
       `WithdrawalReason`, which the review page shows, the day on the South African calendar). The decisions staged at it
       are removed, since only ratifying issues one. Its snapshot, agenda and any unratified decision stay as the record
       of what happened. The pages read it as withdrawn: its list outcome is "None: the review was withdrawn" (formative
       too), a decision it recorded is said never to have been ratified, nothing is said to be coming or staged, and the
       MSF notices beside its snapshot say nothing, since nothing more is weighed at it.
     - **Multi-source feedback.** Every campaign about the person not yet released is withdrawn (`MsfCampaign.Withdraw`),
       which anonymises its invitations as any withdrawal does: every state `Withdraw` accepts, which is all but Released
       and Withdrawn (Draft, Open, UnderReview, and Closed, which nothing produces today). So no invitee is added, and no
       release writes activities about someone who has left. Under review is included: its report could only be released
       to the person. A campaign withdrawn by an erasure records no reason, as no campaign withdrawal does.
     - **Data-rights requests (T387, F3, Q11; review S1).** Every request of the person is kept as the record of what was
       asked and decided, under the pseudonym (`RequesterDisplayName`), the approving one included; where the person
       decided a request or recorded a correction, `DecidedByUserId` and `AppliedByUserId` carry it too. Their other open
       requests (Submitted, and an approved Rectification) are withdrawn (`DataRightsRequest.WithdrawOnErasure`), since
       nobody may decide or carry through a request of someone who is gone. What the person typed goes as well (the
       operator's decision, 2026-10-30): on every one of their requests the reason, and each correction's value before and
       after, read "Erased with the person's data on ‹day›." (`DataRightsLabels.ErasedText`, the erasure's South African
       day), so a pseudonymous request does not name the person in their own words or in a corrected name. The staff's
       decision note, and the record a correction names, are the staff's, and are kept. All of it tracked, in the
       erasure's save, so a request changed elsewhere meanwhile is refused on its `xmin` as `PersonChanged`.
     - **Kept, under the pseudonym.** Ratified reviews, and a review under appeal (its decision is ratified; the appeal
       body can still answer the appeal, which reads no evidence and issues no STAR). Issued STARs, released feedback
       reports, activities, progress and audit entries.
   - **No committee review refuses an erasure request (T258 review).** T026 refused a request while a review of the
     requester was Scheduled, InProgress, Decided or UnderAppeal, because an erasure then left the review running under
     the pseudonym. Approval now ends the open ones and keeps the one under appeal answerable, so the refusal only
     contradicted it: a request made before a review was scheduled withdrew it at approval, while one made a day after
     was refused for the same review. Whether the person may be erased is the approver's decision, taken on the request.
   - **All of it or none of it.** The erasure runs in one transaction, and a failure leaves nothing tracked. The audit
     pipeline saves the same context from its catch, so anything still tracked would otherwise commit without the rest,
     along with the request's approval. The request's approval and its completion are written by the erasure's own save,
     inside the transaction (the approving handler marks both before the erasure runs), so no erasure stands under a
     request left merely Approved. A refused erasure leaves the request as it was, ready to approve again. A row about the
     person that changed while the erasure ran (a campaign closed by the auto-close job, a review ratified) fails the save
     on its concurrency token, and the approver is told so in words (`ErasureExecutor.PersonChanged`, whose sentence is
     `DataRightsRefusalSentences.PersonChanged`, T387), not EF's. Those
     rows are saved before the account is touched, so their conflict is never read as the account's. The account's own
     writes go through Identity, whose user store reports a refusal as a failed result, not an exception: each result is
     checked (T156), a conflict is refused as `PersonChanged` too, and any other refusal fails the erasure naming the step
     and Identity's code, so no erased account keeps a role or an institutional sign-in.
   - **Activities, nominees, addresses and the lock (T276).** An activity about the person still in its workflow is
     withdrawn by the move its author could have made (`Workflow.AuthorsWithdrawal`, such as a Mini-CEX's `cancel`; never
     an assessor's `decline`), with the erasure's words as its note and the approver as its actor. One whose workflow offers
     its author no withdrawal from where it stands stays there, and `ActivityService` refuses every move and save on an
     activity whose subject an erasure record names (`ActivityFilingRules.SubjectErased`), so none credits the pseudonym.
     Such an activity is in no queue or inbox either: `ErasedSubjects`, the one predicate, is applied where the waiting
     reads narrow (`WaitingStates.Narrow`: Waiting for you, Needs you, Waiting for assessors, the user page's requests,
     the assessor nudge) and by the draft reminder, so a stuck one never waits on a reviewer for ever.
     Every nominee field naming the person, in any activity's data and in its history rows' snapshots, names the pseudonym
     (`ActorFieldRules.RenameNominee`, the one walker). Their address goes from every invitation to respond on someone
     else's campaign (`MsfInvitation.Anonymize`) and from every account invitation sent to it (the pseudonym in its place;
     an unused one revoked). The erasure holds the person's account row from its first statement (`FOR NO KEY UPDATE`);
     scheduling a review, creating a campaign and admitting hold the same row (`IPersonErasureLock`) from before their
     checks to their commit, so a record about the person created meanwhile lands either before the erasure, which ends
     it, or after, when its check refuses the erased person. Mark complete and Deactivate take the account row too, before
     the profile, in the erasure's order (account, then profile), so the two never deadlock.
   - **Approving an erasure is confirmed (T387, Q3, Q19, F5).** Until T387 it asked for no confirmation and listed
     nothing. The request page reads what it would end (`GetErasureForecastQuery`, gated as the command: the open reviews
     named at the caller's institution and counted elsewhere, the campaigns, the person's other open requests, the
     programme) into a dialog that opens on Cancel; the result names what the erasure did end (`ErasureOutcome`, counted
     where each was ended). The erasure of Wombat's only active Administrator is refused (F9).
   - T238 keeps a pseudonym out of every new scope. T258 ends what was already open when the erasure ran.
6. **Institutional SSO.** Protocol-level code.
7. **Notification primitives.** The queue, worker, templates live in code. *Which* events trigger notifications can be data (part of the workflow definition).

A useful mental model: **the platform is code; the content is data.** Identity/roles/audit/committee decisions are platform. Activity forms and workflows are content.

## Querying the jsonb store

Postgres `jsonb` is the right storage for `Activity.Data`. Indexes:

- GIN index on `Data` for containment queries (`WHERE Data @> '{"history": 4}'`).
- Expression indexes on specific frequently-queried paths (`Data->>'epa_id'`).
- Strongly-typed columns for the few fields every activity has: `SubjectUserId`, `ActivityTypeId`, `CurrentState`, `CreatedOn`. Don't put those in jsonb.

Query patterns:

- "All activities for trainee X of type Y" — indexed.
- "All activities of type Y with field `reasoning` at or above 4" — GIN-indexed.
- "Curriculum progress for trainee X" — reads the trainee's `CurriculumItemProgress` rows, one per (item, semester), which `CreditApplier` writes at each terminal transition, and reads them against each item's per-window target through one shared read model (`QuotaProgressCalculator`, T130). It never re-queries Activities: the tally is the materialisation, and `RebuildCurriculumProgressCommand` is the one thing that recomputes it from the activities. So a row also carries what a reader needs about its last encounter: the date (`LastObservedOn`) and whether anybody stated it (`LastObservedOnDeclared`, T219), because an undated activity's date is only the day its form was created and My progress marks it as such (`EncounterDate.Label`). On a tie the date is stated if either encounter stated it, so a rebuild reproduces the flag whatever order it replays in. Which windows hold a target is `QuotaWindow.For`, judged with both ends of the programme: the start (D14, D42) and the actual end, `TraineeProfile.EndedOn` (completion or deactivation, never the expected completion date). A window the programme ended in before its last month is exempt, and one after the end is outside the programme (D49, T209). The end is recorded when the profile ends, so it is never after today on the South African calendar (a later day would hold the trainee to every window up to an end that has not happened), never before the start, and the start may not later move past it. Credit lands in the encounter's semester whatever the trainee's dates, with one exception at the end: an encounter observed after the programme's last day credits nothing on that profile (`TraineeProfile.IsAfterEnd`, T281), in `CreditApplier.PlanAsync`, so the live completion, the rebuild, the replay an EPA's reactivation runs and the transition stamp all apply it. Such an activity is kept, not refused at filing (the end is often recorded after the fact, on work already filed), and its completion is stamped as crediting nothing, which the activity page warns of. Because the end is often recorded weeks after the last day, recording it (`CompleteTraineeProfileCommand`, `DeactivateTraineeProfileCommand`) takes back credit already given for encounters after it: when any such completion has credited, the end is saved with a replay of that trainee's credit (`CurriculumProgressReplay`, the rebuild's own), in one save, and put back if the replay fails. The replay is handed the end being recorded (`CreditSubject.PendingEnd`), because it is not saved yet; every other plan reads the profile as stored. It is the rebuild's own for one trainee, so it also re-scores their history against today's curriculum and re-stamps their completions wherever they were filed. Both ends hold the profile against every completion of the trainee's while they read and save (`ITraineeCreditLock`, below). So an ended programme's page and export count only what was observed up to its last day. MSF coverage follows the same rule: a campaign that closed after the last day covers nothing on the profile (`GetMsfCoverageForTraineeQuery`). Otherwise only the target is waived. The trainee's own reader (`TraineeQuotaProgressReader.ReadAsync`, My progress and the trainee dashboard) reads their preferred profile: the current programme on today, or, when there is none, the one they ended on, as on its last day, against the list of items and targets it ended with rather than today's catalogue (`ProgrammeItems`, T312), with every window back to its start and marked as ended (`TraineeCurriculumProgressSummaryDto.Ended`, T252), as the portfolio export reads it. A graduate, whose completion removed the Trainee role, still reaches the page through a `trainee_record` claim issued to anyone holding a trainee profile.

Reports that aggregate across all activities in an institution will be the slow case. Acceptable for now; accelerate with materialised views if needed.

## Versioning and migration

An `ActivityType` can be edited. When it is, its `Version` increments. New activities use the new version. Old activities keep their pinned version and can still be read, edited (within their workflow rules), and displayed — the renderer takes the activity's `SchemaVersion` and fetches that version of the schema.

If a schema change is incompatible with existing data (field removed, field type changed), the admin UI warns and requires a migration step: either leave old activities alone (safe default) or run a small transformation (a tiny DSL) over the old data.

No automatic schema rewrites on existing activities. Ever. Old data is sacred.

**One recorded exception while nothing is live (W-007).** T137's migration (`20260924123852_T137_ActivityEvidenceEpa`)
added `evidence_epa_field` to stored schemas, published versions included, wherever the version's own credit rules or
its only `epa` field decide it. It then stamped `Activities.EpaId` from the data. The pointer is inert: nothing
rendered, validated or credited changes. Without it, an in-flight activity pinned to a pre-T137 version would have its
backfilled `EpaId` reset to null on its next transition. When Wombat takes on real users this exception closes with
W-007: a later pointer of this kind needs a resolver fallback for old versions, not a rewrite.

### Who reads the live type and who reads the pin (T416)

`ActivityType.SchemaJson`, `WorkflowJson` and `CreditRulesJson` are the **current published** version: what a NEW
activity is filed against. Anything that judges, labels or counts an activity that already exists reads the activity's
pinned `ActivityTypeVersion` (`ActivityTypeId`, `SchemaVersion`), and never falls back to the live columns: publishing
always writes the version row, so a pin with no row is a type that is gone, and reads as "no form, no workflow, rates
nothing, credits nothing". The audit of every reader in `src/`, 2026-12-02:

| Reader | Reads | Verdict |
|---|---|---|
| `GetActivityTypeEditorQuery`, `SystemManagedWording`, `ActivityTypeSeedRefresher` | live (and staging) | Right: the builder and the seed refresher compare and edit the type itself. |
| `ListActivityTypesQuery` (the type picker and its EPA narrowing) | live | Right: what a new filing would be judged by. |
| `ActivityService` create (`ParsePublished`, the create-time gates, `StageCompletedAsync`) | live | Right: the new activity is pinned to the current version in the same step. |
| `GetFileAgainSourceQuery` (the copy's form and tool check) | live | Right: "file again" files a new activity on the current version. Its decline lookup reads the source's pin. |
| `ActivityReferenceDataService.GetRatedLevelOptionsForActivityTypeAsync` (an MSF release's level) | live | Right: the release writes new rows on the current version. |
| `ActivityService` transitions, save, reassign, credit (`CreditApplier` is handed the pinned version) and `ActivityDto` | pin | Right already. |
| `CreditReplay`, `ResumedEpaCredit`, `ActivityWaiting`, `AttributedRatings`' ladders, `EntrustmentScaleReferences`, `ErasureExecutor`, the portfolio PDF's schemas | pin | Right already. |
| `RatedActivityTypes.LoadAsync` (is a type rated) | was live | **Fixed:** a type MAY hold rated rows when any of its versions rates; a row is rated when its pinned version declares `rated_level_field` (`RatedEvidenceProfile.IsRatedInstrument`). The trajectory, the sampling report and the committee snapshot all follow. |
| `RatedEvidenceProfiles` (a pre-T126 version borrowed the type's live `rated_level_field`) | was pin, else live | **Fixed:** the pin alone. |
| `PinnedWorkflows`, `PinnedForms` (`ActivityRowDetails`), `DecidedOnYours`' credit test, `PortfolioPdfService`'s workflows, `LoadSourceBucketsAsync` | was pin, else live | **Fixed:** no live fallback. |

So a republish that renames a field or a state, or stops rating, changes nothing about an activity filed before it:
`ActivityCompletionLoadTests`, and `GetEpaTrajectoryForTraineeTests.ARepublishThatStopsRating_LeavesTheRatingsFiledBeforeItCharted`
and `ARowPinnedToAVersionThatRatesNothing_IsNotCharted_ThoughItsTypeRatesNow` hold it. A new reader of an existing
activity reads the pin.

### Moving an activity to the current version (T171, D64)

A pin is for life unless someone asks to move it. `MoveActivityToCurrentVersionCommand` (`ActivityService.MoveToCurrentVersionAsync`,
`ActivityService.CurrentVersion.cs`) moves an activity filed on a superseded version onto its type's current one, and the
activity page offers it as a card, "Move to version n" (`CurrentVersionCard`), only where `ActivityDetailDto.CurrentVersionMove`
says the rules allow it. The rules are D64 (`knowledge/EPA-PROGRAMME.md` § 3):

- **Who:** the author (subject or creator) while nobody else has acted, or an Administrator.
- **When:** the activity's state is final in neither version and exists in the current workflow.
- **Credit:** refused unless both versions credit alike: credit rules compared canonically (parsed and serialised, never
  the stored jsonb against serializer output), the same instrument, and the same `scale_key` on each rating credit reads.
  So D8's premise holds: what an activity counts for is the version it was filed on.
- **Fit:** the stored data, unchanged, against the current form: no value in a field it lacks or hides, formats as
  `validation: draft` checks them, no `field:` field naming the subject, the nominee gate on each nominee whose rule
  changed, and the encounter-date and EPA→tool gates only where the current form reads the date or evidence EPA from
  another field. All before the first mutation; a refusal is answered in words, by label.
- **Writes:** `Activity.MoveToVersion` (the version and the moment), the encounter date and EPA re-stamped from the current
  form, and an audit row `ActivityMovedToCurrentVersion` with both versions and the actor. Never the data, never credit,
  and no history row: every reader of an activity's last move would read one as a move.

The motivating case is a request whose old version left the assessor's fields to the author (T107 lists its Complete as
unavailable): the author moves it, and the assessor completes it on the current form.

## Trade-offs, honestly

**What this buys you**

- A new activity type is an admin task, not a developer task.
- Regulatory or institutional changes ("add a reflection on patient safety to every Mini-CEX") are a schema edit.
- The same platform serves WBAs, reflections, research, teaching, QI, journal club, course attendance, and anything new the RCP decides to require next year.
- The Wombat rewrite matches the original Wombat's intent.

**What it costs you**

- Type safety drops for the activity data. The compiler does not know what fields exist; tests have to cover shape.
- Queries over activity data are slightly slower than over typed columns, and considerably slower if you neglect indexes.
- Debugging "why didn't this transition fire" is harder when the answer is in a JSON document somewhere.
- The admin UI for building schemas and workflows is itself a non-trivial amount of work. That's T017–T019.
- "No-code" for the admin still means "learn the form builder, understand schema versioning, understand credit rules". It is dramatically less work than a PR, but it is not zero work.
- Since flow 21 (T420) the workflow and credit tabs are structured editors, with the JSON behind Edit as JSON for what they cannot hold (a credit rule's fixed level or literal item, a condition deeper than one group level). Those rules are kept as written and shown in words, but changing them still means editing JSON.

**The 80/20 line**

Roughly 80% of the things admins want to add — forms with workflows — fit cleanly into the platform. The other 20% (anonymous MSF, committee decisions, novel authentication, audit) will always be developer work. Make peace with that ratio; don't try to build a platform that covers 100%, because that's how you end up writing Salesforce instead of Wombat.

## Relationship to the original plan

The following original tasks change shape:

- **T007 (Assessment aggregate)** becomes **seed Mini-CEX, DOPS, CbD, ACAT as activity types** on top of the platform. The state machine is expressed in each activity type's workflow JSON, not in C# methods on an aggregate.
- **T008 (Assessment workflow commands & UI)** becomes **generic activity commands & generic activity renderer**. One set of handlers for all activity types. One set of Blazor components.
- **T009 (STAR reflection)** becomes **seed STAR reflection as an activity type** with a schema that has four longtext fields.
- **T011 (Role dashboards)** still builds per-role dashboards, but the dashboard widgets query activities generically ("pending activities where I'm the assessor", "my recent completed activities") rather than per-type.
- **T013 (Architecture tests)** adds tests that the activity platform enforces its invariants: every activity type has a valid schema, every transition references valid states, every activity's `Data` conforms to its pinned schema version.

The tasks that do not change shape and remain required:

- T001–T006 (scaffold, identity, org hierarchy, curriculum structure, invitation flow, profiles)
- T010 (web layout & auth)
- T012 (email infrastructure)
- T014 (seeding)
- T015 (Linode deployment)
- T016 (smoke test & handover)

The new tasks T017–T027 introduce the platform, the specific hardcoded workflows that cannot be data, and the real-world features from the previous evaluation.

See `PLAN.md` for the re-sequenced list.
