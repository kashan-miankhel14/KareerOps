# API Contract Guidelines

## General

- REST/JSON for user-facing synchronous APIs.
- `/api/v1/...` versioning.
- RFC 7807-style problem details for errors.
- Cursor pagination for feeds.
- Idempotency keys for user actions that can trigger external side effects.
- Authentication resolves tenant and membership server-side; clients may select only from memberships they hold.
- Every response and problem detail includes a trace identifier. Authorization failures must not disclose whether a cross-tenant resource exists.

## Representative endpoints

### Profile

`GET /api/v1/profile/current`

`PUT /api/v1/profile/current`

`GET /api/v1/evidence`

`POST /api/v1/evidence`

`POST /api/v1/evidence/{id}/verify`

`POST /api/v1/evidence/{id}/revoke`

`GET /api/v1/claims`

`POST /api/v1/claims`

`POST /api/v1/claims/{id}/verify`

`POST /api/v1/claims/{id}/revoke`

Evidence and claim verification/revocation require a reason. The server records the acting user, reason, action, and timestamp in the Truth Layer audit trail.

### Workspace

`GET /api/v1/workspaces/current`

`GET /api/v1/workspaces/current/members`

`POST /api/v1/workspaces/current/invitations`

### Opportunities

`POST /api/v1/opportunities/manual`

`PUT /api/v1/opportunities/{id}`

`POST /api/v1/opportunities/import-url`

`GET /api/v1/opportunities`

`GET /api/v1/opportunities/{id}`

`POST /api/v1/opportunities/{id}/match`

`GET /api/v1/opportunities/{id}/assessments`

`POST /api/v1/opportunities/{id}/match` creates an immediate deterministic assessment from current verified skill evidence. The response includes the scoring version, score, confidence, eligibility-review state, and human-readable explanations. Assessment input snapshots are retained server-side for reproducibility.

### Actions and approvals

`GET /api/v1/actions`

`POST /api/v1/actions/{id}/complete`

The action feed is tenant- and owner-scoped. Completing an already completed action is idempotent; dismissed or expired actions return `409`.

`GET /api/v1/approvals`

`POST /api/v1/approvals/{id}/approve`

`POST /api/v1/approvals/{id}/reject`

Approval requests are candidate-owned. Approval and execution use an expected-state conditional update; an already decided, expired, or competing request returns `409`. Each decision is retained as immutable history.

### Applications

`POST /api/v1/opportunities/{id}/prepare-application`

`GET /api/v1/applications/{id}`

`POST /api/v1/applications/{id}/transition`

Preparing an application creates `AwaitingApproval` state and a seven-day `SubmitApplication` approval bound to the application, current opportunity version, and selected immutable resume version. `Applied` can be recorded only when that exact approval is current and approved. This API records a candidate's manual external submission; it does not automate a third-party application submission.

### Resumes

`GET /api/v1/resumes/variants`

`POST /api/v1/resumes/variants`

`POST /api/v1/resumes/variants/{id}/generate`

`GET /api/v1/resumes/versions/{id}/manifest`

The generation response is an immutable LaTeX source artifact and manifest. It contains only claims with current verified evidence at generation time; every rendered claim links to the supporting evidence identifiers. PDF compilation runs later in an isolated worker.

### Usage

`GET /api/v1/workspaces/current/usage`

### Notifications

`GET /api/v1/notifications?unreadOnly=true`

`GET /api/v1/notifications/unread-count`

`POST /api/v1/notifications/{id}/read`

Notifications are tenant and owner scoped. A notification request is durable before delivery and may be retried by a worker; marking it read is idempotent. The in-app response contains only the minimum action context and never includes raw source or profile content.

## Error example

```json
{
  "type": "https://kareerops.dev/problems/claim-not-verified",
  "title": "Claim is not verified",
  "status": 409,
  "detail": "Terraform cannot be used in this resume because no approved evidence supports it.",
  "traceId": "..."
}
```
