# KareerOps — Complete Build Book

> Consolidated working specification for the KareerOps tenant-first candidate SaaS.

This file is mechanically consolidated from the principal Markdown sources. ADRs, diagrams, templates, error records, and machine-readable starter contracts remain separate in their respective folders.

---

<!-- Source: README.md -->

# KareerOps Engineering Documentation Pack

KareerOps is a multi-tenant, AI-assisted career operations SaaS. It helps candidates and their authorized supporters turn opportunities into truthful application packages, governed actions, and measurable outcomes.

The current backend baseline is .NET 10 (`net10.0`) with SDK `10.0.401`. The verified local data platform is SQL Server 2025 running through Docker Compose.

The first hosted release is a SaaS with a one-member workspace. Team roles, billing, and institutional features expand on that tenant boundary after the candidate workflow proves value.

## Core product loop

**Discover → Qualify → Decide → Prepare → Act → Observe → Learn**

## Architectural signature

KareerOps is differentiated by five ideas:

1. **Truth Layer / Evidence & Provenance** — AI may rewrite verified facts but may not invent them.
2. **Action Engine** — the system prioritizes the user's next career action instead of merely listing data.
3. **Human Approval** — consequential actions are represented as reusable approval requests.
4. **Event-driven workflows** — asynchronous work is decoupled through versioned events, transactional outbox/inbox, retries, and dead-letter queues.
5. **Tenant-first foundations** — workspace ownership, quotas, auditability, secure integrations, and logical data isolation are enforced without forcing organization administration into v1.
6. **Candidate-side operations** — KareerOps complements job boards and professional networks; it does not depend on unauthorized scraping or mass application automation.

## Recommended first build target

Build one complete vertical slice before broadening the platform:

`Manual Job URL → Job Extraction → Opportunity → Match → Action Item → Application Preparation → Approval → Application Record`

This proves the domain and architecture before Gmail, GitHub, government portals, Kubernetes, or SaaS billing are added.

## Document map

- `00_Project_Control/` — current project status, phase gates, active decision index, and the error-learning record in `Errors/`.
- `00_Project_Control/VERIFICATION_2026-09-17.md` — latest local build, test, SQL, API health, and documentation verification snapshot.

- `01_Product/` — product definition, requirements, use cases, roadmap.
- `01_Product/Competitive_Positioning.md` — product category, differentiation, source policy, and initial market.
- `01_Product/SaaS_Product_Strategy.md` — tenant-first SaaS model, commercial sequence, and public-beta gates.
- `01_Product/Production_Launch_Decisions.md` — web-first launch, release gates, validation, and AWS credit plan.
- `02_Architecture/` — system architecture, domains, services, data, events, deployment.
- `03_AI/` — Truth Layer, agent design, model gateway, evaluation, prompt governance.
- `04_Contracts/` — API and event contracts plus starter OpenAPI/AsyncAPI artifacts.
- `05_Security/` — threat model, OAuth security, privacy, retention.
- `06_Engineering/` — repository, coding rules, testing, resilience, observability, local dev.
- `07_DevOps/` — CI/CD, IaC, Kubernetes, runbooks, incident response.
- `08_ProductOps/` — action/approval engine, notifications, analytics.
- `09_SaaS/` — migration, tenancy, billing, admin/support, compliance readiness.
- `10_ADR/` — architecture decision records.
- `11_Planning/` — milestones, backlog, risks, DoD, launch checklist.
- `12_Diagrams/` — Mermaid source for architecture and workflows.
- `13_Templates/` — issue, PR, ADR, postmortem templates.
- `14_Starter_Contracts/` — starter schema/API/event files usable during implementation.

## Naming standard

Use **KareerOps** everywhere. Suggested technical identifiers:

- Repository: `kareerops`
- Docker prefix: `kareerops-`
- Event namespace: `kareerops.<domain>.<event>.v1`
- Trace service names: `kareerops.<service>`
- Database schemas: `identity`, `profile`, `opportunity`, `application`, `communication`, `workflow`, `ai`, `audit`

---

<!-- Source: 00_Project_Control/PROJECT_STATUS.md -->

# Project Status

**Updated:** 2026-09-17  
**Current phase:** Phase 8 — Local first version and approved integrations  
**Status:** Version 1 implemented locally; container launch package ready

## Current objective

Complete the local Decision Studio vertical slice, then add approved integrations and connector policy with authorization, source terms, rate limits, and manual fallbacks.

## Completed in this phase

- created the Git repository and solution file;
- selected SQL Server 2025 as the canonical relational and vector database;
- defined the local SQL Server 2025 Docker environment;
- created repository-wide .NET build rules and local secret handling;
- built and tested the core API skeleton with root, health, and readiness endpoints;
- created the phase plan and decision log.
- added the tenant workspace and membership EF Core model, SQL Server migration, JWT boundary, and membership-validated current-workspace endpoint;
- added unit coverage for workspace selection and authenticated subject parsing;
- added a Docker-backed SQL Server 2025 integration test for active membership, cross-workspace denial, and revoked membership denial;
- added the Phase 1 local verification runbook.
- started Phase 2 with candidate profile, evidence, claim, claim-evidence, and claim-verification persistence;
- added the SQL Server `CandidateProfileTruthLayer` migration and truth-policy unit tests.
- added authenticated profile, evidence, and claim APIs with tenant/owner-scoped access;
- added the `TruthAuditTrail` migration for immutable evidence/claim verification and revocation audit entries;
- added `CandidateProfileVersions` migration; each profile update records an immutable numbered snapshot;
- applied all three migrations to the local SQL Server instance on 2026-09-17.
- completed Phase 2: authenticated profile/evidence/claim/audit flow passed through Docker-backed SQL Server integration tests.
- completed Phase 3: authenticated manual opportunity create, correction, list, and revoked-workspace denial passed through Docker-backed SQL Server integration tests.
- completed Phase 4: deterministic explainable fit assessment persists its scoring inputs, explanations, and version; repeated assessments generate one tenant-scoped review action.
- applied `ExplainableFitAndActions` to the local SQL Server 2025 database on 2026-09-17.
- completed Phase 5: Jake-derived, ATS-oriented LaTeX resume source artifacts are versioned with profile, claim, and evidence snapshots.
- applied `VersionedResumeArtifacts` to the local SQL Server 2025 database on 2026-09-17.
- completed Phase 6: candidate-controlled application preparation, approval, duplicate protection, manual submission record, and state history are implemented.
- applied `ApplicationWorkflowAndApprovals` to the local SQL Server 2025 database on 2026-09-17.
- completed Phase 7: tenant-scoped outbox, inbox deduplication records, notification requests, bounded retry policy, dead-letter state, and an isolated resume compilation worker boundary.
- application preparation, approval decisions, application stage changes, and resume generation now write versioned outbox events transactionally with their state changes.
- applied `AsyncWorkflowFoundation` to the local SQL Server 2025 database on 2026-09-17.
- upgraded all backend projects, test projects, container bases, and EF tooling to .NET 10 (`net10.0`, SDK `10.0.401`, Microsoft packages `10.0.12`); upgraded Testcontainers.MsSql to `4.15.0` for .NET 10 compatibility and dependency security.
- hardened the API health surface: `/health` is process liveness, while `/ready` verifies the SQL Server `KareerOpsDbContext` before the instance receives traffic.
- configured the local SQL Server Compose service with `restart: unless-stopped` so a transient container exit does not silently leave the API without its database.
- implemented the KareerOps Decision Studio at `/app`: an editorial, evidence-led workspace for opportunities, evidence, resume preparation, approvals, and applications.
- added a development-only local identity and bootstrap endpoint so Kashan Saeed can exercise the full local vertical slice without a temporary external identity provider.
- added `GET /api/v1/resumes/versions` for the studio's immutable resume-version list.
- made Docker-backed integration tests serial because SQL Server 2025 containers were unstable when multiple instances started concurrently on this host.
- split the Decision Studio into independent dark and light themes, with the approved serif and sans typography preserved and a persistent in-product theme control.
- added the Compose `app` profile, production environment template, and Version 1 deployment runbook for a repeatable API image launch.
- added GitHub Actions CI for release build, unit/integration tests, Compose validation, and API image build, plus a manual EC2 private-preview deploy workflow that runs on a self-hosted EC2 runner.
- documented the complete private AWS preview path: Ubuntu 24.04 EC2 launch, Docker, server-only environment values, the self-hosted GitHub Actions runner, deployment, verification, and cost control.
- added a deployment error log and first-response troubleshooting runbook; every actual AWS, CI, Docker, SQL, migration, readiness, and browser-access failure now requires a dated record in `Errors/` before closure.

## Verification completed here

- `dotnet build KareerOps.sln --configuration Release --no-restore` passed on 2026-09-17 with zero warnings.
- `dotnet test tests/unit/KareerOps.CoreApi.Tests/KareerOps.CoreApi.Tests.csproj --configuration Release --no-build` passed on 2026-09-17: 6 passed, 0 failed.
- after Phase 2 Truth Layer policy work, the unit suite passed on 2026-09-17: 9 passed, 0 failed.
- the Docker-backed integration suite passed on 2026-09-17: 2 passed, 0 failed.
- after Phase 4, the unit suite passed on 2026-09-17: 11 passed, 0 failed; the Docker-backed integration suite again passed: 2 passed, 0 failed.
- after Phase 5, the unit suite passed on 2026-09-17: 13 passed, 0 failed; the Docker-backed integration suite again passed: 2 passed, 0 failed.
- after Phase 6, the unit suite passed on 2026-09-17: 21 passed, 0 failed; the Docker-backed integration suite again passed: 2 passed, 0 failed.
- after Phase 7, the unit suite passed on 2026-09-17: 24 passed, 0 failed; the Docker-backed integration suite again passed: 2 passed, 0 failed; the full solution build includes the resume compiler worker with zero warnings.
- after the .NET 10 upgrade, the full solution build passed on 2026-09-17 with 0 warnings and 0 errors; 24 unit tests and 2 Docker-backed integration tests passed on `net10.0`; the local SQL migration command reported the database already up to date using `dotnet-ef 10.0.12`.
- after readiness hardening, the solution build passed with 0 warnings and 0 errors; all 24 unit tests and 2 Docker-backed integration tests passed again on `net10.0`.
- after the Decision Studio implementation, the solution build passed with 0 warnings and 0 errors; all 24 unit tests and 2 serial Docker-backed integration tests passed. `/app`, `/ready`, the local bootstrap endpoint, and the resume-version endpoint returned successful responses.
- the initial GitHub Actions CI run for commit `a646e03` passed on 2026-09-17: Release build, 24 unit tests, 2 Docker-backed integration tests, Compose validation, and the API image build all completed successfully.

## Known environment constraint

The original Codex shell retains its old Linux group membership and cannot access the Docker daemon directly. `newgrp docker` provides a working shell for Docker Compose and Testcontainers until the desktop session is restarted. A new terminal or Rider session after sign-in should have the group membership normally.

## Next gate

Version 1 is complete for local use: the Decision Studio runs against SQL Server, includes the core candidate-controlled workflow, and has a container launch package. The remaining public-launch gate is Cognito configuration, production SQL licensing/hosting, HTTPS/DNS, and approved connector policy.

---

<!-- Source: 00_Project_Control/VERIFICATION_2026-09-17.md -->

# KareerOps Verification Snapshot

**Verified:** 2026-09-17  
**Scope:** local repository, SQL Server 2025, Core API, tests, and documentation

## Passing checks

| Check | Result |
|---|---|
| Target framework and SDK | All projects target `net10.0`; SDK `10.0.401` selected by `global.json`; Microsoft ASP.NET Core/EF packages pinned to `10.0.12` |
| `dotnet build KareerOps.sln --configuration Release --no-restore` | Passed on .NET 10 with 0 warnings and 0 errors |
| Unit tests | 24 passed, 0 failed on .NET 10 |
| Docker-backed integration tests | 2 passed, 0 failed on .NET 10; classes run serially because concurrent SQL Server 2025 container startup was unstable on this host |
| `dotnet tool run dotnet-ef database update ...` | Passed with `dotnet-ef 10.0.12`; no migrations were pending |
| `docker compose config --quiet` | Passed |
| Compose SQL Server service | Running `mcr.microsoft.com/mssql/server:2025-latest`, healthy on port 1433, with `restart: unless-stopped` |
| SQL migration history | 10 migrations applied through `AsyncWorkflowFoundation` |
| Phase 7 SQL tables | `workflow.outbox_messages`, `workflow.inbox_messages`, `workflow.notification_requests`, and `resume.resume_compilation_jobs` exist; 10 migrations reported by `__EFMigrationsHistory` |
| Core API `/` | Returns `KareerOps Core API`, version `0.1.0`, phase `phase-7-complete` |
| Core API `/health` and `/ready` | `/health` returns `Healthy` for process liveness; `/ready` returns `Healthy` after the SQL Server `KareerOpsDbContext` check |
| Decision Studio `/app` | Redirects to `/app/index.html` and serves the editorial KareerOps Decision Studio; the local bootstrap, opportunity/evidence/resume/application surfaces use the API vertical slice |
| Local development identity | `./scripts/run-core-api.sh` enables a Development-only Kashan Saeed identity and workspace bootstrap; Production ignores this setting and requires configured JWT bearer authentication |
| Version 1 container package | `docker compose --profile app config --quiet` passed; the API image Dockerfile and production environment template are included. Base-image download verification is deferred because the Microsoft registry reset the network transfer twice. |
| GitHub Actions CI | Initial `main` run passed in 2m6s: Release build, 24 unit tests, 2 Docker-backed integration tests, Compose validation, and API image build |
| Resume template | Jake-derived `jakes-ats-v1`, MIT notice present, Unicode mapping and placeholders present |
| Secret hygiene | `.env` is ignored by Git and `.dockerignore`; no local password was printed or committed |
| Testcontainers dependency | `Testcontainers.MsSql 4.15.0` restores cleanly with patched `SSH.NET 2026.0.0`; the vulnerable `SSH.NET 2023.0.0` selected by the previous 3.10.0 package is gone |
| Documentation | Manifest count matches the files under `Docs/`; complete build book includes Phases 3–7 and the current auth plan |

## .NET 10 upgrade checks

- `global.json` selects SDK `10.0.401` and the installed SDK reports that version.
- `Directory.Build.props`, the Core API, both test projects, and the resume compiler target `net10.0`.
- Core API and resume compiler Dockerfiles use .NET 10 SDK and ASP.NET runtime images.
- Existing EF migrations remain unchanged historical artifacts; the migration command applied no schema changes because the SQL Server database was already at `AsyncWorkflowFoundation`.
- The upgrade did not require a data reset or a new migration.

## Phase 7 checks

- liveness and readiness are separated: `/health` does not depend on SQL Server, while `/ready` includes the tagged SQL Server EF Core health check;
- outbox records include the required tenant, owner, event, correlation, causation, producer, and payload fields;
- inbox uniqueness is enforced per consumer and event identifier;
- notification requests are owner scoped and can be marked read idempotently;
- the resume worker Dockerfile contains `pdflatex`, `pdftotext`, a non-root process boundary to be configured for hosted deployment, and a named artifact volume in Compose;
- the retry policy dead-letters on attempt five and uses bounded exponential backoff before that.

## What this does not verify yet

- A real Amazon Cognito token and public-domain callback flow; those require the user pool and app client configuration.
- A compiled PDF and `pdftotext` extraction on this host; the environment has `pdftotext` but no local `pdflatex`. The isolated worker image compiles PDFs when the opt-in Compose `worker` profile is built and run.
- The worker image build itself was deferred after a slow .NET SDK registry pull; the worker project still compiles locally on .NET 10 and the Dockerfile/Compose configuration parses successfully.
- AWS deployment, billing, credit balance, or DNS propagation. No AWS resources were changed or consumed by this verification.
- A real Amazon Cognito token and public-domain callback flow remain required before the Decision Studio can be exposed publicly. The local identity is intentionally unavailable outside the Development environment.

## Current project position

Version 1 runs locally and the container launch package is present. Production identity, production SQL licensing/hosting, HTTPS/DNS, and approved integrations remain before public launch. The authoritative status remains [PROJECT_STATUS.md](PROJECT_STATUS.md).

---

<!-- Source: 00_Project_Control/PHASE_PLAN.md -->

# Delivery Phase Plan

Each phase has a documented objective, executable artifacts, verification evidence, and an explicit exit gate. Work may continue inside a phase until its gate is met; the next phase does not erase unfinished work from the prior one.

