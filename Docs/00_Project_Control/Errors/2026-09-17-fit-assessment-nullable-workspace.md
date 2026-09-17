# Error: fit assessment endpoint had nullable workspace reference

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** API

## Symptom

The Release build failed with `CS8602: Dereference of a possibly null reference` in the assessment history query.

## Evidence

`FitAssessmentEndpoints.ListAsync` had checked `context.Error` but dereferenced `context.Workspace.Id` without expressing the resolver invariant to the compiler.

## Root cause

`ActiveWorkspaceResolver` returns either an error or a populated workspace, but the nullable type does not encode that relation.

## Correction

Used the established `context.Workspace!.Id` form after the error guard, matching the rest of the tenant-scoped endpoints.

## Verification

`dotnet build KareerOps.sln --configuration Release --no-restore` passes after the correction.

## Prevention

Keep the workspace error guard before every tenant query and use the established non-null assertion only immediately after that guard.
