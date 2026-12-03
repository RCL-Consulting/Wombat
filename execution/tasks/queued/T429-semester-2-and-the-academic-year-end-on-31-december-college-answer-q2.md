---
id: T429
title: Semester 2 and the academic year end on 31 December (College answer, Q2)
status: queued
priority: P2
owner: agent
depends_on: []
created: 2026-12-03
---

# T429 — Semester 2 and the academic year end on 31 December (College answer, Q2)

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Medium. Every progress page, quota window and the end-of-period wording read the College's year wrong.
**Surfaced:** the College's answer to `college-message-2026-12.md` Q2, "July – December" (2026-12-03, pasted by the
operator). The operator decided: semester 2 and the academic year end on 31 December.

## Symptom

`AcademicPeriod` (D13, D40) runs the College's year January to November: semester 2 "ends" on 30 November, December
folds into semester 2 with a notice ("encounters in December still count towards Semester 2, 2026."), and
`QuotaWindow` reads 30 November (and 1 November as the last on-time month) for semester 2 and the academic year. The
replays' month-end wording ("3 more by 2026-11-30", "The 2026 academic year ended on 2026-11-30") follows it.

## What to build

- `AcademicPeriod`: semester 2 is July–December, the academic year January–December; the College-calendar end of
  semester 2 and of the year is 31 December. Remove the December fold-in and its notice wherever they are read.
- `QuotaWindow`: the window ends and the last-month rules (`LatestOnTimeStart`, the "last month" exemptions) move to
  December. Check D42's rules still read as the College answered (a January start is held to semester 1).
- Every reader of the nominal end: progress pages, Home cards, the PDFs, emails and nudges, the committee views.
- Progress needs no re-bucketing (D41: rows are per semester by encounter date), but run the bootstrapper/rebuild and say so.
- Docs: D13/D40 in EPA-PROGRAMME (already marked revised), DESIGN.md's period wording, the runbook Expects that quote
  30 November or the December notice (grep the scenario for `11-30` and "December"), then the three design tools.

## Verification

- [ ] An encounter on 15 December lands in semester 2, whose end reads 31 December, with no December notice — Domain test
- [ ] Quota windows and on-time-start rules read December — tests
- [ ] No page or document says the year ends on 30 November — grep of src and a bUnit check
- [ ] Runbook Expects updated; design tools 0 problems; suites green; Integration once on master

## Related

D13, D40, D41, D42 (EPA-PROGRAMME § 3); `AcademicPeriod.cs`, `QuotaWindow.cs`; T430.