| Phase | Outcome | Exit gate |
|---|---|---|
| 0 | Repository, SQL Server 2025 local environment, build rules, living project control | Build/test baseline and local environment verification record |
| 1 | Tenant workspace, membership, authentication, authorization boundary | Two-workspace isolation tests pass |
| 2 | Candidate profile, evidence, and Truth Layer | Verified-claim policies and audit history pass |
| 3 | Manual opportunity intake and normalization | User can enter/correct a job in a tenant workspace |
| 4 | Eligibility, fit, explanation, and action engine | Explainable match creates a deduplicated next action |
| 5 | Resume generation and artifacts | Only verified claims enter a versioned generated artifact |
| 6 | Application workflow and approvals | Candidate-controlled approval and state history pass |
| 7 | Asynchronous platform and notifications | Outbox/inbox, retries, tenant-context validation, and DLQ tests pass |
| 8 | Approved integrations and connector policy | Each connector has authorization, policy, and manual fallback |
| 9 | Public SaaS beta operations | Export/deletion, backups, monitoring, support, and security gates pass |
| 10 | Commercial launch | Entitlements, billing, cost controls, and retained beta evidence pass |

## Version 1 checkpoint

Phases 1 through 7 are implemented and verified locally. Version 1 includes the Decision Studio web experience, SQL Server-backed core workflow, and a container launch package. Phase 8 remains active for approved source connectors; its gate is intentionally separate from the manual-first Version 1 workflow.

## Working rules

- Update `PROJECT_STATUS.md` at the start and close of every phase.
- Add a decision record for architecture, security, provider, or commercial changes that are hard to reverse.
- Keep the implementation, migrations, tests, and operational evidence in the same pull request or commit series.
- Record every development, test, migration, deployment, or integration failure in `Errors/` using the error template before considering its fix complete.
- Do not mark a phase complete based only on documentation; the stated verification must exist.

---

<!-- Source: 00_Project_Control/LOCAL_SQL_SERVER_SETUP.md -->

# Local SQL Server 2025 Setup

This guide runs the KareerOps development database in Docker. It is separate from AWS and does not deploy anything publicly.

## What is stored where

`docker-compose.yml` creates a named volume called `kareerops-sqlserver-data`. SQL Server stores its database files in that volume.

Compose may show the physical daemon name with the project prefix, for example `kareerops_kareerops-sqlserver-data`. Use the logical name in Compose commands and `docker volume ls` when inspecting the physical resource.

- `docker compose stop` keeps the container and data.
- `docker compose down` removes the container and network but **keeps the named volume and database data**.
- `docker compose up -d sqlserver` starts the database again with its existing data.
- the SQL Server service uses `restart: unless-stopped`, so Docker brings it back after a transient process or host restart; use `docker compose stop sqlserver` when you intentionally want it stopped.
- `docker compose down -v` deletes the volume and permanently deletes local database data. Use this only when you intentionally need a blank development database.

## One-time setup

1. Open Docker Desktop and wait until it says it is running.
2. Confirm the repository-selected .NET SDK and restore the pinned EF tool:

   ```bash
   dotnet --version       # expected: 10.0.401
   dotnet tool restore    # installs dotnet-ef 10.0.12
   ```

3. In the project root, create your private configuration file:

   ```bash
   cp .env.example .env
   ```

4. Edit `.env` and replace the example password. Keep the password private, unique, and unrelated to your name or other personal information. If it contains shell characters such as `$`, put the value in single quotes.

   ```text
   MSSQL_SA_PASSWORD='choose-a-unique-local-password'
   ```

5. Start the database and wait for its health check:

   ```bash
   ./scripts/start-local-sql.sh
   ```

6. Create or update the schema from our EF Core migrations:

   ```bash
   ./scripts/migrate-local-db.sh
   ```

The migration command creates and updates the `identity` and `profile` schemas by applying every checked-in EF Core migration in order.

When creating a **new** EF Core migration during development, do not add `--no-build`; EF must build the current source before comparing the model snapshot.

Create it with the local configuration script:

```bash
./scripts/add-local-migration.sh DescriptiveMigrationName
```

It loads the ignored `.env` only for the EF process, so the database password stays out of source code and shell history.

## Why the old command failed

The multi-line command only works when each trailing backslash is a single `\` character at the very end of its line. The copied version included doubled/escaped backslashes and spaces, so Bash did not treat it as one command. The repository script above avoids that problem and supplies the EF Core connection string from your local `.env` file.

The equivalent direct command is:

```bash
dotnet tool run dotnet-ef database update --project services/core-api/KareerOps.CoreApi.csproj --startup-project services/core-api/KareerOps.CoreApi.csproj
```

It still needs `ConnectionStrings__KareerOps`; `migrate-local-db.sh` sets it for you.

## Daily commands

```bash
# Start and retain existing data.
./scripts/start-local-sql.sh

# Inspect health and the latest SQL Server logs.
./scripts/local-db-status.sh

# Apply any new migrations.
./scripts/migrate-local-db.sh

# Generate a migration after changing the EF Core model.
./scripts/add-local-migration.sh DescriptiveMigrationName

# Stop without deleting data.
docker compose stop sqlserver

# Remove the local container but keep its data volume.
docker compose down
```

## Rider configuration

For the Core API run configuration, add one environment variable:

```text
ConnectionStrings__KareerOps=Server=localhost,1433;Database=KareerOps;User Id=sa;Password=<the password in .env>;TrustServerCertificate=True;Encrypt=False
```

In Rider: **Run → Edit Configurations → Environment variables**. Keep this value out of source code and Git.

## Troubleshooting

| Symptom | Action |
|---|---|
| Docker permission denied | On Linux, run `sudo usermod -aG docker $USER`, then fully sign out and sign back in. Confirm `groups` lists `docker` and `docker ps` works without `sudo`. Testcontainers uses the normal user, so do not run `dotnet test` with `sudo`. |
| SQL Server is not healthy | Run `./scripts/local-db-status.sh`; password complexity, insufficient Docker memory, or image startup problems will appear in the log. |
| EF Core says `ConnectionStrings__KareerOps` is missing | Use `./scripts/migrate-local-db.sh`, not the bare EF command. |
| Login failed for `sa` | Ensure `.env` and the migration script use the same password. If you changed it after the first database start, reset intentionally with `docker compose down -v` and start again. |

---

<!-- Source: 00_Project_Control/PHASE_01_TENANT_FOUNDATION.md -->

# Phase 1 — Tenant Foundation

**Status:** Complete

## Objective

Create a secure tenant workspace boundary before any candidate data is stored. Every later aggregate, event, job, artifact, and AI run will derive ownership from this foundation.

## Deliverables

- SQL Server EF Core context for tenant workspaces and memberships;
- SQL Server schema mapping for `identity.tenants` and `identity.workspace_memberships`;
- initial migration checked into source control;
- JWT authentication configuration and authenticated-user abstraction;
- server-side workspace selection validated against active membership;
- protected current-workspace endpoint;
- tests for two-workspace isolation and revoked membership behavior.

## Work completed

- added SQL Server EF Core provider;
- modeled tenant workspace and membership aggregates;
- configured SQL Server schema, unique membership constraint, row-version concurrency fields, and restrictive tenant deletion;
- added safe parsing for the workspace selector header and tests for valid/invalid identifiers.
- created the `InitialTenantFoundation` EF Core migration and pinned the `dotnet-ef` tool version in the repository manifest.
- added JWT authentication/authorization middleware, subject-claim user resolution, membership-validated workspace access service, and protected `GET /api/v1/workspaces/current` route.
- configured JWT validation to fail closed and documented the future Cognito issuer, audience, secret, and workspace-selection setup.
- added a Docker-backed SQL Server 2025 integration test that proves an active Kashan demo workspace is returned while another workspace and a revoked membership cannot be selected.
- added a local verification runbook covering Docker, migrations, Rider environment variables, unit tests, integration tests, and the Cognito acceptance check.

## Remaining work

- configure the real Cognito issuer/audience and verify the protected route with a test token before public access is enabled.

## Exit gate

Two users in two different workspaces cannot read, mutate, or select each other's workspace through the API, even when a valid workspace identifier is supplied. Revoking a membership immediately prevents future access.

## Acceptance evidence

On 2026-09-17, the Docker-backed integration suite passed with 2 tests and 0 failures. It verifies active-workspace access, revoked-workspace denial, and an authenticated profile write scoped to the selected workspace. Cognito configuration remains a required pre-public-access operational task.

---

<!-- Source: 00_Project_Control/PHASE_01_VERIFICATION.md -->

# Phase 1 — Local Verification Runbook

Use this runbook after Docker Desktop is running. It creates only local development data. For the database setup, preservation rules, and helper commands, first read [Local SQL Server 2025 Setup](LOCAL_SQL_SERVER_SETUP.md).

## 1. Configure the local database

Copy the example file and replace its password with a unique local-only value. Do not use a name, birthday, or any other personal information in a password.

```bash
cp .env.example .env
docker compose up -d sqlserver
docker compose ps
```

Wait until `sqlserver` is healthy.

## 2. Configure the current terminal or Rider run configuration

The `.env` file is read by Docker Compose; `dotnet` does not read it automatically. Set the Core API connection string as an environment variable in the terminal or in Rider's Run/Debug configuration.

```bash
export ConnectionStrings__KareerOps='Server=localhost,1433;Database=KareerOps;User Id=sa;Password=YOUR_LOCAL_SQL_PASSWORD;TrustServerCertificate=True;Encrypt=False'
```

Use the same value that you put in `.env`. Keep it out of source control.

## 3. Apply the migration

```bash
dotnet tool restore
dotnet tool run dotnet-ef database update \
  --project services/core-api/KareerOps.CoreApi.csproj \
  --startup-project services/core-api/KareerOps.CoreApi.csproj
