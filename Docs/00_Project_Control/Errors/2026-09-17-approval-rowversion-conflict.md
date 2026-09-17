# Error: approval decision hit a row-version concurrency conflict

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** API / Database

## Symptom

The Docker-backed integration test returned HTTP 500 while approving a prepared application. The server reported `DbUpdateConcurrencyException` for the approval update.

## Evidence

The exception occurred in `ApprovalEndpoints.ChangeStatusAsync` while saving a pending-to-approved decision. Approval decisions are state transitions that must remain safe if the same request is acted on twice or from multiple sessions.

## Root cause

The tracked row-version update did not provide a clear conditional conflict path for this approval transition. A concurrency conflict reached the caller as an unhandled server error.

## Correction

Approval and execution transitions now use conditional SQL updates that require the exact expected status. The immutable decision record is inserted only after the conditional update succeeds. A stale or competing transition returns `409` instead of a server error.

## Verification

The Docker-backed application workflow test approves once, records the submission once, and passes after the correction.

## Prevention

Use explicit expected-state conditional updates for all approval and side-effect gates. Treat a zero-row update as an expected conflict, never an unhandled exception.
