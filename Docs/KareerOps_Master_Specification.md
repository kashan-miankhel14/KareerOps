# KareerOps — Master Engineering Specification

## Definition

KareerOps is a multi-tenant, event-driven, AI-assisted career operations SaaS. It helps candidates and authorized supporters qualify opportunities, prepare truthful role-specific material, manage applications and communication, and act on prioritized next steps while preserving the candidate's control over consequential decisions.

## Architecture summary

- KareerOps Decision Studio web application served by the ASP.NET Core host for Version 1; a future standalone web client may preserve the same API contracts.
- ASP.NET Core core business services.
- FastAPI/Python AI and approved connector services.
- SQL Server 2025 canonical store with native vector support.
- RabbitMQ event backbone.
- Redis caching/locks/rate limits.
- S3/MinIO artifacts.
- OAuth integrations.
- LaTeX resume worker.
- OpenTelemetry/Prometheus/Grafana/Loki observability.
- Docker first; Terraform/Helm/Kubernetes supported progressively.

## Core differentiators

1. Truth Layer / Evidence & Provenance.
2. Action Engine.
3. Generic Approval domain.
4. Deterministic eligibility separated from fit.
5. Explicit AI uncertainty.
6. AI model gateway and prompt registry.
7. Generation manifests for auditability.
8. Transactional outbox/inbox and idempotency.
9. Versioned event contracts.
10. Tenant-first ownership, authorization, metering, and audit boundaries.

## Build philosophy

KareerOps should be built as a product, not a technology checklist. Every added component must solve a concrete domain or operational problem.

Begin with one complete tenant-scoped vertical slice, then add integrations, distributed complexity, cloud infrastructure, and commercial capability only after the prior layer works end to end. Logical service boundaries remain the target architecture; early deployments may co-deploy compatible services while preserving contracts and data ownership.

The rest of this pack contains the authoritative working documents for each discipline.

## Version 1 implementation state

The implemented local vertical slice runs on .NET 10 and SQL Server 2025. It exposes the Decision Studio at `/app`, including manual opportunity intake, evidence and claim verification, explainable fit, Jake ATS resume source generation, candidate approval, and application recording. The interface is responsive and provides separate complete dark and light themes. The Version 1 container launch path is documented in `07_DevOps/Version_1_Deployment.md`.
