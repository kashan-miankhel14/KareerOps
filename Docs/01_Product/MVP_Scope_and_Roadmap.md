# MVP Scope and Roadmap

## Version 1 implementation state

The local Version 1 flow is implemented: manual opportunity → explainable fit → action → Jake ATS resume source → candidate approval → application record. The Decision Studio provides this flow at `/app` with separate complete dark and light themes. Async records and the resume worker boundary are also implemented; external connectors and public SaaS operations remain later milestones.

## MVP 0 — Foundation

Deliverables:

- monorepo/repository layout;
- local Docker Compose;
- SQL Server migrations;
- identity/auth baseline;
- tenant workspace and membership baseline;
- shared event envelope;
- observability baseline;
- CI lint/test/build.

## MVP 1 — Complete vertical slice

Flow:

`Manual Job → Normalize → Match → Action → Prepare → Approval → Application Record`

Build:

- candidate profile;
- evidence records;
- manual job intake;
- AI extraction;
- deterministic eligibility;
- basic fit scoring;
- opportunity UI;
- action items;
- application state machine;
- workspace isolation tests and usage metering baseline.

## MVP 2 — Async architecture

- RabbitMQ;
- transactional outbox/inbox;
- idempotent consumers;
- DLQ/retry policies;
- event history.

## MVP 3 — Resume system

- resume variants;
- claim policies;
- generation manifest;
- LaTeX worker;
- object storage;
- resume versioning.

## MVP 4 — Gmail

- OAuth;
- email draft and approval;
- send flow;
- thread correlation;
- recruiter classification;
- follow-up actions.

## MVP 5 — GitHub evidence

- webhook/OAuth;
- repository analyzer;
- evidence proposals;
- approval flow.

## MVP 6 — Connectors and analytics

- Apify and selected public sources;
- government/training/SAP connectors;
- funnel analytics;
- dashboard projections.

## MVP 7 — Cloud/DevOps showcase

- Terraform;
- staging/production environments;
- Kubernetes/Helm deployment target;
- OpenTelemetry/Grafana/Prometheus/Loki;
- autoscaling demonstrations.

## SaaS expansion

The hosted product is tenant-scoped from its first release. After the candidate product is stable, add:

- tenant model;
- plans/quotas;
- billing;
- onboarding;
- tenant-scoped secrets;
- admin/support tools;
- abuse controls;
- terms/privacy/compliance workflows.
