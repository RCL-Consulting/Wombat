# T420 lane B: the credit editor (built)

Branch `t420-b` from `t420` at `82f7e796`. Boards R2-E01, E02, E07, E11, E11b; R3-E03 to E06, E08 to E10. Items Q11,
Q12 (Credit), Q1 (Credit's half), T13, S6, S19 (E08, E09), N12 (Credit's one editor).

## 1. Built

| What | Where |
|---|---|
| The cards: "Credits nothing." and its line, or a `section.detail-card` a rule (h3 `rc‹n›` "Rule ‹n›", its sentence, Edit `ed-re-‹n›` "Edit credit rule ‹n›" / Done "Done with credit rule ‹n›" with `aria-expanded` and `aria-controls="re-‹n›"`, Delete `del-re-‹n›` "Delete credit rule ‹n›"); the editor in place (`div.field-editor-inplace#re-‹n›`, `role=group`, h4 `h4-re-‹n›`, the required line, Counts `re-‹n›-counts` with "A whole number, from 1.", Matches through a `dl.detail-list` read-out, Level from `re-‹n›-level`: "No level", the form's Scale fields "‹label› (‹key›)", an unbound one "‹label› (‹key›), no scale", and the rule's own field kept chosen when it is none of them) | `W/CreditEditor.razor` |
| One editor open at a time (N12); Edit focuses Counts, Done its Edit; Add focuses the new rule's Counts; Delete asks nothing and focuses the next card's Edit (a kept one's Delete), else Add | `CreditEditor.razor`, `W/BuilderCreditModel.Edits.cs` (`OpenRule`, `Add`, `Delete`, `RuleAt`) |
| Add a credit rule `cr-add`: offered with the form's EPA field setting; else `aria-disabled` with `addr-why` "Choose the form's EPA field on the Form tab to add a credit rule." beside it, a press doing nothing (Q11, S3) | `CreditEditor.razor` |
| Kept cards (Q12, S6): a fixed level, a literal item (named by `CurriculumItemNames`, else "curriculum item ‹id›"), a `curriculum_item_field`, both level properties: the sentence, "Kept as written: ‹property›." for each property the sentence does not word, then "Wombat keeps this rule as written. Change it under Edit as JSON."; Delete alone; the section itself `id="re-‹n›" tabindex="-1"` (it has no editor, so it is the place a refusal of it lands) | `CreditEditor.razor`, `CreditEditorWords.KeptLines` |
| The sentence is one function for the reader and the cards: `CreditRuleSentences.For` (public, Application), used by `ActivityTypeReadout.Credit` and by the cards (live, from the model and the page's form: "the sentence follows on change", R3-E05) | `A/Queries/GetActivityTypeEditor/ActivityTypeReadout.Credit.cs` |
| The literal item's name: `CreditItemNamesAsync`, one query only when a rule names an item by id: "‹EPA code› ‹EPA title›, in ‹curriculum›"; a national item only (the review, T211): an institution's own item reads "curriculum item ‹id›" to everyone, since § 0's signature carries no caller or scope | `GetActivityTypeEditorQueryHandler.CreditItems.cs` |
| Edit as JSON (§ 0's disclosure): open, "You are editing the JSON below. Close it to edit the rules, which then read it." first, the cards a read without Edit, Delete or Add (R3-E10) | `CreditEditor.razor` |
| **§ 7.6's stale JSON:** while a rule's Counts is not a whole number the model writes no JSON, so Edit as JSON is held: the same `cr-json-toggle`, `aria-disabled`, "Edit as JSON opens once every rule's Counts is a whole number." beside it (`cr-json-why`), a press doing nothing | `CreditEditor.razor` |
| Refusals placed (§ 0's words): `CreditTarget` lands Counts and Level from inside the rule's editor, opened first (R3-E08), refusal 8 on the rule's Edit with the editor closed and the words at the card (R3-E09), a kept card's item field on the card; anything else, or a rule no card shows, opens Edit as JSON (§ 0). The card `is-refused` while `Refusal.RowWords(re-‹n›)` holds words; they show at the card only when no control in the open editor carries them (S35: once) | `ActivityTypeEdit.Credit.cs`, `CreditEditor.razor` |
| Matches through is the form's setting: an edit to Counts or Level from writes the setting into the rule (R3-E09's "Use '‹key›'" mends by editing the rule); Done alone changes nothing (the review); a kept rule is never touched | `BuilderCreditModel.MatchThroughSetting` |
| Publish: a rule added, removed or changed, by its sentence, compared as parsed directives by position | `W/BuilderPublishWarnings.Credit.cs` |
| A reader and the wording-only mode (`Writer` = `editor.CanWrite`): `CreditReadout` alone, no card, Add or JSON (R2-E11, E11b) | `CreditEditor.razor` |

Tests: `TW/Admin/CreditEditorTests` (23: every board state above, the kept cards round-tripped unchanged through a save
that edits another rule, one editor open, focus, the held JSON, E08 and E09 placed, the reader and the wording-only rows,
the Publish lines); `TA/Features/Activities/CreditRuleWordsTests` (10: the sentences, the unworded properties, the item
names through the handler). The reader and wording rows are in `CreditEditorTests`, not in the shared
`ActivityTypeReaderTests` / `ActivityTypeWordingTests`, to keep the merge clear of the other lanes' rows.

## 2. Deviations

1. **Which rule's editor is open lives on the model** (`BuilderCreditModel.OpenRule`, lane B's partial), since the page's
   `OpenCreditPlace` must open it and `CreditEditor`'s parameters are the contract. A model read again from its JSON
   (Edit as JSON closed, a save) closes it.
2. **Ids.** The boards' `re-‹n›` is the open editor's container (R3-E04), so the card takes no id of its own but for a
   kept card, which has no editor and so carries `re-‹n›` itself (the place `CreditItemFieldNamesNoField` targets).
   NEW ids: `rc‹n›` (the card's h3, R3-E03's), `del-re-‹n›`, `cr-add`, `addr-why` (R2-E02's), `cr-json-why`,
   `re-‹n›-level-noscale`.
3. **"at the fixed level ‹v›"** (R3-E06, chipped PROPOSED) replaces the built ", at level ‹v›" for the reader too: one
   sentence.
4. **The reader's sentence of a literal item stays "curriculum item ‹id›"**: `CreditRead` is computed in the handler's
   core file before `CurriculumItemNames`, so only the writer's cards name the item. For the integrator (a § 0 file):
   pass the names to the read, e.g. an overload `ActivityTypeReadout.Credit(json, schema, names)` that calls
   `CreditRuleSentences.For(directive, labelOf, names)`. No seed names an item by id.
5. **§ 0's Counts words (for the integrator):** `BuilderCreditModel.ProblemsBeforeSend` (a § 0 file) gives one message,
   `CountsWholeNumber` "Write a whole number from 1.", for both the control and the summary, so the summary reads
   "Credit, rule 1: Write a whole number from 1." where `R3-0-spec-2`'s S6 row has "Credit, rule ‹n›: Counts must be a
   whole number from 1." (`ActivityTypeEditWords.CountsMustBeWhole` exists, unused). `BuilderPageProblem` carries one
   message, so the fix is § 0's (a second message, or the summary text built from `CountsMustBeWhole`).
6. **The review (no must, two fixed):** the item names are national items only (an institution's own is never named,
   even to its own institution: naming it to the right callers needs the caller or the type's scope in § 0's
   signature); Done no longer writes the setting into an untouched rule. The boards support the edit-only form: R3-E04
   draws Matches through as the setting inside the editor, and no board draws a status line on Done.
7. Wording-only and reader rows in `CreditEditorTests` (see § 1).

## 3. NEW words (no board), for build-contracts § 6

| NEW | Shows | Replaces |
|---|---|---|
| "Edit as JSON opens once every rule's Counts is a whole number." | beside a held Edit as JSON (§ 7.6) | nothing |
| "‹label› (‹key›)" in Matches through | an editable rule on a form with no EPA field setting (a stored rule; Add is not offered) | nothing |
| "‹label› (‹key›)" or "'‹key›'" as a Level from choice | the rule's own level field when it is no Scale field of the form (R3-E08 draws it kept, unworded) | nothing |
| "Counts ‹as typed› towards …" | a card while its Counts is not a whole number | nothing |
| "‹EPA code› ‹EPA title›, in ‹curriculum›" | a literal item's name (R2-E07's DATA) | "curriculum item ‹id›" on the writer's card |
| "Kept as written: curriculum_item_field." / "epa_field." / "minimum_level_fixed." | a kept card holding a property its sentence does not word (the spec's form; these three are the ones a parsed rule can hold) | nothing |
| "Credit rule ‹n› will be added: ‹sentence›" · "Credit rule ‹n› will be removed: ‹sentence›" · "Credit rule ‹n› changes from “‹before›” to “‹after›”." | Publish's lines | nothing |

## 4. What DESIGN.md must say (lane W)

- § Builder layout, "Workflow and Credit": the credit rules as a `.detail-card` a rule, h3 "Rule ‹n›", the sentence, Edit
  and Delete named "… credit rule ‹n›"; the editor in place (`.field-editor-inplace`, h4 "Rule ‹n›"), Counts, Matches
  through as a `dl.detail-list` read-out, Level from; one editor open at a time; Add a credit rule unavailable
  (`aria-disabled`, reason as text) without the form's EPA field setting; a kept card's sentence, "Kept as written:
  ‹property›." lines and the keep line, Delete alone; Edit as JSON held while a Counts is not a whole number.
- § Form system's refusals: "Credit, rule ‹n›:"; places Counts, Level from, the rule's Edit (refusal 8, its editor
  closed, the words at the card), a kept card itself; `.detail-card.is-refused`; the words once (at the control when
  the editor shows it, else at the card).
- § Accessibility: Done names its editor in `aria-controls`; a kept card is `tabindex="-1"` as a refusal's target.

Design-system records (v63): ActivityTypeReadouts (the credit cards, the kept card, the open editor, the refused card,
the read while JSON is open), Button (an unavailable Add with its reason), Alert/RefusalSummary ("Credit, rule ‹n›:").

## 5. Runbook steps changed

- `act-1-setup.md` **1.29**: Do and Expect rewritten (Add a credit rule offered, Edit as JSON closed and not opened);
  Note added ("The Actual below predates T420; …").
- `act-6-catalogue.md` **6.14a**: the system-managed bullet adds Credit's read alone (no Add, no JSON, R2-E11b); the Note
  gains the T420 sentence.
- **1.25**: checked, unchanged: the reader's Mini-CEX credit sentence is the same words.
- `sync_verbatim_steps.py` re-pasted 21's and 17's copies of these steps, and moved the line numbers flows 03, 04 and 05
  cite in act 6 (two lines added): the integrator re-runs the sync after the merges. `check_verbatim_steps.py` and
  `check_flow_completeness.py` exit 0.
