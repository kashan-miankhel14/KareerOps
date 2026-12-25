# Error Records

This folder is the project’s error-learning record. Add an entry whenever a command, test, migration, deployment, integration, or operational check fails during development.

## Rules

- create one Markdown file per distinct error using `YYYY-MM-DD-short-description.md`;
- record observed evidence, root cause, correction, verification, and prevention work;
- redact passwords, tokens, private URLs, customer data, and personal addresses;
- link the relevant code, migration, runbook, or test;
- mark the entry **Resolved** only after the stated verification passes;
- update the existing entry if the same root cause returns.

This record is part of the engineering workflow. A fix is incomplete until its error entry identifies how the issue will be prevented or detected earlier next time.

For AWS deployment work, use [DEPLOYMENT_ERROR_LOG.md](DEPLOYMENT_ERROR_LOG.md) to track each deployment stage and [Deployment_Troubleshooting.md](../../07_DevOps/Deployment_Troubleshooting.md) for first-response commands. The individual error record remains mandatory for every actual failure.

## Index

| Date | Status | Error | Record |
|---|---|---|---|
| 2026-09-17 | Resolved | EF command copied with invalid line continuations | [Record](2026-09-17-ef-migration-command.md) |
| 2026-09-17 | Resolved | Testcontainers could not access Docker socket | [Record](2026-09-17-testcontainers-docker-access.md) |
| 2026-09-17 | Resolved | EF generated migration failed strict analyzer rule | [Record](2026-09-17-ef-generated-analyzer.md) |
| 2026-09-17 | Resolved | SQL Server Compose health check quoted its password variable literally | [Record](2026-09-17-sqlserver-healthcheck-password-expansion.md) |
| 2026-09-17 | Resolved | Integration test host read configuration before factory override | [Record](2026-09-17-integration-host-configuration-order.md) |
| 2026-09-17 | Resolved | EF migration generation used stale build output | [Record](2026-09-17-ef-no-build-stale-migration.md) |
| 2026-09-17 | Resolved | Claim type ambiguity in integration test | [Record](2026-09-17-claim-type-ambiguity.md) |
| 2026-09-17 | Resolved | Stale persistence inspection path | [Record](2026-09-17-stale-persistence-path.md) |
| 2026-09-17 | Resolved | Fit assessment endpoint had nullable workspace reference | [Record](2026-09-17-fit-assessment-nullable-workspace.md) |
| 2026-09-17 | Resolved | EF migration generation lacked its local connection string | [Record](2026-09-17-ef-migration-missing-connection-string.md) |
| 2026-09-17 | Resolved | SQL verification used a hard-coded Compose container name | [Record](2026-09-17-hardcoded-sql-container-name.md) |
| 2026-09-17 | Resolved | SQL migration verification queried the master database | [Record](2026-09-17-sqlcmd-defaulted-to-master.md) |
| 2026-09-17 | Resolved | LaTeX header line break escaped the C# string terminator | [Record](2026-09-17-resume-latex-linebreak-escaping.md) |
| 2026-09-17 | Resolved | Resume implementation violated strict nullable and analyzer rules | [Record](2026-09-17-resume-strict-build-rules.md) |
| 2026-09-17 | Resolved | Application duplicate query used an untranslatable status pattern | [Record](2026-09-17-application-linq-status-pattern.md) |
| 2026-09-17 | Resolved | Approval decision hit a row-version concurrency conflict | [Record](2026-09-17-approval-rowversion-conflict.md) |
| 2026-09-17 | Resolved | Notification endpoint required an omitted query parameter | [Record](2026-09-17-notification-query-binding.md) |
| 2026-09-17 | Resolved | New resume worker had no restored assets | [Record](2026-09-17-worker-assets-restore.md) |
| 2026-09-17 | Deferred | Resume worker image pull was deferred due to slow registry transfer | [Record](2026-09-17-worker-image-pull.md) |
| 2026-09-17 | Resolved | Documentation manifest count drifted after a new error record | [Record](2026-09-17-document-manifest-drift.md) |
| 2026-09-17 | Resolved | .NET 10 restore rejected vulnerable transitive SSH.NET dependency | [Record](2026-09-17-dotnet10-restore-vulnerability.md) |
| 2026-09-17 | Resolved | .NET 10 Testcontainers upgrade made the old builder constructor obsolete | [Record](2026-09-17-testcontainers-dotnet10-obsolete-constructor.md) |
| 2026-09-17 | Resolved | Docker Compose prefixed the declared SQL Server volume name | [Record](2026-09-17-compose-volume-prefix.md) |
| 2026-09-17 | Resolved | Health check tag array triggered the strict analyzer | [Record](2026-09-17-health-check-tag-array-analyzer.md) |
| 2026-09-17 | Resolved | SQL Server container exited without a restart policy | [Record](2026-09-17-sqlserver-container-exited.md) |
| 2026-09-17 | Resolved | Development authentication options could not be configured | [Record](2026-09-17-development-auth-options-init-only.md) |
| 2026-09-17 | Resolved | SQL Server 2025 integration containers crashed during parallel test startup | [Record](2026-09-17-integration-sqlserver-parallel-startup.md) |
| 2026-09-17 | Resolved | API container image pull reset by Microsoft Container Registry | [Record](2026-09-17-api-image-registry-connection-reset.md) |
| 2026-09-17 | Resolved | Initial Git commit had no author identity | [Record](2026-09-17-git-author-identity-missing.md) |
| 2026-09-17 | Resolved | EC2 deployment runner label did not match the workflow | [Record](2026-09-17-ec2-runner-label-mismatch.md) |
| 2026-09-17 | Investigating | API readiness check reset its first connection on EC2 | [Record](2026-09-17-api-readiness-first-connection-reset.md) |
| 2026-09-17 | Investigating | API deployment image omitted the Jake ATS resume template | [Record](2026-09-17-api-image-missing-resume-template.md) |
| 2026-09-17 | Investigating | GitHub CI SQL Server integration container startup flake | [Record](2026-09-17-github-ci-sqlserver-startup-flake.md) |
| 2026-09-17 | Resolved | CI image asset check used a shell builtin as an entrypoint | [Record](2026-09-17-ci-image-asset-check-entrypoint.md) |
| 2026-09-17 | Resolved | EC2 deployment compose command run from wrong working directory | [Record](2026-09-17-deploy-compose-wrong-directory.md) |
