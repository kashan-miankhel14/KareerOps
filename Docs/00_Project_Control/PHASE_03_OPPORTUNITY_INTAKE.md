# Phase 3 — Manual Opportunity Intake and Normalization

**Status:** Complete

## Objective

Allow a candidate to add a job opportunity manually to the active workspace, preserve the supplied source content, and correct normalized fields before later matching work begins.

## Scope

- tenant- and owner-scoped opportunity persistence;
- manual title, company, description, location, and optional job URL intake;
- source snapshot metadata that records manual entry without copying from an external provider;
- explicit normalization status so a user can correct fields;
- authenticated APIs and tenant-isolation integration coverage.

## Implemented foundation

- `opportunity.opportunities` stores tenant- and owner-scoped manual opportunities;
- `ManualOpportunityIntake` migration is applied locally;
- authenticated APIs provide `GET /api/v1/opportunities`, `POST /api/v1/opportunities/manual`, and `PUT /api/v1/opportunities/{id}`;
- every update is limited to the authenticated owner within an active workspace.

## Constraints

No scraping, bulk import, browser automation, or job-board account automation belongs in this phase. A manually supplied URL is a candidate reference, not permission to fetch or copy the page.

## Exit gate

An authenticated user can enter and correct an opportunity in their active workspace. A different or revoked workspace cannot read or mutate it.

## Acceptance evidence

On 2026-09-17, the Docker-backed integration suite passed with 2 tests and 0 failures. The authenticated API test creates a manual opportunity, corrects its fields, lists it in the active workspace, and confirms that a revoked workspace receives `403` when attempting an update.
