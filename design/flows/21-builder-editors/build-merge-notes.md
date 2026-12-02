# T420: the lanes merged onto `t420` (integrator's notes)

Branch `t420` in `C:\dev\Wombat-t420`, from § 0's `82f7e796`. Lanes merged `--no-ff` in plan order, each followed by
`dotnet build Wombat.sln -c Release` (0 warnings, 0 errors every time).

| Merge | Commit | Conflicts |
|---|---|---|
| lane A (`t420-a`, `e0a31b68`) | `670f0756` | none |
| lane B (`t420-b`, `791e6064`) | `f069d795` | `design/flows/21-builder-editors.md` |
| lane C (`t420-c`, `b5e80212`) | `1a84bc16` | `design/flows/21-builder-editors.md` |
| lane D (`t420-d`, `ea7a5783`) | `45d75d55` | `design/flows/21-builder-editors.md`, `act-1-setup.md`, `ActivityTypeEdit.razor` |

## 1. Conflicts, and how each was resolved

- **`design/flows/21-builder-editors.md`** (B, C, D): `t420`'s side taken each time; after lane D,
  `python design/tools/sync_verbatim_steps.py` re-pasted five steps into it (`b02b16bb`, the only file it changed).
  `check_verbatim_steps.py` (458 verbatim steps, 0 problems) and `check_flow_completeness.py` (341 runbook steps, none
  unnamed) both exit 0.
- **`act-1-setup.md`**: lane A's Step 1.27b and lane D's Step 1.27c, inserted at the same spot after 1.27; both kept,
  1.27b first, a blank line between.
- **`ActivityTypeEdit.razor`**, the section head: lane A's `ConditionRead` under the meta line and lane D's Repeat
  status line (`st-sec-‹n›`) both kept, the read first; lane D's h3 (`tabindex`, `aria-describedby`) and lane A's
  `RowWords` fallback for `sectionRefusal` merged without conflict.
- **Merged clean, checked:** `BuilderModels.cs`' `partial` (A and D's identical line); `ActivityTypeEdit.razor.cs`;
  `app.css` (lane A's 44px block sits inside "Flow 21: shared", lane C's block after "end Flow 21: shared"; lanes B and D
  add no CSS); Step 6.14a was edited by lane B alone (A, C and D left their 6.14a Expects to lane W), so there was
  nothing to combine.

## 2. § 0 fixes left for the integrator (one commit each, with tests)

| Commit | Fix | Test |
|---|---|---|
| `c963b02a` | **Counts' summary** (lane B, deviation 5): `BuilderPageProblem` gains an optional `SummaryMessage`; `BuilderRefusal.AddPageProblem` prints it after the prefix when set. The credit model's Counts problem sets `ActivityTypeEditWords.CountsMustBeWhole`, so the summary reads "Credit, rule ‹n›: Counts must be a whole number from 1." and the control and the card keep "Write a whole number from 1." | `BuilderRefusalFlow21Tests.S6_ACountsTheModelRefusesBeforeSending_…` (new); `BuilderModelRoundTripTests`; `CreditEditorTests` (the summary line now exact) |
| `3ba09bcf` | **A `show_if` value read exactly** (lane A, item 4; N6): `FormSchemaParser` reads `value` with a new `GetOptionalExactString` (never trimmed; whitespace-only is no value, so `equals`/`not_equals` refuse it as "needs a value"); `field` and `operator` stay trimmed. Numbers still compare (`ShowIf.TryReadNumber` trims). Seeds hold: `SeedRoundTripTests` and every Infrastructure seed test pass. | `ShowIfTests.AConditionsValue_IsReadExactly_…`, `…AWhitespaceOnlyValue_IsNoValue_…` (new) |
| `7015ff9f` | **A renamed section key is no "Section … will be removed."** (lane A, items 3 and 15): `BuilderPublishWarnings.For` decides a removed section by lane A's `SectionMap` (by key, else by position when the key was renamed), as `FormLines` does. | `ConditionReadTests.ASectionKeyRenamed_IsNoMoveOfItsFields` (asserts no removal line) |
| `c68126ec` | **A reader's credit sentence names a literal item** (lane B, deviation 4): `ActivityTypeReadout.Credit` takes the item names; the editor query and the copy read them once and pass them to both `CreditRead` and `CurriculumItemNames`. | `CreditRuleWordsTests.TheEditorRead_…` (now expects "Counts 1 towards EPA-001 Demo EPA, in IM Core.") |

