# ADR-011-SaaS-Ready-Single-User — Superseded by Tenant-First Candidate SaaS

**Status:** Superseded by ADR-013

## Historical decision
Keep v1 personal but ensure root aggregates, background jobs, integrations, artifacts, and audit records have explicit owner context.

## Supersession reason
The product is intended to launch as a proper SaaS. A one-member workspace is the appropriate scope control; postponing tenant enforcement creates a risky migration before public beta.

## Consequences
ADR-013 introduces `tenant_id` and workspace membership from the first hosted migration while deferring complex organization and billing features.
