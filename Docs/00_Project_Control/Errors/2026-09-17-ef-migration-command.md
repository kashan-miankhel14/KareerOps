# Error: EF migration command copied with invalid line continuations

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Local development / database

## Symptom

The manually copied multi-line `dotnet-ef database update` command did not run.

## Root cause

The copied command contained escaped or doubled backslashes and whitespace after a line continuation. Bash therefore did not parse it as one command.

## Correction

Added executable helpers: `scripts/start-local-sql.sh`, `scripts/migrate-local-db.sh`, and `scripts/local-db-status.sh`. The migration helper reads the ignored local `.env` and creates the EF Core connection string without printing credentials.

## Verification

`./scripts/migrate-local-db.sh` connected to the local SQL Server and reported that the database was up to date.

## Prevention

[Local SQL Server 2025 Setup](../LOCAL_SQL_SERVER_SETUP.md) makes the helper script the standard migration command.
