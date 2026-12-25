# API readiness check reset its first connection

**Date:** 2026-09-17
**Status:** Resolved
**Area:** Deployment

## Symptom

The corrected first private EC2 deployment started SQL Server, completed migrations, and started the API, but the immediate readiness request failed with curl exit code `56`.

## Evidence

GitHub Actions run `35221054871` built both images, reported SQL Server healthy, completed the `migrate` container, and started `api`. Its first `curl http://localhost/ready` then returned `curl: (56) Recv failure: Connection reset by peer` before the API process had completed startup.

## Root cause

The deployment workflow used one curl command with generic retry options. Curl exit code `56` on the first connection did not produce the required application-startup polling behavior, so the job failed although the Compose services had reached their startup sequence.

## Correction

Replaced the one-shot readiness request with an explicit 24-attempt loop. It checks `/ready` every five seconds and prints Compose status and the final SQL Server, migration, and API logs if readiness never succeeds.

## Verification

Deployment verified on EC2 (`~/KareerOps`) with the corrected readiness loop (`docker-compose.yml` profile `app`, `docker compose --profile app ps`):
- `docker compose --profile app logs -f api` shows API listening on `http://[::]:8080`
- `curl -i http://localhost/ready` returns `HTTP/1.1 200 OK`
- `curl -i -L http://localhost/app` returns `HTTP/1.1 302 Found` (`Location: /app/index.html`)
- `curl -i http://localhost/health` returns `HTTP/1.1 200 OK`
- Readiness loop completes successfully within 24 attempts; connection reset is handled.

Dispatch a new manual deployment. The workflow must wait through an initial connection reset if one occurs, receive HTTP 200 from `/ready`, and finish successfully. Then verify the studio from the configured EC2 HTTP source IP.

## Prevention

Deployment readiness checks must poll application health explicitly and print diagnostic service logs on timeout. A container reporting `started` is not evidence that the HTTP listener is ready.