```

This creates `identity.tenants` and `identity.workspace_memberships` in the local `KareerOps` database.

## 4. Run the API and automated checks

Run the Core API from Rider or from a second terminal with the same `ConnectionStrings__KareerOps` environment variable.

```bash
dotnet run --project services/core-api/KareerOps.CoreApi.csproj
dotnet test tests/unit/KareerOps.CoreApi.Tests/KareerOps.CoreApi.Tests.csproj --configuration Release
dotnet test tests/integration/KareerOps.CoreApi.IntegrationTests/KareerOps.CoreApi.IntegrationTests.csproj --configuration Release
```

Expected checks:

- `GET /health` returns `200`.
- An unauthenticated request to `GET /api/v1/workspaces/current` returns `401`.
- The integration suite starts its own SQL Server 2025 container and proves that Kashan's active demo workspace is returned while another workspace and a revoked membership are inaccessible.
- The integration suite uses a test-only authenticated HTTP client to prove a profile can be written in the active workspace while a revoked workspace selection receives `403`.

## 5. Configure Cognito before public access

Create the Cognito user pool and app client described in [Authentication Setup](AUTHENTICATION_SETUP.md). Add these environment variables to the Core API run configuration:

```text
Authentication__Jwt__Authority=https://cognito-idp.<region>.amazonaws.com/<user-pool-id>
Authentication__Jwt__Audience=<app-client-id>
```

Then obtain a token for a test user and verify that the protected endpoint returns only a workspace where that user's active membership exists. Supplying any other workspace identifier in `X-KareerOps-Workspace` must return `403`.

## Phase 1 acceptance record

Mark Phase 1 complete only after the unit suite and the Docker-backed integration suite pass locally, migrations apply cleanly, and the Cognito token check has passed. Record the command output date in `PROJECT_STATUS.md`.

---

<!-- Source: 00_Project_Control/PHASE_02_TRUTH_LAYER.md -->

# Phase 2 — Candidate Profile and Truth Layer

**Status:** Complete

## Objective

Store candidate professional facts as tenant-scoped evidence and claims. Generated artifacts must receive claims through a policy check, never from unverified free text.

## Implemented foundation

- `profile.candidate_profiles` stores one candidate profile for each tenant and owner;
- `profile.evidence` stores source-backed candidate evidence with proposed, verified, rejected, and revoked states;
- `profile.claims` stores normalized professional assertions;
- `profile.claim_evidence` records the supporting-evidence relationship;
- `profile.claim_verifications` creates append-only verification history;
- `ClaimPolicyService` permits a claim for generation only when the claim is verified and has at least one verified source;
- `CandidateProfileTruthLayer` EF Core migration creates the SQL Server schema.
- authenticated APIs now provide `GET`/`PUT /api/v1/profile/current`, `GET`/`POST /api/v1/evidence`, and evidence verification/revocation actions; each resolves the workspace membership server-side and scopes reads/writes to the authenticated owner.
- claims can only link to evidence owned by the authenticated candidate in the active workspace; claim verification requires verified supporting evidence;
- `profile.truth_audit_entries` records the actor, reason, action, and timestamp whenever evidence or claims are verified or revoked.
- `profile.candidate_profile_versions` stores an immutable numbered snapshot each time a candidate profile is saved, creating a stable future input for generated artifacts.

## Current scope boundary

This increment establishes persistence, profile editing, personal evidence capture, profile snapshots, and the rule used by later resume-generation code. Version 1 now exposes profile, evidence, and claim capture through the Decision Studio; artifact generation remains governed by the later resume and worker boundaries.

## Verification evidence

- unit test proves a verified claim with verified evidence is permitted;
- unit test proves a verified claim with revoked evidence is rejected;
- the migration is generated from the EF Core model and checked into source control.
- Docker-backed authenticated API integration coverage creates Kashan's profile through the protected route, then confirms that a revoked workspace selection returns `403`.
- On 2026-09-17, the full Docker-backed integration suite passed: 2 tests, 0 failures.

## Remaining work

None. Phase 2 acceptance is complete.

## Exit gate

Verified-claim policies and immutable verification history pass through authenticated, tenant-isolated integration tests. A revoked evidence item must make any dependent claim unavailable for future generation.

## Acceptance evidence

On 2026-09-17, the Docker-backed integration suite passed with 2 tests and 0 failures. The authenticated API test creates a profile, verifies evidence, creates and verifies a linked claim, revokes the evidence, confirms all three immutable audit actions, and confirms a revoked workspace selection returns `403`.

---

<!-- Source: 00_Project_Control/PHASE_03_OPPORTUNITY_INTAKE.md -->

# Phase 3 — Manual Opportunity Intake and Normalization

**Status:** Complete

## Objective

Allow a candidate to add a job opportunity manually to the active workspace, preserve the supplied source content, and correct normalized fields before later matching work begins.

## Scope

- tenant- and owner-scoped opportunity persistence;
- manual title, company, description, location, and optional job URL intake;
- source snapshot metadata that records manual entry without copying from an external provider;
- explicit normalization status so a user can correct fields;
- authenticated APIs and tenant-isolation integration coverage.

## Implemented foundation

- `opportunity.opportunities` stores tenant- and owner-scoped manual opportunities;
- `ManualOpportunityIntake` migration is applied locally;
- authenticated APIs provide `GET /api/v1/opportunities`, `POST /api/v1/opportunities/manual`, and `PUT /api/v1/opportunities/{id}`;
- every update is limited to the authenticated owner within an active workspace.

## Constraints

No scraping, bulk import, browser automation, or job-board account automation belongs in this phase. A manually supplied URL is a candidate reference, not permission to fetch or copy the page.

## Exit gate

An authenticated user can enter and correct an opportunity in their active workspace. A different or revoked workspace cannot read or mutate it.

## Acceptance evidence

On 2026-09-17, the Docker-backed integration suite passed with 2 tests and 0 failures. The authenticated API test creates a manual opportunity, corrects its fields, lists it in the active workspace, and confirms that a revoked workspace receives `403` when attempting an update.

---

<!-- Source: 00_Project_Control/PHASE_04_EXPLAINABLE_FIT_AND_ACTIONS.md -->

# Phase 4 — Explainable Fit and Action Engine

**Status:** Complete

## Objective

Turn a tenant-owned, manually entered opportunity and verified skill evidence into an explainable assessment and one deduplicated next action.

## Implemented foundation

- `matching.fit_assessments` preserves the tenant, owner, opportunity, score, confidence, eligibility state, scoring version, input snapshot, timestamp, and row version;
- `matching.fit_explanations` saves human-readable strengths, uncertain areas, and missing-evidence explanations with their supporting claim identifiers;
- `workflow.action_items` stores the generated review action, status, source, related opportunity, and a tenant/owner deduplication key;
- the `ExplainableFitAndActions` migration is applied to the local SQL Server 2025 database;
- `POST /api/v1/opportunities/{id}/match` creates a persisted assessment from verified skills that still have verified evidence;
- `GET /api/v1/opportunities/{id}/assessments` returns assessment history;
- `GET /api/v1/actions` and `POST /api/v1/actions/{id}/complete` provide the initial action feed and completion transition.

## Scoring boundary

The current `deterministic-v1` scorer is deliberately narrow and inspectable:

- it reads only verified `Skill` claims with at least one currently verified evidence item;
- it records a strength when a verified skill phrase appears in the supplied opportunity title, company, or description;
- it reports an unmatched verified skill as uncertain, never as a missing requirement;
- it computes technical and overall fit as verified-skill coverage in the supplied text;
- it assigns confidence from the number of verified skill claims;
- it always requires a human eligibility review because manual opportunities do not yet have structured eligibility rules.

The stored scoring version and JSON input snapshot make each result reproducible after the candidate profile or opportunity changes.

## Action rule

Every assessment attempts to create a `ReviewOpportunity` action. The unique tenant/owner/opportunity deduplication key ensures repeated assessments do not create duplicate work. Completing the action is idempotent.

## Exit gate

An authenticated owner can assess an owned opportunity using current verified evidence, understand why the score was produced, retrieve its history, and receive only one related review action. A revoked workspace cannot request the assessment.

## Acceptance evidence

On 2026-09-17:

- `dotnet build KareerOps.sln --configuration Release --no-restore` passed with zero warnings;
- unit tests passed: 11 passed, 0 failed;
- Docker-backed SQL Server integration tests passed: 2 passed, 0 failed;
- the local `KareerOps.__EFMigrationsHistory` table includes `20260917044624_ExplainableFitAndActions`.

The integration flow verifies verified Docker skill evidence, a 100% direct-text match, persisted explanations, repeated assessments with one action only, action completion, and cross-workspace assessment denial.

---

<!-- Source: 00_Project_Control/PHASE_05_VERSIONED_RESUME_ARTIFACTS.md -->

# Phase 5 — Versioned Resume Artifacts

**Status:** Complete

## Objective

Generate a truthful, versioned resume source artifact from current verified claims, preserve its evidence provenance, and establish the default visual and ATS policy.

## Template decision

KareerOps uses `jakes-ats-v1`, an attributed derivative of [Jake Gutierrez's Jake's Resume](https://github.com/jakegut/resume). The original repository is MIT licensed. Its license notice is preserved beside the template at `services/core-api/Resumes/Templates/LICENSE-JAKES-RESUME.md`.

The derivative preserves the strong editorial hierarchy, compact one-page rhythm, headings, and standard bullet style people recognize from Jake's format. It removes layout tables from generated content to keep the produced source single-column and predictable for applicant-tracking parsers.

## Implemented foundation

- `resume.resume_variants` stores tenant-owned variants and their target role;
- `resume.resume_versions` stores the immutable profile-version reference, template identifier, structured content, generated LaTeX source, ATS text projection, and version number;
- `resume.resume_claim_links` preserves each rendered claim line, section, and the verified evidence identifiers that supported it at generation time;
- `VersionedResumeArtifacts` is applied to local SQL Server 2025;
- `POST /api/v1/resumes/variants` creates a `jakes-ats-v1` variant;
- `POST /api/v1/resumes/variants/{id}/generate` creates a new immutable source artifact;
- `GET /api/v1/resumes/versions/{id}/manifest` returns the version, LaTeX source, plain-text ATS projection, and evidence links.

## Truth and ATS rules

- generation accepts only `Verified` claims that retain at least one `Verified` evidence record;
- a revoked evidence record removes its claim from later generated versions;
- user-provided text is escaped before it enters LaTeX;
- the template enables `\pdfgentounicode=1` for machine-readable PDF text;
- generated content uses real section headings and standard bullets; it contains no images, icons, columns, or graphics;
- each version retains a plain-text projection for automated content checks and a claim/evidence manifest; Version 1 lists generated versions in the Decision Studio while detailed manifest inspection remains an API capability.

PDF compilation is intentionally kept outside the API process. The next asynchronous worker phase will compile this stored LaTeX in an isolated TeX runtime, then verify the produced PDF with `pdftotext` before publishing it as a downloadable artifact. This prevents untrusted LaTeX from running inside the public API.

## Exit gate

An authenticated owner can create a resume variant and generate an immutable Jake-derived LaTeX artifact from current verified evidence. A later revocation cannot alter the historic artifact, and cannot enter a newly generated one. Each rendered claim can be traced to its evidence snapshot. A foreign or revoked workspace cannot retrieve the artifact manifest.

## Acceptance evidence

On 2026-09-17:

- `dotnet build KareerOps.sln --configuration Release --no-restore` passed with zero warnings;
- unit tests passed: 13 passed, 0 failed;
- Docker-backed SQL Server integration tests passed: 2 passed, 0 failed;
- local `KareerOps.__EFMigrationsHistory` includes `20260917051215_VersionedResumeArtifacts`.

The integration test verifies that a revoked project claim is absent from generated ATS text, a current verified Docker claim is present, and the generated manifest contains that claim's evidence identifier.

---

<!-- Source: 00_Project_Control/PHASE_06_APPLICATION_WORKFLOW_AND_APPROVALS.md -->

# Phase 6 — Application Workflow and Approvals

**Status:** Complete

## Objective

Let a candidate prepare an application from an owned resume, approve the exact package, manually record external submission, and retain immutable decision and state history.

## Implemented foundation

- `application.applications` stores the tenant-owned opportunity, resume version, current status, timestamps, and row version;
- `application.application_state_history` stores every state change, its source, reason, actor, linked approval, and timestamp;
- `application.approval_requests` stores an approval type, current state, seven-day expiry, and a fingerprint of the exact application package;
- `application.approval_decisions` retains each requested, approved, rejected, expired, or executed status change;
- `ApplicationWorkflowAndApprovals` is applied to the local SQL Server 2025 database;
- `POST /api/v1/opportunities/{id}/prepare-application` creates an application in `AwaitingApproval` and a `SubmitApplication` approval;
- `GET /api/v1/approvals`, `POST /api/v1/approvals/{id}/approve`, and `POST /api/v1/approvals/{id}/reject` implement candidate-owned approval decisions;
- `GET /api/v1/applications`, `GET /api/v1/applications/{id}`, and `POST /api/v1/applications/{id}/transition` expose the workflow and history.

## Safety rules

- an active application prevents another active preparation for the same opportunity;
- a submission cannot be recorded until the candidate approves the request;
- approval fingerprints bind approval to the application ID, opportunity version, and immutable resume version;
- an expired, changed, already-decided, or competing approval resolves to `409`, never an unhandled server error;
- recording `Applied` marks the exact approval as `Executed` and records the state change;
- this phase records manual external submission only. It does not submit applications to Indeed, LinkedIn, or any third-party site.

## Exit gate

An authenticated owner can prepare one application for an opportunity, approve or reject it, record a manual submission only after current approval, and inspect the full state history. A foreign or revoked workspace cannot access the application, approval, or history.

## Acceptance evidence

On 2026-09-17:

- `dotnet build KareerOps.sln --configuration Release --no-restore` passed with zero warnings;
- unit tests passed: 21 passed, 0 failed;
- Docker-backed SQL Server integration tests passed: 2 passed, 0 failed;
- local `KareerOps.__EFMigrationsHistory` includes `20260917052152_ApplicationWorkflowAndApprovals`.

The integration test verifies denied pre-approval submission, successful candidate approval, successful transition to `Applied`, two history records, duplicate-active-application denial, and cross-workspace denial.

---

<!-- Source: 00_Project_Control/PHASE_07_ASYNC_PLATFORM.md -->

# Phase 7 — Asynchronous platform and notifications

**Status:** Complete  
**Completed:** 2026-09-17

## Objective

Create a durable, tenant-safe handoff for work that must outlive an HTTP request. Domain writes now commit an event and the user-facing notification request with the state change. Delivery adapters can retry safely and move poison work to a dead-letter state.

## Delivered

- `workflow.outbox_messages` stores the versioned event envelope, correlation and causation identifiers, tenant and owner context, availability time, attempt count, lock state, and last error.
- `workflow.inbox_messages` provides consumer-level `(ConsumerName, EventId)` uniqueness for at-least-once delivery deduplication.
- `workflow.notification_requests` stores tenant-scoped in-app or email delivery intents, delivery state, retry metadata, and read state.
- `AsyncDeliveryPolicy` applies bounded exponential backoff with deterministic jitter and dead-letters on the fifth failed attempt.
- Application preparation, approval decisions, application stage changes, and resume generation write outbox events transactionally.
- Application approval and resume generation create in-app notification or compilation work requests in the same transaction.
- `GET /api/v1/notifications`, `GET /api/v1/notifications/unread-count`, and `POST /api/v1/notifications/{id}/read` are tenant and owner scoped and preserve authorization behavior for revoked memberships.
- `resume.resume_compilation_jobs` is the isolated PDF worker boundary. The worker runs `pdflatex` and `pdftotext` without a shell, validates extracted text, writes a tenant/owner namespaced artifact key, retries failures, and emits `kareerops.resume.compiled.v1`.
- Docker Compose includes the opt-in `worker` profile and a named artifact volume. SQL Server data remains on the existing named volume.
- Migration `20260917054429_AsyncWorkflowFoundation` is checked in and applied to the local SQL Server 2025 database.

## Verification

- Release solution build passes with zero warnings and zero errors, including `KareerOps.ResumeCompiler`.
- Unit suite passes: 24 tests.
- Docker-backed integration suite passes: 2 tests. The vertical flow verifies notification listing/read behavior, revoked-workspace denial, tenant context in every outbox envelope, and a queued compilation job.
- `docker compose config --quiet` passes with the worker profile definition.

## Deliberate next slice

RabbitMQ publication, email provider delivery, S3/MinIO artifact upload, and operational dashboards remain Phase 8 integration work. The database records and worker contract are stable so those adapters can be added without changing the user-facing domain transactions.

---

<!-- Source: 00_Project_Control/AUTHENTICATION_SETUP.md -->

# Authentication Setup

Read [Authorization and Transactional Email Plan](AUTHORIZATION_AND_EMAIL_PLAN.md) before configuring the user pool. It defines the current no-cost Cognito email configuration, the later optional sender-branding upgrade, and API authorization responsibilities.

## Selected approach

Use Amazon Cognito as the production OpenID Connect provider. The Core API validates bearer JWTs using the configured issuer and audience. It never accepts a workspace identifier as proof of access; it resolves the authenticated subject and validates an active workspace membership in SQL Server.

## Required configuration

Set these environment variables in the API runtime after creating the Cognito user pool and app client:

```text
Authentication__Jwt__Authority=https://cognito-idp/{region}.amazonaws.com/{userPoolId}
Authentication__Jwt__Audience={appClientId}
ConnectionStrings__KareerOps={SQL Server connection string}
```

Do not commit these values or a database password. The local `.env` file is ignored by Git; AWS Secrets Manager supplies production values.

## Workspace selection

Clients may send `X-KareerOps-Workspace` to choose among workspaces they already belong to. The API verifies the JWT subject, parses the selector, and queries only active memberships for that subject. A malformed selector returns a client error; a workspace without an active membership is not disclosed.

## Before public access

- configure Cognito redirect URIs and logout URIs for the actual web domains;
- enable the chosen MFA and account-recovery policy;
- verify issuer, audience, expiration, and invalid-subject behavior with real Cognito tokens;
- create an integration test that proves a user cannot access another workspace.

---

<!-- Source: 00_Project_Control/AUTHORIZATION_AND_EMAIL_PLAN.md -->

# Authorization and Transactional Email Plan

## Decisions

| Concern | Service | Purpose |
|---|---|---|
| Identity | Amazon Cognito User Pool | Sign-up, sign-in, password reset, email verification, MFA later, and JWT issuance |
| Application authorization | KareerOps Core API + SQL Server | Workspace membership, owner scoping, roles, and tenant data isolation |
| Outbound transactional email | Cognito default email now; Amazon SES later | Send verification and password-reset messages without configuration now; brand the sender later |
| Domain DNS | Namecheap now; Route 53 later if chosen | No current identity DNS records; publish SES domain-verification and DKIM records only for the branding upgrade |

## Current free build configuration

Use this configuration until KareerOps needs branded sender identity or more than a small private alpha:

- use an Amazon Cognito Lite or Essentials user pool with direct email/password sign-in;
- keep Cognito's default email delivery setting;
- verification and password-reset messages come from `no-reply@verificationemail.com`;
- do not configure SES, Route 53, a custom sender, a support mailbox, SMS MFA, advanced security features, or a custom Cognito domain;
- keep direct Cognito users within the current free tier and use email verification only.

This requires no DNS change and no additional purchase. The default Cognito email option has a 50-message daily account quota, which is sufficient for development and a small invite-only test.

## What happens when a user signs up

```mermaid
sequenceDiagram
    participant U as Candidate
    participant W as Web app
    participant C as Cognito
    participant A as Core API
    participant D as SQL Server

    U->>W: Sign up with email and password
    W->>C: Cognito sign-up request
    C-->>U: Code from no-reply@verificationemail.com
    U->>W: Submit verification result
    W->>C: Confirm sign-up
    C-->>W: Signed access token
    W->>A: API request with Bearer access token
    A->>C: Validate issuer, audience, expiry, and signature using Cognito keys
    A->>D: Resolve active workspace membership for token subject
    D-->>A: Authorized workspace context or denial
