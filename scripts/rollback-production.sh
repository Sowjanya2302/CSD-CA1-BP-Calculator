#!/usr/bin/env bash

set -euo pipefail

BASE="/opt/bp-calculator/production"
CONFIG="/etc/nginx/sites-available/bp-calculator"

exec 9>"$BASE/deployment.lock"
flock -x 9

if [[ ! -f "$BASE/previous-colour" ||
      ! -f "$BASE/active-colour" ]]; then
    echo "No previous deployment available"
    exit 1
fi

PREVIOUS=$(cat "$BASE/previous-colour")
ACTIVE=$(cat "$BASE/active-colour")

case "$PREVIOUS" in
    blue)
        PORT=8082
        ;;
    green)
        PORT=8083
        ;;
    *)
        echo "No previous production version available"
        exit 1
        ;;
esac

docker start "bp-$PREVIOUS"

HEALTHY=false

for attempt in $(seq 1 15); do
    if curl --fail --silent \
        "http://127.0.0.1:${PORT}/health" > /dev/null; then
        HEALTHY=true
        break
    fi
    sleep 2
done

if [[ "$HEALTHY" != true ]]; then
    echo "Previous container is unhealthy"
    exit 1
fi

sudo cp "$CONFIG" "$BASE/nginx-before-rollback.conf"

sudo sed -i -E \
    "s|proxy_pass http://127.0.0.1:[0-9]+;|proxy_pass http://127.0.0.1:${PORT};|" \
    "$CONFIG"

if ! sudo nginx -t ||
   ! sudo systemctl reload nginx ||
   ! curl --fail --silent http://127.0.0.1/health; then

    sudo cp "$BASE/nginx-before-rollback.conf" "$CONFIG"
    sudo nginx -t
    sudo systemctl reload nginx

    echo "Rollback failed; original configuration restored"
    exit 1
fi

printf '%s\n' "$PREVIOUS" > "$BASE/active-colour"
printf '%s\n' "$ACTIVE" > "$BASE/previous-colour"

echo "Rollback successful"
echo "Active production environment: $PREVIOUS"