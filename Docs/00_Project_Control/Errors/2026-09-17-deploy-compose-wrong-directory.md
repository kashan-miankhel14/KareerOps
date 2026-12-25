# EC2 deployment compose command run from wrong working directory

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Deployment / Operations

## Symptom

On the EC2 instance (`ip-172-31-31-19`), running `docker compose --profile app ps`, `docker compose --profile app logs`, and `curl` commands from `~/` (instead of `~/KareerOps`) produced `no configuration file provided: not found`. The user could not see the running containers or retrieve logs.

## Evidence

Commands executed from `~/`:
```bash
cat ~/KareerOps/.env
docker compose --profile app up -d --build
docker ps -a
docker compose --profile app logs --tail=30 sqlserver
```
Result: `.env` displayed correctly; `docker compose` returned `no configuration file provided: not found`; `docker ps -a` showed containers (`kareerops-api-1`, `kareerops-sqlserver-1`, `kareerops-migrate-1`) running independently.

Actual container status from `docker ps -a`:
- `kareerops-api-1`: Up 19 minutes (`0.0.0.0:80->8080`)
- `kareerops-sqlserver-1`: Up 47 minutes (`healthy`)
- `kareerops-migrate-1`: Exited (0) 19 minutes ago (migrations completed)

## Root cause

The `docker-compose.yml` file (line 1) lives in `~/KareerOps/`, not `~/`. When `docker compose` runs without `-f ~/KareerOps/docker-compose.yml` or without `cd ~/KareerOps`, Docker Compose does not find the configuration file. The containers were already started by a previous `docker compose --profile app up -d --build` run from the correct directory; the user only failed to inspect them from the correct location.

## Correction

Always run compose commands from the application directory:
```bash
cd ~/KareerOps
docker compose --profile app ps
docker compose --profile app logs -f api
docker compose --profile app logs -f sqlserver
curl -i -L http://localhost/app
curl -i http://localhost/ready
```

## Verification

After running from `~/KareerOps`:
- `docker compose --profile app ps` shows `kareerops-api-1`, `kareerops-sqlserver-1`, `kareerops-migrate-1`
- `curl -i -L http://localhost/app` returns `HTTP/1.1 302 Found` with `Location: /app/index.html`
- `curl -i http://localhost/ready` returns `HTTP/1.1 200 OK`
- `curl -i http://localhost/health` returns `HTTP/1.1 200 OK`

## Prevention

In the deployment runbook (`AWS_EC2_PRIVATE_PREVIEW.md`) and troubleshooting (`Deployment_Troubleshooting.md`), include a reminder that all `docker compose` commands must be executed from `~/KareerOps`. The `DEPLOYMENT_ERROR_LOG.md` should be updated after each verification step.
