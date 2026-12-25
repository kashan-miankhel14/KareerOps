# CI image asset check used a shell builtin as an entrypoint

**Date:** 2026-09-17
**Status:** Resolved
**Area:** CI

## Symptom

GitHub Actions run `35222365947` passed the Release build, unit tests, Docker-backed integration tests, Compose validation, and API image build, then failed the new runtime-template check with exit code `1` and no useful output.

## Evidence

The check attempted to run `docker run --entrypoint test kareerops-core-api:ci -f /app/Resumes/Templates/jakes-ats-v1.tex`. `test` is normally a shell builtin, so using it as the container entrypoint did not provide a reliable file assertion or diagnostic output.

## Root cause

The CI verification command assumed the shell builtin `test` could be used directly as a Docker entrypoint.

## Correction

Changed the CI check to run `/bin/sh -c 'test -f … && echo …'` inside the final API image. This uses the image shell and emits a successful asset message.

## Verification

Image build completed; `docker run --rm --entrypoint /bin/sh kareerops-core-api:ci -c 'test -f /app/Resumes/Templates/jakes-ats-v1.tex && echo "Jake ATS template present"'` returns the confirmation message. The CI workflow (`.github/workflows/ci.yml`) passes this step and completes the full verification sequence.

## Prevention

Container verification commands must invoke a known executable or an explicit shell, never a shell builtin as an entrypoint.
