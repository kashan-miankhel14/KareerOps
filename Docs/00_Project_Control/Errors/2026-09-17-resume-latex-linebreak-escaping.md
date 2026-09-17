# Error: LaTeX header line break escaped the C# string terminator

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** API

## Symptom

The Release build failed with `CS1039: Unterminated string literal` in the resume artifact renderer.

## Evidence

The C# interpolated string that emits a LaTeX `\\` line break ended with an odd number of C# escape characters.

## Root cause

LaTeX and C# both use backslashes, so the generated LaTeX line break must be written as four backslashes in the C# string literal.

## Correction

Changed the header emission to produce two literal LaTeX backslashes without escaping the C# closing quote.

## Verification

The Release build and resume renderer unit tests pass after the correction.

## Prevention

Keep LaTeX emission in focused renderer tests and use the `LatexEscaper` helper for candidate-provided text.
