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
