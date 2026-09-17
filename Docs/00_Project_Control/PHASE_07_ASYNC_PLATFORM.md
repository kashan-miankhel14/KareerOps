# Phase 7 — Asynchronous platform and notifications

**Status:** Complete  
**Completed:** 2026-09-17

## Objective

Create a durable, tenant-safe handoff for work that must outlive an HTTP request. Domain writes now commit an event and the user-facing notification request with the state change. Delivery adapters can retry safely and move poison work to a dead-letter state.

## Delivered

- `workflow.outbox_messages` stores the versioned event envelope, correlation and causation identifiers, tenant and owner context, availability time, attempt count, lock state, and last error.
- `workflow.inbox_messages` provides consumer-level `(ConsumerName, EventId)` uniqueness for at-least-once delivery deduplication.
- `workflow.notification_requests` stores tenant-scoped in-app or email delivery intents, delivery state, retry metadata, and read state.
- `AsyncDeliveryPolicy` applies bounded exponential backoff with deterministic jitter and dead-letters on the fifth failed attempt.
- Application preparation, approval decisions, application stage changes, and resume generation write outbox events transactionally.
- Application approval and resume generation create in-app notification or compilation work requests in the same transaction.
- `GET /api/v1/notifications`, `GET /api/v1/notifications/unread-count`, and `POST /api/v1/notifications/{id}/read` are tenant and owner scoped and preserve authorization behavior for revoked memberships.
- `resume.resume_compilation_jobs` is the isolated PDF worker boundary. The worker runs `pdflatex` and `pdftotext` without a shell, validates extracted text, writes a tenant/owner namespaced artifact key, retries failures, and emits `kareerops.resume.compiled.v1`.
- Docker Compose includes the opt-in `worker` profile and a named artifact volume. SQL Server data remains on the existing named volume.
- Migration `20260917054429_AsyncWorkflowFoundation` is checked in and applied to the local SQL Server 2025 database.

## Verification

- Release solution build passes with zero warnings and zero errors, including `KareerOps.ResumeCompiler`.
- Unit suite passes: 24 tests.
- Docker-backed integration suite passes: 2 tests. The vertical flow verifies notification listing/read behavior, revoked-workspace denial, tenant context in every outbox envelope, and a queued compilation job.
- `docker compose config --quiet` passes with the worker profile definition.

## Deliberate next slice

RabbitMQ publication, email provider delivery, S3/MinIO artifact upload, and operational dashboards remain Phase 8 integration work. The database records and worker contract are stable so those adapters can be added without changing the user-facing domain transactions.
