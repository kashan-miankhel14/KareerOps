# Version 1 Deployment Runbook

## What Version 1 ships

The API image serves the KareerOps Decision Studio at `/app`, the tenant-scoped API, the SQL Server schema, the published Jake ATS resume template, and the local resume workflow boundary. SQL Server 2025 is run as the `sqlserver` Docker container; it is not installed directly on the Ubuntu host. The Docker Compose `app` profile waits for SQL Server, runs the pinned EF Core migration container, then starts the API. It preserves database data in the named `kareerops-sqlserver-data` volume.

## Run locally as a production-like container

1. For a local container run, copy `.env.example` to `.env`. For a hosted server, copy `.env.production.example` to `.env` and replace every placeholder.
2. Start the stack:

   ```bash
   docker compose --profile app up -d --build
   ```

3. Verify the instance:

   ```bash
   curl http://localhost:8080/health
   curl http://localhost:8080/ready
   ```

4. Open `http://localhost:8080/app`.

The local template enables the Development-only Kashan Saeed bootstrap. The production template disables it, and the endpoint is unavailable whenever `ASPNETCORE_ENVIRONMENT=Production`. A hosted user must authenticate with a token issued by the configured Cognito user pool.

## AWS deployment shape

Use an EC2 instance for the Docker API initially, terminate HTTPS at a managed load balancer or reverse proxy, and point the domain DNS record to that HTTPS endpoint. Store the production environment values in AWS Secrets Manager or Parameter Store, then inject them into the container at deploy time.

For the current private, development-only EC2 preview, use [AWS_EC2_PRIVATE_PREVIEW.md](AWS_EC2_PRIVATE_PREVIEW.md). It intentionally keeps HTTP restricted to Kashan Saeed’s IP, uses the local development identity, and deploys through a self-hosted GitHub Actions runner. It is not the public HTTPS deployment shape described in this section.

Use a SQL Server edition and hosting arrangement licensed for public production use. The local template selects SQL Server Developer Edition for development and internal testing. The production template selects SQL Server Express for a constrained early deployment, while Amazon RDS SQL Server Express is the preferred managed public-beta database. Keep SQL data on its named volume for local work and use managed backups before exposing a hosted environment.

## Deployment acceptance check

- `GET /health` returns 200;
- `GET /ready` returns 200 after database migrations complete;
- `GET /app` redirects to the studio;
- a Cognito-issued token can retrieve the current workspace;
- the public HTTPS hostname is configured as an allowed Cognito callback/origin;
- SQL backups, logs, and secrets are configured before inviting external users.
