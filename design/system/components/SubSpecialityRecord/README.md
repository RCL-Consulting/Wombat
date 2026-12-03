# SubSpecialityRecord

A sub-speciality's record, and Create sub-speciality (`/admin/specialities/{SpecialityId}/sub-specialities/new`, `/admin/specialities/{SpecialityId}/sub-specialities/{Id}`, `Pages/Admin/Institutions/SubSpecialityEdit.razor`; its words `CollegeTreeWords.cs`, the fields' refusals `SpecialityFieldMessages` and `SubSpecialitySaveRefusal`; the reads `GetSpecialityByIdQuery`, `GetCollegeTreeQuery` and `GetEntrustmentScalesListQuery`; the commands `CreateSubSpecialityCommand`, `UpdateSubSpecialityCommand`, `DeactivateSubSpecialityCommand`, `ReactivateSubSpecialityCommand`; refusals under fields through `Components/Shared/FieldRefusal.cs`; the return tokens `CatalogueLinks`): **one sub-speciality of a speciality, as a form, with the entrustment ladder its programmes default to.** Flow 16 (T394, 2026-11-05, de4cc718; boards R3-A05, A06, A08, A13a, A14a, A15, A16a and R2-A18c, A19b, A20b; Q1, Q7, Q9, Q15, D56, D57, S3, S7, S11, S13, S15, M4, M8, N1, N2, N20, T324; fix pass S2 to S5) rebuilt it. Until then it was "Edit sub-speciality" or "Create sub-speciality" subtitled "Speciality: ‹name›", with "Back to sub-specialities" in the header; the default ladder could be chosen only once the sub-speciality existed; Deactivate acted at once and asked nothing (T264); and the read's or save's exception text was printed at the top.

## Who reads it

`[Authorize(Policy = "AdministratorOrCollegeAdmin")]`, each in their scope: the page reads the speciality in the caller's scope (`GetSpecialityByIdQuery`), then its College's tree (`GetCollegeTreeQuery`) for the College, the speciality and the record, so another College's sub-speciality reads as one that does not exist. Reached from the College's tree (CollegeTree): a section's Create sub-speciality, a row's Edit. NavOwners lights the College admin's Specialities and the Administrator's Colleges (`UnderTheCollege`).

The trail puts the College and its tree between the owner and the record, the tree's crumb opening it at the speciality's section:

- **A College admin** (Anton Kruger): Home › Specialities › College of Paediatricians of South Africa › Paediatrics (R3-A05).
- **The Administrator** (devadmin): Home › Colleges › College of Neurologists of South Africa › Specialities › Adult Neurology (R3-A14a).

**The scales** come from `GetEntrustmentScalesListQuery`, every scale on the platform by name, whichever College's ladder it is: a College admin chooses from them as they read them on Entrustment scales (D57).

## The page

- **The header** (S11, M8): h1 and tab the sub-speciality's stored name, "Paediatrics", subtitled "Sub-speciality of Paediatrics" (the subtitle tells it from the speciality of the same name, whose tab reads the same); "Create sub-speciality", subtitled "A sub-speciality of Neurology, in College of Neurologists of South Africa." (R3-A06, A13a); "Sub-speciality" while a record is read and when its read failed (the create keeps "Create sub-speciality"). No header action and no Back link (Q9).
- **The column**: `<div class="user-page sub-speciality-page">`, `aria-busy` while it reads.
- **One result region** (S3): an `ActionResult` at the column's top, a deactivation's or reactivation's result or a failure that is no field's; no row while empty (`.sub-speciality-page .action-result:empty`).
- **The form**: `form.form-container`, `novalidate` (T324). First `p.field-help` "* marks a field you must fill in." (M4), then:
  - **Name \*** (`input#sub-speciality-name`, `aria-required`, `autocomplete="off"`);
  - **Description** (`textarea#sub-speciality-description`, three rows);
  - **Default entrustment scale** (`select#sub-speciality-scale`), **on the create as on the record** (Q1): its first option "No default — offer every scale", then every scale by name ("CNSA Neurology Entrustment Scale", "CPSA Paediatric Entrustment Scale v11.1", "O-R Scale" after Step 6.5). Its help, `small.page-subtitle#sub-speciality-scale-help`, named by the select: "Committee STARs for this programme's trainees are limited to this scale's levels."
  - **No Status field** (T401): the state is the Status section's, under the form.
