# CI/CD

## Implemented GitHub Actions workflows

- `.github/workflows/ci.yml` runs on pushes and pull requests to `main`. It restores the pinned .NET SDK/tooling, builds the Release solution, runs unit and Docker-backed integration tests, validates the Compose configuration, builds the API image, and verifies the required Jake ATS template exists in the final image.

The Docker-backed integration suite is serial and remains required. CI retries the full suite up to three times only for transient SQL Server 2025 container startup failures, printing Docker container status after each unsuccessful attempt.
- `.github/workflows/deploy-ec2.yml` is deliberately manual. It runs on a self-hosted GitHub Actions runner installed on the private EC2 preview, preserves the server-side `.env`, starts the Compose `app` profile, applies migrations, and checks readiness.

The deploy workflow polls `/ready` for up to two minutes after Compose starts. If readiness never passes, it prints status and the final SQL Server, migration, and API logs in the GitHub Actions job.

Add a self-hosted runner with GitHub’s default `self-hosted`, `Linux`, and `X64` labels to the private EC2 instance before using the deploy workflow. The runner builds and launches the selected revision on that server, so the workflow needs no inbound SSH access from GitHub and no EC2 key in GitHub Secrets.

The EC2 server keeps its own ignored `.env`. Do not add SQL passwords, AWS keys, Cognito values, or `.pem` files to GitHub. The repository is private; keep it private while this runner is attached.

Use [AWS_EC2_PRIVATE_PREVIEW.md](AWS_EC2_PRIVATE_PREVIEW.md) for the full first-time AWS setup.

Record each actual CI or deployment failure in [DEPLOYMENT_ERROR_LOG.md](../00_Project_Control/Errors/DEPLOYMENT_ERROR_LOG.md) and create the linked dated error record before calling the correction complete.

## Pull request pipeline

- formatting/lint;
- compile/type-check;
- unit tests;
- schema validation;
- dependency/security scan;
- AI prompt/eval smoke tests for changed AI components;
- container build test.

## Main branch

- integration tests;
- build images;
- generate SBOM where supported;
- push registry;
- deploy staging;
- smoke tests;
- manual production approval;
- deploy production.

Production deploys also run tenant-isolation, authorization, migration, and backup-health smoke checks. A deployment that changes authorization, source connectors, OAuth scopes, AI data routing, or billing requires the matching security review evidence.

## Migration safety

Database migrations must be backward compatible for rolling deployment where applicable.

## Terraform pipeline

`fmt → validate → plan → policy/security scan → manual approval → apply`