```

## Current implementation

The Core API already has these controls:

- ASP.NET JWT bearer authentication validates token issuer, audience, expiry, and signature;
- the token `sub` claim becomes the internal user identifier;
- `X-KareerOps-Workspace` is only a workspace selection request, never proof of access;
- the API queries active workspace membership server-side;
- all profile, evidence, claim, opportunity, assessment, and action queries include the active tenant and authenticated owner;
- a missing, revoked, or foreign membership returns an authorization denial.

The currently configured integration-test authentication is test-only and never used in a deployed environment.

## Later branded sender addresses

Use these addresses only after choosing the branded-sender upgrade:

- **From:** `no-reply@kareerops.com` for verification, password-reset, and security emails.
- **Reply-To:** `support@kareerops.com` once a real support mailbox exists.

Amazon SES sends email but does not provide a normal inbox. `support@kareerops.com` therefore needs a mailbox provider such as Google Workspace, Zoho Mail, Microsoft 365, or another provider you choose. `no-reply@kareerops.com` only needs to be an SES-verified sending identity.

These are a later production-branding upgrade, not a current requirement.

## AWS setup order

### Free build path

1. Create a Cognito user pool with the Lite or Essentials plan and email/password sign-in.
2. Require email verification with a code.
3. Leave email delivery on the Cognito default sender.
4. Create a public app client for the future web application; do not create a client secret.
5. Configure the two Core API JWT environment variables and test with one personal test address.

### Branded-sender upgrade path

1. Choose the AWS Region for both Cognito and SES. Keep them in the same Region when available.
2. In Amazon SES, create a domain identity for `kareerops.com`.
3. Copy SES's DKIM CNAME records into Namecheap Advanced DNS. Wait until SES reports the domain as verified.
4. In SES, request production access before public beta. While in the SES sandbox, messages can only go to verified recipients and sending is limited.
5. Create a Cognito User Pool using email as the sign-in identifier; require email verification; start with code verification; require a strong password policy; keep MFA optional until the user flow is tested.
6. Create a public Cognito app client for the web application. Do not generate a client secret for a browser-based public client.
7. Configure the user pool to send through the verified SES identity using `no-reply@kareerops.com` and set the reply-to address once the support mailbox exists.
8. Copy the user pool issuer and app-client ID into the Core API environment:

   ```text
   Authentication__Jwt__Authority=https://cognito-idp.<region>.amazonaws.com/<user-pool-id>
   Authentication__Jwt__Audience=<app-client-id>
   ```

9. Test sign-up, verification, sign-in, password reset, API authorization, revoked workspace denial, and email delivery using a test address.

## Deployment secrets and boundaries

- Store Cognito configuration and production database credentials in AWS Secrets Manager or ECS task secrets, never Git or `.env` files.
- The browser stores only its user session/token according to the selected web framework's secure session approach; it never receives database credentials or AWS administrative credentials.
- The Core API accepts Cognito **access tokens** only and must enforce `token_use=access` before production launch.
- Cognito authentication alone does not grant access to customer data. KareerOps membership and role checks remain the final authorization decision.

## Deferred decisions

- managed support-mailbox provider;
- optional MFA requirement after sign-in flow testing;
- custom Cognito hosted domain versus application-owned sign-in pages;
- Route 53 DNS hosting versus retaining Namecheap DNS.

---

<!-- Source: 00_Project_Control/PROJECT_NAMING_AND_LOCAL_DATA.md -->

# Project Naming and Local Data

## Owner and demo identity

Use **Kashan Saeed** as the display name for local demo candidate data and **kashan** as the local demo username or workspace slug where an example needs a human identity.

## Security rule

Do not derive passwords, API keys, database credentials, JWT secrets, or recovery values from `kashan`, `Kashan Saeed`, dates of birth, or any other personal information. Local credentials use a unique random value in `.env`; hosted credentials use AWS Secrets Manager.

## Scope

This convention applies to development seeds, screenshots, demo content, and written examples. It does not authorize inserting personal data into production or test fixtures unless the owner explicitly provides it for that purpose.

---

<!-- Source: 00_Project_Control/DECISION_LOG.md -->

# Active Decision Log

| Date | Decision | Status | Record |
|---|---|---|---|
| 2026-09-16 | Launch as a tenant-first candidate SaaS with one-member workspaces | Accepted | ADR-013 |
| 2026-09-16 | Use SQL Server 2025 for relational data and vector similarity | Accepted | ADR-014 |
| 2026-09-16 | Deploy production database through Amazon RDS for SQL Server, not a self-managed database container | Accepted | ADR-014 |
| 2026-09-17 | Use Kashan Saeed / kashan for local demo identity; never derive credentials from personal information | Accepted | Project Naming and Local Data |
| 2026-09-17 | Upgrade the application and test baseline from .NET 8 to .NET 10, with SDK `10.0.401`, Microsoft packages `10.0.12`, and .NET 10 container bases | Accepted | [Verification snapshot](VERIFICATION_2026-09-17.md) |

This is an index. The ADR is the authoritative record for each decision.

---

<!-- Source: 01_Product/PRD.md -->

# Product Requirements Document — KareerOps

## 1. Product statement

KareerOps is a career operations SaaS for candidates and their authorized supporters. It continuously helps a candidate discover, qualify, prepare, execute, and monitor career opportunities while preserving candidate control over consequential actions.

## 2. Problem

Job searching is fragmented across portals, company sites, email, resumes, notes, calendars, spreadsheets, GitHub, and follow-ups. Candidates repeatedly perform the same tasks: finding roles, deciding eligibility, tailoring applications, tracking responses, remembering deadlines, and maintaining factual resume consistency.

## 3. Product goals

KareerOps shall:

- centralize opportunities and application state;
- evaluate eligibility separately from fit;
- generate application material only from verified evidence;
- surface prioritized next actions;
- reduce repetitive manual work;
- preserve user approval for external or factual changes;
- learn from outcome analytics;
- remain auditable and explainable;
- protect workspaces, personal data, and integrations with tenant-scoped authorization from the first hosted release.

## 4. Non-goals for v1

- mass auto-application;
- anti-bot bypassing;
- automatic factual resume changes;
- automatic interview acceptance;
- payroll, HRIS, or recruiter ATS replacement;
- job-board or professional-network replacement;
- unauthorized scraping, browser automation, or auto-application on third-party platforms;
- building twenty microservices solely for architecture signaling.

## 5. Product position

KareerOps complements discovery products such as job boards and professional networks. Its value begins after discovery: it turns an opportunity into an explainable decision, truthful preparation, an approved action, and learning from the result.

## 6. Primary user

A software/technology candidate managing applications across private companies, government opportunities, graduate programs, internships, training, and professional-development programs.

## 7. Primary jobs-to-be-done

1. Show me opportunities relevant to my career goals.
2. Tell me whether I am actually eligible.
3. Explain why a role fits or does not fit.
4. Prepare a truthful role-specific application package.
5. Tell me what I need to do next.
6. Track communication, deadlines, stages, and follow-ups.
7. Keep my professional profile synchronized with verified evidence.
8. Show me what is working in my job search.

## 8. Success metrics

Product metrics:

- percentage of discovered opportunities successfully normalized;
- percentage of AI extractions passing validation;
- time from opportunity discovery to prepared application;
- approval turnaround time;
- response, assessment, interview, and offer conversion rates;
- percentage of generated claims with complete provenance;
- duplicate opportunity rate after deduplication;
- missed-deadline rate;
- user corrections per 100 AI outputs;
- activation: workspace completes profile, intake, match, and first prepared/recorded application;
- weekly action completion rate and returning active workspaces.

Engineering metrics:

- p95 API latency;
- event processing delay;
- DLQ rate;
- failed integration calls;
- resume compilation success rate;
- AI structured-output validation failure rate;
- error-budget consumption.

## 9. Product principles

- Truth before optimization.
- Human judgment over consequential actions.
- Deterministic rules before LLM guesses.
- Unknown is better than fabricated certainty.
- Integrations are connectors, not core-domain dependencies.
- Events are contracts.
- Every important mutation is auditable.
- One useful vertical slice before platform breadth.

---

<!-- Source: 01_Product/Vision_and_Principles.md -->

# Vision and Product Principles

## Vision

KareerOps should answer:

> What should I do next in my career search, and can the system prepare as much of that work as possible without inventing facts or taking control away from me?

## Long-term position

KareerOps starts as a SaaS for individual candidates, with a one-member workspace at signup. Career coaches, universities, bootcamps, and placement organizations are later customer segments built on the same tenant and authorization boundary.

## Design principles

### 1. Action-oriented UX
A dashboard is useful only when it converts information into prioritized actions.

### 2. Evidence-backed generation
No AI-generated professional claim is accepted without provenance.

### 3. Explicit uncertainty
Use `KNOWN`, `INFERRED`, `UNCERTAIN`, and `UNKNOWN` when extraction confidence matters.

### 4. Explainable scoring
Eligibility, fit, preferences, and confidence are distinct concepts.

### 5. Reversible automation
Generated resumes, profile changes, approvals, and application stages must have history.

### 6. Cost-aware AI
Use deterministic rules, embeddings, small models, and stronger models only where the value justifies it.

### 7. Connector isolation
Gmail, GitHub, Apify, job boards, and portals integrate through boundary adapters.

### 8. Security by default
OAuth tokens, resume data, recruiter communication, and personal information are sensitive assets.

### 9. Complement, do not replace, discovery platforms
Use compliant sources and user-authorized imports. Win through preparation, decision quality, and follow-through rather than copied listings or automated submissions.

---

<!-- Source: 01_Product/Competitive_Positioning.md -->

# Competitive Positioning

## Category

KareerOps is a career operations SaaS for candidates and the people who support them. It is not a job board, professional social network, applicant tracking system, or mass application tool.

## Promise

Turn a relevant opportunity into a reviewed, evidence-backed application and a clear next action.

## Why a customer chooses it

Job boards help people find openings. Professional networks help them build visibility and relationships. KareerOps owns the work after discovery: deciding whether to apply, preparing truthful material, tracking commitments, and learning from outcomes.

| Customer problem | KareerOps capability |
|---|---|
| "Should I apply?" | Separate eligibility, fit, preference alignment, and uncertainty with inspectable reasoning. |
| "What can I honestly say?" | Truth Layer prevents unsupported claims and exposes the evidence behind each generated sentence. |
| "What do I do now?" | Prioritized action queue for deadlines, approvals, replies, interviews, and follow-ups. |
| "What is working?" | Private funnel analytics by source, role, application package, and outcome. |
| "How can a coach help without taking over?" | Delegated review and recommendations while the candidate retains control of data and external actions. |

## Source and application policy

KareerOps may accept user-pasted job text and URLs, approved partner APIs, public employer career pages, and user-authorized imports. Each connector must have a documented permission basis, source terms review, rate limits, and a manual fallback.

Do not scrape, data-mine, automate actions on, or submit applications to Indeed or LinkedIn unless a written agreement or official API explicitly authorizes the exact use. Their public terms restrict automated access, scraping, and automated submissions. Store a source link and user-entered data rather than republishing third-party listings. The customer reviews and submits third-party applications unless an authorized integration provides a compliant action path.

Review the current [LinkedIn User Agreement](https://www.linkedin.com/legal/user-agreement) and [Indeed Terms of Service](https://www.indeed.com/legal?hl=en) whenever a connector changes. The connector register records the review date, scope, and approval owner; it is not a one-time legal checkbox.

## Initial market

Start with individual technology candidates who actively manage several applications at once and value quality, truthful material, and deadlines. A paid coach workspace is the next expansion because it uses the same core product with governed access. Universities and career offices follow after the authorization, support, reporting, and procurement requirements are proven.

## What the product must avoid

- claiming a relationship, endorsement, or affiliation with Indeed or LinkedIn;
- presenting matching as a hiring prediction or eligibility guarantee;
- making hidden employment decisions for users;
- sending bulk, automated, or unreviewed applications or outreach.

---

<!-- Source: 01_Product/SaaS_Product_Strategy.md -->

# SaaS Product Strategy

## SaaS model from first hosted release

Every account receives a workspace at signup. A workspace starts with one member, but all tenant-owned data, storage paths, usage, audit records, and background work carry `tenant_id` and `owner_user_id` from the first production migration. This creates a real SaaS boundary without forcing organization administration into the first user experience.

## Customer sequence

1. **Candidate workspace:** opportunity intake, evidence-backed preparation, action queue, application history, and personal analytics.
2. **Coach workspace:** candidate-authorized access, comments and recommendations, shared review queues, and candidate-controlled approvals.
3. **Institution workspace:** managed members, scoped staff roles, reporting, retention controls, and enterprise support.

## Commercial sequencing

Validate willingness to pay with the candidate workflow before implementing payments. The first paid offer should charge for ongoing value: application preparation capacity, active opportunity monitoring, advanced analytics, and storage/history. Do not charge for basic ownership of a user's profile or for exporting their data.

Introduce billing only after the product measures AI, storage, connector, and support cost per workspace. Entitlements must be enforced server-side and fail safely: users retain read/export access when a paid entitlement expires, while new metered work pauses with a clear explanation.

## Product release gates

The first public beta needs all of the following:

- workspace isolation proven by automated API, worker, and artifact-download tests;
- privacy notice, terms, support contact, export, deletion, and retention behavior published;
- audit history for approvals and external actions;
- backup restore drill completed; and
- metering visible to operators, even before customer billing begins.

## Success signals

The product is ready to broaden when a meaningful share of activated workspaces repeatedly complete the loop from opportunity intake to a prepared or recorded application, return for actions, and report that the evidence and next-action views reduce their effort. Shipping more connectors is not a substitute for those signals.

---

<!-- Source: 01_Product/Personas_and_Use_Cases.md -->

# Personas and Use Cases

## Persona A — Individual Candidate

Needs a single place for opportunities, resumes, applications, recruiter communication, deadlines, and career evidence.

Key use cases:

- paste a job URL and receive a structured opportunity;
- review eligibility and fit;
- generate an evidence-backed resume variant;
- approve and send an email application;
- track application state;
- receive assessment/interview actions;
- monitor follow-up opportunities;
- review analytics.

## Persona B — Career Coach

An invited workspace member who reviews a candidate's pipeline and proposes actions without directly changing verified facts or executing external actions unless the candidate explicitly delegates a permitted action.

## Persona C — University Career Office

Later-stage SaaS customer. Manages many students with strict data isolation, consent-aware delegated access, and limited staff roles.

## Critical use cases

### UC-01 Manual job intake
User provides a URL or job text. KareerOps stores raw source, extracts structured fields, flags uncertainty, deduplicates, and creates an opportunity.

### UC-02 Match evaluation
System runs hard eligibility rules, semantic/skill fit, preference alignment, and confidence calculation. The user can inspect the reasoning.

### UC-03 Resume generation
System selects only permitted claims from the Truth Layer, creates structured resume JSON, compiles a PDF, and stores a generation manifest.

### UC-04 Email application
System drafts an email, attaches the selected resume, asks for approval, sends through Gmail, stores external message/thread identifiers, and records the application.

### UC-05 Recruiter response
Incoming message is correlated to an application, classified, and converted into state changes and action items.

### UC-06 GitHub evidence proposal
A repository change suggests a new capability. The system creates proposed evidence; nothing becomes verified until approval.

### UC-07 Follow-up
If an application has no response after policy-defined time, the system prepares but does not automatically send a follow-up unless a user rule explicitly permits it.

---

<!-- Source: 01_Product/Functional_Requirements.md -->

# Functional Requirements

## Identity and integrations

- FR-001 Authenticate user.
- FR-001a Create a tenant workspace at signup and resolve workspace membership server-side for every request.
- FR-001b Support `OWNER`, `MEMBER`, and `ADVISOR` roles; the candidate remains the default owner of career data and approvals.
- FR-002 Connect/disconnect Gmail through OAuth.
- FR-003 Connect/disconnect GitHub through OAuth or GitHub App.
- FR-004 Store integration permissions and token metadata securely.
- FR-005 Revoke integration access and delete local metadata on request.

## Version 1 Decision Studio

- FR-006 Serve the responsive Decision Studio at `/app`.
- FR-007 Provide independent complete dark and light themes and retain the candidate's local theme preference.
- FR-008 Provide clear empty, loading, and error states for profile, opportunity, evidence, resume, approval, and application workflows.

## Candidate profile and evidence

- FR-010 Create/edit candidate profile.
- FR-011 Store employment, education, skills, projects, certifications, preferences, and evidence.
- FR-012 Version candidate profile.
- FR-013 Distinguish proposed, verified, rejected, and revoked evidence.
- FR-014 Map generated claims to evidence.
- FR-015 Prevent generation of unpermitted claims.

## Opportunities

- FR-020 Ingest manual URLs/text.
- FR-021 Ingest through connectors.
- FR-022 Store raw source snapshot where permitted.
- FR-023 Normalize opportunity data.
- FR-024 Detect duplicates.
- FR-025 Track source, freshness, published date, expiry, and application method.
- FR-026 Support jobs, internships, trainee programs, training, scholarships, certifications, assessments, and government opportunities.
- FR-027 Record source type, import permission basis, source URL, and capture time; reject connector work that lacks an approved source policy.

## Matching

- FR-030 Evaluate hard eligibility rules.
- FR-031 Calculate technical/role fit.
- FR-032 Calculate preference alignment.
- FR-033 Produce confidence values.
- FR-034 Explain strong, partial, missing, and uncertain areas.
- FR-035 Store scoring inputs and scoring version.

## Action and approval

- FR-040 Generate prioritized action items.
- FR-041 Support due dates and urgency.
- FR-042 Create reusable approval requests.
- FR-043 Preserve approval history.
- FR-044 Prevent expired/revoked approvals from executing side effects.

## Resumes

- FR-050 Manage resume variants.
- FR-051 Generate structured resume JSON.
- FR-052 Compile through isolated LaTeX worker.
- FR-053 Version generated resumes.
- FR-054 Show evidence behind generated bullets.
- FR-055 Restore previous versions.

## Applications

- FR-060 Prepare application packages.
- FR-061 Record external/manual applications.
- FR-062 Send approved email applications.
- FR-063 Track a formal application state machine.
- FR-064 Store application state history.
- FR-065 Prevent accidental duplicate applications according to configurable policy.

## Communications

- FR-070 Store recruiter/contact records.
- FR-071 Correlate email threads with applications.
- FR-072 Classify recruiter messages.
- FR-073 Extract deadlines and requested actions.
- FR-074 Suggest replies subject to approval.

## Analytics

- FR-080 Track funnel metrics.
- FR-081 Compare resume variants and sources.
- FR-082 Track time-to-response and stage conversion.
- FR-083 Track AI costs and correction rates.
- FR-084 Meter workspace usage required for capacity, abuse prevention, and future entitlements.

---

<!-- Source: 01_Product/Non_Functional_Requirements.md -->

# Non-Functional Requirements

## Reliability

- Event consumers must be idempotent.
- External side effects require idempotency keys where supported.
- Critical producer-side event publication uses transactional outbox.
- Consumers use inbox/deduplication records.
- Failed messages are retried then dead-lettered.

## Performance targets for portfolio deployment

- Typical read APIs: p95 < 500 ms excluding external providers.
- Dashboard read model: p95 < 300 ms.
- Job extraction async completion: target < 30 s under normal provider conditions.
- Resume compilation: target < 20 s.

## Security

- TLS in transit.
- Encrypted secrets and OAuth refresh tokens.
- Least-privilege scopes.
- Audit log for important mutations and external actions.
- Sandboxed LaTeX compilation.
- No secrets in logs.
- Tenant isolation is enforced in server-side authorization, database queries, background jobs, object storage access, and signed-download issuance.
- Privileged support access is time-bounded, audited, and limited to the minimum necessary data.

## Privacy

- User can export and delete core profile data.
- User can disconnect integrations and revoke local token storage.
- Retention policy is documented per data category.
- Public SaaS release has published Terms, Privacy Policy, subprocessor inventory, and a support contact.

## Maintainability

- Service contracts are versioned.
- ADRs document significant technical decisions.
- Structured logging, metrics, and tracing are standard.
- Every production service has health/readiness endpoints.

## Cost

Initial deployment must support a low-cost one-member-workspace mode. Managed Kubernetes is not required for the first hosted version.

---

<!-- Source: 01_Product/MVP_Scope_and_Roadmap.md -->

# MVP Scope and Roadmap

## Version 1 implementation state

The local Version 1 flow is implemented: manual opportunity → explainable fit → action → Jake ATS resume source → candidate approval → application record. The Decision Studio provides this flow at `/app` with separate complete dark and light themes. Async records and the resume worker boundary are also implemented; external connectors and public SaaS operations remain later milestones.

## MVP 0 — Foundation

Deliverables:

- monorepo/repository layout;
- local Docker Compose;
- SQL Server migrations;
- identity/auth baseline;
- tenant workspace and membership baseline;
- shared event envelope;
- observability baseline;
- CI lint/test/build.

## MVP 1 — Complete vertical slice

Flow:

`Manual Job → Normalize → Match → Action → Prepare → Approval → Application Record`

Build:

- candidate profile;
- evidence records;
- manual job intake;
- AI extraction;
- deterministic eligibility;
- basic fit scoring;
- opportunity UI;
- action items;
- application state machine;
- workspace isolation tests and usage metering baseline.

## MVP 2 — Async architecture

- RabbitMQ;
- transactional outbox/inbox;
- idempotent consumers;
- DLQ/retry policies;
- event history.

## MVP 3 — Resume system

- resume variants;
- claim policies;
- generation manifest;
- LaTeX worker;
- object storage;
- resume versioning.

## MVP 4 — Gmail

- OAuth;
- email draft and approval;
- send flow;
- thread correlation;
- recruiter classification;
- follow-up actions.

## MVP 5 — GitHub evidence

- webhook/OAuth;
- repository analyzer;
- evidence proposals;
- approval flow.

## MVP 6 — Connectors and analytics

- Apify and selected public sources;
- government/training/SAP connectors;
- funnel analytics;
- dashboard projections.

## MVP 7 — Cloud/DevOps showcase

- Terraform;
- staging/production environments;
- Kubernetes/Helm deployment target;
- OpenTelemetry/Grafana/Prometheus/Loki;
- autoscaling demonstrations.

## SaaS expansion

The hosted product is tenant-scoped from its first release. After the candidate product is stable, add:

- tenant model;
- plans/quotas;
- billing;
- onboarding;
- tenant-scoped secrets;
- admin/support tools;
- abuse controls;
- terms/privacy/compliance workflows.

---

<!-- Source: 01_Product/Production_Launch_Decisions.md -->

# Production launch decisions

## Product shape

Build a responsive web application first. The main workflows—reading job details, comparing requirements, editing evidence, reviewing resumes, and approving applications—benefit from a full screen and keyboard. Make the approval inbox, deadlines, and application status easy to use on a phone. Add installability and web push only after people use those mobile workflows. Consider native iOS/Android apps when repeated user behavior shows a need for mobile-specific capabilities that the web experience cannot satisfy. The first hosted release remains a tenant-scoped SaaS: every signup creates a one-member workspace.

## First useful release

For the first release, a user can:

1. create a profile with verified evidence;
2. paste job text or a URL and correct the extracted details;
3. see hard eligibility, fit, uncertainty, and the evidence for each conclusion;
4. prepare and edit a truthful application package;
5. approve the package and record an application completed outside KareerOps;
6. see the next action and its deadline.

Manual entry and correction are permanent fallbacks when a source blocks extraction or an AI result is wrong. External sending, inbox reading, broad crawling, and multi-tenant billing come after this loop works reliably.

## Early architecture

Keep the documented domain and ownership boundaries, but begin with a co-deployed core API, web app, and background worker where slow work requires it. Use SQL Server 2025 as the system of record and vector store, and S3 for generated files. Preserve each logical service's module boundary, contracts, migrations, and owner context so a deployment split does not become a rewrite. Add Python, RabbitMQ, Redis, and separate runtime services when a measured requirement justifies each one. Preserve idempotent commands and audit records from the start so the deployment can evolve safely.

## Production release gates

- Authentication and authorization protect every user-owned record and artifact.
- Users can inspect and correct AI extraction and generated claims before use.
- External actions require a current, specific approval and have duplicate-send protection.
- Production has HTTPS, secret management, request limits, structured error logging, and health checks.
- Database and artifact backups have been restored successfully in a test environment.
- Users can export and delete their data; retention and provider use are documented.
- Basic end-to-end checks cover intake, correction, matching, approval, and application recording.

## Validation and mobile decision

Test the complete loop with a small group of target candidates before broad connector work. Record time from job intake to a usable application package, corrections needed per package, and whether users return to act on suggested next steps. Ask which steps they actually perform on a phone. Build native apps only if those observations show a repeated need beyond a responsive web app.

## AWS credit window

Treat the remaining AWS credit period as a launch runway rather than a permanent hosting plan. Before deployment, check the account's actual credit balance, expiry, eligible services, region, and paid/free plan status. Estimate the entire monthly system, including database, compute, storage, network, logs, and AI provider costs. Set billing alerts and review costs weekly. Favor a small deployable footprint; defer EKS and continuously running services that do not support the first release. Keep deployment and backup/restore instructions portable so the product can continue after credits expire.

---

<!-- Source: 02_Architecture/System_Architecture.md -->

# System Architecture

## Logical services

Start with seven primary logical services plus workers. They may share one SQL Server 2025 instance and may initially be co-deployed, while maintaining strict module and schema ownership. This is a tenant-scoped SaaS from the first hosted release.

1. **Gateway/BFF (.NET)** — auth validation, tenant/workspace resolution, request aggregation, rate limits.
2. **Profile & Evidence Service (.NET)** — profile, evidence, claims, verification, preferences.
3. **Opportunity Service (.NET)** — opportunities, companies, source metadata, deduplication.
4. **Application & Workflow Service (.NET)** — applications, action items, approvals, state transitions.
5. **Communication Service (.NET)** — contacts, email correlation, outbound communication records.
6. **Intelligence Service (Python/FastAPI)** — extraction, classification, matching assistance, generation, AI gateway.
7. **Connector Service (Python)** — approved source adapters, import orchestration, source-policy enforcement, and manual-import support.
8. **Usage & Entitlements Module (.NET)** — usage ledger, quotas, plan checks, and later billing-provider integration.

Workers:

- LaTeX worker;
- email webhook/polling worker;
- GitHub webhook/analyzer worker;
- outbox publishers;
- projection builders.

## Shared infrastructure

- SQL Server 2025 with native vector support;
- RabbitMQ;
- Redis;
- S3/MinIO object storage;
- OpenTelemetry Collector;
- Prometheus/Grafana/Loki;
- secret manager in hosted environments.
- tenant-scoped authorization policy layer and usage ledger.

## Key architectural rule

Services own data logically. A service must not treat another service's tables as an internal API. Every request and asynchronous job validates tenant and owner context before reading data or causing a side effect.

## Primary asynchronous flows

- opportunity discovery and normalization;
- AI extraction;
- matching;
- resume generation;
- communication processing;
- GitHub evidence proposals;
- dashboard projection updates;
- notifications.

## Primary synchronous flows

- user-facing CRUD;
- approvals;
- view/query APIs;
- explicit preparation commands where immediate validation is needed.

---

<!-- Source: 02_Architecture/Service_Boundaries.md -->

# Service Boundaries and Ownership

| Domain | Owns | Must not own |
|---|---|---|
| Identity | users, tenants, memberships, sessions, auth metadata | career profile business data |
| Profile | candidate profile, evidence, claims, preferences | applications |
| Opportunity | opportunities, companies, sources, dedup | user profile facts |
| Application/Workflow | applications, state history, actions, approvals | raw mailbox |
| Communication | contacts, threads, messages metadata, send records | application state truth |
| Intelligence | AI runs, prompt/model metadata, extraction results | canonical business entities |
| Connector | source adapters, crawl runs, raw intake | normalized opportunity truth |
| Audit | immutable audit records | domain workflows |
| Billing/Usage | entitlements, usage ledger, billing-provider references | payment-provider data beyond necessary references |

## Boundary interaction rules

- Canonical entities live in one domain only.
- Cross-domain data required for high-volume reads should use projections.
- Commands that cause external side effects require a validated approval token/reference unless policy says otherwise.
- Events contain stable identifiers and necessary facts, not entire database rows.
- Every owned aggregate, command, event, artifact, AI run, and background job has `tenant_id`; candidate-owned data also has `owner_user_id`. The resume compilation job is persisted in the resume schema and executed in a separate worker container.
- A service resolves tenant membership from authenticated identity and never trusts a tenant identifier supplied by the browser as authorization.

---

<!-- Source: 02_Architecture/Domain_Model.md -->

# Domain Model

## Core aggregates

### TenantWorkspace
The commercial and authorization boundary. It has a plan, status, usage policy, and one or more members. A newly registered candidate receives a one-member workspace.

### WorkspaceMembership
Defines the actor's role within a tenant: `OWNER`, `MEMBER`, `ADVISOR`, or future scoped institutional roles. It grants access; it does not transfer ownership of candidate facts or external credentials.

### CandidateProfile
Contains identity-independent professional information and references versioned evidence. It belongs to a tenant and has a primary owner user.

### Evidence
A source-backed statement or artifact that may support one or more claims.

### Claim
A normalized professional assertion such as `skill: Terraform` or `employment duration: X`.

### Opportunity
A normalized career opportunity independent of source.

### MatchAssessment
Versioned eligibility, fit, preference alignment, confidence, and explanation.

### Application
A user's attempt to pursue an opportunity, governed by a state machine.

### ActionItem
A prioritized item the user should review or complete.

### ApprovalRequest
A generic human-in-the-loop gate for side effects or factual changes.

### ResumeVariant / ResumeVersion
A named strategy and its immutable generated artifacts.

### CommunicationThread
A recruiter/application-related conversation reference and metadata.

### IntegrationConnection
OAuth/provider connection metadata and permissions.

### UsageLedger
An append-only record of metered work such as AI runs, artifact storage, connector calls, and background processing. It supports quotas, abuse controls, and future billing without making the billing provider the source of truth.

## Important enums

Evidence status:
`PROPOSED | VERIFIED | REJECTED | REVOKED`

Knowledge status:
`KNOWN | INFERRED | UNCERTAIN | UNKNOWN`

Approval status:
`PENDING | APPROVED | REJECTED | EXPIRED | CANCELLED | EXECUTED`

Application status:
`DISCOVERED | MATCHED | SHORTLISTED | PREPARED | AWAITING_APPROVAL | APPLIED | SCREENING | ASSESSMENT | INTERVIEW | OFFER | REJECTED | WITHDRAWN | CLOSED`

Action status:
`OPEN | IN_PROGRESS | COMPLETED | DISMISSED | EXPIRED`

Workspace role:
`OWNER | MEMBER | ADVISOR | SUPPORT_READONLY`

---

<!-- Source: 02_Architecture/Data_Architecture.md -->

# Data Architecture

## Initial physical topology

Use one SQL Server 2025 instance for cost control, with logical schemas:

- `identity`
- `billing`
- `profile`
- `opportunity`
- `application`
- `communication`
- `workflow`
- `ai`
- `audit`
- `readmodel`

## Tenant-first ownership fields

Every tenant-owned aggregate includes `tenant_id`; candidate-owned aggregates also include `owner_user_id`. The first hosted deployment creates a one-member tenant workspace for each account. Authorization is enforced by tenant-aware repositories and policies from the first migration.

Do not add `tenant_id` to a small lookup table only when ownership is safely derivable from a tenant-scoped parent and the table cannot be independently queried or mutated.

## Data categories

### Canonical relational data
SQL Server 2025.

### Semantic vectors
SQL Server 2025 native `VECTOR` columns and vector functions. Measure recall, latency, and query cost before enabling approximate vector search features in production.

### Short-lived cache and locks
Redis.

### Binary artifacts
S3/MinIO: resume PDFs and permitted source snapshots. Keys include tenant and owner namespaces; downloads use short-lived, tenant-authorized URLs.

### Event transport
RabbitMQ. RabbitMQ is not the system of record.

## Migration policy

- EF Core SQL Server migrations for .NET-owned schemas.
- Alembic only for Python-owned persistence if required; it must target an explicitly owned SQL Server schema or independent store.
- Never allow two services to manage the same table migration history.

---

<!-- Source: 02_Architecture/Event_Driven_Architecture.md -->

# Event-Driven Architecture

## Principles

- Events describe completed facts.
- Commands request work.
- Event contracts are versioned.
- Delivery is assumed at-least-once.
- Consumers are idempotent.
- Domain writes and event publication use the transactional outbox pattern.

## Standard event envelope

```json
{
  "eventId": "uuid",
  "eventType": "kareerops.application.submitted.v1",
  "eventVersion": 1,
  "occurredAt": "ISO-8601",
  "producer": "application-service",
  "correlationId": "uuid",
  "causationId": "uuid-or-null",
  "tenantId": "uuid",
  "ownerUserId": "uuid",
  "payload": {}
}
```

## Outbox

A domain transaction writes both the state change and an outbox record. A publisher later forwards the event to RabbitMQ and marks it published. The current SQL Server implementation persists the outbox record and exposes the delivery state needed by that publisher.

## Inbox/idempotency

Consumers persist processed `eventId` values or use idempotency keys appropriate to the consumer. Duplicate events return success without repeating the side effect. The inbox uniqueness key is `(consumerName, eventId)`.

Consumers validate that the event's tenant context is present and authorize any credential or artifact access against that context before work begins.

## Retry policy

Use bounded exponential backoff with deterministic jitter. The shared policy retries four times and dead-letters the fifth failure; permanent failures can be dead-lettered immediately by the adapter.

## Dead letters

Every critical queue has a dead-letter path and operational dashboard. Dead-lettering creates a high-priority operational action when user work may be blocked.

---

<!-- Source: 02_Architecture/Workflow_and_State_Machines.md -->

# Workflow and State Machines

## Application state machine

Typical forward flow:

`DISCOVERED → MATCHED → SHORTLISTED → PREPARED → AWAITING_APPROVAL → APPLIED → SCREENING → ASSESSMENT → INTERVIEW → OFFER`

Terminal/alternate states:

`REJECTED | WITHDRAWN | CLOSED`

Every transition stores:

- previous state;
- new state;
- reason;
- source (`USER`, `EMAIL_AGENT`, `SYSTEM_RULE`, `IMPORT`);
- actor;
- correlation/event id;
- timestamp.

For actions initiated by a workspace member, history also records tenant and membership role. An advisor may propose or comment according to policy, but cannot silently approve a candidate-owned factual change or external action.

## Approval state machine

`PENDING → APPROVED → EXECUTED`

Alternatives:

`PENDING → REJECTED`

`PENDING → EXPIRED`

`APPROVED → CANCELLED` if execution is not yet performed and policy permits revocation.

## Evidence state machine

`PROPOSED → VERIFIED`

or

`PROPOSED → REJECTED`

Verified evidence may later become `REVOKED` but should remain in history.

## Action lifecycle

`OPEN → IN_PROGRESS → COMPLETED`

or

`OPEN → DISMISSED/EXPIRED`

Actions may be regenerated if the underlying condition remains unresolved.

---

<!-- Source: 02_Architecture/Deployment_Architecture.md -->

# Deployment Architecture

## Local

Docker Compose starts the SQL Server 2025 system of record. The `app` profile builds and starts the co-deployed Core API and Decision Studio; the `worker` profile adds the isolated resume compiler and named PDF artifact volume. The API profile has a local Development identity path and a separate Production environment template that requires Cognito bearer authentication. Gateway, broker, Redis, MinIO, and observability services are added when their phases are implemented; they are not prerequisites for the verified vertical slice.

## Portfolio hosted deployment

Prefer cost control:

### AWS option
Use a single region and separate `staging` and `production` accounts or clearly isolated environments. Start with ECS/Fargate for the co-deployed web/API/worker units, Amazon RDS for SQL Server 2025, S3, Secrets Manager, CloudWatch, and an HTTPS load balancer or CloudFront path as appropriate. Run RabbitMQ, Redis, and separate workers only when the workload needs them. Avoid a NAT gateway and EKS during the credit-limited period unless their benefit is measured and budgeted.

### Azure option
Container Apps + Azure SQL Database/Managed Instance with SQL Server 2025 vector capability + Blob Storage + Key Vault + Azure Monitor.

## Kubernetes target

Maintain Kubernetes manifests/Helm as a demonstrable production target. Move the live environment to EKS/AKS only when scale, learning goals, or budget justify it.

## Environment separation

`dev`, `staging`, `prod` with separate secrets and databases. Do not share production OAuth credentials or data with local development.

## SaaS operational baseline

Production has a custom domain, HTTPS, backup retention, tested restore steps, health checks, request limits, a minimal on-call contact, cost alerts, and tenant-safe log redaction before accepting external users.

---

<!-- Source: 03_AI/Truth_Layer_and_Provenance.md -->

# Truth Layer and Evidence Provenance

## Purpose

The Truth Layer is the most important trust boundary in KareerOps. AI never receives permission to invent candidate facts.

## Data model

### Evidence
- id
- type
- source
- source_reference
- description
- status
- captured_at
- valid_from / valid_to
- metadata

### Claim
- id
- tenant_id / owner_user_id
- claim_type
- subject
- normalized_value
- status
- confidence

### ClaimEvidence
Many-to-many mapping between claims and evidence.

### Verification
Stores approver, method, timestamp, notes, and revocation history.

### GeneratedClaim
Stores exact wording used in a generated artifact and references the underlying claims.

### GenerationManifest
Stores artifact id, profile version, opportunity id, model/prompt versions, source claim ids, and timestamp.

## Claim policy examples

Employment duration must derive from verified date records.

Certification claims require verified certificate/manual record.

Technical skill claims may be supported by approved project evidence, approved employment evidence, verified certification, or manually approved candidate statement.

## Enforcement model

The Resume Agent does not decide whether a claim is permitted. It requests an allowlist from the Truth Layer, then generates only from that allowlist.

## User experience

Every generated resume bullet should support `View Evidence`, showing the facts and sources that allowed the sentence.

Claims and evidence may be visible to an advisor only through a workspace policy. A delegated viewer cannot verify, revoke, or use a claim in an external action unless a separately recorded candidate approval allows it.

---

<!-- Source: 03_AI/AI_Agent_Architecture.md -->

# AI Agent Architecture

## Specialized agents

### Job Analysis Agent
Extracts role, seniority, skills, experience, education, application method, location, and explicit eligibility requirements.

### Match Explanation Agent
Explains deterministic and semantic match results. It does not override hard rules.

### Resume Agent
Selects and rewrites only approved claims.

### Outreach Agent
Drafts recruiter/application communication from job + profile context.

### Inbox Agent
Classifies recruiter messages, extracts requested actions/deadlines, and proposes state transitions.

### Repository Evidence Agent
Analyzes repository changes and proposes evidence. It cannot auto-verify.

## Structured output

Every agent returns validated schema output. Invalid model output is rejected or repaired through a bounded strategy.

External job text, email content, repository content, and connector payloads are untrusted data. They cannot change system instructions, select tools, access another workspace, or authorize an external action.

## Confidence model

Extraction fields may contain:

- `value`
- `knowledgeStatus`
- `confidence`
- `evidenceTextReference` when legally/technically appropriate.

## Deterministic precedence

Rules engine output wins over LLM preference when a requirement is explicitly machine-evaluable.

## Tenant and data controls

AI context is assembled only from records authorized for the current tenant and owner. Prompts use the minimum necessary source content, redact unnecessary personal data, and declare the provider's data-handling mode. The model gateway records the tenant-scoped AI run, but never treats model output as a permission to change facts or execute an action.

---

<!-- Source: 03_AI/AI_Governance_and_Evaluation.md -->

# AI Governance and Evaluation

## AI run record

Store:

- use case;
- provider/model;
- prompt version;
- schema version;
- token counts;
- latency;
- cost estimate;
- success/failure;
- correction signal where available.
- tenant and owner context;
- source-data classification and redaction outcome.

## Evaluation suites

Maintain datasets for:

1. job classification;
2. skill extraction;
3. experience requirement extraction;
4. eligibility concern extraction;
5. recruiter email classification;
6. resume factual-grounding checks;
7. duplicate/semantic similarity thresholds.

## Release gate

Prompt/model changes must not ship if they materially reduce:

- schema-valid output rate;
- factual grounding;
- critical requirement recall;
- classification precision for high-impact categories.

## Hallucination policy

A fabricated candidate fact is a critical severity defect.

## Human correction loop

User edits can be captured as evaluation examples, but should not silently retrain or modify canonical evidence.

## Provider controls

Before a provider is enabled for production, document where it processes data, retention/training terms, available privacy controls, and the data classes it may receive. Production prompts use the minimum necessary candidate and opportunity data. Customer content is never used to train KareerOps models without separate, explicit consent and a documented legal basis.

---

<!-- Source: 03_AI/Prompt_and_Model_Management.md -->

# Prompt and Model Management

## Model gateway

All LLM calls pass through one internal gateway abstraction.

Responsibilities:

- provider routing;
- model selection;
- retry/timeout;
- token/cost tracking;
- structured-output validation;
- fallback policy;
- tracing;
- safety filters;
- quota enforcement.
- tenant and data-class policy enforcement.

## Prompt registry

Suggested structure:

```text
prompts/
  job-analysis/v1.yaml
  match-explanation/v1.yaml
  resume/v1.yaml
  outreach/v1.yaml
  inbox-classification/v1.yaml
