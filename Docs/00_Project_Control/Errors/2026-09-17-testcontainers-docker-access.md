# Error: Testcontainers could not access Docker socket

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Test / local development

## Symptom

The Docker-backed integration suite failed before executing tests with `Docker is either not running or misconfigured`.

## Root cause

The user account was absent from the `docker` Unix group while `/var/run/docker.sock` permitted only the `root` and `docker` groups.

## Correction

Added the development user to the `docker` group. A new group shell successfully ran `docker ps` and Testcontainers started isolated SQL Server 2025 containers.

## Verification

`newgrp docker` produced a shell with `gid=docker`; `docker ps` listed the local database and Testcontainers containers. The complete Docker-backed integration suite then passed: 2 tests, 0 failures.

The original Codex shell still reproduced the permission denial on 2026-09-17. The documented `newgrp docker` workaround remains necessary until the desktop session is restarted.

## Prevention

[Local SQL Server 2025 Setup](../LOCAL_SQL_SERVER_SETUP.md) includes the Linux Docker-group fix and instructs developers not to run tests with `sudo`.
