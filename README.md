# KareerOps

KareerOps is a tenant-first career operations SaaS. It helps candidates turn opportunities into evidence-backed application packages, candidate-controlled actions, and measurable outcomes.

## Current status

Version 1 runs locally. It includes the KareerOps Decision Studio with independent dark and light themes, an editorial evidence-led workspace for opportunities, resume preparation, approvals, and application records. All backend and test projects target .NET 10. A Docker API launch profile and deployment runbook are included; production identity, production SQL licensing/hosting, HTTPS/DNS, and approved integrations remain before public launch.

Read the current status and phase gates in [Docs/00_Project_Control/PROJECT_STATUS.md](Docs/00_Project_Control/PROJECT_STATUS.md). The full product and architecture specification is in [Docs/KareerOps_Complete_Build_Book.md](Docs/KareerOps_Complete_Build_Book.md).

## Local start

Follow the exact commands in [Docs/00_Project_Control/LOCAL_SQL_SERVER_SETUP.md](Docs/00_Project_Control/LOCAL_SQL_SERVER_SETUP.md), then use [Docs/06_Engineering/Local_Development.md](Docs/06_Engineering/Local_Development.md) to start the API with `./scripts/run-core-api.sh`. Open `http://localhost:5080/app` for the local Decision Studio. For the containerized deployment path, follow [Version_1_Deployment.md](Docs/07_DevOps/Version_1_Deployment.md). For the complete first AWS deployment, use [AWS_EC2_PRIVATE_PREVIEW.md](Docs/07_DevOps/AWS_EC2_PRIVATE_PREVIEW.md). Use [Docs/00_Project_Control/VERIFICATION_2026-09-17.md](Docs/00_Project_Control/VERIFICATION_2026-09-17.md) for the current acceptance checks. Rider is the recommended main IDE for the API, migration, Docker, worker, and test work.

The local SQL Server image is Developer Edition and is only for development or testing. Production uses Amazon RDS for SQL Server with a production-eligible licensing model.
