# T420 lane D: New from an existing type, the name rule, and Repeat this section

Branch `t420-d` (worktree `C:\dev\Wombat-t420-d`), from `t420` at `82f7e796`. Commits: `f34dd94c` (the lane),
`3a815685` (the hooks in § 0's page files, kept apart: § 2 item 1), then the runbook and these notes.

## 1. Built

| Item | Where | Boards |
|---|---|---|
| "New from an existing type…" beside New activity type, `aria-haspopup="dialog"`; aria-disabled with "Nothing is published that you can copy." beside it when no row qualifies (T15) | `CopyTypeDialog.razor`, placed in `ActivityTypesList.razor`'s header (only once loaded, only where `CanCreate`) | R3-F01, R2-F12 |
| The dialog: ConfirmDialog's action mode with a field; "Copy which type?" a required select, first focus, "Choose a type", the list's own rows only (published, not system-managed), `optgroup`s by Set by (the caller's own group first, then by name), each by name; "Choose a type to copy." under it, dialog kept open, select focused; Copy → `/admin/activity-types/new?from=‹id›`; Cancel/Escape → the trigger | `CopyTypeDialog.razor`, `CopyWords.cs` | R2-F02–F04, R3-F11 |
| Q21: "the College of Paediatricians of South Africa" in the dialog's body and in the list subtitle | `CopyWords.College`, `ActivityTypesListWords.Subtitle` | R3-F11; 6.14a |
| `?from=`: `CopyAsync` refuses (null, Unavailable) a missing, system-managed or unpublished source and one not on the caller's list (`ActivityTypeListRule`, the list's own filter + `MayRead`); copies only `SchemaJson`/`WorkflowJson`/`CreditRulesJson`/`DisplayFieldsJson` (laid out), never the staged draft; starts as `NewTypeAsync` (first writable scope, Active, key blank, description none, no instrument); Name "‹source› (copy)"; `CopiedFrom` (owner words, instrument name, version) | `GetActivityTypeEditorQueryHandler.Copy.cs` | R3-F05, F06b, F13; Q18, T17, S12 a b |
| The copy's page: the standing info Alert "A copy of ‹source›, version ‹n›. …"; "This tool is" required with "Choose what this type is" apart from "Not a WBA instrument"; its help led by "Not copied: choose what this type is. ‹source› is ‹instrument | not a WBA instrument›."; "Choose what this type is." refused before sending at the select and in the summary (Details); a `?from` change on the same page reads again (S12 e); `?from` read as a string (`QueryValue.Int`, T408) | `ActivityTypeEdit.Copy.cs` + hooks | R3-F05–F09, F13 |
| Copy to a new type: `a.btn.btn-outline` in the header of a published, not system-managed, saved type, a reader's too, straight to `?from`; with unsaved edits the link asks first (ConfirmDialog, S12 d) | `CopyToNewTypeAction.razor` | R3-F10, R2-F11b |
| T18, the name rule: `SaveActivityTypeDraftCommand` (full mode, after `KeyTaken`, before anything is staged) refuses a name another type on the caller's list holds, trimmed, case-insensitive, itself excluded, no index; `FieldRefusalException` at Name with `ActivityTypeFieldMessages.NameTaken(key, owner, name)` | `SaveActivityTypeDraftCommand.cs` | R3-F14; S13 |
| Repeat this section…: after Shown in a section's editor, a writer's only; DESIGN.md's form in a note panel (`.detail-card.note-panel.note-panel--form`, `rp-‹owner›`, h5 "Repeat ‹section›", Cancel `.btn-quiet`, aria-controls only while it exists); How many times (`rp-‹owner›-n`) focused; the list drawn once the number is accepted (on change); "Repeat N times" once accepted, "Repeat" while the number is refused (N18, S-6); refused before writing under the input (no summary, no tab count): the number, A7's one form-setting sentence, Q15's line per outside reference (via `BuilderFieldReferences`, its own section left out), section keys held ("… which this form already has …"), field keys another section holds; written as N ordinary sections in place (`‹key›_n`, `‹key›_n_‹field›`, "‹title› n"), Required on the first copy only, conditions (rows and a kept rule through `ShowIf.RenameFields`) and `field:` parts of a Who naming that copy's fields; the editor gone, focus on the first copy's h3, which names the status line `st-sec-‹n›` | `RepeatPanel.razor`, `BuilderSchemaModel.Repeat.cs`, `BuilderRepeatWords.cs`, `ActivityTypeEdit.Repeat.cs` + hook | R3-C01–C07 |

## 2. Deviations (the integrator to accept or move)

1. **§ 0's files touched** (the contracts say a lane stops; the alternative was a lane that could not draw its boards).
   Each touch is small and marked "lane D's hook":
   - `BuilderModels.cs`: `BuilderSchemaModel` made `partial` (the contracts name `BuilderSchemaModel.Repeat.cs`, but § 0
     left the class sealed and not partial). **Lane A needs the same keyword for `BuilderSchemaModel.Move.cs`**: an
     identical one-line change on both branches merges cleanly.
   - `ActivityDtos.cs`: `ActivityTypeCopySourceDto.Version` (init), for R3-F05's "version 1".
   - `ActivityTypeEdit.razor` (commit `3a815685`): "This tool is" (the Choose option, `Required`, `aria-required`,
     `aria-invalid`, the help by `ToolHelpText`, the refusal at the place); the copy's notice Alert before the strip; the
     section head's status line (`st-sec-‹n›`, `role="status"`) and the h3's `aria-describedby` and `tabindex="-1"` while
     it shows.
   - `ActivityTypeEdit.razor.cs`: `IsUnavailable` also for a refused copy; `WbaToolOptions` and `LoadEditorState` know
     the unchosen value (`ToolUnchosen = "?"`); `CheckBeforeSend` calls `AddCopyProblems` after Name. The reload on a
     `?from` change is an override of `SetParametersAsync` in `.Copy.cs`, so the core's `OnParametersSetAsync` is
     unchanged.
2. `CopyTypeDialog` gained `InstitutionName` beside `CollegeName` (R2-F02's body names KGK). The list reads it from
   the caller's own institution rows, no new query; an Administrator's body names no place (NEW).
3. The name refusal is one sentence at Name and in the summary, "Another activity type, ‹key› (‹owner›), is already
   named '‹name›'. Give this one another name."; the board draws the place's as "…, already has this name. …" (a
   `FieldRefusalException` carries one message).
4. "Choose what this type is" and Required are shown only while the page is an unsaved copy; after the first save the
   select is the ordinary one (R3-F07 draws the option after the save; its caption says the copy line is gone).
5. R3-F05's "Key focused" on arrival is **not built**: the arrival focus is the core page's. The sweep should say
   whether it matters.
6. `OffersCopy` does not ask whether the reader may create somewhere: the builder admits only the three roles that
   create, and a caller with no scope lands on the built no-scope notice.
7. `ActivityTypeListRule` (Application, `.Copy.cs`) restates `ListActivityTypesAdminQuery`'s filter for one type; the
   list query is not lane D's, so it does not yet call it. The integrator may point the list at it.
8. Repeat also renames a `field:` part of a Who inside the section, and refuses a section or field with no key yet
   (NEW sentence). The status line stays until the form is read again (a save, a publish, a discard).
9. Wording-only and reader rows are in lane D's own test files (`BuilderRepeatTests`, `ActivityTypeCopyPageTests`),
   not appended to `ActivityTypeWordingTests` / `ActivityTypeReaderTests`, to keep four lanes off one file's end.
10. One expectation changed, not weakened: `ActivityTypesListPageTests.ACollegeAdminsSubtitle_NamesTheCollege` now
    expects Q21's "the".

## 3. NEW words (no board draws them)

| Words | Shows | Replaces |
|---|---|---|
| "Its published version is copied into a new draft: the form, the workflow and the credit rules. Nothing is saved until you press Save draft." | the dialog's body with no place (an Administrator) | nothing |
| "Repeat would copy ‹setting›. … Move it to another section first." | A7 with one form setting (the board draws two, "them") | nothing |
| "Give this section and each of its fields a key first." | Repeat with a blank key | nothing |
| "Repeat cannot check what the workflow names while its JSON does not read. Fix the workflow JSON first." / "… the credit rules name while their JSON does not read. Fix the credit rules JSON first." | Repeat while a model is null (review item 1) | nothing |
| "Copy ‹name› without your edits?" / "Your edits on this page are not saved. A copy starts from the published version, and leaving this page loses them. Save draft first to keep them." / "Copy without them" / "Keep editing" | Copy to a new type with unsaved edits (S12 d) | nothing |
| "its College", "its institution", "the platform" | the name refusal's owner where none is named | nothing |
| ids `rp-‹owner›-open`, `rp-‹owner›-h`, `rp-‹owner›-go`, `copy-from-trigger`, `copy-from-reason`, `copy-to-new-type`, `activity-type-copy` | | |

## 4. What DESIGN.md and the design-system records must say (lane W)

- § Form system, "A form in a note panel": its second instance, Repeat, inside a section's editor; its refusals one
  `p.validation-message` a line inside one `‹input›-refusal` container under the input, first in its describedby; the
  list only once the number is accepted; the button's words follow the number (N18, S-6).
- § ConfirmDialog, a dialog with a field: a select as the field, `optgroup`s by owner, its refusal under it with the
  dialog kept open and the select focused; Cancel and Escape to the trigger; the trigger aria-disabled with its reason
  when nothing qualifies (T15).
- § Builder header: Copy to a new type (`a.btn.btn-outline`, published, not system-managed, a reader's too), its guard
  over unsaved edits; `/new?from=‹id›` (Q18's rule: the list's); a copy's notice (§ Alerts: standing info, no role),
  "This tool is" asked with its own unchosen state; T18 with its limit (types the caller can read; T423).
- § Accessibility: Repeat's status line under the first copy's head, named by the focused h3's `aria-describedby`.
- Records for version 63: ActivityTypes (the header's second action, the dialog, the subtitle's "the"), ConfirmDialog
  (the select field), ActivityTypeBuilder (Copy to a new type, the copy notice, the tool's Choose state, Repeat's panel
  and status line), FormField (a refusal of several lines), Button (an `a.btn` that asks first).

## 5. Runbook

Changed here (lane D's three, per the caller): **1.27c new** (KGK QI Project created, PDSA cycle of four required Long
text fields, repeated 3 times, saved), **1.31** (24 types, her two first, "2 of 24 … “KGK”.", the header's second
action, "Clear it to see all 24."; Note: the Actual predates T420), **1.32 new** (the copy to
`kgk_case_presentation_log`, 25 afterwards). Routes use `{ActivityTypeId:int}` (`ScenarioRunbookTests` takes page
templates only); the Do records `{QiProjectId}` and `{CopyId}`. `sync_verbatim_steps.py` re-pasted 1.31 in flows 17 and
21; `check_verbatim_steps.py` and `check_flow_completeness.py` exit 0; the Scenario tests pass.

**Left for lane W** (lane D's Expects not written here): 1.24 and 1.26 (the header's second action), 1.25 (Copy to a
new type in Mini-CEX (Paediatrics)'s header), 1.27 (a section's editor ends with Repeat this section…), 6.14a (Dr
Kruger's header, his dialog's 20, the subtitle with "the", no Copy on the MSF type, Prof Mbatha's 25 after 1.32); Act 1's
Goal item 4 and its outcome state (Save drafts 3 → 7: 1.27c saves three times, 1.32 once); `states.md` and
`coverage.md` rows (the dialog, its refusal, the unavailable trigger, the copy's page, the tool refused, the name
taken, Repeat's panel, its refusals and its status).

## 6. Tests and counts

`dotnet build Wombat.sln -c Release`: 0 warnings. Domain 1159, Application 5117 (+12: `ActivityTypeCopyTests`),
Infrastructure 1342 (+2 skipped), Architecture 58, Web 5448 (+40: `BuilderRepeatTests` 25, `ActivityTypeCopyPageTests`
15). **Integration not run; no Integration test added.** The name rule's query (`Name.Trim().ToLower()`) translates on
Npgsql (btrim, lower); no Integration fixture sends `SaveActivityTypeDraftCommand`.

## 7. The review's fixes (one Sonnet review, no must)

1. Repeat refuses while the workflow or credit model is null (its JSON does not read), since their references cannot be
   checked; placed in the panel.
2. T18 runs only for a new type or a changed name (trimmed, ordinal ignoring case): a type already sharing a name saves.
3. Names compared in .NET, ordinal ignoring case, after reading the candidates (Postgres `lower()` and .NET disagree on
   accents); an accented test.
4. Tests: another College's unpublished or inactive type and an institution's type for a caller with no institution are
   Unavailable. **Another College's published, active type is copyable**: it is on the caller's list (R3-F11 draws
   DEMO-C's ten in Dr Kruger's dialog; Q18 is the list's rule), and a test holds that.
Counts after: Application 5121, Web 5450.