```

Every AI result stores the prompt version.

## Model-selection policy

- deterministic code for exact rules;
- embeddings for semantic retrieval/similarity;
- inexpensive model for extraction/classification when sufficient;
- stronger model for complex generation only when quality warrants the cost.

## Reproducibility

Generated artifacts store a generation manifest so the system can explain what profile version, evidence, prompt, and model produced them.

Prompt templates must treat imported content as data, prohibit tool/action instructions from that content, and specify the output schema and permitted evidence set explicitly.

---

<!-- Source: 04_Contracts/API_Contract.md -->

# API Contract Guidelines

## General

- REST/JSON for user-facing synchronous APIs.
- `/api/v1/...` versioning.
- RFC 7807-style problem details for errors.
- Cursor pagination for feeds.
- Idempotency keys for user actions that can trigger external side effects.
- Authentication resolves tenant and membership server-side; clients may select only from memberships they hold.
- Every response and problem detail includes a trace identifier. Authorization failures must not disclose whether a cross-tenant resource exists.

## Representative endpoints

### Profile

`GET /api/v1/profile/current`

`PUT /api/v1/profile/current`

`GET /api/v1/evidence`

`POST /api/v1/evidence`

`POST /api/v1/evidence/{id}/verify`

`POST /api/v1/evidence/{id}/revoke`

`GET /api/v1/claims`

`POST /api/v1/claims`

`POST /api/v1/claims/{id}/verify`

`POST /api/v1/claims/{id}/revoke`

Evidence and claim verification/revocation require a reason. The server records the acting user, reason, action, and timestamp in the Truth Layer audit trail.

### Workspace

`GET /api/v1/workspaces/current`

`GET /api/v1/workspaces/current/members`

`POST /api/v1/workspaces/current/invitations`

### Opportunities

`POST /api/v1/opportunities/manual`

`PUT /api/v1/opportunities/{id}`

`POST /api/v1/opportunities/import-url`

`GET /api/v1/opportunities`

`GET /api/v1/opportunities/{id}`

`POST /api/v1/opportunities/{id}/match`

`GET /api/v1/opportunities/{id}/assessments`

`POST /api/v1/opportunities/{id}/match` creates an immediate deterministic assessment from current verified skill evidence. The response includes the scoring version, score, confidence, eligibility-review state, and human-readable explanations. Assessment input snapshots are retained server-side for reproducibility.

### Actions and approvals

`GET /api/v1/actions`

`POST /api/v1/actions/{id}/complete`

The action feed is tenant- and owner-scoped. Completing an already completed action is idempotent; dismissed or expired actions return `409`.

`GET /api/v1/approvals`

`POST /api/v1/approvals/{id}/approve`

`POST /api/v1/approvals/{id}/reject`

Approval requests are candidate-owned. Approval and execution use an expected-state conditional update; an already decided, expired, or competing request returns `409`. Each decision is retained as immutable history.

### Applications

`POST /api/v1/opportunities/{id}/prepare-application`

`GET /api/v1/applications/{id}`

`POST /api/v1/applications/{id}/transition`

Preparing an application creates `AwaitingApproval` state and a seven-day `SubmitApplication` approval bound to the application, current opportunity version, and selected immutable resume version. `Applied` can be recorded only when that exact approval is current and approved. This API records a candidate's manual external submission; it does not automate a third-party application submission.

### Resumes

`GET /api/v1/resumes/variants`

`POST /api/v1/resumes/variants`

`POST /api/v1/resumes/variants/{id}/generate`

`GET /api/v1/resumes/versions/{id}/manifest`

The generation response is an immutable LaTeX source artifact and manifest. It contains only claims with current verified evidence at generation time; every rendered claim links to the supporting evidence identifiers. PDF compilation runs later in an isolated worker.

### Usage

`GET /api/v1/workspaces/current/usage`

### Notifications

`GET /api/v1/notifications?unreadOnly=true`

`GET /api/v1/notifications/unread-count`

`POST /api/v1/notifications/{id}/read`

Notifications are tenant and owner scoped. A notification request is durable before delivery and may be retried by a worker; marking it read is idempotent. The in-app response contains only the minimum action context and never includes raw source or profile content.

## Error example

```json
{
  "type": "https://kareerops.dev/problems/claim-not-verified",
  "title": "Claim is not verified",
  "status": 409,
  "detail": "Terraform cannot be used in this resume because no approved evidence supports it.",
  "traceId": "..."
}
```

---

<!-- Source: 04_Contracts/Event_Catalog.md -->

# Event Catalog

## Opportunity

- `kareerops.opportunity.discovered.v1`
- `kareerops.opportunity.normalized.v1`
- `kareerops.opportunity.duplicate-detected.v1`
- `kareerops.opportunity.match-requested.v1`
- `kareerops.opportunity.matched.v1`

## Profile / evidence

- `kareerops.profile.updated.v1`
- `kareerops.evidence.proposed.v1`
- `kareerops.evidence.verified.v1`
- `kareerops.evidence.revoked.v1`

## Identity / workspace

- `kareerops.workspace.created.v1`
- `kareerops.workspace.member-added.v1`
- `kareerops.workspace.member-removed.v1`

## Usage

- `kareerops.usage.recorded.v1`
- `kareerops.entitlement.changed.v1`

## Resume

- `kareerops.resume.generation-requested.v1`
- `kareerops.resume.compilation-requested.v1`
- `kareerops.resume.generated.v1`
- `kareerops.resume.compiled.v1`
- `kareerops.resume.generation-failed.v1`

## Application

- `kareerops.application.prepared.v1`
- `kareerops.application.approval-requested.v1`
- `kareerops.application.submitted.v1`
- `kareerops.application.stage-changed.v1`

## Communication

- `kareerops.communication.email-received.v1`
- `kareerops.communication.email-classified.v1`
- `kareerops.communication.email-send-requested.v1`
- `kareerops.communication.email-sent.v1`

## GitHub

- `kareerops.github.repository-updated.v1`
- `kareerops.github.evidence-proposal-created.v1`

## Workflow

- `kareerops.action.created.v1`
- `kareerops.action.completed.v1`
- `kareerops.approval.created.v1`
- `kareerops.approval.approved.v1`
- `kareerops.approval.rejected.v1`
- `kareerops.approval.expired.v1`
- `kareerops.notification.requested.v1`

---

<!-- Source: 04_Contracts/Event_Envelope.md -->

# Event Envelope Standard

All domain events use a standard envelope.

Required metadata:

- `eventId`
- `eventType`
- `eventVersion`
- `occurredAt`
- `producer`
- `correlationId`
- `causationId`
- `tenantId`
- `ownerUserId`
- `payload`

Rules:

1. Event names are immutable once published.
2. Breaking payload changes require a new event version.
3. Consumers ignore unknown additive fields.
4. Correlation IDs flow across HTTP, queues, logs, traces, and AI run records.
5. Sensitive data should not be placed on events unless required by consumers.
6. Consumers reject or dead-letter events missing tenant context; no consumer may infer a tenant from untrusted payload data.

## Durable delivery records

The Core API stores the envelope in `workflow.outbox_messages` in the same transaction as the domain write. Consumers record `(consumerName, eventId)` in `workflow.inbox_messages` before applying a side effect, so a redelivered event is acknowledged without repeating work. `AsyncDeliveryPolicy` schedules bounded retries and moves the fifth failure to `DeadLettered`.

---

<!-- Source: 05_Security/Security_Threat_Model.md -->

# Security Threat Model

## Sensitive assets

- OAuth refresh/access tokens;
- resume and profile PII;
- recruiter communication;
- email addresses and phone numbers;
- generated application artifacts;
- provider API keys;
- audit logs;
- private repository metadata.

## Threats and controls

### Token theft
Controls: encrypted storage, secret manager/KMS, least privilege, no token logging, rotation/revocation support.

### Cross-tenant data exposure
Controls: server-side workspace resolution, tenant-aware repository policies, query and artifact-download tests, integration isolation, tenant context in jobs/events, and audited support access.

### Account takeover and invitation abuse
Controls: modern identity provider/session controls, MFA where supported, verification of invitation acceptance, rate limits, audit logs, secure recovery flows, and suspicious-activity alerts.

### Prompt injection from job/email/web content
Controls: treat external text as untrusted data, strict tool permissions, schema validation, no model authority to execute external actions, approval gates.

### Malicious LaTeX content
Controls: fixed templates, escaping, no shell escape, isolated container, readonly filesystem where possible, CPU/memory/time limits.

### SSRF from URL imports
Controls: URL allow/deny policy, DNS/IP validation, block private/link-local ranges, fetch through controlled connector service.

### Webhook spoofing
Controls: signature verification, replay protection, timestamp checks.

### Duplicate external side effects
Controls: idempotency keys, send records, transactional outbox.

### Sensitive logs
Controls: structured redaction policy, field allowlists, secret scanners.

### Source-policy breach
Controls: connector registry with owner, permission basis, terms-review date, rate limits, kill switch, and manual import fallback. No unofficial scraping or auto-submission on Indeed or LinkedIn.

## Security review trigger

A review is required when adding a new OAuth scope, external side effect, public webhook, file parser/compiler, tenant boundary, or billing flow.

---

<!-- Source: 05_Security/Privacy_and_Data_Retention.md -->

# Privacy and Data Retention

## Data minimization

Store only data required for product functionality. Prefer references and metadata over complete copies of external mailbox/repository content where possible.

## Suggested retention categories

- Profile/evidence: until user deletes or revokes.
- Generated resumes: until deleted by user; keep version metadata as configured.
- Email metadata: configurable; do not retain unrelated mailbox content.
- OAuth credentials: until disconnect/revocation.
- AI request logs: redact PII where possible and use shorter retention.
- Audit events: longer retention, but avoid unnecessary message bodies.

## User controls

- export profile;
- delete profile;
- delete generated resumes;
- disconnect integrations;
- delete stored email metadata;
- revoke evidence;
- revoke AI access to selected data classes where feasible.

## SaaS controls

Each workspace can identify its owner and authorized members. Access changes take effect promptly for interactive APIs, artifact downloads, and queued work. Account and workspace deletion use a documented lifecycle: verify the request, revoke integrations, make data inaccessible, complete deletion according to the published retention schedule, and record the outcome without retaining unnecessary content.

## SaaS readiness

Before public SaaS launch, publish clear Terms, Privacy Policy, subprocessors/providers list, retention policy, account deletion process, and a privacy contact. Record where each AI and integration provider processes data and what customer content it receives.

---

<!-- Source: 05_Security/OAuth_Integrations.md -->

# OAuth Integration Design

## Principles

- Never collect provider passwords.
- Request the smallest scope that enables the feature.
- Store encrypted refresh tokens only when long-lived access is required.
- Keep token metadata separate from business-domain records.
- Disconnecting an integration revokes local authorization immediately and provider authorization when supported.
- Connection records carry `tenant_id`, `owner_user_id`, granted scopes, provider account identifier, consent time, and last successful use; credentials are never shared across tenants.

## Gmail

Initial scopes should focus only on features implemented: send approved messages and read/correlate recruitment-related messages if the product truly needs inbox access. A public Gmail integration requires a production OAuth review plan before launch; do not request broader mailbox access for convenience.

## GitHub

Prefer GitHub App permissions for production SaaS where practical because permissions can be narrowly scoped to repositories and events.

## Callback security

- PKCE where applicable;
- state validation;
- exact redirect URI registration;
- secure cookies/session binding;
- no credentials in query-string logs.
- callback session bound to tenant and initiating user.

---

<!-- Source: 06_Engineering/Repository_Structure.md -->

# Repository Structure

```text
kareerops/
  services/
    core-api/
      wwwroot/app/          # Version 1 Decision Studio
    resume-compiler/
    gateway/
    profile-service/
    opportunity-service/
    application-service/
    communication-service/
    intelligence-service/
    connector-service/
    usage-entitlements/
  workers/
    latex-worker/
    email-worker/
    github-worker/
    projection-worker/
  packages/
    contracts/
    event-schemas/
    shared-kernel/
    observability/
  prompts/
  infra/
    docker/
    terraform/
    helm/
    kubernetes/
  observability/
  tests/
    integration/
    contract/
    e2e/
    ai-evals/
  Docs/
  .github/workflows/
