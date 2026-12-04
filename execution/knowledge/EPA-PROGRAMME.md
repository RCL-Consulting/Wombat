# The EPA programme

The one file to run the remaining EPA work from. It does not replace the task files — each row below
points at one — it says what is outstanding, what is blocked on a decision only a human can take, and in
what order the pieces have to land.

Read `execution/STATE.md` first for where the last session stopped. Read this for where the
programme is going.

**Re-baselined 2026-09-24** against the task register and a read-only survey of the EPA stream at `431e69e`. § 2 is
now the live queue, and the rows closed since 2026-09-19 are kept in § 2B. The operator has deferred the production
deploy ([T157]) until the stream is complete: *"Not deploying yet, we need to get the EPA stream completed."* W-007
applies throughout: compatibility with existing data is never a constraint.

---

## 1. Where the EPA work stands

**On 2026-09-24 (observed at `431e69e`):** the quota ([T130]), the tool allow-lists ([T122]), the nominee gate
([T102]), the transition validation scope ([T105]), the declared rated field ([T126]) and MSF evidence ([T121]) have
shipped. Nine of the twelve instruments in the College vocabulary have seeds; the three without are clinical audit and
portfolio review ([T154]) and learner feedback ([T164]). What remains is in § 2A: filing-path and evidence-integrity
fixes that are ready now, the committee's side of the programme, and the instruments that wait on a decision.

**The v11.1 catalogue credited for the first time on 2026-09-19.** Before that date it was seeded but had
never been used: no trainee on curriculum 3, no adoption row, nothing ever credited. Every severity
judgement about it was a guess.

The run, through the UI on dev: institution 2 adopted `Paediatric EPA Curriculum 11.1`; Ndlovu was moved
from curriculum 2 to curriculum 3; she filed a `mini_cex_cpsa` against PAED-001 with `observed_on`
**2026-03-10**; Naidoo completed it at **3a**. Result: `CreditedItemCount = 1`,
`CreditScaleMismatchCount = 0`, one `CurriculumItemProgress` row on item 17 with `CountsSoFar = 1` and
`MinimumLevelReachedCount = 1`. Full detail in [`execution/log/tasks/T118-v11-1-evidence-run-findings.md`]
(closed 2026-09-24).

**What that proved, on real data rather than by reading code:** T109's scale pinning holds (both sides
resolve to the six-rung CPSA ladder, no mismatch); T073's per-stage minimum works (the item's
`MinimumLevelOrder` is 6, the year-1 minimum of 3 was applied, so 3a counted); T101's scope stamping
follows a curriculum move; T070's field ownership disables the assessor's fields for the trainee and
enables them for the assessor; T108's EPA narrowing offers exactly the 15 v11.1 EPAs. The credit engine is
sound. **What is missing from here on is fidelity and time, not correctness.**

**What the same run disproved.** The progress page reads **"1 / 24"** for an EPA requiring six per annum,
because `PaediatricCatalogueSeeder.cs:356-361` multiplies the annual quota by four programme years — a
registrar cannot tell what is expected of them this year. The encounter was March and the trajectory plots
September, because `CreditApplier.ResolveObservationDate` (`CreditApplier.cs:335`, called at `:56`) dates
everything from `Activity.CreatedOn`. The rung picker reads `1. 1 · 2. 2 · 3. 3a · 4. 3b · 5. 4 · 6. 5`.
The type picker offers two indistinguishable "Mini-CEX (Paediatrics)".

