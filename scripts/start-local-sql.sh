#!/usr/bin/env bash
set -euo pipefail

repository_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$repository_root"

if [[ ! -f .env ]]; then
  echo "Missing .env. Copy .env.example to .env and set MSSQL_SA_PASSWORD first." >&2
  exit 1
fi

docker compose up -d --wait sqlserver
docker compose ps sqlserver
