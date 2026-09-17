# Docker Compose prefixed the declared SQL Server volume name

**Status:** Resolved  
**Date:** 2026-09-17

## Observed evidence

Inspecting `kareerops-sqlserver-data` directly returned `no such volume` even though the SQL Server service was healthy.

## Root cause

Docker Compose prefixes a project resource name with the Compose project name. The physical volume is `kareerops_kareerops-sqlserver-data`; the logical declaration remains `kareerops-sqlserver-data` in `docker-compose.yml`.

## Correction

Verified the physical volume with `docker volume ls` and confirmed the SQL Server container is mounted from the Compose-managed volume. The runbook continues to use the logical Compose name for lifecycle commands.

## Verification

`docker compose ps` reports `kareerops-sqlserver-1` healthy, and the migration command reports the database is up to date. `docker compose down` retains this volume; only `docker compose down -v` removes it.

## Prevention

Use `docker compose volume` or `docker volume ls` when inspecting physical names, and do not assume the declared name is the daemon-level name when a Compose project prefix is active.
