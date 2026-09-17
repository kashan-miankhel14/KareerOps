# Event-Driven Architecture

## Principles

- Events describe completed facts.
- Commands request work.
- Event contracts are versioned.
- Delivery is assumed at-least-once.
- Consumers are idempotent.
- Domain writes and event publication use the transactional outbox pattern.

## Standard event envelope

```json
{
  "eventId": "uuid",
  "eventType": "kareerops.application.submitted.v1",
  "eventVersion": 1,
  "occurredAt": "ISO-8601",
  "producer": "application-service",
  "correlationId": "uuid",
  "causationId": "uuid-or-null",
  "tenantId": "uuid",
  "ownerUserId": "uuid",
  "payload": {}
}
```

## Outbox

A domain transaction writes both the state change and an outbox record. A publisher later forwards the event to RabbitMQ and marks it published. The current SQL Server implementation persists the outbox record and exposes the delivery state needed by that publisher.

## Inbox/idempotency

Consumers persist processed `eventId` values or use idempotency keys appropriate to the consumer. Duplicate events return success without repeating the side effect. The inbox uniqueness key is `(consumerName, eventId)`.

Consumers validate that the event's tenant context is present and authorize any credential or artifact access against that context before work begins.

## Retry policy

Use bounded exponential backoff with deterministic jitter. The shared policy retries four times and dead-letters the fifth failure; permanent failures can be dead-lettered immediately by the adapter.

## Dead letters

Every critical queue has a dead-letter path and operational dashboard. Dead-lettering creates a high-priority operational action when user work may be blocked.
