# Error: EF generated migration failed strict analyzer rule

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Database / build

## Symptom

The generated `TruthAuditTrail` migration failed build rule `CA1861` because EF Core emits array arguments for composite indexes.

## Root cause

Repository-wide warnings are treated as errors, while EF-generated migration code does not follow this analyzer recommendation.

## Correction

Added a targeted `CA1861` suppression around the generated migration, matching the existing initial migration convention.

## Verification

`dotnet build KareerOps.sln --configuration Release --no-restore` passed with zero warnings.

## Prevention

Keep the suppression scoped to EF-generated migration files only; application code remains subject to the analyzer rule.
