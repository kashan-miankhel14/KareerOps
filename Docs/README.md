# KareerOps Engineering Documentation Pack

KareerOps is a multi-tenant, AI-assisted career operations SaaS. It helps candidates and their authorized supporters turn opportunities into truthful application packages, governed actions, and measurable outcomes.

The current backend baseline is .NET 10 (`net10.0`) with SDK `10.0.401`. The verified local data platform is SQL Server 2025 running through Docker Compose.

The first hosted release is a SaaS with a one-member workspace. Team roles, billing, and institutional features expand on that tenant boundary after the candidate workflow proves value.

## Core product loop

**Discover → Qualify → Decide → Prepare → Act → Observe → Learn**

## Architectural signature

KareerOps is differentiated by five ideas:

1. **Truth Layer / Evidence & Provenance** — AI may rewrite verified facts but may not invent them.
2. **Action Engine** — the system prioritizes the user's next career action instead of merely listing data.
3. **Human Approval** — consequential actions are represented as reusable approval requests.
4. **Event-driven workflows** — asynchronous work is decoupled through versioned events, transactional outbox/inbox, retries, and dead-letter queues.
5. **Tenant-first foundations** — workspace ownership, quotas, auditability, secure integrations, and logical data isolation are enforced without forcing organization administration into v1.
6. **Candidate-side operations** — KareerOps complements job boards and professional networks; it does not depend on unauthorized scraping or mass application automation.

## Recommended first build target

Build one complete vertical slice before broadening the platform:

`Manual Job URL → Job Extraction → Opportunity → Match → Action Item → Application Preparation → Approval → Application Record`

This proves the domain and architecture before Gmail, GitHub, government portals, Kubernetes, or SaaS billing are added.

## Document map

- `00_Project_Control/` — current project status, phase gates, active decision index, and the error-learning record in `Errors/`.
- `00_Project_Control/VERIFICATION_2026-09-17.md` — latest local build, test, SQL, API health, and documentation verification snapshot.

- `01_Product/` — product definition, requirements, use cases, roadmap.
- `01_Product/Decision_Studio_Experience.md` — Version 1 interface, separate dark/light themes, and interaction rules.
- `01_Product/Competitive_Positioning.md` — product category, differentiation, source policy, and initial market.
- `01_Product/SaaS_Product_Strategy.md` — tenant-first SaaS model, commercial sequence, and public-beta gates.
- `01_Product/Production_Launch_Decisions.md` — web-first launch, release gates, validation, and AWS credit plan.
- `02_Architecture/` — system architecture, domains, services, data, events, deployment.
- `03_AI/` — Truth Layer, agent design, model gateway, evaluation, prompt governance.
- `04_Contracts/` — API and event contracts plus starter OpenAPI/AsyncAPI artifacts.
- `05_Security/` — threat model, OAuth security, privacy, retention.
- `06_Engineering/` — repository, coding rules, testing, resilience, observability, local dev.
- `07_DevOps/` — CI/CD, IaC, Kubernetes, runbooks, incident response. Start the private AWS preview with `07_DevOps/AWS_EC2_PRIVATE_PREVIEW.md` and use `07_DevOps/Deployment_Troubleshooting.md` for failures.
- `08_ProductOps/` — action/approval engine, notifications, analytics.
- `09_SaaS/` — migration, tenancy, billing, admin/support, compliance readiness.
- `10_ADR/` — architecture decision records.
- `11_Planning/` — milestones, backlog, risks, DoD, launch checklist.
- `12_Diagrams/` — Mermaid source for architecture and workflows.
- `13_Templates/` — issue, PR, ADR, postmortem templates.
- `14_Starter_Contracts/` — starter schema/API/event files usable during implementation.

## Naming standard

Use **KareerOps** everywhere. Suggested technical identifiers:

- Repository: `kareerops`
- Docker prefix: `kareerops-`
- Event namespace: `kareerops.<domain>.<event>.v1`
- Trace service names: `kareerops.<service>`
- Database schemas: `identity`, `profile`, `opportunity`, `application`, `communication`, `workflow`, `ai`, `audit`
