# Infrastructure as Code

## Terraform modules

Suggested modules:

- network;
- container runtime;
- SQL Server 2025 database;
- object storage;
- secrets;
- container registry;
- DNS/TLS;
- observability;
- optional Redis/RabbitMQ managed services.
- budgets, cost-anomaly alerts, and account/service limits.

## State

Use remote encrypted state with locking for hosted environments.

## Environments

Prefer separate state per environment. Production apply must require explicit approval.

## Cost control

Tag all cloud resources. Add budget alerts before enabling autoscaling or managed Kubernetes.

For the AWS credit window, record the credit expiry, selected region, expected monthly baseline, and shutdown/export plan in the environment README. Do not create an always-on NAT gateway, EKS cluster, or unbounded log retention without an explicit cost estimate.
