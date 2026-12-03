---
id: T275
title: Dev and the integration tests run on PostgreSQL 16 while production runs 18
status: done
priority: P3
owner: agent
depends_on: []
created: 2026-09-25
blocked_on: The operator: move the dev PostgreSQL from 16 to 18 and repoint Wombat.Web's user secret; the suite already passes on 18 (2026-12-01).
started: 2026-12-03
completed: 2026-12-03
---

# T275 — Dev and the integration tests run on PostgreSQL 16 while production runs 18

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low to Medium. A behaviour difference between majors (as T243 suspected for RESTRICT SQLSTATEs) would be
invisible to the whole suite.
**Surfaced:** 2026-09-25, the T243 review. Dev's server reads 16.10. A PostgreSQL 18 service exists on port 5433, but
the `wombat` user cannot log in there.

## What to build

Move dev to the 18 cluster: `pg_dump` from 16, restore into 18 (a 16 dump restores into 18), repoint the user-secret,
and retire the 16 service. Or run `ForeignKeySqlStatePostgresTests`, and ideally the whole Integration suite, against 18
whenever it is available. Read production's version with `deploy/verify/drift-check.sh` and record it in HANDOVER.md.
Fold the five handlers' own `UniqueViolation = "23505"` constants into `PostgresErrors`.

## Verification

- [x] `SELECT version()` on dev reads 18.x, and the Integration suite passes there — PostgreSQL 18.3 on port 5433; 604/604

## Related

T243, T241, T227.

- **2026-12-01, queue drain (`b8785b63`).** The whole Integration suite passed on postgres:18 (18.7) through WOMBAT_TEST_CONNECTION, 561/561; nothing failed only on 18. PostgresErrors now holds the unique- and exclusion-violation codes too. Left: moving dev itself from 16 to 18 and repointing the user secret, the operator's machine.

- **2026-12-03, done (operator: "then T275"; dev database only; 16 left running).** The operator reset the 18 cluster's
  `postgres` password (pg_hba trust for one restart, then back to scram-sha-256, checked) and created `wombat` (LOGIN,
  CREATEDB) with dev's password. `wombat_t002_verify` dumped with pg_dump 18 (`recovery/pre-t275-wombat_t002_verify.dump`)
  and restored into 18: migrations 71, activities 53, users 11 on both. The user secret's port moved 5432 → 5433 (no
  other part changed). Integration 604/604 on 18 (118,792 commits on the new database confirm the run used it).
  **Not done:** production's version, the SSH read was refused here; the operator runs `deploy/verify/drift-check.sh`.
  The old copy on 16 is left; drop it when you like.
