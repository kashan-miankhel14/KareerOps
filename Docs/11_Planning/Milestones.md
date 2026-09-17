# Milestones

## M0 — Repository alive

- repository structure;
- CI;
- Docker Compose dependencies;
- service health endpoints;
- initial database migrations;
- tenant workspace, membership, and tenant-resolution baseline;
- OpenTelemetry baseline.

## M1 — Candidate profile + manual opportunity

- profile CRUD;
- evidence CRUD;
- manual URL/text ingestion;
- opportunity UI.
- source-policy registry and manual import fallback.
- tenant-isolation checks for profile and opportunity paths.

## M2 — Matching + action engine

- hard eligibility rules;
- skill/semantic fit;
- match explanation;
- action items.

## M3 — Async platform

- RabbitMQ;
- outbox/inbox;
- retry/DLQ;
- event tracing.

## M4 — Resume generation

- claim policies;
- resume JSON;
- LaTeX worker;
- versioning;
- evidence inspector.

## M5 — Application workflow

- approval inbox;
- state machine;
- application timeline;
- duplicate-application policy.
- candidate-owned approval enforcement and advisor proposal policy.

## M6 — Gmail

- OAuth;
- send approved application;
- inbound classification;
- follow-up actions.

## M7 — GitHub + evidence proposals

- webhook;
- analyzer;
- proposed evidence;
- approval.

## M8 — Cloud + observability

- hosted staging;
- Terraform;
- dashboards;
- backup/restore;
- deployment pipeline.
- cost budgets, usage dashboard, and source connector kill switches.

## M9 — Connectors + analytics

- selected high-value connectors;
- government/training support;
- funnel analytics;
- dashboard projections.

## M10 — Public SaaS beta

- one-member workspace onboarding;
- export, deletion, retention, and support processes;
- tenant isolation across API, jobs, artifacts, and AI context;
- limited beta feature flags;
- publishable Terms, Privacy Policy, provider inventory, and support contact.

## M11 — Commercial candidate plan

- entitlement enforcement;
- billing-provider integration;
- trial/cancellation behavior;
- cost-per-workspace review;
- abuse and rate-limit controls.
