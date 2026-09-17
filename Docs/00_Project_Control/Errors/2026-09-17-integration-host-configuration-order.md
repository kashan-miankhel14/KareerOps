# Error: Integration test host read configuration before factory override

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Test / API

## Symptom

The authenticated profile integration test started its SQL Server container but failed while creating the application host with `Configure ConnectionStrings__KareerOps before starting the KareerOps Core API`.

## Root cause

`WebApplicationFactory` executes the application entry point before its later test-service configuration hook replaces the database service. The Core API correctly rejects a missing connection string at entry-point startup.

## Correction

The integration fixture now sets `ConnectionStrings__KareerOps` to its own Testcontainers SQL Server connection before creating the test host and clears it during disposal.

## Verification

Rerun the authenticated integration suite. The application host must start and use the fixture's isolated database.

## Prevention

Integration fixtures that host the API must provide required startup configuration before calling `CreateClient`.
