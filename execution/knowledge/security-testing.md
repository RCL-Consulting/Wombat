# Security testing with ARTEX

How Wombat is tested with ARTEX, a self-hosted, LLM-driven penetration-testing platform (AGPL-3.0, cloned at
`C:\dev\third_party\ARTEX`, upstream `github.com/BaaRai/ARTEX`). ARTEX's planner splits a goal into intents, its
workers run real tools in Docker containers, and a recording proxy keeps the HTTP request and response behind each
finding. Written 2026-12-19; nothing has been run yet.

**Wombat is a public repository.** A finding written into this repo (a task file, a commit message, a test name, a
log) publishes the exploit before the fix. Findings go to a GitHub private security advisory, never here, until the
fix is released. See [Findings](#findings).

## What it is for

Authorization is where Wombat has the most surface and where unit tests catch the least: ten roles, scoping by
College, institution, speciality and sub-speciality (T056), workflow transitions and field writes decided by the
actor grammar (`ActorRuleMatcher`), anonymous MSF respondents, the portfolio verification page, SSO linking (T149,
T155). The goals given to ARTEX are drawn from that list:

- one institution's admin reading or changing another institution's data, by id (the 404-not-403 rule included);
- a registrar reading another registrar's portfolio, activities or progress;
- an actor making a workflow transition or writing a field the actor grammar does not grant;
- an MSF respondent's anonymity broken, or a campaign answered twice or after it closes;
- the portfolio verification page disclosing more than the verification needs;
- sign-in throttling (`SignInThrottle`, T156), invitation tokens and password reset;
- `Wombat.Api`'s webhook and integration endpoints.

Most of Wombat.Web's interaction runs over the Blazor Server SignalR circuit, not over plain HTTP requests, and
ARTEX's HTTP tools see that traffic as frames on one WebSocket. Expect its results to come mainly from
`Wombat.Api`, the Web host's minimal-API endpoints, the account pages and the verification page. Coverage of the
circuit is a finding to record, not an assumption.

## The target

Never the production server. A local scenario instance only, restored fresh before every run, because ARTEX creates,
changes and deletes data.

1. Restore a scenario snapshot to a new database with `tools/scenario-replay.ps1`
   (`restore <name> wombat_scenario_sec`). Use the newest full replay's snapshots (`recovery/scenario-r1203-*`, or a
   later full replay's): after Act 3 activities, an MSF campaign and every role are populated; after Act 4, committee
   decisions and appeals as well.
2. `start wombat_scenario_sec <port>` with `env=Staging`, so the app runs outside Development as production does.
3. Mail goes to the log sender (no `smtp=keep`), so no mail leaves the machine.
4. Give ARTEX the scenario cast's accounts, one per role, from `pwd_DO_NOT_COMMIT.txt`. Two accounts per scoped role
   in different scopes (two institutions, two registrars) are what an IDOR test needs; Act 1 and Act 2 create them.

**Reaching the target from ARTEX.** ARTEX's per-task egress proxy refuses loopback and every Docker bridge gateway
whatever the scope, so `localhost` and `host.docker.internal` are out of reach. The host's LAN address stays
reachable when the task's scope covers it. `scenario-replay.ps1 start` binds `http://localhost:<port>` only, so
forward the LAN address to it (`netsh interface portproxy add v4tov4 listenaddress=<lan-ip> listenport=<port>
connectaddress=127.0.0.1 connectport=<port>`, removed after the run), put that one address (`/32`) and port in the
task's scope allow-list, and add a Windows Firewall rule that admits the port from this machine only. Check this on
the first run; ARTEX's documentation describes Linux Docker Engine more fully than Docker Desktop. The app's own
links still name `localhost` (`Wombat:BaseUrl`); ARTEX is told the LAN address.

## Running ARTEX

- **Pinned.** Run the commit this document was checked against (`5265fc16`) or a later one read before use. Upstream
  moves fast (1,700+ pull requests).
- **Docker Desktop.** Start with the overlay: `docker compose -f docker-compose.yml -f docker-compose.desktop.yml
  up -d`, after building `artex`, `artex-runner`, `artex-worker` and `artex-egress-proxy` (ARTEX `README.md`, Quick
  start). The runner reaches the Docker socket, which is root on the Docker host: nothing of value is mounted into
  ARTEX, and `pwd_DO_NOT_COMMIT.txt` is never uploaded whole, only the scenario accounts' lines.
- **LLM.** A separate API key with a spending cap, used for ARTEX only. Token and turn budgets set on every task.
  The traffic ARTEX captures goes to that provider; scenario data only is acceptable for that reason.
- **Scope.** An allow-list on every task (the LAN address above, nothing else). Without one, ARTEX accepts any host
  its scanner reports as in scope (ARTEX `SECURITY.md`, Trusted Inputs and Scope Enforcement).
- **Telemetry.** Leave `OTEL_EXPORTER_OTLP_ENDPOINT` unset; ARTEX exports nothing without it.

## Findings

1. Check each finding against its captured request and response, and reproduce it by hand. LLM pentesters report
   false positives; an unreproduced finding is not filed.
2. File a confirmed finding as a **draft repository security advisory** on `RCL-Consulting/Wombat` (Security →
   Advisories → New draft advisory; maintainers need no further setting). Fix it in the advisory's temporary private
   fork.
3. The fix carries a regression test: for an authorization finding, an integration test that calls the endpoint or
   handler as each role and scope and asserts who is refused. The test and the fix merge together, and the advisory
   is published at that point.
4. Only after publication may a task file, `STATE.md` or a commit message describe the finding.
5. ARTEX's own evidence store holds the captured traffic, which includes the scenario passwords. Delete the task in
   ARTEX after the advisory is closed.

## Cheaper checks, run first and alongside

- `dotnet list package --vulnerable --include-transitive` on `Wombat.sln`.
- An OWASP ZAP baseline scan of the same scenario instance (no LLM, no data leaves the machine).
- The role-by-endpoint authorization tests above, written ahead of any finding, from `coverage.md`'s role-by-job
  index. They catch the same class of defect as ARTEX, deterministically, and stay in the suite.
