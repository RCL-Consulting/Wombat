# PortfolioSections

The portfolio's six sections (`src/Wombat.Infrastructure/Reporting/`: `EntrustmentSummaryComponent.cs`,
`CommitteeSectionComponent.cs`, `EpaProgressSectionComponent.cs` with `PortfolioEpaProgress.cs`,
`ActivitiesSectionComponent.cs` with `PortfolioFieldReferences.cs`, `MsfSectionComponent.cs`,
`AuditAppendixComponent.cs`; each section's data its own record under `Reporting/Sections/`, read by its own partial
`PortfolioPdfService.‹Stars|Committee|Progress|Activities|Msf|Audit›.cs`; the levels `Document/PortfolioLevels.cs`;
the STAR words `Wombat.Application/Features/EntrustmentDecisions/StarWording.cs`): **what the portfolio and the
data-export summary print after the title page, in one order, every section printed whatever it holds.** Flow 20 (T405,
2026-12-01, `9eb68678`; boards R3-P02 to P11, U02 to U04, D02 to D05, X01 to X07; lanes A and B, the render sweep) redrew
them. Until then the sections were in another order, a section with nothing in it was left out, a table row could split
across a page, and an h2 could end a page alone.

Each section exposes `Number`, `Name` (the contents' anchor), `Heading`, `ContentsTitle`, `ContentsCount(data, frame)`
and `Compose`, and opens with `PdfParts.SectionHeading` (PdfFrame): "n · Heading" and its lead, "‹Heading› (continued)"
on each later page, never alone at a page's foot. Sections are 24 pt apart.

## 1 · Statements of Awarded Responsibility

- Lead: "Statements of Awarded Responsibility (STARs) are the committee’s decisions about what the registrar is entrusted
  with. Each has its own certificate."
- **"In force on 2026-12-01 (15)"** (H3), a table of STAR (#n), EPA (bold code), Title, Level, Issued, Expires ("No
  expiry" or the date), Decided at ("review #7"); its level key under it. With none in force, the heading with "(0)" and
  no table.
- **"No longer in force (1)"**, its lead "STARs that were superseded, revoked or passed their expiry stay on the record.
  None of them authorises anything.", a table of STAR, EPA, Level, Status, Since, What happened ("Superseded by STAR #18,
  issued 2026-12-01, at level 5. Issued 2026-12-01 at review #1; it would have expired on 2026-12-21."; a revoked one
  StarWording's line; "Superseded." with Since "—" when the successor is not held); its own level key.
- None issued: "No Statement of Awarded Responsibility has been issued to ‹name›." Each row kept whole (`KeptRow`).

## 2 · Committee decisions

- Lead: "Each ratified review of this record, newest first, with its status on ‹day› and any appeal against it." Newest
  first by scheduled day, then ratification moment, then id.
- One card a review (`Card`): "‹review type› · review #7" (H3), then Status, Decision ("Graduate (programme complete)"),
  Rationale, Conditions (when set), Panel, Review period, Scheduled, Self-assessment (T170; only where the review's snapshot
  froze one: the one it read, "Self-Assessment and Learning Plan (Paediatrics) #41 · Signed off · dated 2026-06-30 ·
  Mentor: David Naidoo", the sign-off named by the form's own label, else "Signed off by"; so a record without one prints
  as before), Present ("Thandi Zulu (chair), …, John van Rensburg
  (external)"), Ratified ("2026-12-01 at 12:11 SAST by Thandi Zulu (chair)"; "(chair)" only when the ratifier sat as
  chair), STARs issued ("13: STAR #6, #7, …" or "None"). Under appeal, the card's parts: "The committee’s decision",
  "The appeal" ("Lodged ‹moment› by ‹name›.", "Reason:"; while open "The appeal body has not decided it on ‹day›."), "The
  appeal body’s decision" (remitted: the moment, the resolver and `CommitteeDecisionWording.Replaces`; dismissed:
  "Dismissed: the decision stands.", no moment or resolver), and a Standing decision line.
- None: "No committee review of this record has been ratified."

## 3 · Progress per EPA

- The introduction says how to read it, by programme state: "The trainee completed the programme on 1 December 2026.
  Targets as on 1 December 2026 (training year 4). A period the programme ended in before that period’s last month has
  no target. No period that began after the programme ended is listed: it is outside the programme. Each period’s count
  is every encounter credited in that whole semester or academic year, newest period first, back to the one containing
  15 January 2023, so it can include encounters this export does not list. A period that has not ended by ‹day› shows its
  count so far. Rated observations are those the trainee’s entrustment trajectory draws within this export’s dates:
  finished, and rated by a named assessor." (running: "Targets as on the trainee’s progress page on ‹day›…"; withdrawn
  and inactive forms; no programme: "The trainee has no training programme, so no targets apply.").
