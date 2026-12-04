---
id: T440
title: An activity noun that starts with a capital vowel takes 'a', not 'an' ('a ACAT credits nothing')
status: proposed
priority:
owner: agent
depends_on: []
created: 2026-12-04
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

- [ ] "an ACAT", "an MSF", "an OSCE", "a DOPS", "a KGK" — the Web test theory.

## Related

T434 (the noun's lowering), `ActivityPageModel.NounOf`.
