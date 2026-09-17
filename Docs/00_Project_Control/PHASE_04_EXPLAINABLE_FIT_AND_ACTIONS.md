# Phase 4 — Explainable Fit and Action Engine

**Status:** Complete

## Objective

Turn a tenant-owned, manually entered opportunity and verified skill evidence into an explainable assessment and one deduplicated next action.

## Implemented foundation

- `matching.fit_assessments` preserves the tenant, owner, opportunity, score, confidence, eligibility state, scoring version, input snapshot, timestamp, and row version;
- `matching.fit_explanations` saves human-readable strengths, uncertain areas, and missing-evidence explanations with their supporting claim identifiers;
- `workflow.action_items` stores the generated review action, status, source, related opportunity, and a tenant/owner deduplication key;
- the `ExplainableFitAndActions` migration is applied to the local SQL Server 2025 database;
- `POST /api/v1/opportunities/{id}/match` creates a persisted assessment from verified skills that still have verified evidence;
- `GET /api/v1/opportunities/{id}/assessments` returns assessment history;
- `GET /api/v1/actions` and `POST /api/v1/actions/{id}/complete` provide the initial action feed and completion transition.

## Scoring boundary

The current `deterministic-v1` scorer is deliberately narrow and inspectable:

- it reads only verified `Skill` claims with at least one currently verified evidence item;
- it records a strength when a verified skill phrase appears in the supplied opportunity title, company, or description;
- it reports an unmatched verified skill as uncertain, never as a missing requirement;
- it computes technical and overall fit as verified-skill coverage in the supplied text;
- it assigns confidence from the number of verified skill claims;
- it always requires a human eligibility review because manual opportunities do not yet have structured eligibility rules.

The stored scoring version and JSON input snapshot make each result reproducible after the candidate profile or opportunity changes.

## Action rule

Every assessment attempts to create a `ReviewOpportunity` action. The unique tenant/owner/opportunity deduplication key ensures repeated assessments do not create duplicate work. Completing the action is idempotent.

## Exit gate

An authenticated owner can assess an owned opportunity using current verified evidence, understand why the score was produced, retrieve its history, and receive only one related review action. A revoked workspace cannot request the assessment.

## Acceptance evidence

On 2026-09-17:

- `dotnet build KareerOps.sln --configuration Release --no-restore` passed with zero warnings;
- unit tests passed: 11 passed, 0 failed;
- Docker-backed SQL Server integration tests passed: 2 passed, 0 failed;
- the local `KareerOps.__EFMigrationsHistory` table includes `20260917044624_ExplainableFitAndActions`.

The integration flow verifies verified Docker skill evidence, a 100% direct-text match, persisted explanations, repeated assessments with one action only, action completion, and cross-workspace assessment denial.
