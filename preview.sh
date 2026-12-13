#!/usr/bin/env bash
# Build asset batches, then serve the repo so viewer.html can load public/<b>.glb.
# Usage: ./preview.sh [batch...]   (default: all six; a batch arg builds just that one)
#        PORT=8080 ./preview.sh
set -euo pipefail
cd "$(dirname "$0")"
./build.sh "$@"
PORT=${PORT:-8000}
echo "viewer: http://localhost:$PORT/viewer.html"
exec python3 -m http.server "$PORT" --bind 127.0.0.1
