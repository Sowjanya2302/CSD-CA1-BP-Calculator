#!/usr/bin/env bash

set -euo pipefail

TARGET="${BASE_URL:-http://127.0.0.1:8081}"

mkdir -p SecurityReports

docker run --rm \
    --network host \
    --user "$(id -u):$(id -g)" \
    -v "$PWD/SecurityReports:/zap/wrk:rw" \
    ghcr.io/zaproxy/zaproxy:stable \
    zap-baseline.py \
    -t "$TARGET" \
    -r zap-report.html \
    -J zap-report.json \
    -I