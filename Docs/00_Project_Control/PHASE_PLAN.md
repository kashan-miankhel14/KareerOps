# Delivery Phase Plan

Each phase has a documented objective, executable artifacts, verification evidence, and an explicit exit gate. Work may continue inside a phase until its gate is met; the next phase does not erase unfinished work from the prior one.

| Phase | Outcome | Exit gate |
|---|---|---|
| 0 | Repository, SQL Server 2025 local environment, build rules, living project control | Build/test baseline and local environment verification record |
| 1 | Tenant workspace, membership, authentication, authorization boundary | Two-workspace isolation tests pass |
| 2 | Candidate profile, evidence, and Truth Layer | Verified-claim policies and audit history pass |
| 3 | Manual opportunity intake and normalization | User can enter/correct a job in a tenant workspace |
| 4 | Eligibility, fit, explanation, and action engine | Explainable match creates a deduplicated next action |
| 5 | Resume generation and artifacts | Only verified claims enter a versioned generated artifact |
| 6 | Application workflow and approvals | Candidate-controlled approval and state history pass |
| 7 | Asynchronous platform and notifications | Outbox/inbox, retries, tenant-context validation, and DLQ tests pass |
| 8 | Approved integrations and connector policy | Each connector has authorization, policy, and manual fallback |
| 9 | Public SaaS beta operations | Export/deletion, backups, monitoring, support, and security gates pass |
| 10 | Commercial launch | Entitlements, billing, cost controls, and retained beta evidence pass |

## Version 1 checkpoint

Phases 1 through 7 are implemented and verified locally. Version 1 includes the Decision Studio web experience, SQL Server-backed core workflow, and a container launch package. Phase 8 remains active for approved source connectors; its gate is intentionally separate from the manual-first Version 1 workflow.

## Working rules

- Update `PROJECT_STATUS.md` at the start and close of every phase.
- Add a decision record for architecture, security, provider, or commercial changes that are hard to reverse.
- Keep the implementation, migrations, tests, and operational evidence in the same pull request or commit series.
- Record every development, test, migration, deployment, or integration failure in `Errors/` using the error template before considering its fix complete.
- Do not mark a phase complete based only on documentation; the stated verification must exist.
