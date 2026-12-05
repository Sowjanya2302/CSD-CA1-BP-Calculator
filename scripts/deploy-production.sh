#!/usr/bin/env bash

set -euo pipefail

IMAGE="${1:?Container image is required}"

BASE="/opt/bp-calculator/production"
CONFIG="/etc/nginx/sites-available/bp-calculator"
ACTIVE_FILE="$BASE/active-colour"
PREVIOUS_FILE="$BASE/previous-colour"

mkdir -p "$BASE"

exec 9>"$BASE/deployment.lock"
flock -x 9

ACTIVE="none"

if [[ -f "$ACTIVE_FILE" ]]; then
    ACTIVE=$(cat "$ACTIVE_FILE")
fi

case "$ACTIVE" in
    blue)
        TARGET="green"
        PORT=8083
        ;;
    green|none)
        TARGET="blue"
        PORT=8082
        ;;
    *)
        echo "Invalid active deployment state"
        exit 1
        ;;
esac

CONTAINER="bp-$TARGET"

echo "Current production: $ACTIVE"
echo "Deployment target: $TARGET"

docker pull "$IMAGE"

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

HEALTHY=false

for attempt in $(seq 1 30); do
    if curl --fail --silent \
        "http://127.0.0.1:${PORT}/health" > /dev/null; then
        HEALTHY=true
        break
    fi

    sleep 2
done

if [[ "$HEALTHY" != true ]]; then
    echo "New container failed health verification"
    docker logs --tail 50 "$CONTAINER"
    docker rm -f "$CONTAINER"
    echo "Existing production remains unchanged"
    exit 1
fi

if sudo test -f "$CONFIG"; then
    sudo cp "$CONFIG" "$BASE/nginx-previous.conf"
else
    sudo rm -f "$BASE/nginx-previous.conf"
fi

restore_nginx() {
    if sudo test -f "$BASE/nginx-previous.conf"; then
        sudo cp "$BASE/nginx-previous.conf" "$CONFIG"
    else
        sudo rm -f "$CONFIG"
        sudo rm -f /etc/nginx/sites-enabled/bp-calculator
    fi

    sudo nginx -t
    sudo systemctl reload nginx
}

sudo tee "$CONFIG" > /dev/null <<EOF
server {
    listen 127.0.0.1:80;
    server_name localhost;

    location / {
        proxy_pass http://127.0.0.1:${PORT};
        proxy_http_version 1.1;
        proxy_set_header Host \$host;
        proxy_set_header X-Real-IP \$remote_addr;
        proxy_set_header X-Forwarded-For \$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto \$scheme;
    }
}
EOF

sudo ln -sfn "$CONFIG" \
    /etc/nginx/sites-enabled/bp-calculator

sudo rm -f /etc/nginx/sites-enabled/default

if ! sudo nginx -t; then
    echo "Nginx configuration failed"
    restore_nginx
    exit 1
fi

if [[ "$ACTIVE" == "none" ]]; then
    sudo systemctl restart nginx
else
    sudo systemctl reload nginx
fi

PRODUCTION_HEALTHY=false

for attempt in $(seq 1 15); do
    if curl --fail --silent --max-time 5 \
        http://127.0.0.1/health > /dev/null; then
        PRODUCTION_HEALTHY=true
        break
    fi

    sleep 2
done

if [[ "$PRODUCTION_HEALTHY" != true ]]; then
    echo "Production verification failed"
    restore_nginx
    echo "Previous configuration restored"
    exit 1
fi

printf '%s\n' "$ACTIVE" > "$PREVIOUS_FILE"
printf '%s\n' "$TARGET" > "$ACTIVE_FILE"

echo "Production deployment successful"
echo "Active environment: $TARGET"
echo "Previous environment: $ACTIVE"
echo "Release image: $IMAGE"

docker ps --filter name=bp-