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
