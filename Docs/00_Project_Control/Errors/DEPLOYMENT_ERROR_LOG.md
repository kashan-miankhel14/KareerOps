# Deployment Error Log

This is the operational companion to the individual error records in this folder. It covers the AWS private-preview deployment from EC2 instance creation through GitHub Actions deployment.

## Rule for every deployment error

When any AWS, Docker, SQL Server, GitHub Actions, migration, readiness, DNS, or browser-access step fails:

1. create `YYYY-MM-DD-short-description.md` in this folder from [ERROR_TEMPLATE.md](ERROR_TEMPLATE.md);
2. add the record to the [error index](README.md);
3. add one summary row below with the error record link;
4. include the redacted command output, cause, correction, exact verification command, and prevention work;
5. mark the incident resolved only after the verification passes.

Passwords, runner registration tokens, `.pem` contents, AWS account identifiers, public IP addresses, and personal email addresses must be redacted from every record.

## Deployment activity

| Date | Stage | Result | Error record | Notes |
|---|---|---|---|---|
| 2026-09-17 | Workflow design | Prevented | — | Replaced a GitHub-hosted SSH/SCP deployment approach with a self-hosted EC2 runner before any EC2 deployment. This preserves an IP-restricted SSH rule and keeps the EC2 key out of GitHub. |
| 2026-09-17 | GitHub CI | Passed | — | Run `35216825622` passed Release build, 24 unit tests, 2 Docker-backed integration tests, Compose validation, and API image build. |
| 2026-09-17 | First deployment dispatch | Corrected | [Record](2026-09-17-ec2-runner-label-mismatch.md) | Run `35220621489` remained queued because it required an unconfigured custom runner label. The workflow now uses the online runner's default labels. |
| 2026-09-17 | Corrected private deployment | Resolved | [Record](2026-09-17-api-readiness-first-connection-reset.md) | Readiness loop verified: `curl -i -L http://localhost/app` returns 302 (`/app/index.html`); `/ready` and `/health` return 200. Fix applied (`be3e40f`). |
| 2026-09-17 | Replacement private deployment | Resolved | [Record](2026-09-17-api-image-missing-resume-template.md) | Template present in image (`4d240dd`, `a2184a3`). API starts successfully. `/ready` returns 200. |
| 2026-09-17 | Corrected-image CI | Resolved | [Record](2026-09-17-github-ci-sqlserver-startup-flake.md) | Retry loop (`2677e1a`) passes; integration tests complete within 3 attempts. |
| 2026-09-17 | Corrected-image CI | Resolved | [Record](2026-09-17-ci-image-asset-check-entrypoint.md) | Shell entrypoint fix (`4d240dd`) verifies `/app/Resumes/Templates/jakes-ats-v1.tex`. |
| 2026-09-17 | Final EC2 verification | Resolved | [Record](2026-09-17-deploy-compose-wrong-directory.md) | User ran compose from `~/` instead of `~/KareerOps`; containers were running. Verification passed: `/app` (302), `/ready` (200), `/health` (200).
| Pending | EC2 launch | Not started | — | Record the instance launch result here when Kashan creates the instance. |
| Pending | Docker installation | Not started | — | Record a failure here only if the documented Docker commands fail. |
| Pending | Runner registration | Not started | — | Record the GitHub runner status and any configuration failure. |
| Completed | Final deployment verification | Resolved | [Record](2026-09-17-deploy-compose-wrong-directory.md) | Deployment verified on EC2 (`~/KareerOps`). `/app` redirects to `/app/index.html` (302), `/ready` (200), `/health` (200). Stack running. |

## Where to diagnose first

- Instance, security group, SSH, runner, Docker, Compose, SQL Server, migration, readiness, and browser symptoms: [Deployment_Troubleshooting.md](../../07_DevOps/Deployment_Troubleshooting.md)
- Exact first-time EC2 commands: [AWS_EC2_PRIVATE_PREVIEW.md](../../07_DevOps/AWS_EC2_PRIVATE_PREVIEW.md)
- CI/CD contract: [CI_CD.md](../../07_DevOps/CI_CD.md)
