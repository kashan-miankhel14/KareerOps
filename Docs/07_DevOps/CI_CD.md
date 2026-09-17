# CI/CD

## Implemented GitHub Actions workflows

- `.github/workflows/ci.yml` runs on pushes and pull requests to `main`. It restores the pinned .NET SDK/tooling, builds the Release solution, runs unit and Docker-backed integration tests, validates the Compose configuration, and builds the API image.
- `.github/workflows/deploy-ec2.yml` is deliberately manual. It uploads the selected Git revision to the private EC2 preview through GitHub Secrets, preserves the server-side `.env`, starts the Compose `app` profile, applies migrations, and checks readiness.

Configure these repository secrets before using the deploy workflow:

| Secret | Value |
|---|---|
| `EC2_HOST` | EC2 public IPv4 address or later the domain hostname |
| `EC2_USER` | `ubuntu` for an Ubuntu EC2 image |
| `EC2_SSH_KEY` | Full contents of the private `.pem` key file |

The EC2 server keeps its own ignored `.env`. Do not add SQL passwords, AWS keys, Cognito values, or `.pem` files to GitHub.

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
