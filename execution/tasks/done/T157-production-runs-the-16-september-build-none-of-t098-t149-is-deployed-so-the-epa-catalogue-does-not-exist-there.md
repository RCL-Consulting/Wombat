---
id: T157
title: Production runs the 16 September build: none of T098–T149 is deployed, so the EPA catalogue does not exist there
status: done
priority: P1
owner: agent
depends_on: []
created: 2026-09-24
started: 2026-12-04
completed: 2026-12-04
---

# T157 — Production runs the 16 September build: none of T098–T149 is deployed, so the EPA catalogue does not exist there


> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** High for the product's usefulness, none for data (production holds no real users or records). Every
piece of the CPSA v11.1 programme exists only on dev.
**Surfaced:** 2026-09-24, closing T099: a read-only query of the production database.

## Symptom (observed 2026-09-24, read-only)

```
colleges: 1=DEMO-C            specialities: 1=General Medicine        cpsa types: none
users: 1 (the admin)          users scoped per speciality: none        activities: 0
curricula: 1=IM Core Curriculum v2026.1                                 last migration: 20260619065511_T096_AuditDeleteForArchival
```

Production last received a build with T097 (2026-09-16, no migration of its own). Everything from T098 on — the
national catalogue, T101 scope stamps, T119, T122, T126, T130, T102, T105, T120, T149 — has never reached it.

## What to do

An operator step, not code:

1. `pg_dump` the production database (the HANDOFF's standing instruction; rollback = restore). Production holds only
   the admin and the demo seed, so the dump is small and the risk is low, but the migrations are many.
2. Deploy master with `deploy/deploy.ps1`. Startup applies every migration since T096, and the seeders create the
   national catalogue (College, Paediatrics speciality and sub-speciality, 15 EPAs, the v11.1 curriculum, scales,
   the instrument vocabulary) and all 23 activity types (19 when this was written; since then `msf_cpsa`,
   `self_assessment_cpsa` and others). Before it, install the repo's `Caddyfile.wombat` (`caddy validate`, then reload)
   and `wombat.service` where the drift check shows them differing.
3. Verify: `deploy/verify/drift-check.sh`, `deploy/verify/smoke-test.sh`; the startup log's seed-refresh line and no
   warnings; the admin sees the CPSA types and the 15 PAED EPAs.
4. Onboarding on production is ordinary: invite trainees and assessors with speciality **Paediatrics** / sub-speciality
   **Paediatrics** (the invitation form offers it, checked on dev 2026-09-24), then admit each trainee to the v11.1
   curriculum. Nobody has to be re-scoped: production has no users but the admin.

## Verification

- [x] A pre-deploy `pg_dump` exists and its file is named here: `/var/backups/wombat/pre-T157-20261204-0518.dump`.
- [x] After deploy: last migration is master's newest (`20261203110000_T431_OneCommitteeDecidesEveryEpa`); the
  refresher's summary line ends "of 23 seeded types" (one per `Activities/Seeds/` folder) with 0 failed; the startup
  log has no warning or error.
- [x] Signed in as the admin on production, read on the admin pages (since D55 only a registrar opens
  `/activities/new`; the operator saw the Administrator refused there, as designed): `/admin/activity-types` lists the
  CPSA instruments (Mini-CEX, DOPS, CbD, direct observation, MSF, … all "(Paediatrics)"); `/admin/epas` lists
  PAED-001..015; the CPSA Paediatric Entrustment Scale v11.1 has six levels.

## Related

T099 (closed by this finding), T128 (off-host backup), HANDOVER.md.

## Pre-deploy check, added 2026-09-25 (the T282 review)

Confirm production has `Email__SmtpHost` set before the deploy. Without it, `LoggingEmailSender` is used, and it logs
each mail's subject (which names the trainee) and its full body. That body includes MSF, password-reset and invitation
links. `DependencyInjection.cs` falls back silently, and `Program.cs` does not refuse to start in Production. Make
startup refuse in Production without an SMTP host, or check `wombat.env` on the box
(`deploy/verify/drift-check.sh`), before the first real mail.

- **2026-12-01 (queue drain).** Deploy notes added since: T340's Caddy log filter (`deploy/Caddyfile.wombat`) was written from the docs, untested here: run `caddy validate` and check an access-log line reads `code=REDACTED`; the drift check shows DRIFT until it is deployed. T287's __Host- sign-in cookie signs everyone out once. Migrations since: T286_UniqueNormalizedEmail and q6's three.

## Deploy, 2026-12-04 (from the dev machine, operator approving each step)

- Drift check before: everything matched but the Caddyfile (T340's log filter, as expected); PostgreSQL **18.6**;
  `Email__SmtpHost` and the other `Email__*` keys set in `wombat.env`. Production was at T096, 10 types, 1 user.
- **Pre-deploy dump:** `/var/backups/wombat/pre-T157-20261204-0518.dump` (406,661 bytes, 59 table-data entries).
- **Caddy:** the repo's `Caddyfile.wombat` validated on the box (Caddy 2.6.2), installed, reloaded; the old file kept
  as `/etc/caddy/Caddyfile.pre-T157`. An access-log line reads `"uri":"/msf/respond?token=REDACTED"`.
- **`deploy.ps1`:** health OK; cron scripts synced. Last migration `20261203110000_T431_OneCommitteeDecidesEveryEpa`
  (95 applied); `ActivityTypes` 23; `Epas` 16 (PAED 15 + the demo EPA-001). Refresher: "10 republished, 13 unchanged,
  0 skipped (0 of them failed) … of 23 seeded types". Warning-level journal lines since the restart: 0.
- **Smoke test and login-cookie check could not sign in:** the post answers the generic refusal; the env's
  `Wombat__SeedAdminPassword` no longer matches the admin's password (the seeder writes it only at creation, June).
  Stopped at three failed attempts, short of the lockout. The scripts read that line, so they need it brought back in
  step with the real password (or the browser check done by hand).
- **Mail on production does not work (found during the deploy, not caused by it).** A password reset's mail failed
  `535: Incorrect authentication data` (the env's `Email__SmtpPassword` was stale); the operator corrected it, but by
  then the mail host (`mail.rcl.co.za` = rs62.cphost.co.za, 169.239.217.62, cPanel/Exim, shared hosting) drops every
  packet from 172.236.8.144 (ping, 80, 465, 587, 25), while production reaches other SMTP hosts and this machine reaches
  rs62. A server-level firewall block, likely LFD/cPHulk after the failed logins; not visible in the customer's
  Imunify360. Operator raised a ticket with the host 2026-12-04. Until it is lifted no invitation or reset mail goes out.
- **Admin password set on the box** (operator agreed): the admin's `PasswordHash` written from the env's
  `Wombat__SeedAdminPassword` (Identity v3, PBKDF2-SHA512, 100,000 iterations), security stamp renewed, failed count
  cleared. Direct DB write, so no audit row for it.
- **Smoke test:** every page 200 and signed in; `/admin/adoptions` 302 to Curricula (T392, by design); the script's
  `/account/manage` was renamed `/account/profile` (200). **Login-cookie:** issued with Secure; signed in, admin nav.
