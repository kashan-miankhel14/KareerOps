# Phase 2 — Candidate Profile and Truth Layer

**Status:** Complete

## Objective

Store candidate professional facts as tenant-scoped evidence and claims. Generated artifacts must receive claims through a policy check, never from unverified free text.

## Implemented foundation

- `profile.candidate_profiles` stores one candidate profile for each tenant and owner;
- `profile.evidence` stores source-backed candidate evidence with proposed, verified, rejected, and revoked states;
- `profile.claims` stores normalized professional assertions;
- `profile.claim_evidence` records the supporting-evidence relationship;
- `profile.claim_verifications` creates append-only verification history;
- `ClaimPolicyService` permits a claim for generation only when the claim is verified and has at least one verified source;
- `CandidateProfileTruthLayer` EF Core migration creates the SQL Server schema.
- authenticated APIs now provide `GET`/`PUT /api/v1/profile/current`, `GET`/`POST /api/v1/evidence`, and evidence verification/revocation actions; each resolves the workspace membership server-side and scopes reads/writes to the authenticated owner.
- claims can only link to evidence owned by the authenticated candidate in the active workspace; claim verification requires verified supporting evidence;
- `profile.truth_audit_entries` records the actor, reason, action, and timestamp whenever evidence or claims are verified or revoked.
- `profile.candidate_profile_versions` stores an immutable numbered snapshot each time a candidate profile is saved, creating a stable future input for generated artifacts.

## Current scope boundary

This increment establishes persistence, profile editing, personal evidence capture, profile snapshots, and the rule used by later resume-generation code. Version 1 now exposes profile, evidence, and claim capture through the Decision Studio; artifact generation remains governed by the later resume and worker boundaries.

## Verification evidence

- unit test proves a verified claim with verified evidence is permitted;
- unit test proves a verified claim with revoked evidence is rejected;
- the migration is generated from the EF Core model and checked into source control.
- Docker-backed authenticated API integration coverage creates Kashan's profile through the protected route, then confirms that a revoked workspace selection returns `403`.
- On 2026-09-17, the full Docker-backed integration suite passed: 2 tests, 0 failures.

## Remaining work

None. Phase 2 acceptance is complete.

## Exit gate

Verified-claim policies and immutable verification history pass through authenticated, tenant-isolated integration tests. A revoked evidence item must make any dependent claim unavailable for future generation.

## Acceptance evidence

On 2026-09-17, the Docker-backed integration suite passed with 2 tests and 0 failures. The authenticated API test creates a profile, verifies evidence, creates and verifies a linked claim, revokes the evidence, confirms all three immutable audit actions, and confirms a revoked workspace selection returns `403`.
