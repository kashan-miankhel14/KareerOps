# API container image pull reset by Microsoft Container Registry

**Date:** 2026-09-17  
**Status:** Deferred  
**Area:** Version 1 container verification

## Observed evidence

Two attempts to run `docker compose --profile app build api` failed while Docker pulled `mcr.microsoft.com/dotnet/sdk:10.0`. The registry data connection was reset by the remote peer before the SDK layer completed. The Compose configuration itself validated successfully and the .NET solution build completed locally.

## Root cause

The failure occurred during the remote base-image layer transfer, before the repository Dockerfile copied or compiled application code. The retry selected a different Microsoft registry endpoint and failed in the same network transfer stage.

## Current correction

The Dockerfile, API Compose service, production environment template, and deployment runbook are complete. Retry the image build after the registry connection stabilizes; Docker will reuse layers that downloaded successfully.

## Verification pending

Run `docker compose --profile app build api`, then start the stack and verify `/health`, `/ready`, and `/app` as described in `Docs/07_DevOps/Version_1_Deployment.md`.

## Prevention

Run an image build in CI on a stable network before each release. Keep base images pinned by major version and cache them in the selected container registry for hosted deployments.