- **The actions** (`FormActions`): **Cancel** (outline link, to the tree at the speciality's section, `…/specialities#speciality-3`, from the create and the record alike) and **Save** (primary submit, `#sub-speciality-save`), "Create sub-speciality" on the create, "Saving…" while its save runs. Save is `aria-disabled`, never natively disabled, while its own save runs (T234; a second press sends nothing), and natively disabled while a state change runs. Save never asks and never changes the state (T401).
- **The Status section** (T401, as flow 18's institution record, Q5; AdminInstitutionRecord), on a record only, after the form: `section.user-section[aria-labelledby=sub-speciality-status-heading]`, `h2` "Status", one `p` holding the state's badge (Active or Inactive) and its sentence ("A new invitation can name it, and an institution can give someone a role for it. Deactivating it changes only that: its EPAs and curricula, and the registrars on them, carry on." / "A new invitation cannot name it, and no institution can give anyone a role for it. Its EPAs and curricula, and the registrars on them, carry on."), then `.actions-cell` with the one trigger the stored state allows: **Deactivate…** (`#sub-speciality-deactivate`) or **Reactivate…** (`#sub-speciality-reactivate`), each outline with `aria-haspopup="dialog"`, natively disabled while a save runs.

## Saving

- **Refusals under their field** (T324, N1), checked before sending and from the command alike: `div.validation-message[role="alert"]` (`#sub-speciality-name-refusal`), named first by the control (before the scale's help, where it has one), the control `aria-invalid`, the first refused field focused, no summary, what was typed kept: "Enter a name.", "A name is at most 200 characters.", "A description is at most 2,000 characters.", and the command's "A sub-speciality with the same name already exists for this speciality."
- **A save or a create returns to the tree** by its token (S13): "Sub-speciality saved." (`?saved=sub:3`), "Sub-speciality Neonatology created." (`?created=sub:4`), focused there (CollegeTree).
- **Any other failure**: a danger `Alert` in the result region, first sentence bold, focused, the cause logged: "**The sub-speciality could not be saved.** Nothing has changed. Try again, or come back in a few minutes." ("… could not be created." / "… could not be deactivated.").

## Deactivating and reactivating (D56; T401)

Each trigger opens its own `ConfirmDialog` in the action mode (Cancel focused when it opens; Cancel or Escape returns the focus to the trigger). **Deactivate…** (`DangerAction`): "Deactivate the sub-speciality Adult Neurology?", then "A new invitation will no longer be able to name it, and an institution can no longer give anyone a role for it. That is all it changes: its EPAs and curricula, and the registrars already on them, carry on." and "You can reactivate it on this page."; no count (Q15); **Cancel** · **Deactivate** (danger); it sends `DeactivateSubSpecialityCommand`. **Reactivate…**: "Reactivate the sub-speciality Adult Neurology?" over "A new invitation can name it again, and an institution can give someone a role for it again. Its EPAs and curricula are as they were."; **Cancel** · **Reactivate** (primary); it sends `ReactivateSubSpecialityCommand`. Either stays on the record with its result, focused once the dialog has closed ("**Sub-speciality Adult Neurology deactivated.** A new invitation can no longer name it." / "**… reactivated.** A new invitation can name it again."), the Status section reading the new state, the fields keeping what was typed and not yet saved. A failure is "**The sub-speciality could not be deactivated.**" / "**… reactivated.**" with "Nothing has changed. …". Until T401 an Active box was saved with the form, Save with it unticked asked the deactivation's question, and ticking it and saving reactivated.

## Unavailable

A speciality the caller cannot open, or that does not exist, is **Speciality unavailable** on the create; on a record, that and a sub-speciality its speciality does not hold are **Sub-speciality unavailable** (Q7, N2, R2-A18c). The one Unavailable markup (CollegeTree, SpecialityRecord): "This speciality does not exist, or you cannot open it." or "This sub-speciality does not exist, or you cannot open it." with **Go to Specialities** (the College admin) or **Go to Colleges** (the Administrator); the trail ends at the h1.

## States

- **Loading** (R2-A19b): `p.loading-line[role="status"]` "Loading this sub-speciality." ("Loading this speciality." for the create) over one skeleton card.
- **Load failed** (R2-A20b): "Could not load this sub-speciality. Nothing has changed. Try again, or come back in a few minutes." ("Could not load this speciality. …" for the create) with Try again, which focuses the h1 once it reads (S7).

## Narrow widths

One column at 60rem. Below 641px every control is 44px, the select and the textarea among them; the actions stack with Save on top (`column-reverse`, Cancel first in the tab order), each the row's width; the trail folds to its parent; the dialog's buttons stack. Captured at 390 at Step 6.12 (`sub-speciality-edit--narrow`).

## Contrast

No new colour token. The required line and the scale's help in `muted-text`, 5.09:1 on the form's surface.

## Known gaps

- **A scale removed between the page's read and the save** is no field's refusal: the command throws a plain `InvalidOperationException` ("Entrustment scale ‹id› was not found."), so the page says "The sub-speciality could not be saved. …" and the select keeps the gone scale. Inferred from the code (`CreateSubSpecialityCommandHandler`, `UpdateSubSpecialityCommandHandler`); no step reaches it.
- A duplicate name's refusal names no holder, as a speciality's.
