# Error: SQL Server Compose health check passed a literal password variable

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Local development / database

## Symptom

The local SQL Server container was running and EF Core could connect, but Docker reported its health status as `unhealthy` with repeated `sa` login failures.

## Root cause

The Compose health check placed `$$MSSQL_SA_PASSWORD` inside single quotes. The shell inside the container passed the literal variable name to `sqlcmd` instead of expanding the password.

## Correction

Changed the health check to use double quotes so the container shell expands `MSSQL_SA_PASSWORD` before calling `sqlcmd`.

## Verification

Recreate the SQL Server container without deleting its named volume, then run `docker compose ps` and confirm `healthy`.

## Prevention

The Compose health check is now covered by the documented local start command and status check.
