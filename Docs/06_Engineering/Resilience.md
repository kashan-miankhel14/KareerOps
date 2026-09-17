# Resilience Strategy

## External calls

Every provider integration defines:

- timeout;
- retryable status/errors;
- backoff strategy;
- circuit-breaker threshold where useful;
- idempotency approach;
- user-facing failure behavior.

## Queue consumers

- bounded retries;
- poison message handling;
- dead-lettering;
- idempotent processing.

## Database

- optimistic concurrency for user-edited/versioned records;
- migrations deployed before dependent code when required;
- backups and restore tests in hosted environments.

## Graceful degradation

If AI is unavailable, users must still be able to view/edit profiles, manually record applications, and access previously generated artifacts.

If a connector is disabled for source-policy, provider, or security reasons, the application preserves the source reference and offers manual text/URL intake instead of retrying unauthorized access.
