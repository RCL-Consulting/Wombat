---
id: T406
title: The PDFs are not tagged PDF/UA-1
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-12-01
promoted: 2026-12-02
blocked_on: QuestPDF 2026.2.4 corrupts tagged PDFs under GC; needs a QuestPDF upgrade checked first (branch q19 holds the work)
started: 2026-12-02
completed: 2026-12-02
---

# <id> — <one line that states the defect or the goal, not the solution>

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** _High / Medium / Low, and why — this is what `priority` above is derived from._
**Surfaced:** _When and how it was found. "While fixing T100" is worth more than a date alone._

## Symptom

_What is observably wrong, or what is missing. Written so someone who has never seen the code
can tell whether it is still true._

## Root cause

_Why it happens. If this is not yet known, say so rather than guessing._

## What to build

_The intended shape of the work. Enough that someone else could start it._

## Verification

_This repo's completion signal. Each item names how it will be checked — a command, a test,
an observation. "Code exists" is not a completion signal._

- [ ] _criterion_ — checked by _command or observation_

## Related

_Task ids, decisions (`D<n>` for product, `W-<n>` for process), files, commits._

## Notes

_Observed facts, inferences, and unknowns. Label them when the difference matters._

- **2026-12-02, adopted on recommendation (the operator may overrule): claim PDF/UA-1, checked by veraPDF over the PDF baseline.**

- **2026-12-02, built on branch q19 (`9ec5d218`), not merged (the operator: hold it back).** QuestPDF 2026.2.4's tagged writer corrupts output when a GC runs mid-render (22/41 bad under forced collection); the branch's workaround (a process-wide 256 MB no-GC region with retries) is not acceptable in the web server. Waits on a QuestPDF upgrade that is checked to tag without corruption; veraPDF never run.

- **2026-12-02, done with T415 (`b074155b`).** veraPDF 1.30.4 --flavour ua1: all 11 documents (portfolio empty, Molefe, a 600-move trail; summary empty, Molefe; six certificate states) pass 106 rules, 0 failed checks (untagged before: 4-7 rules failed). Not verified: the human-judged checks (alt text and reading order make sense), recorded in DESIGN.md. PDF baseline hashes stale until the next re-capture.
