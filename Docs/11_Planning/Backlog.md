# Initial Engineering Backlog

## Epic A — Foundation

- [ ] Create monorepo/repository structure.
- [ ] Add coding/formatting rules.
- [ ] Add Docker Compose SQL Server 2025/RabbitMQ/Redis/MinIO.
- [ ] Add OpenTelemetry Collector.
- [x] Add CI pipeline for Release build, unit/integration tests, Compose validation, and API image build.
- [ ] Define shared event envelope package.
- [ ] Add TenantWorkspace, WorkspaceMembership, tenant-resolution middleware, and tenant-safe authorization policies.
- [ ] Add tenant-isolation seeds and test helpers.

## Epic B — Profile and Truth Layer

- [ ] CandidateProfile aggregate.
- [ ] Experience/Education/Project/Skill/Certification entities.
- [ ] Evidence aggregate and statuses.
- [ ] Claim and ClaimEvidence.
- [ ] Verification flow.
- [ ] Profile versioning.

## Epic C — Opportunity

- [ ] Manual raw job submission.
- [ ] Source snapshot metadata.
- [ ] Job extraction schema.
- [ ] Opportunity normalization.
- [ ] Company normalization.
- [ ] Duplicate detector.
- [ ] Create source-policy registry with permission basis, review date, rate limits, owner, and kill switch.

## Epic D — Matching

- [ ] Hard-filter rules engine.
- [ ] Skill normalization.
- [ ] Weighted fit scoring.
- [ ] preference alignment.
- [ ] confidence model.
- [ ] explanation UI.

## Epic E — Workflow

- [ ] ActionItem aggregate.
- [ ] ApprovalRequest aggregate.
- [ ] Application aggregate/state machine.
- [ ] Application history.
- [ ] action deduplication.
- [ ] Enforce candidate-owned approval and advisor proposal policies.

## Epic F — Events

- [x] Outbox table/publisher boundary.
- [x] Inbox/dedup persistence boundary.
- [ ] RabbitMQ topology.
- [x] retry/DLQ policy.
- [ ] event contract validation.
- [x] Propagate and validate tenant context on events and worker jobs.

## Epic G — Resume

- [ ] ResumeVariant.
- [ ] ResumeVersion.
- [ ] claim policy evaluator.
- [ ] generation manifest.
- [x] LaTeX worker sandbox boundary.
- [ ] MinIO/S3 artifact storage.

## Epic H — Gmail

- [ ] OAuth connection.
- [ ] token encryption.
- [ ] application draft.
- [ ] approval-bound send.
- [ ] inbound message correlation.
- [ ] classification.

## Epic I — GitHub

- [ ] GitHub App/OAuth decision.
- [ ] webhook signature verification.
- [ ] repository analyzer.
- [ ] evidence proposal UI.

## Epic J — Cloud and operations

- [ ] Terraform staging.
- [ ] deployment pipeline.
- [ ] metrics dashboards.
- [ ] alerts.
- [ ] backup/restore drill.
- [ ] AWS budgets, cost anomaly alert, resource tags, and credit-expiry/runway record.

## Epic K — SaaS controls

- [ ] Workspace onboarding and membership lifecycle.
- [ ] Usage ledger and server-side entitlement checks.
- [ ] Export, deletion, retention, and support-access workflows.
- [ ] Tenant-safe artifact URLs and AI context assembly.
- [ ] Public-beta legal, provider, and source-policy documentation.
