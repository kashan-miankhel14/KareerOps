# Development authentication options could not be configured

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Local development authentication

## Observed evidence

The first build after adding the development-only authentication scheme failed with `CS8852`: `DevelopmentAuthenticationOptions.UserId` was init-only, but ASP.NET Core's `AddScheme` configuration callback assigns the value after construction.

## Root cause

The options class exposed `UserId` with `init` rather than the mutable setter required by the framework's options configuration pattern.

## Correction

Changed `DevelopmentAuthenticationOptions.UserId` to use `set`, while keeping the development handler guarded by both the Development environment and `DevelopmentAuth:Enabled`.

## Verification

`dotnet build KareerOps.sln --configuration Release` passed with 0 warnings and 0 errors. The local development bootstrap endpoint returned HTTP 200 after the API restart.

## Prevention

When defining options passed to ASP.NET Core `Add...` configuration delegates, use writable properties unless the options instance is constructed and bound through a different immutable pattern.
