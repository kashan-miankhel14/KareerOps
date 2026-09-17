# Error: application duplicate query used an untranslatable status pattern

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** API / Database

## Symptom

The Release build rejected the application duplicate query with `CS8122: An expression tree may not contain an 'is' pattern-matching operator`.

## Evidence

The EF Core `AnyAsync` predicate used the C# `is not ... and not ...` pattern to exclude terminal application states.

## Root cause

The predicate is compiled to a SQL expression tree, where this pattern form is unavailable in the project's EF Core version.

## Correction

Replaced the pattern with explicit status inequality comparisons and applied the existing workspace resolver non-null convention after its error guard.

## Verification

The Release build and Docker-backed application workflow integration test pass after the correction.

## Prevention

Use SQL-translatable comparisons in EF Core query predicates; keep state-machine pattern matching inside in-memory policy methods.
