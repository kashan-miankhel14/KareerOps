# Security Threat Model

## Sensitive assets

- OAuth refresh/access tokens;
- resume and profile PII;
- recruiter communication;
- email addresses and phone numbers;
- generated application artifacts;
- provider API keys;
- audit logs;
- private repository metadata.

## Threats and controls

### Token theft
Controls: encrypted storage, secret manager/KMS, least privilege, no token logging, rotation/revocation support.

### Cross-tenant data exposure
Controls: server-side workspace resolution, tenant-aware repository policies, query and artifact-download tests, integration isolation, tenant context in jobs/events, and audited support access.

### Account takeover and invitation abuse
Controls: modern identity provider/session controls, MFA where supported, verification of invitation acceptance, rate limits, audit logs, secure recovery flows, and suspicious-activity alerts.

### Prompt injection from job/email/web content
Controls: treat external text as untrusted data, strict tool permissions, schema validation, no model authority to execute external actions, approval gates.

### Malicious LaTeX content
Controls: fixed templates, escaping, no shell escape, isolated container, readonly filesystem where possible, CPU/memory/time limits.

### SSRF from URL imports
Controls: URL allow/deny policy, DNS/IP validation, block private/link-local ranges, fetch through controlled connector service.

### Webhook spoofing
Controls: signature verification, replay protection, timestamp checks.

### Duplicate external side effects
Controls: idempotency keys, send records, transactional outbox.

### Sensitive logs
Controls: structured redaction policy, field allowlists, secret scanners.

### Source-policy breach
Controls: connector registry with owner, permission basis, terms-review date, rate limits, kill switch, and manual import fallback. No unofficial scraping or auto-submission on Indeed or LinkedIn.

## Security review trigger

A review is required when adding a new OAuth scope, external side effect, public webhook, file parser/compiler, tenant boundary, or billing flow.
