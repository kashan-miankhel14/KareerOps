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
