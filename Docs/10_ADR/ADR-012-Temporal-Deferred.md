# ADR-012-Temporal-Deferred — Defer Temporal Until Workflow Complexity Requires It

**Status:** Proposed

## Decision
Use application workflows + Hangfire/Celery/RabbitMQ first. Introduce Temporal when long-running durable workflows become difficult to manage safely.

## Context
Prevents introducing a heavy platform before the problem exists.

## Consequences
Migration should focus on cross-day approval/follow-up workflows first, preserving tenant context, approvals, and idempotency across each durable step.
