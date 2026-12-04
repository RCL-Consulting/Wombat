---
id: T146
title: A crediting activity type from another discipline can credit a trainee's curriculum
status: done
priority: P3
owner: agent
model: opus
depends_on: []
created: 2026-09-23
started: 2026-12-04
completed: 2026-12-04
---

# T146 — A type scoped to one discipline credits whatever curriculum its subject is on

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low today, and a design question rather than a live leak. The type menu hides the case that matters on
the seeded data. Nothing on the write path refuses it.
**Surfaced:** 2026-09-23, by [T122]'s design critique; its premise was then corrected on the dev database.

## Symptom

`ActivityService.CreateDraftAsync` never checks that the subject trains inside the activity type's scope.
(`EnsureSubjectIsInTypeScope` exists, but only the MSF staged path calls it.) The credit engine resolves items from
the SUBJECT's curriculum, whatever the type's scope. So a Speciality-scoped General Medicine type filed about a
paediatric trainee credits the paediatric curriculum.

After [T122]:
- The generic `mini_cex`, `dops` and `cbd` carry their instrument keys, so they obey each EPA's tool list like the CPSA
  seeds.
- **`acat` has no College name, so it is unkeyed and unrestricted (D21)**, and a General Medicine ACAT credits any
  paediatric EPA.
- **The menu hides it on dev:** the generic seeds' `scale_key` resolves to the O-R Scale, and [T123] d3 drops a type
  whose ladder no item of the subject's curriculum is pinned to.
- So the case is reachable only below the UI: a crafted request, or a trainee holding claims in two disciplines on a
  curriculum with unpinned items.

## Root cause

A type's scope has only ever been a menu filter. D20 and D21 decided the tool question; nobody has decided whether a
type's scope should bind what it may credit.

## What to build

Decide the rule first, and record it as a product decision. The candidate: a type that declares credit may be filed
about a subject with a profile only if the subject's curriculum lies inside the type's scope. The comparisons:
- Global passes.
- Institution: the profile's `InstitutionId`.
- Speciality: the curriculum's sub-speciality's speciality.
- SubSpeciality: the curriculum's sub-speciality.
Refuse at create, before `Add`. Add the same conjunct to `ListActivityTypesQuery`, so the menu does not offer what
create refuses. Non-crediting types, and subjects with no profile, are unaffected.

## Verification

- [x] A General Medicine `acat` filed about a paediatric-profile subject is refused at create, with a message carrying
      no raw ids — `ActivityService` test. `CreditingTypeScopeTests.AGeneralMedicineAcat_FiledAboutAPaediatricRegistrar_IsRefusedAtCreate_InWordsCarryingNoIds`
      (no digit, no user id, nothing stored); on the seeded catalogue `CreditingTypeScopeSeedTests.TheSeededAcat_FiledAboutAPaediatricRegistrar_IsRefusedAtCreate`.
      The filing move of a draft too: `ADraft_IsRefusedAtItsFiling_OnceTheRegistrarsProgrammeHasMovedOutsideTheTypesScope`.
- [x] The CPSA and institution-scoped types are unaffected — tests on the seeded catalogue. `CreditingTypeScopeSeedTests`
      (both seeders booted): a v11.1 paediatric registrar is admitted every CPSA type and no crediting generic one; an IM
      Core registrar every generic type and only the non-crediting CPSA ones. The seeds hold no institution-scoped type,
      so that half is `CreditingTypeScopeTests.AnotherInstitutionsCreditingType_IsRefused_AndTheRegistrarsOwnInstitutionsIsCreated`
      and `ATypeThatCreditsNothing_IsFiledOutsideItsScope_AsBefore`.
- [x] The menu and the write path agree — `ListActivityTypesNarrowingTests` (`ACreditingTypeOfAnotherInstitution…`,
      `ACreditingTypeOfAnotherDiscipline_IsNotOffered_EvenToAViewerWhoseClaimsCarryIt`); the create-vs-menu parity is
      `CreditingTypeScopeTests.TheMenuOffersExactlyTheTypesTheCreateAdmits` and, over the seeds,
      `TheMenu_ForAPaediatricRegistrarWithBothDisciplinesClaims_OffersNoGeneralMedicineTypeThatCredits`.
      Suites (2026-12-04, worktree q33): Domain 1274, Application 5216, Infrastructure 1379 (+2 skipped), Architecture 60,
      Web 5649, all green. Integration not run (no Postgres-specific change; its fixtures file `mini_cex_cpsa` about a
      paediatric registrar or non-crediting institution types, which D62 admits).

## Outcome

Decided as the candidate, recorded as **D62** (Proposed) in `knowledge/EPA-PROGRAMME.md` § 3. One predicate,
`ActivityTypeCreditScope` (Application), asked by `ListActivityTypesQuery` (given a subject) and by `ActivityService` at
create (before anything is built) and at the author's filing move of a draft (beside D55's check, against the pinned
version's rules). The programme is the preferred profile credit reads (`TraineeScopeResolver`); a level that does not
resolve matches nothing. The refusal names the type ("'ACAT' belongs to another discipline, so it cannot count towards
this registrar's curriculum and cannot be filed about them."; "another institution" for an institution-scoped type). The
MSF staged path keeps its own every-type check but now shares the comparisons (`Covers`). The rules are parsed only for a
type that would otherwise be refused, so a malformed rule on an in-scope type still fails where it did. Two test fixtures
gained what the rule reads: `RemainingWbaToolsTests`' picker test its curriculum and sub-speciality rows, and
`ActivityReadAuthorizationTests` a well-formed `{ "counts_for": [] }` in place of `{}` (its type is deliberately outside the
subject's speciality and credits nothing). The subject of an activity never changes after create (only erasure rewrites it),
so there is no change-of-subject path to guard.

## Related

[T122], D20, D21, [T123] d3, [T121] (`EnsureSubjectIsInTypeScope`).