## 3. Left, with why

- **Lane A, 5: a Scale condition's Value is a number input**, not R3-A08b's select of levels: the editor DTO carries no
  scale levels; carrying them is a DTO and query change. A documented deviation for the reviews.
- **Lane A, 6 / lane B, 2: positional and NEW ids** (`cond-row-0-5-1-field`, `rc‹n›`, …), not the boards' key-based
  ones. Kept: § 0's notes § 2.11.
- **Lane B, 6: an institution's own curriculum item is never named**, even to its own institution: naming it to the
  right callers needs the caller or the type's scope in `CreditItemNamesAsync`'s signature. Left (scope rule, not a
  wording fix).
- **Lane C, 5: T11's removed-state line names no version**: `WorkflowLines` is not given it; the pinned line names it.
- **Lane C: a renamed state or move still reads as removed** at Publish (matching by label would guess).
- **Lane D, 5: R3-F05's Key focused on a copy's arrival** is not built (the core page's arrival focus): for the sweep.
- **Lane D, 7: `ListActivityTypesAdminQuery` does not yet call `ActivityTypeListRule`** (lane D restates its filter for
  one type). A refactor of the list query, not a small fix; the two can drift until it is done.
- **Contracts § 6:** each lane's NEW-words table (lane notes § 3 / § 4) is still to be merged into `build-contracts.md`
  § 6 at the squash.

## 4. Suites (at `c68126ec`)

`dotnet build Wombat.sln -c Release`: 0 warnings, 0 errors. Each suite run on its own, the tool doing its own build.

| Suite | § 0 | Merged |
|---|---|---|
| Domain | 1150 | **1161** |
| Application | 5105 | **5131** |
| Infrastructure | 1342 (+2 skipped) | **1342 (+2 skipped)** |
| Architecture | 58 | **58** |
| Web | 5404 | **5587** |
| Integration | not run | **604** (0 failed, 3 m 58 s, alone) |

## 5. Open, for lane W and the sweep

- **Runbook Expects the lanes left to lane W:** 1.24 and 1.26 (the list header's second action); 1.25 (the Workflow
  tab's "States, as saved", Requested's Who in words, row headers with keys; Copy to a new type in Mini-CEX's header);
  1.27 (a field's editor ends with Shown, then Section; a section's with Shown, then Repeat this section…); 1.30
  (version 1 carries 1.27b's condition); 6.14a (the MSF type: no Shown part and no Section, a field "Shown / Always",
  Workflow a reader's, no Copy; Dr Kruger's header and dialog of 20; the subtitle's "the" (Q21); Prof Mbatha's 25 after
  1.32); A.7.9 (the conditioned row's read line; both workflow tables stacked at 390, 44px); Act 1's Goal item 4 and
  its outcome (Save drafts 3 → 7); `states.md` (the `activity-type-edit--field-rule` row: words under Who moves it in
  Cancel's editor) and `coverage.md` rows (lane D's dialog, refusals, copy page, name taken, Repeat).
- **DESIGN.md and the design-system records (v63):** each lane's notes § 4 / § 5 list what they must say.
- **The sweep:** the diagram's turn (`wd-fit-*` buckets) against R3-0-check-2's table; the 12-state fixture top to
  bottom at 308px and 390 (long move names in a lane's stub); the condition editor open at 900–1100 (S-4); every control
  44px below 641px (lane A's `.shown-part`, `.section-part`); the hidden top-to-bottom SVG in a screen reader's tree;
  a copy's arrival focus (lane D, 5).
