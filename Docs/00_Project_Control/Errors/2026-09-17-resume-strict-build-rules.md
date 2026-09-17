# Error: resume implementation violated strict nullable and analyzer rules

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** API

## Symptom

The Release build reported nullable workspace dereferences and analyzer errors for culture-sensitive interpolated `StringBuilder.AppendLine` calls in resume generation.

## Evidence

`CS8602` occurred after the workspace resolver guard, and `CA1305`/`CA1859` occurred in the new renderer because its method signatures and interpolated calls were less specific than the repository's strict build rules require.

## Root cause

The implementation did not yet follow the established workspace non-null pattern or the repository's analyzable string-building conventions.

## Correction

Use the resolver invariant directly after its error guard; build LaTeX from invariant string fragments; and use concrete local list types in private renderer helpers.

## Verification

The Release build and resume renderer tests pass without warnings after the correction.

## Prevention

Keep `TreatWarningsAsErrors` enabled and compile after each new domain slice before generating a migration.
