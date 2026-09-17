# Non-Functional Requirements

## Reliability

- Event consumers must be idempotent.
- External side effects require idempotency keys where supported.
- Critical producer-side event publication uses transactional outbox.
- Consumers use inbox/deduplication records.
- Failed messages are retried then dead-lettered.

## Performance targets for portfolio deployment

- Typical read APIs: p95 < 500 ms excluding external providers.
- Dashboard read model: p95 < 300 ms.
- Job extraction async completion: target < 30 s under normal provider conditions.
- Resume compilation: target < 20 s.

## Security

- TLS in transit.
- Encrypted secrets and OAuth refresh tokens.
- Least-privilege scopes.
- Audit log for important mutations and external actions.
- Sandboxed LaTeX compilation.
- No secrets in logs.
- Tenant isolation is enforced in server-side authorization, database queries, background jobs, object storage access, and signed-download issuance.
- Privileged support access is time-bounded, audited, and limited to the minimum necessary data.

## Privacy

- User can export and delete core profile data.
- User can disconnect integrations and revoke local token storage.
- Retention policy is documented per data category.
- Public SaaS release has published Terms, Privacy Policy, subprocessor inventory, and a support contact.

## Maintainability

- Service contracts are versioned.
- ADRs document significant technical decisions.
- Structured logging, metrics, and tracing are standard.
- Every production service has health/readiness endpoints.

## Cost

Initial deployment must support a low-cost one-member-workspace mode. Managed Kubernetes is not required for the first hosted version.