**All four are closed** ([T118]'s closing table, 2026-09-24): the "1 / 24" by [T130]'s per-period targets, the
encounter date by [T119], the rung labels by [T100], and the duplicate "Mini-CEX (Paediatrics)" by W-006, which
removed the operator-built `*_paed` types ([T123] d3 had already narrowed the picker by ladder). [T159] stops the
scenario runbook from rebuilding them.

**Current pinning, after W-006 rebuilt dev on 2026-09-20:** 16 of 16 curriculum items pinned (IM Core 1, v11.1 15),
two scales (`O-R Scale` and the CPSA ladder), no `*_paed` types and no FCPaed curriculum (DECISIONS.md W-006). The ids
moved with the rebuild. Inferred from STATE.md ("15 lists on curriculum 2"): on today's dev database the v11.1
curriculum is **curriculum 2**. "Curriculum 2" (FCPaed) and "curriculum 3" (v11.1) in the evidence-run text above, and
in task files written before 2026-09-20, are the pre-rebuild ids. Seeders pin; T109's migration deliberately
backfills nothing.

**Nothing is live.** No real users, only regenerable scenario data. Backward compatibility is not a
constraint anywhere in this programme, and the word should not appear in an argument for a design.

**Production was checked on 2026-09-24** (read-only; recorded in [T157]). It runs the 16 September build: last
migration `20260619065511_T096_AuditDeleteForArchival`, one college (`DEMO-C`), one curriculum (`IM Core`), one user
(the admin), no CPSA types and no activities. Nothing from [T098] on has reached it, and it never held the legacy
`*_paed` rows, so no data decision has to be re-run by hand there. The deploy is [T157]. **The operator has deferred it
until the EPA stream is complete.** Take a `pg_dump` first: [T130]'s migration empties the progress table and the
bootstrapper refills it (STATE.md).

---

## 2. The complete inventory

Re-baselined 2026-09-24. § 2A is the open queue for the EPA stream; § 2B keeps the rows closed since the 2026-09-19
baseline.

Size: **S** = a session or less · **M** = one focused session · **L** = several sessions.
Verdict: **READY** = an implementer can start today · **NEEDS A DECISION** = the named decision (in § 3, or inside the
task file) must land first · **NEEDS DESIGN** = a design pass comes before code.
Sizes and verdicts are the 2026-09-24 survey's for every task it read, except where the register's same-day amendments
settled a decision the survey flagged ([T135]). For tasks filed after the survey ([T158]–[T171]) and the two it did not
read ([T147], [T151]), the size is **inferred** from the task file's "What to build" and marked so.

### 2A. Open

**Re-baselined 2026-09-25: the stream as planned in § 4 is built.** Every row that stood here on 2026-09-24 as READY,
committee work or a gated instrument has shipped, except the items below. Each shipped task was reviewed, fixed,
merged, browser-checked on dev and pushed, and its "As built" in `execution/tasks/done/` records the evidence. The
review of each change filed follow-ups (T186–T287). Those that bear on correctness or security were built the same day.
The P3 remainder is platform polish, listed in `DASHBOARD.md`, and none of it blocks v11.1.

| Task | What it is | Verdict | Depends on |
|---|---|---|---|
| **Waiting on the College or the operator** | | | |
| [T139] · P3 | `WindowMonths` and the completion date for a four-year registrar | BUILT (q29, the College's 2026-12-04 answer): the expected completion is 48 months of training from the start plus every day of recorded leave (maternity, long sick), never typed; leave is recorded and removed on the trainee's programme page; `WindowMonths` deleted (migration `T139_FourYearsOfTrainingPlusLeave`). Whether leave also pauses targets, the finishing exemption or T430's six months: Proposed no | operator |
| [T170] · P3 | The candidate's milestone self-assessment (page 8's fourth source) has no instrument | BUILT (q28): `self_assessment_cpsa`, six-monthly, signed off by a named mentor; a committee slot and a portfolio line. Whether the College has a set form: follow-up | College |
| [T146] · P3 | A crediting type from another discipline can credit a trainee's curriculum | NEEDS A DECISION (D43) | operator |
| [T152] · P3 | A supervisor at another institution cannot be named | Deferred: D23's documented limit | operator |
| [T153] · P3 | A trainee who left an institution still files there | NEEDS A DECISION: the rule | operator |
| [T171] · P3 | Re-pinning an activity to a newer version (D33 part 2) | BUILT (q35): D64, Proposed: the author before anyone else acts, or an Administrator, moves it when the data fits and the credit is the same | operator |
| **The end-to-end check** | | | |
| [T159] · P3 | Retarget the paediatric runbook onto the seeded catalogue and replay Acts 1–2 on a fresh database | READY | — |
| **After the stream** | | | |
| [T157] · P1 | Production runs the 16 September build | READY, **deferred by the operator** until the stream is complete | `pg_dump` first |

[T106] stays a holding file outside the stream (items 1, 2, 5, 7 and 11, and 13's residue, are platform work).

### 2B. Closed since the 2026-09-19 baseline

| Row as it stood | Now | Evidence |
|---|---|---|
| [T119] — wire `observed_on` | **DONE 2026-09-19** | `CreditApplier` credits off `Activity.ObservedOn`; unblocked [T130] |
| [T123] d1, d3 — axis from the pinned scale; picker narrowed by ladder | **DONE 2026-09-19** | the sequencing warnings with [T110] and [T126] are spent (both shipped). d1 step 2 was not built and has no task (§ 5 item 14) |
| [T123] d2 — two "Mini-CEX (Paediatrics)" and two "DOPS (Paediatrics)" in the picker | **MOOT**; D31 closed 2026-09-24 | the `*_paed` types exist on neither database (W-006; [T157]) |
| [T111] — `?type=` ignored | **DONE 2026-09-19** | — |
| [T100] — rung labels | **DONE 2026-09-19** | the admin editor was split out as [T125] |
| [T099] — the catalogue invisible to non-admins | **DONE 2026-09-24** | production never had the catalogue: [T157] |
| [T105] — transition validation scope | **DONE 2026-09-24** | D22 closed; commit `0a767c2` |
| [T102] fixes 2–3 — `user` field values | **DONE 2026-09-24** | D23 closed; commit `cbc6ca2`. Follow-ups: [T149] (done 2026-09-24), [T150]–[T153] |
| [T110] — `or_scale` binding and the duplicate ladder | **DONE 2026-09-20** | D25 closed by deletion (W-006); commit `b6d594e` |
| [T126] — which ladder an activity was rated on | **DONE 2026-09-20** | full D30 shipped with it; commit `8f23143` |
| [T121] — MSF cannot credit an EPA | **DONE 2026-09-21** | D8–D11 closed 2026-09-20. By D8 MSF credits nothing: a released campaign writes one terminal `msf_cpsa` evidence row per covered EPA, with `counts_for: []`; commit `51d3d8f` |
| [T120] group 1 and the reflective exercise | **DONE 2026-09-24** | `cca_cpsa`, `rca_cpsa`, `chart_stimulated_recall_cpsa`, `reflective_exercise_cpsa`; commit `69fc5d9`. Group 2 was split to [T154] |
| [T122] — the EPA→tool allow-list | **DONE 2026-09-23** | D20 and D21 closed; follow-ups [T144]–[T147] |
| [T130] (was [T098] phase 3) — the annual quota | **DONE 2026-09-23** | D17–D19 closed, D39–D42 decided (§ 3E); commit `256de22` |
| [T098] phase 4 — governance, "no task file" | **Filed as [T131]** | its dependency on phase 3 is met |
| [T104] — retire the legacy FCPaed world | **CLOSED 2026-09-24**, by finding | the data exists nowhere, so D24 and D31 are moot. Successors: [T158] (EPA deactivation), [T159] (the runbook) |
| Rebuild fixes — no caller, not atomic, no stamp | **DONE**, by [T119] (`e115a4f`) and [T130] (`256de22`) | two callers (`CurriculumProgressRebuild.razor:88`, `CurriculumProgressBootstrapper.cs:96`); one `SaveChangesAsync` with an in-memory rollback; stamps `CreditedItemCount` and `CreditScaleMismatchCount` |
| [T106] item 14 — zero-credit completions visible one at a time | **Folded into [T137]** | § 2A |
| MSF defects | **Split.** The dead reminder link: **DONE 2026-09-20** by [T132] (`087dd5f`). The unscoped coordinator list and the unscoped write side: [T113] | Create and Release take a principal since [T121] |
| [T118] — holding file | **CLOSED 2026-09-24** | every finding landed or is moot; its dev evidence rows went with W-006 |
| [T129] — the College message | **DONE 2026-09-20** | all fourteen answered, in two passes (§ 3A-ii) |
| [T134] — the sampling report saw no v11.1 evidence | **DONE 2026-09-20** | commit `50aa464`; this was Wave 3's `GetSamplingConcentrationWarnings` fix |

---

## 3. THE DECISION LIST

> **Scope: product decisions only, `D1`–`D42`.** Decisions about *how the project is run* —
> tooling, workspace layout, process — live in `execution/DECISIONS.md` under a `W-nnn`
> prefix, deliberately distinct so a bare `D30` can only ever mean this register.

This is the section to work through. Nothing below can be inferred from the source, the code or the
repository — each is a judgement, and every one of them is currently being made by default rather than
deliberately.

### 3A. Closed

**C1 — What is the period anchor for "six per annum"? — CLOSED 2026-09-19.**
**The fixed national academic year, subdivided into two semesters.** Annexure B: *"about 5 a month across
an eleven-month academic year … 25 of the 55 fall in each semester"*. Chosen over trainee-anchored 365-day
blocks, which would have been free (`TraineeProfile.GetStage`, `TraineeProfile.cs:66-75`, already computes
exactly that and `CreditApplier` already uses it), because a shared boundary is what makes a departmental
"how are we doing this semester" view computable at all. **Consequence: `GetStage` and the period resolver
now disagree by construction — see D17.**

**D2 — Does page 8 define the instruments? — CLOSED 2026-09-19. No.** Page 8 holds *two* sections and the
EPAs cite the second: "Workplace-based assessment (WBA) tools" defines **nine** tools in one sentence each,
and "Standard assessment information sources" lists **four information sources** (clinical documentation ·
colleagues · patients, guardians and family · the candidate) that ground every summative decision. No field
sets, no per-tool scale, no structure. **The form designs still have to be commissioned.** Full extraction
in [T124]; data in `T098-data/page-8-wba-tools.json`.

**D3 — What is CCA? — CLOSED 2026-09-19. "Clinical Case Analysis"** — *"review of clinical documentation
and discussion of the reasoning and management plan recorded."* The reconciling reading recommended here
was right; the expansion guessed here was wrong. Seed `cca_cpsa`, display "Clinical Case Analysis
(Paediatrics)". No split needed — EPA 1/3's "case discussion" and EPA 2's "notes audit" are both instances
of the one definition.

**D5 — What does RCA stand for? — CLOSED 2026-09-19. "Random Case Analysis"** — *"review of cases selected
at random from the trainee's records to identify knowledge gaps."* Recommendation confirmed verbatim.

### 3A-ii. Closed by the College's reply, 2026-09-20

> The reply is recorded verbatim in `knowledge/college-rfi-v11-1.md`, answers written inline,
> in two passes: eight came back first, and the remaining six after D6, D12, D13, D8, D7 and D15
> were put back. **All fourteen are now answered.**
>
> Two things were NOT settled by the reply and must not be assumed from it: the **scope of the
> "clinical observed interaction" merge** (see D12 — merging Mini-CEX with Direct observation makes
> EPA 10, a leadership EPA, creditable by a Mini-CEX), and **whether June falls in the first
> semester or the second** (see D13). Both are one line from the College: § 3F questions 5 and 1.

**D1 — Is v11.1 final? — CLOSED 2026-09-20. Yes, treat it as final and build from it.** The College's
words: *"Treat 11.1 as final and build from that"* — option (a) of three. The "DRAFT — FOR DISCUSSION"
cover is not current. This was the gate on asking for anything else, and it is open. **Consequence:
[T120]'s critical path is no longer D1; commissioning form designs against v11.1 is now a reasonable
ask.** If a v11.2 lands, the catalogue versions rather than mutates (T091).

**D4 — Is "Case note review" distinct from CCA? — CLOSED 2026-09-20. No, it is an alias.** Option (b)
confirmed. EPA 6's *"Case note review"* and EPAs 1–4's *"CCA"* are the same instrument: page 8's
Clinical Case Analysis, *"review of clinical documentation and discussion of the reasoning and
management plan recorded"*. **Consequence: `case_note_review_cpsa` is not a seed.** `cca_cpsa` is named
on EPAs 1, 2, 3, 4 **and 6**, which drops the instrument count from fourteen to thirteen and gives
[T122]'s allow-list one fewer row to enforce. The alias must be recorded where a reader of Annexure A
will look for it, or the mapping stops matching the published table line by line. **Recorded by [T122]:** the
catalogue keeps each EPA's Annexure A cell verbatim as `annexureTools`, its vocabulary lists "Case note review"
under `cca` in `annexureNames` with a note citing D4, and `PaediatricCatalogueToolSeedTests` resolves every cell
into the seeded keys, failing on a name nothing claims.

**D9 — MSF per period or per EPA? — CLOSED 2026-09-20. Per period, covering many EPAs.** Proposed
default confirmed. Per EPA would have been 15 × 8 = **120 returned questionnaires per registrar per
year**; per period is about 16. **Consequence: `MsfCampaignEpa` is the join that expresses it, and
"MSF completed for EPA 7" means "a campaign covering EPA 7 was released this period", not "a campaign
about EPA 7".** Say that wherever the phrase is printed.

**D10 — Who states the level an MSF asserts? — CLOSED 2026-09-20. The releasing reviewer.** Proposed
default confirmed: one ordinal recorded by a named clinician alongside the summary they already write,
never a mean of respondent scores — *"a mean of 3.4 is not a rung on a ladder reading 1, 2, 3a, 3b, 4,
5"*. Option (a), asking respondents directly, was the only one needing a questionnaire redesign, and it
was not chosen. **Consequence: the field is optional and authored at release, so `MsfQuestion.ScaleId`
stays nullable and no aggregation changes.**

> **A second consequence, found building [T121] on 2026-09-21 and worth stating because it was not
> foreseen here.** Keeping the optional ordinal means `msf_cpsa` carries a `scale` field, and
> `SeedRoundTripTests.Schema_DeclaresARatedFieldExactlyWhenItCarriesAScale` makes that a biconditional:
> a schema with a `scale` field MUST declare `rated_level_field`. So MSF is now in the **rated** set
> alongside the nine of D6 — nine seeded tools, not eight. It is nonetheless invisible on both surfaces
> that read that set, because neither can find an `assessor_user_id` on it: the committee sampling
> report skips it in the numerator and the trajectory chart does not plot it. That is the right answer —
> an MSF asserts a level but names no observing assessor — reached by an accidental mechanism, which is
> why it is pinned by name in `SeedScaleKeyTests.ExactlyNineSeededToolsAreRated` and recorded on [T135].
> **The only thing the College may want to rule on is whether an MSF ordinal should appear on a
> trainee's entrustment trajectory at all.** Today it does not, deliberately. It is § 3F question 7
> (optional).

**D11 — Must more than one respondent group respond? — CLOSED 2026-09-20. Yes, at least two
categories must survive suppression.** Proposed default confirmed. A campaign answered entirely by
eight peer doctors currently passes the release threshold and would credit, showing one category and
the rest suppressed — which is not multi-source feedback. **Consequence: a predicate on the release
gate, which changes when campaigns can be released.**

**D14 — A registrar starting mid-year? — CLOSED 2026-09-20. Exempt the partial period.** Proposed
default confirmed: they start counting at the next boundary, stated plainly on the progress page.
Pro-rata was rejected because it invents a fraction the College never published, and carry-forward
because it makes the second period's target unreadable. **Consequence: a rule in [T130]'s period
resolver, not a target calculation.**

**D16 — Are the 78 descriptors individually assessable? — CLOSED 2026-09-20. No, narrative scope.**
Option (a) confirmed, which is the status quo: `PaediatricCatalogueSeeder` joins them into
`Epa.RequiredKnowledgeSkills` as narrative. **Consequence: zero work, and the largest unplanned item in
the programme is now formally off the table.** Entrustment is judged on the EPA as a whole.

**D37 — Is MSF on eleven EPAs or fifteen? — CLOSED 2026-09-20. Fifteen.** Annexure A's side confirmed
against Annexure B's prose, which said eleven. **Consequence: [T121] may state 15/15 as fact rather
than as one of two readings, and D9's arithmetic stands at 120 questionnaires per registrar per year
under the rejected per-EPA design.** Annexure B's sentence is wrong and should be treated as such
wherever it is quoted.

**D6 — Which instruments produce an entrustment level? — CLOSED 2026-09-20. Nine rated, three
unrated.** The first reply read *"default all rated"*; put back with the observation that this was not
the proposed default, the College corrected it to the nine/three split as proposed.
**Rated** (a named assessor states a level): CBD, Mini-CEX, DOPS, Direct observation, CCA, RCA,
Chart-stimulated recall, Directly observed clinical examination — and Case note review, which D4 makes
an alias of CCA rather than a tenth. **Unrated evidence**: Reflective exercise, Clinical audit,
Portfolio and logbook review. **Consequence: nothing changes.** [T120]'s Group split stands, [T126]'s
`rated_level_field` policy holds, and the trajectory query's rule that only assessor-rated tools belong
on an entrustment chart is not contradicted — which "all rated" would have done, since a reflective
exercise is trainee-authored and rating it would have been a trainee stating their own entrustment
level ([T102]'s defect class, by design rather than oversight).

**D7 — Does an unrated instrument count toward the annual frequency? — CLOSED 2026-09-20. No.**
Option (b), **not** the proposed default (a, volume only). An unrated instrument is documentation, not
assessment, and consumes none of an EPA's published encounters. **Consequence: the three unrated
instruments carry `"counts_for": []`.** That is also what keeps them clear of the hazard this question
carried: a directive with neither `minimum_level_field` nor `minimum_level_fixed` returns `NotGated()`,
which is `MinimumMet: true` — the trainee recorded as having met the supervision minimum on every EPA
it touched. `counts_for: []` is not that; an empty target list is not an ungated directive.

**D8 — Does MSF consume the 55 encounters? — CLOSED 2026-09-20. No.** Option (c): MSF is required
evidence tracked in its own right. The 55 keeps meaning the sum of Annexure A's per-EPA quotas.
**Consequence, and it is why this one had to be right first time: `counts_for` is permanent per pinned
version.** `Activity.SchemaVersion` is assigned exactly once, there is no re-pin path anywhere
([T107]; the move to the current version, [T171] and D64, is refused when the two versions credit differently, so this holds), and a rebuild replays each activity against its
**pinned** version — so whatever `msf_cpsa` v1 ships with is permanent for every activity created under v1,
in both directions. "Ship `[]` now and
switch when it settles" was never available. `msf_cpsa` ships `counts_for: []` from v1.

**D12 — Does EPA 7 exclude general Direct observation? — CLOSED 2026-09-20. No, it does not.**
**Consequence: EPA 7's allow-list gains Direct observation**, and `observed_clinical_exam_cpsa` is not
written — the College's first reply said a Mini-CEX and a clinical examination are the same thing, and
EPA 7 already permits Mini-CEX, so a second seed would be a duplicate in the picker. **Applied by [T122]:**
"Directly observed clinical examination" is an alias of `mini_cex` in the vocabulary, and PAED-007's `wbaTools`
carries `direct_observation`, with a `wbaToolsNote` saying the College added it.

> **One piece is still open and must not be assumed.** The first reply also proposed merging Mini-CEX
> into a new instrument, *"clinical observed interaction ... a mini cex, handover, communication etc."*
> Re-derived from `T098-data/annexure-a.json`: **Mini-CEX** is named by EPAs 1, 2, 3, 4, 6, 7, 8, 12,
> 13; **Directly observed clinical examination** by EPA 7 only; **Direct observation** by EPAs 2, 4, 6,
> 9, 10, 11, 13, 15. Merging Mini-CEX with Directly observed clinical examination changes **no EPA's
> permitted set** — EPA 7 already names both. Merging Mini-CEX with **Direct observation** changes
> eight: EPAs 9, 11 and 15 gain a focused-encounter tool, EPAs 1, 3, 8 and 12 gain ward-round
> observation, and **EPA 10 — "Leading and operating within a clinical team", published allow-list
> exactly "MSF, Direct observation (2)" — becomes creditable by a Mini-CEX.** That is the defect class
> [T122] exists to prevent. Note too that the reply's own example list named *handover*, which is page
> 8's definition of Direct observation, not of Mini-CEX. **Ask before merging.** It is § 3F question 5.

**D13 — The academic year and the semester boundary — CLOSED 2026-09-20; the end revised 2026-12-03. January to
December, with the boundary in June.** Recorded 2026-09-20 as January to November (eleven months, matching Annexure B);
the College's answer of 2026-12-03 put semester 2 at "July – December", so the academic year and semester 2 end on
31 December ([T429], D40). National, as proposed — a per-institution boundary would give two registrars in the same
national programme different targets in the same month. **Consequence: [T130] is unblocked.** One line is still wanted
before it buckets anything: **whether June itself falls in the first semester or the second.** Recorded here as Jan–Jun /
Jul–Dec, which is the reading of "boundary in June" this register has taken; a June encounter is the only thing that
moves if it is wrong. It is § 3F question 1 (the College's 2026-12-03 answer: a date set for the semester 1 review, so
a follow-up asks which); D40 fixed the reading in code. **2026-12-04 (the College, follow-up question 1; [T438]):** "Each
university will set their own review date for the CCC but it would always be 6 monthly." The boundary stays national
and fixed, so this decision stands: what each institution sets is its committee's review date, six months apart
(`Institution.SemesterOneReviewMonth`/`Day`, `CommitteeReviewDate`), which moves the sitting a registrar's six months are
counted to, never the semester an encounter is bucketed in (the operator's reading, Proposed; if the College meant the
semesters themselves to move, this decision reopens).

**D15 — A deadline for filing after the encounter? — CLOSED 2026-09-20. A soft warning beyond
fourteen days, and no hard refusal.** Fourteen, not the ninety proposed. **Consequence: this is new
work, not a change.** Verified 2026-09-20 that no observation-date staleness warning exists today —
the only 90-day constants in the repository are the portfolio-export and scheduled-job-run retention
jobs (T379 retired the portfolio-export one on 2026-10-27: an export's row is kept as long as its record). Fourteen days is tight enough that it will fire routinely, so the "no hard refusal" half is
load-bearing: a registrar blocked by a date validator types today's date instead, which destroys the
encounter date that [T119] exists to protect. **Filed as [T160]** (P2, 2026-09-24), with [T119]'s two
policy-free bounds (not in the future, not before `ProgrammeStartDate`), which were verified unenforced on
2026-09-23 during [T130]: `SchemaValidator.ValidateDateField` checks only that the string parses.

---

### 3B. For the College / CPSA content owner

**All answered.** The first message ([T129], 2026-09-20) carried D1, D4, D6–D16 and D37; page 8 ([T124]) had already
answered D2, D3 and D5. Every one is CLOSED: C1, D2, D3 and D5 in § 3A, the rest in § 3A-ii. The pre-reply text that
stood here (each question with its options and the recommendation sent) is no longer repeated. Each question as sent,
with the College's answers inline, is in `knowledge/college-rfi-v11-1.md`, and this section's full text is in git
history (last at `431e69e`). The next message is § 3F.

Two leftovers from the pre-reply text. D15's recommendation read "a soft 90-day warning"; the College answered
**fourteen days** (§ 3A-ii), and the work is [T160]. **D38 moved to § 3C** on 2026-09-24: it is the maintainer's call,
not a College question, as its own text said.

### 3C. For the maintainer — these gate a wave

**D17 — `GetStage` and the period resolver disagree by construction. Which one moves? — CLOSED 2026-09-23 ([T130]), as recommended: two named concepts.**
`TraineeProfile.GetStage` stays the 365-day "training year" and still selects the per-stage minimum; `AcademicPeriod`
is the new, separately named calendar and selects the bucket. UI copy says "training year N" for one and
"Semester S, YYYY" / "YYYY academic year" for the other, and the progress page says when a training year changed
inside a period (the only place the two visibly interact).
Stage is a 365-day block from `ProgrammeStartDate` (`TraineeProfile.cs:66-75`) and drives T073's per-stage
minimum. The period is a fixed calendar window (C1).
*Options:* re-anchor `GetStage` to the academic year, so "training year" and "period" are one concept ·
keep them as two named concepts with the difference documented · make the period a subdivision of the stage.
**Recommendation: two concepts, explicitly named and documented — `Stage` for the Y1–Y4 curve, `Period` for
the quota.** They answer different questions: which target applies to this trainee, versus which bucket
this encounter falls in. But decide it *out loud*: silently having two notions of "year" is how the lossy
`RequiredCount` happened in the first place.

**D18 — Does `RequiredCount` become per-period, or gain a sibling? — CLOSED 2026-09-23 ([T130]), as recommended: redefined per period, ×4 deleted.**
It is the target per `CurriculumItem.QuotaPeriod` window. The T130 migration rewrote the fifteen seeded rows that still
held the old lifetime multiple (and only those).
Today `PaediatricCatalogueSeeder.cs:356-361` multiplies the annual quota by four programme years, which is
why the page reads "1 / 24".
*Options:* redefine `RequiredCount` as per-period and re-seed (nothing is live, so this is free) · add
`RequiredCountPerPeriod` beside it and leave the lifetime total.
**Recommendation: redefine it, and delete the multiplication.** A lifetime total nobody asked for is what
made the number unreadable. If a lifetime figure is wanted later it is a multiplication in a read model,
not a stored column.

**D19 — Does phase 3 use `CurriculumItem.WindowMonths`, or leave it? — CLOSED 2026-09-23 ([T130]), as recommended: left alone.**
Documented on the property and relabelled "Completion window (months)" in the admin editor, with help text saying it
is not the target period and credit does not check it. Found on the way: the source's "expiry period if not
practised" is six months for EPAs 1, 2, 4, 5, 10 and 12 (10 and 12 added 2026-09-24 from `annexure-a.json`),
yet all fifteen are seeded at 12 — filed as [T139], not fixed.
It exists, is validated (`ManageCurriculumItems.cs:41,57`), is admin-editable, is carried through clone —
and is read by nothing in the credit path. Its sole consumer is `AdmitTrainee.cs:126`. An implementer will
find a period-shaped column already there and assume currency is enforced.
*Options:* use it as the period length · leave it and name the new concept differently · delete it.
**Recommendation: leave it, and say so in the phase-3 task.** It is per-item currency, a different question
from the quota period, and quietly repurposing it would give one column two meanings.
**Superseded 2026-12-04 ([T139]): `WindowMonths` is deleted.** The College fixed the programme at four years of training
plus leave (§ 3F, the follow-up's question 3), so its one reader, the admission's completion default, no longer needs it,
and seeding the expiry into it would leave a column nothing reads beside `DecisionCadence`, which already holds Annexure
B's semester-or-annual split. Migration `T139_FourYearsOfTrainingPlusLeave` drops the column.

**D20 — Where is the EPA→tool allow-list enforced? — CLOSED 2026-09-23 ([T122]), as recommended: (d).**
One predicate, `ToolPermission.Evaluate`, behind the EPA picker and the write path, applied **per credit directive**.
**Every target is checked at create. A changed target is checked on any move from which credit can still be reached,
whoever makes it. An unchanged target is re-checked only when the author hands it on while still able to correct it**:
the mover is the subject or the creator, nobody else has acted yet, the mover can write that directive's field now,
and the move hands it on (credit can follow without coming back through the state it left, or the mover loses write
access to the field). A move from which credit cannot be reached (a CPSA `cancel` or `decline` into a dead end) is
never checked, and a literal `curriculum_item_id` directive is judged only at create. So a pre-T122 draft is refused
when the trainee submits it. An assessor's completion, including an assessor allowed to correct the EPA, is never
refused for an unchanged target, and neither is a trainee's sign-off after assessment or a resubmission after a
decline; an assessor who CREATED the activity is its author. Four review rounds showed why the rule is stated this way:
every test keyed on the shape of an actor rule (`subject` arms, `role:Trainee` submits, fallback approvers, legacy
`requested`-born types, multi-directive rules) broke on some builder workflow. `CreditApplier` and the rebuild never
consult it: dev activity 11, a Mini-CEX
against PAED-011 that its list forbids, is still credited after a rebuild. The refusal is one page-level sentence per
refused item, up to three and then a count of the rest, led by the field's label and naming the instruments the
curriculum accepts, not a message beside the picker, because no per-field error plumbing exists. **Boundaries, recorded:** the gate evaluates the curriculum the subject is on
at the gated write. A subject with no trainee profile passes, and a profile created or re-pointed after the author's
last gated move (normally the submit) is not re-checked when the assessor completes. A list or instrument changed
after the create is applied to an UNCHANGED target only if the author hands the activity on before anyone else acts.
If an assessor picks a draft up first, or the type is born with the assessor (the legacy `requested`-initial shape),
the create was the last check for that target. A changed target is always checked against the current list and key.
One conservative residual is kept on purpose: a withdrawal out of the draft into a holding state the author cannot
edit counts as a hand-on, even if only the author can reopen it; the refusal lands on the author, who can act on it.
*Options:* (a) filter the EPA picker only — cheapest, and unenforced for anything arriving through
`Wombat.Api` or an in-flight draft · (b) reject at credit time — refuses at the one moment nobody can act,
and drops into T108's zero-credit banner whose copy points the reader at their curriculum, which is not
what was wrong · (c) credit but warn — a fourth comparison basis, a new counter, a new banner · (d) reject
at submit, with the picker agreeing.
**Recommendation: (d), with `CreditApplier` deliberately not re-litigating.** An allow-list can be edited
after an encounter was filed; refusing credit retroactively deletes evidence a trainee legitimately
collected under the rule in force at the time. One predicate, two callers — the [T108] shape.

**D21 — What may a tool with no recognised `WbaToolKey` credit? — CLOSED 2026-09-23 ([T122]), as recommended: permissive.**
A null key, a null or empty or unparseable list, and an EPA with no item on the subject's curriculum are all
unrestricted. **The trust boundary this draws:** allow-lists bind the College-seeded instruments, and trust whatever
key an institution declares on its own types. An administrator who leaves a rated type unkeyed, or keys it as another
instrument, escapes the lists, and that is the permissiveness this decision chose, not a defect. The generic
Mini-CEX, DOPS and CBD seeds carry their keys because they are those instruments; ACAT is not a College name and stays
unrestricted. Revisit once institutions have had a release with the builder's "This tool is" picker.
Null means "not a recognised WBA instrument", which is true of every builder-made type.
*Options:* unrestricted (fall through permissively) · refused where the EPA has an allow-list.
**Recommendation: permissive.** [T108] and [T109] both landed on the same rule: a restriction that fires
where the answer is unknown produces an empty picker or a silent refusal, and both are worse failures than
the one being fixed. ⚠ [T122] and [T123] d3 narrow the same two pickers from different directions —
**both must keep the permissive fallback or between them they will empty one.**

**D22 — How does a transition declare its validation scope ([T105])?**
Today `ActivityService.cs:203-207` validates the whole schema in Submit mode on every transition, so a
half-filled draft cannot be cancelled, and the four CPSA seeds encode the workaround: assessor fields carry
no `required: true` and are gated by `requires_fields` instead.
*Options:* infer from the target state (a state with no outgoing transitions validates in Draft mode) · an
explicit `validation: "none" | "draft" | "submit"` property on the transition · leave it and keep the
workaround.
**Recommendation: the explicit property.** Inference is the kind of convention this repository has been
bitten by four times. It is a workflow-DSL addition, so it needs the [T070] treatment: parse **and**
serialise, a builder affordance, and a `SeedRoundTripTests` entry — a property with no `Serialize` half is
dropped at publish with no error.
**Why it gates a wave:** write five more seeds first and the workaround is baked into **nine of fourteen**
types, each then needing its schema re-authored, its test inverted, and a republish that strands every
in-flight activity ([T107]).
**CLOSED 2026-09-24 — the explicit property, with three values, not two.** `all` (the default, and strict),
`owned` (only the `required` fields the mover may write in the state they leave) and `draft` (formats only).
`owned` was the addition: with honest `required` flags on the assessor's fields, a whole-schema check at the
trainee's submit would refuse every submit, so "submit" alone could not deliver the point of the change. All 12 seeds
with transitions were re-authored (no compatibility constraint, W-007) and republished once; a second boot republishes
nothing. *Rejected:* inferring the scope from the target state (the convention family every T122 review round broke);
`none` as a value (a withdrawal carrying a malformed patch would store it).

**D23 — Does [T102] fix 2 land before the ten tools?**
Fix 1 shipped with T070 — a trainee can no longer name *themself* as their own assessor. Nothing yet
validates that a submitted `user`-typed value names someone who holds the required role or is inside the
caller's scope; `SchemaValidator.cs:77` routes `FieldType.User` to plain string validation.
*Options:* fix 2 first · ship the tools and fix 2 after · leave it.
**Recommendation: fix 2 first.** Every one of the ten new tools carries a `user` field, and the fix
generalises to any admin-built tool, which is the platform premise.
**CLOSED 2026-09-24 — fix 2 first, with fix 3.** Recorded with it: the institution judged is the **activity's
stamped one** (the subject's), not the caller's, so the answer never depends on who is looking and there is no
Administrator bypass. An unchanged nominee is judged only at the author's hand-on (D20's clause, shared with T122), so an
assessor's own completion is never refused because they have since lost the role. "Deactivated" means an indefinite
lock or an erasure, not a brute-force lockout. Only the institution is matched, never the nominee's speciality, so an
assessor from another discipline at the same institution can be named (rotations); a `role` may therefore name only a
role whose authority is not bounded by a speciality (not the speciality or sub-speciality admins). A supervisor based at
another institution cannot be named ([T152]). *Rejected:* caller-scoped eligibility (an Administrator would be offered
the whole country, and two viewers of one activity would see different lists); re-judging stored nominees on every move
(strands in-flight work, the T122 lesson).

**D24 — [T104]: what happens to the five trainees on curriculum 2? — CLOSED 2026-09-24, moot.**
No curriculum-2 (FCPaed) trainee exists anywhere: W-006 removed them from dev on 2026-09-20, and production never
had them ([T157]). [T104] closed by finding; its surviving pieces are [T158] and [T159]. The question as it stood:
*Options:* re-pin them to curriculum 3 — needs curriculum 2 pinned to its scale first and a documented
ordinal remap, because a legacy "4 = Independent" silently becomes v11.1's "4 = 3b" · leave them to finish
on curriculum 2 and apply the national catalogue to new intakes only.
**Recommendation: leave them.** A registrar mid-programme should not have their assessment history
reinterpreted, and the alternative is a hand-run live migration over 15 `EntrustmentDecisions` and 4
progress rows with no code to replay it on production. Choosing this also removes T104's only hard blocker
and lets the legacy world be retired by deactivation rather than by migration.

**D25 — [T110]: are "O-R Scale" and "Paed General Entrustment Scale" the same ladder? — CLOSED 2026-09-20, by
deletion ([T110]'s amendment; marked here 2026-09-24).** W-006 removed "Paed General Entrustment Scale", which was
operator data. Two scales remain, `O-R Scale` and the CPSA ladder. **Superseded 2026-09-25 by [T253]:** the stable
slug is built. Seeds bind a scale by its seed key (`"scale_key": "seed:cpsa:scale:v11.1"`), one resolver accepts an id,
a seed key or a name, a migration rewrote every stored name binding to a seed key or id, and a rename is allowed but
warns if a published form still binds by the old name. A scale any published schema binds cannot be deleted.
The ⚠ below is spent: [T110] and [T123] d1 both shipped. The question as it stood:
`DataSeeder.cs:123-127` seeds O-R as Observe only / Direct supervision / Indirect supervision / Independent
/ Supervises others; the browser-made scale in `../log/scenario-paediatrics-history-2026-09.md:160-166` is the same five rungs.
Two ids, one ten-Cate ladder — and the second is **operator data**, so the repo cannot confirm it.
*Options:* merge (re-point every reference, delete one) before pinning anything to either · leave both and
bind the four generic seeds to whichever the curriculum uses · leave it all alone.
**Recommendation: merge, then fix the binding by renaming the four seeds' `scale_key` to the exact name.**
A stable slug is the better long-term answer, but `CreateEntrustmentScaleCommandHandler:34-47` never sets
one, so a `NOT NULL UNIQUE` slug column would throw a raw index violation on the second admin-created scale
— handle the create path first or take the rename.
⚠ Fixing T110 makes every legacy chart gain a five-rung labelled axis at that moment. **T110 and [T123] d1
change the same pictures**; whichever lands second re-checks the other's charts in a browser.

**D38 — Does a committee decision have to record what it was grounded in? — OPEN; gates [T131].** *(new 2026-09-19,
[T124]; moved here from § 3B on 2026-09-24)*
Page 4 of the source is unambiguous: *"The summative entrustment decision for an EPA is taken by the
Clinical Competency Committee, drawing on the standard assessment information sources set out on page 8 —
**never by a single assessor and never from a single form**."* Wombat today lets a committee record an
entrustment decision with **no stated evidence basis at all**. Observed at `431e69e`: every STAR staged through the UI
carries zero evidence links, because `ReviewDetail.razor:427` passes an empty array and the validator requires none
(`StagePendingEntrustmentDecision.cs:45-49`).
*Options:* (a) a phase-4 requirement: each staged decision or agenda line names at least one item from the frozen
evidence snapshot · (b) guidance only · (c) nothing.
**Recommendation: (a), written into [T131]**, whose 2026-09-24 update records it. It is the College's own words about
what a decision *is*, not a product preference, and it is the maintainer's call on scope, not a College question. It
costs less than it looks: `EntrustmentEvidenceLink`, `PendingEntrustmentDecision.EvidenceLinksJson` and the
materialisation at ratify (`RatifyCommitteeDecision.cs:70`) already exist, so the work is a picker over the snapshot and
a `NotEmpty` rule. The links draw from the snapshot, so [T167] and [T138] land before the agenda or with it. The "never
by a single assessor" half is [T165].

### 3E. Decided in [T130], 2026-09-23

Recorded here because each would cost real work to reverse. The first is a correction of this register's own
instruction; the other three are readings of College answers that were silent on the point.

**D39 — The quota window comes from Annexure B's per-semester column, NOT from the `currency` string.**
Wave 4 below said to seed the period from `currency`. That string is the source's "expiry period if not practised"
(Annexure A's "Currency / status"), which Annexure B relabels as the entrustment-decision cadence: "each semester"
for exactly EPAs 1, 2, 4, 5, 10, 12. Annexure B separately publishes a per-semester observation figure for ten EPAs
(1–5, 10, 12 at 3; 6 at 2; 7 and 15 at 1) and none for the five at one per annum, and its own totals (25 per
semester, 55 per year) only reconcile with that column. Seeding from `currency` would have made EPAs 3, 6 and 7
annual. The catalogue now carries an explicit `observationsPerSemester` key; `currency` is deliberately
undeserialized, left for [T131] with a named entry in a guard test ([T131]'s 2026-09-24 update takes it up;
what the column means is § 3F question 10). *Rejected:* `currency` (breaks Annexure B's arithmetic). **Contested, and with the College (§ 3F):** EPAs 3, 6 and 7's own pages say "performed annually", so
Annexure B's split may be planning guidance rather than a hard per-semester target.

**D40 — The calendar: semester 1 is January–June, semester 2 July–December; June is semester 1.** *Revised 2026-12-03
by the College's answer ("July – December"): semester 2 and the academic year end on 31 December, so December is no
longer a fold-in, and the nominal 30 November end and the December notice are gone ([T429]).* The resolver must be
total — it runs inside credit, and nothing bounds an encounter date — and it is: every date lands in exactly one
semester of its calendar year. Every reader (progress pages, Home, the PDFs, the committee's periods) names the
semester's own last day, 30 June or 31 December; `AcademicPeriod.End` is the one date, and D49's last month for
semester 2 and the academic year is December. The boundary lives in one month-and-day constant on `AcademicPeriod`,
so a mid-June answer is expressible; changing it is one line plus a rebuild. Moving the end needed no rebuild: the
buckets were already 1 July to 31 December. *Rejected:* December as next year's semester 1 (equally total, but it
would hand the new year a head start the College never described). *Superseded:* the January–November year with
December folded into semester 2 behind a nominal 30 November end (2026-09-20 to 2026-12-03).

**D41 — Progress is stored per semester, whatever the item's window; D14 is applied when progress is read.**
The row key is (item, trainee, academic year, semester), computed from the encounter date and nothing else, so an
administrator changing an item's window or a trainee's start date needs no re-bucketing. A yearly figure is the sum
of two rows. The College's D14 exemption waives the *target*; credit still lands, still shows, and the transition
is still stamped with what it credited (a suppressed credit would stamp 0 and raise T108's banner, which blames the
curriculum). *Rejected:* rows at each item's own grain (stranded by an edit), and a per-activity ledger (cleaner,
but it replaces the table under every reader for a benefit the rebuild already gives).

**D42 — What "part-way through" means for D14 (provisional; the semester rule confirmed by the College 2026-12-03,
which adds that a registrar is first assessed after six full months, [T430]).** D14 was asked about "a registrar who starts
mid-year" and says nothing about how late is late. A literal reading exempts a registrar who starts on the first
working day of January — 1 January is a public holiday — from a whole year's annual targets. So: a **semester**
target applies if the programme started within the semester's first calendar month (an invented tolerance, named
as such); an **academic-year** target is waived only for a start on or after 1 July, which is the College's own
"mid-year" and invents nothing. Both rules live in `QuotaWindow.LatestOnTimeStart`; a change needs no rebuild.

### 3F. The next message to the College — one line each

A ready-to-send draft, with each interim answer Wombat has adopted, is `college-message-2026-12.md` (2026-12-02; it supersedes the unsent `college-message-2026-09.md` and adds programme length, T139, and assessors from another institution, T152).

Questions 1–5 were collected on 2026-09-23 and 2026-09-24. Questions 6–11 were added on 2026-09-24 from the EPA-stream
survey and the task register; 8–10 were derived by the survey, not raised by the College or an earlier message. None
blocks a build. 1–4 are a read-model change, one constant or a rebuild, because storage is per semester. 5 and 8 are
each a catalogue edit plus a new migration. 6 and 10 shape [T131] and [T139]; T131 builds per-institution routing and
cadence only in the meantime. 9 shapes [T164], which reports the count and does not gate on it until answered. 7 is
optional. 11 gates [T170], which does not invent the form. They are listed so they go in one message.

1. **June** (D13): is June itself in semester 1 or semester 2 — and is the boundary a date in mid-June?
2. **December** (D40): which period does an encounter observed in December count towards?
3. **Per-semester figures** (D39): are Annexure B's per-semester figures a target *each* semester, or a planning
   split of the annual frequency? EPAs 3, 6 and 7's own pages say "performed annually".
4. **Late starters** (D42): is a registrar who starts in the first days of a period (e.g. the first working day of
   January) exempt for it? And is a registrar who finishes part-way through a period held to its target?
5. **"Clinical observed interaction"** (D12, [T122]): does the proposed merge join Mini-CEX with **Direct
   observation**? If so, eight EPAs' tool lists change, including PAED-010 ("Leading and operating within a clinical
   team"), which would become creditable by a Mini-CEX. [T122] seeded the two as separate instruments. The answer is a
   catalogue edit plus a new migration for existing databases.
6. **Committee structure** ([T131]): is the Clinical Competency Committee arrangement, including a neonatal CCC for
   EPAs 4–5, set per institution, or mandated nationally by the College? *Answered 2026-12-03 (the College's Q13
   below): each university sets up its own CCC, and the neonatal EPAs are evaluated by the same CCC. [T431] removed the
   neonatal-panel routing: every EPA goes to the institution's committee.*
7. **MSF on the trajectory** (D36, optional): should the level a releasing reviewer records on an MSF appear on a
   trainee's entrustment trajectory, or stay evidence only? Today it does not, deliberately.
8. **Chart-stimulated recall** ([T120], [T124]): is it the same instrument as Clinical Case Analysis? [T124] read it as a
   strong alias, but it was never asked, and [T120] seeded it separately. A yes adds CCA to EPA 12 and chart-stimulated
   recall to EPAs 1, 3, 4 and 6.
9. **Learner feedback** (D35, [T164]): is it multi-source feedback from students, junior trainees and team members? And is
   EPA 15's "at least two assessors across at least two teaching contexts" two separate occasions, or two respondent
   groups?
10. **"Currency / status"** (D39, [T139], [T131]): is Annexure A's column an expiry, so that an entrustment lapses if the
    EPA is not practised for 6 or 12 months, or the entrustment-decision cadence Annexure B relabels it as?
11. **The candidate's self-assessment** ([T170]): is there a prescribed form for page 8's milestone self-reflection and
    learning plan, how often is it written, and who signs it off?
12. **Clinical audit on EPA 10** ([T154], D45): descriptor 10.5 says "Conduct a clinical audit", but Annexure A's list for EPA 10 does not name the audit, so Wombat refuses an audit filed against PAED-010. Should the list include it?
13. **An appeal window** ([T366], flow 09, *new 2026-10-14*): may a registrar appeal a ratified committee decision at any time, as Wombat allows now, or within a set period after it is ratified? If there is one, how long, and from which date?

**The College's answers, 2026-12-03** (to `college-message-2026-12.md`, pasted by the operator; question numbers are
that message's, not this list's; the operator decided each change the same day):

| Q | The College's answer (verbatim where short) | What Wombat does |
|---|---|---|
| 1 June | "It is a date set out for Semester 1 review" | Not a fixed date: follow-up asks which date and who sets it. Interim (30 June) stands |
| 2 December | "July – December" | **Semester 2 and the academic year end on 31 December** (D40 revised; [T429]) |
| 3 Per-semester | "Not sure" | Interim stands (a target each semester, D39) |
| 4 Part-way | Starting mid-period (e.g. April): "must only be assessed after a full 6 month of completion of training at next review date – that would be December" | D42's semester rule confirmed (a January start is held to semester 1, a later one is exempt); **a registrar reaches a committee sitting only after six full months of training** ([T430]), and Decisions due reads a window that ends before them as not yet assessed, never missed ([T432]). Finishing part-way: unanswered |
| 5 Programme length | (no answer) | Interim stands; follow-up |
| 6 Currency | "Not sure" | Interim stands (a decision cadence, not an expiry) |
| 7 Clinical observed interaction | "Keep as separate tools" | Confirms D12 and [T122] as built |
| 8 Chart-stimulated recall | "Not sure" | Interim stands (separate tools) |
| 9 Learner feedback | "Not sure" | Interim stands (counted, reported, not gated; D35) |
| 10 Audit on EPA 10 | "Will check for you" | Pending |
| 11 Self-assessment | "Should be 6 monthly – sign off should be their mentor" | **[T170] built**: every six months, signed off by a mentor the registrar names (a consultant, no new role; operator). Free text (a self-reflection on the milestones achieved, a learning plan) until the College says whether a set form exists: follow-up |
| 12 Other-institution assessors | (no answer) | Interim stands ([T152]); follow-up |
| 13 Committees | "Each university will set up their own CCC – this includes neonatal. The neonatal EPAs will be evaluated by the same CCC" | **The neonatal-panel routing is removed**: EPAs 4 and 5 go to the institution's committee ([T431]) |
| 14 Appeal window | (no answer) | Interim stands (any time); follow-up |
| 15 MSF on the trajectory | "Not sure. Advice please" | Advice given: keep it as evidence only (D36): an MSF level summarises many people's impressions over a period, not one observed encounter by a named assessor, which is what the trajectory plots. Follow-up offers it |

**The College's answers to the follow-up, 2026-12-04** (to `college-message-2026-12-followup.md`, pasted by the
operator; numbers are that message's):

| Q | The College's answer (verbatim where short) | What Wombat does |
|---|---|---|
| 1 Semester 1 review date | "Each university will set their own review date for the CCC but it would always be 6 monthly" | Not national: each institution sets its own review date, six months apart. **Built in [T438]** (migration `T438_InstitutionReviewDate`), on the operator's reading (Proposed): the semesters stay fixed (January–June, July–December, D13, D40); the date moves the committee's sitting, not the buckets. An institution's administrator sets the semester-1 review's day (April to September) on its record; semester 2's is six months later. The decisions-due page counts [T430]'s six months to that review and reads a window as missed only once it and the review have passed ([T432]); the agenda planner already read the sitting's own date. Unset reads as before |
| 2 Finishing part-way | "I think so" | The interim (one who finishes before the semester's last month is exempt from it) stands, now with the College's tentative yes |
| 3 Programme length | "Yes - fixed 4 years. However when they go on maternity leave or long sick leave this time gets added. For them to have a full 4 years training in months" | Settles [T139]: the expected completion date is 48 months of training from the programme start, pushed out by recorded leave (maternity, long sick leave). **Built in [T139]** (migration `T139_FourYearsOfTrainingPlusLeave`): the last day of 48 months from the start, plus every day of leave, which an administrator of the trainee records on their programme page; `WindowMonths` deleted. Leave moves only the completion (Proposed; the operator may decide it also pauses targets or T430's six months) |
| 4 Audit on EPA 10 | "Add audit form" | The clinical audit joins PAED-010's tool list (D45 revised): a catalogue edit plus a migration. Built in [T439] (migration `T439_ClinicalAuditOnPaed010`) |
| 5 Self-assessment form | "I think the logbook has one. See current logbook attached" | The logbook was not in the paste; [T170]'s free-text form stands until it is read |
| 6 Other-institution assessors | "Leave as decided for now" | The interim stands: only assessors at the registrar's own institution. [T152] waits for the operator: drop or keep |
| 7 Appeal window | (no answer) | The interim stands (any time) |
| MSF advice | "I agree" | **D36 closed**: MSF stays evidence only, off the trajectory |

### 3D. Decisions inside one task

The recommendation stands unless overruled. The options and their costs are written out in the task file
named in the last column — these are here so the list is complete, not so they are re-argued.

| # | Question | Recommendation | Written up in |
|---|---|---|---|
| D26 | Do the five undated generic WBA seeds (`mini_cex`, `dops`, `cbd`, `acat`, `teaching_session`) gain a required `observed_on`? | Yes. An assessment without an encounter date is not evidence of anything | [T119] D1 |
| D27 | Does the encounter date drive the portfolio PDF, the committee review window and the sampling warnings, or only credit and the trajectory? | All of them. Two dates in one product with no rule for which is which is the ambiguity T119 exists to remove | [T119] D2 |
| D28 | Is a `CreatedOn`-sourced date visibly marked to the reader? | Yes, as a follow-up behind T100 — it reads better once the neighbouring label defects are fixed. **[T100] shipped; the follow-up is filed as [T161]** (2026-09-24) | [T119] D4, now [T161] |
| D29 | Rung labels on a 40px axis margin: label or ordinal? | Label when ≤4 characters, ordinal otherwise; full label in the tooltip and the screen-reader table **unconditionally**, so the accessible copy is never poorer than the picture | [T123] D1a |
| D30 | Points on a different ladder from the axis? | Keep them, draw them hollow, exclude from the polyline, label them with their own scale's rung. Dropping them erases recorded evidence the trainee did not create. **Applied by [T126]** (2026-09-20) | [T123] D1b |
| D31 | The duplicate-name rename: which four get renamed? | **CLOSED 2026-09-24, moot.** The legacy `*_paed` types exist on neither database (W-006; [T157]), and no two seeded types share a name (`ActivityTypeSeedCatalogue.cs:94-157`). The recommendation had been the legacy four | [T123] D2 |
| D32 | Should the default rung rendering be the label alone? | Yes. The College's own document says "3a", never "level 4". Keep the ordinal only in the admin scale editor, in its own column | [T100] |
| D33 | [T107]: stranded activities — suppress the impossible action, allow a re-pin, or migrate the handful? | **Part 1 decided: suppress.** The recommendation stood, restated after [T105] in [T107]'s 2026-09-24 update: render the action disabled with a reason naming the fields, not hidden. **Part 2, re-pin vs migrate: recommendation (b), defer**, filed as [T171] (P3, pre-launch readiness). Migrating is moot: production has no activities and W-006 emptied dev. **Part 2 addressed 2026-12-04 by [T171] (D64):** an explicit, audited move to the current version, refused across differing credit | [T107], [T171] |
| D34 | File attachments: build storage, or accept a URL field for now? | **CLOSED 2026-09-24 ([T154]): a link.** The audit's report is a text field restricted to `http(s)` URLs; Wombat stores no files. Attachment storage stays out until a task asks for it (with export, erasure, PDF and CSP). | [T154] |
| D35 | Learner feedback: an MSF template, or a separate token-based form? | **CLOSED 2026-09-24 ([T164]): an MSF template kind.** An `MsfTemplate.Kind` of LearnerFeedback, a `Learner` respondent category, and a teaching context recorded per learner invitation (counted, never named, outside the coordinator's report). Its release writes system-written `learner_feedback_cpsa` evidence, only on EPAs whose list names learner feedback (PAED-015), and credits nothing. EPA 15's "two assessors across two teaching contexts" is reported, not gated, until § 3F question 9 is answered. | [T164] |
| D36 | Should MSF plot on the trajectory chart? | Not under [T121]'s design. `TryParseObservation` requires an `assessor_user_id` and MSF has no honest value for it; naming the release reviewer "the assessor" would be a lie on a clinician-facing chart. **CLOSED 2026-12-04: evidence only.** We advised it, and the College agreed (§ 3F, the follow-up's answers) | [T121] adjacent 5 |
| D44 | [T135]/[T150]: which activities count as sampled rated evidence, and who is the assessor? | **Decided 2026-09-24.** A terminal state of the **pinned** workflow (where credit fires): `completed` for the rated seeds, `recorded` for `msf_cpsa`. The EPA is the stamped `Activity.EpaId` ([T137]). The rating is the pinned `rated_level_field`. The assessor is whoever the rating's `field:` rule names, else the `field:` actors into a terminal state, else the nominee fields when a role writes it, else nobody. Every row lands in exactly one count: attributed, withheld, unreadable (incomplete) or not attributed (MSF; not incomplete). *Rejected:* literal `completed`, "completed or rated", credited-only, folding unreadable into withheld, first nominee when the trainee rates themselves | [T135] as-built |
| D45 | [T154]: may an instrument that credits nothing be filed against an EPA whose Annexure A list does not name it? | **Decided 2026-09-24 (the T154 review; the operator may overrule); revised 2026-12-04 (the College).** No. A type with an instrument key is judged against the tool lists by the EPA it is evidence for (`evidence_epa_field`) when it credits nothing, by the same gate and picker rule and at the same D20 moments as a crediting type. A clinical audit is offered only on PAED-001–003 and PAED-010, a portfolio review only on PAED-015, and a reflective exercise only on PAED-001, 003, 008 and 014. A type with no key stays unrestricted (D21); the MSF release is not gated. *Rejected:* unrestricted, because the committee reads each activity's EPA since [T137]. **Revised 2026-12-04 (the College, follow-up question 4: "Add audit form"):** EPA 10's descriptor 10.5 says "Conduct a clinical audit" but its Annexure A list did not name the audit (§ 3F question 12), so the College added the audit to EPA 10's list: the catalogue's PAED-010 `wbaTools` (noted in `wbaToolsNote`), and migration `T439_ClinicalAuditOnPaed010` for existing databases. | [T154] as-built; [T439] |
| D46 | [T165]: who takes a committee decision? | **Decided 2026-09-24 (the operator may overrule).** A panel holds each member once, exactly one Chair, and at least two members, each an active CommitteeMember at the panel's institution. Recording a decision records who was present, on the decision itself: at least two, the recording chair among them. A remitted appeal records its own quorate sitting. Ratifying needs that recorded quorum, and only the panel's Chair ratifies. There is one chair check, with no Administrator bypass (an Administrator who must act joins the panel as chair first). Staged STARs are fixed once the decision is recorded. The chair being the only assessor is warned about, not refused. The quorum is a fixed 2. *Rejected:* a per-panel quorum, a second member confirming after the chair records, keeping the Administrator bypass, refusing a chair-only assessor. **Amended 2026-09-25 ([T237], [T235]):** no one who holds Trainee sits in any seat, the picker and the save using one rule (`PanelSeat.SittingAt`), because a trainee in a seat can neither act nor count. *Rejected:* a warning that the seat cannot act, and allowing a Trainee in a Member seat only. The appeal body resolves only from a seat that rule still admits (`PanelSeat.AppealBodyAt`). A closing agenda line whose window another sitting has decided is optional ("decided elsewhere"), and an EPA whose deciding STAR is revoked mid-review is named for the chair to stage ([T235]). *For the operator:* a decision staged from that warning and then removed leaves the window undecided after ratify; the decisions-due page shows "Revoked: re-decide". | [T165] as-built |
| D47 | [T205]: what scale does an MSF question with no scale use? | **Adopted 2026-09-24 as an interim default (the operator or the College may replace it).** A 5-point scale, from "Well below expectations" to "Well above expectations". The campaign editor never names a scale for a question, so there was no range at all, and the submit accepted any integer. A question that names a scale uses that scale. The College's own MSF questionnaire (D2, a commissioning ask) would supersede it. | [T205] |
| D48 | [T196]: does the tool gate refuse an EPA that is not in force at the author's hand-on? | **Adopted 2026-09-25 as a default (the operator may overrule).** No. Deactivating an EPA pauses its credit; it does not refuse filing. The picker offers only EPAs in force; the gate stays an instrument check (D20, D21), never a curriculum-membership check. A stored EPA that is no longer in force is labelled "(no longer in use)". Credit follows the EPA's active periods: `Epa.DeactivatedOn` makes the rebuild time-aware, and reactivating re-credits what was filed while it was inactive. *Rejected:* refusing at hand-on, which would make the instrument gate a curriculum-membership check and strand every draft on an EPA the moment it is deactivated. | [T196] |
| D49 | [T209]: what target does a period the programme ends in hold? | **Adopted 2026-09-25 as a provisional default, mirroring D42 (§ 3F question 4 may replace it).** A period that completion or deactivation cuts short before its last month is exempt, as a late start's first period is. A period that ends in its last month holds its full target. Periods after the end are not shown as short: they are outside the programme. *Rejected:* pro-rating, which invents a figure the College never published. | [T209] |
| D50 | [T151]: who does the assessor nudge write to? | **Adopted 2026-09-25.** Not a deactivated account, and not a user who opted out of digest emails (the nudge is a digest). A nominee who has since lost the role or moved institution is still nudged: T102 lets them complete what was handed to them. Skips are logged as counts by reason. | [T151] |
| D51 | [T307]: what does resolving an appeal as "Upheld" do to the decision? | **Adopted 2026-09-26 on recommendation (the operator may overrule).** Nothing of its own, so Upheld is gone. The appeal body has two effects on the decision, so it has two outcomes: **Dismissed**, the decision stands; and **Remitted**, the appeal body replaces it with its own decision, taken by a quorate sitting it records (D46), with a category on a progression review and none on an entrustment-only one, and with its own conditions. Either closes the review for good. Upheld had closed the review with the appealed decision in force, exactly as Dismissed does, under a name that says the appeal succeeded: upholding an appeal against Inadequate Progress left Inadequate Progress standing. The T307 migration rewrote stored Upheld outcomes as Dismissed, what the engine had done with them, and `CK_CommitteeAppeals_Outcome` refuses the old value; the domain and the validator refuse an outcome the enum does not define. The form's Outcome opens on "Select an outcome…" and says each outcome in words ("Dismissed: the decision stands", "Remitted: the appeal body replaces the decision"). *Rejected:* keeping Upheld and having it require a replacement, which is Remitted under a second name, and keeping it as it was. If the operator wants the College's word on the appeal outcomes, the question goes in § 3F. | [T307] |
| D52 | [T300]: who may author an activity type scoped to a College's speciality or sub-speciality? | **Adopted 2026-09-26 on recommendation (the operator may overrule).** The owning College's CollegeAdmin, beside the Administrator: `ActivityTypeScopeGuard` already named the College as the author of its disciplines' types (T091), and the builder now follows the guard. Both builder pages admit the College (`NationalCatalogueAccess`), the CollegeAdmin's nav offers Activity Types, the Scope picker offers exactly the scopes the caller may write (an InstitutionalAdmin her own institution; a CollegeAdmin his College's specialities and sub-specialities; an Administrator all four), and a type the caller may not write opens read-only. *Rejected:* narrowing the guard to the Administrator, which would leave the College unable to maintain the `*_cpsa` instruments it owns. The guard does not yet exempt the system-managed types (`msf_cpsa`, `learner_feedback_cpsa`, T162, T164), so the College can open them for editing; T334 makes them read-only. | [T300] |
| D53 | [T361]: must the chair defer, with a reason, every EPA due at a sitting that the committee does not decide? | **Decided by the operator 2026-10-12, overruling [T131]'s O2 and its Decision 6.** No. A closing agenda line no longer blocks Record: when the committee's decision is recorded, every line still due with nothing staged on it is written as **Not decided at this sitting**, with no reason required. The decision form carries one optional sentence for those lines, which the registrar sees once the review is ratified (O6). Defer, Reinstate and the deferral form go. On the decisions-due page such a window reads **Not decided** (where Deferred read), and a later sitting in the window plans the line again, as a deferral did; **Missed** keeps its meaning, a window ended with no sitting that held the EPA. Why: in the scenario every sitting deferred 9 to 12 of 12 closing lines with one repeated sentence, so the rule produced ritual rather than a record, and round 1 of flow 07 had to invent a bulk deferral to contain it. *Rejected:* keeping O2 with a bulk deferral; waiting for the College's § 3F question 10 (the cadence's meaning), which this does not depend on. Built in flow 07 ([T361]). | [T361] |
| D54 | [T290]: does a registrar who withdraws keep the Trainee role? | **Decided by the operator 2026-10-15.** No. Withdrawal (`DeactivateTraineeProfile`) takes the Trainee role away after its save, as completion does (T080). The withdrawn registrar reads their own record through the `trainee_record` claim (T252), as a graduate does, and is offered nothing to file: nothing observed after their last day could credit (T281), so the role only let them file encounters that silently counted for nothing. It also settles T290's question of a form warning for an encounter dated after the last day: with no role there is no one to warn. *Rejected:* keeping the role and warning on the form while such a date is typed, which keeps a path whose every use is wasted. A no-role user can still open the new-activity page by its address (Step 5.22's note); whether a former registrar may file about themselves stays open there. | [T290] |
| D55 | [T153], F-5.22b: who may file an activity about themselves? | **Decided by the operator 2026-10-15.** Only a registrar whose programme is running. `/activities/new` admits only the Trainee role, which admission grants and the end of a programme takes away (D54), and `ActivityService.CreateDraftAsync` refuses, before anything is built, a subject with no active trainee profile (`ActivityFilingRules`); so does the filing move of a draft (the author's first hand-on), so a draft saved before the end cannot be filed after it. So a graduate, a withdrawn registrar, a pending trainee and staff with no Trainee role file nothing; the pending trainee's menu is Home alone, and My activities offers Log an activity only to the Trainee role. A late filing (D15) must be made before the administrator records the end: an archived record gains no credit from a new filing after the committee has decided. A request filed before the end may still be completed by its assessor after it, and credits as before (T281 judges its encounter date). It also settles T153's create half: a subject whose only profile is inactive, at whatever institution, is refused. *Rejected:* letting a former trainee file a pre-end encounter late, which keeps an archived profile open to new credit; letting a pending trainee file before admission, with no curriculum to count towards. | [T153] |
| D56 | [T394], flow 16 Q3: what does deactivating a College, speciality or sub-speciality do, and does it ask first? | **Decided by the operator 2026-11-04, on recommendation.** It stays, behind a ConfirmDialog naming the record ("Deactivate College of Neurologists of South Africa?") that says only what it does: no new invitation can name it, and a speciality or sub-speciality leaves every institution's adopted disciplines; registrars already admitted and curricula already adopted are not changed. The trigger is an outline "Deactivate…", offered only on a record stored as active; reactivating is the Active box, as on an EPA. *Rejected:* removing deactivation; acting at once with no question (today, T264). Built in flow 16 ([T394]). | [T394] |
| D57 | [T394], flow 16 Q8: may the College's administrator read the entrustment scales? | **Decided by the operator 2026-11-04, on recommendation.** Yes, read-only: CollegeAdmin is admitted to `/admin/entrustment-scales` as an institution's administrator is (the reader's subtitle, no actions), and Entrustment scales joins their menu; a scale's own page and the College's record stay the Administrator's. Step 1.15's Expect changes with it. *Rejected:* keeping Access denied with a line on the sub-speciality page ("Scales are kept by the platform administrator."), which leaves the College unable to read the ladder its own sub-specialities default to. Built in flow 16 ([T394]). | [T394] |
| D58 | [T320], flow 19 Q6: which activity moves and committee outcomes are mailed, and to whom? | **Decided by the operator 2026-11-28, on recommendation.** Recipients come from the pinned workflow, with no new DSL property. A move into a state whose outgoing transitions have a `field:` actor mails the person that field names (Submit, Draft → Requested, mails the assessor in `assessor_user_id`), resolved through the reading the nudge uses (`AwaitingNominees`); a move made by someone other than the subject mails the subject (complete, decline, return, sign-off); a move the subject makes (submit, cancel) does not mail the subject; `role:` and `scope:` actors are never mailed, since a role is many people and the inbox and the nudge serve them. Ratification mails the trainee the review's outcome and each STAR issued, by EPA and level; a lodged appeal mails the appeal body's chair (`PanelSeat.AppealBodyAt`); a resolved appeal (Dismissed or Remitted, D51) mails the trainee; scheduling a review is not a decision and is not mailed. **Refined by the operator 2026-11-28 (flow 19 Q16, Q17, on recommendation):** a type born in a state awaiting a `field:` actor (the generic `mini_cex`, `dops`, `cbd`, `acat`) mails that nominee on create, after the create's save, by the same rule; a lodged appeal mails the first member `AppealBodyAt` returns ("You chair" only for the Chair seat, else "You sit on"), and with nobody seated mails nobody and logs it. All go through `AccountNotices`: after the save, a deactivated account skipped (not the opt-out), a failed send never failing the move, no free text (no note, rationale, reason or form answer). *Rejected:* a per-transition `notify` property in the workflow DSL, which gives an institution control but needs Parse and Serialize, a `SeedRoundTripTests` case, builder UI and re-authored seeds; choose it only if institutions must tune notifications. Built in flow 19 ([T403]). | [T320] |
| D59 | [T242]: when the College adds nationally an EPA an institution already holds as its own item on that curriculum, what happens to the institution's item? | **Adopted 2026-11-02 on recommendation (flow 15 Q15; the operator may overrule).** Nothing: the College's add stays refused until the institution removes its own item, and the refusal names the institution ("Kgosi Kgari Teaching Hospital has PAED-016 as its own item on this curriculum, so it cannot be added nationally until that institution removes it.", `CurriculumAdminScope.NationalBesideNamedLocal`). T223's exclusion constraint keeps a national and a local item off one EPA on one curriculum, and a save that races the check and meets that constraint is refused in the same words. The College owns the national list, but removing an institution's configuration from under it is not the College's to do silently; nothing on the institution's pages changes. *Rejected:* (a) removing the institution's item and measuring its trainees by the national one; (b) absorbing it, so the national item takes its place and its credit history. With no real users (W-007), (a) would be cheap if the operator prefers it. Built in flow 16 ([T394]); held by `CurriculumAdminScopeTests.AddingAnEpaAnInstitutionHasOnTheCurriculumAsItsOwn_SaysSo_NamingTheInstitution` and `CurriculumItemEpaOwnershipTests.AnInstitutionsOwnItem_HoldsItsEpaFromTheCollege_AndNotFromAnotherInstitution`. | [T242] |
| D60 | [T308]: what does a registrar who appealed see of their appeal on their own review? | **Adopted 2026-12-01 on recommendation (the operator may overrule).** What the committee sees: their review's page shows every decision newest first, each with its rationale, its Conditions when set and who sat, one replaced by a remit marked "Replaced on appeal by the decision above." (`DecisionHistory` with `ForTrainee`, the component the committee's page renders); and their appeals (`AppealEntry`, "Your appeal"): the day lodged, the reason, while open the appeal body that will hear it, and once resolved the outcome in words (Dismissed or Remitted, D51), the day and who resolved it. After they lodge, the page reads the review again, so its state and the list's row agree at once. Nothing the committee recorded about the decision or the appeal is withheld from its subject; DESIGN.md's "The decision history and the appeal entry, on both review pages" records the wording. *Rejected:* showing their only the decision in force, the page before flow 09, which hid the decision their appeal replaced, the appeal's outcome and the conditions set for them (they read those only in their exported PDF). Built in flow 09 ([T366]); held by `MyReviewPageTests` (`Lodged_ThePageReadsTheReviewAgain_…`, `ClosedAfterARemit_BothDecisionsNewestFirst_TheFirstMarkedReplaced_HerEntryRemitted_NoForm`). | [T308] |
| D61 | [T374]: how does an existing account (a former trainee after D54, or staff starting a programme) enter a programme? | **Decided by the operator 2026-12-02.** Staff admit it: an account with no active trainee profile and no Trainee role is admitted as a waiting registrar is, from a link on its user page ("Admit to a programme…") to Admit ‹name›. It gets the Trainee role and a new profile (`AdmitTraineeCommand`), keeps every other role it holds, and keeps any archived record: the ended profile stays, read through the `trainee_record` claim (T252), and Trainees' "Completed and closed" still lists it. The InstitutionalAdmin scope rules hold (T056): an admin of institution A cannot admit an account of B, and an id out of scope reads as not found; an account of no institution is refused (M04b); the caller's own account and, for anyone but an Administrator, an Administrator's account are not offered. An account that holds no role takes the chosen curriculum's scope, as a registrar invited to none does (M14); one that holds other roles is offered only the curricula inside its own scope, which it keeps, because the scope is the account's and a new one would widen or narrow what its other roles reach. While the programme runs the Trainee role comes first (T185, T290): a staff role beside it administers no trainee. An invitation to an address that has an account is still refused (T286), and points to the account's page. *Rejected:* a Trainee invitation that attaches to the signed-in holder of the address, which would let whoever reads the mail decide whose account becomes a trainee; adding the chosen curriculum's scope to an account with other roles, which would widen a Speciality admin's or a Coordinator's reach. Built by [T374]. | [T374] |
| D62 | [T146]: may a type that declares credit be filed about a registrar whose programme lies outside the type's scope? | **Proposed 2026-12-04 (the operator may overrule).** No. A type whose credit rules carry a non-empty `counts_for` (`EncounterDatePolicy.CanCredit`) is filed only about a registrar whose programme, the preferred trainee profile credit reads, lies inside the type's scope: Global passes; Institution is the profile's institution; Speciality is the curriculum's sub-speciality's speciality; SubSpeciality is the curriculum's sub-speciality; a level that does not resolve matches nothing. `ActivityService.CreateDraftAsync` refuses it before anything is built, and so does the filing move of a draft (as D55 asks it again), with words that name the type and never an id ("'ACAT' belongs to another discipline, so it cannot count towards this registrar's curriculum and cannot be filed about them."). The type menu (`ListActivityTypesQuery`, given the subject) drops the same types by the same predicate (`ActivityTypeCreditScope`), so it never offers what the create refuses. A type that credits nothing, and a subject with no profile, are not narrowed; the MSF path keeps its stricter check of every type (`EnsureSubjectIsInTypeScope`, T121), which now shares the comparisons. Why: credit reads the subject's curriculum whatever the type's scope, so a General Medicine ACAT (unkeyed, so unrestricted by the tool lists, D21) filed about a paediatric registrar credited the paediatric curriculum; the scope was only a menu filter on the caller's claims. *Rejected:* leaving scope a menu filter (the gap above); binding non-crediting types too, which would take an unrated instrument of another discipline from a registrar for no credit it could give; refusing at credit, where the refusal would land on an assessor who cannot act on it (D20). | [T146] |
| D63 | [T153], T113's notes: which institution runs an MSF campaign once its trainee moves, and whom does a trainee list or picker offer? | **Proposed 2026-12-04 (the operator may overrule).** (1) **A campaign belongs to the institution it was raised at.** Create stamps `MsfCampaign.InstitutionId` with where the trainee trains then (their active profile, the scope create already checks), and every judgement of who runs a campaign reads that stamp (`MsfCampaignRules.RunsCampaign`): the commands (close, withdraw, release, resend, remove an invitee), the campaign page, the report and the coordinator's list and weekly digest (`WhereRunBy`, now a column filter; the digest lists the campaigns stamped with the recipient's institution, not those of the trainees on its roster). Until now they read the trainee's preferred profile today, so a campaign moved with a trainee who changed institution: the coordinators who raised it lost it, responses and all, and the new institution's gained one it had not raised. New work on a draft (adding an invitee, opening it) also asks that the trainee still trains at the campaign's institution (`SubjectTrainsElsewhereNow`): the old institution can only withdraw it, and the new one raises its own. A campaign under way is finished where it was raised; its release still writes its evidence onto the trainee's record, stamped where the trainee trains (the activity stamp, T101). Migration `T153_MsfCampaignInstitution` stamps stored campaigns from the profile in force on the South African day each was created (an inactive profile with no recorded end in force on no day; the active one first, then the latest start), else the preferred profile, and stops, naming it, on a campaign whose trainee holds no profile (T182's rule); the column is required, with a restricting foreign key. (2) **The create page's nominee picker and the create read one answer** (`SubjectScopeResolver.ResolveForFilingAsync`): the subject's scope if their programme runs (D55), else nothing, so a registrar the create refuses is offered nobody, where the picker followed their newest ended profile and listed its institution's assessors. (3) **Current trainees lists active profiles only** (`ListTraineesForSpecialityQuery` over `TraineeScopeResolver.ActiveProfiles`), the profile every row's action and the MSF create ask for, so a trainee who left the institution is no longer returned under it; ended profiles are Completed and closed's. *Rejected:* keeping campaigns on the trainee's current institution (the T113 reading), which hands feedback collected on one hospital's training to another; letting the old institution open a draft about a trainee who has left. *Noted, not changed:* revoking a STAR (`EntrustmentDecisionAuthorization`) is judged by where the trainee trains now, not by the issuing panel's institution, the same follow-the-trainee pattern (a proposal if wanted). | [T153] |
| D64 | [T171] (D33 part 2): may an activity filed on a superseded version of its type move to the current one, and on what terms? | **Proposed 2026-12-04 (the operator may overrule).** Yes, by an explicit, audited move (`MoveActivityToCurrentVersionCommand`, `ActivityService.MoveToCurrentVersionAsync`), offered on the activity page as "Move to version n" only where the rules below allow it. **Who:** the author (subject or creator) while nobody else has acted on it, or an Administrator; not the nominee, who declines a request on a form they cannot complete, as before. **When:** the type has published a later version; the state is not final in the version it is on, and exists, not final, in the current one. **Credit (D8):** refused when the two versions credit differently: their credit rules compared canonically (parsed and written again, never the stored jsonb against serializer text), their instrument (`WbaToolKey`), and the `scale_key` of each rating their credit reads. So what an activity counts for stays fixed by the version it was filed on, and `RebuildCurriculumProgress` replays it as the live completion credits it. **What must fit, before anything is written:** no value in a field the current form lacks, none in a field it hides, nothing whose format it refuses (`validation: draft`); no `field:` field naming the subject; the nominee gate (T102) on each nominee whose rule the current version changed; the encounter-date gate (T160) and the EPA→tool gate (T122) only where the current form reads the date or the evidence EPA differently. As on every write, what does not change is not judged again, and required fields are asked of whoever's move needs them. A refusal names the fields and states by their labels. **What it writes:** the version, the moment, the encounter date and EPA stamped again from the current form, and an audit row `ActivityMovedToCurrentVersion` (activity, state, from and to versions, actor, the activity's institution); never the data, never credit, and no history row, because every reader of "the last move" (the wait, the decisions, credit's replay order) would take one for a move. *Rejected:* allowing a move across differing credit rules and replaying that activity's credit, which overturns D8's premise for a case nobody has met; a history row with a reserved key, which every move reader would have to learn to skip, as T425's draft-save row taught; letting the named assessor move it, which hands them a form other than the one the author filed; migrating stranded rows in bulk (D33's option (c)), moot with no real data. *Limits:* a field the current version newly requires of the author is not checked, so a request moved past its draft can still meet a move that needs it (T107 then names it); the history's moves are named by the current workflow. | [T171] |

---

## 4. The waves

Each wave is a set that can run in parallel. The order between waves is a real dependency, not a
preference, except where it says otherwise. **Re-baselined 2026-09-24:** Waves 0–4 are done and Wave 6 is moot. The
waves are kept as the record of how the stream was sequenced. What is left, and in what order, comes first.

### Order to finish the stream (2026-09-24)

**Done 2026-09-25.** Steps 1–4 are built, and step 5's items are deferred or wait on a decision (§ 2A). Step 6, the deploy,
waits for the operator. The College questions are drafted in `college-message-2026-09.md`.

The operator's instruction stands: *"Not deploying yet, we need to get the EPA stream completed."* So [T157] deploys
after this list, not during it. W-007 applies throughout. The order is a recommendation drawn from the survey; the only
hard arrows are the "Depends on" column in § 2A.

1. **Ready work first.** The [T127] group ([T127], [T143] and [T148], one change to `NewActivity.razor`), [T138],
   [T107], [T125] (with [T136]), [T137] (with [T106] item 14), [T135] (with [T150]), [T160] (the encounter-date bounds),
   [T113], then the small ones: [T140], [T141], [T142], [T144], [T145], [T147], [T151], [T158], [T161], [T162] and
   [T163]. [T159], the runbook replay, can run beside them.
2. **Then the committee work.** [T167] (the evidence snapshot) once [T137] has stamped `Activity.EpaId`; [T165] (who
   takes a decision, and the quorum); [T166] (year targets and the exit rule); then [T168] and [T169]. [T131] comes
   last, once D38 is decided and its design pass is done. College question 6 informs its routing but does not block it.
3. **Then the decision-gated instruments.** [T154] on D34 and the portfolio-review shape; [T164] (learner feedback) on
   D35; [T170] on the College's answer to question 11.
4. **[T139] with the currency question** (§ 3F question 10), decided alongside [T131]'s cadence (built 2026-12-04 on the
   College's programme-length answer instead; the currency question no longer bears on it). It edits the same page
   as [T125], so it follows it.
5. **Decide or defer; none is needed for v11.1:** [T146] (D43), [T152], [T153], [T171].
6. **Then [T157] deploys**, with a `pg_dump` first.

Operator decisions to take along the way: D38 (gates [T131]), D34 and the portfolio-review shape (gate [T154]), D35
(gates [T164]), [T165]'s quorum floor and Administrator bypass, [T139]'s `WindowMonths`, [T166]'s graduation
behaviour, and whether to build or defer [T146], [T152] and [T153].

### Wave 0 — the evidence run — **DONE (2026-09-19)**

One real assessment end to end on curriculum 3. It proved the credit engine and produced eight findings,
three of them new. Everything below is planned against evidence rather than against a reading of the code,
which was the point.

### Wave 1 — ask, extract, and fix what needs nobody — **DONE**

Four independent threads, all startable today.

1. ~~**Send the College D1, D4, D6–D16 and D37.**~~ **DONE 2026-09-20 — [T129].** All fourteen were answered, in two
   passes (§ 3A-ii). The next message is § 3F.
2. ~~**Extract page 8 (D2).**~~ **DONE 2026-09-19 — [T124].** It closed D2 (the answer is *no*: page 8
   defines nine tools in one sentence each and four *information sources*, and specifies no field sets),
   closed D3 (CCA = **Clinical Case Analysis**) and D5 (RCA = **Random Case Analysis**), and evidenced D4
   and D12: the document **defines nine tools and Annexure A uses fourteen**, with a clean partition —
   every tool on ≥3 EPAs is defined, every tool on ≤2 is not. It also extracted **Annexure B for the first
   time** (`T098-data/annexure-b.json`), which hands phase 3 a published per-semester column and phase 4 a
   decision cadence, and it found a **source contradiction about MSF** (D37).
3. ~~**[T119] — `observed_on`.**~~ **DONE.** `Activity.ObservedOn` is a real column and credit runs off
   it; `ResolveObservationDate` is gone. The rebuild warning that stood here is spent.
   `RebuildCurriculumProgressCommand` now has two callers (`/admin/curriculum-progress`,
   `CurriculumProgressRebuild.razor:88`, and `CurriculumProgressBootstrapper.cs:96`), commits in one `SaveChangesAsync`
   with an in-memory rollback, and stamps `CreditedItemCount` and `CreditScaleMismatchCount`. Fixed by [T119] and
   [T130] (observed at `431e69e`). The original instruction is in git history.
4. ~~**The clinician-facing reading of every number.**~~ **DONE 2026-09-19**, browser-verified on dev.
   [T100] tiers 1–3 (premise rewritten first — it was wrong twice), [T123] d1 (axis from the scale),
   [T123] d3 (picker narrowing — the SQL check passed: the four `_paed` types declare `scale_key` **"2"**,
   a raw id, and curriculum 3 pins scale 3, so all four drop off a v11.1 trainee's menu, which is more
   than the task predicted) and [T111]. [T099] closed on 2026-09-24: production never had the catalogue, and
   the deploy is [T157], deferred.
   Three defects in the specified fixes were caught before they shipped — an HTML-injection hole in D29's
   axis label, an integer-stepper assumption about contiguous ordinals, and `ChartPoint.Label` not being a
   rung label at all. Split out: [T125], [T126], [T127].

**Unblocks:** phase 3 (which cannot bucket without a date), and a registrar being able to read their own
progress page.

### Wave 2 — make the platform ready for ten more seeds — **DONE except [T107]**

**This wave exists for one reason: [T105] must precede the ten tools.** The four CPSA seeds encode a
workaround forced by Submit-mode-on-every-transition. Write five more seeds first and it is baked into nine
of fourteen types, each then needing a re-authored schema, an inverted test and a republish that strands
in-flight activities. It did: [T105] landed (`0a767c2`) before [T120] (`69fc5d9`), and all 12 seeds with
transitions were re-authored with an explicit `validation` (D22).

Runs in parallel: ~~[T105] (D22)~~ **DONE 2026-09-24** · ~~[T102] fix 2 (D23)~~ **DONE 2026-09-24** · ~~[T110] + the
ladder merge (D25)~~ **DONE 2026-09-20** · [T107]'s suppression (D33 part 1): **open, READY** · [T106] item 14: **open,
folded into [T137]**.

The counterweight that stood here (do not block Wave 3 on T105 indefinitely) is spent: [T105] did not slip.

### Wave 3 — fidelity: the instruments

Three independent tracks. Start each as its decisions land.

- **[T121] — MSF. DONE 2026-09-21.** D8–D11 closed. By D8 it credits nothing: a released campaign writes one terminal
  `msf_cpsa` evidence activity per covered EPA, with `counts_for: []`. The dead reminder link that stood on its
  critical path (`MsfInvitationExpiryReminderJob.cs:57` mailed the token hash) was fixed first, by [T132] (2026-09-20).
- **[T120] group 1 — DONE 2026-09-24.** Three rated seeds (D4 and D12 retired two of the five), plus
  `reflective_exercise_cpsa`. The `GetSamplingConcentrationWarnings.cs` blindness to the paediatric keys, named here as
  part of the same change, was fixed separately by [T134] (2026-09-20).
- **[T122] — the EPA→tool allow-list. DONE 2026-09-23.** D20 and D21 closed as recommended. Composes with [T123] d3;
  both keep the permissive fallback, and the EPA picker falls back to T108's creditable set rather than emptying.
  **Consequence for [T120]:** each new `*_cpsa` seed must declare its vocabulary key in `ActivityTypeSeedCatalogue`
  (the entry's `WbaToolKey` is required), and a seed added after T122 reaches an existing database's key only on
  create.
- **Still open in this wave:** [T154] (clinical audit and portfolio review; D34 and a design) and [T164] (learner
  feedback; D35). Between them they cover the three vocabulary instruments without a seed. [T170] (the candidate's
  self-assessment) is page 8's fourth information source, not an Annexure A instrument; on the College's answer (§ 3F
  question 11, 2026-12-03) it joined the vocabulary as `self_assessment`, on no EPA's list, and is seeded as
  `self_assessment_cpsa`.

**State the priority honestly:** none of the ten tools unlocks an EPA. Every one of the 15 already permits
at least one seeded tool. The value here is tool-mix fidelity and the College's own allow-list — not
reachability. If only one thing in this wave gets done, it is MSF. MSF was done first.

**Unblocks:** a portfolio that looks like the one v11.1 describes, and a CCC with case-analysis and
reflective evidence to weigh.

### Wave 4 — the quota ([T098] phase 3) — **DONE (2026-09-23), as [T130]**

Shipped as its own task file. Progress is stored per semester and read against a per-window target through one
shared read model; the College's D14 is applied when reading; the progress page, the trainee dashboard and the
three staff dashboards all say "n of m" for a named period. The instruction that stood here — seed the period from
the `currency` string — was wrong, and is corrected by D39 (§ 3E). The migration empties the progress table on
every existing database, and `CurriculumProgressBootstrapper` rebuilds it at the next startup; the manual rebuild
is `/admin/curriculum-progress`.

### Wave 5 — governance ([T098] phase 4) — **filed as [T131]**

Per-EPA panel routing so EPAs 4–5 go to the neonatal CCC (removed by [T431] on the College's 2026-12-03 answer: one
CCC decides every EPA); semester cadence; an EPA agenda on reviews so
"6 decided each semester + 9 annually" can be scheduled and chased. Depends on Wave 4's period concept, which has
shipped. ~~Also has no task file.~~ **[T131]** (P2) waits on D38 (§ 3C), a design pass, and College question 6 for
routing. Its 2026-09-24 update adds Annexure A's `currency` column (D39). Three siblings were filed the same day from the
survey: [T165] (one person can take a decision), [T166] (year targets and the exit rule) and [T167] (the evidence
snapshot). With [T138], they land before T131's agenda or with it.

### Wave 6 — retire the legacy world — **no longer real work (2026-09-24)**

There is no legacy world left to retire. W-006 removed the four `*_paed` types, the FCPaed curriculum and its trainees
from dev on 2026-09-20, and production never had them ([T157]'s read-only query, 2026-09-24). [T104] closed by finding,
and D24 and D31 are moot. Two pieces outlived the data: [T158] (deactivating an EPA hides nothing from progress, and
credit still applies) and [T159] (the scenario runbook still builds the FCPaed world by hand, so a replay would bring it
back). The plan that stood here (deactivation, a hand-run production migration and a runbook) is in git history.

---

## 5. What is still not planned, even now

Honest list. **Re-baselined 2026-09-24:** twelve items stood here on 2026-09-19 with no task file. Most now have one,
and each line says where it went. Items 13 and 14 are new. What is still unplanned is items 2, 3, 11, 13 and 14.

1. ~~**[T098] phase 4 has no task file of its own.**~~ **Filed as [T131]**, with siblings [T165], [T166] and [T167]
   (2026-09-24). What stays open is its design pass, which T131 requires before code, and D38.
2. **File attachments.** Still unplanned. D34 parks it behind a link field, and [T154] carries only the decision.
   Observed at `431e69e`: `FieldType.File` renders a placeholder (`ActivityForm.razor:99-102`), is validated as a plain
   string (`SchemaValidator.cs:82`), and the builder still offers it (`ActivityTypeEdit.razor:340`); no `InputFile`,
   `IBrowserFile` or `IFormFile` exists in `src`. If D34 picks storage, it needs its own task: the data-rights export,
   erasure, the PDF and the CSP. If not, hiding the field type from the builder is a small task the survey suggested
   and nobody has filed.
3. **Portfolio and logbook review needs a design, not a form.** It reviews *"teaching sessions, journal
   club presentations, feedback received, and reflective entries"* — a body of work Wombat already holds. It is now the
   second decision on [T154]. The recommended shape is a review record naming the trainee and a period, pointing at the
   existing portfolio export, signed by a named reviewer. The design itself is not done.
4. ~~**Learner feedback.**~~ **Filed as [T164]** (2026-09-24); it waits on D35. The per-context threshold is § 3F
   question 9.
5. ~~**A tool-mix rule.**~~ **Moot.** D8 closed as (c): MSF credits nothing, and Annexure A has no per-tool sub-quota,
   so there is nothing to cap.
6. ~~**A `SystemManaged` flag on `ActivityType`.**~~ **Done in [T162]** (2026-09-24): `msf_cpsa` is off the picker and
   refused at a person's create, and the dead `ActivityPermissionRule` table is dropped.
7. ~~**The MSF feature's own scope defects.**~~ **In [T113]**, widened 2026-09-24 to the coordinator list and to Open,
   Close, Withdraw, AddInvitation and the aggregate report. Create and Release take a principal since [T121].
8. **The two tool taxonomies are still two.** Moving the classification onto `WbaToolKey` is [T144] (READY, S).
   Nothing forces it.
9. ~~**The 78 descriptors.**~~ **Closed by D16**: narrative, as carried in `Epa.RequiredKnowledgeSkills`.
10. ~~**Production.**~~ **Verified 2026-09-24 and filed as [T157].** The operator has deferred the deploy until the
    stream is complete.
11. **Grouped display of the synthetic MSF activities.** [T137] makes each row say its EPA and encounter date. Grouping
    a campaign's rows stays unbuilt and unplanned.
12. ~~**Nothing plans how the 21 CCC decisions per registrar per year get scheduled or chased.**~~ **[T131]**'s agenda,
    with [T166] for each trainee's standing against the year targets.
13. **The MSF questionnaire** *(new 2026-09-24)*. No College MSF questionnaire is seeded. A template can be made only
    inline on `CampaignEdit.razor:241-256`, as one scale question and one long-text question with no scale bound
    (observed). Page 8 specifies no fields (D2), so this is a College commissioning ask, not code.
14. **[T123] d1 step 2** *(new 2026-09-24)*: deriving the trajectory axis from the activities' own ladders when an item
    is unpinned. It was not built ([T126]) and has no task. Every seeded item is pinned (16/16 on dev after W-006), so
    it is left unplanned on purpose. Revisit only if an institution adopts an unpinned curriculum.

---

## Task files referenced

Every task id in brackets above, by lane, as of 2026-09-24. Paths are under `execution/tasks/`.

**`done/`:** [T070] `T070-assessor-rating-edit-and-note.md` ·
[T098] `T098-epa-v11-adoption.md` ·
[T099] `T099-paediatric-catalogue-unreachable.md` ·
[T100] `T100-entrustment-rung-label-display.md` ·
[T102] `T102-assessor-self-assignment-escalation.md` ·
[T104] `T104-retire-legacy-paediatric-data.md` ·
[T105] `T105-transition-validation-scope.md` ·
[T108] `T108-scope-without-adoption-silently-uncredited.md` ·
[T109] `T109-cross-scale-credit-comparison.md` ·
[T110] `T110-or-scale-key-mismatch.md` ·
[T111] `T111-new-activity-type-query-parameter-ignored.md` ·
[T118] `T118-v11-1-evidence-run-findings.md` ·
[T119] `T119-wire-observed-on-as-the-encounter-date.md` ·
[T120] `T120-remaining-v11-1-wba-tools.md` ·
[T121] `T121-msf-cannot-credit-an-epa.md` ·
[T122] `T122-enforce-epa-tool-mapping.md` ·
[T123] `T123-evidence-run-ui-defects.md` ·
[T124] `T124-page-8-extraction-findings.md` ·
[T126] `T126-an-activity-does-not-know-which-ladder-it-was-rated-on.md` ·
[T129] `T129-send-the-college-the-v11-1-decision-list.md` ·
[T130] `T130-the-annual-quota.md` ·
[T132] `T132-msf-dead-reminder-link-and-unscoped-campaign-list.md` ·
[T134] `T134-committee-sampling-reports-zero-rated-evidence-for-every-v11-1-trainee.md` ·
[T149] `T149-the-sso-link-endpoint-is-an-unthrottled-password-oracle-that-binds-any-external-identity-and-sso-sign-in-ignores-lockout.md`

**`queued/`:** [T106] `T106-activity-platform-backlog.md` ·
[T107] `T107-stranded-activities-pinned-to-old-versions.md` ·
[T113] `T113-caller-supplied-trainee-id-queries.md` ·
[T125] `T125-curriculum-item-minima-are-unguided-integer-writes.md` ·
[T127] `T127-a-failed-submit-leaves-an-orphan-draft-behind.md` ·
[T131] `T131-epa-governance.md` ·
[T135] `T135-sampling-denominator-numerator-disagree.md` ·
[T136] `T136-curriculum-scale-change-fails-silently.md` ·
[T137] `T137-a-campaign-s-per-epa-evidence-rows-are-indistinguishable-on-the-trainee-s-own-activity-list.md` ·
[T138] `T138-the-committee-evidence-snapshot-includes-draft-open-and-withdrawn-msf-campaigns.md` ·
[T139] `T139-the-v11-1-items-are-seeded-with-a-12-month-window-and-max-windowmonths-gives-a-four-year-registrar-a-one-year-completion-date.md` ·
[T140] `T140-the-integration-suite-s-msf-flow-test-cannot-set-itself-up-on-a-fresh-schema-and-leaks-a-schema-every-time-it-fails.md` ·
[T141] `T141-a-trainee-cannot-reach-my-progress-from-the-navigation.md` ·
[T142] `T142-activity-pages-print-raw-user-ids-where-people-s-names-belong.md` ·
[T143] `T143-after-a-successful-submit-the-new-activity-form-keeps-every-value-inviting-a-duplicate.md` ·
[T144] `T144-classify-rated-evidence-sources-by-wbatoolkey-and-retire-the-hard-coded-activity-family-list.md` ·
[T145] `T145-the-legacy-formepalink-admin-screen-maps-instruments-to-epas-and-restricts-nothing.md` ·
[T146] `T146-a-crediting-activity-type-from-another-discipline-can-credit-a-trainee-s-curriculum.md` ·
[T147] `T147-campaignedit-s-epa-checkbox-group-has-a-label-pointing-at-no-element.md` ·
[T148] `T148-submit-on-activities-new-cancels-a-requested-born-activity-the-moment-it-is-created.md` ·
[T150] `T150-sampling-and-trajectory-count-assessors-from-drafts-and-cancelled-requests-by-a-hard-coded-field-key.md` ·
[T151] `T151-the-assessor-nudge-job-emails-deactivated-and-opted-out-nominees.md` ·
[T152] `T152-a-supervisor-based-at-another-institution-cannot-be-named-on-a-trainee-s-assessment.md` ·
[T153] `T153-a-trainee-who-has-left-an-institution-still-files-new-activities-there-and-is-shown-its-staff-to-nominate.md` ·
[T154] `T154-clinical-audit-and-portfolio-review-cannot-be-filed-one-needs-an-attached-report-the-other-a-design.md` ·
[T157] `T157-production-runs-the-16-september-build-none-of-t098-t149-is-deployed-so-the-epa-catalogue-does-not-exist-there.md` ·
[T158] `T158-deactivating-an-epa-does-not-hide-it-from-progress-and-credit-still-applies-to-it.md` ·
[T159] `T159-retarget-the-paediatric-scenario-runbook-scenario-paediatrics-md-acts-1-2-onto-the-seeded-v11-1-catalogue.md` ·
[T160] `T160-the-encounter-date-is-unbounded-a-future-or-pre-programme-date-is-accepted-and-nothing-warns-past-d15-s-fourteen-days.md` ·
[T161] `T161-an-undated-activity-s-filing-timestamp-is-presented-as-its-encounter-date.md` ·
[T162] `T162-the-type-picker-offers-the-system-written-msf-cpsa-to-trainees.md` ·
[T163] `T163-every-msf-response-scans-every-invitation-ever-issued.md` ·
[T164] `T164-learner-feedback-paed-015-cannot-be-recorded.md` ·
[T165] `T165-a-committee-decision-can-be-taken-by-one-person-a-one-member-panel-validates-and-the-chair-alone-ratifies.md` ·
[T166] `T166-the-committee-cannot-see-where-a-trainee-stands-against-annexure-a-s-target-level-for-their-year-or-against-the-exit-rule.md` ·
[T167] `T167-the-committee-s-evidence-snapshot-names-no-epa-tool-rating-or-encounter-date-and-a-star-can-be-staged-on-an-epa-outside-the-trainee-s-curriculum.md` ·
[T168] `T168-no-surface-shows-per-epa-and-period-whether-an-msf-covered-it.md` ·
[T169] `T169-the-portfolio-pdf-has-no-per-epa-progress-and-prints-unrated-and-msf-evidence-as-never-completed.md` ·
[T170] `T170-the-candidate-s-milestone-self-assessment-and-learning-plan-page-8-s-fourth-information-source-have-no-instrument.md` ·
[T171] `T171-an-activity-pinned-to-a-superseded-version-cannot-be-re-pinned-to-the-current-one.md`

Source data extracted from `EPA version 11.1.docx`: `execution/tasks/done/T098-data/annexure-a.json` ·
`execution/tasks/done/T098-data/annexure-b.json` (new, [T124]) · `execution/tasks/done/T098-data/page-8-wba-tools.json` (new, [T124]) ·
`execution/tasks/done/T098-data/epa-detail.json`.
