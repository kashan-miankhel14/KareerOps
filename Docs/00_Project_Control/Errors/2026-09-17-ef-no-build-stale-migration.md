# Error: EF migration generation used stale build output

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Database / build

## Symptom

The profile API integration test failed with `Invalid object name 'profile.candidate_profile_versions'` after the migration history reported a profile-version migration as applied.

## Root cause

Migrations were generated with `dotnet-ef ... --no-build` after only the Release configuration had been compiled. EF inspected stale Debug build output and generated empty migration files instead of the current model changes.

## Correction

Generated `CandidateProfileVersionSchema` without `--no-build`. It contains the missing table, foreign key, and indexes. Existing empty migrations remain in history because they may already be applied locally; the corrective migration is additive and safe for fresh and existing databases.

## Verification

Inspect the migration source for `CreateTable("candidate_profile_versions")`, apply it with `./scripts/migrate-local-db.sh`, then rerun the integration suite.

## Prevention

Never use `--no-build` when generating EF migrations. The EF migration command must build the current source first. The local migration helper remains safe because it only applies existing migrations.