```

## Shared-kernel rule

Share only infrastructure primitives and stable contracts. Do not create one giant shared domain package that couples every service.

## Deployment rule

The directory names express logical ownership. Early production may package compatible .NET modules in one API deployment and workers in one worker deployment. Splitting a module into its own service requires preserving the same API/event contracts, schema ownership, tenant checks, and observability.

## Version 1 implementation map

- `services/core-api/wwwroot/app/` contains the responsive Decision Studio, its complete dark/light themes, and its API client.
- `services/core-api/` contains the co-deployed .NET 10 API, authorization boundary, migrations, and static host.
- `services/resume-compiler/` contains the isolated TeX worker boundary.
- `docker-compose.yml` provides local SQL Server and the opt-in `app` and `worker` profiles.

---

<!-- Source: 06_Engineering/Coding_Standards.md -->

# Coding Standards

## General

- Explicit domain names over abbreviations.
- UTC timestamps internally.
- UUID/ULID identifiers consistently.
- No business decisions hidden in controllers.
- No direct external provider calls from domain entities.
- Every side-effecting command is traceable.
- Tenant and owner context are required at service, repository, job, event, artifact, and audit boundaries; never accept them as authorization from a client payload.

## .NET

- Nullable reference types enabled.
- Async I/O.
- Dependency injection via interfaces at external boundaries.
- FluentValidation or equivalent at API boundaries.
- EF Core configurations kept explicit.
- Use result/problem details patterns consistently.

## Python

- Type hints required for public interfaces.
- Pydantic schemas at service boundaries.
- Ruff/Black-equivalent formatting/linting policy.
- Async clients for external I/O when justified.

## API

- Validate all external input.
- Pagination on unbounded collections.
- No provider-specific response leaked directly to frontend.

---

<!-- Source: 06_Engineering/RESUME_TEMPLATE_AND_ATS_POLICY.md -->

# Resume Template and ATS Policy

## Default template

`jakes-ats-v1` is the only first-release template. It is an MIT-licensed derivative of [Jake's Resume](https://github.com/jakegut/resume), with attribution and the license notice committed with the source.

Do not replace this template with a marketplace theme or a generic visual builder. Its visual standard is concise, editorial, and professional: a strong name header, calm section hierarchy, compact spacing, and simple bullets.

## Parser-safe source rules

- one reading order and one text column for generated content;
- standard text headings: Professional Summary, Technical Skills, Experience, Projects, Education, Certifications;
- no portrait, icon fonts, progress bars, charts, text boxes, sidebars, or generated content tables;
- standard Unicode mapping through `\pdfgentounicode=1`;
- no unescaped candidate text in LaTeX;
- no generated fact unless its claim and at least one evidence record are still verified.

## Release verification

The isolated LaTeX worker must compile a fixture resume and run `pdftotext` against the output before a template change can ship. The extracted text must contain the candidate name, every heading, and every rendered claim line in a stable reading order. The API already stores the expected plain-text projection for this comparison.

---

<!-- Source: 06_Engineering/Testing_Strategy.md -->

# Testing Strategy

## Test pyramid

### Unit
Business rules, state machines, scoring rules, claim policies.

### Integration
Use Testcontainers for SQL Server 2025, RabbitMQ, Redis, and object storage where practical.

### Contract
Validate REST schemas and event schemas. Consumer-driven contracts may be added for critical cross-service APIs.

### End-to-end
Playwright covers key user journeys.

### AI evaluation
Fixed datasets and grounding assertions.

## High-value test cases

- duplicate event does not resend email;
- failed RabbitMQ publish after database commit is recovered by outbox publisher;
- resume generator cannot use unverified claim;
- rejected approval cannot trigger send;
- tenant/owner isolation tests;
- member role tests prove advisor access cannot bypass candidate approval or integration ownership;
- tenant context is required for API queries, events, jobs, AI runs, and artifact downloads;
- application state machine rejects illegal transition;
- URL importer blocks private network SSRF targets;
- Gmail webhook replay is ignored;
- LaTeX worker rejects dangerous input and times out safely.

## Definition

A feature is incomplete if only the happy path is tested for a workflow that has external side effects.

---

<!-- Source: 06_Engineering/Observability.md -->

# Observability Standard

## Logs

Structured JSON logs. Every log line for a request/workflow should carry `trace_id`, `correlation_id`, `service`, and relevant aggregate id.

Logs carry a non-sensitive tenant/workspace identifier where permitted for operational correlation. Do not log resume bodies, email bodies, OAuth tokens, raw prompts containing PII, or signed artifact URLs.

## Metrics

Suggested business metrics:

- `kareerops_opportunities_discovered_total`
- `kareerops_match_assessments_total`
- `kareerops_applications_submitted_total`
- `kareerops_resume_generation_seconds`
- `kareerops_email_send_failures_total`
- `kareerops_ai_requests_total`
- `kareerops_ai_cost_estimate_total`
- `kareerops_dlq_messages_total`

## Traces

OpenTelemetry traces should cross HTTP, RabbitMQ, AI provider calls, database operations, and workers where instrumentation supports it.

## Dashboards

1. API health
2. queue health
3. integration health
4. AI latency/cost/errors
5. business funnel
6. resume generation
7. DLQ/outbox lag
8. tenant isolation and authorization failures
9. usage, entitlement, and cost per workspace

---

<!-- Source: 06_Engineering/Resilience.md -->

# Resilience Strategy

## External calls

Every provider integration defines:

- timeout;
- retryable status/errors;
- backoff strategy;
- circuit-breaker threshold where useful;
- idempotency approach;
- user-facing failure behavior.

## Queue consumers

- bounded retries;
- poison message handling;
- dead-lettering;
- idempotent processing.

## Database

- optimistic concurrency for user-edited/versioned records;
- migrations deployed before dependent code when required;
- backups and restore tests in hosted environments.

## Graceful degradation

If AI is unavailable, users must still be able to view/edit profiles, manually record applications, and access previously generated artifacts.

If a connector is disabled for source-policy, provider, or security reasons, the application preserves the source reference and offers manual text/URL intake instead of retrying unauthorized access.

---

<!-- Source: 06_Engineering/Local_Development.md -->

# Local Development Guide

## Prerequisites

- Docker Desktop/Engine;
- .NET SDK 10.0.401 (selected by `global.json`);
- Python;
- Node.js;
- Git.

## One-command infrastructure

`docker compose up -d`

Should start SQL Server 2025 and the web/API dependencies needed by the active vertical slice. RabbitMQ, Redis, MinIO, and the observability stack remain available profiles when their corresponding capabilities are being developed.

## Development workflow

1. Clone repository.
2. Copy `.env.example` to local environment file.
3. Start dependencies.
4. Apply database migrations.
5. Start the Core API with the repository script.
6. Use the Development-only Kashan Saeed workspace bootstrap, then create a profile, evidence, and opportunity through the Decision Studio.
7. Run integration test suite before pushing.
8. Seed at least two workspaces to exercise tenant isolation locally.

## Run the verified API slice

From the repository root, use two terminals. The first keeps SQL Server running:

```bash
./scripts/start-local-sql.sh
./scripts/migrate-local-db.sh
```

The second starts the Core API on `http://localhost:5080` and loads the connection string from the ignored `.env` file:

