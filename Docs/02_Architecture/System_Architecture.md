# System Architecture

## Logical services

Start with seven primary logical services plus workers. They may share one SQL Server 2025 instance and may initially be co-deployed, while maintaining strict module and schema ownership. This is a tenant-scoped SaaS from the first hosted release.

1. **Gateway/BFF (.NET)** — auth validation, tenant/workspace resolution, request aggregation, rate limits.
2. **Profile & Evidence Service (.NET)** — profile, evidence, claims, verification, preferences.
3. **Opportunity Service (.NET)** — opportunities, companies, source metadata, deduplication.
4. **Application & Workflow Service (.NET)** — applications, action items, approvals, state transitions.
5. **Communication Service (.NET)** — contacts, email correlation, outbound communication records.
6. **Intelligence Service (Python/FastAPI)** — extraction, classification, matching assistance, generation, AI gateway.
7. **Connector Service (Python)** — approved source adapters, import orchestration, source-policy enforcement, and manual-import support.
8. **Usage & Entitlements Module (.NET)** — usage ledger, quotas, plan checks, and later billing-provider integration.

Workers:

- LaTeX worker;
- email webhook/polling worker;
- GitHub webhook/analyzer worker;
- outbox publishers;
- projection builders.

## Shared infrastructure

- SQL Server 2025 with native vector support;
- RabbitMQ;
- Redis;
- S3/MinIO object storage;
- OpenTelemetry Collector;
- Prometheus/Grafana/Loki;
- secret manager in hosted environments.
- tenant-scoped authorization policy layer and usage ledger.

## Key architectural rule

Services own data logically. A service must not treat another service's tables as an internal API. Every request and asynchronous job validates tenant and owner context before reading data or causing a side effect.

## Primary asynchronous flows

- opportunity discovery and normalization;
- AI extraction;
- matching;
- resume generation;
- communication processing;
- GitHub evidence proposals;
- dashboard projection updates;
- notifications.

## Primary synchronous flows

- user-facing CRUD;
- approvals;
- view/query APIs;
- explicit preparation commands where immediate validation is needed.
