# AWS EC2 Private Preview: Start-to-Finish Guide

**Purpose:** launch the current Version 1 KareerOps preview on one AWS EC2 server, then deploy it from the private GitHub repository. This is a private learning and demo environment for Kashan Saeed. It is not the public production launch.

## What this guide creates

```text
Your browser (your public IP only)
              │ HTTPS is not configured in this preview
              ▼
EC2 Ubuntu 24.04, public IPv4
  ├─ GitHub Actions self-hosted runner
  ├─ Docker Compose API on port 80
  └─ SQL Server 2025 container + persistent named volume
```

The GitHub workflow runs **on this EC2 machine**. It does not need the EC2 `.pem` key, server address, or SQL password in GitHub. Keep the repository private while this runner is connected: GitHub warns that self-hosted runners should be used only with private repositories because untrusted pull-request code can otherwise run on the server. [GitHub Actions runner guidance](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/add-runners)

## 1. Pick the EC2 configuration

Open the AWS Console, select the region you will use, then open **EC2**.

Use these exact launch choices:

| EC2 launch field | Select | Why |
|---|---|---|
| Name and tags | `KareerOps-private-preview` | Makes the server easy to find. |
| AMI | **Ubuntu Server 24.04 LTS**, **64-bit (x86)** | Docker officially supports Ubuntu 24.04; x86 avoids SQL Server container architecture issues. |
| Instance type | **t3.medium** | 2 vCPU and 4 GiB RAM: enough room for Ubuntu, Docker, the API, and SQL Server for a private preview. |
| Key pair | Create a new RSA `.pem` key pair named `KareerOps-private-preview` | This is your SSH login key. Download it once and keep it private. |
| Network | Default VPC is fine | Keeps the first deployment simple. |
| Auto-assign public IP | Enabled | Required for you to SSH and open the preview from home. |
| Storage | **30 GiB gp3**, encrypted, delete on termination enabled | Enough for container images, database data, logs, and learning work. |

