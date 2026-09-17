# SQL Server container exited without a restart policy

**Status:** Resolved  
**Date:** 2026-09-17

## Observed evidence

`docker compose ps -a` showed `kareerops-sqlserver-1` as `Exited (255)`. The database had previously reached “SQL Server is now ready for client connections” and the named volume was present, so this was a stopped process rather than a missing database.

## Root cause

The Compose service had no restart policy. After the SQL Server process exited, Docker left the container stopped and the API could no longer connect. The available logs did not identify an initialization failure; they showed a successful startup followed by a failed SQL authentication probe before the later process exit.

## Correction

Started the existing service with `docker compose up -d sqlserver` and added `restart: unless-stopped` to the SQL Server Compose service. The named volume remains unchanged.

## Verification

- the container reports `Up (healthy)` on port 1433;
- the API `/ready` endpoint returns HTTP 200 after SQL Server recovery;
- `docker compose config --quiet` passes.

## Prevention

Keep an explicit restart policy on stateful local dependencies and check `docker compose ps -a` when the API cannot connect. Use `docker compose stop sqlserver` for an intentional stop so the behavior is clear.
