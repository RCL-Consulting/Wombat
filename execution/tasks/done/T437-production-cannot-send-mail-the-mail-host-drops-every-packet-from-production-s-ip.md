---
id: T437
title: Production cannot send mail: the mail host drops every packet from production's IP
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-12-04
promoted: 2026-12-07
started: 2026-12-07
completed: 2026-12-07
---

# T437 — Production cannot send mail: the mail host drops every packet from production's IP

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** High for using production at all: no invitation, password reset, MSF link or nudge reaches anyone.
**Surfaced:** 2026-12-04, deploying T157: the operator's password reset never arrived.

## Symptom

`EmailWorker` drops every mail after three attempts. First `535: Incorrect authentication data` (the stale
`Email__SmtpPassword` in `wombat.env`, since corrected by the operator), then `System.TimeoutException` on connect.

## Root cause

Observed 2026-12-04: `mail.rcl.co.za` (169.239.217.62, `rs62.cphost.co.za`, Exim on a shared cPanel host at cphost)
answers nothing from 172.236.8.144: ping, 80, 465, 587 and 25 all time out. Production reaches other SMTP hosts on 465,
and the dev machine reaches rs62 on 465 and 587, so the block is on rs62's side. The ClinicAssist Linode (172.239.127.48, same provider) reaches rs62 on 465, 587 and
80, so neither Linode nor Wombat's lack of a Linode Cloud Firewall is the cause. Inferred: a server-level firewall
(LFD/cPHulk) banned the IP after the failed SMTP logins; it does not show in the customer's Imunify360 list.

## What to build

An operator step: the host unblocks and allow-lists 172.236.8.144 (ticket raised 2026-12-04). Worth considering after:
a mail check that does not need a person to request a reset (Home's Mail line reads the worker's outcomes, T400).

## Verification

- [x] From production, `mail.rcl.co.za` answers on 465 — checked by a `/dev/tcp` connect on the box. 2026-12-07: the
  host (coolideas, upstream) removed the `csf.deny` entry (`lfd: (smtpauth) Failed SMTP AUTH login ... 5 in the last
  3600 secs`, confirming the inferred cause); 465 and 587 connect, and TLS on 465 returns rs62's Exim banner.
- [x] A password reset to the admin arrives, and the journal shows the mail sent, not dropped. 2026-12-07: the operator
  received it, reset and signed in; journal `EmailWorker ... Email 0206f6e5742d (tags: password-reset) sent on attempt 1`.

## Related

T157 (the deploy that found it), T400 (Home's Mail line), `deploy/README.md` § 4 (`Email__*`).
