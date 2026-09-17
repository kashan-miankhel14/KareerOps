# Notification endpoint required an omitted query parameter

**Status:** Resolved

## Observed evidence

The Phase 7 integration test requested `GET /api/v1/notifications` and received `400 Bad Request` instead of the expected tenant authorization response.

## Root cause

The minimal API handler bound `unreadOnly` as a non-nullable required query parameter. Requests that did not include `?unreadOnly=` failed before the handler could resolve the active workspace.

## Correction

The handler now accepts a nullable `bool?` and treats an omitted value as `false`, preserving the concise default endpoint URL.

## Verification

The integration suite is rerun after this correction. The test also verifies that a revoked workspace membership still returns `403` for notifications.

## Prevention

Optional query parameters in minimal API handlers must be nullable or have an explicit default. Endpoint tests cover both omitted and supplied query parameters.
