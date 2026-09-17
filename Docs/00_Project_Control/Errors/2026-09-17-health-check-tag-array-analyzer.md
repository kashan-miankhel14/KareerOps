# Health check tag array triggered the strict analyzer

**Status:** Resolved  
**Date:** 2026-09-17

## Observed evidence

The first build after adding the SQL Server readiness check failed with `CA1861` in `services/core-api/Program.cs`. The analyzer rejected an inline constant array passed to `AddDbContextCheck`.

## Root cause

The repository treats analyzer violations as build errors. `CA1861` requires a static reusable array when a method receives an array that can be reused across registrations.

## Correction

Added the `HealthCheckTags.Ready` static readonly array and passed it to the EF Core health check registration. The API now keeps a tagged SQL Server check for `/ready` and an empty predicate for `/health` liveness.

## Verification

- `dotnet build KareerOps.sln --configuration Release --no-restore` passed with 0 warnings and 0 errors;
- 24 unit tests passed;
- 2 Docker-backed integration tests passed.

## Prevention

When adding array-valued options to the API startup path, use a named static readonly value if the repository analyzer flags allocation or reuse concerns. Keep the build gate in CI so this remains visible immediately.
