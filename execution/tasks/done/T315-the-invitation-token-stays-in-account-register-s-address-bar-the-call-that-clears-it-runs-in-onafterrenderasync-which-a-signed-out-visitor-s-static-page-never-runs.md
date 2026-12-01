---
id: T315
title: The invitation token stays in /account/register's address bar: the call that clears it runs in OnAfterRenderAsync, which a signed-out visitor's static page never runs
status: done
priority: P2
owner: agent
depends_on: []
created: 2026-09-26
started: 2026-12-01
completed: 2026-12-01
---

# T315 — The invitation token stays in /account/register's address bar: the call that clears it runs in OnAfterRenderAsync, which a signed-out visitor's static page never runs

> **Compatibility is not a constraint** ([W-007]; CLAUDE.md § "Nothing is live"). There are no real users and no real
> data anywhere: dev and production hold scenario rows only. Do not design around existing rows, stored versions, pinned
> activities or old behaviour. Prefer the correct end state: re-author seeds, write destructive migrations, empty and
> re-seed a database. The scenario corpus is still the test corpus, so show the change working end to end.

**Severity:** Medium. The token is a bearer credential for 14 days (Invitation.LinkLifetimeDays). Until the invitee registers, anyone who reopens the link from the address bar or the history of a shared ward computer can choose the password for that address and role. The product meant to clear it, and the clearing code is dead.
**Surfaced:** 2026-09-26, the T295 replay of the rewritten scenario runbook (findings F-2.8a).

## Symptom

Open an invitation link (runbook Step 2.8, and every register link at 2.9, 2.10, 2.17 and 2.18). The page reads "Registering <address> as <role>." The address bar still shows /account/register?token=<token> after the page has loaded, and keeps it until Register is pressed (F-2.8a; design/baseline/act-2/2.8-1-smit-register-form.png). Step 2.8's Expect says "The token is cleared from the address bar once the page loads." A refusal (Step 2.9) reloads the page as /account/register?token=<token>&error=PasswordTooShort, so the token is back in the bar and in another history entry.

## Root cause

Register.razor:139-148 clears the token with JS.InvokeVoidAsync("wombat.clearInvitationTokenFromUrl") in OnAfterRenderAsync. Since T181, App.razor:84-88 (PageRenderMode) gives a visitor who has not signed in no render mode. Every page such a visitor reaches is static server-side HTML with no circuit, so OnAfterRenderAsync never runs and JS interop has nothing to call. DESIGN.md § Account / auth page states the rule (lines 1887-1891) and already lists this call as dead signed out (lines 1919-1921). No task picked it up. RegisterPageTests.cs:39 runs bUnit's JSInterop in Loose mode, so the call passes silently in tests. RegisterOutcome.Url (RegisterOutcome.cs:89-104) also prepends token= to every refusal's redirect.

## What to build

- Clear the token by the means a static page has: `wombat.js`, which App.razor loads on every page. Mark the register form (for example `data-clear-invitation-token`). At load, wombat.js calls the existing `wombat.clearInvitationTokenFromUrl` when the marker is present, the same pattern `data-submit-once` uses. The hidden Token field (Register.razor:74) keeps the token for the post. The `?error=` codes stay in the address.
- A refused registration reloads the page with a full load, so the same script clears the token again. Nothing extra is needed for Step 2.9.
- Remove the OnAfterRenderAsync, the `_urlCleaned` field and the `IJSRuntime` inject from Register.razor. Remove the register half of DESIGN's "Two predate the rule and are dead signed out" sentence.
- A stronger variant, acceptable if the reviewer prefers it: the GET with `?token=` puts the token in a short-lived cookie (HttpOnly, SameSite=Strict, Secure, path /account/register, protected with Data Protection) and redirects to /account/register. The page and its refusals then never carry the token. With either approach, a visit the browser has already written to its global history cannot be removed from the page; the invitation's single use and 14-day life are the bound on that.
- Not in scope: `PasswordToggleButton`, which the same DESIGN sentence names as dead on the sign-in, register and link pages.

## Verification

- [x] bUnit (RegisterPageTests): built as the stronger variant, so no marker: the page reads the invitation from the
  register cookie and has no `IJSRuntime` or `OnAfterRenderAsync` (`Register.razor`, read 2026-12-01).
  RegisterPageTests + RegisterCookieTests 54/54 (2026-12-01).
- [x] Integration (AccountRefusalFlowTests' register tests) still pass. 25/25 (2026-12-01): the start path answers 303
  to `/account/register` with the `wombat_register` cookie (`:210-212`); a refusal comes back with no query (`:235`).
- [x] Browser check, runbook Step 2.8: the T403 replay (2026-11-29): "answered 303 to /account/register (200); the
  address bar read /account/register with no query and the page source held no token"; Gap: none.
- [x] Browser check, runbook Step 2.9: the T403 replay: "The address read /account/register throughout" (the refusal
  travels in the cookie, T341, so not `?error=`); the third registered Patel; Gap: none.
- [x] DESIGN.md no longer lists the register page's clearing as dead (corrected 2026-12-01; it still did), and the
  replays of Step 2.8 since T373 record no F-2.8a gap.

## Related

T181 (static pages for signed-out visitors), T285 (refusals as codes), T265; DESIGN.md § Account / auth page; runbook Steps 2.8, 2.9, 2.10, 2.17, 2.18; F-2.8a.

## Notes

- **2026-12-01.** Started as the next ready P2, and found done: T373 (flow 11, `69a17c70`) built the stronger variant
  above (the start path, a 30-minute register cookie, a 303; `Register.razor`'s header names T315), and removed the
  script. Left stale: DESIGN.md's "One predated the rule and is still dead signed out" sentence, corrected here. Closed
  with the evidence above; no code change.
