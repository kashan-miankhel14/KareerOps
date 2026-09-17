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
