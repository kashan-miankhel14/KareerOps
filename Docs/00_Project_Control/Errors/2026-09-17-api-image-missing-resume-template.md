# API deployment image omitted the resume template

**Date:** 2026-09-17
**Status:** Investigating
**Area:** Deployment

## Symptom

The EC2 API container crashed continuously after the first deployment. The readiness loop correctly kept the deployment from being reported as successful.

## Evidence

GitHub Actions run `35221393478` showed `System.IO.DirectoryNotFoundException` for `/app/Resumes/Templates/jakes-ats-v1.tex` at `Program.cs` line 65. SQL Server was healthy and the migration container completed.

## Root cause

The project file copied `Resumes/Templates/**` to the normal build output, but did not originally mark it for publish output. Adding publish metadata made the template available in a local published directory, but the Docker runtime image still omitted it when copying `/app/publish`. The final image therefore needs an explicit template copy from the Docker build stage.

## Correction

Added `CopyToPublishDirectory="PreserveNewest"` to the resume-template content item and explicitly copy the entire template directory from the Docker build stage into `/app/Resumes/Templates/`. Added a CI runtime-image asset check that fails if `/app/Resumes/Templates/jakes-ats-v1.tex` is absent after the Docker build.

## Verification

Build the API image, verify the template file exists in the image, then dispatch a new EC2 deployment. The API must remain running and `/ready` must return HTTP 200.

## Prevention

Every non-code runtime asset loaded by the API must declare publish-copy behavior and have an image-level CI check.
