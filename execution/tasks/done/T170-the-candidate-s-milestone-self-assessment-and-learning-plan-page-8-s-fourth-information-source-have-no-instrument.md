---
id: T170
title: The candidate's milestone self-assessment and learning plan, page 8's fourth information source, have no instrument
status: done
priority: P3
owner: agent
depends_on: []
created: 2026-09-24
started: 2026-12-03
completed: 2026-12-03
---

# T170 — The candidate's milestone self-assessment and learning plan have no instrument

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. It is one of the four information sources behind every EPA's summative decision, and nothing
College-seeded captures it. It needs College input before it can be built well.
**Surfaced:** 2026-09-24, the EPA-stream survey, gap "the fourth page-8 information source".

## Symptom

Observed at `431e69e`:

- Page 8 names four standard information sources for every EPA's summative decision. The fourth is "The candidate —
  self-reflection on the milestones achieved, and learning plans that promote progressive milestone achievement"
  (`tasks/done/T098-data/page-8-wba-tools.json:53`).
- Nothing in `src` models it. A grep for learning plan, self-assessment and milestone finds no type, entity or seed.
  `reflective_exercise_cpsa` is page 8's Reflective exercise, a reflection on a challenging case, not on milestones or a
  plan.
- Inferred: an institution could build such a form in the activity builder, but the committee view would have no slot
  for it and nothing would tie it to a period.

## What to build

**First, ask the College** (add it to the next message, [T129]'s channel): is there a prescribed form for the milestone
self-assessment and learning plan, how often is it written (per semester, before each committee sitting), and who signs
it off? Do not invent the form.

Then, on the answer:

1. A seeded, unrated instrument (`counts_for []`, like `reflective_exercise_cpsa`) written by the trainee. It carries a
   self-rated milestone position per EPA, or free text if the College gives no structure, and a learning plan. A named
   supervisor records the discussion.
2. A slot for the latest one in the committee's evidence view ([T167]) and in the portfolio export ([T169]).
3. The seed rules apply: register it in `ActivityTypeSeedCatalogue` with a `WbaToolKey`, declare `validation` on every
   transition, update the five pinned seed-list tests deliberately, and add a vocabulary key if the College names it.

## Verification

- [x] The College's answer, or the operator's decision to proceed without one, is recorded here. (2026-12-03, below)
- [x] A trainee can file the instrument and a supervisor can record the discussion. Application tests (`SelfAssessmentTests`);
      **browser run not done** — runbook step 3.17a plays it at the next replay
- [x] It appears in the committee's evidence view for its period. bUnit (`EvidenceSnapshotGroupsTests`, the review page);
      **browser at the next replay** (Step 4.16's Expect)
- [x] Seed tests updated deliberately; the refresher is idempotent over two boots. Test (13 CPSA seeds Unchanged on both
      boots); the startup log at the next dev start
- [x] Full suite green, no `--no-build`.

## Related

[T120] (the precedent for seeding an unrated instrument), [T129] (the College message), [T131], [T167], [T169].

## The College's answer (2026-12-03)

Q11 of `college-message-2026-12.md`: "Should be 6 monthly – sign off should be their mentor." The operator decided the
mentor is a consultant the registrar names on the form (an Assessor-role nominee, as `reflective_exercise_cpsa` does),
no new role. Whether the College has a set form is asked again in the follow-up; until then the instrument holds a
self-reflection on the milestones achieved and a learning plan, as page 8 words them, written every six months (one
per semester), signed off by the named mentor. Now buildable.

## Outcome (2026-12-03)

q28 (`8da7fdc3`, review `d624860a`): `self_assessment_cpsa`, "Self-Assessment and Learning Plan (Paediatrics)",
WbaToolKey `self_assessment` (vocabulary key added, on no EPA's list), credits nothing; registrar writes a milestone
reflection and a learning plan for a six-month period (dated by `period_to`), a named mentor (Assessor) signs off. The
committee snapshot gives the newest signed-off one its own slot; a review's PDF card gains a row. An unrated line now
freezes its one finishing nominee. No migration. Runbook: step 3.17a added (not yet played) and the counts it and the
new seed shift. Domain 1215, Application 5190, Infrastructure 1373, Architecture 58, Web 5648.
