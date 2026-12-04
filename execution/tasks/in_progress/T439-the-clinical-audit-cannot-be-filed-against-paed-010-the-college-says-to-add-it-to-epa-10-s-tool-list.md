---
id: T439
title: The clinical audit cannot be filed against PAED-010; the College says to add it to EPA 10's tool list
status: in_progress
priority: P2
owner: agent
depends_on: []
created: 2026-12-04
promoted: 2026-12-04
started: 2026-12-04
---

# T439 — The clinical audit cannot be filed against PAED-010; the College says to add it to EPA 10's tool list

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low to medium: EPA 10's descriptor 10.5 says "Conduct a clinical audit", and an audit filed for it is
refused.
**Surfaced:** 2026-12-04, the College's answer to the follow-up's question 4 (EPA-PROGRAMME § 3F): "Add audit form".

## Symptom

`ToolPermissionGate` refuses a `clinical_audit_cpsa` activity whose evidence EPA is PAED-010, because Annexure A's list
for EPA 10 does not name the clinical audit (D45, T154).

## Root cause

The catalogue follows Annexure A as printed; the College has now amended it for EPA 10.

## What to build

- Add the clinical audit's tool key to PAED-010's list in `src/Wombat.Infrastructure/Persistence/Seeds/paediatric-epa-v11.1.json`.
- A migration that adds it to the stored item's `PermittedToolsJson` on existing databases (seeded values reach an
  existing database only by migration: CLAUDE.md § "Editing a seed folder").
- D45's row and the runbook step(s) that show the refusal, rewritten to show the audit accepted.

## Verification

- [ ] An audit with PAED-010 as its EPA is accepted at create — an Application test, and on the scenario corpus.
- [ ] The migration adds the key once and is idempotent on a database that has it — an Integration test.
- [ ] The EPA picker on the audit form offers PAED-010 — a bUnit or browser check.

## Related

D45, T154, T122 (the allow-list), EPA-PROGRAMME § 3F.
