# EC2 deployment runner label mismatch

**Date:** 2026-09-17
**Status:** Resolved
**Area:** Deployment

## Symptom

The manually dispatched `Deploy private preview to EC2` GitHub Actions run remained queued and did not start a deployment.

## Evidence

GitHub Actions run `35220621489` was queued. The connected EC2 runner `ip-172-31-31-19` was online with labels `self-hosted`, `Linux`, and `X64`. The workflow additionally required `kareerops-preview`, which was absent.

## Root cause

The workflow required a custom runner label that was not part of GitHub's default Linux runner registration labels and was not configured on the EC2 runner.

## Correction

Changed `.github/workflows/deploy-ec2.yml` to target the runner's standard labels: `self-hosted`, `Linux`, and `X64`. Updated the deployment, CI/CD, and build-book instructions to match.

## Verification

After the corrected workflow is pushed, dispatch a new manual deployment. GitHub must assign the job to the online EC2 runner and complete the Compose readiness check.

## Prevention

Use only default runner labels for this single private-preview EC2 runner. If multiple runners are added later, document and verify required custom labels before a workflow depends on them.
