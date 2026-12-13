#!/usr/bin/env bash
# Build asset batches, then serve the repo so viewer.html can load public/<b>.glb.
# Usage: ./preview.sh [batch...]   (default: all batches; a batch arg builds just that one)
#        PORT=8080 ./preview.sh
#        BIND=0.0.0.0 ./preview.sh   (reachable from the LAN; serves the whole repo dir)
set -euo pipefail
cd "$(dirname "$0")"
./build.sh "$@"
PORT=${PORT:-8000}
BIND=${BIND:-127.0.0.1}
echo "viewer: http://$( [ "$BIND" = 0.0.0.0 ] && hostname -I | cut -d' ' -f1 || echo "$BIND" ):$PORT/viewer.html"
exec python3 -m http.server "$PORT" --bind "$BIND"
