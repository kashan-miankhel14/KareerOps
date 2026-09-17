# ADR-006-Outbox-Inbox — Use Transactional Outbox and Idempotent Inbox Processing

**Status:** Accepted

## Decision
Persist events with domain transactions and publish asynchronously; consumers deduplicate by event id.

## Context
Prevents lost events and duplicate side effects in at-least-once delivery.

## Consequences
Requires outbox publisher and cleanup strategy. The outbox envelope contains tenant and owner context, and consumers reject work with missing or invalid context.
