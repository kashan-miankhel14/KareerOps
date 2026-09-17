# Error: EF migration generation lacked its local connection string

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Database

## Symptom

`dotnet tool run dotnet-ef migrations add ExplainableFitAndActions ...` failed while the API and design-time factory reported that `ConnectionStrings__KareerOps` was not configured.

## Evidence

The EF command was run directly from a shell that had not loaded the ignored local `.env` file. The design-time DbContext factory intentionally refuses to invent a connection string.

## Root cause

The repository had a script to apply local migrations but no equivalent script to load local configuration while generating one.

## Correction

Added `scripts/add-local-migration.sh`. It loads the local `.env`, exports the SQL Server connection string only for the command process, restores tools, and runs EF without `--no-build`.

## Verification

The Phase 4 `ExplainableFitAndActions` migration is generated through the new script and applied through `scripts/migrate-local-db.sh`.

## Prevention

Use `./scripts/add-local-migration.sh MigrationName` for every local EF migration generation. Do not place database credentials in source code or shell history.
