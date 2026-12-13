#!/usr/bin/env bash
set -euo pipefail

: "${COUNTRY:?COUNTRY is required, e.g. poland}"

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
host_output_dir="${HOST_OUTPUT_DIR:-$script_dir/out}"
mkdir -p "$host_output_dir"

docker build -t geo-feature-sync "$script_dir"

docker run --rm \
  -e COUNTRY \
  -e INCLUDE_PEAK \
  -e INCLUDE_HUT \
  -e LOCAL_ONLY \
  -e AZURE_STORAGE_CONNECTION_STRING \
  -e WEBHOOK_URL \
  -e WEBHOOK_SECRET \
  -v "$host_output_dir:/work/output" \
  geo-feature-sync
