# Private Preview Deployment Troubleshooting

Use this document when an actual EC2 deployment step fails. It provides the first checks; it does not replace the required individual error record in `Docs/00_Project_Control/Errors/`.

## First rule: record the failure

Before retrying a failed deployment more than once, create an error record from [ERROR_TEMPLATE.md](../00_Project_Control/Errors/ERROR_TEMPLATE.md), index it in [Errors/README.md](../00_Project_Control/Errors/README.md), and add it to [DEPLOYMENT_ERROR_LOG.md](../00_Project_Control/Errors/DEPLOYMENT_ERROR_LOG.md). Redact all secrets and private addresses.

## EC2 and SSH

| Symptom | First checks on your computer | Likely correction |
|---|---|---|
| `Permission denied (publickey)` | `ls -l ~/Downloads/KareerOps-private-preview.pem`; confirm the username is `ubuntu` | Run `chmod 400` on the key; use the exact key pair attached to the instance. |
| Connection timed out | Confirm the instance is running and has passed 2/2 status checks; inspect the SSH rule source | Update the port 22 security-group source to **My IP**. Do not open SSH to everyone. |
| Host key warning after stop/start | Confirm the public IPv4 changed in EC2 | Remove only the old matching entry from `~/.ssh/known_hosts`, then reconnect and verify the new fingerprint. |

## Docker

| Symptom | Command on EC2 | Likely correction |
|---|---|---|
| `docker: permission denied` | `groups`; `docker ps` | Run `sudo usermod -aG docker ubuntu`, disconnect, then reconnect. |
| `docker compose` is unknown | `docker compose version`; `apt policy docker-compose-plugin` | Complete the official Docker package installation from the EC2 guide. |
| Image pull fails | `docker pull mcr.microsoft.com/dotnet/sdk:10.0` | Check outbound internet/DNS, retry once, then record the sanitized Docker output. |
| Disk full | `df -h`; `docker system df` | Stop unused containers and remove unused images only after checking what is active. Increase EBS storage if the disk remains constrained. |

## GitHub Actions runner

| Symptom | Command on EC2 | Likely correction |
|---|---|---|
| Workflow remains queued | `cd ~/actions-runner && sudo ./svc.sh status` | Confirm the runner is **Idle** in GitHub and has the `kareerops-preview` label. Start the service if it is stopped. |
| Runner registration fails | Reopen GitHub Settings → Actions → Runners and generate new instructions | Registration tokens expire. Use the fresh token from GitHub; never store it in a document or repository. |
| Workflow says `.env` missing | `test -f ~/KareerOps/.env && echo present` | Recreate the server-only `.env` using the EC2 guide, then `chmod 600 ~/KareerOps/.env`. |

## SQL Server, migration, and API

| Symptom | Command on EC2 | Likely correction |
|---|---|---|
| SQL Server is unhealthy | `cd ~/KareerOps && docker compose --profile app logs --tail=150 sqlserver` | Confirm `MSSQL_SA_PASSWORD` satisfies SQL Server password rules and that the server has enough memory. |
| Migration service fails | `docker compose --profile app logs --tail=150 migrate` | Record the migration output, correct the configuration or migration issue, then redeploy. Do not delete the volume as a first response. |
| `/ready` fails | `curl -i http://localhost/health`; `curl -i http://localhost/ready`; `docker compose --profile app logs --tail=150 api` | `/health` only proves the process is running. Inspect SQL Server and migration logs when `/ready` fails. |
| API container restarts | `docker compose --profile app ps`; `docker compose --profile app logs --tail=150 api` | Capture the first exception in the error record before changing configuration. |

## Browser cannot open the preview

| Symptom | First checks | Likely correction |
|---|---|---|
| Browser times out | On EC2 run `curl -i http://localhost/ready`; confirm API maps port 80 | If local readiness passes, update the HTTP port 80 security-group source to **My IP**. |
| `Connection refused` | `docker compose --profile app ps`; `ss -ltn | grep ':80'` | Start the Compose app profile, then inspect API logs. |
| Site loads but authenticated calls fail | Use the local development identity only for this private preview | Confirm `.env` has `ASPNETCORE_ENVIRONMENT=Development` and `DevelopmentAuth__Enabled=true`. This configuration must be removed before public launch. |

## Required closure checks

After a correction, run and record these results:

```bash
cd ~/KareerOps
docker compose --profile app ps
curl -i http://localhost/health
curl -i http://localhost/ready
```

Then open `http://PUBLIC_IPV4/app` from the allowed IP, attach the successful GitHub Actions run URL to the error record, and mark it resolved.
