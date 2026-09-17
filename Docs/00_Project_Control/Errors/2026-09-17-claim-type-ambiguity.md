# Error: Claim type ambiguity in integration test

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Test / build

## Symptom

The integration-test project failed `CS0104`: `Claim` was ambiguous between the platform authentication claim type and KareerOps Truth Layer claim type.

## Root cause

The test imports both `System.Security.Claims` for its test authentication handler and `KareerOps.CoreApi.Truth` for API DTOs.

## Correction

Qualified the authentication-handler claim as `System.Security.Claims.Claim`.

## Verification

The solution builds with zero warnings and the integration suite passes.

## Prevention

Use explicit qualification where application domain types share names with .NET security types.
