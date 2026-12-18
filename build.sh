#!/usr/bin/env bash
# Rebuild asset batches: assets/<b>.sculta -> public/<b>.glb + assets/<b>_preview.png + assets/<b>_blueprint.svg.
# Usage: ./build.sh [batch...]   (default: all). Stops on first strict failure (sculta exit 3 = not watertight).
set -euo pipefail
cd "$(dirname "$0")"
S=${SCULTA:-../sculta/target/release/sculta}
U=unity/MyCoffeeShop/Assets/Models   # Unity copy, see CLAUDE.md
for b in ${@:-bar tools manual espresso cups beans furn clean pos stock staff promo people shop counter till seat table plants decor rack lights room games}; do
  echo "== $b"
  "$S" eval --strict --critique --scene --out "public/$b.glb" --render "assets/${b}_preview.png" \
    --view quad --draw "assets/${b}_blueprint.svg" "assets/$b.sculta" > "/tmp/${b}_eval.log"
  head -1 "/tmp/${b}_eval.log"
  if [ -d "$U" ]; then cp "public/$b.glb" "$U/"; fi
done
