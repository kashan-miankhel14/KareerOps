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
export ASPNETCORE_ENVIRONMENT="${ASPNETCORE_ENVIRONMENT:-Development}"
# The local studio uses an environment-gated development identity. Production ignores this setting and requires Cognito JWTs.
export DevelopmentAuth__Enabled="${DevelopmentAuth__Enabled:-true}"
export DevelopmentAuth__UserId="${DevelopmentAuth__UserId:-4b33ea53-694d-4718-9a7e-5ef5c6e8067b}"

api_url="${KAREEROPS_API_URL:-http://localhost:5080}"
exec dotnet run \
  --project services/core-api/KareerOps.CoreApi.csproj \
  --urls "$api_url" \
  "$@"
