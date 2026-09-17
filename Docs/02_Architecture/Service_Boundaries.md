# Service Boundaries and Ownership

| Domain | Owns | Must not own |
|---|---|---|
| Identity | users, tenants, memberships, sessions, auth metadata | career profile business data |
| Profile | candidate profile, evidence, claims, preferences | applications |
| Opportunity | opportunities, companies, sources, dedup | user profile facts |
| Application/Workflow | applications, state history, actions, approvals | raw mailbox |
| Communication | contacts, threads, messages metadata, send records | application state truth |
| Intelligence | AI runs, prompt/model metadata, extraction results | canonical business entities |
| Connector | source adapters, crawl runs, raw intake | normalized opportunity truth |
| Audit | immutable audit records | domain workflows |
| Billing/Usage | entitlements, usage ledger, billing-provider references | payment-provider data beyond necessary references |

## Boundary interaction rules

- Canonical entities live in one domain only.
- Cross-domain data required for high-volume reads should use projections.
- Commands that cause external side effects require a validated approval token/reference unless policy says otherwise.
- Events contain stable identifiers and necessary facts, not entire database rows.
- Every owned aggregate, command, event, artifact, AI run, and background job has `tenant_id`; candidate-owned data also has `owner_user_id`. The resume compilation job is persisted in the resume schema and executed in a separate worker container.
- A service resolves tenant membership from authenticated identity and never trusts a tenant identifier supplied by the browser as authorization.