SQL Server on Linux requires an x64-capable processor, at least 2 GB memory, and at least two cores. A t3.medium has 2 vCPUs and 4 GiB memory, which makes it the smallest sensible choice for this combined preview server. [SQL Server on Linux requirements](https://learn.microsoft.com/en-us/sql/linux/install-upgrade/setup?view=sql-server-ver17) and [EC2 general-purpose instance specifications](https://aws.amazon.com/ec2/instance-types/general-purpose/).

Do not choose t3.micro or t3.small for this stack. They leave too little headroom once SQL Server and the API are running.

### Create the key pair

In the **Key pair (login)** section, choose **Create new key pair**:

1. Name it `KareerOps-private-preview`.
2. Select **RSA** and **.pem**.
3. Download the file.
4. Move it to `~/Downloads/KareerOps-private-preview.pem` on your Linux computer.

Never commit, email, upload, or paste the `.pem` file into GitHub, ChatGPT, Discord, or a `.env` file.

### Create the security group

Under **Network settings**, choose **Create security group** and name it `kareerops-private-preview-sg`.

Add only these inbound rules:

| Type | Port | Source | Purpose |
|---|---:|---|---|
| SSH | 22 | **My IP** | Server administration from your current internet connection. |
| HTTP | 80 | **My IP** | Open the private preview from your current internet connection. |

Keep the default outbound rule. Do **not** add rules for SQL Server port `1433`, API port `8080`, HTTPS `443`, or RDP. The SQL container is only for this server; it must not be reachable from the internet. AWS allows changing an instance’s security groups later if your public IP changes. [AWS security group instructions](https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/changing-security-group.html)

Click **Launch instance**.

## 2. Connect to Ubuntu

In EC2, open **Instances**, select `KareerOps-private-preview`, and wait for:

- Instance state: **Running**
- Status check: **2/2 checks passed**

Copy its **Public IPv4 address**. On your own Linux terminal, run the following, replacing `PUBLIC_IPV4` with that address:

```bash
chmod 400 ~/Downloads/KareerOps-private-preview.pem
ssh -i ~/Downloads/KareerOps-private-preview.pem ubuntu@PUBLIC_IPV4
```

The login user for the Ubuntu AMI is `ubuntu`. [AWS EC2 Linux connection guide](https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/ec2-instance-connect-methods.html)

The first connection asks whether to trust the server fingerprint. Type `yes`. Once logged in, confirm the machine:

```bash
cat /etc/os-release
free -h
df -h
```

Keep this SSH terminal open. Every command through step 6 runs **on the EC2 server** unless the guide says “on your computer.”

## 3. Install Docker and Docker Compose

Run these commands on the EC2 server, one block at a time:

```bash
sudo apt update
sudo apt install -y ca-certificates curl
sudo install -m 0755 -d /etc/apt/keyrings
sudo curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
sudo chmod a+r /etc/apt/keyrings/docker.asc
```

```bash
sudo tee /etc/apt/sources.list.d/docker.sources > /dev/null <<EOF
Types: deb
URIs: https://download.docker.com/linux/ubuntu
Suites: $(. /etc/os-release && echo "${UBUNTU_CODENAME:-$VERSION_CODENAME}")
Components: stable
Architectures: $(dpkg --print-architecture)
Signed-By: /etc/apt/keyrings/docker.asc
EOF

sudo apt update
sudo apt install -y docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin
sudo usermod -aG docker ubuntu
exit
```

The final `exit` is intentional: it ends this SSH login so the `ubuntu` account picks up its new Docker group membership. This follows Docker’s official Ubuntu repository installation method. [Docker Engine for Ubuntu](https://docs.docker.com/engine/install/ubuntu/)

Reconnect from **your computer**:

```bash
ssh -i ~/Downloads/KareerOps-private-preview.pem ubuntu@PUBLIC_IPV4
```

Then verify Docker **on EC2**:

```bash
docker run hello-world
docker compose version
docker ps
```

`hello-world` must complete without `sudo` and print Docker’s confirmation message.

## 4. Create the server-only environment file

On EC2, create the application directory and open the private configuration file:

```bash
mkdir -p ~/KareerOps
nano ~/KareerOps/.env
```

Paste this template. Replace only `REPLACE_WITH_A_LONG_UNIQUE_PASSWORD` with a strong password you create and keep in a password manager. Do not reuse a personal password.

```dotenv
MSSQL_SA_PASSWORD=REPLACE_WITH_A_LONG_UNIQUE_PASSWORD
SQL_SERVER_IMAGE=mcr.microsoft.com/mssql/server:2025-latest
MSSQL_PID=Developer
SQL_SERVER_PORT=1433
API_PORT=80

ASPNETCORE_ENVIRONMENT=Development
DevelopmentAuth__Enabled=true
DevelopmentAuth__UserId=4b33ea53-694d-4718-9a7e-5ef5c6e8067b

Authentication__Jwt__Authority=
Authentication__Jwt__Audience=
```

In `nano`, save with `Ctrl+O`, press `Enter`, then exit with `Ctrl+X`. Lock down the file:

```bash
chmod 600 ~/KareerOps/.env
```

This private preview intentionally uses the local Kashan Saeed development identity. The container’s SQL Server 2025 Developer Edition is also appropriate only for development and internal testing. Do not invite external users or point the domain at this instance yet.

The named Docker volume keeps the database when containers stop or are recreated. It is deleted only by an explicit `docker compose down -v` or Docker volume deletion.

## 5. Pull and run SQL Server 2025 through Docker

Do **not** install SQL Server with `apt` on Ubuntu. KareerOps runs the SQL Server 2025 Linux image through Docker Compose. Docker downloads the image once, starts SQL Server as the `sqlserver` container, and stores database files in the persistent `kareerops-sqlserver-data` Docker volume.

Pull the exact SQL Server image now on EC2 so a registry problem appears before the first deployment:

```bash
docker pull mcr.microsoft.com/mssql/server:2025-latest
docker image ls mcr.microsoft.com/mssql/server
```

The first GitHub deployment runs the equivalent of this application sequence automatically:

```bash
cd ~/KareerOps
docker compose --profile app up -d --build
```

That command:

1. starts `sqlserver` using the password in `~/KareerOps/.env`;
2. creates or reuses the named `kareerops-sqlserver-data` volume;
3. waits until SQL Server passes its health check;
4. runs EF Core database migrations in the `migrate` container;
5. starts the API after migration succeeds.

After the first deployment, verify SQL Server directly on EC2:

```bash
cd ~/KareerOps
docker compose --profile app ps
docker compose --profile app exec sqlserver /bin/bash -c \
  '/opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -d KareerOps -Q "SELECT DB_NAME() AS CurrentDatabase;"'
```

The last command should return `KareerOps`. If image pulling, startup, health checks, or this query fails, create a dated error record and use [Deployment_Troubleshooting.md](Deployment_Troubleshooting.md).

## 6. Add the EC2 server as the GitHub deployment runner

Do this in the browser:

1. Open the private repository: `https://github.com/kashan-miankhel14/KareerOps`.
2. Choose **Settings** → **Actions** → **Runners**.
3. Click **New self-hosted runner**.
4. Choose **Linux** and **x64**.
5. GitHub displays a fresh set of installation commands and a short-lived registration token.

Back in the EC2 SSH terminal, run GitHub’s displayed commands **exactly as GitHub gives them**. Do not put the registration token in this document or any repository file. Use this folder before pasting GitHub’s commands:

```bash
mkdir -p ~/actions-runner
cd ~/actions-runner
```

When the GitHub configuration command asks for extra labels, add:

```text
kareerops-preview
```

The runner will also have its normal `self-hosted`, `Linux`, and `X64` labels. After configuration completes, install and start it as a Linux service:

```bash
cd ~/actions-runner
sudo ./svc.sh install ubuntu
sudo ./svc.sh start
sudo ./svc.sh status
```

Return to **Settings** → **Actions** → **Runners** and confirm that the runner is **Idle**. GitHub’s runner setup screen provides a registration token that expires after one hour, and the runner must be active before it can accept jobs. [GitHub’s self-hosted runner instructions](https://docs.github.com/en/actions/how-tos/manage-runners/self-hosted-runners/add-runners)

## 7. Deploy Version 1

Do this in GitHub:

1. Open the **Actions** tab of `KareerOps`.
2. Select **Deploy private preview to EC2**.
3. Click **Run workflow**.
4. Leave branch set to `main`.
5. Click the green **Run workflow** button.

The workflow copies the selected revision into `~/KareerOps` while preserving the EC2 `.env`, builds the API image, waits for SQL Server, applies EF Core migrations, starts the API, and checks `http://localhost/ready` on EC2.

Watch the job log until it is green. If it waits with “Queued,” return to the Runners page and verify that the runner is online and has the `kareerops-preview` label.

## 8. Verify the private preview

On EC2, run:

```bash
cd ~/KareerOps
docker compose --profile app ps
curl -i http://localhost/health
curl -i http://localhost/ready
docker compose --profile app logs --tail=100 migrate
docker compose --profile app logs --tail=100 api
```

Expected result:

- SQL Server is `healthy`.
- `migrate` completed successfully.
- API is `running`.
- `/health` and `/ready` return HTTP `200`.

Then, on your own computer, open:

```text
http://PUBLIC_IPV4/app
```

Replace `PUBLIC_IPV4` with the instance’s address. If it does not load, first confirm that the browser is on the same public IP that the HTTP security-group rule allows. Home internet IP addresses can change; update both SSH and HTTP rules to **My IP** in EC2 when that happens.

If any step fails, record it immediately in [DEPLOYMENT_ERROR_LOG.md](../00_Project_Control/Errors/DEPLOYMENT_ERROR_LOG.md) and use [Deployment_Troubleshooting.md](Deployment_Troubleshooting.md). Every actual deployment failure requires its own dated error record before its fix is considered complete.

## 9. Daily commands

SSH into EC2 first, then use these commands:

```bash
cd ~/KareerOps
docker compose --profile app ps
docker compose --profile app logs -f api
docker compose --profile app logs -f sqlserver
docker compose --profile app up -d --build
docker compose --profile app down
```

`docker compose --profile app down` stops the application and preserves its named database volume. Do **not** run this unless you want to erase the preview database:

```bash
docker compose --profile app down -v
```

## 10. Control AWS credit spend

When you are not using the private preview, select the instance in EC2 and choose **Instance state** → **Stop instance**. This stops compute charges, but EBS storage and other allocated resources can still incur charges. Restart it when you are ready; its normal public IPv4 address may change after a stop/start.

Do not terminate the instance until you have exported anything you need and decided to delete its data. Termination with the launch setting in this guide deletes the attached root volume.

This guide intentionally does not create an Elastic IP, load balancer, NAT gateway, RDS instance, Kubernetes cluster, or domain DNS records. Each can add cost and is unnecessary for a private first deployment.

## 11. Before a public launch

Complete these changes before anyone outside your private test group uses KareerOps:

1. Configure real Cognito authentication and email verification.
2. Disable `DevelopmentAuth__Enabled` and use `ASPNETCORE_ENVIRONMENT=Production`.
3. Use a production-eligible SQL Server license/hosting arrangement and configure backups.
4. Add HTTPS, domain DNS, an appropriate reverse proxy or load balancer, and a public security review.
5. Move production secrets to AWS Secrets Manager or Parameter Store.
6. Set monitoring, log retention, rate limits, and a backup restore test.

Use [Version_1_Deployment.md](Version_1_Deployment.md) for the container launch behavior and [CI_CD.md](CI_CD.md) for the workflow contract.
