# Error: SQL verification used a hard-coded Compose container name

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Local development

## Symptom

A direct Docker verification command returned `No such container: kareerops-sqlserver`.

## Evidence

The command assumed a container name instead of asking Docker Compose for the container that serves the `sqlserver` service.

## Root cause

Compose derives container names from its project configuration. A service name is stable, but the full container name is not a reliable interface.

## Correction

Use `docker compose ps` and `docker compose exec sqlserver ...` for database container verification.

## Verification

The Phase 4 migration state is checked through the Compose `sqlserver` service on 2026-09-17.

## Prevention

Do not hard-code Compose container names in runbooks, scripts, or tests.
