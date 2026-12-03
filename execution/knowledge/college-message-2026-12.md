# Message to the College (December 2026)

**Sent and answered 2026-12-03.** The answers are in `EPA-PROGRAMME.md` § 3F; the follow-up is `college-message-2026-12-followup.md`.


Replaces the unsent September draft (`college-message-2026-09.md`). The message runs from **Subject** to the signature;
everything under "For us" below the second rule is internal and is not sent.

---

**Subject:** Paediatric EPA curriculum v11.1: fifteen short questions from the Wombat build

Dear colleagues,

Thank you for your answers to our first set of questions. Every one of them is now built into Wombat.

Building the rest of the v11.1 programme raised fifteen more. Most can be answered in a line. Where Wombat has had to
adopt an interim answer, we state it, so you only need to reply if it is wrong. None of these holds up the build; each
answer is a small change.

## The academic calendar and targets

1. **June.** Is June itself in semester 1 or semester 2, or is the boundary a date in mid-June?
   *Interim:* semester 1 is January to June, and semester 2 is July to November.

2. **December.** Which period does an encounter observed in December count towards?
   *Interim:* the second semester of the same year. December does not count towards the next year.

3. **Per-semester figures.** Are Annexure B's per-semester observation figures a target for *each* semester, or a
   planning split of the annual frequency? The pages for EPAs 3, 6 and 7 say "performed annually".
   *Interim:* a target each semester, as Annexure B's totals (25 a semester, 55 a year) add up only that way.

4. **Starting or finishing part-way through a period.** Is a registrar who starts in the first days of a period (for
   example the first working day of January) exempt from that period's target? And is a registrar who finishes
   part-way through a period still held to its target?
   *Interim:* a registrar who starts within a semester's first month is held to that semester's target, and one who
   starts later is exempt. A registrar who finishes before a semester's last month is exempt from it. For a yearly
   target, only a start on or after 1 July exempts. An encounter observed after the registrar's last day counts for
   nothing.

5. **Programme length.** Is the paediatric registrar programme a fixed four years? If not, what sets a registrar's
   expected completion date (for example part-time training or an interruption)?
   *Interim:* we are assuming four years from the programme start.

6. **"Currency / status" in Annexure A.** Is the 6- or 12-month figure an *expiry*, meaning an entrustment lapses if
   the EPA is not practised for that long? Or is it the cadence of entrustment decisions, as Annexure B relabels it?
   *Interim:* a decision cadence. An entrustment lapses only at the expiry date the committee sets when it decides,
   not for want of practice.

## The assessment tools

7. **"Clinical observed interaction".** Does it join the Mini-CEX with Direct observation? If so, eight EPAs' tool lists
   change, and EPA 10 ("Leading and operating within a clinical team") could be credited by a Mini-CEX.
   *Interim:* they are separate tools.

8. **Chart-stimulated recall.** Is it the same instrument as Clinical Case Analysis? A yes adds Clinical Case Analysis
   to EPA 12, and chart-stimulated recall to EPAs 1, 3, 4 and 6.
   *Interim:* they are separate tools.

9. **Learner feedback.** Is it multi-source feedback from students, junior trainees and team members? And does EPA 15's
   "at least two assessors across at least two teaching contexts" mean two separate occasions, or two groups of
   respondents?
   *Interim:* recorded as multi-source feedback from learners; the count is shown to the committee, not enforced.

10. **Clinical audit on EPA 10.** Descriptor 10.5 says "Conduct a clinical audit", but Annexure A's tool list for EPA 10
    does not name the audit, so an audit filed against EPA 10 is currently refused. Should the list include it?

11. **The candidate's self-assessment (page 8).** Page 8 names a fourth information source for every EPA decision: the
    candidate's self-reflection on the milestones achieved and a learning plan. Is there a prescribed form for it? How
    often is it written (each semester, or before each committee sitting), and who signs it off?
    *Interim:* none. Wombat will not invent a form; it waits for yours.

12. **Assessors from another institution.** May a registrar be assessed by a consultant based at another institution,
    for example a visiting or outreach consultant? If so, does the registrar's own institution have to approve that
    consultant first?
    *Interim:* only assessors at the registrar's own institution can be named.

## Entrustment decisions and committees

13. **Committee structure.** Is the Clinical Competency Committee arrangement, including a neonatal committee for
    EPAs 4 and 5, set by each institution or mandated nationally?
    *Interim:* each institution sets up its own panels. EPAs 4 and 5 go to a neonatal panel where the institution has
    one.

14. **An appeal window.** May a registrar appeal a ratified committee decision at any time, or only within a set period
    after it is ratified? If there is a period, how long is it, and from which date does it run?
    *Interim:* at any time.

15. **Optional: multi-source feedback on the trajectory.** Should the entrustment level a reviewer records when
    releasing a multi-source feedback report appear on a registrar's entrustment trajectory, or stay as evidence only?
    *Interim:* evidence only.

With thanks,

[sender]

---

## For us (do not send)

**Where each answer lands.** Question numbers in this message differ from `EPA-PROGRAMME.md` § 3F; this table maps
them.

| Here | § 3F | Decision or task | What an answer changes |
|---|---|---|---|
| 1 | 1 | D13, D40 | One constant on `AcademicPeriod` and a progress rebuild |
| 2 | 2 | D40 | The same |
| 3 | 3 | D39 | The read model; storage is already per semester |
| 4 | 4 | D42 | The read model |
| 5 | new | **T139** | Replaces `max(WindowMonths)` as the completion date |
| 6 | 10 | D39, **T139**, T131 | What `WindowMonths` means; whether entrustments expire |
| 7 | 5 | D12, T122 | A catalogue edit and a migration |
| 8 | 8 | T120, T124 | A catalogue edit and a migration |
| 9 | 9 | D35, T164 | Whether the count gates |
| 10 | 12 | T154, D45 | A catalogue edit and a migration |
| 11 | 11 | **T170** | A seeded instrument, its committee slot and its portfolio section |
| 12 | new | **T152** | An affiliation model read by `NomineeDirectory` |
| 13 | 6 | T131 | Panel routing |
| 14 | 13 | T366 (flow 09) | An appeal deadline |
| 15 | 7 | D36 | The trajectory's sources |

**Not College questions: the operator's own calls.** These three were listed among the College-gated tasks, but each
is a product decision:

- **T146:** should an activity type's scope bind what it may credit? For example, should a General Medicine ACAT filed
  about a paediatric registrar credit the paediatric curriculum? The recommendation is yes, refused at create and
  hidden from the menu.
- **T153:** mostly settled by D55, since a subject with no active profile files nothing. What is left is internal: an
  MSF campaign follows its trainee, and `ListTraineesForSpecialityQuery` offers past profiles.
- **T171:** may an activity stuck on a superseded form version be moved to the current one? The recommendation is the
  author before anyone else acts, or an Administrator, only when the two versions' credit rules are the same, and
  audited.
