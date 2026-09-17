# Phase 6 — Application Workflow and Approvals

**Status:** Complete

## Objective

Let a candidate prepare an application from an owned resume, approve the exact package, manually record external submission, and retain immutable decision and state history.

## Implemented foundation

- `application.applications` stores the tenant-owned opportunity, resume version, current status, timestamps, and row version;
- `application.application_state_history` stores every state change, its source, reason, actor, linked approval, and timestamp;
- `application.approval_requests` stores an approval type, current state, seven-day expiry, and a fingerprint of the exact application package;
- `application.approval_decisions` retains each requested, approved, rejected, expired, or executed status change;
- `ApplicationWorkflowAndApprovals` is applied to the local SQL Server 2025 database;
- `POST /api/v1/opportunities/{id}/prepare-application` creates an application in `AwaitingApproval` and a `SubmitApplication` approval;
- `GET /api/v1/approvals`, `POST /api/v1/approvals/{id}/approve`, and `POST /api/v1/approvals/{id}/reject` implement candidate-owned approval decisions;
- `GET /api/v1/applications`, `GET /api/v1/applications/{id}`, and `POST /api/v1/applications/{id}/transition` expose the workflow and history.

## Safety rules

- an active application prevents another active preparation for the same opportunity;
- a submission cannot be recorded until the candidate approves the request;
- approval fingerprints bind approval to the application ID, opportunity version, and immutable resume version;
- an expired, changed, already-decided, or competing approval resolves to `409`, never an unhandled server error;
- recording `Applied` marks the exact approval as `Executed` and records the state change;
- this phase records manual external submission only. It does not submit applications to Indeed, LinkedIn, or any third-party site.

## Exit gate

An authenticated owner can prepare one application for an opportunity, approve or reject it, record a manual submission only after current approval, and inspect the full state history. A foreign or revoked workspace cannot access the application, approval, or history.

## Acceptance evidence

On 2026-09-17:

- `dotnet build KareerOps.sln --configuration Release --no-restore` passed with zero warnings;
- unit tests passed: 21 passed, 0 failed;
- Docker-backed SQL Server integration tests passed: 2 passed, 0 failed;
- local `KareerOps.__EFMigrationsHistory` includes `20260917052152_ApplicationWorkflowAndApprovals`.

The integration test verifies denied pre-approval submission, successful candidate approval, successful transition to `Applied`, two history records, duplicate-active-application denial, and cross-workspace denial.