- A two-column table, EPA (128 pt: the code SemiBold, "(no longer in use)" after a paused EPA's code, the title muted)
  and Targets and evidence, its lines each "**Label:** text": "Target: 3 per semester (6 a year), minimum 5 in training
  year 4"; each period newest first, "Semester 2, 2026: 3 of 3 so far, met; 2 at the minimum level when observed",
  "Semester 1, 2026: 0 of 3, 3 short", "2026 academic year: 0 of 1 so far"; an ended programme's last period "‹n› of ‹m›
  so far"; "Rated observations: 3 from 3 assessors; latest 4, encounter 2026-11-20" or "none in this export". With no
  target: "none: this EPA has been deactivated, so it is no longer a target" and the other reasons. Each row kept whole;
  one level key for the minimums and latest ratings printed (a rating off the item's ladder is not keyed).

## 4 · Activities

- Lead: "Every activity with an encounter from 2023-01-15 to 2026-12-01, by instrument, each in its state on
  2026-12-01." ("Every activity on record, …" in the summary.)
- By instrument, "Case-Based Discussion (Paediatrics) · 2" (H3), the instrument's heading and its first card moved
  together; one card an activity, "#16 · Completed · encounter 2026-11-24", then its form's own sections in the pinned
  schema's order ("Request", "Entrustment", "Feedback"), each field "**Label:** value", an EPA field "PAED-012 · ‹title›",
  a person by name ("Unknown person" for one not held). A Multi-Source Feedback activity is one line, "#22 · Recorded ·
  encounter 2026-11-29 · evidence for PAED-010 · the campaign’s report is in section 5, page 9". The section's level key
  last.
- One group an activity type, never a name (T423): a type's activities on different versions are one group; two types
  sharing a name are two, each heading saying whose it is in the type list's Set by words, "Mini-CEX, set by CPSA · 2",
  "Mini-CEX, set by Kgosi Kgari Teaching Hospital · 1" (then the discipline, "…, set by CPSA for Paediatrics /
  Neonatology", where the owner alone does not tell them apart; then "(1 of 2)"). A name no other group shares prints
  plain.
- None: "No activity has an encounter in this period." ("No activity is on record." with no period).

## 5 · Multi-Source Feedback

- Lead, only when a report is released: "This section holds aggregate reports only. No respondent is named; comments are
  listed without attribution." Its heading is "Learner Feedback", or "Multi-Source and Learner Feedback", when those are
  the reports it holds.
- One block a released campaign: "Default MSF · campaign #1" (H3), the facts Window, Closed and Released (SAST, "by
  Pieter Smit"), Responses, Evidence for ("PAED-010, PAED-012", "(not recorded)" after one not recorded), Teaching
  contexts for learner feedback; "Coordinator narrative"; then each respondent group in the aggregation's order,
  "Consultant · 3 responses", each question's prompt with "Average 4.0 of 5 (3 ratings)", and its comments as "— ‹text›",
  never attributed. Where groups fall under the threshold, one line says so without naming them: "Respondent
  groups with fewer than ‹n› responses are not shown, to protect the respondents’ anonymity." Its rules are 0.5 pt `InputBorder`.
- None: "No Multi-Source Feedback report has been released about ‹name›." with no lead.

## 6 · Audit trail

- Lead: "Every move on the activities in this file, in the order made, and who made it."; a table of Activity, # (right,
  27 pt), From (54 pt; "—" for a create), To, Action, By, When ("2026-11-29 07:17 SAST", one unbreakable unit), each row
  kept whole, the last row holding the last four rows and the end box so the box never stands alone.
- **The end box** (`Box`, 18 pt under the trail): "End of the portfolio" ("End of the data-export summary"), "This is the
  portfolio of Lerato Molefe, issued by Kgosi Kgari Teaching Hospital: the activities with encounters from 2023-01-15 to
  2026-12-01, and the whole record of STARs, committee decisions and Multi-Source Feedback. This file has 11 pages.",
  "Every copy of this file checks the same way at ‹base URL›/portfolio/verify.", "A later export may be a different
  file, and checks on its own."
- No move: "No activity is in this file, so no move is listed."

## The preview

Pages 2, 3, 6, 9, 10 and 11 of Lerato Molefe's completed portfolio as the replay produced it (`design/baseline/pdf/`,
git-ignored; 110 dpi, 256 colours): every section, a continued heading, a card, a key, the end box. Data the replay
left as it was shows as it is: a stored MSF prompt's straight apostrophe, a rationale's own words. The footer shows the
replay's local base URL.

## Contrast

As PdfFrame's: body `Text` 12.63:1, leads and keys `Muted` 5.09:1, the header row `Text` on `HeaderBand` 11.36:1.

## Known gaps

- Section 3's 128 pt EPA column breaks "end-of-life" after its hyphen (the text engine's rule, not the words).
- A table row or card taller than what is left of a page moves whole, which can leave white space at a foot (du Plessis
  page 5, the summary's section 3 starting on page 3; `sweep.md` § 5): by design, not forced.
- Two activity types sharing a name group together (build review CR-3, pre-existing).
