# Deployment Architecture

## Local

Docker Compose starts the SQL Server 2025 system of record. The `app` profile builds and starts the co-deployed Core API and Decision Studio; the `worker` profile adds the isolated resume compiler and named PDF artifact volume. The API profile has a local Development identity path and a separate Production environment template that requires Cognito bearer authentication. Gateway, broker, Redis, MinIO, and observability services are added when their phases are implemented; they are not prerequisites for the verified vertical slice.

## Portfolio hosted deployment

Prefer cost control:

### AWS option
Use a single region and separate `staging` and `production` accounts or clearly isolated environments. Start with ECS/Fargate for the co-deployed web/API/worker units, Amazon RDS for SQL Server 2025, S3, Secrets Manager, CloudWatch, and an HTTPS load balancer or CloudFront path as appropriate. Run RabbitMQ, Redis, and separate workers only when the workload needs them. Avoid a NAT gateway and EKS during the credit-limited period unless their benefit is measured and budgeted.

### Azure option
Container Apps + Azure SQL Database/Managed Instance with SQL Server 2025 vector capability + Blob Storage + Key Vault + Azure Monitor.

## Kubernetes target

Maintain Kubernetes manifests/Helm as a demonstrable production target. Move the live environment to EKS/AKS only when scale, learning goals, or budget justify it.

## Environment separation

`dev`, `staging`, `prod` with separate secrets and databases. Do not share production OAuth credentials or data with local development.

## SaaS operational baseline

Production has a custom domain, HTTPS, backup retention, tested restore steps, health checks, request limits, a minimal on-call contact, cost alerts, and tenant-safe log redaction before accepting external users.
