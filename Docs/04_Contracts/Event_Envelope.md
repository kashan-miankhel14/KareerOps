# Event Envelope Standard

All domain events use a standard envelope.

Required metadata:

- `eventId`
- `eventType`
- `eventVersion`
- `occurredAt`
- `producer`
- `correlationId`
- `causationId`
- `tenantId`
- `ownerUserId`
- `payload`

Rules:

1. Event names are immutable once published.
2. Breaking payload changes require a new event version.
3. Consumers ignore unknown additive fields.
4. Correlation IDs flow across HTTP, queues, logs, traces, and AI run records.
5. Sensitive data should not be placed on events unless required by consumers.
6. Consumers reject or dead-letter events missing tenant context; no consumer may infer a tenant from untrusted payload data.

## Durable delivery records

The Core API stores the envelope in `workflow.outbox_messages` in the same transaction as the domain write. Consumers record `(consumerName, eventId)` in `workflow.inbox_messages` before applying a side effect, so a redelivered event is acknowledged without repeating work. `AsyncDeliveryPolicy` schedules bounded retries and moves the fifth failure to `DeadLettered`.
