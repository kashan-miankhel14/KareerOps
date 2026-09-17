# Multi-Tenancy Design

## Recommended model

Start SaaS with shared application services and shared SQL Server 2025, using `tenant_id` on tenant-owned aggregates from the first hosted migration. A one-member candidate workspace is a tenant; this is a small user experience, not a weaker security model.

For very sensitive or enterprise customers, database-per-tenant can be considered later, but it is unnecessary initially.

## Authorization

Every request resolves:

`Actor → Tenant → Membership/Role → Resource ownership → Policy`

Never trust a tenant id supplied by the browser without server-side membership validation.

Use application authorization as the primary control. Evaluate SQL Server Row-Level Security as a defense in depth measure for high-risk tables only after its predicate, connection-pooling, and operational consequences are tested.

## Background processing

Every queue message/work item carries tenant/owner context. Consumers revalidate access for operations that use external credentials.

## Storage

Object keys:

`tenants/{tenantId}/users/{userId}/resumes/{resumeVersionId}.pdf`

## Isolation tests

Automated tests must prove that user A cannot query, mutate, download, or trigger actions against user B's records.

They must also prove that a revoked member loses access, an advisor cannot approve candidate-owned actions, a job cannot run under another tenant's credentials, and an artifact URL cannot be issued across a tenant boundary.
