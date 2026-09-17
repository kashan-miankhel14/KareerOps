# Testing Strategy

## Test pyramid

### Unit
Business rules, state machines, scoring rules, claim policies.

### Integration
Use Testcontainers for SQL Server 2025, RabbitMQ, Redis, and object storage where practical.

### Contract
Validate REST schemas and event schemas. Consumer-driven contracts may be added for critical cross-service APIs.

### End-to-end
Playwright covers key user journeys.

### AI evaluation
Fixed datasets and grounding assertions.

## High-value test cases

- duplicate event does not resend email;
- failed RabbitMQ publish after database commit is recovered by outbox publisher;
- resume generator cannot use unverified claim;
- rejected approval cannot trigger send;
- tenant/owner isolation tests;
- member role tests prove advisor access cannot bypass candidate approval or integration ownership;
- tenant context is required for API queries, events, jobs, AI runs, and artifact downloads;
- application state machine rejects illegal transition;
- URL importer blocks private network SSRF targets;
- Gmail webhook replay is ignored;
- LaTeX worker rejects dangerous input and times out safely.

## Definition

A feature is incomplete if only the happy path is tested for a workflow that has external side effects.
