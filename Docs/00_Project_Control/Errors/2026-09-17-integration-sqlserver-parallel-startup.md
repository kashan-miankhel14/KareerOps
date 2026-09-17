# SQL Server 2025 integration containers crashed during parallel test startup

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Docker-backed integration tests

## Observed evidence

The integration suite failed with one passing test and one failing test. Testcontainers reported that an `mcr.microsoft.com/mssql/server:2025-latest` container exited during its readiness check. The SQL Server logs showed a fatal process error while two test classes were starting independent database containers at the same time.

## Root cause

xUnit ran the independent integration test classes in parallel. Each class owns a SQL Server 2025 Testcontainers instance, and concurrent startup was unstable on this host.

## Correction

Added assembly-level xUnit configuration in `tests/integration/KareerOps.CoreApi.IntegrationTests/AssemblyInfo.cs` to disable test parallelization. Each SQL Server container now starts and disposes before the next integration test class begins.

## Verification

`dotnet test tests/integration/KareerOps.CoreApi.IntegrationTests/KareerOps.CoreApi.IntegrationTests.csproj --configuration Release --no-build` passed: 2 passed, 0 failed.

## Prevention

Keep database-container integration classes serial unless they share one explicitly designed fixture and resource limits have been validated for parallel execution.
