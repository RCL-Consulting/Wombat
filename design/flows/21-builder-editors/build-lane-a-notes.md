# T420 lane A: conditions and Move to section (notes)

Branch `t420-a` from `t420` at `82f7e796`. Boards R3-A01–A18, R2-A06, R3-B01–B04, R3-G02's condition and moved-field
lines. Runbook 1.27b, 3.18 and 3.18b written here, as the lane brief asked.

## 1. Built

| What | Where |
|---|---|
| The Shown part: Always / Only when… (inner legend visually hidden), a `fieldset.condition-row` a condition (legend "Condition ‹n›"; Field by label and key in a section `optgroup`, leaving out the field itself, and for a section its own fields; Test from `ShowIf.OperatorsFor` in T2's words, in the boards' order; Value per type; Remove numbered, from two rows), all of / any of from two rows, the read, Add a condition, the never-all-hold warning `Alert` (standing text), Always keeping the rows until Save draft with its line | `ConditionPart.razor` + `.razor.cs`, `BuilderConditionModel.Edits.cs` |
| The kept rule (Q12): nested `ul.kept-rule role="list"`, "This rule is ‹n› levels deep…", Edit this rule as JSON / Close the JSON (`aria-expanded`, `aria-controls` `kj-‹owner›`), the box laid out by Wombat, its parse error at the box; Replace it (rows, "The rule kept as written goes…", Put back) | the same |
| A reader's and the wording-only mode's View: a `dl` "Shown" / "When …" or "Always"; a kept rule as the nested list | the same |
| The closed row's read under its meta line, for a field and a section ("Shown when …", "Shown by a rule kept as written: ‹n› levels deep.") | `ConditionRead.razor`, placed in `ActivityTypeEdit.razor` (§ 2.1) |
| The preview's hidden line (T3, A9): sections by title, then fields of shown sections, Q20's names, joined "A and B" | `PreviewHiddenLine.razor` + `.razor.cs` (`PreviewHidden`) |
| Move to section… (Q6, A10, S1, S2): other sections by title, "Move" aria-disabled with its reason until one is chosen, "Move to ‹section›"; the one-section and only-field sentences; the field lands at the end, its editor open, the focus on its h4, which names the `role="status"` line "Moved to ‹section›, at its end." until the next change | `MoveToSectionPart.razor`, `BuilderSchemaModel.Move.cs` (`BuilderSchemaMoves`), `ActivityTypeEdit.Conditions.cs` (`OnFieldMoved`, `MovedStatus`) |
| What the page refuses before sending: a row with no field, a value test with no value, a number test whose value is no number, each at its control, the row striped (S-5) | `ActivityTypeEdit.Conditions.cs` (`ConditionProblems`, `ConditionTarget`) |
| Publish (Q16, S1, S11): "Field 'X' moves from 'A' to 'B'."; "Field 'X' moves into 'B', whose rule / condition / rule and condition it now follows."; each added, changed or removed condition by label and option label; the rating field a condition can now hide | `BuilderPublishWarnings.Form.cs` |
| Words | NEW `BuilderConditionWords.cs` (with `ConditionFields`, the one reading of a field's name, type, options and EPA code for reads) |

Tests: `ConditionPartTests` (43), `MoveToSectionTests` (5), `ConditionReadTests` (13), `BuilderPreviewParityTests` (+3: a
group, an "is not" on a blank and a hidden section's field: ActivityForm, the hidden line and `SchemaValidator` agree),
`ActivityTypeWordingTests` (+1). `IdReferences` and `AccessibleNames` are run on the open part, the kept rule and Move.
No Integration test added. Suites at the last commit: Domain 1159, Application 5105, Infrastructure 1342 (+2
skipped), Architecture 58, Web 5482 (+74) after the review fixes; `dotnet build Wombat.sln -c Release` 0 warnings.

## 2. Deviations (for the integrator and the reviews)

1. **`ActivityTypeEdit.razor` is touched (a § 0 file), four small edits**, since § 0 placed no `ConditionRead` and the
   field editor's h4 had no id: (a) `ConditionRead` under a section head's and a field row's meta line; (b) a field row
   and a section head also take `_refusal.RowWords(owner)` for their stripe and words (S-5: a condition the page refuses
   before sending fills only `Rows`), the words passed into the field editor unchanged; (c) the field editor's h4 gets
   `id="h4-fe-‹s›-‹f›"`, `aria-describedby` the status line while it stands, and the `p role="status"` after it (T7,
   S22); (d) `MoveToSectionPart`'s `Changed` is `() => OnFieldMoved(field)`. No other line of the file changed.
2. `ConditionRead` has one more, optional parameter, `EpaOptions` (an EPA condition reads "EPA is PAED-015").
3. `BuilderSchemaModel` is not `partial`, so `BuilderSchemaModel.Move.cs` holds `internal static class BuilderSchemaMoves`.
   **Lane D:** the same holds for `BuilderSchemaModel.Repeat.cs`.
4. **N6 (review fix):** `BuilderConditionModel.ToRule` no longer trims a row's value (the integrator authorised the § 0
   edit), so the page sends "Other " as typed. **Still open, Domain:** `FormSchemaParser` trims a `show_if` value when it
   reads one (`GetOptionalTrimmedString(element, "value")`, T421), so the server stores "Other". Not changed here (a
   parser is § 0's); for the integrator.
5. **A Scale condition's Value is a number input**, not R3-A08b's select of the scale's levels: the editor DTO carries no
   levels (the preview's rating picker loads its own). Carrying them is a DTO and query change (§ 0 files). The read
   says the number ("is less than 3").
6. Ids are positional (s0 notes § 2.11): `shown-row-0-5`, `cond-row-0-5-1-field`, `kr-row-0-5`, `kj-row-0-5-json`,
   `move-row-0-5`, `h4-fe-0-5`, `st-fe-row-0-5`; the boards' key-based ids (`fe-supervisor_user_id`) are not used.
   The part's own: `shown-‹o›-always`/`-only`, `shown-‹o›-join-all`/`-any`, `shown-‹o›-add`, `kr-‹o›-edit`/`-replace`/
   `-putback`, `move-‹o›-to`/`-help`/`-move`/`-why`.
7. The Field select always groups by section (`optgroup`), as every board draws it, one section included.
8. A reader's "Shown" is its own `dl` after the built settings list, not inside it (R3-A15, A18 draw one list); the
   wording-only mode the same.
9. The never-all-hold warning fires on every type but Multi-choice (Long text, Checkbox and Rating too, which M11's list
   leaves out); numbers compare as numbers ("3" and "3.0" are one value).
10. Always on a kept rule keeps it and says "Your ‹n› conditions are kept…", counting its conditions.
11. A summary line for a kept rule opens its JSON box (`ConditionTarget`), so the box is there to take the focus.
12. The move's status stands while the schema is as the move left it; closing and reopening the editor with nothing
    changed shows it again.
14. The part's lines (the read, the kept-rows line, "The rule kept as written goes…", Section's sentences, Move's
    reason) are `p.page-subtitle`, not the boards' `p` / `p.muted`: `FieldGroupTests` holds a field-level group's lines to a
    field's help size (DESIGN.md § Form system, T188).
15. **Review fixes (2026-12-02):** Move leaves out a destination whose own condition reads the field, the help saying why
    per section ("‹S› is not offered: its condition reads ‹F›, so ‹F› would hide it and it would never open."), and with
    none left the part says "‹F› cannot move: every other section's condition reads it." (NEW); a space-only value and a
    Number/Scale/Likert/Rating "is" / "is not" value that is no number are refused at the row's Value before sending;
    Publish maps a published section to the draft's by key, else by position when the key was renamed, so a renamed
    section is not "every field moved" (§ 0's own "Section … will be removed" line still fires on a renamed key);
    **the closed row's read is not shown while that row's editor is open** (R3-A02–A10; R3-B02 draws it on the open row,
    the integrator chose the A boards), but a kept rule's row line stands (R3-A11); below 641px the Shown and Section
    parts' controls are 44px (`.shown-part`, `.section-part`, NEW classes on the two fieldsets, one `@media` block inside
    "Flow 21: shared", `StylesheetRuleTests.Flow21LaneA.cs`); Move's help and reason are both `page-subtitle`.
13. Q20's brackets also name a field in the hidden line ("Hidden now by its condition: Act (PDSA cycle 1).").

## 3. NEW words (no board), for build-contracts § 6

| NEW | Shows | Replaces |
|---|---|---|
| "Your condition is kept until you save the draft: choose Only when… to bring it back." | A5's line with one condition | nothing |
| "Choose a field for this condition, or remove it." / "… or choose Always." (one row) | at Field, before sending | nothing |
| "Give this condition a value, or choose a test that needs none." | at Value, before sending | nothing |
| "'‹v›' is not a number. Write a number, or choose another test." | at Value, a number test | ShowIf.Create's sentence at the field |
| "ticked", "unticked" | a Checkbox condition's Value options | nothing (§ 0 note 1) |
| "Field '‹label›' moves into '‹section›', whose rule and condition it now follows." | S1 with both | nothing |
| "Field / Section '‹name›' will be shown only when ‹read›." | Publish, a condition added or changed (R3-G02 draws it for a field) | nothing |
| "Field / Section '‹name›' will always be shown." | Publish, a condition removed | nothing |
| "When ‹read›" / "Always" (dd), "When all of these hold:" | a reader's View | nothing |
| "‹n› levels deep" for two ("two levels deep") | a kept rule of two group levels | nothing |

## 4. What DESIGN.md and the design-system records must say (lane W)

- **§ Builder layout, "The outline"** (round-2-review DESIGN.md change 1, Spec 3 § 5): a row reads its condition in words
  under its meta line; a field's editor ends with **Shown**, then **Section** (Move to; none for a section's only field,
  the sentence instead; a one-section form the sentence); a section's editor ends with Shown, then Repeat. The tests per
  type (`ShowIf.OperatorsFor`; set-only types two; Checkbox ticked / unticked; "is not" reads ", or is blank"); the
  preview's hidden line under h2 Live preview, outside ActivityForm; the kept-as-written pattern on Form.
- **§ Form system:** "Each condition is a fieldset, its legend 'Condition ‹n›', a hairline between rows (R2)"; the
  condition's refusals at Field, Test, Value or the kept box, the row striped (S-5).
- **§ Accessibility** (change 9): an in-place status line after a focus move is named by the focused heading's
  `aria-describedby` (Move's h4); condition rows are named groups; a radio that removes work keeps it until Save draft.
- **§ Alerts** (change 10): a warning `Alert` inside an editor, standing text, no role (never-all-hold).
- **T407's wording-only paragraph** (change 4): reads Shown as text; offers none of the Shown part or Section.
- **Records:** the condition row (fieldset + legend + `.form-grid`), the kept rule (`.kept-rule`), the Section part, the
  hidden line. No new class, token, badge or icon in this lane; no `app.css` change.

## 5. Runbook

- **Written here:** 1.27b (new, `act-1-setup.md`), 3.18's Expect and Note, 3.18b (new, `act-3-operations.md`); then
  `sync_verbatim_steps.py` (it re-pasted the steps after the inserts in flows 01, 03, 04, 05, 06, 19, 21: line pointers,
  and 3.18's Expect in flow 03), `check_verbatim_steps.py` and `check_flow_completeness.py`, both exit 0. **Re-run the sync
  after merging lane D**, whose inserts move the same pointers.
- **For lane W:** 1.27 (the field and section editors end with Shown, a field's with Section); 1.30 (version 1 carries
  1.27b's condition); 6.14a (the MSF type offers no Shown part and no Section; a field reads "Shown / Always"); A.7.9
  (the outline's rows unchanged but for the conditioned row's read line).
