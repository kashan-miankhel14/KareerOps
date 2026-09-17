# Observability Standard

## Logs

Structured JSON logs. Every log line for a request/workflow should carry `trace_id`, `correlation_id`, `service`, and relevant aggregate id.

Logs carry a non-sensitive tenant/workspace identifier where permitted for operational correlation. Do not log resume bodies, email bodies, OAuth tokens, raw prompts containing PII, or signed artifact URLs.

## Metrics

Suggested business metrics:

- `kareerops_opportunities_discovered_total`
- `kareerops_match_assessments_total`
- `kareerops_applications_submitted_total`
- `kareerops_resume_generation_seconds`
- `kareerops_email_send_failures_total`
- `kareerops_ai_requests_total`
- `kareerops_ai_cost_estimate_total`
- `kareerops_dlq_messages_total`

## Traces

OpenTelemetry traces should cross HTTP, RabbitMQ, AI provider calls, database operations, and workers where instrumentation supports it.

## Dashboards

1. API health
2. queue health
3. integration health
4. AI latency/cost/errors
5. business funnel
6. resume generation
7. DLQ/outbox lag
8. tenant isolation and authorization failures
9. usage, entitlement, and cost per workspace
