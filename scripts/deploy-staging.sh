#!/usr/bin/env bash

set -euo pipefail

IMAGE="${1:?Container image is required}"
CONTAINER="bp-staging"
PORT=8081

echo "Pulling verified container image"
docker pull "$IMAGE"

echo "Replacing staging container"
docker rm -f "$CONTAINER" 2>/dev/null || true

docker run -d \
    --name "$CONTAINER" \
    --restart unless-stopped \
    --memory=256m \
    --cpus=0.5 \
    --security-opt=no-new-privileges:true \
    --cap-drop=ALL \
    --log-opt max-size=10m \
    --log-opt max-file=3 \
    -p "127.0.0.1:${PORT}:8080" \
    "$IMAGE"

echo "Waiting for staging health check"

for attempt in $(seq 1 30); do
    if curl --fail --silent \
        "http://127.0.0.1:${PORT}/health" > /dev/null; then
        echo "Staging deployment successful"
        docker ps --filter "name=$CONTAINER"
        exit 0
    fi

    sleep 2
done

echo "Staging health check failed"
docker logs --tail 50 "$CONTAINER"
exit 1