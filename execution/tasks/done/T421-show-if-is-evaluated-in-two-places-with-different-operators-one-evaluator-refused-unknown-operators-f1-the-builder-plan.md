---
id: T421
title: show_if is evaluated in two places with different operators; one evaluator, refused unknown operators (F1, the builder plan)
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-12-02
started: 2026-12-02
completed: 2026-12-02
---

# T421 — show_if is evaluated in two places that disagree on its operators

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Medium. A condition written with a form-only operator (`is_set`, `greater_than`) hides a field on the
page but leaves it required on the server, or the reverse; nothing refuses an unknown operator. Only `procedure_log`
uses show_if today, with `not_equals`, which both sides share. It is also F1, the foundation of the builder plan.
**Surfaced:** 2026-12-02, the T019 audit (`knowledge/T019-builder-audit-2026-12.md` § 0.2), adopted in
`knowledge/T019-builder-plan.md` § 3.1 (operator: "proceed", yes to all five recommendations).

## Symptom

- Server: `SchemaValidator.IsVisible` (`src/Wombat.Infrastructure/Activities/SchemaValidator.cs:242-262`) knows
  `equals|eq|==`, `not_equals|neq|!=`, `exists`, `not_exists|missing`, `truthy`, `falsy`; anything else is visible.
- Form: `ActivityForm.razor` `IsVisible` (`:1122-1142`) knows `equals`, `not_equals`/`not equals`, `is_set`,
  `is_not_set`, `greater_than`, `less_than`; anything else is visible.
- `FormSchemaParser.ParseOptionalVisibilityCondition` (`:449-463`) accepts any operator string.
- `ActivityService.ActorCanHide` (`:1237-1252`) and `RatedEvidence.IsRequiredOnArrival` (`:484`) read `condition.Field`.

## Root cause

Two private evaluators grew separately; the DSL never fixed the operator vocabulary.

## What to build

1. One canonical operator set (recommended: `equals`, `not_equals`, `is_set`, `is_not_set`, `greater_than`,
   `less_than`, the set CUSTOMIZATION.md documents), parsed into a closed type in Domain; the parser refuses any
   other operator with words naming the field and the operator; Serialize writes the canonical names.
2. One evaluator in Domain (next to `VisibilityCondition`), called by `SchemaValidator` and by the form. Check the
   architecture tests before the form references Domain directly; if a `.razor` may not, expose it through an
   Application or Web helper that the form calls.
3. Numeric comparisons parse the stored value in its field's type (T417's typed values) and fall back to "not
   visible" when it is not a number.
4. `ActorCanHide`, `RatedEvidence` and any other reader of a condition go through the same helper, so a future group
   (`all_of`/`any_of`, flow 21) changes one place.
5. Reseed nothing unless a seed uses a non-canonical operator (check every seed); update CUSTOMIZATION.md's show_if
   paragraph.

## Verification

- [ ] A test per operator, run through the server path and the form's path, agrees on visible/hidden for set, unset,
      and numeric and non-numeric values — Application/Infrastructure and bUnit tests
- [ ] An unknown operator is refused at parse, and at a builder save with the refusal placed — Domain and Web tests
- [ ] `procedure_log`'s `complication_details` behaves as before — a regression test, and the seed round-trip tests
- [ ] `ActorCanHide`/`RatedEvidence` use the shared helper — a test where the condition decides a transition's
      availability

## Related

`knowledge/T019-builder-plan.md` (F1), `knowledge/T019-builder-audit-2026-12.md` § 0.2; T420 (flow 21) builds the
conditions editor on it.

- **2026-12-02, built (`dd021f27`; one Opus, one Sonnet review, no must; two shoulds fixed).** `ShowIf` (Domain) is the one evaluator: a closed set (equals, not_equals, is_set, is_not_set, greater_than, less_than), unknown operators refused at parse (RefusalKind.InvalidShowIf, placed at the field or section). SchemaValidator, ActivityForm, ActorCanHide (FieldsRead) and RatedEvidence (CanHide) all call it. Meanings now: equals on a multi-choice = the choices include it; set = present, not blank, not an empty list; numbers parsed invariant, no thousands separators; equals compares numerically only for a stored JSON number. Tests: ShowIfTests, SchemaValidatorShowIfTests, ActivityFormShowIfTests, BuilderShowIfTests, SeedShowIfTests, UnavailableActionTests. Every local database holds only procedure_log not_equals (scanned). Suites 1085/5104/1319/58/5298/604.
