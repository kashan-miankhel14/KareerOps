# ADR-013-Tenant-First-Candidate-SaaS — Launch with One-Member Tenant Workspaces

**Status:** Accepted

## Decision

Create a tenant workspace for every account in the first hosted release. Tenant-owned aggregates, jobs, events, artifacts, AI runs, usage records, and audit records carry `tenant_id`; candidate data also carries `owner_user_id`. The initial workspace UI is intentionally simple and contains one member.

## Context

KareerOps is intended to be a production SaaS, not a personal deployment later converted into one. Tenant isolation and account lifecycle are security boundaries that need to be proven before external users trust the product.

## Consequences

The first release includes workspace creation, membership resolution, tenant-safe authorization, isolation tests, and usage metering. It defers enterprise hierarchies, seat billing, complex team permissions, and institutional administration until demand justifies them.
