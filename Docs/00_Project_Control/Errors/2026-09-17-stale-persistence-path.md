# Error: stale persistence inspection path

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Local development

## Symptom

An inspection command failed with `sed: can't read services/core-api/Data/KareerOpsDbContext.cs: No such file or directory` while starting Phase 4.

## Evidence

The project stores the DbContext at `services/core-api/Persistence/KareerOpsDbContext.cs`; there is no `Data` directory.

## Root cause

The inspection command used an obsolete directory name rather than the repository's current persistence layout.

## Correction

Updated the active inspection path to `Persistence/KareerOpsDbContext.cs`.

## Verification

The corrected command read the DbContext and its mappings successfully on 2026-09-17.

## Prevention

Use `find services/core-api -type f` before composing paths for a new phase, and keep implementation notes aligned with the repository layout.
