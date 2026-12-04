---
id: T440
title: An activity noun that starts with a capital vowel takes 'a', not 'an' ('a ACAT credits nothing')
status: done
priority: P3
owner: agent
depends_on: []
created: 2026-12-04
promoted: 2026-12-04
started: 2026-12-04
completed: 2026-12-04
---

# T440 — An activity noun that starts with a capital vowel takes "a", not "an" ("a ACAT credits nothing")

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low: wording only; of the shipped names only ACAT is affected, and its type credits, so the sentence is
probably never drawn. An institution's own "OSCE" or "MSF" type would read "a OSCE".
**Surfaced:** 2026-12-04, the Sonnet review of T434 (pre-existing, not introduced by it).

## Symptom

`ActivityPageModel.Article` (`src/Wombat.Web/Components/Shared/Activities/ActivityPageModel.cs`, near `NounOf`) tests
`"aeiou".Contains(noun[0])`, case-sensitively, so a kept acronym gets "a": "a ACAT", "a OSCE", "a MSF".

## What to build

Read an all-capitals word by its letter names (A, E, F, H, I, L, M, N, O, R, S, X take "an"); otherwise test the
lowered first letter. A theory in `ActivityPageSeedShapesTests` over ACAT, OSCE, MSF, DOPS, KGK, x-ray review.

## Verification

- [x] "an ACAT", "an MSF", "an OSCE", "a DOPS", "a KGK" — the Web test theory. `ActivityPageSeedShapesTests.Article_ReadsAnInitialismByItsLetterName`
  (9 cases, also "an x-ray review", "an audit", "a Mini-CEX"); Web 5662, Application 5236, Architecture 60 green.

## Related

T434 (the noun's lowering), `ActivityPageModel.NounOf`.

## Outcome

One rule, `Wombat.Application.Common.IndefiniteArticle`, now serves the activity page and the emails
(`ActivityMovedEmail.Article` delegates to it). It also reads a lone letter before a hyphen by its name ("an x-ray review"),
which the email rule had missed; two cases added to `ActivityMovedEmailTests`.
