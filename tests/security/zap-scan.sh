#!/usr/bin/env bash

set -euo pipefail

TARGET="${BASE_URL:-http://127.0.0.1:8081}"

mkdir -p SecurityReports

sudo chown 1000:1000 SecurityReports

docker run --rm \
    --network host \
    -v "$PWD/SecurityReports:/zap/wrk:rw" \
    ghcr.io/zaproxy/zaproxy:stable \
    zap-baseline.py \
    -t "$TARGET" \
    -r zap-report.html \
    -J zap-report.json \
    -I