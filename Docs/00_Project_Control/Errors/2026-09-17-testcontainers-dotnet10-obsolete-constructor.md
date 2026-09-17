# .NET 10 Testcontainers upgrade made the old builder constructor obsolete

**Status:** Resolved  
**Date:** 2026-09-17

## Observed evidence

After upgrading `Testcontainers.MsSql` to `4.15.0`, the solution build failed with two `CS0618` errors because the parameterless `MsSqlBuilder` constructor is obsolete and warnings are treated as errors.

## Root cause

Testcontainers 4.15.0 requires the Docker image to be supplied through the builder constructor for this API path.

## Correction

Changed both integration test fixtures to call `new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest")` and removed the chained `WithImage` call.

## Verification

The complete solution builds with zero warnings and errors on .NET 10. The 24 unit tests and both Docker-backed integration tests pass.

## Prevention

Treat deprecation warnings as build failures and review release notes or XML API documentation when upgrading test infrastructure packages.
