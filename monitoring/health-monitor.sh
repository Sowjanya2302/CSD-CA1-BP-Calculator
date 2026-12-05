#!/usr/bin/env bash

set -euo pipefail

FAILED=0

monitor_endpoint() {
    local environment="$1"
    local endpoint="$2"
    local timestamp
    local status

    timestamp=$(date -u +"%Y-%m-%dT%H:%M:%SZ")

    if status=$(curl --silent --fail \
        --max-time 5 \
        --output /dev/null \
        --write-out "%{http_code}" \
        "$endpoint"); then

        printf '{"timestamp":"%s","environment":"%s","status":"healthy","http_status":%s}\n' \
            "$timestamp" "$environment" "$status"
    else
        printf '{"timestamp":"%s","environment":"%s","status":"unhealthy"}\n' \
            "$timestamp" "$environment"

        FAILED=1
    fi
}

monitor_endpoint "staging" \
    "http://127.0.0.1:8081/health"

monitor_endpoint "production" \
    "http://127.0.0.1/health"

exit "$FAILED"