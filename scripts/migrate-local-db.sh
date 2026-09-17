#!/usr/bin/env bash
set -euo pipefail

repository_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$repository_root"

if [[ ! -f .env ]]; then
  echo "Missing .env. Copy .env.example to .env and set MSSQL_SA_PASSWORD first." >&2
  exit 1
fi

# .env is local-only and ignored by Git. Quote a password in .env if it contains shell characters.
set -a
# shellcheck disable=SC1091
source .env
set +a

: "${MSSQL_SA_PASSWORD:?Set MSSQL_SA_PASSWORD in .env}"

export ConnectionStrings__KareerOps="Server=localhost,${SQL_SERVER_PORT:-1433};Database=KareerOps;User Id=sa;Password=${MSSQL_SA_PASSWORD};TrustServerCertificate=True;Encrypt=False"

dotnet tool restore
dotnet tool run dotnet-ef database update \
  --project services/core-api/KareerOps.CoreApi.csproj \
  --startup-project services/core-api/KareerOps.CoreApi.csproj
