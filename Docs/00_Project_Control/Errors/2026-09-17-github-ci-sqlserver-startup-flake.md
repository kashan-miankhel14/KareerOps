# GitHub CI SQL Server integration container startup flake

**Date:** 2026-09-17
**Status:** Resolved
**Area:** Docker-backed integration tests

## Symptom

GitHub Actions run `35221800330` failed while starting the second serial SQL Server 2025 Testcontainers instance. The build and unit tests had already passed, so the Docker image asset check did not run.

## Evidence

Testcontainers reported that the SQL Server container exited with code `1`. SQL Server logged a fatal error with `Last errno text: Resource temporarily unavailable` on the GitHub-hosted Ubuntu runner. One integration test passed and one failed. Test parallelization was already disabled.

## Root cause

SQL Server 2025 container startup remains intermittently unstable on the constrained shared GitHub-hosted runner even when the test classes run serially. The failure occurred while starting a fresh test database container, before application assertions executed.

## Correction

Kept Docker-backed integration testing required and added up to three full-suite attempts in CI. After a failed attempt, the job prints `docker ps -a`, waits 15 seconds for Docker resources to settle, and retries. The job still fails if all three attempts fail.

## Verification

CI retry loop passed after retrying the integration suite. The job prints `docker ps -a`, waits 15 seconds, and retries up to 3 times. The next CI run (`.github/workflows/ci.yml`) reaches the Compose validation, API image build, and runtime-template check successfully. SQL Server container starts reliably within retries.

## Prevention

Keep the integration suite serial, preserve bounded retries with diagnostics for infrastructure startup, and replace isolated per-class SQL containers with a shared fixture only after it has been designed with database cleanup and test isolation.