```bash
./scripts/run-core-api.sh
```

Open the local KareerOps Decision Studio at `http://localhost:5080/app`. The script enables a Development-only Kashan Saeed identity and creates the local career workspace on first use through `/api/v1/development/bootstrap`. This path is guarded by both the Development environment and `DevelopmentAuth:Enabled`; it is not mapped in Production, where the API requires configured JWT bearer authentication.

Check that it is responding:

```bash
curl http://localhost:5080/
curl http://localhost:5080/health
curl http://localhost:5080/ready
```

Stop the API with `Ctrl+C`. Stop SQL Server with `docker compose stop sqlserver`; the named volume retains its data. The SQL Server service uses `restart: unless-stopped`, so Docker brings it back after a transient process or host restart until you explicitly stop it.

## Current test commands

Confirm the pinned SDK before restoring. After a new project or package is added, restore once before using the no-restore build gate:

```bash
dotnet --version
dotnet restore KareerOps.sln
dotnet build KareerOps.sln --configuration Release --no-restore
```

The repository-local EF command is pinned to `dotnet-ef 10.0.12`. Restore it before applying or adding migrations:

```bash
dotnet tool restore
./scripts/migrate-local-db.sh
```

Integration tests use `Testcontainers.MsSql 4.15.0` and require Docker access through the `docker` group. The integration assembly runs classes serially because concurrent SQL Server 2025 containers were unstable on this host.

The API writes outbox, inbox, notification, and resume compilation records to SQL Server. To run the isolated TeX worker locally, use the opt-in Compose profile so the API process never executes TeX:

```bash
docker compose --profile worker build resume-compiler
docker compose --profile worker up resume-compiler
```

Generated PDFs are kept in the named `kareerops-resume-artifacts` volume. SQL Server data remains in `kareerops-sqlserver-data` when containers are stopped or recreated.

## Safety

Never use production OAuth tokens, mailbox credentials, or production datasets in local development.

---

<!-- Source: 07_DevOps/CI_CD.md -->

# CI/CD

## Implemented GitHub Actions workflows

- `.github/workflows/ci.yml` runs on pushes and pull requests to `main`. It restores the pinned .NET SDK/tooling, builds the Release solution, runs unit and Docker-backed integration tests, validates the Compose configuration, builds the API image, and verifies the required Jake ATS template exists in the final image.

The Docker-backed integration suite is serial and remains required. CI retries the full suite up to three times only for transient SQL Server 2025 container startup failures, printing Docker container status after each unsuccessful attempt.
- `.github/workflows/deploy-ec2.yml` is deliberately manual. It runs on a self-hosted GitHub Actions runner installed on the private EC2 preview, preserves the server-side `.env`, starts the Compose `app` profile, applies migrations, and checks readiness.

The deploy workflow polls `/ready` for up to two minutes after Compose starts. If readiness never passes, it prints status and the final SQL Server, migration, and API logs in the GitHub Actions job.

Add a self-hosted runner with GitHub’s default `self-hosted`, `Linux`, and `X64` labels to the private EC2 instance before using the deploy workflow. The runner builds and launches the selected revision on that server, so the workflow needs no inbound SSH access from GitHub and no EC2 key in GitHub Secrets.

The EC2 server keeps its own ignored `.env`. Do not add SQL passwords, AWS keys, Cognito values, or `.pem` files to GitHub. The repository is private; keep it private while this runner is attached.

Use `07_DevOps/AWS_EC2_PRIVATE_PREVIEW.md` for the full first-time AWS setup.

Record each actual CI or deployment failure in `00_Project_Control/Errors/DEPLOYMENT_ERROR_LOG.md` and create the linked dated error record before calling the correction complete.

## Pull request pipeline

- formatting/lint;
- compile/type-check;
- unit tests;
- schema validation;
- dependency/security scan;
- AI prompt/eval smoke tests for changed AI components;
- container build test.

## Main branch

- integration tests;
- build images;
- generate SBOM where supported;
- push registry;
- deploy staging;
- smoke tests;
- manual production approval;
- deploy production.

Production deploys also run tenant-isolation, authorization, migration, and backup-health smoke checks. A deployment that changes authorization, source connectors, OAuth scopes, AI data routing, or billing requires the matching security review evidence.

## Migration safety

Database migrations must be backward compatible for rolling deployment where applicable.

## Terraform pipeline

`fmt → validate → plan → policy/security scan → manual approval → apply`

---

<!-- Source: 07_DevOps/Infrastructure_as_Code.md -->

# Infrastructure as Code

## Terraform modules

Suggested modules:

- network;
- container runtime;
- SQL Server 2025 database;
- object storage;
- secrets;
- container registry;
- DNS/TLS;
- observability;
- optional Redis/RabbitMQ managed services.
- budgets, cost-anomaly alerts, and account/service limits.

## State

Use remote encrypted state with locking for hosted environments.

## Environments

Prefer separate state per environment. Production apply must require explicit approval.

## Cost control

Tag all cloud resources. Add budget alerts before enabling autoscaling or managed Kubernetes.

For the AWS credit window, record the credit expiry, selected region, expected monthly baseline, and shutdown/export plan in the environment README. Do not create an always-on NAT gateway, EKS cluster, or unbounded log retention without an explicit cost estimate.

---

<!-- Source: 07_DevOps/Kubernetes_and_Helm.md -->

# Kubernetes and Helm

## Purpose

Kubernetes is a deployment target and learning showcase, not an MVP prerequisite.

It becomes a production option only after the simpler deployment has clear scale, availability, or operations requirements that justify its cost and maintenance.

## Resources

- Deployment;
- Service;
- Ingress/Gateway;
- ConfigMap;
- Secret references;
- HPA;
- CronJob/Job;
- PodDisruptionBudget for important services;
- NetworkPolicy where supported.

## Helm

Use one umbrella chart or a small set of reusable service charts. Keep environment differences in values files.

## Probe standard

- liveness: process is healthy;
- readiness: service can handle traffic;
- startup: for slow-starting services when needed.

---

<!-- Source: 07_DevOps/Runbook.md -->

# Operational Runbook

## Queue backlog

1. Check consumer health and deployment status.
2. Inspect RabbitMQ queue depth and oldest-message age.
3. Check dependency failures.
4. Scale consumer only if downstream systems can handle it.
5. Inspect DLQ before replay.

## Outbox backlog

1. Confirm database health.
2. Confirm publisher health.
3. Check broker connectivity.
4. Verify no schema incompatibility.
5. Reprocess safely; outbox publication is idempotent.

## Gmail failures

1. Determine token expiry/revocation vs provider outage.
2. Do not repeatedly send uncertain messages.
3. Check send record/idempotency key.
4. Create user action if reconnection is required.

## Resume compilation failures

1. Inspect sanitized compiler logs.
2. Confirm template/schema compatibility.
3. Do not expose raw secrets or filesystem paths.
4. Retry only transient infrastructure failures.

## Local Phase 7 worker

The resume compiler is opt-in so normal API development does not download a TeX image. Build and run it after the API has generated a queued resume version:

```bash
docker compose --profile worker build resume-compiler
docker compose --profile worker up resume-compiler
```

The SQL outbox and compilation job are durable. Restarting the worker reclaims queued or retryable jobs after their `AvailableAt` time; completed jobs are not compiled again because the job is uniquely keyed by tenant, owner, and resume version.

## Suspected tenant exposure

1. Disable the affected endpoint, signed-download path, job, or feature flag.
2. Preserve audit and request evidence without expanding sensitive logging.
3. Determine affected tenants, resources, and time range.
4. Revoke exposed credentials or URLs and invalidate sessions if warranted.
5. Follow the incident process before re-enabling access.

---

<!-- Source: 07_DevOps/Incident_Response.md -->

# Incident Response

## Severity

- SEV-1: security breach, cross-user exposure, destructive corruption, uncontrolled external actions.
- SEV-2: major user workflow unavailable, widespread send/generation failures.
- SEV-3: degraded component, delayed queue, isolated connector failure.

## Response flow

Detect → Contain → Communicate → Recover → Verify → Postmortem.

## Security incident immediate actions

- revoke compromised credentials;
- disable affected integration or feature flag;
- preserve audit evidence;
- stop automated side effects;
- assess exposure scope.
- identify affected tenants, data categories, and external actions; involve the published privacy/security contact when required.

## Postmortem

Every SEV-1/2 receives a blameless written postmortem with timeline, impact, root cause, contributing factors, fixes, owners, and follow-up dates.

---

<!-- Source: 08_ProductOps/Action_and_Approval_Engine.md -->

# Action and Approval Engine

## ActionItem

Fields:

- id;
- owner user;
- type;
- priority;
- title/description;
- related entity type/id;
- due date;
- status;
- generated source;
- deduplication key.
- tenant id and owner user id.

Priorities:
`LOW | MEDIUM | HIGH | URGENT`

## Action generation examples

- strong match discovered → review opportunity;
- prepared application → approve application;
- recruiter requests assessment → complete assessment;
- interview invitation → review/confirm interview;
- application silent for policy period → review follow-up;
- GitHub analyzer finds new capability → verify evidence.

## ApprovalRequest

Approval types:

- send email;
- submit application;
- verify evidence;
- update profile fact;
- use newly proposed resume claim;
- send follow-up;
- confirm calendar event.

Approval records are immutable history. Approval execution must validate that the underlying object has not materially changed since approval; otherwise request re-approval.

An advisor can propose an approval request if workspace policy allows it, but a candidate-owned external action or factual change requires the candidate's own approval. Approval UI shows what will happen, the exact target version, evidence impact, and expiry.

## Current implementation

Phase 4 implements the first action type: `ReviewOpportunity`. An explainable fit assessment creates this action once per tenant, owner, and opportunity through a unique deduplication key. The candidate can list and complete it; completion is idempotent.

Phase 6 implements `SubmitApplication` approvals for manual external application recording. A candidate approves an exact fingerprinted package before `Applied` can be recorded. The status change uses an expected-state conditional update, so a stale, expired, or duplicate decision returns a conflict and cannot create a second submission record.

---

<!-- Source: 08_ProductOps/Notification_Strategy.md -->

