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
