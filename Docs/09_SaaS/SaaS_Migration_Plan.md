# SaaS Migration Plan

## SaaS delivery model

KareerOps launches as a candidate SaaS. The product domain is naturally SaaS-compatible because most capabilities are user-specific workflows over integrations, evidence, opportunities, applications, and generated artifacts.

The correct strategy is **tenant-first, one-member workspace first, collaboration later**.

## Required from the first hosted release

- every root aggregate has a tenant and owner;
- authorization occurs in the application layer, not only UI;
- external integrations are per user/tenant;
- audit logs identify actor and owner;
- usage is measurable;
- AI cost is traceable per user/workflow;
- secrets are isolated;
- object storage keys include ownership namespaces;
- background jobs carry owner context.
- APIs, jobs, AI context, artifact URLs, and audit records enforce tenant context.
- usage is recorded per workspace, even before payments are enabled.

## Defer until demand requires it

- complex organization hierarchy;
- enterprise SSO;
- seat billing;
- team roles;
- multi-region infrastructure;
- dozens of plans;
- elaborate admin tooling.

## Expansion sequence

1. candidate workspace with tenant isolation, onboarding, account lifecycle, and measured usage;
2. limited beta with support, privacy, retention, and backup/restore operations;
3. candidate plans, quotas, and billing after repeat-use validation;
4. coach permissions and collaboration workflows;
5. institution controls, reporting, and support maturity;
6. wider release based on retention, cost, and safety evidence.
