# Operational Runbook

## Queue backlog

1. Check consumer health and deployment status.
2. Inspect RabbitMQ queue depth and oldest-message age.
3. Check dependency failures.
4. Scale consumer only if downstream systems can handle it.
5. Inspect DLQ before replay.

## Outbox backlog

1. Confirm database health.
2. Confirm publisher health.
3. Check broker connectivity.
4. Verify no schema incompatibility.
5. Reprocess safely; outbox publication is idempotent.

## Gmail failures

1. Determine token expiry/revocation vs provider outage.
2. Do not repeatedly send uncertain messages.
3. Check send record/idempotency key.
4. Create user action if reconnection is required.

## Resume compilation failures

1. Inspect sanitized compiler logs.
2. Confirm template/schema compatibility.
3. Do not expose raw secrets or filesystem paths.
4. Retry only transient infrastructure failures.

## Local Phase 7 worker

The resume compiler is opt-in so normal API development does not download a TeX image. Build and run it after the API has generated a queued resume version:

```bash
docker compose --profile worker build resume-compiler
docker compose --profile worker up resume-compiler
```

The SQL outbox and compilation job are durable. Restarting the worker reclaims queued or retryable jobs after their `AvailableAt` time; completed jobs are not compiled again because the job is uniquely keyed by tenant, owner, and resume version.

## Suspected tenant exposure

1. Disable the affected endpoint, signed-download path, job, or feature flag.
2. Preserve audit and request evidence without expanding sensitive logging.
3. Determine affected tenants, resources, and time range.
4. Revoke exposed credentials or URLs and invalidate sessions if warranted.
5. Follow the incident process before re-enabling access.