# Notification Strategy

## Channels

- in-app first;
- email optional;
- push later;
- Telegram/WhatsApp only through supported, policy-compliant integrations.

## Priority

`LOW | MEDIUM | HIGH | URGENT`

## Notification principles

- Prefer action-oriented notifications.
- Deduplicate repeated alerts.
- Do not send urgency without a real deadline/condition.
- Quiet hours and per-channel preferences should be supported before SaaS scale.
- A notification includes only the minimum information necessary to act; sensitive source or profile content stays inside an authenticated workspace view.
- Workspace members receive notifications only for records their role permits them to access.

Phase 7 persists each request in `workflow.notification_requests` with a channel, delivery status, retry metadata, related entity, and read timestamp. The current API exposes the in-app feed and unread count; email delivery remains an adapter in a later integration phase.

## Examples

URGENT: Assessment deadline in 24 hours.

HIGH: Recruiter requested interview availability.

MEDIUM: No response for 7 days; follow-up draft available.

---

<!-- Source: 08_ProductOps/Analytics_and_KPIs.md -->

# Analytics and KPIs

## Funnel

- opportunities discovered;
- eligible opportunities;
- strong-fit opportunities;
- applications prepared;
- applications submitted;
- recruiter responses;
- assessments;
- interviews;
- offers.

## Segmentation

By role, city, technology, source, resume variant, application method, and time period.

## Efficiency

- median time from discovery to application;
- approval turnaround;
- applications per week;
- follow-up response rate.

## Quality

- AI correction rate;
- extraction confidence distribution;
- percentage of resume claims with complete evidence;
- duplicate detection precision/recall sample audits.

## SaaS metrics

- activation;
- weekly active users;
- retention;
- usage per plan;
- AI cost per active user;
- gross margin;
- connector success rate.
- workspace activation and time to first completed career loop;
- action completion and returning active workspaces;
- entitlement denials and quota exhaustion, separated from product errors.

---

<!-- Source: 09_SaaS/SaaS_Migration_Plan.md -->

# SaaS Migration Plan

## SaaS delivery model

KareerOps launches as a candidate SaaS. The product domain is naturally SaaS-compatible because most capabilities are user-specific workflows over integrations, evidence, opportunities, applications, and generated artifacts.

The correct strategy is **tenant-first, one-member workspace first, collaboration later**.

## Required from the first hosted release

- every root aggregate has a tenant and owner;
- authorization occurs in the application layer, not only UI;
- external integrations are per user/tenant;
- audit logs identify actor and owner;
- usage is measurable;
- AI cost is traceable per user/workflow;
- secrets are isolated;
- object storage keys include ownership namespaces;
- background jobs carry owner context.
- APIs, jobs, AI context, artifact URLs, and audit records enforce tenant context.
- usage is recorded per workspace, even before payments are enabled.

## Defer until demand requires it

- complex organization hierarchy;
- enterprise SSO;
- seat billing;
- team roles;
- multi-region infrastructure;
- dozens of plans;
- elaborate admin tooling.

## Expansion sequence

1. candidate workspace with tenant isolation, onboarding, account lifecycle, and measured usage;
2. limited beta with support, privacy, retention, and backup/restore operations;
3. candidate plans, quotas, and billing after repeat-use validation;
4. coach permissions and collaboration workflows;
5. institution controls, reporting, and support maturity;
6. wider release based on retention, cost, and safety evidence.

---

<!-- Source: 09_SaaS/Multi_Tenancy.md -->

# Multi-Tenancy Design

## Recommended model

Start SaaS with shared application services and shared SQL Server 2025, using `tenant_id` on tenant-owned aggregates from the first hosted migration. A one-member candidate workspace is a tenant; this is a small user experience, not a weaker security model.

For very sensitive or enterprise customers, database-per-tenant can be considered later, but it is unnecessary initially.

## Authorization

Every request resolves:

`Actor → Tenant → Membership/Role → Resource ownership → Policy`

Never trust a tenant id supplied by the browser without server-side membership validation.

Use application authorization as the primary control. Evaluate SQL Server Row-Level Security as a defense in depth measure for high-risk tables only after its predicate, connection-pooling, and operational consequences are tested.

## Background processing

Every queue message/work item carries tenant/owner context. Consumers revalidate access for operations that use external credentials.

## Storage

Object keys:

`tenants/{tenantId}/users/{userId}/resumes/{resumeVersionId}.pdf`

## Isolation tests

Automated tests must prove that user A cannot query, mutate, download, or trigger actions against user B's records.

They must also prove that a revoked member loses access, an advisor cannot approve candidate-owned actions, a job cannot run under another tenant's credentials, and an artifact URL cannot be issued across a tenant boundary.

---

<!-- Source: 09_SaaS/Billing_and_Plans.md -->

# Billing and Plans

Measure cost and enforce server-side usage limits before implementing payments. Add a billing provider after the candidate product proves repeat use and the plan model is supported by observed costs.

## Likely cost drivers

- AI tokens;
- approved connector/provider usage;
- stored artifacts;
- email/API operations;
- background workflows;
- premium connectors.

## Possible plan dimensions

- monthly AI/application preparation quota;
- number of active integrations;
- advanced analytics;
- automated monitoring frequency;
- resume version history;
- team/coach collaboration later.

## First commercial offer

Offer a time-limited trial with a clear preparation and monitoring allowance. The paid candidate plan should include a generous recurring allowance for evidence-backed preparation and active tracking. Keep export, deletion, and access to already-created user data available after cancellation. Coach and institution pricing require separate support and permission models; do not bundle them into the first candidate plan.

## Guardrail

Price plans around actual infrastructure and AI costs rather than arbitrary feature gating. Track cost per workflow from the personal version onward.

---

<!-- Source: 09_SaaS/Admin_and_Support.md -->

# Admin and Support Design

## Admin capabilities

- user/tenant lookup;
- subscription status;
- integration health;
- queue/DLQ visibility;
- audit trail access with strict support permissions;
- feature flags;
- abuse controls;
- account suspension/reactivation;
- data export/deletion workflow status.
- support-access grant history and expiry.

## Support principle

Support personnel should not casually view resume/email content. Build masked metadata views and require explicit elevated access for sensitive inspection.

Support access is tenant-scoped, time-bounded, justified, and written to the audit log. It must never permit an operator to approve an application, change candidate evidence, or send communication on a customer's behalf.

---

<!-- Source: 09_SaaS/Compliance_Readiness.md -->

# Compliance Readiness

KareerOps does not need heavyweight certification for the personal build, but the architecture should avoid creating preventable future problems.

Before SaaS launch:

- privacy policy;
- terms of service;
- data retention policy;
- account deletion/export process;
- provider/subprocessor inventory;
- incident response policy;
- access-control review;
- secure SDLC baseline;
- dependency vulnerability management;
- audit logging;
- backup/restore testing.
- tenant-isolation testing across interactive APIs, jobs, events, AI context, and artifact downloads;
- documented AI-provider data handling and source/connector permission register;
- support-access policy and audit process.

If selling to organizations later, assess requirements such as SOC 2, ISO 27001, data-processing agreements, and regional privacy obligations based on customers and jurisdictions at that time.

---

<!-- Source: 11_Planning/Milestones.md -->

# Milestones

## M0 — Repository alive

- repository structure;
- CI;
- Docker Compose dependencies;
- service health endpoints;
- initial database migrations;
- tenant workspace, membership, and tenant-resolution baseline;
- OpenTelemetry baseline.

## M1 — Candidate profile + manual opportunity

- profile CRUD;
- evidence CRUD;
- manual URL/text ingestion;
- opportunity UI.
- source-policy registry and manual import fallback.
- tenant-isolation checks for profile and opportunity paths.

## M2 — Matching + action engine

- hard eligibility rules;
- skill/semantic fit;
- match explanation;
- action items.

## M3 — Async platform

- RabbitMQ;
- outbox/inbox;
- retry/DLQ;
- event tracing.

## M4 — Resume generation

- claim policies;
- resume JSON;
- LaTeX worker;
- versioning;
- evidence inspector.

## M5 — Application workflow

- approval inbox;
- state machine;
- application timeline;
- duplicate-application policy.
- candidate-owned approval enforcement and advisor proposal policy.

## M6 — Gmail

- OAuth;
- send approved application;
- inbound classification;
- follow-up actions.

## M7 — GitHub + evidence proposals

- webhook;
- analyzer;
- proposed evidence;
- approval.

## M8 — Cloud + observability

- hosted staging;
- Terraform;
- dashboards;
- backup/restore;
- deployment pipeline.
- cost budgets, usage dashboard, and source connector kill switches.

## M9 — Connectors + analytics

- selected high-value connectors;
- government/training support;
- funnel analytics;
- dashboard projections.

## M10 — Public SaaS beta

- one-member workspace onboarding;
- export, deletion, retention, and support processes;
- tenant isolation across API, jobs, artifacts, and AI context;
- limited beta feature flags;
- publishable Terms, Privacy Policy, provider inventory, and support contact.

## M11 — Commercial candidate plan

- entitlement enforcement;
- billing-provider integration;
- trial/cancellation behavior;
- cost-per-workspace review;
- abuse and rate-limit controls.

---

<!-- Source: 11_Planning/Backlog.md -->

# Initial Engineering Backlog

## Epic A — Foundation

- [ ] Create monorepo/repository structure.
- [ ] Add coding/formatting rules.
- [ ] Add Docker Compose SQL Server 2025/RabbitMQ/Redis/MinIO.
- [ ] Add OpenTelemetry Collector.
- [ ] Add CI pipeline.
- [ ] Define shared event envelope package.
- [ ] Add TenantWorkspace, WorkspaceMembership, tenant-resolution middleware, and tenant-safe authorization policies.
- [ ] Add tenant-isolation seeds and test helpers.

## Epic B — Profile and Truth Layer

- [ ] CandidateProfile aggregate.
- [ ] Experience/Education/Project/Skill/Certification entities.
- [ ] Evidence aggregate and statuses.
- [ ] Claim and ClaimEvidence.
- [ ] Verification flow.
- [ ] Profile versioning.

## Epic C — Opportunity

- [ ] Manual raw job submission.
- [ ] Source snapshot metadata.
- [ ] Job extraction schema.
- [ ] Opportunity normalization.
- [ ] Company normalization.
- [ ] Duplicate detector.
- [ ] Create source-policy registry with permission basis, review date, rate limits, owner, and kill switch.

## Epic D — Matching

- [ ] Hard-filter rules engine.
- [ ] Skill normalization.
- [ ] Weighted fit scoring.
- [ ] preference alignment.
- [ ] confidence model.
- [ ] explanation UI.

## Epic E — Workflow

- [ ] ActionItem aggregate.
- [ ] ApprovalRequest aggregate.
- [ ] Application aggregate/state machine.
- [ ] Application history.
- [ ] action deduplication.
- [ ] Enforce candidate-owned approval and advisor proposal policies.

## Epic F — Events

- [x] Outbox table/publisher boundary.
- [x] Inbox/dedup persistence boundary.
- [ ] RabbitMQ topology.
- [x] retry/DLQ policy.
- [ ] event contract validation.
- [x] Propagate and validate tenant context on events and worker jobs.

## Epic G — Resume

- [ ] ResumeVariant.
- [ ] ResumeVersion.
- [ ] claim policy evaluator.
- [ ] generation manifest.
- [x] LaTeX worker sandbox boundary.
- [ ] MinIO/S3 artifact storage.

## Epic H — Gmail

- [ ] OAuth connection.
- [ ] token encryption.
- [ ] application draft.
- [ ] approval-bound send.
- [ ] inbound message correlation.
- [ ] classification.

## Epic I — GitHub

- [ ] GitHub App/OAuth decision.
- [ ] webhook signature verification.
- [ ] repository analyzer.
- [ ] evidence proposal UI.

## Epic J — Cloud and operations

- [ ] Terraform staging.
- [ ] deployment pipeline.
- [ ] metrics dashboards.
- [ ] alerts.
- [ ] backup/restore drill.
- [ ] AWS budgets, cost anomaly alert, resource tags, and credit-expiry/runway record.

## Epic K — SaaS controls

- [ ] Workspace onboarding and membership lifecycle.
- [ ] Usage ledger and server-side entitlement checks.
- [ ] Export, deletion, retention, and support-access workflows.
- [ ] Tenant-safe artifact URLs and AI context assembly.
- [ ] Public-beta legal, provider, and source-policy documentation.

---

<!-- Source: 11_Planning/Definition_of_Done.md -->

# Definition of Done

A story is done when:

- acceptance criteria pass;
- unit tests exist for business logic;
- integration tests cover persistence/external boundary when relevant;
- logs/metrics/traces exist for important workflows;
- authorization is enforced server-side;
- tenant and owner isolation are tested for every tenant-owned API, job, event, AI run, and artifact access path;
- errors use standard problem responses;
- events/contracts are versioned if changed;
- migrations are included and reviewed;
- no secrets/PII leak in logs;
- documentation/ADR is updated for architectural changes;
- UI handles empty/loading/error states;
- external side effects are idempotent and approval-safe;
- CI is green.
- source permission basis is documented for new connector or imported third-party data.

---

<!-- Source: 11_Planning/Risk_Register.md -->

# Risk Register

| Risk | Probability | Impact | Mitigation |
|---|---:|---:|---|
| Scope explosion | High | High | Vertical slices; strict MVP gates |
| Too many services too early | Medium | High | Keep seven logical boundaries; combine deployments if needed |
| AI fabricated facts | Medium | Critical | Truth Layer + claim policies + evaluation |
| Unauthorized source automation or source instability | High | High | Connector permission register, official APIs/agreements first, manual fallback, kill switches |
| Gmail/GitHub permission complexity | Medium | High | Least privilege, staged integration scopes |
| Duplicate sends/events | Medium | Critical | Outbox/inbox/idempotency |
| Cloud cost creep | Medium | Medium | Budgets, tags, no forced K8s |
| Tenant isolation defect | Medium | Critical | Tenant boundary from first migration; API, job, event, AI, and artifact isolation tests |
| Overfitted scoring | Medium | Medium | Explanations, versioned weights, user feedback |
| Project never reaches usable state | Medium | High | First vertical slice before broad connectors |
| SaaS lacks willingness to pay | Medium | High | Validate repeated candidate loop completion and retention before billing/platform expansion |
| AWS credits expire before sustainable cost model | High | Medium | Cost budgets, minimal footprint, portability, and a documented post-credit hosting plan |

---

<!-- Source: 11_Planning/Build_Start_Checklist.md -->

# Build Start Checklist

## Week 1 target

- [ ] Create GitHub repository `kareerops`.
- [ ] Add `apps`, `services`, `packages`, `infra`, `tests`, `docs` folders.
- [ ] Create solution/workspace files.
- [ ] Create SQL Server 2025 + RabbitMQ + Redis + MinIO Docker Compose.
- [ ] Create ASP.NET gateway, profile service, opportunity service.
- [ ] Create tenant workspace/membership migration and tenant-resolution middleware.
- [ ] Create FastAPI intelligence service.
- [ ] Add health endpoints.
- [ ] Add OpenTelemetry logging/tracing baseline.
- [ ] Add GitHub Actions build/test workflow.
- [ ] Implement CandidateProfile migration.
- [ ] Implement Evidence migration.
- [ ] Implement Opportunity migration.
- [ ] Seed one candidate profile and one sample job.
- [ ] Seed two workspaces and verify that neither can access the other's data.

## First demonstrable feature

By the end of the first functional milestone, a user should be able to:

1. enter a job description;
2. see structured extracted requirements;
3. compare the job with the candidate profile;
4. see eligibility, fit, preference alignment, and confidence separately;
5. create an action item to review/apply;
6. record an application.

Do not start Gmail, GitHub, Kubernetes, or broad external connector work before this works end to end.

---

<!-- Source: 11_Planning/SaaS_Launch_Checklist.md -->

# SaaS Public-Beta Launch Checklist

- [ ] Tenant workspace model implemented and reviewed.
- [ ] Tenant isolation automated tests.
- [ ] Account onboarding/offboarding.
- [ ] Subscription/usage entitlements.
- [ ] Provider quotas and rate limits.
- [ ] Abuse/spam protections.
- [ ] Billing provider integration.
- [ ] Privacy policy and Terms.
- [ ] Data export/deletion workflow.
- [ ] Production incident response process.
- [ ] Backup + restore drill.
- [ ] Security review of OAuth scopes and webhooks.
- [ ] Email deliverability strategy.
- [ ] Support/admin tooling.
- [ ] Cost-per-user dashboard.
- [ ] Limited beta with feature flags.
- [ ] Source/connector policy register reviewed; no unauthorized third-party automation enabled.
- [ ] AI provider data handling and customer-content controls documented.
- [ ] Workspace role and candidate approval controls tested.
