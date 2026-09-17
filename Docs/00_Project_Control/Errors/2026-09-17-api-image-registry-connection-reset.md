# API container image pull reset by Microsoft Container Registry

**Date:** 2026-09-17  
**Status:** Resolved
**Area:** Version 1 container verification

## Observed evidence

Two attempts to run `docker compose --profile app build api` failed while Docker pulled `mcr.microsoft.com/dotnet/sdk:10.0`. The registry data connection was reset by the remote peer before the SDK layer completed. The Compose configuration itself validated successfully and the .NET solution build completed locally.

## Root cause

The failure occurred during the remote base-image layer transfer, before the repository Dockerfile copied or compiled application code. The retry selected a different Microsoft registry endpoint and failed in the same network transfer stage.

## Correction

The Dockerfile, API Compose service, production environment template, and deployment runbook are complete. The same API image build later passed in GitHub Actions on a separate network, confirming that the repository image definition is valid. Docker will reuse layers that downloaded successfully if a local retry is needed.

## Verification

GitHub Actions run `35212853849` completed the API image build successfully after the Release build, 24 unit tests, 2 Docker-backed integration tests, and Compose configuration validation.

## Prevention

Run an image build in CI on a stable network before each release. Keep base images pinned by major version and cache them in the selected container registry for hosted deployments.
