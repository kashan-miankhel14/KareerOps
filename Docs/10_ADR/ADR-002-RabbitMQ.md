# ADR-002-RabbitMQ — Use RabbitMQ for Asynchronous Messaging

**Status:** Accepted

## Decision
Use RabbitMQ as the initial event/message broker.

## Context
Good fit for routing, work queues, retries/DLQ, operational familiarity, and portfolio value.

## Consequences
At-least-once delivery requires idempotent consumers and outbox/inbox patterns. Events and consumers carry and validate tenant context before using credentials, artifacts, or tenant-owned data.
