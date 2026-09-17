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
