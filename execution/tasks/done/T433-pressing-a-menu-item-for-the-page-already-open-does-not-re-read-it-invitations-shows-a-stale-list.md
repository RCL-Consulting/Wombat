---
id: T433
title: Pressing a menu item for the page already open does not re-read it (Invitations shows a stale list)
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-12-03
promoted: 2026-12-04
started: 2026-12-04
completed: 2026-12-04
---

# T433 — Pressing a menu item for the page already open does not re-read it (Invitations shows a stale list)

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Low. A list goes stale until reloaded.
**Surfaced:** Full replay act 2, step 2.12 (2026-12-03), confirmed twice.

## Symptom

On Invitations, pressing Invitations in the menu while the page is open does not re-read the list: it kept "Sent" after
the invitation's `SentOn` was cleared, and "1 active" after the invitee registered. A reload, or going to Users and back,
showed the change.

## What to build

Navigating to the page already open re-reads it (Blazor's same-URL navigation does not re-initialise the component; the
menu link, or the page, must ask for a fresh read). Check every list page reached from the menu, not only Invitations.

## Verification

- [x] Pressing the open page's own menu item shows changes made since it loaded — bUnit, for Invitations and one other list

## Related

`design/replays/2026-12-03-full/brief.md`.

## Done (2026-12-04)

**Root cause.** A link to the address already open (its own menu item) is a navigation blazor.web.js still reports
(`pushState` + `LocationChanged`), and the router answers it by handing the page it already has the same parameters:
the component is kept, `OnInitialized` does not run again, and every list that reads there (Invitations, Institutions,
and most of the menu's lists) kept what it read when it opened.

**Fix, once, in the shell.** `MainLayout` keys `<main>`'s `<article>` by a count of navigations whose absolute address
equals the one already shown (no `#`). Such a navigation draws the page afresh, so it reads again; any page, no
per-page code. A change of query (a filter, a tab) is left to the page, as before. Pages that read in
`OnParametersSetAsync` (Users, Programme trainees) read twice on such a press (the router's parameter set, then the
new instance): accepted. DESIGN.md § the shell carries the rule.

**Evidence.** `tests/Wombat.Web.Tests/Navigation/SameAddressNavigationTests.cs`: Invitations and Institutions, pressed
again, show the rows changed since they opened (2 reads); a navigation to another address (a query) does not redraw
(1 read). Both re-read tests fail with the layout change stashed. Web suite 5627/5627.
